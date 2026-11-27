
using ShoeShopva.models;

namespace ShoeShopva
{
    public static class SeedData
    {
        public static AppData CreateDefault()
        {
            AppData data = new AppData();

           
            data.Roles.Add(new Role { Id = 1, Name = "Администратор" });
            data.Roles.Add(new Role { Id = 2, Name = "Менеджер" });
            data.Roles.Add(new Role { Id = 3, Name = "Клиент" });

            
            data.Statuses.Add(new Status { Id = 1, Name = "Новый" });
            data.Statuses.Add(new Status { Id = 2, Name = "Завершен" });

            data.Measurements.Add(new Measurement { Id = 1, Name = "шт." });
            data.Measurements.Add(new Measurement { Id = 2, Name = "кг" });
            data.Measurements.Add(new Measurement { Id = 3, Name = "мешок" });
            data.Measurements.Add(new Measurement { Id = 4, Name = "м" });
            data.Measurements.Add(new Measurement { Id = 5, Name = "л" });
            data.Measurements.Add(new Measurement { Id = 6, Name = "упаковка" });

            
            string[] types =
            {
                "Сухие смеси",
                "Укрывные материалы",
                "Блоки",
                "Плиты",
                "Кирпич",
                "Отделочные материалы",
                "Краски",
                "Инструменты",
                "Средства защиты",
                "Электрика",
                "Сантехника"
            };

            for (int i = 0; i < types.Length; i++)
            {
                data.ProductTypes.Add(new ProductType
                {
                    Id = i + 1,
                    Name = types[i]
                });
            }

            
            string[] cities =
            {
                "Москва",
                "Санкт-Петербург",
                "Казань",
                "Екатеринбург",
                "Новосибирск",
                "Нижний Новгород"
            };

            for (int i = 0; i < cities.Length; i++)
            {
                data.Cities.Add(new City
                {
                    Id = i + 1,
                    Name = cities[i]
                });
            }

            
            data.Users.Add(new User
            {
                Id = 1,
                FullName = "Ворсин Петр Евгеньевич",
                Login = "participant01@example.org",
                Password = "Test01Pass",
                RoleId = 1
            });

            data.Users.Add(new User
            {
                Id = 2,
                FullName = "Старикова Елена Павловна",
                Login = "participant02@example.org",
                Password = "Test02Pass",
                RoleId = 1
            });

            data.Users.Add(new User
            {
                Id = 3,
                FullName = "Одинцов Серафим Артёмович",
                Login = "participant03@example.org",
                Password = "Test03Pass",
                RoleId = 1
            });

            data.Users.Add(new User
            {
                Id = 4,
                FullName = "Степанов Михаил Артёмович",
                Login = "participant04@example.org",
                Password = "Test04Pass",
                RoleId = 2
            });

            data.Users.Add(new User
            {
                Id = 5,
                FullName = "Ворсин Петр Евгеньевич",
                Login = "participant05@example.org",
                Password = "Test05Pass",
                RoleId = 2
            });

            data.Users.Add(new User
            {
                Id = 6,
                FullName = "Старикова Елена Павловна",
                Login = "participant06@example.org",
                Password = "Test06Pass",
                RoleId = 2
            });

            data.Users.Add(new User
            {
                Id = 7,
                FullName = "Михайлюк Анна Вячеславовна",
                Login = "participant07@example.org",
                Password = "Test07Pass",
                RoleId = 3
            });

            data.Users.Add(new User
            {
                Id = 8,
                FullName = "Ситдикова Елена Анатольевна",
                Login = "participant08@example.org",
                Password = "Test08Pass",
                RoleId = 3
            });

            data.Users.Add(new User
            {
                Id = 9,
                FullName = "Никифорова Весения Николаевна",
                Login = "participant09@example.org",
                Password = "Test09Pass",
                RoleId = 3
            });

            data.Users.Add(new User
            {
                Id = 10,
                FullName = "Сазонов Руслан Германович",
                Login = "participant10@example.org",
                Password = "Test10Pass",
                RoleId = 3
            });

            return data;
        }
    }
}
