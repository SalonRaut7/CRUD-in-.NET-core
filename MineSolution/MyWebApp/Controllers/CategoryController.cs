using Microsoft.AspNetCore.Mvc;
using MyWebApp.Data;
using MyWebApp.Models;

namespace MyWebApp.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _db;

        public CategoryController(ApplicationDbContext db)
        {
            _db = db;   
            
        }
        public IActionResult Index()
        {
            List<Category> objCategoryList = _db.Categories.ToList(); //Retrieving all Category records from the database using Entity Framework Core

            return View(objCategoryList); //Passing the list of categories to the view for rendering
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Category obj)
        {
            //create custom validation: if Name and DisplayOrder are same, add model error
            // if(obj.Name == obj.DisplayOrder.ToString())
            // {
            //     ModelState.AddModelError("name", "The DisplayOrder cannot exactly match the Name."); //Adding a custom error to the ModelState for the "name" field
            // }
            if (ModelState.IsValid) //Checking if the model state is valid based on data annotations in the Category model
            {
                _db.Categories.Add(obj); //Adding the new Category object to the Categories DbSet
                _db.SaveChanges(); //Saving changes to the database    
                TempData["success"] = "Category created successfully"; //Storing a success message in TempData to display after redirection
                return RedirectToAction("Index"); //Redirecting to the Index action to display the updated list of categories
            }
            return View(obj); //If the model state is invalid, return to the Create view with the current object to display validation errors
        }

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Category? categoryFromDb = _db.Categories.Find(id); //Finding the Category object by its primary key (Id)
            // Category? categoryFromDb1 = _db.Categories.FirstOrDefault(u => u.Id == id); //Finding the Category object using FirstOrDefault with a lambda expression
            // Category? categoryFromDb2 = _db.Categories.Where(u => u.Id == id).FirstOrDefault(); //Finding the Category object using Where followed by FirstOrDefault
            if (categoryFromDb == null)
            {
                return NotFound();
            }
            return View(categoryFromDb); //Passing the found Category object to the Edit view for editing
        }
        [HttpPost]
        public IActionResult Edit(Category obj)
        {
            if (ModelState.IsValid)
            {
                _db.Categories.Update(obj); //Updating the existing Category object in the Categories DbSet
                _db.SaveChanges();
                TempData["success"] = "Category updated successfully"; //Storing a success message in TempData to display after redirection
                return RedirectToAction("Index");
            }
            return View();
        }

         public IActionResult Delete(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Category? categoryFromDb = _db.Categories.Find(id); //Finding the Category object by its primary key (Id)
            if (categoryFromDb == null)
            {
                return NotFound();
            }
            return View(categoryFromDb); //Passing the found Category object to the delete view for deleting
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePOST(int? id)
        {
            Category? obj = _db.Categories.Find(id);
            if (obj == null)
            {
                return NotFound();
            }
            _db.Categories.Remove(obj);
            _db.SaveChanges();
            TempData["success"] = "Category deleted successfully"; //Storing a success message in TempData to display after redirection
            return RedirectToAction("Index");
        }

    }
}