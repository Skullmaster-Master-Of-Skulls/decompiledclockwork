using System;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Specifies missing member handling options for the <see cref="T:Newtonsoft.Json.JsonSerializer" />.
	/// </summary>
	// Token: 0x0200002A RID: 42
	public enum MissingMemberHandling
	{
		/// <summary>
		/// Ignore a missing member and do not attempt to deserialize it.
		/// </summary>
		// Token: 0x0400010F RID: 271
		Ignore,
		/// <summary>
		/// Throw a <see cref="T:Newtonsoft.Json.JsonSerializationException" /> when a missing member is encountered during deserialization.
		/// </summary>
		// Token: 0x04000110 RID: 272
		Error
	}
}
