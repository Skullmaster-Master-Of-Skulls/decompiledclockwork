using System;
using System.Xml;

namespace Microsoft.Web.Services3.Addressing
{
	// Token: 0x02000015 RID: 21
	public class FaultTo : EndpointReference
	{
		// Token: 0x060000BE RID: 190 RVA: 0x00004D2A File Offset: 0x00003D2A
		public static explicit operator Uri(FaultTo obj)
		{
			if (obj == null)
			{
				return null;
			}
			return obj.Address.Value;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00004D42 File Offset: 0x00003D42
		public new static implicit operator FaultTo(Uri obj)
		{
			return new FaultTo(obj);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00004D4A File Offset: 0x00003D4A
		private FaultTo()
		{
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00004D52 File Offset: 0x00003D52
		public FaultTo(Uri address)
			: base(address)
		{
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00004D5B File Offset: 0x00003D5B
		public FaultTo(Address address)
			: base(address)
		{
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00004D64 File Offset: 0x00003D64
		public FaultTo(EndpointReference epr)
			: base(epr)
		{
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00004D6D File Offset: 0x00003D6D
		public FaultTo(XmlElement element)
			: base(element)
		{
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00004D78 File Offset: 0x00003D78
		public override object Clone()
		{
			FaultTo faultTo = new FaultTo();
			faultTo.MustUnderstand = this._mustUnderstand;
			this.MemberClone(faultTo);
			return faultTo;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00004D9F File Offset: 0x00003D9F
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00004DAC File Offset: 0x00003DAC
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

		// Token: 0x060000C8 RID: 200 RVA: 0x00004DBC File Offset: 0x00003DBC
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsa", "FaultTo", "http://schemas.xmlsoap.org/ws/2004/08/addressing");
			if (this.MustUnderstand)
			{
				SoapHelper.SetMustUnderstand(document, xmlElement, this.MustUnderstand);
			}
			this.GetXmlAttributes(document, xmlElement);
			this.GetXmlElements(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00004E14 File Offset: 0x00003E14
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "FaultTo" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2004/08/addressing")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "FaultTo", element.LocalName, element.NamespaceURI }));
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

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00004F00 File Offset: 0x00003F00
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00004F08 File Offset: 0x00003F08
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

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00004F11 File Offset: 0x00003F11
		public XmlElement TargetElement
		{
			get
			{
				return this._targetElement;
			}
		}

		// Token: 0x04000323 RID: 803
		private bool _mustUnderstand;

		// Token: 0x04000324 RID: 804
		private XmlElement _targetElement;
	}
}
