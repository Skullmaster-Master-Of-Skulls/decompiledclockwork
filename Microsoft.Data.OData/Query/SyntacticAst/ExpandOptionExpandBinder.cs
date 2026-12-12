using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Query.SemanticAst;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// ExpandOption variant of an ExpandBinder, where the default selection item for a given level is based on the select at that level
	/// instead of the top level select clause. If nothing is selected for a given expand in the ExpandOption syntax, then we by default
	/// select all from that item, instead of selecting nothing (and therefore pruning the expand off of the tree).
	/// </summary>
	// Token: 0x02000023 RID: 35
	internal sealed class ExpandOptionExpandBinder : ExpandBinder
	{
		/// <summary>
		/// Build the ExpandOption variant of an ExpandBinder
		/// </summary>
		/// <param name="configuration">The configuration used for binding.</param>
		/// <param name="entityType">The entity type of the top level expand item.</param>
		/// <param name="entitySet">The entity set of the top level expand item.</param>
		// Token: 0x060000E5 RID: 229 RVA: 0x000044AD File Offset: 0x000026AD
		public ExpandOptionExpandBinder(ODataUriParserConfiguration configuration, IEdmEntityType entityType, IEdmEntitySet entitySet)
			: base(configuration, entityType, entitySet)
		{
		}

		/// <summary>
		/// Generate a SubExpand based on the current nav property and the curren token
		/// </summary>
		/// <param name="currentNavProp">the current navigation property</param>
		/// <param name="tokenIn">the current token</param>
		/// <returns>a new SelectExpand clause bound to the current token and nav prop</returns>
		// Token: 0x060000E6 RID: 230 RVA: 0x000044B8 File Offset: 0x000026B8
		protected override SelectExpandClause GenerateSubExpand(IEdmNavigationProperty currentNavProp, ExpandTermToken tokenIn)
		{
			ExpandBinder expandBinder = new ExpandOptionExpandBinder(base.Configuration, currentNavProp.ToEntityType(), (base.EntitySet != null) ? base.EntitySet.FindNavigationTarget(currentNavProp) : null);
			return expandBinder.Bind(tokenIn.ExpandOption);
		}

		/// <summary>
		/// Decorate an expand tree using a select token.
		/// </summary>
		/// <param name="subExpand">the already built sub expand</param>
		/// <param name="currentNavProp">the current navigation property</param>
		/// <param name="select">the select token to use</param>
		/// <returns>A new SelectExpand clause decorated with the select token.</returns>
		// Token: 0x060000E7 RID: 231 RVA: 0x000044FC File Offset: 0x000026FC
		protected override SelectExpandClause DecorateExpandWithSelect(SelectExpandClause subExpand, IEdmNavigationProperty currentNavProp, SelectToken select)
		{
			SelectBinder selectBinder = new SelectBinder(base.Model, currentNavProp.ToEntityType(), base.Settings.SelectExpandLimit, subExpand);
			return selectBinder.Bind(select);
		}
	}
}
