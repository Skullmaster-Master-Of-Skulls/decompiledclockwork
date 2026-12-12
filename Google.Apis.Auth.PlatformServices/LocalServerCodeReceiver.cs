using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Google.Apis.Auth.OAuth2.Requests;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Logging;

namespace Google.Apis.Auth.OAuth2
{
	/// <summary>
	/// OAuth 2.0 verification code receiver that runs a local server on a free port and waits for a call with the 
	/// authorization verification code.
	/// </summary>
	// Token: 0x02000006 RID: 6
	public class LocalServerCodeReceiver : ICodeReceiver
	{
		/// <inheritdoc />
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000026EC File Offset: 0x000008EC
		public string RedirectUri
		{
			get
			{
				if (!string.IsNullOrEmpty(this.redirectUri))
				{
					return this.redirectUri;
				}
				return this.redirectUri = string.Format("http://localhost:{0}/authorize/", LocalServerCodeReceiver.GetRandomUnusedPort());
			}
		}

		/// <inheritdoc />
		// Token: 0x06000027 RID: 39 RVA: 0x0000272C File Offset: 0x0000092C
		public async Task<AuthorizationCodeResponseUrl> ReceiveCodeAsync(AuthorizationCodeRequestUrl url, CancellationToken taskCancellationToken)
		{
			string text = url.Build().ToString();
			AuthorizationCodeResponseUrl authorizationCodeResponseUrl;
			using (HttpListener listener = this.StartListener())
			{
				LocalServerCodeReceiver.Logger.Debug("Open a browser with \"{0}\" URL", new object[] { text });
				bool browserOpenedOk;
				try
				{
					browserOpenedOk = this.OpenBrowser(text);
				}
				catch (Exception ex)
				{
					LocalServerCodeReceiver.Logger.Error(ex, "Failed to launch browser with \"{0}\" for authorization", new object[] { text });
					throw new NotSupportedException(string.Format("Failed to launch browser with \"{0}\" for authorization. See inner exception for details.", text), ex);
				}
				if (!browserOpenedOk)
				{
					LocalServerCodeReceiver.Logger.Error("Failed to launch browser with \"{0}\" for authorization; platform not supported.", new object[] { text });
					throw new NotSupportedException(string.Format("Failed to launch browser with \"{0}\" for authorization; platform not supported.", text));
				}
				authorizationCodeResponseUrl = await this.GetResponseFromListener(listener, taskCancellationToken).ConfigureAwait(false);
			}
			return authorizationCodeResponseUrl;
		}

