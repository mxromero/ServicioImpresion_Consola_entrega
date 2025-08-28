using ServicioImpresion_Consola;
using System.Drawing;
using System.Drawing.Printing;
using ZXing;
using ZXing.Common;
public class ImpresoraHelper
{
    private ImpresionData _datos;
    private string _nombreImpresora;

    public ImpresoraHelper(ImpresionData datos, string nombreImpresora)
    {
        _datos = datos;
        _nombreImpresora = nombreImpresora;
    }

    public void Imprimir()
    {
        PrintDocument doc = new PrintDocument();
        if (!string.IsNullOrEmpty(_nombreImpresora))
        {
            doc.PrinterSettings.PrinterName = _nombreImpresora;
        }
        doc.PrintPage += new PrintPageEventHandler(Print);
        doc.Print();
    }

    private void Print(object sender, PrintPageEventArgs e)
    {
        Font font = new Font("Consolas", 10);
        Font fontBold = new Font("Consolas", 10, FontStyle.Bold);
        Font fontTitulo = new Font("Consolas", 10, FontStyle.Bold);
        Font fontPedido = new Font("Consolas", 14, FontStyle.Bold);

        float y = -4;
        float salto = 19;

        string titulo = "Ticket de Preparación";

        // Centrar título
        float anchoArea = e.MarginBounds.Width;
        SizeF sizeTitulo = e.Graphics.MeasureString(titulo, fontTitulo);
        float xTitulo = e.MarginBounds.Left + (anchoArea - sizeTitulo.Width) / 2;
        e.Graphics.DrawString(titulo, fontTitulo, Brushes.Black, xTitulo, y);
        y += salto * 2;

        // Fecha
        string fechaHora = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
        e.Graphics.DrawString($"Fecha: {fechaHora}", font, Brushes.Black, 5, y);
        y += salto;

        // Número de pedido grande
        e.Graphics.DrawString($"PEDIDO: {_datos.NumeroPedido}", fontPedido, Brushes.Black, 5, y);
        y += salto * 2;

        // Cabecera de columnas
        e.Graphics.DrawString("Material", fontBold, Brushes.Black, 5, y);
        e.Graphics.DrawString("Cantidad", fontBold, Brushes.Black, 200, y);
        y += salto;

        // Lista de materiales
        for (int i = 0; i < _datos.Materiales.Count; i++)
        {
            string mat = _datos.Materiales[i];
            string desc = _datos.Descripciones[i];
            int cant = _datos.Cantidades[i];
            string cantFormateada = cant.ToString("N0");

            // Descripción en la primera línea
            e.Graphics.DrawString(desc, font, Brushes.Black, 5, y);
            y += salto - 5;

            // Material + Cantidad en la segunda línea
            e.Graphics.DrawString(mat, font, Brushes.Black, 5, y);
            e.Graphics.DrawString(cantFormateada, font, Brushes.Black, 200, y);
            y += salto + 5;
        }

        // Separador final
        y += salto;
        e.Graphics.DrawString("------------------------------", font, Brushes.Black, 5, y);
        y += salto;

        // Pie de página
        e.Graphics.DrawString("Ticket generado automáticamente", new Font("Consolas", 8), Brushes.Black, 5, y);
    }



}
