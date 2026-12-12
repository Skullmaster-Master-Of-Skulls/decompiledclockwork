using System;
using System.Collections;
using System.IO;

// Token: 0x0200051E RID: 1310
internal abstract class spr\u21FC : sprᲾ
{
	// Token: 0x0600239A RID: 9114 RVA: 0x001BA5BC File Offset: 0x001B95BC
	internal ArrayList ᜃ()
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

	// Token: 0x0600239B RID: 9115 RVA: 0x001BA600 File Offset: 0x001B9600
	internal spr\u221C ᜄ()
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

	// Token: 0x0600239C RID: 9116 RVA: 0x001BA644 File Offset: 0x001B9644
	internal void ᜀ(spr\u221C A_0)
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

	// Token: 0x0600239D RID: 9117 RVA: 0x001BA688 File Offset: 0x001B9688
	internal spr\u21FC()
	{
		this.ᜁ = new spr\u221C();
		this.ᜀ = new ArrayList();
	}

	// Token: 0x0600239E RID: 9118 RVA: 0x001BA6B4 File Offset: 0x001B96B4
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			for (;;)
			{
				this.ᜁ(A_0);
				this.ᜄ().ᜉ(A_0);
				long num = A_0.BaseStream.Position + this.ᜄ().ᜁ();
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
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
							if (A_0.BaseStream.Position >= num)
							{
								num2 = 1;
								continue;
							}
							sprᲾ sprᲾ = this.ᜁ();
							sprᲾ.ᜉ(A_0);
							this.ᜃ().Add(sprᲾ);
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						}
						break;
					case 1:
						return;
					case 2:
						goto IL_004D;
					case 3:
						goto IL_004D;
					}
					break;
					IL_004D:
					num2 = 0;
				}
			}
		}
	}

	// Token: 0x0600239F RID: 9119 RVA: 0x001BA788 File Offset: 0x001B9788
	protected override void ᜀ(BinaryWriter A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0034;
		}
		if (false)
		{
		}
		switch (0)
		{
		default:
		{
			IL_0034:
			this.ᜀ(this.ᜀ());
			long position = A_0.BaseStream.Position;
			this.ᜄ().ᜉ(A_0);
			IEnumerator enumerator = this.ᜃ().GetEnumerator();
			try
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 4;
						continue;
					case 1:
						goto IL_00B4;
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						sprᲾ sprᲾ = (sprᲾ)enumerator.Current;
						sprᲾ.ᜉ(A_0);
						num = 1;
						continue;
					}
					case 4:
						goto IL_00D9;
					}
					goto IL_008C;
					IL_00B4:
					num = 3;
					continue;
					IL_008C:
					if (true)
					{
					}
					goto IL_00B4;
				}
				IL_00D9:;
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
							disposable.Dispose();
							num = 1;
							continue;
						case 1:
							goto IL_0120;
						case 2:
							if (disposable != null)
							{
								num = 0;
								continue;
							}
							goto IL_0122;
						}
						break;
					}
				}
				IL_0120:
				IL_0122:;
			}
			long position2 = A_0.BaseStream.Position;
			A_0.BaseStream.Position = position;
			this.ᜄ().ᜀ(position2 - position - 8L);
			this.ᜄ().ᜉ(A_0);
			A_0.BaseStream.Position = position2;
			return;
		}
		}
	}

	// Token: 0x060023A0 RID: 9120
	protected abstract void ᜁ(BinaryReader A_0);

	// Token: 0x060023A1 RID: 9121
	protected abstract spr\u221C ᜀ();

	// Token: 0x060023A2 RID: 9122
	protected abstract sprᲾ ᜁ();

	// Token: 0x04001DF5 RID: 7669
	private new ArrayList ᜀ;

	// Token: 0x04001DF6 RID: 7670
	private spr\u221C ᜁ;
}
