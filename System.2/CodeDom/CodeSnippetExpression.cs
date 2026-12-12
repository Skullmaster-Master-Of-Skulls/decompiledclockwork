using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a literal expression.</summary>
	// Token: 0x02000651 RID: 1617
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeSnippetExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeSnippetExpression" /> class.</summary>
		// Token: 0x06003AA4 RID: 15012 RVA: 0x000F3BD8 File Offset: 0x000F1DD8
		public CodeSnippetExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeSnippetExpression" /> class using the specified literal expression.</summary>
		/// <param name="value">The literal expression to represent.</param>
		// Token: 0x06003AA5 RID: 15013 RVA: 0x000F3BE0 File Offset: 0x000F1DE0
		public CodeSnippetExpression(string value)
		{
			this.Value = value;
		}

		/// <summary>Gets or sets the literal string of code.</summary>
		/// <returns>The literal string.</returns>
		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x06003AA6 RID: 15014 RVA: 0x000F3BEF File Offset: 0x000F1DEF
		// (set) Token: 0x06003AA7 RID: 15015 RVA: 0x000F3C05 File Offset: 0x000F1E05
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

		// Token: 0x04002BFE RID: 11262
		private string value;
	}
}
