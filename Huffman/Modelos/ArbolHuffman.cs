using System.Collections.Generic;
using System.Linq;

namespace Huffman.Modelos
{
    public class ArbolHuffman
    {
        public NodoHuffman? Construir(
            Dictionary<char, int> frecuencias)
        {
            List<NodoHuffman> nodos = new List<NodoHuffman>();

            foreach (var elemento in frecuencias.OrderBy(x => x.Key))
            {
                nodos.Add(new NodoHuffman
                {
                    Caracter = elemento.Key,
                    Frecuencia = elemento.Value
                });
            }

            if (nodos.Count == 0)
                return null;

            while (nodos.Count > 1)
            {
                nodos = nodos
                    .OrderBy(n => n.Frecuencia)
                    .ToList();

                NodoHuffman izquierdo = nodos[0];
                NodoHuffman derecho = nodos[1];

                NodoHuffman padre = new NodoHuffman
                {
                    Frecuencia = izquierdo.Frecuencia + derecho.Frecuencia,
                    Izquierdo = izquierdo,
                    Derecho = derecho
                };

                nodos.Remove(izquierdo);
                nodos.Remove(derecho);

                nodos.Add(padre);
            }

            return nodos[0];
        }
    }
}
