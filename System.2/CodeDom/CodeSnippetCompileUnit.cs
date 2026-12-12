using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a literal code fragment that can be compiled.</summary>
	// Token: 0x02000650 RID: 1616
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeSnippetCompileUnit : CodeCompileUnit
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeSnippetCompileUnit" /> class.</summary>
		// Token: 0x06003A9E RID: 15006 RVA: 0x000F3B91 File Offset: 0x000F1D91
		public CodeSnippetCompileUnit()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeSnippetCompileUnit" /> class.</summary>
		/// <param name="value">The literal code fragment to represent.</param>
		// Token: 0x06003A9F RID: 15007 RVA: 0x000F3B99 File Offset: 0x000F1D99
		public CodeSnippetCompileUnit(string value)
		{
			this.Value = value;
		}

		/// <summary>Gets or sets the literal code fragment to represent.</summary>
		/// <returns>The literal code fragment.</returns>
		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x06003AA0 RID: 15008 RVA: 0x000F3BA8 File Offset: 0x000F1DA8
		// (set) Token: 0x06003AA1 RID: 15009 RVA: 0x000F3BBE File Offset: 0x000F1DBE
		public string Value
		{
			get
			{
				if (this.value != null)
				{
					return this.value;
				}
				return string.Empty;
			}
			set
			{
				this.value = value;
			}
		}

		/// <summary>Gets or sets the line and file information about where the code is located in a source code document.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeLinePragma" /> that indicates the position of the code fragment.</returns>
		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x06003AA2 RID: 15010 RVA: 0x000F3BC7 File Offset: 0x000F1DC7
		// (set) Token: 0x06003AA3 RID: 15011 RVA: 0x000F3BCF File Offset: 0x000F1DCF
		public CodeLinePragma LinePragma
		{
			get
			{
				return this.linePragma;
			}
			set
			{
				this.linePragma = value;
			}
		}

		// Token: 0x04002BFC RID: 11260
		private string value;

		// Token: 0x04002BFD RID: 11261
		private CodeLinePragma linePragma;
	}
}
