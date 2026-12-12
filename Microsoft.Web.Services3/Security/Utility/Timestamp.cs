using System;
using System.Xml;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security.Utility
{
	// Token: 0x02000263 RID: 611
	public class Timestamp : IXmlElement
	{
		// Token: 0x060011B1 RID: 4529 RVA: 0x0004DAA0 File Offset: 0x0004CAA0
		public Timestamp()
		{
			this._created = null;
			this._expires = null;
			this._ttlInSeconds = (long)WebServicesConfiguration.SecurityConfiguration.DefaultTtlInSeconds;
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x0004DB0C File Offset: 0x0004CB0C
		public Timestamp(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x060011B3 RID: 4531 RVA: 0x0004DB5F File Offset: 0x0004CB5F
		public AttributeList AnyAttributes
		{
			get
			{
				return this._anyAttribute;
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x060011B4 RID: 4532 RVA: 0x0004DB67 File Offset: 0x0004CB67
		public ElementList AnyElements
		{
			get
			{
				return this._anyElement;
			}
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x0004DB70 File Offset: 0x0004CB70
		public Timestamp Clone()
		{
			Timestamp timestamp = new Timestamp();
			timestamp._created = this._created;
			timestamp._expires = this._expires;
			timestamp.TtlInSeconds = this.TtlInSeconds;
			foreach (object obj in this._anyAttribute)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				timestamp.AnyAttributes.Add(xmlAttribute);
			}
			foreach (object obj2 in this._anyElement)
			{
				XmlElement xmlElement = (XmlElement)obj2;
				timestamp.AnyElements.Add(xmlElement);
			}
			return timestamp;
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x060011B6 RID: 4534 RVA: 0x0004DC54 File Offset: 0x0004CC54
		public DateTime Created
		{
			get
			{
				if (this._created == null)
				{
					return DateTime.MinValue;
				}
				return this._created.Value;
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x060011B7 RID: 4535 RVA: 0x0004DC6F File Offset: 0x0004CC6F
		public DateTime Expires
		{
			get
			{
				if (this._expires == null)
				{
					return DateTime.MaxValue;
				}
				return this._expires.Value;
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x060011B8 RID: 4536 RVA: 0x0004DC8A File Offset: 0x0004CC8A
		// (set) Token: 0x060011B9 RID: 4537 RVA: 0x0004DC92 File Offset: 0x0004CC92
		public long TtlInSeconds
		{
			get
			{
				return this._ttlInSeconds;
			}
			set
			{
				if (value < 0L)
				{
					if (value != -1L)
					{
						throw new ArgumentException(SR.GetString("WSE060"), "TtlInSeconds");
					}
					this._expires = null;
				}
				this._ttlInSeconds = value;
			}
		}

		// Token: 0x060011BA RID: 4538 RVA: 0x0004DCC4 File Offset: 0x0004CCC4
		public void CheckValid()
		{
			if (this._created != null && this._created.IsPostDated())
			{
				throw new SecurityFault("An error was discovered processing the <Security> header", SecurityFault.InvalidSecurityCode, new Exception(SR.GetString("WSE065")));
			}
			if (this._expires != null && this._expires.IsExpired())
			{
				throw new SecurityFault("Message Expired", TimestampFault.MessageExpiredCode, new Exception(SR.GetString("WSE066")));
			}
			if (this._created != null && this._expires != null && this._created.Value.CompareTo(this._expires.Value) > 0)
			{
				throw new SecurityFault("An error was discovered processing the <Security> header", SecurityFault.InvalidSecurityCode, new Exception("<Expires> element is referring to a date time which is earlier than the created date time.  Created: " + XmlConvert.ToString(this.Created.ToUniversalTime(), "yyyy-MM-ddTHH:mm:ssZ") + ". Expires: " + XmlConvert.ToString(this.Expires.ToUniversalTime(), "yyyy-MM-ddTHH:mm:ssZ")));
			}
		}

		// Token: 0x060011BB RID: 4539 RVA: 0x0004DDC0 File Offset: 0x0004CDC0
		public XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			this._created = new Created(DateTime.Now);
			if (this._ttlInSeconds >= 0L)
			{
				TimeSpan timeSpan = DateTime.MaxValue.Subtract(this.Created);
				if ((double)this._ttlInSeconds >= timeSpan.TotalSeconds)
				{
					this._expires = new Expires(DateTime.MaxValue);
				}
				else
				{
					this._expires = new Expires(this.Created.AddSeconds((double)this._ttlInSeconds));
				}
			}
			XmlElement xmlElement = document.CreateElement("wsu", "Timestamp", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd");
			foreach (object obj in this.AnyAttributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				xmlElement.Attributes.Append((XmlAttribute)document.ImportNode(xmlAttribute, true));
			}
			if (this.Id != null && this.Id.Length > 0)
			{
				xmlElement.SetAttribute("Id", "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd", this.Id);
			}
			if (this._created != null && this._created.Value != DateTime.MinValue)
			{
				xmlElement.AppendChild(this._created.GetXml(document));
			}
			if (this._expires != null && this._expires.Value != DateTime.MaxValue)
			{
				xmlElement.AppendChild(this._expires.GetXml(document));
			}
			foreach (object obj2 in this.AnyElements)
			{
				XmlElement xmlElement2 = (XmlElement)obj2;
				xmlElement.AppendChild(document.ImportNode(xmlElement2, true));
			}
			return xmlElement;
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x060011BC RID: 4540 RVA: 0x0004DFB4 File Offset: 0x0004CFB4
		// (set) Token: 0x060011BD RID: 4541 RVA: 0x0004DFBC File Offset: 0x0004CFBC
		public string Id
		{
			get
			{
				return this._id;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._id = value;
			}
		}

		// Token: 0x060011BE RID: 4542 RVA: 0x0004DFD4 File Offset: 0x0004CFD4
		public void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "Timestamp" || element.NamespaceURI != "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "Timestamp", element.LocalName, element.NamespaceURI }));
			}
			this._created = null;
			this._expires = null;
			this._ttlInSeconds = -1L;
			foreach (object obj in element.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				string localName;
				if ((localName = xmlAttribute.LocalName) != null && localName == "Id")
				{
					this.Id = xmlAttribute.InnerText;
				}
				else
				{
					this.AnyAttributes.Add(xmlAttribute);
				}
			}
			if (element.HasChildNodes)
			{
				foreach (object obj2 in element.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj2;
					XmlElement xmlElement = xmlNode as XmlElement;
					if (xmlElement != null)
					{
						if (xmlElement.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd")
						{
							string localName2;
							if ((localName2 = xmlElement.LocalName) != null)
							{
								if (!(localName2 == "Created"))
								{
									if (!(localName2 == "Expires"))
									{
										goto IL_020A;
									}
								}
								else
								{
									if (this._created != null)
									{
										throw new TimestampFormatException(SR.GetString("WSE001", new object[] { "Timestamp", "Created" }));
									}
									try
									{
										this._created = new Created(xmlElement);
										continue;
									}
									catch (Exception ex)
									{
										throw new TimestampFormatException(TimestampFormatException.BadCreatedElement, ex);
									}
								}
								if (this._expires != null)
								{
									throw new TimestampFormatException(SR.GetString("WSE001", new object[] { "Timestamp", "Expires" }));
								}
								try
								{
									this._expires = new Expires(xmlElement);
									continue;
								}
								catch (Exception ex2)
								{
									throw new TimestampFormatException(TimestampFormatException.BadExpiresElement, ex2);
								}
							}
							IL_020A:
							this.AnyElements.Add(xmlElement);
						}
						else
						{
							this.AnyElements.Add(xmlElement);
						}
					}
				}
			}
			this.CheckValid();
			if (this._expires != null && this._created != null)
			{
				this._ttlInSeconds = (long)this._expires.Value.Subtract(this._created.Value).TotalSeconds;
			}
			this._targetElement = element;
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x060011BF RID: 4543 RVA: 0x0004E2DC File Offset: 0x0004D2DC
		public XmlElement TargetElement
		{
			get
			{
				return this._targetElement;
			}
		}

		// Token: 0x04000AA7 RID: 2727
		private XmlElement _targetElement;

		// Token: 0x04000AA8 RID: 2728
		private Created _created;

		// Token: 0x04000AA9 RID: 2729
		private Expires _expires;

		// Token: 0x04000AAA RID: 2730
		private long _ttlInSeconds;

		// Token: 0x04000AAB RID: 2731
		private string _id = "Timestamp-" + Guid.NewGuid().ToString();

		// Token: 0x04000AAC RID: 2732
		private AttributeList _anyAttribute = new AttributeList();

		// Token: 0x04000AAD RID: 2733
		private ElementList _anyElement = new ElementList();
	}
}
