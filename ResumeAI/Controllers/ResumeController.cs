using Microsoft.AspNetCore.Mvc;
using ResumeAI.Data;
using ResumeAI.Models;

namespace ResumeAI.Controllers
{
    public class ResumeController : Controller
    {
        private readonly DatabaseHelper _db;

        public ResumeController(DatabaseHelper db)
        {
            _db = db;
        }

        
        // GET: Open Resume Form
        
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        
        // POST: Save Resume
        
        [HttpPost]
        public IActionResult Create(Resume resume, IFormFile resumeFile)
        {
            // Validate model
            if (!ModelState.IsValid)
            {
                return View(resume);
            }

            // Check PDF upload
            if (resumeFile == null || resumeFile.Length == 0)
            {
                ModelState.AddModelError("", "Please upload a PDF resume.");
                return View(resume);
            }

            // Folder where resumes will be stored
            string uploadsFolder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/uploads/resumes");

            // Create folder if it doesn't exist
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // Generate unique filename
            string fileName = Guid.NewGuid().ToString() +
                              Path.GetExtension(resumeFile.FileName);

            string filePath = Path.Combine(uploadsFolder, fileName);

            // Save PDF
            using (FileStream stream = new FileStream(filePath, FileMode.Create))
            {
                resumeFile.CopyTo(stream);
            }

            // Save filename in database
            resume.ResumeFile = fileName;

            // Save record
            _db.SaveResume(resume);

            return RedirectToAction("Dashboard");
        }

        
        // Dashboard
        
        public IActionResult Dashboard()
        {
            var resumes = _db.GetAllResumes();
            return View(resumes);
        }

        
        // GET: Edit Resume
        
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Resume resume = _db.GetResumeById(id);

            if (resume == null)
            {
                return NotFound();
            }

            return View(resume);
        }

        
        // POST: Update Resume
        
        [HttpPost]
        public IActionResult Edit(Resume resume)
        {
            // Validate model before updating
            if (!ModelState.IsValid)
            {
                return View(resume);
            }

            _db.UpdateResume(resume);

            return RedirectToAction("Dashboard");
        }

        
        // Delete Resume
        
        public IActionResult Delete(int id)
        {
            _db.DeleteResume(id);

            return RedirectToAction("Dashboard");
        }
    }
}