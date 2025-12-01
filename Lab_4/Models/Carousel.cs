﻿using System.ComponentModel.DataAnnotations.Schema;

namespace Lab_4.Models
{
    [Table("Carousel")]
    public class Carousel
    {
        public int CarouselId { get; set; }
        public string ImageUrl { get; set; } = default!;    
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
        public string? LinkUrl { get; set; }
        public int Order { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; }
    }
}
