using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Query.SemanticAst;
using Microsoft.Data.OData.Query.SyntacticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Add semantic meaning to a Select or Expand token.
	/// </summary>
	// Token: 0x0200001C RID: 28
	internal static class SelectExpandSemanticBinder
	{
		/// <summary>
		/// Add semantic meaning to a Select or Expand Token
		/// </summary>
		/// <param name="elementType">the top level entity type.</param>
		/// <param name="entitySet">the top level entity set</param>
		/// <param name="expandToken">the syntactically parsed expand token</param>
		/// <param name="selectToken">the syntactically parsed select token</param>
		/// <param name="configuration">The configuration to use for parsing.</param>
		/// <returns>A select expand clause bound to metadata.</returns>
		// Token: 0x060000AD RID: 173 RVA: 0x00003E98 File Offset: 0x00002098
		public static SelectExpandClause Parse(IEdmEntityType elementType, IEdmEntitySet entitySet, ExpandToken expandToken, SelectToken selectToken, ODataUriParserConfiguration configuration)
		{
			expandToken = ExpandTreeNormalizer.NormalizeExpandTree(expandToken);
			selectToken = SelectTreeNormalizer.NormalizeSelectTree(selectToken);
			ExpandBinder expandBinder = ExpandBinderFactory.Create(elementType, entitySet, configuration);
			SelectExpandClause selectExpandClause = expandBinder.Bind(expandToken);
			SelectBinder selectBinder = new SelectBinder(configuration.Model, elementType, configuration.Settings.SelectExpandLimit, selectExpandClause);
			selectExpandClause = selectBinder.Bind(selectToken);
			SelectExpandClause selectExpandClause2 = SelectExpandTreeFinisher.PruneSelectExpandTree(selectExpandClause);
			selectExpandClause2.ComputeFinalSelectedItems();
			new ExpandDepthAndCountValidator(configuration.Settings.MaximumExpansionDepth, configuration.Settings.MaximumExpansionCount).Validate(selectExpandClause2);
			return selectExpandClause2;
		}
	}
}
