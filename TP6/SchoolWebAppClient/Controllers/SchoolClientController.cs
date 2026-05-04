using Microsoft.AspNetCore.Mvc;
using SchoolWebAppClient.Models;
using System.Net.Http.Json;

namespace SchoolWebAppClient.Controllers;

public class SchoolClientController : Controller
{
    private readonly HttpClient _httpClient;

    public SchoolClientController(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IActionResult> GetAllSchools()
    {
        var schools = await _httpClient.GetFromJsonAsync<List<SchoolClient>>("api/SchoolsRepo/get-all-schools") ?? new List<SchoolClient>();
        return View(schools);
    }

    public async Task<IActionResult> GetSchoolById(int id)
    {
        var school = await ReadSchool(id);
        if (school == null)
        {
            return NotFound();
        }

        return View(school);
    }

    public async Task<IActionResult> GetSchoolByName(string? name)
    {
        var endpoint = string.IsNullOrWhiteSpace(name)
            ? "api/SchoolsRepo/get-all-schools"
            : $"api/SchoolsRepo/search-by-name/{Uri.EscapeDataString(name)}";
        var schools = await _httpClient.GetFromJsonAsync<List<SchoolClient>>(endpoint) ?? new List<SchoolClient>();
        ViewData["name"] = name;
        return View(schools);
    }

    public IActionResult CreateSchool()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSchool([Bind("Name,Sections,City,Director,Rating,WebSite")] SchoolClient school)
    {
        if (!ModelState.IsValid)
        {
            return View(school);
        }

        var response = await _httpClient.PostAsJsonAsync("api/SchoolsRepo/create-school", school);
        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction(nameof(GetAllSchools));
        }

        ModelState.AddModelError(string.Empty, "La création a échoué.");
        return View(school);
    }

    public async Task<IActionResult> EditSchool(int id)
    {
        var school = await ReadSchool(id);
        if (school == null)
        {
            return NotFound();
        }

        return View(school);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditSchool(int id, [Bind("Id,Name,Sections,City,Director,Rating,WebSite")] SchoolClient school)
    {
        if (id != school.Id)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            return View(school);
        }

        var response = await _httpClient.PutAsJsonAsync($"api/SchoolsRepo/edit-school/{id}", school);
        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction(nameof(GetAllSchools));
        }

        return NotFound();
    }

    public async Task<IActionResult> DeleteSchool(int id)
    {
        var school = await ReadSchool(id);
        if (school == null)
        {
            return NotFound();
        }

        return View(school);
    }

    [HttpPost, ActionName("DeleteSchool")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/SchoolsRepo/delete-school/{id}");
        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction(nameof(GetAllSchools));
        }

        return NotFound();
    }

    private async Task<SchoolClient?> ReadSchool(int id)
    {
        var response = await _httpClient.GetAsync($"api/SchoolsRepo/get-school-by-id/{id}");
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<SchoolClient>();
    }
}
