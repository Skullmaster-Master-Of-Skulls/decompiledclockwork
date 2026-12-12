using System;
using Spire.Pdf.Actions;

// Token: 0x02000611 RID: 1553
internal class spr\u1CED : spr\u1A1B
{
	// Token: 0x06002C81 RID: 11393 RVA: 0x00223C4C File Offset: 0x00222C4C
	public spr\u1CED(spr\u21CF A_0, sprᬮ A_1, spr\u2095 A_2, spr᠔ A_3, spr\u2095 A_4, spr\u2095 A_5, spr\u2095 A_6, sprᣞ A_7, sprⅅ A_8)
	{
		int num = 7;
		base..ctor(A_1, A_2, A_3, A_4, A_5, A_6, A_7);
		this.ᜀ = A_8;
		if (A_3.ᜍ() == 0)
		{
			throw new InvalidOperationException(PdfNamedAction.b("첄\ue986ﾈ\uea8a\ue18c\ue68e\uf590뎒횔톖\udf98뮚列ﺞ햠슢认", num));
		}
		A_0.ᜀ(A_3.ᜍ());
		byte[] array = A_0.ᜁ(A_3.ᜃ());
		this.ᜂ = spr\u2173.ᜀ(array);
		if (this.ᜂ.ᜏ() != 0)
		{
			A_0.ᜀ(A_3.ᜍ() + this.ᜂ.ᜏ());
			this.ᜁ = A_0.ᜃ();
		}
	}

	// Token: 0x06002C82 RID: 11394 RVA: 0x00223CF8 File Offset: 0x00222CF8
	public override void ᜀ(spr\u24E2 A_0)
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
		this.ᜁ();
		this.ᜀ();
		this.ᜁ(A_0);
	}

	// Token: 0x06002C83 RID: 11395 RVA: 0x00223D48 File Offset: 0x00222D48
	private new void ᜁ()
	{
		for (;;)
		{
			this.ᜅ.ᜆ(0);
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜁ == null)
					{
						num = 2;
						continue;
					}
					goto IL_0063;
				case 1:
					this.ᜂ.ᜁ();
					num = 4;
					continue;
				case 2:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006B;
					default:
						if (false)
						{
						}
						this.ᜅ.ᜈ();
						num = 5;
						continue;
					}
					break;
				case 3:
					goto IL_006B;
				case 4:
					return;
				case 5:
					goto IL_0063;
				}
				break;
				IL_0063:
				num = 3;
				continue;
				IL_006B:
				if (this.ᜁ != null)
				{
					return;
				}
				num = 1;
			}
		}
	}

	// Token: 0x06002C84 RID: 11396 RVA: 0x00223E10 File Offset: 0x00222E10
	private void ᜀ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = this.ᜅ.ᜊ();
				int num2 = spr\u2095.ᜀ(1, num);
				int num3 = this.ᜃ.ᜀ() + this.ᜇ.ᜂ() + num2 + this.ᜄ.ᜂ() + this.ᜂ.ᜂ();
				this.ᜅ.ᜆ(this.ᜀ.ᜀ(num3));
				int num4 = num3 + this.ᜀ.ᜀ();
				int num5 = 0;
				int num6 = 1;
				for (;;)
				{
					switch (num6)
					{
					case 0:
						return;
					case 1:
						if (this.ᜁ != null)
						{
							num6 = 4;
							continue;
						}
						goto IL_00F3;
					case 2:
						goto IL_00F3;
					case 3:
						if (true)
						{
						}
						this.ᜂ.ᜈ(this.ᜅ.ᜃ());
						num6 = 0;
						continue;
					case 4:
						this.ᜅ.ᜁ(num4);
						num5 = this.ᜁ.ᜀ();
						num6 = 2;
						continue;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							if (this.ᜁ != null)
							{
								num6 = 3;
								continue;
							}
							return;
						}
						break;
					}
					break;
					IL_00F3:
					this.ᜅ.ᜅ(num4 + num5);
					this.ᜅ.ᜇ(this.ᜅ.ᜄ() + this.ᜆ.ᜂ());
					this.ᜅ.ᜂ(this.ᜂ.ᜊ());
					num6 = 5;
				}
			}
			return;
		}
	}

	// Token: 0x06002C85 RID: 11397 RVA: 0x00223FCC File Offset: 0x00222FCC
	private new void ᜁ(spr\u24E2 A_0)
	{
		for (;;)
		{
			for (;;)
			{
				sprᮃ sprᮃ = new sprᮃ(A_0);
				this.ᜃ.ᜀ(sprᮃ);
				this.ᜇ.ᜀ(sprᮃ);
				base.ᜁ(sprᮃ);
				this.ᜄ.ᜀ(sprᮃ);
				this.ᜂ.ᜀ(sprᮃ);
				this.ᜀ.ᜀ(sprᮃ);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				if (false)
				{
				}
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (this.ᜁ != null)
						{
							num = 2;
							continue;
						}
						goto IL_00C9;
					case 2:
						if (true)
						{
						}
						this.ᜁ.ᜀ(sprᮃ);
						num = 5;
						continue;
					case 3:
						if (this.ᜁ != null)
						{
							num = 4;
							continue;
						}
						return;
					case 4:
						this.ᜁ.ᜀ(sprᮃ);
						num = 0;
						continue;
					case 5:
						goto IL_00C9;
					}
					break;
					IL_00C9:
					this.ᜆ.ᜀ(sprᮃ);
					this.ᜂ.ᜀ(A_0);
					num = 3;
				}
			}
		}
	}

	// Token: 0x0400231F RID: 8991
	private new readonly sprⅅ ᜀ;

	// Token: 0x04002320 RID: 8992
	private new readonly spr\u2095 ᜁ;

	// Token: 0x04002321 RID: 8993
	private new readonly spr᠔ ᜂ;
}
