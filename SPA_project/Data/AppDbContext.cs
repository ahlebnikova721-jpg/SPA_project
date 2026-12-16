using Microsoft.EntityFrameworkCore;
using SPA_project.Models;

namespace SPA_project.Data
{
    public class AppDbContext : DbContext
    {
        // 1. Роли
        public DbSet<Role> Roles { get; set; }
        // 2. Пользователи
        public DbSet<User> Users { get; set; }
        // 3. Мастера
        public DbSet<Master> Masters { get; set; }
        // 4. Услуги
        public DbSet<Service> Services { get; set; }
        // 5. Товары
        public DbSet<Product> Products { get; set; }
        // 6. Записи на услуги
        public DbSet<Appointment> Appointments { get; set; }
        // 7. Заказы
        public DbSet<Order> Orders { get; set; }
        // 8. Позиции заказов
        public DbSet<OrderItem> OrderItems { get; set; }
        // 9. Оплаты
        public DbSet<Payment> Payments { get; set; }
        // 10. Справочник способов оплаты
        public DbSet<PaymentMethod> PaymentMethods { get; set; }
        // 11. Справочник статусов оплаты
        public DbSet<PaymentStatus> PaymentStatuses { get; set; }
        // 12. Отзывы
        public DbSet<Review> Reviews { get; set; }
        // 13. Расписание
        public DbSet<Schedule> Schedules { get; set; }
        // 14. Акции
        public DbSet<Promotion> Promotions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=SPA.db");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrderItem>()
                .HasKey(oi => new { oi.OrderId, oi.ProductId });
            modelBuilder.Entity<OrderItem>()
              .HasKey(oi => new { oi.OrderId, oi.ProductId });

            modelBuilder.Entity<Review>().ToTable("reviews");
        }
    }
}