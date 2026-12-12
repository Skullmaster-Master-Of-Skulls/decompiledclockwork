using System;
using System.IO;
using System.Security.Cryptography;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020002DB RID: 731
internal sealed class spr\u21CA
{
	// Token: 0x06002CD4 RID: 11476 RVA: 0x001938BC File Offset: 0x001928BC
	internal static byte[] ᜀ(byte[] A_0, byte[] A_1, byte[] A_2, int A_3)
	{
		switch (0)
		{
		default:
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
				break;
			}
			byte[] array;
			for (;;)
			{
				int num = 0;
				spr\u1C4C spr_u1C4C = new spr\u1C4C(spr\u1C4C.KeySize.Bits128, A_1);
				array = new byte[A_0.Length];
				byte[] array2 = new byte[A_3];
				Buffer.BlockCopy(A_0, 0, array2, 0, array2.Length);
				byte[] array3 = spr\u21CA.ᜀ(array2, A_2);
				byte[] array4 = new byte[A_3];
				spr_u1C4C.ᜁ(array3, array4);
				Buffer.BlockCopy(array4, 0, array, 0, array4.Length);
				num += A_3;
				int num2 = 3;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
					{
						if (num >= A_0.Length)
						{
							num2 = 2;
							continue;
						}
						byte[] array5 = new byte[A_3];
						Buffer.BlockCopy(A_0, num, array5, 0, array2.Length);
						array3 = spr\u21CA.ᜀ(array5, array4);
						spr_u1C4C.ᜁ(array3, array4);
						Buffer.BlockCopy(array4, 0, array, num, array4.Length);
						num += A_3;
						num2 = 1;
						continue;
					}
					case 1:
						goto IL_00B6;
					case 2:
						return array;
					case 3:
						goto IL_00B6;
					}
					break;
					IL_00B6:
					num2 = 0;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06002CD5 RID: 11477 RVA: 0x001939EC File Offset: 0x001929EC
	internal static byte[] ᜀ(byte[] A_0, byte[] A_1, byte[] A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			ICryptoTransform cryptoTransform = new RijndaelManaged
			{
				KeySize = A_3 * 8,
				BlockSize = 128,
				Mode = CipherMode.CBC,
				Padding = PaddingMode.Zeros,
				Key = A_1,
				IV = A_2
			}.CreateDecryptor();
			MemoryStream memoryStream = new MemoryStream();
			byte[] array;
			try
			{
				CryptoStream cryptoStream = new CryptoStream(memoryStream, cryptoTransform, CryptoStreamMode.Write);
				try
				{
					cryptoStream.Write(A_0, 0, A_0.Length);
				}
				finally
				{
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							((IDisposable)cryptoStream).Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_00AE;
						}
						if (cryptoStream == null)
						{
							break;
						}
						num = 1;
					}
					IL_00AE:;
				}
				array = memoryStream.ToArray();
			}
			finally
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						((IDisposable)memoryStream).Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_00F6;
					}
					if (memoryStream == null)
					{
						break;
					}
					num = 1;
				}
				IL_00F6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00F6;
				default:
					if (false)
					{
					}
					break;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06002CD6 RID: 11478 RVA: 0x00193B38 File Offset: 0x00192B38
	internal static HMAC ᜁ(string A_0)
	{
		int num = 7;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0063;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 1:
			{
				string text;
				if (!(text == RecordTableEnumerator.b("渼眾@牂", num)))
				{
					num2 = 14;
					continue;
				}
				goto IL_0189;
			}
			case 2:
				num2 = 10;
				continue;
			case 3:
				num2 = 11;
				continue;
			case 4:
			{
				string text;
				if ((text = A_0.ToUpper()) != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_01DB;
			}
			case 5:
			{
				string text;
				if (!(text == RecordTableEnumerator.b("渼眾@療瑄畆", num)))
				{
					num2 = 13;
					continue;
				}
				goto IL_0117;
			}
			case 6:
				goto IL_0063;
			case 7:
				num2 = 1;
				continue;
			case 8:
				goto IL_01A2;
			case 10:
			{
				string text;
				if (!(text == RecordTableEnumerator.b("瀼笾瑀", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_0111;
			}
			case 11:
			{
				string text;
				if (!(text == RecordTableEnumerator.b("渼眾@灂組獆", num)))
				{
					num2 = 7;
					continue;
				}
				goto IL_0068;
			}
			case 12:
			{
				string text;
				if (!(text == RecordTableEnumerator.b("渼眾@煂灄煆", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_00E6;
			}
			case 13:
				if (true)
				{
				}
				num2 = 8;
				continue;
			case 14:
				num2 = 12;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 6;
			}
			else
			{
				num2 = 4;
			}
		}
		IL_0063:
		return new HMACSHA1();
		IL_0068:
		return new HMACSHA384();
		IL_00E6:
		return new HMACSHA256();
		IL_0111:
		return new HMACMD5();
		IL_0117:
		return new HMACSHA512();
		IL_0189:
		return new HMACSHA1();
		IL_01A2:
		IL_01DB:
		throw new NotImplementedException(string.Format(RecordTableEnumerator.b("格儾㉀㙂㕄㝆♈㥊㥌⩎㕐獒㵔㙖⩘㍚絜㹞ൠѢ\u0a64ᕦhὪլɮ兰ࡲ䕴੶", num), A_0));
	}

	// Token: 0x06002CD7 RID: 11479 RVA: 0x00193D3C File Offset: 0x00192D3C
	internal static HashAlgorithm ᜀ(string A_0)
	{
		int num = 6;
		int num2 = 10;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 4;
				continue;
			case 1:
				goto IL_019A;
			case 2:
			{
				string text;
				if ((text = A_0.ToUpper()) != null)
				{
					num2 = 0;
					continue;
				}
				goto IL_01DB;
			}
			case 3:
				num2 = 8;
				continue;
			case 4:
			{
				string text;
				if (!(text == RecordTableEnumerator.b("焻稽甿", num)))
				{
					num2 = 7;
					continue;
				}
				goto IL_0111;
			}
			case 5:
			{
				string text;
				if (!(text == RecordTableEnumerator.b("漻瘽Ŀ睁畃瑅", num)))
				{
					num2 = 12;
					continue;
				}
				goto IL_0117;
			}
			case 6:
			{
				string text;
				if (!(text == RecordTableEnumerator.b("漻瘽Ŀ獁", num)))
				{
					num2 = 9;
					continue;
				}
				goto IL_0068;
			}
			case 7:
				num2 = 6;
				continue;
			case 8:
			{
				string text;
				if (!(text == RecordTableEnumerator.b("漻瘽Ŀ煁籃牅", num)))
				{
					num2 = 14;
					continue;
				}
				goto IL_00E6;
			}
			case 9:
				num2 = 13;
				continue;
			case 11:
				goto IL_0063;
			case 12:
				num2 = 1;
				continue;
			case 13:
			{
				string text;
				if (!(text == RecordTableEnumerator.b("漻瘽Ŀ灁煃灅", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_0189;
			}
			case 14:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0063;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 11;
			}
			else
			{
				num2 = 2;
			}
		}
		IL_0063:
		return new SHA1CryptoServiceProvider();
		IL_0068:
		return new SHA1CryptoServiceProvider();
		IL_00E6:
		return new SHA384CryptoServiceProvider();
		IL_0111:
		return new MD5CryptoServiceProvider();
		IL_0117:
		return new SHA512CryptoServiceProvider();
		IL_0189:
		return new SHA256CryptoServiceProvider();
		IL_019A:
		if (true)
		{
		}
		IL_01DB:
		throw new NotImplementedException(string.Format(RecordTableEnumerator.b("椻倽㌿㝁㑃㙅❇㡉㡋⭍㑏牑㱓㝕⭗㉙籛㽝\u0c5fա\u0b63ᑥŧṩѫ\u036d偯ॱ䑳୵", num), A_0));
	}

	// Token: 0x06002CD8 RID: 11480 RVA: 0x00193F40 File Offset: 0x00192F40
	internal static byte[] ᜀ(byte[] A_0, byte[] A_1, byte[] A_2, int A_3, int A_4, string A_5 = null)
	{
		switch (0)
		{
		default:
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
				break;
			}
			HashAlgorithm hashAlgorithm;
			byte[] array;
			byte[] array3;
			for (;;)
			{
				hashAlgorithm = spr\u21CA.ᜀ(A_5);
				array = sprṯ.ᜀ(A_1, A_0);
				byte[] array2 = hashAlgorithm.ComputeHash(array);
				array3 = array2;
				uint num = 0U;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0096;
					case 1:
						goto IL_0075;
					case 2:
						goto IL_0075;
					case 3:
					{
						if ((ulong)num >= (ulong)((long)A_3))
						{
							if (true)
							{
							}
							num2 = 0;
							continue;
						}
						byte[] bytes = BitConverter.GetBytes(num);
						array = sprṯ.ᜀ(bytes, array3);
						array3 = hashAlgorithm.ComputeHash(array);
						num += 1U;
						num2 = 1;
						continue;
					}
					}
					break;
					IL_0075:
					num2 = 3;
				}
			}
			IL_0096:
			array = sprṯ.ᜀ(array3, A_2);
			byte[] array4 = hashAlgorithm.ComputeHash(array);
			return spr\u21CA.ᜀ(array4, A_4, 54);
		}
		}
	}

	// Token: 0x06002CD9 RID: 11481 RVA: 0x00194034 File Offset: 0x00193034
	internal static byte[] ᜀ(byte[] A_0, uint A_1, string A_2 = null)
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
		HashAlgorithm hashAlgorithm = spr\u21CA.ᜀ(A_2);
		byte[] bytes = BitConverter.GetBytes(A_1);
		byte[] array = sprṯ.ᜀ(A_0, bytes);
		byte[] array2 = hashAlgorithm.ComputeHash(array);
		byte[] array3 = new byte[16];
		Buffer.BlockCopy(array2, 0, array3, 0, array3.Length);
		return array3;
	}

	// Token: 0x06002CDA RID: 11482 RVA: 0x001940A8 File Offset: 0x001930A8
	internal static byte[] ᜀ(byte[] A_0, byte[] A_1, string A_2 = null)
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
		HashAlgorithm hashAlgorithm = spr\u21CA.ᜀ(A_2);
		byte[] array = sprṯ.ᜀ(A_0, A_1);
		byte[] array2 = hashAlgorithm.ComputeHash(array);
		byte[] array3 = new byte[16];
		Buffer.BlockCopy(array2, 0, array3, 0, array3.Length);
		return array3;
	}

	// Token: 0x06002CDB RID: 11483 RVA: 0x00194110 File Offset: 0x00193110
	internal static byte[] ᜀ(byte[] A_0, string A_1 = null)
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
		HashAlgorithm hashAlgorithm = spr\u21CA.ᜀ(A_1);
		return hashAlgorithm.ComputeHash(A_0);
	}

	// Token: 0x06002CDC RID: 11484 RVA: 0x0019415C File Offset: 0x0019315C
	internal static byte[] ᜀ(byte[] A_0, byte[] A_1)
	{
		byte[] array;
		for (;;)
		{
			IL_0018:
			array = new byte[A_0.Length];
			int num = 0;
			for (;;)
			{
				if (true)
				{
				}
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0035;
					case 1:
					{
						if (num >= array.Length)
						{
							num2 = 3;
							continue;
						}
						int num3 = num % A_1.Length;
						array[num] = A_0[num] ^ A_1[num3];
						num++;
						num2 = 0;
						continue;
					}
					case 2:
						goto IL_0035;
					case 3:
						goto IL_0055;
					}
					goto IL_0018;
					IL_0035:
					num2 = 1;
				}
				IL_0055:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_008C;
				}
			}
		}
		IL_008C:
		if (false)
		{
		}
		return array;
	}

	// Token: 0x06002CDD RID: 11485 RVA: 0x001941FC File Offset: 0x001931FC
	internal static byte[] ᜀ(byte[] A_0, int A_1, byte A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				byte[] array = new byte[A_1];
				int num = A_1 - A_0.Length;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00F7;
						default:
							if (false)
							{
							}
							goto IL_009B;
						}
						break;
					case 1:
						return A_0;
					case 2:
						if (num == 0)
						{
							num2 = 1;
							continue;
						}
						num2 = 8;
						continue;
					case 3:
					{
						int num3;
						if (num3 >= A_1)
						{
							num2 = 6;
							continue;
						}
						byte[] array2;
						Buffer.BlockCopy(array2, 0, array, num3, array2.Length);
						num3 += array2.Length;
						num2 = 4;
						continue;
					}
					case 4:
						goto IL_009B;
					case 5:
						Buffer.BlockCopy(A_0, 0, array, 0, array.Length);
						num2 = 7;
						continue;
					case 6:
						return array;
					case 7:
						return array;
					case 8:
					{
						if (num < 0)
						{
							num2 = 5;
							continue;
						}
						byte[] array2 = new byte[] { A_2 };
						Buffer.BlockCopy(A_0, 0, array, 0, A_0.Length);
						int num3 = A_0.Length;
						goto IL_00F7;
					}
					}
					break;
					IL_009B:
					num2 = 3;
					continue;
					IL_00F7:
					if (true)
					{
					}
					num2 = 0;
				}
			}
			return A_0;
		}
	}
}
