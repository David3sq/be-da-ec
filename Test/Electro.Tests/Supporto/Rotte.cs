using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Electro.Tests.Supporto
{
    public static class Rotte
    {
        private const string IdInesistente = "999";

        public static IEnumerable<string> Di(Assembly programma) =>
            from controller in programma.GetTypes()
            where typeof(ControllerBase).IsAssignableFrom(controller)
            let radice = controller.GetCustomAttribute<RouteAttribute>()!.Template
            from azione in controller.GetMethods()
            from verbo in azione.GetCustomAttributes<HttpMethodAttribute>()
            select $"{verbo.HttpMethods.Single()} {Percorso(radice, verbo.Template)}";

        public static string ConIdInesistente(string percorso) =>
            Regex.Replace(percorso, @"\{\w+\}", IdInesistente);

        private static string Percorso(string radice, string? resto)
        {
            var percorso = resto is ['/', ..] ? resto : $"/{radice}/{resto}".TrimEnd('/');

            return Regex.Replace(percorso, @"\{(\w+):\w+\}", "{$1}");
        }
    }
}
