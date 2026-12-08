using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Xamarin.Essentials;

namespace BookingHotel.Services
{
    public class FirebaseException : Exception
    {
        public string Detalle { get; }
        public FirebaseException(string mensaje, string detalle) : base(mensaje) { Detalle = detalle; }
    }

    // Conexión con Firebase Authentication y Realtime Database (API REST)
    public class FirebaseService
    {
        
        const string ApiKey = "AIzaSyDuG5cuvsnmb3VGG0amSfi8C4UWDdpJj4A";
        const string Db = "https://booking-hotel-5f1ce-default-rtdb.firebaseio.com";  // sin / final

        static readonly HttpClient http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
        static readonly JsonSerializerSettings SinNulos =
            new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore };

        string idToken;
        DateTime vence;
        public string Uid { get; private set; }
        public bool SesionActiva => Uid != null;

        // ---------- Autenticación ----------
        public Task Registrar(string email, string clave) => Autenticar("signUp", email, clave);
        public Task IniciarSesion(string email, string clave) => Autenticar("signInWithPassword", email, clave);

        async Task Autenticar(string accion, string email, string clave)
        {
            var url = "https://identitytoolkit.googleapis.com/v1/accounts:" + accion + "?key=" + ApiKey;
            var body = JsonConvert.SerializeObject(new { email, password = clave, returnSecureToken = true });
            var r = JObject.Parse(await Enviar(HttpMethod.Post, url, body));
            idToken = (string)r["idToken"];
            Uid = (string)r["localId"];
            vence = DateTime.UtcNow.AddSeconds((int)r["expiresIn"] - 60);
            await SecureStorage.SetAsync("refresh", (string)r["refreshToken"]);
        }

        public async Task RenovarSesion()
        {
            var refresh = await SecureStorage.GetAsync("refresh");
            if (refresh == null) throw new FirebaseException("Inicie sesión de nuevo.", "");
            var form = new FormUrlEncodedContent(new Dictionary<string, string>
                { { "grant_type", "refresh_token" }, { "refresh_token", refresh } });
            HttpResponseMessage res;
            try { res = await http.PostAsync("https://securetoken.googleapis.com/v1/token?key=" + ApiKey, form); }
            catch (Exception) { throw new FirebaseException("No hay conexión con el servidor.", ""); }
            var txt = await res.Content.ReadAsStringAsync();
            if (!res.IsSuccessStatusCode) throw new FirebaseException("Inicie sesión de nuevo.", txt);
            var r = JObject.Parse(txt);
            idToken = (string)r["id_token"];
            Uid = (string)r["user_id"];
            vence = DateTime.UtcNow.AddSeconds((int)r["expires_in"] - 60);
            await SecureStorage.SetAsync("refresh", (string)r["refresh_token"]);
        }

        public void CerrarSesion()
        {
            idToken = null; Uid = null;
            SecureStorage.Remove("refresh");
        }

        // ---------- Realtime Database (CRUD) ----------
        public async Task<T> Leer<T>(string ruta, string query = "")
        {
            var txt = await Solicitar(HttpMethod.Get, ruta, query, null);
            return JsonConvert.DeserializeObject<T>(txt);   // "null" -> null
        }

        // Crear o reemplazar el valor de una ruta
        public Task Guardar(string ruta, object valor) =>
            Solicitar(HttpMethod.Put, ruta, "", JsonConvert.SerializeObject(valor, SinNulos));

        public Task Eliminar(string ruta) =>
            Solicitar(HttpMethod.Delete, ruta, "", null);

        // Varias rutas a la vez: o se guardan todas o ninguna (un valor null borra esa ruta)
        public Task Actualizar(Dictionary<string, object> cambios) =>
            Solicitar(new HttpMethod("PATCH"), "", "", JsonConvert.SerializeObject(cambios));

        async Task<string> Solicitar(HttpMethod metodo, string ruta, string query, string json)
        {
            if (idToken == null || DateTime.UtcNow >= vence) await RenovarSesion();
            var url = $"{Db}/{ruta}.json?auth={idToken}{query}";
            return await Enviar(metodo, url, json);
        }

        static async Task<string> Enviar(HttpMethod metodo, string url, string json)
        {
            try
            {
                var req = new HttpRequestMessage(metodo, url);
                if (json != null) req.Content = new StringContent(json, Encoding.UTF8, "application/json");
                var res = await http.SendAsync(req);
                var txt = await res.Content.ReadAsStringAsync();
                if (!res.IsSuccessStatusCode) throw new FirebaseException(Traducir(txt), txt);
                return txt;
            }
            catch (FirebaseException) { throw; }
            catch (TaskCanceledException) { throw new FirebaseException("Tiempo de espera agotado. Revise su conexión.", ""); }
            catch (HttpRequestException) { throw new FirebaseException("No hay conexión con el servidor.", ""); }
        }

        static string Traducir(string txt)
        {
            if (txt.Contains("EMAIL_EXISTS")) return "Ese correo ya está registrado.";
            if (txt.Contains("INVALID_LOGIN_CREDENTIALS") || txt.Contains("INVALID_PASSWORD")
                || txt.Contains("EMAIL_NOT_FOUND")) return "Correo o contraseña incorrectos.";
            if (txt.Contains("WEAK_PASSWORD")) return "La contraseña debe tener al menos 6 caracteres.";
            if (txt.Contains("INVALID_EMAIL")) return "El correo no es válido.";
            if (txt.Contains("TOO_MANY_ATTEMPTS")) return "Demasiados intentos. Espere un momento.";
            if (txt.Contains("USER_DISABLED")) return "Esta cuenta está deshabilitada.";
            if (txt.Contains("API key not valid") || txt.Contains("API_KEY_INVALID")) return "La clave de API no es válida.";
            if (txt.Contains("Permission denied")) return "No tiene permiso para esta operación.";
            return "Error del servidor: " + (txt.Length > 120 ? txt.Substring(0, 120) : txt);
        }
    }
}
