using APreutesei_Tudor_Marcel_Lab2.Models;

namespace APreutesei_Tudor_Marcel_Lab2.ViewModels
{
    public class CategoryIndexData
    {
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<BookCategory> BookCategories { get; set; }
    }
}
