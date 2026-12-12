using System;
using System.ComponentModel;
using System.Text;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the World Wide Web Consortium (W3C) <see langword="any" /> element.</summary>
	// Token: 0x0200026E RID: 622
	public class XmlSchemaAny : XmlSchemaParticle
	{
		/// <summary>Gets or sets the namespaces containing the elements that can be used.</summary>
		/// <returns>Namespaces for elements that are available for use. The default is <see langword="##any" />.Optional.</returns>
		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x0600257B RID: 9595 RVA: 0x000CCCB7 File Offset: 0x000CAEB7
		// (set) Token: 0x0600257C RID: 9596 RVA: 0x000CCCBF File Offset: 0x000CAEBF
		[XmlAttribute("namespace")]
		public string Namespace
		{
			get
			{
				return this.ns;
			}
			set
			{
				this.ns = value;
			}
		}

		/// <summary>Gets or sets information about how an application or XML processor should handle the validation of XML documents for the elements specified by the <see langword="any" /> element.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Schema.XmlSchemaContentProcessing" /> values. If no <see langword="processContents" /> attribute is specified, the default is <see langword="Strict" />.</returns>
		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x0600257D RID: 9597 RVA: 0x000CCCC8 File Offset: 0x000CAEC8
		// (set) Token: 0x0600257E RID: 9598 RVA: 0x000CCCD0 File Offset: 0x000CAED0
		[XmlAttribute("processContents")]
		[DefaultValue(XmlSchemaContentProcessing.None)]
		public XmlSchemaContentProcessing ProcessContents
		{
			get
			{
				return this.processContents;
			}
			set
			{
				this.processContents = value;
			}
		}

		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x0600257F RID: 9599 RVA: 0x000CCCD9 File Offset: 0x000CAED9
		[XmlIgnore]
		internal NamespaceList NamespaceList
		{
			get
			{
				return this.namespaceList;
			}
		}

		// Token: 0x1700084B RID: 2123
		// (get) Token: 0x06002580 RID: 9600 RVA: 0x000CCCE1 File Offset: 0x000CAEE1
		[XmlIgnore]
		internal string ResolvedNamespace
		{
			get
			{
				if (this.ns == null || this.ns.Length == 0)
				{
					return "##any";
				}
				return this.ns;
			}
		}

		// Token: 0x1700084C RID: 2124
		// (get) Token: 0x06002581 RID: 9601 RVA: 0x000CCD04 File Offset: 0x000CAF04
		[XmlIgnore]
		internal XmlSchemaContentProcessing ProcessContentsCorrect
		{
			get
			{
				if (this.processContents != XmlSchemaContentProcessing.None)
				{
					return this.processContents;
				}
				return XmlSchemaContentProcessing.Strict;
			}
		}

		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06002582 RID: 9602 RVA: 0x000CCD18 File Offset: 0x000CAF18
		internal override string NameString
		{
			get
			{
				switch (this.namespaceList.Type)
				{
				case NamespaceList.ListType.Any:
					return "##any:*";
				case NamespaceList.ListType.Other:
					return "##other:*";
				case NamespaceList.ListType.Set:
				{
					StringBuilder stringBuilder = new StringBuilder();
					int num = 1;
					foreach (object obj in this.namespaceList.Enumerate)
					{
						string text = (string)obj;
						stringBuilder.Append(text + ":*");
						if (num < this.namespaceList.Enumerate.Count)
						{
							stringBuilder.Append(" ");
						}
						num++;
					}
					return stringBuilder.ToString();
				}
				default:
					return string.Empty;
				}
			}
		}

		// Token: 0x06002583 RID: 9603 RVA: 0x000CCDEC File Offset: 0x000CAFEC
		internal void BuildNamespaceList(string targetNamespace)
		{
			if (this.ns != null)
			{
				this.namespaceList = new NamespaceList(this.ns, targetNamespace);
				return;
			}
			this.namespaceList = new NamespaceList();
		}

		// Token: 0x06002584 RID: 9604 RVA: 0x000CCE14 File Offset: 0x000CB014
		internal void BuildNamespaceListV1Compat(string targetNamespace)
		{
			if (this.ns != null)
			{
				this.namespaceList = new NamespaceListV1Compat(this.ns, targetNamespace);
				return;
			}
			this.namespaceList = new NamespaceList();
		}

		// Token: 0x06002585 RID: 9605 RVA: 0x000CCE3C File Offset: 0x000CB03C
		internal bool Allows(XmlQualifiedName qname)
		{
			return this.namespaceList.Allows(qname.Namespace);
		}

		// Token: 0x0400106C RID: 4204
		private string ns;

		// Token: 0x0400106D RID: 4205
		private XmlSchemaContentProcessing processContents;

		// Token: 0x0400106E RID: 4206
		private NamespaceList namespaceList;
	}
}
