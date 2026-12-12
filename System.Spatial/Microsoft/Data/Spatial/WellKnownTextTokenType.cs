using System;

namespace Microsoft.Data.Spatial
{
	/// <summary>
	/// WellKnownText Lexer Token Type
	/// </summary>
	// Token: 0x0200004A RID: 74
	internal enum WellKnownTextTokenType
	{
		/// <summary>
		/// A-Z only support upper case text. i.e., POINT() instead of Point() or point()
		/// </summary>
		// Token: 0x0400004C RID: 76
		Text,
		/// <summary>
		/// character '='
		/// </summary>
		// Token: 0x0400004D RID: 77
		Equals,
		/// <summary>
		/// characters '0' to '9'
		/// </summary>
		// Token: 0x0400004E RID: 78
		Number,
		/// <summary>
		/// character ';'
		/// </summary>
		// Token: 0x0400004F RID: 79
		Semicolon,
		/// <summary>
		/// character '('
		/// </summary>
		// Token: 0x04000050 RID: 80
		LeftParen,
		/// <summary>
		/// character ')'
		/// </summary>
		// Token: 0x04000051 RID: 81
		RightParen,
		/// <summary>
		/// character '.'
		/// </summary>
		// Token: 0x04000052 RID: 82
		Period,
		/// <summary>
		/// character ','
		/// </summary>
		// Token: 0x04000053 RID: 83
		Comma,
		/// <summary>
		/// character ' ', '\t'
		/// </summary>
		// Token: 0x04000054 RID: 84
		WhiteSpace
	}
}
