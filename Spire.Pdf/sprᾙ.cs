using System;

// Token: 0x0200042F RID: 1071
internal class spr\u1F99 : sprᢿ
{
	// Token: 0x06001B5E RID: 7006 RVA: 0x00155678 File Offset: 0x00154678
	private spr\u1F99(spr\u232E[] A_0)
	{
		if (A_0 == null)
		{
			throw new ArgumentNullException();
		}
		this.ᜀ = A_0;
	}

	// Token: 0x06001B5F RID: 7007 RVA: 0x001556A0 File Offset: 0x001546A0
	internal static void ᜀ(spr᪑ A_0, spr\u232E[] A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_1.Length == 0)
				{
					num = 1;
					continue;
				}
				goto IL_0073;
			case 1:
				goto IL_0071;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0071;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					break;
				}
				break;
			case 3:
				num = 0;
				continue;
			}
			if (A_1 == null)
			{
				break;
			}
			num = 3;
		}
		return;
		IL_0071:
		return;
		IL_0073:
		spr\u1F99 spr_u1F = new spr\u1F99(A_1);
		A_0.ᜀ(spr_u1F);
	}

	// Token: 0x06001B60 RID: 7008 RVA: 0x00155730 File Offset: 0x00154730
	public override void ᜀ(spr\u1B70 A_0)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= this.ᜀ.Length)
					{
						num2 = 2;
						continue;
					}
					this.ᜀ[num].ᜀ(A_0);
					num++;
					num2 = 3;
					continue;
				case 1:
					if (true)
					{
					}
					goto IL_0036;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006D;
					default:
						goto IL_0085;
					}
					break;
				case 3:
					goto IL_006D;
				}
				break;
				IL_0036:
				num2 = 0;
				continue;
				IL_006D:
				goto IL_0036;
			}
		}
		IL_0085:
		if (false)
		{
		}
	}

	// Token: 0x06001B61 RID: 7009 RVA: 0x001557C8 File Offset: 0x001547C8
	public override void ᜀ(spr\u1DB3 A_0)
	{
		spr\u2025 spr_u = new spr\u2025(A_0.ᜅ());
		try
		{
			for (;;)
			{
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0052;
					case 1:
						spr_u.ᜃ();
						A_0.ᜀ(spr_u.ᜄ());
						num2 = 4;
						continue;
					case 2:
						if (num >= this.ᜀ.Length)
						{
							num2 = 1;
							continue;
						}
						this.ᜀ[num].ᜀ(spr_u);
						num++;
						num2 = 3;
						continue;
					case 3:
						goto IL_0052;
					case 4:
						goto IL_0089;
					}
					break;
					IL_0052:
					num2 = 2;
				}
			}
			IL_0089:;
		}
		finally
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						((IDisposable)spr_u).Dispose();
						num2 = 2;
						continue;
					}
					break;
				case 2:
					goto IL_00DE;
				}
				IL_00A7:
				if (spr_u != null)
				{
					num2 = 1;
					continue;
				}
				break;
				goto IL_00A7;
			}
			IL_00DE:;
		}
		if (true)
		{
		}
	}

	// Token: 0x0400192D RID: 6445
	private new readonly spr\u232E[] ᜀ;
}
