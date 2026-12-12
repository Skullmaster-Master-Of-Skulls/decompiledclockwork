using System;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.encoder;

// Token: 0x02000644 RID: 1604
internal class spr\u2166
{
	// Token: 0x06002E29 RID: 11817 RVA: 0x00247FCC File Offset: 0x00246FCC
	internal virtual void ᜀ(bool A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06002E2A RID: 11818 RVA: 0x00248010 File Offset: 0x00247010
	internal spr\u2166(ByteOutputBuffer A_0)
	{
		this.ᜃ = A_0;
	}

	// Token: 0x06002E2B RID: 11819 RVA: 0x00248034 File Offset: 0x00247034
	internal void ᜀ(int[] A_0, int A_1)
	{
		int num;
		int num2;
		for (;;)
		{
			num = this.ᜄ;
			num2 = this.ᜅ;
			int num3 = 0;
			int num4 = 9;
			for (;;)
			{
				switch (num4)
				{
				case 0:
					goto IL_005D;
				case 1:
					if (true)
					{
					}
					if (num != 255)
					{
						num4 = 12;
						continue;
					}
					this.ᜂ = true;
					num2 = 6;
					num4 = 0;
					continue;
				case 2:
					if (num3 >= A_1)
					{
						num4 = 13;
						continue;
					}
					num |= (A_0[num3] & 1) << num2--;
					num4 = 4;
					continue;
				case 3:
					this.ᜃ.write(255);
					this.ᜆ++;
					this.ᜂ = false;
					num4 = 6;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005D;
					default:
						if (false)
						{
						}
						if (num2 < 0)
						{
							num4 = 5;
							continue;
						}
						goto IL_00C7;
					}
					break;
				case 5:
					num4 = 1;
					continue;
				case 6:
					goto IL_0069;
				case 7:
					goto IL_013D;
				case 8:
					goto IL_00C7;
				case 9:
					goto IL_013D;
				case 10:
					if (this.ᜂ)
					{
						num4 = 3;
						continue;
					}
					goto IL_0069;
				case 11:
					goto IL_005D;
				case 12:
					num4 = 10;
					continue;
				case 13:
					goto IL_0157;
				}
				break;
				IL_005D:
				num = 0;
				num4 = 8;
				continue;
				IL_0069:
				this.ᜃ.write(num);
				this.ᜆ++;
				num2 = 7;
				num4 = 11;
				continue;
				IL_00C7:
				num3++;
				num4 = 7;
				continue;
				IL_013D:
				num4 = 2;
			}
		}
		IL_0157:
		this.ᜄ = num;
		this.ᜅ = num2;
	}

	// Token: 0x06002E2C RID: 11820 RVA: 0x00248200 File Offset: 0x00247200
	internal void ᜀ(int A_0)
	{
		for (;;)
		{
			IL_004C:
			this.ᜄ |= (A_0 & 1) << this.ᜅ--;
			int num = 7;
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
					case 0:
						goto IL_014D;
					case 1:
						goto IL_0104;
					case 2:
						num = 5;
						continue;
					case 3:
						if (this.ᜄ != 255)
						{
							num = 2;
							continue;
						}
						this.ᜂ = true;
						this.ᜅ = 6;
						num = 1;
						continue;
					case 4:
						return;
					case 5:
						if (this.ᜂ)
						{
							if (true)
							{
							}
							num = 6;
							continue;
						}
						goto IL_014D;
					case 6:
						this.ᜃ.write(255);
						this.ᜆ++;
						this.ᜂ = false;
						num = 0;
						continue;
					case 7:
						if (this.ᜅ < 0)
						{
							num = 9;
							continue;
						}
						return;
					case 8:
						goto IL_0104;
					case 9:
						goto IL_00DF;
					}
					goto IL_004C;
					IL_0104:
					this.ᜄ = 0;
					num = 4;
					continue;
					IL_014D:
					this.ᜃ.write(this.ᜄ);
					this.ᜆ++;
					this.ᜅ = 7;
					num = 8;
					continue;
				}
				IL_00DF:
				num = 3;
			}
		}
	}

	// Token: 0x06002E2D RID: 11821 RVA: 0x00248390 File Offset: 0x00247390
	internal virtual void ᜃ()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				if (this.ᜅ != 7)
				{
					num = 6;
					continue;
				}
				return;
			case 2:
				goto IL_00AB;
			case 4:
				goto IL_00CF;
			case 5:
				if (!this.ᜁ)
				{
					return;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BB;
				default:
					if (false)
					{
					}
					num = 2;
					continue;
				}
				break;
			case 6:
				this.ᜄ |= spr\u238D.ᜀ(42, 6 - this.ᜅ);
				this.ᜃ.write(this.ᜄ);
				this.ᜆ++;
				this.ᜅ = 7;
				this.ᜄ = 0;
				if (true)
				{
				}
				num = 0;
				continue;
			case 7:
				goto IL_00BB;
			case 8:
				num = 7;
				continue;
			}
			if (this.ᜂ)
			{
				num = 8;
				continue;
			}
			num = 1;
			continue;
			IL_00BB:
			if (this.ᜅ != 6)
			{
				num = 4;
			}
			else
			{
				num = 5;
			}
		}
		IL_00AB:
		this.ᜃ.write(255);
		this.ᜆ++;
		this.ᜃ.write(42);
		this.ᜆ++;
		this.ᜅ = 7;
		this.ᜄ = 0;
		this.ᜂ = false;
		return;
		IL_00CF:
		this.ᜃ.write(255);
		this.ᜆ++;
		this.ᜂ = false;
		this.ᜄ |= spr\u238D.ᜀ(42, 6 - this.ᜅ);
		this.ᜃ.write(this.ᜄ);
		this.ᜆ++;
		this.ᜅ = 7;
		this.ᜄ = 0;
	}

	// Token: 0x06002E2E RID: 11822 RVA: 0x00248590 File Offset: 0x00247590
	public virtual int ᜂ()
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
		this.ᜃ();
		int num = this.ᜆ;
		this.ᜀ();
		return num;
	}

	// Token: 0x06002E2F RID: 11823 RVA: 0x002485E0 File Offset: 0x002475E0
	internal virtual void ᜀ()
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
		this.ᜂ = false;
		this.ᜅ = 7;
		this.ᜄ = 0;
		this.ᜆ = 0;
	}

	// Token: 0x06002E30 RID: 11824 RVA: 0x00248638 File Offset: 0x00247638
	internal virtual int ᜁ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006D;
			case 2:
				goto IL_0050;
			}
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
				if (!this.ᜂ)
				{
					num = 0;
					continue;
				}
				break;
			}
			num = 2;
		}
		IL_0050:
		return this.ᜆ + 2;
		IL_006D:
		return this.ᜆ + ((this.ᜅ == 7) ? 0 : 1);
	}

	// Token: 0x0400249E RID: 9374
	internal const int ᜀ = 42;

	// Token: 0x0400249F RID: 9375
	private bool ᜁ;

	// Token: 0x040024A0 RID: 9376
	internal bool ᜂ;

	// Token: 0x040024A1 RID: 9377
	internal ByteOutputBuffer ᜃ;

	// Token: 0x040024A2 RID: 9378
	internal int ᜄ;

	// Token: 0x040024A3 RID: 9379
	internal int ᜅ = 7;

	// Token: 0x040024A4 RID: 9380
	internal int ᜆ;
}
