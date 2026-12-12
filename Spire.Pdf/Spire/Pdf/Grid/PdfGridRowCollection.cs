using System;
using System.Collections;
using System.Collections.Generic;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Grid
{
	// Token: 0x0200016F RID: 367
	public class PdfGridRowCollection : List<PdfGridRow>
	{
		// Token: 0x06000A52 RID: 2642 RVA: 0x000B6C04 File Offset: 0x000B5C04
		internal PdfGridRowCollection(PdfGrid A_0)
		{
			this.ᜀ = A_0;
		}

		/// <summary>
		/// Adds this instance.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06000A53 RID: 2643 RVA: 0x000B6C20 File Offset: 0x000B5C20
		public PdfGridRow Add()
		{
			PdfGridRow pdfGridRow;
			for (;;)
			{
				pdfGridRow = new PdfGridRow(this.ᜀ);
				pdfGridRow.Style = this.ᜀ.Style as PdfGridRowStyle;
				int num = 0;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num >= this.ᜀ.Columns.Count)
						{
							num2 = 1;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						case 1:
							goto IL_0093;
						default:
							goto IL_0093;
						}
						IL_00AD:
						num2 = 3;
						continue;
						IL_0093:
						if (false)
						{
						}
						pdfGridRow.Cells.ᜀ(new PdfGridCell());
						num++;
						goto IL_00AD;
					case 1:
						goto IL_0071;
					case 2:
						if (true)
						{
						}
						goto IL_004E;
					case 3:
						goto IL_004E;
					}
					break;
					IL_004E:
					num2 = 0;
				}
			}
			IL_0071:
			base.Add(pdfGridRow);
			return pdfGridRow;
		}

		/// <summary>
		/// Sets the span.
		/// </summary>
		/// <param name="rowIndex">Index of the row.</param>
		/// <param name="cellIndex">Index of the cell.</param>
		/// <param name="rowSpan">The row span.</param>
		/// <param name="colSpan">The col span.</param>
		// Token: 0x06000A54 RID: 2644 RVA: 0x000B6CF0 File Offset: 0x000B5CF0
		public void SetSpan(int rowIndex, int cellIndex, int rowSpan, int colSpan)
		{
			int num = 17;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00AE;
				case 1:
					if (cellIndex > this.ᜀ.Columns.Count)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AE;
						}
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					goto IL_00C4;
				case 3:
					goto IL_004C;
				}
				if (rowIndex > this.ᜀ.Rows.Count)
				{
					if (true)
					{
					}
					num2 = 3;
				}
				else
				{
					num2 = 1;
				}
			}
			IL_004C:
			throw new IndexOutOfRangeException(PdfNamedAction.b("ﶎﺐ\ue492\udc94練ﶘﺚ\ue59c", num));
			IL_00AE:
			throw new IndexOutOfRangeException(PdfNamedAction.b("\uec8e\uf490ﾒ璉\ude96\uf798ﾚ\uf89c\ue79e", num));
			IL_00C4:
			this.ᜀ.Rows[rowIndex].Cells[cellIndex].RowSpan = rowSpan;
			this.ᜀ.Rows[rowIndex].Cells[cellIndex].ColumnSpan = colSpan;
		}

		/// <summary>
		/// Applies the style.
		/// </summary>
		/// <param name="style">The style.</param>
		// Token: 0x06000A55 RID: 2645 RVA: 0x000B6E08 File Offset: 0x000B5E08
		public void ApplyStyle(PdfGridStyleBase style)
		{
			switch (0)
			{
			default:
			{
				int num = 1;
				List<PdfGridRow>.Enumerator enumerator3;
				for (;;)
				{
					List<PdfGridRow>.Enumerator enumerator;
					switch (num)
					{
					case 0:
						try
						{
							num = 3;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									if (!enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									PdfGridRow pdfGridRow = enumerator.Current;
									IEnumerator enumerator2 = pdfGridRow.Cells.GetEnumerator();
									num = 4;
									continue;
								}
								case 1:
									goto IL_01EA;
								case 2:
									goto IL_01DE;
								case 4:
									try
									{
										num = 0;
										for (;;)
										{
											switch (num)
											{
											case 1:
												num = 4;
												continue;
											case 2:
											{
												IEnumerator enumerator2;
												if (!enumerator2.MoveNext())
												{
													num = 1;
													continue;
												}
												PdfGridCell pdfGridCell = (PdfGridCell)enumerator2.Current;
												pdfGridCell.Style = style as PdfGridCellStyle;
												num = 3;
												continue;
											}
											case 4:
												goto IL_0190;
											}
											IL_016A:
											num = 2;
											continue;
											goto IL_016A;
										}
										IL_0190:
										break;
									}
									finally
									{
										for (;;)
										{
											IEnumerator enumerator2;
											IDisposable disposable = enumerator2 as IDisposable;
											num = 1;
											for (;;)
											{
												switch (num)
												{
												case 0:
													goto IL_01DB;
												case 1:
													if (disposable != null)
													{
														num = 2;
														continue;
													}
													goto IL_01DD;
												case 2:
													disposable.Dispose();
													num = 0;
													continue;
												}
												break;
											}
										}
										IL_01DB:
										IL_01DD:;
									}
									goto IL_01DE;
								}
								IL_00FE:
								num = 0;
								continue;
								goto IL_00FE;
								IL_01DE:
								num = 1;
							}
							IL_01EA:
							return;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_01FD;
					case 2:
						goto IL_01FD;
					case 3:
						enumerator3 = this.ᜀ.Rows.GetEnumerator();
						num = 4;
						continue;
					case 4:
						goto IL_0085;
					case 5:
						if (style is PdfGridRowStyle)
						{
							num = 3;
							continue;
						}
						return;
					}
					if (!(style is PdfGridCellStyle))
					{
						num = 5;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					IL_01FD:
					enumerator = this.ᜀ.Rows.GetEnumerator();
					if (true)
					{
					}
					num = 0;
				}
				IL_0085:
				try
				{
					num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							if (!enumerator3.MoveNext())
							{
								num = 3;
								continue;
							}
							PdfGridRow pdfGridRow2 = enumerator3.Current;
							pdfGridRow2.Style = style as PdfGridRowStyle;
							num = 2;
							continue;
						}
						case 3:
							num = 4;
							continue;
						case 4:
							goto IL_0294;
						}
						IL_026E:
						num = 0;
						continue;
						goto IL_026E;
					}
					IL_0294:;
				}
				finally
				{
					((IDisposable)enumerator3).Dispose();
				}
				return;
			}
			}
		}

		// Token: 0x04000AE9 RID: 2793
		private long \u2460\u00A1\u00A0\u0082;

		// Token: 0x04000AEA RID: 2794
		private long[] \u2609\u0091\u009B\u0096;

		// Token: 0x04000AEB RID: 2795
		private bool \u2593\u0081\u00A2\u0085;

		// Token: 0x04000AEC RID: 2796
		private bool[] \u2460\u0083\u00A3\u0090;

		// Token: 0x04000AED RID: 2797
		private int[] \u25D9\u00AB\u0084\u0082;

		// Token: 0x04000AEE RID: 2798
		private PdfGrid ᜀ;
	}
}
