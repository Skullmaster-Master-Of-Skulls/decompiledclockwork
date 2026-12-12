using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Lexical token representing a System token such as $count
	/// </summary>
	// Token: 0x02000096 RID: 150
	internal sealed class SystemToken : PathSegmentToken
	{
		/// <summary>
		/// Build a new System Token
		/// </summary>
		/// <param name="identifier">the identifier for this token.</param>
		/// <param name="nextToken">the next token in the path</param>
		// Token: 0x06000388 RID: 904 RVA: 0x0000BB24 File Offset: 0x00009D24
		public SystemToken(string identifier, PathSegmentToken nextToken)
			: base(nextToken)
		{
			ExceptionUtils.CheckArgumentNotNull<string>(identifier, "identifier");
			this.identifier = identifier;
		}

		/// <summary>
		/// Get the identifier for this token
		/// </summary>
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000389 RID: 905 RVA: 0x0000BB3F File Offset: 0x00009D3F
		public override string Identifier
		{
			get
			{
				return this.identifier;
			}
		}

		/// <summary>
		/// Is this token namespace or container qualified.
		/// </summary>
		/// <returns>always false, since this is a system token.</returns>
		// Token: 0x0600038A RID: 906 RVA: 0x0000BB47 File Offset: 0x00009D47
		public override bool IsNamespaceOrContainerQualified()
		{
			return false;
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.IPathSegmentTokenVisitor`1" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.PathSegmentToken" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		// Token: 0x0600038B RID: 907 RVA: 0x0000BB4A File Offset: 0x00009D4A
		public override T Accept<T>(IPathSegmentTokenVisitor<T> visitor)
		{
			ExceptionUtils.CheckArgumentNotNull<IPathSegmentTokenVisitor<T>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.IPathSegmentTokenVisitor" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.PathSegmentToken" />s.
		/// </summary>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		// Token: 0x0600038C RID: 908 RVA: 0x0000BB5E File Offset: 0x00009D5E
		public override void Accept(IPathSegmentTokenVisitor visitor)
		{
			ExceptionUtils.CheckArgumentNotNull<IPathSegmentTokenVisitor>(visitor, "visitor");
			visitor.Visit(this);
		}

		/// <summary>
		/// The identifier for this SystemToken
		/// </summary>
		// Token: 0x0400010A RID: 266
		private readonly string identifier;
	}
}
