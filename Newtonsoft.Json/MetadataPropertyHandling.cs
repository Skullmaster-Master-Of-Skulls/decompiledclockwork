using System;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Specifies metadata property handling options for the <see cref="T:Newtonsoft.Json.JsonSerializer" />.
	/// </summary>
	// Token: 0x02000029 RID: 41
	public enum MetadataPropertyHandling
	{
		/// <summary>
		/// Read metadata properties located at the start of a JSON object.
		/// </summary>
		// Token: 0x0400010B RID: 267
		Default,
		/// <summary>
		/// Read metadata properties located anywhere in a JSON object. Note that this setting will impact performance.
		/// </summary>
		// Token: 0x0400010C RID: 268
		ReadAhead,
		/// <summary>
		/// Do not try to read metadata properties.
		/// </summary>
		// Token: 0x0400010D RID: 269
		Ignore
	}
}
