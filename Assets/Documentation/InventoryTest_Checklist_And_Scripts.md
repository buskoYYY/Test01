# Тестовое Junior Unity (инвентарь): чеклист и список скриптов

Документ для подготовки к реализации. ТЗ: Notion (Unity 2022.3.62, Android, Portrait, сохранение **без PlayerPrefs**).

---

## Чеклист

### Проект и сдача
- [ ] Unity **2022.3.62**, билд **Android**, **Portrait**
- [ ] Подключить выданные ассеты
- [ ] Только функционал из ТЗ + опциональные пункты по возможности
- [ ] Указать **время** выполнения
- [ ] **Git**-репозиторий + ссылка
- [ ] README: сцена, конфиги, способ сохранения

### Данные и конфиги (удобное редактирование)
- [ ] Все предметы и параметры из ТЗ вынесены в **ScriptableObject** (или эквивалент), без «магических строк» в коде где возможно
- [ ] Настраиваемая **цена разблокировки** каждого слота (16–50), по порядку
- [ ] Таблицы: защита (Protection, Weight, MaxStack, Cap), патроны, оружие (Damage, AmmoID, …)

### Монеты
- [ ] Начисление и расход по действиям из ТЗ
- [ ] Нельзя потратить при недостатке монет
- [ ] Баланс сохраняется между сессиями (**не PlayerPrefs**)

### Инвентарь — логика
- [ ] **50** слотов, сетка **5** в ряд, **ScrollRect**
- [ ] Старт: пусто; **15** слотов открыты
- [ ] Слоты **16–50**: разблокировка **строго по порядку** за монеты
- [ ] Клик по **заблокированному** слоту при достаточном балансе → разблокировка
- [ ] Стаки, **MaxStack**, для защиты — **Cap**
- [ ] При количестве **1** в слоте — **не показывать** число стака
- [ ] **Общий вес** считается и обновляется

### Инвентарь — сохранение
- [ ] Содержимое слотов и количества в стаках
- [ ] Позиции предметов по слотам
- [ ] Состояние разблокированных слотов

### UI (референс)
- [ ] Три зоны: **верх** — 4 действия; **середина** — монеты / добавить монеты / вес; **низ** — сетка
- [ ] Монеты и вес в UI всегда актуальны
- [ ] После любой кнопки геймплея — обновление отображения инвентаря

### Кнопки и логи в консоль (форматы из ТЗ)
- [ ] **Добавить монеты** — 9–99, `Добавлено ([количество]) монет`
- [ ] **Добавить предмет** — случайный weapon/head/torso → слот или `Инвентарь полон`
- [ ] **Добавить патроны** — 10–30, тип случайный; логика стаков по ТЗ; или `Инвентарь полон`
- [ ] **Выстрел** — случайное оружие из инвентаря; ошибки `Нет патронов для [оружие]` / `Нет оружия`
- [ ] **Удалить предмет** — случайный непустой разблокированный слот или `Инвентарь пуст`

### Опционально
- [ ] Drag-and-drop между слотами
- [ ] Стакание при DnD
- [ ] Обмен местами при DnD
- [ ] Попап с полной информацией о предмете по клику

---

## ScriptableObject (рекомендуемый набор)

| Ассет | Назначение |
|--------|------------|
| `ItemType` (enum в коде + ссылки в SO) | Weapon, Head, Torso, Ammo |
| `ItemDefinition` (базовый SO) | Общие поля: id, displayName, icon, type, weight, maxStack |
| `ProtectionItemDefinition` : ItemDefinition | + protection, cap (если по ТЗ отдельно) |
| `AmmoItemDefinition` : ItemDefinition | тип патронов, связь с weapon по AmmoID |
| `WeaponItemDefinition` : ItemDefinition | + damage, ссылка/строка ammoId |
| `ItemDatabase` | Списки всех предметов или отдельные массивы по категориям |
| `InventorySlotUnlockConfig` | Массив из 35 цен для слотов 16–50 (или 50 значений с пометкой «бесплатно» для 1–15) |
| `GameplayUIConfig` (опционально) | Диапазоны рандома (монеты 9–99, патроны 10–30) — чтобы не хардкодить |

*Альтернатива:* один `ItemDefinition` с enum-типом и опциональными полями (damage, ammoRef, protection, cap) — проще, но хуже для валидации в инспекторе.

---

## Скрипты (рекомендуемый набор)

### Данные и сохранение
| Скрипт | Назначение |
|--------|------------|
| `InventorySaveData` (Serializable) | Монеты, массив слотов (itemId + count), флаги/число разблокированных слотов |
| `IInventoryPersistence` + `JsonFileInventoryPersistence` | Запись/чтение в `Application.persistentDataPath` (или BinaryFormatter — по желанию, JSON проще отлаживать) |
| `GameSessionState` / `InventoryModel` | Текущее состояние: баланс, слоты, разблокировки; методы Add/Remove/CanSpend |

### Логика инвентаря
| Скрипт | Назначение |
|--------|------------|
| `InventoryService` или `InventoryController` | Правила: первый свободный слот, стакание патронов по ТЗ, разблокировка по порядку, расчёт веса |
| `CoinWallet` | Баланс, TrySpend, Add; событие OnChanged для UI |
| `ItemResolver` | По id из сохранения находит `ItemDefinition` в `ItemDatabase` |

### UI
| Скрипт | Назначение |
|--------|------------|
| `InventoryScreenView` | Корень экрана: подписки на модель, обновление сетки и статов |
| `InventorySlotView` | Один слот: иконка, счётчик, замок, цена; клик → запрос разблокировки или (опционально) детали |
| `GameplayActionsPanel` | 4 верхние кнопки → вызовы команд + `Debug.Log` |
| `StatsBarView` | Монеты, вес, кнопка «Добавить монеты» |
| `InventoryGridBinder` | Создаёт/пулит 50 `InventorySlotView`, прокидывает индекс слота |

