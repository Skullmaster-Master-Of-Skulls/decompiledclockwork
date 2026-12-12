using System;
using System.Collections;
using System.IO;

// Token: 0x02000400 RID: 1024
internal abstract class sprᝇ : sprᲾ
{
	// Token: 0x060019FC RID: 6652 RVA: 0x0014D274 File Offset: 0x0014C274
	public long ᜃ()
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
		return this.ᜃ;
	}

	// Token: 0x060019FD RID: 6653 RVA: 0x0014D2B8 File Offset: 0x0014C2B8
	public void ᜁ(long A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x060019FE RID: 6654
	protected abstract object ᜂ(BinaryReader A_0);

	// Token: 0x060019FF RID: 6655
	protected abstract object ᜁ(BinaryReader A_0);

	// Token: 0x06001A00 RID: 6656
	protected abstract void ᜀ(BinaryWriter A_0, object A_1);

	// Token: 0x06001A01 RID: 6657
	protected abstract void ᜁ(BinaryWriter A_0, object A_1);

	// Token: 0x06001A02 RID: 6658 RVA: 0x0014D2FC File Offset: 0x0014C2FC
	public sprᝇ(long A_0)
	{
		this.ᜁ = A_0;
	}

	// Token: 0x06001A03 RID: 6659 RVA: 0x0014D32C File Offset: 0x0014C32C
	public sprᝇ()
	{
	}

	// Token: 0x06001A04 RID: 6660 RVA: 0x0014D358 File Offset: 0x0014C358
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			long num = (this.ᜁ - 4L) / (4L + this.ᜃ());
			long num2 = 0L;
			int num3 = 9;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_00E6;
				case 1:
					goto IL_0105;
				case 2:
					return;
				case 3:
					if (num2 >= num + 1L)
					{
						if (true)
						{
						}
						num3 = 4;
						continue;
					}
					this.ᜀ.Add(this.ᜂ(A_0));
					num2 += 1L;
					num3 = 1;
					continue;
				case 4:
					num3 = 8;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F8;
					default:
					{
						if (false)
						{
						}
						long num4 = 0L;
						num3 = 6;
						continue;
					}
					}
					break;
				case 6:
					goto IL_00E6;
				case 7:
				{
					long num4;
					if (num4 >= num)
					{
						goto IL_00F8;
					}
					this.ᜂ.Add(this.ᜁ(A_0));
					num4 += 1L;
					num3 = 0;
					continue;
				}
				case 8:
					if (this.ᜃ() > 0L)
					{
						num3 = 5;
						continue;
					}
					return;
				case 9:
					goto IL_0105;
				}
				break;
				IL_00E6:
				num3 = 7;
				continue;
				IL_00F8:
				num3 = 2;
				continue;
				IL_0105:
				num3 = 3;
			}
		}
	}

	// Token: 0x06001A05 RID: 6661 RVA: 0x0014D4A4 File Offset: 0x0014C4A4
	protected override void ᜀ(BinaryWriter A_0)
	{
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = this.ᜀ.GetEnumerator();
			try
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0175;
					case 1:
						num = 0;
						continue;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 1;
							continue;
						}
						object obj = enumerator.Current;
						this.ᜀ(A_0, obj);
						num = 4;
						continue;
					}
					}
					IL_0136:
					num = 2;
					continue;
					goto IL_0136;
				}
				IL_0175:
				goto IL_00FC;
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
							goto IL_01C1;
						case 1:
							if (disposable != null)
							{
								num = 2;
								continue;
							}
							goto IL_01C3;
						case 2:
							if (true)
							{
							}
							disposable.Dispose();
							num = 0;
							continue;
						}
						break;
					}
				}
				IL_01C1:
				IL_01C3:;
			}
			return;
			for (;;)
			{
				IL_00FC:
				IEnumerator enumerator2 = this.ᜂ.GetEnumerator();
				try
				{
					int num = 0;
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
							switch (num)
							{
							case 1:
								goto IL_00AE;
							case 3:
								goto IL_0076;
							case 4:
								num = 1;
								continue;
							}
							IL_006D:
							num = 3;
							continue;
							goto IL_006D;
						}
						IL_0076:
						if (!enumerator2.MoveNext())
						{
							num = 4;
						}
						else
						{
							object obj2 = enumerator2.Current;
							this.ᜁ(A_0, obj2);
							num = 2;
						}
					}
					IL_00AE:
					break;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable2 = enumerator2 as IDisposable;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								disposable2.Dispose();
								num = 1;
								continue;
							case 1:
								goto IL_00F9;
							case 2:
								if (disposable2 != null)
								{
									num = 0;
									continue;
								}
								goto IL_00FB;
							}
							break;
						}
					}
					IL_00F9:
					IL_00FB:;
				}
			}
			return;
		}
		}
	}

	// Token: 0x06001A06 RID: 6662 RVA: 0x0014D694 File Offset: 0x0014C694
	public virtual void ᜀ(string A_0)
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
	}

	// Token: 0x04001897 RID: 6295
	protected new ArrayList ᜀ = new ArrayList();

	// Token: 0x04001898 RID: 6296
	protected long ᜁ;

	// Token: 0x04001899 RID: 6297
	protected ArrayList ᜂ = new ArrayList();

	// Token: 0x0400189A RID: 6298
	private long ᜃ;
}
