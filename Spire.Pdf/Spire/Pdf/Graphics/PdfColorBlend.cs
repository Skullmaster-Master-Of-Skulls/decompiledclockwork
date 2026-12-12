using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Functions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents the arrays of colors and positions used for
	/// interpolating color blending in a multicolor gradient.
	/// </summary>
	// Token: 0x02000F21 RID: 3873
	public sealed class PdfColorBlend : PdfBlendBase
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06007313 RID: 29459 RVA: 0x005D4770 File Offset: 0x005D3770
		public PdfColorBlend()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="count">The count.</param>
		// Token: 0x06007314 RID: 29460 RVA: 0x005D4784 File Offset: 0x005D3784
		public PdfColorBlend(int count)
			: base(count)
		{
		}

		// Token: 0x06007315 RID: 29461 RVA: 0x005D4798 File Offset: 0x005D3798
		internal PdfColorBlend(PdfBrush A_0)
		{
			this.ᜁ = A_0;
		}

		/// <summary>
		/// Gets or sets the colours array.
		/// </summary>
		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x06007316 RID: 29462 RVA: 0x005D47B4 File Offset: 0x005D37B4
		// (set) Token: 0x06007317 RID: 29463 RVA: 0x005D47F8 File Offset: 0x005D37F8
		public PdfRGBColor[] Colors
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
			set
			{
				int num = 15;
				if (value != null)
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
						this.ᜀ = base.SetArray(value) as PdfRGBColor[];
						return;
					}
				}
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("캌\ue08e\ufd90ﲒ\ue794\ue496", num));
			}
		}

		// Token: 0x06007318 RID: 29464 RVA: 0x005D4868 File Offset: 0x005D3868
		internal PdfFunction ᜂ(PdfColorSpace A_0)
		{
			float[] array;
			int num2;
			float[] array2;
			int[] array3;
			float num3;
			int num6;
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
				default:
					for (;;)
					{
						array = new float[] { 0f, 1f };
						int num = PdfColorBlend.ᜁ(A_0);
						num2 = this.ᜀ(A_0);
						array2 = PdfColorBlend.ᜀ(num, (float)num2);
						array3 = new int[1];
						num3 = 1f;
						int num4 = 1;
						for (;;)
						{
							switch (num4)
							{
							case 0:
								goto IL_00DF;
							case 1:
							{
								if (base.Positions.Length == 2)
								{
									num4 = 3;
									continue;
								}
								float[] positions = base.Positions;
								float[] array4 = this.ᜀ(positions);
								float num5 = PdfBlendBase.Gcd(array4);
								num3 = num5;
								num6 = (int)(1f / num5) + 2;
								num4 = 0;
								continue;
							}
							case 2:
								goto IL_00F8;
							case 3:
								if (true)
								{
								}
								num6 = 2;
								num4 = 2;
								continue;
							}
							break;
						}
					}
					IL_00F8:
					break;
				}
				break;
			}
			IL_00DF:
			array3[0] = num6;
			byte[] array5 = this.ᜀ(A_0, num6, num2, num3);
			return new sprᥱ(array, array2, array3, array5);
		}

		// Token: 0x06007319 RID: 29465 RVA: 0x005D4994 File Offset: 0x005D3994
		internal PdfColorBlend ᜀ()
		{
			PdfColorBlend pdfColorBlend;
			for (;;)
			{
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
						pdfColorBlend = base.MemberwiseClone() as PdfColorBlend;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0082;
							case 1:
								if (this.ᜀ != null)
								{
									num = 3;
									continue;
								}
								goto IL_0082;
							case 2:
								pdfColorBlend.Positions = base.Positions.Clone() as float[];
								num = 5;
								continue;
							case 3:
								if (true)
								{
								}
								pdfColorBlend.Colors = this.ᜀ.Clone() as PdfRGBColor[];
								num = 0;
								continue;
							case 4:
								if (base.Positions != null)
								{
									num = 2;
									continue;
								}
								return pdfColorBlend;
							case 5:
								return pdfColorBlend;
							}
							break;
							IL_0082:
							num = 4;
						}
						break;
					}
					}
				}
			}
			return pdfColorBlend;
		}

		// Token: 0x0600731A RID: 29466 RVA: 0x005D4A7C File Offset: 0x005D3A7C
		private static float[] ᜀ(int A_0, float A_1)
		{
			float[] array;
			for (;;)
			{
				for (;;)
				{
					array = new float[A_0 * 2];
					int num = 0;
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
								goto IL_0049;
							case 1:
								goto IL_0049;
							case 2:
								if (num >= A_0)
								{
									if (true)
									{
									}
									num2 = 3;
									continue;
								}
								array[num * 2] = 0f;
								array[num * 2 + 1] = 1f;
								num++;
								num2 = 1;
								continue;
							case 3:
								return array;
							}
							break;
							IL_0049:
							num2 = 2;
						}
						break;
					}
					}
				}
			}
			return array;
		}

		// Token: 0x0600731B RID: 29467 RVA: 0x005D4B24 File Offset: 0x005D3B24
		private static int ᜁ(PdfColorSpace A_0)
		{
			int num = 2;
			int num2;
			for (;;)
			{
				num2 = 0;
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0083;
					case 1:
						goto IL_006D;
					case 2:
						switch (A_0)
						{
						case PdfColorSpace.RGB:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0059;
							default:
								if (false)
								{
								}
								num2 = 3;
								num3 = 5;
								continue;
							}
							break;
						case PdfColorSpace.CMYK:
							num2 = 4;
							num3 = 3;
							continue;
						case PdfColorSpace.GrayScale:
							num2 = 1;
							num3 = 1;
							continue;
						default:
							num3 = 4;
							continue;
						}
						break;
					case 3:
						goto IL_0079;
					case 4:
						goto IL_0059;
					case 5:
						return num2;
					}
					break;
					IL_0059:
					if (true)
					{
					}
					num3 = 0;
				}
			}
			IL_006D:
			IL_0079:
			return num2;
			IL_0083:
			throw new ArgumentException(PdfNamedAction.b("핿\uec81\uf783\uf385\uf887憎\ue38bﲍ\ue48f\uf791\uf093뚕ﮗ\uf599\uf09b\uf19d튟芡힣횥즧즩즫钭邯", num) + A_0, PdfNamedAction.b("\ue37f\ued81\ue883\ue985慎\ud989ﲋ\uef8d\uf38f\uf791", num));
		}

		// Token: 0x0600731C RID: 29468 RVA: 0x005D4C10 File Offset: 0x005D3C10
		private byte[] ᜀ(PdfColorSpace A_0, int A_1, int A_2, float A_3)
		{
			int num = 9;
			byte[] array;
			for (;;)
			{
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0057;
					case 1:
						return array;
					case 2:
						goto IL_009C;
					case 3:
						switch (A_0)
						{
						case PdfColorSpace.RGB:
							array = this.ᜀ(A_1, A_2, A_3);
							num2 = 4;
							continue;
						case PdfColorSpace.CMYK:
							array = this.ᜁ(A_1, A_2, A_3);
							num2 = 5;
							continue;
						case PdfColorSpace.GrayScale:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0057;
							default:
								if (false)
								{
								}
								array = this.ᜂ(A_1, A_2, A_3);
								num2 = 1;
								continue;
							}
							break;
						default:
							num2 = 0;
							continue;
						}
						break;
					case 4:
						goto IL_0074;
					case 5:
						goto IL_008F;
					}
					break;
					IL_0057:
					if (true)
					{
					}
					num2 = 2;
				}
			}
			IL_0074:
			IL_008F:
			return array;
			IL_009C:
			throw new ArgumentException(PdfNamedAction.b("튆\ue788\uf88a\uf88cﾎ\ue190ﲒ\ue794\ue396ﲘﾚ붜ﲞ캠쾢쪤햦覨\ud8aa\uddac캮튰횲辴鞶", num) + A_0, PdfNamedAction.b("\ue486\ue688\ue78a\ue28cﶎ슐\ue392\uf494\uf496ﲘ", num));
		}

		// Token: 0x0600731D RID: 29469 RVA: 0x005D4D20 File Offset: 0x005D3D20
		private byte[] ᜂ(int A_0, int A_1, float A_2)
		{
			switch (0)
			{
			default:
			{
				byte[] array;
				for (;;)
				{
					IL_0031:
					array = new byte[A_0 * 2];
					int num = 0;
					for (;;)
					{
						IL_003C:
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								if (num >= A_0)
								{
									num2 = 3;
									continue;
								}
								if (true)
								{
								}
								PdfRGBColor pdfRGBColor = this.ᜀ(num, A_2, PdfColorSpace.GrayScale);
								int num3 = num * 2;
								byte[] bytes = BitConverter.GetBytes((short)(pdfRGBColor.Gray * (float)A_1));
								array[num3] = bytes[0];
								array[num3 + 1] = bytes[1];
								num++;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_003C;
								default:
									if (false)
									{
									}
									num2 = 1;
									continue;
								}
								break;
							}
							case 1:
								goto IL_0047;
							case 2:
								goto IL_0047;
							case 3:
								return array;
							}
							goto IL_0031;
							IL_0047:
							num2 = 0;
						}
					}
				}
				return array;
			}
			}
		}

		// Token: 0x0600731E RID: 29470 RVA: 0x005D4DF4 File Offset: 0x005D3DF4
		private byte[] ᜁ(int A_0, int A_1, float A_2)
		{
			switch (0)
			{
			default:
			{
				byte[] array;
				for (;;)
				{
					IL_0031:
					if (true)
					{
					}
					array = new byte[A_0 * 4];
					int num = 0;
					for (;;)
					{
						IL_0044:
						int num2 = 3;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_004F;
							case 1:
								return array;
							case 2:
							{
								if (num >= A_0)
								{
									num2 = 1;
									continue;
								}
								PdfRGBColor pdfRGBColor = this.ᜀ(num, A_2, PdfColorSpace.CMYK);
								int num3 = num * 4;
								array[num3] = (byte)(pdfRGBColor.C * (float)A_1);
								array[num3 + 1] = (byte)(pdfRGBColor.M * (float)A_1);
								array[num3 + 2] = (byte)(pdfRGBColor.Y * (float)A_1);
								array[num3 + 3] = (byte)(pdfRGBColor.K * (float)A_1);
								num++;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0044;
								default:
									if (false)
									{
									}
									num2 = 0;
									continue;
								}
								break;
							}
							case 3:
								goto IL_004F;
							}
							goto IL_0031;
							IL_004F:
							num2 = 2;
						}
					}
				}
				return array;
			}
			}
		}

		// Token: 0x0600731F RID: 29471 RVA: 0x005D4EE8 File Offset: 0x005D3EE8
		private byte[] ᜀ(int A_0, int A_1, float A_2)
		{
			switch (0)
			{
			default:
			{
				byte[] array;
				for (;;)
				{
					IL_0031:
					array = new byte[A_0 * 3];
					int num = 0;
					for (;;)
					{
						IL_003C:
						int num2 = 3;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								if (num >= A_0)
								{
									num2 = 2;
									continue;
								}
								PdfRGBColor pdfRGBColor = this.ᜀ(num, A_2, PdfColorSpace.RGB);
								int num3 = num * 3;
								array[num3] = pdfRGBColor.R;
								array[num3 + 1] = pdfRGBColor.G;
								array[num3 + 2] = pdfRGBColor.B;
								num++;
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
									num2 = 1;
									continue;
								}
								break;
							}
							case 1:
								goto IL_0047;
							case 2:
								return array;
							case 3:
								goto IL_0047;
							}
							goto IL_0031;
							IL_0047:
							num2 = 0;
						}
					}
				}
				return array;
			}
			}
		}

		// Token: 0x06007320 RID: 29472 RVA: 0x005D4FBC File Offset: 0x005D3FBC
		private PdfRGBColor ᜀ(int A_0, float A_1, PdfColorSpace A_2)
		{
			PdfRGBColor pdfRGBColor;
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
				switch (0)
				{
				default:
					for (;;)
					{
						float num = A_1 * (float)A_0;
						int num2;
						int num3;
						this.ᜀ(num, out num2, out num3);
						int num4 = 1;
						for (;;)
						{
							switch (num4)
							{
							case 0:
								return pdfRGBColor;
							case 1:
							{
								if (num2 == num3)
								{
									num4 = 3;
									continue;
								}
								float num5 = base.Positions[num2];
								float num6 = base.Positions[num3];
								PdfRGBColor pdfRGBColor2 = this.ᜀ[num2];
								PdfRGBColor pdfRGBColor3 = this.ᜀ[num3];
								double num7 = (double)((num - num5) / (num6 - num5));
								pdfRGBColor = PdfBlendBase.ᜀ(num7, pdfRGBColor2, pdfRGBColor3, A_2);
								num4 = 0;
								continue;
							}
							case 2:
								goto IL_00FD;
							case 3:
								pdfRGBColor = this.ᜀ[num2];
								num4 = 2;
								continue;
							}
							break;
						}
					}
					IL_00FD:
					break;
				}
				break;
			}
			return pdfRGBColor;
		}

		// Token: 0x06007321 RID: 29473 RVA: 0x005D50CC File Offset: 0x005D40CC
		private void ᜀ(float A_0, out int A_1, out int A_2)
		{
			switch (0)
			{
			default:
			{
				int num;
				for (;;)
				{
					float[] positions = base.Positions;
					A_1 = 0;
					A_2 = 0;
					num = 0;
					int num2 = 6;
					for (;;)
					{
						switch (num2)
						{
						case 0:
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
								if (num >= this.ᜀ.Length)
								{
									num2 = 7;
									continue;
								}
								float num3 = positions[num];
								num2 = 4;
								continue;
							}
							}
							break;
						case 1:
							goto IL_00B0;
						case 2:
							goto IL_0084;
						case 3:
							if (true)
							{
							}
							goto IL_00B2;
						case 4:
						{
							float num3;
							if (num3 == A_0)
							{
								num2 = 1;
								continue;
							}
							num2 = 5;
							continue;
						}
						case 5:
						{
							float num3;
							if (num3 > A_0)
							{
								num2 = 2;
								continue;
							}
							A_1 = num;
							A_2 = num;
							num++;
							num2 = 3;
							continue;
						}
						case 6:
							goto IL_00B2;
						case 7:
							return;
						}
						break;
						IL_00B2:
						num2 = 0;
					}
				}
				IL_0084:
				A_2 = num;
				return;
				IL_00B0:
				A_1 = (A_2 = num);
				return;
			}
			}
		}

		// Token: 0x06007322 RID: 29474 RVA: 0x005D51DC File Offset: 0x005D41DC
		private int ᜀ(PdfColorSpace A_0)
		{
			int num = 3;
			int num2;
			for (;;)
			{
				for (;;)
				{
					num2 = 0;
					int num3 = 3;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							num3 = 2;
							continue;
						case 1:
							goto IL_006D;
						case 2:
							goto IL_0087;
						case 3:
							if (true)
							{
							}
							switch (A_0)
							{
							case PdfColorSpace.RGB:
							case PdfColorSpace.CMYK:
								num2 = 255;
								num3 = 4;
								continue;
							case PdfColorSpace.GrayScale:
								num2 = 65535;
								num3 = 1;
								continue;
							default:
								num3 = 0;
								continue;
							}
							break;
						case 4:
							goto IL_007D;
						}
						break;
					}
				}
				IL_0087:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_009D;
				}
			}
			IL_006D:
			IL_007D:
			return num2;
			IL_009D:
			if (false)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("풀\ued82\uf684\uf286麗ﮊ\ue28cﶎ\ue590\uf692\uf194랖滛\uf49a\uf19c\uf09e펠莢횤\ud7a6좨좪좬閮醰", num) + A_0, PdfNamedAction.b("\ue280\uec82\ue984\ue886ﮈ\ud88aﶌ\uee8e\uf290\uf692", num));
		}

		// Token: 0x06007323 RID: 29475 RVA: 0x005D52BC File Offset: 0x005D42BC
		private float[] ᜀ(float[] A_0)
		{
			switch (0)
			{
			default:
			{
				float[] array;
				for (;;)
				{
					IL_0031:
					int num = A_0.Length;
					array = new float[num - 1];
					float num2 = A_0[0];
					int num3 = 1;
					for (;;)
					{
						IL_0044:
						if (true)
						{
						}
						int num4 = 1;
						for (;;)
						{
							switch (num4)
							{
							case 0:
								return array;
							case 1:
								goto IL_0057;
							case 2:
							{
								if (num3 >= num)
								{
									num4 = 0;
									continue;
								}
								float num5 = A_0[num3];
								array[num3 - 1] = num5 - num2;
								num2 = num5;
								num3++;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0044;
								default:
									if (false)
									{
									}
									num4 = 3;
									continue;
								}
								break;
							}
							case 3:
								goto IL_0057;
							}
							goto IL_0031;
							IL_0057:
							num4 = 2;
						}
					}
				}
				return array;
			}
			}
		}

		// Token: 0x04005EC8 RID: 24264
		private new PdfRGBColor[] ᜀ;

		// Token: 0x04005EC9 RID: 24265
		private string[] \u25D8\u008C\u00B0\u0087;

		// Token: 0x04005ECA RID: 24266
		private PdfBrush ᜁ;
	}
}
