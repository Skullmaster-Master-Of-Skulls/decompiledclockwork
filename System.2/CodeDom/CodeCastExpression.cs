using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents an expression cast to a data type or interface.</summary>
	// Token: 0x02000620 RID: 1568
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeCastExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeCastExpression" /> class.</summary>
		// Token: 0x06003939 RID: 14649 RVA: 0x000F1F5C File Offset: 0x000F015C
		public CodeCastExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeCastExpression" /> class using the specified destination type and expression.</summary>
		/// <param name="targetType">A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the destination type of the cast.</param>
		/// <param name="expression">The <see cref="T:System.CodeDom.CodeExpression" /> to cast.</param>
		// Token: 0x0600393A RID: 14650 RVA: 0x000F1F64 File Offset: 0x000F0164
		public CodeCastExpression(CodeTypeReference targetType, CodeExpression expression)
		{
			this.TargetType = targetType;
			this.Expression = expression;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeCastExpression" /> class using the specified destination type and expression.</summary>
		/// <param name="targetType">The name of the destination type of the cast.</param>
		/// <param name="expression">The <see cref="T:System.CodeDom.CodeExpression" /> to cast.</param>
		// Token: 0x0600393B RID: 14651 RVA: 0x000F1F7A File Offset: 0x000F017A
		public CodeCastExpression(string targetType, CodeExpression expression)
		{
			this.TargetType = new CodeTypeReference(targetType);
			this.Expression = expression;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeCastExpression" /> class using the specified destination type and expression.</summary>
		/// <param name="targetType">The destination data type of the cast.</param>
		/// <param name="expression">The <see cref="T:System.CodeDom.CodeExpression" /> to cast.</param>
		// Token: 0x0600393C RID: 14652 RVA: 0x000F1F95 File Offset: 0x000F0195
		public CodeCastExpression(Type targetType, CodeExpression expression)
		{
			this.TargetType = new CodeTypeReference(targetType);
			this.Expression = expression;
		}

		/// <summary>Gets or sets the destination type of the cast.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the destination type to cast to.</returns>
		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x0600393D RID: 14653 RVA: 0x000F1FB0 File Offset: 0x000F01B0
		// (set) Token: 0x0600393E RID: 14654 RVA: 0x000F1FD0 File Offset: 0x000F01D0
		public CodeTypeReference TargetType
		{
			get
			{
				if (this.targetType == null)
				{
					this.targetType = new CodeTypeReference("");
				}
				return this.targetType;
			}
			set
			{
				this.targetType = value;
			}
		}

		/// <summary>Gets or sets the expression to cast.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the code to cast.</returns>
		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x0600393F RID: 14655 RVA: 0x000F1FD9 File Offset: 0x000F01D9
		// (set) Token: 0x06003940 RID: 14656 RVA: 0x000F1FE1 File Offset: 0x000F01E1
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

		// Token: 0x04002B8B RID: 11147
		private CodeTypeReference targetType;

		// Token: 0x04002B8C RID: 11148
		private CodeExpression expression;
	}
}
