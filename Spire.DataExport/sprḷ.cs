using System;

// Token: 0x02000112 RID: 274
internal class sprḷ : spr\u2320
{
	// Token: 0x0600064A RID: 1610 RVA: 0x0003C78C File Offset: 0x0003B78C
	public sprḷ(sprᲤ A_0, ushort A_1, ushort A_2, byte[] A_3)
		: base(A_0, A_1, A_2, A_3)
	{
	}

	// Token: 0x0600064B RID: 1611 RVA: 0x0003C7A4 File Offset: 0x0003B7A4
	public unsafe ushort ᜀ()
	{
		int num = 3;
		ushort ᜀ;
		for (;;)
		{
			byte[] array;
			switch (num)
			{
			case 0:
				return ᜀ;
			case 1:
				goto IL_00A4;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0048;
				default:
					if (false)
					{
					}
					goto IL_0064;
				}
				break;
			case 4:
				goto IL_0048;
			case 5:
				if (array.Length == 0)
				{
					num = 2;
					continue;
				}
				if (true)
				{
				}
				fixed (byte* ptr = &array[0])
				{
					num = 6;
					continue;
					break;
				}
			case 6:
				goto IL_00A4;
			}
			if ((array = base.ᜢ()) != null)
			{
				num = 4;
				continue;
			}
			goto IL_0064;
			IL_0048:
			num = 5;
			continue;
			IL_0064:
			byte* ptr = null;
			num = 1;
			continue;
			IL_00A4:
			ᜀ = ((spr\u22EF*)ptr)->ᜀ;
			num = 0;
		}
		return ᜀ;
	}

	// Token: 0x0600064C RID: 1612 RVA: 0x0003C86C File Offset: 0x0003B86C
	public unsafe void ᜀ(ushort A_0)
	{
		int num = 2;
		byte* ptr;
		for (;;)
		{
			byte[] array;
			switch (num)
			{
			case 0:
				num = 4;
				continue;
			case 1:
				goto IL_0070;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009E;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 3:
				goto IL_009E;
			case 4:
				if (array.Length == 0)
				{
					num = 3;
					continue;
				}
				fixed (byte* ptr = &array[0])
				{
					num = 1;
					continue;
					break;
				}
			case 5:
				goto IL_007D;
			}
			if (true)
			{
			}
			if ((array = base.ᜢ()) != null)
			{
				num = 0;
				continue;
			}
			IL_0072:
			ptr = null;
			num = 5;
			continue;
			IL_009E:
			goto IL_0072;
		}
		IL_0070:
		IL_007D:
		((spr\u22EF*)ptr)->ᜀ = A_0;
		ptr = null;
	}
}
