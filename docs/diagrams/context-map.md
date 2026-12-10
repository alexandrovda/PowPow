# Context Map

```mermaid
flowchart TB
  EX["Weather Provider (external)"] -->|"ACL"| WD["Weather Data"]
  L["Locations"] -->|"Point lifecycle (Published Language)"| WD
  WD -->|"ForecastSnapshotStored / CurrentForecastChanged"| WA["Weather Analytics"]
  WA -->|"WeatherSummaryUpdated R1 / Snowfall events R2"| N["Notifications"]
  I["Identity and Access"] -->|"Identity / status public contract"| N
  L -->|"Catalog / reference contract"| N
  WD -->|"Historical dataset contract"| R["Weather Research"]
  WA -->|"Analysis result contract"| R
  U["Application Use Cases"] -->|"Activity facts"| PA["Product Analytics"]
  U -->|"Authorized use cases"| I
  U -->|"Queries / settings"| L
  U -->|"Queries"| WA
  U -->|"Subscription use cases"| N

```

Стрелки — направления передачи данных/использования публичных контрактов, не ссылки проектов. Издатель событий не зависит от получателя. Внутренние доменные модели не разделяются; ACL преобразует модель поставщика. Product Analytics не является критичной зависимостью основных функций.

Weather Data и Weather Analytics — core. Locations, Notifications, Product Analytics — supporting; Identity & Access — generic; Research — исследовательская область. Weather Worker владеет фоновыми погодными изменениями, Application Host — остальными контекстами и чтением. Research Tools — изолированный экспорт/исследования.

[Архитектура](../05-architecture.md), [ADR-005](../adr/005-domain-and-read-models.md).
