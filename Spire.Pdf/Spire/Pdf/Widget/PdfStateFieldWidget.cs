using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Fields;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents the base class for loaded state field.
	/// </summary>   
	// Token: 0x0200006B RID: 107
	public abstract class PdfStateFieldWidget : PdfStyledFieldWidget
	{
		/// <summary>
		/// Gets the items collection.
		/// </summary>
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060002FB RID: 763 RVA: 0x000793D8 File Offset: 0x000783D8
		public PdfStateWidgetItemCollection WidgetItems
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

		// Token: 0x060002FC RID: 764 RVA: 0x0007941C File Offset: 0x0007841C
		internal PdfStateFieldWidget(spr\u1C3E A_0, spr\u202B A_1, PdfStateWidgetItemCollection A_2)
		{
			int num = 0;
			base..ctor(A_0, A_1);
			if (A_1 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("ᵽ\uf27f\ued81\uf783\uf585\udc87\ueb89\uee8b\ue28d\uf58f", num));
			}
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\u1a7d\ue97f\ue181\uf083\uef85\ue787\ue489\ued8bﲍ\ue98f", num));
			}
			if (A_2 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("ॽ\ue97f\ue681\ue383\ue385ﲇ쎉\uf88b\ueb8dﶏ\ue191", num));
			}
			spr\u2077 spr_u = base.Kids;
			this.ᜀ = A_2;
			if (spr_u != null)
			{
				for (int i = 0; i < spr_u.ᜈ(); i++)
				{
					spr\u1C3E spr_u1C3E = A_1.ᜄ(spr_u.ᜂ(i)) as spr\u1C3E;
					PdfStateWidgetItem item = this.GetItem(i, spr_u1C3E);
					this.ᜀ.ᜁ(item);
				}
				return;
			}
			PdfStateWidgetItem item2 = this.GetItem(0, A_0);
			this.ᜀ.ᜁ(item2);
		}

		// Token: 0x060002FD RID: 765
		internal abstract PdfStateWidgetItem GetItem(int index, spr\u1C3E itemDictionary);

		// Token: 0x060002FE RID: 766 RVA: 0x000794F0 File Offset: 0x000784F0
		private new PdfTemplate ᜀ(PdfCheckFieldState A_0, PdfStateWidgetItem A_1)
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				int num2 = 9;
				PdfTemplate pdfTemplate;
				for (;;)
				{
					spr\u1C3E spr_u1C3E;
					string text;
					spr\u1C3E spr_u1C3E2;
					sprᩏ sprᩏ;
					switch (num2)
					{
					case 0:
						text = PdfStateFieldWidget.ᜀ(spr_u1C3E, base.CrossTable);
						goto IL_00ED;
					case 1:
						spr_u1C3E2 = A_1.Dictionary;
						goto IL_017F;
					case 2:
						if (true)
						{
						}
						num2 = 3;
						continue;
					case 3:
						text = PdfNamedAction.b("좆\uef88\ued8a", num);
						goto IL_00ED;
					case 4:
						return pdfTemplate;
					case 5:
						spr_u1C3E2 = base.Dictionary;
						goto IL_017F;
					case 6:
						num2 = 5;
						continue;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							pdfTemplate = new PdfTemplate(sprᩏ);
							num2 = 4;
							continue;
						}
						break;
					case 8:
						if (A_0 != PdfCheckFieldState.Checked)
						{
							num2 = 2;
							continue;
						}
						num2 = 0;
						continue;
					case 10:
						if (sprᩏ != null)
						{
							num2 = 7;
							continue;
						}
						return pdfTemplate;
					}
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					num2 = 1;
					continue;
					IL_00ED:
					string text2 = text;
					spr\u1C3E spr_u1C3E3 = spr\u202B.ᜂ(spr_u1C3E.ᜈ(PdfNamedAction.b("욆\ud988", num))) as spr\u1C3E;
					spr\u1C3E spr_u1C3E4 = spr\u202B.ᜂ(spr_u1C3E3.ᜈ(PdfNamedAction.b("즆", num))) as spr\u1C3E;
					sprᩏ = spr\u202B.ᜂ(spr_u1C3E4.ᜈ(text2)) as sprᩏ;
					pdfTemplate = null;
					num2 = 10;
					continue;
					IL_017F:
					spr_u1C3E = spr_u1C3E2;
					num2 = 8;
				}
				return pdfTemplate;
			}
			}
		}

		// Token: 0x060002FF RID: 767 RVA: 0x000796A4 File Offset: 0x000786A4
		protected void SetCheckedStatus(bool value)
		{
			int num = 17;
			for (;;)
			{
				IL_0021:
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_00B0:
					if (true)
					{
					}
					string text = PdfStateFieldWidget.ᜀ(base.Dictionary, base.CrossTable);
					base.Dictionary.ᜀ(PdfNamedAction.b("\ud98e", num), text);
					base.Dictionary.ᜁ(PdfNamedAction.b("캎슐", num), new spr\u2017(text));
					num2 = 3;
					break;
				}
				default:
					if (false)
					{
					}
					num2 = 1;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_005C;
					case 1:
						if (value)
						{
							num2 = 0;
							continue;
						}
						base.Dictionary.ᜇ(PdfNamedAction.b("\ud98e", num));
						base.Dictionary.ᜁ(PdfNamedAction.b("캎슐", num), new spr\u2017(PdfNamedAction.b("삎\uf790\uf592", num)));
						num2 = 2;
						continue;
					case 2:
						goto IL_00AE;
					case 3:
						goto IL_010E;
					}
					goto IL_0021;
				}
				IL_005C:
				goto IL_00B0;
			}
			IL_00AE:
			IL_010E:
			base.Changed = true;
		}

		// Token: 0x06000300 RID: 768 RVA: 0x000797C8 File Offset: 0x000787C8
		internal new static string ᜀ(spr\u1C3E A_0, spr\u202B A_1)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = string.Empty;
					spr\u2017 spr_u = null;
					int num2 = 17;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							spr\u1C3E spr_u1C3E;
							spr\u1A7C spr_u1A7C = A_1.ᜃ(spr_u1C3E.ᜈ(PdfNamedAction.b("종", num)));
							spr\u1C3E spr_u1C3E2 = A_1.ᜄ(spr_u1A7C) as spr\u1C3E;
							List<object> list = new List<object>();
							IEnumerator enumerator = spr_u1C3E2.\u1715().GetEnumerator();
							num2 = 12;
							continue;
						}
						case 1:
							return text;
						case 2:
							goto IL_0262;
						case 3:
							return text;
						case 4:
							goto IL_02D4;
						case 5:
							text = spr_u.ᜅ();
							num2 = 3;
							continue;
						case 6:
						{
							spr\u1C3E spr_u1C3E = A_1.ᜄ(A_0.ᜈ(PdfNamedAction.b("입\ud887", num))) as spr\u1C3E;
							num2 = 18;
							continue;
						}
						case 7:
						{
							if (spr_u.ᜅ() != PdfNamedAction.b("즅\uee87\uec89", num))
							{
								num2 = 5;
								continue;
							}
							int num3;
							num3++;
							num2 = 19;
							continue;
						}
						case 8:
							if (text == string.Empty)
							{
								num2 = 15;
								continue;
							}
							return text;
						case 9:
							spr_u = A_1.ᜄ(A_0.ᜈ(PdfNamedAction.b("입\udb87", num))) as spr\u2017;
							num2 = 10;
							continue;
						case 10:
							if (true)
							{
							}
							if (spr\u2017.ᜀ(spr_u, null))
							{
								num2 = 13;
								continue;
							}
							goto IL_02D4;
						case 11:
							if (A_0.ᜆ(PdfNamedAction.b("입\ud887", num)))
							{
								num2 = 6;
								continue;
							}
							return text;
						case 12:
						{
							List<object> list;
							try
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 1:
									{
										IEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 3;
											continue;
										}
										spr\u2017 spr_u2 = (spr\u2017)enumerator.Current;
										list.Add(spr_u2);
										num2 = 0;
										continue;
									}
									case 3:
										num2 = 4;
										continue;
									case 4:
										goto IL_013C;
									}
									IL_0116:
									num2 = 1;
									continue;
									goto IL_0116;
								}
								IL_013C:
								goto IL_00AF;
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
										IL_0191:
										disposable.Dispose();
										num2 = 2;
										break;
									default:
									{
										if (false)
										{
										}
										IEnumerator enumerator;
										disposable = enumerator as IDisposable;
										num2 = 0;
										break;
									}
									}
									for (;;)
									{
										switch (num2)
										{
										case 0:
											if (disposable != null)
											{
												num2 = 1;
												continue;
											}
											goto IL_01A5;
										case 1:
											goto IL_0191;
										case 2:
											goto IL_01A3;
										}
										break;
									}
								}
								IL_01A3:
								IL_01A5:;
							}
							goto IL_01A6;
							IL_00AF:
							int num3 = 0;
							int count = list.Count;
							num2 = 2;
							continue;
						}
						case 13:
							num2 = 14;
							continue;
						case 14:
							if (spr_u.ᜅ() != PdfNamedAction.b("즅\uee87\uec89", num))
							{
								num2 = 20;
								continue;
							}
							goto IL_02D4;
						case 15:
							num2 = 11;
							continue;
						case 16:
						{
							int num3;
							int count;
							if (num3 >= count)
							{
								num2 = 1;
								continue;
							}
							List<object> list;
							spr_u = list[num3] as spr\u2017;
							num2 = 7;
							continue;
						}
						case 17:
							if (A_0.ᜆ(PdfNamedAction.b("입\udb87", num)))
							{
								num2 = 9;
								continue;
							}
							goto IL_02D4;
						case 18:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("종", num)))
							{
								num2 = 0;
								continue;
							}
							return text;
						}
						case 19:
							goto IL_0262;
						case 20:
							goto IL_01A6;
						}
						break;
						IL_01A6:
						text = spr_u.ᜅ();
						num2 = 4;
						continue;
						IL_0262:
						num2 = 16;
						continue;
						IL_02D4:
						num2 = 8;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x00079BD8 File Offset: 0x00078BD8
		internal new void ᜀ(PdfStateWidgetItem A_0, string A_1, bool A_2)
		{
			switch (0)
			{
			default:
			{
				int num = 10;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
					{
						PdfStateWidgetItem pdfStateWidgetItem;
						bool flag;
						pdfStateWidgetItem.Checked = flag && A_2;
						num = 3;
						continue;
					}
					case 1:
						goto IL_013E;
					case 2:
						this.ᜁ = false;
						num = 5;
						continue;
					case 3:
						goto IL_00E8;
					case 4:
						goto IL_013E;
					case 5:
						return;
					case 6:
					{
						int count;
						if (num2 >= count)
						{
							num = 2;
							continue;
						}
						PdfStateWidgetItem pdfStateWidgetItem = this.WidgetItems[num2];
						num = 9;
						continue;
					}
					case 7:
					{
						PdfStateWidgetItem pdfStateWidgetItem;
						bool flag = PdfStateFieldWidget.ᜀ(pdfStateWidgetItem.Dictionary, base.CrossTable) == A_1;
						num = 0;
						continue;
					}
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_013E;
						default:
						{
							if (false)
							{
							}
							this.ᜁ = true;
							num2 = 0;
							int count = this.WidgetItems.Count;
							if (true)
							{
							}
							num = 4;
							continue;
						}
						}
						break;
					case 9:
					{
						PdfStateWidgetItem pdfStateWidgetItem;
						if (pdfStateWidgetItem != A_0)
						{
							num = 7;
							continue;
						}
						goto IL_00E8;
					}
					}
					if (!this.ᜁ)
					{
						num = 8;
						continue;
					}
					break;
					IL_00E8:
					num2++;
					num = 1;
					continue;
					IL_013E:
					num = 6;
				}
				return;
			}
			}
		}

		// Token: 0x06000302 RID: 770 RVA: 0x00079D54 File Offset: 0x00078D54
		internal new void ᜀ(spr\u1C3E A_0, PdfCheckBoxWidgetWidgetItem A_1)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				int num2 = 15;
				spr\u1C3E spr_u1C3E2;
				for (;;)
				{
					spr\u1C3E spr_u1C3E;
					RectangleF rectangleF;
					RectangleF rectangleF2;
					spr\u1C3E spr_u1C3E3;
					switch (num2)
					{
					case 0:
						goto IL_0150;
					case 1:
					{
						string text = PdfStateFieldWidget.ᜀ(A_1.Dictionary, A_1.CrossTable);
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					case 2:
						if (spr_u1C3E != null)
						{
							num2 = 26;
							continue;
						}
						goto IL_0466;
					case 3:
						goto IL_010D;
					case 4:
						rectangleF = A_1.Bounds;
						goto IL_03F1;
					case 5:
					{
						string text = string.Empty;
						num2 = 21;
						continue;
					}
					case 6:
						goto IL_0108;
					case 7:
					{
						PdfTemplate pdfTemplate = new PdfTemplate(rectangleF2.Size);
						PdfTemplate pdfTemplate2 = new PdfTemplate(rectangleF2.Size);
						this.ᜀ(pdfTemplate.Graphics, PdfCheckFieldState.PressedChecked, A_1);
						this.ᜀ(pdfTemplate2.Graphics, PdfCheckFieldState.PressedUnchecked, A_1);
						num2 = 2;
						continue;
					}
					case 8:
						if (this.Form.SetAppearanceDictionary)
						{
							num2 = 24;
							continue;
						}
						return;
					case 9:
						num2 = 25;
						continue;
					case 10:
						goto IL_0450;
					case 11:
						num2 = 23;
						continue;
					case 12:
						if (A_1 != null)
						{
							num2 = 17;
							continue;
						}
						num2 = 19;
						continue;
					case 13:
						if (spr_u1C3E == null)
						{
							num2 = 7;
							continue;
						}
						goto IL_0466;
					case 14:
						goto IL_010D;
					case 16:
						if (spr_u1C3E2 == null)
						{
							goto IL_0466;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_045E;
						default:
							if (false)
							{
							}
							num2 = 9;
							continue;
						}
						break;
					case 17:
						num2 = 4;
						continue;
					case 18:
						spr_u1C3E2 = base.CrossTable.ᜄ(A_0.ᜈ(PdfNamedAction.b("좈\udb8a", num))) as spr\u1C3E;
						num2 = 16;
						continue;
					case 19:
						goto IL_045E;
					case 20:
					{
						spr_u1C3E3 = new spr\u1C3E();
						PdfTemplate pdfTemplate3 = new PdfTemplate(rectangleF2.Size);
						PdfTemplate pdfTemplate4 = new PdfTemplate(rectangleF2.Size);
						this.ᜀ(pdfTemplate3.Graphics, PdfCheckFieldState.Checked, A_1);
						this.ᜀ(pdfTemplate4.Graphics, PdfCheckFieldState.Unchecked, A_1);
						spr_u1C3E3.ᜁ(PdfNamedAction.b("욈\ued8a\ueb8c", num), new spr\u1736(pdfTemplate4));
						string text;
						spr_u1C3E3.ᜁ(text, new spr\u1736(pdfTemplate3));
						spr_u1C3E2.ᜀ(PdfNamedAction.b("있", num), new spr\u1736(spr_u1C3E3));
						num2 = 0;
						continue;
					}
					case 21:
					{
						if (A_1 != null)
						{
							num2 = 1;
							continue;
						}
						string text = PdfStateFieldWidget.ᜀ(base.Dictionary, base.CrossTable);
						num2 = 14;
						continue;
					}
					case 22:
						if (spr_u1C3E3 == null)
						{
							num2 = 20;
							continue;
						}
						goto IL_0150;
					case 23:
						if (A_0.ᜆ(PdfNamedAction.b("좈\udb8a", num)))
						{
							num2 = 18;
							continue;
						}
						goto IL_01F4;
					case 24:
						this.Form.NeedAppearances = true;
						num2 = 10;
						continue;
					case 25:
						if (spr_u1C3E2.ᜆ(PdfNamedAction.b("있", num)))
						{
							num2 = 5;
							continue;
						}
						goto IL_0466;
					case 26:
					{
						PdfTemplate pdfTemplate2;
						spr_u1C3E.ᜁ(PdfNamedAction.b("욈\ued8a\ueb8c", num), new spr\u1736(pdfTemplate2));
						string text;
						PdfTemplate pdfTemplate;
						spr_u1C3E.ᜁ(text, new spr\u1736(pdfTemplate));
						spr_u1C3E2.ᜀ(PdfNamedAction.b("춈", num), new spr\u1736(spr_u1C3E));
						num2 = 6;
						continue;
					}
					}
					if (A_0 != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_01F4;
					IL_010D:
					num2 = 12;
					continue;
					IL_0150:
					spr\u23E2 spr_u23E = spr\u202B.ᜂ(spr_u1C3E2.ᜈ(PdfNamedAction.b("춈", num)));
					spr_u1C3E = spr_u23E as spr\u1C3E;
					num2 = 13;
					continue;
					IL_01F4:
					num2 = 8;
					continue;
					IL_03F1:
					rectangleF2 = rectangleF;
					spr_u23E = spr\u202B.ᜂ(spr_u1C3E2.ᜈ(PdfNamedAction.b("있", num)));
					spr_u1C3E3 = spr_u23E as spr\u1C3E;
					num2 = 22;
					continue;
					IL_045E:
					rectangleF = base.Bounds;
					goto IL_03F1;
				}
				IL_0108:
				goto IL_0466;
				IL_0450:
				return;
				IL_0466:
				A_0.ᜁ(PdfNamedAction.b("좈\udb8a", num), spr_u1C3E2);
				return;
			}
			}
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0007A1E0 File Offset: 0x000791E0
		internal new void ᜀ(PdfCanvas A_0, PdfCheckFieldState A_1, PdfStateWidgetItem A_2)
		{
			for (;;)
			{
				PdfStyledFieldWidget.GraphicsProperties graphicsProperties;
				base.GetGraphicsProperties(out graphicsProperties, A_2);
				int num = 2;
				for (;;)
				{
					PdfTemplate pdfTemplate;
					RectangleF rectangleF;
					switch (num)
					{
					case 0:
						num = 9;
						continue;
					case 1:
						goto IL_00C0;
					case 2:
						if (!base.Flatten)
						{
							num = 3;
							continue;
						}
						goto IL_00C0;
					case 3:
						graphicsProperties.Rect.Location = PointF.Empty;
						num = 1;
						continue;
					case 4:
						return;
					case 5:
						num = 8;
						continue;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0162;
						default:
							if (false)
							{
							}
							if (pdfTemplate != null)
							{
								num = 0;
								continue;
							}
							return;
						}
						break;
					case 7:
						if (true)
						{
						}
						rectangleF = base.Bounds;
						goto IL_00A1;
					case 8:
						goto IL_0162;
					case 9:
						if (A_2 != null)
						{
							num = 5;
							continue;
						}
						num = 7;
						continue;
					}
					break;
					IL_00A1:
					RectangleF rectangleF2 = rectangleF;
					A_0.DrawTemplate(pdfTemplate, rectangleF2.Location);
					num = 4;
					continue;
					IL_0162:
					rectangleF = A_2.Bounds;
					goto IL_00A1;
					IL_00C0:
					new sprἥ(graphicsProperties.Rect, graphicsProperties.BackBrush, graphicsProperties.ForeBrush, graphicsProperties.Pen, graphicsProperties.Style, graphicsProperties.BorderWidth, graphicsProperties.ShadowBrush, graphicsProperties.RotationAngle);
					A_0.StreamWriter.ᜀ(TextRenderingMode.Fill);
					pdfTemplate = this.ᜀ(A_1, A_2);
					num = 6;
				}
			}
		}

		// Token: 0x040004BD RID: 1213
		private new PdfStateWidgetItemCollection ᜀ;

		// Token: 0x040004BE RID: 1214
		private byte[] \u2609\u008D\u009E\u00AC;

		// Token: 0x040004BF RID: 1215
		private new bool ᜁ;
	}
}
