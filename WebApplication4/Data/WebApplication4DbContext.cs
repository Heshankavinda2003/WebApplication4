using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Models;

namespace WebApplication4.Data
{
    public class WebApplication4DbContext : DbContext
    {
        public WebApplication4DbContext (DbContextOptions<WebApplication4DbContext> options)
            : base(options)
        {
        }

        public DbSet<WebApplication4.Models.joke> joke { get; set; } = default!;
    }
}
