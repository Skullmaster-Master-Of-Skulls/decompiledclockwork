using System;

namespace HtmlAgilityPack
{
	/// <summary>
	/// Represents the type of parsing error.
	/// </summary>
	// Token: 0x02000013 RID: 19
	public enum HtmlParseErrorCode
	{
		/// <summary>
		/// A tag was not closed.
		/// </summary>
		// Token: 0x04000082 RID: 130
		TagNotClosed,
		/// <summary>
		/// A tag was not opened.
		/// </summary>
		// Token: 0x04000083 RID: 131
		TagNotOpened,
		/// <summary>
		/// There is a charset mismatch between stream and declared (META) encoding.
		/// </summary>
		// Token: 0x04000084 RID: 132
		CharsetMismatch,
		/// <summary>
		/// An end tag was not required.
		/// </summary>
		// Token: 0x04000085 RID: 133
		EndTagNotRequired,
		/// <summary>
		/// An end tag is invalid at this position.
		/// </summary>
		// Token: 0x04000086 RID: 134
		EndTagInvalidHere
	}
}
