using System;
using System.Collections;
using System.IO;

// Token: 0x020008B8 RID: 2232
internal class spr\u1B40 : sprᲾ
{
	// Token: 0x0600454F RID: 17743 RVA: 0x00379B28 File Offset: 0x00378B28
	public spr\u2282 ᜀ()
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

	// Token: 0x06004550 RID: 17744 RVA: 0x00379B6C File Offset: 0x00378B6C
	public void ᜀ(spr\u2282 A_0)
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

	// Token: 0x06004551 RID: 17745 RVA: 0x00379BB0 File Offset: 0x00378BB0
	public ArrayList ᜁ()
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
		return this.ᜁ;
	}

	// Token: 0x06004552 RID: 17746 RVA: 0x00379BF4 File Offset: 0x00378BF4
	public void ᜀ(ArrayList A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06004553 RID: 17747 RVA: 0x00379C38 File Offset: 0x00378C38
	protected override void ᜀ(BinaryReader A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0043:
				this.ᜀ().ᜉ(A_0);
				ushort num = this.ᜀ().ᜀ().ᜂ()
					.ᜅ();
				spr\u20F0 spr_u20F = new spr\u20F0(A_0.BaseStream, this.ᜀ.ᜀ().ᜂ().ᜃ() > 0);
				int num2 = 0;
				int num3 = 1;
				for (;;)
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
						switch (num3)
						{
						case 0:
							return;
						case 1:
							goto IL_009E;
						case 2:
						{
							if (num2 >= (int)num)
							{
								goto IL_00AE;
							}
							spr\u256F spr_u256F = new spr\u256F();
							spr_u256F.ᜉ(spr_u20F);
							this.ᜁ().Add(spr_u256F);
							num2++;
							num3 = 3;
							continue;
						}
						case 3:
							goto IL_009E;
						}
						goto IL_0043;
						IL_009E:
						num3 = 2;
						continue;
					}
					IL_00AE:
					if (true)
					{
					}
					num3 = 0;
				}
			}
			return;
		}
	}

	// Token: 0x06004554 RID: 17748 RVA: 0x00379D40 File Offset: 0x00378D40
	protected override void ᜀ(BinaryWriter A_0)
	{
		this.ᜀ().ᜉ(A_0);
		IEnumerator enumerator = this.ᜁ().GetEnumerator();
		try
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 4;
					continue;
				case 2:
					goto IL_0065;
				case 3:
				{
					if (!enumerator.MoveNext())
					{
						num = 0;
						continue;
					}
					spr\u256F spr_u256F = (spr\u256F)enumerator.Current;
					spr_u256F.ᜉ(A_0);
					num = 2;
					continue;
				}
				case 4:
					goto IL_0087;
				}
				goto IL_003E;
				IL_0065:
				num = 3;
				continue;
				IL_003E:
				if (true)
				{
				}
				goto IL_0065;
			}
			IL_0087:;
		}
		finally
		{
			for (;;)
			{
				IDisposable disposable = enumerator as IDisposable;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						disposable.Dispose();
						num = 2;
						continue;
					case 1:
						if (disposable == null)
						{
							goto IL_00E5;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E5;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					case 2:
						goto IL_00E3;
					}
					break;
				}
			}
			IL_00E3:
			IL_00E5:;
		}
	}

	// Token: 0x040031B1 RID: 12721
	private new spr\u2282 ᜀ = new spr\u2282();

	// Token: 0x040031B2 RID: 12722
	private ArrayList ᜁ = new ArrayList();
}
