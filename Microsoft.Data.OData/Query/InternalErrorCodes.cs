using System;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// An enumeration that lists the internal errors.
	/// </summary>
	// Token: 0x02000099 RID: 153
	internal enum InternalErrorCodes
	{
		/// <summary>Unreachable codepath in TypePromotionUtils.GetFunctionSignatures(BinaryOperatorKind), unrecognized kind of binary operator.</summary>
		// Token: 0x0400010C RID: 268
		TypePromotionUtils_GetFunctionSignatures_Binary_UnreachableCodepath,
		/// <summary>Unreachable codepath in TypePromotionUtils.GetFunctionSignatures(UnaryOperatorKind), unrecognized kind of unary operator.</summary>
		// Token: 0x0400010D RID: 269
		TypePromotionUtils_GetFunctionSignatures_Unary_UnreachableCodepath,
		/// <summary>Unreachable codepath in MetadataBinder.BindServiceOperation, unrecognized kind of service opertion.</summary>
		// Token: 0x0400010E RID: 270
		MetadataBinder_BindServiceOperation,
		/// <summary>Unreachable codepath in QueryExpressionTranslator.TranslateBinaryOperator, unrecognized kind of binary operator.</summary>
		// Token: 0x0400010F RID: 271
		QueryExpressionTranslator_TranslateBinaryOperator_UnreachableCodepath,
		/// <summary>Unreachable codepath in UriPrimitiveTypeParser.HexCharToNibble</summary>
		// Token: 0x04000110 RID: 272
		UriPrimitiveTypeParser_HexCharToNibble,
		/// <summary>Unreachable codepath in UriQueryExpressionParser.ParseComparison</summary>
		/// <remarks>Was a new binary operator keyword without adding it to the switch in the ParseComparison?</remarks>
		// Token: 0x04000111 RID: 273
		UriQueryExpressionParser_ParseComparison,
		/// <summary>Unreachable codepath in UriPrimitiveTypeParser.TryUriStringToPrimitive</summary>
		/// <remarks>Unsupported type was asked to be parsed.</remarks>
		// Token: 0x04000112 RID: 274
		UriPrimitiveTypeParser_TryUriStringToPrimitive,
		/// <summary>Unreachable codepath in QueryNodeUtils.BinaryOperatorResultType, unrecognized kind of binary operator.</summary>
		// Token: 0x04000113 RID: 275
		QueryNodeUtils_BinaryOperatorResultType_UnreachableCodepath,
		/// <summary>Unreachable codepath in QueryExpressionTranslator.TranslateUnaryOperator, unrecognized kind of unary operator.</summary>
		// Token: 0x04000114 RID: 276
		QueryExpressionTranslator_TranslateUnaryOperator_UnreachableCodepath,
		/// <summary>Unreachable codepath in BinaryOperator.GetOperator, unrecognized kind of binary operator.</summary>
		// Token: 0x04000115 RID: 277
		BinaryOperator_GetOperator_UnreachableCodePath,
		/// <summary>Unreachable codepath in ODataUriBuilder.WriteUnary, unrecognized kind of unary operator.</summary>
		// Token: 0x04000116 RID: 278
		ODataUriBuilder_WriteUnary_UnreachableCodePath,
		/// <summary>Unreachable codepath in ODataUriBuilderUtils.ToText(InlineCountKind), unrecognized kind of inline count.</summary>
		// Token: 0x04000117 RID: 279
		ODataUriBuilderUtils_ToText_InlineCountKind_UnreachableCodePath
	}
}
