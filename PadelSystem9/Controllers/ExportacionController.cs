using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using BusinessLogic;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;

namespace GestionProcesos.Controllers
{
    public class ExportacionController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public ExportacionController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        [Autorizacion(Page = "Exportaciones")]
        public ActionResult Index(int? id, string tipo)
        {
            getPermisoUsuario("Exportaciones");

            if (id != null)
            {
                var c = ExportacionesAdmin.Get((int)id);

                ViewBag.Id = c.Exp_Id;
                ViewBag.Desc = c.Exp_Desc;
                ViewBag.Nombre = c.Exp_Nom;
                ViewBag.Activo = c.Exp_Act ? "SI" : "NO";
                ViewBag.Archivo = c.Clas_ExpTipo.Clas_Desc;
            }
            return View();
        }

        [Autorizacion(Page = "Exportaciones")]
        public ActionResult Exportacion(int? id)
        {
            getPermisoUsuario("Exportaciones");
            if (id != null)
            {
                var p = ExportacionesAdmin.Get((int)id);
                return PartialView(p);
            }
            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Exportaciones")]
        public ActionResult Exportacion(Exportaciones model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;
                ExportacionesAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = model.Exp_Id });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Exportaciones")]
        public ActionResult Seleccion(int id)
        {
            getPermisoUsuario("Exportaciones");

            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Exportaciones")]
        public ActionResult Seleccion(ExportacionesDetalles model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                ExportacionesDetallesAdmin.InsertOrUpdate(model, "Sel");

                return Json(new { success = true, msg = model.Exp_Id });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpGet]
        [Autorizacion(Page = "Exportaciones")]
        public JsonResult SeleccionGrilla(int id)
        {
            try
            {
                var lista = ExportacionesDetallesAdmin.GetListByPasoAndSectorJson(id, "Selección");

                return Json(lista);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Exportaciones")]
        public ActionResult Campos(int id)
        {
            getPermisoUsuario("Exportaciones");

            ViewBag.Exp_Id = id;

            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Exportaciones")]
        public ActionResult Campos(ExportacionesDetalles model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;
                ExportacionesDetallesAdmin.InsertOrUpdate(model, "Cam");

                return Json(new { success = true, msg = model.Exp_Id });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpGet]
        [Autorizacion(Page = "Exportaciones")]
        public JsonResult CamposGrilla(int id)
        {
            try
            {
                var lista = ExportacionesDetallesAdmin.GetListByPasoAndSectorJson(id, "Campos");

                return Json(lista);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Exportaciones")]
        public ActionResult Filtros(int id)
        {
            getPermisoUsuario("Exportaciones");

            ViewBag.Exp_Id = id;
            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Exportaciones")]
        public ActionResult Filtros(ExportacionesDetalles model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;
                ExportacionesDetallesAdmin.InsertOrUpdate(model, "Fil");

                return Json(new { success = true, msg = model.Exp_Id });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpGet]
        [Autorizacion(Page = "Exportaciones")]
        public JsonResult FiltrosGrilla(int id)
        {
            try
            {
                var lista = ExportacionesDetallesAdmin.GetListByPasoAndSectorJson(id, "Filtros");

                return Json(lista);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        public JsonResult GenerarSQL(int id, string instruccion)
        {
            try
            {
                var resultado = ExportacionesAdmin.GenerarInstruccion(id, instruccion);

                return Json(new { success = true, msg = "" });

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [HttpPost]
        [Autorizacion(Page = "Exportaciones")]
        public JsonResult Delete(int id)
        {
            try
            {
                ExportacionesDetallesAdmin.Delete(id);
                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, ""); ;
                return Json(new { success = false, msg = mensajeError });
            }

        }

        //[HttpPost]
        //public JsonResult TablasNoIncluidas(int id)
        //{
        //    try
        //    {
        //        var list = ExportacionesDetallesAdmin.GetListNoEnPaso(id);

        //        var auxList =
        //            list.OrderBy(x => x.Tab_Nom).Select(per => new { id = per.Tab_Id, text = per.Tab_Nom }).ToList();

        //        return Json(new { success = true, msg = auxList });

        //    }
        //    catch (Exception ex)
        //    {
        //        var mensajeError = ex.Message; //Catcher.CatchearDesdeController(ex, "");
        //        return Json(new { success = false, msg = mensajeError });
        //    }
        //}

        [Autorizacion(Page = "Exportaciones")]
        public ActionResult Consultas()
        {
            getPermisoUsuario("Exportaciones");

            var usuarioId = _JWT.GetValorToken("SegUsuId");
            
            var model = ExportacionesAdmin.GetListByUsuario(usuarioId);
            return View(model);
        }

        [Autorizacion(Page = "Exportaciones")]
        public ActionResult ConsultaGuardada(int id)
        {
            getPermisoUsuario("Exportaciones");

            var consulta = new ExportacionConsultaModel();
            //Session["ExpoFiltro"] = null;
            // ! Esta es la nueva forma de usar el session
            HttpContext.Session.Remove("ExpoFiltro");
            var query = ExportacionesAdmin.Get(id);
            consulta.Nombre = query.Exp_Nom;
            consulta.Id = query.Exp_Id;
            consulta.TipoArchivo = query.Clas_ExpTipo.Clas_Abrev;

            var parametros = ExportacionesDetallesAdmin.GetListParametros(id);
            if (parametros.Count > 0)
            {
                var filtros = parametros.Select(item => item.RutPasDet_Cam).ToList();
                consulta.Filtros = filtros;
            }
            else
            {
                consulta.Filtros = new List<Dic_Campos>();
                consulta.QueryResultado = ExportacionesAdmin.GetData(query.Exp_SQL);
                consulta.Query = query.Exp_SQL;
            }
            return View(consulta);
        }

        public ActionResult Grilla(IFormCollection form, int id)
        {
            try
            {
                getPermisoUsuario("Exportaciones");

                var parametros = "";
                var expo = ExportacionesAdmin.Get(id);

                ViewBag.TipoArchivo = expo.Clas_ExpTipo.Clas_Abrev;

                var con = UtilesAdmin.GetConnection();
                con.Open();

                var dadapter = new SqlDataAdapter { SelectCommand = new SqlCommand(expo.Exp_SQL, con) };

                var filtros = new List<string>();


                foreach (var key in form.Keys)
                {
                    var value = form[key].ToString();

                    string[] campos = value.Replace("%2F", "/").Split('&');

                    foreach (var campo in campos)
                    {
                        if (campo.Contains("dataTables-example_length"))
                            continue;

                        string[] split = campo.Split('=');
                        if (split.Count() > 1)
                        {
                            if (parametros == "")
                                parametros += campo;
                            else
                                parametros += " - " + campo;

                            if (split[1] == "")
                                dadapter.SelectCommand.Parameters.AddWithValue("@" + split[0], DBNull.Value);
                            else
                            {
                                if (split[0].Contains("Fecha"))
                                    dadapter.SelectCommand.Parameters.AddWithValue("@" + split[0], Convert.ToDateTime(split[1]));
                                else
                                    dadapter.SelectCommand.Parameters.AddWithValue("@" + split[0], split[1]);
                            }
                            filtros.Add(campo);
                        }
                    }
                }

                if (filtros.Count > 0)
                    HttpContext.Session.SetString("ExpoFiltro", System.Text.Json.JsonSerializer.Serialize(filtros));
                    //Session["ExpoFiltro"] = filtros;


                var data = new DataSet();
                dadapter.Fill(data);
                con.Close();

                return PartialView(data.Tables[0]);
            }
            catch (Exception ex)
            {
                var mensajeError = ex.Message; //Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        public JsonResult CamposTabla(int tablaId)
        {
            var campos = Dic_CamposAdmin.GetListByTablaActivo(tablaId);

            var auxList = campos.Select(per => new { id = per.Cam_Id, text = per.Cam_Nom }).ToList();

            return Json(new { success = true, msg = auxList });
        }

        public ActionResult Export(int? id)
        {
            if (id != null)
            {
                var expo = ExportacionesAdmin.Get((int)id);
                var con = UtilesAdmin.GetConnection();
                con.Open();

                var dadapter = new SqlDataAdapter();
                dadapter.SelectCommand = new SqlCommand(expo.Exp_SQL, con);

                var filtrosLimpio = new List<string>();
                //var filtros = (IList<string>)Session["ExpoFiltro"];

                var filtrosJson = HttpContext.Session.GetString("ExpoFiltro");
                List<string> filtros = new List<string>();

                if (!string.IsNullOrEmpty(filtrosJson))
                {
                    filtros = System.Text.Json.JsonSerializer.Deserialize<List<string>>(filtrosJson);
                }

                if (filtros != null)
                {
                    foreach (var key in filtros)
                    {
                        string[] split = key.Split('=');
                        if (split.Count() > 1)
                        {
                            if (split[1] == "")
                                dadapter.SelectCommand.Parameters.AddWithValue("@" + split[0], DBNull.Value);
                            else
                            {
                                if (split[0].Contains("Fecha"))
                                    dadapter.SelectCommand.Parameters.AddWithValue("@" + split[0],
                                        Convert.ToDateTime(split[1]));
                                else
                                    dadapter.SelectCommand.Parameters.AddWithValue("@" + split[0], split[1]);
                            }
                            filtrosLimpio.Add(split[1]);
                        }
                    }
                }

                var data = new DataSet();
                dadapter.Fill(data);
                con.Close();

                var fileName = string.Format("{0}.xls", expo.Exp_Nom);
                new BusinessLogic.ExcelExport().ExportExcelHtml(HttpContext, data, fileName);
            }
            else
            {
                var json = HttpContext.Session.GetString("Consulta");
                DataSet ds = string.IsNullOrEmpty(json) ? null : JsonConvert.DeserializeObject<DataSet>(json);

                var fileName = string.Format("Exportacion{0}.xls", ds.Tables[0].TableName);
                new ExcelExport().ExportExcelHtml(HttpContext, ds, fileName);
            }


            return View();

        }

        //public FileStreamResult CrearArchivoPlano(int id)
        //{
        //    var stringWithYourData = "";

        //    var con = UtilesAdmin.GetConnection();
        //    con.Open();

        //    var expo = ExportacionesAdmin.Get(id);

        //    var dadapter = new SqlDataAdapter {SelectCommand = new SqlCommand(expo.Exp_SQL, con)};

        //    var filtros = (IList<string>)Session["ExpoFiltro"];
        //    foreach (var key in filtros)
        //    {
        //        string[] split = key.Split('=');
        //        if (split.Count() > 1)
        //            dadapter.SelectCommand.Parameters.AddWithValue("@" + split[0], split[1]);
        //    }

        //    var data = new DataSet();
        //    dadapter.Fill(data);
        //    con.Close();

        //    for (var i = 1; i < data.Tables[0].Rows.Count + 1; i++)
        //    {
        //        for (var x = 0; x < data.Tables[0].Columns.Count; x++)
        //        {
        //            stringWithYourData += data.Tables[0].Rows[i - 1][x].ToString();
        //        }

        //        if (i < data.Tables[0].Rows.Count)
        //            stringWithYourData += "\r\n";
        //    }

        //    var byteArray = Encoding.ASCII.GetBytes(stringWithYourData);
        //    var stream = new MemoryStream(byteArray);

        //    return File(stream, "text/plain", expo.Exp_Nom + ".txt");
        //}
        #region Usuarios

        [HttpGet]
        [Autorizacion(Page = "Exportaciones")]
        public JsonResult ExportacionesUsuariosGrilla(int id)
        {
            try
            {
                var lista = ExportacionesUsuariosAdmin.GetListByExportacionJson(id);

                return Json(lista);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Exportaciones")]
        [HttpPost]
        public JsonResult ExportacionesUsuarioInsert(ExportacionesUsuarios model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");
                model.AudUser = usuarioId;

                ExportacionesUsuariosAdmin.Insert(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        /// <summary>
        /// Eliminar
        /// </summary>
        [Autorizacion(Page = "Alertas")]
        [HttpPost]
        public JsonResult ExportacionesUsuarioDelete(int id)
        {
            try
            {
                ExportacionesUsuariosAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion Usuarios
    }
}
