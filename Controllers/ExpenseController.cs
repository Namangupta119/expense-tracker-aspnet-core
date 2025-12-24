using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using ExpenseTracker.Models;
using ExpenseTracker.Services;
using ExpenseTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ExpenseTracker.Controllers
{
    [Authorize]
    public class ExpenseController : Controller
    {
        private readonly IExpenseService _service;

        private static Cell Cell(string text) => new Cell()
        {
            DataType = CellValues.String,
            CellValue = new CellValue(text)
        };

        public ExpenseController(IExpenseService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(string? category, DateTime? fromDate, DateTime? toDate)
        {

            int userId = GetUserId();

            var expenses = await _service.FilterAsync(userId, category, fromDate, toDate);
            var total = await _service.GetTotalAsync(userId, category, fromDate, toDate);

            var model = new ExpenseFilterViewModel
            {
                Category = category,
                FromDate = fromDate,
                ToDate = toDate,
                Expenses = expenses,
                TotalAmount = total
            };

            return View(model);
        }

        public async Task<IActionResult> Create()
        {
            var model = new ExpenseFormViewModel
            {
                Categories = await _service.GetCategoriesAsync()
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ExpenseFormViewModel model)
        {
            // 🔍 DEBUG — yahin sab clear ho jayega
            //Console.WriteLine("Expense.Category = [" + model.Expense.Category + "]");
            //Console.WriteLine("NewCategory = [" + model.NewCategory + "]");

            if (!string.IsNullOrWhiteSpace(model.NewCategory))
            {
                model.Expense.Category = model.NewCategory;
                ModelState.Remove("Expense.Category");
            }

            if(model.Expense.Date == default)
            {
                model.Expense.Date = DateTime.Today;
            }

            model.Expense.UserId = GetUserId();

            if (string.IsNullOrWhiteSpace(model.Expense.Category))
            {
                ModelState.AddModelError("Expense.Category", "Please select or enter a category.");
            }

            if (!ModelState.IsValid)
            {
                model.Categories = await _service.GetCategoriesAsync();
                return View(model);
            }


            await _service.AddAsync(model.Expense);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var expense = await _service.GetIdByAsync(id);
            if (expense == null || expense.UserId != GetUserId())
                return Forbid();

            var model = new ExpenseFormViewModel
            {
                Expense = expense,
                Categories = await _service.GetCategoriesAsync()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(ExpenseFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = await _service.GetCategoriesAsync();
                return View(model);
            }

            var dbExpense = await _service.GetIdByAsync(model.Expense.Id);

            if (dbExpense == null || dbExpense.UserId != GetUserId())
                return Forbid();

            dbExpense.Title = model.Expense.Title;
            dbExpense.Amount = model.Expense.Amount;
            dbExpense.Date = model.Expense.Date;
            dbExpense.Category = model.Expense.Category;

            await _service.UpdateAsync(dbExpense);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Dashboard()
        {
            var data = await _service.GetMonthlySummaryAsync();
            return View(data);
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        [HttpGet]
        public async Task<IActionResult> Export(string? category, DateTime? fromDate, DateTime? toDate)
        {
            int userId = GetUserId();

            var expenses = await _service.FilterAsync(userId, category, fromDate, toDate);

            var csv = new StringBuilder();
            csv.AppendLine("Date,Title,Category,Amount");

            foreach(var e in expenses)
            {
                var date = e.Date == default ? DateTime.Today.ToString("yyyy-MM-dd") : e.Date.ToString("yyyy-MM-dd");

                csv.AppendLine($"{e.Date:yyyy-MM-dd},{e.Title},{e.Category},{e.Amount}");
            }

            var bytes = Encoding.UTF8.GetBytes(csv.ToString());
            return File(bytes, "text/csv", "expense.csv");
        }

        public async Task<IActionResult> CategoryChart()
        {
            int userId = GetUserId();
            var data = await _service.GetCategorySummaryAsync(userId);
            return View(data);
        }

        public async Task<IActionResult> ExportExcel(string? category, DateTime? fromDate, DateTime? toDate)
        {
            int userId = GetUserId();

            var expenses = await _service.FilterAsync(userId, category, fromDate, toDate);

            using var stream = new MemoryStream();

            using (var document = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook))
            {
                var workbookPart = document.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();

                var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                var sheetData = new SheetData();
                worksheetPart.Worksheet = new Worksheet(sheetData);

                var sheets = document.WorkbookPart!.Workbook.AppendChild(new Sheets());
                sheets.Append(new Sheet
                {
                    Id = document.WorkbookPart.GetIdOfPart(worksheetPart),
                    SheetId = 1,
                    Name = "Expenses"
                });

                //Header row
                sheetData.Append(new Row(new[]
                {
                    Cell("Date"),
                    Cell("Title"),
                    Cell("Category"),
                    Cell("Amount")
                }));

                //Data row
                foreach(var e in expenses)
                {
                    sheetData.Append(new Row(new[]
                    {
                        Cell(e.Date.ToString("yyyy-MM-dd")),
                        Cell(e.Title),
                        Cell(e.Category),
                        Cell(e.Amount.ToString())
                    }));
                }
                workbookPart.Workbook.Save();
            }
            return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        "expenses.xlsx");
        }
    }
}
