using Microsoft.EntityFrameworkCore;
using LibraryManagement.Models;

namespace LibraryManagement.Data
{
    public class LibraryContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Genre> Genres { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Используем SQLite - база данных создастся в папке с приложением
            optionsBuilder.UseSqlite("Data Source=LibraryManagement.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Конфигурация сущности Author
            modelBuilder.Entity<Author>(entity =>
            {
                entity.HasKey(a => a.Id);
                
                entity.Property(a => a.FirstName)
                    .IsRequired()
                    .HasMaxLength(100);
                
                entity.Property(a => a.LastName)
                    .IsRequired()
                    .HasMaxLength(100);
                
                entity.Property(a => a.Country)
                    .HasMaxLength(100);
                
                // Настройка связи один-ко-многим с Book
                entity.HasMany(a => a.Books)
                    .WithOne(b => b.Author)
                    .HasForeignKey(b => b.AuthorId)
                    .OnDelete(DeleteBehavior.Restrict); // Запрет удаления автора с книгами
            });

            // Конфигурация сущности Genre
            modelBuilder.Entity<Genre>(entity =>
            {
                entity.HasKey(g => g.Id);
                
                entity.Property(g => g.Name)
                    .IsRequired()
                    .HasMaxLength(100);
                
                entity.Property(g => g.Description)
                    .HasMaxLength(500);
                
                // Настройка связи один-ко-многим с Book
                entity.HasMany(g => g.Books)
                    .WithOne(b => b.Genre)
                    .HasForeignKey(b => b.GenreId)
                    .OnDelete(DeleteBehavior.Restrict); // Запрет удаления жанра с книгами
            });

            // Конфигурация сущности Book
            modelBuilder.Entity<Book>(entity =>
            {
                entity.HasKey(b => b.Id);
                
                entity.Property(b => b.Title)
                    .IsRequired()
                    .HasMaxLength(200);
                
                entity.Property(b => b.ISBN)
                    .IsRequired()
                    .HasMaxLength(20);
                
                entity.Property(b => b.PublishYear)
                    .IsRequired();
                
                entity.Property(b => b.QuantityInStock)
                    .IsRequired();

                // Индекс для быстрого поиска по ISBN
                entity.HasIndex(b => b.ISBN)
                    .IsUnique();
            });

            // Начальные данные для тестирования
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Добавляем жанры
            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Фантастика", Description = "Научная фантастика и фэнтези" },
                new Genre { Id = 2, Name = "Детектив", Description = "Детективные романы" },
                new Genre { Id = 3, Name = "Классика", Description = "Классическая литература" }
            );

            // Добавляем авторов
            modelBuilder.Entity<Author>().HasData(
                new Author { Id = 1, FirstName = "Фёдор", LastName = "Достоевский", BirthDate = new System.DateTime(1821, 11, 11), Country = "Россия" },
                new Author { Id = 2, FirstName = "Агата", LastName = "Кристи", BirthDate = new System.DateTime(1890, 9, 15), Country = "Великобритания" },
                new Author { Id = 3, FirstName = "Айзек", LastName = "Азимов", BirthDate = new System.DateTime(1920, 1, 2), Country = "США" }
            );

            // Добавляем книги
            modelBuilder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Преступление и наказание", AuthorId = 1, GenreId = 3, PublishYear = 1866, ISBN = "978-5-17-098765-1", QuantityInStock = 5 },
                new Book { Id = 2, Title = "Убийство в Восточном экспрессе", AuthorId = 2, GenreId = 2, PublishYear = 1934, ISBN = "978-5-17-098765-2", QuantityInStock = 3 },
                new Book { Id = 3, Title = "Основание", AuthorId = 3, GenreId = 1, PublishYear = 1951, ISBN = "978-5-17-098765-3", QuantityInStock = 7 }
            );
        }
    }
}
