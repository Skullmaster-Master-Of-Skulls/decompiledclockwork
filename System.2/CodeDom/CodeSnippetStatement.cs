using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a statement using a literal code fragment.</summary>
	// Token: 0x02000652 RID: 1618
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeSnippetStatement : CodeStatement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeSnippetStatement" /> class.</summary>
		// Token: 0x06003AA8 RID: 15016 RVA: 0x000F3C0E File Offset: 0x000F1E0E
		public CodeSnippetStatement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeSnippetStatement" /> class using the specified code fragment.</summary>
		/// <param name="value">The literal code fragment of the statement to represent.</param>
		// Token: 0x06003AA9 RID: 15017 RVA: 0x000F3C16 File Offset: 0x000F1E16
		public CodeSnippetStatement(string value)
		{
			this.Value = value;
		}

		/// <summary>Gets or sets the literal code fragment statement.</summary>
		/// <returns>The literal code fragment statement.</returns>
		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x06003AAA RID: 15018 RVA: 0x000F3C25 File Offset: 0x000F1E25
		// (set) Token: 0x06003AAB RID: 15019 RVA: 0x000F3C3B File Offset: 0x000F1E3B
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

		// Token: 0x04002BFF RID: 11263
		private string value;
	}
}
