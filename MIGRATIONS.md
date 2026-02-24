# Инструкции по работе с миграциями Entity Framework Core

## Создание первой миграции

Откройте Package Manager Console в Visual Studio:
Tools → NuGet Package Manager → Package Manager Console

Выполните следующие команды:

```powershell
# 1. Создать миграцию
Add-Migration InitialCreate

# 2. Применить миграцию к базе данных
Update-Database
```

## Полезные команды

### Создание новой миграции (после изменения моделей)
```powershell
Add-Migration НазваниеМиграции
```

### Применение миграций
```powershell
# Применить все миграции
Update-Database

# Откатиться к конкретной миграции
Update-Database НазваниеМиграции

# Откатиться к начальному состоянию
Update-Database 0
```

### Удаление последней миграции (если еще не применена)
```powershell
Remove-Migration
```

### Просмотр списка миграций
```powershell
Get-Migration
```

### Создание SQL скрипта миграции
```powershell
Script-Migration
```

## Альтернативный метод (через dotnet CLI)

Если вы используете командную строку вместо Visual Studio:

```bash
# Установите инструменты EF Core
dotnet tool install --global dotnet-ef

# Создайте миграцию
dotnet ef migrations add InitialCreate

# Примените миграцию
dotnet ef database update

# Удалите последнюю миграцию
dotnet ef migrations remove
```

## Примечания

- При первом запуске приложения база данных создается автоматически благодаря вызову `Database.EnsureCreated()` в конструкторе MainWindow
- Для продакшена рекомендуется использовать миграции вместо `EnsureCreated()`
- Начальные данные (seed data) автоматически добавляются при создании базы данных
