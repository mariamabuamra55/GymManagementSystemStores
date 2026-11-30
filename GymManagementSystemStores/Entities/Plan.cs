
using System.ComponentModel.DataAnnotations;

namespace GymManagementSystemStores.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = default!;
        [Required(ErrorMessage = "Description is Required ")]
        [Length(5, 100,ErrorMessage = "Description must be between 5 and 100 ")]
        public string Description { get; set; } = default!;

        [Range(0.1,10000, ErrorMessage = "Price must be between 0.1 and 10000")]
        public decimal Price { get; set; }
        [Range(1 , 356 , ErrorMessage = "DurationDays must be between 1 and 356")]
        public int DurationDays { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Membership> Memberships { get; set; } = new List<Membership>();

    }
}
