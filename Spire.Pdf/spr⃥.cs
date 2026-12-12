using System;
using System.Collections;
using System.IO;

// Token: 0x02000A96 RID: 2710
internal class spr\u20E5 : sprᲾ
{
	// Token: 0x060054DD RID: 21725 RVA: 0x00447C68 File Offset: 0x00446C68
	public ArrayList ᜁ()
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

	// Token: 0x060054DE RID: 21726 RVA: 0x00447CAC File Offset: 0x00446CAC
	public void ᜀ(ArrayList A_0)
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

	// Token: 0x060054DF RID: 21727 RVA: 0x00447CF0 File Offset: 0x00446CF0
	internal ushort ᜀ()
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

	// Token: 0x060054E0 RID: 21728 RVA: 0x00447D34 File Offset: 0x00446D34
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

	// Token: 0x060054E1 RID: 21729 RVA: 0x00447D78 File Offset: 0x00446D78
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			IL_0024:
			int num;
			long num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0068:
				num = 0;
				break;
			default:
				if (false)
				{
				}
				num2 = A_0.BaseStream.Position + (long)((ulong)this.ᜀ());
				num = 6;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜀ() % 2 != 0)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
				{
					if (A_0.BaseStream.Position >= num2)
					{
						num = 4;
						continue;
					}
					spr\u2279 spr_u = new spr\u2279();
					spr_u.ᜉ(A_0);
					this.ᜀ.Add(spr_u);
					num = 2;
					continue;
				}
				case 2:
					goto IL_0084;
				case 3:
					A_0.ReadByte();
					num = 5;
					continue;
				case 4:
					goto IL_00A8;
				case 5:
					return;
				case 6:
					goto IL_0084;
				}
				goto IL_0024;
				IL_0084:
				num = 1;
			}
			IL_00A8:
			if (true)
			{
			}
			goto IL_0068;
		}
	}

	// Token: 0x060054E2 RID: 21730 RVA: 0x00447E74 File Offset: 0x00446E74
	protected override void ᜀ(BinaryWriter A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				long position = A_0.BaseStream.Position;
				IEnumerator enumerator = this.ᜀ.GetEnumerator();
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A4;
						}
						if (false)
						{
						}
						try
						{
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									num = 3;
									continue;
								case 2:
								{
									if (!enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									spr\u2279 spr_u = (spr\u2279)enumerator.Current;
									spr_u.ᜉ(A_0);
									num = 4;
									continue;
								}
								case 3:
									goto IL_0114;
								}
								IL_00EF:
								num = 2;
								continue;
								goto IL_00EF;
							}
							IL_0114:
							goto IL_0078;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable.Dispose();
										num = 1;
										continue;
									case 1:
										goto IL_015B;
									case 2:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_015D;
									}
									break;
								}
							}
							IL_015B:
							IL_015D:;
						}
						goto IL_015E;
						IL_0078:
						num = 3;
						continue;
					case 2:
						goto IL_00A4;
					case 3:
						if ((A_0.BaseStream.Position - position) % 2L != 0L)
						{
							num = 2;
							continue;
						}
						return;
					}
					break;
					IL_015E:
					A_0.Write(0);
					num = 0;
					continue;
					IL_00A4:
					goto IL_015E;
				}
			}
			return;
		}
	}

	// Token: 0x04003CDD RID: 15581
	private new ArrayList ᜀ = new ArrayList();

	// Token: 0x04003CDE RID: 15582
	private ushort ᜁ;
}
