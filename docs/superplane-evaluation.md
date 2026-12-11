# SuperPlane — документарное исследование для PowPow

Дата: 11 декабря 2026 г. Статус: предварительная оценка, практические испытания не проводились. База сравнения — [испытания Paperclip](paperclip-functional-tests.md). Цель — выбор среды для 69 связанных задач R1, а не только автоматизация отдельных PR.

## 1. Версия и модель развёртывания

Открытый движок Apache 2.0, бесплатная Community edition при полном self-hosting. Актуальная инструкция single VM от 10 декабря указывает v1.1.1, Fleet Manager v0.2.0 и Runner v0.3.0. Kubernetes-вариант официально Enterprise. Релиз 1.1 отдельно подтверждает BYOS ChatGPT для self-hosted. Облачные тарифы на hosted machines не следует переносить на Community self-hosting: владелец оплачивает свою инфраструктуру и модель. Практическую доступность BYOS без облачного аккаунта SuperPlane проверить.

Источники: [репозиторий](https://github.com/superplanehq/superplane), [релиз 1.1](https://superplane.com/blog/superplane-1-1-your-workflow/), [single VM](https://docs.superplane.com/self-hosting/single-vm/), [billing](https://docs.superplane.com/billing/overview/), [pricing](https://superplane.com/pricing/).

## 2. Архитектура

Workspace/Factory содержит задачи и стадии, Automation выполняет конкретную работу, Intake создаёт задачи из событий, Task хранит контекст, артефакты и ссылки на PR. Backend PostgreSQL/RabbitMQ, API/UI и workers; Fleet Manager создаёт runner containers посредством Docker socket. Каждая Automation получает свежий sandbox; несколько Prompt steps внутри одной Automation продолжают одну агентную сессию. Для независимого Developer/Reviewer нужны отдельные automation runs. Настройки репозиториев, setup, MCP, Skills общие для workspace, индивидуальные prompts и модель/уровень thinking могут задаваться на Automation. Разделение прав и точный checkout проверять отдельно.

Источники: [Agents](https://docs.superplane.com/concepts/agents/), [Tasks](https://docs.superplane.com/concepts/tasks/), [Automations](https://docs.superplane.com/concepts/automations/), [Steps](https://docs.superplane.com/automations/steps/), [self-hosting](https://docs.superplane.com/operate/self-hosting/).

## 3. Оркестрация одной задачи

Stage auto_advance позволяет продвигать задачу после успеха автоматизаций. По умолчанию Implement auto-advance включён, Verify выключен. PR-update automations не задерживают auto-advance; для обязательной проверки следует оставить Verify с явным управлением переходом. Документированы CLI superplane task move --next / --previous / --stage и MCP move_task. Переход немедленный; нельзя вызывать его до выполнения обязательных проверок. Core содержит If, Loop, Approval и другие узлы. Не доказано, что все узлы доступны через новый Workspace as Code v2. Проектируем условный цикл с отдельными реализацией и ревью, результатом проверки в структурированном виде, ограничением числа попыток, явным отказом при неизвестном результате; проверяем, что движение осуществляется детерминированным шагом, не агентом. Completion boundary настраивается: готовность к review, approval, merge либо другой результат. Человеческий merge сохраняем.

Источники: [Stages](https://docs.superplane.com/workspaces/stages/), [Core](https://docs.superplane.com/components/core/), [Done automation](https://docs.superplane.com/fundamentals/automation-done/), [Agent tools](https://docs.superplane.com/integrations/agent-tools/).

## 4. Межзадачный DAG — главное неизвестное

В изученном интерфейсе create_task поля title, description, origin; get_task возвращает состояние, стадию, PR и head_sha. Аналога blockedByIssueIds не найдено. Это не доказательство отсутствия механизма во всех API или исходниках. Граф стадий одной задачи не равнозначен графу самостоятельных задач.

Варианты:
- A: штатные зависимости SuperPlane — не подтверждены.
- B: GitHub Issue dependencies как источник графа, детерминированная Automation для проверки готовности и продвижения в Implement, событие завершения либо периодическая сверка. Это проектируемое расширение, не штатная функция. Нужны AND-зависимости, проверка успешного завершения/точного SHA (закрытие issue само по себе недостаточно), защита от гонок/двойного старта, обработка повторного открытия и отказов, ограничение конкурентности. Не допускать запуска coding agent до готовности.
- C: одна общая Automation с графом стадий — не эквивалент 69 независимо управляемым задачам, сложность переноса графа и восстановления требует отдельного анализа.

Предпочтительно B, если реализуется небольшой переиспользуемой процедурой без собственной полноценной системы планирования. Код между свежими sandbox: проверенный SHA в Git, явное получение результата и проверка ancestry, либо последовательный merge в лабораторную интеграционную ветку. Локальная передача коммитов как в Paperclip не подтверждена. При сравнении фиксировать отличие в критерии Done и числе ручных merge. Не предполагать, что задача получает предыдущий локальный диск.

Источники: [Agent tools](https://docs.superplane.com/integrations/agent-tools/), [Repositories](https://docs.superplane.com/agent-environment/repositories/), [GitHub dependencies](https://docs.github.com/en/issues/tracking-your-work-with-issues/using-issues/creating-issue-dependencies).

## 5. GitHub и сеть

Self-hosted создаёт собственное GitHub App, хранит ID/key/webhook secret; не использует облачное приложение SuperPlane. Установка только на отдельный лабораторный репозиторий. Документированы широкие permissions Actions, Checks, statuses, Contents, Deployments, Issues, PR, Webhooks read/write и Organization administration/Members read. Не выдавать доступ к реальному PowPow. Точный scope runtime token, его обновление, доступность credentials из sandbox и возможность урезать permissions проверить. При ручном подключении собственного App документация требует GitHub OAuth App для привязки аккаунтов. Не путать App для операций и OAuth для входа.

Штатный single-VM installer рассчитан на публичный DNS, HTTPS, inbound 80/443; webhook /api/v1/github/app/webhook. Для нашего стенда публичный входящий доступ неприемлем как исходное допущение. Не открывать порты и не применять публичный tunnel автоматически. Outbound GitHub, registries, Codex через прокси. Документированы старый local demo и локальный development mode (localhost:8000, Docker Fleet Manager), но пригодность этих вариантов для актуальной Community + BYOS + GitHub не подтверждена. Предпочтительно изучить release Compose и возможность private HTTPS/SSH tunnel без входящих webhooks; для intake можно использовать schedule, CLI или API. Полностью локальная работа встроенного GitHub App без webhook не доказана.

Штатный intake создаёт Backlog из новых Issues, при настройке может импортировать до 3 последних открытых элементов. Для 69 уже созданных задач нужен отдельный массовый импорт. create_task с origin дедуплицирует незакрытые задачи; для закрытых и повторного импорта всего R1 требуется собственная проверка стабильных идентификаторов.

Источники: [installation GitHub App](https://docs.superplane.com/self-hosting/github-app/), [intakes](https://docs.superplane.com/guides/intake-sources/), [developer setup](https://github.com/superplanehq/superplane/blob/main/CONTRIBUTING.md), [single VM](https://docs.superplane.com/self-hosting/single-vm/).

## 6. Ресурсы и безопасность

Официальный расчёт на concurrent runner: 2 vCPU / 8 GB RAM / 30 GB disk; три — 6 / 24 / 90, плюс core. Default max=5, warm=1; для минимального smoke max=1, warm=0 или 1. Для сравнимой тройной параллельности ориентир VM 8 vCPU, 32 GB RAM, диск от 120 GB, оценка исследователя, не официальная норма. На существующей VM Paperclip с 16 GB не разворачивать одновременно три runner по этому расчёту. Fleet Manager имеет доступ к Docker socket, фактически привилегированный управляющий компонент. Runner не должен получать socket, host mounts с секретами или доступ к production. Отдельная VM, отсутствие production credentials, ограничение egress/ACL, проверка sandbox. Backup и промышленное усиление после выбора.

## 7. Workspace as Code

v2 kind Factory, .superplane/main.yml, отдельные .superplane/automations/*.yml; CLI export/plan/apply. Автоматический GitHub push sync пока заявлен как будущая функция. Проверять, что версии конфигурации и выполняемого workflow воспроизводимы. Не предполагать автоматический apply после коммита.

Источник: [Workspace as Code](https://docs.superplane.com/workspaces/workspace-as-code/).

## 8. План испытаний и критерии решения

| ID | Проверка | Успех |
| --- | --- | --- |
| SP0 | Документарный preflight release Compose, private networking, BYOS | Понятный способ запуска без публичного ingress и обязательных облачных услуг |
| SP1 | Минимальная отдельная VM, один runner | Health, login, Codex по подписке, Python/Git smoke; доступ только лаборатории |
| SP2 | Две отдельные Automation, реализация и ревью | Точный проверяемый SHA, независимая сессия, human gate |
| SP3 | Отрицательное ревью | Автоматическая доработка того же Task, повторная проверка, ограничение попыток, без ручной смены assignee |
| SP4 | Минимальный fork/join A → B,C → D | Запуски только после готовности; параллельность; передача проверенных результатов; отсутствие дублирования |
| SP5 | Повтор benchmark F5.7 | 6 задач, 7 зависимостей, фиксированная база 8aed123, эквивалент требований, итоговая проверка, отчёт ручных операций |
| SP6 | Intake, конфигурация как код, восстановление | Идемпотентность, export/plan/apply, контроль отказов в проверенном объёме |

Stop/go: если SP0/SP1 требуют неприемлемого внешнего доступа либо расходов, не расширять стенд. Если SP4 требует собственного полноценного оркестратора, SuperPlane не проходит критерий простоты межзадачного DAG; оценить Orbi/ProPR/Symphony прежде чем инвестировать в SP5. В сравнении разделить декларативную конфигурацию, детерминированный пользовательский код, инструкции LLM и ручные действия. Не приписывать заявленным функциям статус PASS до эксперимента.

Итог: перспективен для управления жизненным циклом отдельного изменения, сильная архитектурная альтернатива Paperclip; межзадачный DAG и локальный сетевой режим остаются ключевыми блокерами выбора. Это документарное исследование по официальным источникам на указанную дату; исходный код конкретного release и исполнение не проверены.

## 9. SP0.1 — инспекция фактического архива v1.1.1

Владелец предоставил superplane-single-host.tar.gz. Статически прочитаны docker-compose.yml, install.sh и Caddyfile, без исполнения и установки. Compose подтверждает app v1.1.1, postgres:17.5, rabbitmq:3.8.17-management-alpine, caddy:2, fleet-manager:v0.2.0-docker, prepare-volumes busybox:1.36; installer задаёт runner v0.3.0. Образы и их происхождение независимо не верифицированы.

В install.sh имеется штатная специальная ветка localhost/127.0.0.1: Caddy tls internal, reverse_proxy app:8000. SUPERPLANE_CONFIG_ONLY=yes завершает работу после генерации конфигурации и секретов, до проверки Docker, портов, скачивания образов и запуска. SUPERPLANE_RUNNER_MAX_CAPACITY=1 и SUPERPLANE_RUNNER_WARM_CAPACITY=0 допустимы по проверкам скрипта. Это устраняет необходимость публичного DNS и ACME для локального smoke, но не доказывает полноценную работу GitHub App или BYOS.

Публикация портов в оригинальном Compose только у Caddy (80:80 и 443:443, без ограничения адреса). Для лаборатории заменить на 127.0.0.1:80:80 и 127.0.0.1:443:443 до старта Docker; доступ браузера через SSH forwarding, доверие к локальному CA Caddy проверять отдельно. BASE_URL и WEBHOOKS_BASE_URL генерируются https://localhost, Fleet Manager superplaneUrl и docker.runnerApiUrl — http://app:8000, сеть superplane_default. Fleet Manager имеет Docker socket, Runner подключается к той же сети, где находятся DB/RabbitMQ: отсутствие опубликованных портов не доказывает изоляцию Runner от внутренних сервисов. OWNER_SETUP_ENABLED=yes, BLOCK_SIGNUP=yes, ENABLE_PASSWORD_LOGIN=yes, billing отключён, beacon включён по умолчанию (предлагается SUPERPLANE_BEACON_ENABLED=no для лаборатории; фактическое поведение не проверено).

На отдельной VM сначала подготовить Docker и исходящий proxy; proxy хоста на loopback недоступен из обычного контейнера по тому же адресу. Нужен отдельно проверенный путь исходящего трафика для Docker daemon, app и динамических Runner. В архиве не найдено готовой конфигурации передачи proxy в Runner. Не открывать внешний ingress и не устанавливать Fleet Manager на существующий Paperclip-стенд. SP0.1 завершён статической инспекцией; SP0.2, локальный запуск, подключение GitHub без публичного webhook, авторизация Codex и фактическая изоляция остаются непроверенными.
