using System;
using System.Configuration;
using System.Reflection;
using System.Xml;
using Microsoft.Web.Services3.Configuration;

namespace Microsoft.Web.Services3.Messaging.Configuration
{
	// Token: 0x02000087 RID: 135
	public class MessagingTransportConfiguration : ConfigElementInterceptor
	{
		// Token: 0x06000453 RID: 1107 RVA: 0x000118A4 File Offset: 0x000108A4
		public MessagingTransportConfiguration()
		{
			this._properties.Add(this._scheme);
			this._properties.Add(this._type);
			this._properties.Add(this._exclusiveAddressUse);
			this._properties.Add(this._defaultPort);
			this._properties.Add(this._idleTimeout);
			this._properties.Add(this._sendTimeout);
			this._properties.Add(this._receiveTimeout);
			this._properties.Add(this._noDelay);
			this._properties.Add(this._connectionLimit);
			this._properties.Add(this._hosts);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00011A94 File Offset: 0x00010A94
		internal MessagingTransportConfiguration(string scheme, string type)
		{
			this._scheme = new ConfigurationProperty("scheme", typeof(string), scheme, ConfigurationPropertyOptions.IsKey);
			this._type = new ConfigurationProperty("type", typeof(string), type, ConfigurationPropertyOptions.None);
			this._properties.Add(this._scheme);
			this._properties.Add(this._type);
			this._properties.Add(this._exclusiveAddressUse);
			this._properties.Add(this._defaultPort);
			this._properties.Add(this._idleTimeout);
			this._properties.Add(this._sendTimeout);
			this._properties.Add(this._receiveTimeout);
			this._properties.Add(this._noDelay);
			this._properties.Add(this._connectionLimit);
			this._properties.Add(this._hosts);
			this._transport = this.LoadTransport(this.TypeName, null);
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x00011CCD File Offset: 0x00010CCD
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00011CD5 File Offset: 0x00010CD5
		protected override void PostDeserialize()
		{
			this._transport = this.LoadTransport(this.TypeName, base.ChildNodes);
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x00011CEF File Offset: 0x00010CEF
		internal string Scheme
		{
			get
			{
				return (string)base[this._scheme];
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x00011D02 File Offset: 0x00010D02
		internal string TypeName
		{
			get
			{
				return (string)base[this._type];
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x00011D15 File Offset: 0x00010D15
		internal ISoapTransport Transport
		{
			get
			{
				return this._transport;
			}
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00011D20 File Offset: 0x00010D20
		private ISoapTransport LoadTransport(string typeName, XmlNodeList configData)
		{
			Type type;
			if (typeName == null)
			{
				if (this.Scheme == Uri.UriSchemeHttp)
				{
					type = typeof(SoapHttpTransport);
				}
				else if (this.Scheme == Uri.UriSchemeHttps)
				{
					type = typeof(SoapHttpTransport);
				}
				else
				{
					if (!(this.Scheme == SoapTcpTransport.UriScheme))
					{
						throw new ConfigurationErrorsException(SR.GetString("WSE022", new object[] { "transports", "type" }));
					}
					type = typeof(SoapTcpTransport);
				}
			}
			else
			{
				type = TypeHelper.GetType(typeName);
			}
			if (type == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("WSE022", new object[] { "transports", "type" }));
			}
			if (Utility.ImplementsInterface(type, typeof(ISoapTransport)))
			{
				ISoapTransport soapTransport;
				if (configData == null)
				{
					ConstructorInfo constructorInfo = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public, null, new Type[0], null);
					if (constructorInfo == null)
					{
						throw new ConfigurationErrorsException(SR.GetString("WSE037", new object[] { type.FullName }));
					}
					soapTransport = constructorInfo.Invoke(null) as ISoapTransport;
				}
				else
				{
					ConstructorInfo constructorInfo = type.GetConstructor(BindingFlags.Instance | BindingFlags.Public, null, new Type[] { typeof(XmlNodeList) }, null);
					if (constructorInfo == null)
					{
						throw new ConfigurationErrorsException(SR.GetString("WSE037", new object[] { type.FullName }));
					}
					soapTransport = constructorInfo.Invoke(new object[] { configData }) as ISoapTransport;
				}
				return soapTransport;
			}
			throw new ConfigurationErrorsException(SR.GetString("WSE041", new object[]
			{
				type.FullName,
				typeof(ISoapTransport).FullName
			}));
		}

		// Token: 0x04000451 RID: 1105
		private ConfigurationProperty _scheme = new ConfigurationProperty("scheme", typeof(string), string.Empty, ConfigurationPropertyOptions.IsKey);

		// Token: 0x04000452 RID: 1106
		private ConfigurationProperty _type = new ConfigurationProperty("type", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000453 RID: 1107
		private ConfigurationProperty _exclusiveAddressUse = new ConfigurationProperty("exclusiveAddressUse", typeof(EnabledAttributeElement), new EnabledAttributeElement(true), ConfigurationPropertyOptions.None);

		// Token: 0x04000454 RID: 1108
		private ConfigurationProperty _defaultPort = new ConfigurationProperty("defaultPort", typeof(DefaultPortConfigElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000455 RID: 1109
		private ConfigurationProperty _idleTimeout = new ConfigurationProperty("idleTimeoutInMilliSeconds", typeof(IdleTimeoutConfigElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000456 RID: 1110
		private ConfigurationProperty _sendTimeout = new ConfigurationProperty("sendTimeoutInMilliSeconds", typeof(TimeoutConfigElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000457 RID: 1111
		private ConfigurationProperty _receiveTimeout = new ConfigurationProperty("receiveTimeoutInMilliSeconds", typeof(TimeoutConfigElement), null, ConfigurationPropertyOptions.None);

		// Token: 0x04000458 RID: 1112
		private ConfigurationProperty _noDelay = new ConfigurationProperty("noDelay", typeof(EnabledAttributeElement), new EnabledAttributeElement(true), ConfigurationPropertyOptions.None);

		// Token: 0x04000459 RID: 1113
		private ConfigurationProperty _connectionLimit = new ConfigurationProperty("connectionLimit", typeof(TransportConnectionLimit), null, ConfigurationPropertyOptions.None);

		// Token: 0x0400045A RID: 1114
		private ConfigurationProperty _hosts = new ConfigurationProperty("hosts", typeof(TransportHosts), null, ConfigurationPropertyOptions.None);

		// Token: 0x0400045B RID: 1115
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x0400045C RID: 1116
		private ISoapTransport _transport;
	}
}
