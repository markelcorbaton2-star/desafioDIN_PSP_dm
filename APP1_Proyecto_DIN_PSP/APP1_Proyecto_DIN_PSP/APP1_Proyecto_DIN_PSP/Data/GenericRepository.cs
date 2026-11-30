using APP1_Proyecto_DIN_PSP.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace APP1_Proyecto_DIN_PSP.Data
{
    public class GenericRepository<T> where T : class
    {
        private readonly EscuelaBasicContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(EscuelaBasicContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public ObservableCollection<T> GetAll()
        {
            return new ObservableCollection<T>(_dbSet.AsNoTracking().ToList());
        }

        public T? GetById(int id)
        {
            return _dbSet.Find(id);
        }

        public void Add(T entity)
        {
            _dbSet.Add(entity);
            _context.SaveChanges();
        }

        public void Update(T entity)
        {
            var keyName = _context.Model.FindEntityType(typeof(T))?
                .FindPrimaryKey()?.Properties.FirstOrDefault()?.Name;

            if (keyName != null)
            {
                var keyValue = typeof(T).GetProperty(keyName)?.GetValue(entity);
                if (keyValue != null)
                {
                    var tracked = _context.ChangeTracker.Entries<T>()
                        .FirstOrDefault(e => keyValue.Equals(typeof(T).GetProperty(keyName)?.GetValue(e.Entity)));

                    if (tracked != null)
                    {
                        tracked.State = EntityState.Detached;
                    }
                }
            }

            _dbSet.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void Delete(T entity)
        {
            var tracked = _context.ChangeTracker.Entries<T>()
                .FirstOrDefault(e => e.Entity == entity);

            if (tracked == null)
            {
                _dbSet.Attach(entity);
            }

            _dbSet.Remove(entity);
            _context.SaveChanges();
        }
    }
}