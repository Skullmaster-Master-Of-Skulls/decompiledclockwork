using System;
using System.IO;
using System.Text;
using Spire.CompoundFile.Doc;

// Token: 0x020001CC RID: 460
internal static class sprữ
{
	// Token: 0x060013CE RID: 5070 RVA: 0x00149358 File Offset: 0x00148358
	public static short ᜂ(Stream A_0, byte[] A_1)
	{
		int num = 13;
		if (A_0.Read(A_1, 0, 2) != 2)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0045;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			IL_0045:
			throw new Exception(ClipboardData.b("㩲᭴Ŷᡸ\u177aᑼ᭾ꆀ잂\ue484\uf386\ue888", num));
		}
		return BitConverter.ToInt16(A_1, 0);
	}

	// Token: 0x060013CF RID: 5071 RVA: 0x001493C8 File Offset: 0x001483C8
	public static int ᜁ(Stream A_0, byte[] A_1)
	{
		int num = 15;
		if (A_0.Read(A_1, 0, 4) != 4)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0045;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			IL_0045:
			throw new Exception(ClipboardData.b("㱴\u1976\u0f78\u1a7aᅼᙾ\ue580ꎂ\ue184\ue686ﶈ\uea8a", num));
		}
		return BitConverter.ToInt32(A_1, 0);
	}

	// Token: 0x060013D0 RID: 5072 RVA: 0x00149438 File Offset: 0x00148438
	public static double ᜀ(Stream A_0, byte[] A_1)
	{
		int num = 5;
		if (A_0.Read(A_1, 0, 8) != 8)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003D;
			}
			if (false)
			{
			}
			IL_003D:
			if (true)
			{
			}
			throw new Exception(ClipboardData.b("≪\u036c\u196eၰὲᱴ፶奸ὺᱼ\u0b7e\ue080", num));
		}
		return BitConverter.ToDouble(A_1, 0);
	}

	// Token: 0x060013D1 RID: 5073 RVA: 0x001494A8 File Offset: 0x001484A8
	public static int ᜀ(Stream A_0, short A_1)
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
		byte[] bytes = BitConverter.GetBytes(A_1);
		A_0.Write(bytes, 0, 2);
		return 2;
	}

	// Token: 0x060013D2 RID: 5074 RVA: 0x001494F4 File Offset: 0x001484F4
	public static int ᜂ(Stream A_0, int A_1)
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
		byte[] bytes = BitConverter.GetBytes(A_1);
		A_0.Write(bytes, 0, 4);
		return 4;
	}

	// Token: 0x060013D3 RID: 5075 RVA: 0x00149540 File Offset: 0x00148540
	public static int ᜀ(Stream A_0, double A_1)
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
		byte[] bytes = BitConverter.GetBytes(A_1);
		A_0.Write(bytes, 0, 8);
		return 8;
	}

	// Token: 0x060013D4 RID: 5076 RVA: 0x0014958C File Offset: 0x0014858C
	public static string ᜁ(Stream A_0, int A_1)
	{
		switch (0)
		{
		default:
		{
			byte[] array2;
			for (;;)
			{
				byte[] array = new byte[4];
				int num = sprữ.ᜁ(A_0, array);
				array2 = new byte[num];
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00DC;
					case 1:
					{
						int num3;
						A_1 = num3;
						num2 = 7;
						continue;
					}
					case 2:
					{
						int num3;
						if (num3 >= num)
						{
							num2 = 6;
							continue;
						}
						num2 = 4;
						continue;
					}
					case 3:
						if (A_0.Read(array2, 0, num) == num)
						{
							int num3 = 0;
							num2 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_011B;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 8;
							continue;
						}
						break;
					case 4:
					{
						int num3;
						if (array2[num3] == 0)
						{
							num2 = 1;
							continue;
						}
						num3++;
						num2 = 5;
						continue;
					}
					case 5:
						goto IL_00DC;
					case 6:
						goto IL_00F8;
					case 7:
						goto IL_0119;
					case 8:
						goto IL_0099;
					}
					break;
					IL_00DC:
					num2 = 2;
				}
			}
			IL_0099:
			throw new IOException();
			IL_00F8:
			IL_0119:
			IL_011B:
			Encoding @default = Encoding.Default;
			string @string = @default.GetString(array2, 0, A_1);
			return sprữ.ᜀ(@string);
		}
		}
	}

	// Token: 0x060013D5 RID: 5077 RVA: 0x001496D0 File Offset: 0x001486D0
	public static string ᜀ(Stream A_0, int A_1)
	{
		switch (0)
		{
		default:
		{
			int num;
			byte[] array2;
			for (;;)
			{
				byte[] array = new byte[4];
				num = sprữ.ᜁ(A_0, array) * 2;
				array2 = new byte[num];
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						A_0.Position += (long)num3;
						goto IL_007C;
					}
					case 1:
						goto IL_006B;
					case 2:
					{
						if (A_0.Read(array2, 0, num) != num)
						{
							num2 = 1;
							continue;
						}
						int num3 = 4 - num % 4;
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					case 3:
					{
						int num3;
						if (num3 != 4)
						{
							num2 = 0;
							continue;
						}
						goto IL_00B9;
					}
					case 4:
						goto IL_00B9;
					}
					break;
					IL_007C:
					num2 = 4;
					continue;
					IL_00B9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007C;
					default:
						goto IL_00CF;
					}
				}
			}
			IL_006B:
			throw new IOException();
			IL_00CF:
			if (false)
			{
			}
			Encoding unicode = Encoding.Unicode;
			string @string = unicode.GetString(array2, 0, num);
			return sprữ.ᜀ(@string);
		}
		}
	}

	// Token: 0x060013D6 RID: 5078 RVA: 0x001497D0 File Offset: 0x001487D0
	public static int ᜁ(Stream A_0, string A_1)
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
		Encoding @default = Encoding.Default;
		return sprữ.ᜀ(A_0, A_1, @default, false);
	}

	// Token: 0x060013D7 RID: 5079 RVA: 0x0014981C File Offset: 0x0014881C
	public static int ᜀ(Stream A_0, string A_1)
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
		return sprữ.ᜀ(A_0, A_1, Encoding.Unicode, true);
	}

	// Token: 0x060013D8 RID: 5080 RVA: 0x00149864 File Offset: 0x00148864
	public static int ᜀ(Stream A_0, string A_1, Encoding A_2, bool A_3 = false)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			int num4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0152;
				case 1:
					if (true)
					{
					}
					break;
				case 2:
					A_1 += ClipboardData.b("橩", num);
					num2 = 0;
					continue;
				case 3:
					A_1 = ClipboardData.b("橩", num);
					num2 = 8;
					continue;
				case 4:
				{
					int num3;
					byte[] array = new byte[num3];
					A_0.Write(array, 0, array.Length);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0095;
					default:
						if (false)
						{
						}
						num2 = 9;
						continue;
					}
					break;
				}
				case 5:
					if (A_3)
					{
						num2 = 6;
						continue;
					}
					goto IL_01A0;
				case 6:
				{
					int num3 = 4 - num4 % 4;
					num2 = 10;
					continue;
				}
				case 7:
					if (A_1[A_1.Length - 1] != '\0')
					{
						num2 = 2;
						continue;
					}
					goto IL_0152;
				case 8:
					goto IL_0152;
				case 9:
					goto IL_0123;
				case 10:
				{
					int num3;
					if (num3 < 4)
					{
						goto IL_0095;
					}
					goto IL_01A0;
				}
				}
				if (string.IsNullOrEmpty(A_1))
				{
					num2 = 3;
					continue;
				}
				num2 = 7;
				continue;
				IL_0095:
				num2 = 4;
				continue;
				IL_0152:
				byte[] bytes = A_2.GetBytes(A_1);
				num4 = bytes.Length;
				int length = A_1.Length;
				byte[] bytes2 = BitConverter.GetBytes(length);
				A_0.Write(bytes2, 0, bytes2.Length);
				A_0.Write(bytes, 0, num4);
				num2 = 5;
			}
			IL_0123:
			IL_01A0:
			return 4 + num4;
		}
		}
	}

	// Token: 0x060013D9 RID: 5081 RVA: 0x00149A14 File Offset: 0x00148A14
	public static void ᜀ(Stream A_0, ref int A_1)
	{
		for (;;)
		{
			int num = A_1 % 4;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_004C;
				case 1:
					if (num != 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_0090;
				case 2:
				{
					if (true)
					{
					}
					int num3 = 0;
					int num4 = 4 - num;
					num2 = 0;
					continue;
				}
				case 3:
				{
					int num3;
					int num4;
					if (num3 >= num4)
					{
						goto IL_0058;
					}
					A_0.WriteByte(0);
					num3++;
					A_1++;
					num2 = 5;
					continue;
				}
				case 4:
					goto IL_0090;
				case 5:
					goto IL_004C;
				}
				break;
				IL_004C:
				num2 = 3;
				continue;
				IL_0058:
				num2 = 4;
				continue;
				IL_0090:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0058;
				default:
					goto IL_00A6;
				}
			}
		}
		IL_00A6:
		if (false)
		{
		}
	}

	// Token: 0x060013DA RID: 5082 RVA: 0x00149AD0 File Offset: 0x00148AD0
	private static string ᜀ(string A_0)
	{
		int num = 4;
		for (;;)
		{
			int num2;
			int num3;
			switch (num)
			{
			case 0:
				return A_0;
			case 1:
				num2 = A_0.Length;
				goto IL_00C6;
			case 2:
				num = 3;
				continue;
			case 3:
				num2 = 0;
				goto IL_00C6;
			case 5:
				if (A_0[num3 - 1] == '\0')
				{
					num = 8;
					continue;
				}
				return A_0;
			case 6:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008C;
				default:
					if (false)
					{
					}
					num = 5;
					continue;
				}
				break;
			case 7:
				if (num3 > 0)
				{
					num = 6;
					continue;
				}
				return A_0;
			case 8:
				goto IL_008C;
			}
			if (A_0 == null)
			{
				num = 2;
				continue;
			}
			num = 1;
			continue;
			IL_008C:
			A_0 = A_0.Substring(0, num3 - 1);
			num = 0;
			continue;
			IL_00C6:
			num3 = num2;
			num = 7;
		}
		return A_0;
	}

	// Token: 0x040018E6 RID: 6374
	public const int ᜀ = 4;

	// Token: 0x040018E7 RID: 6375
	private const int ᜁ = 2;

	// Token: 0x040018E8 RID: 6376
	private const int ᜂ = 8;
}
