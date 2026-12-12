using System;

// Token: 0x02000829 RID: 2089
internal class spr\u1D37
{
	// Token: 0x06003FD3 RID: 16339 RVA: 0x003332F8 File Offset: 0x003322F8
	public spr\u1D37(byte[] A_0)
	{
		this.ᜀ = A_0;
		this.ᜁ();
	}

	// Token: 0x06003FD4 RID: 16340 RVA: 0x00333318 File Offset: 0x00332318
	public int ᜅ()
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

	// Token: 0x06003FD5 RID: 16341 RVA: 0x0033335C File Offset: 0x0033235C
	public void ᜀ(int A_0)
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
		this.ᜄ();
		this.ᜁ();
		this.ᜂ = A_0;
	}

	// Token: 0x06003FD6 RID: 16342 RVA: 0x003333AC File Offset: 0x003323AC
	private bool ᜂ()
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
		return this.ᜁ == 1;
	}

	// Token: 0x06003FD7 RID: 16343 RVA: 0x003333F0 File Offset: 0x003323F0
	public void ᜀ(string A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0119;
						default:
							if (false)
							{
							}
							goto IL_00BB;
						}
						break;
					case 1:
						if (true)
						{
						}
						goto IL_0066;
					case 2:
					{
						char c;
						switch (c)
						{
						case '0':
							this.ᜆ();
							num2 = 5;
							continue;
						case '1':
							this.ᜃ();
							this.ᜆ();
							num2 = 4;
							continue;
						default:
							num2 = 8;
							continue;
						}
						break;
					}
					case 3:
						goto IL_00BB;
					case 4:
						goto IL_0119;
					case 5:
						goto IL_0066;
					case 6:
					{
						if (num >= A_0.Length)
						{
							num2 = 7;
							continue;
						}
						char c2 = A_0[num];
						char c = c2;
						num2 = 2;
						continue;
					}
					case 7:
						return;
					case 8:
						num2 = 1;
						continue;
					}
					break;
					IL_0066:
					num++;
					num2 = 3;
					continue;
					IL_00BB:
					num2 = 6;
					continue;
					IL_0119:
					goto IL_0066;
				}
			}
			return;
		}
	}

	// Token: 0x06003FD8 RID: 16344 RVA: 0x0033351C File Offset: 0x0033251C
	public void ᜃ()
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
		this.ᜃ += (int)((byte)this.ᜁ);
	}

	// Token: 0x06003FD9 RID: 16345 RVA: 0x0033356C File Offset: 0x0033256C
	public void ᜆ()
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
			if (!this.ᜂ())
			{
				this.ᜁ >>= 1;
				return;
			}
			break;
		}
		this.ᜀ();
		this.ᜀ(this.ᜅ() + 1);
	}

	// Token: 0x06003FDA RID: 16346 RVA: 0x003335D4 File Offset: 0x003325D4
	public void ᜄ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_005D;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005D;
				default:
					if (false)
					{
					}
					if (this.ᜂ < this.ᜀ.Length)
					{
						num = 3;
						continue;
					}
					return;
				}
				break;
			case 3:
				this.ᜀ();
				num = 4;
				continue;
			case 4:
				return;
			}
			if (this.ᜁ != 128)
			{
				if (true)
				{
				}
				num = 1;
				continue;
			}
			break;
			IL_005D:
			num = 2;
		}
	}

	// Token: 0x06003FDB RID: 16347 RVA: 0x00333680 File Offset: 0x00332680
	private void ᜁ()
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
		this.ᜁ = 128;
		this.ᜃ = 0;
	}

	// Token: 0x06003FDC RID: 16348 RVA: 0x003336D0 File Offset: 0x003326D0
	private void ᜀ()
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
		this.ᜀ[this.ᜅ()] = (byte)this.ᜃ;
	}

	// Token: 0x04002DA2 RID: 11682
	private readonly byte[] ᜀ;

	// Token: 0x04002DA3 RID: 11683
	private int ᜁ;

	// Token: 0x04002DA4 RID: 11684
	private int ᜂ;

	// Token: 0x04002DA5 RID: 11685
	private int ᜃ;
}
