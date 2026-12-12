using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Visitor interface for walking the Syntactic Tree.
	/// </summary>
	/// <typeparam name="T">Return type for the visitor methods on this visitor.</typeparam>
	// Token: 0x02000031 RID: 49
	internal interface ISyntacticTreeVisitor<T>
	{
		/// <summary>
		/// Visit an AllToken
		/// </summary>
		/// <param name="tokenIn">The All token to visit</param>
		/// <returns>An AllNode bound to this token</returns>
		// Token: 0x0600013B RID: 315
		T Visit(AllToken tokenIn);

		/// <summary>
		/// Visits an AnyToken
		/// </summary>
		/// <param name="tokenIn">The Any token to visit</param>
		/// <returns>An AnyNode that's bound to this token</returns>
		// Token: 0x0600013C RID: 316
		T Visit(AnyToken tokenIn);

		/// <summary>
		/// Visits a BinaryOperatorToken
		/// </summary>
		/// <param name="tokenIn">The Binary operator token to visit.</param>
		/// <returns>A BinaryOperatorNode thats bound to this token</returns>
		// Token: 0x0600013D RID: 317
		T Visit(BinaryOperatorToken tokenIn);

		/// <summary>
		/// Visits a DottedIdentifierToken
		/// </summary>
		/// <param name="tokenIn">The DottedIdentifierToken to visit</param>
		/// <returns>Either a SingleEntityCastNode, or EntityCollectionCastNode bound to this DottedIdentifierToken</returns>
		// Token: 0x0600013E RID: 318
		T Visit(DottedIdentifierToken tokenIn);

		/// <summary>
		/// Visits an ExpandToken
		/// </summary>
		/// <param name="tokenIn">The ExpandToken to visit</param>
		/// <returns>A QueryNode bound to this ExpandToken</returns>
		// Token: 0x0600013F RID: 319
		T Visit(ExpandToken tokenIn);

		/// <summary>
		/// Visits an ExpandTermToken
		/// </summary>
		/// <param name="tokenIn">The ExpandTermToken to visit</param>
		/// <returns>A QueryNode bound to this ExpandTermToken</returns>
		// Token: 0x06000140 RID: 320
		T Visit(ExpandTermToken tokenIn);

		/// <summary>
		/// Visits a FunctionCallToken
		/// </summary>
		/// <param name="tokenIn">The FunctionCallToken to visit</param>
		/// <returns>A SingleValueFunctionCallNode bound to this FunctionCallToken</returns>
		// Token: 0x06000141 RID: 321
		T Visit(FunctionCallToken tokenIn);

		/// <summary>
		/// Visits a LambdaToken
		/// </summary>
		/// <param name="tokenIn">The LambdaToken to visit</param>
		/// <returns>A LambdaNode bound to this LambdaToken</returns>
		// Token: 0x06000142 RID: 322
		T Visit(LambdaToken tokenIn);

		/// <summary>
		/// Visits a LiteralToken
		/// </summary>
		/// <param name="tokenIn">LiteralToken to visit</param>
		/// <returns>A ConstantNode bound to this LiteralToken</returns>
		// Token: 0x06000143 RID: 323
		T Visit(LiteralToken tokenIn);

		/// <summary>
		/// Visits a InnerPathToken
		/// </summary>
		/// <param name="tokenIn">The InnerPathToken to bind</param>
		/// <returns>A SingleValueNode or SingleEntityNode bound to this InnerPathToken</returns>
		// Token: 0x06000144 RID: 324
		T Visit(InnerPathToken tokenIn);

		/// <summary>
		/// Visits an OrderByToken
		/// </summary>
		/// <param name="tokenIn">The OrderByToken to bind</param>
		/// <returns>An OrderByClause bound to this OrderByToken</returns>
		// Token: 0x06000145 RID: 325
		T Visit(OrderByToken tokenIn);

		/// <summary>
		/// Visits a EndPathToken
		/// </summary>
		/// <param name="tokenIn">The EndPathToken to bind</param>
		/// <returns>A PropertyAccessNode bound to this EndPathToken</returns>
		// Token: 0x06000146 RID: 326
		T Visit(EndPathToken tokenIn);

		/// <summary>
		/// Visits a CustomQueryOptionToken
		/// </summary>
		/// <param name="tokenIn">The CustomQueryOptionToken to bind</param>
		/// <returns>A CustomQueryOptionNode bound to this CustomQueryOptionToken</returns>
		// Token: 0x06000147 RID: 327
		T Visit(CustomQueryOptionToken tokenIn);

		/// <summary>
		/// Visits a RangeVariableToken
		/// </summary>
		/// <param name="tokenIn">The RangeVariableToken to bind</param>
		/// <returns>An Entity or NonEntity RangeVariableReferenceNode bound to this RangeVariableToken</returns>
		// Token: 0x06000148 RID: 328
		T Visit(RangeVariableToken tokenIn);

		/// <summary>
		/// Visits a SelectToken
		/// </summary>
		/// <param name="tokenIn">The SelectToken to bind</param>
		/// <returns>A QueryNode bound to this SelectToken</returns>
		// Token: 0x06000149 RID: 329
		T Visit(SelectToken tokenIn);

		/// <summary>
		/// Visits a StarToken
		/// </summary>
		/// <param name="tokenIn">The StarToken to bind</param>
		/// <returns>A QueryNode bound to this StarToken</returns>
		// Token: 0x0600014A RID: 330
		T Visit(StarToken tokenIn);

		/// <summary>
		/// Visits a UnaryOperatorToken
		/// </summary>
		/// <param name="tokenIn">The UnaryOperatorToken to bind</param>
		/// <returns>A UnaryOperatorNode bound to this UnaryOperatorToken</returns>
		// Token: 0x0600014B RID: 331
		T Visit(UnaryOperatorToken tokenIn);

		/// <summary>
		/// Visits a FunctionParameterToken
		/// </summary>
		/// <param name="tokenIn">The FunctionParameterTokenb to bind</param>
		/// <returns>A FunctionParametertoken bound to this UnaryOperatorToken</returns>
		// Token: 0x0600014C RID: 332
		T Visit(FunctionParameterToken tokenIn);
	}
}
