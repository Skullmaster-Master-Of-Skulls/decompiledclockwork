using System;
using System.Globalization;

namespace System.Web.Razor.Tokenizer
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Provides helper functions for the CSharp tokenizer.</summary>
	// Token: 0x02000074 RID: 116
	public static class CSharpHelpers
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Determines whether the specified character can be used as an identifier start character.</summary>
		/// <returns>true if the specified character can be used as an identifier start character; otherwise, false.</returns>
		/// <param name="character">The character to check.</param>
		// Token: 0x060004E9 RID: 1257 RVA: 0x0001349C File Offset: 0x0001169C
		public static bool IsIdentifierStart(char character)
		{
			return char.IsLetter(character) || character == '_' || char.GetUnicodeCategory(character) == UnicodeCategory.LetterNumber;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Determines whether the specified character can be used for identifier.</summary>
		/// <returns>true if the specified character can be used for identifier; otherwise, false.</returns>
		/// <param name="character">The character to check.</param>
		// Token: 0x060004EA RID: 1258 RVA: 0x000134B7 File Offset: 0x000116B7
		public static bool IsIdentifierPart(char character)
		{
			return char.IsDigit(character) || CSharpHelpers.IsIdentifierStart(character) || CSharpHelpers.IsIdentifierPartByUnicodeCategory(character);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Determines whether the specified character is a literal suffix for real numbers.</summary>
		/// <returns>true if the specified character is a literal suffix for real numbers; otherwise, false.</returns>
		/// <param name="character">The character to check.</param>
		// Token: 0x060004EB RID: 1259 RVA: 0x000134D1 File Offset: 0x000116D1
		public static bool IsRealLiteralSuffix(char character)
		{
			return character == 'F' || character == 'f' || character == 'D' || character == 'd' || character == 'M' || character == 'm';
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x000134F4 File Offset: 0x000116F4
		private static bool IsIdentifierPartByUnicodeCategory(char character)
		{
			UnicodeCategory unicodeCategory = char.GetUnicodeCategory(character);
			return unicodeCategory == UnicodeCategory.NonSpacingMark || unicodeCategory == UnicodeCategory.SpacingCombiningMark || unicodeCategory == UnicodeCategory.ConnectorPunctuation || unicodeCategory == UnicodeCategory.Format;
		}
	}
}
