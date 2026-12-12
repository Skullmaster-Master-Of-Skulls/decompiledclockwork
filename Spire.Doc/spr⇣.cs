using System;
using System.Security.Cryptography;
using System.Text;
using Spire.CompoundFile.Doc;

// Token: 0x02000203 RID: 515
[CLSCompliant(false)]
internal class spr\u21E3
{
	// Token: 0x06001839 RID: 6201 RVA: 0x001751E4 File Offset: 0x001741E4
	internal spr\u21E3()
	{
	}

	// Token: 0x0600183A RID: 6202 RVA: 0x001751F8 File Offset: 0x001741F8
	internal byte[] ᜀ(byte[] A_0, uint A_1)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			byte[] array2;
			for (;;)
			{
				byte[] array = new byte[4];
				int num2 = 0;
				int num3 = 15;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_010B;
					case 1:
					{
						string text = text.Trim().Trim(new char[] { '\ufeff' });
						text = text.ToUpper();
						byte[] bytes = Encoding.Unicode.GetBytes(text);
						array2 = this.ᜀ(A_0, bytes);
						SHA1 sha = new SHA1Managed();
						array2 = sha.ComputeHash(array2);
						byte[] array3 = new byte[24];
						int num4 = 0;
						num3 = 5;
						continue;
					}
					case 2:
						goto IL_01AE;
					case 3:
					{
						int num5;
						if (num5 >= 4)
						{
							num3 = 9;
							continue;
						}
						byte[] array3;
						int num6;
						array3[array2.Length + num5] = (byte)num6;
						num6 >>= 8;
						num5++;
						num3 = 2;
						continue;
					}
					case 4:
						return array2;
					case 5:
						goto IL_01D0;
					case 6:
					{
						int num4;
						if (num4 >= 100000)
						{
							num3 = 4;
							continue;
						}
						byte[] array3;
						array2.CopyTo(array3, 0);
						int num6 = num4;
						int num5 = 0;
						num3 = 8;
						continue;
					}
					case 7:
						goto IL_01D0;
					case 8:
						goto IL_01AE;
					case 9:
					{
						SHA1 sha;
						byte[] array3;
						array2 = sha.ComputeHash(array3);
						int num4;
						num4++;
						num3 = 7;
						continue;
					}
					case 10:
						goto IL_01F6;
					case 11:
					{
						int num7;
						if (num7 >= 4)
						{
							goto IL_0206;
						}
						string text;
						text += array[num7].ToString(ClipboardData.b("⽶䭸", num));
						num7++;
						num3 = 10;
						continue;
					}
					case 12:
					{
						string text = string.Empty;
						int num7 = 0;
						num3 = 14;
						continue;
					}
					case 13:
						if (true)
						{
						}
						if (num2 < 4)
						{
							array[num2] = Convert.ToByte((uint)((ulong)A_1 & (ulong)(255L << ((num2 * 8) & 31))) >> num2 * 8);
							num2++;
							num3 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0206;
						default:
							if (false)
							{
							}
							num3 = 12;
							continue;
						}
						break;
					case 14:
						goto IL_01F6;
					case 15:
						goto IL_010B;
					}
					break;
					IL_010B:
					num3 = 13;
					continue;
					IL_01AE:
					num3 = 3;
					continue;
					IL_01D0:
					num3 = 6;
					continue;
					IL_01F6:
					num3 = 11;
					continue;
					IL_0206:
					num3 = 1;
				}
			}
			return array2;
		}
		}
	}

	// Token: 0x0600183B RID: 6203 RVA: 0x0017548C File Offset: 0x0017448C
	private byte[] ᜀ(byte[] A_0, byte[] A_1)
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
		byte[] array = new byte[A_0.Length + A_1.Length];
		Buffer.BlockCopy(A_0, 0, array, 0, A_0.Length);
		Buffer.BlockCopy(A_1, 0, array, A_0.Length, A_1.Length);
		return array;
	}

	// Token: 0x0600183C RID: 6204 RVA: 0x001754F0 File Offset: 0x001744F0
	internal byte[] ᜀ(int A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (0)
			{
			default:
			{
				int num2 = 2;
				for (;;)
				{
					byte[] array;
					int num3;
					Random random;
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_00D3;
					case 1:
						return array;
					case 3:
						if (num3 >= A_0)
						{
							num2 = 1;
							continue;
						}
						array[num3] = (byte)random.Next(num4);
						num3++;
						num2 = 4;
						continue;
					case 4:
						goto IL_00D3;
					case 5:
						goto IL_004E;
					}
					if (A_0 <= 0)
					{
						num2 = 5;
						continue;
					}
					array = new byte[A_0];
					random = new Random((int)DateTime.Now.Ticks);
					num4 = 256;
					num3 = 0;
					num2 = 0;
					continue;
					IL_00D3:
					if (true)
					{
					}
					num2 = 3;
				}
				IL_004E:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				goto Block_2;
			}
			}
		}
		Block_2:
		if (false)
		{
		}
		throw new ArgumentOutOfRangeException(ClipboardData.b("\u0a65൧ѩ୫\u1a6dᡯ", num));
	}

	// Token: 0x04001B42 RID: 6978
	internal const int ᜀ = 100000;

	// Token: 0x04001B43 RID: 6979
	internal const string ᜁ = "rsaFull";

	// Token: 0x04001B44 RID: 6980
	internal const string ᜂ = "hash";

	// Token: 0x04001B45 RID: 6981
	internal const string ᜃ = "typeAny";

	// Token: 0x04001B46 RID: 6982
	internal const int ᜄ = 4;
}
