using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;
using Spire.Pdf.Grid;

// Token: 0x02000AF7 RID: 2807
internal class spr\u1A62 : spr\u232A
{
	// Token: 0x060057E1 RID: 22497 RVA: 0x00462CEC File Offset: 0x00461CEC
	internal PdfGrid ᜃ()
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
		return base.ᜂ() as PdfGrid;
	}

	// Token: 0x060057E2 RID: 22498 RVA: 0x00462D34 File Offset: 0x00461D34
	internal spr\u1A62(PdfGrid A_0)
		: base(A_0)
	{
	}

	// Token: 0x060057E3 RID: 22499 RVA: 0x00462D54 File Offset: 0x00461D54
	public void ᜀ(PdfCanvas A_0, PointF A_1)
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
		RectangleF rectangleF = new RectangleF(A_1, SizeF.Empty);
		this.ᜀ(A_0, rectangleF);
	}

	// Token: 0x060057E4 RID: 22500 RVA: 0x00462DA4 File Offset: 0x00461DA4
	public void ᜀ(PdfCanvas A_0, RectangleF A_1)
	{
		int num = 6;
		if (A_0 == null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ue383\uf485\ue987憎\ue48b\ue78d\uf38f\ue191", num));
			}
		}
		float width = A_0.ClientSize.Width;
		float x = A_1.X;
		PdfLayoutParams pdfLayoutParams = new PdfLayoutParams();
		pdfLayoutParams.Bounds = A_1;
		this.ᜀ = A_0;
		this.ᜀ(pdfLayoutParams);
	}

	// Token: 0x060057E5 RID: 22501 RVA: 0x00462E34 File Offset: 0x00461E34
	protected override PdfLayoutResult ᜀ(PdfLayoutParams A_0)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005B;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						this.ᜃ().ᜀ(this.ᜃ);
						this.ᜄ.Add(new int[]
						{
							0,
							this.ᜃ().Columns.Count - 1
						});
						num2 = 1;
						continue;
					}
					break;
				case 1:
					goto IL_0208;
				case 2:
					this.ᜂ = ((this.ᜁ != null) ? this.ᜁ.GetClientSize() : this.ᜀ.ClientSize);
					num2 = 4;
					continue;
				case 3:
					this.ᜃ.Width = ((A_0.Bounds.Width > 0f) ? A_0.Bounds.Width : this.ᜃ.Width);
					this.ᜈ = A_0.Bounds.Location;
					num2 = 7;
					continue;
				case 4:
					this.ᜀ = ((this.ᜁ != null) ? this.ᜁ.Canvas : this.ᜀ);
					this.ᜃ = new RectangleF(A_0.Bounds.Location, this.ᜀ.ClientSize);
					num2 = 3;
					continue;
				case 6:
					goto IL_0231;
				case 7:
					if (!this.ᜃ().Style.AllowHorizontalOverflow)
					{
						num2 = 0;
						continue;
					}
					this.ᜃ().ᜈ();
					this.ᜁ();
					num2 = 6;
					continue;
				case 8:
					goto IL_0059;
				}
				if (A_0 == null)
				{
					num2 = 8;
				}
				else
				{
					this.ᜀ(A_0.Format);
					this.ᜁ = A_0.Page;
					num2 = 2;
				}
			}
			IL_0059:
			IL_005B:
			throw new ArgumentNullException(PdfNamedAction.b("\uf887\ueb89ﺋ\uef8dﶏ", num));
			IL_0208:
			IL_0231:
			return this.ᜁ(A_0);
		}
		}
	}

	// Token: 0x060057E6 RID: 22502 RVA: 0x00463080 File Offset: 0x00462080
	private PdfGridLayoutResult ᜁ(PdfLayoutParams A_0)
	{
		switch (0)
		{
		default:
		{
			PdfGridLayoutResult pdfGridLayoutResult;
			for (;;)
			{
				PdfGridLayoutFormat pdfGridLayoutFormat = this.ᜀ(A_0.Format);
				PdfGridEndPageLayoutEventArgs e = null;
				pdfGridLayoutResult = null;
				Dictionary<PdfPageBase, int[]> dictionary = new Dictionary<PdfPageBase, int[]>();
				List<int[]>.Enumerator enumerator = this.ᜄ.GetEnumerator();
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0EFC;
					case 1:
						if (this.ᜃ().Style.HorizontalOverflowType == PdfHorizontalOverflowType.NextPage)
						{
							num = 0;
							continue;
						}
						goto IL_0F11;
					case 2:
						try
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								IL_0D68:
								num = 9;
								break;
							default:
								if (false)
								{
								}
								num = 8;
								break;
							}
							int[] array;
							for (;;)
							{
								IEnumerator enumerator4;
								switch (num)
								{
								case 0:
									if (A_0.Page != null)
									{
										num = 5;
										continue;
									}
									break;
								case 1:
									if (this.ᜄ.IndexOf(array) < this.ᜄ.Count - 1)
									{
										num = 15;
										continue;
									}
									break;
								case 3:
									goto IL_0EE9;
								case 4:
									try
									{
										num = 70;
										for (;;)
										{
											PdfGridRow pdfGridRow;
											float num5;
											int num7;
											float num9;
											spr\u1A62.ᜀ ᜀ;
											PdfGridLayoutResult pdfGridLayoutResult2;
											switch (num)
											{
											case 0:
											{
												bool flag = this.ᜀ(this.ᜁ, ref this.ᜃ, ref this.ᜇ);
												num = 44;
												continue;
											}
											case 1:
											{
												bool flag2 = true;
												num = 29;
												continue;
											}
											case 2:
											{
												int num2;
												int count;
												if (num2 < count)
												{
													num = 60;
													continue;
												}
												goto IL_0301;
											}
											case 3:
												if (pdfGridRow.Grid.IsChildGrid)
												{
													num = 28;
													continue;
												}
												goto IL_0852;
											case 4:
												goto IL_0C73;
											case 5:
												goto IL_0852;
											case 6:
											{
												int num3;
												if (num3 >= pdfGridRow.Cells.Count)
												{
													num = 21;
													continue;
												}
												PdfGridCell pdfGridCell = pdfGridRow.Cells[num3];
												float num4 = Math.Max(pdfGridCell.Width, pdfGridRow.Grid.Columns[num3].Width);
												RectangleF rectangleF;
												pdfGridCell.ᜁ(ref this.ᜀ, new RectangleF(rectangleF.Location, new SizeF(num4, rectangleF.Height)));
												rectangleF.X += num4;
												num3 += pdfGridCell.ColumnSpan - 1;
												num3++;
												num = 50;
												continue;
											}
											case 7:
												if (!this.ᜃ().AllowCrossPages)
												{
													num = 57;
													continue;
												}
												goto IL_0301;
											case 8:
												try
												{
													num = 4;
													for (;;)
													{
														switch (num)
														{
														case 0:
															num = 1;
															continue;
														case 1:
															goto IL_09AD;
														case 2:
														{
															IEnumerator enumerator2;
															if (!enumerator2.MoveNext())
															{
																num = 0;
																continue;
															}
															PdfGridRow pdfGridRow2 = (PdfGridRow)enumerator2.Current;
															this.ᜀ(pdfGridRow2);
															num = 3;
															continue;
														}
														}
														IL_0987:
														num = 2;
														continue;
														goto IL_0987;
													}
													IL_09AD:
													goto IL_0327;
												}
												finally
												{
													for (;;)
													{
														IEnumerator enumerator2;
														IDisposable disposable = enumerator2 as IDisposable;
														num = 0;
														for (;;)
														{
															switch (num)
															{
															case 0:
																if (disposable != null)
																{
																	num = 2;
																	continue;
																}
																goto IL_09FA;
															case 1:
																goto IL_09F8;
															case 2:
																disposable.Dispose();
																num = 1;
																continue;
															}
															break;
														}
													}
													IL_09F8:
													IL_09FA:;
												}
												goto IL_09FB;
											case 9:
											{
												PointF location;
												location.X += A_0.Bounds.X;
												num = 5;
												continue;
											}
											case 10:
												goto IL_08D8;
											case 11:
												num = 13;
												continue;
											case 13:
												if (!dictionary.ContainsKey(this.ᜁ))
												{
													num = 53;
													continue;
												}
												goto IL_0795;
											case 14:
												if (this.ᜁ != null)
												{
													num = 11;
													continue;
												}
												goto IL_0795;
											case 15:
												goto IL_08D8;
											case 16:
												num = 63;
												continue;
											case 17:
												if (pdfGridRow.Grid.ParentCell != null)
												{
													num = 9;
													continue;
												}
												goto IL_0852;
											case 18:
												if (pdfGridLayoutFormat.Layout != PdfLayoutType.OnePage)
												{
													num = 35;
													continue;
												}
												goto IL_07FC;
											case 19:
												num5 = this.ᜃ.Height;
												goto IL_0765;
											case 20:
												if (A_0.Page != this.ᜁ)
												{
													num = 72;
													continue;
												}
												goto IL_03FE;
											case 21:
												goto IL_03FE;
											case 22:
												num = 27;
												continue;
											case 23:
											{
												bool flag2;
												if (flag2)
												{
													num = 0;
													continue;
												}
												goto IL_07FC;
											}
											case 24:
												if (this.ᜃ().RepeatHeader)
												{
													num = 65;
													continue;
												}
												goto IL_0327;
											case 25:
												goto IL_05CF;
											case 26:
												if (this.ᜃ().AllowCrossPages)
												{
													num = 46;
													continue;
												}
												num = 7;
												continue;
											case 27:
												if (pdfGridRow.Grid.ParentCell != null)
												{
													num = 66;
													continue;
												}
												goto IL_03FE;
											case 28:
												num = 17;
												continue;
											case 29:
												goto IL_05CF;
											case 30:
												if (A_0.Page != this.ᜁ)
												{
													num = 64;
													continue;
												}
												break;
											case 31:
											{
												float num6;
												if (num6 == this.ᜃ.Y)
												{
													num = 1;
													continue;
												}
												bool flag2 = false;
												num = 25;
												continue;
											}
											case 32:
											{
												if (num7 >= pdfGridRow.Cells.Count)
												{
													num = 37;
													continue;
												}
												PdfGridCell pdfGridCell2 = pdfGridRow.Cells[num7];
												float num8 = Math.Max(pdfGridCell2.Width, pdfGridRow.Grid.Columns[num7].Width);
												PointF location;
												PdfCanvas canvas;
												pdfGridCell2.ᜁ(ref canvas, new RectangleF(location, new SizeF(num8, num9)));
												location.X += num8;
												num7 += pdfGridCell2.ColumnSpan - 1;
												num7++;
												num = 15;
												continue;
											}
											case 33:
												goto IL_0795;
											case 34:
												goto IL_05CF;
											case 35:
												num = 23;
												continue;
											case 36:
												if (pdfGridRow.NestedGridLayoutResult != null)
												{
													num = 52;
													continue;
												}
												break;
											case 37:
											{
												int num10;
												num10++;
												num = 4;
												continue;
											}
											case 38:
												goto IL_09FB;
											case 39:
												goto IL_0C73;
											case 40:
												goto IL_09FB;
											case 41:
											{
												List<PdfGridRow>.Enumerator enumerator3;
												if (!enumerator3.MoveNext())
												{
													num = 49;
													continue;
												}
												pdfGridRow = enumerator3.Current;
												int num2;
												num2++;
												float num6 = this.ᜃ.Y;
												num = 14;
												continue;
											}
											case 42:
												num = 48;
												continue;
											case 43:
												this.ᜈ.X = this.ᜃ.X;
												this.ᜁ = this.ᜁ(pdfGridLayoutFormat);
												this.ᜈ.Y = this.ᜃ.Y;
												this.ᜃ.X = this.ᜃ.X + this.ᜈ.X;
												num = 24;
												continue;
											case 44:
											{
												bool flag;
												if (!flag)
												{
													num = 43;
													continue;
												}
												goto IL_07FC;
											}
											case 45:
												if (pdfGridRow.Grid.IsChildGrid)
												{
													num = 22;
													continue;
												}
												goto IL_03FE;
											case 46:
											{
												this.ᜁ = this.ᜁ(pdfGridLayoutFormat);
												float num6 = this.ᜃ.Y;
												ᜀ = this.ᜀ(pdfGridRow);
												num = 58;
												continue;
											}
											case 47:
												if (!ᜀ.ᜀ())
												{
													num = 16;
													continue;
												}
												goto IL_09FB;
											case 48:
											{
												bool flag2;
												if (!flag2)
												{
													num = 51;
													continue;
												}
												goto IL_09FB;
											}
											case 49:
												num = 61;
												continue;
											case 50:
												goto IL_042F;
											case 51:
												num = 26;
												continue;
											case 52:
												this.ᜁ = pdfGridRow.NestedGridLayoutResult.Page;
												this.ᜀ = this.ᜁ.Canvas;
												this.ᜈ = pdfGridRow.NestedGridLayoutResult.Bounds.Location;
												this.ᜃ.Y = pdfGridRow.NestedGridLayoutResult.Bounds.Bottom;
												num = 30;
												continue;
											case 53:
												dictionary.Add(this.ᜁ, array);
												num = 33;
												continue;
											case 54:
												if (!ᜀ.ᜀ())
												{
													num = 68;
													continue;
												}
												goto IL_07FC;
											case 55:
												goto IL_042F;
											case 56:
											{
												int num2;
												int count;
												if (num2 < count)
												{
													num = 34;
													continue;
												}
												goto IL_09FB;
											}
											case 57:
												num = 2;
												continue;
											case 58:
												goto IL_05CF;
											case 59:
											{
												int num10;
												int num11;
												if (num10 >= num11 + 1)
												{
													num = 12;
													continue;
												}
												PdfSection section;
												PdfCanvas canvas = section[num10].Canvas;
												PointF location = pdfGridLayoutFormat.PaginateBounds.Location;
												num = 73;
												continue;
											}
											case 60:
												this.ᜁ = this.ᜁ(pdfGridLayoutFormat);
												num = 40;
												continue;
											case 61:
												goto IL_0CC6;
											case 62:
												goto IL_07FC;
											case 63:
												if (A_0.Page == null)
												{
													num = 38;
													continue;
												}
												pdfGridLayoutResult2 = this.ᜀ();
												num = 20;
												continue;
											case 64:
											{
												PdfSection section = this.ᜁ.Section;
												int num12 = section.ᜀ(A_0.Page) + 1;
												int num11 = section.ᜀ(this.ᜁ);
												int num10 = num12;
												num = 39;
												continue;
											}
											case 65:
											{
												IEnumerator enumerator2 = this.ᜃ().Headers.GetEnumerator();
												num = 8;
												continue;
											}
											case 66:
											{
												RectangleF rectangleF = new RectangleF(pdfGridLayoutFormat.PaginateBounds.Location, new SizeF(A_0.Bounds.Width, pdfGridLayoutResult2.Bounds.Height));
												rectangleF.X += A_0.Bounds.X;
												int num3 = 0;
												num = 55;
												continue;
											}
											case 67:
											{
												RectangleF bounds;
												num5 = bounds.Bottom;
												goto IL_0765;
											}
											case 68:
												num = 74;
												continue;
											case 69:
												num = 19;
												continue;
											case 71:
												num = 18;
												continue;
											case 72:
												num = 45;
												continue;
											case 73:
											{
												int num10;
												int num11;
												if (num10 != num11)
												{
													num = 69;
													continue;
												}
												RectangleF bounds = pdfGridRow.NestedGridLayoutResult.Bounds;
												num = 67;
												continue;
											}
											case 74:
												if (A_0.Page != null)
												{
													num = 71;
													continue;
												}
												goto IL_07FC;
											case 75:
												if (!e.Cancel)
												{
													num = 42;
													continue;
												}
												goto IL_09FB;
											}
											goto IL_02DE;
											IL_0301:
											num = 56;
											continue;
											IL_0327:
											this.ᜀ(pdfGridRow);
											num = 62;
											continue;
											IL_03FE:
											e = this.ᜀ(pdfGridLayoutResult2);
											num = 75;
											continue;
											IL_042F:
											num = 6;
											continue;
											IL_05CF:
											num = 47;
											continue;
											IL_0765:
											num9 = num5;
											num = 3;
											continue;
											IL_0795:
											ᜀ = this.ᜀ(pdfGridRow);
											num = 31;
											continue;
											IL_07FC:
											num = 36;
											continue;
											IL_0852:
											num7 = 0;
											num = 10;
											continue;
											IL_08D8:
											num = 32;
											continue;
											IL_09FB:
											num = 54;
											continue;
											IL_0BCC:
											num = 41;
											continue;
											IL_02DE:
											goto IL_0BCC;
											IL_0C73:
											num = 59;
										}
										IL_0CC6:
										goto IL_0145;
									}
									finally
									{
										List<PdfGridRow>.Enumerator enumerator3;
										((IDisposable)enumerator3).Dispose();
									}
									goto IL_0CD9;
									IL_0145:
									num = 1;
									continue;
								case 5:
									num = 10;
									continue;
								case 6:
									if (!enumerator.MoveNext())
									{
										num = 7;
										continue;
									}
									goto IL_0D4B;
								case 7:
									goto IL_0EDD;
								case 9:
									if (this.ᜀ(this.ᜁ, ref this.ᜃ, ref this.ᜇ))
									{
										num = 13;
										continue;
									}
									goto IL_0CD9;
								case 10:
									if (pdfGridLayoutFormat.Layout != PdfLayoutType.OnePage)
									{
										num = 14;
										continue;
									}
									break;
								case 11:
								{
									try
									{
										num = 3;
										for (;;)
										{
											switch (num)
											{
											case 0:
												goto IL_0E32;
											case 1:
												num = 0;
												continue;
											case 4:
											{
												if (!enumerator4.MoveNext())
												{
													num = 1;
													continue;
												}
												PdfGridRow pdfGridRow3 = (PdfGridRow)enumerator4.Current;
												this.ᜀ(pdfGridRow3);
												num = 2;
												continue;
											}
											}
											IL_0E0C:
											num = 4;
											continue;
											goto IL_0E0C;
										}
										IL_0E32:;
									}
									finally
									{
										for (;;)
										{
											IDisposable disposable2 = enumerator4 as IDisposable;
											num = 1;
											for (;;)
											{
												switch (num)
												{
												case 0:
													disposable2.Dispose();
													num = 2;
													continue;
												case 1:
													if (disposable2 != null)
													{
														num = 0;
														continue;
													}
													goto IL_0E7C;
												case 2:
													goto IL_0E7A;
												}
												break;
											}
										}
										IL_0E7A:
										IL_0E7C:;
									}
									int num2 = 0;
									int count = this.ᜃ().Rows.Count;
									List<PdfGridRow>.Enumerator enumerator3 = this.ᜃ().Rows.GetEnumerator();
									num = 4;
									continue;
								}
								case 12:
									goto IL_0EDD;
								case 13:
									pdfGridLayoutResult = new PdfGridLayoutResult(this.ᜁ, this.ᜃ);
									num = 12;
									continue;
								case 14:
									this.ᜁ = this.ᜁ(pdfGridLayoutFormat);
									num = 2;
									continue;
								case 15:
									num = 0;
									continue;
								}
								goto IL_0140;
								IL_0CD9:
								enumerator4 = this.ᜃ().Headers.GetEnumerator();
								num = 11;
								continue;
								IL_0D22:
								num = 6;
								continue;
								IL_0140:
								goto IL_0D22;
								IL_0EDD:
								num = 3;
							}
							IL_0D4B:
							array = enumerator.Current;
							this.ᜅ = array[0];
							this.ᜆ = array[1];
							goto IL_0D68;
							IL_0EE9:
							goto IL_008A;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0EFC;
						IL_008A:
						pdfGridLayoutResult = this.ᜀ();
						num = 3;
						continue;
					case 3:
						if (this.ᜃ().Style.AllowHorizontalOverflow)
						{
							num = 4;
							continue;
						}
						goto IL_0F11;
					case 4:
						if (true)
						{
						}
						num = 1;
						continue;
					case 5:
						goto IL_0F0F;
					}
					break;
					IL_0EFC:
					this.ᜀ(dictionary);
					num = 5;
				}
			}
			IL_0F0F:
			IL_0F11:
			this.ᜀ(pdfGridLayoutResult);
			return pdfGridLayoutResult;
		}
		}
	}

	// Token: 0x060057E7 RID: 22503 RVA: 0x0046400C File Offset: 0x0046300C
	private void ᜀ(Dictionary<PdfPageBase, int[]> A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				PdfDocumentBase document = this.ᜁ.Document;
				List<PdfPageBase> list = new List<PdfPageBase>();
				Dictionary<PdfPageBase, int[]>.KeyCollection.Enumerator enumerator = A_0.Keys.GetEnumerator();
				int num = 9;
				for (;;)
				{
					int num2;
					int num4;
					switch (num)
					{
					case 0:
					{
						if (num2 >= A_0.Count)
						{
							num = 8;
							continue;
						}
						PdfPageBase pdfPageBase = list[num2];
						num = 12;
						continue;
					}
					case 1:
						goto IL_0185;
					case 2:
					{
						PdfPageBase pdfPageBase;
						if (pdfPageBase is PdfNewPage)
						{
							num = 7;
							continue;
						}
						goto IL_0083;
					}
					case 3:
						goto IL_0185;
					case 4:
						goto IL_01AC;
					case 5:
						return;
					case 6:
					{
						int num3;
						if (num3 >= A_0.Count)
						{
							num = 5;
							continue;
						}
						num2 = num3;
						num4 = A_0.Count / this.ᜄ.Count;
						num = 3;
						continue;
					}
					case 7:
					{
						PdfPageBase pdfPageBase;
						document.Pages.ᜀ(pdfPageBase as PdfNewPage);
						num = 13;
						continue;
					}
					case 8:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
						{
							if (false)
							{
							}
							int num3;
							num3++;
							num = 4;
							continue;
						}
						}
						break;
					case 9:
					{
						try
						{
							num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									if (!enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									PdfPageBase pdfPageBase2 = enumerator.Current;
									pdfPageBase2.Section = null;
									list.Add(pdfPageBase2);
									document.Pages.Remove(pdfPageBase2);
									num = 1;
									continue;
								}
								case 2:
									goto IL_0172;
								case 3:
									num = 2;
									continue;
								}
								IL_014C:
								num = 0;
								continue;
								goto IL_014C;
							}
							IL_0172:
							goto IL_020F;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0185;
						IL_020F:
						int num3 = 0;
						num = 10;
						continue;
					}
					case 10:
						goto IL_01AC;
					case 11:
						num = 2;
						continue;
					case 12:
					{
						PdfPageBase pdfPageBase;
						if (document.Pages.IndexOf(pdfPageBase) == -1)
						{
							num = 11;
							continue;
						}
						goto IL_0083;
					}
					case 13:
						goto IL_0083;
					}
					break;
					IL_0083:
					num2 += num4;
					num = 1;
					continue;
					IL_0185:
					num = 0;
					continue;
					IL_01AC:
					num = 6;
				}
			}
			return;
		}
	}

	// Token: 0x060057E8 RID: 22504 RVA: 0x00464294 File Offset: 0x00463294
	private spr\u1A62.ᜀ ᜀ(PdfGridRow A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u1A62.ᜀ ᜀ;
			for (;;)
			{
				ᜀ = new spr\u1A62.ᜀ();
				float num = 0f;
				PointF empty = PointF.Empty;
				SizeF empty2 = SizeF.Empty;
				int num2 = 2;
				for (;;)
				{
					float num9;
					float num10;
					switch (num2)
					{
					case 0:
						try
						{
							num2 = 11;
							for (;;)
							{
								int num6;
								switch (num2)
								{
								case 0:
								{
									int num3;
									int num4;
									int num5;
									if (num3 >= num4 + num5)
									{
										num2 = 8;
										continue;
									}
									num += this.ᜃ().Rows[num3].Height;
									num2 = 15;
									continue;
								}
								case 1:
									num2 = 3;
									continue;
								case 2:
									goto IL_0439;
								case 3:
									goto IL_0660;
								case 4:
									goto IL_0439;
								case 5:
								{
									int num4;
									if (num6 >= this.ᜃ().Rows[num4].Cells.Count)
									{
										num2 = 1;
										continue;
									}
									num2 = 7;
									continue;
								}
								case 6:
									goto IL_03DA;
								case 7:
								{
									int num4;
									int num5;
									if (this.ᜃ().Rows[num4].Cells[num6].RowSpan == num5)
									{
										num2 = 13;
										continue;
									}
									goto IL_0674;
								}
								case 8:
									goto IL_0660;
								case 10:
									goto IL_03DA;
								case 12:
									num2 = 19;
									continue;
								case 13:
								{
									int num3;
									int num4;
									int num7 = num3 - num4;
									num2 = 18;
									continue;
								}
								case 14:
								{
									int num3;
									num -= this.ᜃ().Rows[num3].Height;
									num6 = 0;
									num2 = 4;
									continue;
								}
								case 15:
								{
									if (this.ᜃ.Y + num > this.ᜂ.Height)
									{
										num2 = 14;
										continue;
									}
									int num3;
									num3++;
									num2 = 10;
									continue;
								}
								case 16:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 12;
										continue;
									}
									PdfGridCell pdfGridCell = (PdfGridCell)enumerator.Current;
									int num5 = pdfGridCell.RowSpan;
									int num4;
									int num3 = num4;
									num2 = 6;
									continue;
								}
								case 17:
									goto IL_0674;
								case 18:
								{
									int num4;
									int num7;
									this.ᜃ().Rows[num4].Cells[num6].RowSpan = ((num7 == 0) ? 1 : num7);
									int num3;
									int num5;
									this.ᜃ().Rows[num3].Cells[num6].RowSpan = num5 - num7;
									this.ᜃ().Rows[num3].Cells[num6].StringFormat = this.ᜃ().Rows[num4].Cells[num6].StringFormat;
									this.ᜃ().Rows[num3].Cells[num6].Style = this.ᜃ().Rows[num4].Cells[num6].Style;
									this.ᜃ().Rows[num3].Cells[num6].ColumnSpan = this.ᜃ().Rows[num4].Cells[num6].ColumnSpan;
									this.ᜃ().Rows[num3].Cells[num6].Value = this.ᜃ().Rows[num4].Cells[num6].Value;
									this.ᜃ().Rows[num3 - 1].RowSpanExists = false;
									this.ᜃ().Rows[num3].Cells[num6].IsRowMergeContinue = false;
									this.ᜃ().Rows[num3].Cells[num6].IsRowMergeStart = true;
									num2 = 17;
									continue;
								}
								case 19:
									goto IL_0728;
								}
								goto IL_035E;
								IL_03DA:
								num2 = 0;
								continue;
								IL_0439:
								num2 = 5;
								continue;
								IL_0660:
								num = 0f;
								num2 = 9;
								continue;
								IL_0674:
								num6++;
								num2 = 2;
								continue;
								IL_068B:
								num2 = 16;
								continue;
								IL_035E:
								goto IL_068B;
							}
							IL_0728:
							goto IL_01AF;
						}
						finally
						{
							for (;;)
							{
								IL_0742:
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								for (;;)
								{
									num2 = 2;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											goto IL_0773;
										case 1:
											disposable.Dispose();
											num2 = 0;
											continue;
										case 2:
											if (disposable != null)
											{
												num2 = 1;
												continue;
											}
											goto IL_0791;
										}
										goto IL_0742;
									}
									IL_0773:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										goto IL_0789;
									}
								}
							}
							IL_0789:
							if (false)
							{
							}
							IL_0791:;
						}
						goto IL_0792;
					case 1:
						if (true)
						{
						}
						num2 = 13;
						continue;
					case 2:
						if (A_0.RowSpanExists)
						{
							num2 = 3;
							continue;
						}
						goto IL_01AF;
					case 3:
					{
						int num5 = 0;
						int num4 = this.ᜃ().Rows.IndexOf(A_0);
						IEnumerator enumerator2 = A_0.Cells.GetEnumerator();
						num2 = 19;
						continue;
					}
					case 4:
						return ᜀ;
					case 5:
						if (A_0.RowBreakHeight <= 0f)
						{
							num2 = 20;
							continue;
						}
						goto IL_08A9;
					case 6:
						num2 = 8;
						continue;
					case 7:
					{
						int num4;
						int num5;
						int num8;
						if (num8 >= num4 + num5)
						{
							num2 = 6;
							continue;
						}
						num += this.ᜃ().Rows[num8].Height;
						num8++;
						num2 = 18;
						continue;
					}
					case 8:
						if (num > this.ᜃ.Height)
						{
							num2 = 24;
							continue;
						}
						goto IL_01AF;
					case 9:
						if (this.ᜃ().AllowCrossPages)
						{
							num2 = 11;
							continue;
						}
						goto IL_0792;
					case 10:
						goto IL_01DC;
					case 11:
						ᜀ.ᜀ(true);
						this.ᜁ(ref ᜀ, A_0, num9);
						num2 = 4;
						continue;
					case 12:
						num2 = 9;
						continue;
					case 13:
						if (this.ᜃ.Y + num > this.ᜂ.Height)
						{
							num2 = 21;
							continue;
						}
						ᜀ.ᜀ(true);
						this.ᜀ(ref ᜀ, A_0, num9);
						num2 = 23;
						continue;
					case 14:
						return ᜀ;
					case 15:
						return ᜀ;
					case 16:
						if (num9 > this.ᜂ.Height)
						{
							num2 = 12;
							continue;
						}
						num2 = 25;
						continue;
					case 17:
						num10 = A_0.RowBreakHeight;
						goto IL_07B5;
					case 18:
						goto IL_01DC;
					case 19:
					{
						try
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num2 = 1;
										continue;
									}
									PdfGridCell pdfGridCell2 = (PdfGridCell)enumerator2.Current;
									int num5 = Math.Max(num5, pdfGridCell2.RowSpan);
									num2 = 4;
									continue;
								}
								case 1:
									num2 = 3;
									continue;
								case 3:
									goto IL_085B;
								}
								IL_080E:
								num2 = 0;
								continue;
								goto IL_080E;
							}
							IL_085B:
							goto IL_02BA;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator2;
								IDisposable disposable2 = enumerator2 as IDisposable;
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										if (disposable2 != null)
										{
											num2 = 1;
											continue;
										}
										goto IL_08A8;
									case 1:
										disposable2.Dispose();
										num2 = 2;
										continue;
									case 2:
										goto IL_08A6;
									}
									break;
								}
							}
							IL_08A6:
							IL_08A8:;
						}
						goto IL_08A9;
						IL_02BA:
						int num4;
						int num8 = num4;
						num2 = 10;
						continue;
					}
					case 20:
						num2 = 22;
						continue;
					case 21:
						goto IL_0197;
					case 22:
						num10 = A_0.Height;
						goto IL_07B5;
					case 23:
						return ᜀ;
					case 24:
					{
						num = 0f;
						IEnumerator enumerator = A_0.Cells.GetEnumerator();
						num2 = 0;
						continue;
					}
					case 25:
						if (this.ᜃ.Y + num9 <= this.ᜂ.Height)
						{
							num2 = 1;
							continue;
						}
						goto IL_0197;
					}
					break;
					IL_0197:
					ᜀ.ᜀ(false);
					num2 = 14;
					continue;
					IL_01AF:
					num2 = 5;
					continue;
					IL_01DC:
					num2 = 7;
					continue;
					IL_0792:
					ᜀ.ᜀ(false);
					this.ᜀ(ref ᜀ, A_0, num9);
					num2 = 15;
					continue;
					IL_07B5:
					num9 = num10;
					num2 = 16;
					continue;
					IL_08A9:
					num2 = 17;
				}
			}
			return ᜀ;
		}
		}
	}

	// Token: 0x060057E9 RID: 22505 RVA: 0x00464B98 File Offset: 0x00463B98
	private void ᜁ(ref spr\u1A62.ᜀ A_0, PdfGridRow A_1, float A_2)
	{
		switch (0)
		{
		default:
		{
			PointF location;
			for (;;)
			{
				location = this.ᜃ.Location;
				A_0.ᜀ(new RectangleF(location, SizeF.Empty));
				int num = 28;
				for (;;)
				{
					bool flag;
					int num2;
					SizeF sizeF;
					PdfStringLayoutResult pdfStringLayoutResult;
					bool flag2;
					switch (num)
					{
					case 0:
						flag = false;
						goto IL_036F;
					case 1:
						A_1.Cells[num2].FinishedDrawingCell = false;
						num = 24;
						continue;
					case 2:
						num = 4;
						continue;
					case 3:
						sizeF = new SizeF(this.ᜃ().Columns[num2].Width, ((double)this.ᜉ > 0.0) ? this.ᜉ : this.ᜂ.Height);
						num = 27;
						continue;
					case 4:
						if (this.ᜀ(A_1.Cells[num2].StringFormat))
						{
							num = 15;
							continue;
						}
						goto IL_04EA;
					case 5:
						if (num2 > this.ᜆ)
						{
							num = 26;
							continue;
						}
						num = 25;
						continue;
					case 6:
						goto IL_062A;
					case 7:
						flag = A_1.Cells[num2].ColumnSpan > 1;
						goto IL_036F;
					case 8:
						if (pdfStringLayoutResult != null)
						{
							num = 1;
							continue;
						}
						goto IL_05BA;
					case 9:
						goto IL_05BA;
					case 10:
						goto IL_062A;
					case 11:
						num = 8;
						continue;
					case 12:
						if (!flag2)
						{
							num = 22;
							continue;
						}
						goto IL_03F8;
					case 13:
						goto IL_03C9;
					case 14:
						goto IL_065C;
					case 15:
						A_1.Cells[num2].StringFormat = this.ᜃ().Columns[num2].Format;
						num = 20;
						continue;
					case 16:
						num = 7;
						continue;
					case 17:
						goto IL_03C9;
					case 18:
						goto IL_03F8;
					case 19:
						try
						{
							num = 9;
							for (;;)
							{
								float num3;
								switch (num)
								{
								case 1:
									A_1.RowBreakHeight = this.ᜃ.Y + A_2 - this.ᜂ.Height;
									num = 8;
									continue;
								case 2:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num = 12;
										continue;
									}
									PdfGridCell pdfGridCell = (PdfGridCell)enumerator.Current;
									num3 = pdfGridCell.ᜊ();
									num = 3;
									continue;
								}
								case 3:
									if (num3 == A_2)
									{
										num = 6;
										continue;
									}
									goto IL_01B6;
								case 4:
									goto IL_01C2;
								case 5:
									goto IL_02A4;
								case 6:
									num = 13;
									continue;
								case 7:
									A_1.RowBreakHeight = 0f;
									num = 0;
									continue;
								case 10:
								{
									PdfGridCell pdfGridCell;
									if (!(pdfGridCell.Value is PdfGrid))
									{
										num = 1;
										continue;
									}
									break;
								}
								case 11:
									num = 10;
									continue;
								case 12:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_01C2;
									default:
										if (false)
										{
										}
										num = 5;
										continue;
									}
									break;
								case 13:
								{
									PdfGridCell pdfGridCell;
									if (pdfGridCell.Value is PdfGrid)
									{
										num = 7;
										continue;
									}
									goto IL_01B6;
								}
								}
								IL_0175:
								num = 2;
								continue;
								goto IL_0175;
								IL_01B6:
								num = 4;
								continue;
								IL_01C2:
								if (num3 != A_2)
								{
									goto IL_0175;
								}
								num = 11;
							}
							IL_02A4:;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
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
										goto IL_02EC;
									case 2:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_02EE;
									}
									break;
								}
							}
							IL_02EC:
							IL_02EE:;
						}
						num2 = this.ᜅ;
						num = 6;
						continue;
					case 20:
						goto IL_04EA;
					case 21:
						if ((double)A_1.RowBreakHeight > 0.0)
						{
							num = 11;
							continue;
						}
						goto IL_05BA;
					case 22:
					{
						int num4 = 1;
						num = 17;
						continue;
					}
					case 23:
					{
						int num4;
						if (num4 >= A_1.Cells[num2].ColumnSpan)
						{
							num = 18;
							continue;
						}
						A_1.Cells[num2 + num4].IsCellMergeContinue = true;
						num4++;
						num = 13;
						continue;
					}
					case 24:
						A_1.Cells[num2].RemainingString = ((pdfStringLayoutResult.Remainder == null) ? string.Empty : pdfStringLayoutResult.Remainder);
						num = 9;
						continue;
					case 25:
						if (A_1.Cells[num2].ColumnSpan + num2 > this.ᜆ + 1)
						{
							num = 16;
							continue;
						}
						num = 0;
						continue;
					case 26:
						num = 14;
						continue;
					case 27:
						if (!this.ᜀ(this.ᜃ().Columns[num2].Format))
						{
							num = 2;
							continue;
						}
						goto IL_04EA;
					case 28:
					{
						this.ᜉ = ((A_1.RowBreakHeight > 0f) ? this.ᜂ.Height : 0f);
						A_1.RowBreakHeight = this.ᜃ.Y + A_2 - this.ᜂ.Height;
						IEnumerator enumerator = A_1.Cells.GetEnumerator();
						num = 19;
						continue;
					}
					case 29:
						A_0.ᜀ((!A_0.ᜀ()) ? A_0.ᜀ() : A_1.Cells[num2].FinishedDrawingCell);
						location.X += this.ᜃ().Columns[num2].Width;
						num2++;
						num = 10;
						continue;
					}
					break;
					IL_036F:
					flag2 = flag;
					num = 12;
					continue;
					IL_03C9:
					num = 23;
					continue;
					IL_03F8:
					num = 3;
					continue;
					IL_04EA:
					if (true)
					{
					}
					pdfStringLayoutResult = A_1.Cells[num2].ᜀ(this.ᜀ, new RectangleF(location, sizeF), flag2);
					num = 21;
					continue;
					IL_05BA:
					num = 29;
					continue;
					IL_062A:
					num = 5;
				}
			}
			IL_065C:
			this.ᜃ.Y = this.ᜃ.Y + (((double)this.ᜉ > 0.0) ? this.ᜉ : A_2);
			A_0.ᜀ(new RectangleF(A_0.ᜁ().Location, new SizeF(location.X, location.Y)));
			return;
		}
		}
	}

	// Token: 0x060057EA RID: 22506 RVA: 0x00465280 File Offset: 0x00464280
	private void ᜀ(ref spr\u1A62.ᜀ A_0, PdfGridRow A_1, float A_2)
	{
		switch (0)
		{
		default:
		{
			PointF location;
			for (;;)
			{
				location = this.ᜃ.Location;
				A_0.ᜀ(new RectangleF(location, SizeF.Empty));
				A_2 = this.ᜀ(A_1, A_2);
				int num = this.ᜅ;
				int num2 = 13;
				for (;;)
				{
					bool flag;
					PdfStringLayoutResult pdfStringLayoutResult;
					bool flag2;
					switch (num2)
					{
					case 0:
						flag = A_1.Cells[num].ColumnSpan > 1;
						goto IL_03A0;
					case 1:
						if (num > this.ᜆ + 1)
						{
							num2 = 32;
							continue;
						}
						num2 = 19;
						continue;
					case 2:
						num2 = 5;
						continue;
					case 3:
						if (A_1.Grid.Style.AllowHorizontalOverflow)
						{
							num2 = 20;
							continue;
						}
						goto IL_0197;
					case 4:
						if (!this.ᜀ(this.ᜃ().Columns[num].Format))
						{
							num2 = 8;
							continue;
						}
						goto IL_022C;
					case 5:
						if (pdfStringLayoutResult != null)
						{
							num2 = 17;
							continue;
						}
						goto IL_01F3;
					case 6:
						if (this.ᜆ < A_1.Cells.Count - 1)
						{
							num2 = 23;
							continue;
						}
						goto IL_0197;
					case 7:
						goto IL_0197;
					case 8:
						num2 = 14;
						continue;
					case 9:
						A_1.Cells[num].StringFormat = this.ᜃ().Columns[num].Format;
						num2 = 11;
						continue;
					case 10:
					{
						int num3 = 1;
						num2 = 15;
						continue;
					}
					case 11:
						goto IL_022C;
					case 12:
						goto IL_03C1;
					case 13:
						goto IL_0309;
					case 14:
						if (this.ᜀ(A_1.Cells[num].StringFormat))
						{
							num2 = 9;
							continue;
						}
						goto IL_022C;
					case 15:
						goto IL_03C1;
					case 16:
						if (A_1.Cells[num].ColumnSpan > this.ᜆ)
						{
							goto IL_0508;
						}
						goto IL_0197;
					case 17:
						num2 = 30;
						continue;
					case 18:
						if (A_1.RowOverflowIndex > 0)
						{
							num2 = 25;
							continue;
						}
						goto IL_01F3;
					case 19:
						flag = false;
						goto IL_03A0;
					case 20:
						num2 = 16;
						continue;
					case 21:
						if (A_1.Cells[num].ColumnSpan > this.ᜆ)
						{
							num2 = 2;
							continue;
						}
						goto IL_01F3;
					case 22:
						A_1.Cells[A_1.RowOverflowIndex + 1].Value = pdfStringLayoutResult.ᜁ;
						A_1.Cells[A_1.RowOverflowIndex + 1].StringFormat = A_1.Cells[num].StringFormat;
						A_1.Cells[A_1.RowOverflowIndex + 1].Style = A_1.Cells[num].Style;
						num2 = 36;
						continue;
					case 23:
						A_1.RowOverflowIndex = this.ᜆ;
						num2 = 7;
						continue;
					case 24:
						goto IL_032D;
					case 25:
						num2 = 21;
						continue;
					case 26:
						if (!flag2)
						{
							num2 = 10;
							continue;
						}
						goto IL_03F2;
					case 27:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0508;
						default:
							if (false)
							{
							}
							num2 = 6;
							continue;
						}
						break;
					case 28:
						num2 = 18;
						continue;
					case 29:
						if (num > this.ᜆ)
						{
							num2 = 24;
							continue;
						}
						num2 = 1;
						continue;
					case 30:
						if (pdfStringLayoutResult.ᜁ != null)
						{
							num2 = 22;
							continue;
						}
						goto IL_01F3;
					case 31:
						goto IL_03F2;
					case 32:
						num2 = 0;
						continue;
					case 33:
						if (A_1.Grid.Style.AllowHorizontalOverflow)
						{
							num2 = 28;
							continue;
						}
						goto IL_01F3;
					case 34:
					{
						int num3;
						if (num3 >= A_1.Cells[num].ColumnSpan)
						{
							num2 = 31;
							continue;
						}
						A_1.Cells[num + num3].IsCellMergeContinue = true;
						num3++;
						num2 = 12;
						continue;
					}
					case 35:
						goto IL_0309;
					case 36:
						goto IL_01F3;
					}
					break;
					IL_0197:
					if (true)
					{
					}
					SizeF sizeF;
					pdfStringLayoutResult = A_1.Cells[num].ᜀ(this.ᜀ, new RectangleF(location, sizeF), flag2);
					num2 = 33;
					continue;
					IL_01F3:
					location.X += this.ᜃ().Columns[num].Width;
					num++;
					num2 = 35;
					continue;
					IL_022C:
					num2 = 3;
					continue;
					IL_0309:
					num2 = 29;
					continue;
					IL_03A0:
					flag2 = flag;
					num2 = 26;
					continue;
					IL_03C1:
					num2 = 34;
					continue;
					IL_03F2:
					sizeF = new SizeF(this.ᜃ().Columns[num].Width, A_2);
					num2 = 4;
					continue;
					IL_0508:
					num2 = 27;
				}
			}
			IL_032D:
			this.ᜃ.Y = this.ᜃ.Y + A_2;
			A_0.ᜀ(new RectangleF(A_0.ᜁ().Location, new SizeF(location.X, location.Y)));
			return;
		}
		}
	}

	// Token: 0x060057EB RID: 22507 RVA: 0x00465848 File Offset: 0x00464848
	private float ᜀ(PdfGridRow A_0, float A_1)
	{
		float num;
		for (;;)
		{
			num = 0f;
			int num2 = this.ᜅ;
			int num3 = 6;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B6;
					default:
						goto IL_00E1;
					}
					break;
				case 1:
					if (num2 > this.ᜆ)
					{
						goto IL_00B6;
					}
					num3 = 4;
					continue;
				case 2:
					num = Math.Max(num, A_0.Cells[num2].ᜊ());
					num3 = 3;
					continue;
				case 3:
					goto IL_0045;
				case 4:
					if (!string.IsNullOrEmpty(A_0.Cells[num2].RemainingString))
					{
						num3 = 2;
						continue;
					}
					goto IL_0045;
				case 5:
					goto IL_00A2;
				case 6:
					goto IL_00A2;
				}
				break;
				IL_0045:
				num2++;
				num3 = 5;
				continue;
				IL_00A2:
				num3 = 1;
				continue;
				IL_00B6:
				num3 = 0;
			}
		}
		IL_00E1:
		if (false)
		{
		}
		return Math.Max(A_1, num);
	}

	// Token: 0x060057EC RID: 22508 RVA: 0x00465944 File Offset: 0x00464944
	private bool ᜀ(PdfPageBase A_0, ref RectangleF A_1, ref int A_2)
	{
		bool flag;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				flag = false;
				break;
			}
			int num = 1;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					return flag;
				case 1:
					if (base.ᜂ().RaiseBeginPageLayout)
					{
						num = 2;
						continue;
					}
					return flag;
				case 2:
				{
					PdfGridBeginPageLayoutEventArgs e = new PdfGridBeginPageLayoutEventArgs(A_1, A_0, A_2);
					base.ᜂ().ᜀ(e);
					flag = e.Cancel;
					A_1 = e.Bounds;
					A_2 = e.StartRowIndex;
					num = 0;
					continue;
				}
				}
				break;
			}
		}
		return flag;
	}

	// Token: 0x060057ED RID: 22509 RVA: 0x004659F8 File Offset: 0x004649F8
	private PdfGridEndPageLayoutEventArgs ᜀ(PdfLayoutResult A_0)
	{
		PdfGridEndPageLayoutEventArgs e;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				e = new PdfGridEndPageLayoutEventArgs(A_0);
				break;
			}
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (base.ᜂ().RaiseEndPageLayout)
					{
						num = 1;
						continue;
					}
					return e;
				case 1:
					base.ᜂ().ᜀ(e);
					num = 2;
					continue;
				case 2:
					return e;
				}
				break;
			}
		}
		return e;
	}

	// Token: 0x060057EE RID: 22510 RVA: 0x00465A84 File Offset: 0x00464A84
	private bool ᜀ(PdfStringFormat A_0)
	{
		PdfStringFormat pdfStringFormat;
		for (;;)
		{
			pdfStringFormat = new PdfStringFormat();
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0.MeasureTrailingSpaces == pdfStringFormat.MeasureTrailingSpaces)
					{
						num = 27;
						continue;
					}
					return false;
				case 1:
					num = 14;
					continue;
				case 2:
					if (A_0.Alignment == pdfStringFormat.Alignment)
					{
						num = 19;
						continue;
					}
					return false;
				case 3:
					num = 4;
					continue;
				case 4:
					if (A_0.SubSuperScript == pdfStringFormat.SubSuperScript)
					{
						num = 12;
						continue;
					}
					return false;
				case 5:
					if (A_0.HorizontalScalingFactor == pdfStringFormat.HorizontalScalingFactor)
					{
						num = 20;
						continue;
					}
					return false;
				case 6:
					num = 13;
					continue;
				case 7:
					if (A_0.CharacterSpacing == pdfStringFormat.CharacterSpacing)
					{
						goto IL_02D4;
					}
					return false;
				case 8:
					num = 0;
					continue;
				case 9:
					num = 25;
					continue;
				case 10:
					if (A_0.WordSpacing == pdfStringFormat.WordSpacing)
					{
						num = 16;
						continue;
					}
					return false;
				case 11:
					if (A_0.NoClip == pdfStringFormat.NoClip)
					{
						num = 22;
						continue;
					}
					return false;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02D4;
					default:
						if (false)
						{
						}
						num = 10;
						continue;
					}
					break;
				case 13:
					if (A_0.RightToLeft == pdfStringFormat.RightToLeft)
					{
						num = 3;
						continue;
					}
					return false;
				case 14:
					if (A_0.ClipPath == pdfStringFormat.ClipPath)
					{
						num = 18;
						continue;
					}
					return false;
				case 15:
					num = 26;
					continue;
				case 16:
					goto IL_0261;
				case 17:
					if (A_0.FirstLineIndent == pdfStringFormat.FirstLineIndent)
					{
						if (true)
						{
						}
						num = 21;
						continue;
					}
					return false;
				case 18:
					num = 17;
					continue;
				case 19:
					num = 7;
					continue;
				case 20:
					num = 23;
					continue;
				case 21:
					num = 5;
					continue;
				case 22:
					num = 24;
					continue;
				case 23:
					if (A_0.LineAlignment == pdfStringFormat.LineAlignment)
					{
						num = 9;
						continue;
					}
					return false;
				case 24:
					if (A_0.ParagraphIndent == pdfStringFormat.ParagraphIndent)
					{
						num = 6;
						continue;
					}
					return false;
				case 25:
					if (A_0.LineLimit == pdfStringFormat.LineLimit)
					{
						num = 15;
						continue;
					}
					return false;
				case 26:
					if (A_0.LineSpacing == pdfStringFormat.LineSpacing)
					{
						num = 8;
						continue;
					}
					return false;
				case 27:
					num = 11;
					continue;
				}
				break;
				IL_02D4:
				num = 1;
			}
		}
		IL_0261:
		return A_0.WordWrap == pdfStringFormat.WordWrap;
	}

	// Token: 0x060057EF RID: 22511 RVA: 0x00465DAC File Offset: 0x00464DAC
	private void ᜁ()
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				num = 0;
				int num2 = 0;
				float num3 = 0f;
				float width = this.ᜃ.Width;
				int num4 = 0;
				int num5 = 11;
				for (;;)
				{
					switch (num5)
					{
					case 0:
						goto IL_00B6;
					case 1:
						goto IL_0147;
					case 2:
						goto IL_0118;
					case 3:
						goto IL_00B6;
					case 4:
						goto IL_0072;
					case 5:
						if (num3 > width)
						{
							num5 = 12;
							continue;
						}
						goto IL_0187;
					case 6:
					{
						float num6;
						if (num6 <= width)
						{
							num5 = 10;
							continue;
						}
						goto IL_0072;
					}
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_013B;
						default:
						{
							if (true)
							{
							}
							if (false)
							{
							}
							int num7;
							if (num7 > num4)
							{
								num5 = 4;
								continue;
							}
							float num6;
							num6 += this.ᜃ().Columns[num7].Width;
							num5 = 6;
							continue;
						}
						}
						break;
					case 8:
						goto IL_0187;
					case 9:
						if (num4 >= this.ᜃ().Columns.Count)
						{
							goto IL_013B;
						}
						num3 += this.ᜃ().Columns[num4].Width;
						num5 = 5;
						continue;
					case 10:
					{
						int num7;
						num2 = num7;
						num7++;
						num5 = 3;
						continue;
					}
					case 11:
						goto IL_0118;
					case 12:
					{
						float num6 = 0f;
						int num7 = num;
						num5 = 0;
						continue;
					}
					}
					break;
					IL_0072:
					this.ᜄ.Add(new int[] { num, num2 });
					num = num2 + 1;
					num3 = 0f;
					num5 = 8;
					continue;
					IL_00B6:
					num5 = 7;
					continue;
					IL_0118:
					num5 = 9;
					continue;
					IL_013B:
					num5 = 1;
					continue;
					IL_0187:
					num4++;
					num5 = 2;
				}
			}
			IL_0147:
			this.ᜄ.Add(new int[]
			{
				num,
				this.ᜃ().Columns.Count - 1
			});
			return;
		}
		}
	}

	// Token: 0x060057F0 RID: 22512 RVA: 0x00465FE0 File Offset: 0x00464FE0
	public PdfNewPage ᜁ(PdfTextLayout A_0)
	{
		switch (0)
		{
		default:
		{
			PdfNewPage pdfNewPage;
			for (;;)
			{
				IL_0033:
				PdfSection section = this.ᜁ.Section;
				pdfNewPage = null;
				int num = section.ᜀ(this.ᜁ);
				for (;;)
				{
					int num2 = 5;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (A_0.PaginateBounds != RectangleF.Empty)
							{
								if (true)
								{
								}
								num2 = 2;
								continue;
							}
							goto IL_0164;
						case 1:
							pdfNewPage = section.ᜃ();
							num2 = 4;
							continue;
						case 2:
							this.ᜃ.X = A_0.PaginateBounds.X;
							this.ᜃ.Y = A_0.PaginateBounds.Y;
							this.ᜃ.Height = A_0.PaginateBounds.Size.Height;
							num2 = 6;
							continue;
						case 3:
							goto IL_006D;
						case 4:
							goto IL_006D;
						case 5:
							if (num == section.Count - 1)
							{
								num2 = 1;
								continue;
							}
							pdfNewPage = section[num + 1];
							num2 = 3;
							continue;
						case 6:
							goto IL_0162;
						}
						goto IL_0033;
						IL_006D:
						this.ᜀ = pdfNewPage.Canvas;
						this.ᜃ = new RectangleF(PointF.Empty, pdfNewPage.GetClientSize());
						num2 = 0;
					}
					IL_0164:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_017A;
					}
					IL_0162:
					goto IL_0164;
				}
			}
			IL_017A:
			if (false)
			{
			}
			return pdfNewPage;
		}
		}
	}

	// Token: 0x060057F1 RID: 22513 RVA: 0x00466170 File Offset: 0x00465170
	private PdfGridLayoutFormat ᜀ(PdfTextLayout A_0)
	{
		PdfGridLayoutFormat pdfGridLayoutFormat;
		for (;;)
		{
			IL_0024:
			pdfGridLayoutFormat = A_0 as PdfGridLayoutFormat;
			for (;;)
			{
				IL_002B:
				int num = 1;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						num = 4;
						continue;
					case 1:
						if (A_0 == null)
						{
							return pdfGridLayoutFormat;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002B;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					case 2:
						pdfGridLayoutFormat = new PdfGridLayoutFormat(A_0);
						num = 3;
						continue;
					case 3:
						return pdfGridLayoutFormat;
					case 4:
						if (pdfGridLayoutFormat == null)
						{
							num = 2;
							continue;
						}
						return pdfGridLayoutFormat;
					}
					goto IL_0024;
				}
			}
		}
		return pdfGridLayoutFormat;
	}

	// Token: 0x060057F2 RID: 22514 RVA: 0x0046620C File Offset: 0x0046520C
	private PdfGridLayoutResult ᜀ()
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
		RectangleF rectangleF = new RectangleF(this.ᜈ, new SizeF(this.ᜃ.Width, this.ᜃ.Y - this.ᜈ.Y));
		return new PdfGridLayoutResult(this.ᜁ, rectangleF);
	}

	// Token: 0x04003E0F RID: 15887
	private new PdfCanvas ᜀ;

	// Token: 0x04003E10 RID: 15888
	private new PdfPageBase ᜁ;

	// Token: 0x04003E11 RID: 15889
	private new SizeF ᜂ;

	// Token: 0x04003E12 RID: 15890
	private new RectangleF ᜃ;

	// Token: 0x04003E13 RID: 15891
	private List<int[]> ᜄ = new List<int[]>();

	// Token: 0x04003E14 RID: 15892
	private int ᜅ;

	// Token: 0x04003E15 RID: 15893
	private int ᜆ;

	// Token: 0x04003E16 RID: 15894
	private int ᜇ;

	// Token: 0x04003E17 RID: 15895
	private PointF ᜈ;

	// Token: 0x04003E18 RID: 15896
	private float ᜉ;

	// Token: 0x02000AF8 RID: 2808
	internal new class ᜀ
	{
		// Token: 0x060057F3 RID: 22515 RVA: 0x00466288 File Offset: 0x00465288
		public bool ᜀ()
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

		// Token: 0x060057F4 RID: 22516 RVA: 0x004662CC File Offset: 0x004652CC
		public void ᜀ(bool A_0)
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
			this.ᜀ = A_0;
		}

		// Token: 0x060057F5 RID: 22517 RVA: 0x00466310 File Offset: 0x00465310
		public RectangleF ᜁ()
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

		// Token: 0x060057F6 RID: 22518 RVA: 0x00466354 File Offset: 0x00465354
		public void ᜀ(RectangleF A_0)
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
			this.ᜁ = A_0;
		}

		// Token: 0x060057F7 RID: 22519 RVA: 0x00466398 File Offset: 0x00465398
		public ᜀ()
		{
			this.ᜁ = default(RectangleF);
		}

		// Token: 0x04003E19 RID: 15897
		private bool ᜀ;

		// Token: 0x04003E1A RID: 15898
		private RectangleF ᜁ;
	}
}
