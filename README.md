# Лисья тропа

Пиксельный платформер на Unity 2022.3 LTS для Windows. Лис ищет дорогу домой. Чтобы открыть дверь, нужно собрать четыре кристалла на Солнечном берегу и пять на Лиловых скалах.

## Что реализовано

| Часть игры | Как работает | Где смотреть |
| --- | --- | --- |
| Управление лисом | Плавный разгон, прыжок с проверкой земли и рывок сквозь врагов. Рывок восстанавливается за 1,25 секунды. | [Fox.cs](Assets/Scripts/Fox.cs) |
| Здоровье и ловушки | Три сердца, мигание и секунда неуязвимости после удара. При падении лис возвращается на безопасное место. | [Health.cs](Assets/Scripts/Health.cs) · [Contact.cs](Assets/Scripts/Contact.cs) |
| Противники | Опоссумы патрулируют платформы и разворачиваются у края. Орлы меняют высоту в полёте. | [Patrol.cs](Assets/Scripts/Patrol.cs) |
| Два уровня | На первом уровне игрок осваивает прыжки и рывок. На втором нужно обходить воздушные патрули и искать путь на верхние площадки. | [Сцены](Assets/Scenes) · [Расстановка объектов](Assets/Editor/Landscape.cs) |
| Игровой цикл | Кристаллы открывают выход. Очки переходят на следующий уровень. После победы или поражения можно начать заново. | [Game.cs](Assets/Scripts/Game.cs) |
| Интерфейс и камера | Меню, пауза, громкость, счётчики, индикатор рывка, плавное слежение и параллакс фона. | [Overlay.cs](Assets/Scripts/Overlay.cs) · [Follow.cs](Assets/Scripts/Follow.cs) |

## Запуск

Откройте проект в Unity Hub через Unity **2022.3.62f3**, загрузите [Title.unity](Assets/Scenes/Title.unity) и нажмите **Play**. Для первой загрузки пакетов нужны Git и интернет.

**A / D** или **← / →** — бег · **Пробел** — прыжок · **Shift** или **ЛКМ** — рывок · **Esc** — пауза.

## Проверка прохождения

[Тест в Play Mode](Assets/Scripts/Replay.cs) передаёт команды движения, прыжка и рывка контроллеру лиса. В контрольном прогоне собраны все 9 кристаллов, итоговый счёт — 1700 очков.

<details>
<summary>Графика, музыка и шрифты</summary>

Графика — [Sunny Land](https://opengameart.org/content/sunny-land-2d-pixel-art-pack) от Luis Zuno и [Pixel Hearts](https://opengameart.org/content/pixel-hearts) от TokyoGeisha. [Музыка](https://opengameart.org/content/5-chiptunes-action) и [звуки](https://opengameart.org/content/512-sound-effects-8-bit-style) — Juhani Junkala. Эти материалы распространяются по CC0. Шрифты — [Press Start 2P и Tiny5](Assets/Fonts/OFL.txt).

</details>
