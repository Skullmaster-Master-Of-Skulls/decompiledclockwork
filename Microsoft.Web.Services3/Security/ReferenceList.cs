using System;
using System.Collections;
using System.Xml;
using Microsoft.Web.Services3.Xml;

namespace Microsoft.Web.Services3.Security
{
	// Token: 0x02000189 RID: 393
	public class ReferenceList : IXmlElement
	{
		// Token: 0x06000C66 RID: 3174 RVA: 0x00036D0C File Offset: 0x00035D0C
		public ReferenceList()
		{
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x00036D1F File Offset: 0x00035D1F
		public ReferenceList(XmlElement element)
		{
			this.LoadXml(element);
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x00036D3C File Offset: 0x00035D3C
		public void Add(string reference)
		{
			if (reference == null || reference.Length == 0)
			{
				throw new ArgumentNullException("reference");
			}
			if (reference.StartsWith("#", StringComparison.Ordinal))
			{
				this._refList.Add(reference.Substring(1));
				return;
			}
			this._refList.Add(reference);
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x00036D90 File Offset: 0x00035D90
		public void Prepend(string reference)
		{
			if (reference == null || reference.Length == 0)
			{
				throw new ArgumentNullException("reference");
			}
			if (reference.StartsWith("#", StringComparison.Ordinal))
			{
				this._refList.Insert(0, reference.Substring(1));
				return;
			}
			this._refList.Insert(0, reference);
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x00036DE2 File Offset: 0x00035DE2
		internal void Clear()
		{
			this._refList.Clear();
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x00036DEF File Offset: 0x00035DEF
		public bool Contains(string reference)
		{
			if (reference == null)
			{
				throw new ArgumentNullException("reference");
			}
			if (reference.StartsWith("#", StringComparison.Ordinal))
			{
				return this._refList.Contains(reference.Substring(1));
			}
			return this._refList.Contains(reference);
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000C6C RID: 3180 RVA: 0x00036E2C File Offset: 0x00035E2C
		public int Count
		{
			get
			{
				return this._refList.Count;
			}
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x00036E39 File Offset: 0x00035E39
		public IEnumerator GetEnumerator()
		{
			return this._refList.GetEnumerator();
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x00036E48 File Offset: 0x00035E48
		public XmlElement GetXml(XmlDocument document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			XmlElement xmlElement = document.CreateElement("xenc", "ReferenceList", "http://www.w3.org/2001/04/xmlenc#");
			foreach (object obj in this._refList)
			{
				string text = (string)obj;
				XmlElement xmlElement2 = document.CreateElement("xenc", "DataReference", "http://www.w3.org/2001/04/xmlenc#");
				if (text.StartsWith("#", StringComparison.Ordinal))
				{
					xmlElement2.SetAttribute("URI", text);
				}
				else
				{
					xmlElement2.SetAttribute("URI", "#" + text);
				}
				xmlElement.AppendChild(xmlElement2);
			}
			return xmlElement;
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x00036F14 File Offset: 0x00035F14
		public void LoadXml(XmlElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			if (element.LocalName != "ReferenceList" || element.NamespaceURI != "http://www.w3.org/2001/04/xmlenc#")
			{
				throw new ArgumentException(SR.GetString("WSE002", new object[] { "ReferenceList", element.LocalName, element.NamespaceURI }));
			}
			foreach (object obj in element.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "DataReference" && xmlNode.NamespaceURI == "http://www.w3.org/2001/04/xmlenc#")
				{
					string attribute = ((XmlElement)xmlNode).GetAttribute("URI");
					if (attribute.Length != 0)
					{
						this.Add(attribute);
					}
				}
			}
		}

		// Token: 0x04000793 RID: 1939
		private ArrayList _refList = new ArrayList();
	}
}
