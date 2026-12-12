using System;
using System.Web.Services.Configuration;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Specifies the format for any error messages that might be output as a result of the operation. This class cannot be inherited.</summary>
	// Token: 0x02000057 RID: 87
	[XmlFormatExtensionPoint("Extensions")]
	public sealed class FaultBinding : MessageBinding
	{
		/// <summary>Gets the collection of extensibility elements associated with the current <see cref="T:System.Web.Services.Description.FaultBinding" />.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" />. The default value is a collection with a <see cref="P:System.Collections.CollectionBase.Count" /> of zero.</returns>
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600029D RID: 669 RVA: 0x0000AAC1 File Offset: 0x00008CC1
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

		// Token: 0x040002C2 RID: 706
		private ServiceDescriptionFormatExtensionCollection extensions;
	}
}
