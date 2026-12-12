using System;
using System.IO;
using System.Text;

// Token: 0x020008AE RID: 2222
internal class spr\u22E9
{
	// Token: 0x060044FF RID: 17663 RVA: 0x00374060 File Offset: 0x00373060
	public static long ᜀ(long A_0)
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
		return A_0;
	}

	// Token: 0x06004500 RID: 17664 RVA: 0x0037409C File Offset: 0x0037309C
	public static ulong ᜀ(ulong A_0)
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
		return A_0;
	}

	// Token: 0x06004501 RID: 17665 RVA: 0x003740D8 File Offset: 0x003730D8
	public static float ᜀ(float A_0)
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
		return A_0;
	}

	// Token: 0x06004502 RID: 17666 RVA: 0x00374114 File Offset: 0x00373114
	public static double ᜀ(double A_0)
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
		return A_0;
	}

	// Token: 0x06004503 RID: 17667 RVA: 0x00374150 File Offset: 0x00373150
	public static int ᜀ(int A_0, int A_1)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (A_0 < 0)
			{
				return (A_0 >> A_1) + (2 << ~A_1);
			}
			if (true)
			{
			}
			break;
		}
		return A_0 >> A_1;
	}

	// Token: 0x06004504 RID: 17668 RVA: 0x003741A8 File Offset: 0x003731A8
	public static int ᜀ(int A_0, long A_1)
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
		return spr\u22E9.ᜀ(A_0, (int)A_1);
	}

	// Token: 0x06004505 RID: 17669 RVA: 0x003741EC File Offset: 0x003731EC
	public static long ᜀ(long A_0, int A_1)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			if (A_0 < 0L)
			{
				return (A_0 >> A_1) + (2L << ~A_1);
			}
			break;
		}
		return A_0 >> A_1;
	}

	// Token: 0x06004506 RID: 17670 RVA: 0x00374244 File Offset: 0x00373244
	public static long ᜀ(long A_0, long A_1)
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
		return spr\u22E9.ᜀ(A_0, (int)A_1);
	}

	// Token: 0x06004507 RID: 17671 RVA: 0x00374288 File Offset: 0x00373288
	public static int ᜀ(Stream A_0, byte[] A_1, int A_2, int A_3)
	{
		int num = 6;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0069;
			case 1:
			{
				int num2;
				int num3;
				if (num2 >= A_2 + num3)
				{
					num = 2;
					continue;
				}
				if (true)
				{
				}
				byte[] array;
				A_1[num2] = array[num2];
				num2++;
				num = 4;
				continue;
			}
			case 2:
			{
				int num3;
				return num3;
			}
			case 3:
			{
				int num3;
				if (num3 == 0)
				{
					num = 5;
					continue;
				}
				int num2 = A_2;
				goto IL_00CD;
			}
			case 4:
				goto IL_0069;
			case 5:
				return -1;
			case 7:
				return 0;
			}
			if (A_1.Length == 0)
			{
				num = 7;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00CD;
			default:
			{
				if (false)
				{
				}
				byte[] array = new byte[A_1.Length];
				int num3 = A_0.Read(array, A_2, A_3);
				num = 3;
				continue;
			}
			}
			IL_0069:
			num = 1;
			continue;
			IL_00CD:
			num = 0;
		}
		return 0;
	}

	// Token: 0x06004508 RID: 17672 RVA: 0x00374370 File Offset: 0x00373370
	public static int ᜀ(TextReader A_0, byte[] A_1, int A_2, int A_3)
	{
		int num = 7;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				int num2;
				int num3;
				if (num2 >= A_2 + num3)
				{
					num = 4;
					continue;
				}
				char[] array;
				A_1[num2] = (byte)array[num2];
				num2++;
				num = 1;
				continue;
			}
			case 1:
				goto IL_0062;
			case 2:
			{
				int num3;
				if (num3 == 0)
				{
					if (true)
					{
					}
					num = 6;
					continue;
				}
				int num2 = A_2;
				goto IL_00CE;
			}
			case 3:
				goto IL_0062;
			case 4:
			{
				int num3;
				return num3;
			}
			case 5:
				return 0;
			case 6:
				return -1;
			}
			if (A_1.Length == 0)
			{
				num = 5;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00CE;
			default:
			{
				if (false)
				{
				}
				char[] array = new char[A_1.Length];
				int num3 = A_0.Read(array, A_2, A_3);
				num = 2;
				continue;
			}
			}
			IL_0062:
			num = 0;
			continue;
			IL_00CE:
			num = 3;
		}
		return 0;
	}

	// Token: 0x06004509 RID: 17673 RVA: 0x0037445C File Offset: 0x0037345C
	public static byte[] ᜀ(string A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return Encoding.UTF8.GetBytes(A_0);
	}

	// Token: 0x0600450A RID: 17674 RVA: 0x003744A4 File Offset: 0x003734A4
	public static char[] ᜀ(byte[] A_0)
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
