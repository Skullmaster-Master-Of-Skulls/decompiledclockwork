using System;
using System.Collections;
using Spire.Pdf.Actions;

// Token: 0x02000896 RID: 2198
internal class spr\u22DA : spr\u1A1B
{
	// Token: 0x060043C3 RID: 17347 RVA: 0x00364734 File Offset: 0x00363734
	public spr\u22DA(spr\u21CF A_0, sprᬮ A_1, spr\u2095 A_2, spr᠔ A_3, spr\u2095 A_4, spr\u2095 A_5, spr\u2095 A_6, sprᣞ A_7)
	{
		int num = 4;
		base..ctor(A_1, A_2, A_3, A_4, A_5, A_6, A_7);
		if (A_3.ᜌ() != 0)
		{
			if (A_3.ᜅ() != 0)
			{
				A_0.ᜀ(A_3.ᜌ());
				this.ᜁ = sprẑ.ᜀ(A_0, A_6.ᜀ());
				A_0.ᜀ(A_3.ᜅ());
				spr\u2095 spr_u = A_0.ᜃ();
				this.ᜀ = new spr᠔[spr_u.ᜀ()];
				this.ᜃ = new spr᠔[spr_u.ᜀ()];
				this.ᜂ = new spr\u2095[spr_u.ᜀ()];
				for (int i = 0; i < spr_u.ᜀ(); i++)
				{
					spr᠔ spr᠔ = spr\u2173.ᜀ(spr_u.ᜁ(i));
					this.ᜀ[i] = spr᠔;
					if (spr᠔.ᜍ() == 0)
					{
						throw new InvalidOperationException(PdfNamedAction.b("쮁\uea83\uf085\ue987\ue689\ue58b\uea8d낏톑튓킕뢗ﺙﶛ\uea9d솟財", num));
					}
					A_0.ᜀ(spr᠔.ᜍ());
					spr᠔ spr᠔2 = spr\u2173.ᜀ(A_0.ᜁ(spr᠔.ᜃ()));
					this.ᜃ[i] = spr᠔2;
					if (spr᠔2.ᜏ() != 0)
					{
						A_0.ᜀ(spr᠔.ᜍ() + spr᠔2.ᜏ());
						this.ᜂ[i] = A_0.ᜃ();
					}
					else
					{
						this.ᜂ[i] = null;
					}
				}
				return;
			}
		}
		throw new InvalidOperationException(PdfNamedAction.b("쮁\uea83\uf085\ue987\ue689\ue58b\uea8d낏톑튓킕뢗ﺙﶛ\uea9d솟財", num));
	}

	// Token: 0x060043C4 RID: 17348 RVA: 0x003648A4 File Offset: 0x003638A4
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

