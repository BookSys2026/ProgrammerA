using Microsoft.Data.SqlClient;

namespace LibraryManagement;

public class LoginForm : Form
{
    private TextBox txtUsername = new() { Location = new(120, 30), Width = 200 };
    private TextBox txtPassword = new() { Location = new(120, 70), Width = 200, PasswordChar = '*' };
    private Button btnLogin = new() { Text = "登录", Location = new(120, 120), Width = 200 };

    public LoginForm()
    {
        Text = "图书管理系统 - 登录";
        Size = new(460, 220);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        Controls.Add(new Label { Text = "用户名：", Location = new(50, 33), AutoSize = true });
        Controls.Add(new Label { Text = "密  码：", Location = new(50, 73), AutoSize = true });
        Controls.Add(txtUsername);
        Controls.Add(txtPassword);
        Controls.Add(btnLogin);

        btnLogin.Click += BtnLogin_Click;
        AcceptButton = btnLogin;
    }

    private void BtnLogin_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
        {
            MessageBox.Show("请输入用户名和密码", "提示");
            return;
        }

        var dt = SqlHelper.Query(
            "SELECT UID, Name, Role, BorrowedCount, Fine, Locked FROM [User] WHERE UserName=@u AND Password=@p",
            new SqlParameter("@u", txtUsername.Text.Trim()),
            new SqlParameter("@p", txtPassword.Text));

        if (dt.Rows.Count == 0)
        {
            MessageBox.Show("用户名或密码错误", "提示");
            return;
        }

        var row = dt.Rows[0];
        CurrentUser.UID = (int)row["UID"];
        CurrentUser.Name = row["Name"].ToString()!;
        CurrentUser.Role = row["Role"].ToString()!;
        CurrentUser.BorrowedCount = (int)row["BorrowedCount"];
        CurrentUser.Fine = (decimal)row["Fine"];
        CurrentUser.Locked = (bool)row["Locked"];
        CurrentUser.UserName = txtUsername.Text.Trim();

        Hide();
        new MainForm().ShowDialog();
        Close();
    }
}

public static class CurrentUser
{
    public static int UID { get; set; }
    public static string UserName { get; set; } = "";
    public static string Name { get; set; } = "";
    public static string Role { get; set; } = "";
    public static int BorrowedCount { get; set; }
    public static decimal Fine { get; set; }
    public static bool Locked { get; set; }
}
