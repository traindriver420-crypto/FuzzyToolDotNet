# FuzzyToolDotNet

Учебное приложение нечёткой логики на **VB.NET** (Windows Forms, .NET Framework 4.6.2). Можно задавать лингвистические переменные, смотреть функции принадлежности, строить правила и сохранять базу знаний в JSON.

![Главное окно FuzzyToolDotNet](docs/images/main-window.png)

## Возможности

- Термы Z, S, P (трапеция), L (треугольник) и произвольная кусочно-линейная функция
- График функции принадлежности выбранного терма
- T-норма и S-норма, вывод в стиле Mamdani, дефаззификация центроидом
- Сохранение и загрузка пресета: переменные и список правил

Окно мониторинга станций в этой ветке отключено. Оно сохранено в ветке `archive`.

## Скриншоты

Пресет [`examples/sample-preset.json`](examples/sample-preset.json): при `x = 0` правило `Temp.cold then Fan.fast` даёт центроид около 79.6.

![Главное окно с загруженным пресетом](docs/images/main-window.png)

![Функция принадлежности Temp.cold](docs/images/membership.png)

![Список правил](docs/images/rules.png)

![Вывод и центроид](docs/images/inference.png)

## Структура

```text
FuzzyToolDotNetLib/     ядро: переменные, вывод, JSON
Application/            Windows Forms
FuzzyToolDotNet.Tests/  MSTest
examples/               пример пресета
```

```mermaid
flowchart LR
    UI["Application"] --> LIB["FuzzyToolDotNetLib"]
    TESTS["FuzzyToolDotNet.Tests"] --> LIB
    LIB --> PRESET["JSON-пресет"]
```

Поток вывода:

```mermaid
flowchart LR
    RULE["Правило IF THEN"] --> PARSE["Разбор"]
    PARSE --> FIRE["Степень срабатывания"]
    FIRE --> CLIP["Усечение консеквента"]
    CLIP --> COG["Центроид"]
```

## Сборка

Нужны Visual Studio 2022 и .NET Framework 4.6.2 или новее (на машине без пакета 4.6.2 собирайте с `TargetFrameworkVersion=v4.8`).

```text
FuzzyToolDotNet.sln
```

Запускаемый файл после сборки Debug:

```text
Application\bin\Debug\Application.exe
```

Тесты:

```text
vstest.console.exe FuzzyToolDotNet.Tests\bin\Debug\FuzzyToolDotNet.Tests.dll
```

Пакеты MSTest указаны в `FuzzyToolDotNet.Tests\packages.config`.

## Как пользоваться

1. Добавьте лингвистическую переменную и термы.
2. Выберите терм и нажмите **График терма** или дважды щёлкните по нему.
3. Соберите правило, например:

```text
LP0.low and LP1.high then LP2.medium
```

4. **Вывод** строит график. **Сохранить** и **Загрузка** работают с JSON. Каталог по умолчанию — `presets` рядом с программой. Эта папка не коммитится. Пример файла: [`examples/sample-preset.json`](examples/sample-preset.json).

## База SQL Server

Кнопка «БД» и окно мониторинга станций убраны из главного окна. Версия с ними лежит в ветке `archive`.

Формы редактора SQL по-прежнему есть в проекте, но с главного окна не открываются. Строки подключения лежат в `Application\App.config`: локальный SQL Server, Windows-аутентификация, без пароля (`FUZZY`, `DATASTORE`, `ERMILOV`). Не коммитьте пароли.

## Что не публикуется

`.gitignore` исключает сборки (`bin`, `obj`), каталог Visual Studio (`.vs`), пакеты NuGet, сертификаты `*.pfx`, локальные пресеты и файлы баз `*.mdf` / `*.ldf`.

## Автор

Ermilov A.E., 2018. Ядро вынесено в `FuzzyToolDotNetLib`, пресеты хранятся в JSON, вывод покрыт тестами MSTest.
