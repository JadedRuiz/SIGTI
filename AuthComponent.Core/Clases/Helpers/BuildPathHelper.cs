using System;
using System.Collections.Generic;
using System.Text;

namespace AuthComponent.Core.Clases.Helpers
{
    static class BuildPathHelper
    {        
        public static string BuildPath(string root, string rutaRelativa)
        {
            if (string.IsNullOrWhiteSpace(rutaRelativa))
                return root;

            var clean = rutaRelativa.TrimStart('\\', '/');

            return Path.Combine(root, clean);
        }
    }
}
