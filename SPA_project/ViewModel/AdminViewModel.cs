using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using SPA_project.Data;
using SPA_project.Models;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace SPA_project.ViewModel
{
    public class AdminViewModel : ViewModelBase
    {
        public ObservableCollection<Service> ServicesList { get; set; }
        public ObservableCollection<Product> ProductsList { get; set; }
        public ObservableCollection<Master> MastersList { get; set; }

        public ICommand SaveServicesCommand { get; }
        public ICommand DeleteServiceCommand { get; }
        public ICommand SaveProductsCommand { get; }
        public ICommand DeleteProductCommand { get; }
        public ICommand SaveMastersCommand { get; }
        public ICommand DeleteMasterCommand { get; }

        public ICommand SelectServicePhotoCommand { get; }
        public ICommand SelectProductPhotoCommand { get; }
        public ICommand SelectMasterPhotoCommand { get; }

        public AdminViewModel()
        {
            ServicesList = new ObservableCollection<Service>();
            ProductsList = new ObservableCollection<Product>();
            MastersList = new ObservableCollection<Master>();

            SaveServicesCommand = new RelayCommand(obj => SaveServices());
            DeleteServiceCommand = new RelayCommand(obj => DeleteService(obj as Service));

            SaveProductsCommand = new RelayCommand(obj => SaveProducts());
            DeleteProductCommand = new RelayCommand(obj => DeleteProduct(obj as Product));

            SaveMastersCommand = new RelayCommand(obj => SaveMasters());
            DeleteMasterCommand = new RelayCommand(obj => DeleteMaster(obj as Master));

            SelectServicePhotoCommand = new RelayCommand(obj => SelectPhoto(obj, "Service"));
            SelectProductPhotoCommand = new RelayCommand(obj => SelectPhoto(obj, "Product"));
            SelectMasterPhotoCommand = new RelayCommand(obj => SelectPhoto(obj, "Master"));

            LoadData();
        }

        private void LoadData()
        {
            using var db = new AppDbContext();
            ServicesList.Clear();
            ProductsList.Clear();
            MastersList.Clear();

            foreach (var s in db.Services.ToList()) ServicesList.Add(s);
            foreach (var p in db.Products.ToList()) ProductsList.Add(p);
            foreach (var m in db.Masters.ToList()) MastersList.Add(m);
        }

        private void SelectPhoto(object item, string type)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    string fileName = Path.GetFileName(dialog.FileName);
                    string destDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

                    if (!Directory.Exists(destDir)) Directory.CreateDirectory(destDir);
                    string destPath = Path.Combine(destDir, fileName);

                    if (dialog.FileName != destPath) File.Copy(dialog.FileName, destPath, true);

                    if (type == "Service" && item is Service s) s.PhotoPath = fileName;
                    else if (type == "Product" && item is Product p) p.PhotoPath = fileName;
                    else if (type == "Master" && item is Master m) m.PhotoPath = fileName;

                    OnPropertyChanged(nameof(ServicesList));
                    OnPropertyChanged(nameof(ProductsList));
                    OnPropertyChanged(nameof(MastersList));
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка копирования: {ex.Message}", "Ошибка");
                }
            }
        }

        private void SaveServices()
        {
            using var db = new AppDbContext();
            foreach (var s in ServicesList)
            {
                if (s.Id == 0) db.Services.Add(s);
                else db.Services.Update(s);
            }
            db.SaveChanges();
            MessageBox.Show("Услуги сохранены!", "Успех");
        }

        private void DeleteService(Service service)
        {
            if (service == null) return;
            if (MessageBox.Show($"Удалить '{service.Name}'?", "Внимание", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    using var db = new AppDbContext();
                    db.Database.ExecuteSqlRaw("PRAGMA foreign_keys = OFF;");
                    db.Services.Remove(service);
                    db.SaveChanges();
                    db.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");
                    ServicesList.Remove(service);
                }
                catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
            }
        }

        private void SaveProducts()
        {
            using var db = new AppDbContext();
            foreach (var p in ProductsList)
            {
                if (p.Id == 0) db.Products.Add(p);
                else db.Products.Update(p);
            }
            db.SaveChanges();
            MessageBox.Show("Товары сохранены!", "Успех");
        }

        private void DeleteProduct(Product product)
        {
            if (product == null) return;
            if (MessageBox.Show($"Удалить '{product.Name}'?", "Внимание", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    using var db = new AppDbContext();
                    var items = db.OrderItems.Where(oi => oi.ProductId == product.Id).ToList();
                    if (items.Any()) db.OrderItems.RemoveRange(items);
                    db.Products.Remove(product);
                    db.SaveChanges();
                    ProductsList.Remove(product);
                }
                catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
            }
        }

        private void SaveMasters()
        {
            using var db = new AppDbContext();
            try
            {
                foreach (var m in MastersList)
                {
                    if (m.Id == 0) // Если добавляем нового мастера
                    {
                        // Если UserId не задан (0), создаем для него автоматический аккаунт
                        if (m.UserId <= 0)
                        {
                            string uniquePhone = "+7" + Guid.NewGuid().ToString("N").Substring(0, 10);
                            var newUser = new User
                            {
                                FirstName = m.Specialization ?? "Мастер", 
                                LastName = "",
                                Email = $"master_{Guid.NewGuid().ToString().Substring(0, 5)}@spa.ru", // Уникальная почта
                                PasswordHash = "123456", // Пароль по умолчанию
                                RoleId = 2,// Роль Мастер
                                Phone = uniquePhone
                            };
                            db.Users.Add(newUser);
                            db.SaveChanges();
                            m.UserId = newUser.Id; 
                        }
                        db.Masters.Add(m);
                    }
                    else
                    {
                        db.Masters.Update(m);
                    }
                }
                db.SaveChanges();
                MessageBox.Show("Мастера сохранены!", "Успех");
            }
            catch (Exception ex)
            {
                string innerMsg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show($"Ошибка при сохранении мастера:\n{innerMsg}", "Ошибка БД");
            }
        }
        private void DeleteMaster(Master master)
        {
            if (master == null) return;
            if (MessageBox.Show($"Удалить мастера '{master.FullName}'?", "Внимание", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    using var db = new AppDbContext();
                    var sch = db.Schedules.Where(s => s.MasterId == master.Id).ToList();
                    if (sch.Any()) db.Schedules.RemoveRange(sch);
                    var app = db.Appointments.Where(a => a.MasterId == master.Id).ToList();
                    if (app.Any()) db.Appointments.RemoveRange(app);

                    db.Database.ExecuteSqlRaw("PRAGMA foreign_keys = OFF;");
                    db.Masters.Remove(master);
                    db.SaveChanges();
                    db.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");

                    MastersList.Remove(master);
                }
                catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
            }
        }
    }
}