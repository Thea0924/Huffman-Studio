// Permite usar el diccionario para guardar un código por carácter.
using System.Collections.Generic;

// Permite trabajar con Rune y construir el texto codificado.
using System.Text;

namespace Huffman.Modelos
{
    // Genera los códigos binarios y codifica el texto.
    public class CodificadorHuffman
    {
        // Obtiene el código de cada carácter recorriendo el árbol.
        public Dictionary<Rune, string> GenerarCodigos(NodoHuffman? raiz)
        {
            var codigos = new Dictionary<Rune, string>();

            RecorrerArbol(raiz, "", codigos);

            return codigos;
        }

        // Recorre el árbol: agrega 0 al ir a la izquierda y 1 al ir a la derecha.
        private void RecorrerArbol(
            NodoHuffman? nodo,
            string codigo,
            Dictionary<Rune, string> codigos)
        {
            // Termina si el nodo no existe.
            if (nodo == null)
                return;

            // Guarda el código al llegar a una hoja.
            if (nodo.EsHoja())
            {
                // Si el árbol tiene un solo carácter, le asigna el código 0.
                codigos[nodo.Caracter] = codigo == "" ? "0" : codigo;
                return;
            }

            // Continúa por la rama izquierda agregando 0.
            RecorrerArbol(nodo.Izquierdo, codigo + "0", codigos);

            // Continúa por la rama derecha agregando 1.
            RecorrerArbol(nodo.Derecho, codigo + "1", codigos);
        }

        // Reemplaza cada carácter del texto por su código binario.
        public string CodificarTexto(
            string texto,
            Dictionary<Rune, string> codigos)
        {
            var resultado = new StringBuilder();

            // Lee cada carácter Unicode y agrega su código sin cambiar el orden.
            foreach (Rune caracter in texto.EnumerateRunes())
                resultado.Append(codigos[caracter]);

            return resultado.ToString();
        }
    }
}