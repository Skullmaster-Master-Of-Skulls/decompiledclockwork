using System;
using System.Collections;
using System.IO;
using System.Security.Cryptography.Xml;
using System.Xml;
using System.Xml.XPath;

namespace Microsoft.Web.Services3.Security.Xml
{
	// Token: 0x02000284 RID: 644
	public class XmlDsigXPathTransform : Transform
	{
		// Token: 0x060012AF RID: 4783 RVA: 0x00052890 File Offset: 0x00051890
		public XmlDsigXPathTransform()
		{
			base.Algorithm = "http://www.w3.org/TR/1999/REC-xpath-19991116";
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x000528A3 File Offset: 0x000518A3
		public XmlDsigXPathTransform(string xpath, XmlNamespaceManager namespaces)
		{
			if (xpath == null)
			{
				throw new ArgumentNullException("xpath");
			}
			this._xpath = xpath;
			this._nsm = namespaces;
			base.Algorithm = "http://www.w3.org/TR/1999/REC-xpath-19991116";
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x000528D4 File Offset: 0x000518D4
		protected override XmlNodeList GetInnerXml()
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlElement xmlElement = xmlDocument.CreateElement("XPath", "http://www.w3.org/2000/09/xmldsig#");
			if (this._nsm != null)
			{
				foreach (object obj in this._nsm)
				{
					string text = (string)obj;
					string text2;
					if (((text2 = text) == null || (!(text2 == "xml") && !(text2 == "xmlns"))) && text != null && text.Length != 0)
					{
						xmlElement.SetAttribute("xmlns:" + text, this._nsm.LookupNamespace(text));
					}
				}
			}
			xmlElement.InnerXml = this._xpath;
			xmlDocument.AppendChild(xmlElement);
			return xmlDocument.ChildNodes;
		}

		// Token: 0x060012B2 RID: 4786 RVA: 0x000529B0 File Offset: 0x000519B0
		public override object GetOutput()
		{
			if (this._output == null)
			{
				XPathNavigator xpathNavigator = this._inputDocument.CreateNavigator();
				XPathNodeIterator xpathNodeIterator = xpathNavigator.Select("//. | //@* | //namespace::*");
				this._output = new CanonicalXmlNodeList();
				this._xpathExpr = xpathNavigator.Compile(this._xpath);
				this._xpathExpr.SetContext(this._nsm);
				while (xpathNodeIterator.MoveNext())
				{
					XPathNavigator xpathNavigator2 = xpathNodeIterator.Current;
					XmlNode node = ((IHasXmlNode)xpathNavigator2).GetNode();
					object obj = xpathNodeIterator.Current.Evaluate(this._xpathExpr);
					if (obj is bool && (bool)obj)
					{
						this._output.Add(node);
					}
				}
			}
			return this._output;
		}

		// Token: 0x060012B3 RID: 4787 RVA: 0x00052A5E File Offset: 0x00051A5E
		public override object GetOutput(Type type)
		{
			return this.GetOutput();
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x060012B4 RID: 4788 RVA: 0x00052A66 File Offset: 0x00051A66
		public override Type[] InputTypes
		{
			get
			{
				return (Type[])XmlDsigXPathTransform.inputTypes.Clone();
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x060012B5 RID: 4789 RVA: 0x00052A77 File Offset: 0x00051A77
		// (set) Token: 0x060012B6 RID: 4790 RVA: 0x00052A7F File Offset: 0x00051A7F
		protected XmlNamespaceManager Namespaces
		{
			get
			{
				return this._nsm;
			}
			set
			{
				this._nsm = value;
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x060012B7 RID: 4791 RVA: 0x00052A88 File Offset: 0x00051A88
		public override Type[] OutputTypes
		{
			get
			{
				return (Type[])XmlDsigXPathTransform.outputTypes.Clone();
			}
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x00052A9C File Offset: 0x00051A9C
		public override void LoadInnerXml(XmlNodeList nodeList)
		{
			if (nodeList == null)
			{
				throw new ArgumentNullException("nodeList");
			}
			foreach (object obj in nodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlElement xmlElement = xmlNode as XmlElement;
				if (xmlElement != null && xmlElement.LocalName == "XPath")
				{
					this._xpath = xmlElement.InnerXml.Trim(null);
					XmlNodeReader xmlNodeReader = new XmlNodeReader(xmlElement);
					XmlNameTable nameTable = xmlNodeReader.NameTable;
					this._nsm = new XmlNamespaceManager(nameTable);
					using (IEnumerator enumerator2 = xmlElement.Attributes.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							XmlAttribute xmlAttribute = (XmlAttribute)obj2;
							if (xmlAttribute.Prefix == "xmlns")
							{
								string text = xmlAttribute.LocalName;
								string text2 = xmlAttribute.Value;
								if (text == null)
								{
									text = xmlElement.Prefix;
									text2 = xmlElement.NamespaceURI;
								}
								this._nsm.AddNamespace(text, text2);
							}
						}
						break;
					}
				}
			}
			if (this._xpath == null)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x00052BF4 File Offset: 0x00051BF4
		public override void LoadInput(object obj)
		{
			XmlDocument xmlDocument = obj as XmlDocument;
			if (xmlDocument == null)
			{
				xmlDocument = new XmlDocument();
				xmlDocument.Load(obj as Stream);
			}
			this._inputDocument = xmlDocument;
			this._output = null;
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x060012BA RID: 4794 RVA: 0x00052C2B File Offset: 0x00051C2B
		// (set) Token: 0x060012BB RID: 4795 RVA: 0x00052C33 File Offset: 0x00051C33
		protected string XPath
		{
			get
			{
				return this._xpath;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("XPath");
				}
				this._xpath = value;
			}
		}

		// Token: 0x04000B2D RID: 2861
		private static readonly Type[] inputTypes = new Type[]
		{
			typeof(Stream),
			typeof(XmlDocument)
		};

		// Token: 0x04000B2E RID: 2862
		private static readonly Type[] outputTypes = new Type[] { typeof(XmlNodeList) };

		// Token: 0x04000B2F RID: 2863
		private CanonicalXmlNodeList _output;

		// Token: 0x04000B30 RID: 2864
		private string _xpath;

		// Token: 0x04000B31 RID: 2865
		private XmlNamespaceManager _nsm;

		// Token: 0x04000B32 RID: 2866
		private XmlDocument _inputDocument;

		// Token: 0x04000B33 RID: 2867
		private XPathExpression _xpathExpr;
	}
}
