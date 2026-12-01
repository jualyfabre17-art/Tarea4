using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;

namespace Tarea4SeleniumTests
{
    public class TestExecutionRecord
    {
        public string TestName { get; set; } = "";
        public string Status { get; set; } = "PASS";
        public string Details { get; set; } = "";
        public string ScreenshotFileName { get; set; } = "";
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }

    public static class ReportHelper
    {
        private static readonly object LockObj = new object();
        private static readonly List<TestExecutionRecord> Records = new List<TestExecutionRecord>();

        public static string OutputFolder
        {
            get
            {
                string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ReporteSelenium");
                Directory.CreateDirectory(folder);
                return folder;
            }
        }

        public static string ScreenshotsFolder
        {
            get
            {
                string folder = Path.Combine(OutputFolder, "screenshots");
                Directory.CreateDirectory(folder);
                return folder;
            }
        }

        public static void Reset()
        {
            lock (LockObj)
            {
                Records.Clear();
            }
        }

        public static void AddRecord(TestExecutionRecord record)
        {
            lock (LockObj)
            {
                Records.Add(record);
            }
        }

        public static void GenerateHtmlReport()
        {
            List<TestExecutionRecord> snapshot;
            lock (LockObj)
            {
                snapshot = new List<TestExecutionRecord>(Records);
            }

            int total = snapshot.Count;
            int passed = 0;
            int failed = 0;

            foreach (var r in snapshot)
            {
                if (string.Equals(r.Status, "PASS", StringComparison.OrdinalIgnoreCase))
                    passed++;
                else
                    failed++;
            }

            var rowsBuilder = new StringBuilder();
            foreach (var r in snapshot)
            {
                string badgeClass = string.Equals(r.Status, "PASS", StringComparison.OrdinalIgnoreCase)
                    ? "pass"
                    : "fail";

                string safeName = WebUtility.HtmlEncode(r.TestName);
                string safeStatus = WebUtility.HtmlEncode(r.Status);
                string safeDetails = WebUtility.HtmlEncode(r.Details);
                string safeTime = WebUtility.HtmlEncode(r.Timestamp.ToString("yyyy-MM-dd HH:mm:ss"));

                string imgCell = "Sin captura";
                if (!string.IsNullOrWhiteSpace(r.ScreenshotFileName))
                {
                    string relPath = "screenshots/" + WebUtility.HtmlEncode(r.ScreenshotFileName);
                    imgCell = $"<a href=\"{relPath}\" target=\"_blank\"><img src=\"{relPath}\" alt=\"{safeName}\" /></a>";
                }

                rowsBuilder.AppendLine($@"
                <tr>
                    <td>{safeTime}</td>
                    <td><strong>{safeName}</strong></td>
                    <td><span class=""badge {badgeClass}"">{safeStatus}</span></td>
                    <td>{safeDetails}</td>
                    <td class=""img-cell"">{imgCell}</td>
                </tr>");
            }

            string html = $@"<!DOCTYPE html>
<html lang=""es"">
<head>
    <meta charset=""UTF-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
    <title>Reporte de Pruebas Selenium - Tarea 4</title>
    <style>
        body {{
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background-color: #f4f6f9;
            color: #1f2937;
            margin: 0;
            padding: 24px;
        }}
        .container {{
            max-width: 1200px;
            margin: 0 auto;
            background: #ffffff;
            border-radius: 12px;
            padding: 24px;
            box-shadow: 0 4px 16px rgba(0, 0, 0, 0.06);
        }}
        h1 {{
            margin: 0 0 8px 0;
            font-size: 24px;
        }}
        .subtitle {{
            color: #6b7280;
            margin-bottom: 20px;
            font-size: 14px;
        }}
        .summary {{
            display: flex;
            gap: 16px;
            margin-bottom: 24px;
            flex-wrap: wrap;
        }}
        .card {{
            flex: 1;
            min-width: 150px;
            background: #f9fafb;
            border: 1px solid #e5e7eb;
            border-radius: 10px;
            padding: 16px;
        }}
        .card .label {{
            font-size: 12px;
            text-transform: uppercase;
            color: #6b7280;
            margin-bottom: 6px;
        }}
        .card .value {{
            font-size: 28px;
            font-weight: 700;
        }}
        table {{
            width: 100%;
            border-collapse: collapse;
            font-size: 14px;
        }}
        th, td {{
            border-bottom: 1px solid #e5e7eb;
            padding: 12px;
            text-align: left;
            vertical-align: top;
        }}
        th {{
            background-color: #f3f4f6;
            font-weight: 600;
        }}
        .badge {{
            display: inline-block;
            padding: 4px 10px;
            border-radius: 999px;
            font-size: 12px;
            font-weight: 700;
        }}
        .badge.pass {{
            background-color: #dcfce7;
            color: #166534;
        }}
        .badge.fail {{
            background-color: #fee2e2;
            color: #991b1b;
        }}
        .img-cell img {{
            width: 180px;
            height: auto;
            border-radius: 6px;
            border: 1px solid #d1d5db;
        }}
    </style>
</head>
<body>
    <div class=""container"">
        <h1>Reporte de Ejecución - Selenium + C# (NUnit)</h1>
        <div class=""subtitle"">Generado el {DateTime.Now:yyyy-MM-dd HH:mm:ss} | Aplicación: http://localhost:8080</div>
        <div class=""summary"">
            <div class=""card"">
                <div class=""label"">Total de Pruebas</div>
                <div class=""value"">{total}</div>
            </div>
            <div class=""card"">
                <div class=""label"">Aprobadas (PASS)</div>
                <div class=""value"" style=""color:#166534;"">{passed}</div>
            </div>
            <div class=""card"">
                <div class=""label"">Fallidas (FAIL)</div>
                <div class=""value"" style=""color:#991b1b;"">{failed}</div>
            </div>
        </div>
        <table>
            <thead>
                <tr>
                    <th>Fecha / Hora</th>
                    <th>Escenario</th>
                    <th>Estado</th>
                    <th>Detalle</th>
                    <th>Evidencia</th>
                </tr>
            </thead>
            <tbody>
                {rowsBuilder}
            </tbody>
        </table>
    </div>
</body>
</html>";

            string reportPath = Path.Combine(OutputFolder, "ReportePruebas.html");
            File.WriteAllText(reportPath, html, Encoding.UTF8);
        }
    }
}