### Ввод / геймплей-команды (удобно тестировать)
| Скрипт | Назначение |
|--------|------------|
| `GameplayCommandHandler` / `CheatInventoryActions` | Методы: AddRandomCoins, AddRandomItem, AddRandomAmmo, ShootRandom, RemoveRandom; все логи в формате ТЗ |

### Точка входа
| Скрипт | Назначение |
|--------|------------|
| `InventoryBootstrap` / `GameCompositionRoot` | Создаёт/находит сервисы, загружает сохранение при старте, сохраняет при выходе или после действий |

### Опционально (DnD / попап)
| Скрипт | Назначение |
|--------|------------|
| `InventoryDragController` | IBeginDrag / IDragHandler / IEndDrag между слотами |
| `ItemDetailsPopup` | Показ полей из `ItemDefinition` |

---

## Минимальная связка (зависимости)

```
ItemDatabase (SO) ──► InventoryService ──► InventorySaveData ◄──► JsonFilePersistence
                              │
                              ├── CoinWallet
                              └── InventoryScreenView / SlotViews / StatsBar / ActionsPanel
```

---

## Реализованные скрипты (`Assets/Scripts/Inventory`)

Кратко: что за файл и зачем. Пространство имён: `Test01.Inventory` (и вложенные `.Data`, `.Persistence`, `.Bootstrap`, `.Gameplay`, `.UI`).

### Данные (`Data/`)

| Скрипт | Назначение |
|--------|------------|
| `ItemType.cs` | Enum типов предмета: Weapon, Head, Torso, Ammo. |
| `ItemDefinition.cs` | Абстрактный базовый SO: id, displayName, icon, itemType, weight, maxStack. |
| `ProtectionItemsCatalog.cs` | SO-каталог защиты: список строк (Id, слот Head/Torso, protection, weight, maxStack, icon); enum `ProtectionSlotType`. |
| `ProtectionItemDefinition.cs` | Рантайм-описание одной строки защиты из каталога (прокси, не отдельный .asset на предмет). |
| `AmmoItemsCatalog.cs` | SO-каталог патронов: строки Id, Type (`AmmoEntryType`), weight, maxStack, icon. |
| `AmmoItemDefinition.cs` | Рантайм-описание патрона из каталога + `CatalogEntryType`. |
| `WeaponsCatalog.cs` | SO-каталог оружия: строки Id, Type (`WeaponEntryType`), damage, ammoId, weight, maxStack, icon. |
| `WeaponItemDefinition.cs` | Рантайм-описание оружия из каталога + damage, ammoId, `CatalogEntryType`. |
| `ItemDatabase.cs` | Ссылки на три каталога + оружие/патроны/защита; сборка словаря по Id и рантайм-прокси при `BuildLookup`. |
| `InventorySlotUnlockConfig.cs` | SO: 35 цен разблокировки слотов 16–50 (`GetPriceForSlotIndex`). |
| `GameplayUIConfig.cs` | SO: диапазоны рандома монет и патронов для тестовых кнопок. |

### Ядро (`Core/`)

| Скрипт | Назначение |
|--------|------------|
| `InventoryConstants.cs` | Константы: 50 слотов, 15 открыты по умолчанию. |
| `CoinWallet.cs` | Баланс монет, `TrySpend` / `Add` / `SetBalance`, событие `BalanceChanged`. |
| `ItemResolver.cs` | Поиск `ItemDefinition` по строковому id через `ItemDatabase`. |
| `InventoryModel.cs` | Состояние сессии: кошелёк, слоты, число разблокированных слотов, `StateChanged`, сериализация в `InventorySaveData`. |
| `InventoryService.cs` | Правила: добавление/стаки, полнота инвентаря, вес, разблокировка следующего слота, выстрел/расход патронов, случайное удаление; доступ к `ItemResolver`. |

### Сохранение (`Persistence/`)

| Скрипт | Назначение |
|--------|------------|
| `InventorySaveData.cs` | DTO для JSON: монеты, `unlockedSlotCount`, массив слотов (itemId + count). |
| `IInventoryPersistence.cs` | Интерфейс загрузки/сохранения. |
| `JsonFileInventoryPersistence.cs` | Файл в `Application.persistentDataPath` через `JsonUtility`. |

### Сцена и команды

| Скрипт | Назначение |
|--------|------------|
| `InventoryBootstrap.cs` (`Bootstrap/`) | Загрузка/сохранение при старте и выходе, сборка модели, резолвера и сервиса; публичные `Service`, `Model`, `ItemDatabase`, `SlotUnlockConfig`. |
| `GameplayCommandHandler.cs` (`Gameplay/`) | Методы под UI-кнопки: монеты, случайный предмет/патроны, выстрел, удаление; логи в формате ТЗ; вызов `Save`. |

### UI (`UI/`)

| Скрипт | Назначение |
|--------|------------|
| `CoinsBalanceView.cs` | Текст «Монеты: (N)», подписка на `CoinWallet.BalanceChanged`. |
| `InventorySlotView.cs` | Один слот: пустой / иконка+стак (число только при count > 1) / замок+цена; клик по закрытому слоту — попытка разблокировки. |
| `InventoryGridView.cs` | Создаёт 50 экземпляров префаба слота под `GridLayoutGroup`, подписка на изменения модели и кошелька, общий refresh. |

---

## Напоминание по ТЗ

- Сохранение: **не PlayerPrefs** → файл в `persistentDataPath`, PlayerPrefs только если ТЗ явно разрешит (сейчас — нет).
- После правок документа можно перенести файл в репозиторий тестового проекта, если он не в папке `Dice`.
