using Demo.BLL.Interfaces;
using Demo.DAL.Data.Configurations;
using Demo.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Repositories
{
   public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
    {
        private readonly AppDbContext _dbontext;
        public EmployeeRepository(AppDbContext dbcontext) : base(dbcontext)
        {
            _dbontext = dbcontext;
        }

        public IQueryable<Employee> GetEmployeesByAddress(string address)

        {
            return _dbontext.Employees.Where(E => E.Address == address);
        }

        public IQueryable<Employee> GetEmployeesByName(string SearchValue)
        {
            return _dbontext.Employees.Where((m => m.Name.ToLower().Contains(SearchValue.ToLower())));
        }





        #region  Design Generic

        //private readonly AppDbContext _dbContext;
        //public EmployeeRepository(AppDbContext dbContext)
        //{
        //    _dbContext=dbContext;
        //}

        //public int Add(Employee employee)
        //{
        //    _dbContext.Employees.Add(employee); 
        //  return _dbContext.SaveChanges();
        //}

        //public int Delete(Employee employee)
        //{
        //    _dbContext.Remove(employee);
        //    return _dbContext.SaveChanges();    
        //}

        //public IEnumerable<Employee> GetAll()

        //{
        //    return _dbContext.Employees.AsNoTracking().ToList();
        //}

        //public Employee GetById(int id)

        //    =>  _dbContext.Find<Employee>(id);


        //public int Update(Employee employee)
        //{
        //    _dbContext.Employees.Update(employee);
        //    return _dbContext.SaveChanges();    
        //} 
        #endregion

    }
}
