using System;
using System.Web.Services.Configuration;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Groups together a set of related instances of the <see cref="T:System.Web.Services.Description.Port" /> class that are associated with an XML Web service. This class cannot be inherited.</summary>
	// Token: 0x02000056 RID: 86
	[XmlFormatExtensionPoint("Extensions")]
	public sealed class Service : NamedItem
	{
		// Token: 0x06000298 RID: 664 RVA: 0x0000AA78 File Offset: 0x00008C78
		internal void SetParent(ServiceDescription parent)
		{
			this.parent = parent;
		}

		/// <summary>Gets the <see cref="T:System.Web.Services.Description.ServiceDescription" /> of which the <see cref="T:System.Web.Services.Description.Service" /> is a member.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Description.ServiceDescription" /> of which the <see cref="T:System.Web.Services.Description.Service" /> is a member.</returns>
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000299 RID: 665 RVA: 0x0000AA81 File Offset: 0x00008C81
		public ServiceDescription ServiceDescription
		{
			get
			{
				return this.parent;
			}
		}

		/// <summary>Gets the collection of extensibility elements associated with the <see cref="T:System.Web.Services.Description.Service" />.</summary>
		/// <returns>The collection of extensibility elements associated with the <see cref="T:System.Web.Services.Description.Service" />.</returns>
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600029A RID: 666 RVA: 0x0000AA89 File Offset: 0x00008C89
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

		/// <summary>Gets the collection of <see cref="T:System.Web.Services.Description.Port" /> instances contained in the <see cref="T:System.Web.Services.Description.Service" />.</summary>
		/// <returns>A collection of port instances contained in the <see cref="T:System.Web.Services.Description.Service" />.</returns>
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600029B RID: 667 RVA: 0x0000AAA5 File Offset: 0x00008CA5
		[XmlElement("port")]
		public PortCollection Ports
		{
			get
			{
				if (this.ports == null)
				{
					this.ports = new PortCollection(this);
				}
				return this.ports;
			}
		}

		// Token: 0x040002BF RID: 703
		private ServiceDescriptionFormatExtensionCollection extensions;

		// Token: 0x040002C0 RID: 704
		private PortCollection ports;

		// Token: 0x040002C1 RID: 705
		private ServiceDescription parent;
	}
}
