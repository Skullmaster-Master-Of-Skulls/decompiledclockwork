using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the World Wide Web Consortium (W3C) <see langword="anyAttribute" /> element.</summary>
	// Token: 0x0200026F RID: 623
	public class XmlSchemaAnyAttribute : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the namespaces containing the attributes that can be used.</summary>
		/// <returns>Namespaces for attributes that are available for use. The default is <see langword="##any" />.Optional.</returns>
		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06002587 RID: 9607 RVA: 0x000CCE57 File Offset: 0x000CB057
		// (set) Token: 0x06002588 RID: 9608 RVA: 0x000CCE5F File Offset: 0x000CB05F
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

		/// <summary>Gets or sets information about how an application or XML processor should handle the validation of XML documents for the attributes specified by the <see langword="anyAttribute" /> element.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Schema.XmlSchemaContentProcessing" /> values. If no <see langword="processContents" /> attribute is specified, the default is <see langword="Strict" />.</returns>
		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06002589 RID: 9609 RVA: 0x000CCE68 File Offset: 0x000CB068
		// (set) Token: 0x0600258A RID: 9610 RVA: 0x000CCE70 File Offset: 0x000CB070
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

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x0600258B RID: 9611 RVA: 0x000CCE79 File Offset: 0x000CB079
		[XmlIgnore]
		internal NamespaceList NamespaceList
		{
			get
			{
				return this.namespaceList;
			}
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x0600258C RID: 9612 RVA: 0x000CCE81 File Offset: 0x000CB081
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

		// Token: 0x0600258D RID: 9613 RVA: 0x000CCE93 File Offset: 0x000CB093
		internal void BuildNamespaceList(string targetNamespace)
		{
			if (this.ns != null)
			{
				this.namespaceList = new NamespaceList(this.ns, targetNamespace);
				return;
			}
			this.namespaceList = new NamespaceList();
		}

		// Token: 0x0600258E RID: 9614 RVA: 0x000CCEBB File Offset: 0x000CB0BB
		internal void BuildNamespaceListV1Compat(string targetNamespace)
		{
			if (this.ns != null)
			{
				this.namespaceList = new NamespaceListV1Compat(this.ns, targetNamespace);
				return;
			}
			this.namespaceList = new NamespaceList();
		}

		// Token: 0x0600258F RID: 9615 RVA: 0x000CCEE3 File Offset: 0x000CB0E3
		internal bool Allows(XmlQualifiedName qname)
		{
			return this.namespaceList.Allows(qname.Namespace);
		}

		// Token: 0x06002590 RID: 9616 RVA: 0x000CCEF6 File Offset: 0x000CB0F6
		internal static bool IsSubset(XmlSchemaAnyAttribute sub, XmlSchemaAnyAttribute super)
		{
			return NamespaceList.IsSubset(sub.NamespaceList, super.NamespaceList);
		}

		// Token: 0x06002591 RID: 9617 RVA: 0x000CCF0C File Offset: 0x000CB10C
		internal static XmlSchemaAnyAttribute Intersection(XmlSchemaAnyAttribute o1, XmlSchemaAnyAttribute o2, bool v1Compat)
		{
			NamespaceList namespaceList = NamespaceList.Intersection(o1.NamespaceList, o2.NamespaceList, v1Compat);
			if (namespaceList != null)
			{
				return new XmlSchemaAnyAttribute
				{
					namespaceList = namespaceList,
					ProcessContents = o1.ProcessContents,
					Annotation = o1.Annotation
				};
			}
			return null;
		}

		// Token: 0x06002592 RID: 9618 RVA: 0x000CCF58 File Offset: 0x000CB158
		internal static XmlSchemaAnyAttribute Union(XmlSchemaAnyAttribute o1, XmlSchemaAnyAttribute o2, bool v1Compat)
		{
			NamespaceList namespaceList = NamespaceList.Union(o1.NamespaceList, o2.NamespaceList, v1Compat);
			if (namespaceList != null)
			{
				return new XmlSchemaAnyAttribute
				{
					namespaceList = namespaceList,
					processContents = o1.processContents,
					Annotation = o1.Annotation
				};
			}
			return null;
		}

		// Token: 0x0400106F RID: 4207
		private string ns;

		// Token: 0x04001070 RID: 4208
		private XmlSchemaContentProcessing processContents;

		// Token: 0x04001071 RID: 4209
		private NamespaceList namespaceList;
	}
}
