using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Visitor interface for walking the Syntactic Tree.
	/// </summary>
	/// <typeparam name="T">Generic type produced by the visitor.</typeparam>
	// Token: 0x02000097 RID: 151
	internal abstract class SyntacticTreeVisitor<T> : ISyntacticTreeVisitor<T>
	{
		/// <summary>
		/// Visit an AllToken
		/// </summary>
		/// <param name="tokenIn">The All token to visit</param>
		/// <returns>An AllNode bound to this token</returns>
		// Token: 0x0600038D RID: 909 RVA: 0x0000BB72 File Offset: 0x00009D72
		public virtual T Visit(AllToken tokenIn)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Visits an AnyToken
		/// </summary>
		/// <param name="tokenIn">The Any token to visit</param>
		/// <returns>An AnyNode that's bound to this token</returns>
		// Token: 0x0600038E RID: 910 RVA: 0x0000BB79 File Offset: 0x00009D79
		public virtual T Visit(AnyToken tokenIn)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Visits a BinaryOperatorToken
		/// </summary>
		/// <param name="tokenIn">The Binary operator token to visit.</param>
		/// <returns>A BinaryOperatorNode thats bound to this token</returns>
		// Token: 0x0600038F RID: 911 RVA: 0x0000BB80 File Offset: 0x00009D80
		public virtual T Visit(BinaryOperatorToken tokenIn)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Visits a DottedIdentifierToken
		/// </summary>
		/// <param name="tokenIn">The DottedIdentifierToken to visit</param>
		/// <returns>Either a SingleEntityCastNode, or EntityCollectionCastNode bound to this DottedIdentifierToken</returns>
		// Token: 0x06000390 RID: 912 RVA: 0x0000BB87 File Offset: 0x00009D87
		public virtual T Visit(DottedIdentifierToken tokenIn)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Visits an ExpandToken
		/// </summary>
		/// <param name="tokenIn">The ExpandToken to visit</param>
		/// <returns>A QueryNode bound to this ExpandToken</returns>
		// Token: 0x06000391 RID: 913 RVA: 0x0000BB8E File Offset: 0x00009D8E
		public virtual T Visit(ExpandToken tokenIn)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Visits an ExpandTermToken
		/// </summary>
		/// <param name="tokenIn">The ExpandTermToken to visit</param>
		/// <returns>A QueryNode bound to this ExpandTermToken</returns>
		// Token: 0x06000392 RID: 914 RVA: 0x0000BB95 File Offset: 0x00009D95
		public virtual T Visit(ExpandTermToken tokenIn)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Visits a FunctionCallToken
		/// </summary>
		/// <param name="tokenIn">The FunctionCallToken to visit</param>
		/// <returns>A SingleValueFunctionCallNode bound to this FunctionCallToken</returns>
		// Token: 0x06000393 RID: 915 RVA: 0x0000BB9C File Offset: 0x00009D9C
		public virtual T Visit(FunctionCallToken tokenIn)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Visits a LiteralToken
		/// </summary>
		/// <param name="tokenIn">The LiteralToken to visit</param>
		/// <returns>A ConstantNode bound to this LambdaToken</returns>
		// Token: 0x06000394 RID: 916 RVA: 0x0000BBA3 File Offset: 0x00009DA3
		public virtual T Visit(LiteralToken tokenIn)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Visits a LambdaToken
		/// </summary>
		/// <param name="tokenIn">The LambdaToken to visit</param>
		/// <returns>A LambdaNode bound to this LambdaToken</returns>
		// Token: 0x06000395 RID: 917 RVA: 0x0000BBAA File Offset: 0x00009DAA
		public virtual T Visit(LambdaToken tokenIn)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Visits a InnerPathToken
		/// </summary>
		/// <param name="tokenIn">The InnerPathToken to bind</param>
		/// <returns>A SingleValueNode or SingleEntityNode bound to this InnerPathToken</returns>
		// Token: 0x06000396 RID: 918 RVA: 0x0000BBB1 File Offset: 0x00009DB1
		public virtual T Visit(InnerPathToken tokenIn)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Visits an OrderByToken
		/// </summary>
		/// <param name="tokenIn">The OrderByToken to bind</param>
		/// <returns>An OrderByClause bound to this OrderByToken</returns>
		// Token: 0x06000397 RID: 919 RVA: 0x0000BBB8 File Offset: 0x00009DB8
		public virtual T Visit(OrderByToken tokenIn)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Visits an EndPathToken
		/// </summary>
		/// <param name="tokenIn">The EndPathToken to bind</param>
		/// <returns>A PropertyAccessClause bound to this EndPathToken</returns>
		// Token: 0x06000398 RID: 920 RVA: 0x0000BBBF File Offset: 0x00009DBF
		public virtual T Visit(EndPathToken tokenIn)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Visits a CustomQueryOptionToken
		/// </summary>
		/// <param name="tokenIn">The CustomQueryOptionToken to bind</param>
		/// <returns>A CustomQueryOptionNode bound to this CustomQueryOptionToken</returns>
		// Token: 0x06000399 RID: 921 RVA: 0x0000BBC6 File Offset: 0x00009DC6
		public virtual T Visit(CustomQueryOptionToken tokenIn)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Visits a RangeVariableToken
		/// </summary>
		/// <param name="tokenIn">The RangeVariableToken to bind</param>
		/// <returns>An Entity or NonEntity RangeVariableReferenceNode bound to this RangeVariableToken</returns>
		// Token: 0x0600039A RID: 922 RVA: 0x0000BBCD File Offset: 0x00009DCD
		public virtual T Visit(RangeVariableToken tokenIn)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Visits a SelectToken
		/// </summary>
		/// <param name="tokenIn">The SelectToken to bind</param>
		/// <returns>A QueryNode bound to this SelectToken</returns>
		// Token: 0x0600039B RID: 923 RVA: 0x0000BBD4 File Offset: 0x00009DD4
		public virtual T Visit(SelectToken tokenIn)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Visits a StarToken
		/// </summary>
		/// <param name="tokenIn">The StarToken to bind</param>
		/// <returns>A QueryNode bound to this StarToken</returns>
		// Token: 0x0600039C RID: 924 RVA: 0x0000BBDB File Offset: 0x00009DDB
		public virtual T Visit(StarToken tokenIn)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Visits a UnaryOperatorToken
		/// </summary>
		/// <param name="tokenIn">The UnaryOperatorToken to bind</param>
		/// <returns>A UnaryOperatorNode bound to this UnaryOperatorToken</returns>
		// Token: 0x0600039D RID: 925 RVA: 0x0000BBE2 File Offset: 0x00009DE2
		public virtual T Visit(UnaryOperatorToken tokenIn)
		{
			throw new NotImplementedException();
		}

		/// <summary>
		/// Visits a FuntionParameterToken
		/// </summary>
		/// <param name="tokenIn">The FunctionParameterToken to bind</param>
		/// <returns>A user defined value</returns>
		// Token: 0x0600039E RID: 926 RVA: 0x0000BBE9 File Offset: 0x00009DE9
		public virtual T Visit(FunctionParameterToken tokenIn)
		{
			throw new NotImplementedException();
		}
	}
}
