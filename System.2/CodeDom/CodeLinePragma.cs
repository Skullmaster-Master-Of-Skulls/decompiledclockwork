using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a specific location within a specific file.</summary>
	// Token: 0x0200063A RID: 1594
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeLinePragma
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeLinePragma" /> class.</summary>
		// Token: 0x060039E7 RID: 14823 RVA: 0x000F2B1B File Offset: 0x000F0D1B
		public CodeLinePragma()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeLinePragma" /> class.</summary>
		/// <param name="fileName">The file name of the associated file.</param>
		/// <param name="lineNumber">The line number to store a reference to.</param>
		// Token: 0x060039E8 RID: 14824 RVA: 0x000F2B23 File Offset: 0x000F0D23
		public CodeLinePragma(string fileName, int lineNumber)
		{
			this.FileName = fileName;
			this.LineNumber = lineNumber;
		}

		/// <summary>Gets or sets the name of the associated file.</summary>
		/// <returns>The file name of the associated file.</returns>
		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x060039E9 RID: 14825 RVA: 0x000F2B39 File Offset: 0x000F0D39
		// (set) Token: 0x060039EA RID: 14826 RVA: 0x000F2B4F File Offset: 0x000F0D4F
		public string FileName
		{
			get
			{
				if (this.fileName != null)
				{
					return this.fileName;
				}
				return string.Empty;
			}
			set
			{
				this.fileName = value;
			}
		}

		/// <summary>Gets or sets the line number of the associated reference.</summary>
		/// <returns>The line number.</returns>
		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x060039EB RID: 14827 RVA: 0x000F2B58 File Offset: 0x000F0D58
		// (set) Token: 0x060039EC RID: 14828 RVA: 0x000F2B60 File Offset: 0x000F0D60
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
			set
			{
				this.lineNumber = value;
			}
		}

		// Token: 0x04002BB6 RID: 11190
		private string fileName;

		// Token: 0x04002BB7 RID: 11191
		private int lineNumber;
	}
}
