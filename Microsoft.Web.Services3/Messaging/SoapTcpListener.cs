using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000CF RID: 207
	internal sealed class SoapTcpListener
	{
		// Token: 0x0600066C RID: 1644 RVA: 0x0001B3F6 File Offset: 0x0001A3F6
		internal SoapTcpListener(int port, SoapTcpTransportOptions options)
			: this(new IPEndPoint(IPAddress.Any, port), options)
		{
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0001B40A File Offset: 0x0001A40A
		internal SoapTcpListener(IPAddress address, int port, SoapTcpTransportOptions options)
			: this(new IPEndPoint(address, port), options)
		{
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x0001B41C File Offset: 0x0001A41C
		internal SoapTcpListener(IPEndPoint endpoint, SoapTcpTransportOptions options)
		{
			if (endpoint == null)
			{
				throw new ArgumentNullException("endpoint");
			}
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			this._options = options.Clone() as SoapTcpTransportOptions;
			this._localEP = endpoint;
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0001B47C File Offset: 0x0001A47C
		~SoapTcpListener()
		{
			try
			{
				this.Stop();
			}
			catch
			{
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x0001B4BC File Offset: 0x0001A4BC
		internal bool Active
		{
			get
			{
				return this._active;
			}
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0001B4C4 File Offset: 0x0001A4C4
		internal void AddConnection(SoapTcpConnection connection)
		{
			lock (this._syncRoot)
			{
				if (!this._active)
				{
					throw new InvalidOperationException(SR.GetString("WSE2139"));
				}
				this._connections.Add(connection);
			}
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0001B520 File Offset: 0x0001A520
		internal void AddReference()
		{
			Interlocked.Increment(ref this._refCount);
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0001B530 File Offset: 0x0001A530
		internal IAsyncResult BeginAccept(AsyncCallback callback, object state)
		{
			IAsyncResult asyncResult;
			lock (this._syncRoot)
			{
				if (!this._active)
				{
					throw new InvalidOperationException(SR.GetString("WSE2140"));
				}
				asyncResult = this._socket.BeginAccept(callback, state);
			}
			return asyncResult;
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x0001B58C File Offset: 0x0001A58C
		internal Socket EndAccept(IAsyncResult ar)
		{
			Socket socket;
			lock (this._syncRoot)
			{
				socket = this._socket.EndAccept(ar);
			}
			return socket;
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x0001B5D0 File Offset: 0x0001A5D0
		internal IPEndPoint LocalEndPoint
		{
			get
			{
				return this._localEP;
			}
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0001B5D8 File Offset: 0x0001A5D8
		internal int ReleaseReference()
		{
			return Interlocked.Decrement(ref this._refCount);
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0001B5E8 File Offset: 0x0001A5E8
		internal void RemoveConnection(SoapTcpConnection connection)
		{
			lock (this._syncRoot)
			{
				if (this._active)
				{
					this._connections.Remove(connection);
				}
			}
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0001B630 File Offset: 0x0001A630
		internal void Start()
		{
			lock (this._syncRoot)
			{
				if (this._active)
				{
					throw new InvalidOperationException(SR.GetString("WSE2141"));
				}
				Socket socket = new Socket(this._localEP.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
				if (this._options.ExclusiveAddressUse)
				{
					socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ExclusiveAddressUse, 1);
				}
				if (this._options.NoDelay)
				{
					socket.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.Debug, 1);
				}
				socket.Blocking = false;
				try
				{
					socket.Bind(this._localEP);
				}
				catch (SocketException ex)
				{
					throw new InvalidOperationException(SR.GetString("WSE847", new object[] { this._localEP.Port }), ex);
				}
				socket.Listen(int.MaxValue);
				this._socket = socket;
				this._active = true;
			}
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0001B728 File Offset: 0x0001A728
		internal void Stop()
		{
			lock (this._syncRoot)
			{
				if (this._active)
				{
					Socket socket = this._socket;
					this._socket = null;
					this._active = false;
					try
					{
						socket.Close();
					}
					finally
					{
						foreach (object obj in this._connections)
						{
							SoapTcpConnection soapTcpConnection = (SoapTcpConnection)obj;
							try
							{
								soapTcpConnection.Close(true);
							}
							catch
							{
							}
						}
						this._connections.Clear();
					}
				}
			}
		}

		// Token: 0x0400053A RID: 1338
		private const int WSABASEERR = 10000;

		// Token: 0x0400053B RID: 1339
		private const int WSAECONNABORTED = 10053;

		// Token: 0x0400053C RID: 1340
		private const int WSAECONNRESET = 10054;

		// Token: 0x0400053D RID: 1341
		private bool _active;

		// Token: 0x0400053E RID: 1342
		private ArrayList _connections = new ArrayList();

		// Token: 0x0400053F RID: 1343
		private SoapTcpTransportOptions _options;

		// Token: 0x04000540 RID: 1344
		private int _refCount;

		// Token: 0x04000541 RID: 1345
		private IPEndPoint _localEP;

		// Token: 0x04000542 RID: 1346
		private Socket _socket;

		// Token: 0x04000543 RID: 1347
		private object _syncRoot = new object();
	}
}
