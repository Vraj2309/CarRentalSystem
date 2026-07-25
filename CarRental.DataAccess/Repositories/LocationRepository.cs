using CarRental.DataAccess.Data;
using CarRental.Models.Entities;
using CarRental.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore.ChangeTracking.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.DataAccess.Repositories
{
    public class LocationRepository : Repository<Location>,ILocationRepository
    {
        private readonly ApplicationDbContext _db;

        public LocationRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(Location location)
        {
            _db.Locations.Update(location);
        }
    }
}
