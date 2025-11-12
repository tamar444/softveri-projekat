using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using View.Exceptions;
using Common;
using System.Text.Json.Serialization;
using Domain;
using Microsoft.VisualBasic.ApplicationServices;
using System.Diagnostics;

namespace View
{
    internal class Communication
    {
        private Socket socket;
        #region singleton
        private volatile static Communication instance;
        private static object _lock = new object();

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            ReferenceHandler = ReferenceHandler.Preserve,
            PropertyNameCaseInsensitive = true,
            MaxDepth = 256
        };

        public static Communication Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (_lock)
                    {
                        if (instance == null)
                        {
                            instance = new Communication();
                        }
                    }
                }
                return instance;
            }
        }

        private Communication()
        {
        }
        #endregion

        private NetworkStream stream;
        private StreamWriter writer;
        private StreamReader reader;

        public bool IsConnected => socket?.Connected == true;

        public void Connect()
        {
            try
            {
                if (socket == null || !IsConnected)
                {
                    socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    socket.Connect("127.0.0.1", 9999);
                    stream = new NetworkStream(socket);
                    reader = new StreamReader(stream);
                    writer = new StreamWriter(stream) { AutoFlush = true };
                }

            }
            catch (SocketException ex)
            {
                if (Form.ActiveForm is FrmLogin)
                {
                    throw;
                }
                throw new ServerCommunicationException("Connection failed: " + ex);
            }
            catch (ObjectDisposedException ex)
            {
                throw new ServerCommunicationException("Connection closed: " + ex);
            }
        }

        private void SendRequest<T>(Operation operation, T? requestObject = null) where T : class
        {
            try
            {
                Connect();
                Request<T> request = new Request<T>
                {
                    Operation = operation,
                    RequestObject = requestObject
                };
                string jsonRequest = JsonSerializer.Serialize(request);
                writer.WriteLine(jsonRequest);
            }
            catch (IOException ex)
            {

                throw new ServerCommunicationException(ex.Message);
            }
        }
        private T HandleResponse<T>()
        {
            string jsonResponse = reader.ReadLine();
            if (string.IsNullOrEmpty(jsonResponse))
                throw new SystemOperationException("Empty response from server");
            Response<T> response = JsonSerializer.Deserialize<Response<T>>(jsonResponse, JsonOptions);
            if (response.IsSuccessful)
            {
                return response.Result;
            }
            throw new SystemOperationException(response.Message);
        }


        internal Kustos Login(Kustos k)
        {
            SendRequest<Kustos>(Operation.Login, k);
            return HandleResponse<Kustos>();
        }


        public List<Posetilac> GetAllPosetioci()
        {
            SendRequest<Posetilac>(Operation.GetAllPosetioci);
            return HandleResponse<List<Posetilac>>();
        }

        public List<Kustos> GetAllKustosi()
        {
            SendRequest<Kustos>(Operation.GetAllKustosi);
            return HandleResponse<List<Kustos>>();
        }

        internal IList<EvidencijaPosete> GetAllEvidencije()
        {
            SendRequest<Kustos>(Operation.GetAllEvidencije);
            return HandleResponse<List<EvidencijaPosete>>();
        }

        internal IList<EvidencijaPosete> UcitajEvidencijeSaZahtevom(EvidencijaPosete evidencijaSaKriterijumom)
        {
            SendRequest<EvidencijaPosete>(Operation.UcitajEvidencijeSaZahtevom, evidencijaSaKriterijumom);
            return HandleResponse<List<EvidencijaPosete>>();
        }


        internal EvidencijaPosete PretraziEvidenciju(EvidencijaPosete evidencija)
        {
            SendRequest<EvidencijaPosete>(Operation.PretraziEvidenciju, evidencija);
            return HandleResponse<EvidencijaPosete>();
        }

        internal long KreirajEvidenciju(EvidencijaPosete evidencija)
        {
            SendRequest<EvidencijaPosete>(Operation.KreirajEvidenciju, evidencija);
            return HandleResponse<long>();
        }

        //posetioci sk
        internal List<KategorijaPosetioca> UcitajKategorije()
        {
            SendRequest<KategorijaPosetioca>(Operation.GetAllKategorije);
            return HandleResponse<List<KategorijaPosetioca>>();
        }

        internal Posetilac PretraziPosetioca(Posetilac posetilac)
        {
            SendRequest<Posetilac>(Operation.PretraziPosetioca, posetilac);
            return HandleResponse<Posetilac>();
        }

        internal List<Posetilac> UcitajSpecificPosetioce(Posetilac posetilac)
        {
            SendRequest<Posetilac>(Operation.UcitajSpecificPosetioce, posetilac);
            return HandleResponse<List<Posetilac>>();
        }

        internal void PromeniPosetioca(Posetilac posetilac)
        {
            SendRequest<Posetilac>(Operation.PromeniPosetioca, posetilac);
            HandleResponse<Posetilac>();
        }

        internal void ObrisiPosetioca(Posetilac posetilac)
        {
            SendRequest<Posetilac>(Operation.ObrisiPosetioca, posetilac);
            HandleResponse<object>();
        }


        public void Close()
        {
            try
            {
                if (socket == null || !socket.Connected) return;

                if (writer != null && stream != null && socket.Connected)
                {

                    SendRequest<User>(Operation.End);

                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error during close: {ex.Message}");
            }
            finally
            {
                writer?.Dispose();
                reader?.Dispose();
                stream?.Dispose();
                if (socket != null && socket.Connected)
                {
                    socket.Shutdown(SocketShutdown.Both);
                    socket.Close();
                }

            }
        }

        internal void PromeniEvidenciju(EvidencijaPosete evidencija)
        {
            SendRequest<EvidencijaPosete>(Operation.PromeniEvidenciju, evidencija);
            HandleResponse<EvidencijaPosete>();
        }

        internal IList<Postavka> UcitajPostavke()
        {
            SendRequest<List<Postavka>>(Operation.GetAllPostavke);
            return HandleResponse<List<Postavka>>();
        }

        internal Postavka PretraziPostavku(Postavka postavka)
        {
            SendRequest<Postavka>(Operation.PretraziPostavku, postavka);
            return HandleResponse<Postavka>();
        }

        internal long KreirajPosetioca(Posetilac p)
        {
            SendRequest<Posetilac>(Operation.KreirajPosetioca, p);
            return HandleResponse<long>();
        }

        internal void UbaciKategoriju(KategorijaPosetioca kategorija)
        {
            SendRequest<KategorijaPosetioca>(Operation.UbaciKategoriju, kategorija);
            HandleResponse<KategorijaPosetioca>();
        }
    }
}