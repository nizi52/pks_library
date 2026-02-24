using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.Models;
using LibraryManagement.Windows;

namespace LibraryManagement
{
    public partial class MainWindow : Window
    {
        private readonly LibraryContext _context;

        public MainWindow()
        {
            InitializeComponent();
            _context = new LibraryContext();
            
            // Создание базы данных при первом запуске
            _context.Database.EnsureCreated();
            
            LoadData();
        }

        private void LoadData()
        {
            // Загрузка книг с связанными данными
            var books = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .ToList();

            BooksDataGrid.ItemsSource = books;

            // Загрузка авторов для фильтра
            var authors = _context.Authors.ToList();
            authors.Insert(0, new Author { Id = 0, FirstName = "Все", LastName = "" });
            AuthorFilterComboBox.ItemsSource = authors;
            AuthorFilterComboBox.SelectedIndex = 0;

            // Загрузка жанров для фильтра
            var genres = _context.Genres.ToList();
            genres.Insert(0, new Genre { Id = 0, Name = "Все" });
            GenreFilterComboBox.ItemsSource = genres;
            GenreFilterComboBox.SelectedIndex = 0;

            UpdateStatus();
        }

        private void ApplyFilters()
        {
            var query = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .AsQueryable();

            // Фильтр по автору
            if (AuthorFilterComboBox.SelectedItem is Author author && author.Id > 0)
            {
                query = query.Where(b => b.AuthorId == author.Id);
            }

            // Фильтр по жанру
            if (GenreFilterComboBox.SelectedItem is Genre genre && genre.Id > 0)
            {
                query = query.Where(b => b.GenreId == genre.Id);
            }

            // Поиск по названию
            if (!string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                var searchText = SearchTextBox.Text.ToLower();
                query = query.Where(b => b.Title.ToLower().Contains(searchText));
            }

            BooksDataGrid.ItemsSource = query.ToList();
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            var books = BooksDataGrid.ItemsSource as System.Collections.Generic.List<Book>;
            if (books != null)
            {
                var totalBooks = books.Count;
                var totalInStock = books.Sum(b => b.QuantityInStock);
                StatusTextBlock.Text = $"Книг: {totalBooks} | Экземпляров: {totalInStock}";
            }
        }

        private void FilterChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            AuthorFilterComboBox.SelectedIndex = 0;
            GenreFilterComboBox.SelectedIndex = 0;
            SearchTextBox.Clear();
            ApplyFilters();
        }

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            var window = new BookEditWindow(_context);
            if (window.ShowDialog() == true)
            {
                LoadData();
            }
        }

        private void EditBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksDataGrid.SelectedItem is Book selectedBook)
            {
                var window = new BookEditWindow(_context, selectedBook.Id);
                if (window.ShowDialog() == true)
                {
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show("Выберите книгу для редактирования", "Предупреждение", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksDataGrid.SelectedItem is Book selectedBook)
            {
                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить книгу '{selectedBook.Title}'?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        var book = _context.Books.Find(selectedBook.Id);
                        if (book != null)
                        {
                            _context.Books.Remove(book);
                            _context.SaveChanges();
                            LoadData();
                            MessageBox.Show("Книга успешно удалена", "Успех", 
                                MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", 
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите книгу для удаления", "Предупреждение", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ManageAuthors_Click(object sender, RoutedEventArgs e)
        {
            var window = new AuthorManagementWindow(_context);
            window.ShowDialog();
            LoadData(); // Обновляем данные после закрытия окна
        }

        private void ManageGenres_Click(object sender, RoutedEventArgs e)
        {
            var window = new GenreManagementWindow(_context);
            window.ShowDialog();
            LoadData(); // Обновляем данные после закрытия окна
        }

        protected override void OnClosed(EventArgs e)
        {
            _context.Dispose();
            base.OnClosed(e);
        }
    }
}
