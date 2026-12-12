using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Fields;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents loaded list box field.
	/// </summary>
	// Token: 0x02000080 RID: 128
	public class PdfListBoxWidgetFieldWidget : PdfChoiceWidgetFieldWidget
	{
		/// <summary>
		/// Gets or sets a value indicating whether the field is multiselectable..
		/// </summary>
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x000828FC File Offset: 0x000818FC
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x0008294C File Offset: 0x0008194C
		public bool MultiSelect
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
				return (FieldFlags.MultiSelect & this.Flags) != FieldFlags.Default;
			}
			set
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
					if (!value)
					{
						this.Flags &= ~FieldFlags.MultiSelect;
						return;
					}
					break;
				}
				this.Flags |= FieldFlags.MultiSelect;
			}
		}

		/// <summary>
		/// Gets the items.
		/// </summary>
		/// <value>The collection of list box items.</value>
		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x000829B4 File Offset: 0x000819B4
		public PdfListWidgetFieldItemCollection Items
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

		// Token: 0x060003E8 RID: 1000 RVA: 0x000829F8 File Offset: 0x000819F8
		internal PdfListBoxWidgetFieldWidget(spr\u1C3E A_0, spr\u202B A_1)
			: base(A_0, A_1)
		{
			spr\u2077 spr_u = base.Kids;
			this.ᜀ = new PdfListWidgetFieldItemCollection();
			if (spr_u != null)
			{
				for (int i = 0; i < spr_u.ᜈ(); i++)
				{
					spr\u1C3E spr_u1C3E = A_1.ᜄ(spr_u.ᜂ(i)) as spr\u1C3E;
					PdfListFieldWidgetItem pdfListFieldWidgetItem = new PdfListFieldWidgetItem(this, i, spr_u1C3E);
					this.ᜀ.ᜀ(pdfListFieldWidgetItem);
				}
			}
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00082A64 File Offset: 0x00081A64
		internal override void Draw()
		{
			switch (0)
			{
			default:
			{
				PdfTemplate pdfTemplate;
				for (;;)
				{
					base.Draw();
					pdfTemplate = new PdfTemplate(base.Bounds.Size);
					spr\u2077 spr_u = base.Kids;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (spr_u != null)
							{
								num = 2;
								continue;
							}
							goto IL_0153;
						case 1:
						{
							int num2 = 0;
							num = 4;
							continue;
						}
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_008F;
							default:
								if (false)
								{
								}
								num = 6;
								continue;
							}
							break;
						case 3:
							goto IL_007D;
						case 4:
							goto IL_007D;
						case 5:
							goto IL_009B;
						case 6:
							if (spr_u.ᜈ() > 1)
							{
								num = 1;
								continue;
							}
							goto IL_0153;
						case 7:
						{
							int num2;
							if (num2 >= spr_u.ᜈ())
							{
								goto IL_008F;
							}
							PdfFieldWidgetItem pdfFieldWidgetItem = this.Items[num2];
							pdfTemplate = new PdfTemplate(pdfFieldWidgetItem.Size);
							this.ᜀ(pdfTemplate.Graphics, pdfFieldWidgetItem);
							pdfFieldWidgetItem.Page.Canvas.DrawTemplate(pdfTemplate, base.Bounds.Location);
							num2++;
							num = 3;
							continue;
						}
						}
						break;
						IL_007D:
						num = 7;
						continue;
						IL_008F:
						num = 5;
					}
				}
				IL_009B:
				if (true)
				{
				}
				return;
				IL_0153:
				this.ᜀ(pdfTemplate.Graphics, null);
				this.Page.Canvas.DrawTemplate(pdfTemplate, base.Bounds.Location);
				return;
			}
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00082BF4 File Offset: 0x00081BF4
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
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0067:
						num = 4;
						break;
					default:
						if (false)
						{
						}
						num = 2;
						break;
					}
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0072;
						case 1:
						{
							int num2;
							if (num2 >= spr_u.ᜈ())
							{
								num = 5;
								continue;
							}
							if (true)
							{
							}
							spr\u1C3E spr_u1C3E = base.CrossTable.ᜄ(spr_u.ᜂ(num2)) as spr\u1C3E;
							this.ᜀ(spr_u1C3E, this.Items[num2]);
							num2++;
							num = 0;
							continue;
						}
						case 2:
							goto IL_0061;
						case 3:
							goto IL_0072;
						case 4:
						{
							int num2 = 0;
							num = 3;
							continue;
						}
						case 5:
							return;
						}
						goto IL_002F;
						IL_0072:
						num = 1;
					}
					IL_0061:
					if (spr_u != null)
					{
						goto IL_0067;
					}
					goto IL_00EF;
				}
				return;
				IL_00EF:
				spr\u1C3E spr_u1C3E2 = base.ᜁ(base.Dictionary, base.CrossTable);
				this.ᜀ(spr_u1C3E2, null);
				return;
			}
			}
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x00082D0C File Offset: 0x00081D0C
		private new void ᜀ(spr\u1C3E A_0, PdfFieldWidgetItem A_1)
		{
			int num = 5;
			int num2 = 11;
			spr\u1C3E spr_u1C3E;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0217;
				case 1:
					goto IL_009E;
				case 2:
					goto IL_01A5;
				case 3:
					if (A_0.ᜆ(PdfNamedAction.b("슂햄", num)))
					{
						num2 = 10;
						continue;
					}
					goto IL_0065;
				case 4:
					num2 = 9;
					continue;
				case 5:
					num2 = 2;
					continue;
				case 6:
					if (spr_u1C3E != null)
					{
						num2 = 8;
						continue;
					}
					return;
				case 7:
					goto IL_0171;
				case 8:
					num2 = 7;
					continue;
				case 9:
					if (A_1 != null)
					{
						num2 = 5;
						continue;
					}
					num2 = 0;
					continue;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0171;
					default:
						if (false)
						{
						}
						spr_u1C3E = base.CrossTable.ᜄ(A_0.ᜈ(PdfNamedAction.b("슂햄", num))) as spr\u1C3E;
						num2 = 6;
						continue;
					}
					break;
				case 12:
					num2 = 3;
					continue;
				case 13:
					if (this.Form.SetAppearanceDictionary)
					{
						num2 = 14;
						continue;
					}
					return;
				case 14:
					this.Form.NeedAppearances = true;
					num2 = 1;
					continue;
				}
				if (A_0 != null)
				{
					num2 = 12;
					continue;
				}
				IL_0065:
				num2 = 13;
				continue;
				IL_0171:
				if (!spr_u1C3E.ᜆ(PdfNamedAction.b("춂", num)))
				{
					return;
				}
				num2 = 4;
			}
			IL_009E:
			if (true)
			{
			}
			return;
			IL_01A5:
			RectangleF rectangleF = A_1.Bounds;
			IL_01AD:
			RectangleF rectangleF2 = rectangleF;
			PdfTemplate pdfTemplate = new PdfTemplate(rectangleF2.Size);
			this.ᜀ(pdfTemplate.Graphics, A_1);
			spr_u1C3E.ᜇ(PdfNamedAction.b("춂", num));
			spr_u1C3E.ᜁ(PdfNamedAction.b("춂", num), new spr\u1736(pdfTemplate));
			A_0.ᜁ(PdfNamedAction.b("슂햄", num), spr_u1C3E);
			return;
			IL_0217:
			rectangleF = base.Bounds;
			goto IL_01AD;
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x00082F38 File Offset: 0x00081F38
		private new void ᜀ(PdfCanvas A_0, PdfFieldWidgetItem A_1)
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
			PdfStyledFieldWidget.GraphicsProperties graphicsProperties;
			base.GetGraphicsProperties(out graphicsProperties, A_1);
			graphicsProperties.Rect.Location = PointF.Empty;
			sprἥ sprἥ = new sprἥ(graphicsProperties.Rect, graphicsProperties.BackBrush, graphicsProperties.ForeBrush, graphicsProperties.Pen, graphicsProperties.Style, graphicsProperties.BorderWidth, graphicsProperties.ShadowBrush, graphicsProperties.RotationAngle);
			PdfListFieldItemCollection pdfListFieldItemCollection = this.ᜀ(base.Values);
			spr\u19CF.ᜀ(A_0, sprἥ, pdfListFieldItemCollection, base.SelectedIndex, graphicsProperties.Font, graphicsProperties.StringFormat);
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x00082FF4 File Offset: 0x00081FF4
		private new PdfListFieldItemCollection ᜀ(PdfListWidgetItemCollection A_0)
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
				switch (0)
				{
				}
				break;
			}
			if (true)
			{
			}
			PdfListFieldItemCollection pdfListFieldItemCollection = new PdfListFieldItemCollection();
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
						}
						PdfListWidgetItem pdfListWidgetItem = (PdfListWidgetItem)enumerator.Current;
						pdfListFieldItemCollection.Add(new PdfListFieldItem(pdfListWidgetItem.Text, pdfListWidgetItem.Value));
						num = 0;
						continue;
					}
					case 3:
						num = 4;
						continue;
					case 4:
						goto IL_00BD;
					}
					IL_0098:
					num = 1;
					continue;
					goto IL_0098;
				}
				IL_00BD:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (disposable != null)
							{
								num = 1;
								continue;
							}
							goto IL_0103;
						case 1:
							disposable.Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_0101;
						}
						break;
					}
				}
				IL_0101:
				IL_0103:;
			}
			return pdfListFieldItemCollection;
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x00083120 File Offset: 0x00082120
		internal override float GetFontHeight(PdfFontFamily family)
		{
			switch (0)
			{
			default:
			{
				float num;
				for (;;)
				{
					PdfListWidgetItemCollection values = base.Values;
					num = 0f;
					int num2 = 10;
					for (;;)
					{
						float num3;
						int num4;
						float num5;
						float num6;
						switch (num2)
						{
						case 0:
							goto IL_00BC;
						case 1:
							num = 12f * (base.Bounds.Size.Width - 4f * base.BorderWidth) / num3;
							num2 = 12;
							continue;
						case 2:
							return num;
						case 3:
						{
							int count;
							if (num4 >= count)
							{
								num2 = 1;
								continue;
							}
							PdfFontBase pdfFontBase;
							float width = pdfFontBase.MeasureString(values[num4].Text).Width;
							goto IL_0107;
						}
						case 4:
							goto IL_00BC;
						case 5:
						{
							if (true)
							{
							}
							PdfFontBase pdfFontBase = new PdfFont(family, 12f);
							num3 = pdfFontBase.MeasureString(values[0].Text).Width;
							num4 = 1;
							int count = values.Count;
							num2 = 4;
							continue;
						}
						case 6:
							num2 = 11;
							continue;
						case 7:
							num5 = num3;
							goto IL_020A;
						case 8:
						{
							float width;
							if (num3 <= width)
							{
								num2 = 6;
								continue;
							}
							num2 = 7;
							continue;
						}
						case 9:
							num6 = 12f;
							goto IL_01DC;
						case 10:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0107;
							default:
								if (false)
								{
								}
								if (values.Count > 0)
								{
									num2 = 5;
									continue;
								}
								return num;
							}
							break;
						case 11:
						{
							float width;
							num5 = width;
							goto IL_020A;
						}
						case 12:
							if (num <= 12f)
							{
								num2 = 13;
								continue;
							}
							num2 = 9;
							continue;
						case 13:
							num2 = 14;
							continue;
						case 14:
							num6 = num;
							goto IL_01DC;
						}
						break;
						IL_00BC:
						num2 = 3;
						continue;
						IL_0107:
						num2 = 8;
						continue;
						IL_01DC:
						num = num6;
						num2 = 2;
						continue;
						IL_020A:
						num3 = num5;
						num4++;
						num2 = 0;
					}
				}
				return num;
			}
			}
		}

		// Token: 0x040004F7 RID: 1271
		private bool \u25D8\u00AD\u008D\u008D;

		// Token: 0x040004F8 RID: 1272
		private string[] \u2609\u0085\u0082\u00AC;

		// Token: 0x040004F9 RID: 1273
		private int \u25D9\u00A6\u00A6\u008F;

		// Token: 0x040004FA RID: 1274
		private int \u25D8\u00AD\u00AC\u0098;

		// Token: 0x040004FB RID: 1275
		private byte \u25D9\u00AEª\u0083;

		// Token: 0x040004FC RID: 1276
		private new PdfListWidgetFieldItemCollection ᜀ;
	}
}
