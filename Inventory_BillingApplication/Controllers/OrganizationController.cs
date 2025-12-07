using Inventory_BillingApplication.Data;
using Inventory_BillingApplication.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Inventory_BillingApplication.Controllers
{
    public class OrganizationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrganizationController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Organization()
        {
            return View();
        }

      
        public IActionResult Create()
        {
            // Check if a record already exists
            var org = _context.organizations.FirstOrDefault();

            if (org == null)
            {
                // If no record exists, return empty form
                org = new Organization();
            }

            return View(org);
        }

        [HttpPost]
        public IActionResult Create(Organization org)
        {
            try
            {

                // Create upload folder if not exists
                string uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                // Save Logo
                if (org.LogoFile != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(org.LogoFile.FileName);
                    string filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        org.LogoFile.CopyTo(stream);
                    }

                    org.LogoPath = "/uploads/" + fileName;
                }

                // Save Stamp
                if (org.StampFile != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(org.StampFile.FileName);
                    string filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        org.StampFile.CopyTo(stream);
                    }

                    org.StampPath = "/uploads/" + fileName;
                }

                // Save Sign
                if (org.SignFile != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(org.SignFile.FileName);
                    string filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        org.SignFile.CopyTo(stream);
                    }

                    org.SignPath = "/uploads/" + fileName;
                }



                _context.organizations.Add(org);
                    _context.SaveChanges();
                    TempData["success"] = "Organization created successfully!";
                    return RedirectToAction("Create");
              


                TempData["error"] = "Model validation failed!";
                return View(org);
            }
            catch (DbUpdateException dbEx)
            {
                // Database update related errors
                TempData["error"] = "Database error: " + dbEx.InnerException?.Message ?? dbEx.Message;
                return View(org);
            }
            catch (Exception ex)
            {
                // General error
                TempData["error"] = "Something went wrong: " + ex.Message;
                return View(org);
            }
        }
        [HttpPost]
        public IActionResult Update(int id, Organization org)
        {
            try
            {
               

                var existingOrg = _context.organizations.FirstOrDefault(x => x.Id == id);

                if (existingOrg == null)
                {
                    TempData["error"] = "Record not found!";
                    return RedirectToAction("Index");
                }

                // Update simple text fields
                existingOrg.OrgName = org.OrgName;
                existingOrg.Address = org.Address;
                existingOrg.City = org.City;
                existingOrg.Pincode = org.Pincode;
                existingOrg.OwnerName = org.OwnerName;
                existingOrg.Phone = org.Phone;
                existingOrg.Mobile = org.Mobile;
                existingOrg.Email = org.Email;
                existingOrg.Website = org.Website;
                existingOrg.GSTNumber = org.GSTNumber;
                existingOrg.BankName = org.BankName;
                existingOrg.BranchName = org.BranchName;
                existingOrg.AccountHolder = org.AccountHolder;
                existingOrg.AccountNumber = org.AccountNumber;
                existingOrg.IFSC = org.IFSC;
                existingOrg.DrugLicense = org.DrugLicense;
                existingOrg.UPI = org.UPI;
                existingOrg.BillPrefix = org.BillPrefix;

                string uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                if (!Directory.Exists(uploadPath))
                    Directory.CreateDirectory(uploadPath);

                // ✔ Update Logo only if new file uploaded
                if (org.LogoFile != null)
                {
                    string fileName = Guid.NewGuid() + Path.GetExtension(org.LogoFile.FileName);
                    string filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        org.LogoFile.CopyTo(stream);
                    }

                    existingOrg.LogoPath = "/uploads/" + fileName;
                }

                // ✔ Update Stamp only if new file uploaded
                if (org.StampFile != null)
                {
                    string fileName = Guid.NewGuid() + Path.GetExtension(org.StampFile.FileName);
                    string filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        org.StampFile.CopyTo(stream);
                    }

                    existingOrg.StampPath = "/uploads/" + fileName;
                }

                // ✔ Update Sign only if new file uploaded
                if (org.SignFile != null)
                {
                    string fileName = Guid.NewGuid() + Path.GetExtension(org.SignFile.FileName);
                    string filePath = Path.Combine(uploadPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        org.SignFile.CopyTo(stream);
                    }

                    existingOrg.SignPath = "/uploads/" + fileName;
                }

                _context.Update(existingOrg);
                _context.SaveChanges();

                TempData["success"] = "Organization updated successfully!";
                return RedirectToAction("Organization");
            }
            catch (Exception ex)
            {
                TempData["error"] = "Something went wrong: " + ex.Message;
                return View(org);
            }
        }


    }
}
