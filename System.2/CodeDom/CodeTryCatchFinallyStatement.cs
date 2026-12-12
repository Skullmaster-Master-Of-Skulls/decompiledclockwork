using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a <see langword="try" /> block with any number of <see langword="catch" /> clauses and, optionally, a <see langword="finally" /> block.</summary>
	// Token: 0x02000658 RID: 1624
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeTryCatchFinallyStatement : CodeStatement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeTryCatchFinallyStatement" /> class.</summary>
		// Token: 0x06003AC8 RID: 15048 RVA: 0x000F3E18 File Offset: 0x000F2018
		public CodeTryCatchFinallyStatement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeTryCatchFinallyStatement" /> class using the specified statements for try and catch clauses.</summary>
		/// <param name="tryStatements">An array of <see cref="T:System.CodeDom.CodeStatement" /> objects that indicate the statements to try.</param>
		/// <param name="catchClauses">An array of <see cref="T:System.CodeDom.CodeCatchClause" /> objects that indicate the clauses to catch.</param>
		// Token: 0x06003AC9 RID: 15049 RVA: 0x000F3E44 File Offset: 0x000F2044
		public CodeTryCatchFinallyStatement(CodeStatement[] tryStatements, CodeCatchClause[] catchClauses)
		{
			this.TryStatements.AddRange(tryStatements);
			this.CatchClauses.AddRange(catchClauses);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeTryCatchFinallyStatement" /> class using the specified statements for try, catch clauses, and finally statements.</summary>
		/// <param name="tryStatements">An array of <see cref="T:System.CodeDom.CodeStatement" /> objects that indicate the statements to try.</param>
		/// <param name="catchClauses">An array of <see cref="T:System.CodeDom.CodeCatchClause" /> objects that indicate the clauses to catch.</param>
		/// <param name="finallyStatements">An array of <see cref="T:System.CodeDom.CodeStatement" /> objects that indicate the finally statements to use.</param>
		// Token: 0x06003ACA RID: 15050 RVA: 0x000F3E90 File Offset: 0x000F2090
		public CodeTryCatchFinallyStatement(CodeStatement[] tryStatements, CodeCatchClause[] catchClauses, CodeStatement[] finallyStatements)
		{
			this.TryStatements.AddRange(tryStatements);
			this.CatchClauses.AddRange(catchClauses);
			this.FinallyStatements.AddRange(finallyStatements);
		}

		/// <summary>Gets the statements to try.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatementCollection" /> that indicates the statements to try.</returns>
		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x06003ACB RID: 15051 RVA: 0x000F3EE8 File Offset: 0x000F20E8
		public CodeStatementCollection TryStatements
		{
			get
			{
				return this.tryStatments;
			}
		}

		/// <summary>Gets the catch clauses to use.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeCatchClauseCollection" /> that indicates the catch clauses to use.</returns>
		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x06003ACC RID: 15052 RVA: 0x000F3EF0 File Offset: 0x000F20F0
		public CodeCatchClauseCollection CatchClauses
		{
			get
			{
				return this.catchClauses;
			}
		}

		/// <summary>Gets the finally statements to use.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatementCollection" /> that indicates the finally statements.</returns>
		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x06003ACD RID: 15053 RVA: 0x000F3EF8 File Offset: 0x000F20F8
		public CodeStatementCollection FinallyStatements
		{
			get
			{
				return this.finallyStatments;
			}
		}

		// Token: 0x04002C05 RID: 11269
		private CodeStatementCollection tryStatments = new CodeStatementCollection();

		// Token: 0x04002C06 RID: 11270
		private CodeStatementCollection finallyStatments = new CodeStatementCollection();

		// Token: 0x04002C07 RID: 11271
		private CodeCatchClauseCollection catchClauses = new CodeCatchClauseCollection();
	}
}
