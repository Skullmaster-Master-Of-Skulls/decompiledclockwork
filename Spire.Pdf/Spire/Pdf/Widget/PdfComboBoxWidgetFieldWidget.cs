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
	/// Represents the combo box field of an existing item.
	/// </summary>
	// Token: 0x0200006A RID: 106
	public class PdfComboBoxWidgetFieldWidget : PdfChoiceWidgetFieldWidget
	{
		/// <summary>
		/// Gets or sets a value indicating whether this  is editable.
		/// </summary>
		/// <value>True if the drop down list is editable, false otherwise. Default is false.</value>
		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060002EE RID: 750 RVA: 0x000788E0 File Offset: 0x000778E0
		// (set) Token: 0x060002EF RID: 751 RVA: 0x00078930 File Offset: 0x00077930
		public bool Editable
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
				return (FieldFlags.Edit & this.Flags) != FieldFlags.Default;
			}
			set
			{
				if (value)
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
						break;
					}
					this.Flags |= FieldFlags.Edit;
					return;
				}
				this.Flags -= 262144;
			}
		}

		/// <summary>
		/// Gets the collection of combo box items.
		/// </summary>
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x00078998 File Offset: 0x00077998
		public PdfComboBoxWidgetItemCollection WidgetItems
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

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x000789DC File Offset: 0x000779DC
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x00078A20 File Offset: 0x00077A20
		internal new int SelectedIndex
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
				return base.GetSelectedIndex()[0];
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
				base.SetSelectedIndex(new int[] { value });
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x00078A70 File Offset: 0x00077A70
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x00078AB4 File Offset: 0x00077AB4
		public new string SelectedValue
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
				return base.GetSelectedValue()[0];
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
				base.SetSelectedValue(new string[] { value });
			}
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00078B04 File Offset: 0x00077B04
		internal PdfComboBoxWidgetFieldWidget(spr\u1C3E A_0, spr\u202B A_1)
			: base(A_0, A_1)
		{
			spr\u2077 spr_u = base.Kids;
			this.ᜀ = new PdfComboBoxWidgetItemCollection();
			if (spr_u != null)
			{
				for (int i = 0; i < spr_u.ᜈ(); i++)
				{
					spr\u1C3E spr_u1C3E = A_1.ᜄ(spr_u.ᜂ(i)) as spr\u1C3E;
					PdfComboBoxWidgetWidgetItem pdfComboBoxWidgetWidgetItem = new PdfComboBoxWidgetWidgetItem(this, i, spr_u1C3E);
					this.ᜀ.ᜀ(pdfComboBoxWidgetWidgetItem);
				}
			}
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00078B70 File Offset: 0x00077B70
		internal override void Draw()
		{
			int num = 16;
			switch (0)
			{
			default:
			{
				RectangleF rectangleF;
				string text;
				PdfTemplate pdfTemplate;
				for (;;)
				{
					base.Draw();
					rectangleF = base.Bounds;
					rectangleF.Location = PointF.Empty;
					text = string.Empty;
					int num2 = 3;
					for (;;)
					{
						spr\u2077 spr_u;
						switch (num2)
						{
						case 0:
							text = base.SelectedItem[0].Text;
							num2 = 9;
							continue;
						case 1:
							if (base.Dictionary.ᜆ(PdfNamedAction.b("쪍욏", num)))
							{
								num2 = 10;
								continue;
							}
							goto IL_021E;
						case 2:
							goto IL_01BA;
						case 3:
							if (this.SelectedIndex == -1)
							{
								num2 = 1;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0171;
							default:
								if (false)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						case 4:
							goto IL_01BA;
						case 5:
							if (spr_u.ᜈ() > 1)
							{
								goto IL_0171;
							}
							goto IL_0287;
						case 6:
						{
							int num3 = 0;
							num2 = 4;
							continue;
						}
						case 7:
							num2 = 5;
							continue;
						case 8:
							if (spr_u != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_0287;
						case 9:
							goto IL_021E;
						case 10:
							text = (base.Dictionary.ᜈ(PdfNamedAction.b("쪍욏", num)) as sprᡧ).ᜋ();
							num2 = 12;
							continue;
						case 11:
						{
							int num3;
							if (num3 >= spr_u.ᜈ())
							{
								num2 = 13;
								continue;
							}
							PdfFieldWidgetItem pdfFieldWidgetItem = this.WidgetItems[num3];
							pdfTemplate = new PdfTemplate(pdfFieldWidgetItem.Size);
							rectangleF = pdfFieldWidgetItem.Bounds;
							rectangleF.Location = PointF.Empty;
							this.ᜀ(pdfTemplate.Graphics, pdfFieldWidgetItem);
							pdfTemplate.Graphics.DrawString(text, pdfFieldWidgetItem.Font, pdfFieldWidgetItem.ForeBrush, rectangleF, pdfFieldWidgetItem.StringFormat);
							pdfFieldWidgetItem.Page.Canvas.DrawTemplate(pdfTemplate, pdfFieldWidgetItem.Bounds.Location);
							num3++;
							num2 = 2;
							continue;
						}
						case 12:
							goto IL_021E;
						case 13:
							goto IL_01DF;
						}
						break;
						IL_0171:
						num2 = 6;
						continue;
						IL_01BA:
						num2 = 11;
						continue;
						IL_021E:
						pdfTemplate = new PdfTemplate(rectangleF.Size);
						spr_u = base.Kids;
						num2 = 8;
					}
				}
				IL_01DF:
				if (true)
				{
				}
				return;
				IL_0287:
				this.ᜀ(pdfTemplate.Graphics, null);
				pdfTemplate.Graphics.DrawString(text, base.Font, base.ForeBrush, rectangleF, base.StringFormat);
				this.Page.Canvas.DrawTemplate(pdfTemplate, base.Bounds.Location);
				return;
			}
			}
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00078E50 File Offset: 0x00077E50
		internal override void BeginSave()
		{
			switch (0)
			{
			default:
			{
				for (;;)
				{
					base.BeginSave();
					spr\u2077 spr_u = base.Kids;
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							int num2 = 0;
							num = 5;
							continue;
						}
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00EC;
							default:
								if (false)
								{
								}
								goto IL_0068;
							}
							break;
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
							if (true)
							{
							}
							if (spr_u != null)
							{
								num = 0;
								continue;
							}
							goto IL_00F2;
						case 5:
							goto IL_00EC;
						}
						break;
						IL_0068:
						num = 2;
						continue;
						IL_00EC:
						goto IL_0068;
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

		// Token: 0x060002F8 RID: 760 RVA: 0x00078F6C File Offset: 0x00077F6C
		private new void ᜀ(spr\u1C3E A_0, PdfFieldWidgetItem A_1)
		{
			int num = 8;
			int num2 = 11;
			spr\u1C3E spr_u1C3E;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.Form.NeedAppearances = true;
					num2 = 12;
					continue;
				case 1:
					if (spr_u1C3E != null)
					{
						num2 = 4;
						continue;
					}
					return;
				case 2:
					if (this.Form.SetAppearanceDictionary)
					{
						num2 = 0;
						continue;
					}
					return;
				case 3:
					num2 = 13;
					continue;
				case 4:
					num2 = 8;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0068;
					default:
					{
						if (true)
						{
						}
						if (false)
						{
						}
						RectangleF bounds = A_1.Bounds;
						num2 = 6;
						continue;
					}
					}
					break;
				case 6:
					goto IL_00DF;
				case 7:
					goto IL_019F;
				case 8:
					if (spr_u1C3E.ᜆ(PdfNamedAction.b("종", num)))
					{
						num2 = 14;
						continue;
					}
					return;
				case 9:
				{
					if (A_1 != null)
					{
						num2 = 5;
						continue;
					}
					RectangleF bounds2 = base.Bounds;
					num2 = 7;
					continue;
				}
				case 10:
					spr_u1C3E = base.CrossTable.ᜄ(A_0.ᜈ(PdfNamedAction.b("입\ud887", num))) as spr\u1C3E;
					num2 = 1;
					continue;
				case 12:
					return;
				case 13:
					if (A_0.ᜆ(PdfNamedAction.b("입\ud887", num)))
					{
						num2 = 10;
						continue;
					}
					goto IL_0127;
				case 14:
					num2 = 9;
					continue;
				}
				if (A_0 != null)
				{
					num2 = 3;
					continue;
				}
				IL_0127:
				num2 = 2;
			}
			IL_0068:
			PdfTemplate pdfTemplate = new PdfTemplate(base.Bounds.Size);
			this.ᜀ(pdfTemplate.Graphics, A_1);
			spr_u1C3E.ᜇ(PdfNamedAction.b("종", num));
			spr_u1C3E.ᜁ(PdfNamedAction.b("종", num), new spr\u1736(pdfTemplate));
			A_0.ᜁ(PdfNamedAction.b("입\ud887", num), spr_u1C3E);
			return;
			IL_00DF:
			IL_019F:
			goto IL_0068;
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x000791A8 File Offset: 0x000781A8
		private new void ᜀ(PdfCanvas A_0, PdfFieldWidgetItem A_1)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			PdfStyledFieldWidget.GraphicsProperties graphicsProperties;
			base.GetGraphicsProperties(out graphicsProperties, A_1);
			graphicsProperties.Rect.Location = PointF.Empty;
			sprἥ sprἥ = new sprἥ(graphicsProperties.Rect, graphicsProperties.BackBrush, graphicsProperties.ForeBrush, graphicsProperties.Pen, graphicsProperties.Style, graphicsProperties.BorderWidth, graphicsProperties.ShadowBrush, graphicsProperties.RotationAngle);
			spr\u19CF.ᜂ(A_0, sprἥ);
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00079244 File Offset: 0x00078244
		internal override float GetFontHeight(PdfFontFamily family)
		{
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				List<float> list = new List<float>();
				IEnumerator enumerator = base.SelectedItem.GetEnumerator();
				try
				{
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00E1;
						case 2:
						{
							if (!enumerator.MoveNext())
							{
								num = 3;
								continue;
							}
							PdfListWidgetItem pdfListWidgetItem = (PdfListWidgetItem)enumerator.Current;
							PdfFont pdfFont = new PdfFont(family, 12f);
							list.Add(pdfFont.MeasureString(pdfListWidgetItem.Text).Width);
							num = 1;
							continue;
						}
						case 3:
							num = 0;
							continue;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00E1;
							default:
								if (false)
								{
								}
								break;
							}
							break;
						}
						IL_00B8:
						num = 2;
						continue;
						goto IL_00B8;
					}
					IL_00E1:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								disposable.Dispose();
								num = 2;
								continue;
							case 1:
								if (disposable != null)
								{
									num = 0;
									continue;
								}
								goto IL_012B;
							case 2:
								goto IL_0129;
							}
							break;
						}
					}
					IL_0129:
					IL_012B:;
				}
				list.Sort();
				return 12f * (base.Bounds.Size.Width - 4f * base.BorderWidth) / list[list.Count - 1];
			}
			}
		}

		// Token: 0x040004B7 RID: 1207
		private int \u25D8\u00AE\u008A\u0091;

		// Token: 0x040004B8 RID: 1208
		private int \u2593\u009A\u0098\u00A0;

		// Token: 0x040004B9 RID: 1209
		private string[] \u2593\u009B\u0087\u0081;

		// Token: 0x040004BA RID: 1210
		private byte[] \u2593\u008D\u009C\u008E;

		// Token: 0x040004BB RID: 1211
		private float \u2460\u009C\u008F\u0080;

		// Token: 0x040004BC RID: 1212
		private new PdfComboBoxWidgetItemCollection ᜀ;
	}
}
