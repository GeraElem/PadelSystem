using BusinessLogic;
using ClosedXML.Excel;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Win32;
using OfficeOpenXml;
using System.ComponentModel;
using System.Text.RegularExpressions;

namespace Gepeto9.Controllers
{
    public class ProveedoresController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public ProveedoresController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        #region Proveedores

        [Autorizacion(Page = "Proveedores")]
        public ActionResult Buscador()
        {
            getPermisoUsuario("Proveedores");
            return View();
        }

        [HttpGet]
        [Autorizacion(Page = "Proveedores")]
        public JsonResult BuscadorGrilla()
        {
            try
            {
                var lista = ProveedoresAdmin.GetListJson();

                return Json(lista);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Proveedores")]
        public ActionResult Index(int id, string tab)
        {
            getPermisoUsuario("Proveedores");
            ViewBag.perId = id;

            ViewBag.Tab = tab;
            
            var persona = PersonasAdmin.Get(id);
            
            ViewBag.Cuit = persona.Cuit;
            
            if (persona.Per_Alias != null)
            {
                ViewBag.NombreCompleto = persona.NombreCompleto + "/" + persona.Per_Alias;
            }
            else
            {
                ViewBag.NombreCompleto = persona.NombreCompleto;
            }
            ViewBag.Telefono = persona.Per_Telefono;
            var objeto = ProveedoresAdmin.GetByPerId(persona.Per_Id);

            if (objeto != null)
            {
                ViewBag.CorreosEnviados = objeto.CorreosEnviados.Count();
                return View(objeto);
            }

            else
                return View();
        }

        [Autorizacion(Page = "Proveedores")]
        public ActionResult Proveedores(int? idProv, int? idPersona)
        {
            getPermisoUsuario("Proveedores");
            ViewBag.idPersona = idPersona;
            if (idProv != null)
            {
                var P = ProveedoresAdmin.Get((int)idProv);
                ViewBag.idPersona = P.Per_Id;
                return PartialView(P);
            }
            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Proveedores")]
        public ActionResult Proveedores(Proveedores model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                ProveedoresAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = model.Prov_Id, perId = model.Per_Id });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }

        }

        #endregion Proveedores

        #region Materiales

