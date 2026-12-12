using System;

namespace Microsoft.Data.OData.Json
{
	/// <summary>
	/// Interface representing a context necessary for reading JSON operations values.
	/// </summary>
	// Token: 0x02000176 RID: 374
	internal interface IODataJsonOperationsDeserializerContext
	{
		/// <summary>
		/// The JSON reader to read the operations value from.
		/// </summary>
		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000AA1 RID: 2721
		JsonReader JsonReader { get; }

		/// <summary>
		/// Given a URI from the payload, this method will try to make it absolute, or fail otherwise.
		/// </summary>
		/// <param name="uriFromPayload">The URI string from the payload to process.</param>
		/// <returns>An absolute URI to report.</returns>
		// Token: 0x06000AA2 RID: 2722
		Uri ProcessUriFromPayload(string uriFromPayload);

		/// <summary>
		/// Adds the specified action to the current entry.
		/// </summary>
		/// <param name="action">The action whcih is fully populated with the data from the payload.</param>
		// Token: 0x06000AA3 RID: 2723
		void AddActionToEntry(ODataAction action);

		/// <summary>
		/// Adds the specified function to the current entry.
		/// </summary>
		/// <param name="function">The function whcih is fully populated with the data from the payload.</param>
		// Token: 0x06000AA4 RID: 2724
		void AddFunctionToEntry(ODataFunction function);
	}
}
