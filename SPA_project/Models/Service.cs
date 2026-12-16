using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SPA_project.Data
{
    [Table("services")]
    public class Service
    {
        [Key]
        [Column("id_services")]
        public int Id { get; set; }

        [Column("name")]
        public string? Name { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Column("duration")]
        public int? Duration { get; set; }

        [Column("price")]
        public double? Price { get; set; }

        [Column("is_active")]
        public int? IsActive { get; set; }

        // ВОТ ЭТО СВОЙСТВО ДОБАВЛЕНО
        [Column("photo_path")]
        public string? PhotoPath { get; set; }
        [NotMapped]
        public ImageSource? ImageSource
        {
            get
            {
                if (string.IsNullOrWhiteSpace(PhotoPath)) return null;

                try
                {
                    // 1. Берем только имя файла
                    string cleanFileName = System.IO.Path.GetFileName(PhotoPath.Trim());

                    // 2. Ищем в папке Images рядом с EXE
                    string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                    string fullPath = System.IO.Path.Combine(baseDir, "Images", cleanFileName);

                    // 3. Проверяем, есть ли файл физически
                    if (!System.IO.File.Exists(fullPath))
                    {
                        System.Diagnostics.Debug.WriteLine($"!!! ФАЙЛ НЕ НАЙДЕН НА ДИСКЕ: {fullPath}");
                        return null;
                    }

                    // 4. Читаем файл в память (защита от блокировки файла)
                    byte[] imageData = System.IO.File.ReadAllBytes(fullPath);

                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    // Загружаем из потока памяти
                    bitmap.StreamSource = new System.IO.MemoryStream(imageData);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    bitmap.Freeze();

                    return bitmap;
                }
                catch (Exception ex)
                {
                    // Если файл битый или не картинка - выведет ошибку
                    System.Diagnostics.Debug.WriteLine($"!!! ОШИБКА ЧТЕНИЯ [{PhotoPath}]: {ex.Message}");
                    return null;
                }
            }
        }
    }
}