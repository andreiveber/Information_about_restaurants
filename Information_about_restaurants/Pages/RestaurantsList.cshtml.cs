using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Information_about_restaurants.Pages
{
    public class RestaurantsListModel : PageModel
    {
        public List<Restaurant> Restaurants { get; set; } = new List<Restaurant>();

        public void OnGet()
        {
            Restaurants = GetRestaurants();
        }

        private List<Restaurant> GetRestaurants()
        {
            return new List<Restaurant>
            {
                new Restaurant
                {
                    Id = 1,
                    Name = "Основной зал «Птичка»",
                    Cuisine = "Южная, европейская",
                    Address = "Челябинск, ул. Труда, 67",
                    Phone = "+7 (995) 927-67-67",
                    Rating = 4.8,
                    Hours = "Круглосуточно",
                    PriceRange = "₽₽₽",
                    IsOpenNow = true,
                    Features = new List<string> { "Живая музыка", "Кухня южных культур", "Банкеты", "Доставка", "Wi-Fi" }
                },
                new Restaurant
                {
                    Id = 2,
                    Name = "VIP-зал с караоке",
                    Cuisine = "Южная, европейская, авторская",
                    Address = "Челябинск, ул. Труда, 67 (отдельный вход)",
                    Phone = "+7 (995) 927-67-67",
                    Rating = 4.9,
                    Hours = "Круглосуточно, по бронированию",
                    PriceRange = "₽₽₽₽",
                    IsOpenNow = true,
                    Features = new List<string> { "Караоке", "Звукоизоляция", "Отдельный вход", "Персональный официант", "Кальян" }
                },
                new Restaurant
                {
                    Id = 3,
                    Name = "Летняя веранда",
                    Cuisine = "Южная, гриль",
                    Address = "Челябинск, ул. Труда, 67 (летняя территория)",
                    Phone = "+7 (995) 927-67-67",
                    Rating = 4.7,
                    Hours = "Май-сентябрь, 12:00 - 23:00",
                    PriceRange = "₽₽",
                    IsOpenNow = false,
                    Features = new List<string> { "Открытый воздух", "Мангал", "Кальян", "Живая музыка по выходным" }
                },
                new Restaurant
                {
                    Id = 4,
                    Name = "Банкетный зал",
                    Cuisine = "Южная, европейская, русская",
                    Address = "Челябинск, ул. Труда, 67 (2 этаж)",
                    Phone = "+7 (995) 927-67-67",
                    Rating = 4.9,
                    Hours = "По предварительному бронированию",
                    PriceRange = "₽₽₽₽",
                    IsOpenNow = false,
                    Features = new List<string> { "До 50 гостей", "Танцпол", "Сцена", "Банкетное меню", "Караоке" }
                }
            };
        }
    }

    public class Restaurant
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Cuisine { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public double Rating { get; set; }
        public string Hours { get; set; } = string.Empty;
        public string PriceRange { get; set; } = string.Empty;
        public bool IsOpenNow { get; set; }
        public List<string> Features { get; set; } = new List<string>();
    }
}