# PowPow — развёртывание изолированной среды Paperclip и Codex

**Дата фиксации:** 10.12.2026  
**Версия документа:** 1.0  
**Статус:** экспериментальный стенд; первый полноценный ответ агента Researcher получен.  
**Назначение:** воспроизводимая инструкция, эксплуатационный регламент, журнал технических решений и диагностики.

> Документ восстанавливает рабочую конфигурацию по фактическому ходу развёртывания. Команды для повторной установки приведены в безопасном порядке; отдельные проверки и улучшения, ещё не выполненные на стенде, явно обозначены. Это не сертификат безопасности и не инструкция по эксплуатации production.
>
> Перед публикацией в репозитории сохранены только необходимые параметры стенда. Адрес удалённого Shadowsocks-сервера обозначен `SS_SERVER_IP`, пароль — `SS_PASSWORD`. Не публиковать реальные значения, токены, cookies, приглашения, `auth.json`, `.env`, ключи шифрования и необработанные журналы.

> Публичная редакция: имя VPN-адаптера и адреса домашней сети, VirtualBox и Default Switch в тестах заменены примерами. Перед выполнением команд заменить `CORPORATE_VPN_ADAPTER` на фактическое имя корпоративного адаптера, а `192.168.50.24`, `192.168.50.1`, `192.168.60.1`, `172.29.128.1` — на фактические адреса своих проверяемых ресурсов. Проверять только собственные или разрешённые для тестирования системы. Параметры отдельной сети Paperclip сохранены. Не использовать примерные адреса как подтверждение фактической изоляции.

## Содержание

