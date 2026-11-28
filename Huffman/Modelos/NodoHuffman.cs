namespace Huffman.Modelos
{
    public class NodoHuffman
    {
        public char Caracter { get; set; }

        public int Frecuencia { get; set; }

        public NodoHuffman? Izquierdo { get; set; }

        public NodoHuffman? Derecho { get; set; }

        public bool EsHoja()
        {
            return Izquierdo == null && Derecho == null;
        }
    }
}