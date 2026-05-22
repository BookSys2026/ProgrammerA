using Microsoft.Data.SqlClient;

namespace LibraryManagement;

public class ReturnForm : Form
{
    private TextBox txtBorrowId = new() { Location = new(120, 20), Width = 150 };
    private Button btnReturn = new() { Text = "还书", Location = new(280, 18), Width = 80 };

    public ReturnForm()
    {
        Text = "还书";
        Size = new(400, 120);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        Controls.Add(new Label { Text = "借阅记录ID：", Location = new(20, 23), AutoSize = true });
        Controls.Add(txtBorrowId);
        Controls.Add(btnReturn);

        btnReturn.Click += BtnReturn_Click;
        AcceptButton = btnReturn;
    }

    private void BtnReturn_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtBorrowId.Text.Trim(), out int borrowId))
        {
            MessageBox.Show("请输入有效的借阅记录ID", "提示");
            return;
        }

        // 查找借阅记录
        var dt = SqlHelper.Query(
            "SELECT BID, DueDate, ReturnDate FROM BorrowRecord WHERE BorrowID=@id AND UID=@uid",
            new SqlParameter("@id", borrowId),
            new SqlParameter("@uid", CurrentUser.UID));

        if (dt.Rows.Count == 0)
        {
            MessageBox.Show("未找到该借阅记录", "提示");
            return;
        }

        var row = dt.Rows[0];
        if (row["ReturnDate"] != DBNull.Value)
        {
            MessageBox.Show("该书已还过", "提示");
            return;
        }

        int bid = (int)row["BID"];
        DateTime dueDate = (DateTime)row["DueDate"];
        DateTime today = DateTime.Today;

        // 计算罚款
        int overdueDays = (int)Math.Ceiling((today - dueDate).TotalDays);
        decimal fine = overdueDays > 0 ? overdueDays * 0.1m : 0;

        // 更新借阅记录
        SqlHelper.Execute(
            "UPDATE BorrowRecord SET ReturnDate=@rd, FineAmount=@fine WHERE BorrowID=@id",
            new SqlParameter("@rd", today),
            new SqlParameter("@fine", fine),
            new SqlParameter("@id", borrowId));

        // 更新用户表
        SqlHelper.Execute(
            "UPDATE [User] SET BorrowedCount=BorrowedCount-1, Fine=Fine+@fine WHERE UID=@uid",
            new SqlParameter("@fine", fine),
            new SqlParameter("@uid", CurrentUser.UID));

        // 更新图书表
        SqlHelper.Execute("UPDATE Book SET AvailableCopies=AvailableCopies+1 WHERE BID=@bid",
            new SqlParameter("@bid", bid));

        CurrentUser.BorrowedCount--;
        CurrentUser.Fine += fine;

        string msg = fine > 0 ? $"还书成功！超期{overdueDays}天，产生罚款：¥{fine:F2}" : "还书成功！无罚款。";
        MessageBox.Show(msg, "提示");
        Close();
    }
}
