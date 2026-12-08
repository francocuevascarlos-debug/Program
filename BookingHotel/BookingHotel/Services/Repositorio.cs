using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace BookingHotel.Services
{
    // CRUD genérico sobre un nodo de Realtime Database
    public class Repositorio<T> where T : class
    {
        readonly FirebaseService fb;
        readonly string nodo;
        readonly Func<T, string> clave;
        readonly Action<T, string> asignarClave;

        public Repositorio(FirebaseService fb, string nodo, Func<T, string> clave,
                           Action<T, string> asignarClave = null)
        {
            this.fb = fb; this.nodo = nodo; this.clave = clave; this.asignarClave = asignarClave;
        }

        // Firebase devuelve un arreglo (en vez de un objeto) cuando las claves son 1,2,3...
        // por eso se leen los dos formatos.
        public async Task<List<T>> ListarAsync()
        {
            var tok = await fb.Leer<JToken>(nodo);
            var lista = new List<T>();
            if (tok == null) return lista;
            var obj = tok as JObject;
            var arr = tok as JArray;
            if (obj != null)
            {
                foreach (var p in obj.Properties())
                    if (p.Value.Type == JTokenType.Object) lista.Add(Crear(p.Value, p.Name));
            }
            else if (arr != null)
            {
                for (int i = 0; i < arr.Count; i++)
                    if (arr[i].Type == JTokenType.Object) lista.Add(Crear(arr[i], i.ToString()));
            }
            return lista;
        }

        public async Task<T> ObtenerAsync(string id)
        {
            var tok = await fb.Leer<JToken>(nodo + "/" + id);
            if (tok == null || tok.Type != JTokenType.Object) return null;
            return Crear(tok, id);
        }

        public Task GuardarAsync(T entidad) => fb.Guardar(nodo + "/" + clave(entidad), entidad);
        public Task EliminarAsync(T entidad) => fb.Eliminar(nodo + "/" + clave(entidad));
        public Task EliminarPorIdAsync(string id) => fb.Eliminar(nodo + "/" + id);

        T Crear(JToken token, string id)
        {
            var e = token.ToObject<T>();
            if (asignarClave != null) asignarClave(e, id);
            return e;
        }
    }
}
