using System;
using System.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Addressing
{
	// Token: 0x02000020 RID: 32
	public class To : OpenAttributeUriElement, IXmlElement, ICloneable
	{
		// Token: 0x06000151 RID: 337 RVA: 0x000069F9 File Offset: 0x000059F9
		public static explicit operator Uri(To obj)
		{
			if (obj == null)
			{
				return null;
			}
			return obj.Value;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00006A0C File Offset: 0x00005A0C
		public static implicit operator To(Uri uri)
		{
			return new To(uri);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00006A14 File Offset: 0x00005A14
		public static bool operator ==(To obj1, To obj2)
		{
			return object.Equals(obj1, obj2);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00006A1D File Offset: 0x00005A1D
		public static bool operator !=(To obj1, To obj2)
		{
			return !(obj1 == obj2);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00006A29 File Offset: 0x00005A29
		public To(Uri to)
			: base(to)
		{
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00006A32 File Offset: 0x00005A32
		public To(Address address)
			: base(address)
		{
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00006A3B File Offset: 0x00005A3B
		public To(XmlElement element)
			: base(element)
		{
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00006A44 File Offset: 0x00005A44
		// (set) Token: 0x06000159 RID: 345 RVA: 0x00006A51 File Offset: 0x00005A51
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

		// Token: 0x0600015A RID: 346 RVA: 0x00006A60 File Offset: 0x00005A60
		public object Clone()
		{
			To to = new To(base.Value);
			to.MustUnderstand = this._mustUnderstand;
			foreach (object obj in base.AnyAttributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				to.AnyAttributes.Add((XmlAttribute)xmlAttribute.CloneNode(true));
			}
			return to;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00006AE4 File Offset: 0x00005AE4
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			if (base.GetType() != obj.GetType())
			{
				return false;
			}
			To to = obj as To;
			return base.Value.Equals(to.Value) && ((base.AnyAttributes.Count <= 0 && to.AnyAttributes.Count <= 0) || base.AnyAttributes.Equals(to.AnyAttributes));
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00006B54 File Offset: 0x00005B54
		public override int GetHashCode()
		{
			return base.Value.GetHashCode();
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00006B64 File Offset: 0x00005B64
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsa", "To", "http://schemas.xmlsoap.org/ws/2004/08/addressing");
			if (this.MustUnderstand)
			{
				SoapHelper.SetMustUnderstand(document, xmlElement, this.MustUnderstand);
			}
			base.GetXmlElements(document, xmlElement);
			this.GetXmlAttributes(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00006BBC File Offset: 0x00005BBC
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "To" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2004/08/addressing")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "To", element.LocalName, element.NamespaceURI }));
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
			base.LoadXmlElements(element);
			this._targetElement = element;
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00006CA8 File Offset: 0x00005CA8
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00006CB0 File Offset: 0x00005CB0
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

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00006CB9 File Offset: 0x00005CB9
		public XmlElement TargetElement
		{
			get
			{
				return this._targetElement;
			}
		}

		// Token: 0x04000332 RID: 818
		private XmlElement _targetElement;

		// Token: 0x04000333 RID: 819
		private bool _mustUnderstand;
	}
}
