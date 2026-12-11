# PowPow — Gap Analysis

**Дата:** 2026-12-09  
**Статус:** результаты этапа 4 согласованы; DATA-41 добавлен на этапе 5 без нового анализа исходников.  
**База кода:** [7c4f5fa](https://github.com/alexandrovda/PowPow/commit/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd).  
**Основания:** [AS-IS](01-current-state.md), [цели](02-product-goals.md), [536 требований](03-requirements.md).

## 1. Методика и границы

Группируем требования по возможностям системы, а не по будущим сервисам. Каждому из 536 ID назначена одна основная группа GAP; межгрупповые связи показывают совместное проектирование и проверку. GAP-35 покрывает цель обновления платформы G1/Q-12, не имеющую отдельного номера. Всего 36 групп. Статус относится к возможности в целом, не к каждому её ID: P — частично реализовано или есть переиспользуемый фундамент, N — целевой механизм не обнаружен в коде, U — необходима фактическая проверка; U не означает отсутствие или выполнение. Не объявляем требования выполненными на основании наличия кода. Приёмочные сценарии предварительные, не план задач. R1/R2/R3 указывают количество требований по первому релизу, а не трудоёмкость.

Выполнена повторная статическая проверка дерева и ключевых исходников на указанном коммите. Не выполнялись сборка, запуск, тесты, запросы к production, проверка лицензий, текущих тарифов, валидности секретов и инфраструктурных параметров. Точные эксплуатационные данные не публикуются. Отсутствие механизма в репозитории не доказывает его отсутствие вне репозитория.

## 2. Сводка и трассировка

| GAP | Возможность | Статус | R1 | R2 | R3 | Всего |
| --- | --- | --- | ---: | ---: | ---: | ---: |
| GAP-01 | Адаптеры, детализация и расписание | P | 5 | 6 | 0 | 11 |
| GAP-02 | RAW, версии и происхождение | P | 12 | 5 | 0 | 17 |
| GAP-03 | Устойчивость получения и свежесть | P | 10 | 1 | 0 | 11 |
| GAP-04 | Продуктовая аналитика | N | 6 | 6 | 0 | 12 |
| GAP-05 | Погодные показатели и поиск | P | 2 | 22 | 0 | 24 |
| GAP-06 | Сравнение, устойчивость, сезонность и карты | P | 3 | 30 | 1 | 34 |
| GAP-07 | Многомодельная аналитика | N | 0 | 0 | 9 | 9 |
| GAP-08 | Каталог и географические точки | P | 6 | 3 | 0 | 9 |
| GAP-09 | Личные локации, переиспользование, обмен и квоты | N | 0 | 27 | 0 | 27 |
| GAP-10 | Идентичность, профиль и жизненный цикл | P | 8 | 21 | 0 | 29 |
| GAP-11 | Роли и административный аудит | N | 6 | 1 | 0 | 7 |
| GAP-12 | Подписки и обнаружение событий для уведомлений | P | 2 | 20 | 0 | 22 |
| GAP-13 | Жизненный цикл и доставка уведомлений | P | 14 | 10 | 0 | 24 |
| GAP-14 | Бот, веб-интерфейсы и UX | P | 2 | 27 | 1 | 30 |
| GAP-15 | Временная семантика | P | 5 | 2 | 0 | 7 |
| GAP-16 | Офлайн-клиент | N | 0 | 41 | 1 | 42 |
| GAP-17 | Исторические исследования | P | 3 | 4 | 18 | 25 |
| GAP-18 | Политика данных и сроки хранения | P | 11 | 1 | 1 | 13 |
| GAP-19 | Целостность, идемпотентность и миграции | P | 18 | 1 | 0 | 19 |
| GAP-20 | Резервирование и восстановление данных | U | 8 | 0 | 0 | 8 |
| GAP-21 | Границы доверия, защита соединений и зависимости | P | 8 | 0 | 0 | 8 |
| GAP-22 | Управление секретами | P | 9 | 0 | 0 | 9 |
| GAP-23 | Защита ресурсов | P | 7 | 2 | 0 | 9 |
| GAP-24 | Персональные данные | P | 5 | 2 | 0 | 7 |
| GAP-25 | Безопасная сборка и выпуск | P | 16 | 0 | 0 | 16 |
| GAP-26 | Заменяемый узел и конфигурация | P | 16 | 0 | 0 | 16 |
| GAP-27 | Изолированные среды и тестирование | P | 9 | 0 | 0 | 9 |
| GAP-28 | Инженерные и продуктовые административные операции | N | 5 | 4 | 0 | 9 |
| GAP-29 | Доступность, деградация и восстановление процессов | P | 14 | 1 | 0 | 15 |
| GAP-30 | Наблюдаемость | P | 9 | 0 | 0 | 9 |
| GAP-31 | Оповещение администратора | N | 8 | 0 | 0 | 8 |
| GAP-32 | Производительность пользовательских операций | U | 3 | 8 | 1 | 12 |
| GAP-33 | Производительность фоновой обработки | P | 9 | 1 | 0 | 10 |
| GAP-34 | Масштабирование и эффективность | P | 6 | 2 | 1 | 9 |
| GAP-35 | Технологическая платформа и регрессия | P | 0 | 0 | 0 | 0 |
| GAP-36 | Бюджет и экономика эксплуатации | U | 10 | 0 | 0 | 10 |
| **Итого** | **36 групп** | | **255** | **248** | **33** | **536** |

P: 26; N: 7; U: 3. Не интерпретировать как процент готовности продукта.

## 3. Разрывы по возможностям

### GAP-01. Адаптеры, детализация и расписание

**Требования:** FC-01–11. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-02,GAP-03,GAP-36.

- **AS-IS:** Есть интерфейс и адаптеры; активный Yr.no, суточные интервалы, часовая пауза после прохода; нет подтверждения фактического горизонта или лимитов.
- **Источники:** [WeatherForecastFetcher/IWeatherClient.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/IWeatherClient.cs); [WeatherForecastFetcher/Program.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/Program.cs); [WeatherForecastFetcher/YrNo/YrNoWeatherClient.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/YrNo/YrNoWeatherClient.cs).
- **Разрыв:** Проверить поставщика, отделить расписание от длительности прохода, поддержать заявленную гранулярность и метаданные.
- **Предварительная проверка:** Тест фикстур и расписания на одном источнике, измерить цикл; подтвердить горизонт, права и квоты.

### GAP-02. RAW, версии и происхождение

**Требования:** FC-12–18,FC-30–39. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-17,GAP-19,GAP-36.

- **AS-IS:** Хранятся нормализованные дневные снимки; ObtainedAt усекается до даты, периоды обновляются на месте. Полный RAW, версия алгоритма и время выпуска не представлены. Nullable-поля есть, но не полный контракт качества.
- **Источники:** [Core/Domain/Forecast.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Domain/Forecast.cs); [Core/Domain/OnePeriodForecast.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Domain/OnePeriodForecast.cs); [Core/Storage/MongoWeatherStorage.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Storage/MongoWeatherStorage.cs); [WeatherForecastFetcher/Program.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/Program.cs); [WeatherForecastFetcher/YrNo/YrNoWeatherClient.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/YrNo/YrNoWeatherClient.cs).
- **Разрыв:** Не терять оригиналы и факты получения, разделить слои, сохранить происхождение и неизвестные значения; подготовить повторную обработку.
- **Предварительная проверка:** Два получения в день дают две доступные версии; сбой нормализации не теряет RAW; отсутствие поля не превращается в ноль; исторические версии не перезаписываются.

### GAP-03. Устойчивость получения и свежесть

**Требования:** FC-19–29. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-01,GAP-02,GAP-29.

- **AS-IS:** Исключение прерывает проход, HTTP-ошибки ошибочно классифицируются как TooManyRequests; чтение в боте ориентировано на текущую дату, имеется ограниченная проверка срока прогноза.
- **Источники:** [WeatherForecastFetcher/Program.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/Program.cs); [WeatherForecastFetcher/YrNo/YrNoWeatherClient.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/YrNo/YrNoWeatherClient.cs); [PowAlertTelegramBot/Providers/PowderDayMessageProvider.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Providers/PowderDayMessageProvider.cs).
- **Разрыв:** Изолировать точки/источники, корректно классифицировать ошибки, ограничить повторы, явная актуальность и последний валидный прогноз.
- **Предварительная проверка:** Смоделировать 429/503, повреждённый ответ и сбой одной точки; остальные обновляются, прежние данные доступны, stale не порождает новые уведомления.

### GAP-04. Продуктовая аналитика

**Требования:** UA-01–12. **Статус:** N. **Связанные группы (не строгий порядок):** GAP-08,GAP-24,GAP-18.

- **AS-IS:** Есть идентификатор профиля и технические журналы, но в дереве нет отдельной модели событий, агрегатов и пользовательской аналитики; журналы содержат лишние данные.
- **Источники:** [PowAlertTelegramBot/Handlers/UpdateHandler.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Handlers/UpdateHandler.cs); [Core/Domain/User.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Domain/User.cs); [PowAlertTelegramBot/Services/UserManager.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Services/UserManager.cs).
- **Разрыв:** Новый механизм событий и отчётов R1; расширенные метрики, воронки, дашборд и офлайн-синхронизация R2.
- **Предварительная проверка:** Сценарии бота создают нужные события без текста сообщения; отчёт DAU/WAU/MAU сверяется с тестовым набором; сбой телеметрии не мешает продукту.

### GAP-05. Погодные показатели и поиск

**Требования:** AN-01–23,AN-67. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-02,GAP-06,GAP-14.

- **AS-IS:** Есть дневное количество снега, порог и сортировка, температура и грубая эвристика SLR. События снегопада, скользящие окна и расширенные показатели отсутствуют.
- **Источники:** [PowAlertTelegramBot/Providers/PowderDayMessageProvider.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Providers/PowderDayMessageProvider.cs); [WeatherForecastFetcher/YrNo/YrNoWeatherClient.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/YrNo/YrNoWeatherClient.cs); [Core/Domain/OnePeriodForecast.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Domain/OnePeriodForecast.cs).
- **Разрыв:** Сохранить совместимое представление R1 и отделить расчёты от Telegram; R2 добавить объективные события, фильтры, постснегопадные условия и методы расчёта.
- **Предварительная проверка:** Эталонные случаи: ноль/пропуск, смешанные осадки, окна и события при разной детализации; вывод не обещает лавинную безопасность.

### GAP-06. Сравнение, устойчивость, сезонность и карты

**Требования:** AN-24–57. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-02,GAP-07,GAP-16,GAP-14.

- **AS-IS:** История на выбранный день и сезонный график есть в боте, ссылки на карты есть; нет многолокационных сравнений, статистики стабильности и карты погодных точек.
- **Источники:** [PowAlertTelegramBot/Providers/PowderDayMessageProvider.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Providers/PowderDayMessageProvider.cs); [PowAlertTelegramBot/Providers/ForecastSiteLinkProvider.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Providers/ForecastSiteLinkProvider.cs); [Core/Domain/Forecast.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Domain/Forecast.cs).
- **Разрыв:** Устранить ошибки отсутствующих снимков; сохранить историю R1. R2 сравнения, статистика, карта и высоты; фактическая сезонная статистика R3.
- **Предварительная проверка:** Пропущенные версии не ломают графики; сравниваются одинаковые периоды, прогнозы явно отделены от наблюдений; тесты агрегации и картографических данных.

### GAP-07. Многомодельная аналитика

**Требования:** AN-58–66. **Статус:** N. **Связанные группы (не строгий порядок):** GAP-01,GAP-02,GAP-16.

- **AS-IS:** Альтернативный адаптер не означает одновременное получение моделей; в Forecast нет поля модели.
- **Источники:** [Core/Domain/Forecast.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Domain/Forecast.cs); [WeatherForecastFetcher/IWeatherClient.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/IWeatherClient.cs); [WeatherForecastFetcher/Program.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/Program.cs).
- **Разрыв:** В R1 сохранить расширяемую идентичность источника/модели; в R3 реализовать сравнение без смешивания.
- **Предварительная проверка:** Две модели одной точки и периода сохраняются отдельно и сопоставляются с явными ограничениями.

### GAP-08. Каталог и географические точки

**Требования:** LOC-01–07,LOC-29–30. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-02,GAP-19.

- **AS-IS:** Есть координаты, имя, ссылки, ID; прогноз связан с LocationId. Высота и независимая сущность точки не представлены.
- **Источники:** [Core/Domain/Location.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Domain/Location.cs); [Core/Domain/Forecast.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Domain/Forecast.cs); [PowAlertTelegramBot/Providers/LocationDescriptionProvider.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Providers/LocationDescriptionProvider.cs).
- **Разрыв:** Сохранить идентичность существующих записей; в R2 отделить локации от точек и ввести регионы/высоты.
- **Предварительная проверка:** Существующий каталог и его история читаются после миграции; точка однозначно связана с прогнозом.

### GAP-09. Личные локации, переиспользование, обмен и квоты

**Требования:** LOC-08–28,LOC-31–36. **Статус:** N. **Связанные группы (не строгий порядок):** GAP-08,GAP-10,GAP-23,GAP-36.

- **AS-IS:** Модель общего каталога и избранного есть; личные владельцы, общие точки между личными локациями, обмен, квоты и заметки не представлены.
- **Источники:** [Core/Domain/Location.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Domain/Location.cs); [Core/Domain/User.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Domain/User.cs); [Core/Storage/MongoStorage.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Storage/MongoStorage.cs).
- **Разрыв:** R2 реализовать раздельный жизненный цикл, доступ, модерацию, совместное использование погодных данных без раскрытия владельцев и лимиты.
- **Предварительная проверка:** Проверки двух владельцев, изменения координат, повторного добавления, конкурентной квоты и удаления локации без потери разрешённой истории.

### GAP-10. Идентичность, профиль и жизненный цикл

**Требования:** USR-01–14,USR-22–36. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-11,GAP-24,GAP-14,GAP-19.

- **AS-IS:** Есть Telegram ID, внутренний ID, авто-регистрация, подписка, избранное. Не подтверждена корректность идентичности вне приватного чата. Нет гостевого режима, блокировки, общего web-профиля и удаления/экспорта.
- **Источники:** [Core/Domain/User.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Domain/User.cs); [PowAlertTelegramBot/Services/UserManager.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Services/UserManager.cs); [PowAlertTelegramBot/Handlers/UpdateHandler.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Handlers/UpdateHandler.cs).
- **Разрыв:** Сохранить профили; проверять идентичность, реализовать жизненный цикл R1 и R2 по каталогу; отдельно решить обязательства до R1.
- **Предварительная проверка:** Сохранение профиля при миграции, отказ заблокированным, тест авторизации и доступа к данным в разных интерфейсах; выполнить решение Q-03.

### GAP-11. Роли и административный аудит

**Требования:** USR-15–21. **Статус:** N. **Связанные группы (не строгий порядок):** GAP-10,GAP-22,GAP-24.

- **AS-IS:** В модели нет ролей и отдельного административного аудита; общий контур авторизации не обнаружен.
- **Источники:** [Core/Domain/User.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Domain/User.cs); [PowAlertTelegramBot/Services/UserManager.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Services/UserManager.cs); [PowAlertTelegramBot/Handlers/UpdateHandler.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Handlers/UpdateHandler.cs).
- **Разрыв:** Серверные полномочия, доверенное назначение/отзыв роли, отдельный аудит и ограничения доступа.
- **Предварительная проверка:** Негативные тесты обычного пользователя, администратора, отозванной роли; аудит изменений с минимальными данными.

### GAP-12. Подписки и обнаружение событий для уведомлений

**Требования:** NTF-01–22. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-05,GAP-03,GAP-10.

- **AS-IS:** Подписка и фильтрация по избранному, глобальный порог и суточный график есть. Нет идентичности события, правил существенного изменения и гибкой подписки.
- **Источники:** [PowAlertTelegramBot/Services/NotificationService.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Services/NotificationService.cs); [PowAlertTelegramBot/Services/UserManager.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Services/UserManager.cs); [PowAlertTelegramBot/Providers/PowderDayMessageProvider.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Providers/PowderDayMessageProvider.cs).
- **Разрыв:** R1 сохранить базовую рассылку с корректной семантикой; R2 события и персонализация, без обязательной даты поездки.
- **Предварительная проверка:** Сценарии снегопада/изменения/отмены, фильтрация подписок, отсутствие уведомлений о неактуальных данных.

### GAP-13. Жизненный цикл и доставка уведомлений

**Требования:** NTF-23–46. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-12,GAP-19,GAP-29.

- **AS-IS:** Telegram и следующее время рассылки сохраняются; нет отдельной истории сформированных уведомлений и состояния доставки, проверки изменений, изоляции ошибок получателя.
- **Источники:** [PowAlertTelegramBot/Services/NotificationService.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Services/NotificationService.cs); [PowAlertTelegramBot/Services/PowderBotService.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Services/PowderBotService.cs); [Core/Domain/User.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Domain/User.cs).
- **Разрыв:** Отделить решение об уведомлении от доставки, состояние и повторы; в R2 дополнительные режимы и центр уведомлений.
- **Предварительная проверка:** Сбой одного получателя не мешает другим, повтор после перезапуска не создаёт лишнее уведомление, постоянная ошибка прекращает доставку; Q-02.

### GAP-14. Бот, веб-интерфейсы и UX

**Требования:** UI-01–30. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-05,GAP-10,GAP-15.

- **AS-IS:** Бот с командами и форматированием есть; web/backend API, Mini App, PWA отсутствуют в дереве. Аналитика связана с представлением.
- **Источники:** [PowAlertTelegramBot/Handlers/UpdateHandler.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Handlers/UpdateHandler.cs); [PowAlertTelegramBot/Providers/PowderDayMessageProvider.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Providers/PowderDayMessageProvider.cs); [PowAlertTelegramBot/Services/MessageService.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Services/MessageService.cs).
- **Разрыв:** Сохранить бот R1, создать общий аналитический контракт и клиент R2; multi-model R3.
- **Предварительная проверка:** Регрессия существующих команд; единые расчёты; R2 сценарий от списка снегопадов до сравнения, адаптивность и доступность управления.

### GAP-15. Временная семантика

**Требования:** UI-31–36,DATA-41. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-02,GAP-19.

- **AS-IS:** Сериализатор переобозначает Kind без преобразования; фиксированное смещение пользователя и локальные DateTime. Нет полноценной модели зон и исторических границ суток.
- **Источники:** [Core/Storage/MyMongoDbDateTimeSerializer.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Storage/MyMongoDbDateTimeSerializer.cs); [Core/Domain/User.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Domain/User.cs); [WeatherForecastFetcher/Program.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/Program.cs); [PowAlertTelegramBot/Services/UserManager.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Services/UserManager.cs).
- **Разрыв:** Согласовать Q-01; отделить абсолютные метки от местных дат, сохранить исходную семантику при миграции.
- **Предварительная проверка:** Тесты разных часовых поясов, DST, границ суток и старых записей; календарная агрегация соответствует месту.

### GAP-16. Офлайн-клиент

**Требования:** OFF-01–42. **Статус:** N. **Связанные группы (не строгий порядок):** GAP-14,GAP-05,GAP-09,GAP-24.

- **AS-IS:** Нет PWA, локального набора и офлайн-аналитики. Telegram и внешние графики не заменяют эти возможности.
- **Источники:** Дерево репозитория; [PowAlertTelegramBot/Providers/PowderDayMessageProvider.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Providers/PowderDayMessageProvider.cs).
- **Разрыв:** R2 независимая PWA с проверяемым холодным стартом, локальными наборами, безопасным обновлением, погодным слоем; R3 multi-model.
- **Предварительная проверка:** На поддерживаемом устройстве предварительно загрузить данные, отключить сеть, перезапустить, выполнить поиск/сравнение/графики; прервать обновление и проверить восстановление.

### GAP-17. Исторические исследования

**Требования:** HIST-01–25. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-02,GAP-06,GAP-07,GAP-19.

- **AS-IS:** Архив и выборки по локациям/датам есть; нет воспроизводимого исследовательского инструментария, наблюдений, реанализа и оценки точности.
- **Источники:** [Core/Storage/MongoWeatherStorage.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Storage/MongoWeatherStorage.cs); [Core/Storage/IWeatherStorage.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Storage/IWeatherStorage.cs); [docs/01-current-state.md](01-current-state.md).
- **Разрыв:** R1 безопасный экспорт и изоляция; R2 воспроизводимые выборки и методы; R3 независимые фактические данные и метрики ошибок.
- **Предварительная проверка:** Экспорт синтетической/изолированной выборки с происхождением; повторяемость; проверка метрик на известном наборе и сопоставимость.

### GAP-18. Политика данных и сроки хранения

**Требования:** DATA-01–05,DATA-14–21. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-02,GAP-20,GAP-24,GAP-36.

- **AS-IS:** Существующие данные сохранены в Atlas, но нет формализованной политики классов, срока хранения и защиты от случайного удаления. Точная внешняя конфигурация не проверена.
- **Источники:** [Core/Domain/Forecast.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Domain/Forecast.cs); [Core/Domain/User.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Domain/User.cs); [Core/Storage/MongoWeatherStorage.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Storage/MongoWeatherStorage.cs); [docs/01-current-state.md](01-current-state.md).
- **Разрыв:** Классификация, политика хранения и защиты с приоритетом архива; раздельный жизненный цикл по релизам.
- **Предварительная проверка:** Проверка политики на тестовых данных: очистка логов и кешей не затрагивает RAW, история сохраняется, персональные сроки соблюдаются.

### GAP-19. Целостность, идемпотентность и миграции

**Требования:** DATA-22–40. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-15,GAP-20.

- **AS-IS:** CRUD и тесты персистентности есть; полная замена User может терять конкурентные изменения; нет доказательства состояния обработки, схемных миграций и безопасного повторения.
- **Источники:** [Core/Storage/MongoStorage.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Storage/MongoStorage.cs); [Core/Storage/MongoWeatherStorage.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Storage/MongoWeatherStorage.cs); [Core/Storage/MyMongoDbDateTimeSerializer.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Storage/MyMongoDbDateTimeSerializer.cs); [IntegrationTests/MongoPersistenceTests.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/IntegrationTests/MongoPersistenceTests.cs).
- **Разрыв:** Ввести контролируемый жизненный цикл и миграции; атомарные изменения профиля, прав, квот; проверка старых типов и дат без потери смысла.
- **Предварительная проверка:** Изолированная копия: повторная миграция, параллельные обновления, прерывание обработки и восстановление; сравнение до/после и проверка отката.

### GAP-20. Резервирование и восстановление данных

**Требования:** DATA-06–13. **Статус:** U. **Связанные группы (не строгий порядок):** GAP-18,GAP-26,GAP-30.

- **AS-IS:** Данные пережили потерю VPS, но политика резервных копий, независимость, проверка восстановления, RPO/RTO не подтверждены.
- **Источники:** [docs/01-current-state.md](01-current-state.md); [Core/Storage/MongoWeatherStorage.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Storage/MongoWeatherStorage.cs).
- **Разрыв:** Проверить существующие возможности и обеспечить независимые копии, контроль и тест восстановления.
- **Предварительная проверка:** В изолированной среде восстановить данные из копии, измерить RPO/RTO; потеря вычислительного узла не теряет зафиксированные данные.

### GAP-21. Границы доверия, защита соединений и зависимости

**Требования:** SEC-01–08. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-11,GAP-22,GAP-25.

- **AS-IS:** Разделение процессов и внешних зависимостей есть; настройки сети, полномочия БД, сканирование и изоляция исследований не доказаны. Платформа устарела по AS-IS.
- **Источники:** [Infrastructure/SettingsProvider.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Infrastructure/SettingsProvider.cs); [WeatherForecastFetcher/Program.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/Program.cs); [PowAlertTelegramBot/PowAlertTelegramBot.csproj](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/PowAlertTelegramBot.csproj); [WeatherForecastFetcher/WeatherForecastFetcher.csproj](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/WeatherForecastFetcher.csproj); [docs/01-current-state.md](01-current-state.md).
- **Разрыв:** Описать границы доверия, минимальные сетевые и DB-права, валидацию и проверку зависимостей; модернизация платформы по G1/Q-12.
- **Предварительная проверка:** Тесты запрещённого доступа и входных данных; проверка транспортной защиты и отчёт о зависимостях.

### GAP-22. Управление секретами

**Требования:** SEC-09–17. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-25,GAP-26.

- **AS-IS:** Файл секретов отделён от settings, но копируется в output; Dockerfile копирует контекст до создания пустого secrets.json. Это риск попадания локального файла в слои сборки, не доказанный факт утечки.
- **Источники:** [Infrastructure/SettingsProvider.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Infrastructure/SettingsProvider.cs); [PowAlertTelegramBot/Dockerfile](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Dockerfile); [WeatherForecastFetcher/Dockerfile](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/Dockerfile); [PowAlertTelegramBot/PowAlertTelegramBot.csproj](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/PowAlertTelegramBot.csproj).
- **Разрыв:** Проверить границы контекста и артефактов, обеспечить внедрение при запуске, независимость хранения и ротацию, минимальные полномочия.
- **Предварительная проверка:** Тестовая сборка с фиктивным секретом: нет его в слоях/логах/репозитории, ротация без пересборки; проверка прав.

### GAP-23. Защита ресурсов

**Требования:** SEC-18–26. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-03,GAP-09,GAP-36.

- **AS-IS:** Фоновая периодичность и последовательная обработка ограничивают нагрузку косвенно, но нет явных глобальных и пользовательских лимитов, корректной обработки квоты и контроля расходов.
- **Источники:** [WeatherForecastFetcher/Program.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/Program.cs); [WeatherForecastFetcher/YrNo/YrNoWeatherClient.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/YrNo/YrNoWeatherClient.cs); [PowAlertTelegramBot/Services/PowderBotService.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Services/PowderBotService.cs).
- **Разрыв:** Настраиваемые ограничения входящих и внешних операций, параллелизм, таймауты, безопасная деградация; личные квоты R2.
- **Предварительная проверка:** Тест превышения лимита, исчерпания API-квоты и медленного запроса; нет неконтролируемых расходов, сохранённые данные доступны.

### GAP-24. Персональные данные

**Требования:** SEC-37–43. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-04,GAP-10,GAP-11,GAP-16,GAP-20.

- **AS-IS:** Храним идентичность и настройки, журналируем имя/ID и содержимое сообщения. Изоляция, информирование и шифрование хранилищ не подтверждены; локальный клиент отсутствует.
- **Источники:** [Core/Domain/User.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Domain/User.cs); [PowAlertTelegramBot/Handlers/UpdateHandler.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Handlers/UpdateHandler.cs); [PowAlertTelegramBot/Services/NotificationService.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Services/NotificationService.cs).
- **Разрыв:** Минимизация данных и логов, проверка стандартного шифрования и контроля доступа; изоляция локальных наборов и очистка при выходе R2.
- **Предварительная проверка:** Тест утечки между профилями и инспекция журналов/резервных копий; выход очищает приватный набор, публичный сохраняется; Q-03.

### GAP-25. Безопасная сборка и выпуск

**Требования:** SEC-27–36,INF-17–22. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-19,GAP-22,GAP-26,GAP-27.

- **AS-IS:** CI публикует latest при PR/push master, без отдельной стадии тестов; контейнеризация и существующие тесты — основа. Нет подтверждённых проверок образов и отката.
- **Источники:** [.github/workflows/docker-ci.yml](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/.github/workflows/docker-ci.yml); [PowAlertTelegramBot/Dockerfile](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Dockerfile); [WeatherForecastFetcher/Dockerfile](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/Dockerfile); [UnitTests/SerializationTests.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/UnitTests/SerializationTests.cs).
- **Разрыв:** Изолировать проверки и релиз; не публиковать из PR; проверяемые версии, сканирование, тесты, ручное решение и безопасный откат.
- **Предварительная проверка:** PR не публикует и не имеет production-секретов; релиз связан с коммитом; тест развёртывания/отката на изолированной среде.

### GAP-26. Заменяемый узел и конфигурация

**Требования:** INF-01–07,INF-23–31. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-20,GAP-22,GAP-25.

- **AS-IS:** Контейнеры и внешний Atlas — фундамент; прежний узел потерян, процедуры развёртывания и восстановления не описаны полностью. Настройки узкие, нет системной валидации/аудита.
- **Источники:** [Infrastructure/SettingsProvider.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Infrastructure/SettingsProvider.cs); [Infrastructure/Settings.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Infrastructure/Settings.cs); [PowAlertTelegramBot/Dockerfile](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Dockerfile); [WeatherForecastFetcher/Dockerfile](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/Dockerfile); [docs/01-current-state.md](01-current-state.md).
- **Разрыв:** Версионированное воспроизводимое развёртывание, независимые секреты, валидация параметров, сохранение оперативных настроек.
- **Предварительная проверка:** Развёртывание с чистого узла без старых файлов, проверка конфигурации и контролируемый перезапуск, подтверждение RTO.

### GAP-27. Изолированные среды и тестирование

**Требования:** INF-08–16. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-22,GAP-25,GAP-26.

- **AS-IS:** Есть тестовые проекты и настройки; изоляция БД и test bot не подтверждена, интеграционные тесты обращаются к внешним системам. Нет воспроизводимого staging.
- **Источники:** [UnitTests/SerializationTests.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/UnitTests/SerializationTests.cs); [IntegrationTests/MongoPersistenceTests.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/IntegrationTests/MongoPersistenceTests.cs); [IntegrationTests/YrNoWeatherTests.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/IntegrationTests/YrNoWeatherTests.cs); [.github/workflows/docker-ci.yml](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/.github/workflows/docker-ci.yml).
- **Разрыв:** Изолированные данные, фикстуры, CI-тесты и отдельные секреты; временная staging и research по необходимости.
- **Предварительная проверка:** Тесты проходят без production-доступа и реального погодного API; интеграционный тест на отдельной БД и тестовом боте.

### GAP-28. Инженерные и продуктовые административные операции

**Требования:** INF-32–40. **Статус:** N. **Связанные группы (не строгий порядок):** GAP-04,GAP-09,GAP-11,GAP-30.

- **AS-IS:** Нет административного CLI или UI, отчётов и штатных процедур. CRUD библиотеки не равен безопасной админ-команде.
- **Источники:** Дерево репозитория; [Core/Storage/MongoStorage.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Storage/MongoStorage.cs).
- **Разрыв:** R1 команды/отчёты и диагностика; R2 графический каталог, модерация, управление квотами и статусом.
- **Предварительная проверка:** Администратор выполняет штатную операцию без прямого редактирования MongoDB; неавторизованный запрос отклонён и аудит доступен.

### GAP-29. Доступность, деградация и восстановление процессов

**Требования:** REL-01–07,REL-25–32. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-03,GAP-13,GAP-19,GAP-26,GAP-30.

- **AS-IS:** Раздельные процессы снижают связанность, есть обработчики исключений; не доказаны автоматический запуск, политика восстановления, безопасное возобновление и SLO.
- **Источники:** [WeatherForecastFetcher/Program.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/Program.cs); [PowAlertTelegramBot/Services/PowderBotService.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Services/PowderBotService.cs); [PowAlertTelegramBot/Services/NotificationService.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Services/NotificationService.cs); [docs/01-current-state.md](01-current-state.md).
- **Разрыв:** Изолировать отказ, ограничить повторы, восстановить состояние, проверить функции после перезапуска; R2 офлайн-деградация.
- **Предварительная проверка:** Fault-injection API/БД/Telegram, аварийное завершение и reboot; полезные независимые функции продолжаются, критическое восстановление подтверждается.

### GAP-30. Наблюдаемость

**Требования:** REL-08–16. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-03,GAP-13,GAP-20,GAP-26.

- **AS-IS:** log4net и сообщения о работе присутствуют; нет доказательств структурированных метрик, health checks, внешнего мониторинга и бизнес-дашбордов.
- **Источники:** [PowAlertTelegramBot/log4net.config](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/log4net.config); [WeatherForecastFetcher/log4net.config](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/log4net.config); [WeatherForecastFetcher/Program.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/Program.cs); [docs/01-current-state.md](01-current-state.md).
- **Разрыв:** Минимальный набор сигналов свежести, доставки, обработки, ресурсов, резервных копий, расходов; внешняя проверка.
- **Предварительная проверка:** Искусственно остановить получение при живом процессе и убедиться, что это обнаружено; независимая проверка недоступности узла; Q-05/Q-13.

### GAP-31. Оповещение администратора

**Требования:** REL-17–24. **Статус:** N. **Связанные группы (не строгий порядок):** GAP-30.

- **AS-IS:** Ошибки логируются, но механизм эксплуатационных инцидентов и внешний независимый канал не обнаружены. Внешняя конфигурация не проверена.
- **Источники:** Дерево репозитория; [WeatherForecastFetcher/Program.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/Program.cs); [PowAlertTelegramBot/Services/PowderBotService.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Services/PowderBotService.cs).
- **Разрыв:** Оповещения по критичности и порогам, подавление дублей, восстановление и отчёты, независимость от отказавших компонентов.
- **Предварительная проверка:** Смоделировать падение VPS, Telegram и пропуск обновлений; один инцидент и сообщение о восстановлении; не требовать 24/7 дежурства.

### GAP-32. Производительность пользовательских операций

**Требования:** PERF-01–12. **Статус:** U. **Связанные группы (не строгий порядок):** GAP-05,GAP-14,GAP-16,GAP-34.

- **AS-IS:** Нет измерений p95. Синхронный Task.Result и запросы к БД создают риск; PWA отсутствует.
- **Источники:** [PowAlertTelegramBot/Providers/PowderDayMessageProvider.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Providers/PowderDayMessageProvider.cs); [Core/Storage/MongoWeatherStorage.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Storage/MongoWeatherStorage.cs); [docs/01-current-state.md](01-current-state.md).
- **Разрыв:** Сначала измерить R1, оптимизировать по профилю; в R2 локальные данные и неблокирующий UX, R3 сравнения.
- **Предварительная проверка:** Повторяемый сценарий с согласованным набором и устройством; p95 по таблице PERF, отдельный учёт внешних задержек.

### GAP-33. Производительность фоновой обработки

**Требования:** PERF-13–22. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-01,GAP-02,GAP-03,GAP-13,GAP-30.

- **AS-IS:** Последовательный проход, Thread.Sleep, новый HttpClient на запрос; доставка по периодическому циклу, нет измерений этапов и backlog.
- **Источники:** [WeatherForecastFetcher/Program.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/Program.cs); [WeatherForecastFetcher/YrNo/YrNoWeatherClient.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/YrNo/YrNoWeatherClient.cs); [PowAlertTelegramBot/Services/PowderBotService.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Services/PowderBotService.cs).
- **Разрыв:** Управляемое расписание/параллелизм, приоритеты, ограничение повторной обработки; измерение задержек, решение Q-02.
- **Предварительная проверка:** Измерить цикл/задержки под штатной нагрузкой; накопившийся backlog сокращается, архив не мешает текущим данным.

### GAP-34. Масштабирование и эффективность

**Требования:** PERF-23–31. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-01,GAP-19,GAP-32,GAP-33,GAP-36.

- **AS-IS:** Отдельные сборщик и бот, получение независимо от запросов. Нет расчётной верификации нагрузки, индексов по подтверждённым планам или тестов ёмкости.
- **Источники:** [WeatherForecastFetcher/Program.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/Program.cs); [Core/Storage/MongoWeatherStorage.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/Core/Storage/MongoWeatherStorage.cs); [PowAlertTelegramBot/Providers/PowderDayMessageProvider.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Providers/PowderDayMessageProvider.cs); [docs/01-current-state.md](01-current-state.md).
- **Разрыв:** Определить профиль R1, измерять и тестировать R2/R3; не вводить кластер без необходимости.
- **Предварительная проверка:** Тест с увеличением аудитории при неизменных точках не увеличивает погодные запросы; p95 и затраты на согласованном профиле.

### GAP-35. Технологическая платформа и регрессия

**Требования:** —. **Статус:** P. **Связанные группы (не строгий порядок):** GAP-25,GAP-27,GAP-19.

- **AS-IS:** Цель R1 — поддерживаемая платформа. Таргет netcoreapp3.1, контейнеры 6.0; тесты ограничены. Фактическая сборка не проверена.
- **Источники:** [PowAlertTelegramBot/PowAlertTelegramBot.csproj](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/PowAlertTelegramBot.csproj); [WeatherForecastFetcher/WeatherForecastFetcher.csproj](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/WeatherForecastFetcher.csproj); [PowAlertTelegramBot/Dockerfile](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/PowAlertTelegramBot/Dockerfile); [WeatherForecastFetcher/Dockerfile](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/Dockerfile); [UnitTests/SerializationTests.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/UnitTests/SerializationTests.cs); [docs/02-product-goals.md](02-product-goals.md).
- **Разрыв:** Выбрать поддерживаемую версию в проектировании, проверить совместимость драйвера/Telegram и бизнес-логику; не менять язык без основания.
- **Предварительная проверка:** Чистая сборка и регрессионные тесты существующих функций на изолированных данных; список известных несовместимостей.

### GAP-36. Бюджет и экономика эксплуатации

**Требования:** COST-01–10. **Статус:** U. **Связанные группы (не строгий порядок):** GAP-01,GAP-02,GAP-20,GAP-23,GAP-34.

- **AS-IS:** Фактические тарифы, затраты на хранение, лимиты API и выбранная инфраструктура не проверены; в коде нет бюджета и контроля расходов.
- **Источники:** [docs/01-current-state.md](01-current-state.md); [docs/02-product-goals.md](02-product-goals.md); [WeatherForecastFetcher/Program.cs](https://github.com/alexandrovda/PowPow/blob/7c4f5facd873bfe3f1b706cc7c472cdcd7de76cd/WeatherForecastFetcher/Program.cs).
- **Разрыв:** Рассчитать TCO и сценарии роста, выбрать доступные механизмы hard/soft limits, оповещения и правила ограничения необязательных расходов.
- **Предварительная проверка:** Расчёт всех статей и многолетнего роста; симуляция порогов 80/90/100%, сохранность архива и копий не нарушена.

## 4. Сохранить, модернизировать, создать

| Сохранить как основу | Модернизировать | Создать |
| --- | --- | --- |
| Разделение сбора прогнозов и пользовательского обслуживания | Модель прогнозов, истории и времени | RAW-архив и факты получения, происхождение |
| C# и доменные сущности как кандидаты к переиспользованию | Поддерживаемая платформа и зависимости, тестирование | Продуктовые события, административный аудит |
| Интерфейс погодного клиента | Расписание, обработка ошибок, ограничения запросов | Управляемая доставка уведомлений и состояние обработки |
| Telegram-команды и сценарии | Отделение расчётов от форматирования, устойчивость истории | PWA/Mini App и офлайн R2 |
| Существующие данные и внешний Atlas как исходное состояние | Миграции, конкурентные изменения и индексы по измерениям | Личные локации, квоты, расширенная аналитика R2 |
| Docker и текущая структура CI как заготовки | Разделение проверок и выпуска, secrets, deployment | Наблюдаемость бизнес-функций, внешнее оповещение, восстановление |
| Сезонная и прогнозная история | Семантика показателей, полнота и сопоставимость | Исследования и многомодельность R3 |

Не делать автоматического вывода о необходимости смены СУБД, языка, микросервисов, брокера или кластера. Переиспользование подтверждается тестами и сравнением вариантов архитектуры, а не таблицей.

## 5. Предлагаемый критический путь R1

Это зависимости и контрольные точки, не согласованный календарный план и не разрешение на изменение production.

1. **Безопасный исследовательский контур:** проверить текущий CI до merge, изолировать тестовые данные, уточнить способ безопасной сборки и выбранную поддерживаемую платформу. GAP-21/22/25/27/35.
2. **Проверка внешней осуществимости параллельно:** источник прогнозов, лицензия RAW, лимиты/горизонт, состояние Telegram, размещение и TCO, возможности независимых копий. GAP-01/20/36. Без подходящего источника нельзя возобновить надёжное накопление.
3. **Защита существующей истории:** инвентаризация схем и времени, проверенная копия, воспроизводимые миграции на изолированной выборке. GAP-15/18/19/20. Не изменять production до согласования и успешной проверки.
4. **Возобновление сбора:** получение → сохранение RAW → валидация → нормализация → сохранение версий. Изоляция ошибок, лимиты, актуальность, метрики, тестовые фикстуры. GAP-01/02/03/23/29/30/33.
5. **Восстановление пользовательской ценности:** регрессия Telegram, история и сезонные представления, профили, уведомления, первичная продуктовая аналитика и права. GAP-04/05/06/08/10/11/12/13/14/24/28.
6. **Допуск к эксплуатации:** проверка сценариев перезапуска, деградации, резервного восстановления, внешнего мониторинга, оповещений, бюджета, профиля нагрузки и применимых требований к данным. GAP-20/26/29/30/31/32/34/36. Затем отдельное решение владельца о выпуске.

Возможна параллельная работа и раннее накопление RAW после выполнения необходимых условий безопасности и лицензии. Ни запуск сборщика, ни перенос данных не санкционированы данным документом.

### 5.1. Контрольные точки

| Gate | Результат | Пример критериев |
| --- | --- | --- |
| A | Безопасное окружение | PR не публикует образ; тесты не имеют доступа к рабочей БД; проверена чистая сборка |
| B | Сохранность истории | проверено восстановление и миграция на изолированной копии, сохранены связи и семантика |
| C | Рабочий сбор | допустимый источник; сохраняются RAW и версии; отказ точки не останавливает цикл |
| D | Рабочий бот | регрессия сценариев, актуальность, рассылка с контролем повторов, защита профилей |
| E | Готовность эксплуатации | воспроизводимый запуск на чистом узле, наблюдаемость, проверка RPO/RTO, бюджет и условия данных |

R1 не обязан ожидать web-клиента и многомодельной аналитики, но его модель данных и контракты не должны препятствовать им. R2 зависит от идентичности точек, воспроизводимости расчётов и серверного доступа; R3 — от происхождения версий, сохранённого RAW и доступности независимых метеоданных.

## 6. Ключевые риски и вопросы для этапа 5

| Риск | Связь | Действие до решения |
| --- | --- | --- |
| Потеря или искажение наследуемой истории | Q-01/Q-11, GAP-15/19/20 | Проверка семантики дат/типов, восстановление, миграция на копии |
| Неподходящий погодный источник или права хранения | Q-04/Q-08, GAP-01/02/36 | Исследовать официальные условия, покрытие, API и стоимость |
| Неконтролируемые расходы растущего архива | Q-04/Q-10, GAP-02/09/36 | Модель объёма, хранения, копий, квот; не удалять автоматически |
| Сборка или CI публикуют неутверждённое | Q-12/Q-15, GAP-22/25/35 | Проверить контекст сборки и релизный контур; не сливать PR до безопасного решения |
| Повторная рассылка и устаревшие данные | Q-02/Q-09/Q-14, GAP-03/12/13 | Зафиксировать семантику события, свежести и измерения задержек |
| Персональные данные и локальная изоляция | Q-03/Q-07, GAP-10/16/24 | Проверить применимые обязательства до R1; ограничения офлайн до R2 |
| Недостижимые SLO или чрезмерная инфраструктура | Q-05/Q-06/Q-13, GAP-29–36 | Проверить метрики, профили, тарифы, выбрать минимальный набор механизмов |

Все Q-01–15 остаются открыты до подтверждения. Требования не изменялись. На этапе архитектуры нужны сравнимые кандидаты для: (a) жизненного цикла RAW/нормализованных данных, (b) организации вычислений и хранения, (c) фоновой обработки и доставки, (d) общего аналитического контракта и клиентской модели R2, (e) инфраструктуры, мониторинга и безопасности. Сначала исследовать внешние ограничения и исходные факты, затем ADR. Не считать данный документ выбором архитектуры или оценкой сроков.

## 7. Проверки документа

На этапе 4 автоматически проверены 535 уникальных ID, однократное основное распределение по 36 GAP, отсутствие неизвестных ID, суммы по релизам 254/248/33, корректность ссылок на связанные GAP. На этапе 5 добавлен DATA-41 в GAP-15; обновлены сводка и трассировка до 536 ID (255/248/33). DATA-41 проверяется миграцией и тестами UTC/локальных зон, включая DST и исходную семантику временных интервалов. Статусы, зависимости и критерии приёмки — предварительные инженерные оценки по статическому анализу, подлежат ревизии при фактической проверке.

[Оглавление](README.md).
