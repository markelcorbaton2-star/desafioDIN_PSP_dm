using APP1_Proyecto_DIN_PSP.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP1_Proyecto_DIN_PSP.Data
{
    public class GenericRepository<T> where T : class
    {
        private readonly EscuelaBasicContext _context;

        public GenericRepository(EscuelaBasicContext context)
        {
            _context = context;
        }
        public ObservableCollection<T> GetAll()
        {
            return new ObservableCollection<T>(_context.Set<T>().ToList());
        }
        public void Add(T entity)
        {
            _context.Set<T>().Add(entity);
            _context.SaveChanges();
        }
        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
            _context.SaveChanges();
        }
        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
            _context.SaveChanges();
        }
    }
}