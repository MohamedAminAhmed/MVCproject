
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
    public class DepartementRepository : GenericRepository<Departement>, IDepartementRepository
    {
       

        public DepartementRepository(AppDbContext dbcontext) : base(dbcontext)
        {
            
        }
        #region  Design  Generic

        //private readonly AppDbContext _dbcontext;

        //public DepartementRepository(AppDbContext dbContext)// ASK cLR TO CREATE OBject from DbContext
        //{
        //    _dbcontext = dbContext;
        //}

        //public int Add(Departement departement)
        //{
        //   _dbcontext.Departements.Add(departement); 
        //    return _dbcontext.SaveChanges();    
        //}

        //public int Delete(Departement departement)
        //{
        //    _dbcontext.Departements.Remove(departement);
        //    return _dbcontext.SaveChanges();    
        //}


        //public Departement GetById(int id)

        //=>    _dbcontext.Find<Departement>(id);
        ////_dbcontext.Departements.Find(id);
        ////    var departement =_dbcontext.Departements.Local.Where(D=>D.Id==id).FirstOrDefault();

        //public IEnumerable<Departement> GetAll()


        // =>   _dbcontext.Departements.AsNoTracking().ToList();

        //public int Update(Departement departement)
        //{
        //    _dbcontext.Departements.Update(departement);
        //    return _dbcontext.SaveChanges();
        //} 
        #endregion



    }
}
