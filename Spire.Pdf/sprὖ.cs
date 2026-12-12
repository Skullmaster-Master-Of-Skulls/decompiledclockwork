using System;
using System.Collections;
using System.IO;

// Token: 0x020006C7 RID: 1735
internal class sprὖ : sprᝇ
{
	// Token: 0x0600333E RID: 13118 RVA: 0x002A4F68 File Offset: 0x002A3F68
	public sprὖ(long A_0)
		: base(A_0)
	{
		base.ᜁ(26L);
	}

	// Token: 0x0600333F RID: 13119 RVA: 0x002A4F88 File Offset: 0x002A3F88
	public sprὖ()
	{
		base.ᜁ(26L);
	}

	// Token: 0x06003340 RID: 13120 RVA: 0x002A4FA4 File Offset: 0x002A3FA4
	internal new ArrayList ᜀ()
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
		return this.ᜀ;
	}

	// Token: 0x06003341 RID: 13121 RVA: 0x002A4FE8 File Offset: 0x002A3FE8
	internal new ArrayList ᜁ()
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

	// Token: 0x06003342 RID: 13122 RVA: 0x002A502C File Offset: 0x002A402C
	protected override object ᜂ(BinaryReader A_0)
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
		return sprῖ.ᜂ(A_0);
	}

	// Token: 0x06003343 RID: 13123 RVA: 0x002A5074 File Offset: 0x002A4074
	protected override object ᜁ(BinaryReader A_0)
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
		long position = A_0.BaseStream.Position;
		spr\u233B spr_u233B = new spr\u233B();
		spr_u233B.ᜉ(A_0);
		A_0.BaseStream.Position = position + base.ᜃ();
		return spr_u233B;
	}

	// Token: 0x06003344 RID: 13124 RVA: 0x002A50DC File Offset: 0x002A40DC
	protected override void ᜀ(BinaryWriter A_0, object A_1)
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
		sprῖ.ᜀ(A_0, (long)A_1);
	}

	// Token: 0x06003345 RID: 13125 RVA: 0x002A5124 File Offset: 0x002A4124
	protected override void ᜁ(BinaryWriter A_0, object A_1)
	{
		for (;;)
		{
			IL_001E:
			long position = A_0.BaseStream.Position;
			spr\u233B spr_u233B = (spr\u233B)A_1;
			spr_u233B.ᜉ(A_0);
			long num = A_0.BaseStream.Position - position;
			for (;;)
			{
				IL_0046:
				if (true)
				{
				}
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0046;
						default:
							if (false)
							{
							}
							if (num < 22L)
							{
								num2 = 2;
								continue;
							}
							return;
						}
						break;
					case 2:
						A_0.Write(new byte[num]);
						num2 = 0;
						continue;
					}
					goto IL_001E;
				}
			}
		}
	}

	// Token: 0x06003346 RID: 13126 RVA: 0x002A51D0 File Offset: 0x002A41D0
	internal new spr\u233B ᜀ(long A_0)
	{
		int num;
		for (;;)
		{
			num = -1;
			int num2 = 0;
			int num3 = 5;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_003D;
				case 1:
					goto IL_005C;
				case 2:
					if (num2 >= this.ᜀ.Count)
					{
						num3 = 0;
						continue;
					}
					num3 = 8;
					continue;
				case 3:
					goto IL_00E5;
				case 4:
					if (num != -1)
					{
						goto IL_004C;
					}
					goto IL_010E;
				case 5:
					goto IL_00E5;
				case 6:
					num = num2;
					num3 = 7;
					continue;
				case 7:
					goto IL_003D;
				case 8:
					if ((long)this.ᜀ[num2] == A_0)
					{
						num3 = 6;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004C;
					default:
						if (false)
						{
						}
						num2++;
						num3 = 3;
						continue;
					}
					break;
				}
				break;
				IL_003D:
				num3 = 4;
				continue;
				IL_004C:
				if (true)
				{
				}
				num3 = 1;
				continue;
				IL_00E5:
				num3 = 2;
			}
		}
		IL_005C:
		return this.ᜁ()[num] as spr\u233B;
		IL_010E:
		return null;
	}
}
