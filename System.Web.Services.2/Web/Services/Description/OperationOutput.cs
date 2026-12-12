using System;
using System.Web.Services.Configuration;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Defines the specifications for output messages returned by the XML Web service. This class cannot be inherited.</summary>
	// Token: 0x02000060 RID: 96
	[XmlFormatExtensionPoint("Extensions")]
	public sealed class OperationOutput : OperationMessage
	{
		/// <summary>Gets the <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> associated with this <see cref="T:System.Web.Services.Description.OperationOutput" />.</summary>
		/// <returns>The <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" /> associated with this <see cref="T:System.Web.Services.Description.OperationOutput" />.</returns>
		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060002BF RID: 703 RVA: 0x0000ACD9 File Offset: 0x00008ED9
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

		// Token: 0x040002D3 RID: 723
		private ServiceDescriptionFormatExtensionCollection extensions;
	}
}
