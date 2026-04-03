using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerAPI.Models
{
    public class Expense
    {
        public int Id { get; set; }

        [Required]
        public string? Title { get; set; }

        [Range(1, 100000)]
        public decimal Amount { get; set; }

        public string? Category { get; set; }

        public DateTime Date { get; set; }
    }
}