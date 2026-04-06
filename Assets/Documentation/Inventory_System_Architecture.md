# Архитектура системы инвентаря (Test01)

Документ для сдачи тестового / ревью: как устроена логика, где точка входа, какие скрипты за что отвечают.  
Код: `Assets/Scripts/Inventory/`. Пространство имён: `Test01.Inventory` и вложенные (`.Data`, `.Persistence`, `.Bootstrap`, `.Gameplay`, `.UI`).

---

## 1. Идея в двух словах

- **Данные предметов** задаются **ScriptableObject**-каталогами и **ItemDatabase** (рантайм-словарь по `Id`).
- **Состояние сессии** (монеты, слоты, сколько слотов открыто) живёт в **`InventoryModel`**.
- **Правила** (добавление, стак, вес, разблокировка слотов, выстрел, удаление, DnD) — в **`InventoryService`**.
- **Сохранение** — JSON в **`Application.persistentDataPath`**, не PlayerPrefs.
- **UI** подписывается на **`CoinWallet.BalanceChanged`** и **`InventoryModel.StateChanged`** и читает данные через **`InventoryBootstrap`** (ссылки на `Model` / `Service`).

---

## 2. Точка входа: Bootstrap

**Класс:** `InventoryBootstrap` (`Bootstrap/InventoryBootstrap.cs`).

**Роль:** при старте сцены собрать цепочку зависимостей и загрузить сохранение.

| Шаг | Действие |
|-----|----------|
| `Awake` | Создать `JsonFileInventoryPersistence`, при отсутствии файла — `InventorySaveData.CreateNew()`. |
| | Создать `InventoryModel(saveData)` — внутри вызывается нормализация слотов (`SanitizeSlots`: пустые заблокированные слоты, согласованность `itemId`/`count` в открытых). |
| | Создать `ItemResolver(itemDatabase)`. |
| | Создать `InventoryService(model, resolver, slotUnlockConfig)`. |
| `OnApplicationQuit` / `OnApplicationPause(true)` | `Save()` → запись `model.ToSaveData()` в JSON. |

**`[DefaultExecutionOrder(-100)]`** — `Awake` выполняется раньше типичных UI-скриптов, чтобы к моменту `Start` у компонентов уже был готовый `Service` / `Model`.

**Публичные свойства для UI и команд:**

- `Service` → `InventoryService`
- `Model` → `InventoryModel`
- `ItemDatabase`, `SlotUnlockConfig`

**Поле в инспекторе:** `Item Database`, `Slot Unlock Config`, имя файла сохранения (по умолчанию `inventory_save.json`).

**Сцены:** сейчас предполагается **одна игровая сцена** с объектом, на котором висит `InventoryBootstrap`. Вынести Bootstrap в отдельную сцену можно через `DontDestroyOnLoad` и загрузку следующей сцены — в текущей реализации это не обязательно.

**Явный вызов сохранения** после геймплейных действий делается из **`GameplayCommandHandler`** и **`InventorySlotView`** (после разблокировки слота / успешного DnD), чтобы прогресс не терялся до выхода из приложения.

---

## 3. Схема зависимостей

```mermaid
flowchart TB
    subgraph Data[ScriptableObject]
        DB[ItemDatabase]
        Cat1[ProtectionItemsCatalog]
        Cat2[AmmoItemsCatalog]
        Cat3[WeaponsCatalog]
        Unlock[InventorySlotUnlockConfig]
        UIcfg[GameplayUIConfig]
    end

    subgraph Runtime[Рантайм]
        Boot[InventoryBootstrap]
        Pers[JsonFileInventoryPersistence]
        Model[InventoryModel]
        Wallet[CoinWallet]
        Res[ItemResolver]
        Svc[InventoryService]
    end

    subgraph UI[UI]
        Grid[InventoryGridView]
        Slot[InventorySlotView]
        Coins[CoinsBalanceView]
        Weight[InventoryWeightView]
        Popup[ItemDetailsPopup]
        Cmd[GameplayCommandHandler]
    end

    DB --> Res
    Boot --> Pers
    Boot --> Model
    Boot --> Res
    Boot --> Svc
    Model --> Wallet
    Svc --> Model
    Svc --> Res
    Svc --> Unlock
    Boot --> DB
    Boot --> Unlock

    Grid --> Boot
    Slot --> Boot
    Coins --> Boot
    Weight --> Boot
    Cmd --> Boot
    Grid --> Popup
    Slot --> Popup
```

---

## 4. Слои и папки

| Папка | Назначение |
|-------|------------|
| `Data/` | Enum `ItemType`, базовый `ItemDefinition`, каталоги и прокси-типы предметов, `ItemDatabase`, `InventorySlotUnlockConfig`, `GameplayUIConfig`. |
| `Persistence/` | DTO `InventorySaveData` / `InventorySlotSaveData`, интерфейс и `JsonFileInventoryPersistence`. |
| `Core/` | Константы, `CoinWallet`, `ItemResolver`, `InventoryModel`, `InventoryService`. |
| `Bootstrap/` | `InventoryBootstrap` — композиция и сохранение при выходе/паузе. |
| `Gameplay/` | `GameplayCommandHandler` — кнопки тестового сценария и логи в консоль. |
| `UI/` | Сетка слотов, один слот, монеты, вес, попап, форматирование текста описания. |

---

## 5. Основные скрипты (кратко)

### Данные (`Data/`)

