using System;
using System.Collections;
using System.Configuration;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Diagnostics;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x0200009F RID: 159
	public abstract class SoapTransport
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060004E4 RID: 1252 RVA: 0x00013B51 File Offset: 0x00012B51
		// (remove) Token: 0x060004E5 RID: 1253 RVA: 0x00013B68 File Offset: 0x00012B68
		public static event SoapTransport.DispatchFailedEventHandler DispatchFailed;

		// Token: 0x060004E6 RID: 1254 RVA: 0x00013B80 File Offset: 0x00012B80
		public static string GetCanonicalHostName(Uri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (SoapTransport._longHostName == null)
			{
				lock (SoapTransport._hostNameLock)
				{
					if (SoapTransport._longHostName == null)
					{
						IPHostEntry hostEntry = DnsCache.GetHostEntry(DnsCache.GetHostName());
						SoapTransport._hostAddresses = new ArrayList();
						foreach (IPAddress ipaddress in hostEntry.AddressList)
						{
							if (!IPAddress.IsLoopback(ipaddress))
							{
								SoapTransport._hostAddresses.Add(ipaddress);
							}
						}
						SoapTransport._longHostName = hostEntry.HostName.ToLower(CultureInfo.InvariantCulture);
						int num = SoapTransport._longHostName.IndexOf('.');
						if (num != -1)
						{
							SoapTransport._shortHostName = SoapTransport._longHostName.Substring(0, num);
						}
						else
						{
							SoapTransport._shortHostName = SoapTransport._longHostName;
						}
					}
				}
			}
			string host = uri.Host;
			switch (uri.HostNameType)
			{
			case UriHostNameType.Dns:
				return SoapTransport.GetHostByName(host);
			case UriHostNameType.IPv4:
			case UriHostNameType.IPv6:
				return SoapTransport.GetHostByAddress(host);
			}
			return SoapTransport._longHostName;
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00013CB0 File Offset: 0x00012CB0
		private static string GetHostByAddress(string host)
		{
			if (host == "127.0.0.1")
			{
				return "localhost";
			}
			try
			{
				IPAddress ipaddress = IPAddress.Parse(host);
				if (ipaddress.Equals(IPAddress.IPv6Loopback))
				{
					return "localhost";
				}
				for (int i = 0; i < SoapTransport._hostAddresses.Count; i++)
				{
					if (ipaddress.Equals(SoapTransport._hostAddresses[i]))
					{
						return SoapTransport._longHostName;
					}
				}
				IPHostEntry hostEntry = DnsCache.GetHostEntry(ipaddress);
				if (hostEntry != null)
				{
					return hostEntry.HostName.ToLower(CultureInfo.InvariantCulture);
				}
			}
			catch (SocketException)
			{
			}
			return host;
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00013D54 File Offset: 0x00012D54
		private static string GetHostByName(string host)
		{
			if (string.Compare(host, "localhost", true, CultureInfo.CurrentCulture) == 0 && Socket.SupportsIPv4)
			{
				return "localhost";
			}
			if (string.Compare(host, SoapTransport._shortHostName, true, CultureInfo.CurrentCulture) == 0)
			{
				return SoapTransport._longHostName;
			}
			if (string.Compare(host, SoapTransport._longHostName, true, CultureInfo.CurrentCulture) == 0)
			{
				return SoapTransport._longHostName;
			}
			try
			{
				IPHostEntry hostEntry = DnsCache.GetHostEntry(host);
				if (hostEntry != null)
				{
					return hostEntry.HostName.ToLower(CultureInfo.InvariantCulture);
				}
			}
			catch (SocketException)
			{
			}
			return host;
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00013DE8 File Offset: 0x00012DE8
		public static ISoapFormatter LoadFormatter(string typeName)
		{
			Type type = TypeHelper.GetType(typeName, false);
			if (type != null)
			{
				return SoapTransport.LoadFormatter(type);
			}
			throw new ConfigurationErrorsException(SR.GetString("WSE040", new object[] { typeName }));
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00013E24 File Offset: 0x00012E24
		public static ISoapFormatter LoadFormatter(Type type)
		{
			if (!Utility.ImplementsInterface(type, typeof(ISoapFormatter)))
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE041", new object[]
				{
					type.FullName,
					typeof(ISoapFormatter).FullName
				}));
			}
			ConstructorInfo constructor = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public, null, new Type[0], null);
			if (constructor == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE037", new object[] { type.FullName }));
			}
			return constructor.Invoke(null) as ISoapFormatter;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00013EC0 File Offset: 0x00012EC0
		public static ISoapInputChannel StaticGetInputChannel(EndpointReference endpoint, SoapChannelCapabilities capabilities)
		{
			ISoapTransport transport = SoapTransport.GetTransport(endpoint);
			if (transport != null)
			{
				return transport.GetInputChannel(endpoint, capabilities);
			}
			return null;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00013EE4 File Offset: 0x00012EE4
		public static ISoapOutputChannel StaticGetOutputChannel(EndpointReference endpoint)
		{
			ISoapTransport transport = SoapTransport.GetTransport(endpoint);
			if (transport != null)
			{
				return transport.GetOutputChannel(endpoint, SoapChannelCapabilities.None);
			}
			return null;
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00013F05 File Offset: 0x00012F05
		public static ISoapTransport GetTransport(EndpointReference endpoint)
		{
			if (endpoint == null)
			{
				throw new ArgumentNullException("endpoint");
			}
			return SoapTransport.GetTransport(endpoint.TransportAddress.Scheme);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00013F2B File Offset: 0x00012F2B
		public static ISoapTransport GetTransport(string scheme)
		{
			return WebServicesConfiguration.MessagingConfiguration.GetTransport(scheme);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00013F38 File Offset: 0x00012F38
		protected virtual void RaiseDispatchFailed(SoapEnvelope message)
		{
			if (SoapTransport.DispatchFailed != null)
			{
				SoapTransport.DispatchFailed(this, new SoapTransport.DispatchFailedEventArgs(message));
				return;
			}
			EventLog.WriteError(string.Format(CultureInfo.InvariantCulture, "Message Dispatch Failure: {0}", new object[] { message.OuterXml }));
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00013F84 File Offset: 0x00012F84
		protected bool DispatchMessage(SoapEnvelope message)
		{
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			if (message.Context.Addressing.To == null)
			{
				return false;
			}
			SoapInputChannel soapInputChannel = null;
			lock (this._inputChannels.SyncRoot)
			{
				soapInputChannel = this.GetInputChannel(message) as SoapInputChannel;
				if (soapInputChannel != null)
				{
					soapInputChannel.Enqueue(message);
				}
			}
			if (soapInputChannel == null)
			{
				this.RaiseDispatchFailed(message);
			}
			return soapInputChannel != null;
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x00014010 File Offset: 0x00013010
		protected ISoapInputChannel GetInputChannel(SoapEnvelope message)
		{
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			if (message.Context.Addressing.To == null)
			{
				return null;
			}
			ISoapInputChannel soapInputChannel = null;
			ISoapInputChannel soapInputChannel2;
			lock (this._inputChannels.SyncRoot)
			{
				IEnumerator enumerator = this._inputChannels.GetEnumerator(message.Context.Addressing.To.Value);
				while (soapInputChannel == null && enumerator.MoveNext())
				{
					if (((ISoapInputChannel)enumerator.Current).LocalEndpoint.Matches(message))
					{
						soapInputChannel = (ISoapInputChannel)enumerator.Current;
					}
				}
				if (soapInputChannel == null)
				{
					enumerator = this._inputChannels.GetEnumerator(WSAddressing.AnyRole);
					while (soapInputChannel == null && enumerator.MoveNext())
					{
						if (((ISoapInputChannel)enumerator.Current).LocalEndpoint.Matches(message))
						{
							soapInputChannel = (ISoapInputChannel)enumerator.Current;
						}
					}
				}
				soapInputChannel2 = soapInputChannel;
			}
			return soapInputChannel2;
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0001410C File Offset: 0x0001310C
		protected SoapEnvelope GetFaultMessage(SoapEnvelope message, Exception fault)
		{
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			if (fault == null)
			{
				throw new ArgumentNullException("fault");
			}
			SoapEnvelope soapEnvelope = new SoapEnvelope(fault, message.Context.Actor, message.SoapVersion);
			soapEnvelope.Context.Addressing.SetFaultResponseHeaders(message.Context.Addressing);
			soapEnvelope.Context.Addressing.GetXml(soapEnvelope);
			return soapEnvelope;
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x0001417A File Offset: 0x0001317A
		protected SoapInputChannelCollection InputChannels
		{
			get
			{
				return this._inputChannels;
			}
		}

		// Token: 0x040004A4 RID: 1188
		private static object _hostNameLock = new object();

		// Token: 0x040004A5 RID: 1189
		private static string _longHostName = null;

		// Token: 0x040004A6 RID: 1190
		private static string _shortHostName = null;

		// Token: 0x040004A7 RID: 1191
		private static ArrayList _hostAddresses = null;

		// Token: 0x040004A8 RID: 1192
		private SoapInputChannelCollection _inputChannels = new SoapInputChannelCollection();

		// Token: 0x020000A0 RID: 160
		public sealed class DispatchFailedEventArgs : EventArgs
		{
			// Token: 0x060004F6 RID: 1270 RVA: 0x000141B3 File Offset: 0x000131B3
			public DispatchFailedEventArgs(SoapEnvelope message)
			{
				this._message = message;
			}

			// Token: 0x17000120 RID: 288
			// (get) Token: 0x060004F7 RID: 1271 RVA: 0x000141C2 File Offset: 0x000131C2
			public SoapEnvelope Message
			{
				get
				{
					return this._message;
				}
			}

			// Token: 0x040004A9 RID: 1193
			private SoapEnvelope _message;
		}

		// Token: 0x020000A1 RID: 161
		// (Invoke) Token: 0x060004F9 RID: 1273
		public delegate void DispatchFailedEventHandler(object sender, SoapTransport.DispatchFailedEventArgs e);
	}
}
