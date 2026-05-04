using Microsoft.EntityFrameworkCore;
using SchoolAPI.Models;

namespace SchoolAPI.Repositories;

public class SchoolRepository : IUniversityRepository
{
    private readonly SchoolDbContext _context;

    public SchoolRepository(SchoolDbContext context)
    {
        _context = context;
    }

    public async Task<List<School>> GetAllSchoolsAsync()
    {
        return await _context.Schools.ToListAsync();
    }

    public async Task<School?> GetSchoolByIdAsync(int id)
    {
        return await _context.Schools.FindAsync(id);
    }

    public async Task<List<School>> SearchByNameAsync(string? name)
    {
        var schools = _context.Schools.AsQueryable();

        if (!string.IsNullOrWhiteSpace(name))
        {
            schools = schools.Where(s => s.Name.Contains(name));
        }

        return await schools.ToListAsync();
    }

    public async Task<School> AddSchoolAsync(School school)
    {
        _context.Schools.Add(school);
        await _context.SaveChangesAsync();
        return school;
    }

    public async Task<bool> UpdateSchoolAsync(int id, School school)
    {
        if (id != school.Id)
        {
            return false;
        }

        _context.Entry(school).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await SchoolExistsAsync(id))
            {
                return false;
            }

            throw;
        }
    }

    public async Task<bool> DeleteSchoolAsync(int id)
    {
        var school = await _context.Schools.FindAsync(id);
        if (school == null)
        {
            return false;
        }

        _context.Schools.Remove(school);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SchoolExistsAsync(int id)
    {
        return await _context.Schools.AnyAsync(e => e.Id == id);
    }
}
