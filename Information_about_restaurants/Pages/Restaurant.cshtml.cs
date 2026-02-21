using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Information_about_restaurants.Pages  
{
    public class RestaurantModel : PageModel
    {
        public string RestaurantName { get; set; } = "Ресторан «Птичка»";
        public string CuisineType { get; set; } = "Кухня южных культур";
        public string Address { get; set; } = "Челябинск, улица Труда, 67";
        public string Phone { get; set; } = "+7 (995) 927-67-67";
        public string Email { get; set; } = "ptichka_174@mail.ru";
        public double Rating { get; set; } = 4.8;
        public string OpeningHours { get; set; } = "Ежедневно, круглосуточно";
        public string Description { get; set; } = "Ресторан «Птичка» в самом сердце Челябинска приглашает вас окунуться в атмосферу южных культур. Мы дарим тепло, вкусную еду и отличное настроение каждый день.";

        public List<string> Features { get; set; } = new List<string>
        {
            "VIP комнаты",
            "Караоке",
            "Кухня южных культур",
            "Банкетное обслуживание",
            "Доставка еды",
            "Работаем круглосуточно",
            "Wi-Fi",
            "Парковка"
        };

        public void OnGet()
        {
        }
    }
}