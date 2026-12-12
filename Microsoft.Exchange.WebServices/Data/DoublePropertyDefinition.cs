using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents double-precision floating point property definition.
	/// </summary>
	// Token: 0x020002CF RID: 719
	internal sealed class DoublePropertyDefinition : GenericPropertyDefinition<double>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.DoublePropertyDefinition" /> class.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <param name="uri">The URI.</param>
		/// <param name="flags">The flags.</param>
		/// <param name="version">The version.</param>
		// Token: 0x06001985 RID: 6533 RVA: 0x00045233 File Offset: 0x00044233
		internal DoublePropertyDefinition(string xmlElementName, string uri, PropertyDefinitionFlags flags, ExchangeVersion version)
			: base(xmlElementName, uri, flags, version)
		{
		}
	}
}
