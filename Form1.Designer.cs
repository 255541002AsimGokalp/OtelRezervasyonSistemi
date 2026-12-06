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
        lblToplamOda = new DevExpress.XtraEditors.LabelControl();
        lblMusaitOda = new DevExpress.XtraEditors.LabelControl();
        lblMusteriSayisi = new DevExpress.XtraEditors.LabelControl();
        lblToplamGelir = new DevExpress.XtraEditors.LabelControl();
        SuspendLayout();
        // 
        // btnOdalar
        // 
        btnOdalar.Location = new Point(328, 162);
        btnOdalar.Name = "btnOdalar";
        btnOdalar.Size = new Size(171, 36);
        btnOdalar.TabIndex = 0;
        btnOdalar.Text = "Oda Yönetimi";
        btnOdalar.Click += btnOdalar_Click;
        // 
        // btnMusteriler
        // 
        btnMusteriler.Location = new Point(328, 58);
        btnMusteriler.Name = "btnMusteriler";
        btnMusteriler.Size = new Size(171, 36);
        btnMusteriler.TabIndex = 1;
        btnMusteriler.Text = "Müşteri Yönetimi";
        // 
        // btnRezervasyonlar
        // 
        btnRezervasyonlar.Location = new Point(328, 264);
        btnRezervasyonlar.Name = "btnRezervasyonlar";
        btnRezervasyonlar.Size = new Size(171, 36);
        btnRezervasyonlar.TabIndex = 2;
        btnRezervasyonlar.Text = "Rezervasyon İşlemleri";
        // 
        // lblToplamOda
        // 
        lblToplamOda.Location = new Point(66, 58);
        lblToplamOda.Name = "lblToplamOda";
        lblToplamOda.Size = new Size(75, 16);
        lblToplamOda.TabIndex = 3;
        lblToplamOda.Text = "labelControl1";
        // 
        // lblMusaitOda
        // 
        lblMusaitOda.Location = new Point(66, 114);
        lblMusaitOda.Name = "lblMusaitOda";
        lblMusaitOda.Size = new Size(75, 16);
        lblMusaitOda.TabIndex = 4;
        lblMusaitOda.Text = "labelControl2";
        // 
        // lblMusteriSayisi
        // 
        lblMusteriSayisi.Location = new Point(66, 172);
        lblMusteriSayisi.Name = "lblMusteriSayisi";
        lblMusteriSayisi.Size = new Size(75, 16);
        lblMusteriSayisi.TabIndex = 5;
        lblMusteriSayisi.Text = "labelControl3";
        // 
        // lblToplamGelir
        // 
        lblToplamGelir.Location = new Point(66, 225);
        lblToplamGelir.Name = "lblToplamGelir";
        lblToplamGelir.Size = new Size(75, 16);
        lblToplamGelir.TabIndex = 6;
        lblToplamGelir.Text = "labelControl4";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(lblToplamGelir);
        Controls.Add(lblMusteriSayisi);
        Controls.Add(lblMusaitOda);
        Controls.Add(lblToplamOda);
        Controls.Add(btnRezervasyonlar);
        Controls.Add(btnMusteriler);
        Controls.Add(btnOdalar);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Otel Rezervasyon Sistemi";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private DevExpress.XtraEditors.SimpleButton simpleButton1;
    private DevExpress.XtraEditors.SimpleButton simpleButton2;
    private DevExpress.XtraEditors.SimpleButton simpleButton3;
    private DevExpress.XtraEditors.SimpleButton btnOdalar;
    private DevExpress.XtraEditors.SimpleButton btnMusteriler;
    private DevExpress.XtraEditors.SimpleButton btnRezervasyonlar;
    private DevExpress.XtraEditors.LabelControl lblToplamOda;
    private DevExpress.XtraEditors.LabelControl lblMusaitOda;
    private DevExpress.XtraEditors.LabelControl lblMusteriSayisi;
    private DevExpress.XtraEditors.LabelControl lblToplamGelir;
}
