using Microsoft.AspNetCore.Mvc;
using ElibraryManagemenet.Models;
using ElibraryManagemenet.Data;
using Microsoft.EntityFrameworkCore;

namespace ElibraryManagemenet.Controllers
{
    public class ItemsController : Controller
    {
        //public IActionResult Overview()
        //{
        //    var item = new Item()
        //    {
        //        Category = "Science Fiction",
        //        Author = "John Doe",
        //        ISBN = "123-4567890123",
        //        IsAvailable = true,
        //        Name = "The Future of AI",
        //        PublishedYear = 2023

        //    };
        //    return View(item);
        //} 
        //public IActionResult Edit( int id)
        //{
        //    return Content($"id= {id}");
        //}

        private readonly EMContext _context;
        public ItemsController(EMContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            var items = await _context.Items.Include(s=>s.SerialNumber)
                .Include(c=>c.Category)
                .ToListAsync();
            return View(items);
        }
         public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Item item)
        {
            if (ModelState.IsValid)
            {
                _context.Items.Add(item);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(item);
        }
        [HttpPost , ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            _context.Items.Remove(item);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var item = _context.Items.Find(id);
            if (item == null)
            {
                return NotFound();
            }
            return View(item);
        }
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }
            return View(item);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, Item item)
        {
            if (id != item.Id)
            {
                return BadRequest();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(item);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ItemExists(item.Id))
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
            return View(item);
        }

        private bool ItemExists(int id)
        {
            throw new NotImplementedException();
        }
    }

}
