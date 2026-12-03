/*
Este archivo define un modelo de página de ASP.NET Core.
OnGet se ejecutaría al recibir una solicitud GET, pero está vacío.
El partial _NodoArbol.cshtml usa NodoHuffman como modelo, así que esta clase
no participa en la representación del árbol.
*/
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Huffman.Pages.Shared
{
    public class _NodoArbolModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
