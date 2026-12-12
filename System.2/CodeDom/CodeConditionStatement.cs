using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a conditional branch statement, typically represented as an <see langword="if" /> statement.</summary>
	// Token: 0x02000628 RID: 1576
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeConditionStatement : CodeStatement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeConditionStatement" /> class.</summary>
		// Token: 0x0600397F RID: 14719 RVA: 0x000F245B File Offset: 0x000F065B
		public CodeConditionStatement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeConditionStatement" /> class using the specified condition and statements.</summary>
		/// <param name="condition">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the expression to evaluate.</param>
		/// <param name="trueStatements">An array of type <see cref="T:System.CodeDom.CodeStatement" /> containing the statements to execute if the condition is <see langword="true" />.</param>
		// Token: 0x06003980 RID: 14720 RVA: 0x000F2479 File Offset: 0x000F0679
		public CodeConditionStatement(CodeExpression condition, params CodeStatement[] trueStatements)
		{
			this.Condition = condition;
			this.TrueStatements.AddRange(trueStatements);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeConditionStatement" /> class using the specified condition and statements.</summary>
		/// <param name="condition">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the condition to evaluate.</param>
		/// <param name="trueStatements">An array of type <see cref="T:System.CodeDom.CodeStatement" /> containing the statements to execute if the condition is <see langword="true" />.</param>
		/// <param name="falseStatements">An array of type <see cref="T:System.CodeDom.CodeStatement" /> containing the statements to execute if the condition is <see langword="false" />.</param>
		// Token: 0x06003981 RID: 14721 RVA: 0x000F24AA File Offset: 0x000F06AA
		public CodeConditionStatement(CodeExpression condition, CodeStatement[] trueStatements, CodeStatement[] falseStatements)
		{
			this.Condition = condition;
			this.TrueStatements.AddRange(trueStatements);
			this.FalseStatements.AddRange(falseStatements);
		}

		/// <summary>Gets or sets the expression to evaluate <see langword="true" /> or <see langword="false" />.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> to evaluate <see langword="true" /> or <see langword="false" />.</returns>
		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x06003982 RID: 14722 RVA: 0x000F24E7 File Offset: 0x000F06E7
		// (set) Token: 0x06003983 RID: 14723 RVA: 0x000F24EF File Offset: 0x000F06EF
		public CodeExpression Condition
		{
			get
			{
				return this.condition;
			}
			set
			{
				this.condition = value;
			}
		}

		/// <summary>Gets the collection of statements to execute if the conditional expression evaluates to <see langword="true" />.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatementCollection" /> containing the statements to execute if the conditional expression evaluates to <see langword="true" />.</returns>
		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x06003984 RID: 14724 RVA: 0x000F24F8 File Offset: 0x000F06F8
		public CodeStatementCollection TrueStatements
		{
			get
			{
				return this.trueStatments;
			}
		}

		/// <summary>Gets the collection of statements to execute if the conditional expression evaluates to <see langword="false" />.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatementCollection" /> containing the statements to execute if the conditional expression evaluates to <see langword="false" />.</returns>
		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x06003985 RID: 14725 RVA: 0x000F2500 File Offset: 0x000F0700
		public CodeStatementCollection FalseStatements
		{
			get
			{
				return this.falseStatments;
			}
		}

		// Token: 0x04002B9B RID: 11163
		private CodeExpression condition;

		// Token: 0x04002B9C RID: 11164
		private CodeStatementCollection trueStatments = new CodeStatementCollection();

		// Token: 0x04002B9D RID: 11165
		private CodeStatementCollection falseStatments = new CodeStatementCollection();
	}
}
