# ENG-01: проверочный CI без публикации

## Решение и границы

Реализация части ADR-004: `.github/workflows/docker-ci.yml` оставлен только проверочным. JSON внутри файла `.yml` — допустимый YAML; стандартная библиотека Python проверяет структуру без установки YAML-парсера. Release/deploy workflow отсутствует намеренно: его реализация и production approval относятся к следующим задачам. На PR (включая fork), push в master и workflow_dispatch выполняются одинаковые непривилегированные шаги. Нет pull_request_target, workflow_run, environment, secrets, registry login, push образов, OIDC, upload артефактов и production endpoint. Единственное разрешение GITHUB_TOKEN — contents: read; checkout не сохраняет credentials. Runner — одноразовый GitHub-hosted ubuntu-24.04, timeout 30 минут. Администратор должен отдельно не выдавать production-доступ проверочному runner и не подменять его self-hosted средой.

Checkout закреплён SHA (v4.2.2); SDK, runtime и Trivy — digest публичных образов. Digest получены 2026-12-11 анонимными запросами manifest API MCR/Docker Hub, без credentials. Удалено непредсказуемое apt-get upgrade из Dockerfile бота. Бизнес-код и версия целевой платформы не изменены.

`.dockerignore` допускает только solution, исходники четырёх приложений/библиотек и settings.json; затем исключает secrets*.json, .env, ключи, NuGet credentials и bin/obj. Реальный secrets.json не передаётся в Docker context. Для существующих csproj используются пустые `{}` внутри одноразовой проверки и сборочного слоя, без production значений. Скрипт отказывается работать при существующем корневом secrets.json. Приложения и интеграционные тесты не запускаются.

## Проверки и реакция на ошибки

1. Offline policy: `PYTHONDONTWRITEBYTECODE=1 python3 -m unittest discover -s scripts/ci -p 'test_*.py' -v`.
2. `bash -n scripts/ci/verify.sh` и `git diff --check`.
3. Только в чистом одноразовом checkout с Docker и без credentials: `bash scripts/ci/verify.sh`. Не использовать рабочие секреты или Docker login. Нужен исходящий доступ к публичным registry, NuGet и базе уязвимостей Trivy.

Скрипт сканирует исходники на секреты/уязвимости, собирает оба приложения и запускает UnitTests, затем сканирует сформированные NuGet lock-файлы. NUnit3TestAdapter добавлен явно, чтобы тесты обнаруживались. Для проверки legacy netcoreapp3.1 в SDK 6 явно задан DOTNET_ROLL_FORWARD=Major; это не подтверждает совместимость реального runtime. Далее оба Dockerfile собираются в локальные теги powpow-check и сканируются через временный tar, без передачи Docker socket сканеру. Архив удаляется, загрузки артефактов нет. HIGH/CRITICAL или сбой сканера/БД останавливают процесс; continue-on-error и исключений CVE нет. При находках требуется оценить критичность и применимость отдельно, а не ослаблять gate автоматически.

## Evidence первой волны

- Исходный HEAD и origin/master: `0ee08811d0d7fdda70f513906177a003335948e2`; `git merge-base --is-ancestor 80c09a6 HEAD` завершился с кодом 0.
- 6 offline-тестов проходят: структура triggers/permissions/steps, одинаковая непривилегированная конфигурация PR/fork/master/manual, фиксация образов, контекст, команды сборки/сканирования через подставной Docker, остановка при ошибке сканера. Это статическая проверка конфигурации и команд, не запуск событий GitHub.
- `bash -n` и `git diff --check` проходят.
- В выделенной среде отсутствуют Docker, dotnet и actionlint. Реальные сборки, C# тесты, vulnerability/secret scan, проверка context движком Docker и GitHub Actions **не выполнялись**. Подставной Docker не доказывает успешность этих операций.
- .NET Core 3.1 и .NET 6 устарели. Восстановление NuGet, совместимость SDK/runtime и Docker publish --no-restore с RID требуют реального прогона; старые зависимости могут блокировать gate по HIGH/CRITICAL. Это не основание объявлять CI зелёным или обновлять платформу в ENG-01.
- Транзитивные lock-файлы генерируются при проверке, но не зафиксированы: полная воспроизводимость NuGet пока не обеспечена. Runner и база CVE обновляются; digest фиксирует инструмент, но не его внешние данные. Полная миграция платформы/lock baseline остаётся за пределами этого изменения.

## Безопасная передача владельцу

Результат первой волны — только локальный коммит в назначенной ветке. Push, PR, merge, release и deployment не выполняются. При последующем разрешённом переносе сначала проверить именно новую конфигурацию offline; не запускать старый workflow из master через dispatch/re-run. До создания PR владелец должен обеспечить отсутствие запуска старой публикующей конфигурации (например, временно отключить старый workflow средствами GitHub); это внешнее действие здесь не выполнялось. Реальный безопасный CI и финальная приёмка владельца остаются отдельной проверкой. Секреты registry не нужны для нового workflow.

Трассировка: SEC-27–30, INF-09/16 — изоляция; SEC-07/14/31/34 — fail-closed scan; SEC-09 — контекст без секретов; SEC-33 — SHA/digest с указанными ограничениями NuGet; INF-17 — build/unit steps, реальный прогон не подтверждён; SEC-35 — публикация исключена, будущий контролируемый release не реализован.
