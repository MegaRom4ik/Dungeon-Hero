# Самостоятельные приложения — 0.3.3

Игра запускается без Unity. macOS: универсальный .app для Apple Silicon и Intel,
минимум macOS 13 (C++-плагин собран с deployment target 13). Windows: x86_64, Mono.

## Сборка

Используется Unity 6000.4.5f1; для Windows нужен модуль Windows Build Support (Mono).
Собирать в отдельной копии проекта, если проект открыт в редакторе.
Сцены передавать явно в порядке Village2D, DungeoHero2D.
Первой запускается Assets/Scenes/Village2D.unity.

- macOS C++: Tools/build_native.py (при необходимости передать --sdk).
- Windows C++ на macOS: Tools/build_windows_plugin.py, нужен MinGW-w64.
  Стандартные библиотеки C++ и GCC включены статически, дополнительные DLL MinGW не нужны.
- macOS Unity: -batchmode -quit -executeMethod Dungeo2DBuild.Mac.
- Windows Unity: -batchmode -quit -buildTarget Win64 -executeMethod Dungeo2DBuild.Windows.
- DUNGEO_BUILD_OUTPUT задаёт абсолютный путь к каталогу с подкаталогами macOS и Windows.
- Tools/package_players.py BUILD_ROOT создаёт два ZIP с инструкциями и SHA256SUMS.txt.
  macOS подписывается ad hoc в временной папке вне синхронизации iCloud.
  Подпись Apple Developer и notarization не выполняются.

## Проверка

Unity ↔ C++ и структура 2D-сцены проверяются перед сборкой.
Запуск собранного приложения с -dungeo-smoke-test включает автоматическое прохождение,
проверку перезапуска и завершение с кодом 0 при успехе. Обычный запуск не включает тест.
Для проверки без окна дополнительно передать -batchmode -nographics -logFile LOG_PATH.
Windows-версия на этом Mac не запускалась; требуется ручная проверка на Windows.

## Локальная разработка 0.4.0 — Родные пепелища

Новые полные папки приложений: ../Dungeo Hero builds/0.4.0/macOS/Dungeo Hero.app и ../Dungeo Hero builds/0.4.0/Windows/. Windows EXE запускать вместе со всей его папкой, включая Dungeo Hero_Data, MonoBleedingEdge и DLL. ZIP и GitHub-релиз этой версии не создавались.

В Mac приложении автоматический драйвер прошёл новую главу и проверил перезапуск. Сборка macOS universal. Windows x64 собран на Mac; запуск на Windows ещё требуется.

## Локальная разработка 0.5.0 — Лесная дорога

Готовые папки: ../Dungeo Hero builds/0.5.0/macOS/Dungeo Hero.app и ../Dungeo Hero builds/0.5.0/Windows/. Версия включает обе сюжетные главы. macOS universal прошёл автоматическое прохождение обеих глав, прыжки, интерактив, бои и перезапуск с кодом выхода 0. Windows x64 собран, но ещё не запускался на Windows. ZIP и GitHub-релиз этой версии не создавались.

## Локальная разработка 0.6.0 — Светлый лес

Приложения: ../Dungeo Hero builds/0.6.0/macOS/Dungeo Hero.app и полная папка ../Dungeo Hero builds/0.6.0/Windows/. Готовый Mac player прошёл первые главы, переход в третью, оба исхода Кайла, интерактив, повышение уровня и сохранение решения при смене сцены; завершился с кодом 0. Windows x64 собран, запуск на Windows пока не проверен. После проверки логики окно выбора перемещено вниз, финальные приложения пересобраны. ZIP и публикация релиза этой версии не выполнялись.

## 0.8.0 — 10 ноября 2026

Сборки девяти глав: ../Dungeo Hero builds/0.8.0/macOS и Windows. Используется native v5. Два ZIP и описание подготовлены в ../GitHub-release-v0.8.0. В macOS player прошли автоматическая первая глава и перезапуск; Windows собран и проверен по составу, запуск на Windows не проверялся. Полного ручного прохождения девяти глав этой сборки не выполнялось.
