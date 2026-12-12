using System;
using System.Web.Services.Configuration;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Represents a named set of abstract operations and the corresponding abstract messages. This class cannot be inherited.</summary>
	// Token: 0x02000062 RID: 98
	[XmlFormatExtensionPoint("Extensions")]
	public sealed class PortType : NamedItem
	{
		// Token: 0x060002CD RID: 717 RVA: 0x0000AF30 File Offset: 0x00009130
		internal void SetParent(ServiceDescription parent)
		{
			this.parent = parent;
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> associated with this <see cref="T:System.Web.Services.Description.PortType" />.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> associated with this <see cref="T:System.Web.Services.Description.PortType" />.</returns>
		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060002CE RID: 718 RVA: 0x0000AF39 File Offset: 0x00009139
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

		/// <summary>Gets the <see cref="T:System.Web.Services.Description.ServiceDescription" /> of which the <see cref="T:System.Web.Services.Description.PortType" /> is a member.</summary>
		/// <returns>A service description of which the <see cref="T:System.Web.Services.Description.PortType" /> is a member.</returns>
		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060002CF RID: 719 RVA: 0x0000AF55 File Offset: 0x00009155
		public ServiceDescription ServiceDescription
		{
			get
			{
				return this.parent;
			}
		}

		/// <summary>Gets the collection of <see cref="T:System.Web.Services.Description.Operation" /> instances defined by the <see cref="T:System.Web.Services.Description.PortType" />.</summary>
		/// <returns>A collection of operation instances defined by the <see cref="T:System.Web.Services.Description.PortType" />.</returns>
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x0000AF5D File Offset: 0x0000915D
		[XmlElement("operation")]
		public OperationCollection Operations
		{
			get
			{
				if (this.operations == null)
				{
					this.operations = new OperationCollection(this);
				}
				return this.operations;
			}
		}

		// Token: 0x040002D9 RID: 729
		private OperationCollection operations;

		// Token: 0x040002DA RID: 730
		private ServiceDescription parent;

		// Token: 0x040002DB RID: 731
		private ServiceDescriptionFormatExtensionCollection extensions;
	}
}
