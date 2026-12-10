# ADR-004 — управляемая инфраструктура, безопасность, выпуск и наблюдаемость

**Статус:** принят концептуально, V3/V4/V6 открыты.  
**Дата:** 2026-12-10.

## Контекст

Публичный репозиторий, ограниченный бюджет, независимость от VM, отсутствие публичного прикладного API в R1. Текущий CI публикует latest и на PR, и на master; секреты не должны попадать в образы. Нужна наблюдаемость полезных функций, а не только процессов.

## Альтернативы

Базовая защита vs многоуровневая vs отдельные доверенные узлы: выбрана многоуровневая. GitHub Secrets с передачей прикладных ключей vs Lockbox bootstrap vs SDK Lockbox во всех приложениях: выбран bootstrap. Ручной deploy vs автоматизированный с ручным решением vs автоматический на каждый merge: выбран управляемый автоматизированный. Локальные логи vs управляемая наблюдаемость vs собственный стек: выбрана управляемая.

## Решение

VM Yandex Cloud + Docker Compose, Security Groups, host firewall и ограниченный SSH; R1 no public application ports. TLS, Atlas IP allowlist, минимальные role/credential scopes; Worker не читает пользователей, Host не читает RAW, research RO. Администрирование/миграции отдельно. Контейнеры non-root где возможно, без privileged/socket, минимум capabilities, bounded resources. Metadata VM недоступны контейнерам, проверить обходы. VM доверенная, при компрометации все доступные ей секреты под угрозой. Независимые копии защищены от runtime/admin основного контура.

Lockbox хранит секреты; bootstrap по временной VM IAM identity, отдельные read-only tmpfs files, ротация/рестарт, новый запуск fail-closed. Независимый encrypted recovery. GitHub Actions OIDC federation с Yandex IAM — проверить доступность/условия, trust только approved release context, minimal permissions. Deploy права косвенно дают доступ к runtime, поэтому нельзя считать CI полностью непривилегированным.

CI PR build/test/scan без prod credentials и публикации prod артефактов. Отдельный release, версия приложения/схемы/алгоритма, immutable digest, ручное утверждение production, автоматизированный deploy + smoke + rollback при совместимости данных. Cloud-init/CLI/Compose, внешняя config, isolated local/CI/staging/research и test bot. Перед merge устранить/безопасно обойти существующий latest workflow.

OpenTelemetry + управляемый Monium (кандидат, проверить), Atlas Monitoring, независимый Healthchecks.io (кандидат) и email для критических оповещений. Метрики инфраструктуры/продуктовых функций/backup/cost, low cardinality; структурированные логи 30 дней, correlation, без лишних PII. Alert grouping, stale telemetry и recovery. Не разворачивать Prometheus/Grafana/Loki/Alertmanager самостоятельно без необходимости. Внешняя функциональная проверка для цели 99% отличается от heartbeat.

## Последствия

Зависимость от управляемых сервисов уменьшает локальную эксплуатацию, но не исключает сбои и lock-in; стандартизированные порты и export/deploy позволяют пересмотр. Проверить тарифы, сервисы, реальную RAM, IAM/federation, границы сети, безопасный CI, восстановление и юридические обязанности до R1. R2 требует отдельной проверки публичного API и offline privacy. Никаких изменений облака этим ADR.

**Трассировка:** SEC, INF, REL, DATA-06–13, COST; [архитектура](../05-architecture.md).
