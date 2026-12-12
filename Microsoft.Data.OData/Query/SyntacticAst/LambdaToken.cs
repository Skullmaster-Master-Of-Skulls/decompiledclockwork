using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Lexical token representing the Any/All Query
	/// </summary>
	// Token: 0x0200009C RID: 156
	internal abstract class LambdaToken : QueryToken
	{
		/// <summary>
		/// Create a AnyAllQueryToken given the expression, parameter, and parent
		/// </summary>
		/// <param name="expression">The associated expression.</param>
		/// <param name="parameter">The parameter denoting source type.</param>
		/// <param name="parent">The parent token.  Pass null if this property has no parent.</param>
		// Token: 0x060003AE RID: 942 RVA: 0x0000BD3B File Offset: 0x00009F3B
		protected LambdaToken(QueryToken expression, string parameter, QueryToken parent)
		{
			this.expression = expression;
			this.parameter = parameter;
			this.parent = parent;
		}

		/// <summary>
		/// The parent token.
		/// </summary>
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060003AF RID: 943 RVA: 0x0000BD58 File Offset: 0x00009F58
		public QueryToken Parent
		{
			get
			{
				return this.parent;
			}
		}

		/// <summary>
		/// The expression.
		/// </summary>
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x0000BD60 File Offset: 0x00009F60
		public QueryToken Expression
		{
			get
			{
				return this.expression;
			}
		}

		/// <summary>
		/// The parameter.
		/// </summary>
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x0000BD68 File Offset: 0x00009F68
		public string Parameter
		{
			get
			{
				return this.parameter;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.ISyntacticTreeVisitor`1" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.QueryToken" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		// Token: 0x060003B2 RID: 946 RVA: 0x0000BD70 File Offset: 0x00009F70
		public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
		{
			return visitor.Visit(this);
		}

		/// <summary>
		/// The parent token.
		/// </summary>
		// Token: 0x0400011C RID: 284
		private readonly QueryToken parent;

		/// <summary>
		/// The parameter which denotes source type.
		/// </summary>
		// Token: 0x0400011D RID: 285
		private readonly string parameter;

		/// <summary>
		/// The expression component of Any.
		/// </summary>
		// Token: 0x0400011E RID: 286
		private readonly QueryToken expression;
	}
}
