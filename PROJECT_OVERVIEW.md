# Test01 Inventory Project Overview

Краткое описание проекта для Git и ревью.

## Что реализовано

- Инвентарь на 50 слотов, из них 15 открыты по умолчанию.
- Добавление/стак/обмен предметов, перенос drag-and-drop между слотами.
- Разблокировка слотов по ценам из конфигурации.
- Подсчет веса только по открытым слотам.
- Игровые команды для тестового сценария (монеты, случайный предмет, патроны, выстрел, удаление).
- Попап с детальным описанием предмета.

## Архитектура

- **DI:** Zenject (`SceneContext` + `InventoryInstaller`).
- **Контракты:** интерфейсы в `Assets/Scripts/Inventory/Abstractions`.
- **Core:** доменные модели и сервисы в `Assets/Scripts/Inventory/Core`.
- **Data:** `ScriptableObject`-конфиги предметов и параметров UI/слотов.
- **Persistence:** JSON сохранения в `Application.persistentDataPath`.
- **UI/Gameplay:** MonoBehaviour-слой, получающий зависимости через `[Inject]`.

## Ключевые решения

- Конфигурационные SO оставлены data-only, бизнес-логика вынесена в core.
- Runtime-предметы собираются в `RuntimeItemRepository` без `ScriptableObject.CreateInstance`.
- Введен типобезопасный идентификатор `ItemId` вместо прямой работы со строками в доменной логике.
- Сохранение централизовано в `IInventorySaveService` + `InventorySaveService`.
- Автосохранение на паузе/выходе: `InventoryAutoSaveBehaviour`.

## Технологии

- Unity (C#)
- Zenject
- ScriptableObject catalogs
- JSON persistence
