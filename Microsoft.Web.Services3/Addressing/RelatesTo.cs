using System;
using System.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Addressing
{
	// Token: 0x0200001D RID: 29
	public class RelatesTo : OpenAttributeUriElement, IXmlElement, ICloneable
	{
		// Token: 0x06000124 RID: 292 RVA: 0x000060EC File Offset: 0x000050EC
		public static explicit operator Uri(RelatesTo obj)
		{
			if (obj == null)
			{
				return null;
			}
			return obj.Value;
		}

		// Token: 0x06000125 RID: 293 RVA: 0x000060FF File Offset: 0x000050FF
		public static implicit operator RelatesTo(Uri obj)
		{
			return new RelatesTo(obj);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00006107 File Offset: 0x00005107
		public static bool operator ==(RelatesTo obj1, RelatesTo obj2)
		{
			return object.Equals(obj1, obj2);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00006110 File Offset: 0x00005110
		public static bool operator !=(RelatesTo obj1, RelatesTo obj2)
		{
			return !(obj1 == obj2);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000611C File Offset: 0x0000511C
		public RelatesTo(Uri related)
			: base(related)
		{
			if (related == null)
			{
				throw new ArgumentNullException("related");
			}
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00006139 File Offset: 0x00005139
		public RelatesTo(XmlElement element)
			: base(element)
		{
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00006142 File Offset: 0x00005142
		// (set) Token: 0x0600012B RID: 299 RVA: 0x0000614F File Offset: 0x0000514F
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

		// Token: 0x0600012C RID: 300 RVA: 0x00006160 File Offset: 0x00005160
		public object Clone()
		{
			RelatesTo relatesTo = new RelatesTo(base.Value);
			relatesTo.MustUnderstand = this._mustUnderstand;
			foreach (object obj in base.AnyAttributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				relatesTo.AnyAttributes.Add((XmlAttribute)xmlAttribute.CloneNode(true));
			}
			return relatesTo;
		}

		// Token: 0x0600012D RID: 301 RVA: 0x000061E4 File Offset: 0x000051E4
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
			RelatesTo relatesTo = obj as RelatesTo;
			return base.Value.Equals(relatesTo.Value) && this.RelationshipType.Equals(relatesTo.RelationshipType) && ((base.AnyAttributes.Count <= 0 && relatesTo.AnyAttributes.Count <= 0) || base.AnyAttributes.Equals(relatesTo.AnyAttributes));
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00006269 File Offset: 0x00005269
		public override int GetHashCode()
		{
			return base.Value.GetHashCode();
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00006278 File Offset: 0x00005278
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsa", "RelatesTo", "http://schemas.xmlsoap.org/ws/2004/08/addressing");
			if (this.MustUnderstand)
			{
				SoapHelper.SetMustUnderstand(document, xmlElement, this.MustUnderstand);
			}
			base.GetXmlElements(document, xmlElement);
			this.GetXmlAttributes(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000062D0 File Offset: 0x000052D0
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "RelatesTo" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2004/08/addressing")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "RelatesTo", element.LocalName, element.NamespaceURI }));
			}
			base.LoadXmlElements(element);
			foreach (object obj in element.Attributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				if (xmlAttribute.LocalName == "RelationshipType")
				{
					QualifiedName qualifiedName = QualifiedName.FromXmlAttribute(xmlAttribute);
					if (!qualifiedName.Equals(WSAddressing.AttributeValues.Reply))
					{
						throw new AddressingFormatException(SR.GetString("WSE205", new object[] { xmlAttribute.InnerText }));
					}
				}
				else if (SoapHelper.IsMustUnderstandAttribute(xmlAttribute))
				{
					this._mustUnderstand = SoapHelper.GetBooleanFromEncodedString(xmlAttribute.Value);
				}
				else
				{
					base.AnyAttributes.Add(xmlAttribute);
				}
			}
			this._targetElement = element;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000640C File Offset: 0x0000540C
		public bool Matches(SoapEnvelope message)
		{
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			RelatesTo relatesTo = message.Context.Addressing.RelatesTo;
			if (relatesTo == null)
			{
				return false;
			}
			if (!base.Value.Equals(relatesTo.Value))
			{
				return false;
			}
			if (base.AnyAttributes.Count > 0)
			{
				foreach (object obj in base.AnyAttributes)
				{
					XmlAttribute xmlAttribute = (XmlAttribute)obj;
					bool flag = false;
					int num = 0;
					while (num < relatesTo.AnyAttributes.Count && !flag)
					{
						flag = Utility.CompareXmlAttribute(xmlAttribute, relatesTo.AnyAttributes[num]) == 0;
						num++;
					}
					if (!flag)
					{
						return false;
					}
				}
				return true;
			}
			return true;
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000132 RID: 306 RVA: 0x000064F0 File Offset: 0x000054F0
		// (set) Token: 0x06000133 RID: 307 RVA: 0x000064F8 File Offset: 0x000054F8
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

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00006501 File Offset: 0x00005501
		public QualifiedName RelationshipType
		{
			get
			{
				return WSAddressing.AttributeValues.Reply;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00006508 File Offset: 0x00005508
		public XmlElement TargetElement
		{
			get
			{
				return this._targetElement;
			}
		}

		// Token: 0x0400032D RID: 813
		private XmlElement _targetElement;

		// Token: 0x0400032E RID: 814
		private bool _mustUnderstand;
	}
}
