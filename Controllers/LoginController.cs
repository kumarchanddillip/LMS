using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using LMS.Models;
using System.Collections.Generic;

namespace LMS.Controllers
{
    public class LoginController : Controller
    {
        private readonly string connectionString =
        "Server=USER\\SQLEXPRESS;Database=LMS;Trusted_Connection=True;TrustServerCertificate=True;";

        // ================= LOGIN =================

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginMaster user)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM user_master WHERE Email=@Email AND Password=@Password";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@Password", user.Password);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    string role = dr["Role"].ToString();

                    // ✅ Session store
                    HttpContext.Session.SetString("UserName", dr["Name"].ToString());
                    HttpContext.Session.SetString("UserMobile", dr["Mobile"].ToString());
                    HttpContext.Session.SetString("UserEmail", dr["Email"].ToString());
                    HttpContext.Session.SetString("UserRole", role);

                    if (role == "Student")
                        return RedirectToAction("StudentDashboard");
                    else if (role == "Faculty")
                        return RedirectToAction("FacultyDashboard");
                    else
                        return RedirectToAction("AdminDashboard");
                }
                else
                {
                    ViewBag.Message = "Invalid Email or Password";
                    return View();
                }
            }
        }

        // ================= DASHBOARDS =================

        public IActionResult StudentDashboard()
        {
            return View();
        }

        public IActionResult FacultyDashboard()
        {
            return View();
        }

        public IActionResult AdminDashboard()
        {
            return View();
        }

        // ================= STUDENT SELF PROFILE =================

        [HttpGet]
        public IActionResult EditProfile()
        {
            string email = HttpContext.Session.GetString("UserEmail");

            if (email == null)
                return RedirectToAction("Login");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Name, Mobile FROM user_master WHERE Email=@Email";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", email);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    ViewBag.Name = dr["Name"].ToString();
                    ViewBag.Mobile = dr["Mobile"].ToString();
                }
            }

            return View();
        }

       [HttpPost]
public IActionResult EditProfile(string Name, string Mobile, string Email)
{
    string oldEmail = HttpContext.Session.GetString("UserEmail");

    if (oldEmail == null)
        return RedirectToAction("Login");

    using (SqlConnection con = new SqlConnection(connectionString))
    {
        string query = "UPDATE user_master SET Name=@Name, Mobile=@Mobile, Email=@NewEmail WHERE Email=@OldEmail";

        SqlCommand cmd = new SqlCommand(query, con);

        cmd.Parameters.AddWithValue("@Name", Name);
        cmd.Parameters.AddWithValue("@Mobile", Mobile);
        cmd.Parameters.AddWithValue("@NewEmail", Email);   // ✅ IMPORTANT
        cmd.Parameters.AddWithValue("@OldEmail", oldEmail); // ✅ IMPORTANT

        con.Open();
        cmd.ExecuteNonQuery();
    }

    // session update
    HttpContext.Session.SetString("UserName", Name);
    HttpContext.Session.SetString("UserMobile", Mobile);
    HttpContext.Session.SetString("UserEmail", Email);

    return RedirectToAction("StudentDashboard");
}
        

        // ================= ADMIN: STUDENT LIST =================

        public IActionResult StudentList()
        {
            List<LoginMaster> list = new List<LoginMaster>();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Name, Email, Mobile FROM user_master WHERE Role='Student'";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new LoginMaster
                    {
                        Name = dr["Name"].ToString(),
                        Email = dr["Email"].ToString(),
                        Mobile = dr["Mobile"].ToString()
                    });
                }
            }

            return View(list);
        }

        // ================= ADMIN EDIT STUDENT =================

        [HttpGet]
        public IActionResult EditStudent(string email)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Name, Mobile, Email FROM user_master WHERE Email=@Email";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", email);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    ViewBag.Name = dr["Name"].ToString();
                    ViewBag.Mobile = dr["Mobile"].ToString();
                    ViewBag.Email = dr["Email"].ToString();
                }
            }

            return View();
        }

        [HttpPost]
