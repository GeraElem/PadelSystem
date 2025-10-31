using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using BusinessLogic;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace Gepeto9.Controllers
{
    public class PersonasController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        public PersonasController(JWT miClase, IConfiguration config) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
        }

        [Autorizacion(Page = "Personas")]
        public ActionResult Buscador(string tipo)
        {
            ViewBag.Tipo = tipo;
            getPermisoUsuario("Personas");
            return View();
        }

        [Autorizacion(Page = "Personas")]
        public ActionResult BuscadorGrilla(string perfil)
        {
            try
            {
                var list = PersonasAdmin.GetListJson(perfil);

                return Json(list);
            }
            catch (Exception ex)
            {
                var mensajeError = ex;
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Personas")]
        public ActionResult IndexAlta()
        {
            getPermisoUsuario("Personas");
            return View();
        }

        [HttpPost]
        [Autorizacion(Page = "Personas")]
        public JsonResult PersonaAlta(Personas Personas, Clientes? Clientes = null, Proveedores? Proveedores = null, SeguridadUsuarios? Usuarios = null)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");

                Personas existeCUIT = null;

                Personas.AudUser = usuarioId;

                if (Clientes.Cli_FechaDesde == DateTime.MinValue)
                    Clientes = null;
                else
                    Clientes.AudUser = usuarioId;


                if (Proveedores.Prov_FechaDesde == DateTime.MinValue)
                    Proveedores = null;
                else
                    Proveedores.AudUser = usuarioId;

                if (Usuarios.SegRol_Id == null)
                    Usuarios = null;

                if (Personas.Per_Cuil_Doc != null)
                {
                    string doc = Personas.Per_Cuil_Doc != null ? Personas.Per_Cuil_Doc.ToString().PadLeft(8, '0') : "00000000";
                    string cod = Personas.Per_Cuil_Cod != null ? Personas.Per_Cuil_Cod.ToString() : "00";
                    string con = Personas.Per_Cuil_Con != null ? Personas.Per_Cuil_Con.ToString() : "0";

                    existeCUIT = PersonasAdmin.Get(cod + "-" + doc + "-" + con);
                }
                var existeNombre = PersonasAdmin.GetList(Personas.Per_Ape);

                //verifico si el cuit encontrado es de la persona ya cargada
                if (existeCUIT != null)
                    throw new Exception("El CUIL ya fue registrado para " + existeCUIT.NombreCompleto);

                PersonasAdmin.InsertAlta(Personas, Clientes, Proveedores, Usuarios);

                //return Json(new { success = true, msg = perfis.Per_Id }, );
                return Json(new
                {
                    success = true,
                    msg = Personas.Per_Id,
                    msgExisteNombre = existeNombre.Count > 0 ? "El nombre " + (Personas.Per_Ape) + " se encontraba registrado." : ""
                });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }

        }

        [Autorizacion(Page = "Personas")]
        public ActionResult Index(int? id, string tipo)
        {
            getPermisoUsuario("Personas");
            if (id != null)
            {
                var objeto = PersonasAdmin.Get((int)id);
                ViewBag.Tipo = objeto.Per_PerFisica ? "F" : "J";
                return View(objeto);
            }
            ViewBag.Tipo = tipo;
            return View();
        }
        #region SolapaPersonas
        [Autorizacion(Page = "Personas")]
        public ActionResult Personas(int? id, string tipo)
        {
            getPermisoUsuario("Personas");
            if (id != null)
            {
                var P = PersonasAdmin.Get((int)id);
                //ViewBag.Foto = System.IO.File.Exists(Server.MapPath("~/Uploads/Personas/" + id + ".jpg"));
                ViewBag.Tipo = P.Per_PerFisica ? "F" : "J";
                return PartialView(P);
            }
            ViewBag.Tipo = tipo;
            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Personas")]
        public ActionResult Personas(Personas model)
        {
            try
            {
                var usuarioId = _JWT.GetValorToken("SegUsuId");

                model.AudUser = usuarioId;

                PersonasAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = model.Per_Id });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }

        }

        [Autorizacion(Page = "Personas")]
        [HttpPost]
        public JsonResult PersonasDelete(int id)
        {
            try
            {
                PersonasAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }
        #endregion

        #region Personas Domicilios

        [Autorizacion(Page = "Personas Domicilios")]
        public ActionResult Domicilios(int id)
        {
            getPermisoUsuario("Personas Domicilios");
            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Personas Domicilios")]
        public ActionResult Domicilios(PersonasDomicilios model)
        {
            try
            {
                model.AudUser = _JWT.GetValorToken("SegUsuId");
                PersonasDomiciliosAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }

        }

        [HttpGet]
        [Autorizacion(Page = "Personas Domicilios")]
        public JsonResult DomiciliosGrilla(int id)
        {
            try
            {
                var list = PersonasDomiciliosAdmin.GetListByPersonaJson(id);

                return Json(list);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion

        #region Personas Contactos
        [Autorizacion(Page = "Personas Contactos")]
        public ActionResult Contactos(int id)
        {
            getPermisoUsuario("Personas Contactos");
            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Personas Contactos")]
        public ActionResult Contactos(PersonasContactos model)
        {
            try
            {
                model.AudUser = _JWT.GetValorToken("SegUsuId");

                PersonasContactosAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }

        }
        [Autorizacion(Page = "Personas Contactos")]
        [HttpGet]
        public JsonResult ContactosGrilla(int id)
        {
            try
            {
                var list = PersonasContactosAdmin.GetListByPersonaJson(id);

                return Json(list);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Personas Contactos")]
        [HttpGet]
        public JsonResult GetEmailActivo(int id)
        {
            try
            {
                var registro = PersonasContactosAdmin.GetEmailActivoByPersona(id);
                var email = registro == null ? "" : registro.PerCon_Det;
                return Json(new { success = true, msg = "", email = email });

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion

        #region Personas Documentos

        [Autorizacion(Page = "Personas Documentos")]
        public ActionResult Documentos(int? id)
        {
            getPermisoUsuario("Personas Documentos");
            ViewBag.TamañoArchivo = ParametrosGeneralesAdmin.Get("TAMAÑO ARCHIVOS").ParGer_Valor;
            if (id != null)
            {
                var P = PersonasAdmin.Get((int)id);
                return PartialView(P);
            }
            return PartialView();
        }

        [HttpPost]
        [Autorizacion(Page = "Personas Documentos")]
        public ActionResult Documentos(PersonasDocumentos model)
        {
            try
            {
                model.AudUser = _JWT.GetValorToken("SegUsuId");

                PersonasDocumentosAdmin.InsertOrUpdate(model);

                return Json(new { success = true, msg = model.PerDoc_Id });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }

        }

        [Autorizacion(Page = "Personas Documentos")]
        [HttpGet]
        public JsonResult DocumentosGrilla(int id)
        {
            try
            {
                var list = PersonasDocumentosAdmin.GetListByPersonaJson(id);

                return Json(list);

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        //[HttpPost]
        //public ActionResult UploadArchivo(int id)
        //{
        //    try
        //    {
        //        var bannerImage = Request.Files[0] as HttpPostedFileBase;
        //        if (bannerImage != null && bannerImage.ContentLength > 0)
        //        {
        //            var doc = PersonasDocumentosAdmin.Get(id);
        //            if (!Directory.Exists(Server.MapPath("~/Uploads/PersonasDocumentos/"))) //If not exists directory add
        //                Directory.CreateDirectory(Server.MapPath("~/Uploads/PersonasDocumentos/"));

        //            if (!String.IsNullOrEmpty(doc.PerDoc_Adjunto) && System.IO.File.Exists(Server.MapPath("~/Uploads/PersonasDocumentos/" + doc.PerDoc_Adjunto)))
        //            {
        //                System.IO.File.Delete(Server.MapPath("~/Uploads/PersonasDocumentos/" + doc.PerDoc_Adjunto));
        //            }

        //            var fileName = Path.GetFileName(bannerImage.FileName);
        //            fileName = Regex.Replace(fileName, @"\s|\$|\#\%", "");
        //            var path = String.Empty;

        //            path = Server.MapPath("~/Uploads/PersonasDocumentos/" + doc.Per_Id + " " + bannerImage.FileName);
        //            bannerImage.SaveAs(path);

        //            doc.PerDoc_Adjunto = doc.Per_Id + " " + bannerImage.FileName;
        //            PersonasDocumentosAdmin.UpdatePersonasDocumentosArchivos(doc);

        //            return
        //                Json(
        //                    new
        //                    {
        //                        success = true,
        //                        msg = ""
        //                    });
        //        }
        //        //else
        //        //{
        //        //    return Json(new { success = false, msg = "File is empty" });
        //        //}

        //        return Json(new { success = true, msg = "" });
        //    }
        //    catch (Exception ex)
        //    {
        //        var mensajeError = ex.Message;
        //        return Json(new { success = false, msg = mensajeError });
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> UploadArchivo(int id, IFormFile bannerImage)
        {
            try
            {
                if (bannerImage != null && bannerImage.Length > 0)
                {
                    // Obtener el documento asociado
                    var doc = PersonasDocumentosAdmin.Get(id);
                    var uploadPath = Path.Combine("Uploads", "PersonasDocumentos");

                    // Crear el directorio si no existe
                    if (!Directory.Exists(uploadPath))
                        Directory.CreateDirectory(uploadPath);

                    // Eliminar el archivo anterior si existe
                    if (!string.IsNullOrEmpty(doc.PerDoc_Adjunto))
                    {
                        var existingFilePath = Path.Combine(uploadPath, doc.PerDoc_Adjunto);
                        if (System.IO.File.Exists(existingFilePath))
                        {
                            System.IO.File.Delete(existingFilePath);
                        }
                    }

                    // Normalizar el nombre del archivo
                    var fileName = Path.GetFileName(bannerImage.FileName);
                    fileName = Regex.Replace(fileName, @"\s|\$|\#\%", "");
                    var newFileName = $"{doc.Per_Id} {fileName}";

                    // Guardar el archivo
                    var filePath = Path.Combine(uploadPath, newFileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await bannerImage.CopyToAsync(stream);
                    }

                    // Actualizar el documento
                    doc.PerDoc_Adjunto = newFileName;
                    PersonasDocumentosAdmin.UpdatePersonasDocumentosArchivos(doc);

                    return Json(new { success = true, msg = "" });
                }

                return Json(new { success = false, msg = "El archivo está vacío o no se proporcionó." });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        [Autorizacion(Page = "Personas Documentos")]
        [HttpPost]
        public JsonResult DocumentosDelete(int id)
        {
            try
            {
                PersonasDocumentosAdmin.Delete(id);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        #endregion

        public JsonResult GetPersonaFisicas(String q)
        {
            try
            {
                var list = PersonasAdmin.GetList(q, true).Where(x => x.Per_PerFisica);

                var auxList =
                    list.Select(per => new
                    {
                        id = per.Per_Id,
                        text = per.Per_Cuil_Doc + " - " + per.NombreCompleto,
                        cuit = per.Per_Cuil_Doc != null,
                        completo = true//per.Per_DatosCompletos,
                    })
                        .ToList();

                return Json(auxList);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        public JsonResult GetPaciente(String q)
        {
            try
            {
                var list = PersonasAdmin.GetList(q);

                var auxList =
                    list.Select(per => new
                    {
                        id = per.Per_Id,
                        text = per.Per_Cuil_Doc + " - " + per.NombreCompleto,
                        cuit = per.Per_Cuil_Doc != null
                    })
                        .ToList();

                return Json(auxList);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        public JsonResult GetPacienteById(int id)
        {
            try
            {
                var list = PersonasAdmin.GetList(id);

                var auxList = list.Select(per => new
                {
                    id = per.Per_Id,
                    text = per.Per_Cuil_Doc + " - " + per.NombreCompleto,
                    cuit = per.Per_Cuil_Doc != null
                }).ToList();

                return Json(auxList);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        //public object ValidarCUIT(string cuit, bool? sexo, int? id)
        //{
        //    Personas existeCUIT;
        //    var codigo = 0;
        //    var control = 0;
        //    var numeroOriginal = cuit.Substring(3, 8);
        //    var suma = 0;

        //    if (sexo == null)
        //    {
        //        codigo = Convert.ToInt32(cuit.Substring(0, 2));
        //        control = Convert.ToInt32(cuit.Substring(12, 1));
        //        var _cuit = cuit.Replace("-", "");
        //        var factores = new int[] { 5, 4, 3, 2, 7, 6, 5, 4, 3, 2 };
        //        var acumulado = 0;

        //        for (int i = 0; i < factores.Length; i++)
        //            acumulado += int.Parse(_cuit[i].ToString()) * factores[i];

        //        acumulado = 11 - (acumulado % 11);
        //        if (acumulado == 11)
        //            acumulado = 0;
        //        if (int.Parse(_cuit[10].ToString()) != acumulado)
        //            control = acumulado;

        //        existeCUIT = PersonasAdmin.Get(cuit);

        //        //verifico si el cuit encontrado es de la persona ya cargada
        //        if (existeCUIT != null && existeCUIT.Per_Id == id)
        //            existeCUIT = null;

        //        return Json(new
        //        {
        //            success = cuit == (codigo + "-" + numeroOriginal + "-" + control),
        //            msg = "CUIT incorrecto. El CUIT correcto debería ser " + (codigo + "-" + numeroOriginal + "-" + control),
        //            msgExisteId = existeCUIT != null ? existeCUIT.Per_Id : 0,
        //            msgExisteNombre = existeCUIT != null ? existeCUIT.NombreCompleto : ""
        //        }, );
        //    }

        //    codigo = sexo == true ? 20 : 27;

        //    suma += Convert.ToInt32(codigo.ToString().Substring(0, 1)) * 5;//10
        //    suma += Convert.ToInt32(codigo.ToString().Substring(1, 1)) * 4;//0
        //    suma += Convert.ToInt32(numeroOriginal.Substring(0, 1)) * 3;//9
        //    suma += Convert.ToInt32(numeroOriginal.Substring(1, 1)) * 2;//8
        //    suma += Convert.ToInt32(numeroOriginal.Substring(2, 1)) * 7;//0
        //    suma += Convert.ToInt32(numeroOriginal.Substring(3, 1)) * 6;//0
        //    suma += Convert.ToInt32(numeroOriginal.Substring(4, 1)) * 5;//25
        //    suma += Convert.ToInt32(numeroOriginal.Substring(5, 1)) * 4;//0
        //    suma += Convert.ToInt32(numeroOriginal.Substring(6, 1)) * 3;//12
        //    suma += Convert.ToInt32(numeroOriginal.Substring(7, 1)) * 2;//10
        //    var division = suma / 11; //6
        //    var resto = suma - (division * 11); //8
        //    if (resto == 1)
        //    {
        //        if (sexo == true)
        //        {
        //            control = 9;
        //            codigo = 23;
        //        }
        //        else
        //        {
        //            control = 4;
        //            codigo = 23;
        //        }

        //    }
        //    else if (resto > 1)
        //    {
        //        control = 11 - resto; //3n 
        //    }

        //    existeCUIT = PersonasAdmin.Get(cuit);

        //    //verifico si el cuit encontrado es de la persona ya cargada
        //    if (existeCUIT != null && existeCUIT.Per_Id == id)
        //        existeCUIT = null;

        //    return Json(new
        //    {
        //        success = (cuit == (codigo + "-" + numeroOriginal + "-" + control) || cuit.Substring(0, 2) == "24" || cuit.Substring(0, 2) == "23"),
        //        msg = "CUIT incorrecto. El CUIT correcto debería ser " + (codigo + "-" + numeroOriginal + "-" + control),
        //        msgExisteId = existeCUIT != null ? existeCUIT.Per_Id : 0,
        //        msgExisteNombre = existeCUIT != null ? existeCUIT.NombreCompleto : ""
        //    }, );
        //}

        //public Dictionary<string, string> ValidarCUITAfip(string cuit, out Object datosAfip)
        //{
        //    var mensajeError = "";
        //    var mensajeErrorAfip = "";
        //    long cuilNumero = long.Parse(cuit.Replace("-", ""));
        //    Dictionary<string, string> diccionario = new Dictionary<string, string>();
        //    datosAfip = null;

        //    try
        //    {
        //        var padron = new FacturaElectronicaProd.ConsumirWSFE.Padron();
        //        try
        //        {
        //            var resultado = padron.ValidarCuit(cuilNumero);
        //            if (resultado.errorConstancia != null)
        //            {
        //                mensajeErrorAfip = resultado.errorConstancia.error.FirstOrDefault();
        //                diccionario.Add("mensajeErrorAfip", mensajeErrorAfip);
        //                diccionario.Add("mensajeError", "ERROR DE CONSTANCIA");
        //            }
        //            else
        //            {
        //                datosAfip = new
        //                {
        //                    tipoPersona = resultado.datosGenerales.tipoPersona,
        //                    apellido = resultado.datosGenerales.apellido,
        //                    nombre = resultado.datosGenerales.nombre,
        //                    razonSocial = resultado.datosGenerales.razonSocial,
        //                    datosMonotributo = resultado.datosMonotributo,
        //                    datosRegimenGeneral = resultado.datosRegimenGeneral,
        //                    iva = resultado.datosRegimenGeneral.impuesto.Any(x => x.descripcionImpuesto.Contains("IVA")),
        //                    ivaExento = resultado.datosRegimenGeneral.impuesto.Any(x => x.descripcionImpuesto.Contains("IVA EXENTO"))
        //                };

        //                diccionario.Add("mensajeErrorAfip", "");
        //                diccionario.Add("mensajeError", "");
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            if (ex.Message.Contains("Computador no autorizado"))
        //                mensajeError = "Computador no autorizado a usar el servicio.";
        //            else if (ex.Message.Contains("No existe persona con"))
        //                mensajeError = "SERVICIO AFIP: CUIT no identificado";
        //            else
        //                mensajeError = ex.Message;

        //            diccionario.Add("mensajeError", mensajeError);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        mensajeError = "SERVICIO AFIP: WS caído";
        //        diccionario.Add("mensajeError", mensajeError);
        //    }

        //    return diccionario;

        //}

        public object ValidarCUIT(string cuit, bool? sexo, int? id)
        {
            try
            {
                Personas existeCUIT;
                var codigo = 0;
                var control = 0;
                var numeroOriginal = cuit.Substring(3, 8);
                var suma = 0;

                var mensajeError = "";
                var mensajeErrorAfip = "";
                Object datosAfip = null;
                Dictionary<string, string> resultado = new Dictionary<string, string>();

                resultado["mensajeErrorAfip"] = "";
                resultado["mensajeError"] = "";

                var usaValidacionAfip = ParametrosGeneralesAdmin.Get("UsaConstanciaInscripcion")?.ParGer_Valor == "S";
                if (usaValidacionAfip)
                {

                    //resultado = ValidarCUITAfip(cuit, out datosAfip);

                }
                else
                {
                    resultado["mensajeError"] = "NO USA VALIDACION AFIP";
                }


                if (resultado["mensajeError"] != "")
                {

                    if (sexo == null)
                    {
                        codigo = Convert.ToInt32(cuit.Substring(0, 2));
                        control = Convert.ToInt32(cuit.Substring(12, 1));
                        var _cuit = cuit.Replace("-", "");
                        var factores = new int[] { 5, 4, 3, 2, 7, 6, 5, 4, 3, 2 };
                        var acumulado = 0;

                        for (int i = 0; i < factores.Length; i++)
                            acumulado += int.Parse(_cuit[i].ToString()) * factores[i];

                        acumulado = 11 - (acumulado % 11);
                        if (acumulado == 11)
                            acumulado = 0;
                        if (int.Parse(_cuit[10].ToString()) != acumulado)
                            control = acumulado;

                        existeCUIT = PersonasAdmin.Get(cuit);

                        //verifico si el cuit encontrado es de la persona ya cargada
                        if (existeCUIT != null && existeCUIT.Per_Id == id)
                            existeCUIT = null;

                        return Json(new
                        {
                            success = cuit == (codigo + "-" + numeroOriginal + "-" + control),
                            msg = "CUIT incorrecto. El CUIT correcto debería ser " + (codigo + "-" + numeroOriginal + "-" + control),
                            msgExisteId = existeCUIT != null ? existeCUIT.Per_Id : 0,
                            msgExisteNombre = existeCUIT != null ? existeCUIT.NombreCompleto : "",
                            msgAfip = usaValidacionAfip ? resultado["mensajeError"] : "",
                        });
                    }

                    codigo = sexo == true ? 20 : 27;

                    suma += Convert.ToInt32(codigo.ToString().Substring(0, 1)) * 5;//10
                    suma += Convert.ToInt32(codigo.ToString().Substring(1, 1)) * 4;//0
                    suma += Convert.ToInt32(numeroOriginal.Substring(0, 1)) * 3;//9
                    suma += Convert.ToInt32(numeroOriginal.Substring(1, 1)) * 2;//8
                    suma += Convert.ToInt32(numeroOriginal.Substring(2, 1)) * 7;//0
                    suma += Convert.ToInt32(numeroOriginal.Substring(3, 1)) * 6;//0
                    suma += Convert.ToInt32(numeroOriginal.Substring(4, 1)) * 5;//25
                    suma += Convert.ToInt32(numeroOriginal.Substring(5, 1)) * 4;//0
                    suma += Convert.ToInt32(numeroOriginal.Substring(6, 1)) * 3;//12
                    suma += Convert.ToInt32(numeroOriginal.Substring(7, 1)) * 2;//10
                    var division = suma / 11; //6
                    var resto = suma - (division * 11); //8
                    if (resto == 1)
                    {
                        if (sexo == true)
                        {
                            control = 9;
                            codigo = 23;
                        }
                        else
                        {
                            control = 4;
                            codigo = 23;
                        }

                    }
                    else if (resto > 1)
                    {
                        control = 11 - resto; //3n 
                    }

                    existeCUIT = PersonasAdmin.Get(cuit);

                    //verifico si el cuit encontrado es de la persona ya cargada
                    if (existeCUIT != null && existeCUIT.Per_Id == id)
                        existeCUIT = null;

                    return Json(new
                    {
                        success = (cuit == (codigo + "-" + numeroOriginal + "-" + control) || cuit.Substring(0, 2) == "24" || cuit.Substring(0, 2) == "23"),
                        msg = "CUIT incorrecto. El CUIT correcto debería ser " + (codigo + "-" + numeroOriginal + "-" + control),
                        msgExisteId = existeCUIT != null ? existeCUIT.Per_Id : 0,
                        msgExisteNombre = existeCUIT != null ? existeCUIT.NombreCompleto : "",
                        msgAfip = usaValidacionAfip ? resultado["mensajeError"] : "",
                    });
                }
                else
                {

                    return Json(new
                    {
                        success = resultado["mensajeErrorAfip"] == "" ? true : false,
                        msg = resultado["mensajeErrorAfip"],
                        msgExisteId = 0,
                        msgExisteNombre = "",
                        datos = datosAfip,
                        msgAfip = resultado["mensajeErrorAfip"],
                    });
                }

            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        public object ValidarNombres(string nombre)
        {
            var existeNombre = PersonasAdmin.GetByNombre(nombre);

            return Json(new
            {
                success = true,
                msg = "",
                msgExisteId = existeNombre != null ? existeNombre.Per_Id : 0,
                msgExisteNombre = existeNombre != null ? existeNombre.NombreCompleto : ""
            });
        }

        public JsonResult GetPersonasOffline()
        {
            try
            {
                var list = PersonasAdmin.GetList();

                var auxList =
                    list.Select(
                            per =>
                                new
                                {
                                    id = per.Per_Id,
                                    text = per.NombreCompleto,
                                })
                        .ToList();

                return Json(auxList);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        public JsonResult GetPersonasFisicas()
        {
            try
            {
                var list = PersonasAdmin.GetList(true);

                var auxList =
                    list.Select(
                            per =>
                                new
                                {
                                    id = per.Per_Id,
                                    text = per.NombreCompleto,
                                })
                        .ToList();

                return Json(auxList);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        public JsonResult GetPersonaById(int id)
        {
            try
            {
                var list = PersonasAdmin.GetList(id);
                //per.Per_Cuil_Doc + " - " + 
                var aux = list.Select(per => new
                {
                    id = per.Per_Id,
                    text = per.NombreCompleto,
                    //completo = per.Per_DatosCompletos,
                    tel = per.Per_Telefono,
                    mail = per.Per_MAIL
                });
                return Json(aux);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        /// <summary>
        /// Devuelve una lista de personas que no tienen usuario asignado. Esta hecho para que se cargue en un combo tipo Select2
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public JsonResult GetPersonasSinUsuarioAsignadoSelect()
        {
            try
            {
                var list = PersonasAdmin.GetListSinUsuarioAsignado();
                var aux = list.Select(per => new
                {
                    id = per.Per_Id,
                    text = per.NombreCompleto,
                });
                return Json(aux);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        public JsonResult GetPersonasEmpleadosCombo()
        {
            try
            {
                var list = PersonasAdmin.GetListParaSerEmpleadosComboJson();

                return Json(list);
            }
            catch (Exception ex)
            {   
                return Json(new { success = false, msg = ex.Message });
            }
        }

        /// <summary>
        /// Devuelve las personas que sean fisicas y que no sean empleados, o que sean empleados con fecha baja.
        /// Se usa para llenar un combo
        /// </summary>
        /// <returns></returns>
        //public JsonResult GetPersonasComisionesCombo()
        //{
        //    try
        //    {
        //        var list = PersonasAdmin.GetListParaSerComisionistasComboJson();

        //        return Json(list, );
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, msg = ex.Message }, );
        //    }
        //}

        /// <summary>
        /// Devuelve los emails de contacto de una persona. Los datos estan formateados para usarse en un SELECT2
        /// </summary>
        /// <param name="id">int PersonaId</param>
        /// <returns></returns>
        public JsonResult GetEmailsContactoCombo(int id)
        {
            try
            {
                var list = PersonasContactosAdmin.GetListByPersona(id).Where(x => x.Clasificadores.Clas_Desc.Contains("EMAIL"));
                var aux = list.Select(per => new
                {
                    id = per.PerCon_Det,
                    text = per.PerCon_Det,
                    principal = per.PerDom_Marca,
                }).ToList();
                return Json(aux);
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }
    }
}
