using System;

namespace Microsoft.Data.OData.Query
{
	/// <summary>This type provides constants used in URI query expressions.</summary>
	// Token: 0x020001D2 RID: 466
	internal static class ExpressionConstants
	{
		/// <summary>"$it" keyword for expressions.</summary>
		// Token: 0x040004C4 RID: 1220
		internal const string It = "$it";

		/// <summary>"add" keyword for expressions.</summary>
		// Token: 0x040004C5 RID: 1221
		internal const string KeywordAdd = "add";

		/// <summary>"and" keyword for expressions.</summary>
		// Token: 0x040004C6 RID: 1222
		internal const string KeywordAnd = "and";

		/// <summary>"asc" keyword for expressions.</summary>
		// Token: 0x040004C7 RID: 1223
		internal const string KeywordAscending = "asc";

		/// <summary>"desc" keyword for expressions.</summary>
		// Token: 0x040004C8 RID: 1224
		internal const string KeywordDescending = "desc";

		/// <summary>"div" keyword for expressions.</summary>
		// Token: 0x040004C9 RID: 1225
		internal const string KeywordDivide = "div";

		/// <summary>"mod" keyword for expressions.</summary>
		// Token: 0x040004CA RID: 1226
		internal const string KeywordModulo = "mod";

		/// <summary>"mul" keyword for expressions.</summary>
		// Token: 0x040004CB RID: 1227
		internal const string KeywordMultiply = "mul";

		/// <summary>"not" keyword for expressions.</summary>
		// Token: 0x040004CC RID: 1228
		internal const string KeywordNot = "not";

		/// <summary>"or" keyword for expressions.</summary>
		// Token: 0x040004CD RID: 1229
		internal const string KeywordOr = "or";

		/// <summary>"sub" keyword for expressions.</summary>
		// Token: 0x040004CE RID: 1230
		internal const string KeywordSub = "sub";

		/// <summary>'-' constant to represent an negate unary operator.</summary>
		// Token: 0x040004CF RID: 1231
		internal const string SymbolNegate = "-";

		/// <summary>'=' constant to represent an assignment in name=value.</summary>
		// Token: 0x040004D0 RID: 1232
		internal const string SymbolEqual = "=";

		/// <summary>',' constant to represent an value list separator.</summary>
		// Token: 0x040004D1 RID: 1233
		internal const string SymbolComma = ",";

		/// <summary>'/' constant to represent the forward slash used in a query.</summary>
		// Token: 0x040004D2 RID: 1234
		internal const string SymbolForwardSlash = "/";

		/// <summary>'(' constant to represent an open parenthesis.</summary>
		// Token: 0x040004D3 RID: 1235
		internal const string SymbolOpenParen = "(";

		/// <summary>')' constant to represent an closed parenthesis.</summary>
		// Token: 0x040004D4 RID: 1236
		internal const string SymbolClosedParen = ")";

		/// <summary>'?' constant to represent the start of the query part.</summary>
		// Token: 0x040004D5 RID: 1237
		internal const string SymbolQueryStart = "?";

		/// <summary>'&amp;' constant to represent the concatenation of query parts.</summary>
		// Token: 0x040004D6 RID: 1238
		internal const string SymbolQueryConcatenate = "&";

		/// <summary>'\'' constant to represent a single quote as prefix/suffix for literals.</summary>
		// Token: 0x040004D7 RID: 1239
		internal const string SymbolSingleQuote = "'";

		/// <summary>"''" constant to represent a single-quote escape character in a string literal.</summary>
		// Token: 0x040004D8 RID: 1240
		internal const string SymbolSingleQuoteEscaped = "''";

		/// <summary>" " constant to represent a space character in a Uri query part.</summary>
		// Token: 0x040004D9 RID: 1241
		internal const string SymbolEscapedSpace = "%20";

		/// <summary>The 'allpages' value for the '$inlinecount' query option</summary>
		// Token: 0x040004DA RID: 1242
		internal const string InlineCountAllPages = "allpages";

		/// <summary>The 'none' value for the '$inlinecount' query option</summary>
		// Token: 0x040004DB RID: 1243
		internal const string InlineCountNone = "none";

		/// <summary>"eq" keyword for expressions.</summary>
		// Token: 0x040004DC RID: 1244
		internal const string KeywordEqual = "eq";

		/// <summary>"false" keyword for expressions.</summary>
		// Token: 0x040004DD RID: 1245
		internal const string KeywordFalse = "false";

		/// <summary>"gt" keyword for expressions.</summary>
		// Token: 0x040004DE RID: 1246
		internal const string KeywordGreaterThan = "gt";

		/// <summary>"ge" keyword for expressions.</summary>
		// Token: 0x040004DF RID: 1247
		internal const string KeywordGreaterThanOrEqual = "ge";

		/// <summary>"lt" keyword for expressions.</summary>
		// Token: 0x040004E0 RID: 1248
		internal const string KeywordLessThan = "lt";

