using System;
using System.Collections.Generic;
using System.Text;

// Token: 0x02000A16 RID: 2582
internal class sprᥪ : Encoding
{
	// Token: 0x06004FCC RID: 20428 RVA: 0x00404C5C File Offset: 0x00403C5C
	public virtual byte[] ᜀ(string A_0)
	{
		switch (0)
		{
		default:
		{
			List<byte> list;
			for (;;)
			{
				list = new List<byte>();
				int num = 0;
				if (true)
				{
				}
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0044;
					case 1:
						if (num >= A_0.Length)
						{
							num2 = 2;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0044;
						default:
						{
							if (false)
							{
							}
							char c = A_0[num];
							list.Add((byte)sprᥪ.ᜀ[(int)c]);
							num++;
							num2 = 0;
							continue;
						}
						}
						break;
					case 2:
						goto IL_005F;
					case 3:
						goto IL_0044;
					}
					break;
					IL_0044:
					num2 = 1;
				}
			}
			IL_005F:
			return list.ToArray();
		}
		}
	}

	// Token: 0x06004FCD RID: 20429 RVA: 0x00404D20 File Offset: 0x00403D20
	public virtual string ᜀ(byte[] A_0, int A_1, int A_2)
	{
		StringBuilder stringBuilder;
		for (;;)
		{
			IL_0018:
			stringBuilder = new StringBuilder();
			int num = A_1;
			for (;;)
			{
				IL_0020:
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num >= A_2)
						{
							num2 = 2;
							continue;
						}
						stringBuilder.Append((char)A_0[num]);
						num++;
						num2 = 1;
						continue;
					case 1:
						goto IL_0032;
					case 2:
						goto IL_0062;
					case 3:
						if (true)
						{
						}
						goto IL_0032;
					}
					goto IL_0018;
					IL_0032:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0020;
					default:
						if (false)
						{
						}
						num2 = 0;
						break;
					}
				}
			}
		}
		IL_0062:
		return stringBuilder.ToString();
	}

	// Token: 0x06004FCE RID: 20430 RVA: 0x00404DBC File Offset: 0x00403DBC
	public virtual int ᜀ(char[] A_0, int A_1, int A_2)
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
		throw new NotImplementedException();
	}

	// Token: 0x06004FCF RID: 20431 RVA: 0x00404DFC File Offset: 0x00403DFC
	public virtual int ᜀ(char[] A_0, int A_1, int A_2, byte[] A_3, int A_4)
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
		throw new NotImplementedException();
	}

	// Token: 0x06004FD0 RID: 20432 RVA: 0x00404E3C File Offset: 0x00403E3C
	public virtual int ᜁ(byte[] A_0, int A_1, int A_2)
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
		throw new NotImplementedException();
	}

	// Token: 0x06004FD1 RID: 20433 RVA: 0x00404E7C File Offset: 0x00403E7C
	public virtual int ᜀ(byte[] A_0, int A_1, int A_2, char[] A_3, int A_4)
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
		throw new NotImplementedException();
	}

	// Token: 0x06004FD2 RID: 20434 RVA: 0x00404EBC File Offset: 0x00403EBC
	public virtual int ᜀ(int A_0)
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
		throw new NotImplementedException();
	}

	// Token: 0x06004FD3 RID: 20435 RVA: 0x00404EFC File Offset: 0x00403EFC
	public virtual int ᜁ(int A_0)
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
		throw new NotImplementedException();
	}

	// Token: 0x06004FD4 RID: 20436 RVA: 0x00404F3C File Offset: 0x00403F3C
	// Note: this type is marked as 'beforefieldinit'.
	static sprᥪ()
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
		sprᥪ.ᜀ = new int[]
		{
			0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
			10, 11, 12, 13, 14, 15, 16, 17, 18, 19,
			20, 21, 22, 23, 24, 25, 26, 27, 28, 29,
			30, 31, 32, 33, 34, 35, 36, 37, 38, 39,
			40, 41, 42, 43, 44, 45, 46, 47, 48, 49,
			50, 51, 52, 53, 54, 55, 56, 57, 58, 59,
			60, 61, 62, 63, 64, 65, 66, 67, 68, 69,
			70, 71, 72, 73, 74, 75, 76, 77, 78, 79,
			80, 81, 82, 83, 84, 85, 86, 87, 88, 89,
			90, 91, 92, 93, 94, 95, 96, 97, 98, 99,
			100, 101, 102, 103, 104, 105, 106, 107, 108, 109,
			110, 111, 112, 113, 114, 115, 116, 117, 118, 119,
			120, 121, 122, 123, 124, 125, 126, 127, 8364, 65533,
			8218, 402, 8222, 8230, 8224, 8225, 710, 8240, 352, 8249,
			338, 65533, 381, 65533, 65533, 8216, 8217, 8220, 8221, 8226,
			8211, 8212, 732, 8482, 353, 8250, 339, 65533, 382, 376,
			160, 161, 162, 163, 164, 165, 166, 167, 168, 169,
			170, 171, 172, 173, 174, 175, 176, 177, 178, 179,
			180, 181, 182, 183, 184, 185, 186, 187, 188, 189,
			190, 191, 192, 193, 194, 195, 196, 197, 198, 199,
			200, 201, 202, 203, 204, 205, 206, 207, 208, 209,
			210, 211, 212, 213, 214, 215, 216, 217, 218, 219,
			220, 221, 222, 223, 224, 225, 226, 227, 228, 229,
			230, 231, 232, 233, 234, 235, 236, 237, 238, 239,
			240, 241, 242, 243, 244, 245, 246, 247, 248, 249,
			250, 251, 252, 253, 254, 255
		};
	}

	// Token: 0x04003995 RID: 14741
	private static int[] ᜀ;
}
