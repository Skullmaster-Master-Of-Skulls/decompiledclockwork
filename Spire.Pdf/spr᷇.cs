using System;
using System.Collections;
using System.IO;

// Token: 0x02000852 RID: 2130
internal class spr\u1DC7 : sprᝇ
{
	// Token: 0x06004185 RID: 16773 RVA: 0x0034B7D4 File Offset: 0x0034A7D4
	public spr\u1DC7(long A_0)
		: base(A_0)
	{
		base.ᜁ(12L);
	}

	// Token: 0x06004186 RID: 16774 RVA: 0x0034B7F4 File Offset: 0x0034A7F4
	public new ArrayList ᜀ()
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

	// Token: 0x06004187 RID: 16775 RVA: 0x0034B838 File Offset: 0x0034A838
	public new ArrayList ᜁ()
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
		return this.ᜂ;
	}

	// Token: 0x06004188 RID: 16776 RVA: 0x0034B87C File Offset: 0x0034A87C
	protected override object ᜂ(BinaryReader A_0)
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
		return sprῖ.ᜂ(A_0);
	}

	// Token: 0x06004189 RID: 16777 RVA: 0x0034B8C4 File Offset: 0x0034A8C4
	protected override object ᜁ(BinaryReader A_0)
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
		long position = A_0.BaseStream.Position;
		spr\u2465 spr_u = new spr\u2465();
		spr_u.ᜉ(A_0);
		A_0.BaseStream.Position = position + base.ᜃ();
		return spr_u;
	}

	// Token: 0x0600418A RID: 16778 RVA: 0x0034B92C File Offset: 0x0034A92C
	protected override void ᜀ(BinaryWriter A_0, object A_1)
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
		sprῖ.ᜀ(A_0, (long)A_1);
	}

	// Token: 0x0600418B RID: 16779 RVA: 0x0034B974 File Offset: 0x0034A974
	protected override void ᜁ(BinaryWriter A_0, object A_1)
	{
		for (;;)
		{
			long position = A_0.BaseStream.Position;
			spr\u2465 spr_u = (spr\u2465)A_1;
			spr_u.ᜉ(A_0);
			long num = A_0.BaseStream.Position - position;
			if (true)
			{
			}
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008E;
					default:
						if (false)
						{
						}
						if (num < 8L)
						{
							num2 = 2;
							continue;
						}
						return;
					}
					break;
				case 1:
					return;
				case 2:
					A_0.Write(new byte[num]);
					goto IL_008E;
				}
				break;
				IL_008E:
				num2 = 1;
			}
		}
	}
}
