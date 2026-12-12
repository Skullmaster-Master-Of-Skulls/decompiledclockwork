using System;
using System.Collections.Generic;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;
using Microsoft.Data.OData.Query.SemanticAst;
using Microsoft.Data.OData.Query.SyntacticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Class responsible for binding a InnerPathToken into:
	/// 1. SingleNavigationNode
	/// 2. CollectionNavigationNode
	/// 3. SinglePropertyAccessNode (complex)
	/// 4. CollectionPropertyAccessNode (primitive | complex)
	/// 5. KeyLookupNode
	/// 6. SingleValueFunctionCallNode
	/// 7. SingleEntityFunctionCallNode
	/// </summary>
	/// <remarks>TODO The binder does support key lookup on collection navigation properties, however at this time
	/// the synctactic parser does not set things up correctly to allow end-to-end scenarios to work.</remarks>
	// Token: 0x02000042 RID: 66
	internal sealed class InnerPathTokenBinder
	{
		/// <summary>
		/// Constructs a InnerPathTokenBinder.
		/// </summary>
		/// <param name="bindMethod">Bind method to use for binding a parent node, if needed.</param>
		// Token: 0x0600019F RID: 415 RVA: 0x000072A8 File Offset: 0x000054A8
		internal InnerPathTokenBinder(MetadataBinder.QueryTokenVisitor bindMethod)
		{
			this.bindMethod = bindMethod;
		}

		/// <summary>
		/// Ensures that the parent node is of entity type, throwing if it is not.
		/// </summary>
		/// <param name="parent">Parent node to a navigation property.</param>
		/// <returns>The given parent node as a SingleEntityNode.</returns>
		// Token: 0x060001A0 RID: 416 RVA: 0x000072B8 File Offset: 0x000054B8
		internal static SingleEntityNode EnsureParentIsEntityForNavProp(SingleValueNode parent)
		{
			ExceptionUtils.CheckArgumentNotNull<SingleValueNode>(parent, "parent");
			SingleEntityNode singleEntityNode = parent as SingleEntityNode;
			if (singleEntityNode == null)
			{
				throw new ODataException(Strings.MetadataBinder_NavigationPropertyNotFollowingSingleEntityType);
			}
			return singleEntityNode;
		}

		/// <summary>
		/// Given a property name, if the associated type reference is strucutred, then this returns  
		/// the property of the structured type. Otherwise, it returns null.
		/// </summary>
		/// <param name="parentReference">The parent type to be used to find binding options.</param>
		/// <param name="propertyName">The string designated the property name to be bound.</param>
		/// <returns>The property associated with string and parent type.</returns>
		// Token: 0x060001A1 RID: 417 RVA: 0x000072E8 File Offset: 0x000054E8
		internal static IEdmProperty BindProperty(IEdmTypeReference parentReference, string propertyName)
		{
			IEdmStructuredTypeReference edmStructuredTypeReference = ((parentReference == null) ? null : parentReference.AsStructuredOrNull());
			if (edmStructuredTypeReference != null)
			{
				return edmStructuredTypeReference.FindProperty(propertyName);
			}
			return null;
		}

		/// <summary>
		/// Builds an appropriate navigation query node (collection or single) for the given property and parent node.
		/// </summary>
		/// <param name="property">Navigation property.</param>
		/// <param name="parent">Parent Node.</param>
		/// <param name="namedValues">Named values (key values) that were included in the node we are binding, if any.</param>
		/// <param name="state">State of binding.</param>
		/// <param name="keyBinder">Object to perform binding on any key values that are present.</param>
		/// <returns>A new CollectionNavigationNode or SingleNavigationNode to capture the navigation propety access.</returns>
		// Token: 0x060001A2 RID: 418 RVA: 0x00007310 File Offset: 0x00005510
		internal static QueryNode GetNavigationNode(IEdmNavigationProperty property, SingleEntityNode parent, IEnumerable<NamedValue> namedValues, BindingState state, KeyBinder keyBinder)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmNavigationProperty>(property, "property");
			ExceptionUtils.CheckArgumentNotNull<SingleEntityNode>(parent, "parent");
			ExceptionUtils.CheckArgumentNotNull<BindingState>(state, "state");
			ExceptionUtils.CheckArgumentNotNull<KeyBinder>(keyBinder, "keyBinder");
			if (property.TargetMultiplicityTemporary() != EdmMultiplicity.Many)
			{
				return new SingleNavigationNode(property, parent);
			}
			CollectionNavigationNode collectionNavigationNode = new CollectionNavigationNode(property, parent);
			if (namedValues != null)
			{
				return keyBinder.BindKeyValues(collectionNavigationNode, namedValues);
			}
			return collectionNavigationNode;
		}

		/// <summary>
		/// Binds a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.InnerPathToken" />.
		/// This includes more than just navigations - it includes complex property access and primitive collections.
		/// </summary>
		/// <param name="segmentToken">The segment token to bind.</param>
		/// <param name="state">The state of binding.</param>
		/// <returns>The bound node.</returns>
		// Token: 0x060001A3 RID: 419 RVA: 0x00007374 File Offset: 0x00005574
		internal QueryNode BindInnerPathSegment(InnerPathToken segmentToken, BindingState state)
		{
			FunctionCallBinder functionCallBinder = new FunctionCallBinder(this.bindMethod);
			QueryNode queryNode = this.DetermineParentNode(segmentToken, state);
			SingleValueNode singleValueNode = queryNode as SingleValueNode;
			if (singleValueNode == null)
			{
				QueryNode queryNode2;
				if (functionCallBinder.TryBindInnerPathAsFunctionCall(segmentToken, queryNode, state, out queryNode2))
				{
					return queryNode2;
				}
				throw new ODataException(Strings.MetadataBinder_PropertyAccessSourceNotSingleValue(segmentToken.Identifier));
			}
			else
			{
				IEdmProperty edmProperty = InnerPathTokenBinder.BindProperty(singleValueNode.TypeReference, segmentToken.Identifier);
				if (edmProperty == null)
				{
					QueryNode queryNode3;
					if (functionCallBinder.TryBindInnerPathAsFunctionCall(segmentToken, queryNode, state, out queryNode3))
					{
						return queryNode3;
					}
					if (singleValueNode.TypeReference != null && !singleValueNode.TypeReference.Definition.IsOpenType())
					{
						throw new ODataException(Strings.MetadataBinder_PropertyNotDeclared(queryNode.GetEdmTypeReference().ODataFullName(), segmentToken.Identifier));
					}
					return new SingleValueOpenPropertyAccessNode(singleValueNode, segmentToken.Identifier);
				}
				else
				{
					if (edmProperty.Type.IsODataComplexTypeKind())
					{
						return new SingleValuePropertyAccessNode(singleValueNode, edmProperty);
					}
					if (edmProperty.Type.IsNonEntityCollectionType())
					{
						return new CollectionPropertyAccessNode(singleValueNode, edmProperty);
					}
					IEdmNavigationProperty edmNavigationProperty = edmProperty as IEdmNavigationProperty;
					if (edmNavigationProperty == null)
					{
						throw new ODataException(Strings.MetadataBinder_IllegalSegmentType(edmProperty.Name));
					}
					SingleEntityNode singleEntityNode = InnerPathTokenBinder.EnsureParentIsEntityForNavProp(singleValueNode);
					return InnerPathTokenBinder.GetNavigationNode(edmNavigationProperty, singleEntityNode, segmentToken.NamedValues, state, new KeyBinder(this.bindMethod));
				}
			}
		}

		/// <summary>
		/// Determines the parent node. If the token has a parent, that token is bound. If not, then we 
		/// use the implicit parameter from the BindingState as the parent node.
		/// </summary>
		/// <param name="segmentToken">Token to determine the parent node for.</param>
		/// <param name="state">Current state of binding.</param>
		/// <returns>A SingleValueQueryNode that is the parent node of the <paramref name="segmentToken" />.</returns>
		// Token: 0x060001A4 RID: 420 RVA: 0x0000749C File Offset: 0x0000569C
		private QueryNode DetermineParentNode(InnerPathToken segmentToken, BindingState state)
		{
			ExceptionUtils.CheckArgumentNotNull<InnerPathToken>(segmentToken, "segmentToken");
			ExceptionUtils.CheckArgumentNotNull<BindingState>(state, "state");
			if (segmentToken.NextToken != null)
			{
				return this.bindMethod(segmentToken.NextToken);
			}
			RangeVariable implicitRangeVariable = state.ImplicitRangeVariable;
			return NodeFactory.CreateRangeVariableReferenceNode(implicitRangeVariable);
		}

		/// <summary>
		/// Bind method to use for binding a parent node, if needed.
		/// </summary>
		// Token: 0x04000073 RID: 115
		private readonly MetadataBinder.QueryTokenVisitor bindMethod;
	}
}
