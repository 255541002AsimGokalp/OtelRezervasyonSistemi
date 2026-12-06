namespace OtelRezervasyonSistemi.Forms
{
    partial class OdaForm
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
            gridOdalar = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            txtOdaNo = new DevExpress.XtraEditors.TextEdit();
            spnFiyat = new DevExpress.XtraEditors.SpinEdit();
            btnEkle = new DevExpress.XtraEditors.SimpleButton();
            btnSil = new DevExpress.XtraEditors.SimpleButton();
            cmbOdaTipi = new DevExpress.XtraEditors.ComboBoxEdit();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)gridOdalar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtOdaNo.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spnFiyat.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbOdaTipi.Properties).BeginInit();
            SuspendLayout();
            // 
            // gridOdalar
            // 
            gridOdalar.Location = new Point(219, 109);
            gridOdalar.MainView = gridView1;
            gridOdalar.Name = "gridOdalar";
            gridOdalar.Size = new Size(500, 250);
            gridOdalar.TabIndex = 0;
            gridOdalar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.GridControl = gridOdalar;
            gridView1.Name = "gridView1";
            // 
            // txtOdaNo
            // 
            txtOdaNo.Location = new Point(14, 97);
            txtOdaNo.Name = "txtOdaNo";
            txtOdaNo.Size = new Size(156, 22);
            txtOdaNo.TabIndex = 1;
            // 
            // spnFiyat
            // 
            spnFiyat.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spnFiyat.Location = new Point(14, 187);
            spnFiyat.Name = "spnFiyat";
            spnFiyat.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            spnFiyat.Size = new Size(156, 24);
            spnFiyat.TabIndex = 2;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(351, 35);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(118, 36);
            btnEkle.TabIndex = 3;
            btnEkle.Text = "Oda Ekle";
            // 
            // btnSil
            // 
            btnSil.Location = new Point(74, 364);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(118, 36);
            btnSil.TabIndex = 4;
            btnSil.Text = "Seçili Odayı Sil";
            // 
            // cmbOdaTipi
            // 
            cmbOdaTipi.Location = new Point(373, 391);
            cmbOdaTipi.Name = "cmbOdaTipi";
            cmbOdaTipi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbOdaTipi.Size = new Size(156, 22);
            cmbOdaTipi.TabIndex = 5;
            // 
            // labelControl1
            // 
            labelControl1.Location = new Point(57, 75);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new Size(47, 16);
            labelControl1.TabIndex = 6;
            labelControl1.Text = "Oda No:";
            // 
            // labelControl2
            // 
            labelControl2.Location = new Point(57, 165);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new Size(74, 16);
            labelControl2.TabIndex = 7;
            labelControl2.Text = "Günlük Fiyat:";
            // 
            // OdaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelControl2);
            Controls.Add(labelControl1);
            Controls.Add(cmbOdaTipi);
            Controls.Add(btnSil);
            Controls.Add(btnEkle);
            Controls.Add(spnFiyat);
            Controls.Add(txtOdaNo);
            Controls.Add(gridOdalar);
            Name = "OdaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Oda Yönetimi";
            ((System.ComponentModel.ISupportInitialize)gridOdalar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtOdaNo.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spnFiyat.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbOdaTipi.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridOdalar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.TextEdit txtOdaNo;
        private DevExpress.XtraEditors.SpinEdit spnFiyat;
        private DevExpress.XtraEditors.SimpleButton btnEkle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.ComboBoxEdit cmbOdaTipi;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
    }
}