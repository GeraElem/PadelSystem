using BusinessLogic;
using DataAccess;
using Gepeto9.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mail;
using System.Net.Mime;
using System.Net;
using static Microsoft.IO.RecyclableMemoryStreamManager;

namespace Gepeto9.Controllers
{
    public class EmailsController : BaseController
    {
        private readonly JWT _JWT;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;

        public EmailsController(JWT miClase, IConfiguration config, IWebHostEnvironment env) : base(miClase, config)
        {
            _JWT = miClase;
            _configuration = config;
            _env = env;
        }

        private MailMessage GenerarMailMessage(string asunto, string html)
        {
            var emailMessage = new MailMessage();

            emailMessage.From = new MailAddress(_configuration.GetValue<string>("smtpUser"));
            emailMessage.Subject = _configuration.GetValue<string>("EmpresaNombre") + " - " + asunto;
            emailMessage.Body = html;
            emailMessage.IsBodyHtml = true;

            return emailMessage;
        }

        private SmtpClient GenerarSmtpClient()
        {
            var smtpMail = new SmtpClient();

            smtpMail.UseDefaultCredentials = false;
            smtpMail.Host = _configuration.GetValue<string>("smtpHost");
            smtpMail.Port = Convert.ToInt32(_configuration.GetValue<string>("smtpPort"));
            smtpMail.EnableSsl = Convert.ToBoolean(_configuration.GetValue<string>("enableSsl"));
            smtpMail.Credentials =
                    new NetworkCredential(_configuration.GetValue<string>("smtpUser"),
                        _configuration.GetValue<string>("smtpPass"));

            return smtpMail;
        }

        #region Presupuesto

        [HttpGet]
        public JsonResult SendEmail_Presupuesto(int id, string email, int opcion)
        {
            try
            {
                string[] listaTo = email.Split(';');
                var registro = PresupuestosAdmin.Get(id);
                var html = GetHtmlTemplate_Presupuesto(registro);

                List<CorreosEnviados> listaCorreosEnviados = new List<CorreosEnviados>();

                var emailMessage = GenerarMailMessage("Presupuesto N° " + registro.Pres_Numero, html);

                var usuarioId = _JWT.GetValorToken("SegUsuId");

                foreach (var item in listaTo)
                {
                    emailMessage.To.Add(item);

                    listaCorreosEnviados.Add(new CorreosEnviados
                    {
                        AudUser = usuarioId,
                        CorEnv_Fecha = DateTime.Now,
                        CorEnv_Origen = emailMessage.From.Address,
                        CorEnv_Destino = item,
                        CorEnv_Asunto = emailMessage.Subject,
                        CorEnv_Cuerpo = html,
                        CorEnv_Tipo = "PRESUPUESTO",
                        CorEnv_Obs = "",
                        Cli_Id = registro.Cli_Id,
                    });
                }

                var smtpMail = GenerarSmtpClient();

                //Adjunto PDF
                var logoPath = ObtenerPathLogo();

                emailMessage.Attachments.Add(EmailsAdmin.AdjuntarPDF_Presupuesto(id, logoPath, opcion));

                smtpMail.Send(emailMessage);

                CorreosEnviadosAdmin.InsertRange(listaCorreosEnviados);

                return Json(new { success = true, msg = "" });
            }
            catch (Exception ex)
            {
                var mensajeError = Catcher.CatchearDesdeController(ex, "");
                return Json(new { success = false, msg = mensajeError });
            }
        }

        public string GetHtmlTemplate_Presupuesto(Presupuestos registro)
        {
            try
            {
                string sHtml = $@"
                <table align='center' border='0' cellpadding='0' cellspacing='0' height='100%' width='100%' style='background-color:#fafafa;'>
                    <tbody>
                        <tr>
                            <td align='center' valign='top' style='padding: 20px;'>
                                <table border='0' cellpadding='0' cellspacing='0' style='width: 600px;border: 1px solid #ddd;background-color: #fff;'>
                                    <tbody>
                                        <tr>
                                            <td align='center' valign='top'>
                                                <table border='0' cellpadding='0' cellspacing='0' width='100%'>
                                                    <tbody>
                                                        <tr>
                                                            <td valign='top' style='color: #505050;font-size: 14px;padding: 20px;font-family: Helvetica;line-height: 150%;text-align: left;'>
                                                                <p>Estimado {registro.Clientes.Personas.Per_Ape},</p>
                                                                <p style='padding-bottom:10px;'>Le adjuntamos el presupuesto N° {registro.Pres_Numero}.</p>
                                                                <p style='padding-top:10px;'>Ante cualquier inquietud no dude en consultarnos</p>
                                                                <p>Saludos y gracias!</p>
                                                                <p>Gepeto Amoblamientos</p>
                                                                ------------------------------<wbr>------------------------<br>
                                                                <p style='font-weight:bold;text-align:center;'>POR FAVOR NO RESPONDER ESTE CORREO</p>
                                                            </td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                    </tbody>
                </table>";

                return sHtml;
            }
            catch
            {
                return "";
            }
        }

        #endregion Presupuesto

        private string ObtenerPathLogo()
        {
            return Path.Combine(_env.WebRootPath, "images", "brand", "logo.png");
        }
    }
}