	// Token: 0x060043C5 RID: 17349 RVA: 0x003648F4 File Offset: 0x003638F4
	private new void ᜁ()
	{
		for (;;)
		{
			this.ᜅ.ᜀ();
			this.ᜅ.ᜁ();
			int num = 3;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					return;
				case 1:
					this.ᜃ[num2].ᜇ();
					num = 5;
					continue;
				case 2:
					goto IL_010F;
				case 3:
					if (this.ᜁ != null)
					{
						goto IL_010F;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DF;
					default:
						if (false)
						{
						}
						num = 6;
						continue;
					}
					break;
				case 4:
					if (this.ᜂ[num2] == null)
					{
						num = 1;
						continue;
					}
					goto IL_0087;
				case 5:
					goto IL_0087;
				case 6:
					if (true)
					{
					}
					this.ᜅ.ᜈ();
					goto IL_00DF;
				case 7:
					goto IL_00EC;
				case 8:
					goto IL_00EC;
				case 9:
					if (num2 >= this.ᜀ.Length)
					{
						num = 0;
						continue;
					}
					this.ᜀ[num2].ᜈ();
					this.ᜀ[num2].ᜀ();
					num = 4;
					continue;
				}
				break;
				IL_0087:
				num2++;
				num = 7;
				continue;
				IL_00DF:
				num = 2;
				continue;
				IL_00EC:
				num = 9;
				continue;
				IL_010F:
				num2 = 0;
				num = 8;
			}
		}
	}

	// Token: 0x060043C6 RID: 17350 RVA: 0x00364A48 File Offset: 0x00363A48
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
				int num4 = 0;
				int num5 = 0;
				for (;;)
				{
					int num6;
					int num7;
					int num8;
					int num9;
					int num10;
					int num12;
					switch (num5)
					{
					case 0:
						if (this.ᜁ != null)
						{
							num5 = 13;
							continue;
						}
						goto IL_014B;
					case 1:
						if (num6 >= this.ᜀ.Length)
						{
							num5 = 9;
							continue;
						}
						goto IL_01FE;
					case 2:
						if (num7 >= this.ᜀ.Length)
						{
							num5 = 7;
							continue;
						}
						num8 += this.ᜀ[num7].ᜊ();
						num7++;
						num5 = 10;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01FE;
						default:
							if (false)
							{
							}
							goto IL_025C;
						}
						break;
					case 4:
						goto IL_01B4;
					case 5:
						this.ᜃ[num6].ᜈ(num9);
						num10 = this.ᜂ[num6].ᜂ();
						num5 = 4;
						continue;
					case 6:
						goto IL_025C;
					case 7:
					{
						int num11 = spr\u2095.ᜀ(this.ᜀ.Length, num8);
						num12 = this.ᜅ.ᜅ() + num11;
						num6 = 0;
						num5 = 3;
						continue;
					}
					case 8:
						goto IL_014B;
					case 9:
						return;
					case 10:
						goto IL_0282;
					case 11:
						goto IL_0282;
					case 12:
						if (this.ᜂ[num6] != null)
						{
							num5 = 5;
							continue;
						}
						goto IL_01B4;
					case 13:
						this.ᜅ.ᜁ(num3);
						num4 = this.ᜁ.ᜀ();
						num5 = 8;
						continue;
					}
					break;
					IL_014B:
					this.ᜅ.ᜄ(num3 + num4);
					this.ᜅ.ᜅ(this.ᜅ.ᜌ() + this.ᜁ.ᜀ());
					this.ᜅ.ᜃ(this.ᜅ.ᜄ() + this.ᜆ.ᜂ());
					num8 = 0;
					num7 = 0;
					num5 = 11;
					continue;
					IL_01B4:
					num12 += num9 + num10;
					num6++;
					num5 = 6;
					continue;
					IL_01FE:
					this.ᜀ[num6].ᜇ(num12);
					num9 = this.ᜃ[num6].ᜊ();
					this.ᜀ[num6].ᜂ(num9);
					num10 = 0;
					num5 = 12;
					continue;
					IL_025C:
					num5 = 1;
					continue;
					IL_0282:
					if (true)
					{
					}
					num5 = 2;
				}
			}
			return;
		}
	}

	// Token: 0x060043C7 RID: 17351 RVA: 0x00364D30 File Offset: 0x00363D30
	private new void ᜁ(spr\u24E2 A_0)
	{
		for (;;)
		{
			sprᮃ sprᮃ = new sprᮃ(A_0);
			this.ᜃ.ᜀ(sprᮃ);
			this.ᜇ.ᜀ(sprᮃ);
			base.ᜁ(sprᮃ);
			this.ᜄ.ᜀ(sprᮃ);
			this.ᜂ.ᜀ(sprᮃ);
			int num = 1;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					if (num2 >= this.ᜃ.Length)
					{
						num = 4;
						continue;
					}
					this.ᜃ[num2].ᜀ(A_0);
					num = 3;
					continue;
				case 1:
					if (this.ᜁ == null)
					{
						goto IL_0127;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F7;
					default:
						if (false)
						{
						}
						num = 5;
						continue;
					}
					break;
				case 2:
					goto IL_0127;
				case 3:
					if (this.ᜂ[num2] != null)
					{
						num = 8;
						continue;
					}
					goto IL_00AA;
				case 4:
					return;
				case 5:
					this.ᜁ.ᜀ(sprᮃ);
					goto IL_00F7;
				case 6:
					goto IL_0104;
				case 7:
					goto IL_00AA;
				case 8:
					this.ᜂ[num2].ᜀ(sprᮃ);
					num = 7;
					continue;
				case 9:
					goto IL_0104;
				}
				break;
				IL_00AA:
				num2++;
				num = 9;
				continue;
				IL_00F7:
				num = 2;
				continue;
				IL_0104:
				num = 0;
				continue;
				IL_0127:
				this.ᜁ.ᜀ(sprᮃ);
				this.ᜆ.ᜀ(sprᮃ);
				this.ᜀ(sprᮃ);
				num2 = 0;
				if (true)
				{
				}
				num = 6;
			}
		}
	}

	// Token: 0x060043C8 RID: 17352 RVA: 0x00364EC4 File Offset: 0x00363EC4
	private void ᜀ(sprᮃ A_0)
	{
		ArrayList arrayList;
		for (;;)
		{
			arrayList = new ArrayList();
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_002A;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0032;
					default:
						if (false)
						{
						}
						goto IL_002A;
					}
					break;
				case 2:
					goto IL_0032;
				case 3:
					goto IL_0045;
				}
				break;
				IL_002A:
				num2 = 2;
				continue;
				IL_0032:
				if (num >= this.ᜀ.Length)
				{
					num2 = 3;
				}
				else
				{
					arrayList.Add(this.ᜀ[num].ᜎ());
					num++;
					if (true)
					{
					}
					num2 = 1;
				}
			}
		}
		IL_0045:
		spr\u2095 spr_u = new spr\u2095(arrayList);
		spr_u.ᜀ(A_0);
	}

	// Token: 0x040030D4 RID: 12500
	private new readonly spr᠔[] ᜀ;

	// Token: 0x040030D5 RID: 12501
	private new readonly sprẑ ᜁ;

	// Token: 0x040030D6 RID: 12502
	private new readonly spr\u2095[] ᜂ;

	// Token: 0x040030D7 RID: 12503
	private new readonly spr᠔[] ᜃ;
}
