using DataAccess.Repositories;
using Microsoft.AspNetCore.Http;
using System.Text;

namespace DataAccess
{
    public static class Catcher
    {
        private static IHttpContextAccessor _httpContextAccessor;

        /// <summary>
        /// Inicializa el IHttpContextAccessor. Debes llamarlo al inicio del programa.
        /// </summary>
        public static void SetHttpContextAccessor(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        /// <summary>
        /// Recibe una excepcion, la trata.
        /// </summary>
        /// <param name="excepcion">Excepcion</param>
        public static Exception Catchear(Exception excepcion, string mensajePersonalizado)
        {
            try
            {
                var tipoExcepcion = excepcion.GetType();

                // Si la excepcion recibida es de tipo Exception se intuye que fue una excepcion disparada manualmente por nosotros, por lo tanto no tiene que crear 
                // el registro en la base de datos. Si es otro tipo de excepcion si se deberia crear el registro.
                if (tipoExcepcion.Name != "Exception")
                {
                    var mensajeReturn = CrearLog_BD(
                        excepcion,
                        string.IsNullOrEmpty(mensajePersonalizado) ? excepcion.Message : mensajePersonalizado
                        );

                    return new Exception(mensajeReturn);
                }
                else
                {
                    return excepcion;
                }
            }
            catch (Exception ex)
            {
                var excepcionNueva = new Exception((string.IsNullOrEmpty(mensajePersonalizado) ? excepcion.Message : mensajePersonalizado) + ". " + ex.Message);
                return excepcionNueva;
            }
        }

        public static string CatchearDesdeController(Exception excepcion, string mensajePersonalizado)
        {
            try
            {
                var tipoExcepcion = excepcion.GetType();

                // Si la excepcion recibida es de tipo Exception se intuye que fue una excepcion disparada manualmente por nosotros, por lo tanto no tiene que crear 
                // el registro en la base de datos. Si es otro tipo de excepcion si se deberia crear el registro.
                if (tipoExcepcion.Name != "Exception")
                {
                    var mensajeReturn = CrearLog_BD(
                        excepcion,
                        string.IsNullOrEmpty(mensajePersonalizado) ? excepcion.Message : mensajePersonalizado
                        );

                    return mensajeReturn;
                }
                else
                {
                    return string.IsNullOrEmpty(mensajePersonalizado) ? excepcion.Message : mensajePersonalizado;
                }
            }
            catch (Exception ex)
            {
                return (string.IsNullOrEmpty(mensajePersonalizado) ? excepcion.Message : mensajePersonalizado) + ". " + ex.Message;
            }
        }

        /// <summary>
        /// Metodo que crea el Log dentro de la tabla Errores
        /// </summary>
        /// <param name="ex"></param>
        /// <param name="mensaje"></param>
        public static string CrearLog_BD(Exception ex, string mensaje)
        {
            try
            {
                // Itero sobre las excepciones internas para obtener el mensaje detallado
                Exception excepcionAuxiliar = ex;
                while (excepcionAuxiliar.InnerException != null)
                    excepcionAuxiliar = excepcionAuxiliar.InnerException;

                var errorLog = new Errores
                {
                    StackTrace_Last = ex.StackTrace.Split('\n').Last(),
                    Source = ex.Source,
                    Mensaje = excepcionAuxiliar.Message,
                    Fecha = DateTime.Now,
                };

                // Si la excepcion es de tipo EntityValidation la casteo para poder obtener el mensaje de parte de la base de datos.
                //if (ex.GetType().Name.Contains("DbEntityValidationException"))
                //{
                //    var validationEx = (DbEntityValidationException)ex;
                //    var errorValidacionMensajes = validationEx.EntityValidationErrors
                //        .SelectMany(x => x.ValidationErrors)
                //        .Select(x => x.ErrorMessage);
                //    var fullErrorMensaje = string.Join("; ", errorValidacionMensajes);

                //    errorLog.StackTrace_Last = errorLog.StackTrace_Last + ". " + fullErrorMensaje;
                //}

                // Obtengo datos del HttpContext
                var contextCurrent = _httpContextAccessor?.HttpContext;
                if (contextCurrent != null)
                {
                    // Obtengo la URL desde donde se generó el error
                    errorLog.URL = contextCurrent.Request.Path;

                    //errorLog.DataPOST = LeerCuerpo(contextCurrent);
                    if (contextCurrent.Request.Method == HttpMethods.Get)
                    {
                        // Es una solicitud GET
                        errorLog.DataPOST = "";
                    }
                    else if (contextCurrent.Request.Method == HttpMethods.Post)
                    {
                        // Es una solicitud POST
                        errorLog.DataPOST = "";
                    }
                    else
                    {
                        errorLog.DataPOST = $"Solicitud {contextCurrent.Request.Method}, no es GET ni POST.";
                    }
                    #region Obtencion de SegUsu_Id

                    var segUsuId = 1;

                    // Si el sistema donde está la dll usa el JWT entonces obtengo el Id del usuario
                    //var sistemaUsaJWTKey = ConfigurationManager.AppSettings["SistemaUsaJWT"];
                    //if (!string.IsNullOrEmpty(sistemaUsaJWTKey) && sistemaUsaJWTKey == "S")
                    //{
                    //    var jwt = HttpContext.Current.Request.Cookies["JWTToken"];
                    //    var tokenHandler = new JwtSecurityTokenHandler();

                    //    var jwtTokenDecodificado = tokenHandler.ReadJwtToken(jwt.Value);

                    //    var claim = jwtTokenDecodificado.Claims.Where(x => x.Type == "SegUsuId").FirstOrDefault();
                    //    if (claim != null)
                    //        segUsuId = int.Parse(claim.Value);
                    //    else
                    //        segUsuId = 1;
                    //}
                    //else // Si no se está usando el JWT, obtengo el Id del usuario según del Session
                    //{
                    //    // EXPLICACION IMPORTANTE: esta dll CatcherErrores no tiene conocimiento de la clase SeguridadUsuario. Cuando se llame a esta dll desde algún sistema, 
                    //    //  la variable "seguridadUsuario" va a almacenar un objeto de tipo SeguridadUsuario.

                    //    // Obtengo el objeto SeguridadUsuario que esta relacionado al usuario logeado
                    //    var seguridadUsuario = contextCurrent.Session["UserLogged"];

                    //    // Si por alguna razon el objeto es nulo, le asigno el id 1 al objeto Error
                    //    if (seguridadUsuario == null)
                    //        errorLog.AudUser = 1;
                    //    else
                    //    {
                    //        // Sabiendo que tipo de objeto va a ser seguridadUsuario, obtengo el valor de SegUsu_Id sabiendo que la clase tiene ese atributo
                    //        System.Reflection.PropertyInfo pi = seguridadUsuario.GetType().GetProperty("SegUsu_Id");
                    //        segUsuId = (int)(pi.GetValue(seguridadUsuario, null));
                    //    }
                    //}

                    errorLog.AudUser = segUsuId;

                    #endregion Obtencion de SegUsu_Id
                }

                ErroresRepository.Insert(errorLog);

                // Retorno el mensaje mas el id del registro en Errores
                return mensaje + " Err " + errorLog.Err_Id;
            }
            catch (Exception exceptionCatch)
            {
                throw exceptionCatch;
            }
        }

        public static async Task<string> LeerCuerpo(HttpContext context)
        {
            try
            {
                // Crear un MemoryStream para almacenar temporalmente el cuerpo de la solicitud
                var bodyStream = context.Request.Body;
                using (var memoryStream = new MemoryStream())
                {
                    // Copiar el contenido del cuerpo al MemoryStream
                    await bodyStream.CopyToAsync(memoryStream);
                    memoryStream.Position = 0;

                    // Leer el contenido como texto
                    using (var reader = new StreamReader(memoryStream, Encoding.UTF8))
                    {
                        return await reader.ReadToEndAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                // Manejo de errores
                return $"Error al leer el cuerpo: {ex.Message}";
            }
        }
    }
}
