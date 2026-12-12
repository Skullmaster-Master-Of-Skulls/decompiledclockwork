using System;
using System.Collections;
using System.Collections.Generic;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Grid
{
	// Token: 0x02000170 RID: 368
	public class PdfGridHeaderCollection : IEnumerable
	{
		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>
		/// <value></value>
		// Token: 0x1700031C RID: 796
		public PdfGridRow this[int index]
		{
			get
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						num = 3;
						continue;
					case 2:
						goto IL_007B;
					case 3:
						if (index >= this.Count)
						{
							num = 2;
							continue;
						}
						goto IL_007D;
					}
					IL_0020:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0020;
					default:
						if (false)
						{
						}
						if (index < 0)
						{
							goto IL_005C;
						}
						num = 1;
						break;
					}
				}
				IL_005C:
				throw new IndexOutOfRangeException();
				IL_007B:
				goto IL_005C;
				IL_007D:
				return this.ᜁ[index];
			}
		}

		/// <summary>
		/// Gets the count.
		/// </summary>
		/// <value>The count.</value>
		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000A57 RID: 2647 RVA: 0x000B71A0 File Offset: 0x000B61A0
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

		// Token: 0x06000A58 RID: 2648 RVA: 0x000B71E8 File Offset: 0x000B61E8
		public PdfGridHeaderCollection(PdfGrid grid)
		{
			this.ᜀ = grid;
			this.ᜁ = new List<PdfGridRow>();
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x000B7218 File Offset: 0x000B6218
		internal void ᜀ(PdfGridRow A_0)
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
			this.ᜁ.Add(A_0);
		}

		/// <summary>
		/// Adds the specified count.
		/// </summary>
		/// <param name="count">The count.</param>
		// Token: 0x06000A5A RID: 2650 RVA: 0x000B7260 File Offset: 0x000B6260
		public PdfGridRow[] Add(int count)
		{
			for (;;)
			{
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00B7;
					case 1:
						goto IL_00D1;
					case 2:
						goto IL_00B7;
					case 3:
					{
						if (num >= count)
						{
							num2 = 1;
							continue;
						}
						PdfGridRow pdfGridRow = new PdfGridRow(this.ᜀ);
						int num3 = 0;
						goto IL_00AA;
					}
					case 4:
						goto IL_0074;
					case 5:
						goto IL_0074;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AA;
						default:
						{
							if (false)
							{
							}
							PdfGridRow pdfGridRow;
							this.ᜁ.Add(pdfGridRow);
							num++;
							num2 = 2;
							continue;
						}
						}
						break;
					case 7:
					{
						int num3;
						if (num3 >= this.ᜀ.Columns.Count)
						{
							num2 = 6;
							continue;
						}
						PdfGridRow pdfGridRow;
						pdfGridRow.Cells.ᜀ(new PdfGridCell());
						num3++;
						num2 = 4;
						continue;
					}
					}
					break;
					IL_0074:
					num2 = 7;
					continue;
					IL_00AA:
					num2 = 5;
					continue;
					IL_00B7:
					num2 = 3;
				}
			}
			IL_00D1:
			if (true)
			{
			}
			return this.ᜁ.ToArray();
		}

		/// <summary>
		/// Clears this instance.
		/// </summary>
		// Token: 0x06000A5B RID: 2651 RVA: 0x000B7378 File Offset: 0x000B6378
		public void Clear()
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
			this.ᜁ.Clear();
		}

		/// <summary>
		/// Applies the style.
		/// </summary>
		/// <param name="style">The style.</param>
		// Token: 0x06000A5C RID: 2652 RVA: 0x000B73C0 File Offset: 0x000B63C0
		public void ApplyStyle(PdfGridStyleBase style)
		{
			switch (0)
			{
			default:
			{
				int num = 2;
				IEnumerator enumerator;
				for (;;)
				{
					IEnumerator enumerator3;
					switch (num)
					{
					case 0:
						enumerator = this.ᜀ.Headers.GetEnumerator();
						num = 3;
						continue;
					case 1:
						if (style is PdfGridRowStyle)
						{
							num = 0;
							continue;
						}
						return;
					case 3:
						goto IL_0074;
					case 4:
						try
						{
							num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
									try
									{
										num = 4;
										for (;;)
										{
											switch (num)
											{
											case 1:
											{
												IEnumerator enumerator2;
												if (!enumerator2.MoveNext())
												{
													num = 2;
													continue;
												}
												PdfGridCell pdfGridCell = (PdfGridCell)enumerator2.Current;
												pdfGridCell.Style = style as PdfGridCellStyle;
												num = 0;
												continue;
											}
											case 2:
												num = 3;
												continue;
											case 3:
												goto IL_0182;
											}
											IL_015C:
											num = 1;
											continue;
											goto IL_015C;
										}
										IL_0182:
										break;
									}
									finally
									{
										for (;;)
										{
											IDisposable disposable;
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												break;
											default:
											{
												if (false)
												{
												}
												IEnumerator enumerator2;
												disposable = enumerator2 as IDisposable;
												break;
											}
											}
											num = 2;
											for (;;)
											{
												switch (num)
												{
												case 0:
													disposable.Dispose();
													num = 1;
													continue;
												case 1:
													goto IL_01E9;
												case 2:
													if (disposable != null)
													{
														num = 0;
														continue;
													}
													goto IL_01EB;
												}
												break;
											}
										}
										IL_01E9:
										IL_01EB:;
									}
									goto IL_01EC;
								case 1:
									goto IL_01F8;
								case 2:
								{
									if (!enumerator3.MoveNext())
									{
										num = 4;
										continue;
									}
									PdfGridRow pdfGridRow = (PdfGridRow)enumerator3.Current;
									IEnumerator enumerator2 = pdfGridRow.Cells.GetEnumerator();
									num = 0;
									continue;
								}
								case 4:
									goto IL_01EC;
								}
								IL_00F1:
								num = 2;
								continue;
								goto IL_00F1;
								IL_01EC:
								num = 1;
							}
							IL_01F8:
							return;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable2 = enumerator3 as IDisposable;
								num = 0;
								for (;;)
								{
									switch (num)
									{
									case 0:
										if (disposable2 != null)
										{
											num = 1;
											continue;
										}
										goto IL_0244;
									case 1:
										disposable2.Dispose();
										num = 2;
										continue;
									case 2:
										goto IL_0242;
									}
									break;
								}
							}
							IL_0242:
							IL_0244:;
						}
						goto IL_0245;
					case 5:
						if (true)
						{
						}
						goto IL_0245;
					}
					if (style is PdfGridCellStyle)
					{
						num = 5;
						continue;
					}
					num = 1;
					continue;
					IL_0245:
					enumerator3 = this.ᜀ.Headers.GetEnumerator();
					num = 4;
				}
				IL_0074:
				try
				{
					num = 3;
					for (;;)
					{
						switch (num)
						{
						case 1:
						{
							if (!enumerator.MoveNext())
							{
								num = 4;
								continue;
							}
							PdfGridRow pdfGridRow2 = (PdfGridRow)enumerator.Current;
							pdfGridRow2.Style = style as PdfGridRowStyle;
							num = 0;
							continue;
						}
						case 2:
							goto IL_02D9;
						case 4:
							num = 2;
							continue;
						}
						IL_02B3:
						num = 1;
						continue;
						goto IL_02B3;
					}
					IL_02D9:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable3 = enumerator as IDisposable;
						num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0321;
							case 1:
								disposable3.Dispose();
								num = 0;
								continue;
							case 2:
								if (disposable3 != null)
								{
									num = 1;
									continue;
								}
								goto IL_0323;
							}
							break;
						}
					}
					IL_0321:
					IL_0323:;
				}
				return;
			}
			}
		}

		// Token: 0x06000A5D RID: 2653 RVA: 0x000B7740 File Offset: 0x000B6740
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
			return new PdfGridHeaderCollection.ᜀ(this);
		}

		// Token: 0x04000AEF RID: 2799
		private PdfGrid ᜀ;

		// Token: 0x04000AF0 RID: 2800
		private List<PdfGridRow> ᜁ = new List<PdfGridRow>();

		// Token: 0x02000171 RID: 369
		private struct ᜀ : IEnumerator
		{
			// Token: 0x06000A5E RID: 2654 RVA: 0x000B7788 File Offset: 0x000B6788
			internal ᜀ(PdfGridHeaderCollection A_0)
			{
				int num = 14;
				if (A_0 == null)
				{
					throw new ArgumentNullException(PdfNamedAction.b("ﺋ\ue18d\ue78f톑ﮓ歹\uf497ﾙﾛ\uea9d즟춡쪣", num));
				}
				this.ᜀ = A_0;
				this.ᜁ = -1;
			}

			// Token: 0x06000A5F RID: 2655 RVA: 0x000B77C8 File Offset: 0x000B67C8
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

			// Token: 0x06000A60 RID: 2656 RVA: 0x000B781C File Offset: 0x000B681C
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

			// Token: 0x06000A61 RID: 2657 RVA: 0x000B7878 File Offset: 0x000B6878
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

			// Token: 0x06000A62 RID: 2658 RVA: 0x000B78BC File Offset: 0x000B68BC
			private void ᜀ()
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜁ >= this.ᜀ.Count)
						{
							if (true)
							{
							}
							num = 3;
							continue;
						}
						return;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0045;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 2:
						num = 0;
						continue;
					case 3:
						goto IL_008A;
					}
					goto IL_003C;
					IL_0045:
					num = 2;
					continue;
					IL_003C:
					if (this.ᜁ >= 0)
					{
						goto IL_0045;
					}
					break;
				}
				IL_0059:
				throw new IndexOutOfRangeException();
				IL_008A:
				goto IL_0059;
			}

			// Token: 0x04000AF1 RID: 2801
			private PdfGridHeaderCollection ᜀ;

			// Token: 0x04000AF2 RID: 2802
			private int ᜁ;
		}
	}
}
