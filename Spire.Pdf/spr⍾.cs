using System;
using System.Collections;
using System.Drawing;
using System.Reflection;
using Spire.Pdf.Actions;

// Token: 0x0200093B RID: 2363
[DefaultMember("Item")]
internal class spr\u237E : spr\u1930
{
	// Token: 0x0600486A RID: 18538 RVA: 0x003A20BC File Offset: 0x003A10BC
	internal spr\u237E()
	{
		this.ᜄ = new ArrayList();
	}

	// Token: 0x0600486B RID: 18539 RVA: 0x003A20F0 File Offset: 0x003A10F0
	internal spr\u237E(spr\u262A A_0)
	{
		this.ᜄ = new ArrayList();
		this.ᜁ = A_0;
		this.ᜀ = true;
	}

	// Token: 0x0600486C RID: 18540 RVA: 0x003A2134 File Offset: 0x003A1134
	internal spr\u259F ᜀ(int A_0)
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
		return (spr\u259F)this.ᜄ[A_0];
	}

	// Token: 0x0600486D RID: 18541 RVA: 0x003A2180 File Offset: 0x003A1180
	internal void ᜀ(int A_0, spr\u259F A_1)
	{
		int num = 0;
		if (A_0 < this.ᜁ())
		{
			for (;;)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_003C;
				}
			}
			IL_003C:
			if (false)
			{
			}
			this.ᜄ[A_0] = A_1;
			return;
		}
		throw new ArgumentException(PdfNamedAction.b("幽쥿\uec81\ue083\ue385\uf087ꪉ\ue38bﮍ\ue48f늑ﮓ\uf095뢗\ue899ﶛ\uf09d잟잡誣", num));
	}

	// Token: 0x0600486E RID: 18542 RVA: 0x003A21F0 File Offset: 0x003A11F0
	internal void ᜁ(bool A_0, spr\u237E A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_009A:
				this.ᜀ(A_0, A_1);
				ArrayList arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				int num = 1;
				int num2 = 9;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_033F;
					default:
					{
						if (false)
						{
						}
						spr\u259F spr_u259F;
						bool flag;
						spr\u259F spr_u259F2;
						bool flag2;
						switch (num2)
						{
						case 0:
							goto IL_026F;
						case 1:
						{
							PointF pointF = spr_u259F.ᜃ();
							num2 = 11;
							continue;
						}
						case 2:
							arrayList.Add(num);
							num2 = 18;
							continue;
						case 3:
							if (num >= this.ᜁ())
							{
								num2 = 13;
								continue;
							}
							arrayList.Clear();
							num2 = 19;
							continue;
						case 4:
							if (!arrayList.Contains(num))
							{
								num2 = 2;
								continue;
							}
							goto IL_032F;
						case 5:
							goto IL_01D4;
						case 6:
							if (flag)
							{
								num2 = 16;
								continue;
							}
							goto IL_018A;
						case 7:
						{
							PointF pointF2;
							flag2 = Math.Abs(pointF2.Y - spr_u259F2.ᜃ().Y) < 3f;
							goto IL_02E6;
						}
						case 8:
							goto IL_033F;
						case 9:
							goto IL_026F;
						case 10:
							arrayList.Add(num - 1);
							num2 = 5;
							continue;
						case 11:
						{
							PointF pointF;
							flag2 = Math.Abs(pointF.X - spr_u259F2.ᜃ().X) < 3f;
							goto IL_02E6;
						}
						case 12:
							goto IL_01AD;
						case 13:
						{
							arrayList2.Sort(sprᯒ.ᜀ());
							int num3 = 0;
							num2 = 12;
							continue;
						}
						case 14:
							return;
						case 15:
							if (!flag)
							{
								num2 = 22;
								continue;
							}
							goto IL_0159;
						case 16:
							num2 = 20;
							continue;
						case 17:
							goto IL_018A;
						case 18:
							goto IL_032F;
						case 19:
							goto IL_0159;
						case 20:
							if (!arrayList.Contains(num - 1))
							{
								num2 = 10;
								continue;
							}
							goto IL_01D4;
						case 21:
						{
							if (!A_0)
							{
								num2 = 1;
								continue;
							}
							PointF pointF2 = spr_u259F.ᜃ();
							num2 = 7;
							continue;
						}
						case 22:
							goto IL_00C1;
						case 23:
							goto IL_01AD;
						case 24:
						{
							int num3;
							if (num3 >= arrayList2.Count)
							{
								num2 = 14;
								continue;
							}
							this.ᜄ.RemoveAt((int)arrayList2[num3]);
							num3++;
							num2 = 23;
							continue;
						}
						}
						goto IL_009A;
						IL_0159:
						spr_u259F = this.ᜀ(num - 1);
						spr_u259F2 = this.ᜀ(num);
						num2 = 21;
						continue;
						IL_018A:
						num2 = 15;
						continue;
						IL_01AD:
						num2 = 24;
						continue;
						IL_01D4:
						num2 = 4;
						continue;
						IL_026F:
						num2 = 3;
						continue;
						IL_02E6:
						flag = flag2;
						if (true)
						{
						}
						num2 = 6;
						continue;
						IL_032F:
						num++;
						num2 = 8;
						continue;
					}
					}
					IL_00C1:
					this.ᜀ(A_0, this, A_1, arrayList, arrayList2);
					num++;
					num2 = 0;
					continue;
					IL_033F:
					if (num == this.ᜁ())
					{
						goto IL_00C1;
					}
					num2 = 17;
				}
			}
			return;
		}
	}

	// Token: 0x0600486F RID: 18543 RVA: 0x003A255C File Offset: 0x003A155C
	private void ᜀ(bool A_0, spr\u237E A_1, spr\u237E A_2, ArrayList A_3, ArrayList A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				float[] array = new float[A_3.Count];
				int num = 25;
				for (;;)
				{
					bool flag;
					int num2;
					float num4;
					spr\u259F spr_u259F;
					spr\u259F spr_u259F2;
					bool flag2;
					float num5;
					int[] array2;
					switch (num)
					{
					case 0:
						goto IL_02D5;
					case 1:
						if (flag)
						{
							if (true)
							{
							}
							num = 27;
							continue;
						}
						goto IL_0286;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01AC;
						default:
							if (false)
							{
							}
							goto IL_039D;
						}
						break;
					case 3:
						goto IL_02AA;
					case 4:
						if (num2 != A_3.Count)
						{
							num = 5;
							continue;
						}
						goto IL_01FD;
					case 5:
						goto IL_0286;
					case 6:
					{
						int num3 = 0;
						num = 11;
						continue;
					}
					case 7:
						num = 10;
						continue;
					case 8:
						flag2 = num4 < 2f * this.ᜀ(A_0, spr_u259F, spr_u259F2, A_2);
						goto IL_03B8;
					case 9:
					{
						int num3;
						if (num3 >= A_3.Count)
						{
							num = 7;
							continue;
						}
						array[num3] = A_1.ᜀ((int)A_3[num3]).ᜌ().X;
						num3++;
						num = 16;
						continue;
					}
					case 10:
						goto IL_039D;
					case 11:
						goto IL_01AC;
					case 12:
						flag2 = false;
						goto IL_03B8;
					case 13:
						if (sprᯒ.ᜀ(spr_u259F.ᜎ(), spr_u259F2.ᜎ()))
						{
							num = 18;
							continue;
						}
						num = 12;
						continue;
					case 14:
						goto IL_02AA;
					case 15:
						if (!flag)
						{
							num = 17;
							continue;
						}
						goto IL_041D;
					case 16:
						goto IL_01AC;
					case 17:
						goto IL_01FD;
					case 18:
						num = 8;
						continue;
					case 19:
					{
						PointF pointF;
						num5 = Math.Min(Math.Abs(pointF.X - spr_u259F2.ᜃ().X), Math.Abs(spr_u259F.ᜋ().X - spr_u259F2.ᜃ().X));
						goto IL_03E6;
					}
					case 20:
					{
						int num6;
						if (num6 >= A_3.Count)
						{
							num = 2;
							continue;
						}
						array[num6] = A_1.ᜀ((int)A_3[num6]).ᜉ().Y;
						num6++;
						num = 0;
						continue;
					}
					case 21:
					{
						PointF pointF2;
						num5 = Math.Min(Math.Abs(pointF2.Y - spr_u259F2.ᜃ().Y), Math.Abs(spr_u259F.ᜋ().Y - spr_u259F2.ᜃ().Y));
						goto IL_03E6;
					}
					case 22:
					{
						if (!A_0)
						{
							num = 26;
							continue;
						}
						PointF pointF = spr_u259F.ᜃ();
						num = 19;
						continue;
					}
					case 23:
						return;
					case 24:
						if (num2 >= A_3.Count)
						{
							num = 23;
							continue;
						}
						goto IL_041D;
					case 25:
					{
						if (A_0)
						{
							num = 6;
							continue;
						}
						int num6 = 0;
						num = 28;
						continue;
					}
					case 26:
					{
						PointF pointF2 = spr_u259F.ᜃ();
						num = 21;
						continue;
					}
					case 27:
						A_1.ᜀ((int)A_3[array2[num2]], spr\u259F.ᜀ(spr_u259F2, spr_u259F));
						A_4.Add((int)A_3[array2[num2 - 1]]);
						num2++;
						num = 4;
						continue;
					case 28:
						goto IL_02D5;
					}
					break;
					IL_01AC:
					num = 9;
					continue;
					IL_01FD:
					num2++;
					num = 14;
					continue;
					IL_0286:
					num = 15;
					continue;
					IL_02AA:
					num = 24;
					continue;
					IL_02D5:
					num = 20;
					continue;
					IL_039D:
					array2 = sprᯒ.ᜀ(array);
					num2 = 1;
					num = 3;
					continue;
					IL_03B8:
					flag = flag2;
					num = 1;
					continue;
					IL_03E6:
					num4 = num5;
					num = 13;
					continue;
					IL_041D:
					spr_u259F = A_1.ᜀ((int)A_3[array2[num2 - 1]]);
					spr_u259F2 = A_1.ᜀ((int)A_3[array2[num2]]);
					num = 22;
				}
			}
			return;
		}
	}

	// Token: 0x06004870 RID: 18544 RVA: 0x003A29E8 File Offset: 0x003A19E8
	private void ᜀ(bool A_0, spr\u237E A_1)
	{
		while (A_0)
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
				this.ᜂ();
				A_1.ᜀ();
				return;
			}
		}
		this.ᜀ();
		A_1.ᜂ();
	}

	// Token: 0x06004871 RID: 18545 RVA: 0x003A2A44 File Offset: 0x003A1A44
	private float ᜀ(bool A_0, spr\u259F A_1, spr\u259F A_2, spr\u237E A_3)
	{
		switch (0)
		{
		default:
		{
			float num;
			for (;;)
			{
				num = 0f;
				int num2 = 0;
				for (;;)
				{
					int num3;
					int num4;
					switch (num2)
					{
					case 0:
						if (A_0)
						{
							num2 = 1;
							continue;
						}
						num3 = 0;
						num2 = 16;
						continue;
					case 1:
						goto IL_02A4;
					case 2:
					{
						if (true)
						{
						}
						spr\u259F spr_u259F;
						num = spr_u259F.ᜂ();
						num2 = 8;
						continue;
					}
					case 3:
						goto IL_028F;
					case 4:
					{
						spr\u259F spr_u259F2;
						PointF pointF = spr_u259F2.ᜃ();
						num2 = 11;
						continue;
					}
					case 5:
						goto IL_0218;
					case 6:
						goto IL_01F6;
					case 7:
					{
						spr\u259F spr_u259F2;
						num = spr_u259F2.ᜂ();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02A4;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					case 8:
						goto IL_025A;
					case 9:
					{
						spr\u259F spr_u259F2;
						PointF pointF2;
						if (pointF2.Y <= A_1.ᜅ().Y + spr_u259F2.ᜂ())
						{
							num2 = 4;
							continue;
						}
						goto IL_013E;
					}
					case 10:
					{
						spr\u259F spr_u259F;
						PointF pointF3;
						if (pointF3.X <= A_2.ᜌ().X + spr_u259F.ᜂ())
						{
							num2 = 15;
							continue;
						}
						goto IL_02B7;
					}
					case 11:
					{
						spr\u259F spr_u259F2;
						PointF pointF;
						if (pointF.Y >= A_2.ᜉ().Y - spr_u259F2.ᜂ())
						{
							num2 = 7;
							continue;
						}
						goto IL_013E;
					}
					case 12:
					{
						if (num3 >= A_3.ᜁ())
						{
							num2 = 5;
							continue;
						}
						spr\u259F spr_u259F2 = A_3.ᜀ(num3);
						PointF pointF2 = spr_u259F2.ᜃ();
						num2 = 9;
						continue;
					}
					case 13:
						num2 = 19;
						continue;
					case 14:
					{
						if (num4 >= A_3.ᜁ())
						{
							num2 = 13;
							continue;
						}
						spr\u259F spr_u259F = A_3.ᜀ(num4);
						PointF pointF3 = spr_u259F.ᜃ();
						num2 = 10;
						continue;
					}
					case 15:
					{
						spr\u259F spr_u259F;
						PointF pointF4 = spr_u259F.ᜃ();
						num2 = 20;
						continue;
					}
					case 16:
						goto IL_01F6;
					case 17:
						goto IL_021D;
					case 18:
						goto IL_021D;
					case 19:
						goto IL_00EA;
					case 20:
					{
						spr\u259F spr_u259F;
						PointF pointF4;
						if (pointF4.X >= A_1.ᜍ().X - spr_u259F.ᜂ())
						{
							num2 = 2;
							continue;
						}
						goto IL_02B7;
					}
					}
					break;
					IL_013E:
					num3++;
					num2 = 6;
					continue;
					IL_01F6:
					num2 = 12;
					continue;
					IL_021D:
					num2 = 14;
					continue;
					IL_02A4:
					num4 = 0;
					num2 = 18;
					continue;
					IL_02B7:
					num4++;
					num2 = 17;
				}
			}
			IL_00EA:
			IL_0218:
			IL_025A:
			IL_028F:
			return num + A_1.ᜂ() + A_2.ᜂ();
		}
		}
	}

	// Token: 0x06004872 RID: 18546 RVA: 0x003A2D2C File Offset: 0x003A1D2C
	internal void ᜀ(bool A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 5;
			for (;;)
			{
				ArrayList arrayList;
				int num5;
				bool flag2;
				switch (num)
				{
				case 0:
					goto IL_020E;
				case 1:
				{
					int num2;
					if (num2 >= arrayList.Count)
					{
						num = 17;
						continue;
					}
					this.ᜄ.RemoveAt((int)arrayList[num2]);
					num2++;
					num = 29;
					continue;
				}
				case 2:
					if (A_0)
					{
						num = 22;
						continue;
					}
					num = 8;
					continue;
				case 3:
				{
					PointF pointF;
					spr\u259F spr_u259F;
					spr\u259F spr_u259F2;
					if (pointF.Y - spr_u259F.ᜃ().Y <= (spr_u259F2.ᜂ() + spr_u259F.ᜂ()) / 2f)
					{
						num = 4;
						continue;
					}
					goto IL_052F;
				}
				case 4:
				{
					bool flag = true;
					spr\u259F spr_u259F;
					spr\u259F spr_u259F2;
					float num3 = spr_u259F2.ᜃ().Y - spr_u259F.ᜃ().Y;
					float num4 = spr_u259F.ᜃ().Y + num3 / 2f;
					spr\u259F spr_u259F3 = new spr\u259F(new PointF(Math.Min(spr_u259F2.ᜌ().X, spr_u259F.ᜌ().X), num4), new PointF(Math.Max(spr_u259F2.ᜍ().X, spr_u259F.ᜍ().X), num4));
					goto IL_04FA;
				}
				case 6:
					goto IL_050B;
				case 7:
					num = 2;
					continue;
				case 8:
				{
					spr\u259F spr_u259F;
					spr\u259F spr_u259F2;
					if (sprᯒ.ᜀ(spr_u259F2.ᜎ(), spr_u259F.ᜎ()))
					{
						num = 9;
						continue;
					}
					goto IL_052F;
				}
				case 9:
				{
					spr\u259F spr_u259F2;
					PointF pointF2 = spr_u259F2.ᜃ();
					num = 20;
					continue;
				}
				case 10:
				{
					spr\u259F spr_u259F;
					spr\u259F spr_u259F2;
					if (spr\u237E.ᜀ(A_0, spr_u259F2, spr_u259F, spr_u259F2.ᜂ() + spr_u259F.ᜂ()))
					{
						num = 7;
						continue;
					}
					goto IL_052F;
				}
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_04FA;
					default:
						if (false)
						{
						}
						goto IL_052F;
					}
					break;
				case 12:
					this.ᜂ();
					num = 0;
					continue;
				case 13:
				{
					if (num5 < 1)
					{
						num = 24;
						continue;
					}
					bool flag = false;
					spr\u259F spr_u259F2 = this.ᜀ(num5);
					spr\u259F spr_u259F = this.ᜀ(num5 - 1);
					spr\u259F spr_u259F3 = null;
					float num3 = 0f;
					num = 10;
					continue;
				}
				case 14:
					goto IL_052F;
				case 15:
					if (!flag2)
					{
						num = 21;
						continue;
					}
					goto IL_020E;
				case 16:
				{
					spr\u259F spr_u259F;
					spr\u259F spr_u259F2;
					if (sprᯒ.ᜀ(spr_u259F2.ᜎ(), spr_u259F.ᜎ()))
					{
						num = 18;
						continue;
					}
					goto IL_052F;
				}
				case 17:
					num = 15;
					continue;
				case 18:
				{
					spr\u259F spr_u259F2;
					PointF pointF = spr_u259F2.ᜃ();
					num = 3;
					continue;
				}
				case 19:
				{
					arrayList.Add(num5);
					spr\u259F spr_u259F;
					spr\u259F spr_u259F2;
					float num3;
					spr\u259F spr_u259F3;
					spr_u259F3.ᜀ((spr_u259F2.ᜂ() + spr_u259F.ᜂ()) / 2f + num3);
					spr_u259F3.ᜂ(Math.Min(spr_u259F2.ᜑ(), spr_u259F.ᜑ()));
					spr_u259F3.ᜀ(spr_u259F2.ᜎ());
					this.ᜀ(num5 - 1, spr_u259F3);
					flag2 = true;
					num = 30;
					continue;
				}
				case 20:
				{
					spr\u259F spr_u259F;
					spr\u259F spr_u259F2;
					PointF pointF2;
					if (pointF2.X - spr_u259F.ᜃ().X <= (spr_u259F2.ᜂ() + spr_u259F.ᜂ()) / 2f)
					{
						num = 23;
						continue;
					}
					goto IL_052F;
				}
				case 21:
					return;
				case 22:
					num = 16;
					continue;
				case 23:
				{
					bool flag = true;
					spr\u259F spr_u259F;
					spr\u259F spr_u259F2;
					float num3 = (spr_u259F2.ᜃ().X - spr_u259F.ᜃ().X) / 2f;
					float num6 = spr_u259F.ᜃ().X + num3;
					spr\u259F spr_u259F3 = new spr\u259F(new PointF(num6, Math.Min(spr_u259F2.ᜉ().Y, spr_u259F.ᜉ().Y)), new PointF(num6, Math.Max(spr_u259F2.ᜅ().Y, spr_u259F.ᜅ().Y)));
					num = 11;
					continue;
				}
				case 24:
				{
					int num2 = 0;
					num = 27;
					continue;
				}
				case 25:
					goto IL_020E;
				case 26:
				{
					bool flag;
					if (flag)
					{
						num = 19;
						continue;
					}
					goto IL_00B6;
				}
				case 27:
					if (true)
					{
					}
					goto IL_02A2;
				case 28:
					goto IL_050B;
				case 29:
					goto IL_02A2;
				case 30:
					goto IL_00B6;
				}
				if (A_0)
				{
					num = 12;
					continue;
				}
				this.ᜀ();
				num = 25;
				continue;
				IL_00B6:
				num5--;
				num = 6;
				continue;
				IL_020E:
				arrayList = new ArrayList();
				flag2 = false;
				num5 = this.ᜁ() - 1;
				num = 28;
				continue;
				IL_02A2:
				num = 1;
				continue;
				IL_04FA:
				num = 14;
				continue;
				IL_050B:
				num = 13;
				continue;
				IL_052F:
				num = 26;
			}
			return;
		}
		}
	}

	// Token: 0x06004873 RID: 18547 RVA: 0x003A32C0 File Offset: 0x003A22C0
	private static bool ᜀ(bool A_0, spr\u259F A_1, spr\u259F A_2, float A_3)
	{
		switch (0)
		{
		default:
		{
			int num = 8;
			float num2;
			float num5;
			for (;;)
			{
				float num3;
				float num4;
				switch (num)
				{
				case 0:
					num = 3;
					continue;
				case 1:
					if (num2 >= num3)
					{
						num = 7;
						continue;
					}
					return false;
				case 2:
					goto IL_007F;
				case 3:
					if (num4 > num5)
					{
						num = 2;
						continue;
					}
					return true;
				case 4:
					goto IL_007A;
				case 5:
					if (num4 >= num3)
					{
						num = 0;
						continue;
					}
					goto IL_007F;
				case 6:
					goto IL_0174;
				case 7:
					goto IL_0098;
				case 9:
					goto IL_0174;
				}
				if (!A_0)
				{
					if (true)
					{
					}
					num3 = A_1.ᜉ().Y - A_3;
					num5 = A_1.ᜅ().Y + A_3;
					num4 = A_2.ᜉ().Y;
					num2 = A_2.ᜅ().Y;
					num = 9;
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
					num = 4;
					continue;
				}
				IL_007A:
				num3 = A_1.ᜌ().X - A_3;
				num5 = A_1.ᜍ().X + A_3;
				num4 = A_2.ᜌ().X;
				num2 = A_2.ᜍ().X;
				num = 6;
				continue;
				IL_007F:
				num = 1;
				continue;
				IL_0174:
				num = 5;
			}
			IL_0098:
			return num2 <= num5;
		}
		}
	}

	// Token: 0x06004874 RID: 18548 RVA: 0x003A3468 File Offset: 0x003A2468
	internal override void ᜀ(Graphics A_0, PointF A_1)
	{
		int num = 3;
		int num2;
		int num3;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0079:
			this.ᜀ(num2).ᜀ(A_0, A_1);
			A_0.DrawString(num2.ToString(), new Font(PdfNamedAction.b("삀\uf182\uec84\ue686\ue588", num), 3f), new SolidBrush(Color.Black), this.ᜀ(num2).ᜌ().X - A_1.X, this.ᜀ(num2).ᜉ().Y - A_1.Y);
			num2++;
			num3 = 3;
			break;
		case 1:
			goto IL_0029;
		default:
			goto IL_0029;
		}
		for (;;)
		{
			IL_0031:
			if (true)
			{
			}
			switch (num3)
			{
			case 0:
				return;
			case 1:
				goto IL_005B;
			case 2:
				if (num2 >= this.ᜁ())
				{
					num3 = 0;
					continue;
				}
				goto IL_0079;
			case 3:
				goto IL_005B;
			}
			goto IL_004F;
			IL_005B:
			num3 = 2;
		}
		return;
		IL_0029:
		if (false)
		{
		}
		IL_004F:
		num2 = 0;
		num3 = 1;
		goto IL_0031;
	}

	// Token: 0x06004875 RID: 18549 RVA: 0x003A3578 File Offset: 0x003A2578
	internal void ᜀ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00FF;
					case 1:
					{
						PointF pointF;
						if (pointF.Y > this.ᜀ(num).ᜋ().Y)
						{
							num2 = 8;
							continue;
						}
						goto IL_014B;
					}
					case 2:
						this.ᜀ(num).ᜊ();
						num2 = 6;
						continue;
					case 3:
					{
						PointF pointF2;
						if (pointF2.X > this.ᜀ(num).ᜋ().X)
						{
							num2 = 2;
							continue;
						}
						PointF pointF3 = this.ᜀ(num).ᜃ();
						num2 = 5;
						continue;
					}
					case 4:
						goto IL_0052;
					case 5:
					{
						PointF pointF3;
						if (pointF3.X == this.ᜀ(num).ᜋ().X)
						{
							num2 = 7;
							continue;
						}
						goto IL_014B;
					}
					case 6:
						goto IL_014B;
					case 7:
					{
						PointF pointF = this.ᜀ(num).ᜃ();
						num2 = 1;
						continue;
					}
					case 8:
						this.ᜀ(num).ᜊ();
						num2 = 9;
						continue;
					case 9:
						goto IL_014B;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0052;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							goto IL_00D1;
						}
						break;
					case 11:
					{
						if (num >= this.ᜁ())
						{
							num2 = 0;
							continue;
						}
						PointF pointF2 = this.ᜀ(num).ᜃ();
						num2 = 3;
						continue;
					}
					}
					break;
					IL_00D1:
					num2 = 11;
					continue;
					IL_0052:
					goto IL_00D1;
					IL_014B:
					num++;
					num2 = 10;
				}
			}
			IL_00FF:
			this.ᜄ.Sort(spr\u259F.ᜁ());
			return;
		}
	}

	// Token: 0x06004876 RID: 18550 RVA: 0x003A3764 File Offset: 0x003A2764
	internal void ᜂ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_005A;
					case 1:
					{
						if (num >= this.ᜁ())
						{
							num2 = 7;
							continue;
						}
						PointF pointF = this.ᜀ(num).ᜃ();
						num2 = 9;
						continue;
					}
					case 2:
						goto IL_0153;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005A;
						default:
							if (false)
							{
							}
							goto IL_00D9;
						}
						break;
					case 4:
					{
						PointF pointF2;
						if (pointF2.Y == this.ᜀ(num).ᜋ().Y)
						{
							num2 = 11;
							continue;
						}
						goto IL_0153;
					}
					case 5:
						this.ᜀ(num).ᜊ();
						num2 = 6;
						continue;
					case 6:
						goto IL_0153;
					case 7:
						goto IL_0107;
					case 8:
					{
						PointF pointF3;
						if (pointF3.X > this.ᜀ(num).ᜋ().X)
						{
							num2 = 10;
							continue;
						}
						goto IL_0153;
					}
					case 9:
					{
						PointF pointF;
						if (pointF.Y > this.ᜀ(num).ᜋ().Y)
						{
							num2 = 5;
							continue;
						}
						PointF pointF2 = this.ᜀ(num).ᜃ();
						num2 = 4;
						continue;
					}
					case 10:
						this.ᜀ(num).ᜊ();
						num2 = 2;
						continue;
					case 11:
					{
						PointF pointF3 = this.ᜀ(num).ᜃ();
						num2 = 8;
						continue;
					}
					}
					break;
					IL_00D9:
					num2 = 1;
					continue;
					IL_005A:
					goto IL_00D9;
					IL_0153:
					num++;
					num2 = 3;
				}
			}
			IL_0107:
			this.ᜄ.Sort(spr\u259F.ᜀ());
			return;
		}
	}

	// Token: 0x06004877 RID: 18551 RVA: 0x003A3950 File Offset: 0x003A2950
	internal void ᜂ(spr\u259F A_0)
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
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					if (this.ᜀ)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					this.ᜁ.ᜀ(A_0);
					num = 3;
					continue;
				case 3:
					goto IL_0072;
				case 4:
					this.ᜄ.Add(A_0);
					this.ᜃ = Math.Min(this.ᜃ, A_0.ᜑ());
					this.ᜂ = Math.Max(this.ᜂ, A_0.ᜑ());
					num = 1;
					continue;
				}
				if (true)
				{
				}
				if (this.ᜀ(A_0))
				{
					break;
				}
				num = 4;
			}
			IL_0072:
			break;
		}
		}
	}

	// Token: 0x06004878 RID: 18552 RVA: 0x003A3A38 File Offset: 0x003A2A38
	internal bool ᜀ(spr\u259F A_0)
	{
		bool flag;
		for (;;)
		{
			flag = false;
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (spr\u259F.ᜂ(this.ᜀ(num), A_0))
					{
						num2 = 2;
						continue;
					}
					if (true)
					{
					}
					num++;
					num2 = 1;
					continue;
				case 1:
					goto IL_009E;
				case 2:
					flag = true;
					num2 = 4;
					continue;
				case 3:
					goto IL_009E;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B2;
					default:
						goto IL_0068;
					}
					break;
				case 5:
					return flag;
				case 6:
					if (num >= this.ᜁ())
					{
						goto IL_00B2;
					}
					num2 = 0;
					continue;
				}
				break;
				IL_009E:
				num2 = 6;
				continue;
				IL_00B2:
				num2 = 5;
			}
		}
		IL_0068:
		if (false)
		{
		}
		return flag;
	}

	// Token: 0x06004879 RID: 18553 RVA: 0x003A3B08 File Offset: 0x003A2B08
	internal bool ᜁ(spr\u259F A_0)
	{
		bool flag;
		for (;;)
		{
			flag = false;
			int num = this.ᜁ() - 1;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (spr\u259F.ᜂ(this.ᜀ(num), A_0))
					{
						num2 = 4;
						continue;
					}
					num--;
					if (true)
					{
					}
					num2 = 5;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C3;
					default:
						goto IL_007B;
					}
					break;
				case 2:
					if (num < 0)
					{
						goto IL_00C3;
					}
					num2 = 0;
					continue;
				case 3:
					goto IL_00B4;
				case 4:
					this.ᜄ.RemoveAt(num);
					flag = true;
					num2 = 1;
					continue;
				case 5:
					goto IL_00B4;
				case 6:
					return flag;
				}
				break;
				IL_00B4:
				num2 = 2;
				continue;
				IL_00C3:
				num2 = 6;
			}
		}
		IL_007B:
		if (false)
		{
		}
		return flag;
	}

	// Token: 0x0600487A RID: 18554 RVA: 0x003A3BE8 File Offset: 0x003A2BE8
	internal bool ᜀ(spr\u237E A_0)
	{
		bool flag;
		int num;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_006F:
			flag |= this.ᜁ(A_0.ᜀ(num));
			num++;
			num2 = 1;
			break;
		case 1:
			goto IL_0020;
		default:
			goto IL_0020;
		}
		for (;;)
		{
			IL_0028:
			switch (num2)
			{
			case 0:
				return flag;
			case 1:
				goto IL_0054;
			case 2:
				goto IL_0054;
			case 3:
				if (num >= A_0.ᜁ())
				{
					num2 = 0;
					continue;
				}
				goto IL_006F;
			}
			goto IL_003E;
			IL_0054:
			num2 = 3;
		}
		return flag;
		IL_0020:
		if (false)
		{
		}
		IL_003E:
		flag = false;
		num = 0;
		if (true)
		{
		}
		num2 = 2;
		goto IL_0028;
	}

	// Token: 0x0600487B RID: 18555 RVA: 0x003A3C84 File Offset: 0x003A2C84
	internal int ᜁ()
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
		return this.ᜄ.Count;
	}

	// Token: 0x040034AC RID: 13484
	private new bool ᜀ;

	// Token: 0x040034AD RID: 13485
	private spr\u262A ᜁ;

	// Token: 0x040034AE RID: 13486
	private int ᜂ = -32768;

	// Token: 0x040034AF RID: 13487
	private int ᜃ = 32767;

	// Token: 0x040034B0 RID: 13488
	private readonly ArrayList ᜄ;
}
