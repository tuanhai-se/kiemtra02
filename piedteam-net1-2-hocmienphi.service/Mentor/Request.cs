namespace piedteam_net1_2_hocmienphi.service.Mentor;

public class Request 
{
    public class CreateMentorRequest : User.Request.CreateUserRequest
    {
        public string? JobTitle { get; set; }
        public string? Organization { get; set; }
        public List<Guid> Categories { get; set; }
    }
}