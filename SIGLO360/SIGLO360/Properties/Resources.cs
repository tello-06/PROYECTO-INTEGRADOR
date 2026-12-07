using System.Drawing;
using System.IO;

namespace SIGLO360.Properties
{
    ///
    /// Iconos del programa.
    /// Los archivos .png de la carpeta Resources se incrustan dentro del .exe
    /// (en el .csproj tienen Build Action = EmbeddedResource) y aqui se leen.
    /// Se hace asi, en vez de usar un archivo Resources.resx, para que el proyecto
    /// compile aunque se haya descargado de Internet (Visual Studio bloquea los .resx
    /// que tienen la "marca de la Web").
    ///
    internal static class Resources
    {
        ///Lee el icono incrustado con ese nombre. Si no existe devuelve una imagen vacia
        private static Bitmap Cargar(string nombre)
        {
            Stream archivo = typeof(Resources).Assembly.GetManifestResourceStream("SIGLO360.Resources." + nombre + ".png");
            if (archivo == null)
                return new Bitmap(1, 1);

            using (archivo)
            using (Image imagen = Image.FromStream(archivo))
            {
                return new Bitmap(imagen);     // copia independiente del archivo
            }
        }

        internal static Bitmap agregar { get { return Cargar("agregar"); } }
        internal static Bitmap anterior { get { return Cargar("anterior"); } }
        internal static Bitmap buscar { get { return Cargar("buscar"); } }
        internal static Bitmap calcular { get { return Cargar("calcular"); } }
        internal static Bitmap cancelar { get { return Cargar("cancelar"); } }
        internal static Bitmap cerrar { get { return Cargar("cerrar"); } }
        internal static Bitmap despachar { get { return Cargar("despachar"); } }
        internal static Bitmap despachar32 { get { return Cargar("despachar32"); } }
        internal static Bitmap eliminar { get { return Cargar("eliminar"); } }
        internal static Bitmap login32 { get { return Cargar("login32"); } }
        internal static Bitmap entregado { get { return Cargar("entregado"); } }
        internal static Bitmap estanterias32 { get { return Cargar("estanterias32"); } }
        internal static Bitmap guardar { get { return Cargar("guardar"); } }
        internal static Bitmap modificar { get { return Cargar("modificar"); } }
        internal static Bitmap nuevo { get { return Cargar("nuevo"); } }
        internal static Bitmap pedidos32 { get { return Cargar("pedidos32"); } }
        internal static Bitmap primero { get { return Cargar("primero"); } }
        internal static Bitmap inventario32 { get { return Cargar("inventario32"); } }
        internal static Bitmap productos32 { get { return Cargar("productos32"); } }
        internal static Bitmap salir { get { return Cargar("salir"); } }
        internal static Bitmap salir32 { get { return Cargar("salir32"); } }
        internal static Bitmap siguiente { get { return Cargar("siguiente"); } }
        internal static Bitmap ultimo { get { return Cargar("ultimo"); } }
        internal static Bitmap ventas { get { return Cargar("ventas"); } }
        internal static Bitmap ventas32 { get { return Cargar("ventas32"); } }
    }
}
