using System;
using System.Collections;
using System.IO;

// Token: 0x02000762 RID: 1890
internal class spr\u24FB : sprᲾ
{
	// Token: 0x06003927 RID: 14631 RVA: 0x002E733C File Offset: 0x002E633C
	public ArrayList ᜀ()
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

	// Token: 0x06003928 RID: 14632 RVA: 0x002E7380 File Offset: 0x002E6380
	public spr\u24FB()
	{
		this.ᜀ = new ArrayList();
	}

	// Token: 0x06003929 RID: 14633 RVA: 0x002E73A0 File Offset: 0x002E63A0
	protected override void ᜀ(BinaryReader A_0)
	{
		try
		{
			for (;;)
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_006E;
					case 2:
						num = 3;
						continue;
					case 3:
						goto IL_004A;
					}
					if (A_0.BaseStream.Position == A_0.BaseStream.Length)
					{
						num = 2;
					}
					else
					{
						sprᨲ sprᨲ = new sprᨲ();
						sprᨲ.ᜉ(A_0);
						this.ᜀ().Add(sprᨲ);
						num = 1;
					}
				}
				IL_006E:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004A;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					break;
				}
			}
			IL_004A:;
		}
		catch (Exception)
		{
		}
	}

	// Token: 0x0600392A RID: 14634 RVA: 0x002E7464 File Offset: 0x002E6464
	protected override void ᜀ(BinaryWriter A_0)
	{
		IEnumerator enumerator = this.ᜀ().GetEnumerator();
		try
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					if (!enumerator.MoveNext())
					{
						num = 4;
						continue;
					}
					sprᨲ sprᨲ = (sprᨲ)enumerator.Current;
					sprᨲ.ᜉ(A_0);
					num = 1;
					continue;
				}
				case 3:
					goto IL_008F;
				case 4:
					num = 3;
					continue;
				}
				IL_0051:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0051;
				default:
					if (false)
					{
					}
					num = 0;
					break;
				}
			}
			IL_008F:;
		}
		finally
		{
			for (;;)
			{
				IDisposable disposable = enumerator as IDisposable;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00CF;
					case 1:
						disposable.Dispose();
						num = 0;
						continue;
					case 2:
						if (disposable != null)
						{
							num = 1;
							continue;
						}
						goto IL_00D1;
					}
					break;
				}
			}
			IL_00CF:
			IL_00D1:;
		}
		if (true)
		{
		}
	}

	// Token: 0x04002A99 RID: 10905
	private new ArrayList ᜀ;
}