		/// <summary>"le" keyword for expressions.</summary>
		// Token: 0x040004E1 RID: 1249
		internal const string KeywordLessThanOrEqual = "le";

		/// <summary>"ne" keyword for expressions.</summary>
		// Token: 0x040004E2 RID: 1250
		internal const string KeywordNotEqual = "ne";

		/// <summary>"null" keyword for expressions.</summary>
		// Token: 0x040004E3 RID: 1251
		internal const string KeywordNull = "null";

		/// <summary>"true" keyword for expressions.</summary>
		// Token: 0x040004E4 RID: 1252
		internal const string KeywordTrue = "true";

		/// <summary> "cast" function </summary>
		// Token: 0x040004E5 RID: 1253
		internal const string UnboundFunctionCast = "cast";

		/// <summary> "isof function </summary>
		// Token: 0x040004E6 RID: 1254
		internal const string UnboundFunctionIsOf = "isof";

		/// <summary> Spatial length function </summary>
		// Token: 0x040004E7 RID: 1255
		internal const string UnboundFunctionLength = "geo.length";

		/// <summary> Spatial intersects function. </summary>
		// Token: 0x040004E8 RID: 1256
		internal const string UnboundFunctionIntersects = "geo.intersects";

		/// <summary>"INF" literal used to represent infinity.</summary>
		// Token: 0x040004E9 RID: 1257
		internal const string InfinityLiteral = "INF";

		/// <summary>"NaN" literal used to represent not-a-number values.</summary>
		// Token: 0x040004EA RID: 1258
		internal const string NaNLiteral = "NaN";

		/// <summary>'datetime' constant prefixed to datetime literals.</summary>
		// Token: 0x040004EB RID: 1259
		internal const string LiteralPrefixDateTime = "datetime";

		/// <summary>'datetimeoffset' constant prefixed to datetimeoffset literals.</summary>
		// Token: 0x040004EC RID: 1260
		internal const string LiteralPrefixDateTimeOffset = "datetimeoffset";

		/// <summary>'time' constant prefixed to time literals.</summary>
		// Token: 0x040004ED RID: 1261
		internal const string LiteralPrefixTime = "time";

		/// <summary>'geometry' constant prefixed to geometry literals.</summary>
		// Token: 0x040004EE RID: 1262
		internal const string LiteralPrefixGeometry = "geometry";

		/// <summary>'geography' constant prefixed to geography literals.</summary>
		// Token: 0x040004EF RID: 1263
		internal const string LiteralPrefixGeography = "geography";

		/// <summary>'guid' constant prefixed to guid literals.</summary>
		// Token: 0x040004F0 RID: 1264
		internal const string LiteralPrefixGuid = "guid";

		/// <summary>'X': Prefix to binary type string representation.</summary>
		// Token: 0x040004F1 RID: 1265
		internal const string LiteralPrefixShortBinary = "X";

		/// <summary>'binary' constant prefixed to binary literals.</summary>
		// Token: 0x040004F2 RID: 1266
		internal const string LiteralPrefixBinary = "binary";

		/// <summary>'L': Suffix for long (int64) type's string representation</summary>
		// Token: 0x040004F3 RID: 1267
		internal const string LiteralSuffixInt64 = "L";

		/// <summary>'f': Suffix for float (single) type's string representation</summary>
		// Token: 0x040004F4 RID: 1268
		internal const string LiteralSuffixSingle = "f";

		/// <summary>'D': Suffix for double (Real) type's string representation</summary>
		// Token: 0x040004F5 RID: 1269
		internal const string LiteralSuffixDouble = "D";

		/// <summary>'M': Suffix for decimal type's string representation</summary>
		// Token: 0x040004F6 RID: 1270
		internal const string LiteralSuffixDecimal = "M";

		/// <summary>'datetime' constant prefixed to datetime literals.</summary>
		// Token: 0x040004F7 RID: 1271
		internal const string LiteralSingleQuote = "'";

		/// <summary> the filter query option </summary>
		// Token: 0x040004F8 RID: 1272
		internal const string QueryOptionFilter = "$filter";

		/// <summary> the orderby query option </summary>
		// Token: 0x040004F9 RID: 1273
		internal const string QueryOptionOrderby = "$orderby";

		/// <summary> the top query option </summary>
		// Token: 0x040004FA RID: 1274
		internal const string QueryOptionTop = "$top";

		/// <summary> the skip query option </summary>
		// Token: 0x040004FB RID: 1275
		internal const string QueryOptionSkip = "$skip";

		/// <summary> the inlinecount query option </summary>
		// Token: 0x040004FC RID: 1276
		internal const string QueryOptionInlineCount = "$inlinecount";

		/// <summary> the select query option </summary>
		// Token: 0x040004FD RID: 1277
		internal const string QueryOptionSelect = "$select";

		/// <summary> the expand query option </summary>
		// Token: 0x040004FE RID: 1278
		internal const string QueryOptionExpand = "$expand";
	}
}
