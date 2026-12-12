using System;
using Spire.CompoundFile.Doc;

// Token: 0x0200023C RID: 572
[CLSCompliant(false)]
internal class spr\u1CBC : spr\u23F8
{
	// Token: 0x06001B4C RID: 6988 RVA: 0x001C6CA8 File Offset: 0x001C5CA8
	internal spr\u1CBC()
	{
	}

	// Token: 0x06001B4D RID: 6989 RVA: 0x001C6CBC File Offset: 0x001C5CBC
	internal spr\u1CBC(byte[] A_0)
		: base(A_0)
	{
	}

	// Token: 0x06001B4E RID: 6990 RVA: 0x001C6CD0 File Offset: 0x001C5CD0
	internal override void ᜂ(byte[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num2;
			int num3;
			int num4;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00A8:
				if (num >= num2)
				{
					num3 = 0;
				}
				else
				{
					this.ᜁ[num] = new sprᨮ();
					this.ᜁ[num].ᜁ(A_0, num4);
					num++;
					num4 += 8;
					num3 = 1;
				}
				break;
			default:
				if (false)
				{
				}
				goto IL_0055;
			}
			for (;;)
			{
				IL_0036:
				if (true)
				{
				}
				switch (num3)
				{
				case 0:
					return;
				case 1:
					goto IL_009F;
				case 2:
					goto IL_00A8;
				case 3:
					goto IL_009F;
				}
				goto IL_0055;
				IL_009F:
				num3 = 2;
			}
			return;
			IL_0055:
			int num5 = A_0.Length;
			num2 = (num5 - 4) / 12;
			this.ᜀ = new uint[num2 + 1];
			this.ᜁ = new sprᨮ[num2];
			int num6 = (num2 + 1) * 4;
			Buffer.BlockCopy(A_0, 0, this.ᜀ, 0, num6);
			num4 = num6;
			num = 0;
			num3 = 3;
			goto IL_0036;
		}
		}
	}

	// Token: 0x06001B4F RID: 6991 RVA: 0x001C6DCC File Offset: 0x001C5DCC
	internal override int ᜀ(byte[] A_0, int A_1)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			int num7;
			for (;;)
			{
				int num6;
				switch (num2)
				{
				case 0:
					num2 = 6;
					continue;
				case 1:
					goto IL_01D3;
				case 2:
					goto IL_019A;
				case 4:
					goto IL_0068;
				case 5:
				{
					int num3 = this.ᜀ.Length * 4;
					Buffer.BlockCopy(this.ᜀ, 0, A_0, A_1, num3);
					A_1 += num3;
					int num4 = 0;
					int num5 = this.ᜂ();
					num2 = 11;
					continue;
				}
				case 6:
					if (A_1 + num6 > A_0.Length)
					{
						num2 = 1;
						continue;
					}
					num7 = A_1;
					A_0[A_1++] = 2;
					BitConverter.GetBytes(num6 - 1 - 4).CopyTo(A_0, A_1);
					A_1 += 4;
					if (true)
					{
					}
					num2 = 9;
					continue;
				case 7:
				{
					int num4;
					int num5;
					if (num4 < num5)
					{
						A_1 += this.ᜁ[num4].ᜀ(A_0, A_1);
						num4++;
						num2 = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_019A;
					default:
						if (false)
						{
						}
						num2 = 10;
						continue;
					}
					break;
				}
				case 8:
					if (A_1 >= 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_019C;
				case 9:
					if (this.ᜂ() > 0)
					{
						num2 = 5;
						continue;
					}
					goto IL_01D5;
				case 10:
					goto IL_0161;
				case 11:
					goto IL_0128;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num6 = this.ᜇ();
				num2 = 8;
				continue;
				IL_0128:
				num2 = 7;
				continue;
				IL_019A:
				goto IL_0128;
			}
			IL_0068:
			throw new ArgumentNullException(ClipboardData.b("ᕳѵ\u0a77㹹ᵻ\u0a7d\ue17f", num));
			IL_0161:
			goto IL_01D5;
			IL_019C:
			throw new ArgumentOutOfRangeException(ClipboardData.b("ᵳ㥵ṷᱹ\u0f7b᭽\uf47f", num));
			IL_01D3:
			goto IL_019C;
			IL_01D5:
			return A_1 - num7;
		}
		}
	}

	// Token: 0x06001B50 RID: 6992 RVA: 0x001C6FB4 File Offset: 0x001C5FB4
	internal uint[] ᜁ()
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

	// Token: 0x06001B51 RID: 6993 RVA: 0x001C6FF8 File Offset: 0x001C5FF8
	internal sprᨮ[] ᜀ()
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

	// Token: 0x06001B52 RID: 6994 RVA: 0x001C703C File Offset: 0x001C603C
	internal override int ᜇ()
	{
		int num;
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
					num = this.ᜀ.Length * 4 + 1 + 4;
					int num2 = 0;
					int num3 = this.ᜁ.Length;
					int num4 = 1;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							return num;
						case 1:
							goto IL_0058;
						case 2:
							if (num2 >= num3)
							{
								if (true)
								{
								}
								num4 = 0;
								continue;
							}
							num += this.ᜁ[num2].ᜇ();
							num2++;
							num4 = 3;
							continue;
						case 3:
							goto IL_0058;
						}
						break;
						IL_0058:
						num4 = 2;
					}
					break;
				}
				}
			}
		}
		return num;
	}

	// Token: 0x06001B53 RID: 6995 RVA: 0x001C70EC File Offset: 0x001C60EC
	internal int ᜂ()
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
			if (this.ᜁ == null)
			{
				return 0;
			}
			break;
		}
		return this.ᜁ.Length;
	}

	// Token: 0x06001B54 RID: 6996 RVA: 0x001C713C File Offset: 0x001C613C
	internal void ᜀ(int A_0)
	{
		int num = 7;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00B4;
			case 1:
			{
				int num3;
				if (num3 >= A_0)
				{
					num2 = 4;
					continue;
				}
				if (true)
				{
				}
				this.ᜁ[num3] = new sprᨮ();
				num3++;
				num2 = 5;
				continue;
			}
			case 2:
			{
				this.ᜁ = new sprᨮ[A_0];
				this.ᜀ = new uint[A_0 + 1];
				int num3 = 0;
				num2 = 0;
				continue;
			}
			case 4:
				return;
			case 5:
				goto IL_00B4;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0052;
				default:
					if (false)
					{
					}
					if (A_0 != this.ᜂ())
					{
						num2 = 2;
						continue;
					}
					return;
				}
				break;
			case 7:
				goto IL_0052;
			}
			if (A_0 < 0)
			{
				num2 = 7;
				continue;
			}
			num2 = 6;
			continue;
			IL_00B4:
			num2 = 1;
		}
		IL_0052:
		throw new ArgumentOutOfRangeException(ClipboardData.b("⡬ŮհŲᱴቶ\u0a78㡺ቼ\u0a7e\uef80\uf782", num));
	}

	// Token: 0x04001EB7 RID: 7863
	private new uint[] ᜀ;

	// Token: 0x04001EB8 RID: 7864
	private new sprᨮ[] ᜁ;
}
