using ServicioImpresion_Consola;
using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Console;

class Program
{
    static async Task Main(string[] args)
    {
        // Configuración del logger
        using var loggerFactory = LoggerFactory.Create(builder =>
        {
            builder
                .AddConsole() // Log a la consola
                .AddFile("logs/app.log") // Opcional: Log a un archivo
                .SetMinimumLevel(LogLevel.Information); // Nivel mínimo de logging
        });

        ILogger<Program> logger = loggerFactory.CreateLogger<Program>();

        // Configuración de appsettings.json
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        string nombreImpresora = config["Impresora:Nombre"];
        logger.LogInformation("Configuración cargada. Nombre de la impresora: {NombreImpresora}", nombreImpresora);

        string url = "http://+:8080/imprimir/";
        HttpListener listener = new HttpListener();
        listener.Prefixes.Add(url);

        try
        {
            listener.Start();
            logger.LogInformation("🚀 Servidor de impresión iniciado en {Url}", url);
            logger.LogInformation("📨 Esperando datos para imprimir...");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al iniciar el servidor de impresión en {Url}", url);
            return;
        }

        while (true)
        {
            try
            {
                HttpListenerContext context = await listener.GetContextAsync();
                logger.LogInformation("Petición recibida de {RemoteEndPoint}", context.Request.RemoteEndPoint);
                _ = Task.Run(async () => await ProcesarPeticion(context, nombreImpresora, logger));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error al procesar la petición");
            }
        }
    }

    static async Task ProcesarPeticion(HttpListenerContext context, string nombreImpresora, ILogger<Program> logger)
    {
        try
        {
            if (context.Request.HttpMethod != "POST")
            {
                context.Response.StatusCode = 405; // Method Not Allowed
                context.Response.Close();
                return;
            }
            // Aquí iría la lógica de ProcesarPeticion
            logger.LogInformation("Procesando petición para imprimir en {NombreImpresora}", nombreImpresora);

            string body = await new StreamReader(context.Request.InputStream).ReadToEndAsync();

            // Ejemplo de cuerpo: B87493|TSK1006,TSK10005,TSK10009|12,13,14|12345
            var partes = body.Split('|');

            var datos = new ImpresionData
            {
                NumeroPedido = partes[0],
                Materiales = partes[1].Split(',').ToList(),
                Descripciones = partes[2].Split(',').ToList(),
                Cantidades = partes[3].Split(',').Select(int.Parse).ToList(),
                ValorUnitario = partes[4].Split(',').Select(decimal.Parse).ToList(),
                Total = int.Parse(partes[5]),
                //tipo = partes[6].ToUpper()
            };

            new ImpresoraHelper(datos, nombreImpresora).Imprimir();

            // Respuesta
            byte[] buffer = Encoding.UTF8.GetBytes("🖨 Impresión enviada correctamente.");
            context.Response.ContentLength64 = buffer.Length;
            await context.Response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
            context.Response.Close();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error al procesar la petición para {NombreImpresora}", nombreImpresora);
            Console.WriteLine("❌ Error: " + ex.Message);
            context.Response.StatusCode = 500;
            byte[] buffer = Encoding.UTF8.GetBytes("Error al imprimir: " + ex.Message);
            await context.Response.OutputStream.WriteAsync(buffer, 0, buffer.Length);
            context.Response.Close();
        }
    }

}
