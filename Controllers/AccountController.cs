using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LMS.Models;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Identity;
namespace LMS.Controllers;

public class AccountController : Controller
{
    private readonly string connectionString =
    "Server=USER\\SQLEXPRESS;Database=LMS;Trusted_Connection=True;TrustServerCertificate=True;";
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Register(UserMaster user)
    {
        if (ModelState.IsValid)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO user_master(Name,Email,Mobile,Password,Role,Status) VALUES (@Name,@Email,@Mobile,@Password,@Role,@Status)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", user .Name);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@Mobile", user.Mobile);
                cmd.Parameters.AddWithValue("@Password", user.Password);
                cmd.Parameters.AddWithValue("@Role", user.Role);
                cmd.Parameters.AddWithValue("@Status", user.Status);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            ViewBag.Message = "Registration successfull!";
            return View();
        }
        return View(user);
    }
}