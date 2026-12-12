using System;
using System.Configuration;
using System.Security.Cryptography.Xml;
using System.Xml;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001F0 RID: 496
	public class KeyInfoConfiguration : ConfigurationElement
	{
		// Token: 0x06000E70 RID: 3696 RVA: 0x000411CC File Offset: 0x000401CC
		protected override void DeserializeElement(XmlReader reader, bool serializeCollectionKey)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml(reader.ReadOuterXml());
			this._tokenKeyInfo = KeyInfoHelper.LoadXmlKeyInfo(xmlDocument.DocumentElement);
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000E71 RID: 3697 RVA: 0x000411FC File Offset: 0x000401FC
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000E72 RID: 3698 RVA: 0x00041204 File Offset: 0x00040204
		public KeyInfo TokenKeyInfo
		{
			get
			{
				return this._tokenKeyInfo;
			}
		}

		// Token: 0x04000912 RID: 2322
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04000913 RID: 2323
		private KeyInfo _tokenKeyInfo;
	}
}
