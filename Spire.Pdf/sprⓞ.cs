using System;

// Token: 0x020007C1 RID: 1985
internal class spr\u24DE
{
	// Token: 0x06003D01 RID: 15617 RVA: 0x0031F160 File Offset: 0x0031E160
	internal spr\u24DE(byte[] A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06003D02 RID: 15618 RVA: 0x0031F184 File Offset: 0x0031E184
	internal short ᜁ()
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
		return (short)(this.ᜀ[this.ᜂ++] & byte.MaxValue);
	}

	// Token: 0x06003D03 RID: 15619 RVA: 0x0031F1E0 File Offset: 0x0031E1E0
	internal void ᜀ(short[] A_0)
	{
		for (;;)
		{
			for (;;)
			{
				int num = 0;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00CC;
					case 1:
						return;
					case 2:
						if (num >= A_0.Length)
						{
							num2 = 1;
							continue;
						}
						num2 = 6;
						continue;
					case 3:
						goto IL_00CC;
					case 4:
						A_0[num] = (short)(this.ᜀ[this.ᜂ++] & byte.MaxValue);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					case 5:
						goto IL_0033;
					case 6:
						if (this.ᜂ < this.ᜀ.Length)
						{
							num2 = 4;
							continue;
						}
						goto IL_0033;
					}
					break;
					IL_0033:
					num++;
					if (true)
					{
					}
					num2 = 0;
					continue;
					IL_00CC:
					num2 = 2;
				}
			}
		}
	}

	// Token: 0x06003D04 RID: 15620 RVA: 0x0031F2D8 File Offset: 0x0031E2D8
	internal int ᜂ()
	{
		int num3;
		for (;;)
		{
			short num = this.ᜁ();
			short num2 = (short)(1 << this.ᜁ);
			num3 = (num & num2) >> this.ᜁ;
			this.ᜁ--;
			int num4 = 3;
			for (;;)
			{
				IL_0002:
				switch (num4)
				{
				case 0:
					return num3;
				case 1:
					return num3;
				case 2:
					if (true)
					{
					}
					this.ᜁ = 7;
					num4 = 0;
					continue;
				case 3:
					while (this.ᜁ == -1)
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
							num4 = 2;
							goto IL_0002;
						}
					}
					this.ᜀ(-1);
					num4 = 1;
					continue;
				}
				break;
			}
		}
		return num3;
	}

	// Token: 0x06003D05 RID: 15621 RVA: 0x0031F3A4 File Offset: 0x0031E3A4
	internal int ᜁ(int A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0040:
			goto IL_004C;
		default:
			if (false)
			{
			}
			goto IL_0034;
		}
		int num;
		int num2;
		int num3;
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				return num2;
			case 1:
				goto IL_0081;
			case 2:
				if (num3 >= A_0)
				{
					num = 0;
					continue;
				}
				num2 = (num2 << 1) | this.ᜂ();
				num3++;
				if (true)
				{
				}
				num = 1;
				continue;
			case 3:
				goto IL_0040;
			}
			goto IL_0034;
		}
		return num2;
		IL_0081:
		goto IL_004C;
		IL_0034:
		num2 = 0;
		num3 = 0;
		num = 3;
		goto IL_001E;
		IL_004C:
		num = 2;
		goto IL_001E;
	}

	// Token: 0x06003D06 RID: 15622 RVA: 0x0031F438 File Offset: 0x0031E438
	internal void ᜀ(int A_0)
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
		this.ᜂ += A_0;
	}

	// Token: 0x06003D07 RID: 15623 RVA: 0x0031F484 File Offset: 0x0031E484
	internal void ᜀ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 2:
				this.ᜁ(this.ᜁ + 1);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002D;
				}
				if (false)
				{
				}
				num = 0;
				continue;
			}
			goto IL_001C;
			IL_002D:
			num = 2;
			continue;
			IL_001C:
			if (true)
			{
			}
			if (this.ᜁ != 7)
			{
				goto IL_002D;
			}
			break;
		}
	}

	// Token: 0x06003D08 RID: 15624 RVA: 0x0031F508 File Offset: 0x0031E508
	internal bool ᜃ()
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
		return this.ᜂ == this.ᜀ.Length;
	}

	// Token: 0x04002BF4 RID: 11252
	private byte[] ᜀ;

	// Token: 0x04002BF5 RID: 11253
	private int ᜁ = 7;

	// Token: 0x04002BF6 RID: 11254
	internal int ᜂ;
}
