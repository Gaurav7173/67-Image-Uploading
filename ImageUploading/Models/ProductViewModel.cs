using System;
using System.ComponentModel.DataAnnotations;

namespace ImageUploading.Models;

public class ProductViewModel
{
        public long Id { get; set; }
        [Required]
        public string Name { get; set; } = null!;
        [Required]
        public long Price { get; set; }
        [Required]
        public IFormFile Photo { get; set; } = null!;

}
