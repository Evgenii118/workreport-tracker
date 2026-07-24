# WorkReport Tracker

Локальное Windows-приложение для учета рабочего времени, задач, проектов и формирования отчетов.

## Что уже реализовано

- управление проектами с архивированием и сводной статистикой;
- управление задачами со статусами, приоритетами и плановым временем;
- таймер работы со `Старт / Пауза / Продолжить / Завершить / Отменить`;
- восстановление активного таймера после перезапуска;
- ручное добавление записей времени;
- отчеты за период с фильтрами;
- экспорт отчета в `Excel (.xlsx)` и `CSV (UTF-8 BOM)`;
- локальное хранение данных в `SQLite`;
- настройки ставки, валюты и резервного копирования базы.

## Экспорт отчетов

Экспорт уже есть в проекте:

- `Excel (.xlsx)` через [ReportExportService.cs](/Users/izyappmac/Documents/Tracker%20Windows/src/WorkReportTracker/Services/ReportExportService.cs)
- `CSV (UTF-8 BOM)` через [ReportExportService.cs](/Users/izyappmac/Documents/Tracker%20Windows/src/WorkReportTracker/Services/ReportExportService.cs)

В интерфейсе это находится на вкладке `Отчеты`:

- кнопка `Excel` создает `.xlsx`
- кнопка `CSV` создает `.csv`

## Стек

- `.NET 7`
- `WPF`
- `Entity Framework Core + SQLite`
- `ClosedXML`
- `CommunityToolkit.Mvvm`

## Структура

- `src/WorkReportTracker` — исходники desktop-приложения
- `%AppData%/WorkReportTracker/workreport.db` — база данных на Windows

## Запуск на Windows

```bash
dotnet restore
dotnet build WorkReportTracker.sln
dotnet run --project src/WorkReportTracker/WorkReportTracker.csproj
```

## Публикация под Windows 11

Для публикации готовой папки приложения:

```bash
powershell -ExecutionPolicy Bypass -File .\scripts\publish-win.ps1
```

Результат будет в папке:

- `artifacts/publish/win-x64`

Это уже можно запустить на Windows 11 через `WorkReportTracker.exe`.

## Сборка установщика `.exe`

В проект добавлен готовый шаблон `Inno Setup`:

- [installer/WorkReportTracker.iss](/Users/izyappmac/Documents/Tracker%20Windows/installer/WorkReportTracker.iss)
- [scripts/build-installer.ps1](/Users/izyappmac/Documents/Tracker%20Windows/scripts/build-installer.ps1)
- [assets/branding/app-icon.ico](/Users/izyappmac/Documents/Tracker%20Windows/assets/branding/app-icon.ico)
- [assets/branding/installer-sidebar.bmp](/Users/izyappmac/Documents/Tracker%20Windows/assets/branding/installer-sidebar.bmp)
- [assets/branding/installer-small.bmp](/Users/izyappmac/Documents/Tracker%20Windows/assets/branding/installer-small.bmp)

### Что установить на Windows 11

1. `SDK .NET 7` или новее
2. `Inno Setup 6`

### Как собрать установщик на Windows 11

```powershell
cd "C:\path\to\Tracker Windows"
powershell -ExecutionPolicy Bypass -File .\scripts\build-installer.ps1
```

Или просто двойным кликом по файлу:

- [build-installer.bat](/Users/izyappmac/Documents/Tracker%20Windows/build-installer.bat)

Готовый установщик появится в:

- `artifacts/installer/WorkReportTracker-Setup.exe`

Сейчас установщик уже оформлен заметно аккуратнее:

- собственная иконка `Setup.exe`
- фирменная боковая иллюстрация мастера
- маленький логотип в шапке
- более приятные русские тексты welcome/finish-экранов
- иконка приложения также вшивается в сам `WorkReportTracker.exe`

## Как установить на Windows 11

1. Перенеси проект на Windows 11.
2. Собери установщик командой выше.
3. Запусти `artifacts\installer\WorkReportTracker-Setup.exe`.
4. Нажми `Далее`, выбери папку установки и заверши установку.
5. После установки приложение появится в меню `Пуск`, при выборе опции еще и на рабочем столе.

## Где будут храниться данные на Windows 11

- база: `%AppData%\WorkReportTracker\workreport.db`
- резервные копии: `%AppData%\WorkReportTracker\Backups`

## Примечание

Само приложение можно опубликовать и без установщика, но `Inno Setup` удобнее, если нужен привычный `Setup.exe` для установки на Windows 11.
