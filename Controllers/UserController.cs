using Microsoft.AspNetCore.Mvc;
using My_App.Data;
using MyWebApp.Data;
using MyWebApp.Dto;

namespace MyWebApp.Controllers
{
    public class UserController(AppDbContext context) : Controller
    {
        public IActionResult Index() =>
            View(context.Users.Select(u => new UserEditDto
            {
                UserId = u.UserId,
                UserName = u.UserName,
                Email = u.Email
            }).ToList());

        public IActionResult Edit(int id)
        {
            var u = context.Users.Find(id);
            if (u == null) return NotFound();
            return View(new UserEditDto { UserId = u.UserId, UserName = u.UserName, Email = u.Email });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(UserEditDto dto)
        {
            if (!ModelState.IsValid) return View(dto);
            var u = context.Users.Find(dto.UserId);
            if (u == null) return NotFound();
            u.UserName = dto.UserName;
            u.Email = dto.Email;
            context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var u = context.Users.Find(id);
            if (u == null) return NotFound();
            context.Users.Remove(u);
            context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}