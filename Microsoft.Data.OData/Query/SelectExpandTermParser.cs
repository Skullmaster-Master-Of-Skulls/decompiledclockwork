using System;
using System.Collections.Generic;
using Microsoft.Data.OData.Query.SyntacticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Object that knows how to parse a single term within a select expression. That is, a path to a property, 
	/// a wildcard, operation name, etc.
	/// </summary>
	// Token: 0x02000025 RID: 37
	internal abstract class SelectExpandTermParser : ISelectExpandTermParser
	{
		/// <summary>
		/// Create a SelectExpandTermParser
		/// </summary>
		/// <param name="clauseToParse">the clause to parse</param>
		/// <param name="maxDepth">the maximum recursive depth</param>
		// Token: 0x060000EC RID: 236 RVA: 0x0000452E File Offset: 0x0000272E
		protected SelectExpandTermParser(string clauseToParse, int maxDepth)
		{
			this.maxDepth = maxDepth;
			this.recursionDepth = 0;
			this.Lexer = ((clauseToParse != null) ? new ExpressionLexer(clauseToParse, false, true) : null);
		}

		/// <summary>
		/// The maximum recursive depth.
		/// </summary>
		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00004558 File Offset: 0x00002758
		public int MaxDepth
		{
			get
			{
				return this.maxDepth;
			}
		}

		/// <summary>
		/// Parses a full $select expression.
		/// </summary>
		/// <returns>The lexical token representing the select.</returns>
		// Token: 0x060000EE RID: 238 RVA: 0x00004560 File Offset: 0x00002760
		public SelectToken ParseSelect()
		{
			this.isSelect = true;
			if (this.Lexer == null)
			{
				return new SelectToken(new List<PathSegmentToken>());
			}
			List<PathSegmentToken> list = new List<PathSegmentToken>();
			bool flag = this.Lexer.CurrentToken.Kind == ExpressionTokenKind.Equal;
			while (this.Lexer.PeekNextToken().Kind != ExpressionTokenKind.End && this.Lexer.PeekNextToken().Kind != ExpressionTokenKind.CloseParen)
			{
				list.Add(this.ParseSingleSelectTerm(flag));
			}
			return new SelectToken(list);
		}

		/// <summary>
		/// Parses a full $expand expression.
		/// </summary>
		/// <returns>The lexical token representing the select.</returns>
		// Token: 0x060000EF RID: 239 RVA: 0x000045E0 File Offset: 0x000027E0
		public ExpandToken ParseExpand()
		{
			this.isSelect = false;
			if (this.Lexer == null)
			{
				return new ExpandToken(new List<ExpandTermToken>());
			}
			List<ExpandTermToken> list = new List<ExpandTermToken>();
			bool flag = this.Lexer.CurrentToken.Kind == ExpressionTokenKind.Equal;
			while (this.Lexer.PeekNextToken().Kind != ExpressionTokenKind.End && this.Lexer.PeekNextToken().Kind != ExpressionTokenKind.CloseParen)
			{
				list.Add(this.ParseSingleExpandTerm(flag));
			}
			return new ExpandToken(list);
		}

		/// <summary>
		/// Parses a single term in a comma seperated list of things to select.
		/// </summary>
		/// <param name="isInnerTerm">is this an inner or outer select term</param>
		/// <returns>A token representing thing to select.</returns>
		// Token: 0x060000F0 RID: 240 RVA: 0x00004660 File Offset: 0x00002860
		public PathSegmentToken ParseSingleSelectTerm(bool isInnerTerm)
		{
			this.isSelect = true;
			PathSegmentToken pathSegmentToken = this.ParseSelectExpandProperty();
			if (this.IsNotEndOfTerm(isInnerTerm))
			{
				throw new ODataException(Strings.UriSelectParser_TermIsNotValid(this.Lexer.ExpressionText));
			}
			return pathSegmentToken;
		}

		/// <summary>
		/// Parses a single term in a comma seperated list of things to expand.
		/// </summary>
		/// <param name="isInnerTerm">is this an inner or outer term.</param>
		/// <returns>A token representing thing to expand.</returns>
		// Token: 0x060000F1 RID: 241 RVA: 0x0000469C File Offset: 0x0000289C
		public ExpandTermToken ParseSingleExpandTerm(bool isInnerTerm)
		{
			this.isSelect = false;
			this.RecurseEnter();
			PathSegmentToken pathSegmentToken = this.ParseSelectExpandProperty();
			this.RecurseLeave();
			return this.BuildExpandTermToken(isInnerTerm, pathSegmentToken);
		}

		/// <summary>
		/// Build the list of expand options
		/// Depends on whether options are allowed or not.
		/// </summary>
		/// <param name="isInnerTerm">is this an inner expand term</param>
		/// <param name="pathToken">the current level token, as a PathToken</param>
		/// <returns>An expand term token based on the path token.</returns>
		// Token: 0x060000F2 RID: 242
		internal abstract ExpandTermToken BuildExpandTermToken(bool isInnerTerm, PathSegmentToken pathToken);

		/// <summary>
		/// determine whether we're at the end of a select or expand term
		/// </summary>
		/// <param name="isInnerTerm">flag to indicate whether this is an outer or inner select.</param>
		/// <returns>true if we are not at the end of a select term.</returns>
		// Token: 0x060000F3 RID: 243
		internal abstract bool IsNotEndOfTerm(bool isInnerTerm);

		/// <summary>
		/// Parses a select or expand term into a query token
		/// </summary>
		/// <returns>parsed query token</returns>
		// Token: 0x060000F4 RID: 244 RVA: 0x000046CC File Offset: 0x000028CC
		private PathSegmentToken ParseSelectExpandProperty()
		{
			PathSegmentToken pathSegmentToken = null;
			int num = 0;
			for (;;)
			{
				num++;
				if (num > this.maxDepth)
				{
					break;
				}
				this.Lexer.NextToken();
				if (num > 1 && this.Lexer.CurrentToken.Kind == ExpressionTokenKind.End)
				{
					return pathSegmentToken;
				}
				pathSegmentToken = this.ParseNext(pathSegmentToken);
				if (this.Lexer.CurrentToken.Kind != ExpressionTokenKind.Slash)
				{
					return pathSegmentToken;
				}
			}
			throw new ODataException(Strings.UriQueryExpressionParser_TooDeep);
		}

		/// <summary>
		/// Uses the ExpressionLexer to visit the next ExpressionToken, and delegates parsing of segments, type segments, identifiers, 
		/// and the star token to other methods.
		/// </summary>
		/// <param name="previousToken">Previously parsed QueryToken, or null if this is the first token.</param>
		/// <returns>A parsed QueryToken representing the next part of the expression.</returns>
		// Token: 0x060000F5 RID: 245 RVA: 0x00004738 File Offset: 0x00002938
		private PathSegmentToken ParseNext(PathSegmentToken previousToken)
		{
			if (this.Lexer.CurrentToken.Text.StartsWith("$", StringComparison.CurrentCulture))
			{
				throw new ODataException(Strings.UriSelectParser_SystemTokenInSelectExpand(this.Lexer.CurrentToken.Text, this.Lexer.ExpressionText));
			}
			return this.ParseSegment(previousToken);
		}

		/// <summary>
		/// Parses a segment; a expression that is followed by a slash.
		/// </summary>
		/// <param name="parent">The parent of the segment node.</param>
		/// <returns>The lexical token representing the segment.</returns>
		// Token: 0x060000F6 RID: 246 RVA: 0x00004790 File Offset: 0x00002990
		private PathSegmentToken ParseSegment(PathSegmentToken parent)
		{
			string text;
			if (this.Lexer.PeekNextToken().Kind == ExpressionTokenKind.Dot)
			{
				text = this.Lexer.ReadDottedIdentifier(this.isSelect);
			}
			else if (this.Lexer.CurrentToken.Kind == ExpressionTokenKind.Star)
			{
				if (this.Lexer.PeekNextToken().Kind == ExpressionTokenKind.Slash)
				{
					throw new ODataException(Strings.ExpressionToken_IdentifierExpected(this.Lexer.Position));
				}
				text = this.Lexer.CurrentToken.Text;
				this.Lexer.NextToken();
			}
			else
			{
				text = this.Lexer.CurrentToken.GetIdentifier();
				this.Lexer.NextToken();
			}
			return new NonSystemToken(text, null, parent);
		}

		/// <summary>
		/// Marks the fact that a recursive method was entered, and checks that the depth is allowed.
		/// </summary>
		// Token: 0x060000F7 RID: 247 RVA: 0x00004852 File Offset: 0x00002A52
		private void RecurseEnter()
		{
			this.recursionDepth++;
			if (this.recursionDepth > this.maxDepth)
			{
				throw new ODataException(Strings.UriQueryExpressionParser_TooDeep);
			}
		}

		/// <summary>
		/// Marks the fact that a recursive method is leaving.
		/// </summary>
		// Token: 0x060000F8 RID: 248 RVA: 0x0000487B File Offset: 0x00002A7B
		private void RecurseLeave()
		{
			this.recursionDepth--;
		}

		/// <summary>
		/// Lexer used to parse an expression.
		/// </summary>
		// Token: 0x04000051 RID: 81
		public ExpressionLexer Lexer;

		/// <summary>
		/// are we parsing select.
		/// </summary>
		// Token: 0x04000052 RID: 82
		private bool isSelect;

		/// <summary>
		/// the maximum allowable recursive depth.
		/// </summary>
		// Token: 0x04000053 RID: 83
		private int maxDepth;

		/// <summary>
		/// The current recursion depth.
		/// </summary>
		// Token: 0x04000054 RID: 84
		private int recursionDepth;
	}
}
