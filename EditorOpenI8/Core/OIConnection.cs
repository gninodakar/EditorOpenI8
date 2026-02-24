using System;
using System.Net.Sockets;
using System.Text;

namespace EditorOpenI8.Core
{
    public class OIConnection
    {
        // OECGI4 protocol command constants
        private const string DELIM = "\x01";
        private const string CMD_LOGIN = "1";
        private const string CMD_CALL = "3";
        private const string CMD_LOGOFF = "2";
        private const char FM = '\xFE';

        // TCP connection objects
        private TcpClient _client;
        private NetworkStream _stream;
        private bool _connected = false;

        // Connection settings
        private string _server;
        private int _port;
        private string _username;
        private string _password;
        private string _appName;
        private string _engineName;
        private string _procedureName;
        private string _startupFlags;
        private string _shutdownFlags;

        public OIConnection()
        {
            // Default values matching oecgip.ini
            _engineName = "";
            _procedureName = "EDITOR_HANDLER";
            _startupFlags = "65";
            _shutdownFlags = "1";
        }

        /// <summary>
        /// Connects to OpenInsight 8 via TCP socket using OECGI4 protocol
        /// </summary>
        public bool Connect(string server, int port, string username, string password, string appName)
        {
            try
            {
                _server = server;
                _port = port;
                _username = username;
                _password = password;
                _appName = appName;

                // Open TCP connection to OESocketServer
                _client = new TcpClient();
                _client.Connect(_server, _port);
                _stream = _client.GetStream();
                _stream.ReadTimeout = 15000;
                _stream.WriteTimeout = 15000;

                // Build LOGIN message
                string loginMsg = CMD_LOGIN
                    + DELIM + _username
                    + DELIM + _password
                    + DELIM + _appName
                    + DELIM + "2"
                    + DELIM + _engineName
                    + DELIM + _procedureName
                    + DELIM + _startupFlags
                    + DELIM + _shutdownFlags
                    + DELIM + ""
                    + DELIM;

                // Send login and verify response
                string response = SendMessage(loginMsg);
                _connected = (response != null && !response.StartsWith("1"));
                return _connected;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error connecting to OpenInsight: {ex.Message}");
            }
        }

        /// <summary>
        /// Calls EDITOR_HANDLER with a command and parameters
        /// </summary>
        public string CallEditor(string command, params string[] parameters)
        {
            if (!_connected)
                throw new InvalidOperationException("Not connected to OpenInsight 8");

            // Build request using VM (char 253) as separator
            // Format: CMD<VM>PARAM1<VM>PARAM2...
            const char VM = '\xFD';
            string request = command;
            foreach (string param in parameters)
                request += VM + param;

            // Build CALL message
            string callMsg = CMD_CALL
                + DELIM + request
                + FM + "/EDITOR_HANDLER"
                + DELIM;

            string response = SendMessage(callMsg);
            return ParseResponse(response);
        }

        /// <summary>
        /// Disconnects from the OpenInsight engine
        /// </summary>
        public void Disconnect()
        {
            if (_connected)
            {
                try
                {
                    string logoffMsg = CMD_LOGOFF + DELIM;
                    SendMessage(logoffMsg);
                }
                finally
                {
                    _stream?.Close();
                    _client?.Close();
                    _connected = false;
                }
            }
        }

        /// <summary>
        /// Sends a message using OECGI4 protocol with 8-digit length prefix
        /// </summary>
        private string SendMessage(string message)
        {
            try
            {
                // Encode message with 8-digit length prefix
                byte[] msgBytes = Encoding.Default.GetBytes(message);
                string prefix = msgBytes.Length.ToString().PadLeft(8, '0');
                byte[] prefixBytes = Encoding.Default.GetBytes(prefix);

                // Send prefix followed by message
                _stream.Write(prefixBytes, 0, prefixBytes.Length);
                _stream.Write(msgBytes, 0, msgBytes.Length);

                // Read 8-byte length prefix of response
                byte[] lenBuffer = new byte[8];
                FullRead(lenBuffer, 8);
                int responseLen = int.Parse(Encoding.Default.GetString(lenBuffer));

                // Read full response body
                byte[] responseBuffer = new byte[responseLen];
                FullRead(responseBuffer, responseLen);

                return Encoding.Default.GetString(responseBuffer);
            }
            catch (Exception ex)
            {
                throw new Exception($"SendMessage failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Parses the OECGI4 response stripping status and delimiters
        /// </summary>
        private string ParseResponse(string response)
        {
            if (string.IsNullOrEmpty(response))
                return "";

            // Response format: STATUS\x01DATA\x01
            if (response.Length > 2)
                return response.Substring(2, response.Length - 3);

            return "";
        }

        /// <summary>
        /// Reads exactly 'count' bytes from the network stream
        /// </summary>
        private void FullRead(byte[] buffer, int count)
        {
            int totalRead = 0;
            while (totalRead < count)
            {
                int bytesRead = _stream.Read(buffer, totalRead, count - totalRead);
                if (bytesRead == 0)
                    throw new Exception("Connection closed by server");
                totalRead += bytesRead;
            }
        }

        public bool IsConnected => _connected;
    }
}