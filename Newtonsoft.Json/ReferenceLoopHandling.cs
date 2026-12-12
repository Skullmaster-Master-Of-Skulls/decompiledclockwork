using System;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Specifies reference loop handling options for the <see cref="T:Newtonsoft.Json.JsonSerializer" />.
	/// </summary>
	// Token: 0x0200002E RID: 46
	public enum ReferenceLoopHandling
	{
		/// <summary>
		/// Throw a <see cref="T:Newtonsoft.Json.JsonSerializationException" /> when a loop is encountered.
		/// </summary>
		// Token: 0x0400011E RID: 286
		Error,
		/// <summary>
		/// Ignore loop references and do not serialize.
		/// </summary>
		// Token: 0x0400011F RID: 287
		Ignore,
		/// <summary>
		/// Serialize loop references.
		/// </summary>
		// Token: 0x04000120 RID: 288
		Serialize
	}
}
