using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;
using Microsoft.Data.OData.Query.SemanticAst;
using Microsoft.Data.OData.Query.SyntacticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Class responsible for binding a syntactic filter expression into a bound tree of semantic nodes.
	/// </summary>
	// Token: 0x0200002A RID: 42
	internal sealed class FilterBinder
	{
		/// <summary>
		/// Creates a FilterBinder.
		/// </summary>
		/// <param name="bindMethod">Method to use to visit the token tree and bind the tokens recursively.</param>
		/// <param name="state">State to use for binding.</param>
		// Token: 0x06000110 RID: 272 RVA: 0x000053E0 File Offset: 0x000035E0
		internal FilterBinder(MetadataBinder.QueryTokenVisitor bindMethod, BindingState state)
		{
			this.bindMethod = bindMethod;
			this.state = state;
		}

		/// <summary>
		/// Binds the given filter token.
		/// </summary>
		/// <param name="filter">The filter token to bind.</param>
		/// <returns>A FilterNode with the given path linked to it (if provided).</returns>
		// Token: 0x06000111 RID: 273 RVA: 0x000053F8 File Offset: 0x000035F8
		internal FilterClause BindFilter(QueryToken filter)
		{
			ExceptionUtils.CheckArgumentNotNull<QueryToken>(filter, "filter");
			QueryNode queryNode = this.bindMethod(filter);
			SingleValueNode singleValueNode = queryNode as SingleValueNode;
			if (singleValueNode == null || (singleValueNode.TypeReference != null && !singleValueNode.TypeReference.IsODataPrimitiveTypeKind()))
			{
				throw new ODataException(Strings.MetadataBinder_FilterExpressionNotSingleValue);
			}
			IEdmTypeReference typeReference = singleValueNode.TypeReference;
			if (typeReference != null)
			{
				IEdmPrimitiveTypeReference edmPrimitiveTypeReference = typeReference.AsPrimitiveOrNull();
				if (edmPrimitiveTypeReference == null || edmPrimitiveTypeReference.PrimitiveKind() != EdmPrimitiveTypeKind.Boolean)
				{
					throw new ODataException(Strings.MetadataBinder_FilterExpressionNotSingleValue);
				}
			}
			return new FilterClause(singleValueNode, this.state.ImplicitRangeVariable);
		}

		/// <summary>
		/// Method to use to visit the token tree and bind the tokens recursively.
		/// </summary>
		// Token: 0x04000057 RID: 87
		private readonly MetadataBinder.QueryTokenVisitor bindMethod;

		/// <summary>
		/// State to use for binding.
		/// </summary>
		// Token: 0x04000058 RID: 88
		private readonly BindingState state;
	}
}
