using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Class lay outing the text.
	/// </summary>
	// Token: 0x02000F22 RID: 3874
	public class PdfStringLayouter
	{
		// Token: 0x06007325 RID: 29477 RVA: 0x005D538C File Offset: 0x005D438C
		internal PdfStringLayoutResult ᜁ(string A_0, PdfFontBase A_1, PdfStringFormat A_2, RectangleF A_3, float A_4)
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
			this.ᜀ(A_0, A_1, A_2, A_3, A_4);
			PdfStringLayoutResult pdfStringLayoutResult = this.ᜃ();
			this.ᜂ();
			return pdfStringLayoutResult;
		}

		/// <summary>
		/// Layouts the text.
		/// </summary>
		/// <param name="text">String text.</param>
		/// <param name="font">Font for the text.</param>
		/// <param name="format">String format.</param>
		/// <param name="size">Bounds of the text.</param>
		/// <returns>Layout result.</returns>
		// Token: 0x06007326 RID: 29478 RVA: 0x005D53E4 File Offset: 0x005D43E4
		public PdfStringLayoutResult Layout(string text, PdfFontBase font, PdfStringFormat format, SizeF size)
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
			this.ᜀ(text, font, format, size);
			PdfStringLayoutResult pdfStringLayoutResult = this.ᜃ();
			this.ᜂ();
			return pdfStringLayoutResult;
		}

		// Token: 0x06007327 RID: 29479 RVA: 0x005D5438 File Offset: 0x005D4438
		private void ᜀ(string A_0, PdfFontBase A_1, PdfStringFormat A_2, RectangleF A_3, float A_4)
		{
			int num = 0;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_007B:
				if (true)
				{
				}
				num2 = 0;
				break;
			default:
				if (false)
				{
				}
				num2 = 3;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_008B;
				case 1:
					goto IL_005A;
				case 2:
					goto IL_0078;
				}
				if (A_0 == null)
				{
					num2 = 1;
				}
				else
				{
					num2 = 2;
				}
			}
			IL_005A:
			throw new ArgumentNullException(PdfNamedAction.b("\u0a7d\ue57f嬨\uf083", num));
			IL_0078:
			if (A_1 == null)
			{
				goto IL_007B;
			}
			this.ᜀ = A_0;
			this.ᜁ = A_1;
			this.ᜂ = A_2;
			this.ᜃ = A_3.Size;
			this.ᜄ = A_3;
			this.ᜅ = A_4;
			this.ᜆ = new spr\u1D58(A_0);
			return;
			IL_008B:
			throw new ArgumentNullException(PdfNamedAction.b("\u187d\uef7f\uec81\uf083", num));
		}

		// Token: 0x06007328 RID: 29480 RVA: 0x005D5524 File Offset: 0x005D4524
		private void ᜀ(string A_0, PdfFontBase A_1, PdfStringFormat A_2, SizeF A_3)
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
			this.ᜀ(A_0, A_1, A_2, new RectangleF(PointF.Empty, A_3), 0f);
		}

		// Token: 0x06007329 RID: 29481 RVA: 0x005D557C File Offset: 0x005D457C
		private PdfStringLayoutResult ᜃ()
		{
			switch (0)
			{
			default:
			{
				PdfStringLayoutResult pdfStringLayoutResult;
				List<LineInfo> list;
				for (;;)
				{
					pdfStringLayoutResult = new PdfStringLayoutResult();
					PdfStringLayoutResult pdfStringLayoutResult2 = new PdfStringLayoutResult();
					list = new List<LineInfo>();
					string text = this.ᜆ.ᜁ();
					float num = this.ᜀ(true);
					int num2 = 12;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (pdfStringLayoutResult2.Remainder.Length <= 0)
							{
								num2 = 9;
								continue;
							}
							goto IL_01CF;
						case 1:
							if (text == null)
							{
								num2 = 5;
								continue;
							}
							pdfStringLayoutResult2 = this.ᜀ(text, num);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01C1;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								num2 = 4;
								continue;
							}
							break;
						case 2:
							goto IL_010B;
						case 3:
							num2 = 0;
							continue;
						case 4:
							if (!pdfStringLayoutResult2.Empty)
							{
								num2 = 10;
								continue;
							}
							goto IL_00B5;
						case 5:
							goto IL_0126;
						case 6:
							goto IL_01CD;
						case 7:
							if (pdfStringLayoutResult2.Remainder != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_0181;
						case 8:
						{
							int num3;
							this.ᜆ.ᜀ(num3);
							goto IL_01C1;
						}
						case 9:
							goto IL_0181;
						case 10:
						{
							int num3 = 0;
							bool flag = this.ᜀ(pdfStringLayoutResult, pdfStringLayoutResult2, list, out num3);
							num2 = 11;
							continue;
						}
						case 11:
						{
							bool flag;
							if (!flag)
							{
								num2 = 8;
								continue;
							}
							goto IL_00B5;
						}
						case 12:
							goto IL_010B;
						}
						break;
						IL_00B5:
						num2 = 7;
						continue;
						IL_010B:
						num2 = 1;
						continue;
						IL_0181:
						this.ᜆ.ᜇ();
						text = this.ᜆ.ᜁ();
						num = this.ᜀ(false);
						num2 = 2;
						continue;
						IL_01C1:
						num2 = 6;
					}
				}
				IL_0126:
				IL_01CD:
				IL_01CF:
				this.ᜀ(pdfStringLayoutResult, list);
				return pdfStringLayoutResult;
			}
			}
		}

		// Token: 0x0600732A RID: 29482 RVA: 0x005D5764 File Offset: 0x005D4764
		private bool ᜀ(PdfStringLayoutResult A_0, PdfStringLayoutResult A_1, List<LineInfo> A_2, out int A_3)
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				int num2 = 7;
				bool flag;
				for (;;)
				{
					int num3;
					float num5;
					bool flag2;
					float num6;
					float num7;
					bool flag3;
					bool flag4;
					bool flag5;
					switch (num2)
					{
					case 0:
						goto IL_0335;
					case 1:
					{
						num3 = 0;
						int num4 = A_1.Lines.Length;
						num2 = 40;
						continue;
					}
					case 2:
						if (num5 != A_0.ActualSize.Height)
						{
							num2 = 39;
							continue;
						}
						return flag;
					case 3:
						flag2 = true;
						goto IL_0190;
					case 4:
						if (A_1 == null)
						{
							num2 = 38;
							continue;
						}
						num2 = 19;
						continue;
					case 5:
						if (this.ᜂ != null)
						{
							num2 = 23;
							continue;
						}
						num2 = 43;
						continue;
					case 6:
						num6 = this.ᜄ.Y - this.ᜃ.Height;
						num6 = Math.Max(num6, -num6);
						num2 = 0;
						continue;
					case 8:
						if (num7 >= num6)
						{
							num2 = 25;
							continue;
						}
						goto IL_011C;
					case 9:
						if (A_1.Lines != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_04E0;
					case 10:
						if (this.ᜂ != null)
						{
							num2 = 11;
							continue;
						}
						num2 = 3;
						continue;
					case 11:
						num2 = 34;
						continue;
					case 12:
						num2 = 17;
						continue;
					case 13:
						flag3 = !this.ᜂ.LineLimit;
						goto IL_02E4;
					case 14:
						if (flag4)
						{
							num2 = 42;
							continue;
						}
						num5 = num7;
						num2 = 29;
						continue;
					case 15:
						goto IL_01C4;
					case 16:
						goto IL_05BA;
					case 17:
						if (flag5)
						{
							num2 = 31;
							continue;
						}
						goto IL_011C;
					case 18:
						goto IL_0566;
					case 19:
						if (A_2 == null)
						{
							num2 = 16;
							continue;
						}
						flag = true;
						num2 = 5;
						continue;
					case 20:
						goto IL_04E0;
					case 21:
						goto IL_00FA;
					case 22:
						if (num6 > 0f)
						{
							num2 = 30;
							continue;
						}
						goto IL_0431;
					case 23:
						num2 = 13;
						continue;
					case 24:
						if (this.ᜅ > 0f)
						{
							num2 = 32;
							continue;
						}
						goto IL_0335;
					case 25:
						num2 = 37;
						continue;
					case 26:
						if (num6 + this.ᜄ.Y > this.ᜅ)
						{
							num2 = 6;
							continue;
						}
						goto IL_0335;
					case 27:
						num2 = 22;
						continue;
					case 28:
						if (num7 <= num6)
						{
							goto IL_0431;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01C4;
						default:
							if (false)
							{
							}
							num2 = 27;
							continue;
						}
						break;
					case 29:
						goto IL_0566;
					case 30:
						num2 = 46;
						continue;
					case 31:
						num2 = 10;
						continue;
					case 32:
						num2 = 26;
						continue;
					case 33:
						goto IL_01FE;
					case 34:
						flag2 = !this.ᜂ.NoClip;
						goto IL_0190;
					case 35:
						goto IL_0382;
					case 36:
					{
						if (true)
						{
						}
						int num4;
						if (num3 >= num4)
						{
							num2 = 20;
							continue;
						}
						num7 = num5 + A_1.LineHeight;
						num2 = 28;
						continue;
					}
					case 37:
						if (num6 > 0f)
						{
							num2 = 12;
							continue;
						}
						goto IL_011C;
					case 38:
						goto IL_03C3;
					case 39:
					{
						SizeF actualSize = A_0.ActualSize;
						actualSize.Height = num5;
						A_0.ᜂ = actualSize;
						num2 = 35;
						continue;
					}
					case 40:
						goto IL_01FE;
					case 41:
						goto IL_04E0;
					case 42:
					{
						float num8 = num7 - num6;
						float num9 = A_1.LineHeight - num8;
						num5 += num9;
						num2 = 18;
						continue;
					}
					case 43:
						flag3 = false;
						goto IL_02E4;
					case 44:
						goto IL_0431;
					case 45:
						num3++;
						num2 = 33;
						continue;
					case 46:
						if (flag5)
						{
							num2 = 44;
							continue;
						}
						flag = false;
						num2 = 15;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 21;
						continue;
					}
					num2 = 4;
					continue;
					IL_011C:
					num5 = num7;
					num2 = 45;
					continue;
					IL_0190:
					flag4 = flag2;
					num2 = 14;
					continue;
					IL_01FE:
					num2 = 36;
					continue;
					IL_02E4:
					flag5 = flag3;
					num5 = A_0.ActualSize.Height;
					num6 = this.ᜃ.Height;
					num2 = 24;
					continue;
					IL_0335:
					A_3 = 0;
					num2 = 9;
					continue;
					IL_0431:
					LineInfo lineInfo = A_1.Lines[num3];
					A_3 += lineInfo.Text.Length;
					lineInfo = this.ᜀ(lineInfo, A_2.Count == 0);
					A_2.Add(lineInfo);
					SizeF actualSize2 = A_0.ActualSize;
					actualSize2.Width = Math.Max(actualSize2.Width, lineInfo.Width);
					A_0.ᜂ = actualSize2;
					num2 = 8;
					continue;
					IL_04E0:
					num2 = 2;
					continue;
					IL_01C4:
					goto IL_04E0;
					IL_0566:
					flag = false;
					num2 = 41;
				}
				IL_00FA:
				throw new ArgumentNullException(PdfNamedAction.b("ൾ\ue480\uf082\uf084\ueb86ﶈ", num));
				IL_0382:
				return flag;
				IL_03C3:
				throw new ArgumentNullException(PdfNamedAction.b("\u137e\ue880\ued82\ue084햆\uec88\uf88a\uf88c\ue38e\ue590", num));
				IL_05BA:
				throw new ArgumentNullException(PdfNamedAction.b("\u137e\ue880\ued82\ue084\uf486", num));
			}
			}
		}

		// Token: 0x0600732B RID: 29483 RVA: 0x005D5D34 File Offset: 0x005D4D34
		private void ᜀ(PdfStringLayoutResult A_0, List<LineInfo> A_1)
		{
			int num = 10;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!this.ᜆ.ᜃ())
					{
						num2 = 1;
						continue;
					}
					goto IL_0111;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004D;
					default:
						if (false)
						{
						}
						A_0.ᜁ = this.ᜆ.ᜈ();
						num2 = 6;
						continue;
					}
					break;
				case 2:
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					if (true)
					{
					}
					A_0.ᜀ = A_1.ToArray();
					A_0.ᜃ = this.ᜁ();
					num2 = 0;
					continue;
				case 3:
					goto IL_010F;
				case 4:
					goto IL_004D;
				case 6:
					goto IL_00F1;
				}
				if (A_0 == null)
				{
					num2 = 4;
				}
				else
				{
					num2 = 2;
				}
			}
			IL_004D:
			throw new ArgumentNullException(PdfNamedAction.b("慎\uef89ﾋﮍﲏ\ue691", num));
			IL_00F1:
			goto IL_0111;
			IL_010F:
			throw new ArgumentNullException(PdfNamedAction.b("\ue487\ue389\ue28b\ueb8d\ue38f", num));
			IL_0111:
			A_1.Clear();
		}

		// Token: 0x0600732C RID: 29484 RVA: 0x005D5E58 File Offset: 0x005D4E58
		private void ᜂ()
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
			this.ᜁ = null;
			this.ᜂ = null;
			this.ᜆ.ᜀ();
			this.ᜆ = null;
			this.ᜀ = null;
		}

		// Token: 0x0600732D RID: 29485 RVA: 0x005D5EBC File Offset: 0x005D4EBC
		private float ᜁ()
		{
			float num;
			for (;;)
			{
				num = this.ᜁ.Height;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A6;
						default:
							if (false)
							{
							}
							if (this.ᜂ != null)
							{
								num2 = 4;
								continue;
							}
							return num;
						}
						break;
					case 1:
						return num;
					case 2:
						num = this.ᜂ.LineSpacing;
						num2 = 1;
						continue;
					case 3:
						if (this.ᜂ.LineSpacing != 0f)
						{
							goto IL_00A6;
						}
						return num;
					case 4:
						num2 = 3;
						continue;
					}
					break;
					IL_00A6:
					num2 = 2;
				}
			}
			return num;
		}

		// Token: 0x0600732E RID: 29486 RVA: 0x005D5F80 File Offset: 0x005D4F80
		private PdfStringLayoutResult ᜀ(string A_0, float A_1)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				int num2 = 22;
				PdfStringLayoutResult pdfStringLayoutResult;
				List<LineInfo> list;
				for (;;)
				{
					spr\u1D58 spr_u1D;
					string text;
					string text2;
					StringBuilder stringBuilder;
					float num4;
					float num3;
					float width;
					bool flag;
					StringBuilder stringBuilder2;
					float num5;
					switch (num2)
					{
					case 0:
						goto IL_01D5;
					case 1:
						text = spr_u1D.ᜄ();
						goto IL_04AB;
					case 2:
						text = text2;
						goto IL_04AB;
					case 3:
						goto IL_038E;
					case 4:
						goto IL_01D5;
					case 5:
						if (text2 == null)
						{
							num2 = 10;
							continue;
						}
						stringBuilder.Append(text2);
						num3 = this.ᜀ(stringBuilder.ToString()) + num4;
						num2 = 32;
						continue;
					case 6:
						if (text2.Length != spr_u1D.ᜆ())
						{
							num2 = 7;
							continue;
						}
						goto IL_01D5;
					case 7:
						num2 = 41;
						continue;
					case 8:
						goto IL_05E2;
					case 9:
						if (this.ᜀ() != PdfWordWrapType.WordOnly)
						{
							num2 = 30;
							continue;
						}
						goto IL_0555;
					case 10:
						goto IL_02CD;
					case 11:
						if (width > 0f)
						{
							num2 = 28;
							continue;
						}
						goto IL_038E;
					case 12:
						goto IL_03A8;
					case 13:
						num2 = 29;
						continue;
					case 14:
						spr_u1D.ᜊ();
						text2 = spr_u1D.ᜄ();
						num2 = 15;
						continue;
					case 15:
						goto IL_01D5;
					case 16:
						goto IL_02D9;
					case 17:
						num2 = 9;
						continue;
					case 18:
						goto IL_04EA;
					case 19:
						goto IL_00EE;
					case 20:
						if (flag)
						{
							num2 = 14;
							continue;
						}
						spr_u1D.ᜂ();
						text2 = spr_u1D.ᜉ().ToString();
						num2 = 27;
						continue;
					case 21:
						num2 = 35;
						continue;
					case 23:
						goto IL_01D5;
					case 24:
						if (!flag)
						{
							num2 = 43;
							continue;
						}
						num2 = 2;
						continue;
					case 25:
						if (stringBuilder.Length == text2.Length)
						{
							num2 = 17;
							continue;
						}
						num2 = 37;
						continue;
					case 26:
						if (stringBuilder.Length == 1)
						{
							num2 = 40;
							continue;
						}
						flag = false;
						stringBuilder.Length = 0;
						text2 = spr_u1D.ᜉ().ToString();
						num2 = 23;
						continue;
					case 27:
						goto IL_01D5;
					case 28:
						num2 = 36;
						continue;
					case 29:
						if (!flag)
						{
							num2 = 18;
							continue;
						}
						flag = false;
						stringBuilder.Length = 0;
						stringBuilder.Append(stringBuilder2.ToString());
						text2 = spr_u1D.ᜉ().ToString();
						num2 = 0;
						continue;
					case 30:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02D9;
						default:
							if (false)
							{
							}
							num2 = 26;
							continue;
						}
						break;
					case 31:
					{
						string text3 = stringBuilder2.ToString();
						this.ᜀ(pdfStringLayoutResult, list, text3, num5, LineType.NewLineBreak | LineType.LastParagraphLine);
						num2 = 39;
						continue;
					}
					case 32:
						if (num3 > width)
						{
							num2 = 21;
							continue;
						}
						stringBuilder2.Append(text2);
						num5 = num3;
						num2 = 20;
						continue;
					case 33:
						num2 = 25;
						continue;
					case 34:
						goto IL_02CD;
					case 35:
						if (this.ᜀ() != PdfWordWrapType.None)
						{
							num2 = 33;
							continue;
						}
						goto IL_02CD;
					case 36:
						if (Math.Round((double)num5, 2) <= Math.Round((double)width, 2))
						{
							num2 = 3;
							continue;
						}
						stringBuilder2 = new StringBuilder();
						stringBuilder = new StringBuilder();
						num5 = A_1;
						num4 = A_1;
						spr_u1D = new spr\u1D58(A_0);
						text2 = spr_u1D.ᜄ();
						num2 = 6;
						continue;
					case 37:
						if (this.ᜀ() == PdfWordWrapType.Character)
						{
							num2 = 13;
							continue;
						}
						goto IL_04EA;
					case 38:
						goto IL_01D5;
					case 39:
						goto IL_05CF;
					case 40:
						goto IL_0555;
					case 41:
						if (text2 == PdfNamedAction.b("ꪉ", num))
						{
							num2 = 42;
							continue;
						}
						goto IL_01D5;
					case 42:
					{
						spr\u1D58 spr_u1D2 = spr_u1D;
						spr_u1D2.ᜁ(spr_u1D2.ᜅ() + 1);
						text2 = spr_u1D.ᜄ();
						num2 = 4;
						continue;
					}
					case 43:
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 19;
						continue;
					}
					A_0 = A_0.Replace(PdfNamedAction.b("莉", num), PdfNamedAction.b("ꪉ겋꺍낏", num));
					pdfStringLayoutResult = new PdfStringLayoutResult();
					pdfStringLayoutResult.ᜃ = this.ᜁ();
					list = new List<LineInfo>();
					width = this.ᜃ.Width;
					num5 = this.ᜀ(A_0) + A_1;
					LineType lineType = LineType.FirstParagraphLine;
					flag = true;
					num2 = 11;
					continue;
					IL_01D5:
					num2 = 5;
					continue;
					IL_02CD:
					num2 = 16;
					continue;
					IL_02D9:
					if (stringBuilder2.Length > 0)
					{
						num2 = 31;
						continue;
					}
					goto IL_05CF;
					IL_038E:
					this.ᜀ(pdfStringLayoutResult, list, A_0, num5, LineType.NewLineBreak | lineType);
					num2 = 12;
					continue;
					IL_04AB:
					text2 = text;
					flag = true;
					num2 = 38;
					continue;
					IL_04EA:
					string text4 = stringBuilder2.ToString();
					this.ᜀ(pdfStringLayoutResult, list, text4, num5, LineType.LayoutBreak | lineType);
					stringBuilder.Length = 0;
					stringBuilder2.Length = 0;
					num5 = 0f;
					num4 = 0f;
					num3 = 0f;
					lineType = LineType.None;
					num2 = 24;
					continue;
					IL_0555:
					pdfStringLayoutResult.ᜁ = A_0.Substring(spr_u1D.ᜅ());
					num2 = 34;
					continue;
					IL_05CF:
					spr_u1D.ᜀ();
					num2 = 8;
				}
				IL_00EE:
				throw new ArgumentNullException(PdfNamedAction.b("\ue689\ue58b\ue08d\uf58f", num));
				IL_03A8:
				IL_05E2:
				pdfStringLayoutResult.ᜀ = list.ToArray();
				list.Clear();
				return pdfStringLayoutResult;
			}
			}
		}

		// Token: 0x0600732F RID: 29487 RVA: 0x005D65C8 File Offset: 0x005D55C8
		private void ᜀ(PdfStringLayoutResult A_0, List<LineInfo> A_1, string A_2, float A_3, LineType A_4)
		{
			int num = 4;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					break;
				case 1:
					goto IL_0063;
				case 2:
					if (A_2 == null)
					{
						num2 = 1;
						continue;
					}
					goto IL_00D8;
				case 3:
					goto IL_00D6;
				case 4:
					if (A_1 == null)
					{
						goto IL_00CB;
					}
					num2 = 2;
					continue;
				case 5:
					goto IL_004E;
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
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
					num2 = 4;
					continue;
				}
				IL_00CB:
				num2 = 3;
			}
			IL_004E:
			throw new ArgumentNullException(PdfNamedAction.b("\uee81\ued83\ue885\ued87\ud889\ue98bﶍ\ue58fﺑ\ue093", num));
			IL_0063:
			throw new ArgumentNullException(PdfNamedAction.b("\uee81\ued83\ue885\ued87", num));
			IL_00D6:
			throw new ArgumentNullException(PdfNamedAction.b("\uee81\ued83\ue885\ued87黎", num));
			IL_00D8:
			A_1.Add(new LineInfo
			{
				Text = A_2,
				Width = A_3,
				LineType = A_4
			});
			SizeF actualSize = A_0.ActualSize;
			actualSize.Height += this.ᜁ();
			actualSize.Width = Math.Max(actualSize.Width, A_3);
			A_0.ᜂ = actualSize;
		}

		// Token: 0x06007330 RID: 29488 RVA: 0x005D6708 File Offset: 0x005D5708
		private LineInfo ᜀ(LineInfo A_0, bool A_1)
		{
			switch (0)
			{
			default:
			{
				string text;
				float num;
				for (;;)
				{
					IL_00B6:
					text = A_0.Text;
					num = A_0.Width;
					bool flag = (A_0.LineType & LineType.FirstParagraphLine) == LineType.None;
					int num2 = 22;
					for (;;)
					{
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
							bool flag2;
							bool flag3;
							bool flag4;
							char[] array;
							string text2;
							string text3;
							bool flag5;
							switch (num2)
							{
							case 0:
								if ((A_0.LineType & LineType.FirstParagraphLine) > LineType.None)
								{
									num2 = 15;
									continue;
								}
								goto IL_0389;
							case 1:
								flag2 = !this.ᜂ.RightToLeft;
								goto IL_035E;
							case 2:
								if ((A_0.LineType & LineType.FirstParagraphLine) > LineType.None)
								{
									num2 = 16;
									continue;
								}
								goto IL_01DA;
							case 3:
								if (spr\u1D58.ᜀ(text))
								{
									num2 = 8;
									continue;
								}
								goto IL_01DA;
							case 4:
								flag3 = !this.ᜂ.MeasureTrailingSpaces;
								goto IL_0178;
							case 5:
								goto IL_01BC;
							case 6:
								num2 = 28;
								continue;
							case 7:
								goto IL_02A3;
							case 8:
								text = new string(' ', 1);
								num2 = 25;
								continue;
							case 9:
								if (true)
								{
								}
								if (flag4)
								{
									num2 = 12;
									continue;
								}
								goto IL_02A3;
							case 10:
								if (text.Length != A_0.Text.Length)
								{
									num2 = 21;
									continue;
								}
								goto IL_0389;
							case 11:
								num2 = 19;
								continue;
							case 12:
								num2 = 2;
								continue;
							case 13:
								text2 = text.TrimEnd(array);
								goto IL_031C;
							case 14:
								text3 = text.TrimEnd(array);
								goto IL_030A;
							case 15:
								num += this.ᜀ(A_1);
								num2 = 5;
								continue;
							case 16:
								num2 = 3;
								continue;
							case 17:
								if (this.ᜂ != null)
								{
									num2 = 31;
									continue;
								}
								num2 = 23;
								continue;
							case 18:
								text3 = text.TrimStart(array);
								goto IL_030A;
							case 19:
								text2 = text.TrimStart(array);
								goto IL_031C;
							case 20:
								goto IL_0265;
							case 21:
								num = this.ᜀ(text);
								num2 = 0;
								continue;
							case 22:
								if (this.ᜂ != null)
								{
									num2 = 29;
									continue;
								}
								num2 = 30;
								continue;
							case 23:
								flag3 = true;
								goto IL_0178;
							case 24:
								if (flag)
								{
									num2 = 6;
									continue;
								}
								goto IL_0265;
							case 25:
								goto IL_02A3;
							case 26:
								if (!flag5)
								{
									num2 = 11;
									continue;
								}
								num2 = 13;
								continue;
							case 27:
								num2 = 14;
								continue;
							case 28:
								if (!flag5)
								{
									num2 = 27;
									continue;
								}
								num2 = 18;
								continue;
							case 29:
								goto IL_0221;
							case 30:
								flag2 = true;
								goto IL_035E;
							case 31:
								num2 = 4;
								continue;
							}
							goto IL_00B6;
							IL_0178:
							flag4 = flag3;
							num2 = 9;
							continue;
							IL_01DA:
							num2 = 26;
							continue;
							IL_0265:
							num2 = 17;
							continue;
							IL_02A3:
							num2 = 10;
							continue;
							IL_030A:
							text = text3;
							num2 = 20;
							continue;
							IL_031C:
							text = text2;
							num2 = 7;
							continue;
							IL_035E:
							flag5 = flag2;
							array = spr\u1D58.ᜄ;
							num2 = 24;
							continue;
						}
						}
						IL_0221:
						num2 = 1;
					}
				}
				IL_01BC:
				IL_0389:
				A_0.Text = text;
				A_0.Width = num;
				return A_0;
			}
			}
		}

		// Token: 0x06007331 RID: 29489 RVA: 0x005D6AB0 File Offset: 0x005D5AB0
		private float ᜀ(string A_0)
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
			return this.ᜁ.GetLineWidth(A_0, this.ᜂ);
		}

		// Token: 0x06007332 RID: 29490 RVA: 0x005D6B00 File Offset: 0x005D5B00
		private float ᜀ(bool A_0)
		{
			float num;
			for (;;)
			{
				IL_0034:
				num = 0f;
				for (;;)
				{
					IL_003A:
					int num2 = 10;
					for (;;)
					{
						float num3;
						float num4;
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							num2 = 7;
							continue;
						case 1:
							if (this.ᜃ.Width <= 0f)
							{
								num2 = 4;
								continue;
							}
							num2 = 3;
							continue;
						case 2:
							num3 = this.ᜂ.ParagraphIndent;
							goto IL_010D;
						case 3:
							num4 = Math.Min(this.ᜃ.Width, num);
							goto IL_00AB;
						case 4:
							num2 = 6;
							continue;
						case 5:
							return num;
						case 6:
							num4 = num;
							goto IL_00AB;
						case 7:
							if (!A_0)
							{
								num2 = 9;
								continue;
							}
							num2 = 8;
							continue;
						case 8:
							num3 = this.ᜂ.FirstLineIndent;
							goto IL_010D;
						case 9:
							num2 = 2;
							continue;
						case 10:
							if (this.ᜂ == null)
							{
								return num;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_003A;
							default:
								if (false)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						}
						goto IL_0034;
						IL_00AB:
						num = num4;
						num2 = 5;
						continue;
						IL_010D:
						num = num3;
						num2 = 1;
					}
				}
			}
			return num;
		}

		// Token: 0x06007333 RID: 29491 RVA: 0x005D6C4C File Offset: 0x005D5C4C
		private PdfWordWrapType ᜀ()
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0030;
					default:
						goto IL_006D;
					}
					break;
				case 1:
					goto IL_0030;
				case 3:
					goto IL_0042;
				}
				if (this.ᜂ == null)
				{
					num = 1;
					continue;
				}
				if (true)
				{
				}
				num = 3;
				continue;
				IL_0030:
				num = 0;
			}
			IL_0042:
			return this.ᜂ.WordWrap;
			IL_006D:
			if (false)
			{
			}
			return PdfWordWrapType.Word;
		}

		// Token: 0x04005ECB RID: 24267
		private string ᜀ;

		// Token: 0x04005ECC RID: 24268
		private PdfFontBase ᜁ;

		// Token: 0x04005ECD RID: 24269
		private PdfStringFormat ᜂ;

		// Token: 0x04005ECE RID: 24270
		private SizeF ᜃ;

		// Token: 0x04005ECF RID: 24271
		private RectangleF ᜄ;

		// Token: 0x04005ED0 RID: 24272
		private bool[] \u25D9\u0082\u008D\u0087;

		// Token: 0x04005ED1 RID: 24273
		private float \u25D8\u008D\u0085\u008E;

		// Token: 0x04005ED2 RID: 24274
		private float ᜅ;

		// Token: 0x04005ED3 RID: 24275
		private spr\u1D58 ᜆ;
	}
}
