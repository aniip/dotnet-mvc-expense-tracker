using Microsoft.AspNetCore.Mvc;
using dotnet_mvc_expense_tracker.Data;
using dotnet_mvc_expense_tracker.Models;
using System.Linq;

namespace dotnet_mvc_expense_tracker.Controllers
{
    public class KategoriController : Controller
    {
        private readonly InMemoryData _data;

        // constructor → ambil data dari InMemoryData
        public KategoriController(InMemoryData data)
        {
            _data = data;
        }

        // 🔹 List Data
        public IActionResult Index()
        {
            return View(_data.Kategoris);
        }

        // 🔹 Tambah Data (GET)
        public IActionResult Create()
        {
            return View();
        }

        // 🔹 Tambah Data (POST)
        [HttpPost]
        public IActionResult Create(Kategori model)
        {
            model.Id = _data.Kategoris.Max(x => x.Id) + 1;
            _data.Kategoris.Add(model);
            return RedirectToAction("Index");
        }

        // 🔹 Edit Data (GET)
        public IActionResult Edit(int id)
        {
            var item = _data.Kategoris.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // 🔹 Edit Data (POST)
        [HttpPost]
        public IActionResult Edit(int id, Kategori model)
        {
            var item = _data.Kategoris.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();

            item.Tipe = model.Tipe;
            item.Nama = model.Nama;
            item.Deskripsi = model.Deskripsi;
            item.Status = model.Status;

            return RedirectToAction("Index");
        }

        // 🔹 Detail Data
        public IActionResult Details(int id)
        {
            var item = _data.Kategoris.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // 🔹 Delete Data (GET)
        public IActionResult Delete(int id)
        {
            var item = _data.Kategoris.FirstOrDefault(x => x.Id == id);
            if (item == null) return NotFound();
            return View(item);
        }

        // 🔹 Delete Data (POST)
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var item = _data.Kategoris.FirstOrDefault(x => x.Id == id);
            if (item != null) _data.Kategoris.Remove(item);
            return RedirectToAction("Index");
        }
    }
}
