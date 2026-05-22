using Microsoft.Data.SqlClient;

namespace LibraryManagement;

public class ChangePasswordForm : Form
{
    private TextBox txtOld = new() { Location = new(120, 20), Width = 200, PasswordChar = '*' };
    private TextBox txtNew = new() { Location = new(120, 60), Width = 200, PasswordChar = '*' };
    private TextBox txtConfirm = new() { Location = new(120, 100), Width = 200, PasswordChar = '*' };
    private Button btnOk = new() { Text = "确认修改", Location = new(120, 145), Width = 200 };

    public ChangePasswordForm()
    {
        Text = "修改密码";
        Size = new(370, 230);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        Controls.Add(new Label { Text = "原密码：", Location = new(40, 23), AutoSize = true });
        Controls.Add(new Label { Text = "新密码：", Location = new(40, 63), AutoSize = true });
        Controls.Add(new Label { Text = "确认密码：", Location = new(28, 103), AutoSize = true });
        Controls.Add(txtOld);
        Controls.Add(txtNew);
        Controls.Add(txtConfirm);
        Controls.Add(btnOk);

        btnOk.Click += BtnOk_Click;
        AcceptButton = btnOk;
    }

    private void BtnOk_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtOld.Text) || string.IsNullOrWhiteSpace(txtNew.Text))
        {
            MessageBox.Show("请填写完整", "提示");
            return;
        }
        if (txtNew.Text != txtConfirm.Text)
        {
            MessageBox.Show("两次输入的新密码不一致", "提示");
            return;
        }

        // 验证原密码
        var dt = SqlHelper.Query("SELECT 1 FROM [User] WHERE UID=@uid AND Password=@pwd",
            new SqlParameter("@uid", CurrentUser.UID),
            new SqlParameter("@pwd", txtOld.Text));

        if (dt.Rows.Count == 0)
        {
            MessageBox.Show("原密码错误", "提示");
            return;
        }

        SqlHelper.Execute("UPDATE [User] SET Password=@pwd WHERE UID=@uid",
            new SqlParameter("@pwd", txtNew.Text),
            new SqlParameter("@uid", CurrentUser.UID));

        MessageBox.Show("密码修改成功", "提示");
        Close();
    }
}
