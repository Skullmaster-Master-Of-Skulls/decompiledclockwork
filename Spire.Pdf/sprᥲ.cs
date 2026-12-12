using System;

// Token: 0x020005D7 RID: 1495
internal abstract class sprᥲ
{
	// Token: 0x06002B00 RID: 11008
	public abstract override string ToString();

	// Token: 0x06002B01 RID: 11009 RVA: 0x002167DC File Offset: 0x002157DC
	public static bool ᜁ(sprᥲ A_0, object A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_1 == null)
				{
					goto IL_004C;
				}
				return false;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004C;
				default:
					goto IL_006A;
				}
				break;
			case 3:
				goto IL_0033;
			}
			if (A_0 != null)
			{
				if (true)
				{
				}
				num = 3;
				continue;
			}
			num = 0;
			continue;
			IL_004C:
			num = 1;
		}
		IL_0033:
		return A_0.Equals(A_1);
		IL_006A:
		if (false)
		{
		}
		return true;
	}

	// Token: 0x06002B02 RID: 11010 RVA: 0x00216864 File Offset: 0x00215864
	public static bool ᜀ(sprᥲ A_0, object A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_1 == null)
				{
					goto IL_004C;
				}
				return true;
			case 1:
				goto IL_0033;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004C;
				default:
					goto IL_006A;
				}
				break;
			}
			if (A_0 != null)
			{
				if (true)
				{
				}
				num = 1;
				continue;
			}
			num = 0;
			continue;
			IL_004C:
			num = 3;
		}
		IL_0033:
		return !A_0.Equals(A_1);
		IL_006A:
		if (false)
		{
		}
		return false;
	}

	// Token: 0x06002B03 RID: 11011 RVA: 0x002168F0 File Offset: 0x002158F0
	public virtual bool ᜀ(object A_0)
	{
		spr\u20B8 spr_u20B;
		spr\u20B8 spr_u20B2;
		spr\u17B4 spr_u17B;
		spr\u17B4 spr_u17B2;
		for (;;)
		{
			IL_0000:
			switch (0)
			{
			default:
				for (;;)
				{
					spr_u20B = this as spr\u20B8;
					spr_u20B2 = A_0 as spr\u20B8;
					int num = 5;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 6;
							continue;
						case 1:
							if (spr_u17B != null)
							{
								num = 3;
								continue;
							}
							return false;
						case 2:
							if (spr_u17B2 != null)
							{
								num = 7;
								continue;
							}
							return false;
						case 3:
							goto IL_0074;
						case 4:
							goto IL_00EA;
						case 5:
							if (spr_u20B2 != null)
							{
								num = 0;
								continue;
							}
							goto IL_0076;
						case 6:
							if (spr_u20B != null)
							{
								if (true)
								{
								}
								num = 4;
								continue;
							}
							goto IL_0076;
						case 7:
							num = 1;
							continue;
						}
						break;
						IL_0076:
						spr_u17B2 = this as spr\u17B4;
						spr_u17B = A_0 as spr\u17B4;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (false)
							{
							}
							num = 2;
							break;
						}
					}
				}
				break;
			}
		}
		IL_0074:
		return spr_u17B2.ᜂ() == spr_u17B.ᜂ();
		IL_00EA:
		return spr_u20B.ᜂ() == spr_u20B2.ᜂ();
	}
}
