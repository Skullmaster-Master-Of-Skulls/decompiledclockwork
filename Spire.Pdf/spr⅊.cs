using System;
using System.Drawing;

// Token: 0x02000971 RID: 2417
internal class spr\u214A : spr\u18A9
{
	// Token: 0x06004A36 RID: 18998 RVA: 0x003B7F70 File Offset: 0x003B6F70
	public spr\u214A(spr\u2002 A_0, sprᤔ A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06004A37 RID: 18999 RVA: 0x003B7F88 File Offset: 0x003B6F88
	protected override spr\u24A6 ᜀ(SizeF A_0, sprᝈ A_1)
	{
		int num = 3;
		spr\u24A6 spr_u24A;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00E5;
			case 1:
				num = 2;
				continue;
			case 2:
				if (!A_1.ᜃ())
				{
					num = 4;
					continue;
				}
				this.ᜀ();
				goto IL_0079;
			case 4:
				goto IL_00E3;
			case 5:
			{
				spr\u1BAB spr_u1BAB = new spr\u2507(base.ᜁ(), this.ᜀ);
				if (true)
				{
				}
				num = 7;
				continue;
			}
			case 6:
				if (this.ᜀ.ᜃ())
				{
					num = 1;
					continue;
				}
				return spr_u24A;
			case 7:
			{
				spr\u1BAB spr_u1BAB;
				spr_u24A = spr_u1BAB.ᜀ(A_0, A_1.ᜃ() || A_1.ᜅ());
				num = 6;
				continue;
			}
			}
			if (A_1.ᜁ())
			{
				num = 5;
				continue;
			}
			goto IL_00E5;
			IL_0079:
			num = 0;
			continue;
			IL_00E5:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0079;
			default:
				goto IL_00FB;
			}
		}
		return spr_u24A;
		IL_00E3:
		return spr_u24A;
		IL_00FB:
		if (false)
		{
		}
		this.ᜀ.ᜀ(false);
		spr\u1BAB spr_u1BAB2 = new spr\u23F4(base.ᜁ(), this.ᜀ);
		return spr_u1BAB2.ᜀ(A_0, A_1.ᜅ());
	}

	// Token: 0x06004A38 RID: 19000 RVA: 0x003B80C4 File Offset: 0x003B70C4
	private new void ᜀ()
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
}
