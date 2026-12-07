using System;
using System.Globalization;
using System.IO;

namespace SIGLO360.Tools
{
    ///
    /// Valores de configuracion de la aplicacion en un solo lugar:
    /// rutas de los archivos y valores por defecto del modelo matematico.
    ///
    public static class Configuracion
    {
        //  Archivos de datos (carpeta "Datos" junto al .exe) 
        public static string CarpetaDatos
        {
            get
            {
                string carpeta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Datos");
                if (!Directory.Exists(carpeta))
                    Directory.CreateDirectory(carpeta);
                return carpeta;
            }
        }

        public static string ArchivoProductos
        {
            get { return Path.Combine(CarpetaDatos, "productos.txt"); }
        }

        public static string ArchivoEstanterias
        {
            get { return Path.Combine(CarpetaDatos, "estanterias.txt"); }
        }

        public static string ArchivoPedidos
        {
            get { return Path.Combine(CarpetaDatos, "pedidos.txt"); }
        }

        ///Lotes de los productos: una linea por cada entrada de mercancia (cantidad y vencimiento)
        public static string ArchivoLotes
        {
            get { return Path.Combine(CarpetaDatos, "lotes.txt"); }
        }

        ///Historial de ventas: una linea por cada factura de venta generada
        public static string ArchivoVentas
        {
            get { return Path.Combine(CarpetaDatos, "ventas.txt"); }
        }

        //  Formato de numeros en pantalla (pesos colombianos) 
        public static readonly CultureInfo Cultura = new CultureInfo("es-CO");

        //  Constantes del costo del domicilio  C(d,w) = c0 + c1*d + c2*d*w 
        public const double CostoFijoDomicilio = 2000;   
        public const double CostoPorKm = 100;            
        public const double CostoPorKmPorKg = 10;        

        //  Fecha de vencimiento de los productos 
        // Un producto que vence dentro de estos dias se marca "por vencer" .
        public const int DiasAvisoVencimiento = 15;

        //  Datos del negocio que aparecen en la factura 
        // Los campos vacios no se muestran. Llenenlos con los datos reales del minimercado.
        public static readonly string NombreNegocio = "Minimercado SIGLO 360";
        public static readonly string NitNegocio = "";           
        public static readonly string DireccionNegocio = "";     
        public static readonly string TelefonoNegocio = "";      

        //  Colores de las barras de ocupacion (Estanterias) 
        public const double OcupacionMedia = 70;   
        public const double OcupacionAlta = 90;    

        //  Inicio de sesion (FrmLogin) 
        public const string UsuarioSistema = "admin";   
        public const string ClaveSistema = "1234";      
        public const int IntentosLogin = 3;            
    }
}
