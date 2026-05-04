using SchoolAPI.Models;

namespace SchoolAPI.Repositories;

public interface IUniversityRepository
{
    Task<List<School>> GetAllSchoolsAsync();

    Task<School?> GetSchoolByIdAsync(int id);

    Task<List<School>> SearchByNameAsync(string? name);

    Task<School> AddSchoolAsync(School school);

    Task<bool> UpdateSchoolAsync(int id, School school);

    Task<bool> DeleteSchoolAsync(int id);

    Task<bool> SchoolExistsAsync(int id);
}
