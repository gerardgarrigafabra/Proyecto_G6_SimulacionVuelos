namespace FlightLib
{
    public class Company
    {
        string nombre;
        string telefono;
        string email;

        public Company(string nombre, string telefono, string email)
        {
            this.nombre = nombre;
            this.telefono = telefono;
            this.email = email;
        }

        public string GetNombre() { return nombre; }
        public string GetTelefono() { return telefono; }
        public string GetEmail() { return email; }
    }
}
