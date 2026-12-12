using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Lexical token representing a segment in a path.
	/// </summary>
	// Token: 0x02000093 RID: 147
	internal abstract class PathSegmentToken : ODataAnnotatable
	{
		/// <summary>
		/// build this segment token using the next token
		/// </summary>
		/// <param name="nextToken">the next token in the path</param>
		// Token: 0x06000377 RID: 887 RVA: 0x0000BA90 File Offset: 0x00009C90
		protected PathSegmentToken(PathSegmentToken nextToken)
		{
			this.nextToken = nextToken;
		}

		/// <summary>
		/// Get the NextToken in the path
		/// </summary>
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000378 RID: 888 RVA: 0x0000BA9F File Offset: 0x00009C9F
		public PathSegmentToken NextToken
		{
			get
			{
				return this.nextToken;
			}
		}

		/// <summary>
		/// The name of the property to access.
		/// </summary>
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000379 RID: 889
		public abstract string Identifier { get; }

		/// <summary>
		/// Is this token namespace or container qualified.
		/// </summary>
		/// <returns>true if this token is namespace or container qualified.</returns>
		// Token: 0x0600037A RID: 890
		public abstract bool IsNamespaceOrContainerQualified();

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.IPathSegmentTokenVisitor`1" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.PathSegmentToken" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		// Token: 0x0600037B RID: 891
		public abstract T Accept<T>(IPathSegmentTokenVisitor<T> visitor);

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.IPathSegmentTokenVisitor" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.PathSegmentToken" />s.
		/// </summary>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		// Token: 0x0600037C RID: 892
		public abstract void Accept(IPathSegmentTokenVisitor visitor);

		/// <summary>
		/// internal setter for the next token.
		/// </summary>
		/// <param name="nextTokenIn">the next token to set.</param>
		// Token: 0x0600037D RID: 893 RVA: 0x0000BAA7 File Offset: 0x00009CA7
		internal void SetNextToken(PathSegmentToken nextTokenIn)
		{
			this.nextToken = nextTokenIn;
		}

		/// <summary>
		/// the next token in the path
		/// </summary>
		// Token: 0x04000107 RID: 263
		private PathSegmentToken nextToken;
	}
}
