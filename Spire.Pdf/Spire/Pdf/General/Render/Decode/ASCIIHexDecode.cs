using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode
{
	// Token: 0x02000033 RID: 51
	public class ASCIIHexDecode
	{
		// Token: 0x060001C6 RID: 454 RVA: 0x00069D00 File Offset: 0x00068D00
		public byte[] Encode(byte[] data)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				int num2 = 7;
				for (;;)
				{
					byte[] array;
					int num3;
					int num4;
					int num5;
					switch (num2)
					{
					case 0:
						goto IL_0055;
					case 1:
						goto IL_0127;
					case 2:
						return array;
					case 3:
					{
						byte b;
						array[num3++] = (byte)((b >> 4) + ((b >> 4 < 10) ? 48 : 55));
						num2 = 6;
						continue;
					}
					case 4:
						if (num4 >= num5)
						{
							num2 = 2;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							if (false)
							{
							}
							byte b = data[num4];
							break;
						}
						}
						num2 = 3;
						continue;
					case 5:
						goto IL_0127;
					case 6:
					{
						byte b;
						array[num3++] = (b & 15) + (((b & 15) < 10) ? 48 : 55);
						num4++;
						num2 = 5;
						continue;
					}
					}
					if (data == null)
					{
						num2 = 0;
						continue;
					}
					num5 = data.Length;
					array = new byte[2 * num5];
					num4 = 0;
					num3 = 0;
					if (true)
					{
					}
					num2 = 1;
					continue;
					IL_0127:
					num2 = 4;
				}
				IL_0055:
				throw new ArgumentNullException(PdfNamedAction.b("\ue083\ue785ﲇ\ueb89", num));
			}
			}
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00069E58 File Offset: 0x00068E58
		internal byte[] ᜀ(byte[] A_0, spr\u23E2 A_1)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_016F:
					goto IL_0171;
				default:
					if (false)
					{
					}
					num2 = 2;
					break;
				}
				for (;;)
				{
					IL_0048:
					int num3;
					int num4;
					int num5;
					byte[] array;
					switch (num2)
					{
					case 0:
					{
						if (num3 >= num4)
						{
							num2 = 8;
							continue;
						}
						byte b = A_0[num5++];
						byte b2 = A_0[num5++];
						num2 = 6;
						continue;
					}
					case 1:
						goto IL_00EB;
					case 3:
						goto IL_016F;
					case 4:
						goto IL_0083;
					case 5:
						if (num4 % 2 == 1)
						{
							num2 = 7;
							continue;
						}
						goto IL_00EB;
					case 6:
					{
						byte b;
						byte b2;
						array[num3] = ((b > 57) ? (b - 65) : (b - 48)) * 16 + ((b2 > 57) ? (b2 - 65) : (b2 - 48));
						num3++;
						num2 = 3;
						continue;
					}
					case 7:
					{
						num4++;
						byte[] array2 = A_0;
						A_0 = new byte[num4];
						array2.CopyTo(A_0, 0);
						num2 = 1;
						continue;
					}
					case 8:
						return array;
					case 9:
						goto IL_0107;
					}
					if (A_0 == null)
					{
						num2 = 4;
						continue;
					}
					A_0 = spr\u1AFE.ᜀ(A_0);
					num4 = A_0.Length;
					if (true)
					{
					}
					num2 = 5;
					continue;
					IL_00EB:
					num4 <<= 2;
					array = new byte[num4];
					num3 = 0;
					num5 = 0;
					num2 = 9;
				}
				IL_0083:
				throw new ArgumentNullException(PdfNamedAction.b("\ue782\ue484\uf386\ue888", num));
				IL_0107:
				IL_0171:
				num2 = 0;
				goto IL_0048;
			}
			}
		}
	}
}
