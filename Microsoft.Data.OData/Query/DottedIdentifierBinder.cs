using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Query.Metadata;
using Microsoft.Data.OData.Query.SemanticAst;
using Microsoft.Data.OData.Query.SyntacticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Class that knows how to bind CastTokens.
	/// </summary>
	// Token: 0x0200000D RID: 13
	internal sealed class DottedIdentifierBinder
	{
		/// <summary>
		/// Constructs a DottedIdentifierBinder with the given method to be used binding the parent token if needed.
		/// </summary>
		/// <param name="bindMethod">Method to use for binding the parent token, if needed.</param>
		// Token: 0x06000042 RID: 66 RVA: 0x00002A33 File Offset: 0x00000C33
		internal DottedIdentifierBinder(MetadataBinder.QueryTokenVisitor bindMethod)
		{
			ExceptionUtils.CheckArgumentNotNull<MetadataBinder.QueryTokenVisitor>(bindMethod, "bindMethod");
			this.bindMethod = bindMethod;
		}

		/// <summary>
		/// Binds a DottedIdentifierToken and it's parent node (if needed).
		/// </summary>
		/// <param name="dottedIdentifierToken">Token to bind to metadata.</param>
		/// <param name="state">State of the Binding.</param>
		/// <returns>A bound node representing the cast.</returns>
		// Token: 0x06000043 RID: 67 RVA: 0x00002A50 File Offset: 0x00000C50
		internal QueryNode BindDottedIdentifier(DottedIdentifierToken dottedIdentifierToken, BindingState state)
		{
			ExceptionUtils.CheckArgumentNotNull<DottedIdentifierToken>(dottedIdentifierToken, "castToken");
			ExceptionUtils.CheckArgumentNotNull<BindingState>(state, "state");
			QueryNode queryNode;
			IEdmType edmType;
			if (dottedIdentifierToken.NextToken == null)
			{
				queryNode = NodeFactory.CreateRangeVariableReferenceNode(state.ImplicitRangeVariable);
				edmType = state.ImplicitRangeVariable.TypeReference.Definition;
			}
			else
			{
				queryNode = this.bindMethod(dottedIdentifierToken.NextToken);
				edmType = queryNode.GetEdmType();
			}
			SingleEntityNode singleEntityNode = queryNode as SingleEntityNode;
			IEdmSchemaType edmSchemaType = UriEdmHelpers.FindTypeFromModel(state.Model, dottedIdentifierToken.Identifier);
			IEdmEntityType edmEntityType = edmSchemaType as IEdmEntityType;
			if (edmEntityType == null)
			{
				FunctionCallBinder functionCallBinder = new FunctionCallBinder(this.bindMethod);
				QueryNode queryNode2;
				if (functionCallBinder.TryBindDottedIdentifierAsFunctionCall(dottedIdentifierToken, singleEntityNode, state, out queryNode2))
				{
					return queryNode2;
				}
				throw new ODataException(Strings.CastBinder_ChildTypeIsNotEntity(dottedIdentifierToken.Identifier));
			}
			else
			{
				UriEdmHelpers.CheckRelatedTo(edmType, edmSchemaType);
				EntityCollectionNode entityCollectionNode = queryNode as EntityCollectionNode;
				if (entityCollectionNode != null)
				{
					return new EntityCollectionCastNode(entityCollectionNode, edmEntityType);
				}
				if (queryNode == null)
				{
					return new SingleEntityCastNode(null, edmEntityType);
				}
				return new SingleEntityCastNode(singleEntityNode, edmEntityType);
			}
		}

		/// <summary>
		/// Method to use for binding the parent node, if needed.
		/// </summary>
		// Token: 0x04000018 RID: 24
		private readonly MetadataBinder.QueryTokenVisitor bindMethod;
	}
}
