using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a statement that throws an exception.</summary>
	// Token: 0x02000657 RID: 1623
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeThrowExceptionStatement : CodeStatement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeThrowExceptionStatement" /> class.</summary>
		// Token: 0x06003AC4 RID: 15044 RVA: 0x000F3DF0 File Offset: 0x000F1FF0
		public CodeThrowExceptionStatement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeThrowExceptionStatement" /> class with the specified exception type instance.</summary>
		/// <param name="toThrow">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the exception to throw.</param>
		// Token: 0x06003AC5 RID: 15045 RVA: 0x000F3DF8 File Offset: 0x000F1FF8
		public CodeThrowExceptionStatement(CodeExpression toThrow)
		{
			this.ToThrow = toThrow;
		}

		/// <summary>Gets or sets the exception to throw.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> representing an instance of the exception to throw.</returns>
		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x06003AC6 RID: 15046 RVA: 0x000F3E07 File Offset: 0x000F2007
		// (set) Token: 0x06003AC7 RID: 15047 RVA: 0x000F3E0F File Offset: 0x000F200F
		public CodeExpression ToThrow
		{
			get
			{
				return this.toThrow;
			}
			set
			{
				this.toThrow = value;
			}
		}

		// Token: 0x04002C04 RID: 11268
		private CodeExpression toThrow;
	}
}
