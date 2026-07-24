namespace UserService.DTOs
{
    public class UserDto: UserBaseDto
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
