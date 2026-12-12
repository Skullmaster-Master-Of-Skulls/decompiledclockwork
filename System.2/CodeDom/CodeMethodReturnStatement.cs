using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a return value statement.</summary>
	// Token: 0x02000641 RID: 1601
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeMethodReturnStatement : CodeStatement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeMethodReturnStatement" /> class.</summary>
		// Token: 0x06003A26 RID: 14886 RVA: 0x000F311E File Offset: 0x000F131E
		public CodeMethodReturnStatement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeMethodReturnStatement" /> class using the specified expression.</summary>
		/// <param name="expression">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the return value.</param>
		// Token: 0x06003A27 RID: 14887 RVA: 0x000F3126 File Offset: 0x000F1326
		public CodeMethodReturnStatement(CodeExpression expression)
		{
			this.Expression = expression;
		}

		/// <summary>Gets or sets the return value.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the value to return for the return statement, or <see langword="null" /> if the statement is part of a subroutine.</returns>
		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x06003A28 RID: 14888 RVA: 0x000F3135 File Offset: 0x000F1335
		// (set) Token: 0x06003A29 RID: 14889 RVA: 0x000F313D File Offset: 0x000F133D
		public CodeExpression Expression
		{
			get
			{
				return this.expression;
			}
			set
			{
				this.expression = value;
			}
		}

		// Token: 0x04002BD8 RID: 11224
		private CodeExpression expression;
	}
}
