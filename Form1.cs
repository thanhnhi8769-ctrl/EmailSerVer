using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Net;
using System.Net.Mail;
using System.Reflection;
using System.Text;

namespace EmailServer;

public partial class Form1 : Form
{
    static readonly Color Bg = Color.FromArgb(10, 15, 31);
    static readonly Color Field = Color.FromArgb(15, 24, 48);
    static readonly Color Cyan = Color.FromArgb(0, 229, 255);
    static readonly Color CyanSoft = Color.FromArgb(125, 243, 255);
    static readonly Color Muted = Color.FromArgb(122, 139, 181);
    static readonly Color Ok = Color.FromArgb(0, 255, 160);
    static readonly Color Warn = Color.FromArgb(255, 193, 7);
    static readonly Color Err = Color.FromArgb(255, 82, 82);

    string attachPath = "";

    public Form1()
    {
        InitializeComponent();
        ApplyTheme();
    }

    void ApplyTheme()
    {
        DoubleBuffered = true;
        BackColor = Bg;
        ForeColor = CyanSoft;
        typeof(Panel).GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance)!
            .SetValue(pnlHeader, true);
        pnlHeader.Paint += PaintHeader;

        foreach (var l in new[] { label1, label2, label3, label4, label5 })
        {
            l.Font = new Font("Consolas", 10F, FontStyle.Bold);
            l.ForeColor = Cyan;
            l.BackColor = Color.Transparent;
        }

        foreach (var t in new[] { txtUser, txtPass, txtTo, txtSubject, txtBody })
        {
            t.BorderStyle = BorderStyle.None;
            t.BackColor = Field;
            t.ForeColor = Color.FromArgb(224, 247, 255);
            t.Font = new Font("Consolas", 11F);
            t.Enter += (_, _) => Invalidate();
            t.Leave += (_, _) => Invalidate();
        }

