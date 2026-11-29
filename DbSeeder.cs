using CurrencyExchange.Data.Entities;
using CurrencyExchange.Shared.Enums;
using CurrencyExchange.Shared.Protocol;
using CurrencyExchange.Shared.Security;
using Microsoft.EntityFrameworkCore;

namespace CurrencyExchange.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await EnsureRoleDisplayNamesAsync(db);
        await SeedRolesAsync(db);
        await SeedCurrenciesAsync(db);
        await SeedUsersAsync(db);
        await SeedRatesAsync(db);
        await SeedClientsAsync(db);
        await SeedOperationsAsync(db);
    }

    // Для существующих БД: дозаполнить DisplayName старым ролям, если пуст
    private static async Task EnsureRoleDisplayNamesAsync(AppDbContext db)
    {
        var admin = await db.Roles.FirstOrDefaultAsync(r => r.Name == RoleNames.Administrator);
        if (admin is not null && string.IsNullOrEmpty(admin.DisplayName))
            admin.DisplayName = "Менеджер обменного пункта";

        var op = await db.Roles.FirstOrDefaultAsync(r => r.Name == RoleNames.Operator);
        if (op is not null && string.IsNullOrEmpty(op.DisplayName))
            op.DisplayName = "Кассир-операционист";

        await db.SaveChangesAsync();
    }

    private static async Task SeedRolesAsync(AppDbContext db)
    {
        if (await db.Roles.AnyAsync()) return;

        db.Roles.AddRange(
            new Role
            {
                Name = RoleNames.Administrator,
                DisplayName = "Менеджер обменного пункта",
                Description = "Управление курсами, отчёты, пользователи"
            },
            new Role
            {
                Name = RoleNames.Operator,
                DisplayName = "Кассир-операционист",
                Description = "Клиенты и валютно-обменные операции"
            });
        await db.SaveChangesAsync();
    }

    private static async Task SeedCurrenciesAsync(AppDbContext db)
    {
        if (await db.Currencies.AnyAsync()) return;

        db.Currencies.AddRange(
            new Currency { Code = "BYN", Name = "Белорусский рубль", Symbol = "Br", RatePer = 1, IsActive = true },
            new Currency { Code = "USD", Name = "Доллар США", Symbol = "$", RatePer = 1, IsActive = true },
            new Currency { Code = "EUR", Name = "Евро", Symbol = "€", RatePer = 1, IsActive = true },
            new Currency { Code = "RUB", Name = "Российский рубль", Symbol = "₽", RatePer = 100, IsActive = true });
        await db.SaveChangesAsync();
    }

    private static async Task SeedUsersAsync(AppDbContext db)
    {
        if (await db.Users.AnyAsync()) return;

        var adminRole = await db.Roles.FirstAsync(r => r.Name == RoleNames.Administrator);
        var operatorRole = await db.Roles.FirstAsync(r => r.Name == RoleNames.Operator);

        var users = new (string Login, string Password, string FullName, int RoleId, decimal? Limit)[]
        {
            ("admin",     "Admin123!",    "Ромашко Виктор Петрович",       adminRole.Id, null),
            ("operator1", "Operator123!", "Ковалёва Елена Сергеевна",      operatorRole.Id, 10000m),
            ("operator2", "Operator123!", "Петров Дмитрий Алексеевич",     operatorRole.Id, 5000m),
            ("operator3", "Operator123!", "Сидорова Анна Николаевна",      operatorRole.Id, 50000m),
        };

        foreach (var u in users)
        {
            var (hash, salt) = PasswordHasher.Create(u.Password);
            db.Users.Add(new User
            {
                Login = u.Login,
                FullName = u.FullName,
                PasswordHash = hash,
                PasswordSalt = salt,
                RoleId = u.RoleId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-180),
                OperationLimitByn = u.Limit
            });
        }
        await db.SaveChangesAsync();
    }

    private static async Task SeedRatesAsync(AppDbContext db)
    {
        if (await db.ExchangeRates.AnyAsync()) return;

        var usd = await db.Currencies.FirstAsync(c => c.Code == "USD");
        var eur = await db.Currencies.FirstAsync(c => c.Code == "EUR");
        var rub = await db.Currencies.FirstAsync(c => c.Code == "RUB");

        db.ExchangeRates.AddRange(
            new ExchangeRate { CurrencyId = usd.Id, NbrbRate = 3.2685m, BuyMargin = 0.015m, SellMargin = 0.015m, BuyRate = 3.2195m, SellRate = 3.3175m, UpdatedAt = DateTime.UtcNow },
            new ExchangeRate { CurrencyId = eur.Id, NbrbRate = 3.5000m, BuyMargin = 0.015m, SellMargin = 0.015m, BuyRate = 3.4475m, SellRate = 3.5525m, UpdatedAt = DateTime.UtcNow },
            new ExchangeRate { CurrencyId = rub.Id, NbrbRate = 0.0320m, BuyMargin = 0.02m, SellMargin = 0.02m, BuyRate = 0.0314m, SellRate = 0.0326m, UpdatedAt = DateTime.UtcNow });
        await db.SaveChangesAsync();
    }

    private static async Task SeedClientsAsync(AppDbContext db)
    {
        if (await db.Clients.AnyAsync()) return;

        var names = new[]
        {
            "Иванов Иван Иванович",
            "Петрова Мария Сергеевна",
            "Сидоров Алексей Петрович",
            "Кузнецов Дмитрий Андреевич",
            "Смирнова Елена Владимировна",
            "Попов Андрей Николаевич",
            "Соколова Ольга Викторовна",
            "Лебедев Сергей Александрович",
            "Козлов Максим Игоревич",
            "Новикова Анна Дмитриевна",
            "Морозов Павел Валерьевич",
            "Волкова Ирина Алексеевна",
            "Соловьёв Владимир Петрович",
            "Васильева Наталья Олеговна",
            "Зайцев Денис Михайлович",
            "Павлова Татьяна Юрьевна",
            "Семёнов Артём Вячеславович",
            "Голубева Светлана Андреевна",
            "Виноградов Роман Евгеньевич",
            "Богданова Екатерина Сергеевна",
            "Воробьёв Игорь Дмитриевич",
            "Фёдорова Юлия Александровна",
            "Михайлов Антон Викторович",
            "Беляева Кристина Олеговна",
            "Тарасов Николай Сергеевич",
            "Белов Егор Андреевич",
            "Комаров Вадим Петрович",
            "Орлова Дарья Игоревна",
            "Киселёв Артур Витальевич",
            "Макарова Виктория Романовна",
            "Андреев Степан Дмитриевич",
            "Ковалёва Алина Игоревна",
            "Ильин Глеб Максимович",
            "Гусева Полина Андреевна",
            "Титов Матвей Сергеевич",
            "Кузьмина София Артёмовна",
            "Кудрявцев Лев Денисович",
            "Баранова Милана Максимовна",
            "Филиппов Тимофей Ильич",
            "Панова Валерия Дмитриевна"
        };

        var random = new Random(42);
        var now = DateTime.UtcNow;

        for (int i = 0; i < names.Length; i++)
        {
            var passport = random.Next(100) < 85
                ? $"MP{random.Next(1000000, 9999999)}"
                : null;

            var phoneCode = random.Next(4) switch
            {
                0 => "29", 1 => "33", 2 => "44", _ => "25"
            };
            var phone = $"+375 ({phoneCode}) {random.Next(100, 999)}-{random.Next(10, 99)}-{random.Next(10, 99)}";
            var email = random.Next(100) < 60
                ? $"client{(i + 1):D2}@mail.by"
                : null;

            db.Clients.Add(new Client
            {
                FullName = names[i],
                Passport = passport,
                Phone = phone,
                Email = email,
                IsActive = random.Next(100) < 95,
                CreatedAt = now.AddDays(-random.Next(30, 365))
            });
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedOperationsAsync(AppDbContext db)
    {
        if (await db.Operations.AnyAsync()) return;

        var random = new Random(2026);
        var now = DateTime.UtcNow;

        var clients = await db.Clients.Where(c => c.IsActive).ToListAsync();
        var rates = await db.ExchangeRates.Include(r => r.Currency).ToListAsync();
        var operators = await db.Users
            .Where(u => u.Role.Name == RoleNames.Operator && u.IsActive)
            .ToListAsync();
        var admin = await db.Users.FirstAsync(u => u.Login == "admin");

        if (clients.Count == 0 || rates.Count == 0 || operators.Count == 0) return;

        for (int i = 0; i < 80; i++)
        {
            var rate = rates[random.Next(rates.Count)];
            var type = random.Next(2) == 0 ? OperationType.Buy : OperationType.Sell;
            var appliedRate = type == OperationType.Buy ? rate.BuyRate : rate.SellRate;

            decimal amount = rate.Currency.Code switch
            {
                "USD" => random.Next(5, 200) * 10m,
                "EUR" => random.Next(5, 150) * 10m,
                "RUB" => random.Next(10, 500) * 100m,
                _ => 100m
            };

            var amountByn = Math.Round(amount * appliedRate, 2, MidpointRounding.AwayFromZero);
            var client = random.Next(100) < 70 ? clients[random.Next(clients.Count)] : null;
            var user = operators[random.Next(operators.Count)];

            var createdAt = now
                .AddDays(-random.Next(0, 90))
                .AddHours(-random.Next(0, 24))
                .AddMinutes(-random.Next(0, 60));
            if (createdAt > now) createdAt = now.AddMinutes(-random.Next(5, 60));

            var op = new Operation
            {
                ClientId = client?.Id,
                CurrencyId = rate.CurrencyId,
                Type = type,
                Amount = amount,
                Rate = appliedRate,
                AmountByn = amountByn,
                UserId = user.Id,
                CreatedAt = createdAt,
                Comment = random.Next(100) < 20 ? "Плановый обмен" : null
            };

            if (random.Next(100) < 5)
            {
                op.IsVoided = true;
                op.VoidedAt = createdAt.AddHours(random.Next(1, 24));
                op.VoidedByUserId = admin.Id;
                op.VoidReason = "Ошибка оператора при вводе суммы";
            }

            db.Operations.Add(op);
        }

        await db.SaveChangesAsync();
    }
}
