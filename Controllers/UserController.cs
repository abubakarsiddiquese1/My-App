using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using My_App.Data;
using My_App.Dto;

namespace My_App.Controllers
{
    [Authorize]
    public class UserController(AppDbContext context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var users = await context.Users
                .Select(u => new UserEditDto { Id = u.Id, Name = u.Name, Email = u.Email })
                .ToListAsync();
            return View(users);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await context.Users.FindAsync(id);
            if (user == null) return NotFound();
            return View(new UserEditDto { Id = user.Id, Name = user.Name, Email = user.Email });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UserEditDto model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await context.Users.FindAsync(model.Id);
            if (user == null) return NotFound();

            var email = model.Email.Trim().ToLower();
            if (await context.Users.AnyAsync(u => u.Email == email && u.Id != model.Id))
            {
                ModelState.AddModelError("Email", "This email is already registered");
                return View(model);
            }

            user.Name = model.Name.Trim();
            user.Email = email;
            await context.SaveChangesAsync();

            TempData["Success"] = "User updated";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (User.FindFirstValue(ClaimTypes.NameIdentifier) == id.ToString())
            {
                TempData["Success"] = "Aap apna account delete nahi kar sakte";
                return RedirectToAction(nameof(Index));
            }

            var user = await context.Users.FindAsync(id);
            if (user != null)
            {
                context.Users.Remove(user);
                await context.SaveChangesAsync();
                TempData["Success"] = "User deleted";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}