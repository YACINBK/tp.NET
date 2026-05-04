using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SchoolAPI.DTOs;
using SchoolAPI.Models;
using SchoolAPI.Repositories;

namespace SchoolAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SchoolsRepoController : ControllerBase
{
    private readonly IUniversityRepository _repository;
    private readonly IMapper _mapper;

    public SchoolsRepoController(IUniversityRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet("get-all-schools")]
    public async Task<ActionResult<IEnumerable<School>>> GetSchools()
    {
        return await _repository.GetAllSchoolsAsync();
    }

    [HttpGet("get-school-by-id/{id}")]
    public async Task<ActionResult<School>> GetSchool(int id)
    {
        var school = await _repository.GetSchoolByIdAsync(id);

        if (school == null)
        {
            return NotFound();
        }

        return school;
    }

    [HttpPost("create-school")]
    public async Task<ActionResult<School>> PostSchool(School school)
    {
        await _repository.AddSchoolAsync(school);
        return CreatedAtAction(nameof(GetSchool), new { id = school.Id }, school);
    }

    [HttpPut("edit-school/{id}")]
    public async Task<IActionResult> PutSchool(int id, School school)
    {
        var updated = await _repository.UpdateSchoolAsync(id, school);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("delete-school/{id}")]
    public async Task<IActionResult> DeleteSchool(int id)
    {
        var deleted = await _repository.DeleteSchoolAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpGet("search-by-name/{name?}")]
    public async Task<ActionResult<IEnumerable<School>>> SearchByName(string? name)
    {
        return await _repository.SearchByNameAsync(name);
    }

    [HttpGet("list-schools")]
    public async Task<ActionResult<IEnumerable<SchoolDto>>> ListSchools()
    {
        var schools = await _repository.GetAllSchoolsAsync();
        return _mapper.Map<List<SchoolDto>>(schools);
    }

    [HttpPost("add-school")]
    public async Task<ActionResult<SchoolDto>> AddSchool(SchoolDto schoolDto)
    {
        var school = _mapper.Map<School>(schoolDto);
        await _repository.AddSchoolAsync(school);

        var result = _mapper.Map<SchoolDto>(school);
        return CreatedAtAction(nameof(GetSchool), new { id = school.Id }, result);
    }
}
