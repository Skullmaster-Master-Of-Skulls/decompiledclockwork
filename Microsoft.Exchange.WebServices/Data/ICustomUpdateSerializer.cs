using System;
using System.Collections.Generic;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Interface defined for properties that produce their own update serialization.
	/// </summary>
	// Token: 0x0200002C RID: 44
	internal interface ICustomUpdateSerializer
	{
		/// <summary>
		/// Writes the update to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		/// <param name="ewsObject">The ews object.</param>
		/// <param name="propertyDefinition">Property definition.</param>
		/// <returns>True if property generated serialization.</returns>
		// Token: 0x06000205 RID: 517
		bool WriteSetUpdateToXml(EwsServiceXmlWriter writer, ServiceObject ewsObject, PropertyDefinition propertyDefinition);

		/// <summary>
		/// Writes the deletion update to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		/// <param name="ewsObject">The ews object.</param>
		/// <returns>True if property generated serialization.</returns>
		// Token: 0x06000206 RID: 518
		bool WriteDeleteUpdateToXml(EwsServiceXmlWriter writer, ServiceObject ewsObject);

		/// <summary>
		/// Writes the update to Json.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="ewsObject">The ews object.</param>
		/// <param name="propertyDefinition">Property definition.</param>
		/// <param name="updates">The updates.</param>
		/// <returns>
		/// True if property generated serialization.
		/// </returns>
		// Token: 0x06000207 RID: 519
		bool WriteSetUpdateToJson(ExchangeService service, ServiceObject ewsObject, PropertyDefinition propertyDefinition, List<JsonObject> updates);

		/// <summary>
		/// Writes the deletion update to Json.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="ewsObject">The ews object.</param>
		/// <param name="updates">The updates.</param>
		/// <returns>
		/// True if property generated serialization.
		/// </returns>
		// Token: 0x06000208 RID: 520
		bool WriteDeleteUpdateToJson(ExchangeService service, ServiceObject ewsObject, List<JsonObject> updates);
	}
}
