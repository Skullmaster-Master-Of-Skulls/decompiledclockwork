using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Reverse a Path
	/// </summary>
	// Token: 0x02000055 RID: 85
	internal sealed class PathReverser : PathSegmentTokenVisitor<PathSegmentToken>
	{
		/// <summary>
		/// Build a PathReverser at the top level (with no child token)
		/// </summary>
		// Token: 0x0600022F RID: 559 RVA: 0x000084E0 File Offset: 0x000066E0
		public PathReverser()
		{
			this.childToken = null;
		}

		/// <summary>
		/// Build a PathReverser based on a child token.
		/// </summary>
		/// <param name="childToken">the new child of this token</param>
		// Token: 0x06000230 RID: 560 RVA: 0x000084EF File Offset: 0x000066EF
		private PathReverser(PathSegmentToken childToken)
		{
			this.childToken = childToken;
		}

		/// <summary>
		/// Reverse a NonSystemToken
		/// </summary>
		/// <param name="tokenIn">the non system token to reverse</param>
		/// <returns>the reversed NonSystemToken</returns>
		// Token: 0x06000231 RID: 561 RVA: 0x00008500 File Offset: 0x00006700
		public override PathSegmentToken Visit(NonSystemToken tokenIn)
		{
			ExceptionUtils.CheckArgumentNotNull<NonSystemToken>(tokenIn, "tokenIn");
			if (tokenIn.NextToken != null)
			{
				NonSystemToken nonSystemToken = new NonSystemToken(tokenIn.Identifier, tokenIn.NamedValues, this.childToken);
				return PathReverser.BuildNextStep(tokenIn.NextToken, nonSystemToken);
			}
			return new NonSystemToken(tokenIn.Identifier, tokenIn.NamedValues, this.childToken);
		}

		/// <summary>
		/// Reverse a SystemToken
		/// </summary>
		/// <param name="tokenIn">the SystemToken to reverse</param>
		/// <returns>the reversed SystemToken</returns>
		// Token: 0x06000232 RID: 562 RVA: 0x0000855C File Offset: 0x0000675C
		public override PathSegmentToken Visit(SystemToken tokenIn)
		{
			ExceptionUtils.CheckArgumentNotNull<SystemToken>(tokenIn, "tokenIn");
			if (tokenIn.NextToken != null)
			{
				SystemToken systemToken = new SystemToken(tokenIn.Identifier, this.childToken);
				return PathReverser.BuildNextStep(tokenIn.NextToken, systemToken);
			}
			return new SystemToken(tokenIn.Identifier, this.childToken);
		}

		/// <summary>
		/// Build the next level PathReverser
		/// </summary>
		/// <param name="nextLevelToken">the next level token</param>
		/// <param name="nextChildToken">the next levels child token</param>
		/// <returns>the path token from the next level.</returns>
		// Token: 0x06000233 RID: 563 RVA: 0x000085AC File Offset: 0x000067AC
		private static PathSegmentToken BuildNextStep(PathSegmentToken nextLevelToken, PathSegmentToken nextChildToken)
		{
			PathReverser pathReverser = new PathReverser(nextChildToken);
			return nextLevelToken.Accept<PathSegmentToken>(pathReverser);
		}

		/// <summary>
		/// any children of the root, will always be null on first call
		/// </summary>
		// Token: 0x04000088 RID: 136
		private readonly PathSegmentToken childToken;
	}
}
