using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PackagePickupSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PackagePickupSystem.Controllers
{
    [Authorize]
    public class PackageController : Controller
    {
        private static List<Package> _packages = new List<Package>();
        private static int _nextId = 1;

        public IActionResult Index(string searchString)
        {
            ViewData["CurrentFilter"] = searchString;
            
            var packages = _packages.AsEnumerable();
            
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.ToLower();
                packages = packages.Where(p => 
                    p.TrackingNumber.ToLower().Contains(searchString) ||
                    p.RecipientName.ToLower().Contains(searchString) ||
                    p.CourierCompany.ToLower().Contains(searchString)
                );
            }

            return View(packages.ToList());
        }

        public IActionResult Details(int id)
        {
            var package = _packages.FirstOrDefault(p => p.Id == id);
            if (package == null)
                return NotFound();
            
            return View(package);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Package package)
        {
            if (ModelState.IsValid)
            {
                package.Id = _nextId++;
                package.Status = "Waiting for Pickup";
                _packages.Add(package);
                return RedirectToAction(nameof(Index));
            }
            return View(package);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var package = _packages.FirstOrDefault(p => p.Id == id);
            if (package == null)
                return NotFound();
            
            return View(package);
        }

        [HttpPost]
        public IActionResult Edit(int id, Package package)
        {
            if (id != package.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                var existing = _packages.FirstOrDefault(p => p.Id == package.Id);
                if (existing != null)
                {
                    existing.TrackingNumber = package.TrackingNumber;
                    existing.RecipientName = package.RecipientName;
                    existing.UnitNumber = package.UnitNumber;
                    existing.ContactNumber = package.ContactNumber;
                    existing.CourierCompany = package.CourierCompany;
                    existing.PackageType = package.PackageType;
                    existing.ArrivalDateTime = package.ArrivalDateTime;
                    existing.ExpectedPickupDate = package.ExpectedPickupDate;
                    existing.ClaimedDateTime = package.ClaimedDateTime;
                    existing.ReceivedBy = package.ReceivedBy;
                    existing.Status = package.Status;
                    existing.Notes = package.Notes;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(package);
        }

        [HttpGet]
        public IActionResult Claim(int id)
        {
            var package = _packages.FirstOrDefault(p => p.Id == id);
            if (package == null)
                return NotFound();

            return View(package);
        }

        [HttpPost]
        public IActionResult Claim(int id, string receivedBy)
        {
            var package = _packages.FirstOrDefault(p => p.Id == id);
            if (package == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(receivedBy))
            {
                ModelState.AddModelError("ReceivedBy", "Received By is required.");
                return View(package);
            }

            package.Status = "Claimed";
            package.ClaimedDateTime = DateTime.Now;
            package.ReceivedBy = receivedBy;

            return RedirectToAction(nameof(Index));
        }
    }
}
