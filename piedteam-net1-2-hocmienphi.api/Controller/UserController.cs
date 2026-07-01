using Microsoft.AspNetCore.Mvc;
using piedteam_net1_2_hocmienphi.repository;
using piedteam_net1_2_hocmienphi.repository.entity;
using piedteam_net1_2_hocmienphi.service.User;

namespace piedteam_net1_2_hocmienphi.api.Controller;

[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public UserController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpPost("")]
    public IActionResult CreateUser(Request.CreateUserRequest requestBody)
    {
        var newUser = new User()
        {
            Id = Guid.NewGuid(),
            FirstName = requestBody.FirstName,
            LastName = requestBody.LastName,
            Email = requestBody.Email,
        };
        _dbContext.Users.Add(newUser);
        _dbContext.SaveChanges();
        return Ok("Tạo mới User thành công");
    }

    [HttpGet("")]
    public IActionResult GetAllUsers(string? searchTerm = null, int pageIndex = 1, int pageSize = 10,
        string? role = null)
    {
        var query = _dbContext.Users.Where(x => x.IsDeleted == false);

        if (!string.IsNullOrEmpty(role))
        {
            query = query.Where(x => x.Role == role);
        }


        if (!string.IsNullOrEmpty(searchTerm))
        {
            query = query.Where(x => x.FirstName.Contains(searchTerm) || x.LastName.Contains(searchTerm));
        }


        var users = query
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new Response.GetUserResponse
            {
                Id = u.Id,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Email = u.Email,
                Role = u.Role
            })
            .ToList();

        return Ok(users);
    }

    [HttpGet("{id}")]
    public IActionResult GetUserDetail(Guid id)
    {
        var query = _dbContext.Users.Where(x => x.IsDeleted == false);
        query = query.Where(u => u.Id == id);

        var selectQuery =
            query.Select(x => new Response.GetUserDetailResponse()
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Email = x.Email,
                Role = x.Role,
                JobTitle = x.Mentor!.JobTitle,
                Organization = x.Mentor.Organize,
                Categories = x.Mentor.MentorCategories
                    .Select(mc => new Response.CategoryResponse()
                    {
                        Id = mc.CategoryId,
                        Name = mc.Category.Name
                    }).ToList()
            });
        var result = selectQuery.FirstOrDefault();
        return Ok(result);
    }
    
    
    
}