using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace SPA_project.Data
{
    [Table("masters")]
    public class Master
    {
        [Key]
        [Column("id_master")]
        public int Id { get; set; }

        [Column("user_id")]
        public int UserId { get; set; }

        [Column("specialization")]
        public string? Specialization { get; set; }

        [Column("experience")]
        public int? Experience { get; set; }

        [Column("rating")]
        public double? Rating { get; set; }

        [Column("bio")]
        public string? Bio { get; set; }

        [Column("photo_path")]
        public string? PhotoPath { get; set; }

        [NotMapped]
        public string FullName { get; set; } = "Мастер";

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