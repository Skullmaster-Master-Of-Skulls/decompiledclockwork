using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Node to represent a range variable in an Any or All clause that referrs to an entity.
	/// </summary>
	// Token: 0x02000080 RID: 128
	public sealed class EntityRangeVariableReferenceNode : SingleEntityNode
	{
		/// <summary>
		/// Creates an <see cref="T:Microsoft.Data.OData.Query.SemanticAst.EntityRangeVariableReferenceNode" />.
		/// </summary>
		/// <param name="name"> The name of the associated range variable (null if none)</param>
		/// <param name="rangeVariable">The actual range variable on the bind stack that this refers to</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input name or rangeVariable is null.</exception>
		// Token: 0x06000303 RID: 771 RVA: 0x0000AF3C File Offset: 0x0000913C
		public EntityRangeVariableReferenceNode(string name, EntityRangeVariable rangeVariable)
		{
			ExceptionUtils.CheckArgumentNotNull<string>(name, "name");
			ExceptionUtils.CheckArgumentNotNull<EntityRangeVariable>(rangeVariable, "rangeVariable");
			this.name = name;
			this.entitySet = rangeVariable.EntitySet;
			this.entityTypeReference = rangeVariable.EntityTypeReference;
			this.rangeVariable = rangeVariable;
		}

		/// <summary>
		/// Gets the name of the associated rangevariable (null if none)
		/// </summary>
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000304 RID: 772 RVA: 0x0000AF8B File Offset: 0x0000918B
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>
		/// Gets the entity type of the associated range variable.
		/// </summary>
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0000AF93 File Offset: 0x00009193
		public override IEdmTypeReference TypeReference
		{
			get
			{
				return this.entityTypeReference;
			}
		}

		/// <summary>
		/// Gets the entity type of the associated range variable.
		/// </summary>
		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000306 RID: 774 RVA: 0x0000AF9B File Offset: 0x0000919B
		public override IEdmEntityTypeReference EntityTypeReference
		{
			get
			{
				return this.entityTypeReference;
			}
		}

		/// <summary>
		/// Gets a reference to the range variable that this node represents.
		/// </summary>
		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0000AFA3 File Offset: 0x000091A3
		public EntityRangeVariable RangeVariable
		{
			get
			{
				return this.rangeVariable;
			}
		}

		/// <summary>
		/// Gets the entity set containing the collection that this range variable iterates over.
		/// </summary>
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000308 RID: 776 RVA: 0x0000AFAB File Offset: 0x000091AB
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
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0000AFB3 File Offset: 0x000091B3
		internal override InternalQueryNodeKind InternalKind
		{
			get
			{
				return InternalQueryNodeKind.EntityRangeVariableReference;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNodeVisitor`1" /> that walks a tree of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNode" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input visitor is null.</exception>
		// Token: 0x0600030A RID: 778 RVA: 0x0000AFB7 File Offset: 0x000091B7
		public override T Accept<T>(QueryNodeVisitor<T> visitor)
		{
			ExceptionUtils.CheckArgumentNotNull<QueryNodeVisitor<T>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		/// <summary>
		///  The name of the associated range variable (null if none)
		/// </summary>
		// Token: 0x040000DA RID: 218
		private readonly string name;

		/// <summary>
		/// The entity type of the associated range variable.
		/// </summary>
		// Token: 0x040000DB RID: 219
		private readonly IEdmEntityTypeReference entityTypeReference;

		/// <summary>
		/// The range variable that the node represents.
		/// </summary>
		// Token: 0x040000DC RID: 220
		private readonly EntityRangeVariable rangeVariable;

		/// <summary>
		/// The entity set containing the collection that this range variable iterates over.
		/// </summary>
		// Token: 0x040000DD RID: 221
		private readonly IEdmEntitySet entitySet;
	}
}
