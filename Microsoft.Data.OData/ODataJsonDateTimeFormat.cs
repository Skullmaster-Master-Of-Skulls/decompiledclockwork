using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Enumeration describing the various serialization formats for dates in JSON
	/// </summary>
	// Token: 0x020001B2 RID: 434
	internal enum ODataJsonDateTimeFormat
	{
		/// <summary>
		/// Represents a DateTime value in the OData format of \/Date(ticksrepresentingdatetime)\/
		/// </summary>
		// Token: 0x0400047F RID: 1151
		ODataDateTime,
		/// <summary>
		/// Represents a DateTime value in the ISO 8601 format of YYYY-MM-DDThh:mm:ss.sTZD eg 1997-07-16T19:20:30.45+01:00
		/// </summary>
		// Token: 0x04000480 RID: 1152
		ISO8601DateTime
	}
}
