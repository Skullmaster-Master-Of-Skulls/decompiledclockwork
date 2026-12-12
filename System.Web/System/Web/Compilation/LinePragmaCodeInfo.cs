using System;

namespace System.Web.Compilation
{
	/// <summary>Contains properties for a script block being parsed.</summary>
	// Token: 0x0200082C RID: 2092
	[Serializable]
	public sealed class LinePragmaCodeInfo
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Compilation.LinePragmaCodeInfo" /> class. </summary>
		// Token: 0x060063E3 RID: 25571 RVA: 0x000030B5 File Offset: 0x000012B5
		public LinePragmaCodeInfo()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Compilation.LinePragmaCodeInfo" /> class with parameters for initializing the <see cref="P:System.Web.Compilation.LinePragmaCodeInfo.StartLine" />, <see cref="P:System.Web.Compilation.LinePragmaCodeInfo.StartColumn" />, <see cref="P:System.Web.Compilation.LinePragmaCodeInfo.StartGeneratedColumn" />, <see cref="P:System.Web.Compilation.LinePragmaCodeInfo.CodeLength" />, and <see cref="P:System.Web.Compilation.LinePragmaCodeInfo.IsCodeNugget" /> properties.</summary>
		/// <param name="startLine">The starting line of a script block in an .aspx file.</param>
		/// <param name="startColumn">The starting column of a script block in an .aspx file.</param>
		/// <param name="startGeneratedColumn">The starting column of a script block in the generated source file.</param>
		/// <param name="codeLength">The length of the script block.</param>
		/// <param name="isCodeNugget">A value indicating whether the script block is located inside &lt;% %&gt; tags.</param>
		// Token: 0x060063E4 RID: 25572 RVA: 0x0015DC60 File Offset: 0x0015BE60
		public LinePragmaCodeInfo(int startLine, int startColumn, int startGeneratedColumn, int codeLength, bool isCodeNugget)
		{
			this._startLine = startLine;
			this._startColumn = startColumn;
			this._startGeneratedColumn = startGeneratedColumn;
			this._codeLength = codeLength;
			this._isCodeNugget = isCodeNugget;
		}

		/// <summary>Gets the starting line of a script block in an .aspx file.</summary>
		/// <returns>The starting line of a script block in an .aspx file.</returns>
		// Token: 0x17001C34 RID: 7220
		// (get) Token: 0x060063E5 RID: 25573 RVA: 0x0015DC8D File Offset: 0x0015BE8D
		public int StartLine
		{
			get
			{
				return this._startLine;
			}
		}

		/// <summary>Gets the starting column of a script block in an .aspx file.</summary>
		/// <returns>The starting column of a script block in an .aspx file.</returns>
		// Token: 0x17001C35 RID: 7221
		// (get) Token: 0x060063E6 RID: 25574 RVA: 0x0015DC95 File Offset: 0x0015BE95
		public int StartColumn
		{
			get
			{
				return this._startColumn;
			}
		}

		/// <summary>Gets the starting column of a script block in the generated source file.</summary>
		/// <returns>The starting column of a script block in the generated source file.</returns>
		// Token: 0x17001C36 RID: 7222
		// (get) Token: 0x060063E7 RID: 25575 RVA: 0x0015DC9D File Offset: 0x0015BE9D
		public int StartGeneratedColumn
		{
			get
			{
				return this._startGeneratedColumn;
			}
		}

		/// <summary>Gets the length of the script block.</summary>
		/// <returns>The length of the script block.</returns>
		// Token: 0x17001C37 RID: 7223
		// (get) Token: 0x060063E8 RID: 25576 RVA: 0x0015DCA5 File Offset: 0x0015BEA5
		public int CodeLength
		{
			get
			{
				return this._codeLength;
			}
		}

		/// <summary>Gets a value indicating whether the script block is located inside &lt;% %&gt; tags.</summary>
		/// <returns>
		///     <see langword="true" /> if the script block is contained inside &lt;% %&gt; tags; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001C38 RID: 7224
		// (get) Token: 0x060063E9 RID: 25577 RVA: 0x0015DCAD File Offset: 0x0015BEAD
		public bool IsCodeNugget
		{
			get
			{
				return this._isCodeNugget;
			}
		}

		// Token: 0x040033B8 RID: 13240
		internal int _startLine;

		// Token: 0x040033B9 RID: 13241
		internal int _startColumn;

		// Token: 0x040033BA RID: 13242
		internal int _startGeneratedColumn;

		// Token: 0x040033BB RID: 13243
		internal int _codeLength;

		// Token: 0x040033BC RID: 13244
		internal bool _isCodeNugget;
	}
}
