using SportRental.Data;
using SportRental.Models;

namespace SportRental.Tests
{
    public class TestData
    {
        /*public void Generate()
        {
            using (ApplicationDbContext db = new ApplicationDbContext())
            {
                List<Role> roles = new List<Role>
                {
                    new Role() { Name = "Admin" },
                    new Role() { Name = "User" }
                };
                List<User> users = new List<User>
                {
                    new User() { FirstName = "Алексей", LastName = "Андреев", Role = roles[0], PhoneNumber="+79055696354"},
                    new User() { FirstName = "Александр", LastName = "Абрамов", Role = roles[1], PhoneNumber="+79060315101"},
                    new User() { FirstName = "Ульяна", LastName = "Александрова", Role = roles[1], PhoneNumber="+79067988900"},
                    new User() { FirstName = "Матвей", LastName = "Гаврилов", Role = roles[1], PhoneNumber="+79094758979"},
                    new User() { FirstName = "Роман", LastName = "Горелов", Role = roles[1]},
                    new User() { FirstName = "Мария", LastName = "Грачева", Role = roles[1]}
                };

                List<Category> categories = new List<Category>
                {
                    new Category() { Name = "Сноуборды" },
                    new Category() { Name = "Лыжи" },
                    new Category() { Name = "Коньки" }
                };

                List<Equipment> equipments = new List<Equipment>
                {
                    new Equipment() { Name = "Сноуборд Nitro BANKER", Category = categories[0], IsAvailable = true, PricePerDay = 1200},
                    new Equipment() { Name = "Сноуборд Bataleon SPIRIT", Category = categories[0], IsAvailable = true, PricePerDay = 1500},
                    new Equipment() { Name = "Сноуборд Nitro PRIME RAW WIDE", Category = categories[0], IsAvailable = true, PricePerDay = 2000},

                    new Equipment() { Name = "Беговые лыжи Nordway Classic", Category = categories[1], IsAvailable = true, PricePerDay = 700},
                    new Equipment() { Name = "Беговые лыжи Madshus Nordseter Carbon Skate", Category = categories[1], IsAvailable = true, PricePerDay = 500},
                    new Equipment() { Name = "Беговые лыжи Fischer LS Combi IFP", Category = categories[1], IsAvailable = true, PricePerDay = 700},

                    new Equipment() { Name = "Коньки хоккейные Fischer RC One IS2 SR", Category = categories[2], IsAvailable = true, PricePerDay = 250},
                    new Equipment() { Name = "Коньки хоккейные Bauer Supreme M30 SR D", Category = categories[2], IsAvailable = true, PricePerDay = 300},
                    new Equipment() { Name = "Коньки хоккейные Nordway NDW700", Category = categories[2], IsAvailable = true, PricePerDay = 200}
                };
                List<Rental> rentals = new List<Rental>
                {
                    new Rental() 
                    { 
                        StartDate = new DateTime(2025, 3, 14, 13, 30, 00), 
                        EndDate = new DateTime(2025, 3, 15, 13, 30, 00), 
                        User = users[1], 
                        Equipment = equipments[8],
                        isPaid = true
                    },
                    new Rental()
                    {
                        StartDate = new DateTime(2025, 3, 14, 12, 30, 00),
                        EndDate = new DateTime(2025, 3, 15, 12, 30, 00),
                        User = users[1],
                        Equipment = equipments[7],
                        isPaid = true
                    },
                    new Rental()
                    {
                        StartDate = new DateTime(2025, 3, 14, 11, 00, 00),
                        EndDate = new DateTime(2025, 3, 25, 11, 00, 00),
                        User = users[2],
                        Equipment = equipments[6],
                        isPaid = true
                    },
                    new Rental()
                    {
                        StartDate = new DateTime(2025, 3, 10, 11, 00, 00),
                        EndDate = new DateTime(2025, 3, 30, 11, 00, 00),
                        User = users[3],
                        Equipment = equipments[5],
                        isPaid = true
                    },
                    new Rental()
                    {
                        StartDate = new DateTime(2025, 3, 10, 11, 00, 00),
                        EndDate = new DateTime(2025, 3, 30, 11, 00, 00),
                        User = users[3],
                        Equipment = equipments[1],
                        isPaid = true
                    }
                };
                db.Roles.AddRange(roles);
                db.Users.AddRange(users);
                db.Categories.AddRange(categories);
                db.Equipments.AddRange(equipments);
                db.Rentals.AddRange(rentals);
                db.SaveChanges();
            }
        }*/
    }
}