public IActionResult EditStudent(string Name, string Mobile, string Email, string OldEmail)
{
    using (SqlConnection con = new SqlConnection(connectionString))
    {
        string query = "UPDATE user_master SET Name=@Name, Mobile=@Mobile, Email=@NewEmail WHERE Email=@OldEmail";

        SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@Name", Name);
        cmd.Parameters.AddWithValue("@Mobile", Mobile);
        cmd.Parameters.AddWithValue("@NewEmail", Email);   // new email
        cmd.Parameters.AddWithValue("@OldEmail", OldEmail); // old email

        con.Open();

        int rows = cmd.ExecuteNonQuery();

        if (rows > 0)
        {
            TempData["Message"] = "Update Successful";
        }
        else
        {
            TempData["Message"] = "Update Failed";
        }
    }

    return RedirectToAction("StudentList");
}

// ================= CHANGE PASSWORD =================

[HttpGet]
public IActionResult ChangePassword()
{
    return View();
}

[HttpPost]
public IActionResult ChangePassword(string OldPassword, string NewPassword, string ConfirmPassword)
{
    string email = HttpContext.Session.GetString("UserEmail");

    if (email == null)
        return RedirectToAction("Login");

    if (NewPassword != ConfirmPassword)
    {
        ViewBag.Message = "New Password and Confirm Password do not match";
        return View();
    }

    using (SqlConnection con = new SqlConnection(connectionString))
    {
        // ✅ check old password
        string checkQuery = "SELECT * FROM user_master WHERE Email=@Email AND Password=@OldPassword";

        SqlCommand checkCmd = new SqlCommand(checkQuery, con);
        checkCmd.Parameters.AddWithValue("@Email", email);
        checkCmd.Parameters.AddWithValue("@OldPassword", OldPassword);

        con.Open();
        SqlDataReader dr = checkCmd.ExecuteReader();

        if (dr.Read())
        {
            dr.Close(); // IMPORTANT

            // ✅ update new password
            string updateQuery = "UPDATE user_master SET Password=@NewPassword WHERE Email=@Email";

            SqlCommand updateCmd = new SqlCommand(updateQuery, con);
            updateCmd.Parameters.AddWithValue("@NewPassword", NewPassword);
            updateCmd.Parameters.AddWithValue("@Email", email);

            updateCmd.ExecuteNonQuery();

            ViewBag.Message = "Password Changed Successfully";
            return RedirectToAction("StudentDashboard");
        }
        else
        {
            ViewBag.Message = "Old Password is incorrect";
        }
    }

    return View();
}

// ================= ADD QUESTION =================

[HttpGet]
public IActionResult AddQuestion()
{
    return View();
}

[HttpPost]
public IActionResult AddQuestion(Question q)
{
    using (SqlConnection con = new SqlConnection(connectionString))
    {
        string query = @"INSERT INTO Question 
        (QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectAnswer)
        VALUES (@QuestionText, @OptionA, @OptionB, @OptionC, @OptionD, @CorrectAnswer)";

        SqlCommand cmd = new SqlCommand(query, con);

        cmd.Parameters.AddWithValue("@QuestionText", q.QuestionText);
        cmd.Parameters.AddWithValue("@OptionA", q.OptionA);
        cmd.Parameters.AddWithValue("@OptionB", q.OptionB);
        cmd.Parameters.AddWithValue("@OptionC", q.OptionC);
        cmd.Parameters.AddWithValue("@OptionD", q.OptionD);
        cmd.Parameters.AddWithValue("@CorrectAnswer", q.CorrectAnswer);

        con.Open();
        cmd.ExecuteNonQuery();
    }

    ViewBag.Message = "Question Added Successfully";
    return View();
}

