using System.ComponentModel.DataAnnotations;

namespace TreasuryApp.Core.DTOs
{
    public class CreateSafeDto
    {
        [Required]
        public string Name { get; set; }
        public string Location { get; set; }
    }
}