using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using Huffman.Modelos;

namespace Huffman.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public string TextoEntrada { get; set; } = "";

        public List<KeyValuePair<char, int>> Frecuencias { get; set; } = new();

        public NodoHuffman? Raiz { get; set; }
        public Dictionary<char, string> Codigos { get; set; } = new();

        public string TextoCodificado { get; set; } = "";
        public int BitsOriginales { get; set; }

        public int BitsComprimidos { get; set; }

        public double PorcentajeReduccion { get; set; }

        public void OnGet()
        {
        }

        public void OnPost()
        {
            Dictionary<char, int> frecuencias = new Dictionary<char, int>();

            foreach (char caracter in TextoEntrada)
            {
                if (frecuencias.ContainsKey(caracter))
                {
                    frecuencias[caracter]++;
                }
                else
                {
                    frecuencias[caracter] = 1;
                }
            }

            Frecuencias = frecuencias
                .OrderBy(x => x.Value)
                .ThenBy(x => x.Key)
                .ToList();

            ArbolHuffman arbol = new ArbolHuffman();

            Raiz = arbol.Construir(frecuencias);

            CodificadorHuffman codificador = new CodificadorHuffman();

            Codigos = codificador.GenerarCodigos(Raiz);

            TextoCodificado = codificador.CodificarTexto(
                TextoEntrada,
                Codigos
            );

            BitsOriginales = TextoEntrada.Length * 8;

            BitsComprimidos = TextoCodificado.Length;

            if (BitsOriginales > 0)
            {
                PorcentajeReduccion =
                    (1.0 - (double)BitsComprimidos / BitsOriginales) * 100;
            }
        }
    }
}