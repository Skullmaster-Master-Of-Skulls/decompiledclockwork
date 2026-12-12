using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Defines a callback method used to get a reference to a property definition.
	/// </summary>
	/// <param name="version">The EWS version for which the property is to be retrieved.</param>
	// Token: 0x020002DA RID: 730
	// (Invoke) Token: 0x060019DE RID: 6622
	internal delegate PropertyDefinition GetPropertyDefinitionCallback(ExchangeVersion version);
}
