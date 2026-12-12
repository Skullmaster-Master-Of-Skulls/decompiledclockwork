using System;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Specifies how date formatted strings, e.g. <c>"\/Date(1198908717056)\/"</c> and <c>"2012-03-21T05:40Z"</c>, are parsed when reading JSON text.
	/// </summary>
	// Token: 0x02000004 RID: 4
	public enum DateParseHandling
	{
		/// <summary>
		/// Date formatted strings are not parsed to a date type and are read as strings.
		/// </summary>
		// Token: 0x04000008 RID: 8
		None,
		/// <summary>
		/// Date formatted strings, e.g. <c>"\/Date(1198908717056)\/"</c> and <c>"2012-03-21T05:40Z"</c>, are parsed to <see cref="F:Newtonsoft.Json.DateParseHandling.DateTime" />.
		/// </summary>
		// Token: 0x04000009 RID: 9
		DateTime,
		/// <summary>
		/// Date formatted strings, e.g. <c>"\/Date(1198908717056)\/"</c> and <c>"2012-03-21T05:40Z"</c>, are parsed to <see cref="F:Newtonsoft.Json.DateParseHandling.DateTimeOffset" />.
		/// </summary>
		// Token: 0x0400000A RID: 10
		DateTimeOffset
	}
}
