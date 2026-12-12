using System;

// Token: 0x02000A42 RID: 2626
internal class spr\u2359 : sprឋ
{
	// Token: 0x0600510E RID: 20750 RVA: 0x0041527C File Offset: 0x0041427C
	public spr\u2359(spr\u2607 A_0)
		: base(A_0)
	{
	}

	// Token: 0x0600510F RID: 20751 RVA: 0x00415290 File Offset: 0x00414290
	protected override void ᜀ(sprἳ A_0, sprᠩ A_1, spr\u2607 A_2)
	{
		for (;;)
		{
			sprᝂ sprᝂ = this.ᜀ(A_1, A_0);
			int num = 1;
			for (;;)
			{
				sprᮎ sprᮎ;
				switch (num)
				{
				case 0:
					return;
				case 1:
					if (true)
					{
					}
					if (sprᝂ != null)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					if (A_2 is spr\u1AF0)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0073;
					default:
					{
						if (false)
						{
						}
						sprᝂ.ᜁ = (spr\u1AF0)A_2;
						sprᣥ sprᣥ = new sprᣥ();
						sprᣥ.ᜀ(sprᝂ, sprᮎ, 0, 0);
						num = 0;
						continue;
					}
					}
					break;
				case 4:
					goto IL_0073;
				}
				break;
				IL_0073:
				sprᮎ = null;
				num = 2;
			}
		}
	}

	// Token: 0x06005110 RID: 20752 RVA: 0x0041534C File Offset: 0x0041434C
	private sprᝂ ᜀ(sprᠩ A_0, sprἳ A_1)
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
		sprᝂ sprᝂ = new sprᝂ();
		spr\u2191 spr_u = new spr\u2191();
		spr_u.ᜀ(A_0);
		sprᝂ.ᜅ = spr_u.ᜂ();
		sprឧ sprឧ = new sprឧ();
		sprឧ.ᜀ = (long)(A_1.ᜂ() * 64.0 * 65536.0);
		sprឧ.ᜂ = (long)(A_1.ᜄ() * 64.0 * 65536.0);
		sprឧ.ᜁ = (long)(A_1.ᜃ() * 64.0 * 65536.0);
		sprឧ.ᜃ = (long)(A_1.ᜆ() * 64.0 * 65536.0);
		sprᝂ.ᜅ.ᜀ(sprឧ);
		long num = (long)(A_0.ᜋ().ᜀ - A_0.ᜈ());
		num = sprᩈ.ᜁ(num, sprឧ.ᜀ);
		sprᝂ.ᜅ.ᜀ(-num + (long)(A_1.ᜀ() * 64.0), (long)(A_1.ᜁ() * 64.0));
		return sprᝂ;
	}
}
