using System;
using System.Collections;
using System.IO;

// Token: 0x02000942 RID: 2370
internal class spr\u246B : sprᲾ
{
	// Token: 0x060048A3 RID: 18595 RVA: 0x003A5690 File Offset: 0x003A4690
	public ushort ᜀ()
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

	// Token: 0x060048A4 RID: 18596 RVA: 0x003A56D4 File Offset: 0x003A46D4
	public void ᜁ(ushort A_0)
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

	// Token: 0x060048A5 RID: 18597 RVA: 0x003A5718 File Offset: 0x003A4718
	public ArrayList ᜂ()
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

	// Token: 0x060048A6 RID: 18598 RVA: 0x003A575C File Offset: 0x003A475C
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

	// Token: 0x060048A7 RID: 18599 RVA: 0x003A57A0 File Offset: 0x003A47A0
	internal ushort ᜁ()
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
		return this.ᜂ;
	}

	// Token: 0x060048A8 RID: 18600 RVA: 0x003A57E4 File Offset: 0x003A47E4
	internal void ᜀ(ushort A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x060048A9 RID: 18601 RVA: 0x003A5828 File Offset: 0x003A4828
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			IL_0040:
			long num = A_0.BaseStream.Position + (long)((ulong)this.ᜁ());
			this.ᜀ = A_0.ReadUInt16();
			if (true)
			{
			}
			int num2 = 2;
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
					switch (num2)
					{
					case 0:
					{
						if (A_0.BaseStream.Position >= num)
						{
							num2 = 6;
							continue;
						}
						spr\u2279 spr_u = new spr\u2279();
						spr_u.ᜉ(A_0);
						this.ᜁ.Add(spr_u);
						num2 = 5;
						continue;
					}
					case 1:
						A_0.ReadByte();
						num2 = 3;
						continue;
					case 2:
						goto IL_009B;
					case 3:
						return;
					case 4:
						if (this.ᜁ() % 2 != 0)
						{
							num2 = 1;
							continue;
						}
						return;
					case 5:
						goto IL_009B;
					case 6:
						goto IL_00BF;
					}
					goto IL_0040;
					IL_009B:
					num2 = 0;
					continue;
				}
				IL_00BF:
				num2 = 4;
			}
		}
	}

	// Token: 0x060048AA RID: 18602 RVA: 0x003A5934 File Offset: 0x003A4934
	protected override void ᜀ(BinaryWriter A_0)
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
			switch (0)
			{
			default:
				for (;;)
				{
					long position = A_0.BaseStream.Position;
					A_0.Write(this.ᜀ);
					IEnumerator enumerator = this.ᜁ.GetEnumerator();
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return;
						case 1:
							try
							{
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
									{
										if (!enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										spr\u2279 spr_u = (spr\u2279)enumerator.Current;
										spr_u.ᜉ(A_0);
										num = 4;
										continue;
									}
									case 2:
										num = 3;
										continue;
									case 3:
										goto IL_0120;
									}
									IL_00FB:
									num = 0;
									continue;
									goto IL_00FB;
								}
								IL_0120:
								goto IL_0072;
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
											goto IL_0167;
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
											goto IL_0169;
										}
										break;
									}
								}
								IL_0167:
								IL_0169:;
							}
							goto IL_016A;
							IL_0072:
							num = 3;
							continue;
						case 2:
							goto IL_016A;
						case 3:
							if ((A_0.BaseStream.Position - position) % 2L != 0L)
							{
								if (true)
								{
								}
								num = 2;
								continue;
							}
							return;
						}
						break;
						IL_016A:
						A_0.Write(0);
						num = 0;
					}
				}
				break;
			}
			break;
		}
	}

	// Token: 0x040034B3 RID: 13491
	private new ushort ᜀ;

	// Token: 0x040034B4 RID: 13492
	private ArrayList ᜁ = new ArrayList();

	// Token: 0x040034B5 RID: 13493
	private ushort ᜂ;
}
