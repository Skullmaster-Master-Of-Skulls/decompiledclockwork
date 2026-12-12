using System;
using System.Collections;
using System.IO;

// Token: 0x020007D3 RID: 2003
internal class spr\u261B : sprᲾ
{
	// Token: 0x06003DAA RID: 15786 RVA: 0x00323DE8 File Offset: 0x00322DE8
	public sprὐ ᜁ()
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

	// Token: 0x06003DAB RID: 15787 RVA: 0x00323E2C File Offset: 0x00322E2C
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
		return this.ᜁ;
	}

	// Token: 0x06003DAC RID: 15788 RVA: 0x00323E70 File Offset: 0x00322E70
	public spr\u261B()
	{
		this.ᜀ = new sprὐ();
		this.ᜁ = new ArrayList();
	}

	// Token: 0x06003DAD RID: 15789 RVA: 0x00323E9C File Offset: 0x00322E9C
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			this.ᜁ().ᜉ(A_0);
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0.BaseStream.Position >= A_0.BaseStream.Length)
					{
						num = 1;
						continue;
					}
					try
					{
						sprᨲ sprᨲ = new sprᨲ();
						sprᨲ.ᜉ(A_0);
						this.ᜀ().Add(sprᨲ);
						goto IL_002A;
					}
					catch (Exception)
					{
					}
					goto IL_007D;
				case 1:
					goto IL_007D;
				case 2:
					goto IL_002A;
				}
				break;
				IL_002A:
				num = 0;
				continue;
				IL_007D:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0093;
				}
			}
		}
		IL_0093:
		if (true)
		{
		}
		if (false)
		{
		}
	}

	// Token: 0x06003DAE RID: 15790 RVA: 0x00323F5C File Offset: 0x00322F5C
	protected override void ᜀ(BinaryWriter A_0)
	{
		this.ᜁ().ᜉ(A_0);
		IEnumerator enumerator = this.ᜀ().GetEnumerator();
		try
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
				{
					if (!enumerator.MoveNext())
					{
						num = 2;
						continue;
					}
					sprᨲ sprᨲ = (sprᨲ)enumerator.Current;
					sprᨲ.ᜉ(A_0);
					num = 3;
					continue;
				}
				case 2:
					num = 4;
					continue;
				case 3:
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
					break;
				case 4:
					goto IL_009B;
				}
				IL_0079:
				num = 1;
				continue;
				goto IL_0079;
			}
			IL_009B:;
		}
		finally
		{
			for (;;)
			{
				IDisposable disposable = enumerator as IDisposable;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (disposable != null)
						{
							num = 2;
							continue;
						}
						goto IL_00DD;
					case 1:
						goto IL_00DB;
					case 2:
						disposable.Dispose();
						num = 1;
						continue;
					}
					break;
				}
			}
			IL_00DB:
			IL_00DD:;
		}
		if (true)
		{
		}
	}

	// Token: 0x04002C2E RID: 11310
	private new sprὐ ᜀ;

	// Token: 0x04002C2F RID: 11311
	private ArrayList ᜁ;
}
