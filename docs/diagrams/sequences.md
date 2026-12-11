# Сценарии и границы согласованности

## 1. Получение, сохранение и публикация

```mermaid
sequenceDiagram
  participant A as Weather Acquisition
  participant P as Provider API
  participant S as S3 RAW
  participant D as MongoDB
  participant O as Outbox Publisher
  participant B as RabbitMQ
  A->>P: Запрос прогноза
  P-->>A: Исходный ответ
  A->>S: Сохранить RAW + metadata + checksum
  S-->>A: Подтверждение записи и проверка
  A->>A: Нормализация и валидация
  A->>D: Локальная транзакция snapshot + current + event + pending
  D-->>A: Commit
  O->>D: Claim pending / read event
  O->>B: Publish persistent, mandatory
  B-->>O: Confirm / routing outcome
  O->>D: Mark Published при успешной публикации

```

При ошибке S3 не публикуем новый снимок; при сбое DB после RAW остаётся восстанавливаемый артефакт. CurrentForecastChanged создаётся только при смене текущей версии; ForecastSnapshotStored отражает сохранение снимка. Утрата confirm допускает повтор с тем же EventId.

## 2. Обработка и создание нового факта

```mermaid
sequenceDiagram
  participant B as RabbitMQ
  participant C as Consumer
  participant D as MongoDB
  B->>C: Event (self-contained)
  C->>D: Проверка состояния / claim
  alt Уже завершено
    C-->>B: ACK без повторного эффекта
  else Требуется обработка
    C->>C: Вычисление вне транзакции
    C->>D: Атомарная проверка + result + Inbox + новые event/outbox
    D-->>C: Commit
    C-->>B: ACK
  end

```

Дубли и конкурентность: unique key, атомарность, optimistic revision/fencing. При ошибке bounded retry или диагностика/DLQ; durable state не теряется. Latest consumer не перезаписывает свежую версию; all-events сохраняет историю.

## 3. Доставка уведомления

```mermaid
sequenceDiagram
  participant B as RabbitMQ
  participant D as Notification Delivery
  participant M as MongoDB
  participant T as Telegram API
  B->>D: NotificationCreated
  D->>M: Зафиксировать delivery job и Inbox атомарно
  M-->>D: Commit
  D-->>B: ACK
  D->>M: Claim job, проверить актуальность/права/срок
  alt Устарело или запрещено
    D->>M: Cancelled / terminal state
  else Допустимо
    D->>T: Send (вне транзакции)
    alt Подтверждено
      T-->>D: Success
      D->>M: Delivery result + event + Outbox
    else Ответ неизвестен / ошибка
      D->>M: Unknown / retry / terminal согласно политике
    end
  end

```

Отправка внешнему API не атомарна с БД; возможен дубль, если ответ потерян. Исторический Replay не создаёт реальную delivery. Уточнить границу PERF-17/NTF-26 (Q-02). ACK относится к устойчивой регистрации работы, а не гарантии доставки Telegram.

## 4. Восстановление после потери брокера

```mermaid
flowchart TD
  F["Обнаружен отказ / потеря RabbitMQ"] --> T["Восстановить topology из конфигурации"]
  T --> R["Reconciliation: Journal + Consumer Registry + Consumer States"]
  R --> Q{"Нужны ещё обработки?"}
  Q -->|"Да"| P["Повторно опубликовать исходный EventId"]
  P --> C["Consumers: dedup / freshness / commit"]
  C --> R
  Q -->|"Нет"| V["Проверить completeness / lag / health"]

```

Registry задаёт действующие подписки, границы и режимы. Published не доказывает Completed. Очистка Inbox только с эквивалентным durable checkpoint; алгоритм watermark и подключение нового потребителя ещё проектируются. Не создавать непрерывный бесконтрольный republish.

## 5. R2: атомарное обновление offline-набора

```mermaid
flowchart TD
  A["Предыдущий валидный набор активен"] --> B["Запрос нового manifest / version"]
  B --> C["Скачать во временное поколение"]
  C --> D{"Checksum, schema, completeness OK?"}
  D -->|"Нет / сеть потеряна"| A
  D -->|"Да"| E["Атомарно активировать новое поколение"]
  E --> F["Offline чтение / расчёты"]

```

Публичные и личные данные разделены, logout очищает личные; браузер может удалить локальные данные вне контроля приложения. Проверять PWA холодный старт на реальных устройствах.

[Архитектура](../05-architecture.md), [ADR-002](../adr/002-events-and-recovery.md).
