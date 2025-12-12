using BankApi.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApi.Test
{
    public static class TestHelper
    {
        public static BankDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<BankDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // cada prueba tiene DB nueva
                .Options;

            return new BankDbContext(options);
        }
    }
}
