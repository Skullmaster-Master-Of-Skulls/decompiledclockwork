using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Lexical token representing a segment in a path.
	/// </summary>
	// Token: 0x02000094 RID: 148
	internal sealed class NonSystemToken : PathSegmentToken
	{
		/// <summary>
		/// Build a NonSystemToken
		/// </summary>
		/// <param name="identifier">the identifier of this token</param>
		/// <param name="namedValues">a list of named values for this token</param>
		/// <param name="nextToken">the next token in the path</param>
		// Token: 0x0600037E RID: 894 RVA: 0x0000BAB0 File Offset: 0x00009CB0
		public NonSystemToken(string identifier, IEnumerable<NamedValue> namedValues, PathSegmentToken nextToken)
			: base(nextToken)
		{
			ExceptionUtils.CheckArgumentNotNull<string>(identifier, "identifier");
			this.identifier = identifier;
			this.namedValues = namedValues;
		}

		/// <summary>
		/// Get the list of named values for this token.
		/// </summary>
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x0600037F RID: 895 RVA: 0x0000BAD2 File Offset: 0x00009CD2
		public IEnumerable<NamedValue> NamedValues
		{
			get
			{
				return this.namedValues;
			}
		}

		/// <summary>
		/// Get the identifier for this token.
		/// </summary>
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000380 RID: 896 RVA: 0x0000BADA File Offset: 0x00009CDA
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
		/// <returns>true if this token is namespace or container qualified.</returns>
		// Token: 0x06000381 RID: 897 RVA: 0x0000BAE2 File Offset: 0x00009CE2
		public override bool IsNamespaceOrContainerQualified()
		{
			return this.identifier.Contains(".");
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.IPathSegmentTokenVisitor`1" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.PathSegmentToken" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		// Token: 0x06000382 RID: 898 RVA: 0x0000BAF4 File Offset: 0x00009CF4
		public override T Accept<T>(IPathSegmentTokenVisitor<T> visitor)
		{
			ExceptionUtils.CheckArgumentNotNull<IPathSegmentTokenVisitor<T>>(visitor, "visitor");
			return visitor.Visit(this);
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.IPathSegmentTokenVisitor" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.PathSegmentToken" />s.
		/// </summary>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		// Token: 0x06000383 RID: 899 RVA: 0x0000BB08 File Offset: 0x00009D08
		public override void Accept(IPathSegmentTokenVisitor visitor)
		{
			ExceptionUtils.CheckArgumentNotNull<IPathSegmentTokenVisitor>(visitor, "visitor");
			visitor.Visit(this);
		}

		/// <summary>
		/// Any named values for this NonSystemToken
		/// </summary>
		// Token: 0x04000108 RID: 264
		private readonly IEnumerable<NamedValue> namedValues;

		/// <summary>
		/// The identifier for this token.
		/// </summary>
		// Token: 0x04000109 RID: 265
		private readonly string identifier;
	}
}
