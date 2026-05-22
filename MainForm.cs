namespace LibraryManagement;

public class MainForm : Form
{
    private Label lblInfo = new() { Dock = DockStyle.Top, Height = 40, TextAlign = ContentAlignment.MiddleLeft, Padding = new(10, 0, 0, 0) };
    private FlowLayoutPanel panel = new() { Dock = DockStyle.Fill, Padding = new(20), FlowDirection = FlowDirection.LeftToRight };

    public MainForm()
    {
        Text = "图书管理系统 - 主界面";
        Size = new(600, 350);
        StartPosition = FormStartPosition.CenterScreen;

        lblInfo.Text = $"欢迎，{CurrentUser.Name}（{GetRoleName()}）| 已借：{CurrentUser.BorrowedCount} | 罚款：¥{CurrentUser.Fine:F2}";
        Controls.Add(panel);
        Controls.Add(lblInfo);

        AddButton("借书", () => new BorrowForm().ShowDialog());
        AddButton("还书", () => new ReturnForm().ShowDialog());
        AddButton("缴纳罚款", () => new PayFineForm().ShowDialog());
        AddButton("修改密码", () => new ChangePasswordForm().ShowDialog());

        FormClosed += (_, _) => Application.Exit();
    }

    private void AddButton(string text, Action action)
    {
        var btn = new Button { Text = text, Width = 120, Height = 60 };
        btn.Click += (_, _) => { action(); RefreshInfo(); };
        panel.Controls.Add(btn);
    }

    private void RefreshInfo()
    {
        // 重新查询用户信息
        var dt = SqlHelper.Query("SELECT BorrowedCount, Fine FROM [User] WHERE UID=@uid",
            new Microsoft.Data.SqlClient.SqlParameter("@uid", CurrentUser.UID));
        if (dt.Rows.Count > 0)
        {
            CurrentUser.BorrowedCount = (int)dt.Rows[0]["BorrowedCount"];
            CurrentUser.Fine = (decimal)dt.Rows[0]["Fine"];
        }
        lblInfo.Text = $"欢迎，{CurrentUser.Name}（{GetRoleName()}）| 已借：{CurrentUser.BorrowedCount} | 罚款：¥{CurrentUser.Fine:F2}";
    }

    private string GetRoleName() => CurrentUser.Role switch
    {
        "S" => "学生",
        "T" => "教师",
        "A" => "管理员",
        _ => "未知"
    };
}
