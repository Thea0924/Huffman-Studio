// Permite usar listas y diccionarios para guardar los nodos y las frecuencias.
using System.Collections.Generic;

// Permite ordenar los nodos según su frecuencia y su clave de desempate.
using System.Linq;

// Permite usar Rune y las codificaciones Windows-1252 y Unicode.
using System.Text;

namespace Huffman.Modelos
{
    // Construye el árbol de Huffman a partir de las frecuencias de los caracteres.
    public class ArbolHuffman
    {
        // Guarda un nodo junto con los datos que se usan para desempatar.
        private class NodoOrdenado
        {
            public NodoHuffman Nodo { get; set; }
            public int GrupoDesempate { get; set; }
            public int ValorDesempate { get; set; }
            public int Orden { get; set; }

            // Guarda el nodo, su clave de desempate y el orden en que se agregó.
            public NodoOrdenado(
                NodoHuffman nodo,
                int grupoDesempate,
                int valorDesempate,
                int orden)
            {
                Nodo = nodo;
                GrupoDesempate = grupoDesempate;
                ValorDesempate = valorDesempate;
                Orden = orden;
            }
        }

        // Construye el árbol usando el carácter y su frecuencia.
        public NodoHuffman? Construir(Dictionary<Rune, int> frecuencias)
        {
            var nodos = new List<NodoOrdenado>();
            int siguienteOrden = 0;

            // Crea una hoja por carácter y las ordena según su clave de desempate.
            foreach (var elemento in frecuencias
                .OrderBy(x => ObtenerClaveDesempate(x.Key).Grupo)
                .ThenBy(x => ObtenerClaveDesempate(x.Key).Valor))
            {
                var clave = ObtenerClaveDesempate(elemento.Key);

                var hoja = new NodoHuffman
                {
                    Caracter = elemento.Key,
                    Frecuencia = elemento.Value
                };

                nodos.Add(new NodoOrdenado(
                    hoja,
                    clave.Grupo,
                    clave.Valor,
                    siguienteOrden++
                ));
            }

            // Si no hay caracteres, no se puede construir un árbol.
            if (nodos.Count == 0)
                return null;

            // Une nodos hasta que solo quede la raíz.
            while (nodos.Count > 1)
            {
                // Ordena primero por frecuencia; los empates se resuelven
                // con la clave del carácter y luego con el orden de incorporación.
                nodos = nodos
                    .OrderBy(x => x.Nodo.Frecuencia)
                    .ThenBy(x => x.GrupoDesempate)
                    .ThenBy(x => x.ValorDesempate)
                    .ThenBy(x => x.Orden)
                    .ToList();

                // Toma los dos nodos con menor frecuencia.
                var primero = nodos[0];
                var segundo = nodos[1];

                // Crea un nodo padre con la suma de las frecuencias.
                var padre = new NodoHuffman
                {
                    Frecuencia = primero.Nodo.Frecuencia + segundo.Nodo.Frecuencia,
                    Izquierdo = primero.Nodo,
                    Derecho = segundo.Nodo
                };

                // El padre conserva la menor clave de desempate de sus hijos.
                var clavePadre = CompararClaves(
                    (primero.GrupoDesempate, primero.ValorDesempate),
                    (segundo.GrupoDesempate, segundo.ValorDesempate)
                ) <= 0
                    ? (primero.GrupoDesempate, primero.ValorDesempate)
                    : (segundo.GrupoDesempate, segundo.ValorDesempate);

                // Quita los dos nodos usados y agrega el nuevo padre.
                nodos.RemoveRange(0, 2);

                nodos.Add(new NodoOrdenado(
                    padre,
                    clavePadre.Item1,
                    clavePadre.Item2,
                    siguienteOrden++
                ));
            }

            // El único nodo restante es la raíz.
            NodoHuffman raiz = nodos[0].Nodo;

            if (frecuencias.Count > 1)
            {
                // Busca el carácter con mayor frecuencia.
                // Si hay empate, aplica la clave de desempate.
                Rune caracterMasFrecuente = frecuencias
                    .OrderByDescending(x => x.Value)
                    .ThenBy(x => ObtenerClaveDesempate(x.Key).Grupo)
                    .ThenBy(x => ObtenerClaveDesempate(x.Key).Valor)
                    .First()
                    .Key;

                // Si está a la derecha de la raíz, intercambia los subárboles
                // para que su código comience con 0.
                if (ContieneCaracter(raiz.Derecho, caracterMasFrecuente))
                {
                    (raiz.Izquierdo, raiz.Derecho) =
                        (raiz.Derecho, raiz.Izquierdo);
                }
            }

            return raiz;
        }

        // Obtiene la clave usada para ordenar caracteres en caso de empate.
        private (int Grupo, int Valor) ObtenerClaveDesempate(Rune caracter)
        {
            try
            {
                // Habilita la codificación Windows-1252 para ASCII extendido.
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                Encoding windows1252 = Encoding.GetEncoding(
                    1252,
                    EncoderFallback.ExceptionFallback,
                    DecoderFallback.ExceptionFallback
                );

                // Los caracteres representables se ordenan por su valor Windows-1252.
                byte[] bytes = windows1252.GetBytes(caracter.ToString());

                return (0, bytes[0]);
            }
            catch (EncoderFallbackException)
            {
                // Si Windows-1252 no representa el carácter, usa su valor Unicode.
                return (1, caracter.Value);
            }
        }

        // Compara dos claves por grupo y después por valor.
        private int CompararClaves(
            (int Grupo, int Valor) clave1,
            (int Grupo, int Valor) clave2)
        {
            int comparacionGrupo = clave1.Grupo.CompareTo(clave2.Grupo);

            if (comparacionGrupo != 0)
                return comparacionGrupo;

            return clave1.Valor.CompareTo(clave2.Valor);
        }

        // Busca un carácter dentro de un nodo y sus descendientes.
        private bool ContieneCaracter(NodoHuffman? nodo, Rune caracter)
        {
            if (nodo == null)
                return false;

            // Si es una hoja, compara el carácter guardado.
            if (nodo.EsHoja())
                return nodo.Caracter == caracter;

            // Si es un nodo interno, busca en sus dos ramas.
            return ContieneCaracter(nodo.Izquierdo, caracter)
                || ContieneCaracter(nodo.Derecho, caracter);
        }
    }
}
