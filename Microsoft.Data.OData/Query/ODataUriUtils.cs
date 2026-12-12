using System;
using System.Spatial;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// URI Utility methods.
	/// </summary>
	// Token: 0x020001EA RID: 490
	public static class ODataUriUtils
	{
		/// <summary>
		/// Converts the given <paramref name="value" /> to a corresponding CLR type. Expects the 
		/// <paramref name="value" /> to have already been properly unescaped from an actual Uri.
		/// </summary>
		/// <param name="value">Value from a Uri to be converted.</param>
		/// <param name="version">Version to be compliant with.</param>
		/// <returns>A CLR object that the <paramref name="value" /> represents.</returns>
		// Token: 0x06000F1B RID: 3867 RVA: 0x000365D7 File Offset: 0x000347D7
		public static object ConvertFromUriLiteral(string value, ODataVersion version)
		{
			return ODataUriUtils.ConvertFromUriLiteral(value, version, null, null);
		}

		/// <summary>
		/// Converts the given <paramref name="value" /> to a corresponding CLR type. Expects the 
		/// <paramref name="value" /> to have already been properly unescaped from an actual Uri.
		/// </summary>
		/// <param name="value">Value from a Uri to be converted.</param>
		/// <param name="version">Version to be compliant with.</param>
		/// <param name="model">Optional model to perform verification against.</param>
		/// <param name="typeReference">Optional IEdmTypeReference to perform verification against. 
		///  Callers must provide a <paramref name="model" /> containing this type if it is specified.</param>
		/// <returns>A CLR object that the <paramref name="value" /> represents.</returns>
		// Token: 0x06000F1C RID: 3868 RVA: 0x000365E4 File Offset: 0x000347E4
		public static object ConvertFromUriLiteral(string value, ODataVersion version, IEdmModel model, IEdmTypeReference typeReference)
		{
			ExceptionUtils.CheckArgumentNotNull<string>(value, "value");
			if (typeReference != null && model == null)
			{
				throw new ODataException(Strings.ODataUriUtils_ConvertFromUriLiteralTypeRefWithoutModel);
			}
			if (model == null)
			{
				model = EdmCoreModel.Instance;
			}
			ExpressionLexer expressionLexer = new ExpressionLexer(value, false, false);
			ExpressionToken expressionToken;
			Exception ex;
			expressionLexer.TryPeekNextToken(out expressionToken, out ex);
			if (expressionToken.Kind == ExpressionTokenKind.BracketedExpression)
			{
				return ODataUriConversionUtils.ConvertFromComplexOrCollectionValue(value, version, model, typeReference);
			}
			object obj = expressionLexer.ReadLiteralToken();
			if (typeReference != null)
			{
				obj = ODataUriConversionUtils.VerifyAndCoerceUriPrimitiveLiteral(obj, model, typeReference, version);
			}
			if (obj is ISpatial)
			{
				ODataVersionChecker.CheckSpatialValue(version);
			}
			return obj;
		}

		/// <summary>
		/// Converts the given object to a string for use in a Uri. Does not perform any of the escaping that <see cref="T:System.Uri" /> provides.
		/// No type verification is used.
		/// </summary>
		/// <param name="value">Value to be converted.</param>
		/// <param name="version">Version to be compliant with.</param>
		/// <returns>A string representation of <paramref name="value" /> for use in a Url.</returns>
		// Token: 0x06000F1D RID: 3869 RVA: 0x00036663 File Offset: 0x00034863
		public static string ConvertToUriLiteral(object value, ODataVersion version)
		{
			return ODataUriUtils.ConvertToUriLiteral(value, version, null);
		}

		/// <summary>
		/// Converts the given object to a string for use in a Uri. Does not perform any of the escaping that <see cref="T:System.Uri" /> provides.
		/// Will perform type verification based on the given model if possible.
		/// </summary>
		/// <param name="value">Value to be converted.</param>
		/// <param name="version">Version to be compliant with.</param>
		/// <param name="model">Optional model to perform verification against.</param>
		/// <returns>A string representation of <paramref name="value" /> for use in a Url.</returns>
		// Token: 0x06000F1E RID: 3870 RVA: 0x0003666D File Offset: 0x0003486D
		public static string ConvertToUriLiteral(object value, ODataVersion version, IEdmModel model)
		{
			return ODataUriUtils.ConvertToUriLiteral(value, version, model, ODataFormat.VerboseJson);
		}

		/// <summary>
		/// Converts the given object to a string in the specified format for use in a Uri. Does not perform any of the escaping that <see cref="T:System.Uri" /> provides.
		/// Will perform type verification based on the given model if possible.
		/// </summary>
		/// <param name="value">Value to be converted.</param>
		/// <param name="version">Version to be compliant with.</param>
		/// <param name="model">Optional model to perform verification against.</param>
		/// <param name="format">ODataFormat to use for structured values such as complex types and collections.</param>
		/// <returns>A string representation of <paramref name="value" /> for use in a Url.</returns>
		// Token: 0x06000F1F RID: 3871 RVA: 0x0003667C File Offset: 0x0003487C
		public static string ConvertToUriLiteral(object value, ODataVersion version, IEdmModel model, ODataFormat format)
		{
			if (value == null)
			{
				value = new ODataUriNullValue();
			}
			if (model == null)
			{
				model = EdmCoreModel.Instance;
			}
			ODataUriNullValue odataUriNullValue = value as ODataUriNullValue;
			if (odataUriNullValue != null)
			{
				return ODataUriConversionUtils.ConvertToUriNullValue(odataUriNullValue);
			}
			ODataCollectionValue odataCollectionValue = value as ODataCollectionValue;
			if (odataCollectionValue != null)
			{
				return ODataUriConversionUtils.ConvertToUriCollectionLiteral(odataCollectionValue, model, version, format);
			}
			ODataComplexValue odataComplexValue = value as ODataComplexValue;
			if (odataComplexValue != null)
			{
				return ODataUriConversionUtils.ConvertToUriComplexLiteral(odataComplexValue, model, version, format);
			}
			return ODataUriConversionUtils.ConvertToUriPrimitiveLiteral(value, version);
		}
	}
}
