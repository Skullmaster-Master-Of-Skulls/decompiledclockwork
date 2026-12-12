using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.Fields;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents loaded styled field.
	/// </summary>
	// Token: 0x02000067 RID: 103
	public class PdfStyledFieldWidget : PdfFieldWidget
	{
		/// <summary>
		/// Gets the actions of the field.
		/// </summary>
		/// <value>The actions.</value>
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000292 RID: 658 RVA: 0x00071B7C File Offset: 0x00070B7C
		public PdfFieldActions Actions
		{
			get
			{
				int num = 8;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00A5;
					case 1:
						this.ᜁ = new PdfFieldActions(this.Widget.ᜃ());
						base.Dictionary.ᜀ(PdfNamedAction.b("입즇", num), this.ᜁ);
						num2 = 0;
						continue;
					}
					IL_0025:
					if (true)
					{
					}
					if (this.ᜁ != null)
					{
						break;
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
						num2 = 1;
						continue;
					}
					goto IL_0025;
				}
				IL_00A5:
				return this.ᜁ;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000293 RID: 659 RVA: 0x00071C38 File Offset: 0x00070C38
		// (set) Token: 0x06000294 RID: 660 RVA: 0x00071C7C File Offset: 0x00070C7C
		public PdfAction MouseEnter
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
				return this.ᜃ;
			}
			set
			{
				int num = 15;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						this.ᜃ = value;
						this.ᜁ = new PdfFieldActions(this.Widget.ᜃ());
						spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
						spr_u1C3E.ᜀ(PdfNamedAction.b("첌캎", num), this.ᜁ);
						spr\u1C3E spr_u1C3E2 = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("첌캎", num))) as spr\u1C3E;
						spr_u1C3E2.ᜀ(PdfNamedAction.b("좌", num), this.ᜃ);
						spr_u1C3E.ᜁ(PdfNamedAction.b("첌캎", num), spr_u1C3E2);
						base.Changed = true;
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					case 1:
						return;
					}
					IL_0025:
					if (value == null)
					{
						break;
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
						num2 = 0;
						continue;
					}
					goto IL_0025;
				}
			}
		}

		/// <summary>
		/// Gets or sets the action to be performed when the mouse button is released 
		/// inside the annotations active area..
		/// </summary>
		/// <value>The mouse up action.</value>
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000295 RID: 661 RVA: 0x00071DA0 File Offset: 0x00070DA0
		// (set) Token: 0x06000296 RID: 662 RVA: 0x00071DE4 File Offset: 0x00070DE4
		public PdfAction MouseUp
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
				return this.ᜆ;
			}
			set
			{
				int num = 14;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 2:
					{
						if (true)
						{
						}
						this.ᜆ = value;
						this.ᜁ = new PdfFieldActions(this.Widget.ᜃ());
						spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
						spr_u1C3E.ᜀ(PdfNamedAction.b("춋쾍", num), this.ᜁ);
						spr\u1C3E spr_u1C3E2 = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("춋쾍", num))) as spr\u1C3E;
						spr_u1C3E2.ᜀ(PdfNamedAction.b("\ud98b", num), this.ᜆ);
						spr_u1C3E.ᜁ(PdfNamedAction.b("춋쾍", num), spr_u1C3E2);
						base.Changed = true;
						num2 = 0;
						continue;
					}
					}
					IL_0025:
					if (value == null)
					{
						break;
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
						num2 = 2;
						continue;
					}
					goto IL_0025;
				}
			}
		}

		/// <summary>
		/// Gets or sets the action to be performed when the mouse button is pressed inside the 
		/// annotations active area.
		/// </summary>
		/// <value>The mouse down action.</value>
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000297 RID: 663 RVA: 0x00071F08 File Offset: 0x00070F08
		// (set) Token: 0x06000298 RID: 664 RVA: 0x00071F4C File Offset: 0x00070F4C
		public PdfAction MouseDown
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
				return this.ᜅ;
			}
			set
			{
				int num = 17;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						this.ᜅ = value;
						this.ᜁ = new PdfFieldActions(this.Widget.ᜃ());
						spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
						spr_u1C3E.ᜀ(PdfNamedAction.b("캎킐", num), this.ᜁ);
						spr\u1C3E spr_u1C3E2 = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("캎킐", num))) as spr\u1C3E;
						spr_u1C3E2.ᜀ(PdfNamedAction.b("쮎", num), this.ᜅ);
						spr_u1C3E.ᜁ(PdfNamedAction.b("캎킐", num), spr_u1C3E2);
						base.Changed = true;
						num2 = 2;
						continue;
					}
					case 2:
						return;
					}
					IL_0025:
					if (true)
					{
					}
					if (value == null)
					{
						break;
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
						num2 = 0;
						continue;
					}
					goto IL_0025;
				}
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000299 RID: 665 RVA: 0x00072070 File Offset: 0x00071070
		// (set) Token: 0x0600029A RID: 666 RVA: 0x000720B4 File Offset: 0x000710B4
		public PdfAction MouseLeave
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
				return this.ᜄ;
			}
			set
			{
				int num = 11;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						this.ᜄ = value;
						this.ᜁ = new PdfFieldActions(this.Widget.ᜃ());
						spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
						spr_u1C3E.ᜀ(PdfNamedAction.b("좈쪊", num), this.ᜁ);
						spr\u1C3E spr_u1C3E2 = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("좈쪊", num))) as spr\u1C3E;
						spr_u1C3E2.ᜀ(PdfNamedAction.b("톈", num), this.ᜄ);
						spr_u1C3E.ᜁ(PdfNamedAction.b("좈쪊", num), spr_u1C3E2);
						base.Changed = true;
						num2 = 2;
						continue;
					}
					case 2:
						return;
					}
					IL_0025:
					if (true)
					{
					}
					if (value == null)
					{
						break;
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
						num2 = 0;
						continue;
					}
					goto IL_0025;
				}
			}
		}

		/// <summary>
		/// Gets or sets the action to be performed when the annotation receives the 
		/// input focus.
		/// </summary>
		/// <value>The got focus action.</value>
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600029B RID: 667 RVA: 0x000721D8 File Offset: 0x000711D8
		// (set) Token: 0x0600029C RID: 668 RVA: 0x0007221C File Offset: 0x0007121C
		public PdfAction GotFocus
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
				return this.ᜇ;
			}
			set
			{
				int num = 15;
				if (true)
				{
				}
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 2:
					{
						this.ᜇ = value;
						this.ᜁ = new PdfFieldActions(this.Widget.ᜃ());
						spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
						spr_u1C3E.ᜀ(PdfNamedAction.b("첌캎", num), this.ᜁ);
						spr\u1C3E spr_u1C3E2 = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("첌캎", num))) as spr\u1C3E;
						spr_u1C3E2.ᜀ(PdfNamedAction.b("쮌\ue08e", num), this.ᜇ);
						spr_u1C3E.ᜁ(PdfNamedAction.b("첌캎", num), spr_u1C3E2);
						base.Changed = true;
						num2 = 0;
						continue;
					}
					}
					IL_002D:
					if (value == null)
					{
						break;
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
						num2 = 2;
						continue;
					}
					goto IL_002D;
				}
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600029D RID: 669 RVA: 0x00072340 File Offset: 0x00071340
		private PdfRGBColor ForeColor
		{
			get
			{
				int num = 2;
				PdfRGBColor pdfRGBColor;
				for (;;)
				{
					spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
					pdfRGBColor = new PdfRGBColor(0, 0, 0);
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("쑿쎁", num)))
							{
								num2 = 3;
								continue;
							}
							return pdfRGBColor;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return pdfRGBColor;
							default:
								if (false)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						case 2:
							return pdfRGBColor;
						case 3:
						{
							sprᡧ sprᡧ = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("쑿쎁", num))) as sprᡧ;
							pdfRGBColor = this.ᜄ(sprᡧ.ᜋ());
							num2 = 2;
							continue;
						}
						case 4:
							if (spr_u1C3E != null)
							{
								if (true)
								{
								}
								num2 = 1;
								continue;
							}
							return pdfRGBColor;
						}
						break;
					}
				}
				return pdfRGBColor;
			}
		}

		/// <summary>
		/// Gets or sets the action to be performed when the annotation loses the 
		/// input focus.
		/// </summary>
		/// <value>The lost focus action.</value>
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600029E RID: 670 RVA: 0x00072448 File Offset: 0x00071448
		// (set) Token: 0x0600029F RID: 671 RVA: 0x0007248C File Offset: 0x0007148C
		public PdfAction LostFocus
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
				return this.ᜈ;
			}
			set
			{
				int num = 6;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 2:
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
							this.ᜈ = value;
							this.ᜁ = new PdfFieldActions(this.Widget.ᜃ());
							spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
							spr_u1C3E.ᜀ(PdfNamedAction.b("얃입", num), this.ᜁ);
							spr\u1C3E spr_u1C3E2 = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("얃입", num))) as spr\u1C3E;
							spr_u1C3E2.ᜀ(PdfNamedAction.b("욃\uea85", num), this.ᜈ);
							spr_u1C3E.ᜁ(PdfNamedAction.b("얃입", num), spr_u1C3E2);
							base.Changed = true;
							break;
						}
						}
						num2 = 0;
						continue;
					}
					if (true)
					{
					}
					if (value == null)
					{
						break;
					}
					num2 = 2;
				}
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x000725B0 File Offset: 0x000715B0
		internal spr\u2414 Widget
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
				return this.ᜂ;
			}
		}

		/// <summary>
		/// Gets or sets the bounds.
		/// </summary>
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x000725F4 File Offset: 0x000715F4
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x00072728 File Offset: 0x00071728
		public RectangleF Bounds
		{
			get
			{
				RectangleF rectangleF;
				for (;;)
				{
					rectangleF = this.ᜀ(base.Dictionary, base.CrossTable);
					int num = 6;
					for (;;)
					{
						if (true)
						{
						}
						switch (num)
						{
						case 0:
							return rectangleF;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00ED;
							default:
								if (false)
								{
								}
								num = 3;
								continue;
							}
							break;
						case 2:
							return rectangleF;
						case 3:
							goto IL_00ED;
						case 4:
							return rectangleF;
						case 5:
							rectangleF.Y = this.Page.Size.Height - (rectangleF.Y + rectangleF.Height);
							num = 0;
							continue;
						case 6:
							if (rectangleF.Y > 0f)
							{
								num = 1;
								continue;
							}
							rectangleF.Y = -(rectangleF.Y + rectangleF.Height);
							num = 4;
							continue;
						}
						break;
						IL_00ED:
						if (this.Page != null)
						{
							num = 5;
						}
						else
						{
							rectangleF.Y += rectangleF.Height;
							num = 2;
						}
					}
				}
				return rectangleF;
			}
			set
			{
				int num = 14;
				switch (0)
				{
				default:
				{
					spr\u22BC[] array;
					spr\u1C3E spr_u1C3E;
					for (;;)
					{
						RectangleF rectangleF = value;
						int num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (rectangleF == RectangleF.Empty)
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
										num2 = 3;
										continue;
									}
								}
								else
								{
									float height = this.Page.Size.Height;
									array = new spr\u22BC[]
									{
										new spr\u22BC(rectangleF.X),
										new spr\u22BC(height - (rectangleF.Y + rectangleF.Height)),
										new spr\u22BC(rectangleF.X + rectangleF.Width),
										new spr\u22BC(height - rectangleF.Y)
									};
									spr_u1C3E = base.Dictionary;
								}
								num2 = 4;
								continue;
							case 1:
								spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
								num2 = 2;
								continue;
							case 2:
								goto IL_0092;
							case 3:
								goto IL_0071;
							case 4:
								if (!spr_u1C3E.ᜆ(PdfNamedAction.b("\ude8b\ueb8d\uf38f\ue691", num)))
								{
									if (true)
									{
									}
									num2 = 1;
									continue;
								}
								goto IL_016B;
							}
							break;
						}
					}
					IL_0071:
					throw new ArgumentNullException(PdfNamedAction.b("ﺋ\ueb8d\uf38f\ue691\uf593\uf895ﾗ\uf699鍊", num));
					IL_0092:
					IL_016B:
					spr_u1C3E.ᜀ(PdfNamedAction.b("\ude8b\ueb8d\uf38f\ue691", num), array);
					base.Changed = true;
					return;
				}
				}
			}
		}

		/// <summary>
		/// Gets or sets the location.
		/// </summary>
		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x000728BC File Offset: 0x000718BC
		// (set) Token: 0x060002A4 RID: 676 RVA: 0x00072908 File Offset: 0x00071908
		public PointF Location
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
				return this.Bounds.Location;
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
				this.Bounds = new RectangleF(value, this.Bounds.Size);
			}
		}

		/// <summary>
		/// Gets or sets the size.
		/// </summary>
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x00072960 File Offset: 0x00071960
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x000729AC File Offset: 0x000719AC
		public SizeF Size
		{
			get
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
				return this.Bounds.Size;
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
				this.Bounds = new RectangleF(this.Bounds.Location, value);
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x00072A04 File Offset: 0x00071A04
		internal PdfPen BorderPen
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
				return this.ᜎ();
			}
		}

		/// <summary>
		/// Gets or sets the color of the border.
		/// </summary>
		/// <value>The color of the border.</value>
		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x00072A48 File Offset: 0x00071A48
		// (set) Token: 0x060002A9 RID: 681 RVA: 0x00072A8C File Offset: 0x00071A8C
		public PdfBorderStyle BorderStyle
		{
			get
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
				return this.ᜊ();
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
				this.ᜀ(value);
				this.ᜁ();
			}
		}

		/// <summary>
		/// Gets or sets the color of the border.
		/// </summary>
		/// <value>The color of the border.</value>
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060002AA RID: 682 RVA: 0x00072AD4 File Offset: 0x00071AD4
		// (set) Token: 0x060002AB RID: 683 RVA: 0x00072B20 File Offset: 0x00071B20
		public PdfRGBColor BorderColor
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
				return this.ᜂ.ᜂ().ᜃ();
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
				this.Form.SetAppearanceDictionary = true;
				this.ᜂ.ᜂ().ᜁ(value);
				this.ᜁ(value);
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060002AC RID: 684 RVA: 0x00072B80 File Offset: 0x00071B80
		internal float[] DashPatern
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
				return this.ᜉ();
			}
		}

		/// <summary>
		/// Gets or Sets the width of the border.
		/// </summary>
		/// <value>The width of the border.</value>
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060002AD RID: 685 RVA: 0x00072BC4 File Offset: 0x00071BC4
		// (set) Token: 0x060002AE RID: 686 RVA: 0x00072C08 File Offset: 0x00071C08
		public float BorderWidth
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
				return this.ᜈ();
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
				this.ᜂ.ᜁ().ᜀ(value);
				this.ᜀ(value);
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060002AF RID: 687 RVA: 0x00072C5C File Offset: 0x00071C5C
		internal PdfStringFormat StringFormat
		{
			get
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
				return this.ᜇ();
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x00072CA0 File Offset: 0x00071CA0
		// (set) Token: 0x060002B1 RID: 689 RVA: 0x00072CE4 File Offset: 0x00071CE4
		internal PdfBrush BackBrush
		{
			get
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
				return this.ᜆ();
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
				this.ᜀ(value);
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x00072D28 File Offset: 0x00071D28
		internal PdfBrush ForeBrush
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
				return this.ᜅ();
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x00072D6C File Offset: 0x00071D6C
		internal PdfBrush ShadowBrush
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
				return this.ᜄ();
			}
		}

		/// <summary>
		/// Gets the font.
		/// </summary>
		/// <value>The font.</value>
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x00072DB0 File Offset: 0x00071DB0
		// (set) Token: 0x060002B5 RID: 693 RVA: 0x00072F84 File Offset: 0x00071F84
		public PdfFontBase Font
		{
			get
			{
				int num = 17;
				switch (0)
				{
				default:
				{
					int num2 = 2;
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
							spr\u1C3E spr_u1C3E;
							PdfFontBase pdfFontBase;
							switch (num2)
							{
							case 0:
							{
								sprᡧ sprᡧ = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("쮎킐", num))) as sprᡧ;
								string[] array = sprᡧ.ᜋ().Split(new char[] { ' ' });
								bool flag;
								pdfFontBase = this.ᜀ(sprᡧ.ᜋ(), out flag);
								num2 = 6;
								continue;
							}
							case 1:
							{
								string text = PdfNamedAction.b("ꂎ\ud990\uf692璉\ue196", num);
								sprᡧ sprᡧ;
								string[] array;
								spr_u1C3E.ᜁ(PdfNamedAction.b("쮎킐", num), new sprᡧ(sprᡧ.ᜋ().Replace(array[0], text)));
								num2 = 4;
								continue;
							}
							case 3:
								if (spr_u1C3E.ᜆ(PdfNamedAction.b("쮎킐", num)))
								{
									num2 = 0;
									continue;
								}
								return pdfFontBase;
							case 4:
								return pdfFontBase;
							case 5:
								if (spr_u1C3E != null)
								{
									goto IL_01B5;
								}
								return pdfFontBase;
							case 6:
							{
								bool flag;
								if (!flag)
								{
									num2 = 1;
									continue;
								}
								return pdfFontBase;
							}
							case 7:
								goto IL_0087;
							case 8:
								if (true)
								{
								}
								num2 = 3;
								continue;
							}
							if (this.ᜊ != null)
							{
								num2 = 7;
								continue;
							}
							pdfFontBase = PdfNewDocument.DefaultFont;
							spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
							num2 = 5;
							continue;
						}
						}
						IL_01B5:
						num2 = 8;
					}
					IL_0087:
					return this.ᜊ;
				}
				}
			}
			set
			{
				int num = 3;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_0040;
					case 2:
						this.ᜊ = value;
						this.Form.SetAppearanceDictionary = true;
						num2 = 4;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							if (this.ᜊ != value)
							{
								num2 = 2;
								continue;
							}
							return;
						}
						break;
					case 4:
						return;
					}
					if (true)
					{
					}
					if (value == null)
					{
						num2 = 1;
					}
					else
					{
						num2 = 3;
					}
				}
				IL_0040:
				throw new ArgumentNullException(PdfNamedAction.b("잀\uec82\ueb84\uf386", num));
			}
		}

		/// <summary>
		/// Gets the default index.
		/// </summary>
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x00073048 File Offset: 0x00072048
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x0007308C File Offset: 0x0007208C
		public new int DefaultIndex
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
				return base.DefaultIndex;
			}
			set
			{
				int num = 14;
				for (;;)
				{
					if (true)
					{
					}
					if (value >= 0)
					{
						goto IL_0051;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_002D;
					}
				}
				IL_002D:
				if (false)
				{
				}
				throw new IndexOutOfRangeException(PdfNamedAction.b("\ue58b\ue08d\uf48f\uf791\uec93", num));
				IL_0051:
				base.DefaultIndex = value;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x000730F4 File Offset: 0x000720F4
		internal spr\u2077 Kids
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
				return this.ᜃ();
			}
		}

		/// <summary>
		/// Gets a value indicating the visibility of the field.
		/// </summary>
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x00073138 File Offset: 0x00072138
		public bool Visible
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
				return this.ᜂ();
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0007317C File Offset: 0x0007217C
		internal new int RotationAngle
		{
			get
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
				return this.ᜀ();
			}
		}

		// Token: 0x060002BB RID: 699 RVA: 0x000731C0 File Offset: 0x000721C0
		internal PdfStyledFieldWidget(spr\u1C3E A_0, spr\u202B A_1)
			: base(A_0, A_1)
		{
		}

		// Token: 0x060002BC RID: 700 RVA: 0x000731E0 File Offset: 0x000721E0
		protected void GetGraphicsProperties(out PdfStyledFieldWidget.GraphicsProperties graphicsProperties, PdfFieldWidgetItem widgetItem)
		{
			for (;;)
			{
				bool flag = widgetItem != null;
				if (!flag)
				{
					goto IL_0048;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0023;
				}
			}
			IL_0023:
			if (true)
			{
			}
			if (false)
			{
			}
			graphicsProperties = new PdfStyledFieldWidget.GraphicsProperties(widgetItem);
			return;
			IL_0048:
			graphicsProperties = new PdfStyledFieldWidget.GraphicsProperties(this);
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00073244 File Offset: 0x00072244
		private new PdfBorderStyle ᜀ(spr\u1C3E A_0)
		{
			int num = 14;
			PdfBorderStyle pdfBorderStyle;
			for (;;)
			{
				pdfBorderStyle = PdfBorderStyle.Solid;
				int num2 = 17;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						spr\u2017 spr_u;
						if (spr\u2017.ᜀ(spr_u, null))
						{
							num2 = 15;
							continue;
						}
						return pdfBorderStyle;
					}
					case 1:
					{
						spr\u2017 spr_u;
						string text;
						if ((text = spr_u.ᜅ().ToLower()) != null)
						{
							num2 = 7;
							continue;
						}
						return pdfBorderStyle;
					}
					case 2:
						goto IL_0117;
					case 3:
					{
						string text;
						if (!(text == PdfNamedAction.b("\ue88b", num)))
						{
							num2 = 13;
							continue;
						}
						pdfBorderStyle = PdfBorderStyle.Dashed;
						num2 = 11;
						continue;
					}
					case 4:
					{
						string text;
						if (!(text == PdfNamedAction.b("\ue58b", num)))
						{
							num2 = 12;
							continue;
						}
						pdfBorderStyle = PdfBorderStyle.Inset;
						num2 = 2;
						continue;
					}
					case 5:
					{
						string text;
						if (!(text == PdfNamedAction.b("曆", num)))
						{
							num2 = 14;
							continue;
						}
						pdfBorderStyle = PdfBorderStyle.Underline;
						num2 = 16;
						continue;
					}
					case 6:
						return pdfBorderStyle;
					case 7:
						num2 = 3;
						continue;
					case 8:
						num2 = 4;
						continue;
					case 9:
						goto IL_0175;
					case 10:
					{
						string text;
						if (!(text == PdfNamedAction.b("\uee8b", num)))
						{
							num2 = 8;
							continue;
						}
						pdfBorderStyle = PdfBorderStyle.Beveled;
						goto IL_016A;
					}
					case 11:
						goto IL_009A;
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_016A;
						default:
							if (false)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					case 13:
						num2 = 10;
						continue;
					case 14:
						num2 = 6;
						continue;
					case 15:
						num2 = 1;
						continue;
					case 16:
						return pdfBorderStyle;
					case 17:
						if (A_0.ᜆ(PdfNamedAction.b("\udf8b", num)))
						{
							num2 = 18;
							continue;
						}
						return pdfBorderStyle;
					case 18:
					{
						spr\u2017 spr_u = base.CrossTable.ᜄ(A_0.ᜈ(PdfNamedAction.b("\udf8b", num))) as spr\u2017;
						num2 = 0;
						continue;
					}
					}
					break;
					IL_016A:
					num2 = 9;
				}
			}
			IL_009A:
			IL_0117:
			return pdfBorderStyle;
			IL_0175:
			if (true)
			{
			}
			return pdfBorderStyle;
		}

		// Token: 0x060002BE RID: 702 RVA: 0x000734A8 File Offset: 0x000724A8
		private new void ᜀ(PdfBorderStyle A_0)
		{
			int num = 9;
			for (;;)
			{
				string text = "";
				spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("얆\uda88", num)))
						{
							num2 = 6;
							continue;
						}
						return;
					case 1:
						goto IL_00D3;
					case 2:
						goto IL_00D3;
					case 3:
						goto IL_00D3;
					case 4:
						switch (A_0)
						{
						case PdfBorderStyle.Solid:
							text = PdfNamedAction.b("풆", num);
							num2 = 7;
							continue;
						case PdfBorderStyle.Dashed:
							text = PdfNamedAction.b("쎆", num);
							num2 = 10;
							continue;
						case PdfBorderStyle.Beveled:
							text = PdfNamedAction.b("얆", num);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 9;
								continue;
							}
							break;
						case PdfBorderStyle.Inset:
							break;
						case PdfBorderStyle.Underline:
							text = PdfNamedAction.b("튆", num);
							num2 = 1;
							continue;
						default:
							if (true)
							{
							}
							num2 = 8;
							continue;
						}
						text = PdfNamedAction.b("캆", num);
						num2 = 3;
						continue;
					case 5:
						return;
					case 6:
						base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("얆\uda88", num)));
						num2 = 4;
						continue;
					case 7:
						goto IL_00D3;
					case 8:
						num2 = 2;
						continue;
					case 9:
						goto IL_00D3;
					case 10:
						goto IL_00D3;
					}
					break;
					IL_00D3:
					(spr_u1C3E.ᜈ(PdfNamedAction.b("얆\uda88", num)) as spr\u1C3E).ᜀ(PdfNamedAction.b("풆", num), new spr\u2017(text));
					this.Widget.ᜁ().ᜁ(A_0);
					num2 = 5;
				}
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x000736B4 File Offset: 0x000726B4
		internal PdfPen ᜁ(PdfRGBColor A_0)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				PdfPen pdfPen;
				for (;;)
				{
					spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
					pdfPen = null;
					int num2 = 0;
					for (;;)
					{
						float borderWidth;
						PdfBorderStyle borderStyle;
						switch (num2)
						{
						case 0:
							if (spr_u1C3E != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_01F2;
						case 1:
							return pdfPen;
						case 2:
						{
							float[] array;
							if (array == null)
							{
								pdfPen.DashPattern = new float[] { 3f / borderWidth };
								num2 = 1;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00D9;
							default:
								if (false)
								{
								}
								num2 = 8;
								continue;
							}
							break;
						}
						case 3:
							return pdfPen;
						case 4:
							num2 = 9;
							continue;
						case 5:
							goto IL_00D9;
						case 6:
							goto IL_01F2;
						case 7:
							goto IL_01F2;
						case 8:
						{
							float[] array;
							pdfPen.DashPattern = array;
							num2 = 3;
							continue;
						}
						case 9:
						{
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("욊욌", num)))
							{
								num2 = 10;
								continue;
							}
							spr\u1C3E spr_u1C3E2 = new spr\u1C3E();
							spr\u2077 spr_u = A_0.ᜁ();
							spr_u1C3E2.ᜀ(PdfNamedAction.b("즊캌", num), spr_u);
							PdfRGBColor pdfRGBColor = this.ᜀ(spr_u);
							pdfPen = new PdfPen(pdfRGBColor);
							spr_u1C3E.ᜀ(PdfNamedAction.b("욊욌", num), spr_u1C3E2);
							num2 = 7;
							continue;
						}
						case 10:
						{
							spr\u1C3E spr_u1C3E3 = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("욊욌", num))) as spr\u1C3E;
							spr\u2077 spr_u2 = A_0.ᜁ();
							spr_u1C3E3.ᜀ(PdfNamedAction.b("즊캌", num), spr_u2);
							PdfRGBColor pdfRGBColor2 = this.ᜀ(spr_u2);
							pdfPen = new PdfPen(pdfRGBColor2);
							num2 = 6;
							continue;
						}
						case 11:
							if (pdfPen != null)
							{
								num2 = 5;
								continue;
							}
							return pdfPen;
						case 12:
							if (borderStyle == PdfBorderStyle.Dashed)
							{
								num2 = 13;
								continue;
							}
							return pdfPen;
						case 13:
						{
							if (true)
							{
							}
							float[] array = this.DashPatern;
							pdfPen.DashStyle = PdfDashStyle.Custom;
							num2 = 2;
							continue;
						}
						}
						break;
						IL_00D9:
						pdfPen.Width = borderWidth;
						num2 = 12;
						continue;
						IL_01F2:
						borderStyle = this.BorderStyle;
						borderWidth = this.BorderWidth;
						num2 = 11;
					}
				}
				return pdfPen;
			}
			}
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x00073944 File Offset: 0x00072944
		private new RectangleF ᜀ(spr\u1C3E A_0, spr\u202B A_1)
		{
			int num = 0;
			RectangleF rectangleF;
			for (;;)
			{
				spr\u2077 spr_u = null;
				int num2 = 15;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						spr\u1C3E spr_u1C3E;
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("ⱽ\ue57f\ue181\uf083", num)))
						{
							num2 = 8;
							continue;
						}
						goto IL_00D8;
					}
					case 1:
						return rectangleF;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_025C;
						default:
							if (false)
							{
							}
							if ((spr_u.ᜂ(1) as spr\u22BC).ᜂ() < 0f)
							{
								num2 = 13;
								continue;
							}
							return rectangleF;
						}
						break;
					case 3:
						return rectangleF;
					case 4:
					{
						spr\u1C3E spr_u1C3E = base.ᜁ(A_0, A_1);
						num2 = 0;
						continue;
					}
					case 5:
						spr_u = A_1.ᜄ(A_0.ᜈ(PdfNamedAction.b("ⱽ\ue57f\ue181\uf083", num))) as spr\u2077;
						num2 = 12;
						continue;
					case 6:
						if (A_0.ᜆ(PdfNamedAction.b("ⱽ\ue57f\ue181\uf083", num)))
						{
							goto IL_025C;
						}
						goto IL_00D8;
					case 7:
						rectangleF = spr_u.ᜃ();
						num2 = 2;
						continue;
					case 8:
					{
						spr\u1C3E spr_u1C3E;
						spr_u = A_1.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("ⱽ\ue57f\ue181\uf083", num))) as spr\u2077;
						num2 = 9;
						continue;
					}
					case 9:
						if (true)
						{
						}
						goto IL_00D8;
					case 10:
						if (spr_u != null)
						{
							num2 = 7;
							continue;
						}
						rectangleF = default(RectangleF);
						num2 = 3;
						continue;
					case 11:
						if ((spr_u.ᜂ(1) as spr\u22BC).ᜂ() > (spr_u.ᜂ(3) as spr\u22BC).ᜂ())
						{
							num2 = 14;
							continue;
						}
						return rectangleF;
					case 12:
						goto IL_00D8;
					case 13:
						rectangleF.Y = (spr_u.ᜂ(1) as spr\u22BC).ᜂ();
						num2 = 11;
						continue;
					case 14:
						rectangleF.Y -= rectangleF.Height;
						num2 = 1;
						continue;
					case 15:
						if (A_0.ᜆ(PdfNamedAction.b("㕽\ue97f\ue681\uf783", num)))
						{
							num2 = 4;
							continue;
						}
						num2 = 6;
						continue;
					}
					break;
					IL_00D8:
					num2 = 10;
					continue;
					IL_025C:
					num2 = 5;
				}
			}
			return rectangleF;
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00073BBC File Offset: 0x00072BBC
		private new string ᜀ(PdfHighlightMode A_0)
		{
			int num = 17;
			string text;
			for (;;)
			{
				IL_0053:
				text = null;
				int num2 = 4;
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
						switch (num2)
						{
						case 0:
							return text;
						case 1:
							return text;
						case 2:
							return text;
						case 3:
							return text;
						case 4:
							switch (A_0)
							{
							case PdfHighlightMode.NoHighlighting:
								text = PdfNamedAction.b("솎", num);
								num2 = 0;
								continue;
							case PdfHighlightMode.Invert:
								text = PdfNamedAction.b("욎", num);
								goto IL_00B2;
							case PdfHighlightMode.Outline:
								text = PdfNamedAction.b("삎", num);
								num2 = 6;
								continue;
							case PdfHighlightMode.Push:
								text = PdfNamedAction.b("\udf8e", num);
								num2 = 2;
								continue;
							default:
								num2 = 5;
								continue;
							}
							break;
						case 5:
							if (true)
							{
							}
							num2 = 3;
							continue;
						case 6:
							return text;
						}
						goto IL_0053;
					}
					IL_00B2:
					num2 = 1;
				}
			}
			return text;
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00073CD0 File Offset: 0x00072CD0
		private new PdfRGBColor ᜀ(spr\u2077 A_0)
		{
			switch (0)
			{
			default:
			{
				PdfRGBColor empty;
				for (;;)
				{
					int num = A_0.ᜈ();
					empty = PdfRGBColor.Empty;
					float[] array = new float[A_0.ᜈ()];
					int num2 = 0;
					int num3 = A_0.ᜈ();
					int num4 = 9;
					for (;;)
					{
						switch (num4)
						{
						case 0:
						{
							int num5;
							switch (num5)
							{
							case 1:
								empty = new PdfRGBColor(array[0]);
								num4 = 1;
								continue;
							case 2:
								return empty;
							case 3:
								empty = new PdfRGBColor(array[0], array[1], array[2]);
								num4 = 8;
								continue;
							case 4:
								empty = new PdfRGBColor(array[0], array[1], array[2], array[3]);
								num4 = 7;
								continue;
							default:
								num4 = 5;
								continue;
							}
							break;
						}
						case 1:
							goto IL_0088;
						case 2:
							if (num2 >= num3)
							{
								num4 = 3;
								continue;
							}
							goto IL_00EE;
						case 3:
						{
							int num5 = num;
							num4 = 0;
							continue;
						}
						case 4:
							goto IL_00A8;
						case 5:
							num4 = 6;
							continue;
						case 6:
							goto IL_00A3;
						case 7:
							goto IL_00E9;
						case 8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00EE;
							default:
								goto IL_0155;
							}
							break;
						case 9:
							if (true)
							{
							}
							goto IL_00A8;
						}
						break;
						IL_00A8:
						num4 = 2;
						continue;
						IL_00EE:
						spr\u22BC spr_u22BC = base.CrossTable.ᜄ(A_0.ᜂ(num2)) as spr\u22BC;
						array[num2] = spr_u22BC.ᜂ();
						num2++;
						num4 = 4;
					}
				}
				IL_0088:
				IL_00A3:
				IL_00E9:
				return empty;
				IL_0155:
				if (false)
				{
				}
				return empty;
			}
			}
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00073E74 File Offset: 0x00072E74
		internal PdfRGBColor ᜄ(string A_0)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				PdfRGBColor pdfRGBColor;
				for (;;)
				{
					IL_008E:
					pdfRGBColor = new PdfRGBColor(0, 0, 0);
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0176:
						num2 = 7;
						break;
					default:
						if (false)
						{
						}
						num2 = 6;
						break;
					}
					string text;
					Stack<string> stack;
					bool flag;
					spr\u239C spr_u239C;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (text == PdfNamedAction.b("\ue189", num))
							{
								num2 = 5;
								continue;
							}
							stack.Push(text);
							num2 = 22;
							continue;
						case 1:
							goto IL_02CF;
						case 2:
							num2 = 20;
							continue;
						case 3:
							return pdfRGBColor;
						case 4:
							goto IL_02CF;
						case 5:
						{
							string text2 = stack.Pop();
							float num3 = this.ᜃ(text2);
							text2 = stack.Pop();
							float num4 = this.ᜃ(text2);
							text2 = stack.Pop();
							float num5 = this.ᜃ(text2);
							text2 = stack.Pop();
							float num6 = this.ᜃ(text2);
							pdfRGBColor = new PdfRGBColor(num6, num5, num4, num3);
							num2 = 1;
							continue;
						}
						case 6:
							if (A_0 != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_01CF;
						case 7:
							if (text == PdfNamedAction.b("ꖉ", num))
							{
								num2 = 8;
								continue;
							}
							goto IL_02CF;
						case 8:
							flag = true;
							num2 = 4;
							continue;
						case 9:
							goto IL_02CF;
						case 10:
							if (!(text != string.Empty))
							{
								num2 = 3;
								continue;
							}
							num2 = 23;
							continue;
						case 11:
							if (text == PdfNamedAction.b("\uf889\ueb8b", num))
							{
								num2 = 13;
								continue;
							}
							num2 = 0;
							continue;
						case 12:
							goto IL_02CF;
						case 13:
						{
							string text3 = stack.Pop();
							byte b = (byte)(this.ᜃ(text3) * 255f);
							text3 = stack.Pop();
							byte b2 = (byte)(this.ᜃ(text3) * 255f);
							text3 = stack.Pop();
							byte b3 = (byte)(this.ᜃ(text3) * 255f);
							pdfRGBColor = new PdfRGBColor(b3, b2, b);
							num2 = 9;
							continue;
						}
						case 14:
							goto IL_0281;
						case 15:
							goto IL_01CF;
						case 16:
							num2 = 10;
							continue;
						case 17:
							text = spr_u239C.ᜂ();
							num2 = 14;
							continue;
						case 18:
						{
							string text4 = stack.Pop();
							float num7 = this.ᜃ(text4);
							pdfRGBColor = new PdfRGBColor(num7);
							num2 = 12;
							continue;
						}
						case 19:
							if (text != null)
							{
								num2 = 16;
								continue;
							}
							return pdfRGBColor;
						case 20:
							if (A_0 == string.Empty)
							{
								num2 = 15;
								continue;
							}
							goto IL_0142;
						case 21:
							if (text == PdfNamedAction.b("\ued89", num))
							{
								num2 = 18;
								continue;
							}
							num2 = 11;
							continue;
						case 22:
							if (true)
							{
							}
							goto IL_02CF;
						case 23:
							if (flag)
							{
								num2 = 17;
								continue;
							}
							goto IL_0281;
						case 24:
							return pdfRGBColor;
						}
						goto IL_008E;
						IL_01CF:
						pdfRGBColor = new PdfRGBColor(0, 0, 0);
						num2 = 24;
						continue;
						IL_0281:
						flag = true;
						num2 = 21;
						continue;
						IL_02CF:
						num2 = 19;
					}
					IL_0142:
					byte[] bytes = Encoding.UTF8.GetBytes(A_0);
					MemoryStream memoryStream = new MemoryStream(bytes);
					spr_u239C = new spr\u239C(memoryStream);
					spr_u239C.ᜀ(0L);
					flag = false;
					stack = new Stack<string>();
					text = spr_u239C.ᜂ();
					goto IL_0176;
				}
				return pdfRGBColor;
			}
			}
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x00074278 File Offset: 0x00073278
		private float ᜃ(string A_0)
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
			return (float)double.Parse(A_0, NumberStyles.Float, CultureInfo.InvariantCulture);
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x000742C8 File Offset: 0x000732C8
		private new PdfFontBase ᜀ(string A_0, out bool A_1)
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				PdfFontBase pdfFontBase;
				for (;;)
				{
					float num2 = 0f;
					A_1 = true;
					string text = this.ᜀ(A_0, out num2);
					pdfFontBase = new PdfFont((PdfFont)PdfNewDocument.DefaultFont, num2);
					spr\u1C3E spr_u1C3E = base.CrossTable.ᜄ(base.FormWidget.Resources.ᜈ(PdfNamedAction.b("㥾\uee80\ued82\uf184", num))) as spr\u1C3E;
					int num3 = 4;
					for (;;)
					{
						PdfFontBase pdfFontBase2;
						int num4;
						FontFamily[] array;
						string text4;
						spr\u2017 spr_u;
						sprᦂ sprᦂ;
						FontStyle fontStyle;
						int num5;
						string[] names;
						bool flag;
						string text5;
						switch (num3)
						{
						case 0:
							goto IL_020F;
						case 1:
							goto IL_08F6;
						case 2:
							goto IL_0B0A;
						case 3:
							try
							{
								num3 = 2;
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
										string text2;
										switch (num3)
										{
										case 0:
											goto IL_057F;
										case 1:
											text2 = PdfNamedAction.b("⭾\ue880\uee82\ue084\uf486ꦈ얊\ue88c\uf88e놐솒杖殺\uf898\uf59a", num);
											goto IL_0574;
										case 3:
											goto IL_059F;
										}
										if (text2.Contains(PdfNamedAction.b("⭾\ue880\uee82\ue084\uf486있\uee8a戴\udd8eﺐﺒ\uf494練", num)))
										{
											num3 = 1;
											continue;
										}
										IL_057F:
										PdfFontStyle pdfFontStyle;
										Font font = new Font(text2, num2, (FontStyle)pdfFontStyle);
										pdfFontBase = new PdfTrueTypeFont(font);
										num3 = 3;
										continue;
									}
									}
									IL_0574:
									num3 = 0;
								}
								IL_059F:
								goto IL_0346;
							}
							catch (ArgumentException)
							{
								PdfFontStyle pdfFontStyle;
								pdfFontBase = new PdfFont((PdfFont)PdfNewDocument.DefaultFont, num2, pdfFontStyle);
								goto IL_0346;
							}
							goto IL_05BD;
						case 4:
							if (spr_u1C3E != null)
							{
								num3 = 36;
								continue;
							}
							goto IL_0265;
						case 5:
							pdfFontBase = pdfFontBase2;
							num3 = 35;
							continue;
						case 6:
							spr_u1C3E = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(text)) as spr\u1C3E;
							num3 = 12;
							continue;
						case 7:
							goto IL_02F6;
						case 8:
						{
							if (num4 >= array.Length)
							{
								num3 = 57;
								continue;
							}
							FontFamily fontFamily = array[num4];
							string text3 = fontFamily.Name.Replace(PdfNamedAction.b("彾", num), string.Empty);
							num3 = 43;
							continue;
						}
						case 9:
						{
							PdfFont pdfFont = pdfFontBase as PdfFont;
							num2 = this.GetFontHeight(pdfFont.FontFamily);
							pdfFontBase = new PdfFont(pdfFont, num2);
							num3 = 60;
							continue;
						}
						case 10:
							goto IL_01A1;
						case 11:
							goto IL_031E;
						case 12:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("Ȿ\uf480\ue182\uf184ﺆ麗\uee8a", num)))
							{
								num3 = 1;
								continue;
							}
							goto IL_031E;
						case 13:
							if (text4.Contains(PdfNamedAction.b("㵾\uee80\uef82\ue184", num)))
							{
								num3 = 34;
								continue;
							}
							num3 = 14;
							continue;
						case 14:
							if (text4.Contains(PdfNamedAction.b("㙾\uf580\ue282\ue984\uee86\uea88", num)))
							{
								num3 = 41;
								continue;
							}
							goto IL_0B0A;
						case 15:
						{
							string text2;
							if (text2 == null)
							{
								num3 = 63;
								continue;
							}
							goto IL_020F;
						}
						case 16:
							if (spr_u.ᜅ() == PdfNamedAction.b("⭾\uf880\uf382\ue084랆", num))
							{
								num3 = 49;
								continue;
							}
							goto IL_031E;
						case 17:
							if (pdfFontBase2 != null)
							{
								num3 = 5;
								continue;
							}
							A_1 = false;
							num3 = 29;
							continue;
						case 18:
						{
							spr\u2077 spr_u2 = spr_u1C3E.ᜈ(PdfNamedAction.b("㭾\ue480\uf082\ue684\ue286\ue788\uef8a\uec8c\ue18e\ue590햒杖練\ued98\ue89a", num)) as spr\u2077;
							spr\u1C3E spr_u1C3E2 = (spr_u2.ᜂ(0) as spr\u1736).ᜅ() as spr\u1C3E;
							spr\u1736 spr_u3 = spr_u1C3E2.ᜈ(PdfNamedAction.b("㥾\uee80\ued82\uf184쎆\uec88\uf88a\uee8cﶎ\uf890\ue392\ue194\uf896\ueb98", num)) as spr\u1736;
							spr\u1C3E spr_u1C3E3 = spr_u3.ᜅ() as spr\u1C3E;
							spr\u2017 spr_u4 = spr_u1C3E3.ᜈ(PdfNamedAction.b("㥾\uee80\ued82\uf184즆\ue888\ue68a\ue88c", num)) as spr\u2017;
							sprᦂ = this.ᜀ(spr_u1C3E2, num2, spr_u4);
							text4 = spr_u4.ᜅ().Substring(spr_u4.ᜅ().IndexOf('+') + 1);
							fontStyle = FontStyle.Regular;
							num3 = 62;
							continue;
						}
						case 19:
							if (spr_u1C3E.ᜆ(text))
							{
								num3 = 6;
								continue;
							}
							goto IL_0265;
						case 20:
							if (text4.Contains(PdfNamedAction.b("剾", num)))
							{
								num3 = 33;
								continue;
							}
							goto IL_07EC;
						case 21:
							goto IL_0B0A;
						case 22:
							goto IL_0346;
						case 23:
							if (true)
							{
							}
							goto IL_0AC9;
						case 24:
							if (num2 == 0f)
							{
								num3 = 9;
								continue;
							}
							return pdfFontBase;
						case 25:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("⭾\uee80횂\ueb84\uee86\uea88\ue48a\ue98c\uea8e", num)))
							{
								num3 = 18;
								continue;
							}
							goto IL_031E;
						case 26:
						{
							spr\u2017 spr_u5 = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("㵾\ue080\uf082\ue084솆\ue688\ue58a歷", num))) as spr\u2017;
							string text2 = this.ᜁ(spr_u5.ᜅ());
							PdfFontStyle pdfFontStyle = this.ᜂ(spr_u5.ᜅ());
							num3 = 15;
							continue;
						}
						case 27:
							if (num5 >= names.Length)
							{
								num3 = 53;
								continue;
							}
							goto IL_05BD;
						case 28:
						{
							string text2;
							if (text2 != string.Empty)
							{
								num3 = 0;
								continue;
							}
							num3 = 59;
							continue;
						}
						case 29:
							goto IL_031E;
						case 30:
						{
							FontFamily fontFamily;
							text4 = fontFamily.Name;
							num3 = 45;
							continue;
						}
						case 31:
							text4 = text4.Remove(text4.IndexOf(PdfNamedAction.b("⽾튀캂톄", num)));
							num3 = 21;
							continue;
						case 32:
							goto IL_07EC;
						case 33:
							text4 = text4.Remove(text4.IndexOf(PdfNamedAction.b("剾", num)));
							num3 = 32;
							continue;
						case 34:
							fontStyle = FontStyle.Bold;
							num3 = 37;
							continue;
						case 35:
							goto IL_031E;
						case 36:
							num3 = 19;
							continue;
						case 37:
							goto IL_0B0A;
						case 38:
							if (text4.Contains(PdfNamedAction.b("⽾튀", num)))
							{
								num3 = 39;
								continue;
							}
							goto IL_0AC9;
						case 39:
							text4 = text4.Remove(text4.IndexOf(PdfNamedAction.b("⽾튀", num)));
							num3 = 23;
							continue;
						case 40:
							try
							{
								spr\u2017 spr_u6;
								PdfFontFamily pdfFontFamily = this.ᜀ(spr_u6.ᜅ());
								PdfFontStyle pdfFontStyle2 = this.ᜂ(spr_u6.ᜅ());
								pdfFontBase = new PdfFont(pdfFontFamily, num2, pdfFontStyle2);
								goto IL_031E;
							}
							catch (ArgumentException)
							{
								spr\u2017 spr_u6;
								PdfFontStyle pdfFontStyle3 = this.ᜂ(spr_u6.ᜅ());
								if (pdfFontStyle3 != PdfFontStyle.Regular)
								{
									pdfFontBase = new PdfFont((PdfFont)PdfNewDocument.DefaultFont, num2, pdfFontStyle3);
								}
								if (spr_u6.ᜅ().Contains(PdfNamedAction.b("㉾\uf880\uf182\uec84\ue686\ued88\udb8aﾌ\ue08e", num)))
								{
									Font font2 = new Font(spr_u6.ᜅ(), num2, (FontStyle)pdfFontStyle3);
									pdfFontBase = new PdfTrueTypeFont(font2);
								}
								else
								{
									pdfFontBase.Metrics = ((this.ᜀ(spr_u1C3E, num2, spr_u6) != null) ? this.ᜀ(spr_u1C3E, num2, spr_u6) : pdfFontBase.Metrics);
								}
								goto IL_031E;
							}
							goto IL_08F6;
						case 41:
							fontStyle = FontStyle.Italic;
							num3 = 2;
							continue;
						case 42:
							if (spr_u.ᜅ() == PdfNamedAction.b("⭾\uf880\uf382\ue084뚆", num))
							{
								num3 = 55;
								continue;
							}
							num3 = 51;
							continue;
						case 43:
						{
							string text3;
							if (text4.Contains(text3))
							{
								num3 = 30;
								continue;
							}
							num4++;
							num3 = 7;
							continue;
						}
						case 44:
							goto IL_0666;
						case 45:
							goto IL_044E;
						case 46:
							fontStyle = FontStyle.Bold | FontStyle.Italic;
							num3 = 10;
							continue;
						case 47:
							if (!flag)
							{
								num3 = 3;
								continue;
							}
							goto IL_0346;
						case 48:
						{
							PdfFontStyle pdfFontStyle;
							pdfFontBase = new PdfFont((PdfFont)PdfNewDocument.DefaultFont, num2, pdfFontStyle);
							num3 = 22;
							continue;
						}
						case 49:
							num3 = 25;
							continue;
						case 50:
							goto IL_02F6;
						case 51:
							if (spr_u.ᜅ() == PdfNamedAction.b("⭾\uf380\uf682\ue084펆\uf088ﮊ\ue88c", num))
							{
								num3 = 26;
								continue;
							}
							num3 = 16;
							continue;
						case 52:
							if (text4.Contains(PdfNamedAction.b("㵾\uee80\uef82\ue184캆ﶈ\uea8a\ue18c\ue68e\uf290", num)))
							{
								num3 = 46;
								continue;
							}
							goto IL_01A1;
						case 53:
							num3 = 47;
							continue;
						case 54:
							goto IL_0426;
						case 55:
						{
							spr\u2017 spr_u6 = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("㵾\ue080\uf082\ue084솆\ue688\ue58a歷", num))) as spr\u2017;
							num3 = 40;
							continue;
						}
						case 56:
							goto IL_031E;
						case 57:
							goto IL_044E;
						case 58:
							goto IL_0426;
						case 59:
						{
							PdfFontStyle pdfFontStyle;
							if (pdfFontStyle != PdfFontStyle.Regular)
							{
								num3 = 48;
								continue;
							}
							goto IL_0346;
						}
						case 60:
							return pdfFontBase;
						case 61:
						{
							spr\u2017 spr_u5;
							pdfFontBase.Metrics = ((this.ᜀ(spr_u1C3E, num2, spr_u5) != null) ? this.ᜀ(spr_u1C3E, num2, spr_u5) : pdfFontBase.Metrics);
							num3 = 56;
							continue;
						}
						case 62:
							if (text4.Contains(PdfNamedAction.b("⽾튀캂톄", num)))
							{
								num3 = 31;
								continue;
							}
							num3 = 13;
							continue;
						case 63:
							num3 = 28;
							continue;
						case 64:
						{
							string text2;
							if (text2.Contains(text5))
							{
								num3 = 65;
								continue;
							}
							goto IL_0666;
						}
						case 65:
						{
							PdfFontStyle pdfFontStyle;
							pdfFontBase = new PdfFont((PdfFontFamily)Enum.Parse(typeof(PdfFontFamily), text5, true), num2, pdfFontStyle);
							flag = true;
							num3 = 44;
							continue;
						}
						}
						break;
						IL_01A1:
						num3 = 38;
						continue;
						IL_020F:
						flag = false;
						names = Enum.GetNames(typeof(PdfFontFamily));
						num5 = 0;
						num3 = 58;
						continue;
						IL_0265:
						pdfFontBase2 = this.ᜀ(text, num2);
						num3 = 17;
						continue;
						IL_02F6:
						num3 = 8;
						continue;
						IL_031E:
						num3 = 24;
						continue;
						IL_0346:
						num3 = 61;
						continue;
						IL_0426:
						num3 = 27;
						continue;
						IL_044E:
						pdfFontBase = new PdfTrueTypeFont(new Font(text4, num2, fontStyle), true);
						spr\u254D spr_u254D = pdfFontBase.Metrics.ᜁ();
						pdfFontBase.Metrics = sprᦂ;
						pdfFontBase.Metrics.ᜀ(spr_u254D);
						num3 = 11;
						continue;
						IL_05BD:
						text5 = names[num5];
						num3 = 64;
						continue;
						IL_0666:
						num5++;
						num3 = 54;
						continue;
						IL_07EC:
						FontFamily[] families = FontFamily.Families;
						array = families;
						num4 = 0;
						num3 = 50;
						continue;
						IL_08F6:
						spr_u = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("Ȿ\uf480\ue182\uf184ﺆ麗\uee8a", num))) as spr\u2017;
						num3 = 42;
						continue;
						IL_0AC9:
						num3 = 20;
						continue;
						IL_0B0A:
						num3 = 52;
					}
				}
				return pdfFontBase;
			}
			}
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x00074E70 File Offset: 0x00073E70
		internal new string ᜀ(string A_0, out float A_1)
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				string text3;
				for (;;)
				{
					byte[] bytes = Encoding.UTF8.GetBytes(A_0);
					MemoryStream memoryStream = new MemoryStream(bytes);
					spr\u239C spr_u239C = new spr\u239C(memoryStream);
					spr_u239C.ᜀ(0L);
					string text = spr_u239C.ᜂ();
					string text2 = spr_u239C.ᜂ();
					text3 = null;
					A_1 = 0f;
					int num2 = 6;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (!(text2 != string.Empty))
							{
								num2 = 5;
								continue;
							}
							text3 = text;
							text = text2;
							text2 = spr_u239C.ᜂ();
							num2 = 4;
							continue;
						case 1:
							if (text2 != null)
							{
								num2 = 2;
								continue;
							}
							return text3;
						case 2:
							if (true)
							{
							}
							num2 = 0;
							continue;
						case 3:
							return text3;
						case 4:
							if (text2 == PdfNamedAction.b("쒏\uf491", num))
							{
								goto IL_0127;
							}
							goto IL_00AC;
						case 5:
							return text3;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0127;
							default:
								if (false)
								{
								}
								goto IL_00AC;
							}
							break;
						case 7:
							A_1 = (float)double.Parse(text, NumberStyles.Float, CultureInfo.InvariantCulture);
							num2 = 3;
							continue;
						}
						break;
						IL_00AC:
						num2 = 1;
						continue;
						IL_0127:
						num2 = 7;
					}
				}
				return text3;
			}
			}
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x00074FDC File Offset: 0x00073FDC
		private new sprᦂ ᜀ(spr\u1C3E A_0, float A_1, spr\u2017 A_2)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				sprᦂ sprᦂ;
				for (;;)
				{
					sprᦂ = new sprᦂ();
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0276;
						case 1:
							goto IL_022F;
						case 2:
						{
							int num3;
							spr\u2077 spr_u;
							if (num3 >= spr_u.ᜈ())
							{
								num2 = 7;
								continue;
							}
							int[] array;
							array[num3] = (spr_u.ᜂ(num3) as spr\u22BC).ᜀ();
							num3++;
							num2 = 12;
							continue;
						}
						case 3:
							goto IL_0259;
						case 4:
							if (A_0.ᜆ(PdfNamedAction.b("쎄\ue886\ue788ﾊ즌\uea8e\ue290\uf092\ue794ﺖ\ue998\uef9a\uf29c\ued9e", num)))
							{
								num2 = 16;
								continue;
							}
							return sprᦂ;
						case 5:
							goto IL_022F;
						case 6:
						{
							spr\u1736 spr_u2 = new spr\u1736(A_0.ᜈ(PdfNamedAction.b("튄\uee86\ued88ﾊ\ue58cﲎ", num)));
							spr\u1736 spr_u3 = spr_u2.ᜅ() as spr\u1736;
							spr\u2077 spr_u = spr_u3.ᜅ() as spr\u2077;
							int[] array = new int[spr_u.ᜈ()];
							int num3 = 0;
							num2 = 0;
							continue;
						}
						case 7:
						{
							int[] array;
							sprᦂ.ᜀ(new sprᠬ(array));
							num2 = 3;
							continue;
						}
						case 8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0259;
							default:
							{
								if (false)
								{
								}
								int[] array2;
								sprᦂ.ᜀ(new sprᠬ(array2));
								num2 = 13;
								continue;
							}
							}
							break;
						case 9:
						{
							spr\u2077 spr_u;
							int num4;
							if (num4 >= spr_u.ᜈ())
							{
								num2 = 8;
								continue;
							}
							if (true)
							{
							}
							int[] array2;
							array2[num4] = (spr_u.ᜂ(num4) as spr\u22BC).ᜀ();
							num4++;
							num2 = 5;
							continue;
						}
						case 10:
							num2 = 15;
							continue;
						case 11:
							if (A_0.ᜆ(PdfNamedAction.b("튄\uee86\ued88ﾊ\ue58cﲎ", num)))
							{
								num2 = 10;
								continue;
							}
							goto IL_0259;
						case 12:
							goto IL_0276;
						case 13:
							goto IL_0259;
						case 14:
							return sprᦂ;
						case 15:
						{
							if (A_0.ᜈ(PdfNamedAction.b("튄\uee86\ued88ﾊ\ue58cﲎ", num)) is spr\u1736)
							{
								num2 = 6;
								continue;
							}
							spr\u2077 spr_u = A_0.ᜈ(PdfNamedAction.b("튄\uee86\ued88ﾊ\ue58cﲎ", num)) as spr\u2077;
							int[] array2 = new int[spr_u.ᜈ()];
							int num4 = 0;
							num2 = 1;
							continue;
						}
						case 16:
						{
							spr\u1C3E spr_u1C3E = (A_0.ᜈ(PdfNamedAction.b("쎄\ue886\ue788ﾊ즌\uea8e\ue290\uf092\ue794ﺖ\ue998\uef9a\uf29c\ued9e", num)) as spr\u1736).ᜅ() as spr\u1C3E;
							sprᦂ.ᜀ = (float)(spr_u1C3E.ᜈ(PdfNamedAction.b("쒄\uf486\uea88\uee8a\ue38cﮎ", num)) as spr\u22BC).ᜀ();
							sprᦂ.ᜁ = (float)(spr_u1C3E.ᜈ(PdfNamedAction.b("솄\ue286愈\ue88a\ue88c\ue18e\ue590", num)) as spr\u22BC).ᜀ();
							sprᦂ.ᜅ = A_1;
							sprᦂ.ᜆ = sprᦂ.ᜀ - sprᦂ.ᜁ;
							sprᦂ.ᜄ = A_2.ᜅ();
							spr\u2077 spr_u = null;
							num2 = 11;
							continue;
						}
						}
						break;
						IL_022F:
						num2 = 9;
						continue;
						IL_0259:
						sprᦂ.ᜂ = A_2.ᜅ();
						num2 = 14;
						continue;
						IL_0276:
						num2 = 2;
					}
				}
				return sprᦂ;
			}
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x00075354 File Offset: 0x00074354
		private new PdfFontBase ᜀ(string A_0, float A_1)
		{
			int num = 2;
			PdfFontBase pdfFontBase;
			for (;;)
			{
				pdfFontBase = null;
				int num2 = 14;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						spr᱅.ᜀ = new Dictionary<string, int>(14)
						{
							{
								PdfNamedAction.b("썿\ued81욃즅", num),
								0
							},
							{
								PdfNamedAction.b("썿\ued81욃\ue985", num),
								1
							},
							{
								PdfNamedAction.b("썿\ued81쮃\ue485", num),
								2
							},
							{
								PdfNamedAction.b("썿\ued81\uf183\uf485", num),
								3
							},
							{
								PdfNamedAction.b("졿\ue781욃즅", num),
								4
							},
							{
								PdfNamedAction.b("졿\ue781욃\ue985", num),
								5
							},
							{
								PdfNamedAction.b("졿\ue781쮃\ue485", num),
								6
							},
							{
								PdfNamedAction.b("졿\ue781\ue883\uf085", num),
								7
							},
							{
								PdfNamedAction.b("퍿ﮁ\ue983\ue485", num),
								8
							},
							{
								PdfNamedAction.b("푿\ueb81욃쾅", num),
								9
							},
							{
								PdfNamedAction.b("푿\ueb81욃\ue985", num),
								10
							},
							{
								PdfNamedAction.b("푿\ueb81춃\uf285", num),
								11
							},
							{
								PdfNamedAction.b("푿\ueb81횃\ue985", num),
								12
							},
							{
								PdfNamedAction.b("\uda7f\ue381삃\ue485", num),
								13
							}
						};
						num2 = 23;
						continue;
					case 1:
						num2 = 2;
						continue;
					case 2:
					{
						int num3;
						switch (num3)
						{
						case 0:
							pdfFontBase = new PdfFont(PdfFontFamily.Courier, A_1, PdfFontStyle.Bold | PdfFontStyle.Italic);
							num2 = 5;
							continue;
						case 1:
							pdfFontBase = new PdfFont(PdfFontFamily.Courier, A_1, PdfFontStyle.Bold);
							num2 = 4;
							continue;
						case 2:
							pdfFontBase = new PdfFont(PdfFontFamily.Courier, A_1, PdfFontStyle.Italic);
							num2 = 19;
							continue;
						case 3:
							pdfFontBase = new PdfFont(PdfFontFamily.Courier, A_1, PdfFontStyle.Regular);
							num2 = 15;
							continue;
						case 4:
							pdfFontBase = new PdfFont(PdfFontFamily.Helvetica, A_1, PdfFontStyle.Bold | PdfFontStyle.Italic);
							num2 = 7;
							continue;
						case 5:
							pdfFontBase = new PdfFont(PdfFontFamily.Helvetica, A_1, PdfFontStyle.Bold);
							num2 = 17;
							continue;
						case 6:
							pdfFontBase = new PdfFont(PdfFontFamily.Helvetica, A_1, PdfFontStyle.Italic);
							num2 = 20;
							continue;
						case 7:
							pdfFontBase = new PdfFont(PdfFontFamily.Helvetica, A_1, PdfFontStyle.Regular);
							num2 = 3;
							continue;
						case 8:
							pdfFontBase = new PdfFont(PdfFontFamily.Symbol, A_1);
							num2 = 21;
							continue;
						case 9:
							pdfFontBase = new PdfFont(PdfFontFamily.TimesRoman, A_1, PdfFontStyle.Bold | PdfFontStyle.Italic);
							num2 = 6;
							continue;
						case 10:
							pdfFontBase = new PdfFont(PdfFontFamily.TimesRoman, A_1, PdfFontStyle.Bold);
							num2 = 11;
							continue;
						case 11:
							pdfFontBase = new PdfFont(PdfFontFamily.TimesRoman, A_1, PdfFontStyle.Italic);
							num2 = 22;
							continue;
						case 12:
							pdfFontBase = new PdfFont(PdfFontFamily.TimesRoman, A_1, PdfFontStyle.Regular);
							num2 = 16;
							continue;
						case 13:
							pdfFontBase = new PdfFont(PdfFontFamily.ZapfDingbats, A_1);
							num2 = 12;
							continue;
						default:
							num2 = 18;
							continue;
						}
						break;
					}
					case 3:
						goto IL_019F;
					case 4:
						goto IL_022B;
					case 5:
						goto IL_0268;
					case 6:
						goto IL_03E0;
					case 7:
						goto IL_01D1;
					case 8:
					{
						int num3;
						if (spr᱅.ᜀ.TryGetValue(A_0, out num3))
						{
							num2 = 1;
							continue;
						}
						goto IL_040E;
					}
					case 9:
						num2 = 10;
						continue;
					case 10:
						if (spr᱅.ᜀ == null)
						{
							goto IL_0247;
						}
						goto IL_015C;
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0247;
						default:
							goto IL_0151;
						}
						break;
					case 12:
						goto IL_0212;
					case 13:
						goto IL_01E1;
					case 14:
						if (A_0 != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_040E;
					case 15:
						goto IL_040C;
					case 16:
						goto IL_01B8;
					case 17:
						goto IL_00C9;
					case 18:
						num2 = 13;
						continue;
					case 19:
						goto IL_03CA;
					case 20:
						goto IL_03F6;
					case 21:
						goto IL_00B0;
					case 22:
						goto IL_01FA;
					case 23:
						goto IL_015C;
					}
					break;
					IL_015C:
					num2 = 8;
					continue;
					IL_0247:
					num2 = 0;
				}
			}
			IL_00B0:
			IL_00C9:
			goto IL_040E;
			IL_0151:
			if (false)
			{
			}
			IL_019F:
			IL_01B8:
			IL_01D1:
			IL_01E1:
			IL_01FA:
			IL_0212:
			IL_022B:
			IL_0268:
			IL_03CA:
			IL_03E0:
			IL_03F6:
			IL_040C:
			IL_040E:
			if (true)
			{
			}
			return pdfFontBase;
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x00075778 File Offset: 0x00074778
		private PdfFontStyle ᜂ(string A_0)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				PdfFontStyle pdfFontStyle;
				for (;;)
				{
					int num2 = A_0.IndexOf(PdfNamedAction.b("검", num));
					pdfFontStyle = PdfFontStyle.Regular;
					int num3 = 3;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							return pdfFontStyle;
						case 1:
							return pdfFontStyle;
						case 2:
							if (spr᱅.ᜁ == null)
							{
								num3 = 9;
								continue;
							}
							goto IL_01AD;
						case 3:
							if (num2 >= 0)
							{
								num3 = 11;
								continue;
							}
							return pdfFontStyle;
						case 4:
						{
							int num4;
							switch (num4)
							{
							case 0:
							case 1:
							case 2:
							case 3:
								pdfFontStyle = PdfFontStyle.Italic;
								num3 = 12;
								continue;
							case 4:
							case 5:
								pdfFontStyle = PdfFontStyle.Bold;
								num3 = 0;
								continue;
							case 6:
							case 7:
							case 8:
								pdfFontStyle = PdfFontStyle.Bold | PdfFontStyle.Italic;
								num3 = 14;
								continue;
							default:
								num3 = 13;
								continue;
							}
							break;
						}
						case 5:
						{
							int num4;
							string text;
							if (spr᱅.ᜁ.TryGetValue(text, out num4))
							{
								num3 = 6;
								continue;
							}
							return pdfFontStyle;
						}
						case 6:
							num3 = 4;
							continue;
						case 7:
							goto IL_02B5;
						case 8:
							num3 = 2;
							continue;
						case 9:
							spr᱅.ᜁ = new Dictionary<string, int>(9)
							{
								{
									PdfNamedAction.b("좀\uf782\ue484\ueb86\ue088\ue88a", num),
									0
								},
								{
									PdfNamedAction.b("캀\ue182\ue984\uee86\uf888ﺊ\ue88c", num),
									1
								},
								{
									PdfNamedAction.b("좀\uf782\ue484\ueb86\ue088\ue88a삌\udb8e", num),
									2
								},
								{
									PdfNamedAction.b("좀\uf782", num),
									3
								},
								{
									PdfNamedAction.b("쎀\uec82\ue984\ue386", num),
									4
								},
								{
									PdfNamedAction.b("쎀\uec82\ue984\ue386쒈\udf8a", num),
									5
								},
								{
									PdfNamedAction.b("쎀\uec82\ue984\ue386삈ﾊ\uec8c\ue38e\uf890\uf092", num),
									6
								},
								{
									PdfNamedAction.b("쎀\uec82\ue984\ue386욈\ue98a\ue18c\ue68e\ue090\ue692\uf094", num),
									7
								},
								{
									PdfNamedAction.b("쎀\uec82\ue984\ue386삈ﾊ\uec8c\ue38e\uf890\uf092\ud894쎖", num),
									8
								}
							};
							num3 = 7;
							continue;
						case 10:
						{
							string text;
							string text2;
							if ((text = text2) != null)
							{
								num3 = 8;
								continue;
							}
							return pdfFontStyle;
						}
						case 11:
						{
							string text2 = A_0.Substring(num2 + 1, A_0.Length - num2 - 1);
							if (true)
							{
							}
							num3 = 10;
							continue;
						}
						case 12:
							return pdfFontStyle;
						case 13:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02B5;
							}
							if (false)
							{
							}
							num3 = 1;
							continue;
						case 14:
							return pdfFontStyle;
						}
						break;
						IL_01AD:
						num3 = 5;
						continue;
						IL_02B5:
						goto IL_01AD;
					}
				}
				return pdfFontStyle;
			}
			}
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00075A40 File Offset: 0x00074A40
		private string ᜁ(string A_0)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				int num2 = 19;
				for (;;)
				{
					string text;
					int num3;
					FontFamily[] array;
					switch (num2)
					{
					case 0:
						goto IL_01E0;
					case 1:
						if (A_0.Contains(PdfNamedAction.b("\udc90잒", num)))
						{
							num2 = 16;
							continue;
						}
						goto IL_01EF;
					case 2:
						text = A_0.Replace(PdfNamedAction.b("벐", num), PdfNamedAction.b("놐", num));
						num2 = 21;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01E0;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							if (A_0.Contains(PdfNamedAction.b("손삒\ud894쎖", num)))
							{
								num2 = 0;
								continue;
							}
							num2 = 1;
							continue;
						}
						break;
					case 4:
					{
						if (num3 >= array.Length)
						{
							num2 = 10;
							continue;
						}
						FontFamily fontFamily = array[num3];
						string name = fontFamily.Name;
						num2 = 5;
						continue;
					}
					case 5:
					{
						string name;
						if (text == name)
						{
							num2 = 9;
							continue;
						}
						num3++;
						num2 = 6;
						continue;
					}
					case 6:
						goto IL_00BF;
					case 7:
						if (!A_0.Contains(PdfNamedAction.b("벐", num)))
						{
							num2 = 15;
							continue;
						}
						goto IL_01EF;
					case 8:
						if (!A_0.Contains(PdfNamedAction.b("손삒\ud894쎖", num)))
						{
							num2 = 12;
							continue;
						}
						goto IL_00E7;
					case 9:
					{
						string name;
						string text2 = name;
						num2 = 14;
						continue;
					}
					case 10:
						num2 = 3;
						continue;
					case 11:
						goto IL_00E7;
					case 12:
						num2 = 17;
						continue;
					case 13:
						num2 = 8;
						continue;
					case 14:
					{
						string text2;
						return text2;
					}
					case 15:
						goto IL_0150;
					case 16:
						num2 = 7;
						continue;
					case 17:
						if (A_0.Contains(PdfNamedAction.b("\udc90잒", num)))
						{
							num2 = 11;
							continue;
						}
						goto IL_01EF;
					case 18:
						goto IL_00BF;
					case 20:
						if (A_0.Contains(PdfNamedAction.b("벐", num)))
						{
							num2 = 2;
							continue;
						}
						goto IL_029D;
					case 21:
						goto IL_029D;
					}
					if (!A_0.Contains(PdfNamedAction.b("벐", num)))
					{
						num2 = 13;
						continue;
					}
					goto IL_00E7;
					IL_00BF:
					num2 = 4;
					continue;
					IL_00E7:
					text = A_0;
					num2 = 20;
					continue;
					IL_029D:
					FontFamily[] families = FontFamily.Families;
					array = families;
					num3 = 0;
					num2 = 18;
				}
				IL_0150:
				return A_0.Replace(PdfNamedAction.b("\udc90잒", num), "");
				IL_01E0:
				return A_0.Replace(PdfNamedAction.b("손삒\ud894쎖", num), "");
				IL_01EF:
				return A_0.Split(new char[] { '-' })[0];
			}
			}
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00075D8C File Offset: 0x00074D8C
		private new PdfFontFamily ᜀ(string A_0)
		{
			int num = 18;
			PdfFontFamily pdfFontFamily;
			for (;;)
			{
				int num2 = A_0.IndexOf(PdfNamedAction.b("붏", num));
				pdfFontFamily = PdfFontFamily.Helvetica;
				string text = A_0;
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (text == PdfNamedAction.b("쒏ﮑ煉\uf395\ueb97", num))
						{
							num3 = 1;
							continue;
						}
						pdfFontFamily = (PdfFontFamily)Enum.Parse(typeof(PdfFontFamily), text, true);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num3 = 4;
							continue;
						}
						break;
					case 1:
						pdfFontFamily = PdfFontFamily.TimesRoman;
						num3 = 6;
						continue;
					case 2:
						if (num2 >= 0)
						{
							if (true)
							{
							}
							num3 = 5;
							continue;
						}
						goto IL_007D;
					case 3:
						goto IL_007D;
					case 4:
						return pdfFontFamily;
					case 5:
						text = A_0.Substring(0, num2);
						num3 = 3;
						continue;
					case 6:
						return pdfFontFamily;
					}
					break;
					IL_007D:
					num3 = 0;
				}
			}
			return pdfFontFamily;
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00075E98 File Offset: 0x00074E98
		internal PdfRGBColor \u1716()
		{
			int num = 11;
			if (true)
			{
			}
			switch (0)
			{
			default:
			{
				PdfRGBColor pdfRGBColor;
				for (;;)
				{
					IL_0058:
					spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
					pdfRGBColor = new PdfRGBColor(0, 20, 200);
					int num2 = 4;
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
							switch (num2)
							{
							case 0:
							{
								spr\u1C3E spr_u1C3E2;
								spr\u2077 spr_u = spr_u1C3E2.ᜈ(PdfNamedAction.b("쮈첊", num)) as spr\u2077;
								pdfRGBColor = this.ᜀ(spr_u);
								num2 = 3;
								continue;
							}
							case 1:
							{
								spr\u1C3E spr_u1C3E2;
								if (spr_u1C3E2.ᜆ(PdfNamedAction.b("쮈첊", num)))
								{
									num2 = 0;
									continue;
								}
								return pdfRGBColor;
							}
							case 2:
							{
								spr\u1C3E spr_u1C3E2 = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("쒈삊", num))) as spr\u1C3E;
								num2 = 1;
								continue;
							}
							case 3:
								return pdfRGBColor;
							case 4:
								goto IL_0083;
							}
							goto IL_0058;
						}
						IL_0083:
						if (!spr_u1C3E.ᜆ(PdfNamedAction.b("쒈삊", num)))
						{
							return pdfRGBColor;
						}
						num2 = 2;
					}
				}
				return pdfRGBColor;
			}
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x00075FE4 File Offset: 0x00074FE4
		private PdfBorderStyle ᜊ()
		{
			int num = 1;
			PdfBorderStyle pdfBorderStyle;
			for (;;)
			{
				for (;;)
				{
					spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
					pdfBorderStyle = PdfBorderStyle.Solid;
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
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_00B8;
							case 1:
							{
								spr\u1C3E spr_u1C3E2 = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("㵾튀", num))) as spr\u1C3E;
								pdfBorderStyle = this.ᜀ(spr_u1C3E2);
								num2 = 0;
								continue;
							}
							case 2:
								if (spr_u1C3E.ᜆ(PdfNamedAction.b("㵾튀", num)))
								{
									num2 = 1;
									continue;
								}
								return pdfBorderStyle;
							}
							break;
						}
						break;
					}
					}
				}
			}
			IL_00B8:
			if (true)
			{
			}
			return pdfBorderStyle;
		}

		// Token: 0x060002CE RID: 718 RVA: 0x000760B4 File Offset: 0x000750B4
		private float[] ᜉ()
		{
			int num = 16;
			switch (0)
			{
			default:
			{
				float[] array;
				for (;;)
				{
					array = null;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.BorderStyle == PdfBorderStyle.Dashed)
							{
								num2 = 2;
								continue;
							}
							return array;
						case 1:
							return array;
						case 2:
						{
							spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
							num2 = 6;
							continue;
						}
						case 3:
						{
							if (array.Length == 2)
							{
								num2 = 7;
								continue;
							}
							array = new float[1];
							spr\u2077 spr_u;
							spr\u22BC spr_u22BC = spr_u.ᜂ(0) as spr\u22BC;
							array[0] = (float)spr_u22BC.ᜀ();
							num2 = 1;
							continue;
						}
						case 4:
						{
							spr\u1C3E spr_u1C3E;
							spr\u2077 spr_u = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("쪍", num))) as spr\u2077;
							num2 = 3;
							continue;
						}
						case 5:
							return array;
						case 6:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("쪍", num)))
							{
								if (true)
								{
								}
								num2 = 4;
								continue;
							}
							return array;
						}
						case 7:
						{
							array = new float[2];
							spr\u2077 spr_u;
							spr\u22BC spr_u22BC2 = spr_u.ᜂ(0) as spr\u22BC;
							array[0] = (float)spr_u22BC2.ᜀ();
							spr_u22BC2 = spr_u.ᜂ(1) as spr\u22BC;
							array[1] = (float)spr_u22BC2.ᜀ();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								num2 = 5;
								continue;
							}
							break;
						}
						}
						break;
					}
				}
				return array;
			}
			}
		}

		// Token: 0x060002CF RID: 719 RVA: 0x00076258 File Offset: 0x00075258
		private float ᜈ()
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				float num2;
				for (;;)
				{
					IL_0058:
					spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
					num2 = 0f;
					int num3 = 3;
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
							switch (num3)
							{
							case 0:
							{
								spr\u22BC spr_u22BC;
								num2 = (float)spr_u22BC.ᜀ();
								num3 = 2;
								continue;
							}
							case 1:
							{
								num2 = 1f;
								spr\u1C3E spr_u1C3E2 = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("캋\udd8d", num))) as spr\u1C3E;
								spr\u22BC spr_u22BC = base.CrossTable.ᜄ(spr_u1C3E2.ᜈ(PdfNamedAction.b("\udb8b", num))) as spr\u22BC;
								num3 = 4;
								continue;
							}
							case 2:
								return num2;
							case 3:
								goto IL_007A;
							case 4:
							{
								spr\u22BC spr_u22BC;
								if (spr_u22BC != null)
								{
									num3 = 0;
									continue;
								}
								return num2;
							}
							}
							goto IL_0058;
						}
						IL_007A:
						if (!spr_u1C3E.ᜆ(PdfNamedAction.b("캋\udd8d", num)))
						{
							return num2;
						}
						num3 = 1;
					}
				}
				return num2;
			}
			}
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x00076394 File Offset: 0x00075394
		private new void ᜀ(float A_0)
		{
			int num = 5;
			for (;;)
			{
				for (;;)
				{
					spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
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
						int num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								return;
							case 1:
								if (true)
								{
								}
								if (spr_u1C3E.ᜆ(PdfNamedAction.b("솂횄", num)))
								{
									num2 = 2;
									continue;
								}
								return;
							case 2:
								(spr_u1C3E.ᜈ(PdfNamedAction.b("솂횄", num)) as spr\u1C3E).ᜀ(PdfNamedAction.b("풂", num), new spr\u22BC(A_0));
								this.ᜁ();
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
					}
				}
			}
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0007646C File Offset: 0x0007546C
		private PdfStringFormat ᜇ()
		{
			int num = 3;
			PdfStringFormat pdfStringFormat;
			for (;;)
			{
				spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
				pdfStringFormat = new PdfStringFormat();
				pdfStringFormat.LineAlignment = PdfVerticalAlignment.Middle;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (spr_u1C3E != null)
						{
							goto IL_0084;
						}
						return pdfStringFormat;
					case 1:
						if (base.Dictionary.ᜆ(PdfNamedAction.b("킀", num)))
						{
							num2 = 4;
							continue;
						}
						return pdfStringFormat;
					case 2:
						pdfStringFormat.LineAlignment = (((this.Flags & FieldFlags.Multiline) > FieldFlags.Default) ? PdfVerticalAlignment.Top : PdfVerticalAlignment.Middle);
						num2 = 0;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0084;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 4:
					{
						spr\u22BC spr_u22BC = base.CrossTable.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("킀", num))) as spr\u22BC;
						num2 = 5;
						continue;
					}
					case 5:
					{
						spr\u22BC spr_u22BC;
						if (spr_u22BC.ᜃ())
						{
							num2 = 7;
							continue;
						}
						return pdfStringFormat;
					}
					case 6:
						goto IL_00FA;
					case 7:
					{
						spr\u22BC spr_u22BC;
						pdfStringFormat.Alignment = (PdfTextAlignment)spr_u22BC.ᜀ();
						num2 = 6;
						continue;
					}
					}
					break;
					IL_0084:
					num2 = 3;
				}
			}
			IL_00FA:
			if (true)
			{
			}
			return pdfStringFormat;
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x000765D4 File Offset: 0x000755D4
		private PdfBrush ᜆ()
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				PdfBrush pdfBrush;
				for (;;)
				{
					for (;;)
					{
						spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
						pdfBrush = null;
						int num2 = 5;
						for (;;)
						{
							if (true)
							{
							}
							switch (num2)
							{
							case 0:
								return pdfBrush;
							case 1:
								num2 = 3;
								continue;
							case 2:
							{
								spr\u1C3E spr_u1C3E2 = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("얇솉", num))) as spr\u1C3E;
								num2 = 4;
								continue;
							}
							case 3:
								if (!spr_u1C3E.ᜆ(PdfNamedAction.b("얇솉", num)))
								{
									return pdfBrush;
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
									num2 = 2;
									continue;
								}
								break;
							case 4:
							{
								spr\u1C3E spr_u1C3E2;
								if (spr_u1C3E2.ᜆ(PdfNamedAction.b("쪇춉", num)))
								{
									num2 = 6;
									continue;
								}
								return pdfBrush;
							}
							case 5:
								if (spr_u1C3E != null)
								{
									num2 = 1;
									continue;
								}
								return pdfBrush;
							case 6:
							{
								spr\u1C3E spr_u1C3E2;
								spr\u2077 spr_u = base.CrossTable.ᜄ(spr_u1C3E2.ᜈ(PdfNamedAction.b("쪇춉", num))) as spr\u2077;
								PdfRGBColor pdfRGBColor = this.ᜀ(spr_u);
								pdfBrush = new PdfSolidBrush(pdfRGBColor);
								num2 = 0;
								continue;
							}
							}
							break;
						}
					}
				}
				return pdfBrush;
			}
			}
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00076750 File Offset: 0x00075750
		private new void ᜀ(PdfBrush A_0)
		{
			int num = 16;
			switch (0)
			{
			default:
				for (;;)
				{
					spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
					int num2 = 1;
					for (;;)
					{
						spr\u1C3E spr_u1C3E2;
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00D7;
							default:
								if (false)
								{
								}
								spr_u1C3E2 = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("쎍\udb8f", num))) as spr\u1C3E;
								num2 = 6;
								continue;
							}
							break;
						case 1:
							if (spr_u1C3E != null)
							{
								num2 = 4;
								continue;
							}
							return;
						case 2:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("쎍\udb8f", num)))
							{
								num2 = 0;
								continue;
							}
							spr_u1C3E2 = new spr\u1C3E();
							spr_u1C3E.ᜀ(PdfNamedAction.b("쎍\udb8f", num), spr_u1C3E2);
							num2 = 5;
							continue;
						case 3:
							return;
						case 4:
							goto IL_00D7;
						case 5:
							goto IL_00FC;
						case 6:
							goto IL_00FC;
						case 7:
							if (A_0 is PdfSolidBrush)
							{
								num2 = 8;
								continue;
							}
							return;
						case 8:
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						break;
						IL_00D7:
						num2 = 7;
						continue;
						IL_00FC:
						spr\u2077 spr_u = (A_0 as PdfSolidBrush).Color.ᜁ();
						spr_u1C3E2.ᜀ(PdfNamedAction.b("첍힏", num), spr_u);
						num2 = 3;
					}
				}
				return;
			}
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x000768EC File Offset: 0x000758EC
		private PdfBrush ᜅ()
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				PdfBrush pdfBrush;
				for (;;)
				{
					pdfBrush = PdfBrushes.Black;
					spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0056;
						case 1:
						{
							sprᡧ sprᡧ = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("쮎킐", num))) as sprᡧ;
							PdfRGBColor pdfRGBColor = this.ᜄ(sprᡧ.ᜋ());
							pdfBrush = new PdfSolidBrush(pdfRGBColor);
							num2 = 2;
							continue;
						}
						case 2:
							return pdfBrush;
						case 3:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("쮎킐", num)))
							{
								num2 = 1;
								continue;
							}
							return pdfBrush;
						case 4:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0056;
							default:
								if (false)
								{
								}
								num2 = 3;
								continue;
							}
							break;
						}
						break;
						IL_0056:
						if (spr_u1C3E == null)
						{
							return pdfBrush;
						}
						num2 = 4;
					}
				}
				return pdfBrush;
			}
			}
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00076A0C File Offset: 0x00075A0C
		private PdfBrush ᜄ()
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				PdfBrush pdfBrush;
				for (;;)
				{
					pdfBrush = PdfBrushes.White;
					spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
					int num2 = 3;
					for (;;)
					{
						if (true)
						{
						}
						switch (num2)
						{
						case 0:
						{
							PdfSolidBrush pdfSolidBrush;
							PdfRGBColor color = pdfSolidBrush.Color;
							num2 = 5;
							continue;
						}
						case 1:
						{
							PdfRGBColor color;
							color.B = ((color.B - 64 >= 0) ? (color.B - 64) : 0);
							pdfBrush = new PdfSolidBrush(color);
							goto IL_01F4;
						}
						case 2:
						{
							PdfRGBColor color;
							color.G = ((color.G - 64 >= 0) ? (color.G - 64) : 0);
							num2 = 1;
							continue;
						}
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01F4;
							default:
								if (false)
								{
								}
								if (spr_u1C3E != null)
								{
									num2 = 9;
									continue;
								}
								return pdfBrush;
							}
							break;
						case 4:
						{
							base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("춈쪊", num)));
							PdfRGBColor color = new PdfRGBColor(byte.MaxValue, byte.MaxValue, byte.MaxValue);
							PdfSolidBrush pdfSolidBrush = this.BackBrush as PdfSolidBrush;
							num2 = 7;
							continue;
						}
						case 5:
							goto IL_0157;
						case 6:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("춈쪊", num)))
							{
								num2 = 4;
								continue;
							}
							return pdfBrush;
						case 7:
						{
							PdfSolidBrush pdfSolidBrush;
							if (pdfSolidBrush != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0157;
						}
						case 8:
						{
							PdfRGBColor color;
							color.R = ((color.R - 64 >= 0) ? (color.R - 64) : 0);
							num2 = 2;
							continue;
						}
						case 9:
							num2 = 6;
							continue;
						case 10:
							return pdfBrush;
						}
						break;
						IL_0157:
						num2 = 8;
						continue;
						IL_01F4:
						num2 = 10;
					}
				}
				return pdfBrush;
			}
			}
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00076C1C File Offset: 0x00075C1C
		internal override void Draw()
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
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00076C58 File Offset: 0x00075C58
		internal override void BeginSave()
		{
			int num = 14;
			switch (0)
			{
			default:
				for (;;)
				{
					IL_0050:
					base.BeginSave();
					PdfSolidBrush pdfSolidBrush = this.BackBrush as PdfSolidBrush;
					int num2 = 2;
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
							switch (num2)
							{
							case 0:
								return;
							case 1:
							{
								spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
								spr\u1C3E spr_u1C3E2 = new spr\u1C3E();
								spr\u2077 spr_u = new spr\u2077(new float[] { 1f, 1f, 1f });
								spr_u1C3E2.ᜁ(PdfNamedAction.b("캋즍", num), spr_u);
								spr_u1C3E.ᜁ(PdfNamedAction.b("솋얍", num), spr_u1C3E2);
								num2 = 0;
								continue;
							}
							case 2:
								goto IL_006B;
							case 3:
							{
								PdfRGBColor color;
								if (color.IsEmpty)
								{
									num2 = 1;
									continue;
								}
								return;
							}
							case 4:
							{
								PdfRGBColor color = pdfSolidBrush.Color;
								if (true)
								{
								}
								num2 = 3;
								continue;
							}
							}
							goto IL_0050;
						}
						IL_006B:
						if (pdfSolidBrush == null)
						{
							return;
						}
						num2 = 4;
					}
				}
				return;
			}
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00076D8C File Offset: 0x00075D8C
		internal virtual float GetFontHeight(PdfFontFamily family)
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
			return 0f;
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00076DCC File Offset: 0x00075DCC
		internal PdfPen ᜎ()
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				PdfPen pdfPen;
				for (;;)
				{
					spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
					pdfPen = null;
					int num2 = 17;
					for (;;)
					{
						float borderWidth;
						PdfBorderStyle borderStyle;
						switch (num2)
						{
						case 0:
							return pdfPen;
						case 1:
							num2 = 4;
							continue;
						case 2:
						{
							spr\u1C3E spr_u1C3E2;
							spr\u2077 spr_u = base.CrossTable.ᜄ(spr_u1C3E2.ᜈ(PdfNamedAction.b("펐킒", num))) as spr\u2077;
							PdfRGBColor pdfRGBColor = this.ᜀ(spr_u);
							pdfPen = new PdfPen(pdfRGBColor);
							num2 = 5;
							continue;
						}
						case 3:
							return pdfPen;
						case 4:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("\udc90\ud892", num)))
							{
								num2 = 7;
								continue;
							}
							goto IL_00C7;
						case 5:
							goto IL_029D;
						case 6:
						{
							float[] array;
							if (array != null)
							{
								num2 = 10;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_029D;
							default:
								if (false)
								{
								}
								pdfPen.DashPattern = new float[] { 3f / borderWidth };
								num2 = 0;
								continue;
							}
							break;
						}
						case 7:
						{
							spr\u1C3E spr_u1C3E2 = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("\udc90\ud892", num))) as spr\u1C3E;
							num2 = 11;
							continue;
						}
						case 8:
							spr_u1C3E = base.Dictionary;
							num2 = 16;
							continue;
						case 9:
							if (spr_u1C3E != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_00C7;
						case 10:
						{
							float[] array;
							pdfPen.DashPattern = array;
							num2 = 3;
							continue;
						}
						case 11:
						{
							spr\u1C3E spr_u1C3E2;
							if (spr_u1C3E2.ᜆ(PdfNamedAction.b("펐킒", num)))
							{
								num2 = 2;
								continue;
							}
							goto IL_00C7;
						}
						case 12:
							if (pdfPen != null)
							{
								num2 = 15;
								continue;
							}
							return pdfPen;
						case 13:
						{
							float[] array = this.DashPatern;
							pdfPen.DashStyle = PdfDashStyle.Custom;
							num2 = 6;
							continue;
						}
						case 14:
							if (borderStyle == PdfBorderStyle.Dashed)
							{
								num2 = 13;
								continue;
							}
							return pdfPen;
						case 15:
							if (true)
							{
							}
							pdfPen.Width = borderWidth;
							num2 = 14;
							continue;
						case 16:
							goto IL_00F7;
						case 17:
							if (spr_u1C3E == null)
							{
								num2 = 8;
								continue;
							}
							goto IL_00F7;
						}
						break;
						IL_00C7:
						borderStyle = this.BorderStyle;
						borderWidth = this.BorderWidth;
						num2 = 12;
						continue;
						IL_029D:
						goto IL_00C7;
						IL_00F7:
						num2 = 9;
					}
				}
				return pdfPen;
			}
			}
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0007707C File Offset: 0x0007607C
		private spr\u2077 ᜃ()
		{
			int num = 1;
			spr\u2077 spr_u;
			for (;;)
			{
				for (;;)
				{
					spr_u = null;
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
						int num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (base.Dictionary.ᜆ(PdfNamedAction.b("㑾\ue880\ue782\uf684", num)))
								{
									num2 = 2;
									continue;
								}
								return spr_u;
							case 1:
								return spr_u;
							case 2:
								spr_u = base.CrossTable.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("㑾\ue880\ue782\uf684", num))) as spr\u2077;
								if (true)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						}
						break;
					}
					}
				}
			}
			return spr_u;
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0007713C File Offset: 0x0007613C
		private bool ᜂ()
		{
			int num = 9;
			if (true)
			{
			}
			for (;;)
			{
				spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("솆", num)))
						{
							num2 = 6;
							continue;
						}
						return true;
					case 1:
						spr_u1C3E = base.Dictionary;
						num2 = 5;
						continue;
					case 2:
						if (spr_u1C3E == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_011E;
					case 3:
						return false;
					case 4:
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
							spr\u22BC spr_u22BC;
							if (spr_u22BC.ᜀ() == 2)
							{
								num2 = 3;
								continue;
							}
							return true;
						}
						}
						break;
					case 5:
						goto IL_011E;
					case 6:
					{
						spr\u22BC spr_u22BC = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("솆", num))) as spr\u22BC;
						num2 = 4;
						continue;
					}
					case 7:
						num2 = 0;
						continue;
					case 8:
						if (spr_u1C3E != null)
						{
							num2 = 7;
							continue;
						}
						return true;
					}
					break;
					IL_011E:
					num2 = 8;
				}
			}
			return false;
		}

		// Token: 0x060002DC RID: 732 RVA: 0x00077284 File Offset: 0x00076284
		private void ᜁ()
		{
			for (;;)
			{
				float num = this.ᜂ.ᜁ().ᜂ();
				this.ᜉ = new PdfPen(this.ᜂ.ᜂ().ᜃ(), num);
				int num2 = 0;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						if (this.Widget.ᜁ().ᜁ() == PdfBorderStyle.Dashed)
						{
							num2 = 1;
							continue;
						}
						return;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							this.ᜉ.DashStyle = PdfDashStyle.Custom;
							this.ᜉ.DashPattern = new float[] { 3f / num };
							num2 = 2;
							continue;
						}
						break;
					case 2:
						return;
					}
					break;
				}
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0007735C File Offset: 0x0007635C
		protected override void DefineDefaultAppearance()
		{
			int num = 4;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0129;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				case 1:
				{
					spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
					spr\u2017 spr_u = base.FormWidget.Resources.ᜀ(this.ᜊ);
					base.FormWidget.Resources.ᜀ(this.ᜊ, spr_u);
					base.FormWidget.NeedAppearances = true;
					sprⅈ sprⅈ = new sprⅈ();
					sprⅈ.ᜀ(spr_u.ᜅ());
					sprⅈ.ᜀ(this.ᜊ.Size);
					sprⅈ.ᜀ(this.ForeColor);
					spr_u1C3E.ᜀ(PdfNamedAction.b("욁얃", num), new sprᡧ(sprⅈ.ToString()));
					num2 = 2;
					continue;
				}
				case 2:
					goto IL_0111;
				case 4:
					if (this.ᜊ != null)
					{
						goto IL_0129;
					}
					goto IL_0139;
				}
				if (base.FormWidget != null)
				{
					num2 = 0;
					continue;
				}
				break;
				IL_0129:
				num2 = 1;
			}
			IL_0111:
			IL_0139:
			if (true)
			{
			}
		}

		// Token: 0x060002DE RID: 734 RVA: 0x000774AC File Offset: 0x000764AC
		private new int ᜀ()
		{
			int num = 15;
			int num2;
			for (;;)
			{
				if (true)
				{
				}
				num2 = 0;
				int num3 = 7;
				for (;;)
				{
					int num4;
					switch (num3)
					{
					case 0:
					{
						spr\u1C3E spr_u1C3E;
						num4 = (spr_u1C3E.ᜈ(PdfNamedAction.b("\udf8c", num)) as spr\u22BC).ᜀ();
						goto IL_00EB;
					}
					case 1:
						num3 = 5;
						continue;
					case 2:
						if (base.Dictionary.ᜆ(PdfNamedAction.b("삌쒎", num)))
						{
							num3 = 8;
							continue;
						}
						return num2;
					case 3:
						return num2;
					case 4:
						num3 = 2;
						continue;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_013C;
						default:
							if (false)
							{
							}
							num4 = 0;
							goto IL_00EB;
						}
						break;
					case 6:
					{
						spr\u1C3E spr_u1C3E;
						if (!spr_u1C3E.ᜆ(PdfNamedAction.b("\udf8c", num)))
						{
							goto IL_013C;
						}
						num3 = 0;
						continue;
					}
					case 7:
						if (base.Dictionary != null)
						{
							num3 = 4;
							continue;
						}
						return num2;
					case 8:
					{
						spr\u1C3E spr_u1C3E = base.Dictionary.ᜈ(PdfNamedAction.b("삌쒎", num)) as spr\u1C3E;
						num3 = 6;
						continue;
					}
					}
					break;
					IL_00EB:
					num2 = num4;
					num3 = 3;
					continue;
					IL_013C:
					num3 = 1;
				}
			}
			return num2;
		}

		// Token: 0x040004A2 RID: 1186
		private new const byte ᜀ = 64;

		// Token: 0x040004A3 RID: 1187
		private new PdfFieldActions ᜁ;

		// Token: 0x040004A4 RID: 1188
		private new spr\u2414 ᜂ = new spr\u2414();

		// Token: 0x040004A5 RID: 1189
		private PdfAction ᜃ;

		// Token: 0x040004A6 RID: 1190
		private PdfAction ᜄ;

		// Token: 0x040004A7 RID: 1191
		private new PdfAction ᜅ;

		// Token: 0x040004A8 RID: 1192
		private PdfAction ᜆ;

		// Token: 0x040004A9 RID: 1193
		private PdfAction ᜇ;

		// Token: 0x040004AA RID: 1194
		private PdfAction ᜈ;

		// Token: 0x040004AB RID: 1195
		private PdfPen ᜉ;

		// Token: 0x040004AC RID: 1196
		private PdfFontBase ᜊ;

		// Token: 0x02000068 RID: 104
		protected struct GraphicsProperties
		{
			/// <summary>
			/// Initializes a new instance of the  struct.
			/// </summary>
			/// <param name="fieldWidget">The field.</param>
			// Token: 0x060002DF RID: 735 RVA: 0x00077608 File Offset: 0x00076608
			public GraphicsProperties(PdfStyledFieldWidget fieldWidget)
			{
				int num = 17;
				if (fieldWidget == null)
				{
					throw new ArgumentNullException(PdfNamedAction.b("\ue98e\uf890\uf692璉\uf396캘\uf29a列\uf89e쒠힢", num));
				}
				this.Rect = fieldWidget.Bounds;
				this.Pen = fieldWidget.BorderPen;
				this.Style = fieldWidget.BorderStyle;
				this.BorderWidth = fieldWidget.BorderWidth;
				this.BackBrush = fieldWidget.BackBrush;
				this.ForeBrush = fieldWidget.ForeBrush;
				this.ShadowBrush = fieldWidget.ShadowBrush;
				this.Font = fieldWidget.Font;
				this.StringFormat = fieldWidget.StringFormat;
				this.RotationAngle = fieldWidget.RotationAngle;
			}

			/// <summary>
			/// Initializes a new instance of the  struct.
			/// </summary>
			/// <param name="widgetItem">The item.</param>
			// Token: 0x060002E0 RID: 736 RVA: 0x000776B0 File Offset: 0x000766B0
			public GraphicsProperties(PdfFieldWidgetItem widgetItem)
			{
				int num = 7;
				if (widgetItem == null)
				{
					throw new ArgumentNullException(PdfNamedAction.b("\uf284\uee86\ued88\uec8a\ue88cﮎ\ud890\ue792\uf094殺", num));
				}
				this.Rect = widgetItem.Bounds;
				this.Pen = widgetItem.BorderPen;
				this.Style = widgetItem.BorderStyle;
				this.BorderWidth = widgetItem.BorderWidth;
				this.BackBrush = widgetItem.BackBrush;
				this.ForeBrush = widgetItem.ForeBrush;
				this.ShadowBrush = widgetItem.ShadowBrush;
				this.Font = widgetItem.Font;
				this.StringFormat = widgetItem.StringFormat;
				this.RotationAngle = 0;
			}

			// Token: 0x040004AD RID: 1197
			public RectangleF Rect;

			// Token: 0x040004AE RID: 1198
			public PdfPen Pen;

			// Token: 0x040004AF RID: 1199
			public PdfBorderStyle Style;

			// Token: 0x040004B0 RID: 1200
			public float BorderWidth;

			// Token: 0x040004B1 RID: 1201
			public PdfBrush BackBrush;

			// Token: 0x040004B2 RID: 1202
			public PdfBrush ForeBrush;

			// Token: 0x040004B3 RID: 1203
			public PdfBrush ShadowBrush;

			// Token: 0x040004B4 RID: 1204
			public PdfFontBase Font;

			// Token: 0x040004B5 RID: 1205
			public PdfStringFormat StringFormat;

			// Token: 0x040004B6 RID: 1206
			public int RotationAngle;
		}
	}
}
