using System;
using System.Data.Services.Client.Metadata;
using System.Data.Services.Common;
using System.Text;

namespace System.Data.Services.Client
{
	/// <summary>utility class for helping construct uris</summary>
	// Token: 0x020000DC RID: 220
	internal static class UriHelper
	{
		/// <summary>Gets the type name to be used in the URI for the given <paramref name="type" />.</summary>
		/// <param name="type">Type to get name for.</param>
		/// <param name="context">Data context used to generate type names for types.</param>
		/// <returns>The name for the <paramref name="type" />, suitable for including in a URI.</returns>
		// Token: 0x06000719 RID: 1817 RVA: 0x0001DFA0 File Offset: 0x0001C1A0
		internal static string GetTypeNameForUri(Type type, DataServiceContext context)
		{
			type = Nullable.GetUnderlyingType(type) ?? type;
			PrimitiveType primitiveType;
			if (!PrimitiveType.TryGetPrimitiveType(type, out primitiveType))
			{
				return context.ResolveNameFromType(type) ?? type.FullName;
			}
			if (primitiveType.HasReverseMapping)
			{
				return primitiveType.EdmTypeName;
			}
			throw new NotSupportedException(Strings.ALinq_CantCastToUnsupportedPrimitive(type.Name));
		}

		/// <summary>Gets the type name to be used in the URI for the given <paramref name="type" />.</summary>
		/// <param name="type">Type to get name for.</param>
		/// <param name="context">Data context used to generate type names for types.</param>
		/// <param name="uriVersion">Data service version for the uri</param>
		/// <returns>The name for the <paramref name="type" />, suitable for including in a URI.</returns>
		// Token: 0x0600071A RID: 1818 RVA: 0x0001DFF8 File Offset: 0x0001C1F8
		internal static string GetEntityTypeNameForUriAndValidateMaxProtocolVersion(Type type, DataServiceContext context, ref Version uriVersion)
		{
			if (context.MaxProtocolVersionAsVersion < Util.DataServiceVersion3)
			{
				throw new NotSupportedException(Strings.ALinq_TypeAsNotSupportedForMaxDataServiceVersionLessThan3);
			}
			if (!ClientTypeUtil.TypeOrElementTypeIsEntity(type))
			{
				throw new NotSupportedException(Strings.ALinq_TypeAsArgumentNotEntityType(type.FullName));
			}
			WebUtil.RaiseVersion(ref uriVersion, Util.DataServiceVersion3);
			return context.ResolveNameFromType(type) ?? type.FullName;
		}

		/// <summary>
		/// Appends a type segment to the <see cref="T:System.Text.StringBuilder" /> which is building up a URI from a query.
		/// </summary>
		/// <param name="stringBuilder">The string builder.</param>
		/// <param name="type">The type for the segment.</param>
		/// <param name="dataServiceContext">The data service context.</param>
		/// <param name="inPath">Whether or not the type segment is being appended within the path (as opposed to within a $filter or $orderby expression).</param>
		/// <param name="version">The current version.</param>
		// Token: 0x0600071B RID: 1819 RVA: 0x0001E058 File Offset: 0x0001C258
		internal static void AppendTypeSegment(StringBuilder stringBuilder, Type type, DataServiceContext dataServiceContext, bool inPath, ref Version version)
		{
			if (inPath && dataServiceContext.UrlConventions == DataServiceUrlConventions.KeyAsSegment)
			{
				stringBuilder.Append('$');
				stringBuilder.Append('/');
			}
			string entityTypeNameForUriAndValidateMaxProtocolVersion = UriHelper.GetEntityTypeNameForUriAndValidateMaxProtocolVersion(type, dataServiceContext, ref version);
			stringBuilder.Append(entityTypeNameForUriAndValidateMaxProtocolVersion);
		}

		/// <summary>forwardslash character</summary>
		// Token: 0x0400044D RID: 1101
		internal const char FORWARDSLASH = '/';

		/// <summary>leftparan character</summary>
		// Token: 0x0400044E RID: 1102
		internal const char LEFTPAREN = '(';

		/// <summary>rightparan character</summary>
		// Token: 0x0400044F RID: 1103
		internal const char RIGHTPAREN = ')';

		/// <summary>questionmark character</summary>
		// Token: 0x04000450 RID: 1104
		internal const char QUESTIONMARK = '?';

		/// <summary>ampersand character</summary>
		// Token: 0x04000451 RID: 1105
		internal const char AMPERSAND = '&';

