using System;
using System.Collections;

namespace Telerik.Web.UI.Calendar
{
	/// <summary>
	/// IClientData is used to provide a standard way of generating data output from a component,
	/// which will be processed and streamed thereafter to the client.
	/// </summary>
	// Token: 0x02000FE2 RID: 4066
	internal interface IClientData
	{
		/// <summary>
		/// gets the data that is required on the client. The returned ArrayList should be processed
		/// further and serialized as client-side array of values.
		/// </summary>
		/// <returns>ArrayList with the properties to serialize to the client.</returns>
		// Token: 0x06009E30 RID: 40496
		ArrayList GetClientData();
	}
}
