using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents property definition for type represented by xs:list of values in schema.
	/// </summary>
	/// <typeparam name="TPropertyValue">Property value type. Constrained to be a value type.</typeparam>
	// Token: 0x020002D5 RID: 725
	internal class ListValuePropertyDefinition<TPropertyValue> : GenericPropertyDefinition<TPropertyValue> where TPropertyValue : struct
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ListValuePropertyDefinition`1" /> class.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <param name="uri">The URI.</param>
		/// <param name="flags">The flags.</param>
		/// <param name="version">The version.</param>
		// Token: 0x060019C2 RID: 6594 RVA: 0x00045ECB File Offset: 0x00044ECB
		internal ListValuePropertyDefinition(string xmlElementName, string uri, PropertyDefinitionFlags flags, ExchangeVersion version)
			: base(xmlElementName, uri, flags, version)
		{
		}

		/// <summary>
		/// Parses the specified value.
		/// </summary>
		/// <param name="value">The value.</param>
		/// <returns>Value of string.</returns>
		// Token: 0x060019C3 RID: 6595 RVA: 0x00045ED8 File Offset: 0x00044ED8
		internal override object Parse(string value)
		{
			string text = (string.IsNullOrEmpty(value) ? value : value.Replace(' ', ','));
			return EwsUtilities.Parse<TPropertyValue>(text);
		}
	}
}
