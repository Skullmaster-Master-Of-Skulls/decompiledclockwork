using System;

namespace System.Web.Razor.Parser.SyntaxTree
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
	// Token: 0x02000048 RID: 72
	[Flags]
	public enum AcceptedCharacters
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x040000DD RID: 221
		None = 0,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x040000DE RID: 222
		NewLine = 1,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x040000DF RID: 223
		WhiteSpace = 2,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x040000E0 RID: 224
		NonWhiteSpace = 4,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x040000E1 RID: 225
		AllWhiteSpace = 3,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x040000E2 RID: 226
		Any = 7,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x040000E3 RID: 227
		AnyExceptNewline = 6
	}
}
