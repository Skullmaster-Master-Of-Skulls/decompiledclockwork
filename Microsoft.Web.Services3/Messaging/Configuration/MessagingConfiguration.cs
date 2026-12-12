using System;
using System.Configuration;

namespace Microsoft.Web.Services3.Messaging.Configuration
{
	// Token: 0x02000081 RID: 129
	public class MessagingConfiguration : ConfigurationElement
	{
		// Token: 0x0600043C RID: 1084 RVA: 0x00011408 File Offset: 0x00010408
		public MessagingConfiguration()
		{
			this._properties.Add(this._allowRedirectedResponses);
			this._properties.Add(this._executionTimeout);
			this._properties.Add(this._maxMessageLength);
			this._properties.Add(this._transports);
			this._properties.Add(this._mtom);
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x00011507 File Offset: 0x00010507
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x0001150F File Offset: 0x0001050F
		public bool AllowRedirectedResponses
		{
			get
			{
				return ((AllowRedirectedResponseConfigElement)base[this._allowRedirectedResponses]).Enabled;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x00011527 File Offset: 0x00010527
		public TimeSpan ExecutionTimeout
		{
			get
			{
				return TimeSpan.FromSeconds((double)((ExecutionTimeoutConfigElement)base[this._executionTimeout]).Value);
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x00011548 File Offset: 0x00010548
		public int MaxMessageLengthInBytes
		{
			get
			{
				int value = ((MaxMessageLengthConfigElement)base[this._maxMessageLength]).Value;
				if (value != -1)
				{
					return value << 10;
				}
				return -1;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x00011576 File Offset: 0x00010576
		public bool MtomRequireSoapEnvelopeFirst
		{
			get
			{
				return ((MtomConfigElement)base[this._mtom]).RequireSoapEnvelopeFirst;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x0001158E File Offset: 0x0001058E
		public int MtomMaxMimeParts
		{
			get
			{
				return ((MtomConfigElement)base[this._mtom]).MaxMimeParts;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x000115A6 File Offset: 0x000105A6
		public MtomReceiveMode MtomReceiveMode
		{
			get
			{
				return ((MtomConfigElement)base[this._mtom]).ReceiveMode;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000444 RID: 1092 RVA: 0x000115BE File Offset: 0x000105BE
		public MtomSendMode MtomSendMode
		{
			get
			{
				return ((MtomConfigElement)base[this._mtom]).SendMode;
			}
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x000115D6 File Offset: 0x000105D6
		public void AddTransport(string scheme, Type transport)
		{
			if (scheme == null)
			{
				throw new ArgumentNullException("scheme");
			}
			if (transport == null)
			{
				throw new ArgumentNullException("transport");
			}
			((MessagingTransportsCollection)base[this._transports]).Add(new MessagingTransportConfiguration(scheme, transport.AssemblyQualifiedName));
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00011616 File Offset: 0x00010616
		public ISoapTransport GetTransport(string scheme)
		{
			return ((MessagingTransportsCollection)base[this._transports]).GetTransport(scheme);
		}

		// Token: 0x0400043B RID: 1083
		private ConfigurationProperty _allowRedirectedResponses = new ConfigurationProperty("allowRedirectedResponses", typeof(AllowRedirectedResponseConfigElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x0400043C RID: 1084
		private ConfigurationProperty _executionTimeout = new ConfigurationProperty("executionTimeoutInSeconds", typeof(ExecutionTimeoutConfigElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x0400043D RID: 1085
		private ConfigurationProperty _maxMessageLength = new ConfigurationProperty("maxMessageLength", typeof(MaxMessageLengthConfigElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x0400043E RID: 1086
		private ConfigurationProperty _transports = new ConfigurationProperty("transports", typeof(MessagingTransportsCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x0400043F RID: 1087
		private ConfigurationProperty _mtom = new ConfigurationProperty("mtom", typeof(MtomConfigElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000440 RID: 1088
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x02000082 RID: 130
		public static class Schemes
		{
			// Token: 0x04000441 RID: 1089
			public const string HTTP = "http";

			// Token: 0x04000442 RID: 1090
			public const string HTTPS = "https";

			// Token: 0x04000443 RID: 1091
			public const string SOAPTCP = "soap.tcp";

			// Token: 0x04000444 RID: 1092
			public const string ASPNET = "aspnet";
		}
	}
}
