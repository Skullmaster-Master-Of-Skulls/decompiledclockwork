using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Query.SemanticAst;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Node representing a function call which returns a single entity.
	/// </summary>
	// Token: 0x02000085 RID: 133
	public sealed class SingleEntityFunctionCallNode : SingleEntityNode
	{
		/// <summary>
		/// Create a SingleEntityFunctionCallNode
		/// </summary>
		/// <param name="name">The name of the function to call</param>
		/// <param name="arguments">List of arguments provided to the function. Can be null.</param>
		/// <param name="entityTypeReference">The return type of this function.</param>
		/// <param name="entitySet">The EntitySet containing the single entity that this function returns.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input name, returnedEntityTypeReference, or entitySet is null.</exception>
		// Token: 0x06000324 RID: 804 RVA: 0x0000B3B3 File Offset: 0x000095B3
		public SingleEntityFunctionCallNode(string name, IEnumerable<QueryNode> arguments, IEdmEntityTypeReference entityTypeReference, IEdmEntitySet entitySet)
			: this(name, null, arguments, entityTypeReference, entitySet, null)
		{
		}

		/// <summary>
		/// Create a SingleEntityFunctionCallNode
		/// </summary>
		/// <param name="name">The name of the function to call</param>
		/// <param name="functionImports">the list of function imports this node represents.</param>
		/// <param name="arguments">List of arguments provided to the function. Can be null.</param>
		/// <param name="entityTypeReference">The return type of this function.</param>
		/// <param name="entitySet">The EntitySet containing the single entity that this function returns.</param>
		/// <param name="source">The semantically bound parent of this function.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input name, returnedEntityTypeReference, or entitySet is null.</exception>
		// Token: 0x06000325 RID: 805 RVA: 0x0000B3C4 File Offset: 0x000095C4
		public SingleEntityFunctionCallNode(string name, IEnumerable<IEdmFunctionImport> functionImports, IEnumerable<QueryNode> arguments, IEdmEntityTypeReference entityTypeReference, IEdmEntitySet entitySet, QueryNode source)
		{
			ExceptionUtils.CheckArgumentNotNull<string>(name, "name");
			ExceptionUtils.CheckArgumentNotNull<IEdmEntityTypeReference>(entityTypeReference, "typeReference");
			this.name = name;
			this.functionImports = new ReadOnlyCollection<IEdmFunctionImport>((functionImports != null) ? functionImports.ToList<IEdmFunctionImport>() : new List<IEdmFunctionImport>());
			this.arguments = arguments;
			this.entityTypeReference = entityTypeReference;
			this.entitySet = entitySet;
			this.source = source;
		}

		/// <summary>
		/// Gets the name of the function to call
		/// </summary>
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000326 RID: 806 RVA: 0x0000B42F File Offset: 0x0000962F
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>
		/// Gets the list of function imports that this node represents
		/// </summary>
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000327 RID: 807 RVA: 0x0000B437 File Offset: 0x00009637
		public IEnumerable<IEdmFunctionImport> FunctionImports
		{
			get
			{
				return this.functionImports;
			}
		}

		/// <summary>
		/// Gets the list of arguments provided to the function.
		/// </summary>
		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000328 RID: 808 RVA: 0x0000B43F File Offset: 0x0000963F
		public IEnumerable<QueryNode> Arguments
		{
			get
			{
				return this.arguments;
			}
		}

		/// <summary>
		/// Gets the return type of this function.
		/// </summary>
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000329 RID: 809 RVA: 0x0000B447 File Offset: 0x00009647
		public override IEdmTypeReference TypeReference
		{
			get
			{
				return this.entityTypeReference;
			}
		}

		/// <summary>
		/// Gets the EntitySet containing the single entity that this function returns.
		/// </summary>
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600032A RID: 810 RVA: 0x0000B44F File Offset: 0x0000964F
		public override IEdmEntitySet EntitySet
		{
			get
			{
				return this.entitySet;
			}
		}

		/// <summary>
		/// Gets the return type of this function.
		/// </summary>
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600032B RID: 811 RVA: 0x0000B457 File Offset: 0x00009657
		public override IEdmEntityTypeReference EntityTypeReference
		{
			get
			{
				return this.entityTypeReference;
			}
		}

		/// <summary>
		/// Gets the semantically bound parent of this function.
		/// </summary>
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x0600032C RID: 812 RVA: 0x0000B45F File Offset: 0x0000965F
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
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600032D RID: 813 RVA: 0x0000B467 File Offset: 0x00009667
		internal override InternalQueryNodeKind InternalKind
		{
			get
			{
				return InternalQueryNodeKind.SingleEntityFunctionCall;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNodeVisitor`1" /> that walks a tree of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNode" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input visitor is null.</exception>
		// Token: 0x0600032E RID: 814 RVA: 0x0000B46B File Offset: 0x0000966B
		public override T Accept<T>(QueryNodeVisitor<T> visitor)
		{
			ExceptionUtils.CheckArgumentNotNull<QueryNodeVisitor<T>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		/// <summary>
		/// the name of this function 
		/// </summary>
		// Token: 0x040000EC RID: 236
		private readonly string name;

		/// <summary>
		/// the list of funcitonImports represented by this node.
		/// </summary>
		// Token: 0x040000ED RID: 237
		private readonly ReadOnlyCollection<IEdmFunctionImport> functionImports;

		/// <summary>
		/// List of arguments provided to the function.
		/// </summary>
		// Token: 0x040000EE RID: 238
		private readonly IEnumerable<QueryNode> arguments;

		/// <summary>
		/// The return type of this function.
		/// </summary>
		// Token: 0x040000EF RID: 239
		private readonly IEdmEntityTypeReference entityTypeReference;

		/// <summary>
		/// The EntitySet containing the single entity that this function returns.
		/// </summary>
		// Token: 0x040000F0 RID: 240
		private readonly IEdmEntitySet entitySet;

		/// <summary>
		/// The semantically bound parent of this function.
		/// </summary>
		// Token: 0x040000F1 RID: 241
		private readonly QueryNode source;
	}
}