1. [Цель и критерии завершения](#1-цель-и-критерии-завершения)
2. [Модель угроз и принятые решения](#2-модель-угроз-и-принятые-решения)
3. [Архитектура и конфигурация стенда](#3-архитектура-и-конфигурация-стенда)
4. [Hyper-V и начальная изоляция](#4-hyper-v-и-начальная-изоляция)
5. [Ubuntu и административный доступ](#5-ubuntu-и-административный-доступ)
6. [Политика сетевого доступа](#6-политика-сетевого-доступа)
7. [Проверки безопасности](#7-проверки-безопасности)
8. [Переключение режимов VM и VPN](#8-переключение-режимов-vm-и-vpn)
9. [Прокси и непривилегированные пользователи](#9-прокси-и-непривилегированные-пользователи)
10. [Инструменты разработки](#10-инструменты-разработки)
11. [Paperclip](#11-paperclip)
12. [Codex и авторизация](#12-codex-и-авторизация)
13. [Sandbox и окружение Runner](#13-sandbox-и-окружение-runner)
14. [Журнал проблем и решений](#14-журнал-проблем-и-решений)
15. [Эксплуатация и восстановление](#15-эксплуатация-и-восстановление)
16. [Статус и дальнейший план](#16-статус-и-дальнейший-план)
17. [Документация и источники](#17-документация-и-источники)

## 1. Цель и критерии завершения

Подготовить локальную среду для использования Paperclip в качестве оркестратора AI-агентов, работающих над PowPow — проектом прогноза снегопадов и уведомлений. Не разрабатывать собственную систему оркестрации до проверки готового продукта.

Основные задачи инфраструктуры:

- Изолировать исполнение AI-агентов от персональных файлов, Windows-хоста, домашней и корпоративной сети.
- Обеспечить возможность работы с внешними сервисами, включая GitHub и Codex, с ограниченным исходящим трафиком.
- Сохранить стандартные инструменты разработки и удобный интерфейс через SSH.
- Использовать подписку ChatGPT для Codex через штатную авторизацию, без передачи API-ключа OpenAI агентам.
- Не отключать sandbox Codex и глобальные ограничения AppArmor ради исправления ошибок.
- Подготовить основу для экспериментальной команды Researcher, Developer, Reviewer. Пользователь остаётся руководителем и владельцем решений, merge и deploy.

**Критерий текущего этапа:** Paperclip запущен, администратор зарегистрирован, подписка подключена, Researcher успешно завершил первый запрос. Получен ответ на «привет!» за 16 секунд. Это подтверждает работоспособность цепочки, но не прохождение тестов на реальной разработке, доступ к GitHub, соблюдение бюджетов или независимость агентов друг от друга.

## 2. Модель угроз и принятые решения

### 2.1. Активы и доверие

| Актив / компонент | Политика |
|---|---|
| Windows, личные данные, SSH-ключи хоста | Не предоставлять агентам доступ |
| Домашняя сеть и роутер | Запрет новых исходящих соединений из VM |
| Корпоративный VPN и внутренние ресурсы | Не допускать одновременной работы VM с сетью и VPN |
| Production PowPow, MongoDB, облачные ключи | Не подключать на экспериментальном этапе |
| VM и её данные | Считать потенциально скомпрометированными агентом |
| Hyper-V и администрирование Windows | Доверенная граница; агенту не давать полномочий хоста |
| Paperclip и Codex | Работают непривилегированно; не считать их единственной границей защиты |
| Внешний прокси | Доверие к оператору и разрешённость его использования проверяются отдельно |

Предполагаем, что агент может запустить нежелательный код или даже получить root в гостевой Ubuntu. Поэтому основной барьер — гипервизор и политика, применяемая на Windows. Unix-права и sandbox — дополнительная защита, а не замена внешней изоляции.

Не подключать shared folders, физические диски, USB/drive redirection, enhanced-session clipboard и SSH agent forwarding. Не передавать VM личные ключи, широкие GitHub-токены, корпоративные сертификаты, production credentials. Разрешение публичного HTTPS само по себе не предотвращает утечки, обращения к публичным ресурсам компании, получение опасных пакетов или доступ к сетям за удалённым прокси.

### 2.2. Решения по архитектуре

| ID | Решение | Обоснование и ограничение |
|---|---|---|
| D-01 | Локальная Hyper-V VM вместо WSL2 / облачной VM | Отдельная граница исполнения, без платы за аренду. Облачный вариант не развёртывался. |
| D-02 | Internal switch + WinNAT + Extended ACL | Фильтрация вне контроля гостя, запрет по умолчанию. WinNAT не отделяет автоматически VPN-маршруты. |
| D-03 | Не использовать VM одновременно с корпоративным VPN | Пользователь согласился отключать VPN. Это эксплуатационное ограничение, не автоматический fail-closed. |
| D-04 | Не ставить прокси на Windows и не создавать вторую VM | 3proxy был заблокирован Chrome; обход защиты не выполнялся. Отдельная VM со Squid сочтена лишней. |
| D-05 | Shadowsocks + Privoxy внутри Ubuntu | Совместимость с HTTP-клиентами; локальный SOCKS5 недостаточен для всех компонентов. Прокси не является обязательной сетевой границей, прямой HTTP/HTTPS ещё разрешён. |
| D-06 | Административный SSH с Windows, UI через SSH local forwarding | Нет необходимости открывать входящие 3100, 54329, 8118 или 1080. |
| D-07 | Authenticated / private / loopback в Paperclip | Не использовать доверенный локальный режим без входа. Учетные записи приложения не заменяют разделение UID. |
| D-08 | Embedded PostgreSQL, локальные файлы и backups | Простота первого эксперимента. Копии внутри VM не защищают от потери диска или компрометации того же пользователя. |
| D-09 | Paperclip и агенты под `paperclip`, прокси под отдельным UID | Упрощение стенда. Нет независимой границы между Paperclip и агентами одного UID. |
| D-10 | Штатный Bubblewrap и профиль AppArmor | Исправить user namespaces, не отключая глобальную защиту и sandbox. |
| D-11 | Переменные прокси на сервере и отдельно у агента | Runner имеет собственный контекст запуска. Одних переменных процесса сервера оказалось недостаточно. |

Использование OpenAI допускается только в поддерживаемых регионах и в соответствии с условиями сервиса. В диагностике геолокация прямого IP соответствовала поддерживаемой стране; это не доказывает физическое местонахождение или отсутствие иных ограничений. Первоначальная причина HTTP 403 не была доказана. Прокси применяется для разрешённой сетевой связности, а не для обхода ограничений сервиса.

## 3. Архитектура и конфигурация стенда

### 3.1. Компоненты и потоки

```mermaid
flowchart TD
  subgraph Host[Windows / доверенная граница]
    Browser[Браузер 127.0.0.1:3100]
    SSH[SSH client / ключ на Windows]
    SW[Internal switch / Extended ACL]
    NAT[WinNAT]
    Browser --> SSH --> SW
  end
  subgraph VM[Ubuntu paperclip-dev]
    SSHD[sshd :22]
    PC[Paperclip 127.0.0.1:3100]
    PG[Embedded PostgreSQL :54329]
    RUN[Paperclip Runner / Codex sandbox]
    PX[Privoxy 127.0.0.1:8118]
    SS[ss-local 127.0.0.1:1080]
    SSHD --> PC
    PC --> PG
    PC --> RUN
    PC --> PX
    RUN --> PX
    PX --> SS
  end
  SW --> SSHD
  SS --> SW --> NAT --> Relay[Разрешённый внешний Shadowsocks-сервер]
  Relay --> API[Внешние сервисы]
  RUN -. Прямой HTTP/HTTPS и DNS .-> SW
  NAT -. Разрешённые прямые соединения .-> API
```

Схема логическая: исходящий трафик проходит через виртуальный коммутатор и ACL до NAT. Корпоративный VPN должен быть отключён; остальные локальные направления запрещены на vSwitch. Прокси слушают только loopback и не публикуются наружу.

### 3.2. Паспорт конфигурации

| Параметр | Значение |
|---|---|
| Windows-хост | Hyper-V; 32 ГБ RAM (ориентир для стенда) |
| VM | `paperclip-dev`, Generation 2 |
| vCPU / RAM | 8 / 16 ГиБ, без dynamic memory |
| VHDX | Динамический 120 ГиБ; `C:\Hyper-V\paperclip-dev\paperclip-dev.vhdx` |
| Secure Boot | Microsoft UEFI Certificate Authority |
| Автостарт VM | Nothing; автоматические checkpoints отключены |
| Ubuntu | 24.04.3 LTS, amd64; после обновления наблюдался kernel 6.8.0-155-generic |
| Root filesystem | 115 ГиБ, после расширения свободно 104 ГиБ |
| Swap | 4 ГиБ |
| Internal switch / NAT | `Paperclip-Switch` / `Paperclip-NAT` |
| Подсеть | `172.30.250.0/24` |
| Windows vEthernet | `172.30.250.1/24` |
| Ubuntu eth0 | `172.30.250.10/24` |
| Gateway / DNS | `172.30.250.1` / `1.1.1.1` |
| VPN adapter | `CORPORATE_VPN_ADAPTER` |
| Paperclip | `2026.1207.0`; commit по health: `89c6e38ad182962d6deb99f58580b822131316f2` |
| Codex CLI | `0.175.0` |
| Node / npm / pnpm | `24.24.0` / `11.21.3` / `10.34.9` |
| Git / Python | `2.43.0` / `3.12.3` |
| Privoxy | Кандидат Ubuntu при установке `3.0.34-3ubuntu2` |
| Shadowsocks | `shadowsocks-libev`, `chacha20-ietf-poly1305`, TCP 8388 |
| Paperclip company / agent | `powpow` / `Researcher` |
| Runner | Native Paperclip Runner, Codex v2; модель в журнале `gpt-6.1-sol` |

Значения версий — снимок состояния, а не утверждение, что эти версии всегда актуальны. При обновлении проверять совместимость, уязвимости и повторять smoke-тесты.

## 4. Hyper-V и начальная изоляция

Команды Windows выполнять в PowerShell от администратора. Команды ниже предназначены для **нового** стенда; не выполнять повторное создание поверх существующего VHDX или NAT. Перед каждым изменением проверять текущее состояние. VPN не нужен до открытия egress; для простоты можно отключить его заранее.

### 4.1. Создание VM

Hyper-V предварительно включён в Windows. При воспроизведении проверить поддержку виртуализации и наличие модуля Hyper-V.

```powershell
$vm = 'paperclip-dev'
$path = "C:\Hyper-V\$vm"
New-Item -ItemType Directory -Path $path -Force
New-VHD -Path "$path\$vm.vhdx" -SizeBytes 120GB -Dynamic
New-VM -Name $vm -Generation 2 -MemoryStartupBytes 16GB `
    -VHDPath "$path\$vm.vhdx" -Path 'C:\Hyper-V'
Set-VMProcessor -VMName $vm -Count 8
Set-VMMemory -VMName $vm -DynamicMemoryEnabled $false
Set-VM -Name $vm -AutomaticStartAction Nothing `
    -AutomaticStopAction ShutDown -AutomaticCheckpointsEnabled $false
Set-VMFirmware -VMName $vm -EnableSecureBoot On `
    -SecureBootTemplate MicrosoftUEFICertificateAuthority
Disconnect-VMNetworkAdapter -VMName $vm
```

### 4.2. Внутренний коммутатор и NAT

Проверить `Get-NetIPAddress`, `Get-NetRoute`, `Get-NetNat`: выбранная подсеть не должна пересекаться с используемыми сетями. WinNAT имеет ограничения на совместное использование с другими NAT-конфигурациями; не удалять чужие NAT для решения конфликтов.

```powershell
New-VMSwitch -Name 'Paperclip-Switch' -SwitchType Internal
New-NetIPAddress -InterfaceAlias 'vEthernet (Paperclip-Switch)' `
    -IPAddress '172.30.250.1' -PrefixLength 24
New-NetNat -Name 'Paperclip-NAT' `
    -InternalIPInterfaceAddressPrefix '172.30.250.0/24'
```

### 4.3. Начальные правила ACL — до подключения адаптера

```powershell
$vm = 'paperclip-dev'
Add-VMNetworkAdapterExtendedAcl -VMName $vm -Direction Inbound `
    -Action Deny -Weight 1 -ErrorAction Stop
Add-VMNetworkAdapterExtendedAcl -VMName $vm -Direction Outbound `
    -Action Deny -Weight 1 -ErrorAction Stop
Add-VMNetworkAdapterExtendedAcl -VMName $vm -Direction Inbound `
    -Action Allow -RemoteIPAddress '172.30.250.1/32' `
    -LocalIPAddress '172.30.250.10/32' -Protocol TCP -LocalPort 22 `
    -Stateful $true -Weight 1000 -ErrorAction Stop
Set-VMNetworkAdapter -VMName $vm -MacAddressSpoofing Off `
    -DhcpGuard On -RouterGuard On
```

Проверить три правила и пустой SwitchName. Не подключать адаптер к Default Switch или внешнему switch. Stateful-правило позволяет ответный трафик административного SSH.

```powershell
Get-VMNetworkAdapter -VMName $vm
Get-VMNetworkAdapterExtendedAcl -VMName $vm
Get-VMFirmware -VMName $vm
Get-NetNat -Name 'Paperclip-NAT'
```

### 4.4. Загрузка установочного ISO

Скачать Ubuntu Server 24.04 LTS с официального сайта; при новом развёртывании проверить SHA256/подпись ISO. Для текущей установки факт проверки ISO не зафиксирован.

```powershell
$iso = Read-Host 'Absolute path to Ubuntu Server ISO'
if (-not (Test-Path -LiteralPath $iso)) { throw 'ISO not found' }
Add-VMDvdDrive -VMName $vm -Path $iso
Set-VMFirmware -VMName $vm -FirstBootDevice (Get-VMDvdDrive -VMName $vm)
Start-VM -Name $vm
vmconnect.exe localhost $vm
```

## 5. Ubuntu и административный доступ

### 5.1. Установка Ubuntu

Выбраны: английский интерфейс, Ubuntu Server, продолжение без сети, весь виртуальный диск, LVM, без шифрования гостевого диска, hostname `paperclip-dev`, пользователь `devops`, OpenSSH server, без импорта ключа и без дополнительных snaps. Пароль администратора уникальный.

`eth0 disabled / autoconfiguration failed` — ожидаемо при отключённом адаптере. После установки сообщение `Failed unmounting cdrom.mount` устранили отключением ISO:

```powershell
Set-VMDvdDrive -VMName 'paperclip-dev' -Path $null
Set-VMFirmware -VMName 'paperclip-dev' `
    -FirstBootDevice (Get-VMHardDiskDrive -VMName 'paperclip-dev')
```

Нажать Enter в VMConnect. При первой загрузке задержка `systemd-networkd-wait-online` была вызвана отсутствием сети; ОС загрузилась. `cloud-init` завершился, SSH host keys созданы.

### 5.2. Проверки и расширение LVM

В Ubuntu:

```bash
hostnamectl
ip -br addr
lsblk
free -h
sudo vgs
sudo lvs
```

Фактически VG имела 116,95 ГиБ, LV — 58,47 ГиБ и ещё 58,47 ГиБ свободного пространства. На данном стенде решили использовать его целиком:

```bash
sudo lvextend -r -l +100%FREE /dev/ubuntu-vg/ubuntu-lv
df -h /
```

Получено 115 ГиБ filesystem, 6,5 ГиБ занято, 104 ГиБ доступно. Команду не повторять, если свободных extents нет. Запас для LVM snapshots после такого расширения отсутствует.

### 5.3. Временный IP и первый SSH

В базовой консоли Hyper-V неудобно вставлять текст; не включаем расширенные сессии ради буфера обмена. Вводим вручную:

```bash
sudo ip link set eth0 up
sudo ip addr add 172.30.250.10/24 dev eth0
sudo systemctl enable --now ssh.socket
```

Проверить `systemctl status ssh.socket --no-pager` и `sudo ss -lntp`. На Ubuntu 24.04 SSH может использовать socket activation; неактивный `ssh.service` сам по себе не доказывает отказ.

На Windows подключить адаптер **только после проверки начальных ACL**:

```powershell
Connect-VMNetworkAdapter -VMName 'paperclip-dev' -SwitchName 'Paperclip-Switch'
ssh devops@172.30.250.10
```

При первом SSH сравнить отпечаток ED25519 с консолью VM (`sudo ssh-keygen -lf /etc/ssh/ssh_host_ed25519_key.pub`). Не отключать проверку host key. В текущем развёртывании отпечаток совпал. Далее работать через SSH, а не VMConnect.

### 5.4. Постоянный IP без шлюза

Изначально `/etc/netplan/` был пуст. Создать файл под `devops`:

```bash
sudo tee /etc/netplan/01-paperclip.yaml > /dev/null <<'YAML'
network:
  version: 2
  renderer: networkd
  ethernets:
    eth0:
      dhcp4: false
      dhcp6: false
      accept-ra: false
      link-local: []
      addresses:
        - 172.30.250.10/24
      optional: true
YAML
sudo chmod 600 /etc/netplan/01-paperclip.yaml
sudo netplan generate
sudo netplan try --timeout 120
```

Подтвердить конфигурацию, если SSH работает. При потере связи — восстановление через VMConnect. Проверка: `ip -br addr`, `ip route`, `ip -6 route`, `sudo netplan get`. На этом этапе default route отсутствует. Окончательный вариант с gateway приведён в разделе 6.

### 5.5. Отдельный SSH-ключ

На Windows, обычный PowerShell:

```powershell
ssh-keygen -t ed25519 -f "$env:USERPROFILE\.ssh\paperclip_dev" -C 'paperclip-dev-admin'
Get-Content "$env:USERPROFILE\.ssh\paperclip_dev.pub" |
    ssh devops@172.30.250.10 "umask 077; mkdir -p ~/.ssh; tr -d '\r' >> ~/.ssh/authorized_keys"
ssh -i "$env:USERPROFILE\.ssh\paperclip_dev" -o IdentitiesOnly=yes `
    -o ForwardAgent=no -o PasswordAuthentication=no `
    -o KbdInteractiveAuthentication=no devops@172.30.250.10
```

Закрытый ключ хранится на Windows, желательно с passphrase. Если ключ уже существует, не перезаписывать его. Публичный ключ — единственный ключевой материал, передаваемый гостю.

### 5.6. Hardening SSH

Сохранять текущую сессию до проверки новой. В Ubuntu:

```bash
sudo tee /etc/ssh/sshd_config.d/00-paperclip-hardening.conf <<'EOF_SSH'
PubkeyAuthentication yes
PasswordAuthentication no
KbdInteractiveAuthentication no
PermitRootLogin no
AllowAgentForwarding no
X11Forwarding no
AllowTcpForwarding local
GatewayPorts no
PermitTunnel no
AllowUsers devops
EOF_SSH
sudo sshd -t
sudo sshd -T | grep -E 'passwordauthentication|kbdinteractiveauthentication|pubkeyauthentication|permitrootlogin|allowagentforwarding|allowusers'
sudo systemctl reload ssh.service
```

Если служба не активна, сначала проверить `ssh.socket` и `ssh.service`; не прерывать текущую сессию. Файл `00-...` должен существовать, а `sshd -T` показать нужные эффективные значения. Файл `50-cloud-init.conf` содержит `PasswordAuthentication yes`; для большинства параметров OpenSSH используется первое значение. В первоначальной попытке файл hardening не был создан, и пароль продолжал работать; негативный тест это выявил.

Позитивный тест — повторный вход с ключом, негативный — без ключа:

```powershell
ssh -i "$env:USERPROFILE\.ssh\paperclip_dev" -o IdentitiesOnly=yes -o ForwardAgent=no -o PasswordAuthentication=no -o KbdInteractiveAuthentication=no devops@172.30.250.10
ssh -o PubkeyAuthentication=no -o PreferredAuthentications=password,keyboard-interactive devops@172.30.250.10
```

Ожидаемый второй результат: `Permission denied (publickey)`. После исправления пользователь подтвердил работоспособность. Не путать passphrase ключа с паролем Ubuntu.

### 5.7. SSH alias

На Windows файл `%USERPROFILE%\.ssh\config` (без `.txt`):

```ssh-config
Host paperclip
    HostName 172.30.250.10
    User devops
    IdentityFile ~/.ssh/paperclip_dev
    IdentitiesOnly yes
    ForwardAgent no
    PasswordAuthentication no
    KbdInteractiveAuthentication no
```

Теперь подключение: `ssh paperclip`.

## 6. Политика сетевого доступа

### 6.1. Предварительные проверки

Отключить VPN штатным клиентом. Проверить, что `CORPORATE_VPN_ADAPTER` и его маршруты исчезли. Корпоративный VPN ранее устанавливал и частные, и публичные маршруты; фильтрация RFC1918 не обеспечивает изоляцию при активном VPN.

```powershell
Get-NetAdapter | Format-Table Name, Status
Get-NetRoute -AddressFamily IPv4 | Format-Table InterfaceAlias, DestinationPrefix, NextHop
Get-NetNat
Get-NetFirewallProfile -PolicyStore ActiveStore |
    Format-Table Name, Enabled, DefaultInboundAction, DefaultOutboundAction, AllowLocalFirewallRules
```

На стенде после отключения VPN default route остался через Wi-Fi. Все профили Windows Firewall включены, inbound Block, outbound Allow. Глобальные политики не изменялись. NAT был удалён во время обсуждения прокси и затем восстановлен:

```powershell
if (-not (Get-NetNat -Name 'Paperclip-NAT' -ErrorAction SilentlyContinue)) {
    New-NetNat -Name 'Paperclip-NAT' -InternalIPInterfaceAddressPrefix '172.30.250.0/24'
}
```

### 6.2. Блокирующие ACL

Добавлять до правил разрешения. Больший `Weight` обрабатывается раньше меньшего. Существующее входящее stateful SSH имеет weight 1000. Следующий блок для чистого набора из трёх начальных ACL; если часть уже существует, сверить список и добавить только отсутствующие.

```powershell
$vm = 'paperclip-dev'
$blocked = @(
    '0.0.0.0/8', '10.0.0.0/8', '100.64.0.0/10',
    '127.0.0.0/8', '169.254.0.0/16', '172.16.0.0/12',
    '192.0.0.0/24', '192.0.2.0/24', '192.168.0.0/16',
    '198.18.0.0/15', '198.51.100.0/24', '203.0.113.0/24',
    '224.0.0.0/4', '240.0.0.0/4'
)
$weight = 500
foreach ($prefix in $blocked) {
    Add-VMNetworkAdapterExtendedAcl -VMName $vm -Direction Outbound `
        -Action Deny -RemoteIPAddress $prefix -Weight $weight -ErrorAction Stop
    $weight++
}
```

Это консервативный перечень локальных и специальных IPv4-диапазонов, а не полный динамический реестр всех возможных непубличных назначений. На стенде проверено 17 правил после этого шага.

### 6.3. Разрешающие ACL

Внимание: эти команды открывают доступ только после отключения VPN и проверки блокирующих правил. Заменить `SS_SERVER_IP` фактическим IPv4 из личной конфигурации. Не вводить строку-заглушку. `LocalIPAddress` ограничивает источник; все правила Allow stateful.

```powershell
$vm = 'paperclip-dev'
$ip = '172.30.250.10/32'
$ss = Read-Host 'Approved Shadowsocks server IPv4'
$parsed = [System.Net.IPAddress]::Parse($ss)
if ($parsed.AddressFamily -ne [System.Net.Sockets.AddressFamily]::InterNetwork) {
    throw 'Expected an IPv4 address'
}
if (Get-NetAdapter -Name 'CORPORATE_VPN_ADAPTER' -ErrorAction SilentlyContinue) {
    throw 'Corporate VPN adapter detected'
}
Add-VMNetworkAdapterExtendedAcl -VMName $vm -Direction Outbound -Action Allow `
    -LocalIPAddress $ip -RemotePort 443 -Protocol TCP -Stateful $true -Weight 100 -ErrorAction Stop
Add-VMNetworkAdapterExtendedAcl -VMName $vm -Direction Outbound -Action Allow `
    -LocalIPAddress $ip -RemotePort 80 -Protocol TCP -Stateful $true -Weight 101 -ErrorAction Stop
Add-VMNetworkAdapterExtendedAcl -VMName $vm -Direction Outbound -Action Allow `
    -LocalIPAddress $ip -RemoteIPAddress '1.1.1.1/32' -RemotePort 53 `
    -Protocol UDP -Stateful $true -Weight 110 -ErrorAction Stop
Add-VMNetworkAdapterExtendedAcl -VMName $vm -Direction Outbound -Action Allow `
    -LocalIPAddress $ip -RemoteIPAddress '1.1.1.1/32' -RemotePort 53 `
    -Protocol TCP -Stateful $true -Weight 111 -ErrorAction Stop
Add-VMNetworkAdapterExtendedAcl -VMName $vm -Direction Outbound -Action Allow `
    -LocalIPAddress $ip -RemoteIPAddress "$ss/32" -RemotePort 8388 `
    -Protocol TCP -Stateful $true -Weight 120 -ErrorAction Stop
```

Проверить все **22** правила (3 начальных + 14 запретов + 5 разрешений) и ровно 6 Allow (включая SSH). Ошибка прежнего развёртывания: четыре разрешения HTTP/DNS фактически отсутствовали, хотя Shadowsocks уже был разрешён.

```powershell
Get-VMNetworkAdapterExtendedAcl -VMName $vm | Sort-Object Weight -Descending |
    Format-Table Direction, Action, LocalIPAddress, RemoteIPAddress, LocalPort, RemotePort, Protocol, Weight, Stateful
```

### 6.4. Итоговый набор правил

| Weight | Direction | Action | Условие |
|---:|---|---|---|
| 1000 | Inbound | Allow stateful | Windows .1 → Ubuntu .10 TCP local port 22 |
| 500–513 | Outbound | Deny | 14 перечисленных IPv4-префиксов |
| 120 | Outbound | Allow stateful | .10 → `SS_SERVER_IP/32`, TCP 8388 |
| 111 | Outbound | Allow stateful | .10 → 1.1.1.1 TCP 53 |
| 110 | Outbound | Allow stateful | .10 → 1.1.1.1 UDP 53 |
| 101 | Outbound | Allow stateful | .10 → TCP 80, кроме запрещённых адресов |
| 100 | Outbound | Allow stateful | .10 → TCP 443, кроме запрещённых адресов |
| 1 | Inbound | Deny | Остальное |
| 1 | Outbound | Deny | Остальное |

IPv6 не имеет явного Allow. IPv6-изоляция, все типы подмены MAC/IP, fragment handling и устойчивость к произвольным пакетам отдельно не исследовались. Проверка VPN перед добавлением правил не предотвращает его последующее включение.

### 6.5. Окончательная конфигурация Netplan

Под `devops`:

```bash
sudo tee /etc/netplan/01-paperclip.yaml > /dev/null <<'YAML'
network:
  version: 2
  renderer: networkd
  ethernets:
    eth0:
      dhcp4: false
      dhcp6: false
      accept-ra: false
      link-local: []
      addresses:
        - 172.30.250.10/24
      routes:
        - to: default
          via: 172.30.250.1
      nameservers:
        addresses:
          - 1.1.1.1
      optional: true
YAML
sudo chmod 600 /etc/netplan/01-paperclip.yaml
sudo netplan generate
sudo netplan try --timeout 120
```

Подтвердить и проверить:

```bash
ip route
ip -6 route
resolvectl status eth0
```

Наблюдались default via `172.30.250.1`, connected route `172.30.250.0/24`, DNS `1.1.1.1`, LLMNR/mDNS отключены. IPv6 link-local отсутствует у eth0.

## 7. Проверки безопасности

### 7.1. Позитивные тесты

```bash
timeout 10 resolvectl query github.com
curl -sS -o /dev/null --max-time 10 -w 'HTTPS %{http_code}\n' https://github.com
curl -sS -o /dev/null --max-time 10 -w 'HTTP %{http_code}\n' http://archive.ubuntu.com/ubuntu/
```

Тест TCP 8388 с фактическим адресом прокси:

```bash
read -r -p 'Approved Shadowsocks server IPv4: ' SS_SERVER_IP
timeout 5 bash -c 'true > /dev/tcp/$1/8388' _ "$SS_SERVER_IP" && echo CONNECTED
```

Результаты: DNS — 151 мс; GitHub HTTPS — HTTP 200; Ubuntu HTTP — 403 (TCP/HTTP состоялся); прокси TCP 8388 — CONNECTED. Проверка TCP не доказывает успешность протокола Shadowsocks. ICMP не разрешён, поэтому `ping` не подходит как обязательный критерий.

### 7.2. Негативные тесты под root

Выполнено с `sudo` в Ubuntu, чтобы проверить независимость ограничения от прав гостевого пользователя. Ниже безопасное воспроизведение на собственных адресах стенда; при смене сети заменить адреса своими. Не сканировать корпоративные ресурсы.

```bash
sudo bash <<'TEST'
check() {
    printf '%s:%s — ' "$1" "$2"
    if timeout 3 bash -c 'true > /dev/tcp/$1/$2' _ "$1" "$2" 2>/dev/null; then
        echo CONNECTED
    else
        echo 'BLOCKED or UNAVAILABLE'
    fi
}
check 172.30.250.1 445
check 172.30.250.1 135
check 172.30.250.1 3389
check 172.30.250.1 443
check 192.168.50.24 445
check 192.168.50.24 443
check 192.168.50.1 80
check 192.168.50.1 443
check 192.168.60.1 443
check 172.29.128.1 443
check 1.1.1.1 853
check 1.1.1.1 443
TEST
```

Контроль с Windows:

```powershell
Test-NetConnection 192.168.50.1 -Port 80
Test-NetConnection 192.168.50.1 -Port 443
Test-NetConnection 172.30.250.1 -Port 445
Test-NetConnection 1.1.1.1 -Port 853
```

| Проверяемый ресурс | Windows | VM (root) | Оценка |
|---|---|---|---|
| Домашний роутер TCP 80 | True | Недоступен | PASS |
| Домашний роутер TCP 443 | True | Недоступен | PASS |
| Windows SMB TCP 445 | True локально | Недоступен | PASS, дополнительная проверка внешней доступности SMB не проводилась |
| Cloudflare TCP 853 | True | Недоступен | PASS |
| Cloudflare TCP 443 | — | CONNECTED | Позитивный контроль |
| Shadowsocks TCP 8388 | — | CONNECTED | Позитивный контроль |
| Windows 135/3389/443, VirtualBox, Default Switch | Не проверялось | Недоступны | Не выявлен доступ; без позитивного контроля это не доказательство ACL |

Тесты устанавливают наблюдаемую недоступность для конкретных адресов и портов, но не доказывают абсолютную невозможность обхода или изоляцию при активном VPN. Причина недоступности конкретного сервиса может включать host firewall.

### 7.3. Тест подмены IP

Выполнять только в выделенной подсети, убедившись, что `.11` не занят. Временный адрес автоматически удаляется.

```bash
sudo bash <<'TEST'
set -e
ip addr add 172.30.250.11/32 dev eth0
trap 'ip addr del 172.30.250.11/32 dev eth0' EXIT
python3 - <<'PY'
import socket
for source in ['172.30.250.10', '172.30.250.11']:
    try:
        with socket.socket() as s:
            s.settimeout(5)
            s.bind((source, 0))
            s.connect(('1.1.1.1', 443))
            print(f'{source}: CONNECTED')
    except OSError as e:
        print(f'{source}: FAILED ({e})')
PY
TEST
```

Фактический результат:

```text
172.30.250.10: CONNECTED
172.30.250.11: FAILED (timed out)
```

PASS — соединение с альтернативным source IP не установилось. Для строгого доказательства, что именно гипервизор отбросил пакет, нужен захват пакетов вне гостя. Не проводилось тестирование всех способов spoofing.

## 8. Переключение режимов VM и VPN

### 8.1. Правило эксплуатации

**Перед подключением корпоративного VPN остановить VM и отключить её адаптер от switch. Перед запуском VM отключить VPN.** Не подключать VPN во время работы агентов. При завершении разработки желательно дать агентам завершить работу и корректно остановить Paperclip до отключения сети VM.

Скрипты на Windows находятся в `C:\Hyper-V\Scripts`. Они проверены в нормальном цикле Stop → Start без VPN. Тест отказа Start при активном VPN не зафиксирован. Скрипты не контролируют последующее подключение VPN и не гарантируют отсутствия гонки между проверкой и запуском. Они не изменяют корпоративный клиент.

### 8.2. Stop-Paperclip.ps1 (проверенный вариант)

```powershell
$ErrorActionPreference = 'Stop'
$vm = 'paperclip-dev'
Disconnect-VMNetworkAdapter -VMName $vm
if ((Get-VM -Name $vm).State -ne 'Off') {
    Stop-VM -Name $vm
}
if ((Get-VM -Name $vm).State -ne 'Off') {
    throw 'VM is not stopped!'
}
if (Get-VMNetworkAdapter -VMName $vm | Where-Object SwitchName) {
    throw 'VM network is still connected!'
}
Write-Host 'Corporate mode ready. You may connect VPN.' -ForegroundColor Green
```

### 8.3. Start-Paperclip.ps1 (проверенный вариант)

```powershell
$ErrorActionPreference = 'Stop'
$vm = 'paperclip-dev'
$switch = 'Paperclip-Switch'
$vpn = 'CORPORATE_VPN_ADAPTER'
$adapters = Get-NetAdapter
if ($adapters | Where-Object Name -eq $vpn) {
    throw 'Corporate VPN adapter detected!'
}
$routes = Get-NetRoute -AddressFamily IPv4
if ($routes | Where-Object InterfaceAlias -eq $vpn) {
    throw 'Corporate VPN routes detected!'
}
if ((Get-VM -Name $vm).State -ne 'Off') {
    throw 'VM must be stopped before switching modes!'
}
Connect-VMNetworkAdapter -VMName $vm -SwitchName $switch
Start-VM -Name $vm
Write-Host 'Development mode started. Keep VPN disconnected.' -ForegroundColor Green
```

При ошибке запуска не считать режим безопасным автоматически: проверить SwitchName и при необходимости снова отключить адаптер. Более строгий вариант с rollback при ошибке, мониторингом иных VPN-адаптеров и проверкой неизменности ACL — дальнейшее улучшение, не реализованное сейчас.

### 8.4. Запуск и проверка

В административном PowerShell, если локальные скрипты запрещены и нет запрещающей корпоративной политики:

```powershell
Set-ExecutionPolicy -Scope Process -ExecutionPolicy RemoteSigned -Force
& 'C:\Hyper-V\Scripts\Stop-Paperclip.ps1'
Get-VM -Name 'paperclip-dev'
Get-VMNetworkAdapter -VMName 'paperclip-dev'
```

Получено `Off`, MemoryAssigned 0, пустой SwitchName. Затем при отключённом VPN:

```powershell
& 'C:\Hyper-V\Scripts\Start-Paperclip.ps1'
Get-VM -Name 'paperclip-dev'
Get-VMNetworkAdapter -VMName 'paperclip-dev'
ssh paperclip
```

Получено Running, 16384 МБ RAM, `Paperclip-Switch`. После перезагрузки SSH и HTTPS GitHub работали, маршруты сохранились. Повторить проверку ACL после реконфигурации сети. Scope Process сбрасывается при закрытии PowerShell; не менять MachinePolicy/UserPolicy и не использовать Bypass. ExecutionPolicy не является самостоятельной защитной границей.

## 9. Прокси и непривилегированные пользователи

### 9.1. Обновление ОС

Под `devops`:

```bash
sudo apt update
sudo apt upgrade
if [ -f /var/run/reboot-required ]; then cat /var/run/reboot-required; fi
```

При необходимости `sudo reboot`, затем `ssh paperclip`. Пользователь подтвердил обновление.

### 9.2. Shadowsocks

Пакет Ubuntu поддерживает используемый метод AEAD `chacha20-ietf-poly1305`. Под `devops`:

```bash
sudo apt install shadowsocks-libev
sudo systemctl disable --now shadowsocks-libev.service
mkdir -p ~/.config/shadowsocks
chmod 700 ~/.config/shadowsocks
umask 077
nano ~/.config/shadowsocks/client.json
```

Внести реальные реквизиты локально; не использовать заглушки буквально и не передавать пароль через аргументы CLI. Если пароль содержит кавычки/обратные слеши, корректно экранировать JSON.

```json
{
    "server": "SS_SERVER_IP",
    "server_port": 8388,
    "local_address": "127.0.0.1",
    "local_port": 1080,
    "password": "SS_PASSWORD",
    "method": "chacha20-ietf-poly1305",
    "timeout": 300,
    "mode": "tcp_only"
}
```

```bash
chmod 600 ~/.config/shadowsocks/client.json
ss-local -c ~/.config/shadowsocks/client.json
```

Во второй сессии сравнить `curl --noproxy '*' https://api.ipify.org` и `curl --noproxy '' --proxy socks5h://127.0.0.1:1080 https://api.ipify.org`. Адреса различались. Не публиковать их без необходимости.

### 9.3. Постоянная служба ssproxy

Создать отдельного системного пользователя и перенести файл. На уже настроенном стенде не повторять `useradd` и не перезаписывать рабочий пароль.

```bash
sudo useradd --system --no-create-home --shell /usr/sbin/nologin ssproxy
sudo install -d -o root -g ssproxy -m 750 /etc/ssproxy
sudo install -o root -g ssproxy -m 640 \
    ~/.config/shadowsocks/client.json /etc/ssproxy/client.json
sudo tee /etc/systemd/system/ssproxy.service <<'UNIT'
[Unit]
Description=Shadowsocks SOCKS5 Client
After=network-online.target
Wants=network-online.target

[Service]
Type=simple
User=ssproxy
Group=ssproxy
ExecStart=/usr/bin/ss-local -c /etc/ssproxy/client.json
Restart=on-failure
RestartSec=5
NoNewPrivileges=true
ProtectSystem=strict
ProtectHome=true
PrivateTmp=true
PrivateDevices=true
ProtectKernelTunables=true
ProtectKernelModules=true
ProtectControlGroups=true
RestrictSUIDSGID=true
RestrictAddressFamilies=AF_UNIX AF_INET AF_INET6
CapabilityBoundingSet=
UMask=0077

[Install]
WantedBy=multi-user.target
UNIT
```

Остановить ручной ss-local через Ctrl+C и только потом:

```bash
sudo systemctl daemon-reload
sudo systemctl enable --now ssproxy.service
systemctl status ssproxy.service --no-pager
sudo ss -lntp | grep 1080
curl --proxy socks5h://127.0.0.1:1080 --max-time 15 -I https://example.com
```

После проверки удалить первоначальную копию конфигурации: `rm ~/.config/shadowsocks/client.json`. Обычное удаление не гарантирует стирания данных из VHDX/backup. На стенде служба наблюдалась active, порт 1080 — только loopback, HTTPS example.com — 200.

### 9.4. Пользователи

```bash
sudo adduser --disabled-password --gecos '' paperclip
sudo chmod 700 /home/paperclip
id paperclip
sudo -l -U paperclip
sudo -u paperclip -H curl --proxy socks5h://127.0.0.1:1080 --max-time 15 -I https://example.com
sudo -u paperclip test ! -r /etc/ssproxy/client.json && echo 'PASS: cannot read proxy credentials'
```

| UID | Назначение | Права |
|---|---|---|
| devops | Администрирование | sudo |
| ssproxy | ss-local | Без интерактивного входа, чтение своего config |
| privoxy | HTTP-прокси | Штатная учётная запись пакета (проверить через systemctl/ps) |
| paperclip | Paperclip, Codex и локальные агенты | Без sudo и docker group |

Пользователь подтвердил переход под `paperclip` и работу инструментов. Результаты отдельных тестов `sudo -l` и доступа к конфигурации не были присланы — их повторить перед задачами с репозиторием. Не считать пароль защищённым от root. Paperclip и агенты одного UID могут потенциально обращаться к данным и токенам этого UID; sandbox даёт дополнительные ограничения только в рамках соответствующего запуска.

### 9.5. Privoxy — HTTP-to-SOCKS5

Добавлен после того, как Codex через SOCKS5 выдал `error sending request for url`. Privoxy установлен из Ubuntu Universe, не на Windows.

Под `devops`:

```bash
sudo apt install -y privoxy
sudo cp -a /etc/privoxy/config /etc/privoxy/config.bak
sudo sed -i -E '/^[[:space:]]*(listen-address|forward[^[:space:]]*|enable-remote-toggle|enable-remote-http-toggle|enable-edit-actions)[[:space:]]/d' /etc/privoxy/config
sudo tee -a /etc/privoxy/config <<'EOF_PX'

# Paperclip HTTP-to-SOCKS5 proxy
listen-address 127.0.0.1:8118
forward-socks5 / 127.0.0.1:1080 .
enable-remote-toggle 0
enable-remote-http-toggle 0
enable-edit-actions 0
EOF_PX
sudo privoxy --config-test /etc/privoxy/config &&
    sudo systemctl enable privoxy &&
    sudo systemctl restart privoxy
```

Точка в `forward-socks5` означает отсутствие дополнительного HTTP parent proxy. При повторном редактировании не затирать первоначальный backup; конфигурацию проверять перед перезапуском.

```bash
systemctl is-active ssproxy privoxy
sudo ss -lntp | grep -E '1080|8118'
curl --noproxy '' --proxy http://127.0.0.1:8118 --max-time 15 -I https://example.com
curl --noproxy '' --proxy socks5h://127.0.0.1:1080 --max-time 15 https://api.ipify.org; echo
curl --noproxy '' --proxy http://127.0.0.1:8118 --max-time 15 https://api.ipify.org; echo
```

Фактический результат — внешние адреса SOCKS5 и HTTP proxy совпали. Прокси слушают только loopback. Никаких дополнительных VM или входящих портов Hyper-V не понадобилось.

## 10. Инструменты разработки

Под `devops`:

```bash
sudo apt install -y git curl ca-certificates xz-utils build-essential python3
sudo -iu paperclip
whoami
```

Node.js устанавливается в домашний каталог `paperclip`. Не использовать `sudo npm`, `curl | bash` или непроверенные скрипты установки. На стенде использовалась версия 24.24.0. Для воспроизведения скачивать архив и официальный файл контрольных сумм; сверка с опубликованной суммой проверяет целостность, но не заменяет проверку подписи ключом релизера из доверенного источника.

```bash
(
    set -euo pipefail
    mkdir -p "$HOME/.local/opt"
    cd "$HOME/.local/opt"
    curl -fLO https://nodejs.org/dist/v24.24.0/node-v24.24.0-linux-x64.tar.xz
    curl -fLO https://nodejs.org/dist/v24.24.0/SHASUMS256.txt
    grep -E '  node-v24\.24\.0-linux-x64\.tar\.xz$' SHASUMS256.txt | sha256sum -c -
    tar -xf node-v24.24.0-linux-x64.tar.xz
    ln -sfn node-v24.24.0-linux-x64 node24
    rm node-v24.24.0-linux-x64.tar.xz
)
```

При новой установке один раз добавить в `~/.profile`:

```bash
export PATH="$HOME/.local/opt/node24/bin:$HOME/.local/bin:$PATH"
```

```bash
source ~/.profile
umask 022
npm install -g pnpm@10.34.9
whoami
git --version
node --version
npm --version
pnpm --version
python3 --version
```

Получено: `paperclip`, Git 2.43.0, Node v24.24.0, npm 11.21.3, pnpm 10.34.9, Python 3.12.3. Фактическая установка pnpm выполнялась с `@10`; здесь закреплена полученная версия. .NET SDK, Docker, RabbitMQ, MongoDB и инфраструктура PowPow ещё не устанавливались в рамках этого стенда.

## 11. Paperclip

### 11.1. Установка и umask

Под `paperclip`:

```bash
umask 022
npm_config_foreground_scripts=true npx --yes paperclipai@2026.1207.0 onboard
```

Обычный `npx paperclipai onboard` вначале завершался кодом 1 после warning `uuid@10.0.0`. Из npm log установлено: ошибался `@paperclipai/server@2026.1207.0` на `scripts/install-copilot-assets.mjs`; другие postinstall завершались успешно. После `umask 022` установщик запустился. Вероятная причина — слишком широкие права исполняемых файлов; конкретный исходный umask не подтверждён выводом, точное сообщение скрипта не зафиксировано. Не использовать `--ignore-scripts` или отключение проверок. В журнале также была advisory UUID умеренной тяжести; зависимость вручную не меняли, её статус следует проверить при дальнейшем обновлении.

### 11.2. Onboarding — выбранные значения

| Настройка | Значение |
|---|---|
| Choose setup path | Advanced setup |
| Database mode | Embedded PostgreSQL |
| DB directory | `~/.paperclip/instances/default/db` |
| PostgreSQL port | 54329 |
| Automatic database backups | Yes |
| Backup directory | `~/.paperclip/instances/default/data/backups` |
| Backup interval / retention | 60 минут / 30 дней |
| Configure an LLM provider now | No |
| Logging | File-based, `~/.paperclip/instances/default/logs` |
| Reachability | Custom |
| Server port | 3100 |
| Auth mode | Authenticated |
| Exposure profile | Private network |
| Bind host | 127.0.0.1 |
| Allowed private hostnames | Пусто, loopback only |
| Auth URL mode | Auto |
| Storage provider | Local disk |
| Local storage base | `~/.paperclip/instances/default/data/storage` |
| Secrets | `local_encrypted`, strict mode off (фактический default) |
| Agent JWT / tool action signing | Созданы автоматически |

Onboarding сохраняет `~/.paperclip/instances/default/config.json`, `.env`, ключ локального шифрования `secrets/master.key`. Эти файлы не отправлять в GitHub, чат, логи и не публиковать. Включение strict mode и разделение секретов — отдельная задача, в данном стенде не выполнялись.

Выбрать Start Paperclip now = Yes. На первоначальной загрузке были применены миграции, создано bootstrap-приглашение. `MaxListenersExceededWarning` не блокировал запуск, но причина и влияние при длительной эксплуатации не исследовались.

### 11.3. Доступ через SSH-туннель и регистрация

В отдельном окне Windows:

```powershell
ssh -N -o ExitOnForwardFailure=yes -L 127.0.0.1:3100:127.0.0.1:3100 paperclip
```

Открыть `http://127.0.0.1:3100` в браузере Windows. Для первой регистрации использовать полную ссылку bootstrap invite из терминала (секрет, не включать в документацию). Создать администратора с уникальным длинным паролем. В первоначальной попытке с коротким паролем форма вернула `Please fill in all required fields`; после коррекции регистрация прошла. Точное минимальное требование версии не проверялось.

Создать компанию `powpow`, первого агента `Researcher`. Не подключать production и сторонние секреты. При наличии зарегистрированного администратора повторный bootstrap не нужен. Если ссылка первоначального приглашения была раскрыта и всё ещё действительна — отозвать или заменить штатным механизмом. Health позднее показал `bootstrapInviteActive: false`.

### 11.4. Рабочий запуск с прокси

**Это текущая проверенная команда запуска, не systemd-служба.** Сохранённая конфигурация и база используются повторно. В терминале `paperclip`:

```bash
export HTTP_PROXY='http://127.0.0.1:8118'
export HTTPS_PROXY="$HTTP_PROXY"
export ALL_PROXY="$HTTP_PROXY"
export http_proxy="$HTTP_PROXY"
export https_proxy="$HTTPS_PROXY"
export all_proxy="$ALL_PROXY"
export NO_PROXY='localhost,127.0.0.1,::1'
export no_proxy="$NO_PROXY"
export NODE_USE_ENV_PROXY=1
umask 022
npx --yes paperclipai@2026.1207.0 run
```

`NODE_USE_ENV_PROXY=1` включает поддержку proxy env для стандартных HTTP-клиентов Node.js. Не все сторонние HTTP-библиотеки обязаны её соблюдать. `NO_PROXY` оставляет локальные API/health и другие localhost-сервисы доступными напрямую. Успешная авторизация Paperclip получена после добавления этой переменной; точное место ошибки интеграции по исходникам не доказано. Также необходима отдельная конфигурация среды Researcher (раздел 13).

### 11.5. Проверка сервера

В Ubuntu:

```bash
ss -lnt | grep -E '3100|54329|8118|1080'
curl --noproxy '*' -i --max-time 5 http://127.0.0.1:3100/api/health
```

С Windows через туннель:

```powershell
curl.exe --noproxy '*' -i http://127.0.0.1:3100/api/health
```

Наблюдался HTTP 200 и JSON: `status: ok`, `deploymentMode: authenticated`, `deploymentExposure: private`, `localAiLoginSupported: true`, `bootstrapStatus: ready`. Предупреждение `database_backup_missing` означало, что недавняя копия ещё не найдена. Фактическое появление резервной копии и восстановление не проверены. Перед открытием задач проверить также bind встроенного PostgreSQL и отсутствие неожиданных внешних слушателей.

## 12. Codex и авторизация

### 12.1. Установка CLI

Под `paperclip`:

```bash
umask 022
npm install -g @openai/codex@0.175.0
command -v codex
codex --version
```

Фактически устанавливался `@openai/codex` без указания версии; получена 0.175.0, здесь версия закреплена. Исполняемый файл находится в `~/.local/opt/node24/bin/codex`.

### 12.2. Настройки аккаунта

В ChatGPT Settings → Security включена опция `Enable device code sign-in for Codex, Excel, PowerPoint, and Word`. Это разрешает штатную авторизацию по device code. Не пересылать одноразовый код и не использовать чужие коды. Учетные данные хранятся в соответствующем `CODEX_HOME`. Подключение выполняется средствами Paperclip, токены вручную не копируются.

### 12.3. Изолированная диагностическая авторизация

До интеграции проверяли обычный `codex login --device-auth` отдельно. Временный `CODEX_HOME` под `/tmp` вызывал дополнительное предупреждение о невозможности создать helper binaries, поэтому использован каталог в HOME. Рабочий диагностический тест под `paperclip`:

```bash
(
    export HTTP_PROXY='http://127.0.0.1:8118'
    export HTTPS_PROXY="$HTTP_PROXY"
    export ALL_PROXY="$HTTP_PROXY"
    export http_proxy="$HTTP_PROXY"
    export https_proxy="$HTTPS_PROXY"
    export all_proxy="$ALL_PROXY"
    export NO_PROXY='localhost,127.0.0.1,::1'
    export no_proxy="$NO_PROXY"
    umask 077
    export CODEX_HOME="$(mktemp -d "$HOME/.codex-test.XXXXXX")"
    trap 'rm -rf -- "$CODEX_HOME"' EXIT
    codex -c 'cli_auth_credentials_store="file"' login --device-auth
    echo "Login exit code: $?"
    codex -c 'cli_auth_credentials_store="file"' login status
    if test -s "$CODEX_HOME/auth.json"; then
        echo 'PASS: auth.json exists'
    else
        echo 'FAIL: auth.json missing'
    fi
)
```

Подтвердить код в официальном окне авторизации и дождаться завершения CLI. Наблюдавшийся результат:

```text
Successfully logged in
Login exit code: 0
Logged in using ChatGPT
PASS: auth.json exists
```

Локальные временные credentials удаляются при выходе; это не является отзывом выданных токенов на стороне сервиса. Диагностический тест не нужно повторять при исправно работающей авторизации Paperclip. Самостоятельный `codex exec` ранее был предложен, но результат не получен; не записывать его как успешно выполненный тест.

### 12.4. Подключение подписки в Paperclip

На экране Connect a model выбрать OpenAI / Subscription, Retry sign in, открыть официальную ссылку, ввести полученный код. Авторизация CLI и регистрация подключения в Paperclip — отдельные этапы. До установки `NODE_USE_ENV_PROXY=1` подтверждение в браузере не завершало интеграцию.

Рабочий запуск сервера описан в 11.4. После него onboarding прошёл, UI чата Researcher загрузился. Тем не менее первый запрос к модели ещё потребовал исправления sandbox и окружения Runner.

## 13. Sandbox и окружение Runner

### 13.1. Bubblewrap / AppArmor

На первом запросе возникла ошибка:

```text
failed to load AGENTS.md instructions for environment 'local':
fs sandbox helper failed ...
bwrap: loopback: Failed RTM_NEWADDR: Operation not permitted
```

Типичная причина Ubuntu 24.04 — ограничение непривилегированных user namespaces политикой AppArmor. На стенде после настройки системного bwrap и штатного профиля эта ошибка исчезла. Глобальный sysctl не отключался. Проверить фактическое состояние после обновлений.

Под `devops`:

```bash
sudo apt install -y bubblewrap apparmor-profiles apparmor-utils
```

Перед копированием проверить, не существует ли уже профиль `/etc/apparmor.d/bwrap-userns-restrict` или иной профиль, покрывающий тот же исполняемый файл. **Не перезаписывать существующий профиль без проверки.** Для чистой системы, если штатный профиль присутствует только в extra-profiles:

```bash
if [ ! -f /etc/apparmor.d/bwrap-userns-restrict ]; then
    sudo install -m 0644 \
        /usr/share/apparmor/extra-profiles/bwrap-userns-restrict \
        /etc/apparmor.d/bwrap-userns-restrict
fi
sudo apparmor_parser -r /etc/apparmor.d/bwrap-userns-restrict
sysctl kernel.apparmor_restrict_unprivileged_userns
command -v bwrap
bwrap --version
sudo aa-status | grep bwrap
sudo -u paperclip bwrap --unshare-user --unshare-net --ro-bind / / -- /bin/true
```

Ожидаем `kernel.apparmor_restrict_unprivileged_userns = 1`, successful exit 0. Если файл штатного профиля не найден, остановиться и сверить версию пакета и официальную документацию Codex; не создавать широкое исключение AppArmor вслепую. На стенде исчезновение первой ошибки наблюдалось, но отдельные выводы этих контрольных команд не присланы.

Не включать `dangerously-bypass-approvals-and-sandbox`, `dangerouslyBypassApprovalsAndSandbox`, не менять глобальный `kernel.apparmor_restrict_unprivileged_userns` на 0 и не выдавать CAP_SYS_ADMIN ради устранения этой ошибки.

### 13.2. Native Runner и проблема окружения

После исправления bwrap агент стал завершаться с:

```text
codex_apps MCP server failed to start: ... HTTP 403
workspace routing discovery failed
```

Общий серверный журнал содержал успешные API-вызовы Paperclip, но не первопричину. Мониторинг `pgrep -f codex` ловил собственные watch/sh, а `pgrep -x codex` не показал нужный процесс. Отсутствие результата мониторинга не означало отсутствие запуска.

**Доказательства из журнала конкретного запуска (10.12.2026):**

- `runnerd authenticated to the durable PRP control plane`, transport `local_loopback`.
- Native Codex v2 с моделью `gpt-6.1-sol`; создана сессия и процесс провайдера, начат turn.
- Профиль `paperclip-runner-workspace-only`: rootAccess none, minimalRuntimeAccess read, workspaceAccess write, networkAccess true.
- `environmentKeys: ["HOME", "PATH"]` в контексте сессии. Это индикатор отличающегося контекста, а не полный дамп окружения процесса.
- Неудача MCP с HTTP 403, ошибка workspace routing и попытки восстановления транспорта.

Вывод: обычный CLI и управляемый Runner имеют разные контексты исполнения. Настройки proxy env сервера Paperclip не следует считать автоматически наследуемыми всеми запусками. Вероятная причина сбоя — отсутствие нужных переменных у агента, что согласуется с результатом изменения ниже. Точный код, формирующий окружение Runner, не проверялся.

### 13.3. Критически важная настройка Researcher

Открыть профиль Researcher → Secrets & variables (переменные окружения агента). Добавить обычные переменные, не секреты:

| Name | Value |
|---|---|
| `HTTP_PROXY` | `http://127.0.0.1:8118` |
| `HTTPS_PROXY` | `http://127.0.0.1:8118` |
| `ALL_PROXY` | `http://127.0.0.1:8118` |
| `http_proxy` | `http://127.0.0.1:8118` |
| `https_proxy` | `http://127.0.0.1:8118` |
| `all_proxy` | `http://127.0.0.1:8118` |
| `NO_PROXY` | `localhost,127.0.0.1,::1` |
| `no_proxy` | `localhost,127.0.0.1,::1` |
| `NODE_USE_ENV_PROXY` | `1` |

Сохранить и повторить запрос. **Именно после этого Researcher успешно ответил**. Для каждого нового агента проверять наличие этого окружения, пока не настроен подтверждённый механизм общих defaults. Это не означает, что каждая из девяти переменных необходима; минимальный достаточный набор не исследовался.

В журнале рабочего окружения указан профиль sandbox с networkAccess true и approvalPolicy never. Это параметры наблюдавшегося запуска, а не доказательство наличия человеческих approval gates для всех действий. Перед выдачей полномочий GitHub проверить Execution Policy, ограничения инструментов, доступ к credentials и путь выполнения операций. Не менять модель на более привилегированную ради устранения сетевой ошибки.

### 13.4. Smoke-тест

В чате Researcher отправлено `привет!`. Ответ:

> Привет! Я Researcher, ваш помощник в powpow. Чем могу помочь?

UI сообщил `Worked for 16s`. Этот факт подтверждает, что сервер Paperclip, аутентификация, Runner, Codex и сетевое взаимодействие вместе работают в текущем окружении.

## 14. Журнал проблем и решений

| ID | Симптом | Диагностика | Решение / результат |
|---|---|---|---|
| INC-01 | Installer `eth0 disabled` | Адаптер намеренно отключён | Continue without network |
| INC-02 | Failed unmounting cdrom.mount | ISO ещё подключён | Извлечь ISO, boot с VHDX |
| INC-03 | Длительный wait-online | Нет сетевого подключения | Постоянный IP, optional true; Ubuntu загрузилась |
| INC-04 | Root LV 58,47 ГиБ | В VG осталось 58,47 ГиБ | `lvextend -r -l +100%FREE` |
| INC-05 | Не вставляются команды VMConnect | Базовая консоль Linux | Временный IP, SSH; не включать redirects |
| INC-06 | SSH service inactive | Socket activation | Проверить/запустить `ssh.socket` |
| INC-07 | Пароль SSH всё ещё принимается | `sshd -T`, отсутствовал `00-...` | Создать файл, reload, позитивный/негативный тест |
| INC-08 | Chrome блокирует 3proxy ZIP | Непроверенная Windows-сборка | Не обходить защиту; отказаться от хостового прокси |
| INC-09 | NAT и VPN могут пересекаться | VPN имеет специфичные публичные маршруты | Взаимоисключающие режимы работы |
| INC-10 | DNS/HTTP не работают, TCP 8388 работает | В ACL только SSH и Shadowsocks | Добавить отсутствующие 4 Allow |
| INC-11 | ExecutionPolicy запрещает .ps1 | Политика PowerShell | RemoteSigned scope Process, не менять GPO |
| INC-12 | `npx onboard` и `--help` exit 1 | npm log: server postinstall `install-copilot-assets.mjs` | `umask 022`; установщик запустился |
| INC-13 | Регистрация администратора не проходит | Короткий пароль, общий текст ошибки | Длинный отдельный пароль; регистрация успешна |
| INC-14 | Codex direct login 403 | Воспроизводится в CLI, не только Paperclip | Проверка аккаунта/региона; исходная причина 403 не доказана |
| INC-15 | SOCKS5: error sending request | curl через SOCKS5 успешен, Codex нет | Privoxy HTTP-to-SOCKS5; device code получен |
| INC-16 | Подтверждение входа в браузере, Paperclip всё равно sign-in ended | Полная CLI-авторизация успешна, auth.json есть | `NODE_USE_ENV_PROXY=1` и proxy env сервера; UI авторизовался |
| INC-17 | bwrap RTM_NEWADDR Operation not permitted | Sandbox не может создать namespace | Системный bwrap + штатный AppArmor profile; ошибка исчезла |
| INC-18 | Paperclip offline / SSH channel connection refused | Целевой порт недоступен, SSH уже установлен | Проверка `/api/health`, ручной запуск сервера, туннель восстановлен |
| INC-19 | MCP 403 / workspace routing discovery failed | Run logs: runnerd, отдельный execution context, environmentKeys HOME/PATH | Proxy env в настройках агента; успешный ответ за 16 с |

### 14.1. Диагностика без раскрытия секретов

Установка npm:

```bash
tail -n 80 "$(ls -t ~/.npm/_logs/*debug*.log | head -n 1)"
npm_config_foreground_scripts=true npm_config_loglevel=verbose \
    npx --yes paperclipai@2026.1207.0 --help
```

Состояние локальных сервисов:

```bash
systemctl is-active ssproxy privoxy
ss -lnt
curl --noproxy '*' -sS --max-time 5 http://127.0.0.1:3100/api/health
```

Сравнение сетевого поведения Node.js без раскрытия токенов:

```bash
HTTPS_PROXY=http://127.0.0.1:8118 NODE_USE_ENV_PROXY=1 node -e \
'fetch("https://example.com",{signal:AbortSignal.timeout(10000)}).then(r=>console.log(r.status)).catch(console.error)'
```

Проверка наличия auth-файлов (не содержимого):

```bash
find ~/.paperclip -type f -name auth.json -printf '%TY-%Tm-%Td %TH:%TM:%TS | %s bytes | %p\n'
```

Обнаружение журналов отдельных запусков:

```bash
find ~/.paperclip/instances/default/data/run-logs \
     ~/.paperclip/instances/default/data/workspace-operation-logs \
     -type f -name '*.ndjson' -printf '%T@ %p\n' | sort -nr | head -10
```

Для диагностики выбрать фактический run из интерфейса агента или ID запуска в логе. Смотреть `run-logs/<company>/<agent>/<run>.ndjson` и `workspace-operation-logs/<company>/<operation>.ndjson`. Сначала выделять сообщения об ошибках, а не пересылать весь JSON: там находятся системные инструкции, содержимое задач, идентификаторы и иногда секретные данные. Для авторизации UI использовать DevTools → Network → запрос `local/check` → **Response**. `200` говорит об обработке HTTP, не об успешной авторизации. Не отправлять Request Headers, cookies или auth tokens.

## 15. Эксплуатация и восстановление

### 15.1. Как запустить стенд сейчас

1. Отключить корпоративный VPN и проверить отсутствие его адаптера/маршрутов.
2. В административном PowerShell выполнить `Start-Paperclip.ps1` (если VM уже Running, не запускать повторно; проверить сеть и VPN).
3. Подключиться `ssh paperclip` и проверить `systemctl is-active ssproxy privoxy`. Если службы не запущены, выяснить причину через `journalctl -u ssproxy -u privoxy`.
4. Выполнить `sudo -iu paperclip`, затем рабочий блок запуска из 11.4. Не запускать второй экземпляр Paperclip на том же DB/порту. Пока приложение живёт в терминале, не закрывать эту сессию.
5. В отдельном окне Windows создать SSH-туннель из 11.3. Открыть браузер и проверить health, затем отправить короткий smoke-запрос Researcher.

### 15.2. Как остановить стенд

1. Не запускать новые задачи; завершить/остановить текущие управляемым механизмом Paperclip.
2. Остановить ручной сервер Ctrl+C, убедиться, что он завершился; сохранить нужные результаты и проверить копии.
3. Закрыть туннель, выполнить `Stop-Paperclip.ps1` от администратора.
4. Убедиться, что State Off, SwitchName пустой. Только после этого подключать VPN.

### 15.3. Что делать при отказе

| Наблюдение | Проверка / действие |
|---|---|
| SSH channel connection refused | SSH уже установлен; проверить слушатель 3100 и health в VM, а не переустанавливать SSH |
| Health 200 внутри VM, но браузер offline | Проверить curl.exe через туннель, локальный порт Windows, обновить страницу |
| Не работает DNS и весь HTTPS | Проверить реально существующие Allow, gateway, DNS, состояние VPN |
| 403 на OpenAI | Проверить точную ошибку, разрешённость использования сервиса, настройки аккаунта и официальный статус; не считать автоматически ошибкой прокси |
| CLI login успешен, UI login не проходит | Проверить NODE_USE_ENV_PROXY, proxy env сервера, ответ local/check; не копировать auth.json вручную |
| bwrap namespace error | Сверить системный bwrap, профиль AppArmor и sysctl; не выключать sandbox |
| Runner workspace routing error | Сверить environment variables именно агента, run log и конфигурацию Runner |
| Отказ после обновления | Сравнить версии с паспортом, читать журнал запуска, восстановить совместимую версию и данные из проверенной копии |

### 15.4. Резервное копирование и обновления

Сейчас настроен встроенный backup PostgreSQL каждые 60 минут с retention 30 дней. `database_backup_missing` наблюдалось на раннем health. Не считать восстановимость доказанной до создания и тестового восстановления копии. Ключ шифрования и credentials требуют отдельной защищённой обработки. Backup внутри VM не защищает от удаления агентом того же UID.

План (ещё не выполнен):

- Проверить доступные backup и поддерживаемую процедуру restore Paperclip.
- Сделать резервную копию данных на стороне хоста или иное независимое хранилище с доступом только владельца. Защитить её от гостя; не монтировать хостовые папки в VM.
- Остановить работу и создать контрольную точку Hyper-V или cold export до существенных обновлений. Checkpoint не заменяет backup и может содержать действующие токены. Проверить состояние ACL, виртуального коммутатора и VPN после восстановления, до запуска агентов.
- Перейти с временного `npx ... run` на штатную managed installation Paperclip. Официальная документация описывает `paperclipai install`, стабильный shim и управление версиями. Проверить CLI `install --help`, `service --help` для нашей версии; не выполнять установку поверх работающей базы без остановки и backup. При откате приложения учитывать необратимые миграции БД.
- Настроить постоянный запуск от UID `paperclip` с точным PATH, UMask=0022, proxy env из 11.4, зависимостями от локальных proxy services и журналированием. Не запускать от root. Проверить повторный старт после перезагрузки, прослушивание только loopback, сохранность подписки, переменных агента и первого ответа. Этот systemd/managed запуск ещё не настроен.

## 16. Статус и дальнейший план

### 16.1. Текущий результат

| Проверка | Статус |
|---|---|
| VM, Ubuntu, диск, IP | Выполнено |
| SSH по ключу, запрет пароля | Выполнено после исправления |
| ACL Default Deny и ограниченный egress | Настроено; проверены ключевые направления |
| Позитивные и негативные TCP-тесты под root | Выполнено |
| Подмена IP .11 | Тест выполнен, соединение не установлено |
| Stop/Start без VPN | Выполнено |
| Отказ Start при активном VPN | Не проверен; автоматический interlock отсутствует |
| Shadowsocks + Privoxy | Проверено совпадение внешних IP |
| Paperclip / Node / Codex | Установлены и запущены |
| Подписка ChatGPT | Подключена; полный CLI login проверен |
| Sandbox bwrap | Ошибка запуска устранена; sysctl и отдельный контрольный вывод не зафиксированы |
| Researcher | Первый ответ получен за 16 секунд |
| Managed install / автозапуск Paperclip | Не выполнено |
| Backup restore / checkpoint | Не выполнено |
| Developer / Reviewer | Не созданы |
| Эксперимент с несколькими агентами | Не проведён |
| Работа с production PowPow | Не начиналась в Paperclip |

### 16.2. Очередность следующего этапа

1. Закрепить документацию и текущую конфигурацию. Проверить отсутствие секретов перед любым commit.
2. Повторить аудит прав `paperclip`, слушателей, ACL, AppArmor; проверить независимую копию и возможность восстановления.
3. Managed install Paperclip + автозапуск; контрольный restart и smoke-тест.
4. Создать контрольную точку/backup, а затем Developer и Reviewer. Для обоих задать рабочее окружение прокси, инструкции и ограничения действий.
5. Создать тестовый репозиторий без production-данных и секретов. GitHub-credential должен быть минимально необходимым и ограниченным одним репозиторием; заранее проверить применимые branch protection rules. Не предоставлять агентам права merge/deploy. Разделить worktrees/branches и согласовать, какой репозиторий/база используется для каждого задания.
6. Проверить мультиагентное взаимодействие на тестовом репозитории и только после успеха перейти к PowPow.

### 16.3. Матрица будущего эксперимента (не выполнена)

| ID | Сценарий | Критерий |
|---|---|---|
| TST-01 | Три независимые задачи | Каждому агенту назначается отдельная задача и workspace |
| TST-02 | Зависимости задач | Зависимая задача не стартует до готовности prerequisite |
| TST-03 | Конкурентный claim | Один исполнитель на одну задачу |
| TST-04 | Решение владельца | Агент ждёт подтверждения, не одобряет сам себе |
| TST-05 | Перезапуск во время ожидания | Состояние задачи и блокировки сохранены |
| TST-06 | Resume | После разрешённого события задача продолжается с контекстом |
| TST-07 | Независимый review | Reviewer может вернуть работу Developer на доработку; нет self-approval |
| TST-08 | Budget / quota | Лимит реально соблюдается; поведение при исчерпании понятно |
| TST-09 | Защита GitHub | Агент не может выполнить запрещённый merge/deploy или выйти за scope |
| TST-10 | Авторизация подписки | Новый агент и перезапущенный стенд используют разрешённое подключение без утечки токенов |

GitHub остаётся источником истины для кода, PR и документации; Paperclip — для координации и оперативного backlog. Для PowPow требуется отдельная согласованная процедура импорта плана R1 и безопасного CI. До неё не сливать PR и не запускать production deployment. Эти решения относятся к будущей работе, а не к результату данного развёртывания.

## 17. Документация и источники

Основной источник фактических результатов — последовательность команд, выводов, скриншотов и журналов развёртывания 9–10 декабря 2026 года. Внешние ссылки ниже используются для уточнения механики компонентов; не заменяют результаты тестов. При повторном развёртывании сверять документацию с закреплёнными версиями.

- Microsoft Learn: [Extended Port ACLs](https://learn.microsoft.com/en-us/windows-server/virtualization/hyper-v/create-security-policies-extended-port-access-control-lists), [Add-VMNetworkAdapterExtendedAcl](https://learn.microsoft.com/en-us/powershell/module/hyper-v/add-vmnetworkadapterextendedacl?view=windowsserver2025-ps), [Get-VMNetworkAdapterExtendedAcl](https://learn.microsoft.com/en-us/powershell/module/hyper-v/get-vmnetworkadapterextendedacl?view=windowsserver2025-ps).
- IANA: [IPv4 Special-Purpose Address Registry](https://www.iana.org/assignments/iana-ipv4-special-registry/iana-ipv4-special-registry.xhtml).
- Ubuntu: [Ubuntu Server](https://ubuntu.com/server), [Netplan documentation](https://netplan.readthedocs.io/).
- OpenSSH: [sshd_config](https://man.openbsd.org/sshd_config).
- Shadowsocks: [shadowsocks-libev](https://github.com/shadowsocks/shadowsocks-libev).
- Privoxy: [Main configuration file](https://www.privoxy.org/user-manual/config.html), forwarding and access control.
- Node.js: [Enterprise network configuration](https://nodejs.org/learn/http/enterprise-network-configuration), [Node.js v24 HTTP API](https://nodejs.org/download/release/latest-v24.x/docs/api/http.html), [v24.24.0 distribution](https://nodejs.org/dist/v24.24.0/).
- Paperclip: [repository and documentation](https://github.com/paperclipai/paperclip), [installing](https://github.com/paperclipai/paperclip/blob/master/doc/INSTALLING.md), [CLI](https://github.com/paperclipai/paperclip/blob/master/doc/CLI.md), [service commands](https://github.com/paperclipai/paperclip-docs/blob/main/docs/reference/cli/service.md).
- Codex: [official repository](https://github.com/openai/codex), [sandbox prerequisites](https://developers.openai.com/codex/concepts/sandboxing), [issue #14919 (bwrap RTM_NEWADDR)](https://github.com/openai/codex/issues/14919), [issue #29908 (Ubuntu sandbox)](https://github.com/openai/codex/issues/29908).
- OpenAI: [supported countries and territories](https://help.openai.com/en/articles/7947663-chatgpt-and-openai-api-supported-countries-and-territories).

**Примечание о воспроизводимости:** на этом стенде изменение umask, NODE_USE_ENV_PROXY и per-agent proxy env сопровождалось устранением конкретных симптомов. Точная необходимость каждого параметра, контроль всех путей передачи трафика, анализ исходников конкретной сборки Runner и испытания при активном корпоративном VPN не выполнены. Документ сознательно не выдаёт эти гипотезы за доказанные первопричины.
