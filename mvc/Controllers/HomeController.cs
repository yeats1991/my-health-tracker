using System.Diagnostics;
using HealthTracker.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthTracker.Mvc.Controllers;

/// <summary>
/// 簡易狀態頁，說明呼叫鏈。真正給 Vue 用的是 /api/* JSON 端點。
/// </summary>
public class HomeController : Controller
{
    [AllowAnonymous]
    public IActionResult Index()
    {
        ViewData["Title"] = "HealthTracker MVC";
        return View();
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
