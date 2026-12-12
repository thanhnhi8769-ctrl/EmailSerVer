namespace EmailServer;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pnlHeader = new Panel();
        label1 = new Label();
        label2 = new Label();
        label3 = new Label();
        label4 = new Label();
        label5 = new Label();
        txtUser = new TextBox();
        txtPass = new TextBox();
        txtTo = new TextBox();
        txtSubject = new TextBox();
        txtBody = new TextBox();
        btnFile = new Button();
        lblFile = new Label();
        btnSend = new Button();
        lblStatus = new Label();
        SuspendLayout();
        // pnlHeader
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(640, 92);
        // labels
        label1.AutoSize = true; label1.Location = new Point(30, 125); label1.Name = "label1"; label1.Text = "> GMAIL";
        label2.AutoSize = true; label2.Location = new Point(30, 175); label2.Name = "label2"; label2.Text = "> APP PASSWORD";
        label3.AutoSize = true; label3.Location = new Point(30, 225); label3.Name = "label3"; label3.Text = "> NGƯỜI NHẬN";
        label4.AutoSize = true; label4.Location = new Point(30, 275); label4.Name = "label4"; label4.Text = "> TIÊU ĐỀ";
        label5.AutoSize = true; label5.Location = new Point(30, 325); label5.Name = "label5"; label5.Text = "> NỘI DUNG";
        // textboxes
        txtUser.Location = new Point(190, 122); txtUser.Name = "txtUser"; txtUser.Size = new Size(415, 27);
        txtPass.Location = new Point(190, 172); txtPass.Name = "txtPass"; txtPass.Size = new Size(415, 27); txtPass.UseSystemPasswordChar = true;
        txtTo.Location = new Point(190, 222); txtTo.Name = "txtTo"; txtTo.Size = new Size(415, 27);
        txtSubject.Location = new Point(190, 272); txtSubject.Name = "txtSubject"; txtSubject.Size = new Size(415, 27);
        txtBody.Location = new Point(190, 322); txtBody.Multiline = true; txtBody.Name = "txtBody";
        txtBody.ScrollBars = ScrollBars.Vertical; txtBody.Size = new Size(415, 130);
        // btnFile
        btnFile.Location = new Point(30, 480);
        btnFile.Name = "btnFile";
        btnFile.Size = new Size(190, 36);
        btnFile.Text = "+ Chọn tệp đính kèm";
        btnFile.Click += btnFile_Click;
        // lblFile
        lblFile.AutoSize = true;
        lblFile.Location = new Point(235, 488);
        lblFile.Name = "lblFile";
        lblFile.Text = "Chưa chọn tệp";
        // btnSend
        btnSend.Location = new Point(190, 530);
        btnSend.Name = "btnSend";
        btnSend.Size = new Size(200, 46);
        btnSend.Text = "GỬI  ▶";
        btnSend.Click += btnSend_Click;
        // lblStatus
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(30, 600);
        lblStatus.Name = "lblStatus";
        lblStatus.Text = "SẴN SÀNG";
        // Form1
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(640, 635);
        Controls.Add(pnlHeader);
        Controls.Add(label1);
        Controls.Add(label2);
        Controls.Add(label3);
        Controls.Add(label4);
        Controls.Add(label5);
        Controls.Add(txtUser);
        Controls.Add(txtPass);
        Controls.Add(txtTo);
        Controls.Add(txtSubject);
        Controls.Add(txtBody);
        Controls.Add(btnFile);
        Controls.Add(lblFile);
        Controls.Add(btnSend);
        Controls.Add(lblStatus);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Secure Mail Terminal";
        ResumeLayout(false);
        PerformLayout();
    }

    private Panel pnlHeader;
    private Label label1;
    private Label label2;
    private Label label3;
    private Label label4;
    private Label label5;
    private TextBox txtUser;
    private TextBox txtPass;
    private TextBox txtTo;
    private TextBox txtSubject;
    private TextBox txtBody;
    private Button btnFile;
    private Label lblFile;
    private Button btnSend;
    private Label lblStatus;
}