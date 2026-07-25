using System;
using System.Collections.Generic;
using System.Text;
using CarRental.Models.Entities;

namespace CarRental.DataAccess.Interfaces
{
    public interface ILocationRepository : IRepository<Location>
    {
        void Update(Location location);
    }
}
