using System;
using System.Xml;
using Microsoft.Web.Services3.Security.Utility;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x0200017D RID: 381
	public class LifeTime : IXmlElement
	{
		// Token: 0x06000BF0 RID: 3056 RVA: 0x0003437D File Offset: 0x0003337D
		public LifeTime(long ttlInSeconds)
		{
			if (ttlInSeconds < 0L && ttlInSeconds != -1L)
			{
				throw new ArgumentException(SR.GetString("WSE060"), "TtlInSeconds");
			}
			if (ttlInSeconds != -1L)
			{
				this._expires = new Expires(DateTime.Now, ttlInSeconds);
			}
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x000343BC File Offset: 0x000333BC
		public LifeTime(DateTime created, long ttlInSeconds)
		{
			if (ttlInSeconds < 0L && ttlInSeconds != -1L)
			{
				throw new ArgumentException(SR.GetString("WSE060"), "TtlInSeconds");
			}
			this._created = new Created(created);
			if (ttlInSeconds != -1L)
			{
				this._expires = new Expires(created, ttlInSeconds);
			}
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x0003440C File Offset: 0x0003340C
		public LifeTime(DateTime expires)
		{
			if (expires != DateTime.MaxValue && DateTime.Now.CompareTo(expires) > 0)
			{
				throw new ArgumentException(SR.GetString("WSE2248"), "expires");
			}
			this._expires = new Expires(expires);
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x00034460 File Offset: 0x00033460
		public LifeTime(DateTime created, DateTime expires)
		{
			if (expires != DateTime.MaxValue && DateTime.Now.CompareTo(expires) > 0)
			{
				throw new ArgumentException(SR.GetString("WSE2248"), "expires");
			}
			if (created.CompareTo(expires) > 0)
			{
				throw new ArgumentException(SR.GetString("WSE2249"), "expires");
			}
			this._created = new Created(created);
			this._expires = new Expires(expires);
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x000344DE File Offset: 0x000334DE
		public LifeTime(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x000344ED File Offset: 0x000334ED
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

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x00034508 File Offset: 0x00033508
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

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x00034523 File Offset: 0x00033523
		public bool IsCurrent
		{
			get
			{
				return (this._created == null || !this._created.IsPostDated()) && (this._expires == null || !this._expires.IsExpired());
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x00034554 File Offset: 0x00033554
		public bool IsExpired
		{
			get
			{
				return this._expires != null && this._expires.IsExpired();
			}
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x0003456C File Offset: 0x0003356C
		public XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wst", "Lifetime", "http://schemas.xmlsoap.org/ws/2005/02/trust");
			if (this._created != null && this._created.Value != DateTime.MinValue)
			{
				xmlElement.AppendChild(this._created.GetXml(document));
			}
			if (this._expires != null && this._expires.Value != DateTime.MaxValue)
			{
				xmlElement.AppendChild(this._expires.GetXml(document));
			}
			return xmlElement;
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x00034604 File Offset: 0x00033604
		public void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "Lifetime" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2005/02/trust")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "Lifetime", element.LocalName, element.NamespaceURI }));
			}
			this._created = null;
			this._expires = null;
			if (element.HasChildNodes)
			{
				foreach (object obj in element.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = xmlNode as XmlElement;
					if (xmlElement != null)
					{
						if (xmlElement.NamespaceURI == "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd")
						{
							string localName;
							if ((localName = xmlElement.LocalName) != null)
							{
								if (!(localName == "Created"))
								{
									if (localName == "Expires")
									{
										if (this._expires != null)
										{
											throw new InvalidOperationException(SR.GetString("WSE001", new object[] { "Lifetime", "Expires" }));
										}
										this._expires = new Expires(xmlElement);
										continue;
									}
								}
								else
								{
									if (this._created != null)
									{
										throw new InvalidOperationException(SR.GetString("WSE001", new object[] { "Lifetime", "Created" }));
									}
									this._created = new Created(xmlElement);
									continue;
								}
							}
							throw new ArgumentException(SR.GetString("WSE705", new object[] { xmlElement.LocalName }));
						}
						throw new ArgumentException(SR.GetString("WSE705", new object[] { xmlElement.LocalName }));
					}
				}
			}
			if (this._created != null && this._expires != null && this._created.Value.CompareTo(this._expires.Value) > 0)
			{
				throw new ArgumentException(SR.GetString("WSE2251") + XmlConvert.ToString(this.Created.ToUniversalTime(), "yyyy-MM-ddTHH:mm:ssZ") + ". Expires: " + XmlConvert.ToString(this.Expires.ToUniversalTime(), "yyyy-MM-ddTHH:mm:ssZ"));
			}
		}

		// Token: 0x04000759 RID: 1881
		private Created _created;

		// Token: 0x0400075A RID: 1882
		private Expires _expires;
	}
}
