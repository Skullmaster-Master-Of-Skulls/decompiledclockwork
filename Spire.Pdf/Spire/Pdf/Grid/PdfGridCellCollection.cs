using System;
using System.Collections;
using System.Collections.Generic;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Grid
{
	// Token: 0x02000176 RID: 374
	public class PdfGridCellCollection : IEnumerable
	{
		// Token: 0x06000ABD RID: 2749 RVA: 0x000BC9D0 File Offset: 0x000BB9D0
		internal PdfGridCellCollection(PdfGridRow A_0)
		{
			this.ᜀ = A_0;
		}

		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>
		/// <value></value>
		// Token: 0x1700033B RID: 827
		public PdfGridCell this[int index]
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_007B;
					case 1:
						goto IL_003C;
					case 3:
						if (index < this.Count)
						{
							goto IL_007D;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003C;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					if (true)
					{
					}
					if (index >= 0)
					{
						num = 1;
						continue;
					}
					break;
					IL_003C:
					num = 3;
				}
				IL_0036:
				throw new IndexOutOfRangeException();
				IL_007B:
				goto IL_0036;
				IL_007D:
				return this.ᜁ[index];
			}
		}

		/// <summary>
		/// Gets the count.
		/// </summary>
		/// <value>The count.</value>
		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x000BCA90 File Offset: 0x000BBA90
		public int Count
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
				return this.ᜁ.Count;
			}
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x000BCAD8 File Offset: 0x000BBAD8
		internal PdfGridCell ᜀ()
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
			PdfGridCell pdfGridCell = new PdfGridCell();
			pdfGridCell.Style = this.ᜀ.Style as PdfGridCellStyle;
			this.ᜀ(pdfGridCell);
			return pdfGridCell;
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x000BCB38 File Offset: 0x000BBB38
		internal void ᜀ(PdfGridCell A_0)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0044;
						}
					}
					IL_0044:
					if (false)
					{
					}
					A_0.Style = this.ᜀ.Style as PdfGridCellStyle;
					if (true)
					{
					}
					num = 1;
					continue;
				case 1:
					goto IL_007A;
				}
				if (A_0.Style != null)
				{
					break;
				}
				num = 0;
			}
			IL_007A:
			A_0.Row = this.ᜀ;
			this.ᜁ.Add(A_0);
		}

		/// <summary>
		/// Returns the index of a particular cell in the collection.
		/// </summary>
		/// <param name="cell">The cell.</param>
		/// <returns></returns>
		// Token: 0x06000AC2 RID: 2754 RVA: 0x000BCBDC File Offset: 0x000BBBDC
		public int IndexOf(PdfGridCell cell)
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
			return this.ᜁ.IndexOf(cell);
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x000BCC24 File Offset: 0x000BBC24
		public IEnumerator GetEnumerator()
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
			return new PdfGridCellCollection.ᜀ(this);
		}

		// Token: 0x04000B19 RID: 2841
		private PdfGridRow ᜀ;

		// Token: 0x04000B1A RID: 2842
		private List<PdfGridCell> ᜁ = new List<PdfGridCell>();

		// Token: 0x02000177 RID: 375
		private struct ᜀ : IEnumerator
		{
			// Token: 0x06000AC4 RID: 2756 RVA: 0x000BCC6C File Offset: 0x000BBC6C
			internal ᜀ(PdfGridCellCollection A_0)
			{
				int num = 19;
				if (A_0 == null)
				{
					throw new ArgumentNullException(PdfNamedAction.b("\uf290ﲒ璉\ue296\uf498\uf59a\ude9c\uf09e춠쾢삤쒦\udda8슪슬솮", num));
				}
				this.ᜀ = A_0;
				this.ᜁ = -1;
			}

			// Token: 0x06000AC5 RID: 2757 RVA: 0x000BCCAC File Offset: 0x000BBCAC
			public object ᜂ()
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
				this.ᜀ();
				return this.ᜀ[this.ᜁ];
			}

			// Token: 0x06000AC6 RID: 2758 RVA: 0x000BCD00 File Offset: 0x000BBD00
			public bool ᜁ()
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
				this.ᜁ++;
				return this.ᜁ < this.ᜀ.Count;
			}

			// Token: 0x06000AC7 RID: 2759 RVA: 0x000BCD5C File Offset: 0x000BBD5C
			public void ᜃ()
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
				this.ᜁ = -1;
			}

			// Token: 0x06000AC8 RID: 2760 RVA: 0x000BCDA0 File Offset: 0x000BBDA0
			private void ᜀ()
			{
				for (;;)
				{
					IL_0000:
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							goto IL_008A;
						case 2:
							if (this.ᜁ >= this.ᜀ.Count)
							{
								if (true)
								{
								}
								num = 1;
								continue;
							}
							return;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
								if (false)
								{
								}
								num = 2;
								continue;
							}
							break;
						}
						if (this.ᜁ < 0)
						{
							goto IL_0059;
						}
						num = 3;
					}
				}
				IL_0059:
				throw new IndexOutOfRangeException();
				IL_008A:
				goto IL_0059;
			}

			// Token: 0x04000B1B RID: 2843
			private PdfGridCellCollection ᜀ;

			// Token: 0x04000B1C RID: 2844
			private int ᜁ;
		}
	}
}
