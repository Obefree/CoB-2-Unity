# CoB-2-Unity

Чистая версия логики Call of Blades под перенос в Unity.

## Цели
- Отделить **движок правил** от UI.
- Делать всё **объектно**: `Card`, `Zone`, `PlayerState`, `GameState`, `Actions`, `Effects`.
- Минимизировать “магические” зависимости, дубли кода и лишние запросы.

## Структура
- `Assets/Scripts/Core/` — чистое ядро (без Unity API где возможно)
- `Assets/Scripts/Runtime/` — Unity-обвязка (загрузка данных, запуск демо)
- `Assets/StreamingAssets/Data/` — данные (можно подменять при сборке)

## Быстрый старт
1. Откройте папку как Unity project.
2. Запустите сцену/компонент `GameBootstrap` (будет добавлено дальше).

## CoB-2-Unity

Чистая версия Call of Blades для будущего переноса в Unity.

### Цель
- **Отделить логику игры от UI**: ядро “движка” (карты/зоны/состояние/действия/эффекты) должно работать без сцены и без сетевых запросов.
- **Объектная модель**: `CardDefinition`, `CardInstance`, `Zone`, `PlayerState`, `GameState`, `GameEngine`.
- **Экономно**: никаких автопредзагрузок картинок, никаких Google Sheets, никаких cache-bust — данные локально (TextAsset/Resources).

### Структура
- `Assets/CoB/Scripts/Core/` — ядро движка
- `Assets/CoB/Scripts/IO/` — загрузка данных (JSON) в определения карт
- `Assets/Resources/` — sample JSON (маленький, для проверки)

### Быстрый старт (в Unity)
1. Открой Unity Hub → **Add project from disk** → выбери эту папку.
2. Открой сцену (можно пустую) и добавь компонент `CoBEngineRunner` на любой GameObject.
3. Нажми Play — увидишь лог в Console.

### Данные карт
Сейчас используется упрощённый формат (см. `Assets/Resources/cards_sample.json`), чтобы:
- не тащить огромный `unified_cards_cob_3.8.json` в репозиторий
- не тратить время на тяжёлый парсинг на старте

Позже добавим конвертер из текущего unified JSON в этот формат.

