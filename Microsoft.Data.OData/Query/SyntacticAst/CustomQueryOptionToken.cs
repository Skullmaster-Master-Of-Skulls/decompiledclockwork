using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Lexical token representing a query option.
	/// </summary>
	// Token: 0x020000B5 RID: 181
	internal sealed class CustomQueryOptionToken : QueryToken
	{
		/// <summary>
		/// Create a new CustomQueryOptionToken given name and value.
		/// </summary>
		/// <param name="name">The name of the query option.</param>
		/// <param name="value">The value of the query option.</param>
		// Token: 0x0600046D RID: 1133 RVA: 0x0000E91C File Offset: 0x0000CB1C
		public CustomQueryOptionToken(string name, string value)
		{
			this.name = name;
			this.value = value;
		}

		/// <summary>
		/// The kind of the query token.
		/// </summary>
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x0000E932 File Offset: 0x0000CB32
		public override QueryTokenKind Kind
		{
			get
			{
				return QueryTokenKind.CustomQueryOption;
			}
		}

		/// <summary>
		/// The name of the query option.
		/// </summary>
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x0000E936 File Offset: 0x0000CB36
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>
		/// The value of the query option.
		/// </summary>
		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x0000E93E File Offset: 0x0000CB3E
		public string Value
		{
			get
			{
				return this.value;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.ISyntacticTreeVisitor`1" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.QueryToken" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		// Token: 0x06000471 RID: 1137 RVA: 0x0000E946 File Offset: 0x0000CB46
		public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
		{
			return visitor.Visit(this);
		}

		/// <summary>
		/// The name of the query option.
		/// </summary>
		// Token: 0x0400017E RID: 382
		private readonly string name;

		/// <summary>
		/// The value of the query option.
		/// </summary>
		// Token: 0x0400017F RID: 383
		private readonly string value;
	}
}
