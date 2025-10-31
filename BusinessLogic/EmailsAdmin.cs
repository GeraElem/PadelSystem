using BusinessLogic.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class EmailsAdmin
    {
        public static Attachment AdjuntarPDF_Presupuesto(int presId, string logoPath, int opcion)
        {
            try
            {
                ReporteStreamModel reporteStreamModel = ReportesAdmin.Presupuesto(presId, logoPath, opcion);

                return new Attachment(reporteStreamModel.MemoryStream, reporteStreamModel.NombreArchivo, "application/pdf");
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
