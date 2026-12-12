using System;
using System.ComponentModel;
using System.Configuration;

namespace Microsoft.Web.Services3.Messaging.Configuration
{
	// Token: 0x02000085 RID: 133
	public class MtomConfigElement : ConfigurationElement
	{
		// Token: 0x06000447 RID: 1095 RVA: 0x00011630 File Offset: 0x00010630
		public MtomConfigElement()
		{
			this._properties.Add(this._sendMode);
			this._properties.Add(this._receiveMode);
			this._properties.Add(this._requireSoapEnvelopeFirst);
			this._properties.Add(this._maxMimeParts);
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x00011737 File Offset: 0x00010737
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x0001173F File Offset: 0x0001073F
		internal MtomReceiveMode ReceiveMode
		{
			get
			{
				return (MtomReceiveMode)base[this._receiveMode];
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x00011752 File Offset: 0x00010752
		internal MtomSendMode SendMode
		{
			get
			{
				return (MtomSendMode)base[this._sendMode];
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x00011765 File Offset: 0x00010765
		internal bool RequireSoapEnvelopeFirst
		{
			get
			{
				return (bool)base[this._requireSoapEnvelopeFirst];
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x00011778 File Offset: 0x00010778
		internal int MaxMimeParts
		{
			get
			{
				return (int)base[this._maxMimeParts];
			}
		}

		// Token: 0x0400044C RID: 1100
		private ConfigurationProperty _sendMode = new ConfigurationProperty("clientMode", typeof(MtomSendMode), MtomSendMode.Off, new EnumConverter(typeof(MtomSendMode)), null, ConfigurationPropertyOptions.None);

		// Token: 0x0400044D RID: 1101
		private ConfigurationProperty _receiveMode = new ConfigurationProperty("serverMode", typeof(MtomReceiveMode), MtomReceiveMode.Optional, new EnumConverter(typeof(MtomReceiveMode)), null, ConfigurationPropertyOptions.None);

		// Token: 0x0400044E RID: 1102
		private ConfigurationProperty _requireSoapEnvelopeFirst = new ConfigurationProperty("requireSoapEnvelopeFirst", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x0400044F RID: 1103
		private ConfigurationProperty _maxMimeParts = new ConfigurationProperty("maxMimeParts", typeof(int), 64, ConfigurationPropertyOptions.None);

		// Token: 0x04000450 RID: 1104
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
