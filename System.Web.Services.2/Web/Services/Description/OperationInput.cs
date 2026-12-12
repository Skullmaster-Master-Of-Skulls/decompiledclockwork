using System;
using System.Web.Services.Configuration;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Defines the specifications for input messages received by the XML Web service. This class cannot be inherited.</summary>
	// Token: 0x0200005F RID: 95
	[XmlFormatExtensionPoint("Extensions")]
	public sealed class OperationInput : OperationMessage
	{
		/// <summary>Gets the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> associated with this <see cref="T:System.Web.Services.Description.OperationInput" />.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> associated with this <see cref="T:System.Web.Services.Description.OperationInput" />.</returns>
		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0000ACBD File Offset: 0x00008EBD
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

		// Token: 0x040002D2 RID: 722
		private ServiceDescriptionFormatExtensionCollection extensions;
	}
}
