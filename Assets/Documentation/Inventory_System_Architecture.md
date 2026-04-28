# Архитектура системы инвентаря (Test01)

Документ для сдачи тестового / ревью: как устроена логика, где точка входа, какие скрипты за что отвечают.  
Код: `Assets/Scripts/Inventory/`. Пространство имён: `Test01.Inventory` и вложенные (`.Abstractions`, `.Data`, `.Persistence`, `.Bootstrap`, `.Gameplay`, `.UI`).

---

## 1. Идея в двух словах

- **Данные предметов** задаются **ScriptableObject**-каталогами и **`ItemDatabase`** (data-only, без бизнес-логики).
- **Рантайм-индексация предметов** (lookup по `Id`, списки по типам) собирается в **`RuntimeItemRepository`**.
- **Состояние сессии** (монеты, слоты, сколько слотов открыто) живёт в **`InventoryModel`**.
- **Правила** (добавление, стак, вес, разблокировка слотов, выстрел, удаление, DnD) — в **`InventoryService`**.
- **Сохранение** — JSON в **`Application.persistentDataPath`**, не PlayerPrefs.
- **DI/композиция** выполняется через **Zenject** (`SceneContext` + `InventoryInstaller`).
- **UI/Gameplay** получают зависимости через интерфейсы (`[Inject]`) и не зависят от `InventoryBootstrap`.

---

## 2. Точка входа: Zenject Installer

**Класс:** `InventoryInstaller` (`Bootstrap/InventoryInstaller.cs`), `InventoryAutoSaveBehaviour`.

**Роль:** при старте сцены собрать цепочку зависимостей, загрузить сохранение и связать интерфейсы с реализациями.

| Шаг | Действие |
|-----|----------|
| `InstallBindings` | Bind `ItemDatabase` и `InventorySlotUnlockConfig` из inspector instances. |
| | Bind `IInventoryPersistence -> JsonFileInventoryPersistence(saveFileName)`. |
| | Bind `InventoryModel` через `InventoryModelFactory` (загрузка JSON/save по умолчанию). |
| | Bind `IInventoryReadModel`, `IItemRepository`, `IItemResolver`, `IInventoryService`, `IInventorySaveService`. |
| Runtime | `InventoryAutoSaveBehaviour` вызывает `IInventorySaveService.Save()` в `OnApplicationPause(true)` и `OnApplicationQuit`. |

**Публичные свойства для UI и команд:**

- `IInventoryService` → бизнес-правила инвентаря
- `IInventoryReadModel` → состояние/события модели
- `IItemRepository` / `IItemResolver` → доступ к предметам
- `IInventorySaveService` → явное сохранение по событиям UI/Gameplay

**Поле в инспекторе:** `Item Database`, `Slot Unlock Config`, имя файла сохранения (по умолчанию `inventory_save.json`).

**Сцены:** в игровой сцене должен быть `SceneContext` с `InventoryInstaller`. Для автосохранения добавляется `InventoryAutoSaveBehaviour`.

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
        Ctx[SceneContext]
        Inst[InventoryInstaller]
        Pers[JsonFileInventoryPersistence]
        Model[InventoryModel]
        Wallet[CoinWallet]
        Repo[RuntimeItemRepository]
        Res[ItemResolver]
        Svc[InventoryService]
        SaveSvc[InventorySaveService]
        AutoSave[InventoryAutoSaveBehaviour]
    end

    subgraph UI[UI]
        Grid[InventoryGridView]
        Slot[InventorySlotView]
        Coins[CoinsBalanceView]
        Weight[InventoryWeightView]
        Popup[ItemDetailsPopup]
        Cmd[GameplayCommandHandler]
    end

    DB --> Repo
    Repo --> Res
    Ctx --> Inst
    Inst --> Pers
    Inst --> Model
    Inst --> Repo
    Inst --> Res
    Inst --> Svc
    Inst --> SaveSvc
    AutoSave --> SaveSvc
    Model --> Wallet
    Svc --> Model
    Svc --> Res
    Svc --> Unlock
    Inst --> DB
    Inst --> Unlock

    Grid --> Svc
    Grid --> Model
    Slot --> Svc
    Cmd --> Svc
    Cmd --> SaveSvc
    Coins --> Model
    Weight --> Model
    Weight --> Svc
    Grid --> Popup
    Slot --> Popup
