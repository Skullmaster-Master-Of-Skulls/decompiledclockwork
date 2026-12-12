using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.OData.Query.SyntacticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Implementation of IFunctionCallParser that allows functions calls and parses arguments with a provided method.
	/// TODO : This implementation is incomplete.
	/// </summary>
	// Token: 0x0200002D RID: 45
	internal sealed class FunctionCallParser : IFunctionCallParser
	{
		/// <summary>
		/// Create a new FunctionCallParser.
		/// </summary>
		/// <param name="lexer">Lexer positioned at a function identifier.</param>
		/// <param name="parseMethod">Method to use for parsing individual arguments in the function.</param>
		// Token: 0x0600012A RID: 298 RVA: 0x00005B96 File Offset: 0x00003D96
		public FunctionCallParser(ExpressionLexer lexer, UriQueryExpressionParser.Parser parseMethod)
		{
			ExceptionUtils.CheckArgumentNotNull<ExpressionLexer>(lexer, "lexer");
			ExceptionUtils.CheckArgumentNotNull<UriQueryExpressionParser.Parser>(parseMethod, "parseMethod");
			this.lexer = lexer;
			this.parseMethod = parseMethod;
		}

		/// <summary>
		/// Reference to the lexer.
		/// </summary>
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00005BC2 File Offset: 0x00003DC2
		public ExpressionLexer Lexer
		{
			get
			{
				return this.lexer;
			}
		}

		/// <summary>
		/// Parses an identifier that represents a function.
		/// </summary>
		/// <param name="parent">Token for the parent of the function being parsed.</param>
		/// <returns>QueryToken representing this function.</returns>
		// Token: 0x0600012C RID: 300 RVA: 0x00005BCC File Offset: 0x00003DCC
		public QueryToken ParseIdentifierAsFunction(QueryToken parent)
		{
			string text;
			if (this.Lexer.PeekNextToken().Kind == ExpressionTokenKind.Dot)
			{
				text = this.Lexer.ReadDottedIdentifier(false);
			}
			else
			{
				text = this.Lexer.CurrentToken.Text;
				this.Lexer.NextToken();
			}
			FunctionParameterToken[] array = this.ParseArgumentList();
			return new FunctionCallToken(text, array, parent);
		}

		/// <summary>
		/// Parses argument lists.
		/// </summary>
		/// <returns>The lexical tokens representing the arguments.</returns>
		// Token: 0x0600012D RID: 301 RVA: 0x00005C28 File Offset: 0x00003E28
		public FunctionParameterToken[] ParseArgumentList()
		{
			if (this.Lexer.CurrentToken.Kind != ExpressionTokenKind.OpenParen)
			{
				throw new ODataException(Strings.UriQueryExpressionParser_OpenParenExpected(this.Lexer.CurrentToken.Position, this.Lexer.ExpressionText));
			}
			this.Lexer.NextToken();
			FunctionParameterToken[] array;
			if (this.Lexer.CurrentToken.Kind == ExpressionTokenKind.CloseParen)
			{
				array = FunctionParameterToken.EmptyParameterList;
			}
			else
			{
				array = this.ParseArguments();
			}
			if (this.Lexer.CurrentToken.Kind != ExpressionTokenKind.CloseParen)
			{
				throw new ODataException(Strings.UriQueryExpressionParser_CloseParenOrCommaExpected(this.Lexer.CurrentToken.Position, this.Lexer.ExpressionText));
			}
			this.Lexer.NextToken();
			return array;
		}

		/// <summary>
		/// Parses comma-separated arguments.
		/// </summary>
		/// <remarks>
		/// Arguments can either be of the form a=1,b=2,c=3 or 1,2,3.
		/// They cannot be mixed between those two styles.
		/// </remarks>
		/// <returns>The lexical tokens representing the arguments.</returns>
		// Token: 0x0600012E RID: 302 RVA: 0x00005CF0 File Offset: 0x00003EF0
		public FunctionParameterToken[] ParseArguments()
		{
			ICollection<FunctionParameterToken> collection;
			if (this.TryReadArgumentsAsNamedValues(out collection))
			{
				return collection.ToArray<FunctionParameterToken>();
			}
			return this.ReadArgumentsAsPositionalValues().ToArray();
		}

		/// <summary>
		/// Read the list of arguments as a set of positional values
		/// </summary>
		/// <returns>A list of FunctionParameterTokens representing each argument</returns>
		// Token: 0x0600012F RID: 303 RVA: 0x00005D1C File Offset: 0x00003F1C
		private List<FunctionParameterToken> ReadArgumentsAsPositionalValues()
		{
			List<FunctionParameterToken> list = new List<FunctionParameterToken>();
			for (;;)
			{
				list.Add(new FunctionParameterToken(null, this.parseMethod()));
				if (this.Lexer.CurrentToken.Kind != ExpressionTokenKind.Comma)
				{
					break;
				}
				this.Lexer.NextToken();
			}
			return list;
		}

		/// <summary>
		/// Try to read the list of arguments as a set of named values
		/// </summary>
		/// <param name="argList">the parsed list of arguments</param>
		/// <returns>true if the arguments were successfully read.</returns>
		// Token: 0x06000130 RID: 304 RVA: 0x00005D74 File Offset: 0x00003F74
		private bool TryReadArgumentsAsNamedValues(out ICollection<FunctionParameterToken> argList)
		{
			if (!this.lexer.TrySplitFunctionParameters(out argList))
			{
				return false;
			}
			if (argList.Select<FunctionParameterToken, string>((FunctionParameterToken t) => t.ParameterName).Distinct<string>().Count<string>() != argList.Count)
			{
				throw new ODataException(Strings.FunctionCallParser_DuplicateParameterName);
			}
			return true;
		}

		/// <summary>
		/// Reference to the lexer.
		/// </summary>
		// Token: 0x0400005D RID: 93
		private readonly ExpressionLexer lexer;

		/// <summary>
		/// Method used to parse arguments.
		/// </summary>
		// Token: 0x0400005E RID: 94
		private readonly UriQueryExpressionParser.Parser parseMethod;
	}
}
