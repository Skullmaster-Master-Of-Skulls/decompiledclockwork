using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000C4D RID: 3149
internal class spr\u1BF4 : sprᲾ
{
	// Token: 0x060061A6 RID: 24998 RVA: 0x004DC6C8 File Offset: 0x004DB6C8
	internal ArrayList ᜂ()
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

	// Token: 0x060061A7 RID: 24999 RVA: 0x004DC70C File Offset: 0x004DB70C
	internal spr\u221C ᜁ()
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
		return this.ᜁ;
	}

	// Token: 0x060061A8 RID: 25000 RVA: 0x004DC750 File Offset: 0x004DB750
	internal void ᜀ(spr\u221C A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x060061A9 RID: 25001 RVA: 0x004DC794 File Offset: 0x004DB794
	internal spr\u1BF4()
	{
		this.ᜁ = new spr\u221C();
		this.ᜀ = new ArrayList();
	}

	// Token: 0x060061AA RID: 25002 RVA: 0x004DC7C0 File Offset: 0x004DB7C0
	public static spr\u1A8A ᜀ()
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
		spr\u1A8A spr_u1A8A = new spr\u1A8A();
		spr_u1A8A.ᜃ(0);
		spr_u1A8A.ᜁ(61722);
		return spr_u1A8A;
	}

	// Token: 0x060061AB RID: 25003 RVA: 0x004DC814 File Offset: 0x004DB814
	protected override void ᜀ(BinaryReader A_0)
	{
		int num = 12;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00A7;
			case 1:
				goto IL_009C;
			case 2:
				goto IL_009C;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A7;
				default:
					goto IL_00E0;
				}
				break;
			case 5:
				goto IL_0046;
			}
			if (!spr\u1A8A.ᜀ(spr\u1BF4.ᜀ(), A_0))
			{
				num2 = 5;
				continue;
			}
			this.ᜁ().ᜉ(A_0);
			int num3 = 0;
			num2 = 2;
			continue;
			IL_00A7:
			if (true)
			{
			}
			if (num3 >= (int)this.ᜁ().ᜃ())
			{
				num2 = 4;
				continue;
			}
			spr\u1DCE spr_u1DCE = new spr\u1DCE();
			spr_u1DCE.ᜉ(A_0);
			this.ᜂ().Add(spr_u1DCE);
			num3++;
			num2 = 1;
			continue;
			IL_009C:
			num2 = 0;
		}
		IL_0046:
		throw new Exception(PdfNamedAction.b("궉쎋\ue88d\uf68fﮑ\uf793\uf395\ud997\ue899\ue89b\udd9d쾟캡쮣풥\ue5a7\uf8a9嶺\uedad\udfaf\udcb1삳ힵ톷풹\ud9bb첽\ue7bf\ue2c1럃닅뫇뿉꿋뫍ꗏꃑ뇓\uf6d5뇗꧙ﳛ냝迟雡쓣郥觧蛩藫諭", num));
		IL_00E0:
		if (false)
		{
		}
	}

	// Token: 0x060061AC RID: 25004 RVA: 0x004DC914 File Offset: 0x004DB914
	protected override void ᜀ(BinaryWriter A_0)
	{
		this.ᜀ(spr\u1BF4.ᜀ().ᜁ());
		this.ᜁ().ᜀ((short)this.ᜂ().Count);
		this.ᜁ().ᜀ((long)(this.ᜂ().Count * 4));
		this.ᜁ().ᜉ(A_0);
		IEnumerator enumerator = this.ᜂ().GetEnumerator();
		try
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00C7;
				case 2:
				{
					if (!enumerator.MoveNext())
					{
						num = 4;
						continue;
					}
					spr\u1DCE spr_u1DCE = (spr\u1DCE)enumerator.Current;
					spr_u1DCE.ᜉ(A_0);
					num = 3;
					continue;
				}
				case 3:
					goto IL_00A5;
				case 4:
					num = 0;
					continue;
				}
				goto IL_007E;
				IL_00A5:
				num = 2;
				continue;
				IL_007E:
				if (true)
				{
				}
				goto IL_00A5;
			}
			IL_00C7:;
		}
		finally
		{
			for (;;)
			{
				IDisposable disposable = enumerator as IDisposable;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						disposable.Dispose();
						num = 1;
						continue;
					case 1:
						goto IL_0123;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0125;
						default:
							if (false)
							{
							}
							if (disposable != null)
							{
								num = 0;
								continue;
							}
							goto IL_0125;
						}
						break;
					}
					break;
				}
			}
			IL_0123:
			IL_0125:;
		}
	}

	// Token: 0x040043FF RID: 17407
	private new ArrayList ᜀ;

	// Token: 0x04004400 RID: 17408
	private spr\u221C ᜁ;
}
