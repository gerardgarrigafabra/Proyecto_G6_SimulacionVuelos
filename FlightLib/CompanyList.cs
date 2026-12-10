using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace FlightLib
{
    // Tabla de compañías, en la misma base de datos que los usuarios
    public class CompanyList
    {
        string conexion = "Data Source=usuarios.db;Version=3;";

        // Ejecuta una orden SQL y devuelve el número de filas modificadas
        private int Ejecutar(string sql, string nombre, string telefono, string email)
        {
            SQLiteConnection con = new SQLiteConnection(conexion);
            con.Open();
            SQLiteCommand comando = new SQLiteCommand(sql, con);
            comando.Parameters.AddWithValue("@nombre", nombre);
            comando.Parameters.AddWithValue("@telefono", telefono);
            comando.Parameters.AddWithValue("@email", email);
            int filas = comando.ExecuteNonQuery();
            con.Close();
            return filas;
        }

        // Crea la tabla. La primera vez añade compañías de ejemplo (contactos ficticios)
        public void CrearTabla()
        {
            SQLiteConnection con = new SQLiteConnection(conexion);
            con.Open();
            SQLiteCommand comando = new SQLiteCommand(
                "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'companias'", con);
            int existe = Convert.ToInt32(comando.ExecuteScalar());
            con.Close();

            if (existe == 0)
            {
                Ejecutar("CREATE TABLE companias (nombre TEXT PRIMARY KEY COLLATE NOCASE, telefono TEXT NOT NULL, email TEXT NOT NULL)", "", "", "");
                Insertar("Iberia", "900000001", "ops@iberia.example.com");
                Insertar("Vueling", "900000002", "ops@vueling.example.com");
                Insertar("DLH", "900000003", "ops@dlh.example.com");
                Insertar("AirFrance", "900000004", "ops@airfrance.example.com");
            }
        }

        // false si ya existe una compañía con ese nombre
        public bool Insertar(string nombre, string telefono, string email)
        {
            int filas = Ejecutar("INSERT OR IGNORE INTO companias VALUES (@nombre, @telefono, @email)", nombre, telefono, email);
            return filas > 0;
        }

        // false si no existe
        public bool Eliminar(string nombre)
        {
            int filas = Ejecutar("DELETE FROM companias WHERE nombre = @nombre", nombre, "", "");
            return filas > 0;
        }

        public List<Company> ObtenerTodas()
        {
            List<Company> lista = new List<Company>();
            SQLiteConnection con = new SQLiteConnection(conexion);
            con.Open();
            SQLiteCommand comando = new SQLiteCommand("SELECT nombre, telefono, email FROM companias ORDER BY nombre", con);
            SQLiteDataReader lector = comando.ExecuteReader();
            while (lector.Read())
            {
                lista.Add(new Company(lector.GetString(0), lector.GetString(1), lector.GetString(2)));
            }
            lector.Close();
            con.Close();
            return lista;
        }

        // Si la compañía no está en la base de datos, lo indica en teléfono y email
        public Company Buscar(string nombre)
        {
            Company resultado = new Company(nombre, "No registrado", "No registrado");
            List<Company> lista = ObtenerTodas();
            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i].GetNombre().ToLower() == nombre.ToLower())
                    resultado = lista[i];
            }
            return resultado;
        }
    }
}
