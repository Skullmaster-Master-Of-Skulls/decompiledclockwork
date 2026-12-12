using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Node to represent a function call that returns a collection of entities.
	/// </summary>
	// Token: 0x02000046 RID: 70
	public sealed class EntityCollectionFunctionCallNode : EntityCollectionNode
	{
		/// <summary>
		/// Creates an EntityCollecitonFunctionCallNode to represent a function call that returns a collection of entities.
		/// </summary>
		/// <param name="name">The name of this function.</param>
		/// <param name="functionImports">the list of function imports that this node represents.</param>
		/// <param name="parameters">the list of parameters to this function</param>
		/// <param name="returnedCollectionTypeReference">the type the entity collection returned by this function. The element type must be an entity type.</param>
		/// <param name="entitySet">the set containing entities returned by this function</param>
		/// <param name="source">the semantically bound parent of this EntityCollectionFunctionCallNode.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the provided name is null.</exception>
		/// <exception cref="T:System.ArgumentNullException">Throws if the provided collection type reference is null.</exception>
		/// <exception cref="T:System.ArgumentException">Throws if the element type of the provided collection type reference is not an entity type.</exception>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input function imports is null</exception>
		// Token: 0x060001BB RID: 443 RVA: 0x000076C0 File Offset: 0x000058C0
		public EntityCollectionFunctionCallNode(string name, IEnumerable<IEdmFunctionImport> functionImports, IEnumerable<QueryNode> parameters, IEdmCollectionTypeReference returnedCollectionTypeReference, IEdmEntitySet entitySet, QueryNode source)
		{
			ExceptionUtils.CheckArgumentNotNull<string>(name, "name");
			ExceptionUtils.CheckArgumentNotNull<IEdmCollectionTypeReference>(returnedCollectionTypeReference, "returnedCollectionTypeReference");
			this.name = name;
			this.functionImports = new ReadOnlyCollection<IEdmFunctionImport>((functionImports == null) ? new List<IEdmFunctionImport>() : functionImports.ToList<IEdmFunctionImport>());
			this.parameters = new ReadOnlyCollection<QueryNode>((parameters == null) ? new List<QueryNode>() : parameters.ToList<QueryNode>());
			this.returnedCollectionTypeReference = returnedCollectionTypeReference;
			this.entitySet = entitySet;
			this.entityTypeReference = returnedCollectionTypeReference.ElementType().AsEntityOrNull();
			if (this.entityTypeReference == null)
			{
				throw new ArgumentException(Strings.Nodes_EntityCollectionFunctionCallNode_ItemTypeMustBeAnEntity);
			}
			this.source = source;
		}

		/// <summary>
		/// Gets the name of this function
		/// </summary>
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060001BC RID: 444 RVA: 0x00007764 File Offset: 0x00005964
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>
		/// Gets the list of function imports that this node represents.
		/// </summary>
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000776C File Offset: 0x0000596C
		public IEnumerable<IEdmFunctionImport> FunctionImports
		{
			get
			{
				return this.functionImports;
			}
		}

		/// <summary>
		/// Gets the list of parameters provided to this function.
		/// </summary>
		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060001BE RID: 446 RVA: 0x00007774 File Offset: 0x00005974
		public IEnumerable<QueryNode> Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		/// <summary>
		/// Gets the individual item type returned by this function.
		/// </summary>
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060001BF RID: 447 RVA: 0x0000777C File Offset: 0x0000597C
		public override IEdmTypeReference ItemType
		{
			get
			{
				return this.entityTypeReference;
			}
		}

		/// <summary>
		/// The type of the collection represented by this node.
		/// </summary>
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x00007784 File Offset: 0x00005984
		public override IEdmCollectionTypeReference CollectionType
		{
			get
			{
				return this.returnedCollectionTypeReference;
			}
		}

		/// <summary>
		/// Gets the individual entity type returned by this function.
		/// </summary>
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000778C File Offset: 0x0000598C
		public override IEdmEntityTypeReference EntityItemType
		{
			get
			{
				return this.entityTypeReference;
			}
		}

		/// <summary>
		/// Gets the entity set contaiing the entities returned by this function.
		/// </summary>
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x00007794 File Offset: 0x00005994
		public override IEdmEntitySet EntitySet
		{
			get
			{
				return this.entitySet;
			}
		}

		/// <summary>
		/// Gets the semantically bound parent of this function.
		/// </summary>
		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000779C File Offset: 0x0000599C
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
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x000077A4 File Offset: 0x000059A4
		internal override InternalQueryNodeKind InternalKind
		{
			get
			{
				return InternalQueryNodeKind.EntityCollectionFunctionCall;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNodeVisitor`1" /> that walks a tree of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNode" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input visitor is null.</exception>
		// Token: 0x060001C5 RID: 453 RVA: 0x000077A8 File Offset: 0x000059A8
		public override T Accept<T>(QueryNodeVisitor<T> visitor)
		{
			ExceptionUtils.CheckArgumentNotNull<QueryNodeVisitor<T>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		/// <summary>
		/// the name of this function.
		/// </summary>
		// Token: 0x04000074 RID: 116
		private readonly string name;

		/// <summary>
		/// list of function imports that this node represents.
		/// </summary>
		// Token: 0x04000075 RID: 117
		private readonly ReadOnlyCollection<IEdmFunctionImport> functionImports;

		/// <summary>
		/// list of parameters provided to this function
		/// </summary>
		// Token: 0x04000076 RID: 118
		private readonly ReadOnlyCollection<QueryNode> parameters;

		/// <summary>
		/// the type a single entity returned by this function
		/// </summary>
		// Token: 0x04000077 RID: 119
		private readonly IEdmEntityTypeReference entityTypeReference;

		/// <summary>
		/// the type of the collection returned by this function
		/// </summary>
		// Token: 0x04000078 RID: 120
		private readonly IEdmCollectionTypeReference returnedCollectionTypeReference;

		/// <summary>
		/// the set containing the entities returned by this function.
		/// </summary>
		// Token: 0x04000079 RID: 121
		private readonly IEdmEntitySet entitySet;

		/// <summary>
		/// The semantically bound parent of this EntityCollectionFunctionCallNode.
		/// </summary>
		// Token: 0x0400007A RID: 122
		private readonly QueryNode source;
	}
}
