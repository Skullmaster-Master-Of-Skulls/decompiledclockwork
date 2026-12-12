using System;
using System.Security.Permissions;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the root class for the Xml schema object model hierarchy and serves as a base class for classes such as the <see cref="T:System.Xml.Schema.XmlSchema" /> class.</summary>
	// Token: 0x020002A2 RID: 674
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public abstract class XmlSchemaObject
	{
		/// <summary>Gets or sets the line number in the file to which the <see langword="schema" /> element refers.</summary>
		/// <returns>The line number.</returns>
		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06002739 RID: 10041 RVA: 0x000CF6E0 File Offset: 0x000CD8E0
		// (set) Token: 0x0600273A RID: 10042 RVA: 0x000CF6E8 File Offset: 0x000CD8E8
		[XmlIgnore]
		public int LineNumber
		{
			get
			{
				return this.lineNum;
			}
			set
			{
				this.lineNum = value;
			}
		}

		/// <summary>Gets or sets the line position in the file to which the <see langword="schema" /> element refers.</summary>
		/// <returns>The line position.</returns>
		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x0600273B RID: 10043 RVA: 0x000CF6F1 File Offset: 0x000CD8F1
		// (set) Token: 0x0600273C RID: 10044 RVA: 0x000CF6F9 File Offset: 0x000CD8F9
		[XmlIgnore]
		public int LinePosition
		{
			get
			{
				return this.linePos;
			}
			set
			{
				this.linePos = value;
			}
		}

		/// <summary>Gets or sets the source location for the file that loaded the schema.</summary>
		/// <returns>The source location (URI) for the file.</returns>
		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x0600273D RID: 10045 RVA: 0x000CF702 File Offset: 0x000CD902
		// (set) Token: 0x0600273E RID: 10046 RVA: 0x000CF70A File Offset: 0x000CD90A
		[XmlIgnore]
		public string SourceUri
		{
			get
			{
				return this.sourceUri;
			}
			set
			{
				this.sourceUri = value;
			}
		}

		/// <summary>Gets or sets the parent of this <see cref="T:System.Xml.Schema.XmlSchemaObject" />.</summary>
		/// <returns>The parent <see cref="T:System.Xml.Schema.XmlSchemaObject" /> of this <see cref="T:System.Xml.Schema.XmlSchemaObject" />.</returns>
		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x0600273F RID: 10047 RVA: 0x000CF713 File Offset: 0x000CD913
		// (set) Token: 0x06002740 RID: 10048 RVA: 0x000CF71B File Offset: 0x000CD91B
		[XmlIgnore]
		public XmlSchemaObject Parent
		{
			get
			{
				return this.parent;
			}
			set
			{
				this.parent = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Serialization.XmlSerializerNamespaces" /> to use with this schema object.</summary>
		/// <returns>The <see cref="T:System.Xml.Serialization.XmlSerializerNamespaces" /> property for the schema object.</returns>
		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06002741 RID: 10049 RVA: 0x000CF724 File Offset: 0x000CD924
		// (set) Token: 0x06002742 RID: 10050 RVA: 0x000CF73F File Offset: 0x000CD93F
		[XmlNamespaceDeclarations]
		public XmlSerializerNamespaces Namespaces
		{
			get
			{
				if (this.namespaces == null)
				{
					this.namespaces = new XmlSerializerNamespaces();
				}
				return this.namespaces;
			}
			set
			{
				this.namespaces = value;
			}
		}

		// Token: 0x06002743 RID: 10051 RVA: 0x000CF748 File Offset: 0x000CD948
		internal virtual void OnAdd(XmlSchemaObjectCollection container, object item)
		{
		}

		// Token: 0x06002744 RID: 10052 RVA: 0x000CF74A File Offset: 0x000CD94A
		internal virtual void OnRemove(XmlSchemaObjectCollection container, object item)
		{
		}

		// Token: 0x06002745 RID: 10053 RVA: 0x000CF74C File Offset: 0x000CD94C
		internal virtual void OnClear(XmlSchemaObjectCollection container)
		{
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06002746 RID: 10054 RVA: 0x000CF74E File Offset: 0x000CD94E
		// (set) Token: 0x06002747 RID: 10055 RVA: 0x000CF751 File Offset: 0x000CD951
		[XmlIgnore]
		internal virtual string IdAttribute
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x06002748 RID: 10056 RVA: 0x000CF753 File Offset: 0x000CD953
		internal virtual void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
		}

		// Token: 0x06002749 RID: 10057 RVA: 0x000CF755 File Offset: 0x000CD955
		internal virtual void AddAnnotation(XmlSchemaAnnotation annotation)
		{
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x0600274A RID: 10058 RVA: 0x000CF757 File Offset: 0x000CD957
		// (set) Token: 0x0600274B RID: 10059 RVA: 0x000CF75A File Offset: 0x000CD95A
		[XmlIgnore]
		internal virtual string NameAttribute
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x0600274C RID: 10060 RVA: 0x000CF75C File Offset: 0x000CD95C
		// (set) Token: 0x0600274D RID: 10061 RVA: 0x000CF764 File Offset: 0x000CD964
		[XmlIgnore]
		internal bool IsProcessing
		{
			get
			{
				return this.isProcessing;
			}
			set
			{
				this.isProcessing = value;
			}
		}

		// Token: 0x0600274E RID: 10062 RVA: 0x000CF76D File Offset: 0x000CD96D
		internal virtual XmlSchemaObject Clone()
		{
			return (XmlSchemaObject)base.MemberwiseClone();
		}

		// Token: 0x0400111E RID: 4382
		private int lineNum;

		// Token: 0x0400111F RID: 4383
		private int linePos;

		// Token: 0x04001120 RID: 4384
		private string sourceUri;

		// Token: 0x04001121 RID: 4385
		private XmlSerializerNamespaces namespaces;

		// Token: 0x04001122 RID: 4386
		private XmlSchemaObject parent;

		// Token: 0x04001123 RID: 4387
		private bool isProcessing;
	}
}
