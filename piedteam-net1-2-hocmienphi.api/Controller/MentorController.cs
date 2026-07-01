using Microsoft.AspNetCore.Mvc;
using piedteam_net1_2_hocmienphi.repository;
using piedteam_net1_2_hocmienphi.repository.entity;
using piedteam_net1_2_hocmienphi.service.Mentor;

namespace piedteam_net1_2_hocmienphi.api.Controller;
[ApiController]
[Route("[controller]")]
public class MentorController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    public MentorController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    [HttpPost("")]
    public IActionResult CreateMentor(Request.CreateMentorRequest request)
    {
        var user = new User()
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Role = "Mentor"
        };
       
        _dbContext.Add(user);
        _dbContext.SaveChanges();

        var mentor = new Mentor()
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            JobTitle = request.JobTitle,
            Organize = request.Organization,
        };
        _dbContext.Add(mentor);
        _dbContext.SaveChanges();

        var mentorCategories = request.Categories.Select(x => new MentorCategory()
        {
            Id = Guid.NewGuid(),
            CategoryId = x,
            MentorId = mentor.Id
        });
        _dbContext.AddRange(mentorCategories);
        _dbContext.SaveChanges();
        return Ok("Tạo mới Mentor thành công");
    }
    
    
}