using System;
using Google.Apis.Util;

namespace Google.Apis.Discovery
{
	/// <summary>
	/// Specifies a list of features which can be defined within the discovery document of a service.
	/// </summary>
	// Token: 0x02000036 RID: 54
	public enum Features
	{
		/// <summary>
		/// If this feature is specified, then the data of a response is encapsulated within a "data" resource.
		/// </summary>
		// Token: 0x04000072 RID: 114
		[StringValue("dataWrapper")]
		LegacyDataResponse
	}
}
