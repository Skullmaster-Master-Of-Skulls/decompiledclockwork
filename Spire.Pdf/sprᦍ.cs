using System;
using System.IO;
using System.Text;

// Token: 0x0200099B RID: 2459
internal class sprᦍ
{
	// Token: 0x06004B95 RID: 19349 RVA: 0x003C3EC0 File Offset: 0x003C2EC0
	public static int ᜀ(int A_0, int A_1)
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
		return (int)((uint)A_0 >> A_1);
	}

	// Token: 0x06004B96 RID: 19350 RVA: 0x003C3F04 File Offset: 0x003C2F04
	public static long ᜀ(long A_0, int A_1)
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
		return (long)((ulong)A_0 >> A_1);
	}

	// Token: 0x06004B97 RID: 19351 RVA: 0x003C3F48 File Offset: 0x003C2F48
	public static int ᜀ(TextReader A_0, byte[] A_1, int A_2, int A_3)
	{
		int num = 7;
		for (;;)
		{
			int num2;
			char[] array;
			switch (num)
			{
			case 0:
				return 0;
			case 1:
				goto IL_00DC;
			case 2:
				return num2;
			case 3:
				goto IL_00C5;
			case 4:
			{
				if (num2 == 0)
				{
					num = 3;
					continue;
				}
				int num3 = A_2;
				num = 1;
				continue;
			}
			case 5:
				goto IL_0074;
			case 6:
			{
				int num3;
				if (num3 >= A_2 + num2)
				{
					num = 2;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00DC;
				default:
					if (false)
					{
					}
					A_1[num3] = (byte)array[num3];
					num3++;
					num = 5;
					continue;
				}
				break;
			}
			}
			if (A_1.Length == 0)
			{
				num = 0;
				continue;
			}
			array = new char[A_1.Length];
			num2 = A_0.Read(array, A_2, A_3);
			num = 4;
			continue;
			IL_0074:
			num = 6;
			continue;
			IL_00DC:
			goto IL_0074;
		}
		return 0;
		IL_00C5:
		if (true)
		{
		}
		return -1;
	}

	// Token: 0x06004B98 RID: 19352 RVA: 0x003C4034 File Offset: 0x003C3034
	internal static byte[] ᜀ(string A_0)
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
		return Encoding.UTF8.GetBytes(A_0);
	}

	// Token: 0x06004B99 RID: 19353 RVA: 0x003C407C File Offset: 0x003C307C
	internal static char[] ᜀ(byte[] A_0)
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
		return Encoding.UTF8.GetChars(A_0);
	}
}
