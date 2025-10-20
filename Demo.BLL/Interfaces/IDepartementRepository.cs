using Demo.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.BLL.Interfaces
{
public interface IDepartementRepository :IGenericRepository<Departement>
    {


        #region Design  Generic
        //    IEnumerable<Departement> GetAll();
        //    Departement GetById(int id);
        //    int Add(Departement departement);
        //    int Update(Departement departement);
        //    int Delete(Departement departement); 

        #endregion

    }
}
