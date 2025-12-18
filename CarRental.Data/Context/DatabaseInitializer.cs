using System;
using System.Linq;
using System.Threading.Tasks;
using CarRental.Data.Services;
using CarRental.Domain.Entities;
using CarRental.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Data.Context
{
    public static class DatabaseInitializer
    {
        public static async Task InitializeAsync(CarRentalDbContext context)
        {
            // Créer la base de données si elle n'existe pas
            await context.Database.EnsureCreatedAsync();

            // Vérifier si des données existent déjà
            if (await context.Users.AnyAsync())
                return; // Base déjà initialisée

            Console.WriteLine("Initialisation de la base de données...");

            // Ajouter un utilisateur admin par défaut
            var adminUser = new User
            {
                FirstName = "Admin",
                LastName = "System",
                Email = "admin@carrent.com",
                PasswordHash = PasswordHasher.HashPassword("Admin@123"),
                Role = UserRole.Admin,
                CreatedDate = DateTime.Now,
                IsActive = true
            };
            await context.Users.AddAsync(adminUser);

            // Ajouter un employé de test
            var employee = new User
            {
                FirstName = "Ahmed",
                LastName = "Benali",
                Email = "ahmed@carrent.com",
                PasswordHash = PasswordHasher.HashPassword("Employee@123"),
                Role = UserRole.Employee,
                CreatedDate = DateTime.Now,
                IsActive = true
            };
            await context.Users.AddAsync(employee);

            await context.SaveChangesAsync();
            Console.WriteLine("✓ Utilisateurs créés");

            // Les types de véhicules sont déjà créés via le Seed dans OnModelCreating
            var vehicleTypes = await context.VehicleTypes.ToListAsync();
            Console.WriteLine($"✓ {vehicleTypes.Count} types de véhicules chargés");

            // Ajouter des véhicules
            var vehicles = new[]
            {
                new Vehicle
                {
                    VehicleTypeId = 1,
                    Brand = "Renault",
                    Model = "Clio",
                    Year = 2023,
                    RegistrationNumber = "ABC-1234",
                    Color = "Blanc",
                    Seats = 5,
                    DailyRate = 250.00m,
                    IsAvailable = true,
                    Mileage = 15000,
                    ImagePath = "/images/vehicles/clio.jpg",
                    CreatedDate = DateTime.Now
                },
                new Vehicle
                {
                    VehicleTypeId = 1,
                    Brand = "Peugeot",
                    Model = "208",
                    Year = 2023,
                    RegistrationNumber = "DEF-5678",
                    Color = "Rouge",
                    Seats = 5,
                    DailyRate = 280.00m,
                    IsAvailable = true,
                    Mileage = 8000,
                    ImagePath = "/images/vehicles/208.jpg",
                    CreatedDate = DateTime.Now
                },
                new Vehicle
                {
                    VehicleTypeId = 2,
                    Brand = "Peugeot",
                    Model = "508",
                    Year = 2023,
                    RegistrationNumber = "GHI-9012",
                    Color = "Noir",
                    Seats = 5,
                    DailyRate = 400.00m,
                    IsAvailable = true,
                    Mileage = 12000,
                    ImagePath = "/images/vehicles/508.jpg",
                    CreatedDate = DateTime.Now
                },
                new Vehicle
                {
                    VehicleTypeId = 2,
                    Brand = "Volkswagen",
                    Model = "Passat",
                    Year = 2022,
                    RegistrationNumber = "JKL-3456",
                    Color = "Gris",
                    Seats = 5,
                    DailyRate = 380.00m,
                    IsAvailable = true,
                    Mileage = 25000,
                    ImagePath = "/images/vehicles/passat.jpg",
                    CreatedDate = DateTime.Now
                },
                new Vehicle
                {
                    VehicleTypeId = 3,
                    Brand = "Dacia",
                    Model = "Duster",
                    Year = 2023,
                    RegistrationNumber = "MNO-7890",
                    Color = "Bleu",
                    Seats = 5,
                    DailyRate = 350.00m,
                    IsAvailable = true,
                    Mileage = 10000,
                    ImagePath = "/images/vehicles/duster.jpg",
                    CreatedDate = DateTime.Now
                },
                new Vehicle
                {
                    VehicleTypeId = 3,
                    Brand = "Toyota",
                    Model = "RAV4",
                    Year = 2024,
                    RegistrationNumber = "PQR-1357",
                    Color = "Argent",
                    Seats = 5,
                    DailyRate = 500.00m,
                    IsAvailable = true,
                    Mileage = 5000,
                    ImagePath = "/images/vehicles/rav4.jpg",
                    CreatedDate = DateTime.Now
                },
                new Vehicle
                {
                    VehicleTypeId = 3,
                    Brand = "Nissan",
                    Model = "Qashqai",
                    Year = 2023,
                    RegistrationNumber = "STU-2468",
                    Color = "Blanc",
                    Seats = 5,
                    DailyRate = 420.00m,
                    IsAvailable = true,
                    Mileage = 18000,
                    ImagePath = "/images/vehicles/qashqai.jpg",
                    CreatedDate = DateTime.Now
                },
                new Vehicle
                {
                    VehicleTypeId = 4,
                    Brand = "Renault",
                    Model = "Kangoo",
                    Year = 2022,
                    RegistrationNumber = "VWX-9753",
                    Color = "Blanc",
                    Seats = 2,
                    DailyRate = 320.00m,
                    IsAvailable = true,
                    Mileage = 35000,
                    ImagePath = "/images/vehicles/kangoo.jpg",
                    CreatedDate = DateTime.Now
                },
                new Vehicle
                {
                    VehicleTypeId = 5,
                    Brand = "Mercedes",
                    Model = "Classe E",
                    Year = 2024,
                    RegistrationNumber = "YZA-4680",
                    Color = "Noir",
                    Seats = 5,
                    DailyRate = 800.00m,
                    IsAvailable = true,
                    Mileage = 2000,
                    ImagePath = "/images/vehicles/mercedes-e.jpg",
                    CreatedDate = DateTime.Now
                },
                new Vehicle
                {
                    VehicleTypeId = 5,
                    Brand = "BMW",
                    Model = "Série 5",
                    Year = 2024,
                    RegistrationNumber = "BCD-1593",
                    Color = "Gris",
                    Seats = 5,
                    DailyRate = 850.00m,
                    IsAvailable = true,
                    Mileage = 3000,
                    ImagePath = "/images/vehicles/bmw5.jpg",
                    CreatedDate = DateTime.Now
                },
                new Vehicle
                {
                    VehicleTypeId = 1,
                    Brand = "Fiat",
                    Model = "500",
                    Year = 2023,
                    RegistrationNumber = "EFG-7531",
                    Color = "Jaune",
                    Seats = 4,
                    DailyRate = 200.00m,
                    IsAvailable = true,
                    Mileage = 12000,
                    ImagePath = "/images/vehicles/fiat500.jpg",
                    CreatedDate = DateTime.Now
                },
                new Vehicle
                {
                    VehicleTypeId = 2,
                    Brand = "Hyundai",
                    Model = "Elantra",
                    Year = 2023,
                    RegistrationNumber = "HIJ-9517",
                    Color = "Blanc",
                    Seats = 5,
                    DailyRate = 370.00m,
                    IsAvailable = true,
                    Mileage = 15000,
                    ImagePath = "/images/vehicles/elantra.jpg",
                    CreatedDate = DateTime.Now
                }
            };
            await context.Vehicles.AddRangeAsync(vehicles);
            await context.SaveChangesAsync();
            Console.WriteLine($"✓ {vehicles.Length} véhicules créés");

            // Ajouter des clients de test
            var clients = new[]
            {
                new Client
                {
                    FirstName = "Mohammed",
                    LastName = "Alami",
                    Email = "mohammed.alami@email.com",
                    Phone = "+212612345678",
                    Address = "123 Avenue Mohammed V",
                    City = "Marrakech",
                    LicenseNumber = "DL123456",
                    PasswordHash = PasswordHasher.HashPassword("Client@123"),
                    CreatedDate = DateTime.Now,
                    IsActive = true
                },
                new Client
                {
                    FirstName = "Fatima",
                    LastName = "Zahra",
                    Email = "fatima.zahra@email.com",
                    Phone = "+212623456789",
                    Address = "45 Rue Hassan II",
                    City = "Casablanca",
                    LicenseNumber = "DL789012",
                    PasswordHash = PasswordHasher.HashPassword("Client@123"),
                    CreatedDate = DateTime.Now,
                    IsActive = true
                },
                new Client
                {
                    FirstName = "Youssef",
                    LastName = "Bennani",
                    Email = "youssef.bennani@email.com",
                    Phone = "+212634567890",
                    Address = "78 Boulevard Zerktouni",
                    City = "Rabat",
                    LicenseNumber = "DL345678",
                    PasswordHash = PasswordHasher.HashPassword("Client@123"),
                    CreatedDate = DateTime.Now,
                    IsActive = true
                }
            };
            await context.Clients.AddRangeAsync(clients);
            await context.SaveChangesAsync();
            Console.WriteLine($"✓ {clients.Length} clients créés");

            // Ajouter des locations de test
            var rentals = new[]
            {
                new Rental
                {
                    ClientId = 1,
                    VehicleId = 1,
                    StartDate = DateTime.Now.AddDays(5),
                    EndDate = DateTime.Now.AddDays(8),
                    TotalAmount = 750.00m,
                    Status = RentalStatus.Confirmed,
                    CreatedDate = DateTime.Now,
                    QRCode = "RENTAL-001-" + DateTime.Now.Ticks,
                    Notes = "Client régulier"
                },
                new Rental
                {
                    ClientId = 2,
                    VehicleId = 6,
                    StartDate = DateTime.Now.AddDays(-2),
                    EndDate = DateTime.Now.AddDays(5),
                    TotalAmount = 3500.00m,
                    Status = RentalStatus.Active,
                    CreatedDate = DateTime.Now.AddDays(-3),
                    QRCode = "RENTAL-002-" + DateTime.Now.Ticks,
                    Notes = "Location longue durée"
                },
                new Rental
                {
                    ClientId = 3,
                    VehicleId = 3,
                    StartDate = DateTime.Now.AddDays(-10),
                    EndDate = DateTime.Now.AddDays(-5),
                    TotalAmount = 2000.00m,
                    Status = RentalStatus.Completed,
                    ActualReturnDate = DateTime.Now.AddDays(-5),
                    CreatedDate = DateTime.Now.AddDays(-12),
                    QRCode = "RENTAL-003-" + DateTime.Now.Ticks
                }
            };
            await context.Rentals.AddRangeAsync(rentals);
            await context.SaveChangesAsync();
            Console.WriteLine($"✓ {rentals.Length} locations créées");

            // Ajouter des paiements
            var payments = new[]
            {
                new Payment
                {
                    RentalId = 1,
                    Amount = 750.00m,
                    PaymentDate = DateTime.Now,
                    PaymentMethod = PaymentMethod.CreditCard,
                    Status = PaymentStatus.Completed,
                    TransactionId = "TXN-" + Guid.NewGuid().ToString().Substring(0, 8)
                },
                new Payment
                {
                    RentalId = 2,
                    Amount = 3500.00m,
                    PaymentDate = DateTime.Now.AddDays(-3),
                    PaymentMethod = PaymentMethod.Cash,
                    Status = PaymentStatus.Completed,
                    TransactionId = "TXN-" + Guid.NewGuid().ToString().Substring(0, 8)
                },
                new Payment
                {
                    RentalId = 3,
                    Amount = 2000.00m,
                    PaymentDate = DateTime.Now.AddDays(-10),
                    PaymentMethod = PaymentMethod.BankTransfer,
                    Status = PaymentStatus.Completed,
                    TransactionId = "TXN-" + Guid.NewGuid().ToString().Substring(0, 8)
                }
            };
            await context.Payments.AddRangeAsync(payments);
            await context.SaveChangesAsync();
            Console.WriteLine($"✓ {payments.Length} paiements créés");

            // Ajouter des alertes d'entretien
            var alerts = new[]
            {
                new MaintenanceAlert
                {
                    VehicleId = 4,
                    AlertDate = DateTime.Now,
                    Type = MaintenanceType.OilChange,
                    Description = "Vidange nécessaire - 25000 km atteints",
                    IsResolved = false
                },
                new MaintenanceAlert
                {
                    VehicleId = 8,
                    AlertDate = DateTime.Now.AddDays(-5),
                    Type = MaintenanceType.TireRotation,
                    Description = "Rotation des pneus recommandée",
                    IsResolved = false
                },
                new MaintenanceAlert
                {
                    VehicleId = 1,
                    AlertDate = DateTime.Now.AddDays(-15),
                    Type = MaintenanceType.GeneralService,
                    Description = "Révision générale effectuée",
                    IsResolved = true,
                    ResolvedDate = DateTime.Now.AddDays(-10),
                    Cost = 1500.00m,
                    ResolutionNotes = "Révision complète + changement des plaquettes de frein"
                }
            };
            await context.MaintenanceAlerts.AddRangeAsync(alerts);
            await context.SaveChangesAsync();
            Console.WriteLine($"✓ {alerts.Length} alertes d'entretien créées");

            Console.WriteLine("\n✓✓✓ Base de données initialisée avec succès! ✓✓✓");
            Console.WriteLine("\nComptes créés:");
            Console.WriteLine("  Admin:    admin@carrent.com / Admin@123");
            Console.WriteLine("  Employee: ahmed@carrent.com / Employee@123");
            Console.WriteLine("  Client:   mohammed.alami@email.com / Client@123");
        }
    }
}