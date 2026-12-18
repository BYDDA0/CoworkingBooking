using CoworkingBooking.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CoworkingBooking.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Workspace> Workspaces => Set<Workspace>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<BookingService> BookingServices => Set<BookingService>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User
        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.Id);
            e.Property(u => u.FullName).IsRequired().HasMaxLength(150);
            e.Property(u => u.Email).IsRequired().HasMaxLength(150);
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Phone).HasMaxLength(30);
        });

        // Workspace
        modelBuilder.Entity<Workspace>(e =>
        {
            e.HasKey(w => w.Id);
            e.Property(w => w.Name).IsRequired().HasMaxLength(120);
            e.Property(w => w.Type).IsRequired().HasMaxLength(50);
            e.Property(w => w.PricePerHour).HasColumnType("decimal(10,2)");
        });

        // Booking
        modelBuilder.Entity<Booking>(e =>
        {
            e.HasKey(b => b.Id);
            e.Property(b => b.Status).IsRequired().HasMaxLength(20);

            e.HasOne(b => b.User)
             .WithMany(u => u.Bookings)
             .HasForeignKey(b => b.UserId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(b => b.Workspace)
             .WithMany(w => w.Bookings)
             .HasForeignKey(b => b.WorkspaceId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        // Service
        modelBuilder.Entity<Service>(e =>
        {
            e.HasKey(s => s.Id);
            e.Property(s => s.Name).IsRequired().HasMaxLength(120);
            e.Property(s => s.Price).HasColumnType("decimal(10,2)");
            e.Property(s => s.Description).HasMaxLength(500);
        });

        // BookingService
        modelBuilder.Entity<BookingService>(e =>
        {
            e.HasKey(bs => bs.Id);

            e.HasOne(bs => bs.Booking)
             .WithMany(b => b.BookingServices)
             .HasForeignKey(bs => bs.BookingId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(bs => bs.Service)
             .WithMany(s => s.BookingServices)
             .HasForeignKey(bs => bs.ServiceId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasIndex(bs => new { bs.BookingId, bs.ServiceId }).IsUnique();
        });

        // ---- Seed data (по 5 записей на сущность через Fluent API) ----
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, FullName = "Иванов Иван", Email = "ivanov@mail.ru", Phone = "+79001112233" },
            new User { Id = 2, FullName = "Петрова Анна", Email = "petrova@mail.ru", Phone = "+79004445566" },
            new User { Id = 3, FullName = "Сидоров Олег", Email = "sidorov@mail.ru", Phone = "+79007778899" },
            new User { Id = 4, FullName = "Кузнецова Мария", Email = "kuznetsova@mail.ru", Phone = "+79001231212" },
            new User { Id = 5, FullName = "Смирнов Дмитрий", Email = "smirnov@mail.ru", Phone = "+79004564545" }
        );

        modelBuilder.Entity<Workspace>().HasData(
            new Workspace { Id = 1, Name = "Open Space A", Type = "OpenSpace", Capacity = 20, PricePerHour = 500m },
            new Workspace { Id = 2, Name = "Open Space B", Type = "OpenSpace", Capacity = 15, PricePerHour = 450m },
            new Workspace { Id = 3, Name = "Переговорная «Восток»", Type = "MeetingRoom", Capacity = 8, PricePerHour = 1200m },
            new Workspace { Id = 4, Name = "Переговорная «Запад»", Type = "MeetingRoom", Capacity = 6, PricePerHour = 1000m },
            new Workspace { Id = 5, Name = "Кабинет «Тихий»", Type = "Cabinet", Capacity = 2, PricePerHour = 800m }
        );

        modelBuilder.Entity<Service>().HasData(
            new Service { Id = 1, Name = "Проектор", Price = 300m, Description = "Аренда проектора на время брони" },
            new Service { Id = 2, Name = "Кофе-брейк", Price = 250m, Description = "Набор кофе и печенья на человека" },
            new Service { Id = 3, Name = "Флипчарт", Price = 150m, Description = "Флипчарт с маркерами" },
            new Service { Id = 4, Name = "Видеоконференция", Price = 400m, Description = "Оборудование для ВКС" },
            new Service { Id = 5, Name = "Печать документов", Price = 100m, Description = "Пакет 50 листов" }
        );

        modelBuilder.Entity<Booking>().HasData(
            new Booking { Id = 1, UserId = 1, WorkspaceId = 1, StartTime = new DateTime(2025, 6, 1, 9, 0, 0), EndTime = new DateTime(2025, 6, 1, 13, 0, 0), Status = "Confirmed" },
            new Booking { Id = 2, UserId = 2, WorkspaceId = 3, StartTime = new DateTime(2025, 6, 1, 10, 0, 0), EndTime = new DateTime(2025, 6, 1, 12, 0, 0), Status = "Confirmed" },
            new Booking { Id = 3, UserId = 3, WorkspaceId = 2, StartTime = new DateTime(2025, 6, 2, 14, 0, 0), EndTime = new DateTime(2025, 6, 2, 18, 0, 0), Status = "Pending" },
            new Booking { Id = 4, UserId = 4, WorkspaceId = 4, StartTime = new DateTime(2025, 6, 3, 11, 0, 0), EndTime = new DateTime(2025, 6, 3, 13, 0, 0), Status = "Cancelled" },
            new Booking { Id = 5, UserId = 5, WorkspaceId = 5, StartTime = new DateTime(2025, 6, 4, 9, 0, 0), EndTime = new DateTime(2025, 6, 4, 17, 0, 0), Status = "Confirmed" }
        );

        modelBuilder.Entity<BookingService>().HasData(
            new BookingService { Id = 1, BookingId = 1, ServiceId = 1, Quantity = 1 },
            new BookingService { Id = 2, BookingId = 1, ServiceId = 2, Quantity = 3 },
            new BookingService { Id = 3, BookingId = 2, ServiceId = 4, Quantity = 1 },
            new BookingService { Id = 4, BookingId = 3, ServiceId = 3, Quantity = 1 },
            new BookingService { Id = 5, BookingId = 5, ServiceId = 5, Quantity = 2 }
        );
    }
}