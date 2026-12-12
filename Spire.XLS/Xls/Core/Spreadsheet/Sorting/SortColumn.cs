using System;
using System.Drawing;

namespace Spire.Xls.Core.Spreadsheet.Sorting
{
	// Token: 0x02000173 RID: 371
	public class SortColumn : ISortColumn
	{
		/// <summary>
		/// Represents the column to be sorted on.
		/// </summary>
		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x060011BA RID: 4538 RVA: 0x000AE10C File Offset: 0x000AD10C
		// (set) Token: 0x060011BB RID: 4539 RVA: 0x000AE150 File Offset: 0x000AD150
		public int Key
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ = value;
			}
		}

		/// <summary>
		/// Represents the sort by in the range.
		/// </summary>
		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x060011BC RID: 4540 RVA: 0x000AE194 File Offset: 0x000AD194
		// (set) Token: 0x060011BD RID: 4541 RVA: 0x000AE1D8 File Offset: 0x000AD1D8
		public SortComparsionType ComparsionType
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
			set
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
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Represents the sort order.
		/// </summary>
		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x060011BE RID: 4542 RVA: 0x000AE21C File Offset: 0x000AD21C
		// (set) Token: 0x060011BF RID: 4543 RVA: 0x000AE260 File Offset: 0x000AD260
		public OrderBy Order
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
			set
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
				this.ᜂ = value;
			}
		}

		/// <summary>
		/// Represents the color to sort. Throws exception when SortOn type is Values.
		/// </summary>
		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x060011C0 RID: 4544 RVA: 0x000AE2A4 File Offset: 0x000AD2A4
		// (set) Token: 0x060011C1 RID: 4545 RVA: 0x000AE2E8 File Offset: 0x000AD2E8
		public Color Color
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
				return this.ᜃ;
			}
			set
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
				this.ᜃ = value;
			}
		}

		/// <summary>
		/// Initialize the sort field.
		/// </summary>
		/// <param name="parent"></param>
		// Token: 0x060011C2 RID: 4546 RVA: 0x000AE32C File Offset: 0x000AD32C
		public SortColumn(SortColumns parent)
		{
			this.ᜄ = parent;
			this.ᜁ = SortComparsionType.Values;
		}

		// Token: 0x060011C3 RID: 4547 RVA: 0x000AE350 File Offset: 0x000AD350
		public void SetLevel(int level)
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
			this.ᜄ.ᜀ(this, level);
		}

		// Token: 0x04000E36 RID: 3638
		private int ᜀ;

		// Token: 0x04000E37 RID: 3639
		private bool[] \u25D9\u00A2\u009A\u0088;

		// Token: 0x04000E38 RID: 3640
		private SortComparsionType ᜁ;

		// Token: 0x04000E39 RID: 3641
		private OrderBy ᜂ;

		// Token: 0x04000E3A RID: 3642
		private Color ᜃ;

		// Token: 0x04000E3B RID: 3643
		private SortColumns ᜄ;
	}
}
