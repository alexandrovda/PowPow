# ADR-006 — поддерживаемая .NET-платформа R1

**Статус:** выбор ENG-02 подготовлен для приёмки владельцем; реализация ENG-04 и V6 не подтверждены.  
**Дата проверки:** 2026-12-11 UTC.  
**Трассировка:** POW-45 / ENG-02, SEC-07, SEC-33; Q-12 уточняется этим решением.

## Контекст и решение

Выбрана **.NET 10 LTS**, TFM `net10.0` для всех шести проектов, SDK линии 10.0 и runtime 10.0. На дату проверки официальный metadata сообщает SDK **10.0.405**, runtime **10.0.16**, окончание поддержки **2028-11-14**. Это исходные версии для ENG-04, а не бессрочная фиксация: перед реализацией повторить проверку актуального servicing patch. Поддержка требует установки актуальных исправлений.

Сейчас все проекты используют `netcoreapp3.1`, а оба Dockerfile — SDK/ASP.NET 6.0. Наличие SDK 6 не обновляет целевой runtime приложения. Режим publish не задан явно; нельзя считать приложение framework-dependent либо self-contained без проверки результата publish.

Выбор не меняет бизнес-логику, модель времени, хранилище, архитектуру процессов и зависимости в исходном коде. Он определяет платформу последующей ENG-04. Приёмка владельцем отдельно; production readiness не заявляется.

## Альтернативы и lifecycle

Источник: [официальная политика Microsoft](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core), проверена 2026-12-11; охватывает SDK, runtime и ASP.NET Core.

| Платформа | Конец поддержки | Вывод |
| --- | --- | --- |
| .NET Core 3.1 | 2022-12-13 | Текущая TFM, EOL |
| .NET 6 | 2024-11-12 | Текущие Docker bases, EOL |
| .NET 8 LTS / .NET 9 STS | 2026-11-10 | Обе EOL на дату исследования; не выбирать промежуточной поставкой |
| .NET 10 LTS | 2028-11-14 | Выбрана: зрелая поддерживаемая линия LTS |
| .NET 11 STS | 2028-11-14 | Поддерживается; тот же горизонт, но новее и добавляет ещё один набор изменений без требования проекта |

