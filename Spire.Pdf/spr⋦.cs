using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020006C9 RID: 1737
internal class spr\u22E6 : sprᲾ
{
	// Token: 0x0600334F RID: 13135 RVA: 0x002A54DC File Offset: 0x002A44DC
	public spr\u221C ᜁ()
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

	// Token: 0x06003350 RID: 13136 RVA: 0x002A5520 File Offset: 0x002A4520
	public void ᜀ(spr\u221C A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06003351 RID: 13137 RVA: 0x002A5564 File Offset: 0x002A4564
	public ArrayList ᜂ()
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

	// Token: 0x06003352 RID: 13138 RVA: 0x002A55A8 File Offset: 0x002A45A8
	public void ᜀ(ArrayList A_0)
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

	// Token: 0x06003353 RID: 13139 RVA: 0x002A55EC File Offset: 0x002A45EC
	public static spr\u1A8A ᜀ()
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
		spr\u1A8A spr_u1A8A = new spr\u1A8A();
		spr_u1A8A.ᜃ(0);
		spr_u1A8A.ᜁ(4);
		spr_u1A8A.ᜁ(61726);
		spr_u1A8A.ᜀ(16L);
		return spr_u1A8A;
	}

	// Token: 0x06003354 RID: 13140 RVA: 0x002A5650 File Offset: 0x002A4650
	protected override void ᜀ(BinaryReader A_0)
	{
		int num = 15;
		int num2 = 5;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
				goto IL_00CD;
			case 1:
			{
				if (num3 >= 4)
				{
					num2 = 3;
					continue;
				}
				spr\u1DCE spr_u1DCE = new spr\u1DCE();
				spr_u1DCE.ᜉ(A_0);
				this.ᜂ().Add(spr_u1DCE);
				num3++;
				num2 = 2;
				continue;
			}
			case 2:
				goto IL_00CD;
			case 3:
				return;
			case 4:
				goto IL_0074;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0074;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			if (true)
			{
			}
			if (!spr\u1A8A.ᜀ(spr\u22E6.ᜀ(), A_0))
			{
				num2 = 4;
				continue;
			}
			this.ᜁ().ᜉ(A_0);
			num3 = 0;
			num2 = 0;
			continue;
			IL_00CD:
			num2 = 1;
		}
		IL_0074:
		throw new Exception(PdfNamedAction.b("ꪌ삎\uf790\uf592ﲔ\uf496ﲘ\uda9a\uef9c\ueb9e\uf2a0펢즤캦\udda8\ue6aa좬솮쒰\uf0b2\udab4\udbb6횸즺ﺼ킾꿀럂꓄껆ꟈ껊뿌\ue8ce\uf1d0ꃒꇔꗖ곘룚\ua9dc꫞鏠蛢엤軦髨쯪菬胮藰폲菴零闸鋺駼", num));
	}

	// Token: 0x06003355 RID: 13141 RVA: 0x002A5748 File Offset: 0x002A4748
	protected override void ᜀ(BinaryWriter A_0)
	{
		for (;;)
		{
			this.ᜀ(spr\u22E6.ᜀ().ᜁ());
			this.ᜁ().ᜉ(A_0);
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= 4)
					{
						num2 = 2;
						continue;
					}
					((spr\u1DCE)this.ᜂ()[num]).ᜉ(A_0);
					num++;
					num2 = 1;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						goto IL_0052;
					}
					break;
				case 2:
					return;
				case 3:
					if (true)
					{
					}
					goto IL_0052;
				}
				break;
				IL_0052:
				num2 = 0;
			}
		}
	}

	// Token: 0x04002843 RID: 10307
	private new spr\u221C ᜀ = new spr\u221C();

	// Token: 0x04002844 RID: 10308
	private ArrayList ᜁ = new ArrayList();
}
