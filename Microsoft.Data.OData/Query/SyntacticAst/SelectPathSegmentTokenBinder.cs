using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;
using Microsoft.Data.OData.Query.Metadata;
using Microsoft.Data.OData.Query.SemanticAst;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Builds segments from tokens within $select.
	/// </summary>
	// Token: 0x0200005D RID: 93
	internal static class SelectPathSegmentTokenBinder
	{
		/// <summary>
		/// Build a segment from a token.
		/// </summary>
		/// <param name="tokenIn">the token to bind</param>
		/// <param name="model">The model.</param>
		/// <param name="entityType">the entity type of the current scope based on type segments.</param>
		/// <returns>The segment created from the token.</returns>
		// Token: 0x06000261 RID: 609 RVA: 0x00009A08 File Offset: 0x00007C08
		public static ODataPathSegment ConvertNonTypeTokenToSegment(PathSegmentToken tokenIn, IEdmModel model, IEdmEntityType entityType)
		{
			ODataPathSegment odataPathSegment;
			if (SelectPathSegmentTokenBinder.TryBindAsDeclaredProperty(tokenIn, entityType, out odataPathSegment))
			{
				return odataPathSegment;
			}
			if ((!entityType.IsOpen || tokenIn.IsNamespaceOrContainerQualified()) && SelectPathSegmentTokenBinder.TryBindAsOperation(tokenIn, model, entityType, out odataPathSegment))
			{
				return odataPathSegment;
			}
			if (entityType.IsOpen)
			{
				return new OpenPropertySegment(tokenIn.Identifier);
			}
			throw new ODataException(Strings.MetadataBinder_PropertyNotDeclared(entityType.FullName(), tokenIn.Identifier));
		}

		/// <summary>
		/// Build a wildcard selection item
		/// </summary>
		/// <param name="tokenIn">the token to bind to a wildcard</param>
		/// <param name="model">the model to search for this wildcard</param>
		/// <param name="item">the new wildcard selection item, if we found one</param>
		/// <returns>true if we successfully bound to a wildcard, false otherwise</returns>
		// Token: 0x06000262 RID: 610 RVA: 0x00009A6C File Offset: 0x00007C6C
		public static bool TryBindAsWildcard(PathSegmentToken tokenIn, IEdmModel model, out SelectItem item)
		{
			bool flag = tokenIn.IsNamespaceOrContainerQualified();
			bool flag2 = tokenIn.Identifier.EndsWith("*", StringComparison.Ordinal);
			IEdmEntityContainer edmEntityContainer;
			if (flag && flag2 && UriEdmHelpers.TryGetEntityContainer(tokenIn.Identifier.Substring(0, tokenIn.Identifier.LastIndexOf('.')), model, out edmEntityContainer))
			{
				item = new ContainerQualifiedWildcardSelectItem(edmEntityContainer);
				return true;
			}
			if (tokenIn.Identifier == "*")
			{
				item = new WildcardSelectItem();
				return true;
			}
			item = null;
			return false;
		}

		/// <summary>
		/// Tries to bind a given token as an Operation.
		/// </summary>
		/// <param name="pathToken">Token to bind.</param>
		/// <param name="model">The model.</param>
		/// <param name="entityType">the current entity type to use as the binding type when looking for operations.</param>
		/// <param name="segment">Bound segment if the token was bound to an operation successfully, or null.</param>
		/// <returns>True if the token was bound successfully, or false otherwise.</returns>
		// Token: 0x06000263 RID: 611 RVA: 0x00009AE4 File Offset: 0x00007CE4
		private static bool TryBindAsOperation(PathSegmentToken pathToken, IEdmModel model, IEdmEntityType entityType, out ODataPathSegment segment)
		{
			IODataUriParserModelExtensions iodataUriParserModelExtensions = model as IODataUriParserModelExtensions;
			IEnumerable<IEdmFunctionImport> enumerable;
			if (iodataUriParserModelExtensions != null)
			{
				enumerable = iodataUriParserModelExtensions.FindFunctionImportsByBindingParameterTypeHierarchy(entityType, pathToken.Identifier);
			}
			else
			{
				enumerable = model.FindFunctionImportsByBindingParameterTypeHierarchy(entityType, pathToken.Identifier);
			}
			List<IEdmFunctionImport> list = enumerable.ToList<IEdmFunctionImport>();
			if (list.Count <= 0)
			{
				segment = null;
				return false;
			}
			segment = new OperationSegment(list, null);
			return true;
		}

		/// <summary>
		/// Tries to bind a given token as an a declared structural or navigation property.
		/// </summary>
		/// <param name="tokenIn">Token to bind.</param>
		/// <param name="entityType">the entity type to search for this property</param>
		/// <param name="segment">Bound segment if the token was bound to a declared property successfully, or null.</param>
		/// <returns>True if the token was bound successfully, or false otherwise.</returns>
		// Token: 0x06000264 RID: 612 RVA: 0x00009B38 File Offset: 0x00007D38
		private static bool TryBindAsDeclaredProperty(PathSegmentToken tokenIn, IEdmEntityType entityType, out ODataPathSegment segment)
		{
			IEdmProperty edmProperty = entityType.FindProperty(tokenIn.Identifier);
			if (edmProperty == null)
			{
				segment = null;
				return false;
			}
			if (edmProperty.PropertyKind == EdmPropertyKind.Structural)
			{
				segment = new PropertySegment((IEdmStructuralProperty)edmProperty);
				return true;
			}
			if (edmProperty.PropertyKind == EdmPropertyKind.Navigation)
			{
				segment = new NavigationPropertySegment((IEdmNavigationProperty)edmProperty, null);
				return true;
			}
			throw new ODataException(Strings.SelectExpandBinder_UnknownPropertyType(edmProperty.Name));
		}
	}
}
