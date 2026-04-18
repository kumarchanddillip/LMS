using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LMS.Models;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Identity;
namespace LMS.Controllers;

public class ContactController : Controller
{
    private readonly string connectionString =
    "Server=USER\\SQLEXPRESS;Database=LMS;Trusted_Connection=True;TrustServerCertificate=True;";
    [HttpGet]
    public IActionResult Contact()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Contact(ContactMaster user)
    {
        if (ModelState.IsValid)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Contact(Name,Email,Mobile,Message,Status) VALUES (@Name,@Email,@Mobile,@Message,@Status)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", user .Name);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@Mobile", user.Mobile);
                cmd.Parameters.AddWithValue("@Message", user.Message);
                
                cmd.Parameters.AddWithValue("@Status", user.Status);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            ViewBag.Message = "contact successfull!";
            return View();
        }
        return View(user);
    }
}