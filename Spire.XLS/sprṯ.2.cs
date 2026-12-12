using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

// Token: 0x0200055E RID: 1374
internal sealed class sprṯ
{
	// Token: 0x060052D5 RID: 21205 RVA: 0x0033C3A4 File Offset: 0x0033B3A4
	public static int ᜀ(Stream A_0, byte[] A_1)
	{
		if (A_0.Read(A_1, 0, 4) == 4)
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
				return BitConverter.ToInt32(A_1, 0);
			}
		}
		if (true)
		{
		}
		throw new InvalidDataException();
	}

	// Token: 0x060052D6 RID: 21206 RVA: 0x0033C3FC File Offset: 0x0033B3FC
	public static string ᜁ(Stream A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				byte[] array = new byte[4];
				int num = sprṯ.ᜀ(A_0, array);
				array = new byte[num];
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						string @string;
						return @string;
					}
					case 1:
						goto IL_0067;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0067;
						default:
						{
							if (false)
							{
							}
							int num3;
							A_0.Position += (long)(4 - num3);
							num2 = 0;
							continue;
						}
						}
						break;
					case 3:
					{
						if (A_0.Read(array, 0, num) != num)
						{
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						string @string = Encoding.Unicode.GetString(array, 0, array.Length);
						int num3 = num % 4;
						num2 = 4;
						continue;
					}
					case 4:
					{
						int num3;
						if (num3 != 0)
						{
							num2 = 2;
							continue;
						}
						string @string;
						return @string;
					}
					}
					break;
				}
			}
			IL_0067:
			throw new InvalidDataException();
		}
	}

	// Token: 0x060052D7 RID: 21207 RVA: 0x0033C4F0 File Offset: 0x0033B4F0
	public static string ᜀ(Stream A_0)
	{
		StringBuilder stringBuilder;
		for (;;)
		{
			stringBuilder = new StringBuilder();
			byte[] array = new byte[2];
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0037;
				case 1:
				{
					if (true)
					{
					}
					string @string;
					if (@string[0] != '\0')
					{
						num = 4;
						continue;
					}
					goto IL_00C6;
				}
				case 2:
				{
					if (A_0.Read(array, 0, 2) <= 0)
					{
						goto IL_004B;
					}
					string @string = Encoding.Unicode.GetString(array, 0, array.Length);
					num = 1;
					continue;
				}
				case 3:
					goto IL_0037;
				case 4:
				{
					string @string;
					stringBuilder.Append(@string);
					num = 0;
					continue;
				}
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004B;
					default:
						goto IL_0069;
					}
					break;
				}
				break;
				IL_0037:
				num = 2;
				continue;
				IL_004B:
				num = 5;
			}
		}
		IL_0069:
		if (false)
		{
		}
		IL_00C6:
		return stringBuilder.ToString();
	}

	// Token: 0x060052D8 RID: 21208 RVA: 0x0033C5CC File Offset: 0x0033B5CC
	public static void ᜀ(Stream A_0, int A_1)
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
		A_0.Write(bytes, 0, 4);
	}

	// Token: 0x060052D9 RID: 21209 RVA: 0x0033C618 File Offset: 0x0033B618
	public static void ᜁ(Stream A_0, string A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				byte[] bytes = Encoding.Unicode.GetBytes(A_1);
				int num = bytes.Length;
				sprṯ.ᜀ(A_0, num);
				A_0.Write(bytes, 0, num);
				int num2 = num % 4;
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (num2 != 0)
						{
							num3 = 2;
							continue;
						}
						return;
					case 1:
						goto IL_006D;
					case 2:
					{
						int num4 = 0;
						int num5 = 4 - num2;
						num3 = 4;
						continue;
					}
					case 3:
					{
						int num4;
						int num5;
						if (num4 >= num5)
						{
							num3 = 5;
							continue;
						}
						A_0.WriteByte(0);
						num4++;
						num3 = 1;
						continue;
					}
					case 4:
						IL_00E6:
						goto IL_006D;
					case 5:
						goto IL_00A6;
					}
					break;
					IL_006D:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E6;
					default:
						if (false)
						{
						}
						num3 = 3;
						break;
					}
				}
			}
			IL_00A6:
			if (true)
			{
			}
			return;
		}
	}

	// Token: 0x060052DA RID: 21210 RVA: 0x0033C710 File Offset: 0x0033B710
	public static void ᜀ(Stream A_0, string A_1)
	{
		for (;;)
		{
			int length = A_1.Length;
			byte[] bytes = Encoding.Unicode.GetBytes(A_1);
			A_0.Write(bytes, 0, bytes.Length);
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0045;
					default:
						if (false)
						{
						}
						if (A_1[length - 1] != '\0')
						{
							num = 4;
							continue;
						}
						return;
					}
					break;
				case 2:
					num = 1;
					continue;
				case 3:
					if (length != 0)
					{
						goto IL_0045;
					}
					goto IL_0057;
				case 4:
					goto IL_0057;
				}
				break;
				IL_0045:
				if (true)
				{
				}
				num = 2;
				continue;
				IL_0057:
				A_0.WriteByte(0);
				A_0.WriteByte(0);
				num = 0;
			}
		}
	}

	// Token: 0x060052DB RID: 21211 RVA: 0x0033C7D4 File Offset: 0x0033B7D4
	internal static byte[] ᜀ(string A_0, byte[] A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			byte[] array9;
			for (;;)
			{
				for (;;)
				{
					SHA1CryptoServiceProvider sha1CryptoServiceProvider = new SHA1CryptoServiceProvider();
					byte[] bytes = Encoding.Unicode.GetBytes(A_0);
					byte[] array = new byte[A_1.Length + bytes.Length];
					Buffer.BlockCopy(A_1, 0, array, 0, A_1.Length);
					Buffer.BlockCopy(bytes, 0, array, A_1.Length, bytes.Length);
					byte[] array2 = sha1CryptoServiceProvider.ComputeHash(array);
					byte[] array3 = new byte[array2.Length + 4];
					byte[] array4 = array2;
					int num = 0;
					int num2 = 7;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							int num3;
							if (num3 >= 64)
							{
								num2 = 5;
								continue;
							}
							byte[] array5;
							array5[num3] = 54;
							num3++;
							num2 = 13;
							continue;
						}
						case 1:
						{
							int num4;
							int num5;
							if (num4 >= num5)
							{
								num2 = 19;
								continue;
							}
							byte[] array5;
							byte[] array6 = array5;
							int num6 = num4;
							byte[] array7;
							array6[num6] ^= array7[num4];
							num4++;
							num2 = 11;
							continue;
						}
						case 2:
						{
							byte[] array8 = BitConverter.GetBytes(0);
							Buffer.BlockCopy(array4, 0, array3, 0, array4.Length);
							Buffer.BlockCopy(array8, 0, array3, array4.Length, array8.Length);
							byte[] array7 = sha1CryptoServiceProvider.ComputeHash(array3);
							byte[] array5 = new byte[64];
							int num3 = 0;
							num2 = 4;
							continue;
						}
						case 3:
							if (A_2 <= array9.Length)
							{
								num2 = 12;
								continue;
							}
							goto IL_038D;
						case 4:
							goto IL_0317;
						case 5:
						{
							int num4 = 0;
							byte[] array7;
							int num5 = array7.Length;
							num2 = 15;
							continue;
						}
						case 6:
							goto IL_0123;
						case 7:
							goto IL_0151;
						case 8:
							goto IL_0123;
						case 9:
						{
							if (num >= 50000)
							{
								num2 = 2;
								continue;
							}
							byte[] array8 = BitConverter.GetBytes(num);
							Buffer.BlockCopy(array8, 0, array3, 0, array8.Length);
							Buffer.BlockCopy(array4, 0, array3, array8.Length, array4.Length);
							array4 = sha1CryptoServiceProvider.ComputeHash(array3);
							num++;
							num2 = 18;
							continue;
						}
						case 10:
						{
							byte[] array5;
							sha1CryptoServiceProvider.ComputeHash(array5);
							num2 = 3;
							continue;
						}
						case 11:
							goto IL_01B4;
						case 12:
							goto IL_025F;
						case 13:
							goto IL_0317;
						case 14:
							goto IL_0177;
						case 15:
							goto IL_01B4;
						case 16:
						{
							int num7;
							if (num7 >= 64)
							{
								num2 = 21;
								continue;
							}
							byte[] array5;
							array5[num7] = 92;
							num7++;
							num2 = 20;
							continue;
						}
						case 17:
						{
							int num8;
							int num9;
							if (num8 >= num9)
							{
								if (true)
								{
								}
								num2 = 10;
								continue;
							}
							byte[] array5;
							byte[] array10 = array5;
							int num10 = num8;
							byte[] array7;
							array10[num10] ^= array7[num8];
							num8++;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 6;
								continue;
							}
							break;
						}
						case 18:
							goto IL_0151;
						case 19:
						{
							byte[] array5;
							array9 = sha1CryptoServiceProvider.ComputeHash(array5);
							int num7 = 0;
							num2 = 14;
							continue;
						}
						case 20:
							goto IL_0177;
						case 21:
						{
							int num8 = 0;
							byte[] array7;
							int num9 = array7.Length;
							num2 = 8;
							continue;
						}
						}
						break;
						IL_0123:
						num2 = 17;
						continue;
						IL_0151:
						num2 = 9;
						continue;
						IL_0177:
						num2 = 16;
						continue;
						IL_01B4:
						num2 = 1;
						continue;
						IL_0317:
						num2 = 0;
					}
				}
			}
			IL_025F:
			byte[] array11 = new byte[A_2];
			Buffer.BlockCopy(array9, 0, array11, 0, A_2);
			return array11;
			IL_038D:
			throw new NotImplementedException();
		}
		}
	}

	// Token: 0x060052DC RID: 21212 RVA: 0x0033CB74 File Offset: 0x0033BB74
	internal static byte[] ᜀ(byte[] A_0, sprṯ.ᜀ A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			byte[] array;
			for (;;)
			{
				int num = A_0.Length;
				array = new byte[num];
				byte[] array2 = new byte[A_2];
				byte[] array3 = new byte[A_2];
				int num2 = 0;
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return array;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00DA;
						default:
							if (false)
							{
							}
							goto IL_0074;
						}
						break;
					case 2:
					{
						if (true)
						{
						}
						if (num2 >= num)
						{
							num3 = 0;
							continue;
						}
						int num4 = num - num2;
						int num5 = Math.Min(num4, A_2);
						Buffer.BlockCopy(A_0, num2, array2, 0, num5);
						A_1(array2, array3);
						Buffer.BlockCopy(array3, 0, array, num2, num5);
						num2 += A_2;
						num3 = 3;
						continue;
					}
					case 3:
						goto IL_00DA;
					}
					break;
					IL_0074:
					num3 = 2;
					continue;
					IL_00DA:
					goto IL_0074;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x060052DD RID: 21213 RVA: 0x0033CC60 File Offset: 0x0033BC60
	public static byte[] ᜀ(byte[] A_0, byte[] A_1)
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
		int num = A_0.Length;
		int num2 = A_1.Length;
		int num3 = num + num2;
		byte[] array = new byte[num3];
		Buffer.BlockCopy(A_0, 0, array, 0, num);
		Buffer.BlockCopy(A_1, 0, array, num, num2);
		return array;
	}

	// Token: 0x040026BA RID: 9914
	internal const int ᜀ = 262148;

	// Token: 0x040026BB RID: 9915
	private const int ᜁ = 50000;

	// Token: 0x040026BC RID: 9916
	internal const string ᜂ = "EncryptionInfo";

	// Token: 0x040026BD RID: 9917
	internal const string ᜃ = "\u0006DataSpaces";

	// Token: 0x040026BE RID: 9918
	internal const string ᜄ = "DataSpaceMap";

	// Token: 0x040026BF RID: 9919
	internal const string ᜅ = "\u0006Primary";

	// Token: 0x040026C0 RID: 9920
	internal const string ᜆ = "DataSpaceInfo";

	// Token: 0x040026C1 RID: 9921
	internal const string ᜇ = "TransformInfo";

	// Token: 0x040026C2 RID: 9922
	internal const string ᜈ = "EncryptedPackage";

	// Token: 0x040026C3 RID: 9923
	internal const string ᜉ = "StrongEncryptionDataSpace";

	// Token: 0x040026C4 RID: 9924
	internal const string ᜊ = "StrongEncryptionTransform";

	// Token: 0x040026C5 RID: 9925
	internal const string ᜋ = "Version";

	// Token: 0x0200055F RID: 1375
	// (Invoke) Token: 0x060052E0 RID: 21216
	internal delegate void ᜀ(byte[] A_0, byte[] A_1);
}
