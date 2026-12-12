using System;
using System.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Addressing
{
	// Token: 0x02000017 RID: 23
	public class MessageID : OpenAttributeUriElement, IXmlElement, ICloneable
	{
		// Token: 0x060000DC RID: 220 RVA: 0x00005111 File Offset: 0x00004111
		public static explicit operator Uri(MessageID obj)
		{
			if (obj == null)
			{
				return null;
			}
			return obj.Value;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00005124 File Offset: 0x00004124
		public static implicit operator MessageID(Uri obj)
		{
			return new MessageID(obj);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000512C File Offset: 0x0000412C
		public static bool operator ==(MessageID obj1, MessageID obj2)
		{
			return object.Equals(obj1, obj2);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00005135 File Offset: 0x00004135
		public static bool operator !=(MessageID obj1, MessageID obj2)
		{
			return !(obj1 == obj2);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00005141 File Offset: 0x00004141
		public MessageID()
			: base(new Uri("urn:uuid:" + Guid.NewGuid()))
		{
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00005162 File Offset: 0x00004162
		public MessageID(Uri id)
			: base(id)
		{
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x0000516B File Offset: 0x0000416B
		public MessageID(XmlElement element)
			: base(element)
		{
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00005174 File Offset: 0x00004174
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00005181 File Offset: 0x00004181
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

		// Token: 0x060000E5 RID: 229 RVA: 0x00005190 File Offset: 0x00004190
		public object Clone()
		{
			MessageID messageID = new MessageID(base.Value);
			messageID.MustUnderstand = this._mustUnderstand;
			foreach (object obj in base.AnyAttributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				messageID.AnyAttributes.Add((XmlAttribute)xmlAttribute.CloneNode(true));
			}
			return messageID;
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00005214 File Offset: 0x00004214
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
			MessageID messageID = obj as MessageID;
			return base.Value.Equals(messageID.Value) && ((base.AnyAttributes.Count <= 0 && messageID.AnyAttributes.Count <= 0) || base.AnyAttributes.Equals(messageID.AnyAttributes));
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00005284 File Offset: 0x00004284
		public override int GetHashCode()
		{
			return base.Value.GetHashCode();
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00005294 File Offset: 0x00004294
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsa", "MessageID", "http://schemas.xmlsoap.org/ws/2004/08/addressing");
			if (this.MustUnderstand)
			{
				SoapHelper.SetMustUnderstand(document, xmlElement, this.MustUnderstand);
			}
			this.GetXmlAttributes(document, xmlElement);
			base.GetXmlElements(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000052EC File Offset: 0x000042EC
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "MessageID" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2004/08/addressing")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "MessageID", element.LocalName, element.NamespaceURI }));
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

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000EA RID: 234 RVA: 0x000053D8 File Offset: 0x000043D8
		// (set) Token: 0x060000EB RID: 235 RVA: 0x000053E0 File Offset: 0x000043E0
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

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000EC RID: 236 RVA: 0x000053E9 File Offset: 0x000043E9
		public XmlElement TargetElement
		{
			get
			{
				return this._targetElement;
			}
		}

		// Token: 0x04000327 RID: 807
		private XmlElement _targetElement;

		// Token: 0x04000328 RID: 808
		private bool _mustUnderstand;
	}
}
