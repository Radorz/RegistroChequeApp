namespace ConsultaFacturaApp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // args[0] = cédula; args[1] = noFactura (opcional) o ruta completa
            string cedula = args.Length > 0 ? args[0] : string.Empty;
            string extra = args.Length > 1 ? args[1] : string.Empty;

            Application.Run(new ConsultaFacturaForm(cedula, extra));
        }
    }
}