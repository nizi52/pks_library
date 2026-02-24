# 🔧 ИСПРАВЛЕНИЕ ОШИБКИ SQL SERVER

## Проблема
У вас не установлен SQL Server LocalDB, поэтому приложение не может запуститься.

## ✅ РЕШЕНИЕ: Переход на SQLite

SQLite не требует установки сервера - база данных это просто файл!

### Шаг 1: Обновите файл проекта

Откройте `LibraryManagement.csproj` и замените:

```xml
<!-- СТАРЫЙ КОД (удалите это) -->
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.0" />

<!-- НОВЫЙ КОД (замените на это) -->
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="8.0.0" />
```

### Шаг 2: Обновите LibraryContext.cs

Откройте `Data/LibraryContext.cs` и замените метод `OnConfiguring`:

```csharp
// СТАРЫЙ КОД (удалите это)
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    optionsBuilder.UseSqlServer(
        @"Server=(localdb)\mssqllocaldb;Database=LibraryManagementDB;Trusted_Connection=True;");
}

// НОВЫЙ КОД (замените на это)
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    // Используем SQLite - база данных создастся в папке с приложением
    optionsBuilder.UseSqlite("Data Source=LibraryManagement.db");
}
```

### Шаг 3: Восстановите пакеты в Rider

В Rider:
1. Откройте терминал (Alt+F12)
2. Выполните:
```bash
dotnet restore
```

### Шаг 4: Запустите приложение

Нажмите **Shift+F10** или кнопку ▶️ Run

Теперь база данных создастся как файл `LibraryManagement.db` в папке с приложением!

---

## 📁 Где будет база данных?

После запуска файл базы данных появится здесь:
```
LibraryManagement/bin/Debug/net8.0-windows/LibraryManagement.db
```

## 🔍 Просмотр базы данных в Rider

1. Откройте вкладку **Database** (справа)
2. Нажмите **+** → **Data Source** → **SQLite**
3. Укажите путь к файлу `LibraryManagement.db`
4. Теперь можете просматривать таблицы и данные!

## ✨ Преимущества SQLite

- ✅ Не требует установки сервера
- ✅ База это просто файл
- ✅ Легко копировать и переносить
- ✅ Отлично подходит для учебных проектов
- ✅ Работает везде (Windows, Linux, Mac)

## 🆚 SQLite vs SQL Server

Для вашего задания **SQLite отлично подходит**:
- Все те же функции Entity Framework Core
- Те же CRUD операции
- Те же связи между таблицами
- Fluent API работает одинаково

Разница только в том, что не нужен отдельный сервер!

---

**После этих изменений приложение запустится без проблем! 🎉**
