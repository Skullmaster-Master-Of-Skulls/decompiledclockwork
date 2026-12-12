using System;

// Token: 0x020006EB RID: 1771
internal class sprᵵ
{
	// Token: 0x06003425 RID: 13349 RVA: 0x002ACDB4 File Offset: 0x002ABDB4
	public sprᵵ(spr\u20B2 A_0, spr\u25F9 A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
		this.ᜃ = new sprᢰ(A_0);
		this.ᜄ = new sprᰄ(this, A_0);
		this.ᜅ = new spr\u1B41(A_1, A_0);
		this.ᜆ = new spr\u2362(A_1, A_0);
		this.ᜇ = new spr\u1DCD(A_1, A_0);
	}

	// Token: 0x06003426 RID: 13350 RVA: 0x002ACE18 File Offset: 0x002ABE18
	public spr\u25F9 ᜀ()
	{
		for (;;)
		{
			this.ᜀ.ᜄ();
			this.ᜀ.ᜄ();
			this.ᜂ = this.ᜀ.ᜄ();
			this.ᜀ.ᜁ();
			this.ᜀ.ᜀ((long)((ulong)this.ᜂ));
			this.ᜁ.ᜍ().ᜅ().ᜁ((int)this.ᜂ);
			this.ᜃ.ᜀ(this.ᜁ.ᜍ().ᜉ());
			this.ᜃ.ᜀ(this.ᜁ.ᜍ().ᜁ());
			this.ᜃ.ᜀ(this.ᜁ.ᜍ().ᜆ());
			this.ᜃ.ᜀ(this.ᜁ.ᜍ().ᜈ());
			this.ᜁ.ᜀ(new spr\u1A18(true));
			int num;
			int num2;
			this.ᜁ.ᜍ().ᜁ().ᜀ(0, out num, out num2);
			this.ᜄ.ᜀ(this.ᜁ.ᜑ(), this.ᜁ.ᜍ().ᜁ().ᜀ(), num, num2);
			this.ᜀ.ᜀ(this.ᜁ.ᜑ().ᜂ().\u1715);
			this.ᜃ.ᜀ(this.ᜁ.ᜍ().ᜇ());
			this.ᜅ.ᜀ(this.ᜁ.ᜍ().ᜃ());
			int num3 = 7;
			for (;;)
			{
				int num4;
				switch (num3)
				{
				case 0:
					this.ᜀ.ᜀ(this.ᜁ.ᜑ().ᜂ().ᜤ);
					this.ᜃ.ᜀ(this.ᜁ.ᜍ().ᜄ());
					this.ᜁ.ᜀ(new spr\u1A18[this.ᜁ.ᜍ().ᜄ().ᜅ()]);
					num4 = 0;
					num3 = 2;
					continue;
				case 1:
					this.ᜆ.ᜀ(this.ᜁ.ᜍ().ᜂ());
					num3 = 6;
					continue;
				case 2:
					goto IL_01E1;
				case 3:
					goto IL_0305;
				case 4:
					goto IL_01E1;
				case 5:
					if (true)
					{
					}
					if (num4 >= this.ᜁ.ᜍ().ᜄ().ᜅ())
					{
						num3 = 9;
						continue;
					}
					goto IL_033F;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_033F;
					default:
						if (false)
						{
						}
						goto IL_030A;
					}
					break;
				case 7:
					if (!((spr\u2001)this.ᜁ.\u1712()).ᜁ())
					{
						num3 = 1;
						continue;
					}
					goto IL_030A;
				case 8:
					if (((spr\u2001)this.ᜁ.\u1712()).ᜁ())
					{
						num3 = 0;
						continue;
					}
					goto IL_03AF;
				case 9:
					this.ᜇ.ᜀ(this.ᜁ.ᜍ().ᜀ());
					num3 = 3;
					continue;
				}
				break;
				IL_01E1:
				num3 = 5;
				continue;
				IL_030A:
				num3 = 8;
				continue;
				IL_033F:
				this.ᜁ.ᜊ()[num4] = new spr\u1A18(false);
				this.ᜁ.ᜍ().ᜄ().ᜀ(num4, out num, out num2);
				this.ᜄ.ᜀ(this.ᜁ.ᜊ()[num4], this.ᜁ.ᜍ().ᜄ().ᜀ(), num, num2);
				num4++;
				num3 = 4;
			}
		}
		IL_0305:
		IL_03AF:
		this.ᜁ.ᜍ().ᜅ().ᜀ(this.ᜀ((ushort)this.ᜁ.ᜍ().ᜈ().ᜅ()));
		return this.ᜁ;
	}

	// Token: 0x06003427 RID: 13351 RVA: 0x002AD20C File Offset: 0x002AC20C
	internal int ᜀ(ushort A_0)
	{
		int num = 8;
		int num2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0 < 1240)
				{
					num = 6;
					continue;
				}
				num = 3;
				continue;
			case 1:
				return num2;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00EE;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 1131;
					num = 1;
					continue;
				}
				break;
			case 3:
				goto IL_00EE;
			case 4:
				return num2;
			case 5:
				return num2;
			case 6:
				num2 = 107;
				num = 5;
				continue;
			case 7:
				num2 = 0;
				num = 4;
				continue;
			case 9:
				return num2;
			}
			if (this.ᜁ.ᜑ().ᜂ().ᜌ == 1)
			{
				num = 7;
				continue;
			}
			num = 0;
			continue;
			IL_00EE:
			if (A_0 < 33900)
			{
				num = 2;
			}
			else
			{
				num2 = 32768;
				num = 9;
			}
		}
		return num2;
	}

	// Token: 0x0400288D RID: 10381
	private spr\u20B2 ᜀ;

	// Token: 0x0400288E RID: 10382
	private spr\u25F9 ᜁ;

	// Token: 0x0400288F RID: 10383
	private byte ᜂ;

	// Token: 0x04002890 RID: 10384
	private sprᢰ ᜃ;

	// Token: 0x04002891 RID: 10385
	private sprᰄ ᜄ;

	// Token: 0x04002892 RID: 10386
	private spr\u1B41 ᜅ;

	// Token: 0x04002893 RID: 10387
	private spr\u2362 ᜆ;

	// Token: 0x04002894 RID: 10388
	private spr\u1DCD ᜇ;
}
