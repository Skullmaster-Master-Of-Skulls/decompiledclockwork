using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;
using Microsoft.Data.OData.Query.SemanticAst;
using Microsoft.Data.OData.Query.SyntacticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Class that knows how to bind an end path token, which could be several things.
	/// </summary>
	// Token: 0x02000059 RID: 89
	internal sealed class EndPathBinder
	{
		/// <summary>
		/// Constructs a EndPathBinder object using the given function to bind parent token.
		/// </summary>
		/// <param name="bindMethod">Method to bind the EndPathToken's parent, if there is one.</param>
		// Token: 0x0600023D RID: 573 RVA: 0x000086D5 File Offset: 0x000068D5
		internal EndPathBinder(MetadataBinder.QueryTokenVisitor bindMethod)
		{
			this.bind = bindMethod;
			this.functionCallBinder = new FunctionCallBinder(bindMethod);
		}

		/// <summary>
		/// This method generates a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.SingleValueOpenPropertyAccessNode" /> for properties of open type
		/// </summary>
		/// <param name="endPathToken">EndPathToken to bind into an open property node.</param>
		/// <param name="parentNode">Parent node of this open property</param>
		/// <returns>Will return a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.SingleValueOpenPropertyAccessNode" /> when open types are supported</returns>
		// Token: 0x0600023E RID: 574 RVA: 0x000086F0 File Offset: 0x000068F0
		internal static SingleValueOpenPropertyAccessNode GeneratePropertyAccessQueryForOpenType(EndPathToken endPathToken, SingleValueNode parentNode)
		{
			if (parentNode.TypeReference != null && !parentNode.TypeReference.Definition.IsOpenType())
			{
				throw new ODataException(Strings.MetadataBinder_PropertyNotDeclared(parentNode.TypeReference.ODataFullName(), endPathToken.Identifier));
			}
			return new SingleValueOpenPropertyAccessNode(parentNode, endPathToken.Identifier);
		}

		/// <summary>
		/// Generates a bound query node representing an <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> given an already semantically bound parent node.
		/// </summary>
		/// <param name="parentNode">The semantically bound source node of this end path token</param>
		/// <param name="property">The <see cref="T:Microsoft.Data.Edm.IEdmProperty" /> that will be bound to this node. Must not be primitive collection</param>
		/// <returns>QueryNode bound to this property.</returns>
		// Token: 0x0600023F RID: 575 RVA: 0x00008740 File Offset: 0x00006940
		internal static QueryNode GeneratePropertyAccessQueryNode(SingleValueNode parentNode, IEdmProperty property)
		{
			ExceptionUtils.CheckArgumentNotNull<SingleValueNode>(parentNode, "parent");
			ExceptionUtils.CheckArgumentNotNull<IEdmProperty>(property, "property");
			if (property.Type.IsNonEntityCollectionType())
			{
				return new CollectionPropertyAccessNode(parentNode, property);
			}
			if (property.PropertyKind != EdmPropertyKind.Navigation)
			{
				return new SingleValuePropertyAccessNode(parentNode, property);
			}
			IEdmNavigationProperty edmNavigationProperty = (IEdmNavigationProperty)property;
			SingleEntityNode singleEntityNode = (SingleEntityNode)parentNode;
			if (edmNavigationProperty.TargetMultiplicityTemporary() == EdmMultiplicity.Many)
			{
				return new CollectionNavigationNode(edmNavigationProperty, singleEntityNode);
			}
			return new SingleNavigationNode(edmNavigationProperty, singleEntityNode);
		}

		/// <summary>
		/// Constructs parent node from binding state
		/// </summary>
		/// <param name="state">Current binding state</param>
		/// <returns>The parent node.</returns>
		// Token: 0x06000240 RID: 576 RVA: 0x000087AF File Offset: 0x000069AF
		internal static SingleValueNode CreateParentFromImplicitRangeVariable(BindingState state)
		{
			ExceptionUtils.CheckArgumentNotNull<BindingState>(state, "state");
			if (state.ImplicitRangeVariable == null)
			{
				throw new ODataException(Strings.MetadataBinder_PropertyAccessWithoutParentParameter);
			}
			return NodeFactory.CreateRangeVariableReferenceNode(state.ImplicitRangeVariable);
		}

		/// <summary>
		/// Binds a an end path token into a PropertyAccessToken, OpenPropertyToken, or FunctionCallToken.
		/// </summary>
		/// <param name="endPathToken">The property access token to bind.</param>
		/// <param name="state">State of the binding algorithm.</param>
		/// <returns>A Query node representing this endpath token, bound to metadata.</returns>
		// Token: 0x06000241 RID: 577 RVA: 0x000087DC File Offset: 0x000069DC
		internal QueryNode BindEndPath(EndPathToken endPathToken, BindingState state)
		{
			ExceptionUtils.CheckArgumentNotNull<EndPathToken>(endPathToken, "EndPathToken");
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(endPathToken.Identifier, "EndPathToken.Identifier");
			QueryNode queryNode = this.DetermineParentNode(endPathToken, state);
			SingleValueNode singleValueNode = queryNode as SingleValueNode;
			if (singleValueNode == null)
			{
				QueryNode queryNode2;
				if (this.functionCallBinder.TryBindEndPathAsFunctionCall(endPathToken, queryNode, state, out queryNode2))
				{
					return queryNode2;
				}
				throw new ODataException(Strings.MetadataBinder_PropertyAccessSourceNotSingleValue(endPathToken.Identifier));
			}
			else
			{
				IEdmStructuredTypeReference edmStructuredTypeReference = ((singleValueNode.TypeReference == null) ? null : singleValueNode.TypeReference.AsStructuredOrNull());
				IEdmProperty edmProperty = ((edmStructuredTypeReference == null) ? null : edmStructuredTypeReference.FindProperty(endPathToken.Identifier));
				if (edmProperty != null)
				{
					return EndPathBinder.GeneratePropertyAccessQueryNode(singleValueNode, edmProperty);
				}
				QueryNode queryNode2;
				if (this.functionCallBinder.TryBindEndPathAsFunctionCall(endPathToken, singleValueNode, state, out queryNode2))
				{
					return queryNode2;
				}
				return EndPathBinder.GeneratePropertyAccessQueryForOpenType(endPathToken, singleValueNode);
			}
		}

		/// <summary>
		/// Determines the parent node. If the token has a parent, that token is bound. If not, then we 
		/// use the implicit parameter from the BindingState as the parent node.
		/// </summary>
		/// <param name="segmentToken">Token to determine the parent node for.</param>
		/// <param name="state">Current state of binding.</param>
		/// <returns>A SingleValueQueryNode that is the parent node of the <paramref name="segmentToken" />.</returns>
		// Token: 0x06000242 RID: 578 RVA: 0x00008890 File Offset: 0x00006A90
		private QueryNode DetermineParentNode(EndPathToken segmentToken, BindingState state)
		{
			ExceptionUtils.CheckArgumentNotNull<EndPathToken>(segmentToken, "segmentToken");
			ExceptionUtils.CheckArgumentNotNull<BindingState>(state, "state");
			if (segmentToken.NextToken != null)
			{
				return this.bind(segmentToken.NextToken);
			}
			RangeVariable implicitRangeVariable = state.ImplicitRangeVariable;
			return NodeFactory.CreateRangeVariableReferenceNode(implicitRangeVariable);
		}

		/// <summary>
		/// Method to bind the value of a key.
		/// TODO : Make it of return type SingleValueQueryNode.
		/// </summary>
		// Token: 0x04000089 RID: 137
		private readonly MetadataBinder.QueryTokenVisitor bind;

		/// <summary>
		/// The function call binder to use to bind this end path to a function if necessary.
		/// </summary>
		// Token: 0x0400008A RID: 138
		private readonly FunctionCallBinder functionCallBinder;
	}
}
