using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Implements linear gradient brush by using PDF axial shading pattern.
	/// </summary>
	// Token: 0x02000EED RID: 3821
	public class PdfLinearGradientBrush : PdfGradientBrush
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="point1">The starting point of the gradient.</param>
		/// <param name="point2">The end point of the gradient.</param>
		/// <param name="color1">The starting color of the gradient.</param>
		/// <param name="color2">The end color of the gradient.</param>
		// Token: 0x0600709E RID: 28830 RVA: 0x005B3DA0 File Offset: 0x005B2DA0
		public PdfLinearGradientBrush(PointF point1, PointF point2, PdfRGBColor color1, PdfRGBColor color2)
			: this(color1, color2)
		{
			this.ᜀ = point1;
			this.ᜁ = point2;
			this.ᜀ(this.ᜀ, this.ᜁ);
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="rect">A RectangleF structure that specifies the bounds of the linear gradient. </param>
		/// <param name="color1">The starting color for the gradient.</param>
		/// <param name="color2">The ending color for the gradient.</param>
		/// <param name="mode">The mode.</param>
		// Token: 0x0600709F RID: 28831 RVA: 0x005B3DD8 File Offset: 0x005B2DD8
		public PdfLinearGradientBrush(RectangleF rect, PdfRGBColor color1, PdfRGBColor color2, PdfLinearGradientMode mode)
		{
			int num = 14;
			this..ctor(color1, color2);
			this.ᜅ = rect;
			switch (mode)
			{
			case PdfLinearGradientMode.BackwardDiagonal:
				this.ᜀ = new PointF(rect.Right, rect.Top);
				this.ᜁ = new PointF(rect.Left, rect.Bottom);
				break;
			case PdfLinearGradientMode.ForwardDiagonal:
				this.ᜀ = new PointF(rect.Left, rect.Top);
				this.ᜁ = new PointF(rect.Right, rect.Bottom);
				break;
			case PdfLinearGradientMode.Horizontal:
				this.ᜀ = new PointF(rect.Left, rect.Top);
				this.ᜁ = new PointF(rect.Right, rect.Top);
				break;
			case PdfLinearGradientMode.Vertical:
				this.ᜀ = new PointF(rect.Left, rect.Top);
				this.ᜁ = new PointF(rect.Left, rect.Bottom);
				break;
			default:
				throw new ArgumentException(PdfNamedAction.b("\ud98b\ue08d\ue38f\ue791\ue493\ue695\uf797\ue899\ue89bﮝ쒟芡좣쾥욧쾩춫\udcad邯햱욳ힵ\udcb7펹\ud9bb킽뒿\ue2c1꧃꧅곇꿉\uf6cb\ueecd", num) + mode, PdfNamedAction.b("\ue18b\ue18d\uf48f\uf791", num));
			}
			this.ᜀ(this.ᜀ, this.ᜁ);
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="rect">A RectangleF structure that specifies the bounds of the linear gradient.</param>
		/// <param name="color1">The starting color for the gradient.</param>
		/// <param name="color2">The ending color for the gradient.</param>
		/// <param name="angle">The angle, measured in degrees clockwise from the x-axis,
		/// of the gradient's orientation line.</param>
		// Token: 0x060070A0 RID: 28832 RVA: 0x005B3F38 File Offset: 0x005B2F38
		public PdfLinearGradientBrush(RectangleF rect, PdfRGBColor color1, PdfRGBColor color2, float angle)
			: this(color1, color2)
		{
			this.ᜅ = rect;
			angle %= 360f;
			if (angle == 0f)
			{
				this.ᜀ = new PointF(rect.Left, rect.Top);
				this.ᜁ = new PointF(rect.Right, rect.Top);
			}
			else if (angle == 90f)
			{
				this.ᜀ = new PointF(rect.Left, rect.Top);
				this.ᜁ = new PointF(rect.Left, rect.Bottom);
			}
			else if (angle == 180f)
			{
				this.ᜁ = new PointF(rect.Left, rect.Top);
				this.ᜀ = new PointF(rect.Right, rect.Top);
			}
			else if (angle == 270f)
			{
				this.ᜁ = new PointF(rect.Left, rect.Top);
				this.ᜀ = new PointF(rect.Left, rect.Bottom);
			}
			else
			{
				double num = 0.017453292519943295;
				double num2 = (double)angle * num;
				double num3 = Math.Tan(num2);
				float num4 = this.ᜅ.Left + (this.ᜅ.Right - this.ᜅ.Left) / 2f;
				float num5 = this.ᜅ.Top + (this.ᜅ.Bottom - this.ᜅ.Top) / 2f;
				PointF pointF = new PointF(num4, num5);
				num4 = this.ᜅ.Width / 2f * (float)Math.Cos(num2);
				num5 = (float)(num3 * (double)num4);
				num4 += pointF.X;
				num5 += pointF.Y;
				PointF pointF2 = new PointF(num4, num5);
				PointF pointF3 = PdfLinearGradientBrush.ᜂ(pointF2, pointF);
				PointF pointF4 = this.ᜀ(angle);
				float num6 = PdfLinearGradientBrush.ᜁ(PdfLinearGradientBrush.ᜂ(pointF4, pointF), pointF3) / PdfLinearGradientBrush.ᜁ(pointF3, pointF3);
				this.ᜀ = PdfLinearGradientBrush.ᜃ(pointF, PdfLinearGradientBrush.ᜀ(pointF3, num6));
				this.ᜁ = PdfLinearGradientBrush.ᜃ(pointF, PdfLinearGradientBrush.ᜀ(pointF3, -num6));
			}
			this.ᜀ(this.ᜀ, this.ᜁ);
		}

		// Token: 0x060070A1 RID: 28833 RVA: 0x005B41A4 File Offset: 0x005B31A4
		private PdfLinearGradientBrush(PdfRGBColor A_0, PdfRGBColor A_1)
			: base(new spr\u1C3E())
		{
			this.ᜂ = new PdfRGBColor[] { A_0, A_1 };
			this.ᜃ = new PdfColorBlend(2);
			this.ᜃ.Positions = new float[] { 0f, 1f };
			this.ᜃ.Colors = this.ᜂ;
			this.ᜀ();
		}

		/// <summary>
		/// Gets or sets a PdfBlend that specifies positions
		/// and factors that define a custom falloff for the gradient.
		/// </summary>
		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x060070A2 RID: 28834 RVA: 0x005B4224 File Offset: 0x005B3224
		// (set) Token: 0x060070A3 RID: 28835 RVA: 0x005B4268 File Offset: 0x005B3268
		public PdfBlend Blend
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
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_008A;
						}
						break;
					case 2:
						goto IL_0046;
					case 3:
						if (this.ᜂ == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_00A6;
					}
					if (value == null)
					{
						if (true)
						{
						}
						num2 = 2;
					}
					else
					{
						num2 = 3;
					}
				}
				IL_0046:
				throw new ArgumentNullException(PdfNamedAction.b("쮈\ue78a\ue88c\ue18e\uf590", num));
				IL_008A:
				if (false)
				{
				}
				throw new NotSupportedException(PdfNamedAction.b("\udd88\ue38a\ue88cﶎ\uf490뎒ﲔ\ue496릘\uf59a\uf29c뾞튠힢쒤햦\udda8슪쎬좮醰튲\udbb4펶馸\udeba펼\udbbe\ua8c0귂ꋄ\ue7c6\uaac8\ua4caꇌꃎꓐꇒꛔ\uf7d6\uaad8ꯚ룜볞裠藢賤苦跨엪", num));
				IL_00A6:
				this.ᜄ = value;
				this.ᜃ = this.ᜄ.ᜀ(this.ᜂ, base.ColorSpace);
				this.ResetFunction();
			}
		}

		/// <summary>
		/// Gets or sets a ColorBlend that defines a multicolor linear gradient.
		/// </summary>
		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x060070A4 RID: 28836 RVA: 0x005B4348 File Offset: 0x005B3348
		// (set) Token: 0x060070A5 RID: 28837 RVA: 0x005B438C File Offset: 0x005B338C
		public PdfColorBlend InterpolationColors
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
				return this.ᜃ;
			}
			set
			{
				int num = 12;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (value != null)
					{
						this.ᜄ = null;
						this.ᜂ = null;
						this.ᜃ = value;
						this.ResetFunction();
						return;
					}
					break;
				}
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("쎉\ue28b揄\uf58f\ue091\ue493秊\uf497ﮙ\ue89b\uf79d쾟첡\ue7a3즥쒧얩\udeab\uddad", num));
			}
		}

		/// <summary>
		/// Gets or sets the starting and ending colors of the gradient.
		/// </summary>
		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x060070A6 RID: 28838 RVA: 0x005B4404 File Offset: 0x005B3404
		// (set) Token: 0x060070A7 RID: 28839 RVA: 0x005B4448 File Offset: 0x005B3448
		public PdfRGBColor[] LinearColors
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
			set
			{
				int num = 8;
				int num2 = 11;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.ᜄ == null)
						{
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						this.ᜃ = this.ᜄ.ᜀ(this.ᜂ, base.ColorSpace);
						num2 = 3;
						continue;
					case 1:
						goto IL_0114;
					case 2:
						this.ᜃ = new PdfColorBlend(2);
						this.ᜃ.Colors = this.ᜂ;
						this.ᜃ.Positions = new float[] { 0f, 1f };
						num2 = 9;
						continue;
					case 3:
						goto IL_01E7;
					case 4:
						this.ᜂ = new PdfRGBColor[]
						{
							value[0],
							value[1]
						};
						num2 = 8;
						continue;
					case 5:
						if (value.Length < 2)
						{
							num2 = 1;
							continue;
						}
						num2 = 7;
						continue;
					case 6:
						goto IL_0073;
					case 7:
						if (this.ᜂ == null)
						{
							num2 = 4;
							continue;
						}
						this.ᜂ[0] = value[0];
						this.ᜂ[1] = value[1];
						num2 = 10;
						continue;
					case 8:
						goto IL_0082;
					case 9:
						goto IL_015C;
					case 10:
						goto IL_0082;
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
						if (value == null)
						{
							num2 = 6;
							continue;
						}
						break;
					}
					num2 = 5;
					continue;
					IL_0082:
					num2 = 0;
				}
				IL_0073:
				throw new ArgumentNullException(PdfNamedAction.b("쪅\ue187\ue489\ue98b\uef8d\ue28f톑ﮓ歹\uf797\ue899\uef9b", num));
				IL_0114:
				throw new ArgumentException(PdfNamedAction.b("튅\ue087\uef89겋\uef8d\ue28f\ue091\uf593\uef95뢗\uf399\uef9b뺝풟춡쮣蚥\udba7잩춫슭\udcaf", num), PdfNamedAction.b("쪅\ue187\ue489\ue98b\uef8d\ue28f톑ﮓ歹\uf797\ue899\uef9b", num));
				IL_015C:
				IL_01E7:
				this.ResetFunction();
			}
		}

		/// <summary>
		/// Gets a rectangular region that defines
		/// the boundaries of the gradient.
		/// </summary>
		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x060070A8 RID: 28840 RVA: 0x005B468C File Offset: 0x005B368C
		public RectangleF Rectangle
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
		}

		/// <summary>
		/// Gets or sets the value indicating whether the gradient
		/// should extend starting and ending points.
		/// </summary>
		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x060070A9 RID: 28841 RVA: 0x005B46D0 File Offset: 0x005B36D0
		// (set) Token: 0x060070AA RID: 28842 RVA: 0x005B480C File Offset: 0x005B380C
		public PdfExtend Extend
		{
			get
			{
				int num = 5;
				switch (0)
				{
				default:
				{
					PdfExtend pdfExtend;
					for (;;)
					{
						pdfExtend = PdfExtend.None;
						spr\u2077 spr_u = base.Shading.ᜈ(PdfNamedAction.b("욂ﶄ\uf386\uec88\ue58a\ue98c", num)) as spr\u2077;
						int num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								return pdfExtend;
							case 1:
								if (spr_u != null)
								{
									num2 = 6;
									continue;
								}
								return pdfExtend;
							case 2:
								pdfExtend |= PdfExtend.Start;
								num2 = 4;
								continue;
							case 3:
							{
								spr\u1DD5 spr_u1DD;
								if (spr_u1DD.ᜃ())
								{
									num2 = 2;
									continue;
								}
								goto IL_007B;
							}
							case 4:
								goto IL_00AD;
							case 5:
								pdfExtend |= PdfExtend.End;
								num2 = 0;
								continue;
							case 6:
							{
								spr\u1DD5 spr_u1DD = spr_u.ᜂ(0) as spr\u1DD5;
								spr\u1DD5 spr_u1DD2 = spr_u.ᜂ(1) as spr\u1DD5;
								if (true)
								{
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00AD;
								default:
									if (false)
									{
									}
									num2 = 3;
									continue;
								}
								break;
							}
							case 7:
							{
								spr\u1DD5 spr_u1DD2;
								if (spr_u1DD2.ᜃ())
								{
									num2 = 5;
									continue;
								}
								return pdfExtend;
							}
							}
							break;
							IL_007B:
							num2 = 7;
							continue;
							IL_00AD:
							goto IL_007B;
						}
					}
					return pdfExtend;
				}
				}
			}
			set
			{
				int num = 10;
				spr\u1DD5 spr_u1DD;
				spr\u1DD5 spr_u1DD2;
				for (;;)
				{
					spr\u2077 spr_u = base.Shading.ᜈ(PdfNamedAction.b("춇\uf289\uf88b\ueb8dﺏ\uf691", num)) as spr\u2077;
					if (true)
					{
					}
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_007F;
						case 1:
							goto IL_0050;
						case 2:
							goto IL_00EE;
						case 3:
							spr_u1DD = new spr\u1DD5(false);
							spr_u1DD2 = new spr\u1DD5(false);
							spr_u = new spr\u2077();
							spr_u.ᜃ(spr_u1DD);
							spr_u.ᜃ(spr_u1DD2);
							base.Shading.ᜀ(PdfNamedAction.b("춇\uf289\uf88b\ueb8dﺏ\uf691", num), spr_u);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0050;
							default:
								if (false)
								{
								}
								num2 = 2;
								continue;
							}
							break;
						}
						break;
						IL_0050:
						if (spr_u == null)
						{
							num2 = 3;
						}
						else
						{
							spr_u1DD = spr_u.ᜂ(0) as spr\u1DD5;
							spr_u1DD2 = spr_u.ᜂ(1) as spr\u1DD5;
							num2 = 0;
						}
					}
				}
				IL_007F:
				IL_00EE:
				spr_u1DD.ᜂ((value & PdfExtend.Start) > PdfExtend.None);
				spr_u1DD2.ᜂ((value & PdfExtend.End) > PdfExtend.None);
			}
		}

		// Token: 0x060070AB RID: 28843 RVA: 0x005B4924 File Offset: 0x005B3924
		private static PointF ᜃ(PointF A_0, PointF A_1)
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
			float num = A_0.X + A_1.X;
			float num2 = A_0.Y + A_1.Y;
			PointF pointF = new PointF(num, num2);
			return pointF;
		}

		// Token: 0x060070AC RID: 28844 RVA: 0x005B498C File Offset: 0x005B398C
		private static PointF ᜂ(PointF A_0, PointF A_1)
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
			float num = A_0.X - A_1.X;
			float num2 = A_0.Y - A_1.Y;
			PointF pointF = new PointF(num, num2);
			return pointF;
		}

		// Token: 0x060070AD RID: 28845 RVA: 0x005B49F4 File Offset: 0x005B39F4
		private static float ᜁ(PointF A_0, PointF A_1)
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
			return A_0.X * A_1.X + A_0.Y * A_1.Y;
		}

		// Token: 0x060070AE RID: 28846 RVA: 0x005B4A50 File Offset: 0x005B3A50
		private static PointF ᜀ(PointF A_0, float A_1)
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
			A_0.X *= A_1;
			A_0.Y *= A_1;
			return A_0;
		}

		// Token: 0x060070AF RID: 28847 RVA: 0x005B4AAC File Offset: 0x005B3AAC
		private PointF ᜀ(float A_0)
		{
			int num = 16;
			PointF empty;
			for (;;)
			{
				IL_0009:
				for (;;)
				{
					empty = PointF.Empty;
					int num2 = 10;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							empty = new PointF(this.ᜅ.Left, this.ᜅ.Top);
							num2 = 12;
							continue;
						case 1:
							goto IL_0155;
						case 2:
							empty = new PointF(this.ᜅ.Right, this.ᜅ.Bottom);
							num2 = 5;
							continue;
						case 3:
							num2 = 16;
							continue;
						case 4:
							if (A_0 > 90f)
							{
								num2 = 13;
								continue;
							}
							goto IL_00AC;
						case 5:
							goto IL_0128;
						case 6:
							if (A_0 < 180f)
							{
								num2 = 15;
								continue;
							}
							goto IL_00AC;
						case 7:
							empty = new PointF(this.ᜅ.Right, this.ᜅ.Top);
							num2 = 1;
							continue;
						case 8:
							if (A_0 > 0f)
							{
								num2 = 2;
								continue;
							}
							goto IL_01D8;
						case 9:
							num2 = 8;
							continue;
						case 10:
							if (A_0 < 90f)
							{
								num2 = 9;
								continue;
							}
							goto IL_01D8;
						case 11:
							if (A_0 > 270f)
							{
								num2 = 7;
								continue;
							}
							goto IL_019A;
						case 12:
							goto IL_00A7;
						case 13:
							empty = new PointF(this.ᜅ.Left, this.ᜅ.Bottom);
							num2 = 17;
							continue;
						case 14:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							}
							if (false)
							{
							}
							if (A_0 < 270f)
							{
								if (true)
								{
								}
								num2 = 3;
								continue;
							}
							goto IL_017A;
						case 15:
							num2 = 4;
							continue;
						case 16:
							if (A_0 > 180f)
							{
								num2 = 0;
								continue;
							}
							goto IL_017A;
						case 17:
							return empty;
						}
						break;
						IL_00AC:
						num2 = 14;
						continue;
						IL_017A:
						num2 = 11;
						continue;
						IL_01D8:
						num2 = 6;
					}
				}
			}
			IL_00A7:
			IL_0128:
			IL_0155:
			return empty;
			IL_019A:
			throw new PdfException(PdfNamedAction.b("잍ﺏ\ue691\uf193\ue495\uf697ﮙ\uf09b뺝얟킡횣즥\udaa7蒩", num));
		}

		// Token: 0x060070B0 RID: 28848 RVA: 0x005B4D04 File Offset: 0x005B3D04
		private void ᜀ(PointF A_0, PointF A_1)
		{
			int num = 13;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			spr\u2077 spr_u = new spr\u2077();
			spr_u.ᜃ(new spr\u22BC(A_0.X));
			spr_u.ᜃ(new spr\u22BC(PdfCanvas.ᜀ(A_0.Y)));
			spr_u.ᜃ(new spr\u22BC(A_1.X));
			spr_u.ᜃ(new spr\u22BC(PdfCanvas.ᜀ(A_1.Y)));
			base.Shading.ᜀ(PdfNamedAction.b("좊\ue28c\ue08e\ue390\uf792\ue694", num), spr_u);
		}

		// Token: 0x060070B1 RID: 28849 RVA: 0x005B4DBC File Offset: 0x005B3DBC
		private void ᜀ()
		{
			int num = 8;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			base.ColorSpace = base.ColorSpace;
			base.Function = this.ᜃ.ᜂ(base.ColorSpace);
			base.Shading.ᜀ(PdfNamedAction.b("햅\ue087\ueb89\ue88b\ue78dﺏ\uf591삓\uef95\ue897ﾙ", num), new spr\u22BC(2));
		}

		/// <summary>
		/// Creates a new copy of a brush.
		/// </summary>
		/// <returns>A new instance of the Brush class.</returns>
		// Token: 0x060070B2 RID: 28850 RVA: 0x005B4E44 File Offset: 0x005B3E44
		public override PdfBrush Clone()
		{
			PdfLinearGradientBrush pdfLinearGradientBrush;
			for (;;)
			{
				pdfLinearGradientBrush = base.MemberwiseClone() as PdfLinearGradientBrush;
				pdfLinearGradientBrush.ᜁ(new spr\u1C3E(base.PatternDictionary));
				pdfLinearGradientBrush.Shading = new spr\u1C3E();
				pdfLinearGradientBrush.ᜀ();
				pdfLinearGradientBrush.ᜀ(pdfLinearGradientBrush.ᜀ, pdfLinearGradientBrush.ᜁ);
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00D5;
					case 1:
						if (this.ᜂ != null)
						{
							num = 6;
							continue;
						}
						goto IL_00D5;
					case 2:
						if (base.Matrix != null)
						{
							num = 11;
							continue;
						}
						goto IL_00F5;
					case 3:
						pdfLinearGradientBrush.InterpolationColors = this.InterpolationColors.ᜀ();
						num = 7;
						continue;
					case 4:
						if (true)
						{
						}
						if (this.InterpolationColors != null)
						{
							num = 3;
							continue;
						}
						goto IL_01A9;
					case 5:
						if (this.Blend != null)
						{
							num = 10;
							continue;
						}
						num = 4;
						continue;
					case 6:
						pdfLinearGradientBrush.ᜂ = this.ᜂ.Clone() as PdfRGBColor[];
						num = 0;
						continue;
					case 7:
						goto IL_013B;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_00CA;
						}
						break;
					case 9:
						goto IL_00F5;
					case 10:
						pdfLinearGradientBrush.Blend = this.Blend.ᜀ();
						num = 8;
						continue;
					case 11:
						pdfLinearGradientBrush.Matrix = base.Matrix.ᜀ();
						num = 9;
						continue;
					}
					break;
					IL_00D5:
					num = 5;
					continue;
					IL_00F5:
					num = 1;
				}
			}
			IL_00CA:
			if (false)
			{
			}
			IL_013B:
			IL_01A9:
			pdfLinearGradientBrush.Extend = this.Extend;
			base.CloneBackgroundValue(pdfLinearGradientBrush);
			base.CloneAntiAliasingValue(pdfLinearGradientBrush);
			return pdfLinearGradientBrush;
		}

		// Token: 0x060070B3 RID: 28851 RVA: 0x005B5018 File Offset: 0x005B4018
		internal override void ResetFunction()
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
			base.Function = this.ᜃ.ᜂ(base.ColorSpace);
		}

		// Token: 0x04005D78 RID: 23928
		private new PointF ᜀ;

		// Token: 0x04005D79 RID: 23929
		private long[] \u2460\u009F\u009B\u00A9;

		// Token: 0x04005D7A RID: 23930
		private bool[] \u2609\u0095\u00AC\u0083;

		// Token: 0x04005D7B RID: 23931
		private byte[] \u2609\u0095\u0089\u0081;

		// Token: 0x04005D7C RID: 23932
		private new PointF ᜁ;

		// Token: 0x04005D7D RID: 23933
		private bool[] \u25D8\u009F\u0093\u008D;

		// Token: 0x04005D7E RID: 23934
		private long[] \u2593\u00AD\u0097\u0098;

		// Token: 0x04005D7F RID: 23935
		private PdfRGBColor[] ᜂ;

		// Token: 0x04005D80 RID: 23936
		private PdfColorBlend ᜃ;

		// Token: 0x04005D81 RID: 23937
		private long \u25D9\u0097\u0092\u00A1;

		// Token: 0x04005D82 RID: 23938
		private PdfBlend ᜄ;

		// Token: 0x04005D83 RID: 23939
		private RectangleF ᜅ;
	}
}
