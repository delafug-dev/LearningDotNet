﻿using System;
using System.ComponentModel.DataAnnotations;

namespace LearningDotNet.Models
{
    public class Product
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage =  "Product name is required")]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; }
        
        [StringLength(500)]
        public string Description { get; set; }
        
        [Range(0.01, 999999.99)]
        public decimal Price { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        public bool IsAvailable { get; set; }
        
        public DateTime? UpdatedAt { get; set; }
    }
}