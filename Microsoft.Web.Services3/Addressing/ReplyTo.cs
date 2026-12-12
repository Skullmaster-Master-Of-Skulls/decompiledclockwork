using System;
using System.Xml;

namespace Microsoft.Web.Services3.Addressing
{
	// Token: 0x0200001E RID: 30
	public class ReplyTo : EndpointReference
	{
		// Token: 0x06000136 RID: 310 RVA: 0x00006510 File Offset: 0x00005510
		public static explicit operator Uri(ReplyTo obj)
		{
			if (obj == null)
			{
				return null;
			}
			return obj.Address.Value;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00006528 File Offset: 0x00005528
		public new static implicit operator ReplyTo(Uri obj)
		{
			return new ReplyTo(obj);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00006530 File Offset: 0x00005530
		private ReplyTo()
		{
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00006538 File Offset: 0x00005538
		public ReplyTo(Uri address)
			: base(address)
		{
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00006541 File Offset: 0x00005541
		public ReplyTo(Address address)
			: base(address)
		{
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000654A File Offset: 0x0000554A
		public ReplyTo(EndpointReference epr)
			: base(epr)
		{
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00006553 File Offset: 0x00005553
		public ReplyTo(XmlElement element)
			: base(element)
		{
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000655C File Offset: 0x0000555C
		public override object Clone()
		{
			ReplyTo replyTo = new ReplyTo();
			replyTo.MustUnderstand = this._mustUnderstand;
			this.MemberClone(replyTo);
			return replyTo;
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00006583 File Offset: 0x00005583
		// (set) Token: 0x0600013F RID: 319 RVA: 0x00006590 File Offset: 0x00005590
		public string EncodedMustUnderstand
		{
			get
			{
				return SoapHelper.GetEncodedStringFromBoolean(this._mustUnderstand);
			}
			set
			{
				this._mustUnderstand = SoapHelper.GetBooleanFromEncodedString(value);
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x000065A0 File Offset: 0x000055A0
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsa", "ReplyTo", "http://schemas.xmlsoap.org/ws/2004/08/addressing");
			if (this.MustUnderstand)
			{
				SoapHelper.SetMustUnderstand(document, xmlElement, this.MustUnderstand);
			}
			this.GetXmlAttributes(document, xmlElement);
			this.GetXmlElements(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000065F8 File Offset: 0x000055F8
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "ReplyTo" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2004/08/addressing")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "ReplyTo", element.LocalName, element.NamespaceURI }));
			}
			foreach (object obj in element.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				if (SoapHelper.IsMustUnderstandAttribute(xmlAttribute))
				{
					this._mustUnderstand = SoapHelper.GetBooleanFromEncodedString(xmlAttribute.Value);
				}
				else
				{
					base.AnyAttributes.Add(xmlAttribute);
				}
			}
			this.LoadXmlElements(element);
			this._targetElement = element;
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000142 RID: 322 RVA: 0x000066E4 File Offset: 0x000056E4
		// (set) Token: 0x06000143 RID: 323 RVA: 0x000066EC File Offset: 0x000056EC
		public bool MustUnderstand
		{
			get
			{
				return this._mustUnderstand;
			}
			set
			{
				this._mustUnderstand = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000144 RID: 324 RVA: 0x000066F5 File Offset: 0x000056F5
		public XmlElement TargetElement
		{
			get
			{
				return this._targetElement;
			}
		}

		// Token: 0x0400032F RID: 815
		private bool _mustUnderstand;

		// Token: 0x04000330 RID: 816
		private XmlElement _targetElement;
	}
}
