using System.ComponentModel.DataAnnotations;
namespace LMS.Models
{
    public class ContactMaster
    {
        
        public  string Name{get;set;}
        [Required]
        public  string Email{get;set;}
        [Required]
        public  string Mobile{get;set;}
        [Required]

        public string Message{get;set;}
        [Required]
        
        public bool Status{get;set;}=false;
        
    }
}