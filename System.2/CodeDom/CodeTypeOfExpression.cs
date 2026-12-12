using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a <see langword="typeof" /> expression, an expression that returns a <see cref="T:System.Type" /> for a specified type name.</summary>
	// Token: 0x0200065F RID: 1631
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeTypeOfExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeTypeOfExpression" /> class.</summary>
		// Token: 0x06003B0F RID: 15119 RVA: 0x000F457C File Offset: 0x000F277C
		public CodeTypeOfExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeTypeOfExpression" /> class.</summary>
		/// <param name="type">A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the data type for the <see langword="typeof" /> expression.</param>
		// Token: 0x06003B10 RID: 15120 RVA: 0x000F4584 File Offset: 0x000F2784
		public CodeTypeOfExpression(CodeTypeReference type)
		{
			this.Type = type;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeTypeOfExpression" /> class using the specified type.</summary>
		/// <param name="type">The name of the data type for the <see langword="typeof" /> expression.</param>
		// Token: 0x06003B11 RID: 15121 RVA: 0x000F4593 File Offset: 0x000F2793
		public CodeTypeOfExpression(string type)
		{
			this.Type = new CodeTypeReference(type);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeTypeOfExpression" /> class using the specified type.</summary>
		/// <param name="type">The data type of the data type of the <see langword="typeof" /> expression.</param>
		// Token: 0x06003B12 RID: 15122 RVA: 0x000F45A7 File Offset: 0x000F27A7
		public CodeTypeOfExpression(Type type)
		{
			this.Type = new CodeTypeReference(type);
		}

		/// <summary>Gets or sets the data type referenced by the <see langword="typeof" /> expression.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the data type referenced by the <see langword="typeof" /> expression. This property will never return <see langword="null" />, and defaults to the <see cref="T:System.Void" /> type.</returns>
		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x06003B13 RID: 15123 RVA: 0x000F45BB File Offset: 0x000F27BB
		// (set) Token: 0x06003B14 RID: 15124 RVA: 0x000F45DB File Offset: 0x000F27DB
		public CodeTypeReference Type
		{
			get
			{
				if (this.type == null)
				{
					this.type = new CodeTypeReference("");
				}
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x04002C1D RID: 11293
		private CodeTypeReference type;
	}
}
