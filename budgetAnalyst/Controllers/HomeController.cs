using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using budgetAnalyst.Models;
using Microsoft.VisualBasic;

namespace budgetAnalyst.Controllers;

public class HomeController : Controller
{
    // setup logging
    private readonly ILogger<HomeController> _logger;

    // SN - set up dependency injection for mySql tables (both expenses and deposits)
    private readonly BudgetAnalystDbContext _context;

    // SN - Add the contructor with the mysql dependency - logger and context get injected into the HomeController object when the app starts
    public HomeController(ILogger<HomeController> logger, BudgetAnalystDbContext context)
    {
        _logger = logger;
        _context = context;

    }

    /// <summary>
    /// Index - landing page for the application
    /// </summary>
    /// <returns>the Index.cshtml view with populated values </returns>
    public IActionResult Index()
    {
        var allExpenses = _context.Expenses.ToList();
        var totalExpenses = allExpenses.Sum(x => x.Value);

        var allDeposits = _context.Deposits.ToList();
        var totalDeposits = allDeposits.Sum(x => x.Value);

        ViewBag.Balance = (totalDeposits - totalExpenses);        
        return View();
    }

    /// <summary>
    /// Expenses - summary page for the expenses
    /// </summary>
    /// <returns>the Expenses.cshtml view with populated values </returns>
    public IActionResult Expenses()
    {
        var allExpenses = _context.Expenses.ToList();

        var totalExpenses = allExpenses.Sum(x => x.Value);
        ViewBag.Expenses = totalExpenses;

        return View(allExpenses);
    }

    /// <summary>
    /// CreateEditExpense - form page to create or edit expenses
    /// </summary>
    /// <returns>the CreateEditExpense.cshtml view with populated values </returns>
    public IActionResult CreateEditExpense(int? id)
    {
        if (id != null)
        {
            // editing record by id
            var expenseInDb = _context.Expenses.SingleOrDefault(expense => expense.Id == id);
            // retirn view with the edited expense - still need to check ofr create or edit in CreateEditExpenseForm() below
            return View(expenseInDb);
        }
        return View();
    }

    /// <summary>
    /// DeleteExpense - remove the record for the passed in id from the mysql Expenses table
    /// </summary>
    /// <returns>return focus back to the Expenses.cshtml view  </returns>
    public IActionResult DeleteExpense(int id)
    {  
        // get the Expense object record matching the id  
        var expenseInDb = _context.Expenses.SingleOrDefault(expense => expense.Id == id);
        if (expenseInDb != null)
        {
            _context.Expenses.Remove(expenseInDb);
            _context.SaveChanges();
        }
        return RedirectToAction("Expenses");
    }

    /// <summary>
    /// CreateEditExpenseForm - create or update the record for the passed in id in the mysql Expenses table
    /// </summary>
    /// <returns>return focus back to the Expenses.cshtml view  </returns>
    public IActionResult CreateEditExpenseForm(Expense model)
    {
        if(model.Id == 0)
        {
            // creating a new expense - the entity framework will autmatically create an incrementing id value
            _context.Expenses.Add(model);
        } else
        {
           // editing an existing expense
            _context.Expenses.Update(model);            
        }

        _context.SaveChanges();

        return RedirectToAction("Expenses");
    }

// ------------------------------------------------------------------------

    /// <summary>
    /// Deposits - summary page for the expenses
    /// </summary>
    /// <returns>the Deposits.cshtml view with populated values </returns>
    public IActionResult Deposits()
    {
        var allDeposits = _context.Deposits.ToList();

        var totalDeposits = allDeposits.Sum(x => x.Value);
        ViewBag.Deposits = totalDeposits;

        return View(allDeposits);
    }

    /// <summary>
    /// CreateEditDeposit - form page to create or edit deposits
    /// </summary>
    /// <returns>the CreateEditDeposit.cshtml view with populated values </returns>    
    public IActionResult CreateEditDeposit(int? id)
    {
        if (id != null)
        {
            // editing record by id
            var depositInDb = _context.Deposits.SingleOrDefault(deposit => deposit.Id == id);
            // retirn view with the edited deposit - still need to check ofr create or edit in CreateEditDepositForm() below
            return View(depositInDb);
        }
        return View();
    }

    /// <summary>
    /// DeleteDeposit - remove the record for the passed in id from the mysql Deposits table
    /// </summary>
    /// <returns>return focus back to the Deposits.cshtml view  </returns>
    public IActionResult DeleteDeposit(int id)
    {  
        // get the Deposit object record matching the id  
        var depositInDb = _context.Deposits.SingleOrDefault(deposit => deposit.Id == id);
        if (depositInDb != null)
        {
            _context.Deposits.Remove(depositInDb);
            _context.SaveChanges();
        }
        return RedirectToAction("Deposits");
    }

    /// <summary>
    /// CreateEditDepositForm - create or update the record for the passed in id in the mysql Deposits table
    /// </summary>
    /// <returns>return focus back to the Deposits.cshtml view  </returns>
    public IActionResult CreateEditDepositForm(Deposit model)
    {
        if(model.Id == 0)
        {
            // creating a new deposit - the entity framework will autmatically create an incrementing id value
            _context.Deposits.Add(model);
        } else
        {
           // editing an existing deposit
            _context.Deposits.Update(model);            
        }

        _context.SaveChanges();

        return RedirectToAction("Deposits");
    }

    /// <summary>
    /// Privacy - privacy info
    /// </summary>
    /// <returns>return the Privacy.cshtml view  </returns>    
    public IActionResult Privacy()
    {
        return View();
    }

    /// <summary>
    /// Error - error info
    /// </summary>
    /// <returns>return the Error.cshtml view  </returns>    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
