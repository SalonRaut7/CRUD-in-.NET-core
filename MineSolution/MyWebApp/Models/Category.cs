using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace MyWebApp.Models
{
    public class Category
    {
        //data annotations: to ensure valid data, define primary key, set required fields, and limit string lengths and more
        [Key] //explicitly defining primary key
        public int Id { get; set; } //this is the primary key, if name is Id or <ClassName>Id(CategoryId in this case), EF Core automatically treats it as primary key
        [Required] //ensures this field must have a value
        [MaxLength(30)] //limits the maximum length of the string to 30 characters
        [DisplayName("Category Name")] //sets a user-friendly display name for the field
        public string Name { get; set; }
        [DisplayName("Display Order")] //sets a user-friendly display name for the field
        [Range(1,100)] //ensures the value is between 1 and 100
        public int DisplayOrder { get; set; }
    }
}