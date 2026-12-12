using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Query.SemanticAst;
using Microsoft.Data.OData.Query.SyntacticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Class that knows how to bind a LambdaToken.
	/// </summary>
	// Token: 0x02000034 RID: 52
	internal sealed class LambdaBinder
	{
		/// <summary>
		/// Constructs a LambdaBinder.
		/// </summary>
		/// <param name="bindMethod">Method used to bind a parent token.</param>
		// Token: 0x0600015F RID: 351 RVA: 0x00006544 File Offset: 0x00004744
		internal LambdaBinder(MetadataBinder.QueryTokenVisitor bindMethod)
		{
			ExceptionUtils.CheckArgumentNotNull<MetadataBinder.QueryTokenVisitor>(bindMethod, "bindMethod");
			this.bindMethod = bindMethod;
		}

		/// <summary>
		/// Binds a LambdaToken to metadata.
		/// </summary>
		/// <param name="lambdaToken">Token to bind.</param>
		/// <param name="state">Object to hold the state of binding.</param>
		/// <returns>A metadata bound any or all node.</returns>
		// Token: 0x06000160 RID: 352 RVA: 0x00006560 File Offset: 0x00004760
		internal LambdaNode BindLambdaToken(LambdaToken lambdaToken, BindingState state)
		{
			ExceptionUtils.CheckArgumentNotNull<LambdaToken>(lambdaToken, "LambdaToken");
			ExceptionUtils.CheckArgumentNotNull<BindingState>(state, "state");
			CollectionNode collectionNode = this.BindParentToken(lambdaToken.Parent);
			RangeVariable rangeVariable = null;
			if (lambdaToken.Parameter != null)
			{
				rangeVariable = NodeFactory.CreateParameterNode(lambdaToken.Parameter, collectionNode);
				state.RangeVariables.Push(rangeVariable);
			}
			SingleValueNode singleValueNode = this.BindExpressionToken(lambdaToken.Expression);
			LambdaNode lambdaNode = NodeFactory.CreateLambdaNode(state, collectionNode, singleValueNode, rangeVariable, lambdaToken.Kind);
			if (rangeVariable != null)
			{
				state.RangeVariables.Pop();
			}
			return lambdaNode;
		}

		/// <summary>
		/// Bind the parent of the LambdaToken
		/// </summary>
		/// <param name="queryToken">the parent token</param>
		/// <returns>the bound parent node</returns>
		// Token: 0x06000161 RID: 353 RVA: 0x000065E0 File Offset: 0x000047E0
		private CollectionNode BindParentToken(QueryToken queryToken)
		{
			QueryNode queryNode = this.bindMethod(queryToken);
			CollectionNode collectionNode = queryNode as CollectionNode;
			if (collectionNode != null)
			{
				return collectionNode;
			}
			if (!(queryNode is SingleValueOpenPropertyAccessNode))
			{
				throw new ODataException(Strings.MetadataBinder_LambdaParentMustBeCollection);
			}
			throw new ODataException(Strings.MetadataBinder_CollectionOpenPropertiesNotSupportedInThisRelease);
		}

		/// <summary>
		/// Bind the expression of the LambdaToken
		/// </summary>
		/// <param name="queryToken">the expression token</param>
		/// <returns>the bound expression node</returns>
		// Token: 0x06000162 RID: 354 RVA: 0x00006628 File Offset: 0x00004828
		private SingleValueNode BindExpressionToken(QueryToken queryToken)
		{
			SingleValueNode singleValueNode = this.bindMethod(queryToken) as SingleValueNode;
			if (singleValueNode == null)
			{
				throw new ODataException(Strings.MetadataBinder_AnyAllExpressionNotSingleValue);
			}
			IEdmTypeReference edmTypeReference = singleValueNode.GetEdmTypeReference();
			if (edmTypeReference != null && !edmTypeReference.AsPrimitive().IsBoolean())
			{
				throw new ODataException(Strings.MetadataBinder_AnyAllExpressionNotSingleValue);
			}
			return singleValueNode;
		}

		/// <summary>
		/// Method used to bind a parent token.
		/// </summary>
		// Token: 0x04000068 RID: 104
		private readonly MetadataBinder.QueryTokenVisitor bindMethod;
	}
}