```

---

## 4. Слои и папки

| Папка | Назначение |
|-------|------------|
| `Abstractions/` | Контракты: `IInventoryService`, `IInventoryReadModel`, `ICoinWallet`, `IItemResolver`, `IItemRepository`, `IInventorySaveService`. |
| `Data/` | Enum `ItemType`, базовый `ItemDefinition`, каталоги, `ItemDatabase` (только ссылки на каталоги), `InventorySlotUnlockConfig`, `GameplayUIConfig`. |
| `Persistence/` | DTO `InventorySaveData` / `InventorySlotSaveData`, интерфейс и `JsonFileInventoryPersistence`. |
| `Core/` | Константы, `ItemId`, `ItemData`, `CoinWallet`, `RuntimeItemRepository`, `ItemResolver`, `InventoryModel`, `InventoryModelFactory`, `InventoryService`, `InventorySaveService`. |
| `Bootstrap/` | `InventoryInstaller` (DI bindings), `InventoryAutoSaveBehaviour` (сохранение на pause/quit). |
| `Gameplay/` | `GameplayCommandHandler` — кнопки тестового сценария и логи в консоль. |
| `UI/` | Сетка слотов, один слот, монеты, вес, попап, форматирование текста описания. |

---

## 5. Основные скрипты (кратко)

### Данные (`Data/`)

| Файл | Роль |
|------|------|
| `ItemType.cs` | Тип предмета: Weapon, Head, Torso, Ammo. |
| `ItemDefinition.cs` | Абстрактная база: id, displayName, icon, type, weight, maxStack. |
| `ProtectionItemsCatalog.cs` | Таблица защиты списком (источник данных). |
| `AmmoItemsCatalog.cs` | Таблица патронов (источник данных). |
| `WeaponsCatalog.cs` | Таблица оружия (источник данных). |
| `ItemDatabase.cs` | Data-only контейнер ссылок на каталоги. |
| `InventorySlotUnlockConfig.cs` | 35 цен для слотов 16–50. |
| `GameplayUIConfig.cs` | Диапазоны рандома монет/патронов для кнопок. |

### Ядро (`Core/`)

| Файл | Роль |
|------|------|
| `InventoryConstants.cs` | 50 слотов, 15 открыты по умолчанию. |
| `CoinWallet.cs` | Баланс, `TrySpend` / `Add` / `SetBalance`, событие `BalanceChanged`. |
| `ItemId.cs` / `ItemData.cs` | Типобезопасные идентификаторы и runtime-модели предметов (без `ScriptableObject`-прокси). |
| `RuntimeItemRepository.cs` | Сборка runtime lookup по `ItemId`, списков по типам из конфиг-каталогов. |
| `ItemResolver.cs` | `TryGet(ItemId)` через `IItemRepository`. |
| `InventoryModel.cs` | Слоты, `UnlockedSlotCount`, `Wallet`, `StateChanged`, `ToSaveData`, санитизация при `Apply`. |
| `InventoryService.cs` | Добавление, полнота, вес (только открытые слоты), разблокировка по порядку, выстрел, случайное удаление, **`TryTransferSlots`** (DnD: перенос / стак / обмен). |
| `InventorySaveService.cs` | Единая точка явного сохранения через `IInventoryPersistence`. |

### Сохранение (`Persistence/`)

| Файл | Роль |
|------|------|
| `InventorySaveData.cs` | Монеты, `unlockedSlotCount`, массив из 50 слотов. |
| `IInventoryPersistence.cs` / `JsonFileInventoryPersistence.cs` | Чтение/запись JSON в `persistentDataPath`. |

### Сцена

| Файл | Роль |
|------|------|
| `InventoryInstaller.cs` | См. раздел 2 (Zenject bindings). |
| `InventoryAutoSaveBehaviour.cs` | Автосохранение на паузе/выходе. |
| `GameplayCommandHandler.cs` | Кнопки: монеты, предмет, патроны, выстрел, удаление; форматы логов ТЗ; `Save` после успеха через `IInventorySaveService`. |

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
4. Основные зависимости UI/Gameplay идут через интерфейсы (`IInventoryService`, `IInventoryReadModel`, `ICoinWallet`, `IInventorySaveService`) и `[Inject]`.

---

## 8. Drag-and-drop и попап (опциональный блок ТЗ)

- **Перенос на пустой слот**, **стак** одинаковых `itemId` до лимита `GetEffectiveMaxStack`, **обмен** разных предметов — `InventoryService.TryTransferSlots`.
- Поиск цели дропа: `RaycastAll` с **пропуском слота-источника** и отключение `raycastTarget` у иконки на время перетаскивания (чтобы луч не цеплялся за исходную ячейку).
- **Попап:** `ItemDetailsPopup` + `ItemDescriptionFormatter`; ссылка на попап передаётся из `InventoryGridView` в `Initialize` слота.
- Сохранение из `InventorySlotView` вызывается через делегат `saveAction`, который проксирует `IInventorySaveService.Save()`.

---

## 9. Что назначить в сцене (чеклист)

1. В сцене есть **`SceneContext`** с подключенным **`InventoryInstaller`**.
2. На объекте `InventoryInstaller` назначены поля: `Item Database`, `Slot Unlock Config`, `saveFileName`.
3. В сцене добавлен **`InventoryAutoSaveBehaviour`**.
4. Объект с **`InventoryGridView`**: префаб слота, `RectTransform` контейнера сетки, опционально **`Item Details Popup`**.
5. Объекты с **`GameplayCommandHandler`**, **`CoinsBalanceView`**, **`InventoryWeightView`**: только UI-ссылки (DI-зависимости подставляет Zenject).
6. У **Canvas** инвентаря — **`Graphic Raycaster`**, в сцене — **Event System** (для кликов и DnD).
7. Префаб слота: `InventorySlotView`, иконка с **Raycast Target**, кнопка слота для **закрытых** ячеек, при необходимости отдельный `Image` рамки.

---

## 10. Связь с другим документом

Чеклист по ТЗ и расширенный список скриптов: **`InventoryTest_Checklist_And_Scripts.md`** в этой же папке.

---

*Версия документа: по состоянию репозитория Test01 (Zenject + интерфейсы зависимостей + ItemId/ItemData + RuntimeItemRepository + UI + сохранение + DnD + попап).*
