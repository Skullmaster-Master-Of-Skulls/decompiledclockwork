using System;

// Token: 0x0200049A RID: 1178
internal class spr\u1DB4 : sprᯊ
{
	// Token: 0x06001FEF RID: 8175 RVA: 0x0019257C File Offset: 0x0019157C
	public spr\u1DB4(sprḎ A_0)
		: base(null, A_0)
	{
	}

	// Token: 0x06001FF0 RID: 8176 RVA: 0x00192594 File Offset: 0x00191594
	internal override bool ᜀ(sprἂ A_0)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				this.ᜁ = new spr\u209B(this.ᜀ, this.ᜁ);
				spr\u23D0 spr_u23D = A_0 as spr\u23D0;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (true)
					{
					}
					if (false)
					{
					}
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return flag;
						case 1:
						{
							sprឫ sprឫ = spr\u256E.ᜄ(spr_u23D);
							flag = this.ᜁ.ᜀ(sprឫ);
							num = 0;
							continue;
						}
						case 2:
						{
							spr\u17EA spr_u17EA = spr_u23D.ᜁ();
							spr_u17EA.ᜀ().ᜀ(false);
							flag = this.ᜁ.ᜀ(spr_u17EA);
							num = 3;
							continue;
						}
						case 3:
							if (!flag)
							{
								num = 1;
								continue;
							}
							return flag;
						case 4:
							if (spr_u23D != null)
							{
								num = 2;
								continue;
							}
							return flag;
						}
						break;
					}
					break;
				}
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06001FF1 RID: 8177 RVA: 0x00192694 File Offset: 0x00191694
	internal new void ᜀ(sprᯊ A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x04001B73 RID: 7027
	private new sprᯊ ᜀ;

	// Token: 0x04001B74 RID: 7028
	private new spr\u209B ᜁ;
}
