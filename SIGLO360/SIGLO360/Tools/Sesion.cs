using System;

namespace SIGLO360.Tools
{
    // Inicio de sesion sencillo, hay un solo usuario, definido en Configuracion.cs
    // UsuarioSistema y ClaveSistema) Aqui se validan los datos que escribe la persona
    // en FrmLogin y se recuerda quien entro, para mostrarlo en la ventana principal.
    public static class Sesion
    {
        // Usuario que inicio sesion (null mientras nadie ha entrado)
        public static string Usuario { get; private set; }

        // Devuelve true si el usuario y la contraseña son correctos
        // El usuario no distingue mayusculas ni espacios al inicio o al final
        // la contraseña debe ser exactamente igual
        public static bool Iniciar(string usuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrEmpty(clave))
                return false;

            bool usuarioCorrecto = string.Equals(usuario.Trim(), Configuracion.UsuarioSistema,
                                                 StringComparison.OrdinalIgnoreCase);
            bool claveCorrecta = clave == Configuracion.ClaveSistema;

            if (usuarioCorrecto && claveCorrecta)
            {
                Usuario = Configuracion.UsuarioSistema;
                return true;
            }
            return false;
        }
    }
}
