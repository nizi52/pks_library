# Запуск в JetBrains Rider

## Быстрый старт для Rider

### Шаг 1: Откройте проект
1. Запустите **JetBrains Rider**
2. Выберите **Open** или **Open Solution or Project**
3. Выберите файл `LibraryManagement.csproj` или папку `LibraryManagement`
4. Rider автоматически распознает его как WPF проект

### Шаг 2: Восстановите NuGet пакеты
Rider автоматически восстановит пакеты при открытии.  
Если нет:
- Откройте терминал в Rider (Alt+F12)
- Выполните: `dotnet restore`

### Шаг 3: Запустите приложение
- Нажмите **Shift+F10** (Run)
- Или нажмите зеленую кнопку ▶️ **Run** вверху
- База данных создастся автоматически

## Особенности работы в Rider

### ✅ Преимущества Rider для WPF
- Отличная поддержка XAML
- Быстрый IntelliSense
- Встроенный предпросмотр XAML
- Рефакторинг и навигация

### 🔧 Настройки для WPF в Rider

1. **XAML Preview** (Предпросмотр):
   - Откройте любой .xaml файл
   - Справа появится вкладка "Preview"
   - Можете видеть UI в реальном времени

2. **Hot Reload** (Горячая перезагрузка):
   - В Rider 2023+ доступен Hot Reload для WPF
   - Изменения в XAML применяются без перезапуска

### 📦 Работа с Entity Framework в Rider

#### Установка EF Core Tools (если нужно):
```bash
dotnet tool install --global dotnet-ef
```

#### Создание миграции:
Терминал в Rider (Alt+F12):
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 🎯 Горячие клавиши Rider

- **Shift+F10** - Запуск приложения
- **Ctrl+Shift+F10** - Запуск текущего файла
- **Alt+F12** - Открыть терминал
- **Ctrl+F5** - Запуск без отладки
- **F5** - Запуск с отладкой

### 🗄️ Проверка базы данных

После первого запуска база данных будет создана:
- **Имя**: LibraryManagementDB
- **Расположение**: `C:\Users\[Ваше_Имя]\`

Для просмотра БД в Rider:
1. Откройте вкладку **Database** (справа)
2. Нажмите **+** → **Data Source** → **SQL Server**
3. Укажите: `(localdb)\mssqllocaldb`
4. Database: `LibraryManagementDB`

### ⚙️ Конфигурация запуска

Rider должен автоматически создать конфигурацию запуска.  
Если нет:
1. **Run** → **Edit Configurations**
2. **+** → **.NET Project**
3. Выберите `LibraryManagement.csproj`
4. **OK**

### 🐛 Отладка в Rider

1. Поставьте точки останова (Ctrl+F8)
2. Запустите с отладкой (F5)
3. Используйте окна:
   - **Variables** - переменные
   - **Watches** - отслеживание
   - **Call Stack** - стек вызовов

## Альтернативный запуск (Terminal)

```bash
# В терминале Rider или любом другом
cd LibraryManagement
dotnet restore
dotnet run
```

## Возможные проблемы в Rider

### ❌ "Cannot find .NET SDK"
**Решение**: 
1. **File** → **Settings** → **.NET Tools** → **.NET SDK**
2. Укажите путь к .NET 8.0 SDK
3. Обычно: `C:\Program Files\dotnet\sdk\8.0.x`

### ❌ "SQL Server LocalDB not found"
**Решение**:
- Установите SQL Server LocalDB отдельно
- Или измените строку подключения в `LibraryContext.cs` на SQLite:

```csharp
// Вместо SQL Server
optionsBuilder.UseSqlServer(...);

// Используйте SQLite
optionsBuilder.UseSqlite("Data Source=library.db");
```

Для SQLite добавьте пакет:
```bash
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
```

### ❌ XAML не предпросматривается
**Решение**:
1. **File** → **Settings** → **Languages & Frameworks** → **XAML**
2. Включите **Enable XAML Designer**

## Рекомендации для Rider

1. **Установите расширения**:
   - XAML Styler (форматирование XAML)
   - Entity Framework Support

2. **Используйте встроенные инструменты**:
   - NuGet Manager
   - Database Tool Window
   - TODO Explorer

3. **Настройте Code Style**:
   - **File** → **Settings** → **Editor** → **Code Style** → **C#**

## Дополнительно

### Создание миграций через Rider UI
1. Установите плагин **Entity Framework Core UI**
2. Правый клик на проект → **Entity Framework** → **Add Migration**

### SQL Server в Rider
Rider имеет отличную поддержку баз данных:
- Просмотр таблиц
- Выполнение SQL запросов
- Экспорт данных
- Диаграммы

---

**Rider отлично подходит для WPF разработки! 🚀**

Все функции работают так же хорошо, как в Visual Studio, а некоторые даже лучше!
