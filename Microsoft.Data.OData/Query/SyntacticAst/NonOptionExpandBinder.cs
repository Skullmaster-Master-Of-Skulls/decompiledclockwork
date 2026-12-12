using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Query.SemanticAst;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// NonOption variant of an ExpandBinder, where the default selection at each level is based on the top level select
	/// clause. If that top level select is not populated, then we select all from this level, instead of selecting nothing.
	/// </summary>
	// Token: 0x02000040 RID: 64
	internal sealed class NonOptionExpandBinder : ExpandBinder
	{
		/// <summary>
		/// Build the NonOption variant of an ExpandBinder
		/// </summary>
		/// <param name="configuration">The configuration used for binding.</param>
		/// <param name="entityType">The entity type of the top level expand item.</param>
		/// <param name="entitySet">The entity set of the top level expand item.</param>
		// Token: 0x06000199 RID: 409 RVA: 0x000071F9 File Offset: 0x000053F9
		public NonOptionExpandBinder(ODataUriParserConfiguration configuration, IEdmEntityType entityType, IEdmEntitySet entitySet)
			: base(configuration, entityType, entitySet)
		{
		}

		/// <summary>
		/// Generate a SubExpand based on the current nav property and the curren token
		/// </summary>
		/// <param name="currentNavProp">the current navigation property</param>
		/// <param name="tokenIn">the current token</param>
		/// <returns>a new SelectExpand clause bound to the current token and nav prop</returns>
		// Token: 0x0600019A RID: 410 RVA: 0x00007204 File Offset: 0x00005404
		protected override SelectExpandClause GenerateSubExpand(IEdmNavigationProperty currentNavProp, ExpandTermToken tokenIn)
		{
			ExpandBinder expandBinder = new NonOptionExpandBinder(base.Configuration, currentNavProp.ToEntityType(), (base.EntitySet != null) ? base.EntitySet.FindNavigationTarget(currentNavProp) : null);
			return expandBinder.Bind(tokenIn.ExpandOption);
		}

		/// <summary>
		/// Decorate an expand tree using a select token.
		/// </summary>
		/// <param name="subExpand">the already built sub expand</param>
		/// <param name="currentNavProp">the current navigation property</param>
		/// <param name="select">the select token to use</param>
		/// <returns>A new SelectExpand clause decorated with the select token.</returns>
		// Token: 0x0600019B RID: 411 RVA: 0x00007246 File Offset: 0x00005446
		protected override SelectExpandClause DecorateExpandWithSelect(SelectExpandClause subExpand, IEdmNavigationProperty currentNavProp, SelectToken select)
		{
			return subExpand;
		}
	}
}
