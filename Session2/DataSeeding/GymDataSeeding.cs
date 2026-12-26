using MVC.Contexts;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using MVC.Entities;
using MVC.Entities.Enums;
using Microsoft.Extensions.Logging;

namespace MVC.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(this GymDbContext dbcontext, string seedFilePath, ILogger logger, CancellationToken ct = default)
        {
            try
            {
                if (!await dbcontext.Plans.AnyAsync(ct))
                {
                    var Plans = LoadDataFromJsonFile<Plan>("plans.json", seedFilePath);
                    if (Plans.Count > 0)
                    {
                        dbcontext.Plans.AddRange(Plans);
                        logger.LogInformation($"Seeded {Plans.Count} plans.");
                    }
                }

                if (dbcontext.ChangeTracker.HasChanges())
                {
                    await dbcontext.SaveChangesAsync(ct);
                }

                await SeedTrainersAsync(dbcontext, logger, ct);
                await SeedMembersAsync(dbcontext, logger, ct);
                await SeedMembershipsAsync(dbcontext, logger, ct);
                await SeedSessionsAsync(dbcontext, logger, ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Gym Data Seeding Failed.");
            }
        }

        private static Address Addr(int building, string street, string city) =>
            new Address { BuildingNumber = building, Street = street, City = city };

        private static DateTime At(int dayOffset, int hour, int minute = 0) =>
            DateTime.Today.AddDays(dayOffset).AddHours(hour).AddMinutes(minute);

        private static async Task SeedTrainersAsync(GymDbContext db, ILogger logger, CancellationToken ct)
        {
            if (await db.Trainers.AnyAsync(ct)) return;

            var trainers = new List<Trainer>
            {
                new() { Name = "Karim Mostafa",  Email = "karim.mostafa@gmail.com",  Phone = "01001234501", DateOfBirth = new DateOnly(1990, 3, 14), Gender = Gender.Male,   Specialties = Specialties.GeneralFitness, HireDate = DateTime.Today.AddYears(-4).AddDays(-20),  Address = Addr(12, "Tahrir Street", "Cairo") },
                new() { Name = "Mona Adel",      Email = "mona.adel@gmail.com",      Phone = "01112345602", DateOfBirth = new DateOnly(1993, 7, 2),  Gender = Gender.Female, Specialties = Specialties.Yoga,           HireDate = DateTime.Today.AddYears(-3).AddDays(-45),  Address = Addr(48, "Road 9", "Maadi") },
                new() { Name = "Omar Hassan",    Email = "omar.hassan@gmail.com",    Phone = "01223456703", DateOfBirth = new DateOnly(1988, 11, 25), Gender = Gender.Male,  Specialties = Specialties.Boxing,         HireDate = DateTime.Today.AddYears(-5).AddDays(-10),  Address = Addr(7, "El Nozha Street", "Giza") },
                new() { Name = "Nour El Sayed",  Email = "nour.elsayed@gmail.com",   Phone = "01512345604", DateOfBirth = new DateOnly(1995, 1, 19), Gender = Gender.Female, Specialties = Specialties.CrossFit,       HireDate = DateTime.Today.AddYears(-2).AddDays(-100), Address = Addr(23, "Abbas El Akkad Street", "Nasr City") },
                new() { Name = "Youssef Ibrahim", Email = "youssef.ibrahim@gmail.com", Phone = "01009876505", DateOfBirth = new DateOnly(1991, 9, 8), Gender = Gender.Male,  Specialties = Specialties.GeneralFitness, HireDate = DateTime.Today.AddYears(-1).AddDays(-60),  Address = Addr(15, "Corniche Road", "Alexandria") },
            };

            db.Trainers.AddRange(trainers);
            await db.SaveChangesAsync(ct);
            logger.LogInformation($"Seeded {trainers.Count} trainers.");
        }

        private static async Task SeedMembersAsync(GymDbContext db, ILogger logger, CancellationToken ct)
        {
            if (await db.Members.AnyAsync(ct)) return;

            // CreatedAt is the member's join date.
            var members = new List<Member>
            {
                new() { Name = "Ahmed Hassan",   Email = "ahmed.hassan@gmail.com",   Phone = "01198765406", DateOfBirth = new DateOnly(1998, 4, 12), Gender = Gender.Male,   CreatedAt = DateTime.Today.AddDays(-120), Address = Addr(5,  "El Haram Street", "Giza") },
                new() { Name = "Sara Mahmoud",   Email = "sara.mahmoud@gmail.com",   Phone = "01287654307", DateOfBirth = new DateOnly(2000, 8, 30), Gender = Gender.Female, CreatedAt = DateTime.Today.AddDays(-95),  Address = Addr(31, "Mostafa El Nahas Street", "Nasr City") },
                new() { Name = "Omar Khaled",    Email = "omar.khaled@gmail.com",    Phone = "01587654208", DateOfBirth = new DateOnly(1996, 1, 5),  Gender = Gender.Male,   CreatedAt = DateTime.Today.AddDays(-80),  Address = Addr(18, "Road 233", "Maadi") },
                new() { Name = "Mariam Ali",     Email = "mariam.ali@gmail.com",     Phone = "01011112209", DateOfBirth = new DateOnly(1999, 12, 21), Gender = Gender.Female, CreatedAt = DateTime.Today.AddDays(-70), Address = Addr(9,  "Gameat El Dowal Street", "Giza") },
                new() { Name = "Youssef Nabil",  Email = "youssef.nabil@gmail.com",  Phone = "01122223310", DateOfBirth = new DateOnly(1994, 6, 17), Gender = Gender.Male,   CreatedAt = DateTime.Today.AddDays(-65),  Address = Addr(44, "Fouad Street", "Alexandria") },
                new() { Name = "Laila Samir",    Email = "laila.samir@gmail.com",    Phone = "01233334411", DateOfBirth = new DateOnly(2001, 3, 9),  Gender = Gender.Female, CreatedAt = DateTime.Today.AddDays(-50),  Address = Addr(27, "Road 9", "Maadi") },
                new() { Name = "Mohamed Tarek",  Email = "mohamed.tarek@gmail.com",  Phone = "01544445512", DateOfBirth = new DateOnly(1992, 10, 28), Gender = Gender.Male,  CreatedAt = DateTime.Today.AddDays(-430), Address = Addr(3,  "Salah Salem Street", "Cairo") },
                new() { Name = "Hana Ashraf",    Email = "hana.ashraf@gmail.com",    Phone = "01001122313", DateOfBirth = new DateOnly(1997, 5, 14), Gender = Gender.Female, CreatedAt = DateTime.Today.AddDays(-60),  Address = Addr(61, "Makram Ebeid Street", "Nasr City") },
                new() { Name = "Ali Fathy",      Email = "ali.fathy@gmail.com",      Phone = "01112233414", DateOfBirth = new DateOnly(1995, 2, 3),  Gender = Gender.Male,   CreatedAt = DateTime.Today.AddDays(-25),  Address = Addr(14, "El Geish Road", "Alexandria") },
                new() { Name = "Dina Magdy",     Email = "dina.magdy@gmail.com",     Phone = "01223344515", DateOfBirth = new DateOnly(2002, 7, 22), Gender = Gender.Female, CreatedAt = DateTime.Today.AddDays(-12),  Address = Addr(36, "Faisal Street", "Giza") },
                new() { Name = "Khaled Salah",   Email = "khaled.salah@gmail.com",   Phone = "01514455616", DateOfBirth = new DateOnly(1993, 11, 11), Gender = Gender.Male,  CreatedAt = DateTime.Today.AddDays(-8),   Address = Addr(20, "Road 82", "Maadi") },
                new() { Name = "Nada Ibrahim",   Email = "nada.ibrahim@gmail.com",   Phone = "01005566717", DateOfBirth = new DateOnly(2000, 9, 1),  Gender = Gender.Female, CreatedAt = DateTime.Today.AddDays(-2),   Address = Addr(8,  "Tahrir Street", "Cairo") },
            };

            db.Members.AddRange(members);
            await db.SaveChangesAsync(ct);
            logger.LogInformation($"Seeded {members.Count} members.");
        }

        private static async Task SeedMembershipsAsync(GymDbContext db, ILogger logger, CancellationToken ct)
        {
            if (await db.Memberships.AnyAsync(ct)) return;

            var plans = await db.Plans.ToDictionaryAsync(p => p.Name, ct);
            var members = await db.Members.OrderBy(m => m.Id).ToListAsync(ct);
            if (members.Count < 10 || plans.Count == 0) return;

            var memberships = new List<Membership>();

            // (member index, plan name, start offset in days from today)
            // Negative = already started, positive = upcoming. The Annual Plan only has an
            // expired membership, so it stays editable and deactivatable in the demo.
            var rows = new (int Member, string Plan, int StartOffset)[]
            {
                (0, "Basic Plan",    -10),   // active
                (1, "Standard Plan", -25),   // active
                (2, "Premium Plan",  -40),   // active
                (3, "Premium Plan",   -5),   // active
                (4, "Basic Plan",    -45),   // expired
                (4, "Basic Plan",    -12),   // renewed, active
                (5, "Standard Plan", -20),   // active
                (6, "Annual Plan",  -400),   // expired
                (7, "Basic Plan",    -50),   // expired
                (8, "Standard Plan",  -2),   // active
                (9, "Premium Plan",    3),   // upcoming
            };

            foreach (var row in rows)
            {
                if (!plans.TryGetValue(row.Plan, out var plan)) continue;

                var start = DateTime.Today.AddDays(row.StartOffset);
                memberships.Add(new Membership
                {
                    MemberId = members[row.Member].Id,
                    PlanId = plan.Id,
                    StartDate = start,
                    EndDate = start.AddDays(plan.DurationDays),
                    CreatedAt = start
                });
            }

            db.Memberships.AddRange(memberships);
            await db.SaveChangesAsync(ct);
            logger.LogInformation($"Seeded {memberships.Count} memberships.");
        }

        private static async Task SeedSessionsAsync(GymDbContext db, ILogger logger, CancellationToken ct)
        {
            if (await db.Sessions.AnyAsync(ct)) return;

            var t = await db.Trainers.OrderBy(x => x.Id).ToListAsync(ct);
            if (t.Count < 5) return;

            var now = DateTime.Now;

            var sessions = new List<Session>
            {
                // Completed
                new() { Description = "Evening Strength Circuit",  Capacity = 20, TrainerId = t[0].Id, StartDate = At(-6, 18),     EndDate = At(-6, 19) },
                new() { Description = "Sunrise Vinyasa Yoga",      Capacity = 15, TrainerId = t[1].Id, StartDate = At(-4, 7),      EndDate = At(-4, 8) },
                new() { Description = "Boxing Fundamentals",       Capacity = 12, TrainerId = t[2].Id, StartDate = At(-3, 19),     EndDate = At(-3, 20) },
                new() { Description = "CrossFit WOD",              Capacity = 18, TrainerId = t[3].Id, StartDate = At(-1, 17, 30), EndDate = At(-1, 18, 30) },

                // Ongoing for the hour after the app first starts
                new() { Description = "Open Mobility and Stretch", Capacity = 25, TrainerId = t[4].Id, StartDate = now.AddMinutes(-20), EndDate = now.AddMinutes(40) },

                // Upcoming
                new() { Description = "Morning Yoga Flow",         Capacity = 15, TrainerId = t[1].Id, StartDate = At(1, 7),       EndDate = At(1, 8) },
                new() { Description = "Boxing Cardio Combos",      Capacity = 12, TrainerId = t[2].Id, StartDate = At(1, 18),      EndDate = At(1, 19) },
                new() { Description = "CrossFit Power Hour",       Capacity = 18, TrainerId = t[3].Id, StartDate = At(2, 17),      EndDate = At(2, 18) },
                new() { Description = "HIIT for Beginners",        Capacity = 25, TrainerId = t[0].Id, StartDate = At(2, 19),      EndDate = At(2, 20) },
                new() { Description = "Functional Fitness",        Capacity = 20, TrainerId = t[4].Id, StartDate = At(3, 8),       EndDate = At(3, 9, 30) },
                new() { Description = "Restorative Yoga",          Capacity = 12, TrainerId = t[1].Id, StartDate = At(4, 18, 30),  EndDate = At(4, 19, 30) },
                new() { Description = "Weekend Boxing Bootcamp",   Capacity = 15, TrainerId = t[2].Id, StartDate = At(5, 10),      EndDate = At(5, 11) },
                new() { Description = "Saturday CrossFit Challenge", Capacity = 20, TrainerId = t[3].Id, StartDate = At(6, 11),    EndDate = At(6, 12) },
            };

            db.Sessions.AddRange(sessions);
            await db.SaveChangesAsync(ct);
            logger.LogInformation($"Seeded {sessions.Count} sessions.");
        }

        private static List<T> LoadDataFromJsonFile<T>(string fileName, string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Seed data file not found:{filePath}");
            }
            var data = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            options.Converters.Add(new JsonStringEnumConverter());
            return JsonSerializer.Deserialize<List<T>>(data, options);
        }
    }
}