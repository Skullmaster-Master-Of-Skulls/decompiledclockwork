using System;
using System.Web.Services.Configuration;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Associates an XML namespace with a document location. This class cannot be inherited.</summary>
	// Token: 0x02000052 RID: 82
	[XmlFormatExtensionPoint("Extensions")]
	public sealed class Import : DocumentableItem
	{
		// Token: 0x0600027B RID: 635 RVA: 0x0000A82E File Offset: 0x00008A2E
		internal void SetParent(ServiceDescription parent)
		{
			this.parent = parent;
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> associated with this <see cref="T:System.Web.Services.Description.Import" /> class.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> associated with this <see cref="T:System.Web.Services.Description.Import" /> class.</returns>
		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0000A837 File Offset: 0x00008A37
		[XmlIgnore]
		public override ServiceDescriptionFormatExtensionCollection Extensions
		{
			get
			{
				if (this.extensions == null)
				{
					this.extensions = new ServiceDescriptionFormatExtensionCollection(this);
				}
				return this.extensions;
			}
		}

		/// <summary>Gets a reference to the <see cref="T:System.Web.Services.Description.ServiceDescription" /> of which the <see cref="T:System.Web.Services.Description.Import" /> is a member.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Description.ServiceDescription" /> of which the <see cref="T:System.Web.Services.Description.Import" /> is a member.</returns>
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600027D RID: 637 RVA: 0x0000A853 File Offset: 0x00008A53
		public ServiceDescription ServiceDescription
		{
			get
			{
				return this.parent;
			}
		}

		/// <summary>Gets or sets the value of the XML <see langword="namespace" /> attribute of the <see langword="import" /> element.</summary>
		/// <returns>The value of the XML <see langword="namespace" /> attribute of the <see langword="import" /> element.</returns>
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000A85B File Offset: 0x00008A5B
		// (set) Token: 0x0600027F RID: 639 RVA: 0x0000A871 File Offset: 0x00008A71
		[XmlAttribute("namespace")]
		public string Namespace
		{
			get
			{
				if (this.ns != null)
				{
					return this.ns;
				}
				return string.Empty;
			}
			set
			{
				this.ns = value;
			}
		}

		/// <summary>Gets or sets the value of the XML <see langword="location" /> attribute of the <see langword="import" /> element.</summary>
		/// <returns>The value of the XML <see langword="location" /> attribute of the <see langword="import" /> element. This value also specifies the URL of the imported document.</returns>
		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000A87A File Offset: 0x00008A7A
		// (set) Token: 0x06000281 RID: 641 RVA: 0x0000A890 File Offset: 0x00008A90
		[XmlAttribute("location")]
		public string Location
		{
			get
			{
				if (this.location != null)
				{
					return this.location;
				}
				return string.Empty;
			}
			set
			{
				this.location = value;
			}
		}

		// Token: 0x040002B2 RID: 690
		private string ns;

		// Token: 0x040002B3 RID: 691
		private string location;

		// Token: 0x040002B4 RID: 692
		private ServiceDescription parent;

		// Token: 0x040002B5 RID: 693
		private ServiceDescriptionFormatExtensionCollection extensions;
	}
}
