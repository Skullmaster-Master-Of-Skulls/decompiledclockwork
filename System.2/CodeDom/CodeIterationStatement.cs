using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a <see langword="for" /> statement, or a loop through a block of statements, using a test expression as a condition for continuing to loop.</summary>
	// Token: 0x02000638 RID: 1592
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeIterationStatement : CodeStatement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeIterationStatement" /> class.</summary>
		// Token: 0x060039D7 RID: 14807 RVA: 0x000F2A3B File Offset: 0x000F0C3B
		public CodeIterationStatement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeIterationStatement" /> class using the specified parameters.</summary>
		/// <param name="initStatement">A <see cref="T:System.CodeDom.CodeStatement" /> containing the loop initialization statement.</param>
		/// <param name="testExpression">A <see cref="T:System.CodeDom.CodeExpression" /> containing the expression to test for exit condition.</param>
		/// <param name="incrementStatement">A <see cref="T:System.CodeDom.CodeStatement" /> containing the per-cycle increment statement.</param>
		/// <param name="statements">An array of type <see cref="T:System.CodeDom.CodeStatement" /> containing the statements within the loop.</param>
		// Token: 0x060039D8 RID: 14808 RVA: 0x000F2A4E File Offset: 0x000F0C4E
		public CodeIterationStatement(CodeStatement initStatement, CodeExpression testExpression, CodeStatement incrementStatement, params CodeStatement[] statements)
		{
			this.InitStatement = initStatement;
			this.TestExpression = testExpression;
			this.IncrementStatement = incrementStatement;
			this.Statements.AddRange(statements);
		}

		/// <summary>Gets or sets the loop initialization statement.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatement" /> that indicates the loop initialization statement.</returns>
		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x060039D9 RID: 14809 RVA: 0x000F2A83 File Offset: 0x000F0C83
		// (set) Token: 0x060039DA RID: 14810 RVA: 0x000F2A8B File Offset: 0x000F0C8B
		public CodeStatement InitStatement
		{
			get
			{
				return this.initStatement;
			}
			set
			{
				this.initStatement = value;
			}
		}

		/// <summary>Gets or sets the expression to test as the condition that continues the loop.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the expression to test.</returns>
		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x060039DB RID: 14811 RVA: 0x000F2A94 File Offset: 0x000F0C94
		// (set) Token: 0x060039DC RID: 14812 RVA: 0x000F2A9C File Offset: 0x000F0C9C
		public CodeExpression TestExpression
		{
			get
			{
				return this.testExpression;
			}
			set
			{
				this.testExpression = value;
			}
		}

		/// <summary>Gets or sets the statement that is called after each loop cycle.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatement" /> that indicates the per cycle increment statement.</returns>
		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x060039DD RID: 14813 RVA: 0x000F2AA5 File Offset: 0x000F0CA5
		// (set) Token: 0x060039DE RID: 14814 RVA: 0x000F2AAD File Offset: 0x000F0CAD
		public CodeStatement IncrementStatement
		{
			get
			{
				return this.incrementStatement;
			}
			set
			{
				this.incrementStatement = value;
			}
		}

		/// <summary>Gets the collection of statements to be executed within the loop.</summary>
		/// <returns>An array of type <see cref="T:System.CodeDom.CodeStatement" /> that indicates the statements within the loop.</returns>
		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x060039DF RID: 14815 RVA: 0x000F2AB6 File Offset: 0x000F0CB6
		public CodeStatementCollection Statements
		{
			get
			{
				return this.statements;
			}
		}

		// Token: 0x04002BB0 RID: 11184
		private CodeStatement initStatement;

		// Token: 0x04002BB1 RID: 11185
		private CodeExpression testExpression;

		// Token: 0x04002BB2 RID: 11186
		private CodeStatement incrementStatement;

		// Token: 0x04002BB3 RID: 11187
		private CodeStatementCollection statements = new CodeStatementCollection();
	}
}
