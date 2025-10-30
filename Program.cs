namespace SistemC
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(Login.GetInstance());

            Credencial credencial = new Credencial()
            {
                Id = 001,
                User = "adm",
                Senha = "Adm123",
                Administrador = false
            };

            Usuario usuario = new Usuario()
            {
                Id = 001,
                Nome = "Ana Zaira",
                Credencial = credencial
            };
        }
    }
}