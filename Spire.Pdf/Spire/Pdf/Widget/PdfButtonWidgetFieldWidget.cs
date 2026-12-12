using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Fields;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents a button field of an existing PDF document`s form.
	/// </summary>
	// Token: 0x02000088 RID: 136
	public class PdfButtonWidgetFieldWidget : PdfStyledFieldWidget
	{
		/// <summary>
		/// Gets or sets the caption text.
		/// </summary>
		/// <value>A string value specifying the caption of the button.</value>
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x0008B668 File Offset: 0x0008A668
		// (set) Token: 0x06000478 RID: 1144 RVA: 0x0008B6AC File Offset: 0x0008A6AC
		public string Text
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
				return this.ᜀ();
			}
			set
			{
				for (;;)
				{
					bool flag = (FieldFlags.ReadOnly & this.Flags) != FieldFlags.Default;
					if (true)
					{
					}
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (!flag)
							{
								num = 2;
								continue;
							}
							return;
						case 1:
							return;
						case 2:
							this.Form.SetAppearanceDictionary = true;
							this.ᜀ(value);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return;
							default:
								if (false)
								{
								}
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
			}
		}

		/// <summary>
		/// Gets the collection of button items.
		/// </summary>
		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x0008B73C File Offset: 0x0008A73C
		public PdfButtonWidgetItemCollection WidgetItems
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

		// Token: 0x0600047A RID: 1146 RVA: 0x0008B780 File Offset: 0x0008A780
		internal PdfButtonWidgetFieldWidget(spr\u1C3E A_0, spr\u202B A_1)
			: base(A_0, A_1)
		{
			spr\u2077 spr_u = base.Kids;
			this.ᜀ = new PdfButtonWidgetItemCollection();
			if (spr_u != null)
			{
				for (int i = 0; i < spr_u.ᜈ(); i++)
				{
					spr\u1C3E spr_u1C3E = A_1.ᜄ(spr_u.ᜂ(i)) as spr\u1C3E;
					PdfButtonWidgetWidgetItem pdfButtonWidgetWidgetItem = new PdfButtonWidgetWidgetItem(this, i, spr_u1C3E);
					this.ᜀ.ᜀ(pdfButtonWidgetWidgetItem);
				}
			}
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0008B7EC File Offset: 0x0008A7EC
		private new string ᜀ()
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
					int num2 = 16;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							spr_u1C3E = base.Dictionary;
							num2 = 6;
							continue;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return text;
							default:
							{
								if (false)
								{
								}
								sprᡧ sprᡧ = PdfFieldWidget.ᜀ(base.Dictionary, base.CrossTable, PdfNamedAction.b("킅", num), true) as sprᡧ;
								num2 = 15;
								continue;
							}
							}
							break;
						case 2:
							if (text == null)
							{
								num2 = 14;
								continue;
							}
							return text;
						case 3:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("쮅쎇", num)))
							{
								num2 = 7;
								continue;
							}
							goto IL_0276;
						case 4:
						{
							spr\u1C3E spr_u1C3E2;
							sprᡧ sprᡧ2 = base.CrossTable.ᜄ(spr_u1C3E2.ᜈ(PdfNamedAction.b("얅즇", num))) as sprᡧ;
							text = sprᡧ2.ᜋ();
							num2 = 13;
							continue;
						}
						case 5:
						{
							if (true)
							{
							}
							spr\u1C3E spr_u1C3E2;
							if (spr_u1C3E2.ᜆ(PdfNamedAction.b("얅즇", num)))
							{
								num2 = 4;
								continue;
							}
							goto IL_0276;
						}
						case 6:
							goto IL_0127;
						case 7:
						{
							spr\u1C3E spr_u1C3E2 = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("쮅쎇", num))) as spr\u1C3E;
							num2 = 5;
							continue;
						}
						case 8:
						{
							sprᡧ sprᡧ;
							if (sprᡧ != null)
							{
								num2 = 10;
								continue;
							}
							text = "";
							num2 = 9;
							continue;
						}
						case 9:
							return text;
						case 10:
						{
							sprᡧ sprᡧ;
							text = sprᡧ.ᜋ();
							num2 = 11;
							continue;
						}
						case 11:
							return text;
						case 12:
						{
							sprᡧ sprᡧ;
							if (sprᡧ == null)
							{
								num2 = 1;
								continue;
							}
							goto IL_009E;
						}
						case 13:
							goto IL_0276;
						case 14:
						{
							sprᡧ sprᡧ = base.CrossTable.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("킅", num))) as sprᡧ;
							num2 = 12;
							continue;
						}
						case 15:
							goto IL_009E;
						case 16:
							if (spr_u1C3E == null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0127;
						}
						break;
						IL_009E:
						num2 = 8;
						continue;
						IL_0127:
						text = null;
						num2 = 3;
						continue;
						IL_0276:
						num2 = 2;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0008BA90 File Offset: 0x0008AA90
		private new void ᜀ(string A_0)
		{
			int num = 10;
			switch (0)
			{
			default:
				for (;;)
				{
					IL_003C:
					spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0144:
						goto IL_00EC;
					default:
						if (false)
						{
						}
						num2 = 6;
						break;
					}
					for (;;)
					{
						IL_0019:
						switch (num2)
						{
						case 0:
							spr_u1C3E = base.Dictionary;
							num2 = 4;
							continue;
						case 1:
							goto IL_0187;
						case 2:
						{
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("얇솉", num)))
							{
								num2 = 3;
								continue;
							}
							spr\u1C3E spr_u1C3E2 = new spr\u1C3E();
							spr_u1C3E2.ᜂ(PdfNamedAction.b("쮇쮉", num), A_0);
							spr_u1C3E.ᜁ(PdfNamedAction.b("얇솉", num), new spr\u1736(spr_u1C3E2));
							num2 = 1;
							continue;
						}
						case 3:
						{
							if (true)
							{
							}
							spr\u1C3E spr_u1C3E3 = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("얇솉", num))) as spr\u1C3E;
							spr_u1C3E3.ᜂ(PdfNamedAction.b("쮇쮉", num), A_0);
							spr_u1C3E.ᜁ(PdfNamedAction.b("얇솉", num), new spr\u1736(spr_u1C3E3));
							num2 = 5;
							continue;
						}
						case 4:
							goto IL_0144;
						case 5:
							goto IL_00E7;
						case 6:
							if (spr_u1C3E == null)
							{
								num2 = 0;
								continue;
							}
							goto IL_00EC;
						}
						goto IL_003C;
					}
					IL_00EC:
					num2 = 2;
					goto IL_0019;
				}
				IL_00E7:
				IL_0187:
				base.Changed = true;
				return;
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0008BC30 File Offset: 0x0008AC30
		internal override void Draw()
		{
			for (;;)
			{
				base.Draw();
				spr\u2077 spr_u = base.Kids;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (spr_u != null)
						{
							num = 4;
							continue;
						}
						goto IL_00FA;
					case 1:
						goto IL_0057;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009D;
						default:
							goto IL_00E1;
						}
						break;
					case 3:
						if (spr_u.ᜈ() > 1)
						{
							num = 6;
							continue;
						}
						goto IL_00FA;
					case 4:
						num = 3;
						continue;
					case 5:
					{
						int num2;
						if (num2 >= spr_u.ᜈ())
						{
							num = 2;
							continue;
						}
						PdfFieldWidgetItem pdfFieldWidgetItem = this.WidgetItems[num2];
						this.ᜀ(pdfFieldWidgetItem.Page.Canvas, pdfFieldWidgetItem);
						num2++;
						goto IL_009D;
					}
					case 6:
					{
						int num2 = 0;
						num = 1;
						continue;
					}
					case 7:
						goto IL_0057;
					}
					break;
					IL_0057:
					if (true)
					{
					}
					num = 5;
					continue;
					IL_009D:
					num = 7;
				}
			}
			IL_00E1:
			if (false)
			{
			}
			return;
			IL_00FA:
			this.ᜀ(this.Page.Canvas, null);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0008BD4C File Offset: 0x0008AD4C
		internal override void BeginSave()
		{
			switch (0)
			{
			default:
			{
				for (;;)
				{
					IL_002F:
					base.BeginSave();
					spr\u2077 spr_u = base.Kids;
					for (;;)
					{
						IL_003C:
						int num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_007A;
							case 1:
								goto IL_007A;
							case 2:
							{
								int num2;
								if (num2 >= spr_u.ᜈ())
								{
									num = 3;
									continue;
								}
								spr\u1C3E spr_u1C3E = base.CrossTable.ᜄ(spr_u.ᜂ(num2)) as spr\u1C3E;
								this.ᜀ(spr_u1C3E, this.WidgetItems[num2]);
								num2++;
								num = 1;
								continue;
							}
							case 3:
								return;
							case 4:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_003C;
								default:
									if (true)
									{
									}
									if (false)
									{
									}
									if (spr_u != null)
									{
										num = 5;
										continue;
									}
									goto IL_00F2;
								}
								break;
							case 5:
							{
								int num2 = 0;
								num = 0;
								continue;
							}
							}
							goto IL_002F;
							IL_007A:
							num = 2;
						}
					}
				}
				return;
				IL_00F2:
				spr\u1C3E spr_u1C3E2 = base.ᜁ(base.Dictionary, base.CrossTable);
				this.ᜀ(spr_u1C3E2, null);
				return;
			}
			}
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0008BE68 File Offset: 0x0008AE68
		private new void ᜀ(spr\u1C3E A_0, PdfFieldWidgetItem A_1)
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				int num2 = 3;
				spr\u1C3E spr_u1C3E;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0255;
					case 1:
						this.Form.NeedAppearances = true;
						num2 = 9;
						continue;
					case 2:
						num2 = 6;
						continue;
					case 4:
						if (A_1 != null)
						{
							num2 = 2;
							continue;
						}
						num2 = 0;
						continue;
					case 5:
						if (!A_0.ᜆ(PdfNamedAction.b("톏슑", num)))
						{
							goto IL_0076;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0076;
						default:
							if (false)
							{
							}
							num2 = 8;
							continue;
						}
						break;
					case 6:
						goto IL_01C2;
					case 7:
						if (this.Form.SetAppearanceDictionary)
						{
							num2 = 1;
							continue;
						}
						return;
					case 8:
						if (true)
						{
						}
						spr_u1C3E = base.CrossTable.ᜄ(A_0.ᜈ(PdfNamedAction.b("톏슑", num))) as spr\u1C3E;
						num2 = 12;
						continue;
					case 9:
						goto IL_00B2;
					case 10:
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("\ude8f", num)))
						{
							num2 = 11;
							continue;
						}
						return;
					case 11:
						num2 = 4;
						continue;
					case 12:
						if (spr_u1C3E != null)
						{
							num2 = 13;
							continue;
						}
						return;
					case 13:
						num2 = 10;
						continue;
					case 14:
						num2 = 5;
						continue;
					}
					if (A_0 != null)
					{
						num2 = 14;
						continue;
					}
					IL_0076:
					num2 = 7;
				}
				IL_00B2:
				return;
				IL_01C2:
				RectangleF rectangleF = A_1.Bounds;
				IL_01CA:
				RectangleF rectangleF2 = rectangleF;
				PdfTemplate pdfTemplate = new PdfTemplate(rectangleF2.Size);
				PdfTemplate pdfTemplate2 = new PdfTemplate(rectangleF2.Size);
				this.ᜀ(pdfTemplate.Graphics, A_1);
				this.ᜀ(pdfTemplate2.Graphics, A_1);
				spr_u1C3E.ᜁ(PdfNamedAction.b("\ude8f", num), new spr\u1736(pdfTemplate));
				spr_u1C3E.ᜁ(PdfNamedAction.b("풏", num), new spr\u1736(pdfTemplate2));
				A_0.ᜁ(PdfNamedAction.b("톏슑", num), spr_u1C3E);
				return;
				IL_0255:
				rectangleF = base.Bounds;
				goto IL_01CA;
			}
			}
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0008C0D8 File Offset: 0x0008B0D8
		private new void ᜀ(PdfCanvas A_0, PdfFieldWidgetItem A_1)
		{
			PdfStyledFieldWidget.GraphicsProperties graphicsProperties;
			sprἥ sprἥ;
			for (;;)
			{
				base.GetGraphicsProperties(out graphicsProperties, A_1);
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_008C;
					case 1:
						graphicsProperties.StringFormat.Alignment = PdfTextAlignment.Center;
						goto IL_0077;
					case 2:
						if (base.Flatten)
						{
							num = 1;
							continue;
						}
						goto IL_011D;
					case 3:
						if (!base.Flatten)
						{
							if (true)
							{
							}
							num = 5;
							continue;
						}
						goto IL_0091;
					case 4:
						goto IL_0091;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0077;
						default:
							if (false)
							{
							}
							graphicsProperties.Rect.Location = new PointF(0f, 0f);
							num = 4;
							continue;
						}
						break;
					}
					break;
					IL_0077:
					num = 0;
					continue;
					IL_0091:
					sprἥ = new sprἥ(graphicsProperties.Rect, graphicsProperties.BackBrush, graphicsProperties.ForeBrush, graphicsProperties.Pen, graphicsProperties.Style, graphicsProperties.BorderWidth, graphicsProperties.ShadowBrush, graphicsProperties.RotationAngle);
					num = 2;
				}
			}
			IL_008C:
			IL_011D:
			spr\u19CF.ᜁ(A_0, sprἥ, this.Text, graphicsProperties.Font, graphicsProperties.StringFormat);
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0008C220 File Offset: 0x0008B220
		internal override float GetFontHeight(PdfFontFamily family)
		{
			switch (0)
			{
			default:
			{
				float num;
				for (;;)
				{
					IL_0027:
					PdfFontBase pdfFontBase = new PdfFont(family, 12f);
					float width = pdfFontBase.MeasureString(this.Text).Width;
					num = 12f * (base.Bounds.Size.Width - 4f * base.BorderWidth) / width;
					for (;;)
					{
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_009E;
							case 1:
								goto IL_00BB;
							case 2:
								if (num <= 12f)
								{
									num2 = 3;
									continue;
								}
								num2 = 0;
								continue;
							case 3:
								num2 = 1;
								continue;
							}
							goto IL_0027;
						}
						IL_00BB:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_00D1;
						}
					}
				}
				IL_009E:
				return 12f;
				IL_00D1:
				if (true)
				{
				}
				if (false)
				{
				}
				return num;
			}
			}
		}

		/// <summary>
		/// Adds Print action to current button field.</summary>
		/// <remarks>Clicking on the specified button will trigger the Print Dialog Box.</remarks>
		// Token: 0x06000482 RID: 1154 RVA: 0x0008C314 File Offset: 0x0008B314
		public void AddPrintAction()
		{
			int num = 17;
			if (true)
			{
			}
			spr\u1C3E spr_u1C3E = new spr\u1C3E();
			spr_u1C3E.ᜁ(PdfNamedAction.b("솎", num), new spr\u2017(PdfNamedAction.b("\udf8e\ue390朗ﮔ\ue396", num)));
			spr_u1C3E.ᜁ(PdfNamedAction.b("\udc8e", num), new spr\u2017(PdfNamedAction.b("솎\uf090ﺒ\uf094\uf396", num)));
			spr\u2077 spr_u = base.Dictionary.ᜈ(PdfNamedAction.b("쒎\uf890\uf792\ue694", num)) as spr\u2077;
			if (spr_u != null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00DE;
				}
				if (false)
				{
				}
				spr\u1736 spr_u2 = spr_u.ᜂ(0) as spr\u1736;
				spr\u1C3E spr_u1C3E2 = spr_u2.ᜅ() as spr\u1C3E;
				spr_u1C3E2.ᜁ(PdfNamedAction.b("캎", num), spr_u1C3E);
				return;
			}
			IL_00DE:
			base.Dictionary.ᜁ(PdfNamedAction.b("캎", num), spr_u1C3E);
		}

		// Token: 0x04000523 RID: 1315
		private bool \u25D9\u00B0\u0085\u008A;

		// Token: 0x04000524 RID: 1316
		private byte \u2609\u00AE\u00AF\u00A9;

		// Token: 0x04000525 RID: 1317
		private bool \u2609\u00A8\u00AE\u0099;

		// Token: 0x04000526 RID: 1318
		private long[] \u25D8\u0080\u00A4\u0087;

		// Token: 0x04000527 RID: 1319
		private bool[] \u25D8ª\u00A6\u0093;

		// Token: 0x04000528 RID: 1320
		private float \u25D8\u008D\u00A3\u008F;

		// Token: 0x04000529 RID: 1321
		private new PdfButtonWidgetItemCollection ᜀ;
	}
}
