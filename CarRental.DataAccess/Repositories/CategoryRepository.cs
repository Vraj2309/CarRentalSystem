    using CarRental.DataAccess.Data;
    using CarRental.DataAccess.Interfaces;
    using CarRental.Models.Entities;
    using System;
    using System.Collections.Generic;
    using System.Text;
    namespace CarRental.DataAccess.Repositories
    {
    public class CategoryRepository : Repository<Category>, ICategoryRepository
    {
        private readonly ApplicationDbContext _db;

        public CategoryRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;
        }

        public void Update(Category category)
        {
            _db.Categories.Update(category);
        }
    }
}
