using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ImageUploading.Models
{
    public partial class Product
    {
        public long Id { get; set; }
        [Required]
        public string Name { get; set; } = null!;
        [Required]
        public long Price { get; set; }
        [Required]
        public string ImaagePath { get; set; } = null!;
    }
}
