using System;

namespace System.Web.UI
{
	// Token: 0x02000254 RID: 596
	internal class CodeBlockBuilder : ControlBuilder, ICodeBlockTypeAccessor
	{
		// Token: 0x06001B96 RID: 7062 RVA: 0x0005700A File Offset: 0x0005520A
		internal CodeBlockBuilder(CodeBlockType blockType, string content, int lineNumber, int column, VirtualPath virtualPath, bool encode)
		{
			this._content = content;
			this._blockType = blockType;
			this._column = column;
			this.IsEncoded = encode;
			base.Line = lineNumber;
			base.VirtualPath = virtualPath;
		}

		// Token: 0x06001B97 RID: 7063 RVA: 0x0005703F File Offset: 0x0005523F
		internal CodeBlockBuilder(CodeBlockType blockType, string content, int lineNumber, int column, VirtualPath virtualPath)
			: this(blockType, content, lineNumber, column, virtualPath, false)
		{
		}

		// Token: 0x06001B98 RID: 7064 RVA: 0x0000298D File Offset: 0x00000B8D
		public override object BuildObject()
		{
			return null;
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06001B99 RID: 7065 RVA: 0x0005704F File Offset: 0x0005524F
		internal string Content
		{
			get
			{
				return this._content;
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06001B9A RID: 7066 RVA: 0x00057057 File Offset: 0x00055257
		public CodeBlockType BlockType
		{
			get
			{
				return this._blockType;
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06001B9B RID: 7067 RVA: 0x0005705F File Offset: 0x0005525F
		internal int Column
		{
			get
			{
				return this._column;
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06001B9C RID: 7068 RVA: 0x00057067 File Offset: 0x00055267
		// (set) Token: 0x06001B9D RID: 7069 RVA: 0x0005706F File Offset: 0x0005526F
		internal bool IsEncoded { get; private set; }

		// Token: 0x040018C0 RID: 6336
		protected CodeBlockType _blockType;

		// Token: 0x040018C1 RID: 6337
		protected string _content;

		// Token: 0x040018C2 RID: 6338
		private int _column;
	}
}
