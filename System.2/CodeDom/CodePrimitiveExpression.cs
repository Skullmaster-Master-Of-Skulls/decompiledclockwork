using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a primitive data type value.</summary>
	// Token: 0x0200064A RID: 1610
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodePrimitiveExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodePrimitiveExpression" /> class.</summary>
		// Token: 0x06003A86 RID: 14982 RVA: 0x000F3A40 File Offset: 0x000F1C40
		public CodePrimitiveExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodePrimitiveExpression" /> class using the specified object.</summary>
		/// <param name="value">The object to represent.</param>
		// Token: 0x06003A87 RID: 14983 RVA: 0x000F3A48 File Offset: 0x000F1C48
		public CodePrimitiveExpression(object value)
		{
			this.Value = value;
		}

		/// <summary>Gets or sets the primitive data type to represent.</summary>
		/// <returns>The primitive data type instance to represent the value of.</returns>
		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x06003A88 RID: 14984 RVA: 0x000F3A57 File Offset: 0x000F1C57
		// (set) Token: 0x06003A89 RID: 14985 RVA: 0x000F3A5F File Offset: 0x000F1C5F
		public object Value
		{
			get
			{
				return this.value;
			}
			set
			{
				this.value = value;
			}
		}

		// Token: 0x04002BF0 RID: 11248
		private object value;
	}
}
