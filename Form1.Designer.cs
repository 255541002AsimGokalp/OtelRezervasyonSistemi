namespace OtelRezervasyonSistemi;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        btnOdalar = new DevExpress.XtraEditors.SimpleButton();
        btnMusteriler = new DevExpress.XtraEditors.SimpleButton();
        btnRezervasyonlar = new DevExpress.XtraEditors.SimpleButton();
        SuspendLayout();
        // 
        // btnOdalar
        // 
        btnOdalar.Location = new Point(160, 116);
        btnOdalar.Name = "btnOdalar";
        btnOdalar.Size = new Size(118, 36);
        btnOdalar.TabIndex = 0;
        btnOdalar.Text = "Oda Yönetimi";
        btnOdalar.Click += btnOdalar_Click;
        // 
        // btnMusteriler
        // 
        btnMusteriler.Location = new Point(185, 50);
        btnMusteriler.Name = "btnMusteriler";
        btnMusteriler.Size = new Size(118, 36);
        btnMusteriler.TabIndex = 1;
        btnMusteriler.Text = "Müşteri Yönetimi";
        // 
        // btnRezervasyonlar
        // 
        btnRezervasyonlar.Location = new Point(192, 249);
        btnRezervasyonlar.Name = "btnRezervasyonlar";
        btnRezervasyonlar.Size = new Size(118, 36);
        btnRezervasyonlar.TabIndex = 2;
        btnRezervasyonlar.Text = "Rezervasyon İşlemleri";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(btnRezervasyonlar);
        Controls.Add(btnMusteriler);
        Controls.Add(btnOdalar);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Otel Rezervasyon Sistemi";
        ResumeLayout(false);
    }

    #endregion

    private DevExpress.XtraEditors.SimpleButton simpleButton1;
    private DevExpress.XtraEditors.SimpleButton simpleButton2;
    private DevExpress.XtraEditors.SimpleButton simpleButton3;
    private DevExpress.XtraEditors.SimpleButton btnOdalar;
    private DevExpress.XtraEditors.SimpleButton btnMusteriler;
    private DevExpress.XtraEditors.SimpleButton btnRezervasyonlar;
}
