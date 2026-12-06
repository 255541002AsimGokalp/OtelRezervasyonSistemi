namespace OtelRezervasyonSistemi;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        btnMusteriler.Click += (s, e) =>
        {
            Forms.MusteriForm musteriForm = new Forms.MusteriForm();
            musteriForm.ShowDialog();
        };
    }

    private void btnOdalar_Click(object sender, EventArgs e)
    {
        Forms.OdaForm odaForm = new Forms.OdaForm();
        odaForm.ShowDialog();
    }
}
