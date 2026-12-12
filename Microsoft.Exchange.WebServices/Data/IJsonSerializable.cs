using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a class that can be serialized into a JSON object.
	/// </summary>
	// Token: 0x02000028 RID: 40
	internal interface IJsonSerializable
	{
		/// <summary>
		/// Creates a JSON representation of this object.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x060001E2 RID: 482
		object ToJson(ExchangeService service);
	}
}
