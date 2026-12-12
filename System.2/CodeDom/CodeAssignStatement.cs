using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a simple assignment statement.</summary>
	// Token: 0x02000617 RID: 1559
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeAssignStatement : CodeStatement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeAssignStatement" /> class.</summary>
		// Token: 0x060038F9 RID: 14585 RVA: 0x000F1B03 File Offset: 0x000EFD03
		public CodeAssignStatement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeAssignStatement" /> class using the specified expressions.</summary>
		/// <param name="left">The variable to assign to.</param>
		/// <param name="right">The value to assign.</param>
		// Token: 0x060038FA RID: 14586 RVA: 0x000F1B0B File Offset: 0x000EFD0B
		public CodeAssignStatement(CodeExpression left, CodeExpression right)
		{
			this.Left = left;
			this.Right = right;
		}

		/// <summary>Gets or sets the expression representing the object or reference to assign to.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the object or reference to assign to.</returns>
		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x060038FB RID: 14587 RVA: 0x000F1B21 File Offset: 0x000EFD21
		// (set) Token: 0x060038FC RID: 14588 RVA: 0x000F1B29 File Offset: 0x000EFD29
		public CodeExpression Left
		{
			get
			{
				return this.left;
			}
			set
			{
				this.left = value;
			}
		}

		/// <summary>Gets or sets the expression representing the object or reference to assign.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the object or reference to assign.</returns>
		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x060038FD RID: 14589 RVA: 0x000F1B32 File Offset: 0x000EFD32
		// (set) Token: 0x060038FE RID: 14590 RVA: 0x000F1B3A File Offset: 0x000EFD3A
		public CodeExpression Right
		{
			get
			{
				return this.right;
			}
			set
			{
				this.right = value;
			}
		}

		// Token: 0x04002B6D RID: 11117
		private CodeExpression left;

		// Token: 0x04002B6E RID: 11118
		private CodeExpression right;
	}
}