| Файл | Роль |
|------|------|
| `ItemType.cs` | Тип предмета: Weapon, Head, Torso, Ammo. |
| `ItemDefinition.cs` | Абстрактная база: id, displayName, icon, type, weight, maxStack. |
| `ProtectionItemsCatalog.cs` + `ProtectionItemDefinition.cs` | Таблица защиты списком; рантайм-прокси под словарь БД. |
| `AmmoItemsCatalog.cs` + `AmmoItemDefinition.cs` | Аналогично для патронов. |
| `WeaponsCatalog.cs` + `WeaponItemDefinition.cs` | Аналогично для оружия. |
| `ItemDatabase.cs` | Ссылки на каталоги, `BuildLookup`, `TryGet(id)`. |
| `InventorySlotUnlockConfig.cs` | 35 цен для слотов 16–50. |
| `GameplayUIConfig.cs` | Диапазоны рандома монет/патронов для кнопок. |

### Ядро (`Core/`)

| Файл | Роль |
|------|------|
| `InventoryConstants.cs` | 50 слотов, 15 открыты по умолчанию. |
| `CoinWallet.cs` | Баланс, `TrySpend` / `Add` / `SetBalance`, событие `BalanceChanged`. |
| `ItemResolver.cs` | `TryGet(itemId)` через `ItemDatabase`. |
| `InventoryModel.cs` | Слоты, `UnlockedSlotCount`, `Wallet`, `StateChanged`, `ToSaveData`, санитизация при `Apply`. |
| `InventoryService.cs` | Добавление, полнота, вес (только открытые слоты), разблокировка по порядку, выстрел, случайное удаление, **`TryTransferSlots`** (DnD: перенос / стак / обмен). |

### Сохранение (`Persistence/`)

| Файл | Роль |
|------|------|
| `InventorySaveData.cs` | Монеты, `unlockedSlotCount`, массив из 50 слотов. |
| `IInventoryPersistence.cs` / `JsonFileInventoryPersistence.cs` | Чтение/запись JSON в `persistentDataPath`. |

### Сцена

| Файл | Роль |
|------|------|
| `InventoryBootstrap.cs` | См. раздел 2. |
| `GameplayCommandHandler.cs` | Кнопки: монеты, предмет, патроны, выстрел, удаление; форматы логов ТЗ; `Save` после успеха. |

### UI (`UI/`)

| Файл | Роль |
|------|------|
| `InventoryGridView.cs` | Спавн 50 `InventorySlotView`, подписка на `StateChanged` / `BalanceChanged`, общий `Refresh`. |
| `InventorySlotView.cs` | Отображение слота, разблокировка по клику, DnD (`IBeginDrag`/`IDrag`/`IEndDrag`), клик по предмету → попап; настройка raycast для дропа на пустые ячейки. |
| `CoinsBalanceView.cs` | Текст «Монеты: (N)». |
| `InventoryWeightView.cs` | Текст «Вес: (…)» через `Service.GetTotalWeight()`. |
| `ItemDetailsPopup.cs` | Окно с текстом описания, кнопка закрытия. |
| `ItemDescriptionFormatter.cs` | Сборка многострочного описания по типу предмета. |

---

## 6. Сохранение и целостность данных

- Файл: **`Application.persistentDataPath` + `saveFileName`**.
- При **`Apply`** после загрузки: **заблокированные** слоты очищаются; в **открытых** приводятся в порядок пары `itemId` / `count`.
- При **`ToSaveData`**: в закрытые слоты не пишутся предметы (в файле они пустые).
- **Вес** в `GetTotalWeight()` считается **только по открытым** слотам — совпадает с логикой добавления/удаления и UI.

---

## 7. Поток обновления UI

1. Любое изменение модели → `InventoryModel.NotifyChanged()` или `SetUnlockedSlotCount` / операции кошелька → **`StateChanged`** / **`BalanceChanged`**.
2. `InventoryGridView` и вьюхи монет/веса подписаны и вызывают **`Refresh`** / пересчёт текста.
3. Слоты не хранят своё состояние предмета: только отображают `Model.GetSlot(i)` и `ItemResolver`.

---

## 8. Drag-and-drop и попап (опциональный блок ТЗ)

- **Перенос на пустой слот**, **стак** одинаковых `itemId` до лимита `GetEffectiveMaxStack`, **обмен** разных предметов — `InventoryService.TryTransferSlots`.
- Поиск цели дропа: `RaycastAll` с **пропуском слота-источника** и отключение `raycastTarget` у иконки на время перетаскивания (чтобы луч не цеплялся за исходную ячейку).
- **Попап:** `ItemDetailsPopup` + `ItemDescriptionFormatter`; ссылка на попап передаётся из `InventoryGridView` в `Initialize` слота.

---

## 9. Что назначить в сцене (чеклист)

1. Объект с **`InventoryBootstrap`**: `Item Database`, `Slot Unlock Config`.
2. Объект с **`InventoryGridView`**: `Bootstrap`, префаб слота, `RectTransform` контейнера сетки, опционально **`Item Details Popup`**.
3. Объекты с **`GameplayCommandHandler`**, **`CoinsBalanceView`**, **`InventoryWeightView`** — ссылки на тот же `Bootstrap` и нужные тексты.
4. У **Canvas** инвентаря — **`Graphic Raycaster`**, в сцене — **Event System** (для кликов и DnD).
5. Префаб слота: `InventorySlotView`, иконка с **Raycast Target**, кнопка слота для **закрытых** ячеек, при необходимости отдельный `Image` рамки.

---

## 10. Связь с другим документом

Чеклист по ТЗ и расширенный список скриптов: **`InventoryTest_Checklist_And_Scripts.md`** в этой же папке.

---

*Версия документа: по состоянию репозитория Test01 (инвентарь + UI + сохранение + DnD + попап).*
