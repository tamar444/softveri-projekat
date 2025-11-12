using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Common;
using Domain;
using ApplicationLogic;
using System.Text.Json.Serialization;
using System.Diagnostics;
using View.Exceptions;


namespace Server
{
    public class ClientHandler
    {
        private Socket socket;
        private NetworkStream stream;
        private StreamReader reader;
        private StreamWriter writer;
        public EventHandler LoggedOutClient;
        bool end = false;

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.Preserve,
            PropertyNameCaseInsensitive = true,
            MaxDepth = 256
        };

        public ClientHandler(Socket socket)
        {
            this.socket = socket;
            stream = new NetworkStream(socket);
            reader = new StreamReader(stream);
            writer = new StreamWriter(stream) { AutoFlush = true };
        }

        public void HandleRequests()
        {
            try
            {
                while (!end)
                {
                    Request request = GetRequest();
                    if (request == null) break;

                    if (request.Operation == Operation.End)
                        break;

                    WriteResponse(request);
                }
            }
            catch (InvalidCastException invalidEx)
            {
                MessageBox.Show("Invalid Cast! " + invalidEx);
            }
            catch (IOException ex)
            {
                Debug.WriteLine(">>>" + ex.Message);
            }
            catch (SystemOperationException ex)
            {
                Debug.WriteLine(">>>" + ex.Message);
            }
            catch (JsonException ex)
            {
                var errorResponse = new Response
                {
                    IsSuccessful = false,
                    Message = "Invalid request format"
                };
                string errorJson = JsonSerializer.Serialize(errorResponse);
                writer.WriteLine(errorJson);
                stream.Flush();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(">>>> " + ex.Message);
            }
            finally
            {
                CloseSocket();
            }
        }

        private Request GetRequest()
        {
            string jsonRequest = reader.ReadLine();
            return JsonSerializer.Deserialize<Request>(jsonRequest);
        }

        public Tuple<Response<T>, T> DeserializeTupleDomain<T>(Request request)
        {
            Response<T> responseT = new Response<T>();
            var element = (JsonElement)request.RequestObject;
            T t = JsonSerializer.Deserialize<T>(element);
            return new Tuple<Response<T>, T>(responseT, t);
        }
        public Tuple<Response<List<T>>, T> DeserializeTupleListDomain<T>(Request request)
        {
            Response<List<T>> responseT = new Response<List<T>>();
            var element = (JsonElement)request.RequestObject;
            T t = JsonSerializer.Deserialize<T>(element);
            return new Tuple<Response<List<T>>, T>(responseT, t);
        }

        public void SendResponse<T>(Response<T> result, string errorMessage)
        {
            if (result == null)
            {
                result.IsSuccessful = false;
                result.Message = errorMessage;
            }

            string jsonResponseProducts = JsonSerializer.Serialize(result, JsonOptions);
            writer.WriteLine(jsonResponseProducts);
        }

        public void MakeResponse<T>(Request request, Action<T> funkcija, string errorMessage)
        {
            (Response<T> response, T entity) = DeserializeTupleDomain<T>(request);
            funkcija(entity);
            SendResponse(response, errorMessage);
        }

        public void MakeResponseKreiraj<T>(Request request, Func<T, long> funkcija, string errorMessage)
        {
            Response<long> response = new Response<long>();
            var element = (JsonElement)request.RequestObject;
            T requestObj = JsonSerializer.Deserialize<T>(element);

            response.Result = funkcija(requestObj);
            SendResponse(response, errorMessage);
        }

        public void MakeResponse<T>(Request request, Func<T, T> funkcija, string errorMessage)
        {
            (Response<T> response, T entity) = DeserializeTupleDomain<T>(request);
            response.Result = funkcija(entity);
            SendResponse(response, errorMessage);
        }

        public void MakeResponse<T>(Func<List<T>> ucitajFunkcija, string errorMessage)
        {
            Response<List<T>> response = new Response<List<T>>();
            response.Result = ucitajFunkcija();
            SendResponse(response, errorMessage);
        }

        public void MakeResponseList<T>(Request request, Func<T, List<T>> ucitajFunkcija, string errorMessage)
        {
            (Response<List<T>> response, T entity) = DeserializeTupleListDomain<T>(request);

            if (entity is IJoinEntity joinEntity && joinEntity.JoinParameters != null)
            {
                joinEntity.JoinParameters = FixJoinParameters(joinEntity.JoinParameters);
            }

            response.Result = ucitajFunkcija(entity);
            SendResponse(response, errorMessage);
        }



