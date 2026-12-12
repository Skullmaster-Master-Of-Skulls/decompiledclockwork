using System;
using Microsoft.Data.OData.Query.SyntacticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Interface for a class that can parse an identifier as a function and return a representitive QueryToken.
	/// </summary>
	// Token: 0x0200002C RID: 44
	internal interface IFunctionCallParser
	{
		/// <summary>
		/// Reference to the lexer.
		/// </summary>
		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000128 RID: 296
		ExpressionLexer Lexer { get; }

		/// <summary>
		/// Parses an identifier that represents a function.
		/// </summary>
		/// <param name="parent">the syntactically bound parent of this identifier.</param>
		/// <returns>QueryToken representing this function.</returns>
		// Token: 0x06000129 RID: 297
		QueryToken ParseIdentifierAsFunction(QueryToken parent);
	}
}
