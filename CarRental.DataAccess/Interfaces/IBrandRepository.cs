using System;
using System.Collections.Generic;
using System.Text;
using CarRental.Models.Entities;

namespace CarRental.DataAccess.Interfaces
{
    public interface IBrandRepository : IRepository<Brand> 
    {
        void Update(Brand brand);

    }
}
