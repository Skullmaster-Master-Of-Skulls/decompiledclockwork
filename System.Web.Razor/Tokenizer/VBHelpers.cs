using System;

namespace System.Web.Razor.Tokenizer
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents a set of characters as helpers in VB.</summary>
	// Token: 0x02000073 RID: 115
	public static class VBHelpers
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Indicates a value whether a specified character is enclosed in a single quotation mark (').</summary>
		/// <returns>true if the character is enclosed in a single quotation mark ('); otherwise, false.</returns>
		/// <param name="character">The character.</param>
		// Token: 0x060004E6 RID: 1254 RVA: 0x00013459 File Offset: 0x00011659
		public static bool IsSingleQuote(char character)
		{
			return character == '\'' || character == '‘' || character == '’';
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Indicates a value whether a specified character is enclosed in double quotation marks (").</summary>
		/// <returns>true if the character is enclosed in double quotation marks ("); otherwise, false.</returns>
		/// <param name="character">The character.</param>
		// Token: 0x060004E7 RID: 1255 RVA: 0x00013472 File Offset: 0x00011672
		public static bool IsDoubleQuote(char character)
		{
			return character == '"' || character == '“' || character == '”';
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Indicates a value whether a character is in octal digit.</summary>
		/// <returns>true if a character is in octal digit; otherwise, false.</returns>
		/// <param name="character">The character.</param>
		// Token: 0x060004E8 RID: 1256 RVA: 0x0001348B File Offset: 0x0001168B
		public static bool IsOctalDigit(char character)
		{
			return character >= '0' && character <= '7';
		}
	}
}
