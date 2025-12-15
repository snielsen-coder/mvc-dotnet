using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace budgetAnalyst.Models
{
    public class BudgetAnalystDbContext: DbContext
    {
        public DbSet<Expense> Expenses {get; set;}

        public DbSet<Deposit> Deposits {get; set;}

        // type ctor to get the default template for a constructor
        public BudgetAnalystDbContext(DbContextOptions<BudgetAnalystDbContext> options)
        : base (options)
        {
            
        }
    }
}