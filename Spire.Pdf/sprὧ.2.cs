using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement;

// Token: 0x02000B6B RID: 2923
internal class sprὧ
{
	// Token: 0x06005C0C RID: 23564 RVA: 0x00499D70 File Offset: 0x00498D70
	internal static IComparer ᜁ(PageElementSortDimensionEnum A_0)
	{
		int num = 9;
		IComparer comparer;
		for (;;)
		{
			for (;;)
			{
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return comparer;
					case 1:
						num2 = 15;
						continue;
					case 2:
						goto IL_01B8;
					case 3:
						goto IL_0152;
					case 4:
						goto IL_00DC;
					case 5:
						goto IL_00FA;
					case 6:
						goto IL_01A5;
					case 7:
						goto IL_017C;
					case 8:
						switch (A_0)
						{
						case PageElementSortDimensionEnum.Default:
							comparer = new sprὧ.ᜈ();
							num2 = 9;
							continue;
						case PageElementSortDimensionEnum.Top:
							comparer = new sprὧ.ᜋ();
							if (true)
							{
							}
							num2 = 5;
							continue;
						case PageElementSortDimensionEnum.Bottom:
							comparer = new sprὧ.ᜐ();
							num2 = 3;
							continue;
						case PageElementSortDimensionEnum.Left:
							comparer = new sprὧ.ᜉ();
							num2 = 0;
							continue;
						case PageElementSortDimensionEnum.Right:
							comparer = new sprὧ.ᜌ();
							num2 = 7;
							continue;
						case PageElementSortDimensionEnum.Center:
							comparer = new sprὧ.ᜁ();
							num2 = 10;
							continue;
						case PageElementSortDimensionEnum.MassCenterX:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								comparer = new sprὧ.ᜂ();
								num2 = 4;
								continue;
							}
							break;
						case PageElementSortDimensionEnum.MassCenterY:
							comparer = new sprὧ.\u1713();
							num2 = 2;
							continue;
						case PageElementSortDimensionEnum.Height:
							comparer = new sprὧ.ᜑ();
							num2 = 14;
							continue;
						case PageElementSortDimensionEnum.Width:
							comparer = new sprὧ.ᜄ();
							num2 = 13;
							continue;
						case PageElementSortDimensionEnum.Area:
							comparer = new sprὧ.ᜊ();
							num2 = 12;
							continue;
						case PageElementSortDimensionEnum.AspectRatio:
							comparer = new sprὧ.ᜍ();
							num2 = 6;
							continue;
						case PageElementSortDimensionEnum.Compactness:
							comparer = new sprὧ.ᜃ();
							num2 = 11;
							continue;
						default:
							num2 = 1;
							continue;
						}
						break;
					case 9:
						goto IL_013C;
					case 10:
						return comparer;
					case 11:
						goto IL_0126;
					case 12:
						goto IL_0110;
					case 13:
						goto IL_01CB;
					case 14:
						goto IL_0192;
					case 15:
						goto IL_01D8;
					}
					break;
				}
			}
		}
		IL_00DC:
		IL_00FA:
		IL_0110:
		IL_0126:
		IL_013C:
		IL_0152:
		IL_017C:
		IL_0192:
		IL_01A5:
		IL_01B8:
		IL_01CB:
		return comparer;
		IL_01D8:
		throw new InvalidOperationException(PdfNamedAction.b("Ꞇ쪈\ue48a\ue08cﾎ\uf090\ue192\uf094\ue596릘\uf59a\uf29c\ueb9e膠쪢좤\ud7a6얨캪사쪮\udfb0잲킴펶鞸", num));
	}

	// Token: 0x06005C0D RID: 23565 RVA: 0x00499F84 File Offset: 0x00498F84
	internal static IComparer ᜀ(PageElementSortDimensionEnum A_0)
	{
		int num = 19;
		IComparer comparer;
		for (;;)
		{
			IL_0039:
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_014B:
				comparer = new sprὧ.ᜀ();
				num2 = 9;
				break;
			case 1:
				goto IL_0059;
			default:
				goto IL_0059;
			}
			for (;;)
			{
				IL_000B:
				switch (num2)
				{
				case 0:
					goto IL_0102;
				case 1:
					num2 = 8;
					continue;
				case 2:
					goto IL_00D9;
				case 3:
					goto IL_00C3;
				case 4:
					return comparer;
				case 5:
					switch (A_0)
					{
					case PageElementSortDimensionEnum.Bottom:
						comparer = new sprὧ.\u1712();
						num2 = 6;
						continue;
					case PageElementSortDimensionEnum.Left:
					case PageElementSortDimensionEnum.Center:
					case PageElementSortDimensionEnum.MassCenterX:
					case PageElementSortDimensionEnum.MassCenterY:
						goto IL_0124;
					case PageElementSortDimensionEnum.Right:
						comparer = new sprὧ.ᜇ();
						num2 = 2;
						continue;
					case PageElementSortDimensionEnum.Height:
						goto IL_014B;
					case PageElementSortDimensionEnum.Width:
						comparer = new sprὧ.ᜅ();
						num2 = 4;
						continue;
					case PageElementSortDimensionEnum.Area:
						comparer = new sprὧ.ᜎ();
						num2 = 7;
						continue;
					case PageElementSortDimensionEnum.AspectRatio:
						if (true)
						{
						}
						comparer = new sprὧ.ᜏ();
						num2 = 3;
						continue;
					case PageElementSortDimensionEnum.Compactness:
						comparer = new sprὧ.ᜆ();
						num2 = 0;
						continue;
					default:
						num2 = 1;
						continue;
					}
					break;
				case 6:
					goto IL_0122;
				case 7:
					goto IL_00EF;
				case 8:
					goto IL_010F;
				case 9:
					return comparer;
				}
				goto IL_0039;
			}
			IL_0059:
			if (false)
			{
			}
			num2 = 5;
			goto IL_000B;
		}
		IL_00C3:
		IL_00D9:
		IL_00EF:
		IL_0102:
		return comparer;
		IL_010F:
		goto IL_0124;
		IL_0122:
		return comparer;
		IL_0124:
		throw new InvalidOperationException(PdfNamedAction.b("놐솒\uf094\ue196ﲘ\ue99a\uee9c爵膠첢\ud7a4쎦첨\ud9aa趬첮\udeb0\udeb2어횶쮸\udeba쾼龾꿀곂뇄\ue7c6ꃈꛊ뷌ꏎ듐뻒냔맖귘뻚맜\uf1de", num));
	}

	// Token: 0x02000B6C RID: 2924
	private class ᜉ : IComparer
	{
		// Token: 0x06005C0F RID: 23567 RVA: 0x0049A104 File Offset: 0x00499104
		public int ᜀ(object A_0, object A_1)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				int num3;
				for (;;)
				{
					sprᠡ sprᠡ = A_0 as sprᠡ;
					sprᠡ sprᠡ2 = A_1 as sprᠡ;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_017D;
						case 1:
							if (!(sprᠡ.ᜇ() is sprṛ))
							{
								num2 = 12;
								continue;
							}
							goto IL_020F;
						case 2:
							if (!sprᠡ.ᜁ(sprᠡ, null))
							{
								num2 = 13;
								continue;
							}
							goto IL_0135;
						case 3:
							goto IL_020F;
						case 4:
							num3 = -1;
							num2 = 10;
							continue;
						case 5:
							return num3;
						case 6:
							return num3;
						case 7:
						{
							RectangleF rectangleF;
							if (rectangleF.Left < sprᠡ2.ᜇ().ᜆ().Left)
							{
								num2 = 4;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return num3;
							default:
								if (false)
								{
								}
								num3 = 1;
								num2 = 9;
								continue;
							}
							break;
						}
						case 8:
							if (sprᠡ.ᜁ(sprᠡ2, null))
							{
								num2 = 0;
								continue;
							}
							num2 = 1;
							continue;
						case 9:
							return num3;
						case 10:
							goto IL_0157;
						case 11:
							num3 = 0;
							num2 = 5;
							continue;
						case 12:
							num2 = 14;
							continue;
						case 13:
							num2 = 8;
							continue;
						case 14:
						{
							if (sprᠡ2.ᜇ() is sprṛ)
							{
								num2 = 3;
								continue;
							}
							if (true)
							{
							}
							RectangleF rectangleF2 = sprᠡ.ᜇ().ᜆ();
							num2 = 15;
							continue;
						}
						case 15:
						{
							RectangleF rectangleF2;
							if (spr\u2499.ᜀ(rectangleF2.Left, sprᠡ2.ᜇ().ᜆ().Left))
							{
								num2 = 11;
								continue;
							}
							RectangleF rectangleF = sprᠡ.ᜇ().ᜆ();
							num2 = 7;
							continue;
						}
						}
						break;
						IL_020F:
						num3 = 0;
						num2 = 6;
					}
				}
				IL_0135:
				throw new ArgumentException(PdfNamedAction.b("ꎂ욄\ue886ﲈ\ue78a\ue98c꾎ﾐﲒ\ue194랖\uea98\uf49a\uef9c\ueb9e辠", num));
				IL_0157:
				return num3;
				IL_017D:
				goto IL_0135;
			}
			}
		}
	}

	// Token: 0x02000B6D RID: 2925
	private class ᜌ : IComparer
	{
		// Token: 0x06005C11 RID: 23569 RVA: 0x0049A348 File Offset: 0x00499348
		public int ᜀ(object A_0, object A_1)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				int num2;
				for (;;)
				{
					sprᠡ sprᠡ = A_0 as sprᠡ;
					sprᠡ sprᠡ2 = A_1 as sprᠡ;
					int num3;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0148:
						num2 = 0;
						num3 = 7;
						break;
					default:
						if (false)
						{
						}
						num3 = 6;
						break;
					}
					for (;;)
					{
						switch (num3)
						{
						case 0:
						{
							RectangleF rectangleF;
							if (spr\u2499.ᜀ(rectangleF.Right, sprᠡ2.ᜇ().ᜆ().Right))
							{
								num3 = 15;
								continue;
							}
							RectangleF rectangleF2 = sprᠡ.ᜇ().ᜆ();
							num3 = 13;
							continue;
						}
						case 1:
							goto IL_019C;
						case 2:
							if (sprᠡ.ᜁ(sprᠡ2, null))
							{
								num3 = 1;
								continue;
							}
							num3 = 5;
							continue;
						case 3:
							return num2;
						case 4:
							num2 = -1;
							num3 = 14;
							continue;
						case 5:
							if (!(sprᠡ.ᜇ() is sprṛ))
							{
								num3 = 11;
								continue;
							}
							goto IL_020F;
						case 6:
							if (!sprᠡ.ᜁ(sprᠡ, null))
							{
								num3 = 8;
								continue;
							}
							goto IL_014A;
						case 7:
							return num2;
						case 8:
							num3 = 2;
							continue;
						case 9:
							return num2;
						case 10:
							goto IL_020F;
						case 11:
							num3 = 12;
							continue;
						case 12:
						{
							if (sprᠡ2.ᜇ() is sprṛ)
							{
								num3 = 10;
								continue;
							}
							RectangleF rectangleF = sprᠡ.ᜇ().ᜆ();
							num3 = 0;
							continue;
						}
						case 13:
						{
							if (true)
							{
							}
							RectangleF rectangleF2;
							if (rectangleF2.Right < sprᠡ2.ᜇ().ᜆ().Right)
							{
								num3 = 4;
								continue;
							}
							num2 = 1;
							num3 = 3;
							continue;
						}
						case 14:
							goto IL_0176;
						case 15:
							goto IL_0148;
						}
						break;
						IL_020F:
						num2 = 0;
						num3 = 9;
					}
				}
				IL_014A:
				throw new ArgumentException(PdfNamedAction.b("ꎂ욄\ue886ﲈ\ue78a\ue98c꾎ﾐﲒ\ue194랖\uea98\uf49a\uef9c\ueb9e辠", num));
				IL_0176:
				return num2;
				IL_019C:
				goto IL_014A;
			}
			}
		}
	}

	// Token: 0x02000B6E RID: 2926
	private class ᜇ : IComparer
	{
		// Token: 0x06005C13 RID: 23571 RVA: 0x0049A58C File Offset: 0x0049958C
		public int ᜀ(object A_0, object A_1)
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				int num3;
				for (;;)
				{
					sprᠡ sprᠡ = A_0 as sprᠡ;
					sprᠡ sprᠡ2 = A_1 as sprᠡ;
					int num2 = 7;
					for (;;)
					{
						RectangleF rectangleF;
						RectangleF rectangleF2;
						switch (num2)
						{
						case 0:
							if (!(sprᠡ.ᜇ() is sprṛ))
							{
								num2 = 11;
								continue;
							}
							goto IL_020C;
						case 1:
							return num3;
						case 2:
							goto IL_017D;
						case 3:
							return num3;
						case 4:
							goto IL_0157;
						case 5:
							num3 = 1;
							num2 = 4;
							continue;
						case 6:
							if (sprᠡ.ᜁ(sprᠡ2, null))
							{
								num2 = 2;
								continue;
							}
							num2 = 0;
							continue;
						case 7:
							if (!sprᠡ.ᜁ(sprᠡ, null))
							{
								num2 = 9;
								continue;
							}
							goto IL_0135;
						case 8:
							goto IL_00F8;
						case 9:
							num2 = 6;
							continue;
						case 10:
							return num3;
						case 11:
							num2 = 13;
							continue;
						case 12:
							num3 = 0;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00F8;
							default:
								if (false)
								{
								}
								num2 = 3;
								continue;
							}
							break;
						case 13:
							if (sprᠡ2.ᜇ() is sprṛ)
							{
								num2 = 15;
								continue;
							}
							if (true)
							{
							}
							rectangleF = sprᠡ.ᜇ().ᜆ();
							num2 = 8;
							continue;
						case 14:
							if (rectangleF2.Right < sprᠡ2.ᜇ().ᜆ().Right)
							{
								num2 = 5;
								continue;
							}
							num3 = -1;
							num2 = 1;
							continue;
						case 15:
							goto IL_020C;
						}
						break;
						IL_00F8:
						if (spr\u2499.ᜀ(rectangleF.Right, sprᠡ2.ᜇ().ᜆ().Right))
						{
							num2 = 12;
							continue;
						}
						rectangleF2 = sprᠡ.ᜇ().ᜆ();
						num2 = 14;
						continue;
						IL_020C:
						num3 = 0;
						num2 = 10;
					}
				}
				IL_0135:
				throw new ArgumentException(PdfNamedAction.b("권첎ﺐ\ue692璉\uf396릘\uf59a\uf29c\ueb9e膠킢쪤햦\udda8讪ﶬ쎮킰\uddb2킴\ue7b6횸튺펼쮾꓀뇂蛄\ua8c6ꗈꟊ\ua8cc곎ꗐ뫒뫔맖\uf7d8", num));
				IL_0157:
				return num3;
				IL_017D:
				goto IL_0135;
			}
			}
		}
	}

	// Token: 0x02000B6F RID: 2927
	private class ᜁ : IComparer
	{
		// Token: 0x06005C15 RID: 23573 RVA: 0x0049A7CC File Offset: 0x004997CC
		public int ᜀ(object A_0, object A_1)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				int num3;
				for (;;)
				{
					sprᠡ sprᠡ = A_0 as sprᠡ;
					sprᠡ sprᠡ2 = A_1 as sprᠡ;
					int num2 = 8;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_020C;
						case 1:
							return num3;
						case 2:
							if (!(sprᠡ.ᜇ() is sprṛ))
							{
								num2 = 3;
								continue;
							}
							goto IL_020C;
						case 3:
							num2 = 13;
							continue;
						case 4:
							return num3;
						case 5:
							num3 = 0;
							num2 = 1;
							continue;
						case 6:
							if (sprᠡ.ᜁ(sprᠡ2, null))
							{
								num2 = 9;
								continue;
							}
							num2 = 2;
							continue;
						case 7:
							num3 = -1;
							num2 = 11;
							continue;
						case 8:
							if (!sprᠡ.ᜁ(sprᠡ, null))
							{
								num2 = 12;
								continue;
							}
							goto IL_0147;
						case 9:
							goto IL_0199;
						case 10:
							return num3;
						case 11:
							goto IL_0169;
						case 12:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return num3;
							default:
								if (false)
								{
								}
								num2 = 6;
								continue;
							}
							break;
						case 13:
						{
							if (sprᠡ2.ᜇ() is sprṛ)
							{
								num2 = 0;
								continue;
							}
							PointF pointF = sprᠡ.ᜇ().ᜧ();
							num2 = 15;
							continue;
						}
						case 14:
						{
							if (true)
							{
							}
							PointF pointF2;
							if (pointF2.X < sprᠡ2.ᜇ().ᜧ().X)
							{
								num2 = 7;
								continue;
							}
							num3 = 1;
							num2 = 4;
							continue;
						}
						case 15:
						{
							PointF pointF;
							if (spr\u2499.ᜀ(pointF.X, sprᠡ2.ᜇ().ᜧ().X))
							{
								num2 = 5;
								continue;
							}
							PointF pointF2 = sprᠡ.ᜇ().ᜧ();
							num2 = 14;
							continue;
						}
						}
						break;
						IL_020C:
						num3 = 0;
						num2 = 10;
					}
				}
				IL_0147:
				throw new ArgumentException(PdfNamedAction.b("놐킒杖\ue296\uf598ﾚ붜\uf19e캠힢薤풦욨\ud9aa\ud9ac膮", num));
				IL_0169:
				return num3;
				IL_0199:
				goto IL_0147;
			}
			}
		}
	}

	// Token: 0x02000B70 RID: 2928
	private class ᜋ : IComparer
	{
		// Token: 0x06005C17 RID: 23575 RVA: 0x0049AA0C File Offset: 0x00499A0C
		public int ᜀ(object A_0, object A_1)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				int num3;
				for (;;)
				{
					sprᠡ sprᠡ = A_0 as sprᠡ;
					sprᠡ sprᠡ2 = A_1 as sprᠡ;
					int num2 = 15;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (!(sprᠡ.ᜇ() is sprṛ))
							{
								num2 = 10;
								continue;
							}
							goto IL_020F;
						case 1:
							goto IL_016C;
						case 2:
							if (sprᠡ.ᜁ(sprᠡ2, null))
							{
								num2 = 5;
								continue;
							}
							num2 = 0;
							continue;
						case 3:
						{
							RectangleF rectangleF;
							if (rectangleF.Top < sprᠡ2.ᜇ().ᜆ().Top)
							{
								num2 = 12;
								continue;
							}
							num3 = 1;
							num2 = 8;
							continue;
						}
						case 4:
						{
							RectangleF rectangleF2;
							if (!spr\u2499.ᜀ(rectangleF2.Top, sprᠡ2.ᜇ().ᜆ().Top))
							{
								RectangleF rectangleF = sprᠡ.ᜇ().ᜆ();
								num2 = 3;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0083;
							default:
								if (false)
								{
								}
								num2 = 14;
								continue;
							}
							break;
						}
						case 5:
							goto IL_0192;
						case 6:
							goto IL_020F;
						case 7:
							return num3;
						case 8:
							return num3;
						case 9:
							return num3;
						case 10:
							num2 = 13;
							continue;
						case 11:
							num2 = 2;
							continue;
						case 12:
							num3 = -1;
							num2 = 1;
							continue;
						case 13:
						{
							if (sprᠡ2.ᜇ() is sprṛ)
							{
								num2 = 6;
								continue;
							}
							if (true)
							{
							}
							RectangleF rectangleF2 = sprᠡ.ᜇ().ᜆ();
							num2 = 4;
							continue;
						}
						case 14:
							num3 = 0;
							num2 = 7;
							continue;
						case 15:
							if (!sprᠡ.ᜁ(sprᠡ, null))
							{
								goto IL_0083;
							}
							goto IL_014A;
						}
						break;
						IL_0083:
						num2 = 11;
						continue;
						IL_020F:
						num3 = 0;
						num2 = 9;
					}
				}
				IL_014A:
				throw new ArgumentException(PdfNamedAction.b("ꪉ쾋\ue18d\ue58fﺑ\uf093뚕\uf697\uf599\ue89b뺝펟춡횣튥蚧", num));
				IL_016C:
				return num3;
				IL_0192:
				goto IL_014A;
			}
			}
		}
	}

	// Token: 0x02000B71 RID: 2929
	private class ᜐ : IComparer
	{
		// Token: 0x06005C19 RID: 23577 RVA: 0x0049AC50 File Offset: 0x00499C50
		public int ᜀ(object A_0, object A_1)
		{
			int num = 11;
			int num3;
			for (;;)
			{
				IL_0009:
				switch (0)
				{
				default:
					for (;;)
					{
						sprᠡ sprᠡ = A_0 as sprᠡ;
						sprᠡ sprᠡ2 = A_1 as sprᠡ;
						int num2 = 5;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								num2 = 7;
								continue;
							case 1:
								return num3;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0009;
								default:
									if (false)
									{
									}
									goto IL_0212;
								}
								break;
							case 3:
							{
								RectangleF rectangleF;
								if (spr\u2499.ᜀ(rectangleF.Bottom, sprᠡ2.ᜇ().ᜆ().Bottom))
								{
									num2 = 11;
									continue;
								}
								RectangleF rectangleF2 = sprᠡ.ᜇ().ᜆ();
								num2 = 4;
								continue;
							}
							case 4:
							{
								RectangleF rectangleF2;
								if (rectangleF2.Bottom < sprᠡ2.ᜇ().ᜆ().Bottom)
								{
									num2 = 8;
									continue;
								}
								num3 = 1;
								num2 = 15;
								continue;
							}
							case 5:
								if (!sprᠡ.ᜁ(sprᠡ, null))
								{
									num2 = 0;
									continue;
								}
								goto IL_012B;
							case 6:
								goto IL_0176;
							case 7:
								if (sprᠡ.ᜁ(sprᠡ2, null))
								{
									num2 = 6;
									continue;
								}
								num2 = 9;
								continue;
							case 8:
								num3 = -1;
								num2 = 14;
								continue;
							case 9:
								if (!(sprᠡ.ᜇ() is sprṛ))
								{
									num2 = 13;
									continue;
								}
								goto IL_0212;
							case 10:
							{
								if (sprᠡ2.ᜇ() is sprṛ)
								{
									num2 = 2;
									continue;
								}
								if (true)
								{
								}
								RectangleF rectangleF = sprᠡ.ᜇ().ᜆ();
								num2 = 3;
								continue;
							}
							case 11:
								num3 = 0;
								num2 = 1;
								continue;
							case 12:
								return num3;
							case 13:
								num2 = 10;
								continue;
							case 14:
								goto IL_014D;
							case 15:
								return num3;
							}
							break;
							IL_0212:
							num3 = 0;
							num2 = 12;
						}
					}
					break;
				}
			}
			IL_012B:
			throw new ArgumentException(PdfNamedAction.b("ꦈ좊\ue28c搜\ufd90\uf792떔練\uf698\uef9a붜\uec9e캠톢톤覦", num));
			IL_014D:
			return num3;
			IL_0176:
			goto IL_012B;
		}
	}

	// Token: 0x02000B72 RID: 2930
	private class \u1712 : IComparer
	{
		// Token: 0x06005C1B RID: 23579 RVA: 0x0049AE94 File Offset: 0x00499E94
		public int ᜀ(object A_0, object A_1)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				int num3;
				for (;;)
				{
					sprᠡ sprᠡ = A_0 as sprᠡ;
					sprᠡ sprᠡ2 = A_1 as sprᠡ;
					int num2 = 10;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (sprᠡ.ᜁ(sprᠡ2, null))
							{
								num2 = 3;
								continue;
							}
							num2 = 6;
							continue;
						case 1:
							num3 = 0;
							num2 = 5;
							continue;
						case 2:
							goto IL_020C;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01AB;
							default:
								goto IL_0193;
							}
							break;
						case 4:
						{
							RectangleF rectangleF;
							if (spr\u2499.ᜀ(rectangleF.Bottom, sprᠡ2.ᜇ().ᜆ().Bottom))
							{
								num2 = 1;
								continue;
							}
							RectangleF rectangleF2 = sprᠡ.ᜇ().ᜆ();
							num2 = 8;
							continue;
						}
						case 5:
							return num3;
						case 6:
							if (!(sprᠡ.ᜇ() is sprṛ))
							{
								num2 = 7;
								continue;
							}
							goto IL_020C;
						case 7:
							num2 = 14;
							continue;
						case 8:
						{
							RectangleF rectangleF2;
							if (rectangleF2.Bottom < sprᠡ2.ᜇ().ᜆ().Bottom)
							{
								num2 = 9;
								continue;
							}
							goto IL_01AB;
						}
						case 9:
							num3 = 1;
							num2 = 13;
							continue;
						case 10:
							if (!sprᠡ.ᜁ(sprᠡ, null))
							{
								num2 = 12;
								continue;
							}
							goto IL_0135;
						case 11:
							return num3;
						case 12:
							num2 = 0;
							continue;
						case 13:
							goto IL_0157;
						case 14:
						{
							if (sprᠡ2.ᜇ() is sprṛ)
							{
								num2 = 2;
								continue;
							}
							if (true)
							{
							}
							RectangleF rectangleF = sprᠡ.ᜇ().ᜆ();
							num2 = 4;
							continue;
						}
						case 15:
							return num3;
						}
						break;
						IL_01AB:
						num3 = -1;
						num2 = 11;
						continue;
						IL_020C:
						num3 = 0;
						num2 = 15;
					}
				}
				IL_0135:
				throw new ArgumentException(PdfNamedAction.b("겋춍ﾏ\ue791\uf893\uf295뢗\uf499\uf39b\uea9d肟톡쮣풥\udca7蒩", num));
				IL_0157:
				return num3;
				IL_0193:
				if (false)
				{
				}
				goto IL_0135;
			}
			}
		}
	}

	// Token: 0x02000B73 RID: 2931
	private class ᜂ : IComparer
	{
		// Token: 0x06005C1D RID: 23581 RVA: 0x0049B0D4 File Offset: 0x0049A0D4
		public int ᜀ(object A_0, object A_1)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				int num3;
				for (;;)
				{
					sprᠡ sprᠡ = A_0 as sprᠡ;
					sprᠡ sprᠡ2 = A_1 as sprᠡ;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num3 = -1;
							num2 = 12;
							continue;
						case 1:
							goto IL_0212;
						case 2:
							if (!sprᠡ.ᜁ(sprᠡ, null))
							{
								num2 = 7;
								continue;
							}
							goto IL_012B;
						case 3:
							num2 = 13;
							continue;
						case 4:
						{
							PointF pointF;
							if (pointF.X < sprᠡ2.ᜇ().ᜑ().X)
							{
								num2 = 0;
								continue;
							}
							num3 = 1;
							num2 = 9;
							continue;
						}
						case 5:
						{
							PointF pointF2;
							if (spr\u2499.ᜀ(pointF2.X, sprᠡ2.ᜇ().ᜑ().X))
							{
								num2 = 15;
								continue;
							}
							PointF pointF = sprᠡ.ᜇ().ᜑ();
							num2 = 4;
							continue;
						}
						case 6:
							if (sprᠡ.ᜁ(sprᠡ2, null))
							{
								num2 = 11;
								continue;
							}
							num2 = 10;
							continue;
						case 7:
							num2 = 6;
							continue;
						case 8:
							return num3;
						case 9:
							return num3;
						case 10:
							if (sprᠡ.ᜇ() is sprṛ)
							{
								goto IL_0212;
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
								num2 = 3;
								continue;
							}
							break;
						case 11:
							goto IL_0173;
						case 12:
							goto IL_014D;
						case 13:
						{
							if (sprᠡ2.ᜇ() is sprṛ)
							{
								num2 = 1;
								continue;
							}
							if (true)
							{
							}
							PointF pointF2 = sprᠡ.ᜇ().ᜑ();
							num2 = 5;
							continue;
						}
						case 14:
							return num3;
						case 15:
							num3 = 0;
							num2 = 14;
							continue;
						}
						break;
						IL_0212:
						num3 = 0;
						num2 = 8;
					}
				}
				IL_012B:
				throw new ArgumentException(PdfNamedAction.b("ꮊ캌\ue08e\ue490ﾒ\uf194랖\uf798\uf49a\ue99c뾞튠첢\ud7a4펦螨", num));
				IL_014D:
				return num3;
				IL_0173:
				goto IL_012B;
			}
			}
		}
	}

	// Token: 0x02000B74 RID: 2932
	private class \u1713 : IComparer
	{
		// Token: 0x06005C1F RID: 23583 RVA: 0x0049B318 File Offset: 0x0049A318
		public int ᜀ(object A_0, object A_1)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				int num3;
				for (;;)
				{
					IL_0060:
					sprᠡ sprᠡ = A_0 as sprᠡ;
					sprᠡ sprᠡ2 = A_1 as sprᠡ;
					for (;;)
					{
						IL_006E:
						int num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								num3 = 0;
								num2 = 10;
								continue;
							case 1:
								if (!sprᠡ.ᜁ(sprᠡ, null))
								{
									num2 = 9;
									continue;
								}
								goto IL_012B;
							case 2:
								return num3;
							case 3:
							{
								if (sprᠡ2.ᜇ() is sprṛ)
								{
									num2 = 4;
									continue;
								}
								if (true)
								{
								}
								PointF pointF = sprᠡ.ᜇ().ᜑ();
								num2 = 5;
								continue;
							}
							case 4:
								goto IL_020F;
							case 5:
							{
								PointF pointF;
								if (spr\u2499.ᜀ(pointF.Y, sprᠡ2.ᜇ().ᜑ().Y))
								{
									num2 = 0;
									continue;
								}
								PointF pointF2 = sprᠡ.ᜇ().ᜑ();
								num2 = 14;
								continue;
							}
							case 6:
								num2 = 3;
								continue;
							case 7:
								num3 = -1;
								num2 = 12;
								continue;
							case 8:
								return num3;
							case 9:
								num2 = 11;
								continue;
							case 10:
								return num3;
							case 11:
								if (sprᠡ.ᜁ(sprᠡ2, null))
								{
									num2 = 13;
									continue;
								}
								num2 = 15;
								continue;
							case 12:
								goto IL_014D;
							case 13:
								goto IL_017D;
							case 14:
							{
								PointF pointF2;
								if (pointF2.Y < sprᠡ2.ᜇ().ᜑ().Y)
								{
									num2 = 7;
									continue;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_006E;
								default:
									if (false)
									{
									}
									num3 = 1;
									num2 = 8;
									continue;
								}
								break;
							}
							case 15:
								if (!(sprᠡ.ᜇ() is sprṛ))
								{
									num2 = 6;
									continue;
								}
								goto IL_020F;
							}
							goto IL_0060;
							IL_020F:
							num3 = 0;
							num2 = 2;
						}
					}
				}
				IL_012B:
				throw new ArgumentException(PdfNamedAction.b("ꁿ솁\ueb83\uf385\ue487\uee89겋\ue08dﾏ\ue691뒓\ue595\uf797\ue899\ue89b낝", num));
				IL_014D:
				return num3;
				IL_017D:
				goto IL_012B;
			}
			}
		}
	}

	// Token: 0x02000B75 RID: 2933
	private class ᜊ : IComparer
	{
		// Token: 0x06005C21 RID: 23585 RVA: 0x0049B55C File Offset: 0x0049A55C
		public int ᜀ(object A_0, object A_1)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num3;
				for (;;)
				{
					sprᠡ sprᠡ = A_0 as sprᠡ;
					sprᠡ sprᠡ2 = A_1 as sprᠡ;
					int num2 = 13;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (sprᠡ.ᜁ(sprᠡ2, null))
							{
								num2 = 12;
								continue;
							}
							num2 = 9;
							continue;
						case 1:
							goto IL_021B;
						case 2:
							return num3;
						case 3:
						{
							if (sprᠡ2.ᜇ() is sprṛ)
							{
								num2 = 1;
								continue;
							}
							if (true)
							{
							}
							float num4 = sprᠡ.ᜇ().ᜆ().Width * sprᠡ.ᜇ().ᜆ().Height;
							float num5 = sprᠡ2.ᜇ().ᜆ().Width * sprᠡ2.ᜇ().ᜆ().Height;
							num2 = 8;
							continue;
						}
						case 4:
							goto IL_0178;
						case 5:
							num2 = 3;
							continue;
						case 6:
						{
							float num4;
							float num5;
							if (num4 < num5)
							{
								num2 = 7;
								continue;
							}
							num3 = 1;
							num2 = 10;
							continue;
						}
						case 7:
							num3 = -1;
							num2 = 4;
							continue;
						case 8:
						{
							float num4;
							float num5;
							if (!spr\u2499.ᜀ(num4, num5))
							{
								num2 = 6;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01A0;
							default:
								if (false)
								{
								}
								num2 = 11;
								continue;
							}
							break;
						}
						case 9:
							if (!(sprᠡ.ᜇ() is sprṛ))
							{
								num2 = 5;
								continue;
							}
							goto IL_021B;
						case 10:
							return num3;
						case 11:
							goto IL_01A0;
						case 12:
							goto IL_019E;
						case 13:
							if (!sprᠡ.ᜁ(sprᠡ, null))
							{
								num2 = 15;
								continue;
							}
							goto IL_0156;
						case 14:
							return num3;
						case 15:
							num2 = 0;
							continue;
						}
						break;
						IL_01A0:
						num3 = 0;
						num2 = 14;
						continue;
						IL_021B:
						num3 = 0;
						num2 = 2;
					}
				}
				IL_0156:
				throw new ArgumentException(PdfNamedAction.b("ꚅ쮇\ue589曆\ue28d\uf48f늑望秊\uec97몙\uef9b\uf19d튟횡誣", num));
				IL_0178:
				return num3;
				IL_019E:
				goto IL_0156;
			}
			}
		}
	}

	// Token: 0x02000B76 RID: 2934
	private class ᜎ : IComparer
	{
		// Token: 0x06005C23 RID: 23587 RVA: 0x0049B7AC File Offset: 0x0049A7AC
		public int ᜀ(object A_0, object A_1)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				int num3;
				for (;;)
				{
					sprᠡ sprᠡ = A_0 as sprᠡ;
					sprᠡ sprᠡ2 = A_1 as sprᠡ;
					int num2 = 7;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return num3;
						case 1:
							goto IL_0219;
						case 2:
							goto IL_021B;
						case 3:
							num3 = 1;
							num2 = 5;
							continue;
						case 4:
						{
							if (sprᠡ2.ᜇ() is sprṛ)
							{
								num2 = 2;
								continue;
							}
							if (true)
							{
							}
							float num4 = sprᠡ.ᜇ().ᜆ().Width * sprᠡ.ᜇ().ᜆ().Height;
							float num5 = sprᠡ2.ᜇ().ᜆ().Width * sprᠡ2.ᜇ().ᜆ().Height;
							num2 = 6;
							continue;
						}
						case 5:
							goto IL_015C;
						case 6:
						{
							float num4;
							float num5;
							if (spr\u2499.ᜀ(num4, num5))
							{
								num2 = 13;
								continue;
							}
							num2 = 9;
							continue;
						}
						case 7:
							if (!sprᠡ.ᜁ(sprᠡ, null))
							{
								num2 = 10;
								continue;
							}
							goto IL_013A;
						case 8:
							return num3;
						case 9:
						{
							float num4;
							float num5;
							if (num4 < num5)
							{
								num2 = 3;
								continue;
							}
							num3 = -1;
							num2 = 15;
							continue;
						}
						case 10:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0219;
							default:
								if (false)
								{
								}
								num2 = 14;
								continue;
							}
							break;
						case 11:
							goto IL_01A8;
						case 12:
							if (!(sprᠡ.ᜇ() is sprṛ))
							{
								num2 = 1;
								continue;
							}
							goto IL_021B;
						case 13:
							num3 = 0;
							num2 = 0;
							continue;
						case 14:
							if (sprᠡ.ᜁ(sprᠡ2, null))
							{
								num2 = 11;
								continue;
							}
							num2 = 12;
							continue;
						case 15:
							return num3;
						}
						break;
						IL_0219:
						num2 = 4;
						continue;
						IL_021B:
						num3 = 0;
						num2 = 8;
					}
				}
				IL_013A:
				throw new ArgumentException(PdfNamedAction.b("ꊁ잃\ue985ﶇ\ue689\ue88b꺍ﺏ\ufd91\ue093뚕\ueb97\uf599\uee9b\uea9d躟", num));
				IL_015C:
				return num3;
				IL_01A8:
				goto IL_013A;
			}
			}
		}
	}

	// Token: 0x02000B77 RID: 2935
	private class ᜑ : IComparer
	{
		// Token: 0x06005C25 RID: 23589 RVA: 0x0049B9FC File Offset: 0x0049A9FC
		public int ᜀ(object A_0, object A_1)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				int num3;
				for (;;)
				{
					sprᠡ sprᠡ = A_0 as sprᠡ;
					sprᠡ sprᠡ2 = A_1 as sprᠡ;
					int num2 = 9;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0173;
						case 1:
							if (sprᠡ.ᜁ(sprᠡ2, null))
							{
								num2 = 0;
								continue;
							}
							num2 = 6;
							continue;
						case 2:
							return num3;
						case 3:
							return num3;
						case 4:
						{
							if (sprᠡ2.ᜇ() is sprṛ)
							{
								num2 = 12;
								continue;
							}
							if (true)
							{
							}
							RectangleF rectangleF = sprᠡ.ᜇ().ᜆ();
							num2 = 8;
							continue;
						}
						case 5:
							num2 = 4;
							continue;
						case 6:
							if (!(sprᠡ.ᜇ() is sprṛ))
							{
								num2 = 5;
								continue;
							}
							goto IL_0205;
						case 7:
						{
							RectangleF rectangleF2;
							if (rectangleF2.Height < sprᠡ2.ᜇ().ᜆ().Height)
							{
								num2 = 13;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return num3;
							default:
								if (false)
								{
								}
								num3 = 1;
								num2 = 11;
								continue;
							}
							break;
						}
						case 8:
						{
							RectangleF rectangleF;
							if (spr\u2499.ᜀ(rectangleF.Height, sprᠡ2.ᜇ().ᜆ().Height))
							{
								num2 = 10;
								continue;
							}
							RectangleF rectangleF2 = sprᠡ.ᜇ().ᜆ();
							num2 = 7;
							continue;
						}
						case 9:
							if (!sprᠡ.ᜁ(sprᠡ, null))
							{
								num2 = 15;
								continue;
							}
							goto IL_012B;
						case 10:
							num3 = 0;
							num2 = 3;
							continue;
						case 11:
							return num3;
						case 12:
							goto IL_0205;
						case 13:
							num3 = -1;
							num2 = 14;
							continue;
						case 14:
							goto IL_014D;
						case 15:
							num2 = 1;
							continue;
						}
						break;
						IL_0205:
						num3 = 0;
						num2 = 2;
					}
				}
				IL_012B:
				throw new ArgumentException(PdfNamedAction.b("ꮊ캌\ue08e\ue490ﾒ\uf194랖\uf798\uf49a\ue99c뾞튠첢\ud7a4펦螨", num));
				IL_014D:
				return num3;
				IL_0173:
				goto IL_012B;
			}
			}
		}
	}

	// Token: 0x02000B78 RID: 2936
	private class ᜀ : IComparer
	{
		// Token: 0x06005C27 RID: 23591 RVA: 0x0049BC40 File Offset: 0x0049AC40
		public int ᜀ(object A_0, object A_1)
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				int num3;
				for (;;)
				{
					sprᠡ sprᠡ = A_0 as sprᠡ;
					sprᠡ sprᠡ2 = A_1 as sprᠡ;
					int num2 = 6;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0212;
						case 1:
							goto IL_014D;
						case 2:
							if (!(sprᠡ.ᜇ() is sprṛ))
							{
								num2 = 9;
								continue;
							}
							goto IL_0212;
						case 3:
						{
							RectangleF rectangleF;
							if (spr\u2499.ᜀ(rectangleF.Height, sprᠡ2.ᜇ().ᜆ().Height))
							{
								num2 = 11;
								continue;
							}
							RectangleF rectangleF2 = sprᠡ.ᜇ().ᜆ();
							num2 = 10;
							continue;
						}
						case 4:
							return num3;
						case 5:
							return num3;
						case 6:
							goto IL_0077;
						case 7:
							goto IL_0173;
						case 8:
							num3 = 1;
							num2 = 1;
							continue;
						case 9:
							num2 = 12;
							continue;
						case 10:
						{
							RectangleF rectangleF2;
							if (rectangleF2.Height < sprᠡ2.ᜇ().ᜆ().Height)
							{
								num2 = 8;
								continue;
							}
							num3 = -1;
							num2 = 4;
							continue;
						}
						case 11:
							num3 = 0;
							num2 = 14;
							continue;
						case 12:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0077;
							default:
							{
								if (false)
								{
								}
								if (sprᠡ2.ᜇ() is sprṛ)
								{
									num2 = 0;
									continue;
								}
								if (true)
								{
								}
								RectangleF rectangleF = sprᠡ.ᜇ().ᜆ();
								num2 = 3;
								continue;
							}
							}
							break;
						case 13:
							if (sprᠡ.ᜁ(sprᠡ2, null))
							{
								num2 = 7;
								continue;
							}
							num2 = 2;
							continue;
						case 14:
							return num3;
						case 15:
							num2 = 13;
							continue;
						}
						break;
						IL_0077:
						if (!sprᠡ.ᜁ(sprᠡ, null))
						{
							num2 = 15;
							continue;
						}
						goto IL_012B;
						IL_0212:
						num3 = 0;
						num2 = 5;
					}
				}
				IL_012B:
				throw new ArgumentException(PdfNamedAction.b("꾎튐ﲒ\ue094ﮖﶘ뮚\uf39c\uf09e햠莢횤좦\udba8\udfaa莬", num));
				IL_014D:
				return num3;
				IL_0173:
				goto IL_012B;
			}
			}
		}
	}

	// Token: 0x02000B79 RID: 2937
	private class ᜄ : IComparer
	{
		// Token: 0x06005C29 RID: 23593 RVA: 0x0049BE84 File Offset: 0x0049AE84
		public int ᜀ(object A_0, object A_1)
		{
			int num = 16;
			switch (0)
			{
			default:
			{
				int num3;
				for (;;)
				{
					sprᠡ sprᠡ = A_0 as sprᠡ;
					sprᠡ sprᠡ2 = A_1 as sprᠡ;
					int num2 = 11;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return num3;
						case 1:
							if (!(sprᠡ.ᜇ() is sprṛ))
							{
								num2 = 7;
								continue;
							}
							goto IL_0202;
						case 2:
						{
							if (sprᠡ2.ᜇ() is sprṛ)
							{
								num2 = 9;
								continue;
							}
							if (true)
							{
							}
							RectangleF rectangleF = sprᠡ.ᜇ().ᜆ();
							num2 = 14;
							continue;
						}
						case 3:
							num3 = 0;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01B1;
							default:
								if (false)
								{
								}
								num2 = 8;
								continue;
							}
							break;
						case 4:
							num3 = -1;
							num2 = 15;
							continue;
						case 5:
							num2 = 6;
							continue;
						case 6:
							if (sprᠡ.ᜁ(sprᠡ2, null))
							{
								num2 = 13;
								continue;
							}
							num2 = 1;
							continue;
						case 7:
							goto IL_01B1;
						case 8:
							return num3;
						case 9:
							goto IL_0202;
						case 10:
							return num3;
						case 11:
							if (!sprᠡ.ᜁ(sprᠡ, null))
							{
								num2 = 5;
								continue;
							}
							goto IL_012B;
						case 12:
						{
							RectangleF rectangleF2;
							if (rectangleF2.Width < sprᠡ2.ᜇ().ᜆ().Width)
							{
								num2 = 4;
								continue;
							}
							num3 = 1;
							num2 = 0;
							continue;
						}
						case 13:
							goto IL_0173;
						case 14:
						{
							RectangleF rectangleF;
							if (spr\u2499.ᜀ(rectangleF.Width, sprᠡ2.ᜇ().ᜆ().Width))
							{
								num2 = 3;
								continue;
							}
							RectangleF rectangleF2 = sprᠡ.ᜇ().ᜆ();
							num2 = 12;
							continue;
						}
						case 15:
							goto IL_014D;
						}
						break;
						IL_01B1:
						num2 = 2;
						continue;
						IL_0202:
						num3 = 0;
						num2 = 10;
					}
				}
				IL_012B:
				throw new ArgumentException(PdfNamedAction.b("꺍펏\ufd91\ue193歹ﲗ몙\uf29b\uf19d풟芡힣즥\udaa7\udea9芫", num));
				IL_014D:
				return num3;
				IL_0173:
				goto IL_012B;
			}
			}
		}
	}

	// Token: 0x02000B7A RID: 2938
	private class ᜅ : IComparer
	{
		// Token: 0x06005C2B RID: 23595 RVA: 0x0049C0C4 File Offset: 0x0049B0C4
		public int ᜀ(object A_0, object A_1)
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				int num3;
				for (;;)
				{
					sprᠡ sprᠡ = A_0 as sprᠡ;
					sprᠡ sprᠡ2 = A_1 as sprᠡ;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0154;
					default:
					{
						if (false)
						{
						}
						int num2 = 6;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								return num3;
							case 1:
								goto IL_019C;
							case 2:
								if (sprᠡ.ᜁ(sprᠡ2, null))
								{
									num2 = 1;
									continue;
								}
								num2 = 9;
								continue;
							case 3:
							{
								RectangleF rectangleF;
								if (spr\u2499.ᜀ(rectangleF.Width, sprᠡ2.ᜇ().ᜆ().Width))
								{
									num2 = 15;
									continue;
								}
								RectangleF rectangleF2 = sprᠡ.ᜇ().ᜆ();
								num2 = 7;
								continue;
							}
							case 4:
								return num3;
							case 5:
								goto IL_0176;
							case 6:
								if (!sprᠡ.ᜁ(sprᠡ, null))
								{
									num2 = 10;
									continue;
								}
								goto IL_0154;
							case 7:
							{
								if (true)
								{
								}
								RectangleF rectangleF2;
								if (rectangleF2.Width < sprᠡ2.ᜇ().ᜆ().Width)
								{
									num2 = 12;
									continue;
								}
								num3 = -1;
								num2 = 0;
								continue;
							}
							case 8:
								goto IL_020F;
							case 9:
								if (!(sprᠡ.ᜇ() is sprṛ))
								{
									num2 = 14;
									continue;
								}
								goto IL_020F;
							case 10:
								num2 = 2;
								continue;
							case 11:
								return num3;
							case 12:
								num3 = 1;
								num2 = 5;
								continue;
							case 13:
							{
								if (sprᠡ2.ᜇ() is sprṛ)
								{
									num2 = 8;
									continue;
								}
								RectangleF rectangleF = sprᠡ.ᜇ().ᜆ();
								num2 = 3;
								continue;
							}
							case 14:
								num2 = 13;
								continue;
							case 15:
								num3 = 0;
								num2 = 11;
								continue;
							}
							break;
							IL_020F:
							num3 = 0;
							num2 = 4;
						}
						break;
					}
					}
				}
				IL_0154:
				throw new ArgumentException(PdfNamedAction.b("권첎ﺐ\ue692璉\uf396릘\uf59a\uf29c\ueb9e膠킢쪤햦\udda8薪", num));
				IL_0176:
				return num3;
				IL_019C:
				goto IL_0154;
			}
			}
		}
	}

	// Token: 0x02000B7B RID: 2939
	private class ᜍ : IComparer
	{
		// Token: 0x06005C2D RID: 23597 RVA: 0x0049C308 File Offset: 0x0049B308
		public int ᜀ(object A_0, object A_1)
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				int num3;
				for (;;)
				{
					sprᠡ sprᠡ = A_0 as sprᠡ;
					sprᠡ sprᠡ2 = A_1 as sprᠡ;
					int num2 = 12;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (!(sprᠡ.ᜇ() is sprṛ))
							{
								num2 = 15;
								continue;
							}
							goto IL_02B7;
						case 1:
							goto IL_01F9;
						case 2:
							if (sprᠡ.ᜁ(sprᠡ2, null))
							{
								num2 = 5;
								continue;
							}
							num2 = 0;
							continue;
						case 3:
						{
							if (sprᠡ2.ᜇ() is sprṛ)
							{
								num2 = 10;
								continue;
							}
							RectangleF rectangleF = sprᠡ.ᜇ().ᜆ();
							num2 = 4;
							continue;
						}
						case 4:
						{
							RectangleF rectangleF;
							if (!rectangleF.IsEmpty)
							{
								num2 = 16;
								continue;
							}
							goto IL_027A;
						}
						case 5:
							goto IL_02B2;
						case 6:
							num3 = 0;
							num2 = 8;
							continue;
						case 7:
							return num3;
						case 8:
							goto IL_00B2;
						case 9:
						{
							if (true)
							{
							}
							RectangleF rectangleF2;
							if (rectangleF2.IsEmpty)
							{
								num2 = 13;
								continue;
							}
							float num4 = sprᠡ.ᜇ().ᜆ().Width / sprᠡ.ᜇ().ᜆ().Height;
							float num5 = sprᠡ2.ᜇ().ᜆ().Width / sprᠡ2.ᜇ().ᜆ().Height;
							num2 = 11;
							continue;
						}
						case 10:
							goto IL_02B7;
						case 11:
						{
							float num4;
							float num5;
							if (spr\u2499.ᜀ(num4, num5))
							{
								num2 = 6;
								continue;
							}
							num2 = 18;
							continue;
						}
						case 12:
							if (!sprᠡ.ᜁ(sprᠡ, null))
							{
								num2 = 14;
								continue;
							}
							goto IL_0158;
						case 13:
							goto IL_0113;
						case 14:
							num2 = 2;
							continue;
						case 15:
							num2 = 3;
							continue;
						case 16:
						{
							RectangleF rectangleF2 = sprᠡ2.ᜇ().ᜆ();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								num2 = 9;
								continue;
							}
							break;
						}
						case 17:
							num3 = 1;
							num2 = 19;
							continue;
						case 18:
						{
							float num4;
							float num5;
							if (num4 < num5)
							{
								num2 = 17;
								continue;
							}
							num3 = -1;
							num2 = 1;
							continue;
						}
						case 19:
							goto IL_0153;
						}
						break;
						IL_02B7:
						num3 = 0;
						num2 = 7;
					}
				}
				IL_00B2:
				return num3;
				IL_0113:
				goto IL_027A;
				IL_0153:
				return num3;
				IL_0158:
				throw new ArgumentException(PdfNamedAction.b("권첎ﺐ\ue692璉\uf396릘\uf59a\uf29c\ueb9e膠킢쪤햦\udda8薪", num));
				IL_01F9:
				return num3;
				IL_027A:
				throw new ArgumentException(PdfNamedAction.b("권쪎ﲐ\ue392\ue194\uee96릘連\uf29c\uea9e쾠잢첤즦캨讪쾬삮즰鎲펴\ud8b6첸햺\ud9bc醾", num));
				IL_02B2:
				goto IL_0158;
			}
			}
		}
	}

	// Token: 0x02000B7C RID: 2940
	private class ᜏ : IComparer
	{
		// Token: 0x06005C2F RID: 23599 RVA: 0x0049C5F4 File Offset: 0x0049B5F4
		public int ᜀ(object A_0, object A_1)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num5;
				for (;;)
				{
					sprᠡ sprᠡ = A_0 as sprᠡ;
					sprᠡ sprᠡ2 = A_1 as sprᠡ;
					int num2 = 14;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 3;
							continue;
						case 1:
							goto IL_00E8;
						case 2:
							if (sprᠡ.ᜇ() is sprṛ)
							{
								goto IL_02BD;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01F2;
							default:
								if (false)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						case 3:
						{
							if (sprᠡ2.ᜇ() is sprṛ)
							{
								num2 = 13;
								continue;
							}
							RectangleF rectangleF = sprᠡ.ᜇ().ᜆ();
							num2 = 6;
							continue;
						}
						case 4:
							goto IL_00B2;
						case 5:
						{
							float num3;
							float num4;
							if (num3 < num4)
							{
								num2 = 8;
								continue;
							}
							num5 = 1;
							num2 = 7;
							continue;
						}
						case 6:
						{
							RectangleF rectangleF;
							if (!rectangleF.IsEmpty)
							{
								num2 = 19;
								continue;
							}
							goto IL_0280;
						}
						case 7:
							goto IL_01F2;
						case 8:
							num5 = -1;
							num2 = 9;
							continue;
						case 9:
							goto IL_014C;
						case 10:
						{
							float num3;
							float num4;
							if (spr\u2499.ᜀ(num3, num4))
							{
								num2 = 17;
								continue;
							}
							num2 = 5;
							continue;
						}
						case 11:
							if (sprᠡ.ᜁ(sprᠡ2, null))
							{
								num2 = 15;
								continue;
							}
							if (true)
							{
							}
							num2 = 2;
							continue;
						case 12:
							num2 = 11;
							continue;
						case 13:
							goto IL_02BD;
						case 14:
							if (!sprᠡ.ᜁ(sprᠡ, null))
							{
								num2 = 12;
								continue;
							}
							goto IL_0151;
						case 15:
							goto IL_02B8;
						case 16:
							return num5;
						case 17:
							num5 = 0;
							num2 = 4;
							continue;
						case 18:
						{
							RectangleF rectangleF2;
							if (rectangleF2.IsEmpty)
							{
								num2 = 1;
								continue;
							}
							float num3 = sprᠡ.ᜇ().ᜆ().Width / sprᠡ.ᜇ().ᜆ().Height;
							float num4 = sprᠡ2.ᜇ().ᜆ().Width / sprᠡ2.ᜇ().ᜆ().Height;
							num2 = 10;
							continue;
						}
						case 19:
						{
							RectangleF rectangleF2 = sprᠡ2.ᜇ().ᜆ();
							num2 = 18;
							continue;
						}
						}
						break;
						IL_02BD:
						num5 = 0;
						num2 = 16;
					}
				}
				IL_00B2:
				return num5;
				IL_00E8:
				goto IL_0280;
				IL_014C:
				return num5;
				IL_0151:
				throw new ArgumentException(PdfNamedAction.b("ꢇ즉\ue38bﮍﲏ\uf691뒓\uf895\uf797\uee99벛\ued9d쾟킡킣袥", num));
				IL_01F2:
				return num5;
				IL_0280:
				throw new ArgumentException(PdfNamedAction.b("ꢇ쾉\ue18bﺍ\ue48f\ueb91뒓\uf495\uf797\uef99\uf29b瞧즟첡쎣蚥쪧얩풫躭횯\uddb1솳\ud8b5\udcb7钹", num));
				IL_02B8:
				goto IL_0151;
			}
			}
		}
	}

	// Token: 0x02000B7D RID: 2941
	private class ᜈ : IComparer
	{
		// Token: 0x06005C31 RID: 23601 RVA: 0x0049C8E8 File Offset: 0x0049B8E8
		public int ᜀ(object A_0, object A_1)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				int num4;
				for (;;)
				{
					sprᠡ sprᠡ = A_0 as sprᠡ;
					sprᠡ sprᠡ2 = A_1 as sprᠡ;
					int num2 = 11;
					for (;;)
					{
						float num5;
						switch (num2)
						{
						case 0:
						{
							PointF pointF;
							if (spr\u2499.ᜀ(pointF.Y, sprᠡ2.ᜇ().ᜂ().Y))
							{
								num2 = 2;
								continue;
							}
							float num3 = sprᠡ.ᜇ().ᜂ().Y - sprᠡ2.ᜇ().ᜂ().Y;
							num2 = 20;
							continue;
						}
						case 1:
							num4 = -1;
							num2 = 6;
							continue;
						case 2:
						{
							PointF pointF2 = sprᠡ.ᜇ().ᜂ();
							num2 = 4;
							continue;
						}
						case 3:
							goto IL_02A1;
						case 4:
						{
							PointF pointF2;
							if (spr\u2499.ᜀ(pointF2.X, sprᠡ2.ᜇ().ᜂ().X))
							{
								num2 = 16;
								continue;
							}
							goto IL_0241;
						}
						case 5:
							goto IL_02CA;
						case 6:
							goto IL_023C;
						case 7:
							if (num5 < 0f)
							{
								num2 = 15;
								continue;
							}
							num4 = 1;
							num2 = 12;
							continue;
						case 8:
							goto IL_0293;
						case 9:
							if (!(sprᠡ.ᜇ() is sprṛ))
							{
								num2 = 10;
								continue;
							}
							goto IL_0293;
						case 10:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0241;
							default:
								if (false)
								{
								}
								num2 = 21;
								continue;
							}
							break;
						case 11:
							if (!sprᠡ.ᜁ(sprᠡ, null))
							{
								num2 = 19;
								continue;
							}
							goto IL_017E;
						case 12:
							goto IL_01A0;
						case 13:
							goto IL_00BA;
						case 14:
							if (sprᠡ.ᜁ(sprᠡ2, null))
							{
								num2 = 5;
								continue;
							}
							num2 = 9;
							continue;
						case 15:
							num4 = -1;
							num2 = 13;
							continue;
						case 16:
							num4 = 0;
							num2 = 18;
							continue;
						case 17:
							goto IL_01B3;
						case 18:
							goto IL_00CD;
						case 19:
							num2 = 14;
							continue;
						case 20:
						{
							float num3;
							if (num3 < 0f)
							{
								num2 = 1;
								continue;
							}
							num4 = 1;
							num2 = 17;
							continue;
						}
						case 21:
						{
							if (sprᠡ2.ᜇ() is sprṛ)
							{
								num2 = 8;
								continue;
							}
							PointF pointF = sprᠡ.ᜇ().ᜂ();
							num2 = 0;
							continue;
						}
						}
						break;
						IL_0241:
						num5 = sprᠡ.ᜇ().ᜂ().X - sprᠡ2.ᜇ().ᜂ().X;
						num2 = 7;
						continue;
						IL_0293:
						num4 = 0;
						num2 = 3;
					}
				}
				IL_00BA:
				IL_00CD:
				return num4;
				IL_017E:
				throw new ArgumentException(PdfNamedAction.b("ꊁ잃\ue985ﶇ\ue689\ue88b꺍ﺏ\ufd91\ue093뚕\ueb97\uf599\uee9b\uea9d躟", num));
				IL_01A0:
				IL_01B3:
				IL_023C:
				IL_02A1:
				return num4;
				IL_02CA:
				goto IL_017E;
			}
			}
		}
	}

	// Token: 0x02000B7E RID: 2942
	private class ᜃ : IComparer
	{
		// Token: 0x06005C33 RID: 23603 RVA: 0x0049CC28 File Offset: 0x0049BC28
		public int ᜀ(object A_0, object A_1)
		{
			int num = 17;
			int num3;
			for (;;)
			{
				sprᠡ sprᠡ = A_0 as sprᠡ;
				sprᠡ sprᠡ2 = A_1 as sprᠡ;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (!sprᠡ.ᜁ(sprᠡ, null))
						{
							num2 = 14;
							continue;
						}
						goto IL_00F7;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_013C;
						default:
							if (false)
							{
							}
							num2 = 7;
							continue;
						}
						break;
					case 2:
						goto IL_0118;
					case 3:
						return num3;
					case 4:
						if (sprᠡ.ᜇ().ᜐ() < sprᠡ2.ᜇ().ᜐ())
						{
							num2 = 8;
							continue;
						}
						num3 = 1;
						num2 = 6;
						continue;
					case 5:
						goto IL_01C8;
					case 6:
						return num3;
					case 7:
						if (sprᠡ2.ᜇ() is sprṛ)
						{
							num2 = 5;
							continue;
						}
						num2 = 15;
						continue;
					case 8:
						num3 = -1;
						num2 = 2;
						continue;
					case 9:
						return num3;
					case 10:
						num3 = 0;
						num2 = 3;
						continue;
					case 11:
						goto IL_013C;
					case 12:
						if (sprᠡ.ᜁ(sprᠡ2, null))
						{
							num2 = 11;
							continue;
						}
						num2 = 13;
						continue;
					case 13:
						if (!(sprᠡ.ᜇ() is sprṛ))
						{
							num2 = 1;
							continue;
						}
						goto IL_01C8;
					case 14:
						num2 = 12;
						continue;
					case 15:
						if (true)
						{
						}
						if (spr\u2499.ᜀ(sprᠡ.ᜇ().ᜐ(), sprᠡ2.ᜇ().ᜐ()))
						{
							num2 = 10;
							continue;
						}
						num2 = 4;
						continue;
					}
					break;
					IL_01C8:
					num3 = 0;
					num2 = 9;
				}
			}
			IL_00F7:
			throw new ArgumentException(PdfNamedAction.b("꾎튐ﲒ\ue094ﮖﶘ뮚\uf39c\uf09e햠莢횤좦\udba8\udfaa莬", num));
			IL_0118:
			return num3;
			IL_013C:
			goto IL_00F7;
		}
	}

	// Token: 0x02000B7F RID: 2943
	private class ᜆ : IComparer
	{
		// Token: 0x06005C35 RID: 23605 RVA: 0x0049CE24 File Offset: 0x0049BE24
		public int ᜀ(object A_0, object A_1)
		{
			int num = 10;
			int num3;
			for (;;)
			{
				IL_0051:
				sprᠡ sprᠡ = A_0 as sprᠡ;
				sprᠡ sprᠡ2 = A_1 as sprᠡ;
				int num2 = 10;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						if (spr\u2499.ᜀ(sprᠡ.ᜇ().ᜐ(), sprᠡ2.ᜇ().ᜐ()))
						{
							num2 = 12;
							continue;
						}
						num2 = 2;
						continue;
					case 1:
						num2 = 14;
						continue;
					case 2:
						if (sprᠡ.ᜇ().ᜐ() < sprᠡ2.ᜇ().ᜐ())
						{
							num2 = 8;
							continue;
						}
						num3 = -1;
						num2 = 5;
						continue;
					case 3:
						goto IL_010B;
					case 4:
						return num3;
					case 5:
						return num3;
					case 6:
						goto IL_01C8;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0051;
						}
						if (false)
						{
						}
						if (!(sprᠡ.ᜇ() is sprṛ))
						{
							num2 = 1;
							continue;
						}
						goto IL_01C8;
					case 8:
						num3 = 1;
						num2 = 3;
						continue;
					case 9:
						if (sprᠡ.ᜁ(sprᠡ2, null))
						{
							num2 = 11;
							continue;
						}
						num2 = 7;
						continue;
					case 10:
						if (!sprᠡ.ᜁ(sprᠡ, null))
						{
							num2 = 13;
							continue;
						}
						goto IL_00EA;
					case 11:
						goto IL_012F;
					case 12:
						num3 = 0;
						num2 = 4;
						continue;
					case 13:
						num2 = 9;
						continue;
					case 14:
						if (sprᠡ2.ᜇ() is sprṛ)
						{
							num2 = 6;
							continue;
						}
						num2 = 0;
						continue;
					case 15:
						return num3;
					}
					break;
					IL_01C8:
					num3 = 0;
					num2 = 15;
				}
			}
			IL_00EA:
			throw new ArgumentException(PdfNamedAction.b("ꢇ즉\ue38bﮍﲏ\uf691뒓\uf895\uf797\uee99벛\ued9d쾟킡킣袥", num));
			IL_010B:
			return num3;
			IL_012F:
			goto IL_00EA;
		}
	}
}
