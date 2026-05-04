using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace API_SCA.Services
{
    public class FileLogger
    {
        private readonly string _rutaLogs;
        private static readonly object LockObject = new object();

        public FileLogger(IConfiguration configuration)
        {
            _rutaLogs = configuration["LoggingSettings:RutaLogs"] ??
                throw new ArgumentNullException("LoggingSettings:RutaLogs");
        }

        private string ObtenerRutaArchivo()
        {
            if (string.IsNullOrWhiteSpace(_rutaLogs))
                throw new Exception("No está configurada la ruta de logs.");

            if (!Directory.Exists(_rutaLogs))
                Directory.CreateDirectory(_rutaLogs);

            string nombreArchivo = $"log_{DateTime.Now:yyyyMMdd}.txt";
            return Path.Combine(_rutaLogs, nombreArchivo);
        }

        private void Escribir(string nivel, string mensaje)
        {
            lock (LockObject)
            {
                string ruta = ObtenerRutaArchivo();
                string linea = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{nivel}] {mensaje}{Environment.NewLine}";
                File.AppendAllText(ruta, linea);
            }
        }

        public void Info(string mensaje) => Escribir("INFO", mensaje);
        public void Error(string mensaje) => Escribir("ERROR", mensaje);

        public void Error(string mensaje, Exception ex)
        {
            string detalle = $"{mensaje}{Environment.NewLine}Mensaje: {ex.Message}{Environment.NewLine}StackTrace: {ex.StackTrace}";
            Escribir("ERROR", detalle);
        }
    }
}
