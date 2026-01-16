using Microsoft.AspNetCore.Mvc;
using OneTimeSecret.Data;
using OneTimeSecret.Models;

namespace OneTimeSecret.Controllers;

public class MessageController : Controller
{
    private readonly AppDbContext _db;
    public MessageController(AppDbContext db) => _db = db;

    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Create(string content, string password)
    {
        var msg = new SecretMessage
        {
            Content = content,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
        };
        _db.SecretMessages.Add(msg);
        _db.SaveChanges();
        return RedirectToAction("Read", new { token = msg.Token });
    }

    [HttpGet]
    public IActionResult Read(string token)
    {
        var msg = _db.SecretMessages.FirstOrDefault(x => x.Token == token);
        if (msg == null) return View("Deleted");
        return View();
    }

    [HttpPost]
    public IActionResult Read(string token, string password)
    {
        var msg = _db.SecretMessages.FirstOrDefault(x => x.Token == token);
        if (msg == null) return View("Deleted");

        if (!BCrypt.Net.BCrypt.Verify(password, msg.PasswordHash))
        {
            ViewBag.Error = "Wrong password";
            return View();
        }

        _db.SecretMessages.Remove(msg);
        _db.SaveChanges();
        return View("Show", msg);
    }
}