using System;
using System.IO;

// Token: 0x020003FF RID: 1023
internal class spr\u1A73 : sprᲾ
{
	// Token: 0x060019F9 RID: 6649 RVA: 0x0014D0FC File Offset: 0x0014C0FC
	protected override void ᜀ(BinaryReader A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_008C:
			A_0.ReadByte();
			num = 1;
			break;
		default:
			if (false)
			{
			}
			goto IL_0038;
		}
		long position;
		for (;;)
		{
			IL_001E:
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				goto IL_008A;
			case 1:
				return;
			case 2:
				if ((A_0.BaseStream.Position - position) % 2L != 0L)
				{
					num = 0;
					continue;
				}
				return;
			}
			goto IL_0038;
		}
		IL_008A:
		goto IL_008C;
		IL_0038:
		this.ᜀ = A_0.ReadUInt16();
		position = A_0.BaseStream.Position;
		this.ᜁ.ᜉ(A_0);
		num = 2;
		goto IL_001E;
	}

	// Token: 0x060019FA RID: 6650 RVA: 0x0014D1A8 File Offset: 0x0014C1A8
	protected override void ᜀ(BinaryWriter A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_008C:
			A_0.Write(0);
			num = 2;
			break;
		default:
			if (false)
			{
			}
			goto IL_0038;
		}
		long position;
		for (;;)
		{
			IL_001E:
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				goto IL_008A;
			case 1:
				if ((A_0.BaseStream.Position - position) % 2L != 0L)
				{
					num = 0;
					continue;
				}
				return;
			case 2:
				return;
			}
			goto IL_0038;
		}
		IL_008A:
		goto IL_008C;
		IL_0038:
		A_0.Write(this.ᜀ);
		position = A_0.BaseStream.Position;
		this.ᜁ.ᜉ(A_0);
		num = 1;
		goto IL_001E;
	}

	// Token: 0x04001895 RID: 6293
	private new ushort ᜀ;

	// Token: 0x04001896 RID: 6294
	private sprᯖ ᜁ = new sprᯖ();
}
