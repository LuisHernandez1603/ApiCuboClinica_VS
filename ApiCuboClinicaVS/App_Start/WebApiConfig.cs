using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace ApiCuboClinicaVS
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Rutas por atributo
            config.MapHttpAttributeRoutes();

            // Forzar salida JSON y eliminar XML
            var json = config.Formatters.JsonFormatter;
            json.SerializerSettings.Formatting = Newtonsoft.Json.Formatting.Indented;
            config.Formatters.Remove(config.Formatters.XmlFormatter);

            // Ruta por defecto opcional
            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "api/{controller}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
        }

    }
}
