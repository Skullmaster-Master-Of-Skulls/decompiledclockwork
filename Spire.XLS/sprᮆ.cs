using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020004C6 RID: 1222
internal class sprᮆ : spr\u237F
{
	// Token: 0x06004B3F RID: 19263 RVA: 0x002DC908 File Offset: 0x002DB908
	public override void ᜀ(Stream A_0, string A_1, spr\u20C3 A_2)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 != null)
					{
						num2 = 3;
						continue;
					}
					goto IL_01FF;
				case 1:
				{
					if (A_1.Length == 0)
					{
						num2 = 4;
						continue;
					}
					spr\u2256 spr_u = this.ᜀ(A_2, A_1);
					this.ᜀ(A_2);
					spr\u1FDC spr_u1FDC = A_2.ᜀ(RecordTableEnumerator.b("Ɇ❈⡊㽌㙎⅐❒ご㍖क़㩚㹜㑞`Ѣd", num));
					num2 = 5;
					continue;
				}
				case 3:
					num2 = 1;
					continue;
				case 4:
					goto IL_0233;
				case 5:
				{
					try
					{
						long length = A_0.Length;
						byte[] bytes = BitConverter.GetBytes(length);
						spr\u1FDC spr_u1FDC;
						spr_u1FDC.Write(bytes, 0, 8);
						spr\u2256 spr_u;
						Stream stream = this.ᜀ(A_0, this.ᜃ, spr_u.ᜅ().ᜀ());
						byte[] array = new byte[stream.Length];
						stream.Read(array, 0, array.Length);
						spr_u1FDC.Write(array, 0, array.Length);
						stream.Close();
						spr_u1FDC.Position = 0L;
						this.ᜀ(spr_u1FDC, this.ᜃ, spr_u.ᜅ().ᜀ(), spr_u.ᜄ().HashSize, spr_u);
						goto IL_0067;
					}
					finally
					{
						num2 = 2;
						for (;;)
						{
							spr\u1FDC spr_u1FDC;
							switch (num2)
							{
							case 0:
								goto IL_0162;
							case 1:
								((IDisposable)spr_u1FDC).Dispose();
								num2 = 0;
								continue;
							}
							if (spr_u1FDC == null)
							{
								break;
							}
							num2 = 1;
						}
						IL_0162:;
					}
					goto IL_0165;
					IL_0067:
					spr\u1FDC spr_u1FDC2 = A_2.ᜀ(RecordTableEnumerator.b("Ɇ❈⡊㽌㙎⅐❒㱔㡖㝘ቚ㍜㥞\u0e60", num));
					if (true)
					{
					}
					num2 = 7;
					continue;
				}
				case 6:
					goto IL_0062;
				case 7:
					goto IL_008E;
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				IL_0165:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0062;
				default:
					if (false)
					{
					}
					num2 = 0;
					break;
				}
			}
			IL_0062:
			goto IL_01EB;
			IL_008E:
			try
			{
				spr\u2256 spr_u;
				spr\u1FDC spr_u1FDC2;
				spr_u.ᜀ(spr_u1FDC2);
				return;
			}
			finally
			{
				num2 = 0;
				for (;;)
				{
					spr\u1FDC spr_u1FDC2;
					switch (num2)
					{
					case 1:
						goto IL_01E8;
					case 2:
						((IDisposable)spr_u1FDC2).Dispose();
						num2 = 1;
						continue;
					}
					if (spr_u1FDC2 == null)
					{
						break;
					}
					num2 = 2;
				}
				IL_01E8:;
			}
			IL_01EB:
			throw new ArgumentNullException(RecordTableEnumerator.b("⍆⡈㽊ⱌ", num));
			IL_01FF:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㝆⡈㡊㹌㡎㹐⅒ㅔ", num));
			IL_0233:
			goto IL_01FF;
		}
		}
	}

	// Token: 0x06004B40 RID: 19264 RVA: 0x002DCB9C File Offset: 0x002DBB9C
	internal new Stream ᜀ(Stream A_0, byte[] A_1, byte[] A_2)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			byte[] array;
			for (;;)
			{
				int num3;
				byte[] array2;
				int num5;
				uint num6;
				switch (num2)
				{
				case 0:
				{
					if (num3 == 0)
					{
						num2 = 6;
						continue;
					}
					array = new byte[array2.Length];
					byte[] array3 = new byte[4096];
					int num4 = 0;
					num2 = 4;
					continue;
				}
				case 1:
					if (num5 > 0)
					{
						num2 = 10;
						continue;
					}
					goto IL_021E;
				case 2:
					if (num5 > 0)
					{
						num2 = 14;
						continue;
					}
					goto IL_029C;
				case 4:
					goto IL_0076;
				case 5:
					goto IL_0219;
				case 6:
				{
					byte[] array4 = spr\u21CA.ᜀ(A_2, num6, null);
					byte[] array5 = spr\u21CA.ᜀ(array2, A_1, array4, 16);
					array = array5;
					num2 = 8;
					continue;
				}
				case 7:
					goto IL_021E;
				case 8:
					goto IL_0297;
				case 9:
					goto IL_0076;
				case 10:
					goto IL_0114;
				case 11:
					goto IL_0071;
				case 12:
					num5 = array2.Length % 4096;
					num2 = 2;
					continue;
				case 13:
				{
					if ((ulong)num6 >= (ulong)((long)num3))
					{
						num2 = 12;
						continue;
					}
					byte[] array3;
					int num4;
					Buffer.BlockCopy(array2, num4, array3, 0, array3.Length);
					byte[] array6 = spr\u21CA.ᜀ(A_2, num6, null);
					byte[] array7 = spr\u21CA.ᜀ(array3, A_1, array6, 16);
					Buffer.BlockCopy(array7, 0, array, num4, array7.Length);
					num4 += 4096;
					num6 += 1U;
					num2 = 9;
					continue;
				}
				case 14:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0114;
					default:
					{
						if (false)
						{
						}
						byte[] array3 = new byte[num5];
						int num4;
						Buffer.BlockCopy(array2, num4, array3, 0, array3.Length);
						byte[] array8 = spr\u21CA.ᜀ(A_2, num6, null);
						byte[] array9 = spr\u21CA.ᜀ(array3, A_1, array8, 16);
						Buffer.BlockCopy(array9, 0, array, num4, array9.Length);
						num2 = 5;
						continue;
					}
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				if (true)
				{
				}
				array2 = new byte[A_0.Length];
				A_0.Read(array2, 0, array2.Length);
				int num7 = array2.Length;
				num5 = num7 % 16;
				num2 = 1;
				continue;
				IL_0076:
				num2 = 13;
				continue;
				IL_0114:
				int num8 = num7 + (16 - num5);
				byte[] array10 = spr\u21CA.ᜀ(array2, num8, 0);
				array2 = array10;
				num2 = 7;
				continue;
				IL_021E:
				num3 = array2.Length / 4096;
				num6 = 0U;
				num2 = 0;
			}
			IL_0071:
			throw new ArgumentNullException(RecordTableEnumerator.b("ጿ㙁㙃⍅⥇❉", num));
			IL_0219:
			IL_0297:
			IL_029C:
			return new MemoryStream(array);
		}
		}
	}

	// Token: 0x06004B41 RID: 19265 RVA: 0x002DCE50 File Offset: 0x002DBE50
	protected new void ᜀ(spr\u20C3 A_0)
	{
		int num = 4;
		int num2 = 1;
		for (;;)
		{
			spr\u20C3 spr_u20C;
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				try
				{
					base.ᜄ(spr_u20C);
					base.ᜂ(spr_u20C);
					base.ᜃ(spr_u20C);
					base.ᜁ(spr_u20C);
					return;
				}
				finally
				{
					num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_008A;
							default:
								goto IL_00B0;
							}
							break;
						case 1:
							goto IL_008A;
						}
						if (spr_u20C != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_00B8;
						IL_008A:
						spr_u20C.Dispose();
						num2 = 0;
					}
					IL_00B0:
					if (false)
					{
					}
					IL_00B8:;
				}
				goto IL_00B9;
			case 2:
				goto IL_003D;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			IL_00B9:
			spr_u20C = A_0.ᜄ(RecordTableEnumerator.b("㰹砻弽㐿⍁ᝃ㙅⥇⥉⥋㵍", num));
			num2 = 0;
		}
		IL_003D:
		throw new ArgumentNullException(RecordTableEnumerator.b("䠹医儽㐿", num));
	}

	// Token: 0x06004B42 RID: 19266 RVA: 0x002DCF68 File Offset: 0x002DBF68
	internal new byte[] ᜀ(byte[] A_0, byte[] A_1, int A_2)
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
		byte[] array = base.ᜀ(16);
		byte[] array2 = new byte[] { 20, 110, 11, 231, 171, 172, 208, 214 };
		byte[] array3 = this.ᜀ(A_0, A_1, array2, A_2, A_1.Length);
		this.ᜃ = array;
		return spr\u21CA.ᜀ(array, array3, A_1, array3.Length);
	}

	// Token: 0x06004B43 RID: 19267 RVA: 0x002DCFE0 File Offset: 0x002DBFE0
	internal new byte[] ᜀ(byte[] A_0, byte[] A_1, byte[] A_2, int A_3)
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
		byte[] array = new byte[] { 254, 167, 210, 118, 59, 75, 158, 121 };
		byte[] array2 = this.ᜀ(A_1, A_2, array, A_3, 16);
		return spr\u21CA.ᜀ(A_0, array2, A_2, array2.Length);
	}

	// Token: 0x06004B44 RID: 19268 RVA: 0x002DD04C File Offset: 0x002DC04C
	internal byte[] ᜁ(byte[] A_0, byte[] A_1, byte[] A_2, int A_3)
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
		byte[] array = spr\u21CA.ᜀ(A_0, null);
		array = spr\u21CA.ᜀ(array, 32, 0);
		byte[] array2 = new byte[] { 215, 170, 15, 109, 48, 97, 52, 78 };
		byte[] array3 = this.ᜀ(A_1, A_2, array2, A_3, A_2.Length);
		return spr\u21CA.ᜀ(array, array3, A_2, array3.Length);
	}

	// Token: 0x06004B45 RID: 19269 RVA: 0x002DD0CC File Offset: 0x002DC0CC
	internal new byte[] ᜀ(byte[] A_0, byte[] A_1, byte[] A_2, int A_3, int A_4)
	{
		switch (0)
		{
		default:
		{
			SHA1CryptoServiceProvider sha1CryptoServiceProvider;
			byte[] array;
			byte[] array3;
			for (;;)
			{
				sha1CryptoServiceProvider = new SHA1CryptoServiceProvider();
				array = sprṯ.ᜀ(A_1, A_0);
				byte[] array2 = sha1CryptoServiceProvider.ComputeHash(array);
				array3 = array2;
				uint num = 0U;
				if (true)
				{
				}
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_005F;
					case 1:
					{
						if ((ulong)num >= (ulong)((long)A_3))
						{
							num2 = 3;
							continue;
						}
						byte[] bytes = BitConverter.GetBytes(num);
						array = sprṯ.ᜀ(bytes, array3);
						array3 = sha1CryptoServiceProvider.ComputeHash(array);
						num += 1U;
						num2 = 0;
						continue;
					}
					case 2:
						goto IL_005F;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_008F;
						}
						break;
					}
					break;
					IL_005F:
					num2 = 1;
				}
			}
			IL_008F:
			if (false)
			{
			}
			array = sprṯ.ᜀ(array3, A_2);
			byte[] array4 = sha1CryptoServiceProvider.ComputeHash(array);
			return spr\u21CA.ᜀ(array4, A_4, 54);
		}
		}
	}

	// Token: 0x06004B46 RID: 19270 RVA: 0x002DD1C0 File Offset: 0x002DC1C0
	protected new spr\u2256 ᜀ(spr\u20C3 A_0, string A_1)
	{
		int num = 2;
		while (A_0 == null)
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
				throw new ArgumentNullException(RecordTableEnumerator.b("䨷唹医䨽", num));
			}
		}
		spr\u2256 spr_u = new spr\u2256();
		spr_u.ᜁ(262148);
		spr_u.ᜀ(64);
		int num2 = spr_u.ᜄ().SpinCount;
		byte[] bytes = Encoding.Unicode.GetBytes(A_1);
		byte[] array = base.ᜀ(16);
		spr_u.ᜄ().KeyValue = this.ᜀ(bytes, array, num2);
		byte[] array2 = base.ᜀ(16);
		spr_u.ᜄ().VerifierHashInput = this.ᜀ(array2, bytes, array, num2);
		spr_u.ᜄ().VerifierHashValue = this.ᜁ(array2, bytes, array, num2);
		spr_u.ᜄ().SaltValue = array;
		byte[] array3;
		spr_u.ᜅ().ᜀ(array3 = base.ᜀ(16));
		return spr_u;
	}

	// Token: 0x06004B47 RID: 19271 RVA: 0x002DD2C8 File Offset: 0x002DC2C8
	internal new void ᜀ(Stream A_0, byte[] A_1, byte[] A_2, int A_3, spr\u2256 A_4)
	{
		int num = 13;
		while (A_0 == null)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("♂⭄⑆㭈㉊㵌㭎㑐㝒畔ݖ㡘㡚㙜㹞٠٢", num));
			}
		}
		byte[] array = base.ᜀ(A_3);
		byte[] array2 = new byte[] { 95, 178, 173, 1, 12, 185, 225, 246 };
		byte[] array3 = spr\u21CA.ᜀ(A_2, array2, null);
		array = spr\u21CA.ᜀ(array, 2 * A_1.Length, 0);
		byte[] array4 = spr\u21CA.ᜀ(array, A_1, array3, A_1.Length);
		A_4.ᜂ().ᜁ(array4);
		HMACSHA1 hmacsha = new HMACSHA1();
		hmacsha.Key = array;
		byte[] array5 = new byte[A_0.Length];
		A_0.Read(array5, 0, array5.Length);
		byte[] array6 = hmacsha.ComputeHash(array5);
		array6 = spr\u21CA.ᜀ(array6, 2 * A_1.Length, 0);
		array2 = new byte[] { 160, 103, 127, 2, 178, 44, 132, 51 };
		array3 = spr\u21CA.ᜀ(A_2, array2, null);
		A_4.ᜂ().ᜀ(spr\u21CA.ᜀ(array6, A_1, array3, A_1.Length));
	}

	// Token: 0x04002204 RID: 8708
	internal new const int ᜀ = 4096;

	// Token: 0x04002205 RID: 8709
	internal new const int ᜁ = 262148;

	// Token: 0x04002206 RID: 8710
	internal new const int ᜂ = 64;

	// Token: 0x04002207 RID: 8711
	private new byte[] ᜃ;
}
