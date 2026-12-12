using System;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// A set of extensions to <see cref="T:Microsoft.Data.OData.Query.ExpressionLexer" /> for parsing literals.
	/// </summary>
	// Token: 0x02000028 RID: 40
	internal static class ExpressionLexerLiteralExtensions
	{
		/// <summary>
		/// Returns whether the <paramref name="tokenKind" /> is a primitive literal type: 
		/// Binary, Boolean, DateTime, Decimal, Double, Guid, In64, Integer, Null, Single, or String.
		/// Internal for test use only
		/// </summary>
		/// <param name="tokenKind">InternalKind of token.</param>
		/// <returns>Whether the <paramref name="tokenKind" /> is a literal type.</returns>
		// Token: 0x06000105 RID: 261 RVA: 0x00004FD0 File Offset: 0x000031D0
		internal static bool IsLiteralType(this ExpressionTokenKind tokenKind)
		{
			switch (tokenKind)
			{
			case ExpressionTokenKind.NullLiteral:
			case ExpressionTokenKind.BooleanLiteral:
			case ExpressionTokenKind.StringLiteral:
			case ExpressionTokenKind.IntegerLiteral:
			case ExpressionTokenKind.Int64Literal:
			case ExpressionTokenKind.SingleLiteral:
			case ExpressionTokenKind.DateTimeLiteral:
			case ExpressionTokenKind.DateTimeOffsetLiteral:
			case ExpressionTokenKind.TimeLiteral:
			case ExpressionTokenKind.DecimalLiteral:
			case ExpressionTokenKind.DoubleLiteral:
			case ExpressionTokenKind.GuidLiteral:
			case ExpressionTokenKind.BinaryLiteral:
			case ExpressionTokenKind.GeographyLiteral:
			case ExpressionTokenKind.GeometryLiteral:
				return true;
			default:
				return false;
			}
		}

		/// <summary>Reads the next token, checks that it is a literal token type, converts to to a Common Language Runtime value as appropriate, and returns the value.</summary>
		/// <param name="expressionLexer">The expression lexer.</param>
		/// <returns>The value represented by the next token.</returns>
		// Token: 0x06000106 RID: 262 RVA: 0x00005028 File Offset: 0x00003228
		internal static object ReadLiteralToken(this ExpressionLexer expressionLexer)
		{
			expressionLexer.NextToken();
			if (expressionLexer.CurrentToken.Kind.IsLiteralType())
			{
				return expressionLexer.TryParseLiteral();
			}
			throw new ODataException(Strings.ExpressionLexer_ExpectedLiteralToken(expressionLexer.CurrentToken.Text));
		}

		/// <summary>
		/// Parses null literals.
		/// </summary>
		/// <param name="expressionLexer">The expression lexer.</param>
		/// <returns>The literal token produced by building the given literal.</returns>
		// Token: 0x06000107 RID: 263 RVA: 0x00005060 File Offset: 0x00003260
		private static object ParseNullLiteral(this ExpressionLexer expressionLexer)
		{
			expressionLexer.NextToken();
			ODataUriNullValue odataUriNullValue = new ODataUriNullValue();
			if (expressionLexer.ExpressionText == "null")
			{
				return odataUriNullValue;
			}
			int num = "'".Length * 2 + "null".Length;
			int num2 = "'".Length + "null".Length;
			odataUriNullValue.TypeName = expressionLexer.ExpressionText.Substring(num2, expressionLexer.ExpressionText.Length - num);
			return odataUriNullValue;
		}

		/// <summary>
		/// Parses typed literals.
		/// </summary>
		/// <param name="expressionLexer">The expression lexer.</param>
		/// <param name="targetTypeReference">Expected type to be parsed.</param>
		/// <returns>The literal token produced by building the given literal.</returns>
		// Token: 0x06000108 RID: 264 RVA: 0x000050DC File Offset: 0x000032DC
		private static object ParseTypedLiteral(this ExpressionLexer expressionLexer, IEdmPrimitiveTypeReference targetTypeReference)
		{
			object obj;
			if (!UriPrimitiveTypeParser.TryUriStringToPrimitive(expressionLexer.CurrentToken.Text, targetTypeReference, out obj))
			{
				string text = Strings.UriQueryExpressionParser_UnrecognizedLiteral(targetTypeReference.FullName(), expressionLexer.CurrentToken.Text, expressionLexer.CurrentToken.Position, expressionLexer.ExpressionText);
				throw new ODataException(text);
			}
			expressionLexer.NextToken();
			return obj;
		}

		/// <summary>
		/// Parses a literal. 
		/// Precondition: lexer is at a literal token type: Boolean, DateTime, Decimal, Null, String, Int64, Integer, Double, Single, Guid, Binary.
		/// </summary>
		/// <param name="expressionLexer">The expression lexer.</param>
		/// <returns>The literal query token or null if something else was found.</returns>
		// Token: 0x06000109 RID: 265 RVA: 0x0000513C File Offset: 0x0000333C
		private static object TryParseLiteral(this ExpressionLexer expressionLexer)
		{
			switch (expressionLexer.CurrentToken.Kind)
			{
			case ExpressionTokenKind.NullLiteral:
				return expressionLexer.ParseNullLiteral();
			case ExpressionTokenKind.BooleanLiteral:
				return expressionLexer.ParseTypedLiteral(EdmCoreModel.Instance.GetBoolean(false));
			case ExpressionTokenKind.StringLiteral:
				return expressionLexer.ParseTypedLiteral(EdmCoreModel.Instance.GetString(true));
			case ExpressionTokenKind.IntegerLiteral:
				return expressionLexer.ParseTypedLiteral(EdmCoreModel.Instance.GetInt32(false));
			case ExpressionTokenKind.Int64Literal:
				return expressionLexer.ParseTypedLiteral(EdmCoreModel.Instance.GetInt64(false));
			case ExpressionTokenKind.SingleLiteral:
				return expressionLexer.ParseTypedLiteral(EdmCoreModel.Instance.GetSingle(false));
			case ExpressionTokenKind.DateTimeLiteral:
				return expressionLexer.ParseTypedLiteral(EdmCoreModel.Instance.GetTemporal(EdmPrimitiveTypeKind.DateTime, false));
			case ExpressionTokenKind.DateTimeOffsetLiteral:
				return expressionLexer.ParseTypedLiteral(EdmCoreModel.Instance.GetDateTimeOffset(false));
			case ExpressionTokenKind.TimeLiteral:
				return expressionLexer.ParseTypedLiteral(EdmCoreModel.Instance.GetTemporal(EdmPrimitiveTypeKind.Time, false));
			case ExpressionTokenKind.DecimalLiteral:
				return expressionLexer.ParseTypedLiteral(EdmCoreModel.Instance.GetDecimal(false));
			case ExpressionTokenKind.DoubleLiteral:
				return expressionLexer.ParseTypedLiteral(EdmCoreModel.Instance.GetDouble(false));
			case ExpressionTokenKind.GuidLiteral:
				return expressionLexer.ParseTypedLiteral(EdmCoreModel.Instance.GetGuid(false));
			case ExpressionTokenKind.BinaryLiteral:
				return expressionLexer.ParseTypedLiteral(EdmCoreModel.Instance.GetBinary(true));
			case ExpressionTokenKind.GeographyLiteral:
				return expressionLexer.ParseTypedLiteral(EdmCoreModel.Instance.GetSpatial(EdmPrimitiveTypeKind.Geography, false));
			case ExpressionTokenKind.GeometryLiteral:
				return expressionLexer.ParseTypedLiteral(EdmCoreModel.Instance.GetSpatial(EdmPrimitiveTypeKind.Geometry, false));
			default:
				return null;
			}
		}
	}
}
