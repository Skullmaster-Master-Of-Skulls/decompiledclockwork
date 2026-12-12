using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;
using Microsoft.Data.OData.Query.SemanticAst;
using Microsoft.Data.OData.Query.SyntacticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Class that knows how to bind binary operators.
	/// </summary>
	// Token: 0x0200000A RID: 10
	internal sealed class BinaryOperatorBinder
	{
		/// <summary>
		/// Constructs a BinaryOperatorBinder with the given method to be used binding the parent token if needed.
		/// </summary>
		/// <param name="bindMethod">Method to use for binding the parent token, if needed.</param>
		// Token: 0x0600002B RID: 43 RVA: 0x000027D6 File Offset: 0x000009D6
		internal BinaryOperatorBinder(Func<QueryToken, QueryNode> bindMethod)
		{
			this.bindMethod = bindMethod;
		}

		/// <summary>
		/// Binds a binary operator token.
		/// </summary>
		/// <param name="binaryOperatorToken">The binary operator token to bind.</param>
		/// <returns>The bound binary operator token.</returns>
		// Token: 0x0600002C RID: 44 RVA: 0x000027E8 File Offset: 0x000009E8
		internal QueryNode BindBinaryOperator(BinaryOperatorToken binaryOperatorToken)
		{
			ExceptionUtils.CheckArgumentNotNull<BinaryOperatorToken>(binaryOperatorToken, "binaryOperatorToken");
			SingleValueNode operandFromToken = this.GetOperandFromToken(binaryOperatorToken.OperatorKind, binaryOperatorToken.Left);
			SingleValueNode operandFromToken2 = this.GetOperandFromToken(binaryOperatorToken.OperatorKind, binaryOperatorToken.Right);
			BinaryOperatorBinder.PromoteOperandTypes(binaryOperatorToken.OperatorKind, ref operandFromToken, ref operandFromToken2);
			return new BinaryOperatorNode(binaryOperatorToken.OperatorKind, operandFromToken, operandFromToken2);
		}

		/// <summary>
		/// Promote the left and right operand types
		/// </summary>
		/// <param name="binaryOperatorKind">the operator kind</param>
		/// <param name="left">the left operand</param>
		/// <param name="right">the right operand</param>
		// Token: 0x0600002D RID: 45 RVA: 0x00002844 File Offset: 0x00000A44
		private static void PromoteOperandTypes(BinaryOperatorKind binaryOperatorKind, ref SingleValueNode left, ref SingleValueNode right)
		{
			IEdmTypeReference typeReference = left.TypeReference;
			IEdmTypeReference typeReference2 = right.TypeReference;
			if (!TypePromotionUtils.PromoteOperandTypes(binaryOperatorKind, ref typeReference, ref typeReference2))
			{
				string text = ((left.TypeReference == null) ? "<null>" : left.TypeReference.ODataFullName());
				string text2 = ((right.TypeReference == null) ? "<null>" : right.TypeReference.ODataFullName());
				throw new ODataException(Strings.MetadataBinder_IncompatibleOperandsError(text, text2, binaryOperatorKind));
			}
			left = MetadataBindingUtils.ConvertToTypeIfNeeded(left, typeReference);
			right = MetadataBindingUtils.ConvertToTypeIfNeeded(right, typeReference2);
		}

		/// <summary>
		/// Retrieve SingleValueNode bound with given query token.
		/// </summary>
		/// <param name="operatorKind">the query token kind</param>
		/// <param name="queryToken">the query token</param>
		/// <returns>the corresponding SingleValueNode</returns>
		// Token: 0x0600002E RID: 46 RVA: 0x000028D0 File Offset: 0x00000AD0
		private SingleValueNode GetOperandFromToken(BinaryOperatorKind operatorKind, QueryToken queryToken)
		{
			SingleValueNode singleValueNode = this.bindMethod(queryToken) as SingleValueNode;
			if (singleValueNode == null)
			{
				throw new ODataException(Strings.MetadataBinder_BinaryOperatorOperandNotSingleValue(operatorKind.ToString()));
			}
			return singleValueNode;
		}

		/// <summary>
		/// Method to use for binding the parent node, if needed.
		/// </summary>
		// Token: 0x0400000D RID: 13
		private readonly Func<QueryToken, QueryNode> bindMethod;
	}
}
