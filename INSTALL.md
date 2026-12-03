# Установка и запуск на macOS

## Получить проект

Понадобятся Git и **.NET 10 SDK**. Для Mac с чипом Apple Silicon выберите **Arm64**, для Mac с Intel — **x64**. Для работы в VS Code установите расширение **C# Dev Kit**. [Установка .NET на macOS](https://learn.microsoft.com/dotnet/core/install/macos)

```bash
git clone https://github.com/Sywice/belikov-ki25.git
cd belikov-ki25
```

В VS Code откройте папку `belikov-ki25`. Команды ниже выполняйте из корня репозитория.

## Зависимости

| Где указаны | Что используется |
| --- | --- |
| [Project.csproj](Project/Project.csproj) | Meziantou.Analyzer для статического анализа |
| [Tests.csproj](Project/Tests/Tests.csproj) | xUnit и Microsoft.NET.Test.Sdk для тестов, Coverlet для покрытия |
| [dotnet-tools.json](dotnet-tools.json) | `dotnet-counters` для динамического анализа и `dotnet-trace` для профилирования |

## Сборка и запуск

```bash
dotnet build Project/Project.csproj -c Release
```

Для графа положите `input.txt` в папку `Project/`. Для первого запуска хватит двух рёбер.

```text
A -> B
B -> C
```

Запустите приложение из этой папки, чтобы оно нашло файл.

```bash
cd Project
dotnet run -c Release
```

Пункт **3** строит матрицу инцидентности, **0** завершает программу. В подписи пункта 3 может быть указано `graph.txt`, но программа читает `input.txt`.

<a name="tests"></a>

### Пункты меню

Для пунктов **1–3** входной файл называется `input.txt`. При запуске из папки `Project/` это `Project/input.txt`. Содержимое файла зависит от выбранного пункта. Для пунктов **1** и **2** положите по одной записи на строку, без заголовков и пустых строк.

| Пункт | Что делает | Пример строки |
| --- | --- | --- |
| **1. Топливо** | `FuelParse` разбирает цену, дату в формате `yyyy.MM.dd` и тип топлива. Программа добавляет запись в список и выводит тип, дату и цену. | `55.5 2026.10.14 АИ-95` |
| **2. АЗС** | `StationParse` берёт первые два числа как координаты X и Y. Программа добавляет АЗС в список и выводит название и координаты. | `50.2 -30.5 АЗС-1` |
| **3. Граф** | Читает рёбра и печатает матрицу инцидентности. В подписи меню указано `graph.txt`, но программа читает `input.txt`. | `A -> B` |
| **0. Выход** | Завершает программу. | |

В числах можно использовать точку или запятую. Тип топлива и название АЗС указывайте одним словом, поскольку [парсеры](Project/Parsers.cs) разбивают строки по пробелам.

> В текущем [Program.cs](Project/Program.cs) пункты **1** и **2** останавливаются до разбора. При существующем `input.txt` условие `File.Exists("input.txt")` выводит «Файл input.txt не найден». Чтобы чтение заработало, в обоих обработчиках нужно заменить условие на `!File.Exists("input.txt")`.

<a name="tests"></a>

## Тесты и покрытие

Запустите тесты из корня репозитория.

```bash
dotnet test Project/Tests/Tests.csproj -c Release
dotnet test Project/Tests/Tests.csproj -c Release --collect:"XPlat Code Coverage"
```

Отчёт Coverlet `coverage.cobertura.xml` появится в `Project/Tests/TestResults/`.

<a name="profiling"></a>

## Профилирование

Установите профайлер в `artifacts/tools/`. Версия совпадает с указанной в манифесте.

```bash
dotnet tool install dotnet-trace --tool-path artifacts/tools --version 10.0.750501
```

Для опыта возьмите корректный граф с несколькими сотнями рёбер. Команда ниже создаёт пример на 360 рёбер. Сохраните прежний `Project/input.txt`, затем скопируйте в него содержимое примера.

```bash
awk 'BEGIN { for (i = 0; i < 180; i++) { printf "V%03d -> V%03d\n", i, (i+1)%180; printf "V%03d -> V%03d\n", i, (i+17)%180 } }' > artifacts/graph-360.txt
```

1. В первом терминале перейдите в `Project/`, выполните `dotnet run -c Release` и оставьте приложение в меню.
2. Во втором терминале, из корня репозитория, найдите PID процесса `Project` и подставьте его вместо `12345`.

   ```bash
   ./artifacts/tools/dotnet-trace ps
   ./artifacts/tools/dotnet-trace collect -p 12345 --profile dotnet-sampled-thread-time \
     --format Speedscope -o artifacts/graph-360.nettrace
   ```

3. Когда начнётся запись, несколько раз выберите **3** в приложении. Нажмите **Ctrl+C** в терминале профайлера и дождитесь завершения записи.

Откройте `artifacts/graph-360.speedscope.json` в [Speedscope](https://www.speedscope.app/). В **Time Order** найдите обработку пункта 3. `FillMatrix` заполняет матрицу, `PrintMatrix` печатает её, а `ReadLine` ждёт ввода.

Команда ниже выводит 10 методов с наибольшим временем, включая вложенные вызовы. Выполните её из корня репозитория.

```bash
./artifacts/tools/dotnet-trace report artifacts/graph-360.nettrace topN -n 10 --inclusive
```

<a name="documentation"></a>

## Документация с Doxygen

Doxygen строит HTML-справочник по исходникам, а Graphviz рисует схемы связей. Настройки находятся в [Doxyfile](Doxyfile).

```bash
brew install doxygen graphviz
mkdir -p artifacts/doxygen
doxygen Doxyfile
open artifacts/doxygen/html/index.html
```
