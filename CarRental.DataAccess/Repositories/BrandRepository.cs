using CarRental.DataAccess.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using CarRental.DataAccess.Data;
using CarRental.Models.Entities;

namespace CarRental.DataAccess.Repositories
{
    public class BrandRepository : Repository<Brand>,IBrandRepository   
    {
        private readonly ApplicationDbContext _db;

        public BrandRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(Brand brand)
        {
            _db.Brands.Update(brand);
        }

    }
}
