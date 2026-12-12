using System;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Specifies how dates are formatted when writing JSON text.
	/// </summary>
	// Token: 0x02000003 RID: 3
	public enum DateFormatHandling
	{
		/// <summary>
		/// Dates are written in the ISO 8601 format, e.g. <c>"2012-03-21T05:40Z"</c>.
		/// </summary>
		// Token: 0x04000005 RID: 5
		IsoDateFormat,
		/// <summary>
		/// Dates are written in the Microsoft JSON format, e.g. <c>"\/Date(1198908717056)\/"</c>.
		/// </summary>
		// Token: 0x04000006 RID: 6
		MicrosoftDateFormat
	}
}
