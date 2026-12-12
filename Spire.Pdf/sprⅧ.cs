using System;
using System.Drawing;

// Token: 0x02000555 RID: 1365
internal class spr\u2167 : spr\u18A9
{
	// Token: 0x0600254C RID: 9548 RVA: 0x001CD8F4 File Offset: 0x001CC8F4
	public spr\u2167(spr\u2002 A_0, sprᤔ A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x0600254D RID: 9549 RVA: 0x001CD90C File Offset: 0x001CC90C
	public override spr\u24A6 ᜁ(SizeF A_0, sprᝈ A_1)
	{
		int num = 2;
		byte[] array;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0042;
				default:
					goto IL_0096;
				}
				break;
			case 1:
				goto IL_0042;
			case 3:
				if (array != null)
				{
					num = 0;
					continue;
				}
				goto IL_009E;
			}
			if (A_1.ᜆ())
			{
				if (true)
				{
				}
				num = 1;
				continue;
			}
			goto IL_009E;
			IL_0042:
			spr\u20FF spr_u20FF = new spr\u20FF(base.ᜁ());
			array = spr_u20FF.ᜀ();
			num = 3;
		}
		IL_0096:
		if (false)
		{
		}
		spr\u18A9 spr_u18A = spr\u18A9.ᜀ(array, this.ᜀ);
		return spr_u18A.ᜁ(A_0, A_1);
		IL_009E:
		return base.ᜁ(A_0, A_1);
	}

	// Token: 0x0600254E RID: 9550 RVA: 0x001CD9C0 File Offset: 0x001CC9C0
	protected override spr\u24A6 ᜀ(SizeF A_0, sprᝈ A_1)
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
		sprᡢ sprᡢ = new sprᡢ(base.ᜁ(), this.ᜀ);
		return sprᡢ.ᜀ(A_0, A_1.ᜅ());
	}
}
