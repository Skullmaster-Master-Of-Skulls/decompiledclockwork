using System;
using System.Collections;
using Spire.Pdf.General.Paper.Drawing.Rendering.BasicLayout;

// Token: 0x0200079A RID: 1946
internal class spr\u2324 : spr\u23D1
{
	// Token: 0x06003AE5 RID: 15077 RVA: 0x002FE8C4 File Offset: 0x002FD8C4
	public spr\u2324(spr\u20DC A_0, spr\u23F6 A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x06003AE6 RID: 15078 RVA: 0x002FE8F0 File Offset: 0x002FD8F0
	public ArrayList ᜃ()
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

	// Token: 0x06003AE7 RID: 15079 RVA: 0x002FE934 File Offset: 0x002FD934
	public ArrayList ᜂ()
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

	// Token: 0x06003AE8 RID: 15080 RVA: 0x002FE978 File Offset: 0x002FD978
	public void ᜀ(double A_0)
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
		spr\u2349 spr_u = new spr\u2349();
		this.ᜂ = spr_u.ᜀ(this.ᜄ());
		spr\u192D spr_u192D = this.ᜁ.ᜀ();
		sprᤄ sprᤄ = new spr\u1FAA(this.ᜄ().ᜁ(), A_0);
		this.ᜃ = spr_u192D.ᜀ(this.ᜂ, sprᤄ);
	}

