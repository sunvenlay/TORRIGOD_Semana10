using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TORRIGOD.Models;

namespace TORRIGOD.Controllers
{
    public class CustomersController : Controller
    {
        private readonly Context _context;

        public CustomersController(Context context)
        {
            _context = context;
        }

        // GET: Customers
        public async Task<IActionResult> Index()
        {
            // Solo mostrar los clientes activos
            var activeCustomers = await _context.Customerss
                .Where(c => c.Active)
                .ToListAsync();
            return View(activeCustomers);
        }

        // GET: Customers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var customers = await _context.Customerss
                .FirstOrDefaultAsync(m => m.CustomersId == id && m.Active);

            if (customers == null)
                return NotFound();

            return View(customers);
        }

        // GET: Customers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Customers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CustomersId,FirstName,LastName,DocumentNumber")] Customers customers)
        {
            if (ModelState.IsValid)
            {
                // Siempre se crea como activo
                customers.Active = true;
                _context.Add(customers);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(customers);
        }

        // GET: Customers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var customers = await _context.Customerss.FindAsync(id);
            if (customers == null || !customers.Active)
                return NotFound();

            return View(customers);
        }

        // POST: Customers/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CustomersId,FirstName,LastName,DocumentNumber")] Customers customers)
        {
            if (id != customers.CustomersId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var existing = await _context.Customerss.FindAsync(id);
                    if (existing == null)
                        return NotFound();

                    existing.FirstName = customers.FirstName;
                    existing.LastName = customers.LastName;
                    existing.DocumentNumber = customers.DocumentNumber;
                    // No tocamos Active
                    _context.Update(existing);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomersExists(customers.CustomersId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(customers);
        }

        // GET: Customers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var customers = await _context.Customerss
                .FirstOrDefaultAsync(m => m.CustomersId == id && m.Active);

            if (customers == null)
                return NotFound();

            return View(customers);
        }

        // POST: Customers/Delete/5 (Soft Delete)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customers = await _context.Customerss.FindAsync(id);
            if (customers != null)
            {
                // Eliminación lógica
                customers.Active = false;
                _context.Update(customers);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool CustomersExists(int id)
        {
            return _context.Customerss.Any(e => e.CustomersId == id);
        }
    }
}
