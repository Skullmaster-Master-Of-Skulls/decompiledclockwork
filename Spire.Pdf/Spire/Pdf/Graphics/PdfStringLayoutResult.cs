using System;
using System.Drawing;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Layouter result.
	/// </summary>
	// Token: 0x02000F23 RID: 3875
	public class PdfStringLayoutResult
	{
		/// <summary>
		/// Gets the text which is not layouted
		/// </summary>
		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x06007334 RID: 29492 RVA: 0x005D6CDC File Offset: 0x005D5CDC
		public string Remainder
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

		/// <summary>
		/// Gets the actual layouted text bounds
		/// </summary>
		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x06007335 RID: 29493 RVA: 0x005D6D20 File Offset: 0x005D5D20
		public SizeF ActualSize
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
				return this.ᜂ;
			}
		}

		/// <summary>
		/// Gets layouted lines information.
		/// </summary>
		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x06007336 RID: 29494 RVA: 0x005D6D64 File Offset: 0x005D5D64
		public LineInfo[] Lines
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
				return this.ᜀ;
			}
		}

		/// <summary>
		/// Gets the height of the line.
		/// </summary>
		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x06007337 RID: 29495 RVA: 0x005D6DA8 File Offset: 0x005D5DA8
		public float LineHeight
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
				return this.ᜃ;
			}
		}

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x06007338 RID: 29496 RVA: 0x005D6DEC File Offset: 0x005D5DEC
		internal bool Empty
		{
			get
			{
				if (this.ᜀ != null)
				{
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0020;
						}
					}
					IL_0020:
					if (true)
					{
					}
					if (false)
					{
					}
					return this.ᜀ.Length == 0;
				}
				return true;
			}
		}

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x06007339 RID: 29497 RVA: 0x005D6E40 File Offset: 0x005D5E40
		internal int LineCount
		{
			get
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_007A;
					case 1:
						num = 0;
						continue;
					case 2:
						goto IL_005E;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005E;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							break;
						}
						break;
					}
					if (this.Empty)
					{
						num = 1;
					}
					else
					{
						num = 2;
					}
				}
				IL_005E:
				return this.ᜀ.Length;
				IL_007A:
				return 0;
			}
		}

		// Token: 0x04005ED4 RID: 24276
		private int \u2609\u009E\u0085\u008D;

		// Token: 0x04005ED5 RID: 24277
		private long \u25D8\u008D\u008Eª;

		// Token: 0x04005ED6 RID: 24278
		private long[] \u25D9\u00A4ª\u008B;

		// Token: 0x04005ED7 RID: 24279
		internal LineInfo[] ᜀ;

		// Token: 0x04005ED8 RID: 24280
		internal string ᜁ;

		// Token: 0x04005ED9 RID: 24281
		internal SizeF ᜂ;

		// Token: 0x04005EDA RID: 24282
		private int[] \u2609\u00A7\u0082\u00AD;

		// Token: 0x04005EDB RID: 24283
		private long \u2609\u0089\u008B\u00A3;

		// Token: 0x04005EDC RID: 24284
		internal float ᜃ;
	}
}
