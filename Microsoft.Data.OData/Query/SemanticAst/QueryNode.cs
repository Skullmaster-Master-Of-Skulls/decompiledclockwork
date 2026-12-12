using System;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// Base class for all semantic metadata bound nodes.
	/// </summary>
	// Token: 0x02000017 RID: 23
	public abstract class QueryNode : ODataAnnotatable
	{
		/// <summary>
		/// Gets the kind of this node.
		/// </summary>
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000086 RID: 134
		public abstract QueryNodeKind Kind { get; }

		/// <summary>
		/// Gets the kind of this node.
		/// </summary>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000087 RID: 135 RVA: 0x000036EB File Offset: 0x000018EB
		internal virtual InternalQueryNodeKind InternalKind
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNodeVisitor`1" /> that walks a tree of <see cref="T:Microsoft.Data.OData.Query.SemanticAst.QueryNode" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		// Token: 0x06000088 RID: 136 RVA: 0x000036F2 File Offset: 0x000018F2
		public virtual T Accept<T>(QueryNodeVisitor<T> visitor)
		{
			throw new NotImplementedException();
		}
	}
}