		/// <summary>equals character</summary>
		// Token: 0x04000452 RID: 1106
		internal const char EQUALSSIGN = '=';

		/// <summary>at sign</summary>
		// Token: 0x04000453 RID: 1107
		internal const char ATSIGN = '@';

		/// <summary>dollar sign character</summary>
		// Token: 0x04000454 RID: 1108
		internal const char DOLLARSIGN = '$';

		/// <summary>space</summary>
		// Token: 0x04000455 RID: 1109
		internal const char SPACE = ' ';

		/// <summary>comma</summary>
		// Token: 0x04000456 RID: 1110
		internal const char COMMA = ',';

		/// <summary>colon</summary>
		// Token: 0x04000457 RID: 1111
		internal const char COLON = ':';

		/// <summary>single quote</summary>
		// Token: 0x04000458 RID: 1112
		internal const char QUOTE = '\'';

		/// <summary>asterisk</summary>
		// Token: 0x04000459 RID: 1113
		internal const char ASTERISK = '*';

		/// <summary>top</summary>
		// Token: 0x0400045A RID: 1114
		internal const string OPTIONTOP = "top";

		/// <summary>skip</summary>
		// Token: 0x0400045B RID: 1115
		internal const string OPTIONSKIP = "skip";

		/// <summary>orderby</summary>
		// Token: 0x0400045C RID: 1116
		internal const string OPTIONORDERBY = "orderby";

		/// <summary>where</summary>
		// Token: 0x0400045D RID: 1117
		internal const string OPTIONFILTER = "filter";

		/// <summary>desc</summary>
		// Token: 0x0400045E RID: 1118
		internal const string OPTIONDESC = "desc";

		/// <summary>expand</summary>
		// Token: 0x0400045F RID: 1119
		internal const string OPTIONEXPAND = "expand";

		/// <summary>inlinecount</summary>
		// Token: 0x04000460 RID: 1120
		internal const string OPTIONCOUNT = "inlinecount";

		/// <summary>select</summary>
		// Token: 0x04000461 RID: 1121
		internal const string OPTIONSELECT = "select";

		/// <summary>The $format query option.</summary>
		// Token: 0x04000462 RID: 1122
		internal const string OPTIONFORMAT = "format";

		/// <summary>allpages</summary>
		// Token: 0x04000463 RID: 1123
		internal const string COUNTALL = "allpages";

		/// <summary>value</summary>
		// Token: 0x04000464 RID: 1124
		internal const string COUNT = "count";

		/// <summary>and</summary>
		// Token: 0x04000465 RID: 1125
		internal const string AND = "and";

		/// <summary>or</summary>
		// Token: 0x04000466 RID: 1126
		internal const string OR = "or";

		/// <summary>eq</summary>
		// Token: 0x04000467 RID: 1127
		internal const string EQ = "eq";

		/// <summary>ne</summary>
		// Token: 0x04000468 RID: 1128
		internal const string NE = "ne";

		/// <summary>lt</summary>
		// Token: 0x04000469 RID: 1129
		internal const string LT = "lt";

		/// <summary>le</summary>
		// Token: 0x0400046A RID: 1130
		internal const string LE = "le";

		/// <summary>gt</summary>
		// Token: 0x0400046B RID: 1131
		internal const string GT = "gt";

		/// <summary>ge</summary>
		// Token: 0x0400046C RID: 1132
		internal const string GE = "ge";

		/// <summary>add</summary>
		// Token: 0x0400046D RID: 1133
		internal const string ADD = "add";

		/// <summary>sub</summary>
		// Token: 0x0400046E RID: 1134
		internal const string SUB = "sub";

		/// <summary>mul</summary>
		// Token: 0x0400046F RID: 1135
		internal const string MUL = "mul";

		/// <summary>div</summary>
		// Token: 0x04000470 RID: 1136
		internal const string DIV = "div";

		/// <summary>mod</summary>
		// Token: 0x04000471 RID: 1137
		internal const string MOD = "mod";

		/// <summary>negate</summary>
		// Token: 0x04000472 RID: 1138
		internal const string NEGATE = "-";

		/// <summary>not</summary>
		// Token: 0x04000473 RID: 1139
		internal const string NOT = "not";

		/// <summary>null</summary>
		// Token: 0x04000474 RID: 1140
		internal const string NULL = "null";

		/// <summary>isof</summary>
		// Token: 0x04000475 RID: 1141
		internal const string ISOF = "isof";

		/// <summary>cast</summary>
		// Token: 0x04000476 RID: 1142
		internal const string CAST = "cast";
	}
}
