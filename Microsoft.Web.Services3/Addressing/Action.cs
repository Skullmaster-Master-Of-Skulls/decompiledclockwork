using System;
using System.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Addressing
{
	// Token: 0x0200000A RID: 10
	public class Action : OpenAttributeUriString, IXmlElement, ICloneable
	{
		// Token: 0x0600002E RID: 46 RVA: 0x00002673 File Offset: 0x00001673
		public static explicit operator string(Action obj)
		{
			if (obj == null)
			{
				return null;
			}
			return obj.Value;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002686 File Offset: 0x00001686
		public static implicit operator Action(string obj)
		{
			return new Action(obj);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0000268E File Offset: 0x0000168E
		public static bool operator ==(Action obj1, Action obj2)
		{
			return object.Equals(obj1, obj2);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002697 File Offset: 0x00001697
		public static bool operator !=(Action obj1, Action obj2)
		{
			return !(obj1 == obj2);
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000026A3 File Offset: 0x000016A3
		public Action(string action)
			: base(action)
		{
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000026AC File Offset: 0x000016AC
		public Action(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000026BB File Offset: 0x000016BB
		// (set) Token: 0x06000035 RID: 53 RVA: 0x000026C3 File Offset: 0x000016C3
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

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000036 RID: 54 RVA: 0x000026CC File Offset: 0x000016CC
		// (set) Token: 0x06000037 RID: 55 RVA: 0x000026D9 File Offset: 0x000016D9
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

		// Token: 0x06000038 RID: 56 RVA: 0x000026E8 File Offset: 0x000016E8
		public object Clone()
		{
			Action action = new Action(base.Value);
			action.MustUnderstand = this._mustUnderstand;
			foreach (object obj in base.AnyAttributes)
			{
				XmlAttribute xmlAttribute = (XmlAttribute)obj;
				action.AnyAttributes.Add((XmlAttribute)xmlAttribute.CloneNode(true));
			}
			return action;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x0000276C File Offset: 0x0000176C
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
			Action action = obj as Action;
			return base.Value.Equals(action.Value) && ((base.AnyAttributes.Count <= 0 && action.AnyAttributes.Count <= 0) || base.AnyAttributes.Equals(action.AnyAttributes));
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000027DC File Offset: 0x000017DC
		public override int GetHashCode()
		{
			return base.Value.GetHashCode();
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000027EC File Offset: 0x000017EC
		public override XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("wsa", "Action", "http://schemas.xmlsoap.org/ws/2004/08/addressing");
			if (this.MustUnderstand)
			{
				SoapHelper.SetMustUnderstand(document, xmlElement, this.MustUnderstand);
			}
			this.GetXmlAttributes(document, xmlElement);
			base.GetXmlElements(document, xmlElement);
			return xmlElement;
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002844 File Offset: 0x00001844
		public override void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "Action" || element.NamespaceURI != "http://schemas.xmlsoap.org/ws/2004/08/addressing")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "Action", element.LocalName, element.NamespaceURI }));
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

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002930 File Offset: 0x00001930
		public XmlElement TargetElement
		{
			get
			{
				return this._targetElement;
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002938 File Offset: 0x00001938
		public override string ToString()
		{
			return base.Value;
		}

		// Token: 0x040002FE RID: 766
		private XmlElement _targetElement;

		// Token: 0x040002FF RID: 767
		private bool _mustUnderstand;
	}
}
