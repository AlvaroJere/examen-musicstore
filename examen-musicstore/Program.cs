using System;
using System.Collections.Generic;
using System.IO;

namespace MusicStore
{
    public class Album
    {
        // Atributos privados
        private string titulo;
        private string artista;
        private int anyo;
        private bool disponible;

        // Constructor con sus cuatro parámetros
        public Album(string titulo, string artista, int anyo, bool disponible)
        {
            this.titulo = titulo;
            this.artista = artista;
            this.anyo = anyo;
            this.disponible = disponible;
        }

        // Métodos Get (según la estructura del diagrama)
        public string GetTitulo()
        {
            return this.titulo;
        }

        public string GetArtista()
        {
            return this.artista;
        }

        public int GetAnyo()
        {
            return this.anyo;
        }

        public bool IsDisponible()
        {
            return this.disponible;
        }

        // Método ToString sobrescrito
        public override string ToString()
        {
            return $"{titulo} - {artista} ({anyo})";
        }
    }
}