using System;

// Token: 0x02000609 RID: 1545
internal class spr\u1ACE
{
	// Token: 0x06002C59 RID: 11353 RVA: 0x00221C28 File Offset: 0x00220C28
	internal static sprᬨ ᜀ(float A_0, float A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 4;
			float num2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00C4;
				case 1:
					goto IL_0101;
				case 2:
					if (true)
					{
					}
					num2 = 2f * A_0;
					num = 0;
					continue;
				case 3:
					goto IL_0066;
				case 5:
					num2 = 500f;
					num = 3;
					continue;
				case 6:
					if (A_0 <= 0.99f)
					{
						num2 = Math.Min(1.1f * (float)Math.Tan(3.141592653589793 * (double)(A_0 - 0.5f)) + 1f, 500f);
						num = 1;
						continue;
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
						num = 5;
						continue;
					}
					break;
				}
				if (A_0 < 0.5f)
				{
					num = 2;
				}
				else
				{
					num = 6;
				}
			}
			IL_0066:
			IL_00C4:
			IL_0101:
			float num3 = num2 * (A_1 - 1f) + A_1;
			float[][] array = new float[5][];
			float[][] array2 = array;
			int num4 = 0;
			float[] array3 = new float[5];
			array3[0] = num2;
			array2[num4] = array3;
			float[][] array4 = array;
			int num5 = 1;
			float[] array5 = new float[5];
			array5[1] = num2;
			array4[num5] = array5;
			float[][] array6 = array;
			int num6 = 2;
			float[] array7 = new float[5];
			array7[2] = num2;
			array6[num6] = array7;
			float[][] array8 = array;
			int num7 = 3;
			float[] array9 = new float[5];
			array9[3] = 1f;
			array8[num7] = array9;
			array[4] = new float[] { num3, num3, num3, 0f, 1f };
			float[][] array10 = array;
			return new sprᬨ(array10);
		}
		}
	}

	// Token: 0x06002C5A RID: 11354 RVA: 0x00221DC4 File Offset: 0x00220DC4
	internal static sprᬨ ᜀ()
	{
		int num = 2;
		for (;;)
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
				switch (num)
				{
				case 0:
					goto IL_0054;
				case 1:
					goto IL_00E0;
				}
				if (spr\u1ACE.ᜀ == null)
				{
					num = 0;
					continue;
				}
				goto IL_00E2;
			}
			IL_0054:
			float[][] array = new float[5][];
			array[0] = new float[] { 0.2125f, 0.2125f, 0.2125f, 0f, 0f };
			array[1] = new float[] { 0.7154f, 0.7154f, 0.7154f, 0f, 0f };
			array[2] = new float[] { 0.0721f, 0.0721f, 0.0721f, 0f, 0f };
			float[][] array2 = array;
			int num2 = 3;
			float[] array3 = new float[5];
			array3[3] = 1f;
			array2[num2] = array3;
			array[4] = new float[] { 1E-07f, 1E-07f, 1E-07f, 0f, 1f };
			float[][] array4 = array;
			spr\u1ACE.ᜀ = new sprᬨ(array4);
			num = 1;
		}
		IL_00E0:
		IL_00E2:
		return spr\u1ACE.ᜀ;
	}

	// Token: 0x06002C5B RID: 11355 RVA: 0x00221EB8 File Offset: 0x00220EB8
	internal static sprᬨ ᜀ(sprᲥ A_0, spr\u1735 A_1, spr\u230E A_2, spr\u230E A_3)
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
		spr\u2262 spr_u = A_2.ᜀ(A_1, A_0);
		spr\u2262 spr_u2 = A_3.ᜀ(A_1, A_0);
		float[][] array = new float[5][];
		float[][] array2 = array;
		int num = 0;
		float[] array3 = new float[5];
		array3[0] = spr\u1ACE.ᜀ(spr_u2.ᜃ() - spr_u.ᜃ());
		array2[num] = array3;
		float[][] array4 = array;
		int num2 = 1;
		float[] array5 = new float[5];
		array5[1] = spr\u1ACE.ᜀ(spr_u2.ᜆ() - spr_u.ᜆ());
		array4[num2] = array5;
		float[][] array6 = array;
		int num3 = 2;
		float[] array7 = new float[5];
		array7[2] = spr\u1ACE.ᜀ(spr_u2.ᜄ() - spr_u.ᜄ());
		array6[num3] = array7;
		float[][] array8 = array;
		int num4 = 3;
		float[] array9 = new float[5];
		array9[3] = 1f;
		array8[num4] = array9;
		array[4] = new float[]
		{
			spr\u1ACE.ᜀ(spr_u.ᜃ()),
			spr\u1ACE.ᜀ(spr_u.ᜆ()),
			spr\u1ACE.ᜀ(spr_u.ᜄ()),
			0f,
			1f
		};
		float[][] array10 = array;
		return new sprᬨ(array10);
	}

	// Token: 0x06002C5C RID: 11356 RVA: 0x00221FD8 File Offset: 0x00220FD8
	private static float ᜀ(int A_0)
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
		return (float)A_0 / 255f;
	}

	// Token: 0x04002304 RID: 8964
	private static sprᬨ ᜀ;
}
