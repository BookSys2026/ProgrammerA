using Microsoft.Data.SqlClient;

namespace LibraryManagement;

public class PayFineForm : Form
{
    private Label lblFine = new() { Location = new(20, 20), AutoSize = true };
    private Button btnPay = new() { Text = "缴纳全部罚款", Location = new(20, 60), Width = 150 };

    public PayFineForm()
    {
        Text = "缴纳罚款";
        Size = new(300, 150);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        lblFine.Text = $"当前罚款金额：¥{CurrentUser.Fine:F2}";
        Controls.Add(lblFine);
        Controls.Add(btnPay);

        btnPay.Enabled = CurrentUser.Fine > 0;
        btnPay.Click += BtnPay_Click;
    }

    private void BtnPay_Click(object? sender, EventArgs e)
    {
        SqlHelper.Execute("UPDATE [User] SET Fine=0 WHERE UID=@uid",
            new SqlParameter("@uid", CurrentUser.UID));

        CurrentUser.Fine = 0;
        MessageBox.Show("缴纳成功，罚款已清零", "提示");
        Close();
    }
}
