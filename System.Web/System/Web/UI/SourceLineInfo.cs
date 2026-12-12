using System;

namespace System.Web.UI
{
	// Token: 0x02000313 RID: 787
	internal abstract class SourceLineInfo
	{
		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x060024E8 RID: 9448 RVA: 0x0007A188 File Offset: 0x00078388
		// (set) Token: 0x060024E9 RID: 9449 RVA: 0x0007A190 File Offset: 0x00078390
		internal string VirtualPath
		{
			get
			{
				return this._virtualPath;
			}
			set
			{
				this._virtualPath = value;
			}
		}

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x060024EA RID: 9450 RVA: 0x0007A199 File Offset: 0x00078399
		// (set) Token: 0x060024EB RID: 9451 RVA: 0x0007A1A1 File Offset: 0x000783A1
		internal int Line
		{
			get
			{
				return this._line;
			}
			set
			{
				this._line = value;
			}
		}

		// Token: 0x04001D51 RID: 7505
		private string _virtualPath;

		// Token: 0x04001D52 RID: 7506
		private int _line;
	}
}
