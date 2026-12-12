using System;
using System.Web.Services.Configuration;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Describes data type definitions relevant to exchanged messages. This class cannot be inherited.</summary>
	// Token: 0x02000065 RID: 101
	[XmlFormatExtensionPoint("Extensions")]
	public sealed class Types : DocumentableItem
	{
		// Token: 0x060002E1 RID: 737 RVA: 0x0000B0E8 File Offset: 0x000092E8
		internal bool HasItems()
		{
			return (this.schemas != null && this.schemas.Count > 0) || (this.extensions != null && this.extensions.Count > 0);
		}

		/// <summary>Gets the collection of <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtension" /> elements included in the XML Web service. This property is read-only.</summary>
		/// <returns>A collection of extension elements included in the XML Web service.</returns>
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x0000B11A File Offset: 0x0000931A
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

		/// <summary>Gets the collection of XML schemas included as data type definitions for the XML Web service. This property is read-only.</summary>
		/// <returns>An <see cref="T:System.Xml.Serialization.XmlSchemas" /> collection.</returns>
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x0000B136 File Offset: 0x00009336
		[XmlElement("schema", typeof(XmlSchema), Namespace = "http://www.w3.org/2001/XMLSchema")]
		public XmlSchemas Schemas
		{
			get
			{
				if (this.schemas == null)
				{
					this.schemas = new XmlSchemas();
				}
				return this.schemas;
			}
		}

		// Token: 0x040002E3 RID: 739
		private XmlSchemas schemas;

		// Token: 0x040002E4 RID: 740
		private ServiceDescriptionFormatExtensionCollection extensions;
	}
}
