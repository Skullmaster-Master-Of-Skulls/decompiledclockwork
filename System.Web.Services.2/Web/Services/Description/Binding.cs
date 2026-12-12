using System;
using System.Web.Services.Configuration;
using System.Xml;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Specifies the concrete data format and protocols used in the XML Web service. This class cannot be inherited.</summary>
	// Token: 0x0200005C RID: 92
	[XmlFormatExtensionPoint("Extensions")]
	public sealed class Binding : NamedItem
	{
		// Token: 0x060002AF RID: 687 RVA: 0x0000ABE9 File Offset: 0x00008DE9
		internal void SetParent(ServiceDescription parent)
		{
			this.parent = parent;
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Description.ServiceDescription" /> of which the <see cref="T:System.Web.Services.Description.Binding" /> is a member.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Description.ServiceDescription" /> of which the <see cref="T:System.Web.Services.Description.Binding" /> is a member.</returns>
		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x0000ABF2 File Offset: 0x00008DF2
		public ServiceDescription ServiceDescription
		{
			get
			{
				return this.parent;
			}
		}

		/// <summary>Gets the collection of extensibility elements used in the XML Web service.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> object that contains the collection of extensibility elements used in the XML Web service.</returns>
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x0000ABFA File Offset: 0x00008DFA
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

		/// <summary>Gets the collection of specifications for data formats and message protocols used in the action supported by the XML Web service.</summary>
		/// <returns>An <see cref="T:System.Web.Services.Description.OperationBindingCollection" /> object that contains the collection of specifications for data formats and message protocols used in the action supported by the XML Web service.</returns>
		// Token: 0x170000ED RID: 237
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x0000AC16 File Offset: 0x00008E16
		[XmlElement("operation")]
		public OperationBindingCollection Operations
		{
			get
			{
				if (this.operations == null)
				{
					this.operations = new OperationBindingCollection(this);
				}
				return this.operations;
			}
		}

		/// <summary>Gets or sets a value representing the namespace-qualified name of the <see cref="T:System.Web.Services.Description.PortType" /> with which the <see langword="Binding" /> is associated.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlQualifiedName" />  of the <see cref="T:System.Web.Services.Description.PortType" /> with which the <see langword="Binding" /> is associated.</returns>
		// Token: 0x170000EE RID: 238
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x0000AC32 File Offset: 0x00008E32
		// (set) Token: 0x060002B4 RID: 692 RVA: 0x0000AC48 File Offset: 0x00008E48
		[XmlAttribute("type")]
		public XmlQualifiedName Type
		{
			get
			{
				if (this.type == null)
				{
					return XmlQualifiedName.Empty;
				}
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x040002CB RID: 715
		private ServiceDescriptionFormatExtensionCollection extensions;

		// Token: 0x040002CC RID: 716
		private OperationBindingCollection operations;

		// Token: 0x040002CD RID: 717
		private XmlQualifiedName type = XmlQualifiedName.Empty;

		// Token: 0x040002CE RID: 718
		private ServiceDescription parent;
	}
}
