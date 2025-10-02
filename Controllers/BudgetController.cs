using Microsoft.AspNetCore.Mvc;
using dotnet_mvc_expense_tracker.Data;
using dotnet_mvc_expense_tracker.Models;
using System.Linq;

namespace dotnet_mvc_expense_tracker.Controllers
{
    public class BudgetController : Controller
    {
        private readonly InMemoryData _data;

        public BudgetController(InMemoryData data)
        {
            _data = data;
        }

        // 🔹 List Data
        public IActionResult Index()
        {
            return View(_data.Budgets);
        }

        // 🔹 Tambah Data (GET)
        public IActionResult Create()
        {
            ViewBag.Kategoris = _data.Kategoris; // buat dropdown kategori
            return View();
        }

        // 🔹 Tambah Data (POST)
        [HttpPost]
        public IActionResult Create(Budget model)
        {
            model.Id = _data.Budgets.Any() ? _data.Budgets.Max(x => x.Id) + 1 : 1;
            _data.Budgets.Add(model);
            return RedirectToAction("Index");
        }

        // 🔹 Edit Data (GET)
        public IActionResult Edit(int id)
        {
            var item = _data.Budgets.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            ViewBag.Kategoris = _data.Kategoris;
            return View(item);
        }

        // 🔹 Edit Data (POST)
        [HttpPost]
        public IActionResult Edit(int id, Budget model)
        {
            var item = _data.Budgets.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();

            item.Kategori = model.Kategori;
            item.Nama = model.Nama;
            item.Deskripsi = model.Deskripsi;
            item.TotalBudget = model.TotalBudget;
            item.StartDate = model.StartDate;
            item.EndDate = model.EndDate;
            item.IsRepeat = model.IsRepeat;
            item.Status = model.Status;

            return RedirectToAction("Index");
        }

        // 🔹 Detail Data
        public IActionResult Details(int id)
        {
            var item = _data.Budgets.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // 🔹 Delete Data (GET)
        public IActionResult Delete(int id)
        {
            var item = _data.Budgets.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // 🔹 Delete Data (POST)
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = _data.Budgets.FirstOrDefault(x => x.Id == id);
            if (item != null) _data.Budgets.Remove(item);
            return RedirectToAction("Index");
        }
    }
}
