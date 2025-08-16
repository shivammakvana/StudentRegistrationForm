using MySql.Data.MySqlClient;
using System;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentRegForm
{
    public partial class Default : Page
    {
        string cs = System.Configuration.ConfigurationManager.ConnectionStrings["conString"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();
                MySqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string insertStudent = @"INSERT INTO students 
                        (student_id, first_name, last_name, gender, dob, course_name, address)
                        VALUES (@student_id, @first_name, @last_name, @gender, @dob, @course_name, @address)";
                    MySqlCommand cmd1 = new MySqlCommand(insertStudent, conn, transaction);
                    cmd1.Parameters.AddWithValue("@student_id", txtStudentID.Text.Trim());
                    cmd1.Parameters.AddWithValue("@first_name", txtFirstName.Text.Trim());
                    cmd1.Parameters.AddWithValue("@last_name", txtLastName.Text.Trim());
                    cmd1.Parameters.AddWithValue("@gender", rblGender.SelectedValue);
                    cmd1.Parameters.AddWithValue("@dob", txtDOB.Text);
                    cmd1.Parameters.AddWithValue("@course_name", ddlCourses.SelectedItem.Text);
                    cmd1.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                    cmd1.ExecuteNonQuery();

                    string insertContact = @"INSERT INTO std_contacts 
                        (student_id, father_name, mother_name, phone, email, emergency_contact)
                        VALUES (@student_id, @father_name, @mother_name, @phone, @email, @emergency_contact)";
                    MySqlCommand cmd2 = new MySqlCommand(insertContact, conn, transaction);
                    cmd2.Parameters.AddWithValue("@student_id", txtStudentID.Text.Trim());
                    cmd2.Parameters.AddWithValue("@father_name", txtFatherName.Text.Trim());
                    cmd2.Parameters.AddWithValue("@mother_name", txtMotherName.Text.Trim());
                    cmd2.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                    cmd2.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd2.Parameters.AddWithValue("@emergency_contact", txtEmergencyContact.Text.Trim());
                    cmd2.ExecuteNonQuery();

                    transaction.Commit();
                    lblMessage.Text = "Student registered successfully.";
                    lblMessage.CssClass = "success";

                    ClearFields();
                    BindGrid();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    lblMessage.Text = "Registration failed: " + ex.Message;
                    lblMessage.CssClass = "error";
                }
            }
        }

        private void BindGrid()
        {
            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                string query = @"SELECT s.student_id, CONCAT(s.first_name, ' ', s.last_name) AS full_name, s.gender, s.dob, 
                                c.father_name, c.mother_name, c.phone, s.course_name, 
                                c.email, c.emergency_contact, s.address 
                                FROM students s
                                JOIN std_contacts c ON s.student_id = c.student_id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                System.Data.DataTable dt = new System.Data.DataTable();
                da.Fill(dt);
                gvStudents.DataSource = dt;
                gvStudents.DataBind();
            }
        }
        protected void gvStudents_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditStudent")
            {
                string studentId = e.CommandArgument.ToString();

                using (MySqlConnection conn = new MySqlConnection(cs))
                {
                    string query = @"SELECT s.student_id, s.first_name, s.last_name, s.gender, s.dob, s.course_name, s.address,
                             c.father_name, c.mother_name, c.phone, c.email, c.emergency_contact
                             FROM students s
                             JOIN std_contacts c ON s.student_id = c.student_id
                             WHERE s.student_id = @student_id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@student_id", studentId);

                    conn.Open();
                    MySqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        txtStudentID.Text = reader["student_id"].ToString();
                        txtFirstName.Text = reader["first_name"].ToString();
                        txtLastName.Text = reader["last_name"].ToString();
                        rblGender.SelectedValue = reader["gender"].ToString();
                        txtDOB.Text = Convert.ToDateTime(reader["dob"]).ToString("yyyy-MM-dd");
                        ddlCourses.SelectedValue = reader["course_name"].ToString();
                        txtAddress.Text = reader["address"].ToString();
                        txtFatherName.Text = reader["father_name"].ToString();
                        txtMotherName.Text = reader["mother_name"].ToString();
                        txtPhone.Text = reader["phone"].ToString();
                        txtEmail.Text = reader["email"].ToString();
                        txtEmergencyContact.Text = reader["emergency_contact"].ToString();
                       
                        txtStudentID.Enabled = false;
                        btnRegister.Visible = false;

                        lblMessage.Text = "Update the student details below.";
                        lblMessage.CssClass = "success";
                    }
                }
            }
        }


        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string studentId = txtStudentID.Text.Trim();

            if (string.IsNullOrEmpty(studentId))
            {
                lblMessage.Text = "Please enter a Student ID to update.";
                lblMessage.CssClass = "error";
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();
                MySqlTransaction trans = conn.BeginTransaction();

                try
                {
                    string updateStudent = @"UPDATE students SET 
                                        first_name = @first_name,
                                        last_name = @last_name,
                                        gender = @gender,
                                        dob = @dob,
                                        course_name = @course_name,
                                        address = @address
                                        WHERE student_id = @student_id";

                    MySqlCommand cmd1 = new MySqlCommand(updateStudent, conn, trans);
                    cmd1.Parameters.AddWithValue("@first_name", txtFirstName.Text.Trim());
                    cmd1.Parameters.AddWithValue("@last_name", txtLastName.Text.Trim());
                    cmd1.Parameters.AddWithValue("@gender", rblGender.SelectedValue);
                    cmd1.Parameters.AddWithValue("@dob", txtDOB.Text);
                    cmd1.Parameters.AddWithValue("@course_name", ddlCourses.SelectedItem.Text);
                    cmd1.Parameters.AddWithValue("@address", txtAddress.Text.Trim());
                    cmd1.Parameters.AddWithValue("@student_id", studentId);
                    cmd1.ExecuteNonQuery();

                    string updateContact = @"UPDATE std_contacts SET 
                                        father_name = @father_name,
                                        mother_name = @mother_name,
                                        phone = @phone,
                                        email = @email,
                                        emergency_contact = @emergency_contact
                                        WHERE student_id = @student_id";

                    MySqlCommand cmd2 = new MySqlCommand(updateContact, conn, trans);
                    cmd2.Parameters.AddWithValue("@father_name", txtFatherName.Text.Trim());
                    cmd2.Parameters.AddWithValue("@mother_name", txtMotherName.Text.Trim());
                    cmd2.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                    cmd2.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                    cmd2.Parameters.AddWithValue("@emergency_contact", txtEmergencyContact.Text.Trim());
                    cmd2.Parameters.AddWithValue("@student_id", studentId);
                    cmd2.ExecuteNonQuery();

                    trans.Commit();

                    lblMessage.Text = "Student updated successfully.";
                    lblMessage.CssClass = "success";

                    ClearFields();
                    BindGrid();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    lblMessage.Text = "Update failed: " + ex.Message;
                    lblMessage.CssClass = "error";
                }
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            string studentId = txtStudentID.Text.Trim();

            if (string.IsNullOrEmpty(studentId))
            {
                lblMessage.Text = "Please enter a Student ID to delete.";
                lblMessage.CssClass = "error";
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(cs))
            {
                conn.Open();
                MySqlTransaction trans = conn.BeginTransaction();

                try
                {
                    string deleteContact = "DELETE FROM std_contacts WHERE student_id = @student_id";
                    MySqlCommand cmd1 = new MySqlCommand(deleteContact, conn, trans);
                    cmd1.Parameters.AddWithValue("@student_id", studentId);
                    cmd1.ExecuteNonQuery();

                    string deleteStudent = "DELETE FROM students WHERE student_id = @student_id";
                    MySqlCommand cmd2 = new MySqlCommand(deleteStudent, conn, trans);
                    cmd2.Parameters.AddWithValue("@student_id", studentId);
                    int rowsAffected = cmd2.ExecuteNonQuery();

                    trans.Commit();

                    if (rowsAffected > 0)
                    {
                        lblMessage.Text = "Student deleted successfully.";
                        lblMessage.CssClass = "success";
                    }
                    else
                    {
                        lblMessage.Text = "Student ID not found.";
                        lblMessage.CssClass = "error";
                    }

                    ClearFields();
                    BindGrid();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    lblMessage.Text = "Deletion failed: " + ex.Message;
                    lblMessage.CssClass = "error";
                }
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
            btnRegister.Visible = true;
            lblMessage.Text = "Form cleared.";
            lblMessage.CssClass = "success";
        }

        private void ClearFields()
        {
            txtStudentID.Text = "";
            txtStudentID.Enabled = true; 

            txtFirstName.Text = "";
            txtLastName.Text = "";
            rblGender.ClearSelection();
            txtDOB.Text = "";
            ddlCourses.SelectedIndex = 0;
            txtAddress.Text = "";
            txtFatherName.Text = "";
            txtMotherName.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtEmergencyContact.Text = "";
        }


    }
}
