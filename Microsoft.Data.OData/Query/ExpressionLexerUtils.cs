using System;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Utilities needed by <see cref="T:Microsoft.Data.OData.Query.ExpressionLexer" /> which are relatively simple and standalone.
	/// </summary>
	// Token: 0x02000029 RID: 41
	internal sealed class ExpressionLexerUtils
	{
		/// <summary>Whether the specified token identifier is a numeric literal.</summary>
		/// <param name="id">Token to check.</param>
		/// <returns>true if it's a numeric literal; false otherwise.</returns>
		// Token: 0x0600010A RID: 266 RVA: 0x000052A9 File Offset: 0x000034A9
		internal static bool IsNumeric(ExpressionTokenKind id)
		{
			return id == ExpressionTokenKind.IntegerLiteral || id == ExpressionTokenKind.DecimalLiteral || id == ExpressionTokenKind.DoubleLiteral || id == ExpressionTokenKind.Int64Literal || id == ExpressionTokenKind.SingleLiteral;
		}

		/// <summary>
		/// Checks if the <paramref name="tokenText" /> is INF or NaN.
		/// Internal for testing only.
		/// </summary>
		/// <param name="tokenText">Input token.</param>
		/// <returns>true if match found, false otherwise.</returns>
		// Token: 0x0600010B RID: 267 RVA: 0x000052C4 File Offset: 0x000034C4
		internal static bool IsInfinityOrNaNDouble(string tokenText)
		{
			if (tokenText.Length == 3)
			{
				if (tokenText[0] == "INF"[0])
				{
					return ExpressionLexerUtils.IsInfinityLiteralDouble(tokenText);
				}
				if (tokenText[0] == "NaN"[0])
				{
					return string.CompareOrdinal(tokenText, 0, "NaN", 0, 3) == 0;
				}
			}
			return false;
		}

		/// <summary>
		/// Checks whether <paramref name="text" /> equals to 'INF'
		/// Internal for testing only
		/// </summary>
		/// <param name="text">Text to look in.</param>
		/// <returns>true if the substring is equal using an ordinal comparison; false otherwise.</returns>
		// Token: 0x0600010C RID: 268 RVA: 0x0000531C File Offset: 0x0000351C
		internal static bool IsInfinityLiteralDouble(string text)
		{
			return string.CompareOrdinal(text, 0, "INF", 0, text.Length) == 0;
		}

		/// <summary>
		/// Checks if the <paramref name="tokenText" /> is INFf/INFF or NaNf/NaNF.
		/// Internal for testing only.
		/// </summary>
		/// <param name="tokenText">Input token.</param>
		/// <returns>true if match found, false otherwise.</returns>
		// Token: 0x0600010D RID: 269 RVA: 0x00005334 File Offset: 0x00003534
		internal static bool IsInfinityOrNanSingle(string tokenText)
		{
			if (tokenText.Length == 4)
			{
				if (tokenText[0] == "INF"[0])
				{
					return ExpressionLexerUtils.IsInfinityLiteralSingle(tokenText);
				}
				if (tokenText[0] == "NaN"[0])
				{
					return (tokenText[3] == 'f' || tokenText[3] == 'F') && string.CompareOrdinal(tokenText, 0, "NaN", 0, 3) == 0;
				}
			}
			return false;
		}

		/// <summary>
		/// Checks whether <paramref name="text" /> EQUALS to 'INFf' or 'INFF'.
		/// Internal for testing only.
		/// </summary>
		/// <param name="text">Text to look in.</param>
		/// <returns>true if the substring is equal using an ordinal comparison; false otherwise.</returns>
		// Token: 0x0600010E RID: 270 RVA: 0x000053A4 File Offset: 0x000035A4
		internal static bool IsInfinityLiteralSingle(string text)
		{
			return text.Length == 4 && (text[3] == 'f' || text[3] == 'F') && string.CompareOrdinal(text, 0, "INF", 0, 3) == 0;
		}

		/// <summary>Suffix for single literals.</summary>
		// Token: 0x04000055 RID: 85
		private const char SingleSuffixLower = 'f';

		/// <summary>Suffix for single literals.</summary>
		// Token: 0x04000056 RID: 86
		private const char SingleSuffixUpper = 'F';
	}
}
