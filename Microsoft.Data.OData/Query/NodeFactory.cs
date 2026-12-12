using System;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Query.SemanticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Factory class to build IParameterQueryNodes.
	/// </summary>
	// Token: 0x02000043 RID: 67
	internal static class NodeFactory
	{
		/// <summary>
		/// Creates a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.RangeVariable" /> for an implicit parameter ($it) from an <see cref="T:Microsoft.Data.OData.Query.SemanticAst.ODataPath" />.
		/// </summary>
		/// <param name="path"><see cref="T:Microsoft.Data.OData.Query.SemanticAst.ODataPath" /> that the range variable is iterating over.</param>
		/// <returns>A new <see cref="T:Microsoft.Data.OData.Query.SemanticAst.RangeVariable" />.</returns>
		// Token: 0x060001A5 RID: 421 RVA: 0x000074E8 File Offset: 0x000056E8
		internal static RangeVariable CreateImplicitRangeVariable(ODataPath path)
		{
			ExceptionUtils.CheckArgumentNotNull<ODataPath>(path, "path");
			IEdmTypeReference edmTypeReference = path.EdmType();
			if (edmTypeReference == null)
			{
				return null;
			}
			if (edmTypeReference.IsCollection())
			{
				edmTypeReference = edmTypeReference.AsCollection().ElementType();
			}
			if (edmTypeReference.IsEntity())
			{
				IEdmEntityTypeReference edmEntityTypeReference = edmTypeReference as IEdmEntityTypeReference;
				return new EntityRangeVariable("$it", edmEntityTypeReference, path.EntitySet());
			}
			return new NonentityRangeVariable("$it", edmTypeReference, null);
		}

		/// <summary>
		/// Creates a ParameterQueryNode for an implicit parameter ($it).
		/// </summary>
		/// <param name="elementType">Element type the parameter represents.</param>
		/// <param name="entitySet">Entity Set. May be null and must be null for non entities.</param>
		/// <returns>A new IParameterNode.</returns>
		// Token: 0x060001A6 RID: 422 RVA: 0x0000754D File Offset: 0x0000574D
		internal static RangeVariable CreateImplicitRangeVariable(IEdmTypeReference elementType, IEdmEntitySet entitySet)
		{
			if (elementType.IsEntity())
			{
				return new EntityRangeVariable("$it", elementType as IEdmEntityTypeReference, entitySet);
			}
			return new NonentityRangeVariable("$it", elementType, null);
		}

		/// <summary>
		/// Creates a RangeVariableReferenceNode for a given range variable
		/// </summary>
		/// <param name="rangeVariable">Name of the rangeVariable.</param>
		/// <returns>A new SingleValueNode (either an Entity or NonEntity RangeVariableReferenceNode.</returns>
		// Token: 0x060001A7 RID: 423 RVA: 0x00007578 File Offset: 0x00005778
		internal static SingleValueNode CreateRangeVariableReferenceNode(RangeVariable rangeVariable)
		{
			if (rangeVariable.Kind == 1)
			{
				return new NonentityRangeVariableReferenceNode(rangeVariable.Name, (NonentityRangeVariable)rangeVariable);
			}
			EntityRangeVariable entityRangeVariable = (EntityRangeVariable)rangeVariable;
			return new EntityRangeVariableReferenceNode(entityRangeVariable.Name, entityRangeVariable);
		}

		/// <summary>
		/// Creates a ParameterQueryNode for an explicit parameter.
		/// </summary>
		/// <param name="parameter">Name of the parameter.</param>
		/// <param name="nodeToIterateOver">CollectionNode that the parameter is iterating over.</param>
		/// <returns>A new RangeVariable.</returns>
		// Token: 0x060001A8 RID: 424 RVA: 0x000075B4 File Offset: 0x000057B4
		internal static RangeVariable CreateParameterNode(string parameter, CollectionNode nodeToIterateOver)
		{
			IEdmTypeReference itemType = nodeToIterateOver.ItemType;
			if (itemType.IsEntity())
			{
				EntityCollectionNode entityCollectionNode = nodeToIterateOver as EntityCollectionNode;
				return new EntityRangeVariable(parameter, itemType as IEdmEntityTypeReference, entityCollectionNode);
			}
			return new NonentityRangeVariable(parameter, itemType, null);
		}

		/// <summary>
		/// Creates an AnyNode or an AllNode from the given 
		/// </summary>
		/// <param name="state">State of binding.</param>
		/// <param name="parent">Parent node to the lambda.</param>
		/// <param name="lambdaExpression">Bound Lambda expression.</param>
		/// <param name="newRangeVariable">The new range variable being added by this lambda node.</param>
		/// <param name="queryTokenKind">Token kind.</param>
		/// <returns>A new LambdaNode bound to metadata.</returns>
		// Token: 0x060001A9 RID: 425 RVA: 0x000075F0 File Offset: 0x000057F0
		internal static LambdaNode CreateLambdaNode(BindingState state, CollectionNode parent, SingleValueNode lambdaExpression, RangeVariable newRangeVariable, QueryTokenKind queryTokenKind)
		{
			LambdaNode lambdaNode;
			if (queryTokenKind == QueryTokenKind.Any)
			{
				lambdaNode = new AnyNode(new Collection<RangeVariable>(state.RangeVariables.ToList<RangeVariable>()), newRangeVariable)
				{
					Body = lambdaExpression,
					Source = parent
				};
			}
			else
			{
				lambdaNode = new AllNode(new Collection<RangeVariable>(state.RangeVariables.ToList<RangeVariable>()), newRangeVariable)
				{
					Body = lambdaExpression,
					Source = parent
				};
			}
			return lambdaNode;
		}
	}
}
