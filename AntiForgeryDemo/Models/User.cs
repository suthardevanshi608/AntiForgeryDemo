using System.ComponentModel.DataAnnotations;

namespace AntiForgeryDemo.Models
{
    public class User
    {
        public  int Id { get; set; }
        [Required]
        public string Name  { get; set; }
    }
}
