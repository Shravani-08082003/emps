using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using emps.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace emps.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly EmpsContext _context;

        public EmployeesController(EmpsContext context)
        {
            _context = context;
        }

        // GET: Employees
        public async Task<IActionResult> Index(string searchString, string deptFilter, string gradeFilter, string maritalFilter, int pageNumber = 1)
        {
            int pageSize = 10;
            var employees = _context.Employees
                .Include(e => e.EmpDept)
                .Include(e => e.EmpGradeNavigation)
                .AsQueryable();

            // --- Searching ---
            if (!string.IsNullOrEmpty(searchString))
            {
                employees = employees.Where(s => s.EmpId.Contains(searchString)
                                           || s.EmpFirstName.Contains(searchString)
                                           || s.EmpLastName.Contains(searchString));
            }

            // --- Filtering ---
            if (!string.IsNullOrEmpty(deptFilter))
                employees = employees.Where(x => x.EmpDept.DeptName == deptFilter);

            if (!string.IsNullOrEmpty(gradeFilter))
                employees = employees.Where(x => x.EmpGrade == gradeFilter);

            if (!string.IsNullOrEmpty(maritalFilter))
                employees = employees.Where(x => x.EmpMaritalStatus == maritalFilter);

            // --- Pagination Logic ---
            var count = await employees.CountAsync();
            var items = await employees.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            // Prepare View Metadata
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = (int)Math.Ceiling(count / (double)pageSize);
            ViewBag.CurrentSearch = searchString;

            // Dropdowns for filters
            ViewBag.Depts = new SelectList(await _context.Departments.Select(d => d.DeptName).Distinct().ToListAsync());
            ViewBag.Grades = new SelectList(await _context.GradeMasters.Select(g => g.GradeCode).Distinct().ToListAsync());

            return View(items);
        }

        // GET: Employees/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .Include(e => e.EmpDept)
                .Include(e => e.EmpGradeNavigation)
                .FirstOrDefaultAsync(m => m.EmpId == id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // GET: Employees/Create
        public IActionResult Create()
        {
            ViewData["EmpDeptId"] = new SelectList(_context.Departments, "DeptId", "DeptId");
            ViewData["EmpGrade"] = new SelectList(_context.GradeMasters, "GradeCode", "GradeCode");
            return View();
        }

        // POST: Employees/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EmpFirstName,EmpLastName,EmpDateOfBirth,EmpDateOfJoining,EmpDeptId,EmpGrade,EmpDesignation,EmpBasic,EmpGender,EmpMaritalStatus,EmpHomeAddress,EmpContactNum")] Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Add(employee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EmpDeptId"] = new SelectList(_context.Departments, "DeptId", "DeptId", employee.EmpDeptId);
            ViewData["EmpGrade"] = new SelectList(_context.GradeMasters, "GradeCode", "GradeCode", employee.EmpGrade);
            return View(employee);
        }

        // GET: Employees/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            ViewData["EmpDeptId"] = new SelectList(_context.Departments, "DeptId", "DeptId", employee.EmpDeptId);
            ViewData["EmpGrade"] = new SelectList(_context.GradeMasters, "GradeCode", "GradeCode", employee.EmpGrade);
            return View(employee);
        }

        // POST: Employees/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("EmpFirstName,EmpLastName,EmpDateOfBirth,EmpDateOfJoining,EmpDeptId,EmpGrade,EmpDesignation,EmpBasic,EmpGender,EmpMaritalStatus,EmpHomeAddress,EmpContactNum")] Employee employee)
        {
            if (id != employee.EmpId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(employee);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmployeeExists(employee.EmpId))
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
            ViewData["EmpDeptId"] = new SelectList(_context.Departments, "DeptId", "DeptId", employee.EmpDeptId);
            ViewData["EmpGrade"] = new SelectList(_context.GradeMasters, "GradeCode", "GradeCode", employee.EmpGrade);
            return View(employee);
        }

        // GET: Employees/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .Include(e => e.EmpDept)
                .Include(e => e.EmpGradeNavigation)
                .FirstOrDefaultAsync(m => m.EmpId == id);
            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }

        // POST: Employees/Upload
        // Helper class for the Upload Result View

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            var results = new UploadResultViewModel();
            if (file == null || file.Length == 0) return RedirectToAction(nameof(Index));

            var validGrades = await _context.GradeMasters.Select(g => g.GradeCode).ToListAsync();
            var validDeptIds = await _context.Departments.Select(d => d.DeptId).ToListAsync();
            string[] formats = { "yyyy-MM-dd", "dd-MM-yyyy", "MM-dd-yyyy" };

            using (var reader = new StreamReader(file.OpenReadStream()))
            {
                await reader.ReadLineAsync(); // Skip Header
                while (!reader.EndOfStream)
                {
                    var line = await reader.ReadLineAsync();
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var values = line.Split(',');

                    try
                    {
                        // 1. Extract and Parse all fields
                        var empId = values[0].Trim();
                        var firstName = values[1].Trim();
                        var lastName = values[2].Trim();
                        var dob = DateOnly.ParseExact(values[3].Trim(), formats, null);
                        var doj = DateOnly.ParseExact(values[4].Trim(), formats, null);
                        // values[5] is Personal Number (Skipped if not in model)
                        var maritalStatus = values[6].Trim();
                        var address = values[7].Trim();
                        var contact = values[8].Trim();
                        int? deptId = int.TryParse(values[9], out int d) ? d : null;
                        var grade = values[10].Trim();
                        var designation = values[11].Trim();
                        int basic = int.TryParse(values[12], out int b) ? b : 0;
                        var gender = values[13].Trim();

                        // 2. Validate Foreign Keys and Age
                        if (!validGrades.Contains(grade)) throw new Exception($"Grade '{grade}' is invalid.");
                        if (deptId.HasValue && !validDeptIds.Contains(deptId.Value)) throw new Exception($"Dept ID '{deptId}' not found.");

                        var today = DateOnly.FromDateTime(DateTime.Now);
                        int age = today.Year - dob.Year;
                        if (dob > today.AddYears(-age)) age--;
                        if (age < 18) throw new Exception($"Employee age ({age}) is below 18.");

                        var existing = await _context.Employees.FindAsync(empId);

                        if (existing != null)
                        {
                            // 3. COMPLETE CHANGE DETECTION
                            bool isChanged =
                                existing.EmpFirstName != firstName ||
                                existing.EmpLastName != lastName ||
                                existing.EmpDateOfBirth != dob ||
                                existing.EmpDateOfJoining != doj ||
                                existing.EmpMaritalStatus != maritalStatus ||
                                existing.EmpHomeAddress != address ||
                                existing.EmpContactNum != contact ||
                                existing.EmpDeptId != deptId ||
                                existing.EmpGrade != grade ||
                                existing.EmpDesignation != designation ||
                                existing.EmpBasic != basic ||
                                existing.EmpGender != gender;

                            if (isChanged)
                            {
                                // Update existing values
                                existing.EmpFirstName = firstName;
                                existing.EmpLastName = lastName;
                                existing.EmpDateOfBirth = dob;
                                existing.EmpDateOfJoining = doj;
                                existing.EmpMaritalStatus = maritalStatus;
                                existing.EmpHomeAddress = address;
                                existing.EmpContactNum = contact;
                                existing.EmpDeptId = deptId;
                                existing.EmpGrade = grade;
                                existing.EmpDesignation = designation;
                                existing.EmpBasic = basic;
                                existing.EmpGender = gender;

                                _context.Update(existing);
                                await _context.SaveChangesAsync();
                                results.Updated.Add((existing, line));
                            }
                        }
                        else
                        {
                            // 4. NEW RECORD LOGIC
                            var newEmp = new Employee
                            {
                                EmpId = empId,
                                EmpFirstName = firstName,
                                EmpLastName = lastName,
                                EmpDateOfBirth = dob,
                                EmpDateOfJoining = doj,
                                EmpMaritalStatus = maritalStatus,
                                EmpHomeAddress = address,
                                EmpContactNum = contact,
                                EmpDeptId = deptId,
                                EmpGrade = grade,
                                EmpDesignation = designation,
                                EmpBasic = basic,
                                EmpGender = gender
                            };

                            _context.Add(newEmp);
                            await _context.SaveChangesAsync();
                            results.Added.Add((newEmp, line));
                        }
                    }
                    catch (Exception ex)
                    {
                        results.Invalid.Add($"{line} | Error: {ex.Message}");
                        _context.ChangeTracker.Clear();
                    }
                }
            }
            return View("UploadResult", results);
        }

        // Global Export Action
        // Global Database Export
        public async Task<IActionResult> ExportData(string type)
        {
            var employees = type switch
            {
                "all" => await _context.Employees.ToListAsync(),
                _ => new List<Employee>()
            };

            var csv = new StringBuilder();
            // Comprehensive Header
            csv.AppendLine("EmpId,FirstName,LastName,DOB,DOJ,Dept,Grade,Designation,Basic,Gender");

            foreach (var e in employees)
            {
                csv.AppendLine($"{e.EmpId},{e.EmpFirstName},{e.EmpLastName},{e.EmpDateOfBirth:yyyy-MM-dd},{e.EmpDateOfJoining:yyyy-MM-dd},{e.EmpDeptId},{e.EmpGrade},{e.EmpDesignation},{e.EmpBasic},{e.EmpGender}");
            }

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", $"Full_Database_Export_{DateTime.Now:yyyyMMdd}.csv");
        }

        // Session Results Export (For New, Updated, and Rejected)
        [HttpPost]
        public IActionResult ExportResultList(List<string> csvLines, string category)
        {
            if (csvLines == null || !csvLines.Any()) return RedirectToAction(nameof(Index));

            var csv = new StringBuilder();
            // If it's the rejected list, it might already contain error messages
            foreach (var line in csvLines)
            {
                csv.AppendLine(line);
            }

            string fileName = $"{category}_Records_{DateTime.Now:HHmmss}.csv";
            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", fileName);
        }
        // POST: Employees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EmployeeExists(string id)
        {
            return _context.Employees.Any(e => e.EmpId == id);
        }
    }
}
