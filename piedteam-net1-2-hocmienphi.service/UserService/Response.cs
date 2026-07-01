namespace piedteam_net1_2_hocmienphi.service.User;

public class Response
{
    public class GetUserResponse
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
    }
    
    public class GetUserDetailResponse : GetUserResponse
    {
        public string? JobTitle { get; set; }
        public string? Organization { get; set; }
        public List<CategoryResponse>? Categories { get; set; }
    }
    
    public class CategoryResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}