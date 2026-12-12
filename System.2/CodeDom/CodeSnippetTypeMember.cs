using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a member of a type using a literal code fragment.</summary>
	// Token: 0x02000653 RID: 1619
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeSnippetTypeMember : CodeTypeMember
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeSnippetTypeMember" /> class.</summary>
		// Token: 0x06003AAC RID: 15020 RVA: 0x000F3C44 File Offset: 0x000F1E44
		public CodeSnippetTypeMember()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeSnippetTypeMember" /> class using the specified text.</summary>
		/// <param name="text">The literal code fragment for the type member.</param>
		// Token: 0x06003AAD RID: 15021 RVA: 0x000F3C4C File Offset: 0x000F1E4C
		public CodeSnippetTypeMember(string text)
		{
			this.Text = text;
		}

		/// <summary>Gets or sets the literal code fragment for the type member.</summary>
		/// <returns>The literal code fragment for the type member.</returns>
		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x06003AAE RID: 15022 RVA: 0x000F3C5B File Offset: 0x000F1E5B
		// (set) Token: 0x06003AAF RID: 15023 RVA: 0x000F3C71 File Offset: 0x000F1E71
		public string Text
		{
			get
			{
				if (this.text != null)
				{
					return this.text;
				}
				return string.Empty;
			}
			set
			{
				this.text = value;
			}
		}

		// Token: 0x04002C00 RID: 11264
		private string text;
	}
}