		/// <summary>Returns a random, unused port.</summary>
		// Token: 0x06000028 RID: 40 RVA: 0x00002784 File Offset: 0x00000984
		private static int GetRandomUnusedPort()
		{
			TcpListener tcpListener = new TcpListener(IPAddress.Loopback, 0);
			int port;
			try
			{
				tcpListener.Start();
				port = ((IPEndPoint)tcpListener.LocalEndpoint).Port;
			}
			finally
			{
				tcpListener.Stop();
			}
			return port;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000027D0 File Offset: 0x000009D0
		private HttpListener StartListener()
		{
			HttpListener httpListener = new HttpListener();
			httpListener.Prefixes.Add(this.RedirectUri);
			httpListener.Start();
			return httpListener;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000027F0 File Offset: 0x000009F0
		private async Task<AuthorizationCodeResponseUrl> GetResponseFromListener(HttpListener listener, CancellationToken ct)
		{
			ct.Register(new Action(listener.Stop));
			HttpListenerContext context;
			try
			{
				HttpListenerContext httpListenerContext = await listener.GetContextAsync().ConfigureAwait(false);
				context = httpListenerContext;
			}
			catch (HttpListenerException obj) when (ct.IsCancellationRequested)
			{
				ct.ThrowIfCancellationRequested();
				throw new InvalidOperationException();
			}
			NameValueCollection coll = context.Request.QueryString;
			using (StreamWriter streamWriter = new StreamWriter(context.Response.OutputStream))
			{
				streamWriter.WriteLine("<html>\r\n  <head><title>OAuth 2.0 Authentication Token Received</title></head>\r\n  <body>\r\n    Received verification code. You may now close this window.\r\n    <script type='text/javascript'>\r\n      // This doesn't work on every browser.\r\n      window.setTimeout(function() {\r\n          this.focus();\r\n          window.opener = this;\r\n          window.open('', '_self', ''); \r\n          window.close(); \r\n        }, 1000);\r\n      //if (window.opener) { window.opener.checkToken(); }\r\n    </script>\r\n  </body>\r\n</html>");
				streamWriter.Flush();
			}
			context.Response.OutputStream.Close();
			return new AuthorizationCodeResponseUrl(coll.AllKeys.ToDictionary<string, string, string>((string k) => k, (string k) => coll[k]));
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000283D File Offset: 0x00000A3D
		private bool OpenBrowser(string url)
		{
			Process.Start(url);
			return true;
		}

		// Token: 0x0400000F RID: 15
		private static readonly ILogger Logger = ApplicationContext.Logger.ForType<LocalServerCodeReceiver>();

		/// <summary>The call back request path.</summary>
		// Token: 0x04000010 RID: 16
		internal const string LoopbackCallbackPath = "/authorize/";

		/// <summary>The call back format. Expects one port parameter.</summary>
		// Token: 0x04000011 RID: 17
		internal const string LoopbackCallback = "http://localhost:{0}/authorize/";

		/// <summary>Close HTML tag to return the browser so it will close itself.</summary>
		// Token: 0x04000012 RID: 18
		internal const string ClosePageResponse = "<html>\r\n  <head><title>OAuth 2.0 Authentication Token Received</title></head>\r\n  <body>\r\n    Received verification code. You may now close this window.\r\n    <script type='text/javascript'>\r\n      // This doesn't work on every browser.\r\n      window.setTimeout(function() {\r\n          this.focus();\r\n          window.opener = this;\r\n          window.open('', '_self', ''); \r\n          window.close(); \r\n        }, 1000);\r\n      //if (window.opener) { window.opener.checkToken(); }\r\n    </script>\r\n  </body>\r\n</html>";

		// Token: 0x04000013 RID: 19
		private string redirectUri;

		/// <summary>
		/// An extremely limited HTTP server that can only do exactly what is required
		/// for this use-case.
		/// It can only serve localhost; receive a single GET request; read only the query paremters;
		/// send back a fixed response. Nothing else.
		/// </summary>
		// Token: 0x02000010 RID: 16
		internal class LimitedLocalhostHttpServer : IDisposable
		{
			// Token: 0x06000055 RID: 85 RVA: 0x00003598 File Offset: 0x00001798
			public static LocalServerCodeReceiver.LimitedLocalhostHttpServer Start(string url)
			{
				Uri uri = new Uri(url);
				if (!uri.IsLoopback)
				{
					throw new ArgumentException(string.Format("Url must be loopback, but given: '{0}'", url), "url");
				}
				return new LocalServerCodeReceiver.LimitedLocalhostHttpServer(new TcpListener(IPAddress.Loopback, uri.Port));
			}

			// Token: 0x06000056 RID: 86 RVA: 0x000035DF File Offset: 0x000017DF
			private LimitedLocalhostHttpServer(TcpListener listener)
			{
				this._listener = listener;
				this._cts = new CancellationTokenSource();
				this._listener.Start();
				this.Port = ((IPEndPoint)this._listener.LocalEndpoint).Port;
			}

			// Token: 0x1700000D RID: 13
			// (get) Token: 0x06000057 RID: 87 RVA: 0x0000361F File Offset: 0x0000181F
			public int Port { get; }

			// Token: 0x06000058 RID: 88 RVA: 0x00003628 File Offset: 0x00001828
			public async Task<Dictionary<string, string>> GetQueryParamsAsync(CancellationToken cancellationToken = default(CancellationToken))
			{
				CancellationToken ct = CancellationTokenSource.CreateLinkedTokenSource(this._cts.Token, cancellationToken).Token;
				TcpClient tcpClient = await this._listener.AcceptTcpClientAsync().ConfigureAwait(false);
				Dictionary<string, string> dictionary;
				using (TcpClient client = tcpClient)
				{
					try
					{
						dictionary = await this.GetQueryParamsFromClientAsync(client, ct).ConfigureAwait(false);
					}
					catch (LocalServerCodeReceiver.LimitedLocalhostHttpServer.ServerException ex)
					{
						LocalServerCodeReceiver.LimitedLocalhostHttpServer.Logger.Warning("{0}", new object[] { ex.Message });
						throw;
					}
				}
				return dictionary;
			}

			// Token: 0x06000059 RID: 89 RVA: 0x00003678 File Offset: 0x00001878
			private async Task<Dictionary<string, string>> GetQueryParamsFromClientAsync(TcpClient client, CancellationToken cancellationToken)
			{
				LocalServerCodeReceiver.LimitedLocalhostHttpServer.<>c__DisplayClass13_0 CS$<>8__locals1 = new LocalServerCodeReceiver.LimitedLocalhostHttpServer.<>c__DisplayClass13_0();
				CS$<>8__locals1.cancellationToken = cancellationToken;
				CS$<>8__locals1.stream = client.GetStream();
				CS$<>8__locals1.buffer = new byte[1024];
				CS$<>8__locals1.bufferOfs = 0;
				CS$<>8__locals1.bufferSize = 0;
				Func<Task<char?>> getChar = async delegate
				{
					int num;
					if (CS$<>8__locals1.bufferOfs == CS$<>8__locals1.bufferSize)
					{
						LocalServerCodeReceiver.LimitedLocalhostHttpServer.<>c__DisplayClass13_0 CS$<>8__locals2 = CS$<>8__locals1;
						int bufferSize = CS$<>8__locals2.bufferSize;
						num = await CS$<>8__locals1.stream.ReadAsync(CS$<>8__locals1.buffer, 0, CS$<>8__locals1.buffer.Length, CS$<>8__locals1.cancellationToken).ConfigureAwait(false);
						CS$<>8__locals2.bufferSize = num;
						CS$<>8__locals2 = null;
						if (CS$<>8__locals1.bufferSize == 0)
						{
							return null;
						}
						CS$<>8__locals1.bufferOfs = 0;
					}
					byte[] buffer = CS$<>8__locals1.buffer;
					num = CS$<>8__locals1.bufferOfs;
					CS$<>8__locals1.bufferOfs = num + 1;
					byte b = buffer[num];
					return new char?((char)b);
				};
				string text = await this.ReadRequestLine(getChar).ConfigureAwait(false);
				Dictionary<string, string> requestParams = this.ValidateAndGetRequestParams(text);
				await this.WaitForAllHeaders(getChar).ConfigureAwait(false);
				await this.WriteResponse(CS$<>8__locals1.stream, CS$<>8__locals1.cancellationToken).ConfigureAwait(false);
				return requestParams;
			}

			// Token: 0x0600005A RID: 90 RVA: 0x000036D0 File Offset: 0x000018D0
			private async Task<string> ReadRequestLine(Func<Task<char?>> getChar)
			{
				StringBuilder requestLine = new StringBuilder(256);
				while (requestLine.Length < 256)
				{
					char? c = await getChar().ConfigureAwait(false);
					if (c == null)
					{
						throw new LocalServerCodeReceiver.LimitedLocalhostHttpServer.ServerException("Unexpected end of network stream reading request line.");
					}
					requestLine.Append(c);
					if (requestLine.Length >= 2 && requestLine[requestLine.Length - 2] == '\r' && requestLine[requestLine.Length - 1] == '\n')
					{
						requestLine.Length -= 2;
						return requestLine.ToString();
					}
				}
				throw new LocalServerCodeReceiver.LimitedLocalhostHttpServer.ServerException(string.Format("Request line too long: > {0} bytes.", 256));
			}

			// Token: 0x0600005B RID: 91 RVA: 0x00003718 File Offset: 0x00001918
			private Dictionary<string, string> ValidateAndGetRequestParams(string requestLine)
			{
				string[] array = requestLine.Split(new char[] { ' ' });
				if (array.Length != 3)
				{
					throw new LocalServerCodeReceiver.LimitedLocalhostHttpServer.ServerException("Request line ill-formatted. Should be '<request-method> <request-path> HTTP/1.1'");
				}
				string text = array[0];
				if (text != "GET")
				{
					throw new LocalServerCodeReceiver.LimitedLocalhostHttpServer.ServerException(string.Format("Expected 'GET' request, got '{0}'", text));
				}
				string text2 = array[1];
				if (!text2.StartsWith("/authorize/"))
				{
					throw new LocalServerCodeReceiver.LimitedLocalhostHttpServer.ServerException(string.Format("Expected request path to start '{0}', got '{1}'", "/authorize/", text2));
				}
				string[] array2 = text2.Split(new char[] { '?' });
				if (array2.Length == 1)
				{
					return new Dictionary<string, string>();
				}
				if (array2.Length != 2)
				{
					throw new LocalServerCodeReceiver.LimitedLocalhostHttpServer.ServerException(string.Format("Expected a single '?' in request path, got '{0}'", text2));
				}
				return array2[1].Split(new char[] { '&' }, StringSplitOptions.RemoveEmptyEntries).Select(delegate(string param)
				{
					string[] array3 = param.Split(new char[] { '=' });
					if (array3.Length > 2)
					{
						throw new LocalServerCodeReceiver.LimitedLocalhostHttpServer.ServerException(string.Format("Invalid query parameter: '{0}'", param));
					}
					string text3 = WebUtility.UrlDecode(array3[0]);
					string text4 = ((array3.Length == 2) ? WebUtility.UrlDecode(array3[1]) : "");
					return new
					{
						key = text3,
						value = text4
					};
				}).ToDictionary(x => x.key, x => x.value);
			}

			// Token: 0x0600005C RID: 92 RVA: 0x00003840 File Offset: 0x00001A40
			private async Task WaitForAllHeaders(Func<Task<char?>> getChar)
			{
				int byteCount = 0;
				int lineLength = 0;
				char c = '\0';
				while (byteCount <= 8192)
				{
					char? c2 = await getChar().ConfigureAwait(false);
					if (c2 == null)
					{
						throw new LocalServerCodeReceiver.LimitedLocalhostHttpServer.ServerException("Unexpected end of network stream waiting for headers.");
					}
					int num = (int)c;
					c = c2.Value;
					lineLength++;
					byteCount++;
					if (num == 13 && c == '\n')
					{
						if (lineLength == 2)
						{
							return;
						}
						lineLength = 0;
					}
				}
				throw new LocalServerCodeReceiver.LimitedLocalhostHttpServer.ServerException(string.Format("Headers too long: > {0} bytes.", 8192));
			}

			// Token: 0x0600005D RID: 93 RVA: 0x00003888 File Offset: 0x00001A88
			private async Task WriteResponse(NetworkStream stream, CancellationToken cancellationToken)
			{
				string text = string.Format("HTTP/1.1 200 OK\r\n\r\n{0}", "<html>\r\n  <head><title>OAuth 2.0 Authentication Token Received</title></head>\r\n  <body>\r\n    Received verification code. You may now close this window.\r\n    <script type='text/javascript'>\r\n      // This doesn't work on every browser.\r\n      window.setTimeout(function() {\r\n          this.focus();\r\n          window.opener = this;\r\n          window.open('', '_self', ''); \r\n          window.close(); \r\n        }, 1000);\r\n      //if (window.opener) { window.opener.checkToken(); }\r\n    </script>\r\n  </body>\r\n</html>");
				byte[] bytes = Encoding.ASCII.GetBytes(text);
				await stream.WriteAsync(bytes, 0, bytes.Length, cancellationToken).ConfigureAwait(false);
				await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
			}

			// Token: 0x0600005E RID: 94 RVA: 0x000038D5 File Offset: 0x00001AD5
			public void Dispose()
			{
				this._cts.Cancel();
				this._listener.Stop();
			}

			// Token: 0x04000040 RID: 64
			private const int MaxRequestLineLength = 256;

			// Token: 0x04000041 RID: 65
			private const int MaxHeadersLength = 8192;

			// Token: 0x04000042 RID: 66
			private const int NetworkReadBufferSize = 1024;

			// Token: 0x04000043 RID: 67
			private static ILogger Logger = ApplicationContext.Logger.ForType<LocalServerCodeReceiver.LimitedLocalhostHttpServer>();

			// Token: 0x04000044 RID: 68
			private readonly TcpListener _listener;

			// Token: 0x04000045 RID: 69
			private readonly CancellationTokenSource _cts;

			// Token: 0x02000019 RID: 25
			public class ServerException : Exception
			{
				// Token: 0x0600007B RID: 123 RVA: 0x0000407E File Offset: 0x0000227E
				public ServerException(string msg)
					: base(msg)
				{
				}
			}
		}
	}
}
