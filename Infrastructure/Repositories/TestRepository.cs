using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;


namespace Infrastructure.Repositories
{
    public class TestRepository : GenericRepository<Test> , ITestRepository
    {
        public TestRepository(AppDbContext context) : base(context)
        {
        }
    }
}
