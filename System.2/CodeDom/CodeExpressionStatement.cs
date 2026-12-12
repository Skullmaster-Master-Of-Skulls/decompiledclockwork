using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a statement that consists of a single expression.</summary>
	// Token: 0x02000634 RID: 1588
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeExpressionStatement : CodeStatement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeExpressionStatement" /> class.</summary>
		// Token: 0x060039C4 RID: 14788 RVA: 0x000F2930 File Offset: 0x000F0B30
		public CodeExpressionStatement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeExpressionStatement" /> class by using the specified expression.</summary>
		/// <param name="expression">A <see cref="T:System.CodeDom.CodeExpression" /> for the statement.</param>
		// Token: 0x060039C5 RID: 14789 RVA: 0x000F2938 File Offset: 0x000F0B38
		public CodeExpressionStatement(CodeExpression expression)
		{
			this.expression = expression;
		}

		/// <summary>Gets or sets the expression for the statement.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the expression for the statement.</returns>
		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x060039C6 RID: 14790 RVA: 0x000F2947 File Offset: 0x000F0B47
		// (set) Token: 0x060039C7 RID: 14791 RVA: 0x000F294F File Offset: 0x000F0B4F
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

		// Token: 0x04002BAA RID: 11178
		private CodeExpression expression;
	}
}
