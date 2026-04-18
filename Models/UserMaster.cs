using System.ComponentModel.DataAnnotations;
namespace LMS.Models
{
    public class UserMaster
    {
        public int userID {get;set;}
        [Required]
        public  string Name{get;set;}
        [Required]
        public  string Email{get;set;}
        [Required]
        public  string Mobile{get;set;}
        [Required]

        public string Password {get;set;}
        [Required]
        public string Role {get;set;}
        [Required]
        public bool Status{get;set;}=false;
        
    }
}