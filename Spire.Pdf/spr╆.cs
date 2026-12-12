using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using Spire.Pdf.Actions;

// Token: 0x020003FA RID: 1018
internal class spr\u2546
{
	// Token: 0x060019C0 RID: 6592 RVA: 0x0014AD58 File Offset: 0x00149D58
	internal spr\u2546()
	{
		sprᱦ.ᜀ(true);
	}

	// Token: 0x060019C1 RID: 6593 RVA: 0x0014AD74 File Offset: 0x00149D74
	private spr\u250B ᜀ(spr\u250B A_0, int A_1, spr\u25AB A_2, int A_3)
	{
		spr\u250B spr_u250B;
		try
		{
			if (true)
			{
			}
			spr_u250B = new spr\u2546.ᜀ
			{
				ᜅ = A_2,
				ᜄ = (A_2.ᜁ() == null)
			}.ᜂ(A_0);
		}
		catch (Exception ex)
		{
			if (A_3 >= 0)
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0060;
					}
				}
				IL_0060:
				if (false)
				{
				}
				if (A_2.ᜁ() != null)
				{
					if (!(ex is OutOfMemoryException))
					{
						if (!(ex is ArgumentException))
						{
							goto IL_0099;
						}
					}
					return this.ᜀ((spr\u250B)((spr\u1AF7)A_2.ᜁ()).ᜀ(A_1, ex), A_1, A_2, --A_3);
				}
			}
			IL_0099:
			throw;
		}
		return spr_u250B;
	}

	// Token: 0x060019C2 RID: 6594 RVA: 0x0014AE38 File Offset: 0x00149E38
	public void ᜀ(ArrayList A_0, sprᢢ A_1, spr\u25AB A_2)
	{
		int num = 16;
		switch (0)
		{
		default:
			for (;;)
			{
				sprᲛ sprᲛ = new sprᲛ(A_2);
				int num2 = 0;
				IEnumerator enumerator = A_0.GetEnumerator();
				int num3 = 5;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (A_1 != null)
						{
							num3 = 1;
							continue;
						}
						return;
					case 1:
						goto IL_01A8;
					case 2:
						if (sprᲛ.ᜁ() == null)
						{
							goto IL_0082;
						}
						num3 = 0;
						continue;
					case 3:
						return;
					case 4:
						goto IL_008B;
					case 5:
						try
						{
							num3 = 4;
							for (;;)
							{
								spr\u250B spr_u250B2;
								switch (num3)
								{
								case 0:
									goto IL_0129;
								case 1:
								{
									if (!enumerator.MoveNext())
									{
										num3 = 3;
										continue;
									}
									spr\u250B spr_u250B = (spr\u250B)enumerator.Current;
									num2++;
									spr_u250B2 = spr_u250B;
									num3 = 5;
									continue;
								}
								case 2:
									goto IL_015A;
								case 3:
									num3 = 2;
									continue;
								case 5:
									if (A_2.ᜃ())
									{
										num3 = 7;
										continue;
									}
									goto IL_0129;
								case 7:
								{
									spr\u250B spr_u250B;
									spr_u250B2 = this.ᜀ(spr_u250B, num2, A_2, 5);
									num3 = 0;
									continue;
								}
								}
								IL_00C4:
								num3 = 1;
								continue;
								goto IL_00C4;
								IL_0129:
								sprᲛ.ᜁ(spr_u250B2);
								this.ᜀ(num2, A_0.Count);
								num3 = 6;
							}
							IL_015A:
							goto IL_0071;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num3 = 2;
								for (;;)
								{
									switch (num3)
									{
									case 0:
										disposable.Dispose();
										num3 = 1;
										continue;
									case 1:
										goto IL_01A5;
									case 2:
										if (disposable != null)
										{
											num3 = 0;
											continue;
										}
										goto IL_01A7;
									}
									break;
								}
							}
							IL_01A5:
							IL_01A7:;
						}
						goto IL_01A8;
						IL_0071:
						num3 = 2;
						continue;
					}
					break;
					IL_0082:
					num3 = 4;
					continue;
					IL_01A8:
					sprᲛ.ᜁ().ᜀ(A_1);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0082;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num3 = 3;
						break;
					}
				}
			}
			IL_008B:
			throw new InvalidOperationException(PdfNamedAction.b("\ude8dﲏ\uf791\uf593\ue595ﶗ몙ﾛﾝ첟캡蒣튥삧쾩貫\ue1ad삯ힱ\udab3隵햷\udfb9좻횽꾿ꛁ\ue4c3뛅뫇ꏉꏋ볍\uf0cfꛑ믓\uf6d5ꯗ믙ꫛ럝軟藡쓣鋥胧迩쳫諭鿯釱至鯵鷷铹裻탽", num));
		}
	}

	// Token: 0x060019C3 RID: 6595 RVA: 0x0014B05C File Offset: 0x0014A05C
	private void ᜀ(int A_0, int A_1)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					this.ᜀ(this, new spr\u2013(A_0, A_1));
					if (true)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
			if (this.ᜀ == null)
			{
				break;
			}
			num = 2;
		}
	}

	// Token: 0x060019C4 RID: 6596 RVA: 0x0014B0E4 File Offset: 0x0014A0E4
	public void ᜀ(spr\u21BE A_0)
	{
		for (;;)
		{
			spr\u21BE spr_u21BE = this.ᜀ;
			int num = 1;
			for (;;)
			{
				spr\u21BE spr_u21BE2;
				switch (num)
				{
				case 0:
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
						if (spr_u21BE == spr_u21BE2)
						{
							num = 2;
							continue;
						}
						goto IL_0025;
					}
					break;
				case 1:
					goto IL_0025;
				case 2:
					return;
				}
				break;
				IL_0025:
				spr_u21BE2 = spr_u21BE;
				spr\u21BE spr_u21BE3 = (spr\u21BE)Delegate.Combine(spr_u21BE2, A_0);
				spr_u21BE = Interlocked.CompareExchange<spr\u21BE>(ref this.ᜀ, spr_u21BE3, spr_u21BE2);
				num = 0;
			}
		}
	}

	// Token: 0x060019C5 RID: 6597 RVA: 0x0014B17C File Offset: 0x0014A17C
	public void ᜁ(spr\u21BE A_0)
	{
		for (;;)
		{
			spr\u21BE spr_u21BE = this.ᜀ;
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				spr\u21BE spr_u21BE2;
				switch (num)
				{
				case 0:
					return;
				case 1:
					goto IL_002D;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (spr_u21BE == spr_u21BE2)
						{
							num = 0;
							continue;
						}
						goto IL_002D;
					}
					break;
				}
				break;
				IL_002D:
				spr_u21BE2 = spr_u21BE;
				spr\u21BE spr_u21BE3 = (spr\u21BE)Delegate.Remove(spr_u21BE2, A_0);
				spr_u21BE = Interlocked.CompareExchange<spr\u21BE>(ref this.ᜀ, spr_u21BE3, spr_u21BE2);
				num = 2;
			}
		}
	}

	// Token: 0x0400188D RID: 6285
	private spr\u21BE ᜀ;

	// Token: 0x020003FB RID: 1019
	internal class ᜀ : sprᢿ
	{
		// Token: 0x060019C6 RID: 6598 RVA: 0x0014B214 File Offset: 0x0014A214
		public spr\u250B ᜂ(spr\u250B A_0)
		{
			int num = 12;
			for (;;)
			{
				A_0.ᜀ(this);
				spr\u250B spr_u250B = this.ᜁ.Pop() as spr\u250B;
				if (spr_u250B != null)
				{
					return spr_u250B;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_004E;
				}
			}
			IL_004E:
			if (false)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("\ud989\uf88bﲍ\ue58f\uf191\ue093\ue395\uea97ﾙ벛\uf19d욟芡\uf4a3향\uf8a7쮩쮫쮭邯\uddb1횳\udcb5\uddb7\ud9b9좻麽\ua9bf뇁\ue4c3\ua8c5Ꟈ뻉\ueccb룍뇏뻑뷓닕", num));
		}

		// Token: 0x060019C7 RID: 6599 RVA: 0x0014B28C File Offset: 0x0014A28C
		public override void ᜀ(spr\u250B A_0)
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
			this.ᜆ = new spr\u250B(A_0.ᜅ(), A_0.ᜁ());
			this.ᜁ.Push(this.ᜆ);
			this.ᜃ = A_0.ᜁ();
		}

		// Token: 0x060019C8 RID: 6600 RVA: 0x0014B2FC File Offset: 0x0014A2FC
		public override void ᜁ(spr\u250B A_0)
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

		// Token: 0x060019C9 RID: 6601 RVA: 0x0014B338 File Offset: 0x0014A338
		public override void ᜀ(spr\u24A6 A_0)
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
			this.ᜂ.Push(spr\u25FD.ᜀ(A_0.ᜀ(), null) ? A_0.ᜀ() : new spr\u25FD(1f, 0f, 0f, 1f, 0f, 0f));
			spr\u24A6 spr_u24A = new spr\u24A6();
			spr_u24A.ᜀ(A_0.ᜀ());
			spr_u24A.ᜀ(A_0.ᜃ());
			((spr\u248A)this.ᜁ.Peek()).ᜁ(spr_u24A);
			this.ᜁ.Push(spr_u24A);
		}

		// Token: 0x060019CA RID: 6602 RVA: 0x0014B3FC File Offset: 0x0014A3FC
		public override void ᜁ(spr\u24A6 A_0)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_006E:
				num = 0;
				break;
			default:
				if (false)
				{
				}
				num = 1;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0076;
				case 2:
					goto IL_0058;
				}
				if (this.ᜂ.Count <= 0)
				{
					goto IL_0078;
				}
				num = 2;
			}
			IL_0058:
			if (true)
			{
			}
			this.ᜂ.Pop();
			goto IL_006E;
			IL_0076:
			IL_0078:
			this.ᜁ.Pop();
		}

		// Token: 0x060019CB RID: 6603 RVA: 0x0014B490 File Offset: 0x0014A490
		private spr\u25FD ᜀ()
		{
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				spr\u25FD spr_u25FD = new spr\u25FD(1f, 0f, 0f, 1f, 0f, 0f);
				IEnumerator enumerator = this.ᜂ.GetEnumerator();
				try
				{
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0094;
					default:
						if (false)
						{
						}
						num = 2;
						break;
					}
					for (;;)
					{
						IL_0079:
						switch (num)
						{
						case 0:
						{
							if (!enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							spr\u25FD spr_u25FD2 = (spr\u25FD)enumerator.Current;
							spr_u25FD.ᜀ(spr_u25FD2, MatrixOrder.Append);
							num = 4;
							continue;
						}
						case 1:
							num = 3;
							continue;
						case 3:
							goto IL_00DA;
						}
						break;
					}
					goto IL_00B5;
					IL_00DA:
					return spr_u25FD;
					IL_0094:
					IL_00B5:
					num = 0;
					goto IL_0079;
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
								goto IL_0120;
							case 2:
								goto IL_011E;
							}
							break;
						}
					}
					IL_011E:
					IL_0120:;
				}
				return spr_u25FD;
			}
			}
		}

		// Token: 0x060019CC RID: 6604 RVA: 0x0014B5D0 File Offset: 0x0014A5D0
		public override void ᜀ(spr\u23EB A_0)
		{
			switch (0)
			{
			default:
			{
				int num = 4;
				sprᝊ sprᝊ;
				PointF pointF;
				for (;;)
				{
					float num2;
					int num3;
					float num4;
					float num6;
					spr\u25FD spr_u25FD;
					float num7;
					float num8;
					sprℨ.ᜀ ᜀ;
					SizeF sizeF2;
					float num10;
					float num11;
					switch (num)
					{
					case 0:
						goto IL_0158;
					case 1:
						goto IL_02F9;
					case 2:
						if (num2 != 0f)
						{
							num = 10;
							continue;
						}
						goto IL_0109;
					case 3:
						if (num3 == 0)
						{
							num = 17;
							continue;
						}
						goto IL_05FD;
					case 5:
						if (A_0.ᜐ().ᜊ() != null)
						{
							num = 7;
							continue;
						}
						goto IL_033E;
					case 6:
					{
						SizeF sizeF = A_0.\u1713();
						num = 37;
						continue;
					}
					case 7:
						sprᝊ = new sprᝊ(num4, A_0.ᜐ().ᜂ(), A_0.ᜐ().ᜊ());
						num = 0;
						continue;
					case 8:
						return;
					case 9:
						goto IL_02F9;
					case 10:
						num = 3;
						continue;
					case 11:
					{
						float num5 = 1f - (num6 - sprᝊ.ᜐ()) / sprᝊ.ᜐ();
						A_0.ᜀ(new SizeF(Math.Abs(spr_u25FD.ᜏ() * num7 * num5), A_0.\u1713().Height));
						num = 44;
						continue;
					}
					case 12:
					{
						float num9;
						num8 = num9;
						num = 16;
						continue;
					}
					case 13:
					{
						if (num3 >= ᜀ.ᜀ())
						{
							num = 11;
							continue;
						}
						num8 = 0f;
						float num9 = ᜀ.ᜁ(num3);
						num = 25;
						continue;
					}
					case 14:
						goto IL_03C9;
					case 15:
						A_0.ᜀ(this.ᜀ());
						num = 39;
						continue;
					case 16:
						goto IL_0127;
					case 17:
						pointF = new PointF(pointF.X + Math.Abs(spr_u25FD.ᜏ() * num2), pointF.Y);
						num = 28;
						continue;
					case 18:
						if (sizeF2.Width / A_0.\u1713().Width > 2f)
						{
							num = 34;
							continue;
						}
						num = 46;
						continue;
					case 19:
						sprᝊ.ᜀ(num10);
						num = 1;
						continue;
					case 20:
						num8 += num2;
						num = 42;
						continue;
					case 21:
						if (num3 == ᜀ.ᜀ() - 1)
						{
							num = 20;
							continue;
						}
						goto IL_0109;
					case 22:
						goto IL_0158;
					case 23:
						goto IL_02AE;
					case 24:
						goto IL_02F9;
					case 25:
					{
						float num9;
						if (num9 > 0f)
						{
							num = 12;
							continue;
						}
						num8 = A_0.ᜐ().ᜃ(A_0.\u1712()[num3].ToString()).Width;
						num = 35;
						continue;
					}
					case 26:
						ᜀ = new sprℨ.ᜀ(A_0.ᜇ());
						num7 = 0f;
						num3 = 0;
						num = 30;
						continue;
					case 27:
						num = 5;
						continue;
					case 28:
						goto IL_05FD;
					case 29:
						if ((double)num11 <= 0.75)
						{
							num = 32;
							continue;
						}
						sprᝊ.ᜀ(num10 + 1f);
						num = 9;
						continue;
					case 30:
						goto IL_03C9;
					case 31:
						if (sprᝊ.ᜐ() == 0f)
						{
							num = 8;
							continue;
						}
						num = 48;
						continue;
					case 32:
						sprᝊ.ᜀ(num10 + 0.5f);
						num = 24;
						continue;
					case 33:
						goto IL_02C2;
					case 34:
						A_0.ᜀ(sizeF2);
						num = 43;
						continue;
					case 35:
						if (true)
						{
						}
						goto IL_0127;
					case 36:
						A_0.ᜀ(new SizeF(A_0.\u1713().Width, sizeF2.Height));
						num = 41;
						continue;
					case 37:
					{
						SizeF sizeF;
						if (sizeF.Height == 0f)
						{
							num = 23;
							continue;
						}
						num = 18;
						continue;
					}
					case 38:
					{
						if (A_0.ᜇ() != null)
						{
							num = 26;
							continue;
						}
						sizeF2 = sprᝊ.ᜃ(A_0.\u1712());
						SizeF sizeF3 = A_0.\u1713();
						num = 40;
						continue;
					}
					case 39:
						goto IL_058D;
					case 40:
					{
						SizeF sizeF3;
						if (sizeF3.Width != 0f)
						{
							num = 6;
							continue;
						}
						goto IL_02AE;
					}
					case 41:
						goto IL_02F4;
					case 42:
						goto IL_0109;
					case 43:
						goto IL_0236;
					case 44:
						goto IL_073F;
					case 45:
						if (this.ᜅ.ᜇ())
						{
							num = 27;
							continue;
						}
						goto IL_033E;
					case 46:
						if (sizeF2.Height / A_0.\u1713().Height > 2f)
						{
							num = 36;
							continue;
						}
						goto IL_0744;
					case 47:
						goto IL_058D;
					case 48:
						IL_028C:
						if ((double)num11 <= 0.25)
						{
							num = 19;
							continue;
						}
						num = 29;
						continue;
					}
					if (spr\u25FD.ᜁ(A_0.ᜃ(), null))
					{
						num = 15;
						continue;
					}
					A_0.ᜃ().ᜀ(new spr\u25FD(1f, 0f, 0f, -1f, 0f, 0f), MatrixOrder.Prepend);
					A_0.ᜃ().ᜀ(this.ᜀ(), MatrixOrder.Append);
					num = 47;
					continue;
					IL_0109:
					num7 += num8;
					num3++;
					num = 14;
					continue;
					IL_0127:
					num2 = ᜀ.ᜂ(num3);
					num = 2;
					continue;
					IL_0158:
					num10 = (float)Math.Floor((double)sprᝊ.ᜐ());
					num6 = sprᝊ.ᜐ();
					num11 = sprᝊ.ᜐ() - num10;
					num = 31;
					continue;
					IL_03C9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_028C;
					default:
						if (false)
						{
						}
						num = 13;
						continue;
					}
					IL_02AE:
					A_0.ᜀ(sizeF2);
					num = 33;
					continue;
					IL_02F9:
					num = 38;
					continue;
					IL_033E:
					sprᝊ = spr\u1ABE.ᜁ().ᜀ(A_0.ᜐ().ᜀ(), num4, A_0.ᜐ().ᜂ());
					num = 22;
					continue;
					IL_058D:
					spr_u25FD = A_0.ᜃ();
					pointF = A_0.ᜃ().ᜀ(A_0.ᜀ());
					num4 = (Math.Abs(spr_u25FD.ᜏ()) + Math.Abs(spr_u25FD.ᜌ())) / 2f * A_0.ᜐ().ᜐ();
					num = 45;
					continue;
					IL_05FD:
					num = 21;
				}
				return;
				IL_0236:
				IL_02C2:
				IL_02F4:
				IL_073F:
				IL_0744:
				spr\u23EB spr_u23EB = new spr\u23EB(sprᝊ, A_0.\u1714(), A_0.ᜌ(), pointF, A_0.\u1712(), A_0.\u1713(), A_0.ᜊ());
				this.ᜆ.ᜁ(spr_u23EB);
				return;
			}
			}
		}

		// Token: 0x060019CD RID: 6605 RVA: 0x0014BD58 File Offset: 0x0014AD58
		public override void ᜀ(spr\u1B70 A_0)
		{
			spr\u1B70 spr_u1B;
			for (;;)
			{
				spr_u1B = new spr\u1B70(A_0.ᜆ());
				spr_u1B.ᜀ(A_0.ᜃ());
				spr_u1B.ᜀ(A_0.ᜅ());
				spr_u1B.ᜀ(A_0.ᜇ());
				spr_u1B.ᜀ(A_0.ᜂ());
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						spr_u1B.ᜀ(new spr\u25FD(1f, 0f, 0f, 1f, 0f, 0f));
						num = 2;
						continue;
					case 1:
						if (!spr\u25FD.ᜁ(spr_u1B.ᜂ(), null))
						{
							goto IL_00D7;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num = 0;
							continue;
						}
						break;
					case 2:
						goto IL_00D5;
					}
					break;
				}
			}
			IL_00D5:
			IL_00D7:
			((spr\u248A)this.ᜁ.Peek()).ᜁ(spr_u1B);
			this.ᜁ.Push(spr_u1B);
		}

		// Token: 0x060019CE RID: 6606 RVA: 0x0014BE60 File Offset: 0x0014AE60
		public override void ᜂ(spr\u1B70 A_0)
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
			this.ᜁ.Pop();
		}

		// Token: 0x060019CF RID: 6607 RVA: 0x0014BEA8 File Offset: 0x0014AEA8
		public override void ᜀ(spr\u1926 A_0)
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
			spr\u1926 spr_u = new spr\u1926();
			spr_u.ᜀ(A_0.ᜁ());
			((spr\u248A)this.ᜁ.Peek()).ᜁ(spr_u);
			this.ᜁ.Push(spr_u);
		}

		// Token: 0x060019D0 RID: 6608 RVA: 0x0014BF18 File Offset: 0x0014AF18
		public override void ᜁ(spr\u1926 A_0)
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
			this.ᜁ.Pop();
		}

		// Token: 0x060019D1 RID: 6609 RVA: 0x0014BF60 File Offset: 0x0014AF60
		public override void ᜀ(sprᴎ A_0)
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
			((spr\u248A)this.ᜁ.Peek()).ᜁ(A_0);
		}

		// Token: 0x060019D2 RID: 6610 RVA: 0x0014BFB4 File Offset: 0x0014AFB4
		public override void ᜀ(spr\u17F0 A_0)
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
			((spr\u248A)this.ᜁ.Peek()).ᜁ(A_0);
		}

		// Token: 0x060019D3 RID: 6611 RVA: 0x0014C008 File Offset: 0x0014B008
		private Bitmap ᜀ(int A_0, int A_1, PixelFormat A_2, spr\u25FD A_3, int A_4)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00C3:
				goto IL_0072;
			default:
				if (false)
				{
				}
				goto IL_0038;
			}
			int num;
			int num2;
			Bitmap bitmap;
			int num3;
			for (;;)
			{
				IL_001E:
				switch (num)
				{
				case 0:
					if (num2 != A_1)
					{
						num = 2;
						continue;
					}
					return bitmap;
				case 1:
					num = 0;
					continue;
				case 2:
					goto IL_00C3;
				case 3:
					return bitmap;
				case 4:
					if (num3 == A_0)
					{
						num = 1;
						continue;
					}
					goto IL_0072;
				}
				goto IL_0038;
			}
			return bitmap;
			IL_0038:
			if (true)
			{
			}
			num3 = A_0;
			num2 = A_1;
			bitmap = this.ᜀ(ref num3, ref num2, A_2, A_4);
			num = 4;
			goto IL_001E;
			IL_0072:
			A_3.ᜁ(new spr\u25FD((float)num3 / (float)A_0, 0f, 0f, (float)num2 / (float)A_1, 0f, 0f));
			num = 3;
			goto IL_001E;
		}

		// Token: 0x060019D4 RID: 6612 RVA: 0x0014C0DC File Offset: 0x0014B0DC
		private Bitmap ᜀ(ref int A_0, ref int A_1, PixelFormat A_2, int A_3)
		{
			Bitmap bitmap;
			try
			{
				bitmap = new Bitmap(A_0, A_1, A_2);
			}
			catch (Exception ex)
			{
				if (this.ᜄ)
				{
					if (true)
					{
					}
					if (A_3 > 0)
					{
						while (!(ex is OutOfMemoryException))
						{
							if (!(ex is ArgumentException))
							{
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
								goto IL_0057;
							}
						}
						IL_0057:
						A_0 = (int)((float)A_0 * 0.6666667f);
						A_1 = (int)((float)A_1 * 0.6666667f);
						return this.ᜀ(ref A_0, ref A_1, A_2, --A_3);
					}
				}
				IL_0082:
				throw;
			}
			return bitmap;
		}

		// Token: 0x060019D5 RID: 6613 RVA: 0x0014C188 File Offset: 0x0014B188
		public void ᜁ(spr\u1DB3 A_0)
		{
			try
			{
				switch (0)
				{
				default:
					for (;;)
					{
						spr\u25FD spr_u25FD = this.ᜀ();
						spr\u25FD spr_u25FD2 = new spr\u25FD(1f, 0f, 0f, -1f, 0f, 0f);
						Matrix matrix = new Matrix(spr_u25FD.ᜏ(), -spr_u25FD.\u1712(), -spr_u25FD.\u1714(), spr_u25FD.ᜌ(), 0f, 0f);
						matrix.Multiply(new Matrix(spr_u25FD2.ᜏ(), spr_u25FD2.\u1712(), spr_u25FD2.\u1714(), spr_u25FD2.ᜌ(), 0f, 0f));
						matrix.Multiply(new Matrix(1f / A_0.ᜂ().Width, 0f, 0f, -1f / A_0.ᜂ().Height, 0f, 0f));
						RectangleF rectangleF = new RectangleF(0f, 0f, A_0.ᜂ().Width, A_0.ᜂ().Height);
						PointF[] array = new PointF[]
						{
							new PointF(rectangleF.Left, rectangleF.Top),
							new PointF(rectangleF.Right, rectangleF.Top),
							new PointF(rectangleF.Left, rectangleF.Bottom),
							new PointF(rectangleF.Right, rectangleF.Bottom)
						};
						float num = 0f;
						float num2 = 0f;
						float num3 = 0f;
						float num4 = 0f;
						Matrix matrix2 = new Matrix(spr_u25FD.ᜏ(), -spr_u25FD.\u1712(), -spr_u25FD.\u1714(), spr_u25FD.ᜌ(), 0f, 0f);
						matrix2.TransformPoints(array);
						PointF[] array2 = array;
						int num5 = 0;
						int num6 = 7;
						for (;;)
						{
							bool flag;
							float num7;
							float num8;
							bool flag2;
							Image image;
							spr\u25FD spr_u25FD3;
							Bitmap bitmap;
							float num19;
							switch (num6)
							{
							case 0:
								if (spr_u25FD.ᜌ() < 0f)
								{
									num6 = 11;
									continue;
								}
								goto IL_066B;
							case 1:
								flag = matrix.Elements[2] != 0f;
								goto IL_0521;
							case 2:
								if (matrix.Elements[1] != 0f)
								{
									num6 = 12;
									continue;
								}
								num6 = 10;
								continue;
							case 3:
								goto IL_066B;
							case 4:
							{
								num7 = Math.Abs(num3 - num);
								num8 = Math.Abs(num4 - num2);
								array = new PointF[]
								{
									new PointF(rectangleF.Left, rectangleF.Top),
									new PointF(rectangleF.Right, rectangleF.Top),
									new PointF(rectangleF.Left, rectangleF.Bottom),
									new PointF(rectangleF.Right, rectangleF.Bottom)
								};
								matrix.TransformPoints(array);
								num = 0f;
								num2 = 0f;
								num3 = 0f;
								num4 = 0f;
								PointF[] array3 = array;
								int num9 = 0;
								num6 = 5;
								continue;
							}
							case 5:
								goto IL_040D;
							case 6:
							{
								float num10 = Math.Abs(num3 - num);
								float num11 = Math.Abs(num4 - num2);
								float num12 = Math.Max(A_0.ᜂ().Width, A_0.ᜂ().Height) / Math.Max(num10, num11);
								float num13 = num10 * num12;
								float num14 = num11 * num12;
								int num15 = (int)Math.Ceiling((double)num13);
								int num16 = (int)Math.Ceiling((double)num14);
								float num17 = (float)num15 / num13;
								float num18 = (float)num16 / num14;
								num6 = 2;
								continue;
							}
							case 7:
								goto IL_02AA;
							case 8:
							{
								int num15;
								int num16;
								bitmap = this.ᜀ(num15, num16, (!flag2 && image.PixelFormat == PixelFormat.Format24bppRgb) ? PixelFormat.Format24bppRgb : PixelFormat.Format32bppArgb, spr_u25FD3, 5);
								Graphics graphics = Graphics.FromImage(bitmap);
								float num12;
								float num17;
								float num18;
								matrix.Multiply(new Matrix(num12 * spr_u25FD3.ᜏ() * num17, 0f, 0f, num12 * spr_u25FD3.ᜌ() * num18, 0f, 0f));
								float[] elements = matrix.Elements;
								graphics.Transform = new Matrix(elements[0], elements[1], elements[2], elements[3], -num * num12 * spr_u25FD3.ᜏ() * num17, -num2 * num12 * spr_u25FD3.ᜌ() * num18);
								graphics.DrawImage(image, 0, 0);
								num19 = 0f;
								num6 = 0;
								continue;
							}
							case 9:
								goto IL_040D;
							case 10:
								flag = false;
								goto IL_0521;
							case 11:
								goto IL_0656;
							case 12:
								num6 = 1;
								continue;
							case 13:
							{
								if (num5 >= array2.Length)
								{
									num6 = 4;
									continue;
								}
								PointF pointF = array2[num5];
								num = Math.Min(num, pointF.X);
								num2 = Math.Min(num2, pointF.Y);
								num3 = Math.Max(num3, pointF.X);
								num4 = Math.Max(num4, pointF.Y);
								num5++;
								num6 = 14;
								continue;
							}
							case 14:
								goto IL_02AA;
							case 15:
								goto IL_06CD;
							case 16:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0656;
								default:
								{
									if (false)
									{
									}
									PointF[] array3;
									int num9;
									if (num9 >= array3.Length)
									{
										num6 = 6;
										continue;
									}
									PointF pointF2 = array3[num9];
									num = Math.Min(num, pointF2.X);
									num2 = Math.Min(num2, pointF2.Y);
									num3 = Math.Max(num3, pointF2.X);
									num4 = Math.Max(num4, pointF2.Y);
									num9++;
									num6 = 9;
									continue;
								}
								}
								break;
							}
							break;
							IL_02AA:
							num6 = 13;
							continue;
							IL_040D:
							num6 = 16;
							continue;
							IL_0521:
							flag2 = flag;
							image = this.ᜀ(A_0.ᜅ(), flag2);
							spr_u25FD3 = new spr\u25FD(1f, 0f, 0f, 1f, 0f, 0f);
							num6 = 8;
							continue;
							IL_0656:
							num19 = -num8;
							num6 = 3;
							continue;
							IL_066B:
							spr\u1DB3 spr_u1DB = new spr\u1DB3(new PointF(spr_u25FD.ᜊ() - spr_u25FD.\u1712() + num, spr_u25FD.ᜍ() - spr_u25FD.ᜌ() + num2 + num19), new SizeF(num7, num8), this.ᜀ(bitmap));
							((spr\u248A)this.ᜁ.Peek()).ᜁ(spr_u1DB);
							num6 = 15;
						}
					}
					IL_06CD:
					break;
				}
			}
			catch (Exception ex)
			{
				if (!(ex is OutOfMemoryException))
				{
					if (!(ex is ArgumentException))
					{
						goto IL_06F0;
					}
				}
				A_0.ᜀ(null);
				IL_06F0:
				throw;
			}
			if (true)
			{
			}
		}

		// Token: 0x060019D6 RID: 6614 RVA: 0x0014C8B8 File Offset: 0x0014B8B8
		private Image ᜀ(byte[] A_0, bool A_1)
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
			Image image = Image.FromStream(new MemoryStream(A_0));
			Image image2 = new Bitmap(image.Width, image.Height, (!A_1 && image.PixelFormat == PixelFormat.Format24bppRgb) ? PixelFormat.Format24bppRgb : PixelFormat.Format32bppArgb);
			Graphics graphics = Graphics.FromImage(image2);
			graphics.DrawImage(image, 0, 0, image.Width, image.Height);
			return image2;
		}

		// Token: 0x060019D7 RID: 6615 RVA: 0x0014C950 File Offset: 0x0014B950
		private byte[] ᜀ(Bitmap A_0)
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
			MemoryStream memoryStream;
			for (;;)
			{
				memoryStream = new MemoryStream();
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						A_0.Save(memoryStream, ImageFormat.Jpeg);
						num = 2;
						continue;
					case 1:
						if (A_0.PixelFormat == PixelFormat.Format24bppRgb)
						{
							num = 0;
							continue;
						}
						A_0.Save(memoryStream, ImageFormat.Png);
						num = 3;
						continue;
					case 2:
						goto IL_008D;
					case 3:
						goto IL_0077;
					}
					break;
				}
			}
			IL_0077:
			IL_008D:
			if (true)
			{
			}
			return memoryStream.ToArray();
		}

		// Token: 0x060019D8 RID: 6616 RVA: 0x0014C9FC File Offset: 0x0014B9FC
		public override void ᜀ(spr\u1DB3 A_0)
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
			this.ᜁ(A_0);
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x0014CA40 File Offset: 0x0014BA40
		public override void ᜀ(sprὒ A_0)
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
			((spr\u248A)this.ᜁ.Peek()).ᜁ(A_0);
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x0014CA94 File Offset: 0x0014BA94
		public override void ᜀ(sprᠼ A_0)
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
			((spr\u248A)this.ᜁ.Peek()).ᜁ(A_0);
		}

		// Token: 0x060019DB RID: 6619 RVA: 0x0014CAE8 File Offset: 0x0014BAE8
		public override void ᜀ(sprᶏ A_0)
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
			((spr\u248A)this.ᜁ.Peek()).ᜁ(A_0);
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x0014CB3C File Offset: 0x0014BB3C
		public override void ᜀ(sprℎ A_0)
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
			((spr\u248A)this.ᜁ.Peek()).ᜁ(A_0);
		}

		// Token: 0x060019DD RID: 6621 RVA: 0x0014CB90 File Offset: 0x0014BB90
		public override void ᜀ(sprṇ A_0)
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
			((spr\u248A)this.ᜁ.Peek()).ᜁ(A_0);
		}

		// Token: 0x0400188E RID: 6286
		private new const float ᜀ = 0.6666667f;

		// Token: 0x0400188F RID: 6287
		private new Stack ᜁ = new Stack();

		// Token: 0x04001890 RID: 6288
		private new Stack ᜂ = new Stack();

		// Token: 0x04001891 RID: 6289
		private float ᜃ;

		// Token: 0x04001892 RID: 6290
		internal bool ᜄ = true;

		// Token: 0x04001893 RID: 6291
		internal spr\u25AB ᜅ;

		// Token: 0x04001894 RID: 6292
		internal spr\u250B ᜆ;
	}
}
