using System;
using System.Collections;
using System.Drawing;

// Token: 0x02000C66 RID: 3174
internal struct spr\u1A68
{
	// Token: 0x0600623D RID: 25149 RVA: 0x004E1A80 File Offset: 0x004E0A80
	public spr\u1A68(PointF A_0, PointF A_1, PointF A_2)
	{
		this.ᜃ = A_0;
		this.ᜀ = new PointF(spr\u1A68.ᜀ(A_0.X, A_1.X), spr\u1A68.ᜀ(A_0.Y, A_1.Y));
		this.ᜁ = new PointF(spr\u1A68.ᜀ(A_2.X, A_1.X), spr\u1A68.ᜀ(A_2.Y, A_1.Y));
		this.ᜂ = A_2;
	}

	// Token: 0x0600623E RID: 25150 RVA: 0x004E1B00 File Offset: 0x004E0B00
	public PointF ᜂ()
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
		return this.ᜃ;
	}

	// Token: 0x0600623F RID: 25151 RVA: 0x004E1B44 File Offset: 0x004E0B44
	public void ᜁ(PointF A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x06006240 RID: 25152 RVA: 0x004E1B88 File Offset: 0x004E0B88
	public PointF ᜄ()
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
		return this.ᜀ;
	}

	// Token: 0x06006241 RID: 25153 RVA: 0x004E1BCC File Offset: 0x004E0BCC
	public void ᜃ(PointF A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06006242 RID: 25154 RVA: 0x004E1C10 File Offset: 0x004E0C10
	public PointF ᜃ()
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
		return this.ᜁ;
	}

	// Token: 0x06006243 RID: 25155 RVA: 0x004E1C54 File Offset: 0x004E0C54
	public void ᜂ(PointF A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06006244 RID: 25156 RVA: 0x004E1C98 File Offset: 0x004E0C98
	public PointF ᜀ()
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
		return this.ᜂ;
	}

	// Token: 0x06006245 RID: 25157 RVA: 0x004E1CDC File Offset: 0x004E0CDC
	public void ᜀ(PointF A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x06006246 RID: 25158 RVA: 0x004E1D20 File Offset: 0x004E0D20
	private static float ᜀ(float A_0, float A_1)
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
		return (A_0 + 2f * A_1) / 3f;
	}

	// Token: 0x06006247 RID: 25159 RVA: 0x004E1D6C File Offset: 0x004E0D6C
	public spr\u187D[] ᜁ()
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
		return spr\u1A68.ᜂ(this);
	}

	// Token: 0x06006248 RID: 25160 RVA: 0x004E1DB4 File Offset: 0x004E0DB4
	private static spr\u187D[] ᜂ(spr\u1A68 A_0)
	{
		spr\u187D[] array;
		for (;;)
		{
			ArrayList arrayList = new ArrayList();
			spr\u1A68.ᜀ(A_0, 4, arrayList);
			array = new spr\u187D[arrayList.Count];
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0057;
					default:
						goto IL_00AF;
					}
					break;
				case 1:
					goto IL_0046;
				case 2:
					if (num >= arrayList.Count)
					{
						goto IL_0057;
					}
					array[num] = spr\u1A68.ᜁ((spr\u1A68)arrayList[num]);
					num++;
					num2 = 1;
					continue;
				case 3:
					goto IL_0046;
				}
				break;
				IL_0046:
				num2 = 2;
				continue;
				IL_0057:
				num2 = 0;
			}
		}
		IL_00AF:
		if (false)
		{
		}
		return array;
	}

	// Token: 0x06006249 RID: 25161 RVA: 0x004E1E78 File Offset: 0x004E0E78
	private static spr\u187D ᜁ(spr\u1A68 A_0)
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
		spr\u187D spr_u187D = default(spr\u187D);
		spr_u187D.ᜀ(A_0.ᜂ());
		spr_u187D.ᜁ(spr\u1A68.ᜀ(A_0.ᜄ(), A_0.ᜃ()));
		spr_u187D.ᜂ(A_0.ᜀ());
		return spr_u187D;
	}

	// Token: 0x0600624A RID: 25162 RVA: 0x004E1EF4 File Offset: 0x004E0EF4
	private static void ᜀ(spr\u1A68 A_0, int A_1, ArrayList A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_003F:
				spr\u1A68[] array = spr\u1A68.ᜀ(A_0);
				for (;;)
				{
					IL_0046:
					int num = 6;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00CC;
						case 1:
						{
							int num2;
							spr\u1A68[] array2;
							if (num2 >= array2.Length)
							{
								num = 9;
								continue;
							}
							spr\u1A68 spr_u1A = array2[num2];
							int num3;
							spr\u1A68.ᜀ(spr_u1A, num3, A_2);
							num2++;
							num = 4;
							continue;
						}
						case 2:
							return;
						case 3:
						{
							int num3 = A_1 / 2;
							spr\u1A68[] array2 = array;
							int num2 = 0;
							num = 5;
							continue;
						}
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0046;
							default:
								if (false)
								{
								}
								goto IL_0136;
							}
							break;
						case 5:
							goto IL_0136;
						case 6:
						{
							if (A_1 > 2)
							{
								num = 3;
								continue;
							}
							if (true)
							{
							}
							spr\u1A68[] array3 = array;
							int num4 = 0;
							num = 7;
							continue;
						}
						case 7:
							goto IL_00CC;
						case 8:
						{
							spr\u1A68[] array3;
							int num4;
							if (num4 >= array3.Length)
							{
								num = 2;
								continue;
							}
							spr\u1A68 spr_u1A2 = array3[num4];
							A_2.Add(spr_u1A2);
							num4++;
							num = 0;
							continue;
						}
						case 9:
							return;
						}
						goto IL_003F;
						IL_00CC:
						num = 8;
						continue;
						IL_0136:
						num = 1;
					}
				}
			}
			return;
		}
	}

	// Token: 0x0600624B RID: 25163 RVA: 0x004E2060 File Offset: 0x004E1060
	private static spr\u1A68[] ᜀ(spr\u1A68 A_0)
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
		spr\u1A68[] array = new spr\u1A68[2];
		PointF pointF = spr\u1A68.ᜀ(A_0.ᜂ(), A_0.ᜄ());
		PointF pointF2 = spr\u1A68.ᜀ(A_0.ᜄ(), A_0.ᜃ());
		PointF pointF3 = spr\u1A68.ᜀ(A_0.ᜃ(), A_0.ᜀ());
		PointF pointF4 = spr\u1A68.ᜀ(pointF, pointF2);
		PointF pointF5 = spr\u1A68.ᜀ(pointF2, pointF3);
		PointF pointF6 = spr\u1A68.ᜀ(pointF4, pointF5);
		array[0] = default(spr\u1A68);
		array[0].ᜁ(A_0.ᜂ());
		array[0].ᜃ(pointF);
		array[0].ᜂ(pointF4);
		array[0].ᜀ(pointF6);
		array[1] = default(spr\u1A68);
		array[1].ᜁ(pointF6);
		array[1].ᜃ(pointF5);
		array[1].ᜂ(pointF3);
		array[1].ᜀ(A_0.ᜀ());
		return array;
	}

	// Token: 0x0600624C RID: 25164 RVA: 0x004E2190 File Offset: 0x004E1190
	private static PointF ᜀ(PointF A_0, PointF A_1)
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
		return new PointF((A_0.X + A_1.X) / 2f, (A_0.Y + A_1.Y) / 2f);
	}

	// Token: 0x04004435 RID: 17461
	private PointF ᜀ;

	// Token: 0x04004436 RID: 17462
	private PointF ᜁ;

	// Token: 0x04004437 RID: 17463
	private PointF ᜂ;

	// Token: 0x04004438 RID: 17464
	private PointF ᜃ;
}