	// Token: 0x06003AE9 RID: 15081 RVA: 0x002FE9FC File Offset: 0x002FD9FC
	public void ᜀ(spr\u23F2 A_0)
	{
		switch (0)
		{
		default:
		{
			for (;;)
			{
				IL_0043:
				double num = this.ᜄ().ᜁ().ᜆ()
					.ᜀ(this.ᜄ());
				A_0.ᜀ(num);
				int num2 = 0;
				int num3 = 3;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0105;
					default:
						if (false)
						{
						}
						switch (num3)
						{
						case 0:
						{
							if (num2 >= this.ᜃ.Count)
							{
								num3 = 1;
								continue;
							}
							sprᬜ sprᬜ = (sprᬜ)this.ᜃ[num2];
							A_0.ᜀ(sprᬜ, this.ᜄ().ᜁ().ᜄ());
							sprᬜ sprᬜ2 = sprᬜ;
							sprᬜ2.ᜁ(sprᬜ2.ᜁ() + this.ᜄ().ᜁ().ᜂ());
							num2++;
							if (true)
							{
							}
							num3 = 2;
							continue;
						}
						case 1:
							goto IL_0096;
						case 2:
							goto IL_0073;
						case 3:
							goto IL_0073;
						}
						goto IL_0043;
						IL_0073:
						num3 = 0;
						break;
					}
				}
			}
			IL_0096:
			IL_0105:
			this.ᜀ();
			double num4 = this.ᜄ().ᜁ().ᜅ()
				.ᜀ(this.ᜄ());
			A_0.ᜁ(num4);
			return;
		}
		}
	}

	// Token: 0x06003AEA RID: 15082 RVA: 0x002FEB38 File Offset: 0x002FDB38
	public spr᪑ ᜁ()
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
			}
			break;
		}
		spr\u24A6 spr_u24A = new spr\u24A6();
		IEnumerator enumerator = this.ᜃ.GetEnumerator();
		try
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 1:
					num = 2;
					continue;
				case 2:
					goto IL_00EB;
				case 4:
				{
					if (!enumerator.MoveNext())
					{
						num = 1;
						continue;
					}
					sprᬜ sprᬜ = (sprᬜ)enumerator.Current;
					if (true)
					{
					}
					num = 6;
					continue;
				}
				case 5:
				{
					sprᬜ sprᬜ;
					spr_u24A.ᜁ(sprᬜ.ᜄ());
					num = 0;
					continue;
				}
				case 6:
				{
					sprᬜ sprᬜ;
					if (!sprᬜ.ᜃ())
					{
						num = 5;
						continue;
					}
					break;
				}
				}
				IL_00A8:
				num = 4;
				continue;
				goto IL_00A8;
			}
			IL_00EB:;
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
						goto IL_012F;
					case 1:
						if (disposable != null)
						{
							num = 2;
							continue;
						}
						goto IL_0131;
					case 2:
						disposable.Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
			IL_012F:
			IL_0131:;
		}
		return spr_u24A;
	}

	// Token: 0x06003AEB RID: 15083 RVA: 0x002FEC88 File Offset: 0x002FDC88
	public void ᜅ()
	{
		for (;;)
		{
			IEnumerator enumerator = this.ᜃ.GetEnumerator();
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0168;
					default:
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				case 1:
					goto IL_0168;
				case 2:
					try
					{
						num = 2;
						for (;;)
						{
							switch (num)
							{
							case 1:
								num = 4;
								continue;
							case 3:
							{
								if (!enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								sprᬜ sprᬜ = (sprᬜ)enumerator.Current;
								sprᬜ.ᜀ(this.ᜄ().ᜁ().ᜀ());
								num = 0;
								continue;
							}
							case 4:
								goto IL_0122;
							}
							IL_00D4:
							num = 3;
							continue;
							goto IL_00D4;
						}
						IL_0122:
						goto IL_0085;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable = enumerator as IDisposable;
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (disposable != null)
									{
										num = 1;
										continue;
									}
									goto IL_0167;
								case 1:
									disposable.Dispose();
									num = 2;
									continue;
								case 2:
									goto IL_0165;
								}
								break;
							}
						}
						IL_0165:
						IL_0167:;
					}
					goto IL_0168;
					IL_0085:
					num = 4;
					continue;
				case 3:
					if (this.ᜄ().ᜁ().ᜀ() == TextAlignment.Justified)
					{
						num = 1;
						continue;
					}
					return;
				case 4:
					if (this.ᜃ.Count > 0)
					{
						num = 0;
						continue;
					}
					return;
				case 5:
					return;
				}
				break;
				IL_0168:
				((sprᬜ)this.ᜃ[this.ᜃ.Count - 1]).ᜀ(TextAlignment.Left);
				num = 5;
			}
		}
	}

	// Token: 0x06003AEC RID: 15084 RVA: 0x002FEE48 File Offset: 0x002FDE48
	public spr\u20DC ᜄ()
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

	// Token: 0x06003AED RID: 15085 RVA: 0x002FEE8C File Offset: 0x002FDE8C
	private void ᜀ()
	{
		int num = 3;
		sprᬜ sprᬜ;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00C9;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_00C6;
				case 1:
					if (this.ᜄ().ᜁ().ᜁ() < 0.0)
					{
						num = 0;
						continue;
					}
					goto IL_00C9;
				case 2:
					return;
				}
				if (this.ᜃ.Count == 0)
				{
					num = 2;
				}
				else
				{
					sprᬜ = (sprᬜ)this.ᜃ[0];
					num = 1;
				}
				break;
			}
		}
		return;
		IL_00C6:
		sprᬜ sprᬜ2 = sprᬜ;
		sprᬜ2.ᜁ(sprᬜ2.ᜁ() - this.ᜄ().ᜁ().ᜂ());
		return;
		IL_00C9:
		sprᬜ sprᬜ3 = sprᬜ;
		sprᬜ3.ᜁ(sprᬜ3.ᜁ() + this.ᜄ().ᜁ().ᜁ());
	}

	// Token: 0x04002B22 RID: 11042
	private readonly spr\u20DC ᜀ;

	// Token: 0x04002B23 RID: 11043
	private readonly spr\u23F6 ᜁ;

	// Token: 0x04002B24 RID: 11044
	private ArrayList ᜂ;

	// Token: 0x04002B25 RID: 11045
	private ArrayList ᜃ = new ArrayList();
}
