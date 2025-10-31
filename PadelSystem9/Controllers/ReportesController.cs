using BusinessLogic;
using BusinessLogic.Models;
using Gepeto9.Models;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Gepeto9.Controllers
{
    public class ReportesController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;

        public ReportesController(JWT miClase, IConfiguration config, IWebHostEnvironment env) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
            _env = env;
        }

        #region Presupuesto

        [HttpGet]
        public FileStreamResult Presupuesto(int id, int opcion)
        {
            var logoPath = ObtenerPathLogo();

            ReporteStreamModel reporteStreamModel = ReportesAdmin.Presupuesto(id, logoPath, opcion);
            //return new FileStreamResult(reporteStreamModel.MemoryStream, "application/pdf");

            return File(reporteStreamModel.MemoryStream, "application/pdf", reporteStreamModel.NombreArchivo);
        }

        #endregion Presupuesto

        #region Condiciones Contratacion

        [HttpGet]
        public async Task<FileStreamResult> CondicionesContratacion()
        {
            var logoPath = ObtenerPathLogo();

            ReporteStreamModel reporteStreamModel = await ReportesAdmin.CondicionesContratacion(logoPath);
            //return new FileStreamResult(reporteStreamModel.MemoryStream, "application/pdf");

            return File(reporteStreamModel.MemoryStream, "application/pdf", reporteStreamModel.NombreArchivo);
        }

        #endregion Condiciones Contratacion

        private string ObtenerPathLogo()
        {
            return Path.Combine(_env.WebRootPath, "images", "brand", "logo.png");
        }
    }
}
