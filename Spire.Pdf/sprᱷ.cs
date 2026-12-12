using System;

// Token: 0x020005CE RID: 1486
internal class sprᱷ : sprᾄ
{
	// Token: 0x06002ADC RID: 10972 RVA: 0x0021616C File Offset: 0x0021516C
	public sprᱷ()
		: base(3, 1)
	{
	}

	// Token: 0x06002ADD RID: 10973 RVA: 0x00216184 File Offset: 0x00215184
	public sprᱷ(ushort A_0, ushort A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06002ADE RID: 10974 RVA: 0x0021619C File Offset: 0x0021519C
	internal override void ᜀ(spr\u2545 A_0)
	{
		for (;;)
		{
			A_0.ᜄ();
			A_0.ᜄ();
			this.ᜀ = A_0.ᜄ();
			this.ᜁ = A_0.ᜄ();
			this.ᜂ = new ushort[(int)this.ᜁ];
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					goto IL_0063;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A4;
					default:
						goto IL_0092;
					}
					break;
				case 2:
					if (num >= (int)this.ᜁ)
					{
						num2 = 1;
						continue;
					}
					goto IL_00A4;
				case 3:
					goto IL_0063;
				}
				break;
				IL_0063:
				num2 = 2;
				continue;
				IL_00A4:
				this.ᜂ[num] = A_0.ᜄ();
				num++;
				num2 = 3;
			}
		}
		IL_0092:
		if (false)
		{
		}
		base.ᜀ(A_0);
	}

	// Token: 0x06002ADF RID: 10975 RVA: 0x00216274 File Offset: 0x00215274
	public override int ᜀ(char A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_003D;
			case 2:
				goto IL_0083;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003D;
				default:
					if (false)
					{
					}
					if (A_0 >= (char)(this.ᜀ + this.ᜁ))
					{
						num = 2;
						continue;
					}
					goto IL_0085;
				}
				break;
			}
			if (A_0 >= (char)this.ᜀ)
			{
				if (true)
				{
				}
				num = 0;
				continue;
			}
			break;
			IL_003D:
			num = 3;
		}
		return 0;
		IL_0083:
		return 0;
		IL_0085:
		return (int)this.ᜂ[(int)(A_0 - (char)this.ᜀ)];
	}

	// Token: 0x04002286 RID: 8838
	private new ushort ᜀ;

	// Token: 0x04002287 RID: 8839
	private ushort ᜁ;

	// Token: 0x04002288 RID: 8840
	private ushort[] ᜂ;
}
