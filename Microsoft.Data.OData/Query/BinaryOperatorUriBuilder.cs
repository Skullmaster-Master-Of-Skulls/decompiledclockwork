using System;
using Microsoft.Data.OData.Query.SyntacticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Class to handle writing an BinaryOperatorToken.
	/// This class optimizes on reducing parentheses as base on operator precedence.
	/// </summary>
	// Token: 0x020000A9 RID: 169
	internal sealed class BinaryOperatorUriBuilder
	{
		/// <summary>
		/// Create a new BinaryOperatorToken for the given Uri builder to write BinaryOperatorToken.
		/// </summary>
		/// <param name="builder">The parent builder of this builder.</param>
		// Token: 0x060003EC RID: 1004 RVA: 0x0000C559 File Offset: 0x0000A759
		public BinaryOperatorUriBuilder(ODataUriBuilder builder)
		{
			this.builder = builder;
		}

		/// <summary>
		/// Write the given binary token as Uri part.
		/// </summary>
		/// <param name="binary">To write as Uri part.</param>
		// Token: 0x060003ED RID: 1005 RVA: 0x0000C568 File Offset: 0x0000A768
		public void Write(BinaryOperatorToken binary)
		{
			this.Write(false, binary);
		}

		/// <summary>
		/// Determine whether parentheses are needed around the left subtree base on the current operator.
		/// </summary>
		/// <param name="currentOperator">The current binary node's operator.</param>
		/// <param name="leftSubtree">The left binary subtree.</param>
		/// <returns>True if need parenthese, false if not.</returns>
		// Token: 0x060003EE RID: 1006 RVA: 0x0000C574 File Offset: 0x0000A774
		private static bool NeedParenthesesLeft(BinaryOperator currentOperator, BinaryOperatorToken leftSubtree)
		{
			BinaryOperator @operator = BinaryOperator.GetOperator(leftSubtree.OperatorKind);
			return @operator.Precedence < currentOperator.Precedence;
		}

		/// <summary>
		/// Determine whether parentheses are needed around the right subtree base on the current operator.
		/// </summary>
		/// <param name="currentOperator">The current binary node's operator.</param>
		/// <param name="rightSubtree">The right binary subtree.</param>
		/// <returns>True if need parentheses, false if not.</returns>
		// Token: 0x060003EF RID: 1007 RVA: 0x0000C59C File Offset: 0x0000A79C
		private static bool NeedParenthesesRight(BinaryOperator currentOperator, BinaryOperatorToken rightSubtree)
		{
			BinaryOperator @operator = BinaryOperator.GetOperator(rightSubtree.OperatorKind);
			return currentOperator.Precedence >= @operator.Precedence && (currentOperator.Precedence > @operator.Precedence || currentOperator.NeedParenEvenWhenTheSame);
		}

		/// <summary>
		/// Write the given binary token as Uri part.
		/// </summary>
		/// <param name="needParenthesis">Whether parentheses are needed around the written expression.</param>
		/// <param name="binary">To write as Uri part.</param>
		// Token: 0x060003F0 RID: 1008 RVA: 0x0000C5DC File Offset: 0x0000A7DC
		private void Write(bool needParenthesis, BinaryOperatorToken binary)
		{
			if (needParenthesis)
			{
				this.builder.Append("(");
			}
			BinaryOperator @operator = BinaryOperator.GetOperator(binary.OperatorKind);
			BinaryOperatorToken binaryOperatorToken = binary.Left as BinaryOperatorToken;
			if (binaryOperatorToken != null)
			{
				this.Write(BinaryOperatorUriBuilder.NeedParenthesesLeft(@operator, binaryOperatorToken), binaryOperatorToken);
			}
			else
			{
				this.builder.WriteQuery(binary.Left);
			}
			this.builder.Append("%20");
			this.builder.Append(@operator.Text);
			this.builder.Append("%20");
			BinaryOperatorToken binaryOperatorToken2 = binary.Right as BinaryOperatorToken;
			if (binaryOperatorToken2 != null)
			{
				this.Write(BinaryOperatorUriBuilder.NeedParenthesesRight(@operator, binaryOperatorToken2), binaryOperatorToken2);
			}
			else
			{
				this.builder.WriteQuery(binary.Right);
			}
			if (needParenthesis)
			{
				this.builder.Append(")");
			}
		}

		/// <summary>
		/// The parent ODataUriBuilder that invokes this binary operator builder.
		/// </summary>
		// Token: 0x0400014D RID: 333
		private readonly ODataUriBuilder builder;
	}
}
