using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SPA_project.Data
{
    [Table("products")]
    public class Product : INotifyPropertyChanged
    {
        [Key]
        [Column("id_product")]
        public int Id { get; set; }

        [Column("name")]
        public string? Name { get; set; }

        [Column("brand")]
        public string? Brand { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("price")]
        public double? Price { get; set; }

        [Column("count")]
        public int? Count { get; set; }

        [Column("photo_path")]
        public string? PhotoPath { get; set; }

        private string _buttonText = "В корзину";
        [NotMapped]
        public string ButtonText
        {
            get => _buttonText;
            set { _buttonText = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        [NotMapped]
        public ImageSource? ImageSource
        {
            get
            {
                if (string.IsNullOrWhiteSpace(PhotoPath)) return null;

                try
                {
                    string cleanFileName = System.IO.Path.GetFileName(PhotoPath.Trim());

                    string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                    string fullPath = System.IO.Path.Combine(baseDir, "Images", cleanFileName);

                    if (!System.IO.File.Exists(fullPath))
                    {
                        System.Diagnostics.Debug.WriteLine($"!!! ФАЙЛ НЕ НАЙДЕН НА ДИСКЕ: {fullPath}");
                        return null;
                    }
                    byte[] imageData = System.IO.File.ReadAllBytes(fullPath);

                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.StreamSource = new System.IO.MemoryStream(imageData);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    bitmap.Freeze();

                    return bitmap;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"!!! ОШИБКА ЧТЕНИЯ [{PhotoPath}]: {ex.Message}");
                    return null;
                }
            }
        }
    }
}