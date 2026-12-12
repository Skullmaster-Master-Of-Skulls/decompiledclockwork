using System;
using System.Configuration;
using System.Globalization;
using System.Security.Cryptography.Xml;
using System.Xml;
using Microsoft.Web.Services3.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Tokens
{
	// Token: 0x02000234 RID: 564
	public class KerberosTokenManager : KeyIdentifierCachedSecurityTokenManager
	{
		// Token: 0x060010A1 RID: 4257 RVA: 0x00048277 File Offset: 0x00047277
		public KerberosTokenManager()
		{
			this.DefaultKeyAlgorithm = "AES128";
			this._renewalWindow = TimeSpan.FromMinutes(1.0);
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x000482B4 File Offset: 0x000472B4
		public KerberosTokenManager(XmlNodeList configData)
			: base(configData)
		{
			if (configData != null)
			{
				foreach (object obj in configData)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement = xmlNode as XmlElement;
						string localName;
						if ((localName = xmlElement.LocalName) != null)
						{
							if (!(localName == "keyAlgorithm"))
							{
								if (localName == "renewalWindowInSeconds")
								{
									if (this._renewalWindow != TimeSpan.MinValue)
									{
										throw new ConfigurationErrorsException(SR.GetString("WSE001", new object[]
										{
											xmlElement.ParentNode.LocalName,
											xmlElement.LocalName
										}), xmlElement);
									}
									string attribute = xmlElement.GetAttribute("value");
									if (attribute == null || attribute.Length == 0)
									{
										throw new ConfigurationErrorsException(SR.GetString("WSE022", new object[] { xmlElement.LocalName, "value" }), xmlElement);
									}
									int num = Convert.ToInt32(attribute, CultureInfo.CurrentCulture);
									if (num < 0)
									{
										throw new ConfigurationErrorsException(SR.GetString("WSE048", new object[] { xmlElement.LocalName, num }), xmlElement);
									}
									this._renewalWindow = TimeSpan.FromSeconds((double)num);
								}
							}
							else
							{
								string attribute2 = xmlElement.GetAttribute("name");
								if (attribute2 == null || attribute2.Length == 0)
								{
									throw new ConfigurationErrorsException(SR.GetString("WSE022", new object[] { xmlElement.LocalName, "name" }), xmlElement);
								}
								this.DefaultKeyAlgorithm = attribute2;
							}
						}
					}
				}
			}
			if (this._renewalWindow == TimeSpan.MinValue)
			{
				this._renewalWindow = TimeSpan.FromMinutes(1.0);
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x060010A3 RID: 4259 RVA: 0x000484D0 File Offset: 0x000474D0
		// (set) Token: 0x060010A4 RID: 4260 RVA: 0x000484D8 File Offset: 0x000474D8
		public override string DefaultKeyAlgorithm
		{
			get
			{
				return this._defaultKeyAlgorithm;
			}
			set
			{
				KeyAlgorithm.VerifyValidAlgorithm(value);
				this._defaultKeyAlgorithm = value;
			}
		}

		// Token: 0x060010A5 RID: 4261 RVA: 0x000484E7 File Offset: 0x000474E7
		public override SecurityToken LoadTokenFromKeyInfo(KeyInfo keyInfo)
		{
			return base.LoadTokenFromKeyInfo(keyInfo) as KerberosToken;
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x000484F8 File Offset: 0x000474F8
		public override SecurityToken LoadTokenFromXml(XmlElement element)
		{
			KerberosToken kerberosToken = new KerberosToken(element);
			KerberosToken kerberosToken2 = this.TokenCache[kerberosToken.KeyIdentifier.Identifier] as KerberosToken;
			if (kerberosToken2 != null)
			{
				return kerberosToken2;
			}
			return kerberosToken;
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x060010A7 RID: 4263 RVA: 0x0004852E File Offset: 0x0004752E
		public TimeSpan RenewalWindow
		{
			get
			{
				return this._renewalWindow;
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x060010A8 RID: 4264 RVA: 0x00048536 File Offset: 0x00047536
		public override string TokenType
		{
			get
			{
				return "http://docs.oasis-open.org/wss/oasis-wss-kerberos-token-profile-1.1#GSS_Kerberosv5_AP_REQ";
			}
		}

		// Token: 0x04000985 RID: 2437
		private TimeSpan _renewalWindow = TimeSpan.MinValue;

		// Token: 0x04000986 RID: 2438
		private string _defaultKeyAlgorithm = "AES128";
	}
}
