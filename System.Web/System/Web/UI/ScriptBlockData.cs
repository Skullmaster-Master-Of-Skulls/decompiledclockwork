using System;

namespace System.Web.UI
{
	// Token: 0x02000316 RID: 790
	internal class ScriptBlockData : SourceLineInfo
	{
		// Token: 0x060024F1 RID: 9457 RVA: 0x0007A1F8 File Offset: 0x000783F8
		internal ScriptBlockData(int line, int column, string virtualPath)
		{
			base.Line = line;
			this.Column = column;
			base.VirtualPath = virtualPath;
		}

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x060024F2 RID: 9458 RVA: 0x0007A215 File Offset: 0x00078415
		// (set) Token: 0x060024F3 RID: 9459 RVA: 0x0007A21D File Offset: 0x0007841D
		internal int Column
		{
			get
			{
				return this._column;
			}
			set
			{
				this._column = value;
			}
		}

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x060024F4 RID: 9460 RVA: 0x0007A226 File Offset: 0x00078426
		// (set) Token: 0x060024F5 RID: 9461 RVA: 0x0007A22E File Offset: 0x0007842E
		internal string Script
		{
			get
			{
				return this._script;
			}
			set
			{
				this._script = value;
			}
		}

		// Token: 0x04001D59 RID: 7513
		protected string _script;

		// Token: 0x04001D5A RID: 7514
		private int _column;
	}
}
