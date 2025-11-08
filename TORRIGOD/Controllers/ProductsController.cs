using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TORRIGOD.Models;

namespace TORRIGOD.Controllers
{
    public class ProductsController : Controller
    {
        private readonly Context _context;

        public ProductsController(Context context)
        {
            _context = context;
        }

        // GET: Products
        public async Task<IActionResult> Index()
        {
            // Solo mostrar los productos activos
            var activeProducts = await _context.Productss
                .Where(p => p.Active)
                .ToListAsync();

            return View(activeProducts);
        }

        // GET: Products/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var products = await _context.Productss
                .FirstOrDefaultAsync(m => m.ProductsId == id && m.Active);

            if (products == null)
                return NotFound();

            return View(products);
        }

        // GET: Products/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductsId,Name,Price")] Products products)
        {
            if (ModelState.IsValid)
            {
                // Siempre se crea como activo
                products.Active = true;
                _context.Add(products);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(products);
        }

        // GET: Products/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var products = await _context.Productss.FindAsync(id);
            if (products == null || !products.Active)
                return NotFound();

            return View(products);
        }

        // POST: Products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProductsId,Name,Price")] Products products)
        {
            if (id != products.ProductsId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var existing = await _context.Productss.FindAsync(id);
                    if (existing == null)
                        return NotFound();

                    existing.Name = products.Name;
                    existing.Price = products.Price;
                    // No tocamos el campo Active
                    _context.Update(existing);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductsExists(products.ProductsId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(products);
        }

        // GET: Products/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var products = await _context.Productss
                .FirstOrDefaultAsync(m => m.ProductsId == id && m.Active);

            if (products == null)
                return NotFound();

            return View(products);
        }

        // POST: Products/Delete/5 (soft delete)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var products = await _context.Productss.FindAsync(id);
            if (products != null)
            {
                // Eliminación lógica
                products.Active = false;
                _context.Update(products);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ProductsExists(int id)
        {
            return _context.Productss.Any(e => e.ProductsId == id);
        }
    }
}
