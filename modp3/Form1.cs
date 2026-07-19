using System;
using System.Windows.Forms;
using Spire.Pdf;
using Spire.Pdf.Graphics;
using System.Drawing;
using System.IO;
using iText.Kernel.Pdf;
using SpirePdfDocument = Spire.Pdf.PdfDocument;
using ITextPdfDocument = iText.Kernel.Pdf.PdfDocument;


namespace modp3
{
    public partial class Form1: Form
    {
        private SpirePdfDocument documento;
        private Bitmap imagenOriginal;
        private Bitmap imagenMostrada;
        private string rutaPDF = "";
        private int rotacionActual = 0;

        public Form1()
        {
            InitializeComponent();


        }
        private void CargarPDF(string ruta)
        {
            documento = new SpirePdfDocument();
            documento.LoadFromFile(ruta);
            imagenOriginal = new Bitmap(documento.SaveAsImage(0));
            imagenMostrada = (Bitmap)imagenOriginal.Clone();
            pictureBox1.Image = imagenMostrada;
            lblArchivo.Text = Path.GetFileName(ruta);
            rotacionActual = 0;
        }
        private void GuardarRotacionPDF()
        {            
            if (string.IsNullOrEmpty(rutaPDF))
            {
                return;
            }

            if (documento != null)
            {
                documento.Close();
                documento.Dispose();
            }

            string archivoTemporal = Path.Combine(
                Path.GetDirectoryName(rutaPDF),
                Path.GetFileNameWithoutExtension(rutaPDF) + "_temp.pdf");

            PdfReader reader = new PdfReader(rutaPDF);
            PdfWriter writer = new PdfWriter(archivoTemporal);

            ITextPdfDocument pdf = new ITextPdfDocument(reader, writer);

            PdfPage pagina = pdf.GetPage(1);

            int rotacionExistente = pagina.GetRotation();

            pagina.SetRotation((rotacionExistente + rotacionActual) % 360);

            pdf.Close();

            File.Delete(rutaPDF);

            File.Move(archivoTemporal, rutaPDF);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Seleccionarbtn_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialogo = new OpenFileDialog();
            dialogo.Filter = "PDF (*.pdf)|*.pdf";

            if (dialogo.ShowDialog() == DialogResult.OK)
            {
                rutaPDF = dialogo.FileName;
                CargarPDF(rutaPDF);
            }
        }

        private void rotarbtn_Click(object sender, EventArgs e)
        {
            if (imagenMostrada == null)
            {
                return;
            }
            imagenMostrada.RotateFlip(RotateFlipType.Rotate90FlipNone);

            pictureBox1.Image = null;
            pictureBox1.Image = imagenMostrada;

            rotacionActual += 90;

            if (rotacionActual == 360)
            {
                rotacionActual = 0;
            }
        }

        private void Listobtn_Click(object sender, EventArgs e)
        {
            if (rotacionActual == 0)
                return;

            GuardarRotacionPDF();

            CargarPDF(rutaPDF);

            MessageBox.Show("Documento corregido correctamente.",
                            "Éxito",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }
    }
}
