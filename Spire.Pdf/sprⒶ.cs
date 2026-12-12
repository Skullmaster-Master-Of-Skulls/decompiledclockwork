using System;
using System.IO;

// Token: 0x02000C48 RID: 3144
internal class spr\u24B6 : sprᲾ
{
	// Token: 0x06006187 RID: 24967 RVA: 0x004DBA90 File Offset: 0x004DAA90
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			uint num = A_0.ReadUInt32();
			long num2 = A_0.BaseStream.Position + (long)((ulong)num);
			int num3 = 2;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_009E;
				case 1:
					return;
				case 2:
					if (true)
					{
					}
					goto IL_0040;
				case 3:
				{
					if (A_0.BaseStream.Position >= num2)
					{
						num3 = 1;
						continue;
					}
					spr\u2279 spr_u = new spr\u2279();
					spr_u.ᜉ(A_0);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009E;
					}
					if (false)
					{
					}
					num3 = 0;
					continue;
				}
				}
				break;
				IL_0040:
				num3 = 3;
				continue;
				IL_009E:
				goto IL_0040;
			}
		}
	}

	// Token: 0x06006188 RID: 24968 RVA: 0x004DBB40 File Offset: 0x004DAB40
	protected override void ᜀ(BinaryWriter A_0)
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
		A_0.Write(0);
	}
}
