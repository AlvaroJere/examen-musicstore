using System;
using System.Collections.Generic;
using System.IO;

public class program
{
	public static void Main(string[] args)
	{
		List<Album> albums = new List<Album>();
		albums.Add(new Album("The Dark Side of the Moon", "Pink Floyd", 1973, true));
		albums.Add(new Album("Abbey Road", "The Beatles", 1969, false));
		albums.Add(new Album("Metallica", "Michael Jackson", 1982, true));

		foreach (Album A in albums)
		{

			console.WriteLine(A.ToString());

		}

		foreach (Album a in listaAlbums)
		{
			if (a.Artista.Contains("Metallica"))
			{
				Console.WriteLine(a.ToString());
			}
		}

		Console.WriteLine("Fecha actual: " + DateTime.Now.ToString("dd/MM/yyyy"));
	}

	public static void GuardarAlbums(List<Album> lista, string ruta) { 
		try
		{
			using (StreamWriter sw = new StreamWriter(ruta))
			{
				foreach (Album a in lista)
				{
					sw.WriteLine($"{a.Titulo};{a.Artista};{a.Anyo};{a.Disponible}");
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("Error al guardar los álbumes: " + ex.Message);
		} 
		
	}
}
