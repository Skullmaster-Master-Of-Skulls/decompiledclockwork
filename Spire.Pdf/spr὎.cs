using System;
using System.Collections;
using System.IO;

// Token: 0x020009BF RID: 2495
internal class spr\u1F4E : sprᲾ
{
	// Token: 0x06004CD1 RID: 19665 RVA: 0x003E8300 File Offset: 0x003E7300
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

	// Token: 0x06004CD2 RID: 19666 RVA: 0x003E8344 File Offset: 0x003E7344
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

	// Token: 0x06004CD3 RID: 19667 RVA: 0x003E8388 File Offset: 0x003E7388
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

	// Token: 0x06004CD4 RID: 19668 RVA: 0x003E83CC File Offset: 0x003E73CC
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

	// Token: 0x06004CD5 RID: 19669 RVA: 0x003E8410 File Offset: 0x003E7410
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			long num = A_0.BaseStream.Position + (long)((ulong)this.ᜀ());
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_006B;
				case 1:
					num2 = 4;
					continue;
				case 2:
					return;
				case 3:
				{
					if (A_0.BaseStream.Position >= num)
					{
						num2 = 1;
						continue;
					}
					spr\u2279 spr_u = new spr\u2279();
					spr_u.ᜉ(A_0);
					this.ᜀ.Add(spr_u);
					num2 = 5;
					continue;
				}
				case 4:
					if (this.ᜀ() % 2 != 0)
					{
						num2 = 6;
						continue;
					}
					return;
				case 5:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						goto IL_006B;
					}
					break;
				case 6:
					A_0.ReadByte();
					num2 = 2;
					continue;
				}
				break;
				IL_006B:
				num2 = 3;
			}
		}
	}

	// Token: 0x06004CD6 RID: 19670 RVA: 0x003E850C File Offset: 0x003E750C
	protected override void ᜀ(BinaryWriter A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				long position = A_0.BaseStream.Position;
				IEnumerator enumerator = this.ᜀ.GetEnumerator();
				if (true)
				{
				}
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if ((A_0.BaseStream.Position - position) % 2L != 0L)
						{
							num = 1;
							continue;
						}
						return;
					case 1:
						goto IL_015B;
					case 2:
						try
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								IL_0106:
								num = 0;
								break;
							default:
								if (false)
								{
								}
								num = 4;
								break;
							}
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_0111;
								case 2:
								{
									if (!enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									spr\u2279 spr_u = (spr\u2279)enumerator.Current;
									spr_u.ᜉ(A_0);
									num = 1;
									continue;
								}
								case 3:
									goto IL_0106;
								}
								IL_00EC:
								num = 2;
								continue;
								goto IL_00EC;
							}
							IL_0111:
							goto IL_005C;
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
										goto IL_0158;
									case 2:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_015A;
									}
									break;
								}
							}
							IL_0158:
							IL_015A:;
						}
						goto IL_015B;
						IL_005C:
						num = 0;
						continue;
					case 3:
						return;
					}
					break;
					IL_015B:
					A_0.Write(0);
					num = 3;
				}
			}
			return;
		}
	}

	// Token: 0x0400371A RID: 14106
	private new ArrayList ᜀ = new ArrayList();

	// Token: 0x0400371B RID: 14107
	private ushort ᜁ;
}
