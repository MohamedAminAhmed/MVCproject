using Demo.BLL.Interfaces;
using Demo.DAL.Data.Configurations;
using Demo.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Repositories
{
        public  class GenericRepository<T> :IGenericRepository<T> where T : class
    {
        private readonly AppDbContext _dbcontext;
    

        public GenericRepository(AppDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public int Add(T item)
        {
           _dbcontext.Add(item);
            return _dbcontext.SaveChanges();    
        }

        public int Delete(T item)
        {
            _dbcontext.Remove(item);
            return _dbcontext.SaveChanges();    
        }

        public IEnumerable<T> GetAll()
        {
            if (typeof(T) == typeof(Employee))
                return (IEnumerable<T>) _dbcontext.Employees.Include(E => E.Department).ToList();
            else

                return _dbcontext.Set<T>().ToList();

            
        }
    public T GetbyId(int id)
        
         =>   _dbcontext.Set<T>().Find(id);

       

        public int Update(T item)
        {
           _dbcontext.Update(item);
           return _dbcontext.SaveChanges(); 
        }
    }
}
