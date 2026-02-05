using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using emps.Models;

namespace emps.Controllers
{
    public class GradeMastersController : Controller
    {
        private readonly EmpsContext _context;

        public GradeMastersController(EmpsContext context)
        {
            _context = context;
        }

        // GET: GradeMasters
        public async Task<IActionResult> Index()
        {
            return View(await _context.GradeMasters.ToListAsync());
        }

        // GET: GradeMasters/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gradeMaster = await _context.GradeMasters
                .FirstOrDefaultAsync(m => m.GradeCode == id);
            if (gradeMaster == null)
            {
                return NotFound();
            }

            return View(gradeMaster);
        }

        // GET: GradeMasters/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: GradeMasters/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("GradeCode,Description,MinSalary,MaxSalary")] GradeMaster gradeMaster)
        {
            if (ModelState.IsValid)
            {
                _context.Add(gradeMaster);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(gradeMaster);
        }

        // GET: GradeMasters/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gradeMaster = await _context.GradeMasters.FindAsync(id);
            if (gradeMaster == null)
            {
                return NotFound();
            }
            return View(gradeMaster);
        }

        // POST: GradeMasters/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("GradeCode,Description,MinSalary,MaxSalary")] GradeMaster gradeMaster)
        {
            if (id != gradeMaster.GradeCode)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(gradeMaster);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GradeMasterExists(gradeMaster.GradeCode))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(gradeMaster);
        }

        // GET: GradeMasters/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gradeMaster = await _context.GradeMasters
                .FirstOrDefaultAsync(m => m.GradeCode == id);
            if (gradeMaster == null)
            {
                return NotFound();
            }

            return View(gradeMaster);
        }

        // POST: GradeMasters/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var gradeMaster = await _context.GradeMasters.FindAsync(id);
            if (gradeMaster != null)
            {
                _context.GradeMasters.Remove(gradeMaster);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GradeMasterExists(string id)
        {
            return _context.GradeMasters.Any(e => e.GradeCode == id);
        }
    }
}
