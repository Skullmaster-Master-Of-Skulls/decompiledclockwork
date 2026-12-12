using System;
using System.Web.Services.Configuration;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Defines the specifications for error messages returned by the XML Web service. This class cannot be inherited.</summary>
	// Token: 0x0200005E RID: 94
	[XmlFormatExtensionPoint("Extensions")]
	public sealed class OperationFault : OperationMessage
	{
		/// <summary>Gets the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> associated with this <see cref="T:System.Web.Services.Description.OperationFault" />.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> associated with this <see cref="T:System.Web.Services.Description.OperationFault" />.</returns>
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0000AC99 File Offset: 0x00008E99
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

		// Token: 0x040002D1 RID: 721
		private ServiceDescriptionFormatExtensionCollection extensions;
	}
}
