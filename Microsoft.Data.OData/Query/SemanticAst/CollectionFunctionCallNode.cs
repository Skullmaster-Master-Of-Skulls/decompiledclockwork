using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Node to represent a function call that returns a Collection
	/// </summary>
	// Token: 0x0200001E RID: 30
	public sealed class CollectionFunctionCallNode : CollectionNode
	{
		/// <summary>
		/// Creates a CollectionFunctionCallNode to represent a function call that returns a collection
		/// </summary>
		/// <param name="name">The name of this function.</param>
		/// <param name="functionImports">the list of function imports that this node should represent.</param>
		/// <param name="parameters">the list of already bound parameters to this function</param>
		/// <param name="returnedCollectionType">the type of the collection returned by this function.</param>
		/// <param name="source">The parent of this CollectionFunctionCallNode.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the provided name is null.</exception>
		/// <exception cref="T:System.ArgumentNullException">Throws if the provided collection type reference is null.</exception>
		/// <exception cref="T:System.ArgumentException">Throws if the element type of the provided collection type reference is not a primitive or complex type.</exception>
		// Token: 0x060000B2 RID: 178 RVA: 0x00003F2C File Offset: 0x0000212C
		public CollectionFunctionCallNode(string name, IEnumerable<IEdmFunctionImport> functionImports, IEnumerable<QueryNode> parameters, IEdmCollectionTypeReference returnedCollectionType, QueryNode source)
		{
			ExceptionUtils.CheckArgumentNotNull<string>(name, "name");
			ExceptionUtils.CheckArgumentNotNull<IEdmCollectionTypeReference>(returnedCollectionType, "returnedCollectionType");
			this.name = name;
			this.functionImports = new ReadOnlyCollection<IEdmFunctionImport>((functionImports == null) ? new List<IEdmFunctionImport>() : functionImports.ToList<IEdmFunctionImport>());
			this.parameters = new ReadOnlyCollection<QueryNode>((parameters == null) ? new List<QueryNode>() : parameters.ToList<QueryNode>());
			this.returnedCollectionType = returnedCollectionType;
			this.itemType = returnedCollectionType.ElementType();
			if (!this.itemType.IsPrimitive() && !this.itemType.IsComplex())
			{
				throw new ArgumentException(Strings.Nodes_CollectionFunctionCallNode_ItemTypeMustBePrimitiveOrComplex);
			}
			this.source = source;
		}

		/// <summary>
		/// Gets the name of this function.
		/// </summary>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00003FD5 File Offset: 0x000021D5
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>
		/// Gets the list of function imports represeted by this node
		/// </summary>
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00003FDD File Offset: 0x000021DD
		public IEnumerable<IEdmFunctionImport> FunctionImports
		{
			get
			{
				return this.functionImports;
			}
		}

		/// <summary>
		/// Gets the list of parameters to this function
		/// </summary>
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00003FE5 File Offset: 0x000021E5
		public IEnumerable<QueryNode> Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		/// <summary>
		/// Gets the individual item type returned by this function
		/// </summary>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00003FED File Offset: 0x000021ED
		public override IEdmTypeReference ItemType
		{
			get
			{
				return this.itemType;
			}
		}

		/// <summary>
		/// The type of the collection represented by this node.
		/// </summary>
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00003FF5 File Offset: 0x000021F5
		public override IEdmCollectionTypeReference CollectionType
		{
			get
			{
				return this.returnedCollectionType;
			}
		}

		/// <summary>
		/// Gets the semantically bound parent node of this CollectionFunctionCallNode.
		/// </summary>
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00003FFD File Offset: 0x000021FD
		public QueryNode Source
		{
			get
			{
				return this.source;
			}
		}

		/// <summary>
		/// Gets the kind of this node.
		/// </summary>
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00004005 File Offset: 0x00002205
		internal override InternalQueryNodeKind InternalKind
		{
			get
			{
				return InternalQueryNodeKind.CollectionFunctionCall;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNodeVisitor`1" /> that walks a tree of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNode" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input visitor is null.</exception>
		// Token: 0x060000BA RID: 186 RVA: 0x00004009 File Offset: 0x00002209
		public override T Accept<T>(QueryNodeVisitor<T> visitor)
		{
			ExceptionUtils.CheckArgumentNotNull<QueryNodeVisitor<T>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		/// <summary>
		/// the name of this function
		/// </summary>
		// Token: 0x04000047 RID: 71
		private readonly string name;

		/// <summary>
		/// the list of function imports
		/// </summary>
		// Token: 0x04000048 RID: 72
		private readonly ReadOnlyCollection<IEdmFunctionImport> functionImports;

		/// <summary>
		/// the list of parameters provided to this function
		/// </summary>
		// Token: 0x04000049 RID: 73
		private readonly ReadOnlyCollection<QueryNode> parameters;

		/// <summary>
		/// the individual item type returned by this function
		/// </summary>
		// Token: 0x0400004A RID: 74
		private readonly IEdmTypeReference itemType;

		/// <summary>
		/// the collection type returned by this function
		/// </summary>
		// Token: 0x0400004B RID: 75
		private readonly IEdmCollectionTypeReference returnedCollectionType;

		/// <summary>
		/// The semantically bound parent of this function.
		/// </summary>
		// Token: 0x0400004C RID: 76
		private readonly QueryNode source;
	}
}
