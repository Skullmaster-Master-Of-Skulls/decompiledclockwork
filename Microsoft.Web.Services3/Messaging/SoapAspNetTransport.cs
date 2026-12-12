using System;
using System.Diagnostics;
using System.Globalization;
using System.Web;
using System.Xml;
using Microsoft.Web.Services3.Addressing;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000A2 RID: 162
	public class SoapAspNetTransport : SoapTransport, ISoapTransport
	{
		// Token: 0x060004FC RID: 1276 RVA: 0x000141CA File Offset: 0x000131CA
		[Conditional("DEBUG")]
		internal static void Debug(string text)
		{
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x000141CC File Offset: 0x000131CC
		public SoapAspNetTransport()
			: this(null)
		{
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x000141D8 File Offset: 0x000131D8
		public SoapAspNetTransport(XmlNodeList configData)
		{
			if (configData != null)
			{
				foreach (object obj in configData)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = xmlNode as XmlElement;
					if (xmlElement != null)
					{
						string localName = xmlElement.LocalName;
					}
				}
			}
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0001424C File Offset: 0x0001324C
		internal ISoapInputChannel GetInputChannel(Uri address)
		{
			HttpContext httpContext = HttpContext.Current;
			EndpointReference endpointReference;
			if (address == null)
			{
				endpointReference = new EndpointReference(httpContext.Request.Url, new Uri(SoapAspNetTransport.UriScheme + "://" + httpContext.Request.Url.AbsolutePath));
			}
			else
			{
				endpointReference = new EndpointReference(address, new Uri(SoapAspNetTransport.UriScheme + "://" + httpContext.Request.Url.AbsolutePath));
			}
			return this.GetInputChannel(endpointReference, SoapChannelCapabilities.ActivelyListening);
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x000142D4 File Offset: 0x000132D4
		public ISoapInputChannel GetInputChannel(EndpointReference endpoint, SoapChannelCapabilities capabilities)
		{
			if (endpoint == null)
			{
				throw new ArgumentNullException("endpoint");
			}
			if (capabilities != SoapChannelCapabilities.ActivelyListening)
			{
				throw new NotSupportedException(SR.GetString("WSE802"));
			}
			if (HttpContext.Current == null)
			{
				throw new InvalidOperationException(SR.GetString("WSE803"));
			}
			if (endpoint.TransportAddress.Scheme != SoapAspNetTransport.UriScheme)
			{
				throw new ArgumentException(SR.GetString("WSE814", new object[] { endpoint.TransportAddress.Scheme }));
			}
			SoapAspNetRequestChannel soapAspNetRequestChannel = new SoapAspNetRequestChannel(endpoint, this.GetRemoteEndpoint(HttpContext.Current), this);
			soapAspNetRequestChannel.Closed += this.OnChannelClosed;
			lock (this._outputChannels.SyncRoot)
			{
				this._outputChannels.Add(soapAspNetRequestChannel);
			}
			return soapAspNetRequestChannel;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x000143BC File Offset: 0x000133BC
		public ISoapOutputChannel GetOutputChannel(EndpointReference endpoint, SoapChannelCapabilities capabilities)
		{
			if (endpoint == null)
			{
				throw new ArgumentNullException("endpoint");
			}
			if (endpoint.TransportAddress.Scheme != SoapAspNetTransport.UriScheme)
			{
				throw new ArgumentException(SR.GetString("WSE814", new object[] { endpoint.TransportAddress.Scheme }));
			}
			if (endpoint.TransportAddress.Equals(WSAddressing.AnonymousRole) || endpoint.TransportAddress.Equals(WSAddressing.AnyRole))
			{
				throw new ArgumentException(SR.GetString("WSE804"));
			}
			if (capabilities != SoapChannelCapabilities.None)
			{
				throw new NotSupportedException(SR.GetString("WSE802"));
			}
			ISoapOutputChannel soapOutputChannel = null;
			lock (this._outputChannels.SyncRoot)
			{
				soapOutputChannel = this._outputChannels[endpoint];
				if (soapOutputChannel == null && endpoint.Via != null)
				{
					soapOutputChannel = this._outputChannels[new EndpointReference(WSAddressing.AnyRole, endpoint.Via.Value)];
				}
			}
			return soapOutputChannel;
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x000144D0 File Offset: 0x000134D0
		public string SoapBindingTransportUri
		{
			get
			{
				return "http://schemas.xmlsoap.org/soap/http";
			}
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x000144D8 File Offset: 0x000134D8
		private EndpointReference GetRemoteEndpoint(HttpContext context)
		{
			string text = context.Request.UserHostAddress;
			if (text == null)
			{
				text = "unknownclient";
			}
			Uri uri;
			if (text.IndexOf(':') != -1)
			{
				uri = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}://[{1}]/{2}", new object[]
				{
					SoapAspNetTransport.UriScheme,
					text,
					context.GetHashCode()
				}));
			}
			else
			{
				uri = new Uri(string.Format(CultureInfo.InvariantCulture, "{0}://{1}/{2}", new object[]
				{
					SoapAspNetTransport.UriScheme,
					text,
					context.GetHashCode()
				}));
			}
			return new EndpointReference(WSAddressing.AnyRole, uri);
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00014580 File Offset: 0x00013580
		private void OnChannelClosed(object sender, EventArgs args)
		{
			lock (this._outputChannels.SyncRoot)
			{
				this._outputChannels.Remove((SoapAspNetRequestChannel)sender);
			}
		}

		// Token: 0x040004AA RID: 1194
		private const string soapBindingTransportUri = "http://schemas.xmlsoap.org/soap/http";

		// Token: 0x040004AB RID: 1195
		public static readonly string UriScheme = "aspnet";

		// Token: 0x040004AC RID: 1196
		private SoapOutputChannelCollection _outputChannels = new SoapOutputChannelCollection();
	}
}
