using System.ComponentModel.DataAnnotations;

namespace MyWebApp.Dto
{
    public class UserEditDto
    {
        public int UserId { get; set; }
        [Required] public string UserName { get; set; } = "";
        [Required, EmailAddress] public string Email { get; set; } = "";
    }
}