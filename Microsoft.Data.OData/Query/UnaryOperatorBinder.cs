using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;
using Microsoft.Data.OData.Query.SemanticAst;
using Microsoft.Data.OData.Query.SyntacticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Class that knows how to bind unary operators.
	/// </summary>
	// Token: 0x020000E1 RID: 225
	internal sealed class UnaryOperatorBinder
	{
		/// <summary>
		/// Constructs a UnaryOperatorBinder with the given method to be used binding the parent token if needed.
		/// </summary>
		/// <param name="bindMethod">Method to use for binding the parent token, if needed.</param>
		// Token: 0x0600057A RID: 1402 RVA: 0x000135DC File Offset: 0x000117DC
		internal UnaryOperatorBinder(Func<QueryToken, QueryNode> bindMethod)
		{
			this.bindMethod = bindMethod;
		}

		/// <summary>
		/// Binds a unary operator token.
		/// </summary>
		/// <param name="unaryOperatorToken">The unary operator token to bind.</param>
		/// <returns>The bound unary operator token.</returns>
		// Token: 0x0600057B RID: 1403 RVA: 0x000135EC File Offset: 0x000117EC
		internal QueryNode BindUnaryOperator(UnaryOperatorToken unaryOperatorToken)
		{
			ExceptionUtils.CheckArgumentNotNull<UnaryOperatorToken>(unaryOperatorToken, "unaryOperatorToken");
			SingleValueNode singleValueNode = this.GetOperandFromToken(unaryOperatorToken);
			IEdmTypeReference edmTypeReference = UnaryOperatorBinder.PromoteOperandType(singleValueNode, unaryOperatorToken.OperatorKind);
			singleValueNode = MetadataBindingUtils.ConvertToTypeIfNeeded(singleValueNode, edmTypeReference);
			return new UnaryOperatorNode(unaryOperatorToken.OperatorKind, singleValueNode);
		}

		/// <summary>
		/// Get the promoted type reference of the operand
		/// </summary>
		/// <param name="operand">the operand</param>
		/// <param name="unaryOperatorKind">the operator kind</param>
		/// <returns>the type reference of the operand</returns>
		// Token: 0x0600057C RID: 1404 RVA: 0x00013630 File Offset: 0x00011830
		private static IEdmTypeReference PromoteOperandType(SingleValueNode operand, UnaryOperatorKind unaryOperatorKind)
		{
			IEdmTypeReference typeReference = operand.TypeReference;
			if (!TypePromotionUtils.PromoteOperandType(unaryOperatorKind, ref typeReference))
			{
				string text = ((operand.TypeReference == null) ? "<null>" : operand.TypeReference.ODataFullName());
				throw new ODataException(Strings.MetadataBinder_IncompatibleOperandError(text, unaryOperatorKind));
			}
			return typeReference;
		}

		/// <summary>
		/// Retrieve SingleValueNode operand from given token.
		/// </summary>
		/// <param name="unaryOperatorToken">The token</param>
		/// <returns>the SingleValueNode operand</returns>
		// Token: 0x0600057D RID: 1405 RVA: 0x0001367C File Offset: 0x0001187C
		private SingleValueNode GetOperandFromToken(UnaryOperatorToken unaryOperatorToken)
		{
			SingleValueNode singleValueNode = this.bindMethod(unaryOperatorToken.Operand) as SingleValueNode;
			if (singleValueNode == null)
			{
				throw new ODataException(Strings.MetadataBinder_UnaryOperatorOperandNotSingleValue(unaryOperatorToken.OperatorKind.ToString()));
			}
			return singleValueNode;
		}

		/// <summary>
		/// Method to use for binding the parent node, if needed.
		/// </summary>
		// Token: 0x04000256 RID: 598
		private readonly Func<QueryToken, QueryNode> bindMethod;
	}
}
