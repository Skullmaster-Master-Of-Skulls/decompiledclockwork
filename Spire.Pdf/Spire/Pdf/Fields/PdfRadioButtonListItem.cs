using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents an item of a radio button list.
	/// </summary>
	// Token: 0x0200009B RID: 155
	public class PdfRadioButtonListItem : PdfCheckFieldBase, sprℓ
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x0600057D RID: 1405 RVA: 0x00094C70 File Offset: 0x00093C70
		public PdfRadioButtonListItem()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="value">The value.</param>
		// Token: 0x0600057E RID: 1406 RVA: 0x00094C90 File Offset: 0x00093C90
		public PdfRadioButtonListItem(string value)
		{
			this.Value = value;
		}

		/// <summary>
		/// Gets the form of the field.
		/// </summary>
		/// <value>The  object of the field.</value>
		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x00094CB8 File Offset: 0x00093CB8
		public override PdfForm Form
		{
			get
			{
				if (this.ᜀ != null)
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
						return this.ᜀ.Form;
					}
				}
				return null;
			}
		}

		/// <summary>
		/// Gets or sets the bounds.
		/// </summary>
		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x00094D0C File Offset: 0x00093D0C
		// (set) Token: 0x06000581 RID: 1409 RVA: 0x00094D9C File Offset: 0x00093D9C
		public override RectangleF Bounds
		{
			get
			{
				RectangleF rectangleF;
				for (;;)
				{
					rectangleF = base.Bounds;
					if (true)
					{
					}
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return rectangleF;
						case 1:
							if (this.ᜀ != null)
							{
								num = 2;
								continue;
							}
							return rectangleF;
						case 2:
							rectangleF = base.ᜀ(this.ᜀ.Page, rectangleF);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return rectangleF;
							default:
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				return rectangleF;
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
				base.Bounds = value;
			}
		}

		/// <summary>
		/// Gets or sets the value.
		/// </summary>
		/// <value>The value.</value>
		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x00094DE0 File Offset: 0x00093DE0
		// (set) Token: 0x06000583 RID: 1411 RVA: 0x00094E24 File Offset: 0x00093E24
		public string Value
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
				int num = 6;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_0086;
					case 2:
						if (value.Length == 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_00A6;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0066;
						default:
							goto IL_004A;
						}
						break;
					}
					if (value == null)
					{
						num2 = 3;
						continue;
					}
					IL_0066:
					if (true)
					{
					}
					num2 = 2;
				}
				IL_004A:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("튃\ue785\ue487ﾉ\ue98b", num));
				IL_0086:
				throw new ArgumentException(PdfNamedAction.b("튃\ue785\ue487ﾉ\ue98b꺍\uf38f\uf391望뚕\uf697\uf599\ue89b뺝슟잡蒣장욧誩즫쎭삯욱춳隵쮷캹캻ힽ꺿ꗁ\ueac3", num));
				IL_00A6:
				this.ᜁ = value;
			}
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00094EE0 File Offset: 0x00093EE0
		protected override void Initialize()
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
			base.Initialize();
			base.Widget.ᜀ(new EventHandler(this.ᜀ));
			base.Style = PdfCheckBoxStyle.Circle;
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x00094F40 File Offset: 0x00093F40
		internal void ᜀ(PdfRadioButtonListField A_0)
		{
			int num = 4;
			switch (0)
			{
			default:
				for (;;)
				{
					base.Widget.ᜀ(A_0);
					int num2 = 15;
					for (;;)
					{
						PdfNewPage pdfNewPage;
						spr\u2077 spr_u;
						spr\u1736 spr_u2;
						PdfNewPage pdfNewPage2;
						switch (num2)
						{
						case 0:
							if (A_0 == null)
							{
								num2 = 5;
								continue;
							}
							pdfNewPage.Annotations.Add(base.Widget);
							num2 = 2;
							continue;
						case 1:
							goto IL_02CF;
						case 2:
							goto IL_0192;
						case 3:
						{
							int num3 = spr_u.ᜁ(spr_u2);
							num2 = 13;
							continue;
						}
						case 4:
						{
							if (pdfNewPage != null)
							{
								num2 = 11;
								continue;
							}
							PdfPageWidget pdfPageWidget = A_0.Page as PdfPageWidget;
							spr\u1C3E spr_u1C3E = pdfPageWidget.Dictionary;
							spr_u = null;
							num2 = 17;
							continue;
						}
						case 5:
						{
							int num4 = pdfNewPage.Annotations.IndexOf(base.Widget);
							pdfNewPage.Annotations.RemoveAt(num4);
							num2 = 6;
							continue;
						}
						case 6:
							goto IL_0131;
						case 7:
							num2 = 20;
							continue;
						case 8:
						{
							PdfPageWidget pdfPageWidget;
							spr\u1C3E spr_u1C3E;
							spr_u = pdfPageWidget.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("쎁\uea83\ue885\ue787ﺉﾋ", num))) as spr\u2077;
							num2 = 9;
							continue;
						}
						case 9:
							goto IL_02CF;
						case 10:
							goto IL_022E;
						case 11:
							num2 = 0;
							continue;
						case 12:
							if (A_0 == null)
							{
								num2 = 3;
								continue;
							}
							base.ᜁ(A_0.Page, base.Widget.Rectangle);
							spr_u.ᜃ(spr_u2);
							num2 = 19;
							continue;
						case 13:
						{
							int num3;
							if (num3 >= 0)
							{
								num2 = 16;
								continue;
							}
							goto IL_0202;
						}
						case 14:
							goto IL_0202;
						case 15:
							if (A_0 == null)
							{
								num2 = 7;
								continue;
							}
							num2 = 18;
							continue;
						case 16:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02FC;
							default:
							{
								if (false)
								{
								}
								int num3;
								spr_u.ᜁ(num3);
								num2 = 14;
								continue;
							}
							}
							break;
						case 17:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("쎁\uea83\ue885\ue787ﺉﾋ", num)))
							{
								num2 = 8;
								continue;
							}
							spr_u = new spr\u2077();
							num2 = 1;
							continue;
						}
						case 18:
							pdfNewPage2 = A_0.Page as PdfNewPage;
							goto IL_01C5;
						case 19:
							goto IL_0202;
						case 20:
							pdfNewPage2 = this.ᜀ.Page as PdfNewPage;
							goto IL_01C5;
						}
						break;
						IL_01C5:
						pdfNewPage = pdfNewPage2;
						num2 = 4;
						continue;
						IL_0202:
						A_0.Page.Dictionary.ᜁ(PdfNamedAction.b("쎁\uea83\ue885\ue787ﺉﾋ", num), spr_u);
						num2 = 10;
						continue;
						IL_02CF:
						spr_u2 = new spr\u1736(base.Widget);
						num2 = 12;
					}
				}
				IL_0131:
				if (true)
				{
				}
				IL_0192:
				IL_022E:
				IL_02FC:
				this.ᜀ = A_0;
				return;
			}
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0009525C File Offset: 0x0009425C
		private void ᜀ(object A_0, EventArgs A_1)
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
			this.Save();
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x000952A0 File Offset: 0x000942A0
		internal override void Save()
		{
			int num = 17;
			for (;;)
			{
				base.Save();
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (!this.Form.NeedAppearances)
						{
							num2 = 6;
							continue;
						}
						return;
					case 1:
						if (this.Form != null)
						{
							if (true)
							{
							}
							num2 = 4;
							continue;
						}
						return;
					case 2:
						if (this.ᜀ.SelectedItem == this)
						{
							num2 = 5;
							continue;
						}
						base.Widget.ᜀ(PdfNamedAction.b("삎\uf790\uf592", num));
						num2 = 3;
						continue;
					case 3:
						return;
					case 4:
						num2 = 0;
						continue;
					case 5:
						goto IL_00E0;
					case 6:
						for (;;)
						{
							string text = this.ᜀ();
							base.Widget.ᜇ().Normal.OnMappingName = text;
							base.Widget.ᜇ().Pressed.OnMappingName = text;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_00B6;
							}
						}
						IL_00B6:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				}
			}
			IL_00E0:
			base.Widget.ᜀ(this.ᜀ());
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x000953EC File Offset: 0x000943EC
		protected override void DrawAppearance()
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
			base.DrawAppearance();
			sprἥ sprἥ = new sprἥ(new RectangleF(PointF.Empty, base.Size), base.BackBrush, base.ForeBrush, base.BorderPen, base.BorderStyle, base.BorderWidth, base.ShadowBrush, base.RotationAngle);
			PdfTemplate pdfTemplate = base.Widget.ᜇ().Normal.On;
			spr\u19CF.ᜀ(pdfTemplate.Graphics, sprἥ, base.StyleToString(base.Style), PdfCheckFieldState.Checked);
			pdfTemplate = base.Widget.ᜇ().Normal.Off;
			spr\u19CF.ᜀ(pdfTemplate.Graphics, sprἥ, base.StyleToString(base.Style), PdfCheckFieldState.Unchecked);
			pdfTemplate = base.Widget.ᜇ().Pressed.On;
			spr\u19CF.ᜀ(pdfTemplate.Graphics, sprἥ, base.StyleToString(base.Style), PdfCheckFieldState.PressedChecked);
			pdfTemplate = base.Widget.ᜇ().Pressed.Off;
			spr\u19CF.ᜀ(pdfTemplate.Graphics, sprἥ, base.StyleToString(base.Style), PdfCheckFieldState.PressedUnchecked);
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0009552C File Offset: 0x0009452C
		private string ᜀ()
		{
			if (true)
			{
			}
			if (this.ᜁ == string.Empty)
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
					break;
				}
				return this.ᜀ.Items.IndexOf(this).ToString();
			}
			return this.ᜁ;
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0009559C File Offset: 0x0009459C
		internal override void Draw()
		{
			sprἥ sprἥ;
			PdfCheckFieldState pdfCheckFieldState;
			for (;;)
			{
				base.ᜀ(this.ᜀ.Page, base.Widget);
				sprἥ = new sprἥ(this.Bounds, base.BackBrush, base.ForeBrush, base.BorderPen, base.BorderStyle, base.BorderWidth, base.ShadowBrush, base.RotationAngle);
				pdfCheckFieldState = PdfCheckFieldState.Unchecked;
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
							goto IL_0098;
						}
						goto Block_2;
					case 1:
						if (this.ᜀ.SelectedValue == this.Value)
						{
							num = 3;
							continue;
						}
						goto IL_00FB;
					case 2:
						if (this.ᜀ.SelectedIndex >= 0)
						{
							if (true)
							{
							}
							num = 4;
							continue;
						}
						goto IL_00FB;
					case 3:
						pdfCheckFieldState = PdfCheckFieldState.Checked;
						goto IL_0098;
					case 4:
						num = 1;
						continue;
					}
					break;
					IL_0098:
					num = 0;
				}
			}
			Block_2:
			if (false)
			{
			}
			IL_00FB:
			spr\u19CF.ᜀ(this.ᜀ.Page.Canvas, sprἥ, base.StyleToString(base.Style), pdfCheckFieldState);
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x000956C8 File Offset: 0x000946C8
		spr\u23E2 sprℓ.Element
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
				return ((sprℓ)base.Widget).ᜀ();
			}
		}

		// Token: 0x0400058B RID: 1419
		private bool \u25D9\u008B\u0094\u0085;

		// Token: 0x0400058C RID: 1420
		private new PdfRadioButtonListField ᜀ;

		// Token: 0x0400058D RID: 1421
		private long \u2460\u00A1\u00A0\u00A4;

		// Token: 0x0400058E RID: 1422
		private string[] \u2609\u008D\u00A8\u00A2;

		// Token: 0x0400058F RID: 1423
		private long[] \u25D8\u0093\u008E\u009C;

		// Token: 0x04000590 RID: 1424
		private bool \u2460ª\u00A1\u00AE;

		// Token: 0x04000591 RID: 1425
		private new string ᜁ = string.Empty;
	}
}
