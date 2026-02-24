using System;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Windows
{
    public partial class BookEditWindow : Window
    {
        private readonly LibraryContext _context;
        private readonly int? _bookId;

        public BookEditWindow(LibraryContext context, int? bookId = null)
        {
            InitializeComponent();
            _context = context;
            _bookId = bookId;

            LoadComboBoxes();
            
            if (_bookId.HasValue)
            {
                Title = "Редактирование книги";
                LoadBook();
            }
            else
            {
                Title = "Добавление книги";
            }
        }

        private void LoadComboBoxes()
        {
            // Загрузка авторов
            AuthorComboBox.ItemsSource = _context.Authors.ToList();
            
            // Загрузка жанров
            GenreComboBox.ItemsSource = _context.Genres.ToList();
        }

        private void LoadBook()
        {
            var book = _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .FirstOrDefault(b => b.Id == _bookId);

            if (book != null)
            {
                TitleTextBox.Text = book.Title;
                AuthorComboBox.SelectedItem = _context.Authors.Find(book.AuthorId);
                GenreComboBox.SelectedItem = _context.Genres.Find(book.GenreId);
                PublishYearTextBox.Text = book.PublishYear.ToString();
                ISBNTextBox.Text = book.ISBN;
                QuantityTextBox.Text = book.QuantityInStock.ToString();
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            ErrorTextBlock.Text = string.Empty;

            // Валидация
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                ErrorTextBlock.Text = "Введите название книги";
                return;
            }

            if (AuthorComboBox.SelectedItem == null)
            {
                ErrorTextBlock.Text = "Выберите автора";
                return;
            }

            if (GenreComboBox.SelectedItem == null)
            {
                ErrorTextBlock.Text = "Выберите жанр";
                return;
            }

            if (!int.TryParse(PublishYearTextBox.Text, out int publishYear) || 
                publishYear < 1000 || publishYear > DateTime.Now.Year)
            {
                ErrorTextBlock.Text = "Введите корректный год издания";
                return;
            }

            if (string.IsNullOrWhiteSpace(ISBNTextBox.Text))
            {
                ErrorTextBlock.Text = "Введите ISBN";
                return;
            }

            if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity < 0)
            {
                ErrorTextBlock.Text = "Введите корректное количество";
                return;
            }

            try
            {
                Book book;
                
                if (_bookId.HasValue)
                {
                    // Редактирование существующей книги
                    book = _context.Books.Find(_bookId.Value);
                    if (book == null)
                    {
                        ErrorTextBlock.Text = "Книга не найдена";
                        return;
                    }
                }
                else
                {
                    // Создание новой книги
                    book = new Book();
                    _context.Books.Add(book);
                }

                // Обновление данных
                book.Title = TitleTextBox.Text.Trim();
                book.AuthorId = ((Author)AuthorComboBox.SelectedItem).Id;
                book.GenreId = ((Genre)GenreComboBox.SelectedItem).Id;
                book.PublishYear = publishYear;
                book.ISBN = ISBNTextBox.Text.Trim();
                book.QuantityInStock = quantity;

                _context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException?.Message.Contains("IX_Books_ISBN") == true)
                {
                    ErrorTextBlock.Text = "Книга с таким ISBN уже существует";
                }
                else
                {
                    ErrorTextBlock.Text = $"Ошибка сохранения: {ex.Message}";
                }
            }
            catch (Exception ex)
            {
                ErrorTextBlock.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