Прямой переход 3.1 → 10 предпочтителен цепочке выпусков на EOL-версиях. При диагностике разрешены локальные промежуточные шаги без поставки. Просмотреть накопленные breaking changes **каждой** версии 5–10, не только последней: [каталог совместимости](https://learn.microsoft.com/en-us/dotnet/core/compatibility/), [изменения 10](https://learn.microsoft.com/en-us/dotnet/core/compatibility/10.0).

## SDK, runtime и контейнеры

ENG-04 должна закрепить точный SDK в `global.json` (без preview и неконтролируемого перехода feature band), версии NuGet и транзитивный граф через lock-файлы/locked restore. У `Infrastructure` сейчас `LangVersion=latest`: заменить воспроизводимой версией языка, согласованной с SDK; сам рефакторинг синтаксиса не требуется.

Для `linux-x64` выбрать обычные Ubuntu 24.04 Noble образы Microsoft: SDK `mcr.microsoft.com/dotnet/sdk:10.0.405-noble`, runtime `mcr.microsoft.com/dotnet/runtime:10.0.16-noble`, затем закрепить проверенные digests. Теги перечислены в официальных [SDK](https://github.com/dotnet/dotnet-docker/blob/main/README.sdk.md) и [runtime](https://github.com/dotnet/dotnet-docker/blob/main/README.runtime.md) каталогах. У обоих приложений console SDK, ASP.NET hosting отсутствует: runtime достаточен по статической структуре; проверить publish dependencies. Предпочтителен явный framework-dependent publish `--self-contained false`, одинаковые RID/TFM в restore и publish. Self-contained потребовал бы отдельного обновления включённого runtime.

[Правила контейнеров](https://learn.microsoft.com/en-us/dotnet/core/docker/container-images): минимальные образы могут не содержать ICU/tzdata. Сохранить Unicode, русское форматирование и `Asia/Yekaterinburg`; проверить culture/timezone в обоих процессах. Не включать invariant globalization, trimming, Native AOT или Alpine в этой миграции. Не переносить слепо настройку `en_RU.UTF-8` и `apt-get upgrade`; проверить требуемые локали и TLS/CA на выбранном образе. Поддержка образа зависит также от ОС, архитектуры и актуальности исправлений. Manifest/digest, pull, сборка и ресурсы здесь не проверялись.

## Матрица совместимости и несовместимостей

Инвентаризация: шесть `*/*.csproj`, два Dockerfile, код адаптеров и тесты. Первичные страницы NuGet для каждой указанной версии, выдержки и HTTP-результаты сохранены в [evidence](../research/eng-02-source-evidence.md). NuGet computed compatibility означает возможность выбора asset по TFM, а не гарантию поддержки сопровождающим или успешной работы. Для сторонних пакетов единый срок LTS не установлен: проверять release notes, advisories и политику владельца перед фиксацией версии.

| Компонент AS-IS | Оценка для .NET 10 | Путь ENG-04 и проверка |
| --- | --- | --- |
| Все 6 проектов: Core, Infrastructure, оба приложения, UnitTests, IntegrationTests | TFM 3.1 EOL; требуется retarget | Согласованные `net10.0`, SDK/язык/RID, чистые restore/build/publish |
| MongoDB.Driver и MongoDB.Bson 2.14.1 | .NET Standard 2.x assets доступны; Driver помечен NuGet high vulnerability; сохранять как финальную версию нельзя без разбора | Кандидат Driver/Bson **3.14.1**, согласованные версии. Не считать переход безболезненным: LINQ2 удалён, LINQ3 меняет перевод запросов, GUID representation и удалённые API требуют проверки |
| Telegram.Bot 17.0.0 + Extensions.Polling 1.0.2 | Assets netstandard2.0; polling deprecated/unlisted, функциональность перенесена в основной пакет | Кандидат **22.10.5.1** stable, убрать отдельный polling. Адаптировать namespaces, `StartReceiving`, ошибки/cancellation, методы отправки (в новых API без Async suffix), типы сообщений/callback. Только сохранение прежних команд и форматов |
| Newtonsoft.Json 13.0.1 / 13.0.2 | Совместимые assets; разные версии между проектами; warning для 12.0.3 в истории NuGet не относится автоматически к 13.0.1 | Унифицировать исправленную stable 13.x после scan; сохранить contract resolver, converters, null/missing и числовые значения; не заменять на System.Text.Json |
| Microsoft.Extensions.Configuration.Json 6.0.0 | netstandard2.0 совместим; Microsoft-линия 6 устарела | Перейти на обслуживаемую 10.0.x с согласованным графом Extensions; проверить загрузку файлов и отсутствие реальных secrets в output |
| Autofac 6.3.0 | net5.0/netstandard2.0 assets, блокировки TFM нет | Сначала сборка и DI composition; обновление до исправленной stable при необходимости scan/API, без смены DI |
| log4net 2.0.14 | netstandard1.3, NuGet moderate vulnerability | Исправленная stable после advisories; XML-конфиг, appenders и инициализация из AssemblyInfo; смена logging framework вне scope |
| JetBrains.Annotations 2022.3.1 | netstandard1.0, runtime blocker не выявлен статически | Сохранить либо обновить только по обоснованию scan/build |
| NUnit 3.13.2, FluentAssertions 6.3.0 | netstandard2.0 assets; успешный запуск не доказан | Сохранить assertion semantics, выбрать поддерживаемый runner. Не переходить автоматически на новый major FluentAssertions без проверки лицензии |
| Microsoft.NET.Test.Sdk 17.0.0 | Старая инфраструктура обнаружения тестов | Обновить до stable с поддержкой .NET 10; добавить совместимый NUnit3TestAdapter (сейчас отсутствует), подтвердить число обнаруженных тестов, не принимать «0 tests» за успех |
| System.Configuration.ConfigurationManager 4.5.0 (IntegrationTests) | Старый пакет; TFM/assets и транзитивные риски требуют проверки restore | Проверить необходимость, выбрать обслуживаемую версию либо удалить только при доказанном отсутствии использования |

MongoDB 3.14.1 и Telegram 22.10.5.1 — проверенные доступные кандидаты, не уже установленный/протестированный граф. Их страницы подтверждают assets .NET 6 / .NET Standard, совместимые по TFM с .NET 10. У MongoDB драйвер начиная с 3.10 требует **Server 4.4+**: версия существующего сервера в этой задаче неизвестна. Не выбирать серверную миграцию молча; при несовместимости вернуть владельцу решение. [Официальная матрица](https://www.mongodb.com/docs/drivers/csharp/current/reference/compatibility/), [breaking changes 3.x](https://www.mongodb.com/docs/drivers/csharp/current/upgrade/v3/), [Telegram migration](https://telegrambots.github.io/book/migrate/Version-22.x.html).

В `Core/Storage/MyMongoDbDateTimeSerializer.cs` намеренно меняется `DateTimeKind`, сериализатор регистрируется глобально; обновление драйвера не даёт разрешения изменить эту семантику. Проверить read/write round-trip синтетических исторических BSON, ObjectId, nullable, GUID при наличии, даты и выборки/сортировки/replace на изолированной MongoDB. Никаких изменений индексов или исторических документов. Точная применимость advisories и полный транзитивный граф ещё не установлены.

## План ENG-04 и критерии завершения

1. После ENG-01 и ENG-03 получить безопасный CI и characterization baseline с явными известными дефектами. Не запускать нынешний publishing workflow. Перепроверить lifecycle, версии, лицензии и advisories, зафиксировать SDK/packages/images и исходную версию сервера на разрешённом стенде.
2. Retarget шести проектов и согласовать restore/publish/runtime. Сначала отделить ошибки платформы от изменений пакетов; затем обновлять зависимости небольшими коммитами: JSON/config/logging, MongoDB, Telegram, тестовая инфраструктура. Не менять алгоритмы снега, интервалы рассылки, UTC/локальное время и архитектуру.
3. Выполнить locked restore, Release build, publish обоих приложений с `linux-x64`, unit/characterization tests; доказать обнаружение тестов. Выполнить `dotnet list package --vulnerable --include-transitive` (либо эквивалент SDK 10), deprecated/outdated inventory, скан образов и лицензий; сохранить версии базы advisories, дату, полный отчёт и применимость. Открытые значимые риски — решение владельца, не автоматический допуск. Регулярная автоматизация SEC-07 — ENG-01/последующий CI, здесь только критерии.
4. Изолированные интеграционные тесты на синтетических данных: BSON/JSON и запросы, настройки, DI, Telegram transport fake и команды/Markdown/фото/callback, forecast HTTP fixtures. Существующие IntegrationTests обращаются к MongoDB/погодным API: не запускать их с текущими конфигами. Живой test bot — только при отдельном разрешении.
5. Локально собрать оба образа без push; запуск без production secrets с fixtures, проверка runtime/ICU/tzdata/TLS, SIGTERM и startup ошибок. Сверить результаты с ENG-03 и сохранность данных. Зафиксировать SHA, логи проверок и все отличия; при отличиях поведения остановить приёмку до согласования. Нагрузку и эксплуатационные gates проверять соответствующими задачами.

ENG-04 завершена, когда оба приложения собираются и запускаются из закреплённого графа в тестовой среде, регрессионные тесты проходят либо отличия согласованы, dependency/container scan разобран и нет неучтённых рисков. Обновление SDK само по себе не закрывает SEC-07/33 или V6.

## Выполненные проверки ENG-02 и ограничения

- HEAD перед работой: `0ee08811d0d7fdda70f513906177a003335948e2`, равен локальному `origin/master`; `80c09a6` — предок HEAD. Рабочая ветка `POW-45-r1-0-eng-02-net`, исходное дерево чистое. Сетевой fetch базы не выполнялся.
- Первичные публичные источники Microsoft, MongoDB, Telegram и NuGet прочитаны по HTTP 200; дата и выдержки сохранены. Для сторонних библиотек проверены заявленные assets и публичные warnings; полноценный restore/audit не выполнен.
- `dotnet` отсутствует в PATH: build/test/restore и dependency scan не запускались. Исполняемый код, csproj, Dockerfile, workflow и конфиги не менялись. Проверки документации и diff выполняются отдельно при сохранении результата.
- Production и credentials не использовались; публикации, PR, merge и deployment отсутствуют. Финальная приёмка владельцем и реализация ENG-04 остаются впереди.

Пересмотреть решение при прекращении обслуживания линии 10, неподдерживаемой ОС/зависимости, невозможности сохранить контракты данных либо существенном изменении требований. Повторить проверку patch/advisories непосредственно перед ENG-04 и каждым выпуском.
