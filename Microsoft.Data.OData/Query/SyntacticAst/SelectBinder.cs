using System;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Query.SemanticAst;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Use a Select syntactic tree to populate the correct values for Selection in an already parsed
	/// Expand Semantic Tree.
	/// </summary>
	// Token: 0x0200008F RID: 143
	internal sealed class SelectBinder
	{
		/// <summary>
		/// Constructs a new SelectBinder.
		/// </summary>
		/// <param name="model">The model used for binding.</param>
		/// <param name="entityType">The entity type that the $select is being applied to.</param>
		/// <param name="maxDepth">the maximum recursive depth.</param>
		/// <param name="expandClauseToDecorate">The already built expand clause to decorate</param>
		// Token: 0x0600034F RID: 847 RVA: 0x0000B7A7 File Offset: 0x000099A7
		public SelectBinder(IEdmModel model, IEdmEntityType entityType, int maxDepth, SelectExpandClause expandClauseToDecorate)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmModel>(model, "tokenIn");
			ExceptionUtils.CheckArgumentNotNull<IEdmEntityType>(entityType, "entityType");
			this.visitor = new SelectPropertyVisitor(model, entityType, maxDepth, expandClauseToDecorate);
		}

		/// <summary>
		/// Visits the top level select token
		/// </summary>
		/// <param name="tokenIn">the select token to visit</param>
		/// <returns>A new SelectExpandClause decorated with the information from the selectToken</returns>
		// Token: 0x06000350 RID: 848 RVA: 0x0000B7D8 File Offset: 0x000099D8
		public SelectExpandClause Bind(SelectToken tokenIn)
		{
			if (tokenIn == null || !tokenIn.Properties.Any<PathSegmentToken>())
			{
				this.visitor.DecoratedExpandClause.SetAllSelectionRecursively();
			}
			else
			{
				foreach (PathSegmentToken pathSegmentToken in tokenIn.Properties)
				{
					pathSegmentToken.Accept(this.visitor);
				}
			}
			return this.visitor.DecoratedExpandClause;
		}

		/// <summary>
		/// Visitor object to walk the select tree
		/// </summary>
		// Token: 0x040000FD RID: 253
		private readonly SelectPropertyVisitor visitor;
	}
}
