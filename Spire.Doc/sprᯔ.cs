using System;

// Token: 0x020003CA RID: 970
internal class sprᯔ
{
	// Token: 0x06003693 RID: 13971 RVA: 0x003314C4 File Offset: 0x003304C4
	internal sprᯔ(string A_0, string A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x06003694 RID: 13972 RVA: 0x003314E8 File Offset: 0x003304E8
	internal string ᜀ()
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

	// Token: 0x06003695 RID: 13973 RVA: 0x0033152C File Offset: 0x0033052C
	internal string ᜁ()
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

	// Token: 0x06003696 RID: 13974 RVA: 0x00331570 File Offset: 0x00330570
	internal static sprᯔ ᜀ(string A_0)
	{
		switch (0)
		{
		default:
		{
			string text;
			string text2;
			for (;;)
			{
				string[] array = A_0.Split(new char[] { ':' });
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (array.Length < 2)
						{
							num = 4;
							continue;
						}
						text = array[0].Trim();
						text2 = array[1].Trim();
						num = 5;
						continue;
					case 1:
						num = 2;
						continue;
					case 2:
						if (!spr\u1CC6.ᜋ(text2))
						{
							num = 3;
							continue;
						}
						goto IL_00DF;
					case 3:
						goto IL_0081;
					case 4:
						goto IL_005B;
					case 5:
						if (!spr\u1CC6.ᜋ(text))
						{
							goto IL_00DD;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00DF;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_005B:
			return null;
			IL_0081:
			IL_00DD:
			return null;
			IL_00DF:
			return new sprᯔ(text, text2);
		}
		}
	}

	// Token: 0x040029CE RID: 10702
	private readonly string ᜀ;

	// Token: 0x040029CF RID: 10703
	private readonly string ᜁ;
}
