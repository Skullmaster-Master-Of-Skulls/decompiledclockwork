using System;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Specifies formatting options for the <see cref="T:Newtonsoft.Json.JsonTextWriter" />.
	/// </summary>
	// Token: 0x02000009 RID: 9
	public enum Formatting
	{
		/// <summary>
		/// No special formatting is applied. This is the default.
		/// </summary>
		// Token: 0x0400001D RID: 29
		None,
		/// <summary>
		/// Causes child objects to be indented according to the <see cref="P:Newtonsoft.Json.JsonTextWriter.Indentation" /> and <see cref="P:Newtonsoft.Json.JsonTextWriter.IndentChar" /> settings.
		/// </summary>
		// Token: 0x0400001E RID: 30
		Indented
	}
}
