using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Query node representing a collection navigation property.
	/// </summary>
	// Token: 0x02000079 RID: 121
	public sealed class CollectionNavigationNode : EntityCollectionNode
	{
		/// <summary>
		/// Creates a CollectionNavigationNode.
		/// </summary>
		/// <param name="navigationProperty">The navigation property that defines the collection node.</param>
		/// <param name="source">The parent of this collection navigation node.</param>
		/// <returns>The collection node.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input source or navigation property is null.</exception>
		/// <exception cref="T:System.ArgumentException">Throws if the input navigation doesn't target a collection.</exception>
		// Token: 0x060002DB RID: 731 RVA: 0x0000ACA6 File Offset: 0x00008EA6
		public CollectionNavigationNode(IEdmNavigationProperty navigationProperty, SingleEntityNode source)
			: this(navigationProperty)
		{
			ExceptionUtils.CheckArgumentNotNull<SingleEntityNode>(source, "source");
			this.source = source;
			this.entitySet = ((source.EntitySet != null) ? source.EntitySet.FindNavigationTarget(navigationProperty) : null);
		}

		/// <summary>
		/// Creates a CollectionNavigationNode.
		/// </summary>
		/// <param name="navigationProperty">The navigation property that defines the collection node.</param>
		/// <param name="sourceSet">The source entity set.</param>
		/// <returns>The collection node.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input navigation property is null.</exception>
		/// <exception cref="T:System.ArgumentException">Throws if the input navigation doesn't target a collection.</exception>
		// Token: 0x060002DC RID: 732 RVA: 0x0000ACDE File Offset: 0x00008EDE
		public CollectionNavigationNode(IEdmNavigationProperty navigationProperty, IEdmEntitySet sourceSet)
			: this(navigationProperty)
		{
			this.entitySet = ((sourceSet != null) ? sourceSet.FindNavigationTarget(navigationProperty) : null);
		}

		/// <summary>
		/// Creates a CollectionNavigationNode.
		/// </summary>
		/// <param name="navigationProperty">The navigation property that defines the collection node.</param>
		/// <returns>The collection node.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input navigation property is null.</exception>
		/// <exception cref="T:System.ArgumentException">Throws if the input navigation doesn't target a collection.</exception>
		// Token: 0x060002DD RID: 733 RVA: 0x0000ACFC File Offset: 0x00008EFC
		private CollectionNavigationNode(IEdmNavigationProperty navigationProperty)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmNavigationProperty>(navigationProperty, "navigationProperty");
			if (navigationProperty.TargetMultiplicityTemporary() != EdmMultiplicity.Many)
			{
				throw new ArgumentException(Strings.Nodes_CollectionNavigationNode_MustHaveManyMultiplicity);
			}
			this.navigationProperty = navigationProperty;
			this.collectionTypeReference = navigationProperty.Type.AsCollection();
			this.edmEntityTypeReference = this.collectionTypeReference.ElementType().AsEntityOrNull();
		}

		/// <summary>
		/// Gets the parent node of this Collection Navigation Node.
		/// </summary>
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060002DE RID: 734 RVA: 0x0000AD5C File Offset: 0x00008F5C
		public SingleValueNode Source
		{
			get
			{
				return this.source;
			}
		}

		/// <summary>
		/// Gets the target multiplicity.
		/// </summary>
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060002DF RID: 735 RVA: 0x0000AD64 File Offset: 0x00008F64
		public EdmMultiplicity TargetMultiplicity
		{
			get
			{
				return this.navigationProperty.TargetMultiplicityTemporary();
			}
		}

		/// <summary>
		/// Gets the Navigation Property that defines this collection Node.
		/// </summary>
		/// <value> The navigation property that defines this collection node. </value>
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x0000AD71 File Offset: 0x00008F71
		public IEdmNavigationProperty NavigationProperty
		{
			get
			{
				return this.navigationProperty;
			}
		}

		/// <summary>
		/// Gets a reference to the resource type a single entity in the collection.
		/// </summary>
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x0000AD79 File Offset: 0x00008F79
		public override IEdmTypeReference ItemType
		{
			get
			{
				return this.edmEntityTypeReference;
			}
		}

		/// <summary>
		/// The type of the collection represented by this node.
		/// </summary>
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x0000AD81 File Offset: 0x00008F81
		public override IEdmCollectionTypeReference CollectionType
		{
			get
			{
				return this.collectionTypeReference;
			}
		}

		/// <summary>
		/// Gets the resouce type of a single entity from the collection.
		/// </summary>
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x0000AD89 File Offset: 0x00008F89
		public override IEdmEntityTypeReference EntityItemType
		{
			get
			{
				return this.edmEntityTypeReference;
			}
		}

		/// <summary>
		/// Gets the entity set containing this collection.
		/// </summary>
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x0000AD91 File Offset: 0x00008F91
		public override IEdmEntitySet EntitySet
		{
			get
			{
				return this.entitySet;
			}
		}

		/// <summary>
		/// Gets the kind of this node.
		/// </summary>
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x0000AD99 File Offset: 0x00008F99
		internal override InternalQueryNodeKind InternalKind
		{
			get
			{
				return InternalQueryNodeKind.CollectionNavigationNode;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNodeVisitor`1" /> that walks a tree of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNode" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input visitor is null.</exception>
		// Token: 0x060002E6 RID: 742 RVA: 0x0000AD9D File Offset: 0x00008F9D
		public override T Accept<T>(QueryNodeVisitor<T> visitor)
		{
			ExceptionUtils.CheckArgumentNotNull<QueryNodeVisitor<T>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		/// <summary>
		/// The navigation property of the single entity this node represents.
		/// </summary>
		// Token: 0x040000CB RID: 203
		private readonly IEdmNavigationProperty navigationProperty;

		/// <summary>
		/// The resouce type of a single entity item from the collection represented by this node.
		/// </summary>
		// Token: 0x040000CC RID: 204
		private readonly IEdmEntityTypeReference edmEntityTypeReference;

		/// <summary>
		/// The type of the collection represented by this node.
		/// </summary>
		// Token: 0x040000CD RID: 205
		private readonly IEdmCollectionTypeReference collectionTypeReference;

		/// <summary>
		/// The parent node.
		/// </summary>
		// Token: 0x040000CE RID: 206
		private readonly SingleValueNode source;

		/// <summary>
		/// The EntitySet from which the collection of entities comes from.
		/// </summary>
		// Token: 0x040000CF RID: 207
		private readonly IEdmEntitySet entitySet;
	}
}