        [Autorizacion(Page = "Proveedores")]
        public ActionResult Materiales(int id)
        {
            getPermisoUsuario("Proveedores");

            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Proveedores")]
        public ActionResult Materiales(ProveedoresMateriales model)
        {
            try
            {
                model.AudUser = _JWT.GetValorToken("SegUsuId");
                ProveedoresMaterialesAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }

        }

        [HttpGet]
        [Autorizacion(Page = "Proveedores")]
        public JsonResult MaterialesGrilla(int id)
        {
            try
            {
                var list = ProveedoresMaterialesAdmin.GetListByProveedorJson(id);

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Materiales

        #region Materiales Precios

        [HttpPost]
        [Autorizacion(Page = "Presupuestos")]
        public ActionResult MaterialesPrecios(MaterialesPrecios model)
        {
            try
            {
                model.AudUser = _JWT.GetValorToken("SegUsuId");
                MaterialesPreciosAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpGet]
        [Autorizacion(Page = "Presupuestos")]
        public JsonResult MaterialesPreciosGrilla(int proveedorId, int materialId)
        {
            try
            {
                var list = MaterialesPreciosAdmin.GetListByProveedorAndMaterialJson(proveedorId, materialId);

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Materiales Precios

        #region Materiales - Solapas

        [Autorizacion(Page = "Proveedores")]
        public ActionResult Materiales_Index(int id)
        {
            getPermisoUsuario("Proveedores");

            var objeto = ProveedoresMaterialesAdmin.Get(id);

            if (objeto != null)
            {
                return View(objeto);
            }
            else
                return View();
        }

        [Autorizacion(Page = "Proveedores")]
        public ActionResult Materiales_Datos(int id)
        {
            getPermisoUsuario("Proveedores");

            return PartialView();
        }

        [Autorizacion(Page = "Proveedores")]
        public ActionResult Materiales_Costos(int id)
        {
            getPermisoUsuario("Proveedores");

            return PartialView();
        }

        #endregion Materiales - Solapas

        #region Importar Precios

        [Autorizacion(Page = "Proveedores")]
        public ActionResult Importar(int id)
        {
            getPermisoUsuario("Proveedores");

            return PartialView();
        }

        //[HttpGet]
        //[Autorizacion(Page = "Proveedores")]
        //public JsonResult ImportarGrilla(int id)
        //{
        //    try
        //    {
        //        var list = ProveedoresMaterialesAdmin.GetListByProveedorJson(id);

        //        return Json(list);
        //    }
        //    catch (Exception ex)
        //    {
        //        var mensajeError = Catcher.CatchearDesdeController(ex, "");
        //        return Json(new { success = false, msg = mensajeError });
        //    }
        //}

        [HttpGet]
        [Autorizacion(Page = "Proveedores")]
        public JsonResult RegistrosImportadosTemporalesGrilla()
        {
            try
            {
                var list = x_ImportarProveedoresPreciosAdmin.GetListJson();

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        // ! ESTE METODO LO TRATE DE HACER YO
        //[HttpPost]
        //[Autorizacion(Page = "Proveedores")]
        //public JsonResult RegistrosImportarArchivo()
        //{
        //    try
        //    {
        //        var bannerImage = Request.Files[0] as HttpPostedFileBase;
        //        if (bannerImage != null && bannerImage.ContentLength > 0)
        //        {
        //            try
        //            {
        //                var fileName = Path.GetFileName(bannerImage.FileName);
        //                fileName = Regex.Replace(fileName, @"\s|\$|\#\%", "");
        //                if (!Directory.Exists(Server.MapPath("~/Uploads/Precios_Proveedor_Importaciones/"))) //If not exists directory add
        //                    Directory.CreateDirectory(Server.MapPath("~/Uploads/Precios_Proveedor_Importaciones/"));

        //                var path = Server.MapPath("~/Uploads/Precios_Proveedor_Importaciones/" + bannerImage.FileName);
        //                bannerImage.SaveAs(path);

        //                using (StreamReader reader = new StreamReader(bannerImage.InputStream))
        //                {
        //                    var listaRegistros = new List<x_ImportarProveedoresPrecios>();
        //                    while (!reader.EndOfStream)
        //                    {
        //                        string line = reader.ReadLine();
        //                        if (!string.IsNullOrWhiteSpace(line))
        //                        {
        //                            // Separo cada linea por el tabulador
        //                            string[] parts = line.Split(new char[] { '\t' }, StringSplitOptions.RemoveEmptyEntries);

        //                            if (parts.Length >= 3)
        //                            {

        //                                string documento = parts[0];
        //                                string apellido = string.Join(" ", parts, 1, parts.Length - 2);
        //                                string fecha = parts[parts.Length - 1];

        //                                listaRegistros.Add(new x_ImportarProveedoresPrecios
        //                                {

        //                                    Documento = documento,
        //                                    Apellido = apellido,
        //                                    FechaHora = fechaFormateada,
        //                                    FechaCarga = DateTime.Now.Date,
        //                                    FechaTope = fechaImportarRegristo,
        //                                    Adjunto = bannerImage.FileName
        //                                });
        //                            }
        //                            else
        //                            {
        //                                throw new Exception("Error, la siguiente linea del archivo tiene un formato inesperado: " + line);
        //                            }
        //                        }
        //                    }

        //                    x_ImportarProveedoresPreciosAdmin.Insert(listaRegistros);
        //                }
        //                return Json(
        //                    new
        //                    {
        //                        success = true,
        //                        msg = ""
        //                    });
        //            }
        //            catch (Exception ex)
        //            {
        //                throw new Exception("Error al procesar el archivo: " + ex.Message);
        //            }
        //        }
        //        else
        //        {
        //            throw new Exception("El archivo está vacío o no se ha proporcionado.");
        //        }

        //        return Json(new { success = true, msg = "" });
        //    }
        //    catch (Exception ex)
        //    {
        //        var mensajeError = Catcher.CatchearDesdeController(ex, "");
        //        return Json(new { success = false, msg = mensajeError });
        //    }
        //}

        [HttpPost]
        [Autorizacion(Page = "Proveedores")]
        public async Task<IActionResult> RegistrosImportarArchivo(IFormFile archivo)
        {
            try
            {
                if (archivo != null && archivo.Length > 0)
                {
                    try
                    {
                        var fileName = Path.GetFileName(archivo.FileName);
                        fileName = Regex.Replace(fileName, @"\s|\$|\#\%", "");

                        var rutaUploads = Path.Combine("Uploads", "Precios_Proveedor_Importaciones");

                        if (!Directory.Exists(rutaUploads))
                            Directory.CreateDirectory(rutaUploads);

                        var path = Path.Combine(rutaUploads, fileName);

                        // Guardamos el archivo en disco
                        using (var stream = new FileStream(path, FileMode.Create))
                        {
                            archivo.CopyToAsync(stream);
                        }

                        // Lectura del archivo
                        var listaRegistros = new List<x_ImportarProveedoresPrecios>();

                        using (var stream = archivo.OpenReadStream())
                        using (var workbook = new XLWorkbook(stream))
                        {
                            var worksheet = workbook.Worksheets.First();
                            var rows = worksheet.RowsUsed();

                            foreach (var row in rows)
                            {
                                var firstCellValue = row.Cell(2).GetValue<string>().Trim();

                                // Ignorar encabezados o títulos no válidos
                                if (string.IsNullOrWhiteSpace(firstCellValue)
                                    || firstCellValue.StartsWith("Línea", StringComparison.OrdinalIgnoreCase)
                                    || firstCellValue.StartsWith("LISTA", StringComparison.OrdinalIgnoreCase))
                                {
                                    continue;
                                }

                                var registro = new x_ImportarProveedoresPrecios
                                {
                                    x_ImpProvPrec_Fecha = DateTime.Now,
                                    x_ImpProvPrec_ArchivoNombre = fileName,
                                    ColumnaA = row.Cell(1).GetValue<string>(),
                                    ColumnaB = row.Cell(2).GetValue<string>(),
                                    ColumnaC = row.Cell(3).GetValue<string>(),
                                    ColumnaD = row.Cell(4).GetValue<string>(),
                                    ColumnaE = row.Cell(5).GetValue<string>(),
                                    ColumnaF = row.Cell(6).GetValue<string>(),
                                    ColumnaG = row.Cell(7).GetValue<string>(),
                                    ColumnaH = row.Cell(8).GetValue<string>(),
                                    ColumnaI = row.Cell(9).GetValue<string>(),
                                    ColumnaJ = row.Cell(10).GetValue<string>()
                                };

                                listaRegistros.Add(registro);
                            }
                        }

                        x_ImportarProveedoresPreciosAdmin.Insert(listaRegistros);

                        return Json(new { success = true, msg = "" });
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("Error al procesar el archivo: " + ex.Message);
                    }
                }
                else
                {
                    throw new Exception("El archivo está vacío o no se ha proporcionado.");
                }
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Importar Precios
    }
}
