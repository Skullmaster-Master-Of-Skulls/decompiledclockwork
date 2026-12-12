using System;
using System.Collections.Generic;
using Spire.Pdf.Actions;

// Token: 0x02000473 RID: 1139
internal class spr᥇
{
	// Token: 0x06001D99 RID: 7577 RVA: 0x0016A64C File Offset: 0x0016964C
	public static byte[] ᜀ(byte[] A_0, int A_1, spr᥇.Type A_2)
	{
		int num = 12;
		int num2 = 4;
		spr᥇.ᜀ ᜀ;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 2;
				continue;
			case 1:
				goto IL_0163;
			case 2:
				goto IL_0124;
			case 3:
				switch (A_2)
				{
				case spr᥇.Type.None:
					return A_0;
				case spr᥇.Type.Sub:
					goto IL_0152;
				case spr᥇.Type.Up:
					ᜀ = spr᥇.ᜂ;
					num2 = 8;
					continue;
				case spr᥇.Type.Average:
					ᜀ = spr᥇.ᜃ;
					num2 = 6;
					continue;
				case spr᥇.Type.Paeth:
					ᜀ = spr᥇.ᜄ;
					num2 = 10;
					continue;
				default:
					num2 = 0;
					continue;
				}
				break;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0152;
				default:
					goto IL_009C;
				}
				break;
			case 6:
				goto IL_00E2;
			case 7:
				goto IL_0050;
			case 8:
				goto IL_0060;
			case 9:
				if (A_1 <= 0)
				{
					num2 = 5;
					continue;
				}
				num2 = 3;
				continue;
			case 10:
				goto IL_00B8;
			}
			if (A_0 == null)
			{
				num2 = 7;
				continue;
			}
			if (true)
			{
			}
			num2 = 9;
			continue;
			IL_0152:
			ᜀ = spr᥇.ᜁ;
			num2 = 1;
		}
		IL_0050:
		throw new ArgumentNullException(PdfNamedAction.b("\uee89\ued8b揄\uf18f", num));
		IL_0060:
		goto IL_0199;
		IL_009C:
		if (false)
		{
		}
		throw new ArgumentException(PdfNamedAction.b("\ude89\ue48b\ueb8d\ue28f\uf791뒓\uf595聯\uf499벛\uf09d쾟횡蒣쒥춧誩삫쮭쎯솱钳\ud9b5쪷骹\ud9bb쾽떿ꏁ\ua8c3\ue6c5볇ꗉ\ueccb듍뗏ꃑ믓\uf6d5뫗ꏙ\ua8db믝鏟싡跣裥죧诩쳫苭駯鳱釳\ud8f5", num), PdfNamedAction.b("\ue889ﲋﲍ", num));
		IL_00B8:
		IL_00E2:
		goto IL_0199;
		IL_0124:
		throw new ArgumentException(PdfNamedAction.b("\udf89\ue28bﶍ\ue58f\ue291\ue493秊\uea97\uee99鍊瞧肟\uf2a1\ueaa3\ue1a5袧첩얫슭쒯ힱ욳貵颷", num) + A_2.ToString(), PdfNamedAction.b("ﺉ\uf58bﺍ\uf58f", num));
		IL_0163:
		IL_0199:
		return spr᥇.ᜀ(A_0, A_1, ᜀ, true);
	}

	// Token: 0x06001D9A RID: 7578 RVA: 0x0016A7FC File Offset: 0x001697FC
	public static byte[] ᜀ(byte[] A_0, int A_1)
	{
		int num = 7;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_007E;
			case 2:
				if (A_1 <= 0)
				{
					num2 = 1;
					continue;
				}
				goto IL_00B0;
			case 3:
				goto IL_003C;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 3;
			}
			else
			{
				num2 = 2;
			}
		}
		IL_003C:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00B0:
			return spr᥇.ᜀ(A_0, A_1 + 1, spr᥇.ᜅ, false);
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue184\ue686ﶈ\uea8a", num));
		}
		IL_007E:
		throw new ArgumentException(PdfNamedAction.b("톄\uef86\uec88力\ue88c꾎\uf290\uf292ﮔ랖\uf798\uf49a\ue99c뾞쎠욢薤쮦첨\ud8aa\udeac辮\udeb0솲閴튶좸캺\udcbc펾\ue1c0럂\uaac4\ue7c6돈껊뿌ꃎ\uf1d0뇒곔ꏖ볘\ua8da\ufddc뛞迠쏢蓤쟦藨苪菬諮\udff0", num), PdfNamedAction.b("\ue784\uf786ﮈ", num));
	}

	// Token: 0x06001D9B RID: 7579 RVA: 0x0016A8C8 File Offset: 0x001698C8
	public static byte[] ᜀ(byte[] A_0, int A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
		{
			List<byte> list;
			for (;;)
			{
				list = new List<byte>();
				byte[] array = null;
				byte[] array2 = null;
				int num = 0;
				int num2 = A_2 * A_1 * A_3;
				num2 = (int)Math.Ceiling((double)num2 / 8.0);
				int num3 = 8;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0152;
					case 1:
					{
						int num4;
						switch (num4)
						{
						case 0:
							goto IL_0152;
						case 1:
							if (true)
							{
							}
							spr᥇.ᜀ(array, A_1, A_3);
							num3 = 2;
							continue;
						case 2:
							spr᥇.ᜀ(array, array2);
							num3 = 0;
							continue;
						case 3:
							spr᥇.ᜁ(array, array2, A_1, A_3);
							num3 = 7;
							continue;
						case 4:
							spr᥇.ᜀ(array, array2, A_1, A_3);
							num3 = 6;
							continue;
						default:
							num3 = 10;
							continue;
						}
						break;
					}
					case 2:
						goto IL_0152;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A7;
						default:
							goto IL_01B5;
						}
						break;
					case 4:
						goto IL_0152;
					case 5:
					{
						if (A_0.Length - num < num2 + 1)
						{
							num3 = 3;
							continue;
						}
						int num5 = (int)(A_0[num++] & byte.MaxValue);
						array = new byte[num2];
						Array.Copy(A_0, num, array, 0, array.Length);
						num += array.Length;
						int num4 = num5;
						num3 = 1;
						continue;
					}
					case 6:
						goto IL_0152;
					case 7:
						goto IL_0152;
					case 8:
						goto IL_00B8;
					case 9:
						goto IL_00B8;
					case 10:
						goto IL_00A7;
					}
					break;
					IL_00A7:
					num3 = 4;
					continue;
					IL_00B8:
					num3 = 5;
					continue;
					IL_0152:
					list.AddRange(array);
					array2 = array;
					num3 = 9;
				}
			}
			IL_01B5:
			if (false)
			{
			}
			return list.ToArray();
		}
		}
	}

	// Token: 0x06001D9C RID: 7580 RVA: 0x0016AA98 File Offset: 0x00169A98
	internal static void ᜀ(byte[] A_0, int A_1, int A_2)
	{
		for (;;)
		{
			int num = (int)Math.Ceiling((double)(A_2 * A_1) / 8.0);
			int num2 = 0;
			int num3 = 4;
			for (;;)
			{
				switch (num3)
				{
				case 0:
				{
					int num4;
					if (num4 >= 0)
					{
						num3 = 3;
						continue;
					}
					goto IL_0045;
				}
				case 1:
					goto IL_0045;
				case 2:
					goto IL_00BD;
				case 3:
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
						int num5 = num2;
						int num4;
						A_0[num5] += A_0[num4];
						num3 = 1;
						continue;
					}
					}
					break;
				case 4:
					goto IL_00BD;
				case 5:
				{
					if (true)
					{
					}
					if (num2 >= A_0.Length)
					{
						num3 = 6;
						continue;
					}
					int num4 = num2 - num;
					num3 = 0;
					continue;
				}
				case 6:
					return;
				}
				break;
				IL_0045:
				num2++;
				num3 = 2;
				continue;
				IL_00BD:
				num3 = 5;
			}
		}
	}

	// Token: 0x06001D9D RID: 7581 RVA: 0x0016AB88 File Offset: 0x00169B88
	internal static void ᜀ(byte[] A_0, byte[] A_1)
	{
		int num = 2;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				return;
			case 1:
			{
				if (num2 >= A_0.Length)
				{
					num = 0;
					continue;
				}
				int num3 = num2;
				A_0[num3] += A_1[num2];
				num2++;
				num = 4;
				continue;
			}
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				}
				if (false)
				{
				}
				break;
			case 3:
				return;
			case 4:
				goto IL_0095;
			case 5:
				if (true)
				{
				}
				goto IL_0095;
			}
			if (A_1 == null)
			{
				num = 3;
				continue;
			}
			num2 = 0;
			num = 5;
			continue;
			IL_0095:
			num = 1;
		}
	}

	// Token: 0x06001D9E RID: 7582 RVA: 0x0016AC44 File Offset: 0x00169C44
	internal static void ᜁ(byte[] A_0, byte[] A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = (int)Math.Ceiling((double)(A_3 * A_2) / 8.0);
				int num2 = 0;
				int num3 = 8;
				for (;;)
				{
					int num4;
					int num6;
					switch (num3)
					{
					case 0:
						if (A_1 != null)
						{
							num3 = 1;
							continue;
						}
						goto IL_0064;
					case 1:
						num4 = (int)(A_1[num2] & byte.MaxValue);
						num3 = 7;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D8;
						default:
						{
							if (false)
							{
							}
							int num5;
							if (num5 >= 0)
							{
								num3 = 6;
								continue;
							}
							goto IL_00A7;
						}
						}
						break;
					case 3:
						goto IL_011D;
					case 4:
						goto IL_00A7;
					case 5:
						return;
					case 6:
					{
						int num5;
						num6 = (int)(A_0[num5] & byte.MaxValue);
						num3 = 4;
						continue;
					}
					case 7:
						goto IL_0064;
					case 8:
						goto IL_011D;
					case 9:
					{
						if (num2 >= A_0.Length)
						{
							num3 = 5;
							continue;
						}
						num6 = 0;
						num4 = 0;
						int num5 = num2 - num;
						goto IL_00D8;
					}
					}
					break;
					IL_0064:
					int num7 = num2;
					A_0[num7] += (byte)Math.Floor((num6 + num4) / 2m);
					num2++;
					num3 = 3;
					continue;
					IL_00A7:
					if (true)
					{
					}
					num3 = 0;
					continue;
					IL_00D8:
					num3 = 2;
					continue;
					IL_011D:
					num3 = 9;
				}
			}
			return;
		}
	}

	// Token: 0x06001D9F RID: 7583 RVA: 0x0016ADC8 File Offset: 0x00169DC8
	internal static void ᜀ(byte[] A_0, byte[] A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = (int)Math.Ceiling((double)(A_3 * A_2) / 8.0);
				int num2 = 0;
				int num3 = 14;
				for (;;)
				{
					int num5;
					int num6;
					int num7;
					switch (num3)
					{
					case 0:
						goto IL_00D5;
					case 1:
					{
						int num4;
						if (num4 > 0)
						{
							num3 = 8;
							continue;
						}
						goto IL_00D5;
					}
					case 2:
						goto IL_008F;
					case 3:
					{
						int num4;
						if (num4 >= 0)
						{
							num3 = 7;
							continue;
						}
						goto IL_01B7;
					}
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
						{
							if (false)
							{
							}
							if (num2 >= A_0.Length)
							{
								num3 = 12;
								continue;
							}
							num5 = 0;
							num6 = 0;
							num7 = 0;
							int num4 = num2 - num;
							num3 = 3;
							continue;
						}
						}
						break;
					case 5:
						goto IL_0160;
					case 6:
						if (A_1 != null)
						{
							num3 = 11;
							continue;
						}
						goto IL_008F;
					case 7:
					{
						int num4;
						num5 = (int)(A_0[num4] & byte.MaxValue);
						num3 = 9;
						continue;
					}
					case 8:
						if (true)
						{
						}
						num3 = 13;
						continue;
					case 9:
						goto IL_01B7;
					case 10:
					{
						int num4;
						num7 = (int)(A_1[num4] & byte.MaxValue);
						num3 = 0;
						continue;
					}
					case 11:
						num6 = (int)(A_1[num2] & byte.MaxValue);
						num3 = 2;
						continue;
					case 12:
						return;
					case 13:
						if (A_1 != null)
						{
							num3 = 10;
							continue;
						}
						goto IL_00D5;
					case 14:
						goto IL_0160;
					}
					break;
					IL_008F:
					num3 = 1;
					continue;
					IL_00D5:
					int num8 = num2;
					A_0[num8] += (byte)spr᥇.ᜀ(num5, num6, num7);
					num2++;
					num3 = 5;
					continue;
					IL_0160:
					num3 = 4;
					continue;
					IL_01B7:
					num3 = 6;
				}
			}
			return;
		}
	}

	// Token: 0x06001DA0 RID: 7584 RVA: 0x0016AFAC File Offset: 0x00169FAC
	internal static int ᜀ(int A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			int num2;
			int num3;
			int num4;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_006C:
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return A_0;
					case 1:
						if (num2 <= num3)
						{
							if (true)
							{
							}
							num = 5;
							continue;
						}
						return A_2;
					case 2:
						if (num4 <= num3)
						{
							num = 0;
							continue;
						}
						goto IL_0084;
					case 3:
						if (num4 <= num2)
						{
							num = 4;
							continue;
						}
						goto IL_0084;
					case 4:
						num = 2;
						continue;
					case 5:
						return A_1;
					}
					goto IL_004B;
					IL_0084:
					num = 1;
				}
				return A_1;
			}
			default:
				if (false)
				{
				}
				break;
			}
			IL_004B:
			int num5 = A_0 + A_1 - A_2;
			num4 = Math.Abs(num5 - A_0);
			num2 = Math.Abs(num5 - A_1);
			num3 = Math.Abs(num5 - A_2);
			goto IL_006C;
		}
		}
	}

	// Token: 0x06001DA1 RID: 7585 RVA: 0x0016B08C File Offset: 0x0016A08C
	private static byte[] ᜀ(byte[] A_0, int A_1, spr᥇.ᜀ A_2, bool A_3)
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
				long num = 0L;
				long num2 = (long)A_0.Length;
				long num3 = num2 / (long)A_1;
				if (true)
				{
				}
				int num4 = 6;
				for (;;)
				{
					int num5;
					long num7;
					switch (num4)
					{
					case 0:
						num4 = 7;
						continue;
					case 1:
						return array;
					case 2:
					{
						if (num + (long)A_1 > num2)
						{
							num4 = 1;
							continue;
						}
						int num6;
						A_2(A_0, num, A_1, array, (long)num5, num6);
						num5 += num6;
						num += (long)A_1;
						num4 = 4;
						continue;
					}
					case 3:
					{
						int num6;
						num7 = num3 * (long)num6;
						goto IL_0114;
					}
					case 4:
						goto IL_007E;
					case 5:
						goto IL_007E;
					case 6:
					{
						int num6 = A_1 - (A_3 ? (-1) : 1);
						num4 = 8;
						continue;
					}
					case 7:
					{
						int num6;
						num7 = num3 * (long)num6;
						goto IL_0114;
					}
					case 8:
						if (!A_3)
						{
							num4 = 0;
							continue;
						}
						num4 = 3;
						continue;
					}
					break;
					IL_007E:
					num4 = 2;
					continue;
					IL_0114:
					long num8 = num7;
					array = new byte[num8];
					num5 = 0;
					num4 = 5;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06001DA2 RID: 7586 RVA: 0x0016B1D0 File Offset: 0x0016A1D0
	private static void ᜉ(byte[] A_0, long A_1, int A_2, byte[] A_3, long A_4, int A_5)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0091:
			num = 1;
			break;
		case 1:
			goto IL_0020;
		default:
			goto IL_0020;
		}
		int num2;
		for (;;)
		{
			IL_0028:
			switch (num)
			{
			case 0:
				goto IL_0063;
			case 1:
				goto IL_009B;
			case 2:
				return;
			case 3:
				goto IL_009B;
			case 4:
				if (num2 >= A_5)
				{
					num = 2;
					continue;
				}
				num = 0;
				continue;
			}
			goto IL_0042;
			IL_009B:
			if (true)
			{
			}
			num = 4;
		}
		IL_0063:
		A_3[(int)(checked((IntPtr)A_4))] = A_0[(int)(checked((IntPtr)A_1))] - ((num2 > 0) ? A_0[(int)(checked((IntPtr)(unchecked(A_1 - 1L))))] : 0);
		A_4 += 1L;
		A_1 += 1L;
		num2++;
		goto IL_0091;
		IL_0020:
		if (false)
		{
		}
		IL_0042:
		A_3[(int)(checked((IntPtr)A_4))] = 1;
		A_4 += 1L;
		num2 = 0;
		num = 3;
		goto IL_0028;
	}

	// Token: 0x06001DA3 RID: 7587 RVA: 0x0016B2A0 File Offset: 0x0016A2A0
	private static void ᜈ(byte[] A_0, long A_1, int A_2, byte[] A_3, long A_4, int A_5)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00A1:
			num = 4;
			break;
		case 1:
			goto IL_0020;
		default:
			goto IL_0020;
		}
		int num2;
		for (;;)
		{
			IL_0030:
			switch (num)
			{
			case 0:
				goto IL_0070;
			case 1:
				goto IL_00AB;
			case 2:
				return;
			case 3:
				if (num2 >= A_2)
				{
					num = 2;
					continue;
				}
				num = 0;
				continue;
			case 4:
				goto IL_00AB;
			}
			goto IL_004A;
			IL_00AB:
			num = 3;
		}
		IL_0070:
		long num3;
		A_3[(int)(checked((IntPtr)A_4))] = A_0[(int)(checked((IntPtr)A_1))] - ((num3 < 0L) ? 0 : A_0[(int)(checked((IntPtr)num3))]);
		A_4 += 1L;
		A_1 += 1L;
		num3 += 1L;
		num2++;
		goto IL_00A1;
		IL_0020:
		if (true)
		{
		}
		if (false)
		{
		}
		IL_004A:
		num3 = A_1 - (long)A_2;
		A_3[(int)(checked((IntPtr)A_4))] = 2;
		A_4 += 1L;
		num2 = 0;
		num = 1;
		goto IL_0030;
	}

	// Token: 0x06001DA4 RID: 7588 RVA: 0x0016B374 File Offset: 0x0016A374
	private static void ᜇ(byte[] A_0, long A_1, int A_2, byte[] A_3, long A_4, int A_5)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00B6:
			num = 2;
			break;
		case 1:
			goto IL_0020;
		default:
			goto IL_0020;
		}
		int num2;
		for (;;)
		{
			IL_0028:
			switch (num)
			{
			case 0:
				if (num2 >= A_2)
				{
					num = 4;
					continue;
				}
				num = 3;
				continue;
			case 1:
				if (true)
				{
				}
				goto IL_00C3;
			case 2:
				goto IL_00C3;
			case 3:
				goto IL_0070;
			case 4:
				return;
			}
			goto IL_0042;
			IL_00C3:
			num = 0;
		}
		IL_0070:
		long num3;
		A_3[(int)(checked((IntPtr)A_4))] = (byte)(A_0[(int)(checked((IntPtr)A_1))] - (((num2 > 0) ? A_0[(int)(checked((IntPtr)(unchecked(A_1 - 1L))))] : 0) + ((num3 < 0L) ? 0 : A_0[(int)(checked((IntPtr)num3))])) >> 1);
		A_4 += 1L;
		A_1 += 1L;
		num3 += 1L;
		num2++;
		goto IL_00B6;
		IL_0020:
		if (false)
		{
		}
		IL_0042:
		num3 = A_1 - (long)A_2;
		A_3[(int)(checked((IntPtr)A_4))] = 3;
		A_4 += 1L;
		num2 = 0;
		num = 1;
		goto IL_0028;
	}

	// Token: 0x06001DA5 RID: 7589 RVA: 0x0016B460 File Offset: 0x0016A460
	private static void ᜆ(byte[] A_0, long A_1, int A_2, byte[] A_3, long A_4, int A_5)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				long num = A_1 - (long)A_2;
				A_3[(int)(checked((IntPtr)A_4))] = 3;
				A_4 += 1L;
				int num2 = 0;
				int num3 = 7;
				for (;;)
				{
					byte b;
					byte b2;
					byte b3;
					checked
					{
						switch (num3)
						{
						case 0:
							b = A_0[(int)((IntPtr)(unchecked(num - 1L)))];
							goto IL_00B7;
						case 1:
							num3 = 0;
							continue;
						case 2:
							b2 = 0;
							goto IL_0182;
						case 3:
							b2 = A_0[(int)((IntPtr)num)];
							goto IL_0182;
						case 4:
							num3 = 9;
							continue;
						case 5:
							b3 = A_0[(int)((IntPtr)(unchecked(A_1 - 1L)))];
							goto IL_01B2;
						case 6:
							if (num >= 1L)
							{
								num3 = 1;
								continue;
							}
							num3 = 8;
							continue;
						case 7:
							goto IL_011E;
						case 8:
							b = 0;
							goto IL_00B7;
						case 9:
							if (true)
							{
							}
							b3 = 0;
							goto IL_01B2;
						case 10:
							goto IL_00FD;
						case 11:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00FD;
							default:
								if (false)
								{
								}
								num3 = 3;
								continue;
							}
							break;
						case 12:
							if (num >= 0L)
							{
								num3 = 11;
								continue;
							}
							num3 = 2;
							continue;
						case 13:
							goto IL_011E;
						case 14:
							if (num2 >= A_2)
							{
								num3 = 15;
								continue;
							}
							num3 = 10;
							continue;
						case 15:
							return;
						}
						break;
					}
					IL_00B7:
					byte b4 = b;
					byte b5;
					byte b6;
					A_3[(int)(checked((IntPtr)A_4))] = A_0[(int)(checked((IntPtr)A_1))] - spr᥇.ᜀ(b5, b6, b4);
					A_4 += 1L;
					A_1 += 1L;
					num += 1L;
					num2++;
					num3 = 13;
					continue;
					IL_00FD:
					if (num2 <= 0)
					{
						num3 = 4;
						continue;
					}
					num3 = 5;
					continue;
					IL_011E:
					num3 = 14;
					continue;
					IL_0182:
					b6 = b2;
					num3 = 6;
					continue;
					IL_01B2:
					b5 = b3;
					num3 = 12;
				}
			}
			return;
		}
	}

	// Token: 0x06001DA6 RID: 7590 RVA: 0x0016B648 File Offset: 0x0016A648
	private static void ᜅ(byte[] A_0, long A_1, int A_2, byte[] A_3, long A_4, int A_5)
	{
		int num = 14;
		for (;;)
		{
			for (;;)
			{
				spr᥇.Type type = (spr᥇.Type)A_0[(int)(checked((IntPtr)A_1))];
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch (type)
						{
						case spr᥇.Type.None:
							goto IL_009D;
						case spr᥇.Type.Sub:
							goto IL_0071;
						case spr᥇.Type.Up:
							goto IL_00AE;
						case spr᥇.Type.Average:
							goto IL_0060;
						case spr᥇.Type.Paeth:
							goto IL_008C;
						default:
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 1:
						num2 = 2;
						continue;
					case 2:
						goto IL_008A;
					}
					break;
				}
			}
			IL_00AE:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_00C4;
			}
		}
		IL_0060:
		spr᥇.ᜁ(A_0, A_1 + 1L, A_2, A_3, A_4, A_5);
		return;
		IL_0071:
		spr᥇.ᜃ(A_0, A_1 + 1L, A_2, A_3, A_4, A_5);
		return;
		IL_008A:
		throw new ArgumentException(PdfNamedAction.b("\ud98b\ue08d\ue38f\ue791\ue493\ue695\uf797\ue899\ue89bﮝ쒟芡\uf4a3\ue8a5\uefa7誩쪫잭\udcaf욱톳쒵芷骹", num) + A_0[(int)(checked((IntPtr)A_1))].ToString(), PdfNamedAction.b("\uf88b\uf78d\ue08f\uf791", num));
		IL_008C:
		spr᥇.ᜀ(A_0, A_1 + 1L, A_2, A_3, A_4, A_5);
		return;
		IL_009D:
		spr᥇.ᜄ(A_0, A_1 + 1L, A_2, A_3, A_4, A_5);
		return;
		IL_00C4:
		if (false)
		{
		}
		spr᥇.ᜂ(A_0, A_1 + 1L, A_2, A_3, A_4, A_5);
	}

	// Token: 0x06001DA7 RID: 7591 RVA: 0x0016B764 File Offset: 0x0016A764
	private static void ᜄ(byte[] A_0, long A_1, int A_2, byte[] A_3, long A_4, int A_5)
	{
		for (;;)
		{
			IL_0018:
			int num = 1;
			for (;;)
			{
				IL_001A:
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						if (num >= A_2)
						{
							num2 = 2;
							continue;
						}
						checked
						{
							A_3[(int)((IntPtr)A_4)] = A_0[(int)((IntPtr)A_1)];
						}
						A_4 += 1L;
						A_1 += 1L;
						num++;
						num2 = 1;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_001A;
						default:
							if (false)
							{
							}
							goto IL_0024;
						}
						break;
					case 2:
						return;
					case 3:
						goto IL_0024;
					}
					goto IL_0018;
					IL_0024:
					num2 = 0;
				}
			}
		}
	}

	// Token: 0x06001DA8 RID: 7592 RVA: 0x0016B800 File Offset: 0x0016A800
	private static void ᜃ(byte[] A_0, long A_1, int A_2, byte[] A_3, long A_4, int A_5)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_008D:
			num = 2;
			break;
		case 1:
			goto IL_0020;
		default:
			goto IL_0020;
		}
		int num2;
		for (;;)
		{
			IL_0030:
			switch (num)
			{
			case 0:
				if (num2 >= A_5)
				{
					num = 1;
					continue;
				}
				num = 4;
				continue;
			case 1:
				return;
			case 2:
				goto IL_0097;
			case 3:
				goto IL_0097;
			case 4:
				goto IL_005E;
			}
			goto IL_004A;
			IL_0097:
			num = 0;
		}
		IL_005E:
		A_3[(int)(checked((IntPtr)A_4))] = A_0[(int)(checked((IntPtr)A_1))] + ((num2 > 0) ? A_3[(int)(checked((IntPtr)(unchecked(A_4 - 1L))))] : 0);
		A_4 += 1L;
		A_1 += 1L;
		num2++;
		goto IL_008D;
		IL_0020:
		if (true)
		{
		}
		if (false)
		{
		}
		IL_004A:
		num2 = 0;
		num = 3;
		goto IL_0030;
	}

	// Token: 0x06001DA9 RID: 7593 RVA: 0x0016B8BC File Offset: 0x0016A8BC
	private static byte[] ᜂ(byte[] A_0, long A_1, int A_2, byte[] A_3, long A_4, int A_5)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_008E:
			num = 1;
			break;
		case 1:
			goto IL_0020;
		default:
			goto IL_0020;
		}
		int num2;
		for (;;)
		{
			IL_0028:
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				if (num2 >= A_5)
				{
					num = 3;
					continue;
				}
				num = 4;
				continue;
			case 1:
				goto IL_0098;
			case 2:
				goto IL_0098;
			case 3:
				return A_3;
			case 4:
				goto IL_005D;
			}
			goto IL_0042;
			IL_0098:
			num = 0;
		}
		IL_005D:
		long num3;
		A_3[(int)(checked((IntPtr)A_4))] = A_0[(int)(checked((IntPtr)A_1))] + ((num3 < 0L) ? 0 : A_3[(int)(checked((IntPtr)num3))]);
		A_4 += 1L;
		A_1 += 1L;
		num3 += 1L;
		num2++;
		goto IL_008E;
		IL_0020:
		if (false)
		{
		}
		IL_0042:
		num3 = A_4 - (long)A_5;
		num2 = 0;
		num = 2;
		goto IL_0028;
	}

	// Token: 0x06001DAA RID: 7594 RVA: 0x0016B984 File Offset: 0x0016A984
	private static void ᜁ(byte[] A_0, long A_1, int A_2, byte[] A_3, long A_4, int A_5)
	{
		for (;;)
		{
			long num = A_1 - (long)A_2;
			int num2 = 0;
			int num3 = 4;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						goto IL_00AF;
					}
					break;
				case 1:
					return;
				case 2:
					A_3[(int)(checked((IntPtr)A_4))] = (byte)(A_0[(int)(checked((IntPtr)A_1))] + (((num2 > 0) ? A_3[(int)(checked((IntPtr)(unchecked(A_1 - 1L))))] : 0) + ((num < 0L) ? 0 : A_3[(int)(checked((IntPtr)num))])) >> 1);
					A_4 += 1L;
					A_1 += 1L;
					num += 1L;
					num2++;
					if (true)
					{
					}
					num3 = 0;
					continue;
				case 3:
					if (num2 >= A_2)
					{
						num3 = 1;
						continue;
					}
					num3 = 2;
					continue;
				case 4:
					goto IL_00AF;
				}
				break;
				IL_00AF:
				num3 = 3;
			}
		}
	}

	// Token: 0x06001DAB RID: 7595 RVA: 0x0016BA6C File Offset: 0x0016AA6C
	private static void ᜀ(byte[] A_0, long A_1, int A_2, byte[] A_3, long A_4, int A_5)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				long num = A_1 - (long)A_2;
				int num2 = 0;
				int num3 = 15;
				for (;;)
				{
					byte b;
					byte b2;
					byte b3;
					checked
					{
						switch (num3)
						{
						case 0:
							goto IL_014E;
						case 1:
							b = 0;
							goto IL_0177;
						case 2:
							b2 = 0;
							goto IL_019A;
						case 3:
							num3 = 2;
							continue;
						case 4:
							goto IL_0132;
						case 5:
							b = A_3[(int)((IntPtr)num)];
							goto IL_0177;
						case 6:
							goto IL_01A7;
						case 7:
							b3 = 0;
							goto IL_00CB;
						case 8:
							if (num >= 1L)
							{
								num3 = 10;
								continue;
							}
							num3 = 7;
							continue;
						case 9:
							num3 = 5;
							continue;
						case 10:
							num3 = 11;
							continue;
						case 11:
							b3 = A_3[(int)((IntPtr)(unchecked(num - 1L)))];
							goto IL_00CB;
						case 12:
							b2 = A_3[(int)((IntPtr)(unchecked(A_1 - 1L)))];
							goto IL_019A;
						case 13:
							if (num2 >= A_2)
							{
								num3 = 0;
								continue;
							}
							num3 = 14;
							continue;
						case 14:
							if (num2 <= 0)
							{
								num3 = 3;
								continue;
							}
							num3 = 12;
							continue;
						case 15:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01A7;
							default:
								if (false)
								{
								}
								goto IL_0132;
							}
							break;
						}
						break;
					}
					IL_01A7:
					if (num >= 0L)
					{
						num3 = 9;
						continue;
					}
					num3 = 1;
					continue;
					IL_00CB:
					byte b4 = b3;
					byte b5;
					byte b6;
					A_3[(int)(checked((IntPtr)A_4))] = A_0[(int)(checked((IntPtr)A_1))] + spr᥇.ᜀ(b5, b6, b4);
					A_4 += 1L;
					A_1 += 1L;
					num += 1L;
					num2++;
					num3 = 4;
					continue;
					IL_0132:
					num3 = 13;
					continue;
					IL_0177:
					b6 = b;
					num3 = 8;
					continue;
					IL_019A:
					b5 = b2;
					num3 = 6;
				}
			}
			IL_014E:
			if (true)
			{
			}
			return;
		}
	}

	// Token: 0x06001DAC RID: 7596 RVA: 0x0016BC40 File Offset: 0x0016AC40
	private static byte ᜀ(byte A_0, byte A_1, byte A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				if (true)
				{
				}
				int num = (int)(A_0 + A_1 - A_2);
				int num2 = Math.Abs(num - (int)A_0);
				int num3 = Math.Abs(num - (int)A_1);
				int num4 = Math.Abs(num - (int)A_2);
				int num5 = 2;
				for (;;)
				{
					switch (num5)
					{
					case 0:
						return A_1;
					case 1:
						if (num3 <= num4)
						{
							num5 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009A;
						default:
							goto IL_00C0;
						}
						break;
					case 2:
						if (num2 <= num3)
						{
							num5 = 4;
							continue;
						}
						goto IL_0070;
					case 3:
						return A_0;
					case 4:
						num5 = 5;
						continue;
					case 5:
						if (num2 <= num4)
						{
							goto IL_009A;
						}
						goto IL_0070;
					}
					break;
					IL_0070:
					num5 = 1;
					continue;
					IL_009A:
					num5 = 3;
				}
			}
			return A_1;
			IL_00C0:
			if (false)
			{
			}
			return A_2;
		}
	}

	// Token: 0x06001DAE RID: 7598 RVA: 0x0016BD34 File Offset: 0x0016AD34
	// Note: this type is marked as 'beforefieldinit'.
	static spr᥇()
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
		spr᥇.ᜁ = new spr᥇.ᜀ(spr᥇.ᜉ);
		spr᥇.ᜂ = new spr᥇.ᜀ(spr᥇.ᜈ);
		spr᥇.ᜃ = new spr᥇.ᜀ(spr᥇.ᜇ);
		spr᥇.ᜄ = new spr᥇.ᜀ(spr᥇.ᜆ);
		spr᥇.ᜅ = new spr᥇.ᜀ(spr᥇.ᜅ);
	}

	// Token: 0x040019A8 RID: 6568
	private const byte ᜀ = 0;

	// Token: 0x040019A9 RID: 6569
	private static spr᥇.ᜀ ᜁ;

	// Token: 0x040019AA RID: 6570
	private static spr᥇.ᜀ ᜂ;

	// Token: 0x040019AB RID: 6571
	private static spr᥇.ᜀ ᜃ;

	// Token: 0x040019AC RID: 6572
	private static spr᥇.ᜀ ᜄ;

	// Token: 0x040019AD RID: 6573
	private static spr᥇.ᜀ ᜅ;

	// Token: 0x02000474 RID: 1140
	internal enum Type
	{
		// Token: 0x040019AF RID: 6575
		None,
		// Token: 0x040019B0 RID: 6576
		Sub,
		// Token: 0x040019B1 RID: 6577
		Up,
		// Token: 0x040019B2 RID: 6578
		Average,
		// Token: 0x040019B3 RID: 6579
		Paeth
	}

	// Token: 0x02000475 RID: 1141
	// (Invoke) Token: 0x06001DB0 RID: 7600
	private delegate void ᜀ(byte[] A_0, long A_1, int A_2, byte[] A_3, long A_4, int A_5);
}
