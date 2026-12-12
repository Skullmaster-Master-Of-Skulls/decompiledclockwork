using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Xml;

namespace Microsoft.Web.Services3.Security.Xml
{
	// Token: 0x02000281 RID: 641
	public class XmlDsigEnvelopedSignatureTransform : Transform
	{
		// Token: 0x170004A5 RID: 1189
		// (set) Token: 0x0600128F RID: 4751 RVA: 0x00051D4A File Offset: 0x00050D4A
		internal int SignaturePosition
		{
			set
			{
				this._signaturePosition = value;
			}
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x00051D54 File Offset: 0x00050D54
		public XmlDsigEnvelopedSignatureTransform()
		{
			base.Algorithm = "http://www.w3.org/2000/09/xmldsig#enveloped-signature";
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x00051DD0 File Offset: 0x00050DD0
		public XmlDsigEnvelopedSignatureTransform(bool includeComments)
		{
			this._includeComments = includeComments;
			base.Algorithm = "http://www.w3.org/2000/09/xmldsig#enveloped-signature";
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x00051E54 File Offset: 0x00050E54
		public XmlNodeList AllDescendantNodes(XmlNode node, bool includeComments)
		{
			CanonicalXmlNodeList canonicalXmlNodeList = new CanonicalXmlNodeList();
			CanonicalXmlNodeList canonicalXmlNodeList2 = new CanonicalXmlNodeList();
			CanonicalXmlNodeList canonicalXmlNodeList3 = new CanonicalXmlNodeList();
			CanonicalXmlNodeList canonicalXmlNodeList4 = new CanonicalXmlNodeList();
			int num = 0;
			canonicalXmlNodeList2.Add(node);
			do
			{
				XmlNode xmlNode = canonicalXmlNodeList2[num];
				XmlNodeList childNodes = xmlNode.ChildNodes;
				if (childNodes != null)
				{
					foreach (object obj in childNodes)
					{
						XmlNode xmlNode2 = (XmlNode)obj;
						if (includeComments || !(xmlNode2 is XmlComment))
						{
							canonicalXmlNodeList2.Add(xmlNode2);
						}
					}
				}
				XmlAttributeCollection attributes = xmlNode.Attributes;
				if (attributes != null)
				{
					foreach (object obj2 in xmlNode.Attributes)
					{
						XmlNode xmlNode3 = (XmlNode)obj2;
						if (xmlNode3.LocalName == "xmlns" || xmlNode3.Prefix == "xmlns")
						{
							canonicalXmlNodeList4.Add(xmlNode3);
						}
						else
						{
							canonicalXmlNodeList3.Add(xmlNode3);
						}
					}
				}
				num++;
			}
			while (num < canonicalXmlNodeList2.Count);
			foreach (object obj3 in canonicalXmlNodeList2)
			{
				XmlNode xmlNode4 = (XmlNode)obj3;
				canonicalXmlNodeList.Add(xmlNode4);
			}
			foreach (object obj4 in canonicalXmlNodeList3)
			{
				XmlNode xmlNode5 = (XmlNode)obj4;
				canonicalXmlNodeList.Add(xmlNode5);
			}
			foreach (object obj5 in canonicalXmlNodeList4)
			{
				XmlNode xmlNode6 = (XmlNode)obj5;
				canonicalXmlNodeList.Add(xmlNode6);
			}
			return canonicalXmlNodeList;
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06001293 RID: 4755 RVA: 0x00052088 File Offset: 0x00051088
		public override Type[] InputTypes
		{
			get
			{
				return this._inputTypes;
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06001294 RID: 4756 RVA: 0x00052090 File Offset: 0x00051090
		public override Type[] OutputTypes
		{
			get
			{
				return this._outputTypes;
			}
		}

		// Token: 0x06001295 RID: 4757 RVA: 0x00052098 File Offset: 0x00051098
		public override void LoadInnerXml(XmlNodeList nodeList)
		{
		}

		// Token: 0x06001296 RID: 4758 RVA: 0x0005209A File Offset: 0x0005109A
		protected override XmlNodeList GetInnerXml()
		{
			return null;
		}

		// Token: 0x06001297 RID: 4759 RVA: 0x0005209D File Offset: 0x0005109D
		public override void LoadInput(object obj)
		{
			if (obj is Stream)
			{
				this.LoadStreamInput((Stream)obj);
				return;
			}
			if (obj is XmlNodeList)
			{
				this.LoadXmlNodeListInput((XmlNodeList)obj);
				return;
			}
			if (obj is XmlDocument)
			{
				this.LoadXmlDocumentInput((XmlDocument)obj);
			}
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x000520E0 File Offset: 0x000510E0
		private void LoadStreamInput(Stream stream)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.PreserveWhitespace = true;
			xmlDocument.Load(stream);
			this._containingDocument = xmlDocument;
			if (this._containingDocument == null)
			{
				throw new CryptographicException(SR.GetString("WSE572"));
			}
			this._nsm = new XmlNamespaceManager(this._containingDocument.NameTable);
			this._nsm.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x0005214C File Offset: 0x0005114C
		private void LoadXmlNodeListInput(XmlNodeList nodeList)
		{
			if (nodeList == null)
			{
				throw new ArgumentNullException("nodeList");
			}
			foreach (object obj in nodeList)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode != null)
				{
					this._containingDocument = xmlNode.OwnerDocument;
					if (this._containingDocument != null)
					{
						break;
					}
				}
			}
			if (this._containingDocument == null)
			{
				throw new CryptographicException(SR.GetString("WSE572"));
			}
			this._nsm = new XmlNamespaceManager(this._containingDocument.NameTable);
			this._nsm.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
			this._inputNodeList = nodeList;
		}

		// Token: 0x0600129A RID: 4762 RVA: 0x00052208 File Offset: 0x00051208
		private void LoadXmlDocumentInput(XmlDocument doc)
		{
			if (doc == null)
			{
				throw new ArgumentNullException("doc");
			}
			this._containingDocument = doc;
			this._nsm = new XmlNamespaceManager(this._containingDocument.NameTable);
			this._nsm.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
		}

		// Token: 0x0600129B RID: 4763 RVA: 0x00052258 File Offset: 0x00051258
		public override object GetOutput()
		{
			if (this._inputNodeList != null)
			{
				if (this._signaturePosition == 0)
				{
					return this._inputNodeList;
				}
				XmlNodeList xmlNodeList = this._containingDocument.SelectNodes("//ds:Signature", this._nsm);
				if (xmlNodeList == null)
				{
					return this._inputNodeList;
				}
				CanonicalXmlNodeList canonicalXmlNodeList = new CanonicalXmlNodeList();
				foreach (object obj in this._inputNodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode != null)
					{
						if (xmlNode is XmlAttribute && (xmlNode.LocalName == "xmlns" || xmlNode.Prefix == "xmlns"))
						{
							canonicalXmlNodeList.Add(xmlNode);
						}
						else
						{
							try
							{
								XmlNode xmlNode2 = xmlNode.SelectSingleNode("ancestor-or-self::ds:Signature[1]", this._nsm);
								int num = 0;
								foreach (object obj2 in xmlNodeList)
								{
									XmlNode xmlNode3 = (XmlNode)obj2;
									num++;
									if (xmlNode3 == xmlNode2)
									{
										break;
									}
								}
								if (xmlNode2 == null || (xmlNode2 != null && num != this._signaturePosition))
								{
									canonicalXmlNodeList.Add(xmlNode);
								}
							}
							catch
							{
							}
						}
					}
				}
				return canonicalXmlNodeList;
			}
			else
			{
				XmlNodeList xmlNodeList2 = this._containingDocument.SelectNodes("//ds:Signature", this._nsm);
				if (xmlNodeList2 == null)
				{
					return this._containingDocument;
				}
				if (xmlNodeList2.Count < this._signaturePosition || this._signaturePosition <= 0)
				{
					return this._containingDocument;
				}
				xmlNodeList2[this._signaturePosition - 1].ParentNode.RemoveChild(xmlNodeList2[this._signaturePosition - 1]);
				return this._containingDocument;
			}
		}

		// Token: 0x0600129C RID: 4764 RVA: 0x00052434 File Offset: 0x00051434
		public override object GetOutput(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (type == typeof(XmlNodeList) || type.IsSubclassOf(typeof(XmlNodeList)))
			{
				if (this._inputNodeList == null)
				{
					this._inputNodeList = this.AllDescendantNodes(this._containingDocument, true);
				}
				return (XmlNodeList)this.GetOutput();
			}
			if (type != typeof(XmlDocument) && !type.IsSubclassOf(typeof(XmlDocument)))
			{
				throw new ArgumentException(SR.GetString("WSE2466"), "type");
			}
			if (this._inputNodeList != null)
			{
				throw new ArgumentException(SR.GetString("WSE2465"));
			}
			return (XmlDocument)this.GetOutput();
		}

		// Token: 0x04000B21 RID: 2849
		private Type[] _inputTypes = new Type[]
		{
			typeof(Stream),
			typeof(XmlNodeList),
			typeof(XmlDocument)
		};

		// Token: 0x04000B22 RID: 2850
		private Type[] _outputTypes = new Type[]
		{
			typeof(XmlNodeList),
			typeof(XmlDocument)
		};

		// Token: 0x04000B23 RID: 2851
		private XmlNodeList _inputNodeList;

		// Token: 0x04000B24 RID: 2852
		private bool _includeComments;

		// Token: 0x04000B25 RID: 2853
		private XmlNamespaceManager _nsm;

		// Token: 0x04000B26 RID: 2854
		private XmlDocument _containingDocument;

		// Token: 0x04000B27 RID: 2855
		private int _signaturePosition;
	}
}
