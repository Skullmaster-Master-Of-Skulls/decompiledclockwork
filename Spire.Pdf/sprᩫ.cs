using System;
using System.Collections;
using System.IO;

// Token: 0x02000B84 RID: 2948
internal class spr\u1A6B : sprᲾ
{
	// Token: 0x06005C44 RID: 23620 RVA: 0x0049DAE4 File Offset: 0x0049CAE4
	internal ArrayList ᜁ()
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

	// Token: 0x06005C45 RID: 23621 RVA: 0x0049DB28 File Offset: 0x0049CB28
	internal ushort ᜀ()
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

	// Token: 0x06005C46 RID: 23622 RVA: 0x0049DB6C File Offset: 0x0049CB6C
	internal void ᜀ(ushort A_0)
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

	// Token: 0x06005C47 RID: 23623 RVA: 0x0049DBB0 File Offset: 0x0049CBB0
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			A_0.ReadUInt16();
			int num = (int)this.ᜁ;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_0056;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						goto IL_0056;
					}
					break;
				case 3:
				{
					if (num <= 0)
					{
						num2 = 0;
						continue;
					}
					spr\u1BF5 spr_u1BF = new spr\u1BF5();
					spr_u1BF.ᜉ(A_0);
					this.ᜀ.Add(spr_u1BF);
					num--;
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				}
				break;
				IL_0056:
				num2 = 3;
			}
		}
	}

	// Token: 0x06005C48 RID: 23624 RVA: 0x0049DC5C File Offset: 0x0049CC5C
	protected override void ᜀ(BinaryWriter A_0)
	{
		A_0.Write(4);
		IEnumerator enumerator = this.ᜁ().GetEnumerator();
		try
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 1:
					if (!enumerator.MoveNext())
					{
						num = 4;
						continue;
					}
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
						spr\u1BF5 spr_u1BF = (spr\u1BF5)enumerator.Current;
						spr_u1BF.ᜉ(A_0);
						num = 0;
						continue;
					}
					}
					break;
				case 2:
					goto IL_0096;
				case 4:
					num = 2;
					continue;
				}
				IL_0074:
				num = 1;
				continue;
				IL_0039:
				goto IL_0074;
				goto IL_0039;
			}
			IL_0096:;
		}
		finally
		{
			for (;;)
			{
				if (true)
				{
				}
				IDisposable disposable = enumerator as IDisposable;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						disposable.Dispose();
						num = 1;
						continue;
					case 1:
						goto IL_00DE;
					case 2:
						if (disposable != null)
						{
							num = 0;
							continue;
						}
						goto IL_00E0;
					}
					break;
				}
			}
			IL_00DE:
			IL_00E0:;
		}
	}

	// Token: 0x04003FD9 RID: 16345
	private new ArrayList ᜀ = new ArrayList();

	// Token: 0x04003FDA RID: 16346
	private ushort ᜁ;
}
