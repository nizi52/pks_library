using System;
using System.Linq;
using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Windows
{
    public partial class AuthorManagementWindow : Window
    {
        private readonly LibraryContext _context;
        private Author? _selectedAuthor;

        public AuthorManagementWindow(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
            LoadAuthors();
        }

        private void LoadAuthors()
        {
            AuthorsDataGrid.ItemsSource = _context.Authors.ToList();
        }

        private void AuthorsDataGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (AuthorsDataGrid.SelectedItem is Author author)
            {
                _selectedAuthor = author;
                FirstNameTextBox.Text = author.FirstName;
                LastNameTextBox.Text = author.LastName;
                BirthDatePicker.SelectedDate = author.BirthDate;
                CountryTextBox.Text = author.Country;
                ErrorTextBlock.Text = string.Empty;
            }
        }

        private void AddAuthor_Click(object sender, RoutedEventArgs e)
        {
            ErrorTextBlock.Text = string.Empty;

            if (!ValidateInput())
                return;

            try
            {
                var author = new Author
                {
                    FirstName = FirstNameTextBox.Text.Trim(),
                    LastName = LastNameTextBox.Text.Trim(),
                    BirthDate = BirthDatePicker.SelectedDate,
                    Country = CountryTextBox.Text.Trim()
                };

                _context.Authors.Add(author);
                _context.SaveChanges();

                MessageBox.Show("Автор успешно добавлен", "Успех", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                
                LoadAuthors();
                ClearFields();
            }
            catch (Exception ex)
            {
                ErrorTextBlock.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void UpdateAuthor_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedAuthor == null)
            {
                ErrorTextBlock.Text = "Выберите автора для обновления";
                return;
            }

            ErrorTextBlock.Text = string.Empty;

            if (!ValidateInput())
                return;

            try
            {
                var author = _context.Authors.Find(_selectedAuthor.Id);
                if (author != null)
                {
                    author.FirstName = FirstNameTextBox.Text.Trim();
                    author.LastName = LastNameTextBox.Text.Trim();
                    author.BirthDate = BirthDatePicker.SelectedDate;
                    author.Country = CountryTextBox.Text.Trim();

                    _context.SaveChanges();

                    MessageBox.Show("Автор успешно обновлен", "Успех", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    LoadAuthors();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                ErrorTextBlock.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void DeleteAuthor_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedAuthor == null)
            {
                MessageBox.Show("Выберите автора для удаления", "Предупреждение", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить автора '{_selectedAuthor.FullName}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var author = _context.Authors.Find(_selectedAuthor.Id);
                    if (author != null)
                    {
                        // Проверка на наличие книг
                        var hasBooks = _context.Books.Any(b => b.AuthorId == author.Id);
                        if (hasBooks)
                        {
                            MessageBox.Show(
                                "Невозможно удалить автора, так как у него есть книги в библиотеке. Сначала удалите все книги этого автора.",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                            return;
                        }

                        _context.Authors.Remove(author);
                        _context.SaveChanges();

                        MessageBox.Show("Автор успешно удален", "Успех", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        
                        LoadAuthors();
                        ClearFields();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ClearFields_Click(object sender, RoutedEventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            FirstNameTextBox.Clear();
            LastNameTextBox.Clear();
            BirthDatePicker.SelectedDate = null;
            CountryTextBox.Clear();
            ErrorTextBlock.Text = string.Empty;
            _selectedAuthor = null;
            AuthorsDataGrid.SelectedItem = null;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(FirstNameTextBox.Text))
            {
                ErrorTextBlock.Text = "Введите имя автора";
                return false;
            }

            if (string.IsNullOrWhiteSpace(LastNameTextBox.Text))
            {
                ErrorTextBlock.Text = "Введите фамилию автора";
                return false;
            }

            if (BirthDatePicker.SelectedDate.HasValue && 
                BirthDatePicker.SelectedDate.Value > DateTime.Now)
            {
                ErrorTextBlock.Text = "Дата рождения не может быть в будущем";
                return false;
            }

            return true;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
