using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents Integer property defintion.
	/// </summary>
	// Token: 0x020002D4 RID: 724
	internal class IntPropertyDefinition : GenericPropertyDefinition<int>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.IntPropertyDefinition" /> class.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <param name="uri">The URI.</param>
		/// <param name="version">The version.</param>
		// Token: 0x060019BF RID: 6591 RVA: 0x00045EA4 File Offset: 0x00044EA4
		internal IntPropertyDefinition(string xmlElementName, string uri, ExchangeVersion version)
			: base(xmlElementName, uri, version)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.IntPropertyDefinition" /> class.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <param name="uri">The URI.</param>
		/// <param name="flags">The flags.</param>
		/// <param name="version">The version.</param>
		// Token: 0x060019C0 RID: 6592 RVA: 0x00045EAF File Offset: 0x00044EAF
		internal IntPropertyDefinition(string xmlElementName, string uri, PropertyDefinitionFlags flags, ExchangeVersion version)
			: base(xmlElementName, uri, flags, version)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.IntPropertyDefinition" /> class.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <param name="uri">The URI.</param>
		/// <param name="flags">The flags.</param>
		/// <param name="version">The version.</param>
		/// <param name="isNullable">Indicates that this property definition is for a nullable property.</param>
		// Token: 0x060019C1 RID: 6593 RVA: 0x00045EBC File Offset: 0x00044EBC
		internal IntPropertyDefinition(string xmlElementName, string uri, PropertyDefinitionFlags flags, ExchangeVersion version, bool isNullable)
			: base(xmlElementName, uri, flags, version, isNullable)
		{
		}
	}
}