public IActionResult QuestionList()
{
    List<Question> list = new List<Question>();

    using (SqlConnection con = new SqlConnection(connectionString))
    {
        string query = "SELECT * FROM Question";

        SqlCommand cmd = new SqlCommand(query, con);
        con.Open();
        SqlDataReader dr = cmd.ExecuteReader();

        while (dr.Read())
        {
            list.Add(new Question
            {
                Id = Convert.ToInt32(dr["Id"]),
                QuestionText = dr["QuestionText"].ToString(),
                OptionA = dr["OptionA"].ToString(),
                OptionB = dr["OptionB"].ToString(),
                OptionC = dr["OptionC"].ToString(),
                OptionD = dr["OptionD"].ToString(),
                CorrectAnswer = dr["CorrectAnswer"].ToString()
            });
        }
    }

    return View(list);
}

[HttpGet]
public IActionResult StartQuiz()
{
    List<Question> list = new List<Question>();

    using (SqlConnection con = new SqlConnection(connectionString))
    {
        string query = "SELECT * FROM Question";

        SqlCommand cmd = new SqlCommand(query, con);
        con.Open();
        SqlDataReader dr = cmd.ExecuteReader();

        while (dr.Read())
        {
            list.Add(new Question
            {
                Id = Convert.ToInt32(dr["Id"]),
                QuestionText = dr["QuestionText"].ToString(),
                OptionA = dr["OptionA"].ToString(),
                OptionB = dr["OptionB"].ToString(),
                OptionC = dr["OptionC"].ToString(),
                OptionD = dr["OptionD"].ToString(),
                CorrectAnswer = dr["CorrectAnswer"].ToString()
            });
        }
    }

    return View(list);
}

[HttpPost]
public IActionResult SubmitQuiz(Dictionary<int, string> answers)
{
    if (answers == null)
        answers = new Dictionary<int, string>();

    int score = 0;
    int total = 0;

    using (SqlConnection con = new SqlConnection(connectionString))
    {
        string query = "SELECT Id, CorrectAnswer FROM Question";

        SqlCommand cmd = new SqlCommand(query, con);
        con.Open();
        SqlDataReader dr = cmd.ExecuteReader();

        while (dr.Read())
        {
            int qId = Convert.ToInt32(dr["Id"]);
            string correct = dr["CorrectAnswer"].ToString().Trim().ToUpper();

            total++;

            if (answers.ContainsKey(qId))
            {
                string userAnswer = answers[qId].Trim().ToUpper();

                if (userAnswer == correct)
                {
                    score++;
                }
            }
        }
        dr.Close(); // ✅ IMPORTANT
        // ✅ RESULT SAVE KARO
        string email = HttpContext.Session.GetString("UserEmail");

        string insertQuery = "INSERT INTO Result (Email, Score, Total) VALUES (@Email, @Score, @Total)";

        SqlCommand insertCmd = new SqlCommand(insertQuery, con);
        insertCmd.Parameters.AddWithValue("@Email", email);
        insertCmd.Parameters.AddWithValue("@Score", score);
        insertCmd.Parameters.AddWithValue("@Total", total);

        insertCmd.ExecuteNonQuery();
    }

    ViewBag.Score = score;
    ViewBag.Total = total;

    return View("Result");
}

public IActionResult ViewResults()
{
    List<ResultModel> list = new List<ResultModel>();

    using (SqlConnection con = new SqlConnection(connectionString))
    {
        string query = "SELECT * FROM Result ORDER BY ExamDate DESC";

        SqlCommand cmd = new SqlCommand(query, con);
        con.Open();
        SqlDataReader dr = cmd.ExecuteReader();

        while (dr.Read())
        {
            list.Add(new ResultModel
            {
                Email = dr["Email"].ToString(),
                Score = Convert.ToInt32(dr["Score"]),
                Total = Convert.ToInt32(dr["Total"]),
                ExamDate = Convert.ToDateTime(dr["ExamDate"])
            });
        }
    }

    return View(list);
}

        // ================= LOGOUT =================

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}



        
