using System;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Specifies how object creation is handled by the <see cref="T:Newtonsoft.Json.JsonSerializer" />.
	/// </summary>
	// Token: 0x0200002C RID: 44
	public enum ObjectCreationHandling
	{
		/// <summary>
		/// Reuse existing objects, create new objects when needed.
		/// </summary>
		// Token: 0x04000115 RID: 277
		Auto,
		/// <summary>
		/// Only reuse existing objects.
		/// </summary>
		// Token: 0x04000116 RID: 278
		Reuse,
		/// <summary>
		/// Always create new objects.
		/// </summary>
		// Token: 0x04000117 RID: 279
		Replace
	}
}
