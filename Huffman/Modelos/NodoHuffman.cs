// Permite usar Rune para representar caracteres Unicode.
using System.Text;

namespace Huffman.Modelos
{
    // Define la información y las conexiones de cada nodo.
    public class NodoHuffman
    {
        // Guarda el carácter de una hoja.
        public Rune Caracter { get; set; }

        // Guarda la frecuencia del carácter o la suma de los hijos.
        public int Frecuencia { get; set; }

        // Conecta el nodo con su hijo izquierdo, asociado al bit 0.
        public NodoHuffman? Izquierdo { get; set; }

        // Conecta el nodo con su hijo derecho, asociado al bit 1.
        public NodoHuffman? Derecho { get; set; }

        // Indica si el nodo es una hoja y no tiene hijos.
        public bool EsHoja()
        {
            return Izquierdo == null && Derecho == null;
        }
    }
}