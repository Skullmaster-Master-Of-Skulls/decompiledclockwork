using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Timers;
using System.Xml;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Diagnostics;
using Microsoft.Web.Services3.Referral;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000D1 RID: 209
	public sealed class SoapTcpTransport : SoapTransport, ISoapTransport, IDisposable
	{
		// Token: 0x0600068B RID: 1675 RVA: 0x0001BB00 File Offset: 0x0001AB00
		[Conditional("DEBUG")]
		internal static void Debug(string text)
		{
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x0001BB02 File Offset: 0x0001AB02
		public SoapTcpTransport()
			: this(null)
		{
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x0001BB0C File Offset: 0x0001AB0C
		public SoapTcpTransport(XmlNodeList configData)
		{
			this._formatter = new SoapMtomFormatterWithFraming();
			this._options = new SoapTcpTransportOptions();
			if (configData != null)
			{
				foreach (object obj in configData)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = xmlNode as XmlElement;
					string localName;
					if (xmlElement != null && (localName = xmlElement.LocalName) != null)
					{
						if (<PrivateImplementationDetails>{DD71BDBB-9D22-4871-90B7-AA68BA1A42C3}.$$method0x6000675-1 == null)
						{
							<PrivateImplementationDetails>{DD71BDBB-9D22-4871-90B7-AA68BA1A42C3}.$$method0x6000675-1 = new Dictionary<string, int>(8)
							{
								{ "exclusiveAddressUse", 0 },
								{ "connectionLimit", 1 },
								{ "defaultPort", 2 },
								{ "hosts", 3 },
								{ "idleTimeoutInMilliSeconds", 4 },
								{ "receiveTimeoutInMilliSeconds", 5 },
								{ "sendTimeoutInMilliSeconds", 6 },
								{ "noDelay", 7 }
							};
						}
						int num;
						if (<PrivateImplementationDetails>{DD71BDBB-9D22-4871-90B7-AA68BA1A42C3}.$$method0x6000675-1.TryGetValue(localName, out num))
						{
							switch (num)
							{
							case 0:
							{
								bool exclusiveAddressUse = this._options.ExclusiveAddressUse;
								ConfigurationBase.GetAndRemoveBoolAttribute(xmlElement, "enabled", true, ref exclusiveAddressUse);
								ConfigurationBase.CheckForUnrecognizedAttributes(xmlElement);
								ConfigurationBase.CheckForChildElements(xmlElement);
								this._options.ExclusiveAddressUse = exclusiveAddressUse;
								break;
							}
							case 1:
							{
								int outboundConnectionLimit = this._options.OutboundConnectionLimit;
								int inboundConnectionLimit = this._options.InboundConnectionLimit;
								ConfigurationBase.GetAndRemoveIntegerAttribute(xmlElement, "outbound", false, ref outboundConnectionLimit);
								if (outboundConnectionLimit < 0 && outboundConnectionLimit != -1)
								{
									throw new ConfigurationErrorsException(SR.GetString("WSE049", new object[] { xmlElement.LocalName, xmlElement.LocalName, outboundConnectionLimit }));
								}
								ConfigurationBase.GetAndRemoveIntegerAttribute(xmlElement, "inbound", false, ref inboundConnectionLimit);
								if (inboundConnectionLimit < 0 && inboundConnectionLimit != -1)
								{
									throw new ConfigurationErrorsException(SR.GetString("WSE049", new object[] { xmlElement.LocalName, xmlElement.LocalName, inboundConnectionLimit }));
								}
								ConfigurationBase.CheckForUnrecognizedAttributes(xmlElement);
								ConfigurationBase.CheckForChildElements(xmlElement);
								this._options.OutboundConnectionLimit = outboundConnectionLimit;
								this._options.InboundConnectionLimit = inboundConnectionLimit;
								break;
							}
							case 2:
							{
								int defaultPort = this._options.DefaultPort;
								ConfigurationBase.GetAndRemoveIntegerAttribute(xmlElement, "value", true, ref defaultPort);
								ConfigurationBase.CheckForUnrecognizedAttributes(xmlElement);
								ConfigurationBase.CheckForChildElements(xmlElement);
								this._options.DefaultPort = defaultPort;
								break;
							}
							case 3:
								this.ParseHosts(xmlElement);
								break;
							case 4:
							{
								int idleTimeout = this._options.IdleTimeout;
								ConfigurationBase.GetAndRemoveIntegerAttribute(xmlElement, "value", true, ref idleTimeout);
								if (idleTimeout < 0 && idleTimeout != -1)
								{
									throw new ConfigurationErrorsException(SR.GetString("WSE049", new object[] { xmlElement.LocalName, xmlElement.LocalName, idleTimeout }));
								}
								ConfigurationBase.CheckForUnrecognizedAttributes(xmlElement);
								ConfigurationBase.CheckForChildElements(xmlElement);
								this._options.IdleTimeout = idleTimeout;
								break;
							}
							case 5:
							{
								int receiveTimeout = this._options.ReceiveTimeout;
								ConfigurationBase.GetAndRemoveIntegerAttribute(xmlElement, "value", true, ref receiveTimeout);
								if (receiveTimeout < 0 && receiveTimeout != -1)
								{
									throw new ConfigurationErrorsException(SR.GetString("WSE049", new object[] { xmlElement.LocalName, xmlElement.LocalName, receiveTimeout }));
								}
								ConfigurationBase.CheckForUnrecognizedAttributes(xmlElement);
								ConfigurationBase.CheckForChildElements(xmlElement);
								this._options.ReceiveTimeout = receiveTimeout;
								break;
							}
							case 6:
							{
								int sendTimeout = this._options.SendTimeout;
								ConfigurationBase.GetAndRemoveIntegerAttribute(xmlElement, "value", true, ref sendTimeout);
								if (sendTimeout < 0 && sendTimeout != -1)
								{
									throw new ConfigurationErrorsException(SR.GetString("WSE049", new object[] { xmlElement.LocalName, xmlElement.LocalName, sendTimeout }));
								}
								ConfigurationBase.CheckForUnrecognizedAttributes(xmlElement);
								ConfigurationBase.CheckForChildElements(xmlElement);
								this._options.SendTimeout = sendTimeout;
								break;
							}
							case 7:
							{
								bool noDelay = this._options.NoDelay;
								ConfigurationBase.GetAndRemoveBoolAttribute(xmlElement, "enabled", true, ref noDelay);
								ConfigurationBase.CheckForUnrecognizedAttributes(xmlElement);
								ConfigurationBase.CheckForChildElements(xmlElement);
								this._options.NoDelay = noDelay;
								break;
							}
							}
						}
					}
				}
			}
			if (this._options.IdleTimeout != -1 && this._options.IdleTimeout < this._options.ReceiveTimeout)
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE831", new object[] { "IdleTimeoutInMilliSeconds", "ReceiveTimeoutInMilliSeconds" }));
			}
			if (this._options.IdleTimeout != -1 && this._options.IdleTimeout < this._options.SendTimeout)
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE831", new object[] { "IdleTimeoutInMilliSeconds", "SendTimeoutInMilliSeconds" }));
			}
			IPHostEntry hostEntry = DnsCache.GetHostEntry(DnsCache.GetHostName());
			foreach (IPAddress ipaddress in hostEntry.AddressList)
			{
				if (!IPAddress.IsLoopback(ipaddress))
				{
					this._hostAddresses.Add(ipaddress);
				}
			}
			this._longHostName = hostEntry.HostName;
			int num2 = this._longHostName.IndexOf('.');
			if (num2 != -1)
			{
				this._shortHostName = this._longHostName.Substring(0, num2);
			}
			else
			{
				this._shortHostName = this._longHostName;
			}
			AppDomain.CurrentDomain.ProcessExit += this.OnProcessExit;
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x0001C0DC File Offset: 0x0001B0DC
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x0001C0EB File Offset: 0x0001B0EB
		private void Dispose(bool isDisposing)
		{
			if (!this.disposed && isDisposing)
			{
				this._timer.Dispose();
			}
			this.disposed = true;
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x0001C10C File Offset: 0x0001B10C
		public ISoapInputChannel GetInputChannel(EndpointReference endpoint, SoapChannelCapabilities capabilities)
		{
			if (endpoint == null)
			{
				throw new ArgumentNullException("endpoint");
			}
			if (capabilities == SoapChannelCapabilities.ActivelyListening && endpoint.TransportAddress.Scheme != SoapTcpTransport.UriScheme)
			{
				throw new ArgumentException(SR.GetString("WSE814", new object[] { endpoint.TransportAddress.Scheme }));
			}
			if (capabilities != SoapChannelCapabilities.None && capabilities != SoapChannelCapabilities.ActivelyListening)
			{
				throw new NotSupportedException(SR.GetString("WSE802"));
			}
			ISoapInputChannel soapInputChannel;
			lock (base.InputChannels.SyncRoot)
			{
				SoapTcpInputChannel soapTcpInputChannel;
				if (capabilities == SoapChannelCapabilities.ActivelyListening)
				{
					IPEndPoint localIPEndPoint = this.GetLocalIPEndPoint(endpoint.TransportAddress);
					if (localIPEndPoint == null)
					{
						throw new ArgumentException(SR.GetString("WSE813", new object[] { endpoint.TransportAddress.ToString() }));
					}
					lock (this._listeners)
					{
						SoapTcpListener soapTcpListener = this._listeners[localIPEndPoint] as SoapTcpListener;
						if (soapTcpListener == null)
						{
							soapTcpListener = new SoapTcpListener(localIPEndPoint, this._options);
							soapTcpListener.AddReference();
							soapTcpListener.Start();
							soapTcpListener.BeginAccept(new AsyncCallback(this.OnAcceptComplete), soapTcpListener);
							this._listeners[localIPEndPoint] = soapTcpListener;
						}
						else
						{
							soapTcpListener.AddReference();
						}
					}
					soapTcpInputChannel = new SoapTcpActiveInputChannel(endpoint, localIPEndPoint, this);
					if (IPAddress.Any.Equals(localIPEndPoint.Address) || IPAddress.IPv6Any.Equals(localIPEndPoint.Address))
					{
						soapTcpInputChannel.LocalEndpoint.Via = null;
					}
					else if (localIPEndPoint.AddressFamily == AddressFamily.InterNetwork)
					{
						soapTcpInputChannel.LocalEndpoint.Via = new Via(new Uri(string.Format(CultureInfo.InvariantCulture, "{0}://{1}:{2}/", new object[]
						{
							SoapTcpTransport.UriScheme,
							localIPEndPoint.Address,
							localIPEndPoint.Port
						})));
					}
					else
					{
						soapTcpInputChannel.LocalEndpoint.Via = new Via(new Uri(string.Format(CultureInfo.InvariantCulture, "{0}://[{1}]:{2}/", new object[]
						{
							SoapTcpTransport.UriScheme,
							localIPEndPoint.Address,
							localIPEndPoint.Port
						})));
					}
				}
				else
				{
					soapTcpInputChannel = new SoapTcpPassiveInputChannel(endpoint, this);
				}
				base.InputChannels.Add(soapTcpInputChannel);
				soapInputChannel = soapTcpInputChannel;
			}
			return soapInputChannel;
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x0001C38C File Offset: 0x0001B38C
		public ISoapOutputChannel GetOutputChannel(EndpointReference endpoint, SoapChannelCapabilities capabilities)
		{
			if (endpoint == null)
			{
				throw new ArgumentNullException("endpoint");
			}
			if (endpoint.TransportAddress.Scheme != SoapTcpTransport.UriScheme)
			{
				throw new ArgumentException(SR.GetString("WSE2151"));
			}
			if (capabilities != SoapChannelCapabilities.None)
			{
				throw new NotSupportedException(SR.GetString("WSE802"));
			}
			return new SoapTcpOutputChannel(endpoint, this);
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x0001C3EE File Offset: 0x0001B3EE
		public string SoapBindingTransportUri
		{
			get
			{
				return "http://schemas.microsoft.com/wse/2003/06/tcp";
			}
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0001C3F8 File Offset: 0x0001B3F8
		private bool CheckAccess(IPAddress address)
		{
			bool flag = this._options.DefaultAllow;
			if (flag)
			{
				flag = !this.CheckAccessMasks(address, this._options.HostsDeny);
				if (!flag)
				{
					flag = this.CheckAccessMasks(address, this._options.HostsAllow);
				}
			}
			else
			{
				flag = this.CheckAccessMasks(address, this._options.HostsAllow);
				if (flag)
				{
					flag = !this.CheckAccessMasks(address, this._options.HostsDeny);
				}
			}
			return flag;
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0001C470 File Offset: 0x0001B470
		private bool CheckAccessMasks(IPAddress address, ArrayList masks)
		{
			if (masks.Count > 0)
			{
				foreach (object obj in masks)
				{
					SoapTcpAddressMask soapTcpAddressMask = (SoapTcpAddressMask)obj;
					if (soapTcpAddressMask.Matches(address))
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x0001C4D8 File Offset: 0x0001B4D8
		internal void CloseInputChannel(SoapTcpInputChannel channel)
		{
			lock (base.InputChannels.SyncRoot)
			{
				if (base.InputChannels.Contains(channel))
				{
					base.InputChannels.Remove(channel);
				}
				if (channel is SoapTcpActiveInputChannel)
				{
					lock (this._listeners)
					{
						IPEndPoint localEP = ((SoapTcpActiveInputChannel)channel).LocalEP;
						SoapTcpListener soapTcpListener = this._listeners[localEP] as SoapTcpListener;
						if (soapTcpListener != null && soapTcpListener.ReleaseReference() == 0)
						{
							soapTcpListener.Stop();
							this._listeners.Remove(localEP);
						}
					}
				}
			}
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0001C590 File Offset: 0x0001B590
		private IPEndPoint GetLocalIPEndPoint(Uri transportAddress)
		{
			IPAddress ipaddress = null;
			if (string.Compare(transportAddress.Host, "localhost", true, CultureInfo.CurrentCulture) == 0 && Socket.SupportsIPv4)
			{
				ipaddress = IPAddress.Loopback;
			}
			else if (string.Compare(transportAddress.Host, this._shortHostName, true, CultureInfo.CurrentCulture) == 0)
			{
				ipaddress = IPAddress.Any;
			}
			else if (string.Compare(transportAddress.Host, this._longHostName, true, CultureInfo.CurrentCulture) == 0)
			{
				ipaddress = IPAddress.Any;
			}
			else
			{
				try
				{
					IPAddress ipaddress2 = IPAddress.Parse(transportAddress.Host);
					if (IPAddress.Loopback.Equals(ipaddress2) && Socket.SupportsIPv4)
					{
						ipaddress = ipaddress2;
					}
					else if (IPAddress.IPv6Loopback.Equals(ipaddress2) && Socket.OSSupportsIPv6)
					{
						ipaddress = ipaddress2;
					}
					else if (IPAddress.Any.Equals(ipaddress2) && Socket.SupportsIPv4)
					{
						ipaddress = ipaddress2;
					}
					else if (IPAddress.IPv6Any.Equals(ipaddress2) && Socket.OSSupportsIPv6)
					{
						ipaddress = ipaddress2;
					}
					else if (this._hostAddresses.Contains(ipaddress2))
					{
						ipaddress = ipaddress2;
					}
				}
				catch
				{
				}
			}
			if (ipaddress == null)
			{
				return null;
			}
			return new IPEndPoint(ipaddress, (transportAddress.Port == -1) ? this._options.DefaultPort : transportAddress.Port);
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0001C6CC File Offset: 0x0001B6CC
		private Uri GetCanonicalAddress(Uri to)
		{
			string host = to.Host;
			int num = ((to.Port == -1) ? this._options.DefaultPort : to.Port);
			return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}://{1}:{2}/", new object[] { "soap.tcp", host, num }));
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0001C730 File Offset: 0x0001B730
		private SoapTcpConnection GetConnection(Uri destination)
		{
			Uri canonicalAddress = this.GetCanonicalAddress(destination);
			SoapTcpConnection soapTcpConnection = null;
			lock (this._connections.SyncRoot)
			{
				soapTcpConnection = this._connections[canonicalAddress] as SoapTcpConnection;
			}
			if (soapTcpConnection != null && soapTcpConnection.Connected)
			{
				soapTcpConnection.UpdateIdleTimeout();
				return soapTcpConnection;
			}
			soapTcpConnection = this.CreateConnection(canonicalAddress);
			lock (this._connections.SyncRoot)
			{
				this._connections[canonicalAddress] = soapTcpConnection;
				this.ResetIdleTimer();
			}
			return soapTcpConnection;
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x0001C7DC File Offset: 0x0001B7DC
		private SoapTcpConnection CreateConnection(Uri transportAddress)
		{
			IPEndPoint localIPEndPoint = this.GetLocalIPEndPoint(transportAddress);
			SoapTcpConnection soapTcpConnection;
			if (localIPEndPoint != null && IPAddress.IsLoopback(localIPEndPoint.Address))
			{
				soapTcpConnection = new SoapTcpConnection(transportAddress, this._options, this._formatter);
			}
			else
			{
				lock (this._connections.SyncRoot)
				{
					this.PurgeConnections();
				}
				if (this._options.OutboundConnectionLimit != -1 && this._outboundCount >= this._options.OutboundConnectionLimit)
				{
					throw new InvalidOperationException(SR.GetString("WSE827", new object[] { this._options.OutboundConnectionLimit }));
				}
				soapTcpConnection = new SoapTcpConnection(transportAddress, this._options, this._formatter);
				Interlocked.Increment(ref this._outboundCount);
			}
			soapTcpConnection.BeginReceive(new AsyncCallback(this.OnReceiveComplete), soapTcpConnection);
			return soapTcpConnection;
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x0001C8CC File Offset: 0x0001B8CC
		private void OnAcceptComplete(IAsyncResult ar)
		{
			SoapTcpListener soapTcpListener = ar.AsyncState as SoapTcpListener;
			Socket socket = null;
			if (soapTcpListener.Active)
			{
				try
				{
					socket = soapTcpListener.EndAccept(ar);
					soapTcpListener.BeginAccept(new AsyncCallback(this.OnAcceptComplete), soapTcpListener);
					if (socket != null && socket.Connected)
					{
						lock (this._connections.SyncRoot)
						{
							bool flag = false;
							if (!this.CheckAccess(((IPEndPoint)socket.RemoteEndPoint).Address))
							{
								Microsoft.Web.Services3.Diagnostics.EventLog.WriteWarning(SR.GetString("WSE825", new object[] { ((IPEndPoint)socket.RemoteEndPoint).ToString() }));
								throw new InvalidOperationException(SR.GetString("WSE825", new object[] { ((IPEndPoint)socket.RemoteEndPoint).ToString() }));
							}
							SoapTcpConnection soapTcpConnection;
							if (IPAddress.IsLoopback(soapTcpListener.LocalEndPoint.Address))
							{
								soapTcpConnection = new SoapTcpConnection(soapTcpListener, socket, this._options, this._formatter);
							}
							else
							{
								if (this._options.InboundConnectionLimit != -1)
								{
									this.PurgeConnections();
									if (this._inboundCount >= this._options.InboundConnectionLimit)
									{
										Microsoft.Web.Services3.Diagnostics.EventLog.WriteWarning(SR.GetString("WSE826", new object[] { this._options.InboundConnectionLimit }));
										throw new InvalidOperationException(SR.GetString("WSE826", new object[] { this._options.InboundConnectionLimit }));
									}
								}
								soapTcpConnection = new SoapTcpConnection(soapTcpListener, socket, this._options, this._formatter);
								Interlocked.Increment(ref this._inboundCount);
							}
							this._connections[soapTcpConnection.RemoteEndpoint] = soapTcpConnection;
							if (this._connections.Count == 1 || flag)
							{
								this.ResetIdleTimer();
							}
							soapTcpConnection.BeginReceive(new AsyncCallback(this.OnReceiveComplete), soapTcpConnection);
						}
					}
				}
				catch (Exception)
				{
					if (socket.Connected)
					{
						socket.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.Linger, new LingerOption(true, 0));
						socket.Close();
					}
				}
			}
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x0001CB1C File Offset: 0x0001BB1C
		private void OnProcessExit(object sender, EventArgs args)
		{
			try
			{
				lock (this._connections.SyncRoot)
				{
					foreach (object obj in this._connections.Values)
					{
						SoapTcpConnection soapTcpConnection = (SoapTcpConnection)obj;
						soapTcpConnection.Close(true);
					}
					this._connections.Clear();
				}
			}
			catch (Exception)
			{
			}
			try
			{
				lock (this._listeners.SyncRoot)
				{
					foreach (object obj2 in this._listeners.Values)
					{
						SoapTcpListener soapTcpListener = (SoapTcpListener)obj2;
						soapTcpListener.Stop();
					}
					this._listeners.Clear();
				}
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x0001CC58 File Offset: 0x0001BC58
		private void OnReceiveComplete(IAsyncResult ar)
		{
			SoapTcpConnection soapTcpConnection = ar.AsyncState as SoapTcpConnection;
			SoapEnvelope soapEnvelope = null;
			if (soapTcpConnection.Connected)
			{
				try
				{
					soapEnvelope = soapTcpConnection.EndReceive(ar);
				}
				catch (Exception ex)
				{
					if (soapTcpConnection.Connected)
					{
						Microsoft.Web.Services3.Diagnostics.EventLog.WriteError(string.Format(CultureInfo.InvariantCulture, "soap.tcp Message Receive Failure: {0}", new object[] { ex.ToString() }));
						try
						{
							soapTcpConnection.Close();
						}
						catch
						{
						}
					}
				}
				if (soapEnvelope != null && !base.DispatchMessage(soapEnvelope) && soapEnvelope.Fault == null)
				{
					if (!(soapEnvelope.Context.Addressing.RelatesTo == null))
					{
						if (!(soapEnvelope.Context.Addressing.RelatesTo.RelationshipType != WSAddressing.AttributeValues.Reply))
						{
							goto IL_0158;
						}
					}
					try
					{
						SoapEnvelope faultMessage = base.GetFaultMessage(soapEnvelope, new AddressingFault(AddressingFault.DestinationUnreachableMessage, AddressingFault.DestinationUnreachableCode));
						if (faultMessage.Context.Addressing.Destination != null && !faultMessage.Context.Addressing.Destination.TransportAddress.Equals(WSAddressing.AnonymousRole))
						{
							ISoapOutputChannel soapOutputChannel = SoapTransport.StaticGetOutputChannel(faultMessage.Context.Addressing.Destination);
							soapOutputChannel.Send(faultMessage);
						}
					}
					catch (Exception ex2)
					{
						Microsoft.Web.Services3.Diagnostics.EventLog.WriteError(string.Format(CultureInfo.InvariantCulture, "Soap.tcp Fault Send Failed: {0}", new object[] { ex2.ToString() }));
					}
				}
				IL_0158:
				if (soapTcpConnection.Connected)
				{
					soapTcpConnection.BeginReceive(new AsyncCallback(this.OnReceiveComplete), soapTcpConnection);
				}
			}
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x0001CE04 File Offset: 0x0001BE04
		private void OnTimerElapsed(object sender, ElapsedEventArgs args)
		{
			lock (this._connections.SyncRoot)
			{
				this.PurgeConnections();
				if (this._connections.Count != 0)
				{
					this.ResetIdleTimer();
				}
			}
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x0001CE58 File Offset: 0x0001BE58
		private void ParseHosts(XmlElement element)
		{
			XmlNode xmlNode = element.Attributes.RemoveNamedItem("default");
			string text = ((xmlNode != null) ? xmlNode.Value : "allow");
			if (string.Compare(text, "allow", StringComparison.OrdinalIgnoreCase) == 0)
			{
				this._options.DefaultAllow = true;
			}
			else
			{
				if (string.Compare(text, "deny", StringComparison.OrdinalIgnoreCase) != 0)
				{
					throw new ConfigurationErrorsException(SR.GetString("WSE019", new object[] { element.LocalName, "default", text }), element);
				}
				this._options.DefaultAllow = false;
			}
			if (element.Attributes.Count != 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE022", new object[]
				{
					element.LocalName,
					element.Attributes[0].Name
				}), element);
			}
			for (int i = 0; i < element.ChildNodes.Count; i++)
			{
				XmlElement xmlElement = element.ChildNodes[i] as XmlElement;
				if (xmlElement != null)
				{
					if (xmlElement.LocalName == "allow")
					{
						ArrayList arrayList = this.ParseHostsList(xmlElement.GetAttribute("value"));
						if (arrayList != null && arrayList.Count > 0)
						{
							this._options.HostsAllow.InsertRange(0, arrayList);
						}
					}
					else
					{
						if (!(xmlElement.LocalName == "deny"))
						{
							throw new ConfigurationErrorsException(SR.GetString("WSE028", new object[] { xmlElement.LocalName }), element);
						}
						ArrayList arrayList2 = this.ParseHostsList(xmlElement.GetAttribute("value"));
						if (arrayList2 != null && arrayList2.Count > 0)
						{
							this._options.HostsDeny.InsertRange(0, arrayList2);
						}
					}
				}
			}
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x0001D028 File Offset: 0x0001C028
		private ArrayList ParseHostsList(string list)
		{
			if (list == null || list.Length == 0)
			{
				return null;
			}
			string[] array = list.Trim().Split(new char[] { ' ' });
			ArrayList arrayList = new ArrayList();
			foreach (string text in array)
			{
				int num = text.IndexOf('/');
				string text2 = null;
				int num2 = -1;
				if (num != -1)
				{
					text2 = text.Substring(0, num);
					num2 = Convert.ToInt32(text.Substring(num + 1), CultureInfo.InvariantCulture);
				}
				else
				{
					text2 = text;
				}
				if (text2 == "all")
				{
					arrayList.Add(new SoapTcpAddressMask(IPAddress.Any, 0));
					arrayList.Add(new SoapTcpAddressMask(IPAddress.IPv6Any, 0));
				}
				else
				{
					try
					{
						IPAddress ipaddress = IPAddress.Parse(text2);
						arrayList.Add(new SoapTcpAddressMask(ipaddress, num2));
					}
					catch
					{
						IPHostEntry hostEntry = DnsCache.GetHostEntry(text2);
						if (hostEntry != null)
						{
							foreach (IPAddress ipaddress2 in hostEntry.AddressList)
							{
								arrayList.Add(new SoapTcpAddressMask(ipaddress2, num2));
							}
						}
					}
				}
			}
			return arrayList;
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x0001D160 File Offset: 0x0001C160
		private void PurgeConnections()
		{
			ArrayList arrayList = new ArrayList();
			this._outboundCount = 0;
			this._inboundCount = 0;
			foreach (object obj in this._connections.Keys)
			{
				Uri uri = (Uri)obj;
				SoapTcpConnection soapTcpConnection = this._connections[uri] as SoapTcpConnection;
				if (soapTcpConnection.Connected)
				{
					if (soapTcpConnection.IsExpired(DateTime.Now))
					{
						soapTcpConnection.Close();
						if (soapTcpConnection.IsOutbound)
						{
							Interlocked.Decrement(ref this._outboundCount);
						}
						else
						{
							Interlocked.Decrement(ref this._inboundCount);
						}
						arrayList.Add(uri);
					}
					else if (soapTcpConnection.IsOutbound)
					{
						Interlocked.Increment(ref this._outboundCount);
					}
					else
					{
						Interlocked.Increment(ref this._inboundCount);
					}
				}
				else
				{
					arrayList.Add(uri);
				}
			}
			foreach (object obj2 in arrayList)
			{
				Uri uri2 = (Uri)obj2;
				this._connections.Remove(uri2);
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x0001D2AC File Offset: 0x0001C2AC
		public SoapTcpTransportOptions Options
		{
			get
			{
				return this._options;
			}
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x0001D2B4 File Offset: 0x0001C2B4
		internal void Send(SoapEnvelope envelope, EndpointReference destination)
		{
			SoapTcpConnection connection = this.GetConnection(destination.TransportAddress);
			connection.Send(envelope);
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x0001D2D5 File Offset: 0x0001C2D5
		[Conditional("DEBUG")]
		private static void SendDebugHelper(SoapEnvelope envelope)
		{
			if (envelope.Fault == null)
			{
			}
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0001D2E0 File Offset: 0x0001C2E0
		private void ResetIdleTimer()
		{
			if (this._timer == null)
			{
				this._timer = new global::System.Timers.Timer();
				this._timer.AutoReset = false;
				this._timer.Elapsed += this.OnTimerElapsed;
				this._timer.Enabled = false;
				this._timerInterval = this._options.IdleTimeout;
				if (this._options.SendTimeout != -1 && (this._timerInterval == -1 || this._timerInterval > this._options.SendTimeout))
				{
					this._timerInterval = this._options.SendTimeout;
				}
				if (this._options.ReceiveTimeout != -1 && (this._timerInterval == -1 || this._timerInterval > this._options.ReceiveTimeout))
				{
					this._timerInterval = this._options.ReceiveTimeout;
				}
				if (this._timerInterval != -1)
				{
					this._timerInterval >>= 1;
				}
			}
			if (this._timerInterval != -1)
			{
				if (this._connections.Count != 0)
				{
					this._timer.Interval = (double)this._timerInterval;
					this._timer.Enabled = true;
					return;
				}
				this._timer.Interval = (double)this._timerInterval;
				this._timer.Enabled = false;
			}
		}

		// Token: 0x04000545 RID: 1349
		private const string soapBindingTransportUri = "http://schemas.microsoft.com/wse/2003/06/tcp";

		// Token: 0x04000546 RID: 1350
		public static readonly string UriScheme = "soap.tcp";

		// Token: 0x04000547 RID: 1351
		private ISoapFormatter _formatter;

		// Token: 0x04000548 RID: 1352
		private ArrayList _hostAddresses = new ArrayList();

		// Token: 0x04000549 RID: 1353
		private string _longHostName;

		// Token: 0x0400054A RID: 1354
		private string _shortHostName;

		// Token: 0x0400054B RID: 1355
		private Hashtable _listeners = new Hashtable();

		// Token: 0x0400054C RID: 1356
		private Hashtable _connections = new Hashtable();

		// Token: 0x0400054D RID: 1357
		private int _outboundCount;

		// Token: 0x0400054E RID: 1358
		private int _inboundCount;

		// Token: 0x0400054F RID: 1359
		private global::System.Timers.Timer _timer;

		// Token: 0x04000550 RID: 1360
		private int _timerInterval;

		// Token: 0x04000551 RID: 1361
		private SoapTcpTransportOptions _options;

		// Token: 0x04000552 RID: 1362
		private bool disposed;
	}
}
