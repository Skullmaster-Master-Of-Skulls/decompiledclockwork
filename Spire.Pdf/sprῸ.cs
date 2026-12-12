using System;
using System.Collections;
using System.Threading;

// Token: 0x0200052D RID: 1325
internal class sprῸ : sprᾒ, spr\u1BF7
{
	// Token: 0x060023FB RID: 9211 RVA: 0x001BF888 File Offset: 0x001BE888
	public sprῸ(spr\u24B9 A_0)
	{
		this.ᜂ = new spr\u205D();
		this.ᜁ = A_0;
	}

	// Token: 0x060023FC RID: 9212 RVA: 0x001BF8B8 File Offset: 0x001BE8B8
	public spr\u205D ᜂ()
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

	// Token: 0x060023FD RID: 9213 RVA: 0x001BF8FC File Offset: 0x001BE8FC
	public sprᲫ ᜀ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_004B:
			num = 2;
			break;
		default:
			if (false)
			{
			}
			num = 0;
			break;
		}
		for (;;)
		{
			if (true)
			{
			}
			object obj;
			switch (num)
			{
			case 1:
				try
				{
					num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							this.ᜃ = sprᦻ.ᜀ();
							num = 2;
							continue;
						case 2:
							goto IL_009C;
						case 3:
							goto IL_00A4;
						}
						if (this.ᜃ == null)
						{
							num = 1;
							continue;
						}
						IL_009C:
						num = 3;
					}
					IL_00A4:
					goto IL_00D1;
				}
				finally
				{
					Monitor.Exit(obj);
				}
				goto IL_00AD;
			case 2:
				goto IL_00AD;
			}
			break;
			IL_00AD:
			Monitor.Enter(obj = this.ᜄ);
			num = 1;
		}
		if (this.ᜃ == null)
		{
			goto IL_004B;
		}
		IL_00D1:
		return this.ᜃ;
	}

	// Token: 0x060023FE RID: 9214 RVA: 0x001BF9F0 File Offset: 0x001BE9F0
	public void ᜀ(sprᲫ A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x060023FF RID: 9215 RVA: 0x001BFA34 File Offset: 0x001BEA34
	public sprᥲ ᜀ(char A_0)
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
		string text = this.ᜂ().ᜀ((int)A_0);
		return new spr\u17B4(text);
	}

	// Token: 0x06002400 RID: 9216 RVA: 0x001BFA84 File Offset: 0x001BEA84
	public sprᥲ ᜀ(sprṙ A_0, char A_1)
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
		throw new NotSupportedException();
	}

	// Token: 0x06002401 RID: 9217 RVA: 0x001BFAC4 File Offset: 0x001BEAC4
	public void ᜀ(ushort A_0, char A_1)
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
		throw new NotSupportedException();
	}

	// Token: 0x06002402 RID: 9218 RVA: 0x001BFB04 File Offset: 0x001BEB04
	public char ᜀ(sprᥲ A_0)
	{
		if (A_0 is spr\u17B4)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				break;
			}
			return (char)this.ᜀ().ᜁ(((spr\u17B4)A_0).ᜂ());
		}
		return '\0';
	}

	// Token: 0x06002403 RID: 9219 RVA: 0x001BFB64 File Offset: 0x001BEB64
	public sprᥲ ᜁ(char A_0)
	{
		for (;;)
		{
			IL_0000:
			switch (0)
			{
			default:
				for (;;)
				{
					string[] array = this.ᜀ().ᜀ((int)A_0);
					string[] array2 = array;
					int num = 0;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							string text;
							if ((int)this.ᜁ()[text] != 0)
							{
								num2 = 8;
								continue;
							}
							goto IL_011C;
						}
						case 1:
						{
							if (true)
							{
							}
							string text;
							if (this.ᜁ().ContainsKey(text))
							{
								num2 = 4;
								continue;
							}
							goto IL_011C;
						}
						case 2:
						{
							sprᥲ sprᥲ;
							return sprᥲ;
						}
						case 3:
							goto IL_0058;
						case 4:
							num2 = 0;
							continue;
						case 5:
							if (num < array2.Length)
							{
								string text = array2[num];
								num2 = 1;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
								if (false)
								{
								}
								num2 = 7;
								continue;
							}
							break;
						case 6:
							goto IL_0058;
						case 7:
							goto IL_009A;
						case 8:
						{
							string text;
							sprᥲ sprᥲ = new spr\u17B4(text);
							num2 = 2;
							continue;
						}
						}
						break;
						IL_0058:
						num2 = 5;
						continue;
						IL_011C:
						num++;
						num2 = 6;
					}
				}
				break;
			}
		}
		IL_009A:
		return spr\u17B4.ᜁ;
	}

	// Token: 0x06002404 RID: 9220 RVA: 0x001BFCA8 File Offset: 0x001BECA8
	public Hashtable ᜁ()
	{
		int num = 5;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				num = 3;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0088;
				default:
					if (false)
					{
					}
					this.ᜀ.Add(this.ᜂ().ᜀ(num2), num2);
					num = 7;
					continue;
				}
				break;
			case 2:
				this.ᜀ = new Hashtable();
				num2 = 0;
				num = 8;
				continue;
			case 3:
				if (!this.ᜀ.ContainsKey(this.ᜂ().ᜀ(num2)))
				{
					goto IL_0088;
				}
				goto IL_0051;
			case 4:
				if (this.ᜂ().ᜀ(num2) != null)
				{
					num = 0;
					continue;
				}
				goto IL_0051;
			case 6:
				goto IL_00E9;
			case 7:
				goto IL_0051;
			case 8:
				goto IL_00CB;
			case 9:
				if (num2 >= 256)
				{
					num = 6;
					continue;
				}
				num = 4;
				continue;
			case 10:
				goto IL_00CB;
			}
			if (this.ᜀ == null)
			{
				num = 2;
				continue;
			}
			break;
			IL_0051:
			num2++;
			if (true)
			{
			}
			num = 10;
			continue;
			IL_0088:
			num = 1;
			continue;
			IL_00CB:
			num = 9;
		}
		IL_00E9:
		return this.ᜀ;
	}

	// Token: 0x04001E2F RID: 7727
	private Hashtable ᜀ;

	// Token: 0x04001E30 RID: 7728
	private spr\u24B9 ᜁ;

	// Token: 0x04001E31 RID: 7729
	private spr\u205D ᜂ;

	// Token: 0x04001E32 RID: 7730
	private sprᲫ ᜃ;

	// Token: 0x04001E33 RID: 7731
	private object ᜄ = new object();
}
