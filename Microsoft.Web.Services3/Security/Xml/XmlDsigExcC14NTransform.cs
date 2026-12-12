using System;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Xml;

namespace Microsoft.Web.Services3.Security.Xml
{
	// Token: 0x02000282 RID: 642
	public class XmlDsigExcC14NTransform : Transform
	{
		// Token: 0x0600129D RID: 4765 RVA: 0x000524EC File Offset: 0x000514EC
		public XmlDsigExcC14NTransform()
			: this(false, null)
		{
		}

		// Token: 0x0600129E RID: 4766 RVA: 0x000524F6 File Offset: 0x000514F6
		public XmlDsigExcC14NTransform(bool includeComments)
			: this(includeComments, null)
		{
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x00052500 File Offset: 0x00051500
		public XmlDsigExcC14NTransform(string inclusiveNamespacesPrefixList)
			: this(false, inclusiveNamespacesPrefixList)
		{
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x0005250A File Offset: 0x0005150A
		public XmlDsigExcC14NTransform(bool includeComments, string inclusiveNamespacesPrefixList)
		{
			this.includeComments = includeComments;
			this.inclusiveNamespacesPrefixList = inclusiveNamespacesPrefixList;
			base.Algorithm = (includeComments ? "http://www.w3.org/2001/10/xml-exc-c14n#WithComments" : "http://www.w3.org/2001/10/xml-exc-c14n#");
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x060012A1 RID: 4769 RVA: 0x00052535 File Offset: 0x00051535
		// (set) Token: 0x060012A2 RID: 4770 RVA: 0x0005253D File Offset: 0x0005153D
		public string InclusiveNamespacesPrefixList
		{
			get
			{
				return this.inclusiveNamespacesPrefixList;
			}
			set
			{
				this.inclusiveNamespacesPrefixList = value;
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x060012A3 RID: 4771 RVA: 0x00052546 File Offset: 0x00051546
		public override Type[] InputTypes
		{
			get
			{
				return XmlDsigExcC14NTransform.inputTypes;
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x060012A4 RID: 4772 RVA: 0x0005254D File Offset: 0x0005154D
		public override Type[] OutputTypes
		{
			get
			{
				return XmlDsigExcC14NTransform.outputTypes;
			}
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x00052554 File Offset: 0x00051554
		public override void LoadInnerXml(XmlNodeList nodeList)
		{
			if (nodeList != null)
			{
				foreach (object obj in nodeList)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode is XmlElement)
					{
						XmlElement xmlElement = xmlNode as XmlElement;
						if (xmlElement.LocalName.Equals("InclusiveNamespaces") && xmlElement.NamespaceURI.Equals("http://www.w3.org/2001/10/xml-exc-c14n#") && xmlElement.HasAttribute("PrefixList"))
						{
							this.InclusiveNamespacesPrefixList = xmlElement.GetAttribute("PrefixList");
							break;
						}
					}
				}
			}
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x000525FC File Offset: 0x000515FC
		private CanonicalizationDriver GetConfiguredDriver()
		{
			return new CanonicalizationDriver
			{
				IncludeComments = this.includeComments,
				InclusiveNamespacesPrefixList = this.inclusiveNamespacesPrefixList
			};
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x00052628 File Offset: 0x00051628
		public override void LoadInput(object obj)
		{
			if (obj is Stream)
			{
				this.driver = this.GetConfiguredDriver();
				this.driver.SetInput(obj as Stream);
				return;
			}
			if (obj is XmlDocument)
			{
				this.driver = this.GetConfiguredDriver();
				this.driver.SetInput(obj as XmlDocument);
				return;
			}
			if (obj is XmlNodeList)
			{
				this.driver = this.GetConfiguredDriver();
				this.driver.SetInput(obj as XmlNodeList);
				return;
			}
			if (obj is XmlReader)
			{
				this.driver = this.GetConfiguredDriver();
				this.driver.SetInput(obj as XmlReader);
				return;
			}
			if (obj is XmlElement)
			{
				this.driver = this.GetConfiguredDriver();
				this.driver.SetInput(obj as XmlElement);
				return;
			}
			throw new ArgumentException(SR.GetString("WSE2468"));
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x00052704 File Offset: 0x00051704
		protected override XmlNodeList GetInnerXml()
		{
			if (this.inclusiveNamespacesPrefixList != null && this.InclusiveNamespacesPrefixList.Length != 0)
			{
				XmlDocument xmlDocument = new XmlDocument();
				CanonicalXmlNodeList canonicalXmlNodeList = new CanonicalXmlNodeList();
				XmlElement xmlElement = xmlDocument.CreateElement("ec", "InclusiveNamespaces", "http://www.w3.org/2001/10/xml-exc-c14n#");
				xmlElement.SetAttribute("PrefixList", this.inclusiveNamespacesPrefixList);
				canonicalXmlNodeList.Add(xmlElement);
				return canonicalXmlNodeList;
			}
			return null;
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x00052764 File Offset: 0x00051764
		public override object GetOutput()
		{
			if (this.driver != null)
			{
				return this.driver.GetMemoryStream();
			}
			throw new InvalidOperationException("Need to provide an input first");
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x00052784 File Offset: 0x00051784
		public override object GetOutput(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (type != typeof(Stream) && !type.IsSubclassOf(typeof(Stream)))
			{
				throw new ArgumentException(SR.GetString("WSE2467"));
			}
			return this.GetOutput();
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x000527D4 File Offset: 0x000517D4
		public void GetHashedOutput(HashAlgorithm hash)
		{
			CanonicalHashEncoder canonicalHashEncoder = new CanonicalHashEncoder(hash, true);
			if (this.driver != null)
			{
				this.driver.WriteTo(canonicalHashEncoder);
				return;
			}
			throw new InvalidOperationException("");
		}

		// Token: 0x04000B28 RID: 2856
		private static readonly Type[] inputTypes = new Type[]
		{
			typeof(Stream),
			typeof(XmlDocument),
			typeof(XmlNodeList),
			typeof(XmlElement),
			typeof(XmlReader)
		};

		// Token: 0x04000B29 RID: 2857
		private static readonly Type[] outputTypes = new Type[] { typeof(Stream) };

		// Token: 0x04000B2A RID: 2858
		private bool includeComments;

		// Token: 0x04000B2B RID: 2859
		private string inclusiveNamespacesPrefixList;

		// Token: 0x04000B2C RID: 2860
		private CanonicalizationDriver driver;
	}
}
