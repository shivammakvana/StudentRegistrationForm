<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="StudentRegForm.Default" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Student Registration</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f2f2f2;
            margin: 0;
            padding: 0;
        }

        h2 {
            text-align: center;
            margin: 30px 0 20px;
            color: #333;
        }

        .wrapper {
            max-width: 800px;
            margin: auto;
            padding: 25px;
            background-color: #ffffff;
            border-radius: 8px;
            box-shadow: 0 0 15px rgba(0, 0, 0, 0.1);
        }

        .form-group {
            display: flex;
            margin-bottom: 15px;
            align-items: center;
        }

        label {
            width: 180px;
            font-weight: bold;
            color: #333;
        }

        input[type="text"],
        input[type="email"],
        input[type="date"],
        select,
        textarea {
            flex: 1;
            padding: 8px;
            font-size: 14px;
            border: 1px solid #ccc;
            border-radius: 4px;
        }

        input[type="radio"] {
            margin: 0 5px 0 0;
        }

        .radio-group {
            display: flex;
            gap: 10px;
            align-items: center;
        }

        .btn {
            margin-top: 20px;
            padding: 10px 25px;
            background-color: #007bff;
            color: #fff;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            font-size: 15px;
        }

        .btn:hover {
            background-color: #0056b3;
        }

        .success {
            color: green;
            margin-top: 15px;
        }

        .error {
            color: red;
        }

        .grid-container {
            width: 100%;
            margin: 40px auto;
            padding: 20px;
        }

        .grid-container table {
            width: 100%;
            border-collapse: collapse;
        }

        .grid-container th,
        .grid-container td {
            border: 1px solid #ccc;
            padding: 10px;
            text-align: left;
        }

        .grid-container th {
            background-color: #f2f2f2;
            font-weight: bold;
        }

    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="wrapper">
            <h2>Student Registration Form</h2>

            <div class="form-group">
                <label>Student ID:</label>
                <asp:TextBox ID="txtStudentID" runat="server" />
                <asp:RequiredFieldValidator ID="rfvStudentID" runat="server" ControlToValidate="txtStudentID" ErrorMessage="Student ID is required." CssClass="error" Display="Dynamic" />
            </div>

            <div class="form-group">
                <label>First Name:</label>
                <asp:TextBox ID="txtFirstName" runat="server" />
                <asp:RequiredFieldValidator ID="rfvFirstName" runat="server" ControlToValidate="txtFirstName" ErrorMessage="First name is required." CssClass="error" Display="Dynamic" />
            </div>

            <div class="form-group">
                <label>Last Name:</label>
                <asp:TextBox ID="txtLastName" runat="server" />
            </div>

            <div class="form-group">
                <label>Gender:</label>
                <asp:RadioButtonList ID="rblGender" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Text="Male" Value="Male" />
                    <asp:ListItem Text="Female" Value="Female" />
                </asp:RadioButtonList>
                <asp:RequiredFieldValidator ID="rfvGender" runat="server" ControlToValidate="rblGender" InitialValue="" ErrorMessage="Select gender." CssClass="error" Display="Dynamic" />
            </div>

            <div class="form-group">
                <label>Father's Name:</label>
                <asp:TextBox ID="txtFatherName" runat="server" />
            </div>

            <div class="form-group">
                <label>Mother's Name:</label>
                <asp:TextBox ID="txtMotherName" runat="server" />
            </div>

            <div class="form-group">
                <label>Date of Birth:</label>
                <asp:TextBox ID="txtDOB" runat="server" TextMode="Date" />
                <asp:RequiredFieldValidator ID="rfvDOB" runat="server" ControlToValidate="txtDOB" ErrorMessage="Date of Birth is required." CssClass="error" Display="Dynamic" />
            </div>

            <div class="form-group">
                <label>Phone:</label>
                <asp:TextBox ID="txtPhone" runat="server" />
                <asp:RegularExpressionValidator ID="revPhone" runat="server" ControlToValidate="txtPhone" ValidationExpression="^\d{10}$" ErrorMessage="Enter a valid 10-digit phone number." CssClass="error" Display="Dynamic" />
            </div>

            <div class="form-group">
                <label>Email:</label>
                <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" />
                <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" ValidationExpression="\w+@\w+\.\w+" ErrorMessage="Enter a valid email address." CssClass="error" Display="Dynamic" />
            </div>

            <div class="form-group">
                <label>Emergency contact:</label>
                <asp:TextBox ID="txtEmergencyContact" runat="server" />
            </div>

            <div class="form-group">
                <label>Course:</label>
                <asp:DropDownList ID="ddlCourses" runat="server">
                    <asp:ListItem Text="--Select Course--" Value="" />
                    <asp:ListItem Text="BCA" Value="BCA" />
                    <asp:ListItem Text="MCA" Value="MCA" />
                    <asp:ListItem Text="BBA" Value="BBA" />
                    <asp:ListItem Text="MBA" Value="MBA" />
                </asp:DropDownList>

            </div>

            <div class="form-group">
                <label>Address:</label>
                <asp:TextBox ID="txtAddress" runat="server" />
            </div>

            <div class="form-group">
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Button ID="btnRegister" runat="server" Text="Register" OnClick="btnRegister_Click" 
                 Style="background-color: #28a745; color: white; padding: 10px 25px; border: none; border-radius: 4px; font-size: 15px;" />
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Button ID="btnUpdate" runat="server" Text="Update" OnClick="btnUpdate_Click"
                 OnClientClick="return confirm('Are you sure you want to update this student?');"
                 Style="background-color: #ffc107; color: #212529; padding: 10px 25px; border: none; border-radius: 4px; font-size: 15px;" />
             &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Button ID="btnDelete" runat="server" Text="Delete" OnClick="btnDelete_Click"
                OnClientClick="return confirm('Are you sure you want to delete this student?');"
                Style="background-color: #dc3545; color: white; padding: 10px 25px; border: none; border-radius: 4px; font-size: 15px;" />
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                 <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click"
                 Style="background-color: white; color: black; border: 1px solid #ccc; padding: 10px 25px; border-radius: 4px; font-size: 15px;" />
            </div>
            <div class="form-group">
             </div>
                 <asp:Label ID="lblMessage" runat="server" CssClass="success" />
             </div>

        <div class="grid-container">
           <asp:GridView ID="gvStudents" runat="server" AutoGenerateColumns="false" HeaderStyle-BackColor="#007bff" OnRowCommand="gvStudents_RowCommand">
            <Columns>
           <asp:TemplateField> <ItemTemplate>
               <asp:Button ID="btnEdit" runat="server" Text="Edit" CommandName="EditStudent" CausesValidation ="false"
                CommandArgument='<%# Eval("student_id") %>' CssClass="btn" />   
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="student_id" HeaderText="Student ID" />
                <asp:BoundField DataField="full_name" HeaderText="Full Name" />
                <asp:BoundField DataField="gender" HeaderText="Gender" />
                <asp:BoundField DataField="dob" HeaderText="DOB" DataFormatString="{0:yyyy-MM-dd}" />
                <asp:BoundField DataField="father_name" HeaderText="Father's Name" />
                <asp:BoundField DataField="mother_name" HeaderText="Mother's Name" />
                <asp:BoundField DataField="course_name" HeaderText="Course" />
                <asp:BoundField DataField="phone" HeaderText="Phone" />
                <asp:BoundField DataField="email" HeaderText="Email" />
                <asp:BoundField DataField="emergency_contact" HeaderText="Emergency Contact" />
                <asp:BoundField DataField="address" HeaderText="Address" />
             </Columns>
             </asp:GridView>
        </div>
    </form>
</body>
</html>
