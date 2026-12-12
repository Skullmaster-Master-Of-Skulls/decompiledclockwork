using System;
using System.Collections;

// Token: 0x02000A00 RID: 2560
internal class sprᣅ
{
	// Token: 0x06004ECF RID: 20175 RVA: 0x003F9C88 File Offset: 0x003F8C88
	public sprᣅ(Hashtable A_0)
	{
		this.ᜃ = A_0;
	}

	// Token: 0x06004ED0 RID: 20176 RVA: 0x003F9CA4 File Offset: 0x003F8CA4
	public sprᣅ()
		: this(new Hashtable())
	{
	}

	// Token: 0x06004ED1 RID: 20177 RVA: 0x003F9CBC File Offset: 0x003F8CBC
	public Hashtable ᜀ()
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

	// Token: 0x06004ED2 RID: 20178 RVA: 0x003F9D00 File Offset: 0x003F8D00
	public static sprᣅ ᜀ(spr\u25CD A_0)
	{
		switch (0)
		{
		default:
		{
			Hashtable hashtable;
			for (;;)
			{
				A_0.ᜆ();
				int num = (int)A_0.ᜆ();
				hashtable = new Hashtable();
				int i = 0;
				int num2 = 10;
				for (;;)
				{
					IL_0010:
					long position;
					int num4;
					switch (num2)
					{
					case 0:
					{
						bool flag;
						if (flag)
						{
							num2 = 1;
							continue;
						}
						goto IL_0180;
					}
					case 1:
						num2 = 7;
						continue;
					case 2:
					{
						int num3;
						if (num3 == 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_0180;
					}
					case 3:
						goto IL_00E7;
					case 4:
						num2 = 0;
						continue;
					case 5:
						goto IL_00CB;
					case 6:
						goto IL_0180;
					case 7:
					{
						bool flag2;
						if (!flag2)
						{
							num2 = 8;
							continue;
						}
						goto IL_0180;
					}
					case 8:
						num2 = 11;
						continue;
					case 9:
						while (i < num)
						{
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
								position = A_0.ᜂ().Position;
								A_0.ᜆ();
								num4 = (int)A_0.ᜆ();
								int num5 = (int)A_0.ᜆ();
								bool flag = sprṝ.ᜁ(num5, 1);
								bool flag2 = sprṝ.ᜁ(num5, 2);
								bool flag3 = sprṝ.ᜁ(num5, 4);
								int num3 = (num5 & 65280) >> 8;
								num2 = 2;
								goto IL_0010;
							}
							}
						}
						num2 = 3;
						continue;
					case 10:
						goto IL_00CB;
					case 11:
					{
						bool flag3;
						if (!flag3)
						{
							if (true)
							{
							}
							num2 = 12;
							continue;
						}
						goto IL_0180;
					}
					case 12:
						sprᣅ.ᜀ(A_0, hashtable);
						num2 = 6;
						continue;
					}
					break;
					IL_00CB:
					num2 = 9;
					continue;
					IL_0180:
					A_0.ᜂ().Position = position + (long)num4;
					i++;
					num2 = 5;
				}
			}
			IL_00E7:
			return new sprᣅ(hashtable);
		}
		}
	}

	// Token: 0x06004ED3 RID: 20179 RVA: 0x003F9EDC File Offset: 0x003F8EDC
	private static void ᜀ(spr\u25CD A_0, Hashtable A_1)
	{
		switch (0)
		{
		default:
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
			for (;;)
			{
				int num = (int)A_0.ᜆ();
				A_0.ᜆ();
				A_0.ᜆ();
				A_0.ᜆ();
				int num2 = 0;
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return;
					case 1:
					{
						if (num2 >= num)
						{
							num3 = 0;
							continue;
						}
						if (true)
						{
						}
						int num4 = (int)A_0.ᜆ();
						int num5 = (int)A_0.ᜆ();
						int num6 = (int)A_0.ᜅ();
						A_1[new spr\u1ADD(num4, num5)] = num6;
						num2++;
						num3 = 2;
						continue;
					}
					case 2:
						goto IL_006C;
					case 3:
						goto IL_006C;
					}
					break;
					IL_006C:
					num3 = 1;
				}
			}
			return;
		}
	}

	// Token: 0x0400393C RID: 14652
	private const int ᜀ = 1;

	// Token: 0x0400393D RID: 14653
	private const int ᜁ = 2;

	// Token: 0x0400393E RID: 14654
	private const int ᜂ = 4;

	// Token: 0x0400393F RID: 14655
	private readonly Hashtable ᜃ;
}
