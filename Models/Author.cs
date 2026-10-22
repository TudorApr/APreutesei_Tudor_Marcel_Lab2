using System.ComponentModel.DataAnnotations;

namespace APreutesei_Tudor_Marcel_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }

        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        public ICollection<Book>? Books { get; set; }

        public string FullName => LastName + " " + FirstName;
    }
}