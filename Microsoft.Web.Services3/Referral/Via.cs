using System;
using System.Xml;
using Microsoft.Web.Services3.Addressing;
using Microsoft.Web.Services3.Configuration;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Referral
{
	// Token: 0x0200015E RID: 350
	public class Via : WSESoapHeader, ICloneable, IXmlElement
	{
		// Token: 0x06000AD4 RID: 2772 RVA: 0x0002F510 File Offset: 0x0002E510
		public static implicit operator Uri(Via via)
		{
			if (via == null)
			{
				throw new ArgumentNullException("via");
			}
			return via._value;
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x0002F52C File Offset: 0x0002E52C
		public static implicit operator Via(Uri uri)
		{
			return new Via(uri);
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x0002F534 File Offset: 0x0002E534
		public static bool operator ==(Via obj1, Via obj2)
		{
			return object.Equals(obj1, obj2);
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x0002F53D File Offset: 0x0002E53D
		public static bool operator !=(Via obj1, Via obj2)
		{
			return !(obj1 == obj2);
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x0002F549 File Offset: 0x0002E549
		public Via(Uri value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.Value = value;
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x0002F56C File Offset: 0x0002E56C
		public Via(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x0002F57B File Offset: 0x0002E57B
		public object Clone()
		{
			return new Via(this._value);
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0002F588 File Offset: 0x0002E588
		internal int CompareTo(object obj)
		{
			if (obj == null)
			{
				return 1;
			}
			if (!(obj is Via))
			{
				throw new ArgumentException(SR.GetString("WSE2215"));
			}
			Via via = (Via)obj;
			return this._value.AbsoluteUri.CompareTo(via._value.AbsoluteUri);
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0002F5D4 File Offset: 0x0002E5D4
		public override bool Equals(object obj)
		{
			return obj != null && base.GetType() == obj.GetType() && this._value.Equals(((Via)obj)._value);
		}

		// Token: 0x06000ADD RID: 2781 RVA: 0x0002F601 File Offset: 0x0002E601
		public override int GetHashCode()
		{
			return this._value.GetHashCode();
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x0002F610 File Offset: 0x0002E610
		public XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("r", "via", "http://schemas.xmlsoap.org/ws/2001/10/referral");
			xmlElement.InnerText = this._value.ToString();
			return xmlElement;
		}

		// Token: 0x06000ADF RID: 2783 RVA: 0x0002F654 File Offset: 0x0002E654
		public void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "via" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2001/10/referral")
			{
				throw new ArgumentException(SR.GetString("WSE2216"));
			}
			this.Value = new Uri(Utility.GetNodeText(element, true));
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x0002F6B5 File Offset: 0x0002E6B5
		// (set) Token: 0x06000AE1 RID: 2785 RVA: 0x0002F6C0 File Offset: 0x0002E6C0
		public Uri Value
		{
			get
			{
				return this._value;
			}
			set
			{
				if (null == value)
				{
					throw new ArgumentNullException("Value");
				}
				if (value.Equals(WSAddressing.AnonymousRole))
				{
					throw new ArgumentException(SR.GetString("WSE635"));
				}
				if (WebServicesConfiguration.MessagingConfiguration.GetTransport(value.Scheme) == null)
				{
					throw new ArgumentException(SR.GetString("WSE635"));
				}
				this._value = value;
			}
		}

		// Token: 0x0400070B RID: 1803
		private Uri _value;
	}
}
