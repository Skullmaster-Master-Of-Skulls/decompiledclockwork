using System;

namespace Newtonsoft.Json
{
	/// <summary>
	/// Specifies how strings are escaped when writing JSON text.
	/// </summary>
	// Token: 0x02000030 RID: 48
	public enum StringEscapeHandling
	{
		/// <summary>
		/// Only control characters (e.g. newline) are escaped.
		/// </summary>
		// Token: 0x04000127 RID: 295
		Default,
		/// <summary>
		/// All non-ASCII and control characters (e.g. newline) are escaped.
		/// </summary>
		// Token: 0x04000128 RID: 296
		EscapeNonAscii,
		/// <summary>
		/// HTML (&lt;, &gt;, &amp;, ', ") and control characters (e.g. newline) are escaped.
		/// </summary>
		// Token: 0x04000129 RID: 297
		EscapeHtml
	}
}
