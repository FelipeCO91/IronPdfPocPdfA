using System.IO;
using System.Windows;
using System.Windows.Controls;
using IronPdf;
using Microsoft.Win32;

namespace IronPdfPocPdfA;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        IronPdf.License.LicenseKey = "LicenseKey";
    }

    private void BtnSelecionarArquivo_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Select PDF file",
            Filter = "PDF Files (*.pdf)|*.pdf",
            CheckFileExists = true
        };

        if (dialog.ShowDialog() == true)
        {
            TxtArquivoEntrada.Text = dialog.FileName;

            if (string.IsNullOrWhiteSpace(TxtSaida.Text))
            {
                var dir = Path.GetDirectoryName(dialog.FileName)!;
                var nome = Path.GetFileNameWithoutExtension(dialog.FileName);
                TxtSaida.Text = Path.Combine(dir, $"{nome}_pdfa.pdf");
            }
        }
    }

    private void BtnSelecionarSaida_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Title = "Save converted file",
            Filter = "PDF Files (*.pdf)|*.pdf",
            DefaultExt = ".pdf",
            FileName = "file_pdfa.pdf"
        };

        if (dialog.ShowDialog() == true)
            TxtSaida.Text = dialog.FileName;
    }

    private async void BtnConverter_Click(object sender, RoutedEventArgs e)
    {
        TxtLog.Clear();

        var arquivoEntrada = TxtArquivoEntrada.Text.Trim();
        var arquivoSaida = TxtSaida.Text.Trim();

        if (string.IsNullOrWhiteSpace(arquivoEntrada) || !File.Exists(arquivoEntrada))
        {
            Log("ERROR: Please select a valid input PDF file.");
            return;
        }

        if (string.IsNullOrWhiteSpace(arquivoSaida))
        {
            Log("ERROR: Please specify the output location.");
            return;
        }

        if (Directory.Exists(arquivoSaida))
        {
            var nome = Path.GetFileNameWithoutExtension(arquivoEntrada);
            arquivoSaida = Path.Combine(arquivoSaida, $"{nome}_pdfa.pdf");
        }

        var versaoTag = ((CmbVersao.SelectedItem as ComboBoxItem)?.Tag as string) ?? "PdfA1b";

        Log($"Starting conversion...");
        Log($"Input  : {arquivoEntrada}");
        Log($"Output : {arquivoSaida}");
        Log($"Version: {versaoTag}");
        Log("---");

        try
        {
            await Task.Run(() =>
            {
                var pdf = new PdfDocument(arquivoEntrada);

                var versao = versaoTag switch
                {
                    "PdfA1a" => PdfAVersions.PdfA1a,
                    "PdfA1b" => PdfAVersions.PdfA1b,
                    "PdfA2a" => PdfAVersions.PdfA2a,
                    "PdfA2b" => PdfAVersions.PdfA2b,
                    "PdfA3a" => PdfAVersions.PdfA3a,
                    "PdfA3b" => PdfAVersions.PdfA3b,
                    _        => PdfAVersions.PdfA1b
                };

                pdf.ConvertToPdfA(versao).SaveAs(arquivoSaida);
            });

            Log("Conversion completed successfully!");
            Log($"File saved at: {arquivoSaida}");
        }
        catch (Exception ex)
        {
            Log("ERROR during conversion:");
            Log(ex.ToString());
        }
    }

    private void Log(string mensagem)
    {
        Dispatcher.Invoke(() =>
        {
            TxtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {mensagem}\n");
            TxtLog.ScrollToEnd();
        });
    }
}
