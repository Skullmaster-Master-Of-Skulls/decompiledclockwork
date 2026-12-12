using System;
using System.IO;

// Token: 0x02000A8D RID: 2701
internal class sprᨅ : Stream
{
	// Token: 0x060054A7 RID: 21671 RVA: 0x004416D4 File Offset: 0x004406D4
	public sprᨅ(Stream A_0, int A_1, int A_2, int A_3, int A_4)
		: this(A_0)
	{
		if (A_1 != 1)
		{
			this.ᜋ = new sprḽ(this, A_1, A_2, A_3, A_4);
		}
		else
		{
			this.ᜋ = null;
		}
		this.\u1712.ᜀ = null;
		this.\u1713.ᜀ = null;
	}

	// Token: 0x060054A8 RID: 21672 RVA: 0x00441724 File Offset: 0x00440724
	public sprᨅ(Stream A_0)
	{
		this.ᜇ = A_0;
	}

	// Token: 0x060054A9 RID: 21673 RVA: 0x0044176C File Offset: 0x0044076C
	internal void ᜀ(sprᨅ.ErrorBehaviorEnum A_0)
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
		this.ᜊ = A_0;
	}

	// Token: 0x060054AA RID: 21674 RVA: 0x004417B0 File Offset: 0x004407B0
	public void ᜆ()
	{
		for (;;)
		{
			this.ᜍ = 0;
			this.ᜎ = 0;
			this.ᜏ = 0;
			this.ᜐ = 0;
			this.\u1714 = false;
			this.\u1716 = true;
			this.\u1717 = true;
			int num = 1;
			for (;;)
			{
				int num2;
				int num3;
				switch (num)
				{
				case 0:
					goto IL_018D;
				case 1:
					if (this.ᜇ.CanSeek)
					{
						num = 2;
						continue;
					}
					goto IL_0094;
				case 2:
					this.ᜇ.Seek(0L, SeekOrigin.Begin);
					num = 11;
					continue;
				case 3:
					return;
				case 4:
					if (((num2 << 8) + num3) % 31 != 0)
					{
						num = 7;
						continue;
					}
					num = 8;
					continue;
				case 5:
					if ((num2 & 15) != 8)
					{
						num = 9;
						continue;
					}
					num = 4;
					continue;
				case 6:
					if (num3 == -1)
					{
						num = 0;
						continue;
					}
					num = 5;
					continue;
				case 7:
					return;
				case 8:
					goto IL_00F1;
				case 9:
					return;
				case 10:
					if (true)
					{
					}
					if (num2 != -1)
					{
						num = 12;
						continue;
					}
					return;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F1;
					default:
						if (false)
						{
						}
						goto IL_0094;
					}
					break;
				case 12:
					num = 6;
					continue;
				}
				break;
				IL_0094:
				this.\u1716 = (this.\u1717 = true);
				num2 = this.ᜇ.ReadByte();
				num3 = this.ᜇ.ReadByte();
				num = 10;
				continue;
				IL_00F1:
				if ((num3 & 32) == 0)
				{
					goto IL_01B1;
				}
				num = 3;
			}
		}
		return;
		IL_018D:
		return;
		IL_01B1:
		this.\u1717 = false;
	}

	// Token: 0x060054AB RID: 21675 RVA: 0x00441978 File Offset: 0x00440978
	public int ᜉ()
	{
		int num3;
		try
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					if (this.\u1716)
					{
						num = 5;
						continue;
					}
					goto IL_0052;
				case 2:
					goto IL_00E5;
				case 3:
					goto IL_0098;
				case 4:
					goto IL_0140;
				case 5:
					num = 6;
					continue;
				case 6:
					if (this.\u1717)
					{
						num = 11;
						continue;
					}
					goto IL_0052;
				case 7:
					goto IL_0093;
				case 8:
					if (this.ᜎ != 0)
					{
						num = 9;
						continue;
					}
					num = 1;
					continue;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0093;
					default:
					{
						if (false)
						{
						}
						int num2 = (int)this.ᜌ[this.ᜍ];
						this.ᜍ = (this.ᜍ + 1) & 32767;
						this.ᜎ--;
						num3 = num2;
						num = 4;
						continue;
					}
					}
					break;
				case 10:
					num3 = this.ᜋ.ᜂ();
					num = 7;
					continue;
				case 11:
					num3 = -1;
					num = 2;
					continue;
				}
				if (this.ᜋ != null)
				{
					num = 10;
					continue;
				}
				goto IL_0098;
				IL_0052:
				this.ᜃ();
				num = 3;
				continue;
				IL_0098:
				num = 8;
			}
			IL_0093:
			IL_00E5:
			IL_0140:;
		}
		catch
		{
			throw;
		}
		if (true)
		{
		}
		return num3;
	}

	// Token: 0x060054AC RID: 21676 RVA: 0x00441AFC File Offset: 0x00440AFC
	public int ᜍ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				if (this.\u1716)
				{
					num = 8;
					continue;
				}
				goto IL_0046;
			case 1:
				if (this.ᜎ != 0)
				{
					num = 3;
					continue;
				}
				num = 0;
				continue;
			case 3:
				goto IL_00C3;
			case 4:
				if (this.\u1717)
				{
					num = 6;
					continue;
				}
				goto IL_0046;
			case 5:
				goto IL_0044;
			case 6:
				return -1;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					goto IL_00A5;
				}
				break;
			case 8:
				num = 4;
				continue;
			}
			IL_0034:
			if (this.ᜋ != null)
			{
				num = 5;
				continue;
			}
			goto IL_00A5;
			goto IL_0034;
			IL_0046:
			this.ᜃ();
			num = 7;
			continue;
			IL_00A5:
			num = 1;
		}
		IL_0044:
		return this.ᜋ.ᜁ();
		IL_00C3:
		return (int)this.ᜌ[this.ᜍ];
	}

	// Token: 0x060054AD RID: 21677 RVA: 0x00441C0C File Offset: 0x00440C0C
	public int ᜄ()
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
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 1:
					if (this.\u1717)
					{
						num = 4;
						continue;
					}
					goto IL_004E;
				case 2:
					if (true)
					{
					}
					if (this.ᜎ != 0)
					{
						num = 7;
						continue;
					}
					num = 3;
					continue;
				case 3:
					if (this.\u1716)
					{
						num = 6;
						continue;
					}
					goto IL_004E;
				case 4:
					return -1;
				case 6:
					num = 1;
					continue;
				case 7:
					goto IL_00A4;
				}
				goto IL_004C;
				IL_004E:
				this.ᜃ();
				num = 0;
				continue;
				IL_0084:
				num = 2;
				continue;
				IL_004C:
				goto IL_0084;
			}
			IL_00A4:
			break;
		}
		}
		int num2 = (int)this.ᜌ[this.ᜍ];
		this.ᜍ = (this.ᜍ + 1) & 32767;
		this.ᜎ--;
		return num2;
	}

	// Token: 0x060054AE RID: 21678 RVA: 0x00441D10 File Offset: 0x00440D10
	private void ᜃ()
	{
		switch (0)
		{
		default:
		{
			int num = 27;
			int num3;
			int num6;
			for (;;)
			{
				int num2;
				int num4;
				int num5;
				int num7;
				int num8;
				switch (num)
				{
				case 0:
					num = 29;
					continue;
				case 1:
					goto IL_0116;
				case 2:
					goto IL_025D;
				case 3:
					goto IL_02EA;
				case 4:
					num = 16;
					continue;
				case 5:
					if (num2 >= num3)
					{
						num = 32;
						continue;
					}
					num = 23;
					continue;
				case 6:
					goto IL_032E;
				case 7:
					goto IL_04C0;
				case 8:
					num = 36;
					continue;
				case 9:
					this.\u1716 = true;
					num = 22;
					continue;
				case 10:
					num4 = this.\u1715;
					goto IL_03A2;
				case 11:
					if ((num5 = this.ᜀ(num5)) != -1)
					{
						num = 7;
						continue;
					}
					goto IL_0539;
				case 12:
					this.\u1716 = (this.\u1717 = true);
					num = 20;
					continue;
				case 13:
					num5 = sprᨅ.\u171A[num6].ᜀ;
					num = 19;
					continue;
				case 14:
					goto IL_00F6;
				case 15:
					goto IL_0283;
				case 16:
					if (!this.ᜂ())
					{
						num = 3;
						continue;
					}
					goto IL_0476;
				case 17:
					if (num7 >= num3)
					{
						num = 1;
						continue;
					}
					this.ᜌ[num2] = this.ᜌ[num8];
					num2 = (num2 + 1) & 32767;
					num8 = (num8 + 1) & 32767;
					num7++;
					num = 28;
					continue;
				case 18:
					if (this.\u1714)
					{
						num = 8;
						continue;
					}
					num = 24;
					continue;
				case 19:
					if (num5 > 0)
					{
						num = 39;
						continue;
					}
					goto IL_04C0;
				case 20:
					goto IL_01AE;
				case 21:
					goto IL_0258;
				case 22:
					goto IL_04BB;
				case 23:
				{
					int num9;
					if ((num9 = this.ᜇ.ReadByte()) == -1)
					{
						num = 12;
						continue;
					}
					this.ᜌ[num8] = (byte)(num9 & 255);
					num2++;
					num8 = (num8 + 1) & 32767;
					num = 35;
					continue;
				}
				case 24:
					if (this.\u1715 >= 32768)
					{
						num = 31;
						continue;
					}
					num = 10;
					continue;
				case 25:
					num = 33;
					continue;
				case 26:
					if (num6 == 256)
					{
						if (true)
						{
						}
						num = 21;
						continue;
					}
					num6 -= 257;
					num5 = sprᨅ.\u1719[num6].ᜀ;
					num = 37;
					continue;
				case 28:
					goto IL_00F6;
				case 29:
					if ((num5 = this.ᜀ(num5)) != -1)
					{
						num = 15;
						continue;
					}
					goto IL_0539;
				case 30:
					if ((num6 = this.ᜀ(this.\u1713)) != -1)
					{
						num = 13;
						continue;
					}
					goto IL_0539;
				case 31:
					num = 38;
					continue;
				case 32:
					goto IL_01AE;
				case 33:
					if (num6 < 256)
					{
						num = 6;
						continue;
					}
					num = 26;
					continue;
				case 34:
					if (this.\u1715 == 0)
					{
						num = 9;
						continue;
					}
					return;
				case 35:
					goto IL_025D;
				case 36:
					if ((num6 = this.ᜀ(this.\u1712)) != -1)
					{
						num = 25;
						continue;
					}
					goto IL_0539;
				case 37:
					if (num5 > 0)
					{
						num = 0;
						continue;
					}
					goto IL_0283;
				case 38:
					num4 = 32768;
					goto IL_03A2;
				case 39:
					num = 11;
					continue;
				}
				if (this.\u1716)
				{
					num = 4;
					continue;
				}
				goto IL_0476;
				IL_00F6:
				num = 17;
				continue;
				IL_01AE:
				this.ᜎ = num2;
				this.\u1715 -= num3;
				num = 34;
				continue;
				IL_025D:
				num = 5;
				continue;
				IL_0283:
				num3 = sprᨅ.\u1719[num6].ᜁ + num5;
				num = 30;
				continue;
				IL_03A2:
				num3 = num4;
				num2 = 0;
				num8 = this.ᜍ;
				num = 2;
				continue;
				IL_0476:
				num = 18;
				continue;
				IL_04C0:
				int num10 = sprᨅ.\u171A[num6].ᜁ + num5;
				num2 = this.ᜍ;
				num8 = (this.ᜍ - num10) & 32767;
				num7 = 0;
				num = 14;
			}
			IL_0116:
			this.ᜎ = num3;
			return;
			IL_0258:
			goto IL_0333;
			IL_02EA:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0333:
				this.\u1716 = true;
				this.ᜎ = 0;
				return;
			default:
				if (false)
				{
				}
				return;
			}
			IL_032E:
			this.ᜌ[this.ᜍ] = (byte)num6;
			this.ᜎ = 1;
			return;
			IL_04BB:
			return;
			IL_0539:
			this.\u1716 = (this.\u1717 = true);
			this.ᜎ = 0;
			return;
		}
		}
	}

	// Token: 0x060054AF RID: 21679 RVA: 0x00442270 File Offset: 0x00441270
	private bool ᜂ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.\u1712.ᜀ = null;
				this.\u1713.ᜀ = null;
				int num = this.ᜀ(3);
				int num2 = 4;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						this.\u1714 = true;
						num2 = 15;
						continue;
					case 1:
						this.\u1717 = true;
						num2 = 20;
						continue;
					case 2:
						goto IL_018E;
					case 3:
						if ((num3 = this.ᜇ.ReadByte()) != -1)
						{
							num2 = 16;
							continue;
						}
						goto IL_02DC;
					case 4:
						if ((num & 1) != 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_0190;
					case 5:
						if ((num3 = this.ᜇ.ReadByte()) != -1)
						{
							num2 = 9;
							continue;
						}
						goto IL_02DC;
					case 6:
						goto IL_00C9;
					case 7:
						this.\u1714 = true;
						this.ᜁ();
						num2 = 6;
						continue;
					case 8:
						this.\u1715 = num3 & 255;
						num2 = 5;
						continue;
					case 9:
						this.\u1715 |= (num3 & 255) << 8;
						num2 = 3;
						continue;
					case 10:
						goto IL_0104;
					case 11:
					{
						int num4;
						num4 |= (num3 & 255) << 8;
						int num5 = ~this.\u1715 & 65535;
						this.ᜏ = 0;
						this.ᜐ = 0;
						num2 = 10;
						continue;
					}
					case 12:
						goto IL_0140;
					case 13:
						if (num == 1)
						{
							num2 = 7;
							continue;
						}
						num2 = 19;
						continue;
					case 14:
						if ((num3 = this.ᜇ.ReadByte()) != -1)
						{
							num2 = 11;
							continue;
						}
						goto IL_02DC;
					case 15:
						if (this.ᜀ())
						{
							num2 = 2;
							continue;
						}
						goto IL_02DC;
					case 16:
					{
						int num4 = num3 & 255;
						num2 = 14;
						continue;
					}
					case 17:
						if (num == 0)
						{
							num2 = 18;
							continue;
						}
						num2 = 13;
						continue;
					case 18:
						this.\u1714 = false;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0140;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 12;
							continue;
						}
						break;
					case 19:
						if (num == 2)
						{
							num2 = 0;
							continue;
						}
						goto IL_02DC;
					case 20:
						goto IL_0190;
					}
					break;
					IL_0140:
					if ((num3 = this.ᜇ.ReadByte()) != -1)
					{
						num2 = 8;
						continue;
					}
					goto IL_02DC;
					IL_0190:
					num >>= 1;
					num2 = 17;
				}
			}
			IL_00C9:
			IL_0104:
			IL_018E:
			this.\u1716 = false;
			return true;
			IL_02DC:
			this.\u1716 = (this.\u1717 = true);
			return false;
		}
	}

	// Token: 0x060054B0 RID: 21680 RVA: 0x0044256C File Offset: 0x0044156C
	private void ᜁ()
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
		this.\u1712.ᜀ = sprᨅ.\u171D.ᜀ;
		this.\u1712.ᜁ = sprᨅ.\u171D.ᜁ;
		this.\u1713.ᜀ = sprᨅ.\u171E.ᜀ;
		this.\u1713.ᜁ = sprᨅ.\u171E.ᜁ;
	}

	// Token: 0x060054B1 RID: 21681 RVA: 0x004425FC File Offset: 0x004415FC
	private bool ᜀ()
	{
		switch (0)
		{
		default:
		{
			sprᨅ.ᜂ ᜂ;
			int num4;
			int num5;
			for (;;)
			{
				int[] array = new int[19];
				ᜂ = default(sprᨅ.ᜂ);
				ᜂ.ᜀ = null;
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0285;
					case 1:
					{
						int num2;
						int num3;
						if (num2 + num3 > num4 + num5)
						{
							num = 19;
							continue;
						}
						goto IL_0615;
					}
					case 2:
						goto IL_0637;
					case 3:
					{
						int num6;
						if (num6 != -1)
						{
							num = 59;
							continue;
						}
						goto IL_06D9;
					}
					case 4:
						num = 28;
						continue;
					case 5:
						if ((num4 = this.ᜀ(5)) != -1)
						{
							num = 54;
							continue;
						}
						goto IL_06D9;
					case 6:
					{
						int num3;
						if ((num3 = this.ᜀ(3)) != -1)
						{
							num = 37;
							continue;
						}
						goto IL_06D9;
					}
					case 7:
					{
						this.ᜀ(array, 0, 19, ref ᜂ);
						int num7 = 0;
						int num3 = 0;
						int num2 = 0;
						num = 35;
						continue;
					}
					case 8:
						num = 23;
						continue;
					case 9:
						goto IL_0637;
					case 10:
						num = 55;
						continue;
					case 11:
					{
						int num3;
						if (num3 <= 0)
						{
							num = 8;
							continue;
						}
						int num2;
						this.ᜑ[num2++] = 0;
						num3--;
						num = 41;
						continue;
					}
					case 12:
						goto IL_0659;
					case 13:
						goto IL_0696;
					case 14:
					{
						int num3;
						if (num3 <= 0)
						{
							num = 46;
							continue;
						}
						int num2;
						this.ᜑ[num2++] = 0;
						num3--;
						num = 39;
						continue;
					}
					case 15:
						if ((num5 = this.ᜀ(5)) != -1)
						{
							num = 21;
							continue;
						}
						goto IL_06D9;
					case 16:
					{
						int num3;
						if (num3 <= 0)
						{
							num = 26;
							continue;
						}
						int num2;
						int num7;
						this.ᜑ[num2++] = num7;
						num3--;
						num = 48;
						continue;
					}
					case 17:
						goto IL_019D;
					case 18:
					{
						int num2 = 0;
						num = 17;
						continue;
					}
					case 19:
						num = 13;
						continue;
					case 20:
					{
						int num7 = 0;
						num = 52;
						continue;
					}
					case 21:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01B2;
						default:
							if (false)
							{
							}
							num5++;
							num = 31;
							continue;
						}
						break;
					case 22:
						num = 6;
						continue;
					case 23:
						goto IL_0637;
					case 24:
						goto IL_019D;
					case 25:
						goto IL_036D;
					case 26:
						num = 9;
						continue;
					case 27:
					{
						int num2 = 0;
						num = 34;
						continue;
					}
					case 28:
					{
						int num8;
						if (num8 == 16)
						{
							num = 10;
							continue;
						}
						num = 51;
						continue;
					}
					case 29:
					{
						int num8;
						if (num8 == 18)
						{
							num = 43;
							continue;
						}
						int num2;
						int num7 = (this.ᜑ[num2++] = num8);
						num = 2;
						continue;
					}
					case 30:
						goto IL_0637;
					case 31:
					{
						int num9;
						if ((num9 = this.ᜀ(4)) != -1)
						{
							num = 58;
							continue;
						}
						goto IL_06D9;
					}
					case 32:
					{
						int num8;
						if ((num8 = this.ᜀ(ᜂ)) != -1)
						{
							num = 4;
							continue;
						}
						goto IL_06D9;
					}
					case 33:
						if (num5 <= 30)
						{
							num = 36;
							continue;
						}
						goto IL_06D9;
					case 34:
						goto IL_036D;
					case 35:
						goto IL_0637;
					case 36:
						num = 60;
						continue;
					case 37:
					{
						int num3;
						num3 += 3;
						num = 38;
						continue;
					}
					case 38:
					{
						int num2;
						int num3;
						if (num2 + num3 <= num4 + num5)
						{
							num = 20;
							continue;
						}
						goto IL_06D9;
					}
					case 39:
						goto IL_0285;
					case 40:
						if (num4 <= 288)
						{
							num = 57;
							continue;
						}
						goto IL_06D9;
					case 41:
						goto IL_0152;
					case 42:
					{
						int num2;
						if (num2 >= num4 + num5)
						{
							num = 12;
							continue;
						}
						num = 32;
						continue;
					}
					case 43:
						num = 45;
						continue;
					case 44:
					{
						int num3;
						num3 += 3;
						num = 1;
						continue;
					}
					case 45:
					{
						int num3;
						if ((num3 = this.ᜀ(7)) != -1)
						{
							num = 53;
							continue;
						}
						goto IL_06D9;
					}
					case 46:
						num = 30;
						continue;
					case 47:
					{
						int num2;
						int num9;
						if (num2 >= num9)
						{
							num = 7;
							continue;
						}
						int num6 = (array[sprᨅ.\u1718[num2]] = this.ᜀ(3));
						num = 3;
						continue;
					}
					case 48:
						goto IL_0615;
					case 49:
					{
						int num2;
						if (num2 >= 19)
						{
							goto IL_01B2;
						}
						array[num2] = 0;
						num2++;
						num = 24;
						continue;
					}
					case 50:
					{
						int num2;
						int num3;
						if (num2 + num3 <= num4 + num5)
						{
							num = 56;
							continue;
						}
						goto IL_06D9;
					}
					case 51:
					{
						int num8;
						if (num8 == 17)
						{
							num = 22;
							continue;
						}
						num = 29;
						continue;
					}
					case 52:
						goto IL_0152;
					case 53:
					{
						int num3;
						num3 += 11;
						num = 50;
						continue;
					}
					case 54:
						num4 += 257;
						num = 15;
						continue;
					case 55:
					{
						int num3;
						if ((num3 = this.ᜀ(2)) != -1)
						{
							num = 44;
							continue;
						}
						goto IL_06D9;
					}
					case 56:
					{
						int num7 = 0;
						num = 0;
						continue;
					}
					case 57:
						num = 33;
						continue;
					case 58:
					{
						int num9;
						num9 += 4;
						num = 40;
						continue;
					}
					case 59:
					{
						if (true)
						{
						}
						int num2;
						num2++;
						num = 25;
						continue;
					}
					case 60:
					{
						int num9;
						if (num9 <= 19)
						{
							num = 18;
							continue;
						}
						goto IL_06D9;
					}
					}
					break;
					IL_0152:
					num = 11;
					continue;
					IL_019D:
					num = 49;
					continue;
					IL_01B2:
					num = 27;
					continue;
					IL_0285:
					num = 14;
					continue;
					IL_036D:
					num = 47;
					continue;
					IL_0615:
					num = 16;
					continue;
					IL_0637:
					num = 42;
				}
			}
			IL_0659:
			this.ᜀ(this.ᜑ, 0, num4, ref this.\u1712);
			this.ᜀ(this.ᜑ, num4, num5, ref this.\u1713);
			ᜂ.ᜀ = null;
			return true;
			IL_0696:
			IL_06D9:
			ᜂ.ᜀ = null;
			return false;
		}
		}
	}

	// Token: 0x060054B2 RID: 21682 RVA: 0x00442CEC File Offset: 0x00441CEC
	private void ᜀ(int[] A_0, int A_1, int A_2, ref sprᨅ.ᜂ A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				A_3.ᜁ = 0;
				int num = 0;
				int num2 = 27;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0216;
					case 1:
					{
						int num3 = 0;
						int num5;
						int num4 = num5;
						int num6 = 0;
						num2 = 19;
						continue;
					}
					case 2:
						A_3.ᜁ = A_0[num + A_1];
						num2 = 22;
						continue;
					case 3:
						if (true)
						{
						}
						goto IL_0145;
					case 4:
					{
						int num7;
						num7++;
						int num5;
						num5 <<= 1;
						int num8;
						num8 <<= 1;
						num2 = 28;
						continue;
					}
					case 5:
						goto IL_02CE;
					case 6:
						return;
					case 7:
					{
						int num7;
						if (num7 > A_3.ᜁ)
						{
							num2 = 6;
							continue;
						}
						num = 0;
						num2 = 0;
						continue;
					}
					case 8:
						goto IL_023B;
					case 9:
						if (num >= A_2)
						{
							goto IL_022A;
						}
						num2 = 14;
						continue;
					case 10:
						goto IL_0173;
					case 11:
						if (num >= A_2)
						{
							num2 = 13;
							continue;
						}
						num2 = 29;
						continue;
					case 12:
						goto IL_02AC;
					case 13:
					{
						int num9 = 1 << A_3.ᜁ;
						A_3.ᜀ = new sprᨅ.ᜁ[num9];
						int num6 = 0;
						num2 = 5;
						continue;
					}
					case 14:
					{
						int num7;
						if (A_0[num + A_1] == num7)
						{
							num2 = 1;
							continue;
						}
						goto IL_0145;
					}
					case 15:
					{
						int num6;
						int num7;
						if (num6 >= num7)
						{
							num2 = 16;
							continue;
						}
						int num4;
						int num3 = (num3 << 1) | (num4 & 1);
						num4 >>= 1;
						num6++;
						num2 = 17;
						continue;
					}
					case 16:
					{
						int num3;
						int num6 = num3;
						num2 = 10;
						continue;
					}
					case 17:
						goto IL_039B;
					case 18:
						goto IL_0173;
					case 19:
						goto IL_039B;
					case 20:
						goto IL_02CE;
					case 21:
					{
						int num5;
						num5++;
						num2 = 3;
						continue;
					}
					case 22:
						goto IL_015C;
					case 23:
					{
						int num6;
						int num9;
						if (num6 >= num9)
						{
							num2 = 26;
							continue;
						}
						A_3.ᜀ[num6].ᜀ = 0;
						A_3.ᜀ[num6].ᜁ = 0;
						num6++;
						num2 = 20;
						continue;
					}
					case 24:
						goto IL_0216;
					case 25:
					{
						int num6;
						int num9;
						if (num6 >= num9)
						{
							num2 = 21;
							continue;
						}
						int num7;
						A_3.ᜀ[num6].ᜀ = (ushort)num7;
						A_3.ᜀ[num6].ᜁ = (ushort)num;
						int num8;
						num6 += num8;
						num2 = 18;
						continue;
					}
					case 26:
					{
						int num7 = 1;
						int num5 = 0;
						int num8 = 2;
						num2 = 8;
						continue;
					}
					case 27:
						goto IL_02AC;
					case 28:
						goto IL_023B;
					case 29:
						if (A_0[num + A_1] > A_3.ᜁ)
						{
							num2 = 2;
							continue;
						}
						goto IL_015C;
					}
					break;
					IL_0145:
					num++;
					num2 = 24;
					continue;
					IL_015C:
					num++;
					num2 = 12;
					continue;
					IL_0173:
					num2 = 25;
					continue;
					IL_0216:
					num2 = 9;
					continue;
					IL_022A:
					num2 = 4;
					continue;
					IL_02CE:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_022A;
					default:
						if (false)
						{
						}
						num2 = 23;
						continue;
					}
					IL_023B:
					num2 = 7;
					continue;
					IL_02AC:
					num2 = 11;
					continue;
					IL_039B:
					num2 = 15;
				}
			}
			return;
		}
	}

	// Token: 0x060054B3 RID: 21683 RVA: 0x004430B8 File Offset: 0x004420B8
	private int ᜀ(sprᨅ.ᜂ A_0)
	{
		int num = 6;
		sprᨅ.ᜁ ᜁ;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				if (this.ᜐ >= (int)ᜁ.ᜀ)
				{
					num = 2;
					continue;
				}
				return -1;
			case 1:
				goto IL_0169;
			case 2:
				num = 7;
				continue;
			case 4:
				if (this.ᜐ != 0)
				{
					num = 5;
					continue;
				}
				return -1;
			case 5:
				num = 0;
				continue;
			case 7:
				if (ᜁ.ᜀ == 0)
				{
					num = 1;
					continue;
				}
				goto IL_0198;
			case 8:
			{
				int num2;
				this.ᜏ |= (num2 & 255) << this.ᜐ;
				this.ᜐ += 8;
				num = 3;
				continue;
			}
			case 9:
				goto IL_0193;
			case 10:
				if (this.ᜐ >= A_0.ᜁ)
				{
					num = 9;
					continue;
				}
				num = 11;
				continue;
			case 11:
			{
				int num2;
				if ((num2 = this.ᜇ.ReadByte()) == -1)
				{
					goto IL_007E;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0193;
				default:
					if (false)
					{
					}
					num = 8;
					continue;
				}
				break;
			}
			}
			goto IL_0048;
			IL_007E:
			ᜁ = A_0.ᜀ[this.ᜏ & ((1 << A_0.ᜁ) - 1)];
			num = 4;
			continue;
			IL_0193:
			goto IL_007E;
			IL_016B:
			num = 10;
			continue;
			IL_0048:
			goto IL_016B;
		}
		return -1;
		IL_0169:
		return -1;
		IL_0198:
		this.ᜏ >>= (int)ᜁ.ᜀ;
		this.ᜐ -= (int)ᜁ.ᜀ;
		return (int)ᜁ.ᜁ;
	}

	// Token: 0x060054B4 RID: 21684 RVA: 0x00443290 File Offset: 0x00442290
	private int ᜀ(int A_0)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_008A;
			case 1:
				if (this.ᜐ >= A_0)
				{
					num = 5;
					continue;
				}
				num = 3;
				continue;
			case 2:
				if (true)
				{
				}
				break;
			case 3:
			{
				int num2;
				if ((num2 = this.ᜇ.ReadByte()) == -1)
				{
					num = 0;
					continue;
				}
				this.ᜏ |= (num2 & 255) << this.ᜐ;
				this.ᜐ += 8;
				num = 2;
				continue;
			}
			case 5:
				goto IL_00AB;
			}
			IL_008C:
			num = 1;
			continue;
			goto IL_008C;
		}
		return -1;
		IL_008A:
		return -1;
		IL_00AB:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return -1;
		default:
		{
			if (false)
			{
			}
			int num2 = this.ᜏ & ((1 << A_0) - 1);
			this.ᜏ >>= A_0;
			this.ᜐ -= A_0;
			return num2;
		}
		}
	}

	// Token: 0x060054B5 RID: 21685 RVA: 0x004433A0 File Offset: 0x004423A0
	public virtual void ᜋ()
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
	}

	// Token: 0x060054B6 RID: 21686 RVA: 0x004433DC File Offset: 0x004423DC
	public virtual long ᜀ(long A_0, SeekOrigin A_1)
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
		return 0L;
	}

	// Token: 0x060054B7 RID: 21687 RVA: 0x0044341C File Offset: 0x0044241C
	public virtual void ᜁ(long A_0)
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
	}

	// Token: 0x060054B8 RID: 21688 RVA: 0x00443458 File Offset: 0x00442458
	public virtual int ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num;
		for (;;)
		{
			num = 0;
			int num2 = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					if (!this.ᜈ)
					{
						num2 = 7;
						continue;
					}
					return num;
				case 1:
				{
					num++;
					int num3;
					int num4;
					A_0[A_1 + num3] = (byte)num4;
					num3++;
					num2 = 5;
					continue;
				}
				case 2:
					goto IL_00BD;
				case 3:
				{
					int num3;
					if (num3 >= A_2)
					{
						goto IL_00CC;
					}
					int num4 = this.ᜉ();
					num2 = 4;
					continue;
				}
				case 4:
				{
					int num4;
					if (num4 != -1)
					{
						num2 = 1;
						continue;
					}
					return num;
				}
				case 5:
					goto IL_00BD;
				case 6:
					return num;
				case 7:
				{
					int num3 = 0;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CC;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				}
				}
				break;
				IL_00BD:
				num2 = 3;
				continue;
				IL_00CC:
				num2 = 6;
			}
		}
		return num;
	}

	// Token: 0x060054B9 RID: 21689 RVA: 0x00443540 File Offset: 0x00442540
	public virtual void ᜁ(byte[] A_0, int A_1, int A_2)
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

	// Token: 0x060054BA RID: 21690 RVA: 0x0044357C File Offset: 0x0044257C
	public virtual bool ᜈ()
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
		return true;
	}

	// Token: 0x060054BB RID: 21691 RVA: 0x004435B8 File Offset: 0x004425B8
	public virtual bool ᜇ()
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
		return false;
	}

	// Token: 0x060054BC RID: 21692 RVA: 0x004435F4 File Offset: 0x004425F4
	public virtual bool ᜅ()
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
		return false;
	}

	// Token: 0x060054BD RID: 21693 RVA: 0x00443630 File Offset: 0x00442630
	public virtual long ᜌ()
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
		return 0L;
	}

	// Token: 0x060054BE RID: 21694 RVA: 0x00443670 File Offset: 0x00442670
	public virtual long ᜊ()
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
		return 0L;
	}

	// Token: 0x060054BF RID: 21695 RVA: 0x004436B0 File Offset: 0x004426B0
	public virtual void ᜀ(long A_0)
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
	}

	// Token: 0x060054C0 RID: 21696 RVA: 0x004436EC File Offset: 0x004426EC
	// Note: this type is marked as 'beforefieldinit'.
	static sprᨅ()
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
		sprᨅ.\u1718 = new int[]
		{
			16, 17, 18, 0, 8, 7, 9, 6, 10, 5,
			11, 4, 12, 3, 13, 2, 14, 1, 15
		};
		sprᨅ.\u1719 = new sprᨅ.ᜀ[]
		{
			new sprᨅ.ᜀ(0, 3),
			new sprᨅ.ᜀ(0, 4),
			new sprᨅ.ᜀ(0, 5),
			new sprᨅ.ᜀ(0, 6),
			new sprᨅ.ᜀ(0, 7),
			new sprᨅ.ᜀ(0, 8),
			new sprᨅ.ᜀ(0, 9),
			new sprᨅ.ᜀ(0, 10),
			new sprᨅ.ᜀ(1, 11),
			new sprᨅ.ᜀ(1, 13),
			new sprᨅ.ᜀ(1, 15),
			new sprᨅ.ᜀ(1, 17),
			new sprᨅ.ᜀ(2, 19),
			new sprᨅ.ᜀ(2, 23),
			new sprᨅ.ᜀ(2, 27),
			new sprᨅ.ᜀ(2, 31),
			new sprᨅ.ᜀ(3, 35),
			new sprᨅ.ᜀ(3, 43),
			new sprᨅ.ᜀ(3, 51),
			new sprᨅ.ᜀ(3, 59),
			new sprᨅ.ᜀ(4, 67),
			new sprᨅ.ᜀ(4, 83),
			new sprᨅ.ᜀ(4, 99),
			new sprᨅ.ᜀ(4, 115),
			new sprᨅ.ᜀ(5, 131),
			new sprᨅ.ᜀ(5, 163),
			new sprᨅ.ᜀ(5, 195),
			new sprᨅ.ᜀ(5, 227),
			new sprᨅ.ᜀ(0, 258),
			new sprᨅ.ᜀ(0, 258),
			new sprᨅ.ᜀ(0, 258)
		};
		sprᨅ.\u171A = new sprᨅ.ᜀ[]
		{
			new sprᨅ.ᜀ(0, 1),
			new sprᨅ.ᜀ(0, 2),
			new sprᨅ.ᜀ(0, 3),
			new sprᨅ.ᜀ(0, 4),
			new sprᨅ.ᜀ(1, 5),
			new sprᨅ.ᜀ(1, 7),
			new sprᨅ.ᜀ(2, 9),
			new sprᨅ.ᜀ(2, 13),
			new sprᨅ.ᜀ(3, 17),
			new sprᨅ.ᜀ(3, 25),
			new sprᨅ.ᜀ(4, 33),
			new sprᨅ.ᜀ(4, 49),
			new sprᨅ.ᜀ(5, 65),
			new sprᨅ.ᜀ(5, 97),
			new sprᨅ.ᜀ(6, 129),
			new sprᨅ.ᜀ(6, 193),
			new sprᨅ.ᜀ(7, 257),
			new sprᨅ.ᜀ(7, 385),
			new sprᨅ.ᜀ(8, 513),
			new sprᨅ.ᜀ(8, 769),
			new sprᨅ.ᜀ(9, 1025),
			new sprᨅ.ᜀ(9, 1537),
			new sprᨅ.ᜀ(10, 2049),
			new sprᨅ.ᜀ(10, 3073),
			new sprᨅ.ᜀ(11, 4097),
			new sprᨅ.ᜀ(11, 6145),
			new sprᨅ.ᜀ(12, 8193),
			new sprᨅ.ᜀ(12, 12289),
			new sprᨅ.ᜀ(13, 16385),
			new sprᨅ.ᜀ(13, 24577)
		};
		sprᨅ.\u171B = new sprᨅ.ᜁ[]
		{
			new sprᨅ.ᜁ(7, 256),
			new sprᨅ.ᜁ(8, 80),
			new sprᨅ.ᜁ(8, 16),
			new sprᨅ.ᜁ(8, 280),
			new sprᨅ.ᜁ(7, 272),
			new sprᨅ.ᜁ(8, 112),
			new sprᨅ.ᜁ(8, 48),
			new sprᨅ.ᜁ(9, 192),
			new sprᨅ.ᜁ(7, 264),
			new sprᨅ.ᜁ(8, 96),
			new sprᨅ.ᜁ(8, 32),
			new sprᨅ.ᜁ(9, 160),
			new sprᨅ.ᜁ(8, 0),
			new sprᨅ.ᜁ(8, 128),
			new sprᨅ.ᜁ(8, 64),
			new sprᨅ.ᜁ(9, 224),
			new sprᨅ.ᜁ(7, 260),
			new sprᨅ.ᜁ(8, 88),
			new sprᨅ.ᜁ(8, 24),
			new sprᨅ.ᜁ(9, 144),
			new sprᨅ.ᜁ(7, 276),
			new sprᨅ.ᜁ(8, 120),
			new sprᨅ.ᜁ(8, 56),
			new sprᨅ.ᜁ(9, 208),
			new sprᨅ.ᜁ(7, 268),
			new sprᨅ.ᜁ(8, 104),
			new sprᨅ.ᜁ(8, 40),
			new sprᨅ.ᜁ(9, 176),
			new sprᨅ.ᜁ(8, 8),
			new sprᨅ.ᜁ(8, 136),
			new sprᨅ.ᜁ(8, 72),
			new sprᨅ.ᜁ(9, 240),
			new sprᨅ.ᜁ(7, 258),
			new sprᨅ.ᜁ(8, 84),
			new sprᨅ.ᜁ(8, 20),
			new sprᨅ.ᜁ(8, 284),
			new sprᨅ.ᜁ(7, 274),
			new sprᨅ.ᜁ(8, 116),
			new sprᨅ.ᜁ(8, 52),
			new sprᨅ.ᜁ(9, 200),
			new sprᨅ.ᜁ(7, 266),
			new sprᨅ.ᜁ(8, 100),
			new sprᨅ.ᜁ(8, 36),
			new sprᨅ.ᜁ(9, 168),
			new sprᨅ.ᜁ(8, 4),
			new sprᨅ.ᜁ(8, 132),
			new sprᨅ.ᜁ(8, 68),
			new sprᨅ.ᜁ(9, 232),
			new sprᨅ.ᜁ(7, 262),
			new sprᨅ.ᜁ(8, 92),
			new sprᨅ.ᜁ(8, 28),
			new sprᨅ.ᜁ(9, 152),
			new sprᨅ.ᜁ(7, 278),
			new sprᨅ.ᜁ(8, 124),
			new sprᨅ.ᜁ(8, 60),
			new sprᨅ.ᜁ(9, 216),
			new sprᨅ.ᜁ(7, 270),
			new sprᨅ.ᜁ(8, 108),
			new sprᨅ.ᜁ(8, 44),
			new sprᨅ.ᜁ(9, 184),
			new sprᨅ.ᜁ(8, 12),
			new sprᨅ.ᜁ(8, 140),
			new sprᨅ.ᜁ(8, 76),
			new sprᨅ.ᜁ(9, 248),
			new sprᨅ.ᜁ(7, 257),
			new sprᨅ.ᜁ(8, 82),
			new sprᨅ.ᜁ(8, 18),
			new sprᨅ.ᜁ(8, 282),
			new sprᨅ.ᜁ(7, 273),
			new sprᨅ.ᜁ(8, 114),
			new sprᨅ.ᜁ(8, 50),
			new sprᨅ.ᜁ(9, 196),
			new sprᨅ.ᜁ(7, 265),
			new sprᨅ.ᜁ(8, 98),
			new sprᨅ.ᜁ(8, 34),
			new sprᨅ.ᜁ(9, 164),
			new sprᨅ.ᜁ(8, 2),
			new sprᨅ.ᜁ(8, 130),
			new sprᨅ.ᜁ(8, 66),
			new sprᨅ.ᜁ(9, 228),
			new sprᨅ.ᜁ(7, 261),
			new sprᨅ.ᜁ(8, 90),
			new sprᨅ.ᜁ(8, 26),
			new sprᨅ.ᜁ(9, 148),
			new sprᨅ.ᜁ(7, 277),
			new sprᨅ.ᜁ(8, 122),
			new sprᨅ.ᜁ(8, 58),
			new sprᨅ.ᜁ(9, 212),
			new sprᨅ.ᜁ(7, 269),
			new sprᨅ.ᜁ(8, 106),
			new sprᨅ.ᜁ(8, 42),
			new sprᨅ.ᜁ(9, 180),
			new sprᨅ.ᜁ(8, 10),
			new sprᨅ.ᜁ(8, 138),
			new sprᨅ.ᜁ(8, 74),
			new sprᨅ.ᜁ(9, 244),
			new sprᨅ.ᜁ(7, 259),
			new sprᨅ.ᜁ(8, 86),
			new sprᨅ.ᜁ(8, 22),
			new sprᨅ.ᜁ(8, 286),
			new sprᨅ.ᜁ(7, 275),
			new sprᨅ.ᜁ(8, 118),
			new sprᨅ.ᜁ(8, 54),
			new sprᨅ.ᜁ(9, 204),
			new sprᨅ.ᜁ(7, 267),
			new sprᨅ.ᜁ(8, 102),
			new sprᨅ.ᜁ(8, 38),
			new sprᨅ.ᜁ(9, 172),
			new sprᨅ.ᜁ(8, 6),
			new sprᨅ.ᜁ(8, 134),
			new sprᨅ.ᜁ(8, 70),
			new sprᨅ.ᜁ(9, 236),
			new sprᨅ.ᜁ(7, 263),
			new sprᨅ.ᜁ(8, 94),
			new sprᨅ.ᜁ(8, 30),
			new sprᨅ.ᜁ(9, 156),
			new sprᨅ.ᜁ(7, 279),
			new sprᨅ.ᜁ(8, 126),
			new sprᨅ.ᜁ(8, 62),
			new sprᨅ.ᜁ(9, 220),
			new sprᨅ.ᜁ(7, 271),
			new sprᨅ.ᜁ(8, 110),
			new sprᨅ.ᜁ(8, 46),
			new sprᨅ.ᜁ(9, 188),
			new sprᨅ.ᜁ(8, 14),
			new sprᨅ.ᜁ(8, 142),
			new sprᨅ.ᜁ(8, 78),
			new sprᨅ.ᜁ(9, 252),
			new sprᨅ.ᜁ(7, 256),
			new sprᨅ.ᜁ(8, 81),
			new sprᨅ.ᜁ(8, 17),
			new sprᨅ.ᜁ(8, 281),
			new sprᨅ.ᜁ(7, 272),
			new sprᨅ.ᜁ(8, 113),
			new sprᨅ.ᜁ(8, 49),
			new sprᨅ.ᜁ(9, 194),
			new sprᨅ.ᜁ(7, 264),
			new sprᨅ.ᜁ(8, 97),
			new sprᨅ.ᜁ(8, 33),
			new sprᨅ.ᜁ(9, 162),
			new sprᨅ.ᜁ(8, 1),
			new sprᨅ.ᜁ(8, 129),
			new sprᨅ.ᜁ(8, 65),
			new sprᨅ.ᜁ(9, 226),
			new sprᨅ.ᜁ(7, 260),
			new sprᨅ.ᜁ(8, 89),
			new sprᨅ.ᜁ(8, 25),
			new sprᨅ.ᜁ(9, 146),
			new sprᨅ.ᜁ(7, 276),
			new sprᨅ.ᜁ(8, 121),
			new sprᨅ.ᜁ(8, 57),
			new sprᨅ.ᜁ(9, 210),
			new sprᨅ.ᜁ(7, 268),
			new sprᨅ.ᜁ(8, 105),
			new sprᨅ.ᜁ(8, 41),
			new sprᨅ.ᜁ(9, 178),
			new sprᨅ.ᜁ(8, 9),
			new sprᨅ.ᜁ(8, 137),
			new sprᨅ.ᜁ(8, 73),
			new sprᨅ.ᜁ(9, 242),
			new sprᨅ.ᜁ(7, 258),
			new sprᨅ.ᜁ(8, 85),
			new sprᨅ.ᜁ(8, 21),
			new sprᨅ.ᜁ(8, 285),
			new sprᨅ.ᜁ(7, 274),
			new sprᨅ.ᜁ(8, 117),
			new sprᨅ.ᜁ(8, 53),
			new sprᨅ.ᜁ(9, 202),
			new sprᨅ.ᜁ(7, 266),
			new sprᨅ.ᜁ(8, 101),
			new sprᨅ.ᜁ(8, 37),
			new sprᨅ.ᜁ(9, 170),
			new sprᨅ.ᜁ(8, 5),
			new sprᨅ.ᜁ(8, 133),
			new sprᨅ.ᜁ(8, 69),
			new sprᨅ.ᜁ(9, 234),
			new sprᨅ.ᜁ(7, 262),
			new sprᨅ.ᜁ(8, 93),
			new sprᨅ.ᜁ(8, 29),
			new sprᨅ.ᜁ(9, 154),
			new sprᨅ.ᜁ(7, 278),
			new sprᨅ.ᜁ(8, 125),
			new sprᨅ.ᜁ(8, 61),
			new sprᨅ.ᜁ(9, 218),
			new sprᨅ.ᜁ(7, 270),
			new sprᨅ.ᜁ(8, 109),
			new sprᨅ.ᜁ(8, 45),
			new sprᨅ.ᜁ(9, 186),
			new sprᨅ.ᜁ(8, 13),
			new sprᨅ.ᜁ(8, 141),
			new sprᨅ.ᜁ(8, 77),
			new sprᨅ.ᜁ(9, 250),
			new sprᨅ.ᜁ(7, 257),
			new sprᨅ.ᜁ(8, 83),
			new sprᨅ.ᜁ(8, 19),
			new sprᨅ.ᜁ(8, 283),
			new sprᨅ.ᜁ(7, 273),
			new sprᨅ.ᜁ(8, 115),
			new sprᨅ.ᜁ(8, 51),
			new sprᨅ.ᜁ(9, 198),
			new sprᨅ.ᜁ(7, 265),
			new sprᨅ.ᜁ(8, 99),
			new sprᨅ.ᜁ(8, 35),
			new sprᨅ.ᜁ(9, 166),
			new sprᨅ.ᜁ(8, 3),
			new sprᨅ.ᜁ(8, 131),
			new sprᨅ.ᜁ(8, 67),
			new sprᨅ.ᜁ(9, 230),
			new sprᨅ.ᜁ(7, 261),
			new sprᨅ.ᜁ(8, 91),
			new sprᨅ.ᜁ(8, 27),
			new sprᨅ.ᜁ(9, 150),
			new sprᨅ.ᜁ(7, 277),
			new sprᨅ.ᜁ(8, 123),
			new sprᨅ.ᜁ(8, 59),
			new sprᨅ.ᜁ(9, 214),
			new sprᨅ.ᜁ(7, 269),
			new sprᨅ.ᜁ(8, 107),
			new sprᨅ.ᜁ(8, 43),
			new sprᨅ.ᜁ(9, 182),
			new sprᨅ.ᜁ(8, 11),
			new sprᨅ.ᜁ(8, 139),
			new sprᨅ.ᜁ(8, 75),
			new sprᨅ.ᜁ(9, 246),
			new sprᨅ.ᜁ(7, 259),
			new sprᨅ.ᜁ(8, 87),
			new sprᨅ.ᜁ(8, 23),
			new sprᨅ.ᜁ(8, 287),
			new sprᨅ.ᜁ(7, 275),
			new sprᨅ.ᜁ(8, 119),
			new sprᨅ.ᜁ(8, 55),
			new sprᨅ.ᜁ(9, 206),
			new sprᨅ.ᜁ(7, 267),
			new sprᨅ.ᜁ(8, 103),
			new sprᨅ.ᜁ(8, 39),
			new sprᨅ.ᜁ(9, 174),
			new sprᨅ.ᜁ(8, 7),
			new sprᨅ.ᜁ(8, 135),
			new sprᨅ.ᜁ(8, 71),
			new sprᨅ.ᜁ(9, 238),
			new sprᨅ.ᜁ(7, 263),
			new sprᨅ.ᜁ(8, 95),
			new sprᨅ.ᜁ(8, 31),
			new sprᨅ.ᜁ(9, 158),
			new sprᨅ.ᜁ(7, 279),
			new sprᨅ.ᜁ(8, 127),
			new sprᨅ.ᜁ(8, 63),
			new sprᨅ.ᜁ(9, 222),
			new sprᨅ.ᜁ(7, 271),
			new sprᨅ.ᜁ(8, 111),
			new sprᨅ.ᜁ(8, 47),
			new sprᨅ.ᜁ(9, 190),
			new sprᨅ.ᜁ(8, 15),
			new sprᨅ.ᜁ(8, 143),
			new sprᨅ.ᜁ(8, 79),
			new sprᨅ.ᜁ(9, 254),
			new sprᨅ.ᜁ(7, 256),
			new sprᨅ.ᜁ(8, 80),
			new sprᨅ.ᜁ(8, 16),
			new sprᨅ.ᜁ(8, 280),
			new sprᨅ.ᜁ(7, 272),
			new sprᨅ.ᜁ(8, 112),
			new sprᨅ.ᜁ(8, 48),
			new sprᨅ.ᜁ(9, 193),
			new sprᨅ.ᜁ(7, 264),
			new sprᨅ.ᜁ(8, 96),
			new sprᨅ.ᜁ(8, 32),
			new sprᨅ.ᜁ(9, 161),
			new sprᨅ.ᜁ(8, 0),
			new sprᨅ.ᜁ(8, 128),
			new sprᨅ.ᜁ(8, 64),
			new sprᨅ.ᜁ(9, 225),
			new sprᨅ.ᜁ(7, 260),
			new sprᨅ.ᜁ(8, 88),
			new sprᨅ.ᜁ(8, 24),
			new sprᨅ.ᜁ(9, 145),
			new sprᨅ.ᜁ(7, 276),
			new sprᨅ.ᜁ(8, 120),
			new sprᨅ.ᜁ(8, 56),
			new sprᨅ.ᜁ(9, 209),
			new sprᨅ.ᜁ(7, 268),
			new sprᨅ.ᜁ(8, 104),
			new sprᨅ.ᜁ(8, 40),
			new sprᨅ.ᜁ(9, 177),
			new sprᨅ.ᜁ(8, 8),
			new sprᨅ.ᜁ(8, 136),
			new sprᨅ.ᜁ(8, 72),
			new sprᨅ.ᜁ(9, 241),
			new sprᨅ.ᜁ(7, 258),
			new sprᨅ.ᜁ(8, 84),
			new sprᨅ.ᜁ(8, 20),
			new sprᨅ.ᜁ(8, 284),
			new sprᨅ.ᜁ(7, 274),
			new sprᨅ.ᜁ(8, 116),
			new sprᨅ.ᜁ(8, 52),
			new sprᨅ.ᜁ(9, 201),
			new sprᨅ.ᜁ(7, 266),
			new sprᨅ.ᜁ(8, 100),
			new sprᨅ.ᜁ(8, 36),
			new sprᨅ.ᜁ(9, 169),
			new sprᨅ.ᜁ(8, 4),
			new sprᨅ.ᜁ(8, 132),
			new sprᨅ.ᜁ(8, 68),
			new sprᨅ.ᜁ(9, 233),
			new sprᨅ.ᜁ(7, 262),
			new sprᨅ.ᜁ(8, 92),
			new sprᨅ.ᜁ(8, 28),
			new sprᨅ.ᜁ(9, 153),
			new sprᨅ.ᜁ(7, 278),
			new sprᨅ.ᜁ(8, 124),
			new sprᨅ.ᜁ(8, 60),
			new sprᨅ.ᜁ(9, 217),
			new sprᨅ.ᜁ(7, 270),
			new sprᨅ.ᜁ(8, 108),
			new sprᨅ.ᜁ(8, 44),
			new sprᨅ.ᜁ(9, 185),
			new sprᨅ.ᜁ(8, 12),
			new sprᨅ.ᜁ(8, 140),
			new sprᨅ.ᜁ(8, 76),
			new sprᨅ.ᜁ(9, 249),
			new sprᨅ.ᜁ(7, 257),
			new sprᨅ.ᜁ(8, 82),
			new sprᨅ.ᜁ(8, 18),
			new sprᨅ.ᜁ(8, 282),
			new sprᨅ.ᜁ(7, 273),
			new sprᨅ.ᜁ(8, 114),
			new sprᨅ.ᜁ(8, 50),
			new sprᨅ.ᜁ(9, 197),
			new sprᨅ.ᜁ(7, 265),
			new sprᨅ.ᜁ(8, 98),
			new sprᨅ.ᜁ(8, 34),
			new sprᨅ.ᜁ(9, 165),
			new sprᨅ.ᜁ(8, 2),
			new sprᨅ.ᜁ(8, 130),
			new sprᨅ.ᜁ(8, 66),
			new sprᨅ.ᜁ(9, 229),
			new sprᨅ.ᜁ(7, 261),
			new sprᨅ.ᜁ(8, 90),
			new sprᨅ.ᜁ(8, 26),
			new sprᨅ.ᜁ(9, 149),
			new sprᨅ.ᜁ(7, 277),
			new sprᨅ.ᜁ(8, 122),
			new sprᨅ.ᜁ(8, 58),
			new sprᨅ.ᜁ(9, 213),
			new sprᨅ.ᜁ(7, 269),
			new sprᨅ.ᜁ(8, 106),
			new sprᨅ.ᜁ(8, 42),
			new sprᨅ.ᜁ(9, 181),
			new sprᨅ.ᜁ(8, 10),
			new sprᨅ.ᜁ(8, 138),
			new sprᨅ.ᜁ(8, 74),
			new sprᨅ.ᜁ(9, 245),
			new sprᨅ.ᜁ(7, 259),
			new sprᨅ.ᜁ(8, 86),
			new sprᨅ.ᜁ(8, 22),
			new sprᨅ.ᜁ(8, 286),
			new sprᨅ.ᜁ(7, 275),
			new sprᨅ.ᜁ(8, 118),
			new sprᨅ.ᜁ(8, 54),
			new sprᨅ.ᜁ(9, 205),
			new sprᨅ.ᜁ(7, 267),
			new sprᨅ.ᜁ(8, 102),
			new sprᨅ.ᜁ(8, 38),
			new sprᨅ.ᜁ(9, 173),
			new sprᨅ.ᜁ(8, 6),
			new sprᨅ.ᜁ(8, 134),
			new sprᨅ.ᜁ(8, 70),
			new sprᨅ.ᜁ(9, 237),
			new sprᨅ.ᜁ(7, 263),
			new sprᨅ.ᜁ(8, 94),
			new sprᨅ.ᜁ(8, 30),
			new sprᨅ.ᜁ(9, 157),
			new sprᨅ.ᜁ(7, 279),
			new sprᨅ.ᜁ(8, 126),
			new sprᨅ.ᜁ(8, 62),
			new sprᨅ.ᜁ(9, 221),
			new sprᨅ.ᜁ(7, 271),
			new sprᨅ.ᜁ(8, 110),
			new sprᨅ.ᜁ(8, 46),
			new sprᨅ.ᜁ(9, 189),
			new sprᨅ.ᜁ(8, 14),
			new sprᨅ.ᜁ(8, 142),
			new sprᨅ.ᜁ(8, 78),
			new sprᨅ.ᜁ(9, 253),
			new sprᨅ.ᜁ(7, 256),
			new sprᨅ.ᜁ(8, 81),
			new sprᨅ.ᜁ(8, 17),
			new sprᨅ.ᜁ(8, 281),
			new sprᨅ.ᜁ(7, 272),
			new sprᨅ.ᜁ(8, 113),
			new sprᨅ.ᜁ(8, 49),
			new sprᨅ.ᜁ(9, 195),
			new sprᨅ.ᜁ(7, 264),
			new sprᨅ.ᜁ(8, 97),
			new sprᨅ.ᜁ(8, 33),
			new sprᨅ.ᜁ(9, 163),
			new sprᨅ.ᜁ(8, 1),
			new sprᨅ.ᜁ(8, 129),
			new sprᨅ.ᜁ(8, 65),
			new sprᨅ.ᜁ(9, 227),
			new sprᨅ.ᜁ(7, 260),
			new sprᨅ.ᜁ(8, 89),
			new sprᨅ.ᜁ(8, 25),
			new sprᨅ.ᜁ(9, 147),
			new sprᨅ.ᜁ(7, 276),
			new sprᨅ.ᜁ(8, 121),
			new sprᨅ.ᜁ(8, 57),
			new sprᨅ.ᜁ(9, 211),
			new sprᨅ.ᜁ(7, 268),
			new sprᨅ.ᜁ(8, 105),
			new sprᨅ.ᜁ(8, 41),
			new sprᨅ.ᜁ(9, 179),
			new sprᨅ.ᜁ(8, 9),
			new sprᨅ.ᜁ(8, 137),
			new sprᨅ.ᜁ(8, 73),
			new sprᨅ.ᜁ(9, 243),
			new sprᨅ.ᜁ(7, 258),
			new sprᨅ.ᜁ(8, 85),
			new sprᨅ.ᜁ(8, 21),
			new sprᨅ.ᜁ(8, 285),
			new sprᨅ.ᜁ(7, 274),
			new sprᨅ.ᜁ(8, 117),
			new sprᨅ.ᜁ(8, 53),
			new sprᨅ.ᜁ(9, 203),
			new sprᨅ.ᜁ(7, 266),
			new sprᨅ.ᜁ(8, 101),
			new sprᨅ.ᜁ(8, 37),
			new sprᨅ.ᜁ(9, 171),
			new sprᨅ.ᜁ(8, 5),
			new sprᨅ.ᜁ(8, 133),
			new sprᨅ.ᜁ(8, 69),
			new sprᨅ.ᜁ(9, 235),
			new sprᨅ.ᜁ(7, 262),
			new sprᨅ.ᜁ(8, 93),
			new sprᨅ.ᜁ(8, 29),
			new sprᨅ.ᜁ(9, 155),
			new sprᨅ.ᜁ(7, 278),
			new sprᨅ.ᜁ(8, 125),
			new sprᨅ.ᜁ(8, 61),
			new sprᨅ.ᜁ(9, 219),
			new sprᨅ.ᜁ(7, 270),
			new sprᨅ.ᜁ(8, 109),
			new sprᨅ.ᜁ(8, 45),
			new sprᨅ.ᜁ(9, 187),
			new sprᨅ.ᜁ(8, 13),
			new sprᨅ.ᜁ(8, 141),
			new sprᨅ.ᜁ(8, 77),
			new sprᨅ.ᜁ(9, 251),
			new sprᨅ.ᜁ(7, 257),
			new sprᨅ.ᜁ(8, 83),
			new sprᨅ.ᜁ(8, 19),
			new sprᨅ.ᜁ(8, 283),
			new sprᨅ.ᜁ(7, 273),
			new sprᨅ.ᜁ(8, 115),
			new sprᨅ.ᜁ(8, 51),
			new sprᨅ.ᜁ(9, 199),
			new sprᨅ.ᜁ(7, 265),
			new sprᨅ.ᜁ(8, 99),
			new sprᨅ.ᜁ(8, 35),
			new sprᨅ.ᜁ(9, 167),
			new sprᨅ.ᜁ(8, 3),
			new sprᨅ.ᜁ(8, 131),
			new sprᨅ.ᜁ(8, 67),
			new sprᨅ.ᜁ(9, 231),
			new sprᨅ.ᜁ(7, 261),
			new sprᨅ.ᜁ(8, 91),
			new sprᨅ.ᜁ(8, 27),
			new sprᨅ.ᜁ(9, 151),
			new sprᨅ.ᜁ(7, 277),
			new sprᨅ.ᜁ(8, 123),
			new sprᨅ.ᜁ(8, 59),
			new sprᨅ.ᜁ(9, 215),
			new sprᨅ.ᜁ(7, 269),
			new sprᨅ.ᜁ(8, 107),
			new sprᨅ.ᜁ(8, 43),
			new sprᨅ.ᜁ(9, 183),
			new sprᨅ.ᜁ(8, 11),
			new sprᨅ.ᜁ(8, 139),
			new sprᨅ.ᜁ(8, 75),
			new sprᨅ.ᜁ(9, 247),
			new sprᨅ.ᜁ(7, 259),
			new sprᨅ.ᜁ(8, 87),
			new sprᨅ.ᜁ(8, 23),
			new sprᨅ.ᜁ(8, 287),
			new sprᨅ.ᜁ(7, 275),
			new sprᨅ.ᜁ(8, 119),
			new sprᨅ.ᜁ(8, 55),
			new sprᨅ.ᜁ(9, 207),
			new sprᨅ.ᜁ(7, 267),
			new sprᨅ.ᜁ(8, 103),
			new sprᨅ.ᜁ(8, 39),
			new sprᨅ.ᜁ(9, 175),
			new sprᨅ.ᜁ(8, 7),
			new sprᨅ.ᜁ(8, 135),
			new sprᨅ.ᜁ(8, 71),
			new sprᨅ.ᜁ(9, 239),
			new sprᨅ.ᜁ(7, 263),
			new sprᨅ.ᜁ(8, 95),
			new sprᨅ.ᜁ(8, 31),
			new sprᨅ.ᜁ(9, 159),
			new sprᨅ.ᜁ(7, 279),
			new sprᨅ.ᜁ(8, 127),
			new sprᨅ.ᜁ(8, 63),
			new sprᨅ.ᜁ(9, 223),
			new sprᨅ.ᜁ(7, 271),
			new sprᨅ.ᜁ(8, 111),
			new sprᨅ.ᜁ(8, 47),
			new sprᨅ.ᜁ(9, 191),
			new sprᨅ.ᜁ(8, 15),
			new sprᨅ.ᜁ(8, 143),
			new sprᨅ.ᜁ(8, 79),
			new sprᨅ.ᜁ(9, 255)
		};
		sprᨅ.\u171C = new sprᨅ.ᜁ[]
		{
			new sprᨅ.ᜁ(5, 0),
			new sprᨅ.ᜁ(5, 16),
			new sprᨅ.ᜁ(5, 8),
			new sprᨅ.ᜁ(5, 24),
			new sprᨅ.ᜁ(5, 4),
			new sprᨅ.ᜁ(5, 20),
			new sprᨅ.ᜁ(5, 12),
			new sprᨅ.ᜁ(5, 28),
			new sprᨅ.ᜁ(5, 2),
			new sprᨅ.ᜁ(5, 18),
			new sprᨅ.ᜁ(5, 10),
			new sprᨅ.ᜁ(5, 26),
			new sprᨅ.ᜁ(5, 6),
			new sprᨅ.ᜁ(5, 22),
			new sprᨅ.ᜁ(5, 14),
			new sprᨅ.ᜁ(0, 0),
			new sprᨅ.ᜁ(5, 1),
			new sprᨅ.ᜁ(5, 17),
			new sprᨅ.ᜁ(5, 9),
			new sprᨅ.ᜁ(5, 25),
			new sprᨅ.ᜁ(5, 5),
			new sprᨅ.ᜁ(5, 21),
			new sprᨅ.ᜁ(5, 13),
			new sprᨅ.ᜁ(5, 29),
			new sprᨅ.ᜁ(5, 3),
			new sprᨅ.ᜁ(5, 19),
			new sprᨅ.ᜁ(5, 11),
			new sprᨅ.ᜁ(5, 27),
			new sprᨅ.ᜁ(5, 7),
			new sprᨅ.ᜁ(5, 23),
			new sprᨅ.ᜁ(5, 15),
			new sprᨅ.ᜁ(0, 0)
		};
		sprᨅ.\u171D = new sprᨅ.ᜂ(sprᨅ.\u171B, 9);
		sprᨅ.\u171E = new sprᨅ.ᜂ(sprᨅ.\u171C, 5);
	}

	// Token: 0x04003C9D RID: 15517
	public const int ᜀ = -1;

	// Token: 0x04003C9E RID: 15518
	public const int ᜁ = 32768;

	// Token: 0x04003C9F RID: 15519
	public const int ᜂ = 32767;

	// Token: 0x04003CA0 RID: 15520
	public const int ᜃ = 15;

	// Token: 0x04003CA1 RID: 15521
	public const int ᜄ = 19;

	// Token: 0x04003CA2 RID: 15522
	public const int ᜅ = 288;

	// Token: 0x04003CA3 RID: 15523
	public const int ᜆ = 30;

	// Token: 0x04003CA4 RID: 15524
	protected Stream ᜇ;

	// Token: 0x04003CA5 RID: 15525
	private bool ᜈ;

	// Token: 0x04003CA6 RID: 15526
	public sprᨅ.ᜁ ᜉ = new sprᨅ.ᜁ(0, 0);

	// Token: 0x04003CA7 RID: 15527
	private sprᨅ.ErrorBehaviorEnum ᜊ;

	// Token: 0x04003CA8 RID: 15528
	private sprḽ ᜋ;

	// Token: 0x04003CA9 RID: 15529
	private byte[] ᜌ = new byte[32768];

	// Token: 0x04003CAA RID: 15530
	private int ᜍ;

	// Token: 0x04003CAB RID: 15531
	private int ᜎ;

	// Token: 0x04003CAC RID: 15532
	private int ᜏ;

	// Token: 0x04003CAD RID: 15533
	private int ᜐ;

	// Token: 0x04003CAE RID: 15534
	private int[] ᜑ = new int[318];

	// Token: 0x04003CAF RID: 15535
	private sprᨅ.ᜂ \u1712;

	// Token: 0x04003CB0 RID: 15536
	private sprᨅ.ᜂ \u1713;

	// Token: 0x04003CB1 RID: 15537
	private bool \u1714;

	// Token: 0x04003CB2 RID: 15538
	private int \u1715;

	// Token: 0x04003CB3 RID: 15539
	private bool \u1716;

	// Token: 0x04003CB4 RID: 15540
	private bool \u1717;

	// Token: 0x04003CB5 RID: 15541
	private static int[] \u1718;

	// Token: 0x04003CB6 RID: 15542
	private static sprᨅ.ᜀ[] \u1719;

	// Token: 0x04003CB7 RID: 15543
	private static sprᨅ.ᜀ[] \u171A;

	// Token: 0x04003CB8 RID: 15544
	private static sprᨅ.ᜁ[] \u171B;

	// Token: 0x04003CB9 RID: 15545
	private static sprᨅ.ᜁ[] \u171C;

	// Token: 0x04003CBA RID: 15546
	private static sprᨅ.ᜂ \u171D;

	// Token: 0x04003CBB RID: 15547
	private static sprᨅ.ᜂ \u171E;

	// Token: 0x02000A8E RID: 2702
	public struct ᜁ
	{
		// Token: 0x060054C1 RID: 21697 RVA: 0x00447130 File Offset: 0x00446130
		public ᜁ(ushort A_0, ushort A_1)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_1;
		}

		// Token: 0x060054C2 RID: 21698 RVA: 0x0044714C File Offset: 0x0044614C
		public bool ᜀ(sprᨅ.ᜁ A_0)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					if (this.ᜁ == A_0.ᜁ)
					{
						num = 3;
						continue;
					}
					return false;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return true;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						break;
					}
					break;
				case 3:
					return true;
				}
				if (this.ᜀ != A_0.ᜀ)
				{
					return false;
				}
				num = 0;
			}
			return true;
		}

		// Token: 0x04003CBC RID: 15548
		private int \u2609\u00A1\u008E\u0098;

		// Token: 0x04003CBD RID: 15549
		public ushort ᜀ;

		// Token: 0x04003CBE RID: 15550
		private long[] \u25D9\u00AE\u00AB\u0098;

		// Token: 0x04003CBF RID: 15551
		private int[] \u2593\u00A0\u008A\u0096;

		// Token: 0x04003CC0 RID: 15552
		private int \u2593\u00AB\u0083\u0086;

		// Token: 0x04003CC1 RID: 15553
		public ushort ᜁ;
	}

	// Token: 0x02000A8F RID: 2703
	public struct ᜂ
	{
		// Token: 0x060054C3 RID: 21699 RVA: 0x004471E4 File Offset: 0x004461E4
		public ᜂ(sprᨅ.ᜁ[] A_0, int A_1)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_1;
		}

		// Token: 0x04003CC2 RID: 15554
		public sprᨅ.ᜁ[] ᜀ;

		// Token: 0x04003CC3 RID: 15555
		private long[] \u25D9\u0085\u0086\u00B0;

		// Token: 0x04003CC4 RID: 15556
		private long \u2460\u00AE\u0094\u008C;

		// Token: 0x04003CC5 RID: 15557
		private string[] \u25D8\u0086\u0094\u009E;

		// Token: 0x04003CC6 RID: 15558
		public int ᜁ;
	}

	// Token: 0x02000A90 RID: 2704
	public struct ᜀ
	{
		// Token: 0x060054C4 RID: 21700 RVA: 0x00447200 File Offset: 0x00446200
		public ᜀ(int A_0, int A_1)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_1;
		}

		// Token: 0x04003CC7 RID: 15559
		public int ᜀ;

		// Token: 0x04003CC8 RID: 15560
		private bool[] \u25D9\u0090\u008C\u008C;

		// Token: 0x04003CC9 RID: 15561
		private byte \u2609\u009B\u00AB\u00A1;

		// Token: 0x04003CCA RID: 15562
		private int[] \u2609\u00A8\u00A7\u008F;

		// Token: 0x04003CCB RID: 15563
		public int ᜁ;
	}

	// Token: 0x02000A91 RID: 2705
	internal enum ErrorBehaviorEnum
	{
		// Token: 0x04003CCD RID: 15565
		Fail,
		// Token: 0x04003CCE RID: 15566
		ReturnSuccessBytes
	}
}
