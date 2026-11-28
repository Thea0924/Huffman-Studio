using System.Collections.Generic;

namespace Huffman.Modelos
{
    public class CodificadorHuffman
    {
        public Dictionary<char, string> GenerarCodigos(NodoHuffman? raiz)
        {
            Dictionary<char, string> codigos = new Dictionary<char, string>();

            RecorrerArbol(raiz, "", codigos);

            return codigos;
        }

        private void RecorrerArbol(
            NodoHuffman? nodo,
            string codigo,
            Dictionary<char, string> codigos)
        {
            if (nodo == null)
                return;

            if (nodo.EsHoja())
            {
                codigos[nodo.Caracter] =
                    codigo == "" ? "0" : codigo;

                return;
            }

            RecorrerArbol(nodo.Izquierdo, codigo + "0", codigos);
            RecorrerArbol(nodo.Derecho, codigo + "1", codigos);
        }

        public string CodificarTexto(
            string texto,
            Dictionary<char, string> codigos)
        {
            string resultado = "";

            foreach (char caracter in texto)
            {
                resultado += codigos[caracter];
            }

            return resultado;
        }
    }
}