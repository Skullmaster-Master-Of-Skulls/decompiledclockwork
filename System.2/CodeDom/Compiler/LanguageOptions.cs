using System;

namespace System.CodeDom.Compiler
{
	/// <summary>Defines identifiers that indicate special features of a language.</summary>
	// Token: 0x02000681 RID: 1665
	[Flags]
	[Serializable]
	public enum LanguageOptions
	{
		/// <summary>The language has default characteristics.</summary>
		// Token: 0x04002CA3 RID: 11427
		None = 0,
		/// <summary>The language is case-insensitive.</summary>
		// Token: 0x04002CA4 RID: 11428
		CaseInsensitive = 1
	}
}
