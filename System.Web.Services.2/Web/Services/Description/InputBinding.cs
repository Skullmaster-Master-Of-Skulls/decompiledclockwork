using System;
using System.Web.Services.Configuration;
using System.Xml.Serialization;

namespace System.Web.Services.Description
{
	/// <summary>Provides a set of specifications for data formats and protocols used by the XML Web service for input messages. This class cannot be inherited.</summary>
	// Token: 0x02000059 RID: 89
	[XmlFormatExtensionPoint("Extensions")]
	public sealed class InputBinding : MessageBinding
	{
		/// <summary>Gets the collection of extensibility elements associated with the current <see cref="T:System.Web.Services.Description.InputBinding" />.</summary>
		/// <returns>A <see cref="T:System.Web.Services.Description.ServiceDescriptionFormatExtensionCollection" />.</returns>
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000AAF6 File Offset: 0x00008CF6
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

		// Token: 0x040002C4 RID: 708
		private ServiceDescriptionFormatExtensionCollection extensions;
	}
}
