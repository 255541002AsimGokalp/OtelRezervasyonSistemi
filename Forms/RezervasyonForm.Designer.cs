namespace OtelRezervasyonSistemi.Forms
{
    partial class RezervasyonForm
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
            gridRezervasyonlar = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            lkpOda = new DevExpress.XtraEditors.LookUpEdit();
            lkpMusteri = new DevExpress.XtraEditors.LookUpEdit();
            dtGiris = new DevExpress.XtraEditors.DateEdit();
            dtCikis = new DevExpress.XtraEditors.DateEdit();
            btnRezervasyonYap = new DevExpress.XtraEditors.SimpleButton();
            btnIptalEt = new DevExpress.XtraEditors.SimpleButton();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            labelControl4 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)gridRezervasyonlar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lkpOda.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lkpMusteri.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtGiris.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtGiris.Properties.CalendarTimeProperties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtCikis.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dtCikis.Properties.CalendarTimeProperties).BeginInit();
            SuspendLayout();
            // 
            // gridRezervasyonlar
            // 
            gridRezervasyonlar.Location = new Point(185, 56);
            gridRezervasyonlar.MainView = gridView1;
            gridRezervasyonlar.Name = "gridRezervasyonlar";
            gridRezervasyonlar.Size = new Size(500, 250);
            gridRezervasyonlar.TabIndex = 0;
            gridRezervasyonlar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.GridControl = gridRezervasyonlar;
            gridView1.Name = "gridView1";
            // 
            // lkpOda
            // 
            lkpOda.Location = new Point(12, 84);
            lkpOda.Name = "lkpOda";
            lkpOda.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lkpOda.Size = new Size(156, 22);
            lkpOda.TabIndex = 1;
            // 
            // lkpMusteri
            // 
            lkpMusteri.Location = new Point(12, 138);
            lkpMusteri.Name = "lkpMusteri";
            lkpMusteri.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            lkpMusteri.Size = new Size(156, 22);
            lkpMusteri.TabIndex = 2;
            // 
            // dtGiris
            // 
            dtGiris.EditValue = null;
            dtGiris.Location = new Point(12, 201);
            dtGiris.Name = "dtGiris";
            dtGiris.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtGiris.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtGiris.Size = new Size(156, 22);
            dtGiris.TabIndex = 3;
            // 
            // dtCikis
            // 
            dtCikis.EditValue = null;
            dtCikis.Location = new Point(12, 262);
            dtCikis.Name = "dtCikis";
            dtCikis.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtCikis.Properties.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            dtCikis.Size = new Size(156, 22);
            dtCikis.TabIndex = 4;
            // 
            // btnRezervasyonYap
            // 
            btnRezervasyonYap.Location = new Point(120, 356);
            btnRezervasyonYap.Name = "btnRezervasyonYap";
            btnRezervasyonYap.Size = new Size(118, 36);
            btnRezervasyonYap.TabIndex = 5;
            btnRezervasyonYap.Text = "Rezervasyon Yap";
            // 
            // btnIptalEt
            // 
            btnIptalEt.Location = new Point(397, 356);
            btnIptalEt.Name = "btnIptalEt";
            btnIptalEt.Size = new Size(191, 36);
            btnIptalEt.TabIndex = 6;
            btnIptalEt.Text = "Seçili Rezervasyonu İptal Et";
            // 
            // labelControl1
            // 
            labelControl1.Location = new Point(39, 62);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new Size(28, 16);
            labelControl1.TabIndex = 7;
            labelControl1.Text = "Oda:";
            // 
            // labelControl2
            // 
            labelControl2.Location = new Point(39, 116);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new Size(47, 16);
            labelControl2.TabIndex = 8;
            labelControl2.Text = "Müşteri:";
            // 
            // labelControl3
            // 
            labelControl3.Location = new Point(39, 179);
            labelControl3.Name = "labelControl3";
            labelControl3.Size = new Size(67, 16);
            labelControl3.TabIndex = 9;
            labelControl3.Text = "Giriş Tarihi:";
            // 
            // labelControl4
            // 
            labelControl4.Location = new Point(39, 240);
            labelControl4.Name = "labelControl4";
            labelControl4.Size = new Size(68, 16);
            labelControl4.TabIndex = 10;
            labelControl4.Text = "Çıkış Tarihi:";
            // 
            // RezervasyonForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelControl4);
            Controls.Add(labelControl3);
            Controls.Add(labelControl2);
            Controls.Add(labelControl1);
            Controls.Add(btnIptalEt);
            Controls.Add(btnRezervasyonYap);
            Controls.Add(dtCikis);
            Controls.Add(dtGiris);
            Controls.Add(lkpMusteri);
            Controls.Add(lkpOda);
            Controls.Add(gridRezervasyonlar);
            Name = "RezervasyonForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Rezervasyon İşlemleri";
            ((System.ComponentModel.ISupportInitialize)gridRezervasyonlar).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)lkpOda.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)lkpMusteri.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtGiris.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtGiris.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtCikis.Properties.CalendarTimeProperties).EndInit();
            ((System.ComponentModel.ISupportInitialize)dtCikis.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraGrid.GridControl gridRezervasyonlar;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.LookUpEdit lkpOda;
        private DevExpress.XtraEditors.LookUpEdit lkpMusteri;
        private DevExpress.XtraEditors.DateEdit dtGiris;
        private DevExpress.XtraEditors.DateEdit dtCikis;
        private DevExpress.XtraEditors.SimpleButton btnRezervasyonYap;
        private DevExpress.XtraEditors.SimpleButton btnIptalEt;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl4;
    }
}