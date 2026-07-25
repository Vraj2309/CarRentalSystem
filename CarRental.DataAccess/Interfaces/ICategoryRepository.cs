using CarRental.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental.DataAccess.Interfaces
{
    public interface ICategoryRepository : IRepository<Category>
    {
        void Update(Category category);
    }
}
