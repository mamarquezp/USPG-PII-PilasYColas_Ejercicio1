namespace USPG_PII_PilasYColas_Ejercicio1
{
    internal class Accion
    {
        public string TipoAccion { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaHora { get; private set; }

        public Accion(string tipo, string desc)
        {
            TipoAccion = tipo;
            Descripcion = desc;
            FechaHora = DateTime.Now;
        }

        public override string ToString()
        {
            return $"[{TipoAccion}] {Descripcion} ({FechaHora.ToShortTimeString()})";
        }
    }
}
