using System;
using System.IO;

// Token: 0x0200040A RID: 1034
internal class sprῖ
{
	// Token: 0x06001A39 RID: 6713 RVA: 0x0014EA10 File Offset: 0x0014DA10
	private sprῖ()
	{
	}

	// Token: 0x06001A3A RID: 6714 RVA: 0x0014EA24 File Offset: 0x0014DA24
	public static int ᜀ(int A_0, int A_1, bool A_2)
	{
		if (A_2)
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
				return A_0 | A_1;
			}
		}
		return A_0 & ~A_1;
	}

	// Token: 0x06001A3B RID: 6715 RVA: 0x0014EA6C File Offset: 0x0014DA6C
	public static int ᜀ(long A_0)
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
		A_0 = (A_0 & 6148914691236517205L) + ((A_0 >> 1) & 6148914691236517205L);
		A_0 = (A_0 & 3689348814741910323L) + ((A_0 >> 2) & 3689348814741910323L);
		A_0 = (A_0 & 1085102592571150095L) + ((A_0 >> 4) & 1085102592571150095L);
		A_0 = (A_0 & 71777214294589695L) + ((A_0 >> 8) & 71777214294589695L);
		A_0 = (A_0 & 281470681808895L) + ((A_0 >> 16) & 281470681808895L);
		A_0 = (A_0 & (long)((ulong)(-1))) + ((A_0 >> 32) & (long)((ulong)(-1)));
		return (int)A_0;
	}

	// Token: 0x06001A3C RID: 6716 RVA: 0x0014EB40 File Offset: 0x0014DB40
	public static long ᜂ(BinaryReader A_0)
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
		return (long)A_0.ReadInt32() & (long)((ulong)(-1));
	}

	// Token: 0x06001A3D RID: 6717 RVA: 0x0014EB88 File Offset: 0x0014DB88
	public static int ᜁ(BinaryReader A_0)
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
		return (int)A_0.ReadInt16() & 65535;
	}

	// Token: 0x06001A3E RID: 6718 RVA: 0x0014EBD0 File Offset: 0x0014DBD0
	public static short ᜀ(BinaryReader A_0)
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
		return (short)(A_0.ReadByte() & byte.MaxValue);
	}

	// Token: 0x06001A3F RID: 6719 RVA: 0x0014EC18 File Offset: 0x0014DC18
	public static void ᜀ(BinaryWriter A_0, long A_1)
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
		A_0.Write((int)A_1);
	}

	// Token: 0x06001A40 RID: 6720 RVA: 0x0014EC5C File Offset: 0x0014DC5C
	public static void ᜀ(BinaryWriter A_0, int A_1)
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
		A_0.Write((short)A_1);
	}

	// Token: 0x06001A41 RID: 6721 RVA: 0x0014ECA0 File Offset: 0x0014DCA0
	public static void ᜀ(BinaryWriter A_0, short A_1)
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
		A_0.Write((byte)A_1);
	}

	// Token: 0x06001A42 RID: 6722 RVA: 0x0014ECE4 File Offset: 0x0014DCE4
	public static byte[] ᜀ(uint A_0)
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
		return new byte[]
		{
			(byte)(A_0 & 255U),
			(byte)((A_0 >> 8) & 255U),
			(byte)((A_0 >> 16) & 255U),
			(byte)((A_0 >> 24) & 255U)
		};
	}

	// Token: 0x06001A43 RID: 6723 RVA: 0x0014ED5C File Offset: 0x0014DD5C
	public static byte[] ᜀ(short A_0)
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
		return new byte[]
		{
			(byte)(A_0 & 255),
			(byte)((A_0 >> 8) & 255)
		};
	}

	// Token: 0x06001A44 RID: 6724 RVA: 0x0014EDB8 File Offset: 0x0014DDB8
	public static byte[] ᜀ(float A_0)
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
		uint num = (uint)A_0;
		return sprῖ.ᜀ(num);
	}

	// Token: 0x0200040B RID: 1035
	internal enum ByteOrder
	{
		// Token: 0x040018B5 RID: 6325
		LittleEndian = 1,
		// Token: 0x040018B6 RID: 6326
		BigEndian
	}
}
