using Microsoft.AspNetCore.Mvc;
using VacationWebManager.Models;

namespace VacationWebManager.Controllers;

public class HomeController : Controller
{
    private readonly VeriBaglami _context;

    public HomeController(VeriBaglami context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var liste = _context.Isciler.ToList();
        return View(liste);
    }

    public IActionResult YeniIsci() => View();

    [HttpPost]
    public IActionResult YeniIsci(Isci yeniIsci)
    {
        // 1. Təkrarlanma yoxlaması: Eyni adda adam varmı?
        var varmi = _context.Isciler.Any(x => x.AdSoyad.ToLower() == yeniIsci.AdSoyad.ToLower());

        if (varmi)
        {
            // Əgər varsa, əlavə etmir və birbaşa siyahıya qaytarır
            return RedirectToAction("Index");
        }

        // 2. Əgər yoxdursa, bazaya əlavə edir
        _context.Isciler.Add(yeniIsci);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Sil(int id)
    {
        var isci = _context.Isciler.Find(id);
        if (isci != null)
        {
            _context.Isciler.Remove(isci);
            _context.SaveChanges();
        }
        return RedirectToAction("Index");
    }

    public IActionResult Duzelis(int id)
    {
        var isci = _context.Isciler.Find(id);
        return View(isci);
    }

    [HttpPost]
    public IActionResult Duzelis(Isci guncelIsci)
    {
        _context.Isciler.Update(guncelIsci);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
}