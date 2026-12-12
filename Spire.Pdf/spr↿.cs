using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x02000C2E RID: 3118
internal class spr\u21BF : IComparer<string>, IComparer
{
	// Token: 0x0600605D RID: 24669 RVA: 0x004C3428 File Offset: 0x004C2428
	public int ᜀ(object A_0, object A_1)
	{
		string text;
		string text2;
		for (;;)
		{
			text = A_0 as string;
			text2 = A_1 as string;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return 0;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (text != null)
						{
							num = 2;
							continue;
						}
						return 0;
					case 1:
						goto IL_0087;
					case 2:
						num = 3;
						continue;
					case 3:
						if (text2 != null)
						{
							num = 1;
							continue;
						}
						return 0;
					}
					break;
				}
				break;
			}
			}
		}
		IL_0087:
		return string.CompareOrdinal(text, text2);
	}

	// Token: 0x0600605E RID: 24670 RVA: 0x004C34C0 File Offset: 0x004C24C0
	public int ᜀ(string A_0, string A_1)
	{
		for (;;)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					num = 2;
					continue;
				case 2:
					if (A_1 != null)
					{
						num = 3;
						continue;
					}
					goto IL_005C;
				case 3:
					goto IL_005A;
				}
				if (A_0 == null)
				{
					break;
				}
				if (true)
				{
				}
				num = 1;
			}
			IL_005C:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0072;
			}
		}
		IL_005A:
		return string.CompareOrdinal(A_0, A_1);
		IL_0072:
		if (false)
		{
		}
		return 0;
	}
}
