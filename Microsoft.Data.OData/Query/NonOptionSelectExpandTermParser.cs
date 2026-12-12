using System;
using Microsoft.Data.OData.Query.SyntacticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Object that knows how to parse a single term within a select expression. That is, apath to a property, 
	/// a wildcard, operation name, etc.
	/// </summary>
	// Token: 0x02000041 RID: 65
	internal sealed class NonOptionSelectExpandTermParser : SelectExpandTermParser
	{
		/// <summary>
		/// Build the NonOption strategy.
		/// </summary>
		/// <param name="clauseToParse">the clause to parse</param>
		/// <param name="maxDepth">max recursive depth</param>
		// Token: 0x0600019C RID: 412 RVA: 0x00007249 File Offset: 0x00005449
		public NonOptionSelectExpandTermParser(string clauseToParse, int maxDepth)
			: base(clauseToParse, maxDepth)
		{
		}

		/// <summary>
		/// Build the list of expand options
		/// Depends on whether options are allowed or not.
		/// </summary>
		/// <param name="isInnerTerm">is this an inner expand term</param>
		/// <param name="pathToken">the current level token, as a PathToken</param>
		/// <returns>An expand term token based on the path token.</returns>
		// Token: 0x0600019D RID: 413 RVA: 0x00007253 File Offset: 0x00005453
		internal override ExpandTermToken BuildExpandTermToken(bool isInnerTerm, PathSegmentToken pathToken)
		{
			if (this.IsNotEndOfTerm(false))
			{
				throw new ODataException(Strings.UriSelectParser_TermIsNotValid(this.Lexer.ExpressionText));
			}
			return new ExpandTermToken(pathToken);
		}

		/// <summary>
		/// determine whether we're at the end of a select or expand term
		/// </summary>
		/// <param name="isInnerTerm">flag to indicate whether this is an outer or inner select.</param>
		/// <returns>true if we are not at the end of a select term.</returns>
		// Token: 0x0600019E RID: 414 RVA: 0x0000727A File Offset: 0x0000547A
		internal override bool IsNotEndOfTerm(bool isInnerTerm)
		{
			return this.Lexer.CurrentToken.Kind != ExpressionTokenKind.End && this.Lexer.CurrentToken.Kind != ExpressionTokenKind.Comma;
		}
	}
}
