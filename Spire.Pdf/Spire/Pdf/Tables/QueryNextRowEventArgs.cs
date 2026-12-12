using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Tables
{
	/// <summary>
	/// Represents arguments of the NextRow Event.
	/// </summary>
	// Token: 0x02000105 RID: 261
	public class QueryNextRowEventArgs : EventArgs
	{
		/// <summary>
		/// Gets or sets the row data.
		/// </summary>
		// Token: 0x17000287 RID: 647
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x000A9318 File Offset: 0x000A8318
		// (set) Token: 0x0600085F RID: 2143 RVA: 0x000A935C File Offset: 0x000A835C
		public string[] RowData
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
			set
			{
				int num = 10;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00B4;
					case 2:
						if (true)
						{
						}
						num2 = 3;
						continue;
					case 3:
						if (value != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_00D1;
					case 4:
						if (value.Length == this.ᜁ)
						{
							goto IL_00D1;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 5:
						num2 = 4;
						continue;
					}
					if (this.ᜁ == 0)
					{
						goto IL_00D1;
					}
					num2 = 2;
				}
				IL_00B4:
				throw new ArgumentException(PdfNamedAction.b("\udc87\ue289\ue98b꺍\uf48f\uf391\ue093\uf795뢗ﮙ\uee9b\uec9d솟\udba1蒣쾥\udba7誩슫솭쒯銱\udbb3킵颷캹풻\udbbd\ue0bf닁뛃꧅룇꿉뻋\ueecd볏럑뫓뇕곗닙\uf2db", num), PdfNamedAction.b("\uda87\ue589ﮋ쪍\uf18f\ue691\uf593", num));
				IL_00D1:
				this.ᜀ = value;
			}
		}

		/// <summary>
		/// Gets the column count.
		/// </summary>
		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000860 RID: 2144 RVA: 0x000A9444 File Offset: 0x000A8444
		public int ColumnCount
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
				return this.ᜁ;
			}
		}

		/// <summary>
		/// Gets the index of the row.
		/// </summary>
		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x000A9488 File Offset: 0x000A8488
		public int RowIndex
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

		// Token: 0x06000862 RID: 2146 RVA: 0x000A94CC File Offset: 0x000A84CC
		internal QueryNextRowEventArgs(int A_0, int A_1)
		{
			int num = 11;
			base..ctor();
			if (A_0 < 0)
			{
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uea88\ue48a\ue18c搜ﲐﶒ횔\uf896\uec98\uf59a\ue99c", num));
			}
			this.ᜁ = A_0;
			this.ᜂ = A_1;
		}

		// Token: 0x0400081B RID: 2075
		private string \u2593\u00A7\u0090\u009F;

		// Token: 0x0400081C RID: 2076
		private float \u25D9\u00A5\u0088\u0087;

		// Token: 0x0400081D RID: 2077
		private string[] ᜀ;

		// Token: 0x0400081E RID: 2078
		private string[] \u2609\u0086\u0093\u009C;

		// Token: 0x0400081F RID: 2079
		private int ᜁ;

		// Token: 0x04000820 RID: 2080
		private bool \u2460\u0081\u00A9\u00AD;

		// Token: 0x04000821 RID: 2081
		private int ᜂ;
	}
}
