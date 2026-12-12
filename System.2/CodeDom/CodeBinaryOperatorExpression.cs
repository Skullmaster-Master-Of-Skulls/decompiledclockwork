using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents an expression that consists of a binary operation between two expressions.</summary>
	// Token: 0x0200061E RID: 1566
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeBinaryOperatorExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeBinaryOperatorExpression" /> class.</summary>
		// Token: 0x06003931 RID: 14641 RVA: 0x000F1F04 File Offset: 0x000F0104
		public CodeBinaryOperatorExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeBinaryOperatorExpression" /> class using the specified parameters.</summary>
		/// <param name="left">The <see cref="T:System.CodeDom.CodeExpression" /> on the left of the operator.</param>
		/// <param name="op">A <see cref="T:System.CodeDom.CodeBinaryOperatorType" /> indicating the type of operator.</param>
		/// <param name="right">The <see cref="T:System.CodeDom.CodeExpression" /> on the right of the operator.</param>
		// Token: 0x06003932 RID: 14642 RVA: 0x000F1F0C File Offset: 0x000F010C
		public CodeBinaryOperatorExpression(CodeExpression left, CodeBinaryOperatorType op, CodeExpression right)
		{
			this.Right = right;
			this.Operator = op;
			this.Left = left;
		}

		/// <summary>Gets or sets the code expression on the right of the operator.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the right operand.</returns>
		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x06003933 RID: 14643 RVA: 0x000F1F29 File Offset: 0x000F0129
		// (set) Token: 0x06003934 RID: 14644 RVA: 0x000F1F31 File Offset: 0x000F0131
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

		/// <summary>Gets or sets the code expression on the left of the operator.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the left operand.</returns>
		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x06003935 RID: 14645 RVA: 0x000F1F3A File Offset: 0x000F013A
		// (set) Token: 0x06003936 RID: 14646 RVA: 0x000F1F42 File Offset: 0x000F0142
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

		/// <summary>Gets or sets the operator in the binary operator expression.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeBinaryOperatorType" /> that indicates the type of operator in the expression.</returns>
		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06003937 RID: 14647 RVA: 0x000F1F4B File Offset: 0x000F014B
		// (set) Token: 0x06003938 RID: 14648 RVA: 0x000F1F53 File Offset: 0x000F0153
		public CodeBinaryOperatorType Operator
		{
			get
			{
				return this.op;
			}
			set
			{
				this.op = value;
			}
		}

		// Token: 0x04002B76 RID: 11126
		private CodeBinaryOperatorType op;

		// Token: 0x04002B77 RID: 11127
		private CodeExpression left;

		// Token: 0x04002B78 RID: 11128
		private CodeExpression right;
	}
}
