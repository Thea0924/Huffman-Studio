// Importa las clases del árbol y del codificador de Huffman.
using Huffman.Modelos;
// Permite usar atributos de enlace de datos como BindProperty.
using Microsoft.AspNetCore.Mvc;
// Permite que esta clase funcione como modelo de una página Razor.
using Microsoft.AspNetCore.Mvc.RazorPages;
// Permite usar listas y diccionarios.
using System.Collections.Generic;
// Permite usar atributos de validación y formato.
using System.ComponentModel.DataAnnotations;
// Permite ordenar las frecuencias.
using System.Linq;
// Permite trabajar con Rune y codificar texto.
using System.Text;

namespace Huffman.Pages
{
    // Controla los datos y el procesamiento de la página principal.
    public class IndexModel : PageModel
    {
        // Recibe desde el formulario el texto que escribe el usuario.
        [BindProperty]
        // Conserva espacios en blanco al recibir el texto.
        [DisplayFormat(ConvertEmptyStringToNull = false)]
        public string? TextoEntrada { get; set; } = "";

        // Guarda cada carácter y la cantidad de veces que aparece.
        public List<KeyValuePair<Rune, int>> Frecuencias { get; set; } = new();

        // Guarda la raíz del árbol construido.
        public NodoHuffman? Raiz { get; set; }

        // Guarda el código binario correspondiente a cada carácter.
        public Dictionary<Rune, string> Codigos { get; set; } = new();

        // Guarda el mensaje convertido a bits.
        public string TextoCodificado { get; set; } = "";

        // Guarda los bits del texto original.
        public int BitsOriginales { get; set; }

        // Guarda la cantidad de bits producida por Huffman.
        public int BitsComprimidos { get; set; }

        // Guarda el porcentaje de reducción de bits.
        public double PorcentajeReduccion { get; set; }

        // Devuelve el valor ASCII, Windows-1252 o Unicode del carácter.
        public string ObtenerValorCaracter(Rune caracter)
        {
            // Si es ASCII estándar, devuelve su valor ASCII.
            if (caracter.Value <= 127)
            {
                return $"{caracter.Value} (ASCII estándar)";
            }

            try
            {
                // Habilita la codificación Windows-1252.
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                // Configura Windows-1252 para avisar si no puede representar el carácter.
                Encoding windows1252 = Encoding.GetEncoding(
                    1252,
                    EncoderFallback.ExceptionFallback,
                    DecoderFallback.ExceptionFallback
                );

                // Convierte el carácter a su byte Windows-1252.
                byte[] bytes = windows1252.GetBytes(caracter.ToString());

                return $"{bytes[0]} (Windows-1252 extendido)";
            }
            // Si Windows-1252 no representa el carácter, usa su valor Unicode.
            catch (EncoderFallbackException)
            {
                return $"U+{caracter.Value:X4} (Unicode)";
            }
        }

        // Procesa el formulario cuando el usuario presiona Ejecutar.
        public void OnPost()
        {
            // Guarda el texto recibido; si es null, lo convierte en una cadena vacía.
            string texto = TextoEntrada ?? "";

            // Rechaza una entrada vacía, pero permite uno o varios espacios.
            if (string.IsNullOrEmpty(texto))
            {
                // Agrega un mensaje de error para mostrarlo junto al campo.
                ModelState.AddModelError(
                    nameof(TextoEntrada),
                    "Escribe al menos un carácter."
                );

                return;
            }

            // Detiene el proceso si hay otros errores de validación.
            if (!ModelState.IsValid)
                return;

            // Crea el diccionario donde contará cada carácter.
            Dictionary<Rune, int> frecuencias = new();

            // Recorre el texto como caracteres Unicode, incluidos los emojis.
            foreach (Rune caracter in texto.EnumerateRunes())
            {
                // Aumenta la frecuencia si ya apareció o la inicia en uno.
                frecuencias[caracter] =
                    frecuencias.GetValueOrDefault(caracter) + 1;
            }

            // Ordena la tabla de menor a mayor frecuencia y luego por valor Unicode.
            Frecuencias = frecuencias
                .OrderBy(x => x.Value)
                .ThenBy(x => x.Key.Value)
                .ToList();

            // Construye el árbol usando las frecuencias calculadas.
            ArbolHuffman arbol = new();
            Raiz = arbol.Construir(frecuencias);

            // Genera un código binario para cada carácter del árbol.
            CodificadorHuffman codificador = new();
            Codigos = codificador.GenerarCodigos(Raiz);

            // Sustituye los caracteres del texto por sus códigos.
            TextoCodificado = codificador.CodificarTexto(
                texto,
                Codigos
            );

            // Calcula el tamaño original en bits usando UTF-8.
            // En ASCII equivale a 8 bits por carácter; los emojis pueden ocupar más.
            BitsOriginales = Encoding.UTF8.GetByteCount(texto) * 8;

            // Cada símbolo de la secuencia codificada representa un bit.
            BitsComprimidos = TextoCodificado.Length;

            // Calcula el porcentaje de reducción si hay bits originales.
            if (BitsOriginales > 0)
            {
                PorcentajeReduccion =
                    (1.0 - (double)BitsComprimidos / BitsOriginales) * 100;
            }
        }
    }
}