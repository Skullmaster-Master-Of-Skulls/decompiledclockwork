using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a statement consisting of a single comment.</summary>
	// Token: 0x02000625 RID: 1573
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeCommentStatement : CodeStatement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeCommentStatement" /> class.</summary>
		// Token: 0x06003966 RID: 14694 RVA: 0x000F2273 File Offset: 0x000F0473
		public CodeCommentStatement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeCommentStatement" /> class using the specified comment.</summary>
		/// <param name="comment">A <see cref="T:System.CodeDom.CodeComment" /> that indicates the comment.</param>
		// Token: 0x06003967 RID: 14695 RVA: 0x000F227B File Offset: 0x000F047B
		public CodeCommentStatement(CodeComment comment)
		{
			this.comment = comment;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeCommentStatement" /> class using the specified text as contents.</summary>
		/// <param name="text">The contents of the comment.</param>
		// Token: 0x06003968 RID: 14696 RVA: 0x000F228A File Offset: 0x000F048A
		public CodeCommentStatement(string text)
		{
			this.comment = new CodeComment(text);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeCommentStatement" /> class using the specified text and documentation comment flag.</summary>
		/// <param name="text">The contents of the comment.</param>
		/// <param name="docComment">
		///   <see langword="true" /> if the comment is a documentation comment; otherwise, <see langword="false" />.</param>
		// Token: 0x06003969 RID: 14697 RVA: 0x000F229E File Offset: 0x000F049E
		public CodeCommentStatement(string text, bool docComment)
		{
			this.comment = new CodeComment(text, docComment);
		}

		/// <summary>Gets or sets the contents of the comment.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeComment" /> that indicates the comment.</returns>
		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x0600396A RID: 14698 RVA: 0x000F22B3 File Offset: 0x000F04B3
		// (set) Token: 0x0600396B RID: 14699 RVA: 0x000F22BB File Offset: 0x000F04BB
		public CodeComment Comment
		{
			get
			{
				return this.comment;
			}
			set
			{
				this.comment = value;
			}
		}

		// Token: 0x04002B95 RID: 11157
		private CodeComment comment;
	}
}
