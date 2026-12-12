using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Interface for Complex Properties that load from a JSON collection.
	/// </summary>
	// Token: 0x0200002D RID: 45
	internal interface IJsonCollectionDeserializer
	{
		/// <summary>
		/// Loads from json collection to create a new collection item.
		/// </summary>
		/// <param name="jsonCollection">The json collection.</param>
		/// <param name="service">The service.</param>
		// Token: 0x06000209 RID: 521
		void CreateFromJsonCollection(object[] jsonCollection, ExchangeService service);

		/// <summary>
		/// Loads from json collection to update the existing collection item.
		/// </summary>
		/// <param name="jsonCollection">The json collection.</param>
		/// <param name="service">The service.</param>
		// Token: 0x0600020A RID: 522
		void UpdateFromJsonCollection(object[] jsonCollection, ExchangeService service);
	}
}
