using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000610 RID: 1552
internal abstract class spr\u1A1B
{
	// Token: 0x06002C76 RID: 11382 RVA: 0x00223330 File Offset: 0x00222330
	protected spr\u1A1B(sprᬮ A_0, spr\u2095 A_1, spr᠔ A_2, spr\u2095 A_3, spr\u2095 A_4, spr\u2095 A_5, sprᣞ A_6)
	{
		this.ᜃ = A_0;
		this.ᜇ = A_1;
		this.ᜅ = A_2;
		this.ᜄ = A_3;
		this.ᜂ = A_4;
		this.ᜆ = A_5;
		this.ᜁ = A_6;
	}

	// Token: 0x06002C77 RID: 11383 RVA: 0x00223378 File Offset: 0x00222378
	public static spr\u1A1B ᜀ(spr\u25CD A_0)
	{
		int num = 14;
		int num2;
		spr᠔ spr᠔;
		spr\u21CF spr_u21CF;
		spr\u2095 spr_u2;
		spr\u2095 spr_u3;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			IL_0100:
			spr\u2095 spr_u;
			if (spr_u.ᜀ() != 1)
			{
				num2 = 0;
			}
			else
			{
				spr᠔ = spr\u2173.ᜀ(spr_u.ᜁ(0));
				spr_u2 = spr_u21CF.ᜃ();
				spr_u3 = spr_u21CF.ᜃ();
				num2 = 10;
			}
			break;
		}
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_0072;
			}
			break;
		}
		spr\u2095 spr_u4;
		sprᣞ sprᣞ;
		spr\u2095 spr_u5;
		sprⅅ sprⅅ;
		for (;;)
		{
			IL_003F:
			switch (num2)
			{
			case 0:
				goto IL_0118;
			case 1:
				goto IL_01F9;
			case 2:
				goto IL_00A2;
			case 3:
				if (spr᠔.ᜉ() != 0)
				{
					num2 = 4;
					continue;
				}
				goto IL_011D;
			case 4:
				spr_u21CF.ᜀ(spr᠔.ᜉ());
				sprᣞ = sprᣞ.ᜁ(spr_u21CF, spr_u4.ᜀ());
				num2 = 7;
				continue;
			case 5:
				goto IL_0141;
			case 6:
				goto IL_0100;
			case 7:
				goto IL_011D;
			case 8:
			{
				if (spr_u5.ᜀ() != 1)
				{
					num2 = 2;
					continue;
				}
				spr\u2095 spr_u = spr_u21CF.ᜃ();
				num2 = 6;
				continue;
			}
			case 9:
				if (spr᠔.ᜂ())
				{
					num2 = 5;
					continue;
				}
				goto IL_0212;
			case 10:
				if (spr᠔.ᜄ() == 0)
				{
					num2 = 1;
					continue;
				}
				spr_u21CF.ᜀ(spr᠔.ᜄ());
				spr_u4 = spr_u21CF.ᜃ();
				sprⅅ = sprⅅ.ᜀ(spr_u21CF, spr᠔.ᜋ());
				sprᣞ = null;
				num2 = 3;
				continue;
			}
			goto IL_0072;
			IL_011D:
			num2 = 9;
		}
		IL_00A2:
		if (true)
		{
		}
		throw new InvalidOperationException(PdfNamedAction.b("쾋좍횏늑\uf093\uf795\uec97ﮙ벛\ue99d즟횡첣蚥얧\udfa9삫\udaad\ud9af슱\ud8b3펵颷\udcb9펻킽뒿뇁\ue4c3꿅믇\ueac9ꋋꇍ\ua4cf\uf2d1ꟓꏕ꣗\uaad9돛곝铟蟡胣죥", num));
		IL_0118:
		throw new InvalidOperationException(PdfNamedAction.b("쾋좍횏늑\uf093\uf795\uec97ﮙ벛\ue99d즟횡첣蚥얧\udfa9삫\udaad\ud9af슱\ud8b3펵颷\udcb9펻킽뒿뇁\ue4c3꿅믇\ueac9ꋋꇍ\ua4cf\uf2d1ꟓꏕ꣗\uaad9돛곝铟蟡胣죥", num));
		IL_0141:
		sprᬮ sprᬮ;
		return new spr\u22DA(spr_u21CF, sprᬮ, spr_u5, spr᠔, spr_u2, spr_u3, spr_u4, sprᣞ);
		IL_01F9:
		throw new InvalidOperationException(PdfNamedAction.b("얋\ue08d\ue68f\uf391\uf893ﾕﲗ몙\udf9b\ud89d\ue69f芡삣장\udca7쮩芫", num));
		IL_0212:
		return new spr\u1CED(spr_u21CF, sprᬮ, spr_u5, spr᠔, spr_u2, spr_u3, spr_u4, sprᣞ, sprⅅ);
		IL_0072:
		spr_u21CF = new spr\u21CF(A_0);
		sprᬮ = sprᬮ.ᜀ(spr_u21CF);
		spr_u5 = spr_u21CF.ᜃ();
		num2 = 8;
		goto IL_003F;
	}

	// Token: 0x06002C78 RID: 11384 RVA: 0x002235AC File Offset: 0x002225AC
	public void ᜁ(string A_0)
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
		byte[] array = spr\u1A1B.ᜀ(A_0);
		this.ᜇ = new spr\u2095(new ArrayList { array });
	}

	// Token: 0x06002C79 RID: 11385 RVA: 0x00223608 File Offset: 0x00222608
	private static byte[] ᜀ(string A_0)
	{
		switch (0)
		{
		default:
		{
			sprᦴ sprᦴ = new sprᦴ();
			int num = 0;
			IEnumerator enumerator = new spr\u2333(A_0).ᜂ();
			try
			{
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num++ < 127)
						{
							num2 = 8;
							continue;
						}
						goto IL_00F5;
					case 1:
						goto IL_00BB;
					case 2:
						goto IL_00BB;
					case 3:
					{
						int num3;
						if (spr\u1A1B.ᜀ(num3))
						{
							num2 = 6;
							continue;
						}
						sprᦴ.ᜀ(95);
						num2 = 1;
						continue;
					}
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 7;
							continue;
						}
						int num3 = (int)enumerator.Current;
						num2 = 3;
						continue;
					}
					case 6:
					{
						int num3;
						sprᦴ.ᜀ((byte)num3);
						num2 = 2;
						continue;
					}
					case 7:
						goto IL_00F5;
					case 9:
						goto IL_0101;
					}
					IL_0074:
					num2 = 4;
					continue;
					goto IL_0074;
					IL_00BB:
					num2 = 0;
					continue;
					IL_00F5:
					num2 = 9;
				}
				IL_0101:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0164;
						case 1:
							if (disposable != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0166;
						case 2:
							disposable.Dispose();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0166;
							default:
								if (false)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				IL_0164:
				IL_0166:;
			}
			if (true)
			{
			}
			return sprᦴ.ᜌ();
		}
		}
	}

	// Token: 0x06002C7A RID: 11386 RVA: 0x002237A4 File Offset: 0x002227A4
	private static bool ᜀ(int A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_01CE;
			case 1:
				num = 7;
				continue;
			case 3:
				if (A_0 != 41)
				{
					num = 1;
					continue;
				}
				return false;
			case 4:
				num = 11;
				continue;
			case 5:
				num = 6;
				continue;
			case 6:
				if (A_0 != 60)
				{
					num = 21;
					continue;
				}
				return false;
			case 7:
				if (A_0 != 123)
				{
					num = 4;
					continue;
				}
				return false;
			case 8:
				num = 15;
				continue;
			case 9:
				if (A_0 > 126)
				{
					num = 0;
					continue;
				}
				num = 23;
				continue;
			case 10:
				num = 17;
				continue;
			case 11:
				if (A_0 != 125)
				{
					num = 5;
					continue;
				}
				return false;
			case 12:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return true;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				break;
			case 13:
				if (A_0 != 40)
				{
					num = 12;
					continue;
				}
				return false;
			case 14:
				if (A_0 != 62)
				{
					num = 16;
					continue;
				}
				return false;
			case 15:
				if (A_0 == 37)
				{
					num = 20;
					continue;
				}
				return true;
			case 16:
				num = 19;
				continue;
			case 17:
				if (A_0 != 93)
				{
					num = 18;
					continue;
				}
				return false;
			case 18:
				num = 13;
				continue;
			case 19:
				if (A_0 != 47)
				{
					num = 8;
					continue;
				}
				return false;
			case 20:
				goto IL_010D;
			case 21:
				num = 14;
				continue;
			case 22:
				num = 9;
				continue;
			case 23:
				if (A_0 != 91)
				{
					num = 10;
					continue;
				}
				return false;
			}
			if (A_0 < 33)
			{
				return false;
			}
			num = 22;
		}
		IL_010D:
		return false;
		IL_01CE:
		if (true)
		{
		}
		return false;
	}

	// Token: 0x06002C7B RID: 11387 RVA: 0x002239CC File Offset: 0x002229CC
	public virtual void ᜀ(sprᢚ A_0)
	{
		ArrayList arrayList;
		for (;;)
		{
			arrayList = new ArrayList();
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00C3;
				case 1:
					if (num < this.ᜆ.ᜀ())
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
							num2 = 3;
							continue;
						}
					}
					num2 = 0;
					continue;
				case 2:
					goto IL_009C;
				case 3:
					arrayList.Add(A_0.ᜄ(num) ? this.ᜆ.ᜁ(num) : spr\u1A1B.ᜀ);
					num++;
					if (true)
					{
					}
					num2 = 4;
					continue;
				case 4:
					goto IL_009C;
				}
				break;
				IL_009C:
				num2 = 1;
			}
		}
		IL_00C3:
		this.ᜆ = new spr\u2095(arrayList);
	}

	// Token: 0x06002C7C RID: 11388 RVA: 0x00223AAC File Offset: 0x00222AAC
	public byte[] ᜂ()
	{
		byte[] array;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return array;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			this.ᜀ(memoryStream);
			array = memoryStream.ToArray();
		}
		finally
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_007D;
				case 2:
					((IDisposable)memoryStream).Dispose();
					num = 0;
					continue;
				}
				if (memoryStream == null)
				{
					break;
				}
				num = 2;
			}
			IL_007D:;
		}
		return array;
	}

	// Token: 0x06002C7D RID: 11389 RVA: 0x00223B4C File Offset: 0x00222B4C
	public void ᜀ(Stream A_0)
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
		spr\u24E2 spr_u24E = new spr\u24E2(A_0);
		this.ᜀ(spr_u24E);
	}

	// Token: 0x06002C7E RID: 11390
	public abstract void ᜀ(spr\u24E2 A_0);

	// Token: 0x06002C7F RID: 11391 RVA: 0x00223B98 File Offset: 0x00222B98
	protected void ᜁ(sprᮃ A_0)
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
		spr\u2095 spr_u = new spr\u2095(new ArrayList { this.ᜅ.ᜎ() });
		spr_u.ᜀ(A_0);
	}

	// Token: 0x06002C80 RID: 11392 RVA: 0x00223BFC File Offset: 0x00222BFC
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1A1B()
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
		spr\u1A1B.ᜀ = new byte[] { 14 };
	}

	// Token: 0x04002317 RID: 8983
	private static readonly byte[] ᜀ;

	// Token: 0x04002318 RID: 8984
	protected readonly sprᣞ ᜁ;

	// Token: 0x04002319 RID: 8985
	protected readonly spr\u2095 ᜂ;

	// Token: 0x0400231A RID: 8986
	protected readonly sprᬮ ᜃ;

	// Token: 0x0400231B RID: 8987
	protected readonly spr\u2095 ᜄ;

	// Token: 0x0400231C RID: 8988
	protected readonly spr᠔ ᜅ;

	// Token: 0x0400231D RID: 8989
	protected spr\u2095 ᜆ;

	// Token: 0x0400231E RID: 8990
	protected spr\u2095 ᜇ;
}
