using System.ComponentModel.DataAnnotations;

namespace LMS.Models
{
    public class LoginMaster
    {
        public string Name { get; set; }     // ✅ ADD
        public string Email { get; set; }
        public string Mobile { get; set; }   // ✅ ADD
        public string Password { get; set; }
    }
}