        private void WriteResponse(Request request)
        {
            switch (request.Operation)
            {
                case Operation.Login:
                    HandleLogin(request);
                    break;

                case Operation.GetAllKustosi:
                    MakeResponse(Controller.Instance.GetAllKustosi, "Greska pri vracanju liste kustosa!");
                    break;
                case Operation.GetAllPosetioci:
                    MakeResponse(Controller.Instance.GetAllPosetioci, "Greska pri vracanju liste posetilaca!");
                    break;
                case Operation.GetAllEvidencije:
                    MakeResponse(Controller.Instance.GetAllEvidencije, "Greska pri vracanju liste evidencija!");
                    break;
                case Operation.GetAllPostavke:
                    MakeResponse(Controller.Instance.GetAllPostavke, "Greska pri vracanju liste postavki!");
                    break;
                case Operation.GetAllKategorije:
                    MakeResponse(Controller.Instance.GetAllKategorije, "Greska pri vracanju liste kategorija!");
                    break;
                case Operation.UcitajEvidencijeSaZahtevom:
                    MakeResponseList<EvidencijaPosete>(request, Controller.Instance.UcitajEvidencijeSaZahtevom, "Greska pri vracanju evidencija");
                    break;
                case Operation.UcitajSpecificPosetioce:
                    MakeResponseList<Posetilac>(request, Controller.Instance.UcitajSpecificPosetioce, "Greska pri vracanju posetioca");
                    break;
                case Operation.PretraziEvidenciju:
                    MakeResponse<EvidencijaPosete>(request, Controller.Instance.PretraziEvidencijaPosete, "Greska pri vracanju evidencije");
                    break;
                case Operation.PretraziPostavku:
                    MakeResponse<Postavka>(request, Controller.Instance.PretraziPostavku, "Greska pri vracanju postavke");
                    break;
                case Operation.PretraziPosetioca:
                    MakeResponse<Posetilac>(request, Controller.Instance.PretraziPosetioca, "Greska pri vracanju posetioca");
                    break;
                case Operation.PretraziKustosa:
                    MakeResponse<Kustos>(request, Controller.Instance.PretraziKustosa, "Greska pri vracanju kustosa");
                    break;
                case Operation.PromeniEvidenciju:
                    MakeResponse<EvidencijaPosete>(request, Controller.Instance.PromeniEvidenciju, "Greska pri izmeni evidencije!");
                    break;
                case Operation.PromeniPosetioca:
                    MakeResponse<Posetilac>(request, Controller.Instance.PromeniPosetioca, "Greska pri izmeni postioca!");
                    break;
                case Operation.KreirajEvidenciju:
                    MakeResponseKreiraj<EvidencijaPosete>(request, Controller.Instance.KreirajEvidenciju, "Greska pri kreiranju evidencije!");
                    break;
                case Operation.KreirajPosetioca:
                    MakeResponseKreiraj<Posetilac>(request, Controller.Instance.KreirajPosetioca, "Greska pri kreiranju posetioca!");
                    break;
                case Operation.UbaciKategoriju:
                    MakeResponse<KategorijaPosetioca>(request, Controller.Instance.UbaciKategoriju, "Greska pri ubacivanju nove kategorije");
                    break;
                case Operation.ObrisiPosetioca:
                    MakeResponse<Posetilac>(request, Controller.Instance.ObrisiPosetioca, "Greska pri brisanju odabranog posetioca");
                    break;


                case Operation.End:
                    end = true;
                    break;

                default:
                    SendError("Nepoznata operacija!");
                    break;
            }
        }

        public static Dictionary<string, object> FixJoinParameters(Dictionary<string, object> original)
        {
            var fixedDict = new Dictionary<string, object>();

            foreach (var kvp in original)
            {
                if (kvp.Value is JsonElement je)
                {
                    if (je.ValueKind == JsonValueKind.Number && je.TryGetInt32(out int intVal))
                        fixedDict[kvp.Key] = intVal;
                    else if (je.ValueKind == JsonValueKind.String)
                        fixedDict[kvp.Key] = je.GetString();
                    else if (je.ValueKind == JsonValueKind.True || je.ValueKind == JsonValueKind.False)
                        fixedDict[kvp.Key] = je.GetBoolean();
                    else if (je.ValueKind == JsonValueKind.Null)
                        fixedDict[kvp.Key] = DBNull.Value;
                    else
                        throw new Exception($"Unhandled JsonElement value kind: {je.ValueKind}");
                }
                else
                {
                    fixedDict[kvp.Key] = kvp.Value;
                }
            }

            return fixedDict;
        }

        private void HandleLogin(Request request)
        {
            try
            {
                var element = (JsonElement)request.RequestObject;
                Kustos k = JsonSerializer.Deserialize<Kustos>(element);

                var response = new Response<Kustos>();
                response.Result = Controller.Instance.Login(k);
                response.IsSuccessful = response.Result != null;

                if (!response.IsSuccessful)
                    response.Message = "Neispravni kredencijali!";

                string jsonResponse = JsonSerializer.Serialize(response);
                writer.WriteLine(jsonResponse);
            }
            catch (Exception ex)
            {
                SendError("Greška pri logovanju: " + ex.Message);
            }
        }

        private void SendError(string message)
        {
            var response = new Response
            {
                IsSuccessful = false,
                Message = message
            };

            string jsonResponse = JsonSerializer.Serialize(response);
            writer.WriteLine(jsonResponse);
        }

        private object lockobject = new object();
        internal void CloseSocket()
        {
            lock (lockobject)
            {
                if (socket != null)
                {
                    end = true;
                    writer?.Dispose();
                    reader?.Dispose();
                    stream?.Dispose();
                    socket.Shutdown(SocketShutdown.Both);
                    socket.Close();
                    socket = null;
                    LoggedOutClient?.Invoke(this, EventArgs.Empty);
                }
            }
        }


    }
}
