using System;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Specifies how floating point numbers, e.g. 1.0 and 9.9, are parsed when reading JSON text.
	/// </summary>
	// Token: 0x02000008 RID: 8
	public enum FloatParseHandling
	{
		/// <summary>
		/// Floating point numbers are parsed to <see cref="F:Newtonsoft.Json.FloatParseHandling.Double" />.
		/// </summary>
		// Token: 0x0400001A RID: 26
		Double,
		/// <summary>
		/// Floating point numbers are parsed to <see cref="F:Newtonsoft.Json.FloatParseHandling.Decimal" />.
		/// </summary>
		// Token: 0x0400001B RID: 27
		Decimal
	}
}
