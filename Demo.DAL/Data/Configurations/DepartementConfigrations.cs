
using Demo.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.DAL.Data.Configurations
{
    internal class DepartementConfigrations : IEntityTypeConfiguration<Departement>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Departement> builder)
        {
            builder.Property(D=>D.Id).IsRequired().UseIdentityColumn(10,10);
        }
    }
}
