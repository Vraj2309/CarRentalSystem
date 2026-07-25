using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace CarRental.Models.DTOs.WishList
{
    public class CreateWishlistDto
    {
        [Required]
        public int CarId { get; set; }
    }
}
