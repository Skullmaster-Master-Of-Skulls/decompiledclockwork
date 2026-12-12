using System;
using System.Collections;

// Token: 0x0200085D RID: 2141
internal class spr\u215E
{
	// Token: 0x060041ED RID: 16877 RVA: 0x00350C2C File Offset: 0x0034FC2C
	public spr\u215E(sprᠩ A_0)
	{
		this.ᜀ = new spr\u2475();
		this.ᜁ = new spr\u1D63();
		this.ᜂ = A_0;
		A_0.ᜀ(1000);
	}

	// Token: 0x060041EE RID: 16878 RVA: 0x00350C68 File Offset: 0x0034FC68
	public sprᠩ ᜀ()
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

	// Token: 0x060041EF RID: 16879 RVA: 0x00350CAC File Offset: 0x0034FCAC
	public void ᜂ(double A_0, double A_1)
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
		this.ᜀ().ᜂ(A_0);
		this.ᜀ().ᜁ(A_1);
	}

	// Token: 0x060041F0 RID: 16880 RVA: 0x00350D00 File Offset: 0x0034FD00
	public void ᜃ(double A_0, double A_1)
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
		this.ᜀ().ᜀ(A_0);
		this.ᜀ().ᜃ(A_1);
	}

	// Token: 0x060041F1 RID: 16881 RVA: 0x00350D54 File Offset: 0x0034FD54
	public void ᜂ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_002E;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002E;
				default:
					goto IL_006C;
				}
				break;
			}
			if (this.ᜀ != null)
			{
				num = 0;
				continue;
			}
			goto IL_007C;
			IL_002E:
			this.ᜀ().ᜆ().ᜀ(this.ᜀ);
			num = 1;
		}
		IL_006C:
		if (true)
		{
		}
		if (false)
		{
		}
		IL_007C:
		this.ᜀ = null;
	}

	// Token: 0x060041F2 RID: 16882 RVA: 0x00350DE4 File Offset: 0x0034FDE4
	public void ᜀ(double[][] A_0, double[][] A_1)
	{
		switch (0)
		{
		default:
		{
			for (;;)
			{
				int num = 0;
				int num2 = 20;
				for (;;)
				{
					int num4;
					int num5;
					switch (num2)
					{
					case 0:
						goto IL_01BB;
					case 1:
						goto IL_01FC;
					case 2:
					{
						int num3 = 0;
						num2 = 18;
						continue;
					}
					case 3:
						goto IL_01FC;
					case 4:
					{
						int num3;
						if (num4 >= A_1[num3].Length)
						{
							num2 = 7;
							continue;
						}
						num2 = 15;
						continue;
					}
					case 5:
					{
						int num3;
						if (num3 >= A_1.Length)
						{
							num2 = 10;
							continue;
						}
						num4 = 0;
						num2 = 11;
						continue;
					}
					case 6:
						goto IL_0198;
					case 7:
					{
						if (true)
						{
						}
						int num3;
						num3++;
						num2 = 17;
						continue;
					}
					case 8:
						if (num >= A_0.Length)
						{
							num2 = 2;
							continue;
						}
						num5 = 0;
						num2 = 1;
						continue;
					case 9:
						if (num5 % 2 == 0)
						{
							num2 = 21;
							continue;
						}
						goto IL_01BB;
					case 10:
						goto IL_0193;
					case 11:
						goto IL_00DD;
					case 12:
					{
						int num3;
						A_1[num3][num4] = A_1[num3][num4] + this.ᜀ().ᜈ();
						goto IL_0095;
					}
					case 13:
						goto IL_01E7;
					case 14:
						if (num5 >= A_0[num].Length)
						{
							num2 = 16;
							continue;
						}
						num2 = 9;
						continue;
					case 15:
						if (num4 % 2 == 0)
						{
							num2 = 12;
							continue;
						}
						goto IL_01E7;
					case 16:
						num++;
						num2 = 6;
						continue;
					case 17:
						goto IL_0172;
					case 18:
						goto IL_0172;
					case 19:
						goto IL_00DD;
					case 20:
						goto IL_0198;
					case 21:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0095;
						default:
							if (false)
							{
							}
							A_0[num][num5] = A_0[num][num5] + this.ᜀ().ᜇ();
							num2 = 0;
							continue;
						}
						break;
					}
					break;
					IL_0095:
					num2 = 13;
					continue;
					IL_00DD:
					num2 = 4;
					continue;
					IL_0172:
					num2 = 5;
					continue;
					IL_0198:
					num2 = 8;
					continue;
					IL_01BB:
					num5++;
					num2 = 3;
					continue;
					IL_01E7:
					num4++;
					num2 = 19;
					continue;
					IL_01FC:
					num2 = 14;
				}
			}
			IL_0193:
			spr\u225A spr_u225A = new spr\u225A(A_0, A_1);
			this.ᜀ.ᜀ(spr_u225A);
			return;
		}
		}
	}

	// Token: 0x060041F3 RID: 16883 RVA: 0x00351060 File Offset: 0x00350060
	public void ᜀ(double A_0, double A_1)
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
		this.ᜀ.ᜀ(new spr\u2098(A_0 + this.ᜀ().ᜇ(), A_1));
	}

	// Token: 0x060041F4 RID: 16884 RVA: 0x003510BC File Offset: 0x003500BC
	public void ᜁ(double A_0, double A_1)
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
		this.ᜀ.ᜀ(new sprᜄ(A_0 + this.ᜀ().ᜈ(), A_1));
	}

	// Token: 0x060041F5 RID: 16885 RVA: 0x00351118 File Offset: 0x00350118
	public void ᜁ()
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
		this.ᜀ().ᜆ().ᜀ(this.ᜀ);
		this.ᜀ = new spr\u2475();
	}

	// Token: 0x060041F6 RID: 16886 RVA: 0x00351174 File Offset: 0x00350174
	public void ᜀ(spr\u1B5B A_0)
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
		sprẏ sprẏ = new spr\u2440(A_0.ᜀ(), A_0.ᜁ());
		sprẏ.ᜀ(this.ᜀ);
		this.ᜀ().ᜀ().ᜀ()
			.ᜀ(sprẏ);
	}

	// Token: 0x060041F7 RID: 16887 RVA: 0x003511E4 File Offset: 0x003501E4
	public void ᜀ(spr\u23CB A_0)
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
		sprẏ sprẏ = new spr\u17BD(A_0.ᜀ(), A_0.ᜁ());
		sprẏ.ᜀ(this.ᜀ);
		this.ᜀ().ᜀ().ᜀ()
			.ᜀ(sprẏ);
	}

	// Token: 0x060041F8 RID: 16888 RVA: 0x00351254 File Offset: 0x00350254
	public void ᜀ(sprᬯ A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		sprẏ sprẏ = new spr\u2275(A_0.ᜅ(), A_0.ᜄ(), A_0.ᜂ(), A_0.ᜁ(), A_0.ᜃ(), A_0.ᜀ());
		sprẏ.ᜀ(this.ᜀ);
		this.ᜀ().ᜀ().ᜀ()
			.ᜀ(sprẏ);
	}

	// Token: 0x060041F9 RID: 16889 RVA: 0x003512DC File Offset: 0x003502DC
	public void ᜀ(spr\u2628 A_0)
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
		sprẏ sprẏ = new spr\u2522(A_0.ᜀ(), A_0.ᜁ());
		sprẏ.ᜀ(this.ᜀ);
		this.ᜀ().ᜀ().ᜀ()
			.ᜀ(sprẏ);
	}

	// Token: 0x060041FA RID: 16890 RVA: 0x0035134C File Offset: 0x0035034C
	internal void ᜀ(spr\u2391 A_0)
	{
		IEnumerator enumerator = A_0.ᜀ().GetEnumerator();
		try
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					if (!enumerator.MoveNext())
					{
						num = 4;
						continue;
					}
					sprẏ sprẏ = (sprẏ)enumerator.Current;
					this.ᜀ().ᜀ().ᜀ()
						.ᜀ(sprẏ);
					num = 1;
					continue;
				}
				case 1:
					goto IL_0068;
				case 3:
					goto IL_008A;
				case 4:
					num = 3;
					continue;
				}
				goto IL_0032;
				IL_0068:
				num = 0;
				continue;
				IL_0032:
				if (true)
				{
				}
				goto IL_0068;
			}
			IL_008A:;
		}
		finally
		{
			for (;;)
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
							disposable.Dispose();
							num = 2;
							continue;
						case 1:
							if (disposable == null)
							{
								goto IL_00E8;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						case 2:
							goto IL_00E6;
						}
						break;
					}
				}
			}
			IL_00E6:
			IL_00E8:;
		}
	}

	// Token: 0x060041FB RID: 16891 RVA: 0x0035145C File Offset: 0x0035045C
	internal void ᜀ(spr\u2391 A_0, double A_1, double A_2)
	{
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = A_0.ᜀ().GetEnumerator();
			try
			{
				if (true)
				{
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						sprẏ sprẏ = (sprẏ)enumerator.Current;
						sprẏ sprẏ2 = sprẏ.ᜁ();
						sprẏ2.ᜀ(A_1, A_2);
						this.ᜀ().ᜀ().ᜀ()
							.ᜀ(sprẏ2);
						num = 3;
						continue;
					}
					case 2:
						num = 4;
						continue;
					case 4:
						goto IL_00AD;
					}
					IL_0088:
					num = 1;
					continue;
					goto IL_0088;
				}
				IL_00AD:;
			}
			finally
			{
				for (;;)
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (disposable == null)
								{
									goto IL_010F;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									num = 1;
									continue;
								}
								break;
							case 1:
								disposable.Dispose();
								num = 2;
								continue;
							case 2:
								goto IL_010D;
							}
							break;
						}
					}
				}
				IL_010D:
				IL_010F:;
			}
			return;
		}
		}
	}

	// Token: 0x0400300D RID: 12301
	private spr\u2475 ᜀ;

	// Token: 0x0400300E RID: 12302
	private spr\u1D63 ᜁ;

	// Token: 0x0400300F RID: 12303
	private sprᠩ ᜂ;
}
