using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a comment.</summary>
	// Token: 0x02000624 RID: 1572
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeComment : CodeObject
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeComment" /> class.</summary>
		// Token: 0x0600395F RID: 14687 RVA: 0x000F2216 File Offset: 0x000F0416
		public CodeComment()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeComment" /> class with the specified text as contents.</summary>
		/// <param name="text">The contents of the comment.</param>
		// Token: 0x06003960 RID: 14688 RVA: 0x000F221E File Offset: 0x000F041E
		public CodeComment(string text)
		{
			this.Text = text;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeComment" /> class using the specified text and documentation comment flag.</summary>
		/// <param name="text">The contents of the comment.</param>
		/// <param name="docComment">
		///   <see langword="true" /> if the comment is a documentation comment; otherwise, <see langword="false" />.</param>
		// Token: 0x06003961 RID: 14689 RVA: 0x000F222D File Offset: 0x000F042D
		public CodeComment(string text, bool docComment)
		{
			this.Text = text;
			this.docComment = docComment;
		}

		/// <summary>Gets or sets a value that indicates whether the comment is a documentation comment.</summary>
		/// <returns>
		///   <see langword="true" /> if the comment is a documentation comment; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06003962 RID: 14690 RVA: 0x000F2243 File Offset: 0x000F0443
		// (set) Token: 0x06003963 RID: 14691 RVA: 0x000F224B File Offset: 0x000F044B
		public bool DocComment
		{
			get
			{
				return this.docComment;
			}
			set
			{
				this.docComment = value;
			}
		}

		/// <summary>Gets or sets the text of the comment.</summary>
		/// <returns>A string containing the comment text.</returns>
		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06003964 RID: 14692 RVA: 0x000F2254 File Offset: 0x000F0454
		// (set) Token: 0x06003965 RID: 14693 RVA: 0x000F226A File Offset: 0x000F046A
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

		// Token: 0x04002B93 RID: 11155
		private string text;

		// Token: 0x04002B94 RID: 11156
		private bool docComment;
	}
}
