using System;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;

// Token: 0x020003E1 RID: 993
internal abstract class sprᣱ
{
	// Token: 0x0600189D RID: 6301
	public abstract void ᜀ();

	// Token: 0x0600189E RID: 6302
	public abstract bool ᜁ();

	// Token: 0x0600189F RID: 6303 RVA: 0x0013A734 File Offset: 0x00139734
	protected void ᜁ(byte[] A_0, int A_1)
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
		this.ᜁ = A_1;
		this.ᜀ = A_0;
		this.ᜂ = 0;
	}

	// Token: 0x060018A0 RID: 6304 RVA: 0x0013A784 File Offset: 0x00139784
	public virtual void ᜀ(int A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜂ += A_0;
				this.ᜁ -= A_0;
				num = 5;
				continue;
			case 1:
				goto IL_003D;
			case 3:
				num = 4;
				continue;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0056;
				}
				if (false)
				{
				}
				goto IL_003D;
			case 5:
				return;
			case 6:
				if (A_0 <= this.ᜁ)
				{
					goto IL_0056;
				}
				A_0 -= this.ᜁ;
				this.ᜁ();
				num = 1;
				continue;
			}
			if (A_0 > 0)
			{
				num = 3;
				continue;
			}
			break;
			IL_003D:
			if (true)
			{
			}
			num = 6;
			continue;
			IL_0056:
			num = 0;
		}
	}

	// Token: 0x060018A1 RID: 6305 RVA: 0x0013A868 File Offset: 0x00139868
	public virtual bool ᜀ(spr\u1A55 A_0, int A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				A_0.ᜁ(J_MESSAGE_CODE.JWRN_MUST_RESYNC, new object[] { A_0.ᝂ, A_1 });
				int num = 1;
				int num2 = 17;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						if (!A_0.ᝈ.ᜋ())
						{
							num2 = 2;
							continue;
						}
						goto IL_0249;
					case 1:
						goto IL_01E3;
					case 2:
						return false;
					case 3:
						goto IL_0145;
					case 4:
						goto IL_01F6;
					case 5:
						goto IL_0145;
					case 6:
						goto IL_0145;
					case 7:
						num2 = 9;
						continue;
					case 8:
						goto IL_0145;
					case 9:
						goto IL_0249;
					case 10:
						goto IL_0145;
					case 11:
						if (A_0.ᝂ == 208 + ((A_1 + 2) & 7))
						{
							num2 = 1;
							continue;
						}
						num2 = 12;
						continue;
					case 12:
						goto IL_02E4;
					case 13:
						goto IL_0308;
					case 14:
						if (A_0.ᝂ == 208 + ((A_1 - 2) & 7))
						{
							num2 = 13;
							continue;
						}
						num = 1;
						num2 = 3;
						continue;
					case 15:
						if (true)
						{
						}
						num2 = 11;
						continue;
					case 16:
						num2 = 23;
						continue;
					case 17:
						goto IL_0249;
					case 18:
						switch (num3)
						{
						case 1:
							goto IL_012C;
						case 2:
							num2 = 0;
							continue;
						case 3:
							return true;
						default:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02E4;
							default:
								if (false)
								{
								}
								num2 = 7;
								continue;
							}
							break;
						}
						break;
					case 19:
						if (A_0.ᝂ >= 208)
						{
							num2 = 16;
							continue;
						}
						goto IL_01F6;
					case 20:
						num2 = 14;
						continue;
					case 21:
						num = 2;
						num2 = 6;
						continue;
					case 22:
						if (A_0.ᝂ < 192)
						{
							num2 = 21;
							continue;
						}
						num2 = 19;
						continue;
					case 23:
						if (A_0.ᝂ > 215)
						{
							num2 = 4;
							continue;
						}
						num2 = 24;
						continue;
					case 24:
						if (A_0.ᝂ != 208 + ((A_1 + 1) & 7))
						{
							num2 = 15;
							continue;
						}
						goto IL_01E3;
					}
					break;
					IL_0145:
					A_0.ᜀ(4, J_MESSAGE_CODE.JTRC_RECOVERY_ACTION, new object[] { A_0.ᝂ, num });
					num3 = num;
					num2 = 18;
					continue;
					IL_01E3:
					num = 3;
					num2 = 8;
					continue;
					IL_01F6:
					num = 3;
					num2 = 5;
					continue;
					IL_0249:
					num2 = 22;
					continue;
					IL_02E4:
					if (A_0.ᝂ != 208 + ((A_1 - 1) & 7))
					{
						num2 = 20;
						continue;
					}
					IL_0308:
					num = 2;
					num2 = 10;
				}
			}
			IL_012C:
			A_0.ᝂ = 0;
			return true;
		}
	}

	// Token: 0x060018A2 RID: 6306 RVA: 0x0013AB94 File Offset: 0x00139B94
	public virtual void ᜂ()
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
	}

	// Token: 0x060018A3 RID: 6307 RVA: 0x0013ABD0 File Offset: 0x00139BD0
	public virtual bool ᜁ(out int A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0073;
			case 2:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0073;
				default:
					goto IL_00A1;
				}
				break;
			case 3:
				goto IL_0030;
			}
			if (!this.ᜃ())
			{
				num = 3;
				continue;
			}
			this.ᜁ--;
			A_0 = (int)this.ᜀ[this.ᜂ] << 8;
			this.ᜂ++;
			num = 0;
			continue;
			IL_0073:
			if (this.ᜃ())
			{
				goto IL_00AE;
			}
			num = 2;
		}
		IL_0030:
		A_0 = 0;
		return false;
		IL_00A1:
		if (false)
		{
		}
		return false;
		IL_00AE:
		this.ᜁ--;
		A_0 += (int)this.ᜀ[this.ᜂ];
		this.ᜂ++;
		return true;
	}

	// Token: 0x060018A4 RID: 6308 RVA: 0x0013ACBC File Offset: 0x00139CBC
	public virtual bool ᜀ(out int A_0)
	{
		if (!this.ᜃ())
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
			A_0 = 0;
			return false;
		}
		this.ᜁ--;
		A_0 = (int)this.ᜀ[this.ᜂ];
		this.ᜂ++;
		return true;
	}

	// Token: 0x060018A5 RID: 6309 RVA: 0x0013AD34 File Offset: 0x00139D34
	public virtual int ᜀ(byte[] A_0, int A_1)
	{
		int num;
		for (;;)
		{
			IL_0024:
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00AF:
				goto IL_00C5;
			default:
				if (false)
				{
				}
				num = A_1;
				if (true)
				{
				}
				num2 = 0;
				break;
			}
			for (;;)
			{
				IL_0002:
				int num3;
				switch (num2)
				{
				case 0:
					if (num > this.ᜁ)
					{
						num2 = 4;
						continue;
					}
					goto IL_00A2;
				case 1:
					goto IL_00A2;
				case 2:
					if (num3 >= num)
					{
						num2 = 3;
						continue;
					}
					A_0[num3] = this.ᜀ[this.ᜂ];
					this.ᜂ++;
					this.ᜁ--;
					num3++;
					num2 = 5;
					continue;
				case 3:
					return num;
				case 4:
					num = this.ᜁ;
					num2 = 1;
					continue;
				case 5:
					goto IL_00A0;
				case 6:
					goto IL_00AF;
				}
				goto IL_0024;
				IL_00A2:
				num3 = 0;
				num2 = 6;
			}
			IL_00A0:
			IL_00C5:
			num2 = 2;
			goto IL_0002;
		}
		return num;
	}

	// Token: 0x060018A6 RID: 6310 RVA: 0x0013AE30 File Offset: 0x00139E30
	public virtual bool ᜃ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_007A;
			case 2:
				if (!this.ᜁ())
				{
					num = 0;
					continue;
				}
				return true;
			case 3:
				if (true)
				{
				}
				num = 2;
				continue;
			}
			if (this.ᜁ != 0)
			{
				return true;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return false;
			}
			if (false)
			{
			}
			num = 3;
		}
		return false;
		IL_007A:
		return false;
	}

	// Token: 0x040017D1 RID: 6097
	private byte[] ᜀ;

	// Token: 0x040017D2 RID: 6098
	private int ᜁ;

	// Token: 0x040017D3 RID: 6099
	private int ᜂ;
}