        btnFile.FlatStyle = FlatStyle.Flat;
        btnFile.BackColor = Bg;
        btnFile.ForeColor = Cyan;
        btnFile.Font = new Font("Consolas", 10F, FontStyle.Bold);
        btnFile.FlatAppearance.BorderColor = Cyan;
        btnFile.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 60, 80);
        btnFile.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 90, 115);
        btnFile.Cursor = Cursors.Hand;

        btnSend.FlatStyle = FlatStyle.Flat;
        btnSend.BackColor = Cyan;
        btnSend.ForeColor = Bg;
        btnSend.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnSend.FlatAppearance.BorderSize = 0;
        btnSend.FlatAppearance.MouseOverBackColor = CyanSoft;
        btnSend.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 170, 190);
        btnSend.Cursor = Cursors.Hand;

        lblFile.ForeColor = Muted;
        lblFile.BackColor = Color.Transparent;
        lblFile.Font = new Font("Consolas", 10F);

        lblStatus.Font = new Font("Consolas", 9.5F, FontStyle.Bold);
        lblStatus.BackColor = Color.Transparent;
        SetStatus("SẴN SÀNG  |  smtp.gmail.com:587  |  STARTTLS", Ok);
    }

    void SetStatus(string text, Color color)
    {
        lblStatus.ForeColor = color;
        lblStatus.Text = "●  " + text;
    }

    void PaintHeader(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        var r = pnlHeader.ClientRectangle;

        using (var br = new LinearGradientBrush(r, Color.FromArgb(8, 18, 48), Color.FromArgb(0, 98, 140), 20f))
            g.FillRectangle(br, r);

        using (var pen = new Pen(Color.FromArgb(80, 0, 229, 255), 1.5f))
        {
            g.DrawLines(pen, new[] { new Point(r.Width - 260, 62), new Point(r.Width - 210, 62), new Point(r.Width - 185, 36), new Point(r.Width - 90, 36), new Point(r.Width - 70, 16), new Point(r.Width, 16) });
            g.DrawLines(pen, new[] { new Point(r.Width - 300, 82), new Point(r.Width - 170, 82), new Point(r.Width - 150, 64), new Point(r.Width, 64) });
        }
        using (var node = new SolidBrush(Cyan))
        {
            foreach (var p in new[] { new Point(r.Width - 185, 36), new Point(r.Width - 70, 16), new Point(r.Width - 150, 64) })
                g.FillEllipse(node, p.X - 3, p.Y - 3, 6, 6);
        }

        var icon = new Rectangle(28, 28, 58, 40);
        using (var glow = new Pen(Color.FromArgb(60, 0, 229, 255), 8f)) g.DrawRectangle(glow, icon);
        using (var ip = new Pen(CyanSoft, 2.2f))
        {
            g.DrawRectangle(ip, icon);
            g.DrawLines(ip, new[] { new Point(icon.Left, icon.Top), new Point(icon.Left + icon.Width / 2, icon.Top + icon.Height / 2 + 4), new Point(icon.Right, icon.Top) });
        }

        using var tf = new Font("Segoe UI Semibold", 17F, FontStyle.Bold);
        using var sf = new Font("Consolas", 9F);
        g.DrawString("SECURE MAIL TERMINAL", tf, Brushes.White, 105, 20);
        using var sb = new SolidBrush(CyanSoft);
        g.DrawString("smtp.gmail.com:587  //  STARTTLS  //  TLS 1.3", sf, sb, 107, 58);

        using var line = new LinearGradientBrush(new Rectangle(0, r.Height - 3, r.Width, 3), Cyan, Color.FromArgb(160, 80, 255), 0f);
        g.FillRectangle(line, 0, r.Height - 3, r.Width, 3);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (var grid = new Pen(Color.FromArgb(18, 0, 229, 255), 1))
        {
            for (int x = 0; x < ClientSize.Width; x += 32) g.DrawLine(grid, x, 0, x, ClientSize.Height);
            for (int y = 0; y < ClientSize.Height; y += 32) g.DrawLine(grid, 0, y, ClientSize.Width, y);
        }

        foreach (var tb in new[] { txtUser, txtPass, txtTo, txtSubject, txtBody })
        {
            var rc = tb.Bounds;
            rc.Inflate(4, 4);
            bool focused = tb.Focused;
            if (focused)
            {
                using var halo = new Pen(Color.FromArgb(50, 0, 229, 255), 6f);
                g.DrawRectangle(halo, rc);
            }
            using var border = new Pen(focused ? Cyan : Color.FromArgb(90, 0, 229, 255), focused ? 2f : 1f);
            g.DrawRectangle(border, rc);
        }

        using var sep = new Pen(Color.FromArgb(70, 0, 229, 255), 1);
        g.DrawLine(sep, 30, lblStatus.Top - 12, ClientSize.Width - 30, lblStatus.Top - 12);
    }

    private void btnFile_Click(object sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog();
        if (dlg.ShowDialog() == DialogResult.OK)
        {
            attachPath = dlg.FileName;
            lblFile.Text = Path.GetFileName(attachPath);
            lblFile.ForeColor = CyanSoft;
        }
    }

    private async void btnSend_Click(object sender, EventArgs e)
    {
        string user = txtUser.Text.Trim();
        string pass = txtPass.Text.Replace(" ", "");
        string to = txtTo.Text.Trim();
        string subject = txtSubject.Text;
        string body = txtBody.Text;
        string file = attachPath;

        if (string.IsNullOrWhiteSpace(user))
        {
            SetStatus("THIẾU THÔNG TIN", Err);
            MessageBox.Show("Vui lòng nhập Gmail gửi!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(pass))
        {
            SetStatus("THIẾU THÔNG TIN", Err);
            MessageBox.Show("Vui lòng nhập App password!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(to))
        {
            SetStatus("THIẾU THÔNG TIN", Err);
            MessageBox.Show("Vui lòng nhập email người nhận!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            _ = new MailAddress(user);
        }
        catch (FormatException)
        {
            SetStatus("SAI ĐỊNH DẠNG", Err);
            MessageBox.Show("Gmail gửi không hợp lệ!", "Sai định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        try
        {
            _ = new MailAddress(to);
        }
        catch (FormatException)
        {
            SetStatus("SAI ĐỊNH DẠNG", Err);
            MessageBox.Show("Email người nhận không hợp lệ!", "Sai định dạng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnSend.Enabled = false;
        SetStatus("ĐANG GỬI...  kết nối smtp.gmail.com:587", Warn);
        try
        {
            await Task.Run(() =>
            {
                using var msg = new MailMessage
                {
                    From = new MailAddress(user),
                    Subject = subject,
                    SubjectEncoding = Encoding.UTF8,
                    Body = body,
                    BodyEncoding = Encoding.UTF8
                };
                msg.To.Add(to);
                if (File.Exists(file))
                    msg.Attachments.Add(new Attachment(file) { NameEncoding = Encoding.UTF8 });

                using var smtp = new SmtpClient("smtp.gmail.com", 587)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(user, pass)
                };
                smtp.Send(msg);
            });
            SetStatus("ĐÃ GỬI THÀNH CÔNG", Ok);
            MessageBox.Show("Đã gửi thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            SetStatus("GỬI THẤT BẠI", Err);
            string detail = ex.Message;
            for (var inner = ex.InnerException; inner != null; inner = inner.InnerException)
                detail += "\n- " + inner.Message;
            MessageBox.Show(detail, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnSend.Enabled = true;
        }
    }
}