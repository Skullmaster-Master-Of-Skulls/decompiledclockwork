using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util
{
	// Token: 0x02000CEF RID: 3311
	public class ArrayUtil
	{
		// Token: 0x0600646D RID: 25709 RVA: 0x00500478 File Offset: 0x004FF478
		public static void intArraySet(int[] arr, int val)
		{
			for (;;)
			{
				int num = arr.Length;
				int num2 = 13;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3 = num - 1;
						num2 = 12;
						continue;
					}
					case 1:
					{
						int num3;
						Array.Copy(arr, 0, arr, num3, num - num3);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_010C;
						}
						if (false)
						{
						}
						num2 = 16;
						continue;
					}
					case 2:
						goto IL_0177;
					case 3:
					{
						int num3;
						int num4;
						if (num3 > num4)
						{
							num2 = 7;
							continue;
						}
						Array.Copy(arr, 0, arr, num3, num3);
						num3 <<= 1;
						num2 = 2;
						continue;
					}
					case 4:
					{
						int num3;
						if (num3 < 0)
						{
							num2 = 11;
							continue;
						}
						arr[num3] = val;
						num3--;
						num2 = 15;
						continue;
					}
					case 5:
						if (true)
						{
						}
						num2 = 10;
						continue;
					case 6:
						goto IL_0087;
					case 7:
						num2 = 9;
						continue;
					case 8:
					{
						int num3;
						if (num3 >= 4)
						{
							num2 = 5;
							continue;
						}
						arr[num3] = val;
						num3++;
						num2 = 14;
						continue;
					}
					case 9:
					{
						int num3;
						if (num3 < num)
						{
							num2 = 1;
							continue;
						}
						return;
					}
					case 10:
						goto IL_010C;
					case 11:
						return;
					case 12:
						goto IL_00AE;
					case 13:
					{
						if (num < 8)
						{
							num2 = 0;
							continue;
						}
						int num4 = num >> 1;
						int num3 = 0;
						num2 = 6;
						continue;
					}
					case 14:
						goto IL_0087;
					case 15:
						goto IL_00AE;
					case 16:
						return;
					}
					break;
					IL_0087:
					num2 = 8;
					continue;
					IL_00AE:
					num2 = 4;
					continue;
					IL_0177:
					num2 = 3;
					continue;
					IL_010C:
					goto IL_0177;
				}
			}
		}

		// Token: 0x0600646E RID: 25710 RVA: 0x00500638 File Offset: 0x004FF638
		public static void byteArraySet(byte[] arr, byte val)
		{
			for (;;)
			{
				int num = arr.Length;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (num < 8)
						{
							num2 = 14;
							continue;
						}
						int num3 = num >> 1;
						int num4 = 0;
						num2 = 16;
						continue;
					}
					case 1:
					{
						int num4;
						if (num4 < 0)
						{
							num2 = 13;
							continue;
						}
						arr[num4] = val;
						num4--;
						num2 = 10;
						continue;
					}
					case 2:
						num2 = 11;
						continue;
					case 3:
						num2 = 4;
						continue;
					case 4:
					{
						int num4;
						if (num4 < num)
						{
							num2 = 12;
							continue;
						}
						return;
					}
					case 5:
					{
						int num4;
						if (num4 >= 4)
						{
							num2 = 2;
							continue;
						}
						arr[num4] = val;
						num4++;
						num2 = 15;
						continue;
					}
					case 6:
					{
						int num3;
						int num4;
						if (num4 > num3)
						{
							num2 = 3;
							continue;
						}
						Array.Copy(arr, 0, arr, num4, num4);
						num4 <<= 1;
						num2 = 8;
						continue;
					}
					case 7:
						return;
					case 8:
						goto IL_0177;
					case 9:
						goto IL_00A6;
					case 10:
						goto IL_00A6;
					case 11:
						goto IL_010C;
					case 12:
					{
						int num4;
						Array.Copy(arr, 0, arr, num4, num - num4);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_010C;
						}
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					case 13:
						return;
					case 14:
					{
						int num4 = num - 1;
						num2 = 9;
						continue;
					}
					case 15:
						goto IL_0087;
					case 16:
						goto IL_0087;
					}
					break;
					IL_0087:
					num2 = 5;
					continue;
					IL_00A6:
					if (true)
					{
					}
					num2 = 1;
					continue;
					IL_0177:
					num2 = 6;
					continue;
					IL_010C:
					goto IL_0177;
				}
			}
		}

		// Token: 0x04004ABD RID: 19133
		public const int MAX_EL_COPYING = 8;

		// Token: 0x04004ABE RID: 19134
		private string[] \u2460ª\u00AC\u009B;

		// Token: 0x04004ABF RID: 19135
		public const int INIT_EL_COPYING = 4;
	}
}
