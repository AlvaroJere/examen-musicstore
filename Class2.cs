using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

public class GestorBD
{
    private string cadenaConexion;
    private MySqlConnection conexion;

    public GestorBD()
    {
        MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder();
        builder.Server = "localhost";
        builder.UserID = "root";
        builder.Password = "";
        builder.Database = "musicstore";

        cadenaConexion = builder.ConnectionString;
        conexion = new MySqlConnection(cadenaConexion);
    }

    public int Insertar(Album p)
    {
        int filasAfectadas = 0;
        string consulta = "INSERT INTO album (titulo, artista, anyo, disponible) " + "VALUES (@titulo, @artista, @anyo, @disponible)";

        try
        {
            conexion.Open();
            MySqlCommand comando = new MySqlCommand(consulta, conexion);

            comando.Parameters.AddWithValue("@titulo", p.Titulo);
            comando.Parameters.AddWithValue("@artista", p.Artista);
            comando.Parameters.AddWithValue("@anyo", p.Anyo);
            comando.Parameters.AddWithValue("@disponible", p.Disponible);

            filasAfectadas = comando.ExecuteNonQuery();
        }
        catch (MySqlException ex)
        {
            Console.WriteLine("Error al insertar: " + ex.Message);
        }
        finally
        {
            conexion.Close();
        }

        return filasAfectadas;
    }

    public List<Album> ObtenerTodos()
    {
        List<Album> lista = new List<Album>();
        string consulta = "SELECT * FROM album";

        try
        {
            conexion.Open();
            MySqlCommand comando = new MySqlCommand(consulta, conexion);
            MySqlDataReader reader = comando.ExecuteReader();

            while (reader.Read())
            {
                Album album = new Album
                {
                    Id = reader.GetInt32("id"),
                    Titulo = reader.GetString("titulo"),
                    Artista = reader.GetString("artista"),
                    Anyo = reader.GetInt32("anyo"),
                    Disponible = reader.GetBoolean("disponible")
                };
                lista.Add(album);
            }
            reader.Close();
        }
        catch (MySqlException ex)
        {
            Console.WriteLine("Error al leer: " + ex.Message);
        }
        finally
        {
            conexion.Close();
        }

        return lista;
    }
}