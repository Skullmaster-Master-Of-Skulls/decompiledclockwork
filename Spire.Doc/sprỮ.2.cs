using System;
using System.Drawing;

// Token: 0x02000252 RID: 594
internal class sprỮ
{
	// Token: 0x06001DE1 RID: 7649 RVA: 0x001D8FC4 File Offset: 0x001D7FC4
	internal static double ᜁ(spr\u1A68 A_0, float A_1)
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
		double num = (double)(1f - A_1);
		double num2 = Math.Pow(num, 2.0);
		double num3 = Math.Pow((double)A_1, 2.0);
		double num4 = (double)(-3f * A_0.ᜂ().X) * num2 + (double)(3f * A_0.ᜄ().X) * num * (double)(1f - 3f * A_1) + (double)(3f * A_0.ᜃ().X * A_1 * (2f - 3f * A_1)) + (double)(3f * A_0.ᜀ().X) * num3;
		double num5 = (double)(-3f * A_0.ᜂ().Y) * num2 + (double)(3f * A_0.ᜄ().Y) * num * (double)(1f - 3f * A_1) + (double)(3f * A_0.ᜃ().Y * A_1 * (2f - 3f * A_1)) + (double)(3f * A_0.ᜀ().Y) * num3;
		double num6 = (double)(6f * A_0.ᜂ().X) * num - (double)(6f * A_0.ᜄ().X * (2f - 3f * A_1)) + (double)(6f * A_0.ᜃ().X * (1f - 3f * A_1)) + (double)(6f * A_0.ᜀ().X * A_1);
		double num7 = (double)(6f * A_0.ᜂ().Y) * num - (double)(6f * A_0.ᜄ().Y * (2f - 3f * A_1)) + (double)(6f * A_0.ᜃ().Y * (1f - 3f * A_1)) + (double)(6f * A_0.ᜀ().Y * A_1);
		double num8 = Math.Pow(num4, 2.0);
		double num9 = Math.Pow(num5, 2.0);
		return Math.Abs((num4 * num7 - num6 * num5) / Math.Pow(num8 + num9, 1.5));
	}

	// Token: 0x06001DE2 RID: 7650 RVA: 0x001D9280 File Offset: 0x001D8280
	internal static double ᜀ(spr\u1A68 A_0)
	{
		switch (0)
		{
		default:
		{
			double num;
			for (;;)
			{
				num = 0.0;
				PointF pointF = sprỮ.ᜀ(A_0, 0f);
				float num2 = 0.1f;
				if (true)
				{
				}
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0056;
					case 1:
					{
						if (num2 > 1f)
						{
							goto IL_0067;
						}
						PointF pointF2 = pointF;
						pointF = sprỮ.ᜀ(A_0, num2);
						num += Math.Sqrt(Math.Pow((double)(pointF2.X - pointF.X), 2.0) + Math.Pow((double)(pointF2.Y - pointF.Y), 2.0));
						num2 += 0.1f;
						num3 = 2;
						continue;
					}
					case 2:
						goto IL_0056;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0067;
						default:
							goto IL_0086;
						}
						break;
					}
					break;
					IL_0056:
					num3 = 1;
					continue;
					IL_0067:
					num3 = 3;
				}
			}
			IL_0086:
			if (false)
			{
			}
			return num;
		}
		}
	}

	// Token: 0x06001DE3 RID: 7651 RVA: 0x001D9390 File Offset: 0x001D8390
	internal static PointF ᜀ(spr\u1A68 A_0, float A_1)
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
		float num = 1f - A_1;
		double num2 = Math.Pow((double)num, 2.0);
		double num3 = Math.Pow((double)num, 3.0);
		double num4 = Math.Pow((double)A_1, 2.0);
		double num5 = Math.Pow((double)A_1, 3.0);
		PointF pointF = new PointF((float)((double)A_0.ᜂ().X * num3 + (double)(3f * A_1) * num2 * (double)A_0.ᜄ().X + 3.0 * num4 * (double)num * (double)A_0.ᜃ().X + num5 * (double)A_0.ᜀ().X), (float)((double)A_0.ᜂ().Y * num3 + (double)(3f * A_1) * num2 * (double)A_0.ᜄ().Y + 3.0 * num4 * (double)num * (double)A_0.ᜃ().Y + num5 * (double)A_0.ᜀ().Y));
		return pointF;
	}
}
