namespace OtelRezervasyonSistemi.Forms
{
    partial class MusteriForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gridMusteriler = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            txtAdSoyad = new DevExpress.XtraEditors.TextEdit();
            txtTelefon = new DevExpress.XtraEditors.TextEdit();
            txtTcKimlikNo = new DevExpress.XtraEditors.TextEdit();
            btnEkle = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)gridMusteriler).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtAdSoyad.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtTcKimlikNo.Properties).BeginInit();
            SuspendLayout();
            // 
            // gridMusteriler
            // 
            gridMusteriler.Location = new Point(208, 82);
            gridMusteriler.MainView = gridView1;
            gridMusteriler.Name = "gridMusteriler";
            gridMusteriler.Size = new Size(500, 250);
            gridMusteriler.TabIndex = 0;
            gridMusteriler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.GridControl = gridMusteriler;
            gridView1.Name = "gridView1";
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.Location = new Point(23, 96);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(156, 22);
            txtAdSoyad.TabIndex = 1;
            // 
            // txtTelefon
            // 
            txtTelefon.Location = new Point(23, 184);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(156, 22);
            txtTelefon.TabIndex = 2;
            // 
            // txtTcKimlikNo
            // 
            txtTcKimlikNo.Location = new Point(23, 276);
            txtTcKimlikNo.Name = "txtTcKimlikNo";
            txtTcKimlikNo.Size = new Size(156, 22);
            txtTcKimlikNo.TabIndex = 3;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(165, 384);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(118, 36);
            btnEkle.TabIndex = 4;
            btnEkle.Text = "Müşteri Ekle";
            // 
            // btnSil
            // 
            btnSil.Location = new Point(393, 384);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(118, 36);
            btnSil.TabIndex = 5;
            btnSil.Text = "Seçili Müşteriyi Sil";
            // 
            // labelControl1
            // 
            labelControl1.Location = new Point(65, 74);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new Size(59, 16);
            labelControl1.TabIndex = 6;
            labelControl1.Text = "Ad Soyad:";
            // 
            // labelControl2
            // 
            labelControl2.Location = new Point(65, 162);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new Size(48, 16);
            labelControl2.TabIndex = 7;
            labelControl2.Text = "Telefon:";
            // 
            // labelControl3
            // 
            labelControl3.Location = new Point(65, 254);
            labelControl3.Name = "labelControl3";
            labelControl3.Size = new Size(77, 16);
            labelControl3.TabIndex = 8;
            labelControl3.Text = "TC Kimlik No:";
            // 
            // MusteriForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelControl3);
            Controls.Add(labelControl2);
            Controls.Add(labelControl1);
            Controls.Add(btnSil);
            Controls.Add(btnEkle);
            Controls.Add(txtTcKimlikNo);
            Controls.Add(txtTelefon);
            Controls.Add(txtAdSoyad);
            Controls.Add(gridMusteriler);
            Name = "MusteriForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Müşteri Yönetimi";
            ((System.ComponentModel.ISupportInitialize)gridMusteriler).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtAdSoyad.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtTelefon.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtTcKimlikNo.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.TextEdit textEdit1;
        private DevExpress.XtraEditors.TextEdit textEdit2;
        private DevExpress.XtraGrid.GridControl gridMusteriler;
        private DevExpress.XtraEditors.TextEdit txtAdSoyad;
        private DevExpress.XtraEditors.TextEdit txtTelefon;
        private DevExpress.XtraEditors.TextEdit txtTcKimlikNo;
        private DevExpress.XtraEditors.SimpleButton btnEkle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
    }
}