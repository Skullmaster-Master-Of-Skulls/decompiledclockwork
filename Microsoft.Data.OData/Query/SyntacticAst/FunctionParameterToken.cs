using System;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// A token to represent a parameter to a function call.
	/// </summary>
	// Token: 0x02000016 RID: 22
	internal sealed class FunctionParameterToken : QueryToken
	{
		/// <summary>
		/// Creates a FunctionParameterToken
		/// </summary>
		/// <param name="parameterName">the name of this parameter</param>
		/// <param name="valueToken">the syntactically parsed value</param>
		// Token: 0x06000080 RID: 128 RVA: 0x000036AB File Offset: 0x000018AB
		public FunctionParameterToken(string parameterName, QueryToken valueToken)
		{
			this.parameterName = parameterName;
			this.valueToken = valueToken;
		}

		/// <summary>
		/// Gets the name of this parameter 
		/// </summary>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000081 RID: 129 RVA: 0x000036C1 File Offset: 0x000018C1
		public string ParameterName
		{
			get
			{
				return this.parameterName;
			}
		}

		/// <summary>
		/// Gets the syntactically parsed value of this token.
		/// </summary>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000082 RID: 130 RVA: 0x000036C9 File Offset: 0x000018C9
		public QueryToken ValueToken
		{
			get
			{
				return this.valueToken;
			}
		}

		/// <summary>
		/// Gets the kind of this token
		/// </summary>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000083 RID: 131 RVA: 0x000036D1 File Offset: 0x000018D1
		public override QueryTokenKind Kind
		{
			get
			{
				return QueryTokenKind.FunctionParameter;
			}
		}

		/// <summary>
		/// Accept a <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.ISyntacticTreeVisitor`1" /> to walk a tree of <see cref="T:Microsoft.Data.OData.Query.SyntacticAst.QueryToken" />s.
		/// </summary>
		/// <typeparam name="T">Type that the visitor will return after visiting this token.</typeparam>
		/// <param name="visitor">An implementation of the visitor interface.</param>
		/// <returns>An object whose type is determined by the type parameter of the visitor.</returns>
		// Token: 0x06000084 RID: 132 RVA: 0x000036D5 File Offset: 0x000018D5
		public override T Accept<T>(ISyntacticTreeVisitor<T> visitor)
		{
			return visitor.Visit(this);
		}

		/// <summary>
		/// get an empty list of parameters
		/// </summary>
		// Token: 0x04000033 RID: 51
		public static FunctionParameterToken[] EmptyParameterList = new FunctionParameterToken[0];

		/// <summary>
		/// The name of the parameter
		/// </summary>
		// Token: 0x04000034 RID: 52
		private readonly string parameterName;

		/// <summary>
		/// The value of this parameter
		/// </summary>
		// Token: 0x04000035 RID: 53
		private readonly QueryToken valueToken;
	}
}
