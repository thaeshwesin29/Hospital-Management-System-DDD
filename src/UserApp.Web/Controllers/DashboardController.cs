using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using UserApp.Application.Dashboards.Interfaces;
using UserApp.Domain.Dashboards;
using UserApp.Web.ViewModels;

namespace UserApp.Web.Controllers;

public class DashboardController : Controller
{
   public IActionResult Index()
        {
            ViewData["Title"] = "Dashboard";
            return View();
        }
}
