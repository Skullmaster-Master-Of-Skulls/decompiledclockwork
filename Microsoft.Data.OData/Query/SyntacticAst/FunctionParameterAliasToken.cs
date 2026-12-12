using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// A token to represent a parameter alias in a function call.
	/// </summary>
	// Token: 0x02000015 RID: 21
	internal sealed class FunctionParameterAliasToken : QueryToken
	{
		/// <summary>
		/// Creates a FunctionParameterAliasToken
		/// </summary>
		/// <param name="alias">the alias being used for the parameter.</param>
		// Token: 0x0600007B RID: 123 RVA: 0x00003675 File Offset: 0x00001875
		public FunctionParameterAliasToken(string alias)
		{
			ExceptionUtils.CheckArgumentStringNotNullOrEmpty(alias, "alias");
			this.Alias = alias;
		}

		/// <summary>
		/// Gets the alias.
		/// </summary>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600007C RID: 124 RVA: 0x0000368F File Offset: 0x0000188F
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00003697 File Offset: 0x00001897
		public string Alias { get; private set; }

		/// <summary>
		/// Gets the kind of this token
		/// </summary>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600007E RID: 126 RVA: 0x000036A0 File Offset: 0x000018A0
		public override QueryTokenKind Kind
		{
			get
			{
				return QueryTokenKind.FunctionParameterAlias;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.ISyntacticTreeVisitor`1" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.QueryToken" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		// Token: 0x0600007F RID: 127 RVA: 0x000036A4 File Offset: 0x000018A4
		public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
		{
			throw new NotImplementedException();
		}
	}
}
