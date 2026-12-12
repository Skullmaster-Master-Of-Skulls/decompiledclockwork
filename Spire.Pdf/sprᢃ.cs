using System;
using System.Collections;
using System.Threading;

// Token: 0x02000B22 RID: 2850
internal class sprᢃ
{
	// Token: 0x06005960 RID: 22880 RVA: 0x0047DC7C File Offset: 0x0047CC7C
	public sprᢃ()
	{
		this.ᜀ = new Hashtable();
	}

	// Token: 0x06005961 RID: 22881 RVA: 0x0047DCA8 File Offset: 0x0047CCA8
	public void ᜀ(string A_0, string[] A_1)
	{
		int num = 2;
		for (;;)
		{
			object obj;
			switch (num)
			{
			case 0:
				try
				{
					num = 5;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00DC;
						case 1:
						{
							spr\u205D spr_u205D = new spr\u205D();
							int num2 = 0;
							num = 6;
							continue;
						}
						case 2:
						{
							spr\u205D spr_u205D;
							this.ᜀ.Add(A_0, spr_u205D);
							num = 4;
							continue;
						}
						case 3:
						{
							int num2;
							if (num2 >= A_1.Length)
							{
								num = 2;
								continue;
							}
							spr\u205D spr_u205D;
							spr_u205D.ᜁ(num2, A_1[num2]);
							num2++;
							num = 0;
							continue;
						}
						case 4:
							goto IL_0115;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00DC;
							default:
								if (false)
								{
								}
								goto IL_00DC;
							}
							break;
						case 7:
							goto IL_0120;
						}
						if (!this.ᜀ.ContainsKey(A_0))
						{
							num = 1;
							continue;
						}
						goto IL_0115;
						IL_00DC:
						num = 3;
						continue;
						IL_0115:
						num = 7;
					}
					IL_0120:
					return;
				}
				finally
				{
					Monitor.Exit(obj);
				}
				goto IL_0129;
			case 1:
				goto IL_0129;
			}
			if (true)
			{
			}
			if (!this.ᜀ.ContainsKey(A_0))
			{
				num = 1;
				continue;
			}
			break;
			IL_0129:
			Monitor.Enter(obj = this.ᜁ);
			num = 0;
		}
	}

	// Token: 0x06005962 RID: 22882 RVA: 0x0047DE0C File Offset: 0x0047CE0C
	internal spr\u205D ᜀ(string A_0)
	{
		while (!this.ᜀ.ContainsKey(A_0))
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				return null;
			}
		}
		if (true)
		{
		}
		return (spr\u205D)this.ᜀ[A_0];
	}

	// Token: 0x04003ECA RID: 16074
	private Hashtable ᜀ;

	// Token: 0x04003ECB RID: 16075
	private object ᜁ = new object();
}
