using System;
using System.Globalization;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Constants and utility methods for the OData URI builder.
	/// </summary>
	// Token: 0x020000B2 RID: 178
	internal static class ODataUriBuilderUtils
	{
		/// <summary>
		/// Escape a string literal by replacing single ' with ''.
		/// </summary>
		/// <param name="text">Text to escape.</param>
		/// <returns>A string where all ' is replaced by ''.</returns>
		// Token: 0x0600042C RID: 1068 RVA: 0x0000E390 File Offset: 0x0000C590
		internal static string Escape(string text)
		{
			return text.Replace("'", "''");
		}

		/// <summary>
		/// Returns the string representation of the inline count kind.
		/// </summary>
		/// <param name="inlineCount">The inline count kind to convert to string.</param>
		/// <returns>The string representation of the <paramref name="inlineCount" />.</returns>
		// Token: 0x0600042D RID: 1069 RVA: 0x0000E3A4 File Offset: 0x0000C5A4
		internal static string ToText(this InlineCountKind inlineCount)
		{
			switch (inlineCount)
			{
			case InlineCountKind.None:
				return "none";
			case InlineCountKind.AllPages:
				return "allpages";
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataUriBuilderUtils_ToText_InlineCountKind_UnreachableCodePath));
			}
		}

		/// <summary>
		/// Throw ODataException on the given QueryTokenKind as not supported for writing to Uri.
		/// </summary>
		/// <param name="queryTokenKind">QueryTokenKind that is not supported.</param>
		// Token: 0x0600042E RID: 1070 RVA: 0x0000E3E0 File Offset: 0x0000C5E0
		internal static void NotSupportedQueryTokenKind(QueryTokenKind queryTokenKind)
		{
			throw new ODataException(Strings.UriBuilder_NotSupportedQueryToken(queryTokenKind));
		}

		/// <summary>
		/// Throw ODataException on the given CLR type as not supported for writing to Uri.
		/// </summary>
		/// <param name="type">CLR type that is not supported.</param>
		// Token: 0x0600042F RID: 1071 RVA: 0x0000E3F2 File Offset: 0x0000C5F2
		internal static void NotSupported(Type type)
		{
			throw new ODataException(Strings.UriBuilder_NotSupportedClrLiteral(type.FullName));
		}

		/// <summary>
		/// The format for integer ToString output.
		/// </summary>
		// Token: 0x04000163 RID: 355
		internal const string IntegerFormat = "D";

		/// <summary>
		/// The format for float ToString output.
		/// </summary>
		// Token: 0x04000164 RID: 356
		internal const string FloatFormat = "F";

		/// <summary>
		/// The format for byte ToString output.
		/// </summary>
		// Token: 0x04000165 RID: 357
		internal const string BinaryFormat = "X2";

		/// <summary>
		/// The format for double ToString output.
		/// </summary>
		// Token: 0x04000166 RID: 358
		internal const string DoubleFormat = "R";

		/// <summary>
		/// The format for DateTime ToString output.
		/// </summary>
		// Token: 0x04000167 RID: 359
		internal const string DateTimeFormat = "yyyy-MM-ddTHH:mm:ss.FFFFFFF";

		/// <summary>
		/// The format for DateTimeOffset ToString output.
		/// </summary>
		// Token: 0x04000168 RID: 360
		internal const string DateTimeOffsetFormat = "yyyy-MM-ddTHH:mm:ss.FFFFFFFzzzzzzz";

		/// <summary>
		/// The format for Decimal ToString output.
		/// </summary>
		// Token: 0x04000169 RID: 361
		internal static readonly NumberFormatInfo DecimalFormatInfo = new NumberFormatInfo
		{
			NumberDecimalDigits = 0
		};

		/// <summary>
		/// The format for Double ToString output.
		/// </summary>
		// Token: 0x0400016A RID: 362
		internal static readonly NumberFormatInfo DoubleFormatInfo = new NumberFormatInfo
		{
			NumberDecimalDigits = 0,
			PositiveSign = string.Empty
		};
	}
}
