using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolAPI.DTOs;
using SchoolAPI.Models;

namespace SchoolAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SchoolsController : ControllerBase
{
    private readonly SchoolDbContext _context;
    private readonly IMapper _mapper;

    public SchoolsController(SchoolDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    [HttpGet("get-all-schools")]
    public async Task<ActionResult<IEnumerable<School>>> GetSchools()
    {
        return await _context.Schools.ToListAsync();
    }

    [HttpGet("get-school-by-id/{id}")]
    public async Task<ActionResult<School>> GetSchool(int id)
    {
        var school = await _context.Schools.FindAsync(id);

        if (school == null)
        {
            return NotFound();
        }

        return school;
    }

    [HttpPut("edit-school/{id}")]
    public async Task<IActionResult> PutSchool(int id, School school)
    {
        if (id != school.Id)
        {
            return BadRequest();
        }

        _context.Entry(school).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!SchoolExists(id))
            {
                return NotFound();
            }

            throw;
        }

        return NoContent();
    }

    [HttpPost("create-school")]
    public async Task<ActionResult<School>> PostSchool(School school)
    {
        _context.Schools.Add(school);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetSchool), new { id = school.Id }, school);
    }

    [HttpDelete("delete-school/{id}")]
    public async Task<IActionResult> DeleteSchool(int id)
    {
        var school = await _context.Schools.FindAsync(id);
        if (school == null)
        {
            return NotFound();
        }

        _context.Schools.Remove(school);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("search-by-name/{name?}")]
    public async Task<ActionResult<IEnumerable<School>>> SearchByName(string? name)
    {
        var schools = _context.Schools.AsQueryable();

        if (!string.IsNullOrWhiteSpace(name))
        {
            schools = schools.Where(s => s.Name.Contains(name));
        }

        return await schools.ToListAsync();
    }

    [HttpGet("list-schools")]
    public async Task<ActionResult<IEnumerable<SchoolDto>>> ListSchools()
    {
        var schools = await _context.Schools.ToListAsync();
        return _mapper.Map<List<SchoolDto>>(schools);
    }

    [HttpPost("add-school")]
    public async Task<ActionResult<SchoolDto>> AddSchool(SchoolDto schoolDto)
    {
        var school = _mapper.Map<School>(schoolDto);
        _context.Schools.Add(school);
        await _context.SaveChangesAsync();

        var result = _mapper.Map<SchoolDto>(school);
        return CreatedAtAction(nameof(GetSchool), new { id = school.Id }, result);
    }

    private bool SchoolExists(int id)
    {
        return _context.Schools.Any(e => e.Id == id);
    }
}
