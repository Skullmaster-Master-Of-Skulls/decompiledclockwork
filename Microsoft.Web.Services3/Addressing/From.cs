using System;
using System.Xml;

namespace Microsoft.Web.Services3.Addressing
{
	// Token: 0x02000016 RID: 22
	public class From : EndpointReference
	{
		// Token: 0x060000CD RID: 205 RVA: 0x00004F19 File Offset: 0x00003F19
		public static explicit operator Uri(From obj)
		{
			if (obj == null)
			{
				return null;
			}
			return obj.Address.Value;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00004F31 File Offset: 0x00003F31
		public new static implicit operator From(Uri obj)
		{
			return new From(obj);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00004F39 File Offset: 0x00003F39
		private From()
		{
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00004F41 File Offset: 0x00003F41
		public From(Uri address)
			: base(address)
		{
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00004F4A File Offset: 0x00003F4A
		public From(Address address)
			: base(address)
		{
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00004F53 File Offset: 0x00003F53
		public From(EndpointReference reference)
			: base(reference)
		{
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00004F5C File Offset: 0x00003F5C
		public From(XmlElement element)
			: base(element)
		{
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00004F68 File Offset: 0x00003F68
		public override object Clone()
		{
			From from = new From();
			from.MustUnderstand = this._mustUnderstand;
			this.MemberClone(from);
			return from;
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00004F8F File Offset: 0x00003F8F
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00004F9C File Offset: 0x00003F9C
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

		// Token: 0x060000D7 RID: 215 RVA: 0x00004FAC File Offset: 0x00003FAC
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsa", "From", "http://schemas.xmlsoap.org/ws/2004/08/addressing");
			if (this.MustUnderstand)
			{
				SoapHelper.SetMustUnderstand(document, xmlElement, this.MustUnderstand);
			}
			this.GetXmlAttributes(document, xmlElement);
			this.GetXmlElements(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00005004 File Offset: 0x00004004
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "From" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2004/08/addressing")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "From", element.LocalName, element.NamespaceURI }));
			}
			base.Clear();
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

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x000050F8 File Offset: 0x000040F8
		// (set) Token: 0x060000DA RID: 218 RVA: 0x00005100 File Offset: 0x00004100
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

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00005109 File Offset: 0x00004109
		public XmlElement TargetElement
		{
			get
			{
				return this._targetElement;
			}
		}

		// Token: 0x04000325 RID: 805
		private bool _mustUnderstand;

		// Token: 0x04000326 RID: 806
		private XmlElement _targetElement;
	}
}
