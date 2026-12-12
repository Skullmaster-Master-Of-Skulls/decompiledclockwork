using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// A token to represent a raw function parameter value that has not yet been parsed further.
	/// </summary>
	// Token: 0x02000014 RID: 20
	internal sealed class RawFunctionParameterValueToken : QueryToken
	{
		/// <summary>
		/// Creates a RawFunctionParameterValue
		/// </summary>
		/// <param name="rawText">the raw text of this parameter value.</param>
		// Token: 0x06000076 RID: 118 RVA: 0x0000364A File Offset: 0x0000184A
		public RawFunctionParameterValueToken(string rawText)
		{
			this.RawText = rawText;
		}

		/// <summary>
		/// Gets the raw text of the value.
		/// </summary>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00003659 File Offset: 0x00001859
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00003661 File Offset: 0x00001861
		public string RawText { get; private set; }

		/// <summary>
		/// Gets the kind of this token
		/// </summary>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000079 RID: 121 RVA: 0x0000366A File Offset: 0x0000186A
		public override QueryTokenKind Kind
		{
			get
			{
				return QueryTokenKind.RawFunctionParameterValue;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.ISyntacticTreeVisitor`1" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.QueryToken" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		// Token: 0x0600007A RID: 122 RVA: 0x0000366E File Offset: 0x0000186E
		public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
		{
			throw new NotImplementedException();
		}
	}
}
