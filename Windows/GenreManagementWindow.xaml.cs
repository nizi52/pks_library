using System;
using System.Linq;
using System.Windows;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Windows
{
    public partial class GenreManagementWindow : Window
    {
        private readonly LibraryContext _context;
        private Genre? _selectedGenre;

        public GenreManagementWindow(LibraryContext context)
        {
            InitializeComponent();
            _context = context;
            LoadGenres();
        }

        private void LoadGenres()
        {
            GenresDataGrid.ItemsSource = _context.Genres.ToList();
        }

        private void GenresDataGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (GenresDataGrid.SelectedItem is Genre genre)
            {
                _selectedGenre = genre;
                NameTextBox.Text = genre.Name;
                DescriptionTextBox.Text = genre.Description;
                ErrorTextBlock.Text = string.Empty;
            }
        }

        private void AddGenre_Click(object sender, RoutedEventArgs e)
        {
            ErrorTextBlock.Text = string.Empty;

            if (!ValidateInput())
                return;

            try
            {
                var genre = new Genre
                {
                    Name = NameTextBox.Text.Trim(),
                    Description = DescriptionTextBox.Text.Trim()
                };

                _context.Genres.Add(genre);
                _context.SaveChanges();

                MessageBox.Show("Жанр успешно добавлен", "Успех", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                
                LoadGenres();
                ClearFields();
            }
            catch (Exception ex)
            {
                ErrorTextBlock.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void UpdateGenre_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedGenre == null)
            {
                ErrorTextBlock.Text = "Выберите жанр для обновления";
                return;
            }

            ErrorTextBlock.Text = string.Empty;

            if (!ValidateInput())
                return;

            try
            {
                var genre = _context.Genres.Find(_selectedGenre.Id);
                if (genre != null)
                {
                    genre.Name = NameTextBox.Text.Trim();
                    genre.Description = DescriptionTextBox.Text.Trim();

                    _context.SaveChanges();

                    MessageBox.Show("Жанр успешно обновлен", "Успех", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    
                    LoadGenres();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                ErrorTextBlock.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void DeleteGenre_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedGenre == null)
            {
                MessageBox.Show("Выберите жанр для удаления", "Предупреждение", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить жанр '{_selectedGenre.Name}'?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var genre = _context.Genres.Find(_selectedGenre.Id);
                    if (genre != null)
                    {
                        // Проверка на наличие книг
                        var hasBooks = _context.Books.Any(b => b.GenreId == genre.Id);
                        if (hasBooks)
                        {
                            MessageBox.Show(
                                "Невозможно удалить жанр, так как есть книги этого жанра в библиотеке. Сначала удалите все книги этого жанра.",
                                "Ошибка",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                            return;
                        }

                        _context.Genres.Remove(genre);
                        _context.SaveChanges();

                        MessageBox.Show("Жанр успешно удален", "Успех", 
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        
                        LoadGenres();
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
            NameTextBox.Clear();
            DescriptionTextBox.Clear();
            ErrorTextBlock.Text = string.Empty;
            _selectedGenre = null;
            GenresDataGrid.SelectedItem = null;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                ErrorTextBlock.Text = "Введите название жанра";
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
