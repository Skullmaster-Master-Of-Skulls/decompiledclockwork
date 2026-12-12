using System;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Microsoft.Web.Services3.Diagnostics;
using Microsoft.Web.Services3.Referral;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000CE RID: 206
	internal sealed class SoapTcpConnection
	{
		// Token: 0x06000657 RID: 1623 RVA: 0x0001AB04 File Offset: 0x00019B04
		internal SoapTcpConnection(Uri remoteEndpoint, SoapTcpTransportOptions options, ISoapFormatter formatter)
		{
			if (remoteEndpoint == null)
			{
				throw new ArgumentNullException("to");
			}
			if (remoteEndpoint.Scheme != "soap.tcp")
			{
				throw new ArgumentException(SR.GetString("WSE2135"));
			}
			this._hostname = remoteEndpoint.Host;
			this._port = ((remoteEndpoint.Port == -1) ? options.DefaultPort : remoteEndpoint.Port);
			this._options = options.Clone() as SoapTcpTransportOptions;
			this._formatter = formatter;
			this.Connect();
			this._remoteEndpoint = remoteEndpoint;
			IPEndPoint ipendPoint = this._socket.LocalEndPoint as IPEndPoint;
			if (ipendPoint.AddressFamily == AddressFamily.InterNetwork)
			{
				this._localEndpoint = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}://{1}:{2}/", new object[] { "soap.tcp", ipendPoint.Address, ipendPoint.Port }));
			}
			else
			{
				this._localEndpoint = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}://[{1}]:{2}/", new object[] { "soap.tcp", ipendPoint.Address, ipendPoint.Port }));
			}
			this._isOutbound = true;
			this._isConnected = 1;
			this.UpdateIdleTimeout();
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x0001ACA4 File Offset: 0x00019CA4
		internal SoapTcpConnection(SoapTcpListener listener, Socket socket, SoapTcpTransportOptions options, ISoapFormatter formatter)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			this._formatter = formatter;
			this._listener = listener;
			this._listener.AddConnection(this);
			this._options = options.Clone() as SoapTcpTransportOptions;
			this._socket = socket;
			this._stream = new SoapTcpNetworkStream(this._socket);
			if (this._options.NoDelay)
			{
				this._socket.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.Debug, 1);
			}
			else
			{
				this._socket.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.Debug, 0);
			}
			this._socket.Blocking = false;
			IPEndPoint ipendPoint = this._socket.RemoteEndPoint as IPEndPoint;
			if (ipendPoint.AddressFamily == AddressFamily.InterNetwork)
			{
				this._remoteEndpoint = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}://{1}:{2}/", new object[] { "soap.tcp", ipendPoint.Address, ipendPoint.Port }));
			}
			else
			{
				this._remoteEndpoint = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}://[{1}]:{2}/", new object[] { "soap.tcp", ipendPoint.Address, ipendPoint.Port }));
			}
			IPEndPoint ipendPoint2 = this._socket.LocalEndPoint as IPEndPoint;
			if (ipendPoint2.AddressFamily == AddressFamily.InterNetwork)
			{
				this._localEndpoint = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}://{1}:{2}/", new object[] { "soap.tcp", ipendPoint2.Address, ipendPoint2.Port }));
			}
			else
			{
				this._localEndpoint = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}://[{1}]:{2}/", new object[] { "soap.tcp", ipendPoint2.Address, ipendPoint2.Port }));
			}
			this._isOutbound = false;
			this._isConnected = 1;
			this.UpdateIdleTimeout();
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x0001AEF0 File Offset: 0x00019EF0
		~SoapTcpConnection()
		{
			this.Close();
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x0001AF1C File Offset: 0x00019F1C
		internal bool Connected
		{
			get
			{
				return Interlocked.CompareExchange(ref this._isConnected, 0, 0) == 1;
			}
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x0001AF2E File Offset: 0x00019F2E
		internal IAsyncResult BeginReceive(AsyncCallback callback, object state)
		{
			return new SocketEventSelectAsyncResult(this._socket, SoapTcpSocketEvents.FD_READ | SoapTcpSocketEvents.FD_CLOSE, callback, state);
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0001AF40 File Offset: 0x00019F40
		internal SoapEnvelope EndReceive(IAsyncResult ar)
		{
			SocketEventSelectAsyncResult socketEventSelectAsyncResult = ar as SocketEventSelectAsyncResult;
			if (Interlocked.CompareExchange(ref this._isConnected, 0, 0) == 0)
			{
				throw new InvalidOperationException(SR.GetString("WSE2137"));
			}
			try
			{
				AsyncResult.End(socketEventSelectAsyncResult);
				if ((socketEventSelectAsyncResult.Events & SoapTcpSocketEvents.FD_CLOSE) != SoapTcpSocketEvents.NONE)
				{
					this.Closed();
					throw new InvalidOperationException(SR.GetString("WSE2138"));
				}
			}
			catch (Exception)
			{
				throw;
			}
			SoapEnvelope soapEnvelope = this.DeserializeMessage();
			if (soapEnvelope != null)
			{
				soapEnvelope.Context.Addressing.SetRequestHeaders(new Via(this._localEndpoint), new Via(this._remoteEndpoint));
			}
			return soapEnvelope;
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x0001AFE0 File Offset: 0x00019FE0
		internal void Close()
		{
			this.Close(false);
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x0001AFEC File Offset: 0x00019FEC
		internal void Close(bool force)
		{
			if (Interlocked.CompareExchange(ref this._isConnected, 0, 1) == 0)
			{
				return;
			}
			try
			{
				if (force)
				{
					this._socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.Linger, new LingerOption(true, 0));
				}
				else
				{
					this._socket.Shutdown(SocketShutdown.Both);
				}
			}
			catch
			{
			}
			try
			{
				this._socket.Close();
			}
			catch
			{
			}
			this._socket = null;
			if (this._listener != null)
			{
				this._listener.RemoveConnection(this);
			}
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x0001B084 File Offset: 0x0001A084
		internal void Closed()
		{
			if (Interlocked.CompareExchange(ref this._isConnected, 0, 1) == 0)
			{
				return;
			}
			try
			{
				this._socket.Close();
			}
			catch
			{
			}
			finally
			{
				this._socket = null;
				if (this._listener != null)
				{
					this._listener.RemoveConnection(this);
				}
			}
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0001B0EC File Offset: 0x0001A0EC
		private void Connect()
		{
			IPAddress[] array = null;
			try
			{
				IPAddress ipaddress = IPAddress.Parse(this._hostname);
				array = new IPAddress[] { ipaddress };
			}
			catch
			{
				array = DnsCache.GetHostEntry(this._hostname).AddressList;
			}
			Exception ex = null;
			Socket socket = null;
			int num = 0;
			while (num < array.Length && this._socket == null)
			{
				IPAddress ipaddress = array[num];
				socket = new Socket(ipaddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
				try
				{
					socket.Connect(new IPEndPoint(ipaddress, this._port));
				}
				catch (Exception ex2)
				{
					socket.Close();
					ex = ex2;
				}
				num++;
			}
			if (socket != null && socket.Connected)
			{
				if (this._options.NoDelay)
				{
					socket.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.Debug, 1);
				}
				else
				{
					socket.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.Debug, 0);
				}
				this._stream = new SoapTcpNetworkStream(socket);
				socket.Blocking = false;
				this._socket = socket;
				return;
			}
			if (ex != null)
			{
				throw ex;
			}
			throw new InvalidOperationException(SR.GetString("WSE2136"));
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0001B1F8 File Offset: 0x0001A1F8
		private SoapEnvelope DeserializeMessage()
		{
			SoapEnvelope soapEnvelope;
			lock (this._deserializeLock)
			{
				try
				{
					this.SetReceiveTimeout();
					soapEnvelope = this._formatter.Deserialize(this._stream);
				}
				finally
				{
					this.ClearReceiveTimeout();
				}
			}
			return soapEnvelope;
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0001B258 File Offset: 0x0001A258
		internal bool IsExpired(DateTime now)
		{
			if (this._idleExpiry < now)
			{
				return true;
			}
			if (this._receiveExpiry < now || this._sendExpiry < now)
			{
				EventLog.WriteWarning(SR.GetString("WSE833"));
				return true;
			}
			return false;
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x0001B298 File Offset: 0x0001A298
		internal bool IsOutbound
		{
			get
			{
				return this._isOutbound;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x0001B2A0 File Offset: 0x0001A2A0
		internal Uri RemoteEndpoint
		{
			get
			{
				return this._remoteEndpoint;
			}
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x0001B2A8 File Offset: 0x0001A2A8
		internal void Send(SoapEnvelope envelope)
		{
			this.SerializeMessage(envelope);
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0001B2B4 File Offset: 0x0001A2B4
		private void SerializeMessage(SoapEnvelope envelope)
		{
			lock (this._serializeLock)
			{
				try
				{
					this.SetSendTimeout();
					this._formatter.Serialize(envelope, this._stream);
				}
				finally
				{
					this.ClearSendTimeout();
				}
			}
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x0001B314 File Offset: 0x0001A314
		private void SetReceiveTimeout()
		{
			if (this._options.ReceiveTimeout != -1)
			{
				this._receiveExpiry = DateTime.Now.AddMilliseconds((double)this._options.ReceiveTimeout);
			}
			this.UpdateIdleTimeout();
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x0001B354 File Offset: 0x0001A354
		private void SetSendTimeout()
		{
			if (this._options.SendTimeout != -1)
			{
				this._sendExpiry = DateTime.Now.AddMilliseconds((double)this._options.SendTimeout);
			}
			this.UpdateIdleTimeout();
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x0001B394 File Offset: 0x0001A394
		private void ClearReceiveTimeout()
		{
			this._receiveExpiry = DateTime.MaxValue;
			this.UpdateIdleTimeout();
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x0001B3A7 File Offset: 0x0001A3A7
		private void ClearSendTimeout()
		{
			this._sendExpiry = DateTime.MaxValue;
			this.UpdateIdleTimeout();
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x0001B3BC File Offset: 0x0001A3BC
		internal void UpdateIdleTimeout()
		{
			if (this._options.IdleTimeout != -1)
			{
				this._idleExpiry = DateTime.Now.AddMilliseconds((double)this._options.IdleTimeout);
			}
		}

		// Token: 0x04000526 RID: 1318
		private const int WSABASEERR = 10000;

		// Token: 0x04000527 RID: 1319
		private const int WSAECONNABORTED = 10053;

		// Token: 0x04000528 RID: 1320
		private const int WSAECONNRESET = 10054;

		// Token: 0x04000529 RID: 1321
		private Uri _localEndpoint;

		// Token: 0x0400052A RID: 1322
		private Uri _remoteEndpoint;

		// Token: 0x0400052B RID: 1323
		private bool _isOutbound;

		// Token: 0x0400052C RID: 1324
		private int _isConnected;

		// Token: 0x0400052D RID: 1325
		private ISoapFormatter _formatter;

		// Token: 0x0400052E RID: 1326
		private string _hostname = string.Empty;

		// Token: 0x0400052F RID: 1327
		private SoapTcpListener _listener;

		// Token: 0x04000530 RID: 1328
		private SoapTcpTransportOptions _options;

		// Token: 0x04000531 RID: 1329
		private int _port = -1;

		// Token: 0x04000532 RID: 1330
		private Socket _socket;

		// Token: 0x04000533 RID: 1331
		private SoapTcpNetworkStream _stream;

		// Token: 0x04000534 RID: 1332
		private object _syncRoot = new object();

		// Token: 0x04000535 RID: 1333
		private DateTime _idleExpiry = DateTime.MaxValue;

		// Token: 0x04000536 RID: 1334
		private DateTime _receiveExpiry = DateTime.MaxValue;

		// Token: 0x04000537 RID: 1335
		private DateTime _sendExpiry = DateTime.MaxValue;

		// Token: 0x04000538 RID: 1336
		private object _serializeLock = new object();

		// Token: 0x04000539 RID: 1337
		private object _deserializeLock = new object();
	}
}
