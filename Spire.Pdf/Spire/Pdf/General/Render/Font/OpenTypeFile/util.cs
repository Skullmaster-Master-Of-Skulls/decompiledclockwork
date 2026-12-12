using System;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000304 RID: 772
	public class util
	{
		// Token: 0x06001308 RID: 4872 RVA: 0x000F8A88 File Offset: 0x000F7A88
		public static ushort Log2(ushort n)
		{
			int num = 5;
			ushort num2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_006A;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_009D;
					}
					break;
				case 2:
					goto IL_0033;
				case 3:
					if (n == 0)
					{
						num = 1;
						continue;
					}
					n = (ushort)(n >> 1);
					num2 += 1;
					num = 4;
					continue;
				case 4:
					goto IL_006A;
				}
				if (n == 0)
				{
					num = 2;
					continue;
				}
				num2 = 0;
				n = (ushort)(n >> 1);
				num = 0;
				continue;
				IL_006A:
				num = 3;
			}
			IL_0033:
			if (true)
			{
			}
			throw new ArithmeticException();
			IL_009D:
			if (false)
			{
			}
			return num2;
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x000F8B3C File Offset: 0x000F7B3C
		public static ushort MaxPower2LE(ushort n)
		{
			int num = 5;
			ushort num2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0033;
				case 1:
					goto IL_006A;
				case 2:
					if (n == 0)
					{
						num = 3;
						continue;
					}
					if (true)
					{
					}
					n = (ushort)(n >> 1);
					num2 = (ushort)(num2 << 1);
					num = 4;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_009D;
					}
					break;
				case 4:
					goto IL_006A;
				}
				if (n == 0)
				{
					num = 0;
					continue;
				}
				num2 = 1;
				n = (ushort)(n >> 1);
				num = 1;
				continue;
				IL_006A:
				num = 2;
			}
			IL_0033:
			throw new ArithmeticException();
			IL_009D:
			if (false)
			{
			}
			return num2;
		}
	}
}
