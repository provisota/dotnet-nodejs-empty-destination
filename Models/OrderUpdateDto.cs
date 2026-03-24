using System;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Models
{
    public class OrderUpdateDto
    {
        [Required]
        [StringLength(255, ErrorMessage = "Item name must be between 1 and 255 characters.")]
        public string Item { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be a positive integer.")]
        public int Quantity { get; set; }

        public OrderUpdateDto(string item, int quantity)
        {
            if (string.IsNullOrWhiteSpace(item))
            {
                throw new ArgumentException("Item cannot be null or whitespace.", nameof(item));
            }

            // Input sanitization: remove potentially harmful characters
            string sanitizedItem = Regex.Replace(item, @"[^a-zA-Z0-9 ]", "", RegexOptions.Compiled);

            if (sanitizedItem.Length == 0)
            {
                throw new ArgumentException("Item cannot be empty after sanitization.", nameof(item));
            }

            Item = sanitizedItem;
            Quantity = quantity;
        }
    }
}
