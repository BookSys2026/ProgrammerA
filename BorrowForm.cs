using Microsoft.Data.SqlClient;

namespace LibraryManagement;

public class BorrowForm : Form
{
    private TextBox txtBookId = new() { Location = new(100, 20), Width = 150 };
    private Button btnBorrow = new() { Text = "借书", Location = new(260, 18), Width = 80 };

    public BorrowForm()
    {
        Text = "借书";
        Size = new(380, 120);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        Controls.Add(new Label { Text = "图书ID：", Location = new(20, 23), AutoSize = true });
        Controls.Add(txtBookId);
        Controls.Add(btnBorrow);

        btnBorrow.Click += BtnBorrow_Click;
        AcceptButton = btnBorrow;
    }

    private void BtnBorrow_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtBookId.Text.Trim(), out int bid))
        {
            MessageBox.Show("请输入有效的图书ID", "提示");
            return;
        }

        // 检查罚款
        if (CurrentUser.Fine > 0)
        {
            MessageBox.Show("有未缴罚款，请先缴纳罚款", "提示");
            return;
        }

        // 检查借阅上限
        int maxBorrow = GetMaxBorrow();
        if (CurrentUser.BorrowedCount >= maxBorrow)
        {
            MessageBox.Show("借阅数量已达上限", "提示");
            return;
        }

        // 检查图书库存
        var dt = SqlHelper.Query("SELECT AvailableCopies FROM Book WHERE BID=@bid",
            new SqlParameter("@bid", bid));
        if (dt.Rows.Count == 0)
        {
            MessageBox.Show("图书不存在", "提示");
            return;
        }
        if ((int)dt.Rows[0]["AvailableCopies"] <= 0)
        {
            MessageBox.Show("图书库存不足", "提示");
            return;
        }

        // 执行借书
        var today = DateTime.Today;
        var dueDate = today.AddDays(90);

        SqlHelper.Execute(
            "INSERT INTO BorrowRecord(UID,BID,BorrowDate,DueDate) VALUES(@uid,@bid,@bd,@dd)",
            new SqlParameter("@uid", CurrentUser.UID),
            new SqlParameter("@bid", bid),
            new SqlParameter("@bd", today),
            new SqlParameter("@dd", dueDate));

        SqlHelper.Execute("UPDATE Book SET AvailableCopies=AvailableCopies-1 WHERE BID=@bid",
            new SqlParameter("@bid", bid));

        SqlHelper.Execute("UPDATE [User] SET BorrowedCount=BorrowedCount+1 WHERE UID=@uid",
            new SqlParameter("@uid", CurrentUser.UID));

        CurrentUser.BorrowedCount++;
        MessageBox.Show($"借书成功！应还日期：{dueDate:yyyy-MM-dd}", "提示");
        Close();
    }

    private int GetMaxBorrow()
    {
        if (CurrentUser.Role == "S") return 5;
        if (CurrentUser.Role == "T")
        {
            var dt = SqlHelper.Query("SELECT Title FROM [User] WHERE UID=@uid",
                new SqlParameter("@uid", CurrentUser.UID));
            if (dt.Rows.Count > 0)
            {
                string title = dt.Rows[0]["Title"]?.ToString() ?? "";
                if (title.Contains("教授") || title.Contains("副教授")) return 10;
                if (title.Contains("讲师")) return 8;
                if (title.Contains("助教")) return 6;
            }
        }
        return 5;
    }
}
