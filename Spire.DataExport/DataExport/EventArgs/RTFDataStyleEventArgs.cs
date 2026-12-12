using System;
using Spire.DataExport.RTF;

namespace Spire.DataExport.EventArgs
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000193 RID: 403
	public class RTFDataStyleEventArgs : EventArgs
	{
		// Token: 0x06000B1F RID: 2847 RVA: 0x000731EC File Offset: 0x000721EC
		public RTFDataStyleEventArgs(int Row, int Col, RTFStyle Style)
		{
			this.ᜀ = Row;
			this.ᜁ = Col;
			this.ᜂ = Style;
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000B20 RID: 2848 RVA: 0x00073214 File Offset: 0x00072214
		public int Row
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜀ;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000B21 RID: 2849 RVA: 0x00073258 File Offset: 0x00072258
		public int Col
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜁ;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000B22 RID: 2850 RVA: 0x0007329C File Offset: 0x0007229C
		public RTFStyle Style
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜂ;
			}
		}

		// Token: 0x04000885 RID: 2181
		private float \u25D8ª\u00A1\u009E;

		// Token: 0x04000886 RID: 2182
		private string \u25D9\u00AD\u0080\u008F;

		// Token: 0x04000887 RID: 2183
		private byte \u25D9\u0081\u00A3\u0092;

		// Token: 0x04000888 RID: 2184
		private int ᜀ;

		// Token: 0x04000889 RID: 2185
		private string[] \u25D8\u00AD\u0099\u0082;

		// Token: 0x0400088A RID: 2186
		private int \u25D8\u009C\u00A5\u0086;

		// Token: 0x0400088B RID: 2187
		private byte \u25D9\u00A2\u0088\u0097;

		// Token: 0x0400088C RID: 2188
		private int ᜁ;

		// Token: 0x0400088D RID: 2189
		private RTFStyle ᜂ;
	}
}
