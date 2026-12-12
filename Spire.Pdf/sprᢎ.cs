using System;
using System.Collections;
using System.Reflection;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x020008E4 RID: 2276
[DefaultMember("Item")]
internal class sprᢎ
{
	// Token: 0x0600461A RID: 17946 RVA: 0x0037FFE0 File Offset: 0x0037EFE0
	internal sprᢎ(bool A_0)
	{
		this.ᜂ = A_0;
	}

	// Token: 0x0600461B RID: 17947 RVA: 0x00380008 File Offset: 0x0037F008
	internal spr\u1D6A ᜀ(int A_0)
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
		return (spr\u1D6A)this.ᜃ[A_0];
	}

	// Token: 0x0600461C RID: 17948 RVA: 0x0038005C File Offset: 0x0037F05C
	internal void ᜀ(spr\u1D6A A_0)
	{
		int num = 9;
		int num2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0115;
			case 1:
				goto IL_00DD;
			case 2:
				num2 = this.ᜄ++;
				num = 7;
				continue;
			case 3:
				goto IL_0083;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0117;
				default:
					if (false)
					{
					}
					num = 6;
					continue;
				}
				break;
			case 5:
				num2 = this.ᜄ++;
				num2 |= int.MinValue;
				A_0.ᜀ(num2);
				num = 0;
				continue;
			case 6:
				if (this.ᜃ.Count <= 19)
				{
					num = 5;
					continue;
				}
				num2 = A_0.ᜁ();
				num = 3;
				continue;
			case 7:
				goto IL_0067;
			case 8:
				if (A_0 == null)
				{
					num = 2;
					continue;
				}
				num2 = this.ᜁ();
				num = 1;
				continue;
			}
			if (this.ᜂ)
			{
				num = 4;
				continue;
			}
			IL_0117:
			num = 8;
		}
		IL_0067:
		if (true)
		{
		}
		IL_0083:
		IL_00DD:
		IL_0115:
		this.ᜃ[num2] = A_0;
	}

	// Token: 0x0600461D RID: 17949 RVA: 0x003801B0 File Offset: 0x0037F1B0
	internal void ᜂ(int A_0)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 2;
				continue;
			case 1:
				return;
			case 2:
				if (true)
				{
				}
				if ((A_0 & -2147483648) == -2147483648)
				{
					num = 1;
					continue;
				}
				goto IL_004E;
			}
			if (!this.ᜂ)
			{
				goto IL_0096;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_004E;
			default:
				if (false)
				{
				}
				num = 0;
				break;
			}
		}
		IL_004E:
		this.ᜃ.Remove(A_0);
		return;
		IL_0096:
		this.ᜃ[A_0] = null;
	}

	// Token: 0x0600461E RID: 17950 RVA: 0x00380268 File Offset: 0x0037F268
	private int ᜁ()
	{
		int num = 7;
		int num2;
		for (;;)
		{
			num2 = 0;
			int num3 = 4;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_00C5;
				case 1:
					return num2;
				case 2:
					if (this.ᜃ[num2] == null)
					{
						num3 = 1;
						continue;
					}
					goto IL_0040;
				case 3:
					goto IL_00C7;
				case 4:
					goto IL_00C7;
				case 5:
					if (!this.ᜃ.ContainsKey(num2))
					{
						num3 = 0;
						continue;
					}
					num3 = 2;
					continue;
				case 6:
					if (num2 >= this.ᜃ.Count)
					{
						if (true)
						{
						}
						num3 = 7;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0040;
					default:
						if (false)
						{
						}
						num3 = 5;
						continue;
					}
					break;
				case 7:
					goto IL_00F3;
				}
				break;
				IL_0040:
				num2++;
				num3 = 3;
				continue;
				IL_00C7:
				num3 = 6;
			}
		}
		return num2;
		IL_00C5:
		throw new InvalidOperationException(PdfNamedAction.b("튄쪆쾈ꮊ슌\ued8eﮐ\uf692\uf694\ue396\uea98뮚ﮜ\uf69e쾠잢薤풦얨쒪\ud9ac辮풰솲잴\ud8b6쮸", num));
		IL_00F3:
		throw new InvalidOperationException(PdfNamedAction.b("쪄\ue586\ue388\uee8a\uee8cﮎ놐\uf092杖\ue296\uf798\uef9a붜\uf69e튠莢쪤튦\udda8讪슬즮醰솲풴\ud9b6\udeb8\udeba鎼", num));
	}

	// Token: 0x0600461F RID: 17951 RVA: 0x00380394 File Offset: 0x0037F394
	public void ᜁ(int A_0)
	{
		for (;;)
		{
			uint num = 0U;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0048;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0048;
					default:
						if (false)
						{
						}
						goto IL_0040;
					}
					break;
				case 2:
					return;
				case 3:
					goto IL_0040;
				}
				break;
				IL_0040:
				num2 = 0;
				continue;
				IL_0048:
				if ((ulong)num >= (ulong)((long)A_0))
				{
					if (true)
					{
					}
					num2 = 2;
				}
				else
				{
					this.ᜀ(null);
					num += 1U;
					num2 = 3;
				}
			}
		}
	}

	// Token: 0x06004620 RID: 17952 RVA: 0x00380420 File Offset: 0x0037F420
	private void ᜁ(spr\u2262 A_0)
	{
		spr\u1BAD spr_u1BAD;
		for (;;)
		{
			IL_0034:
			if (true)
			{
			}
			spr_u1BAD = new spr\u1BAD();
			int num = 0;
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
						if (spr\u2262.ᜁ(A_0, spr\u2262.ទ))
						{
							goto IL_0057;
						}
						spr_u1BAD.ᜁ(A_0);
						num = 2;
						continue;
					case 1:
						spr_u1BAD.ᜀ(GdiBrushStyle.Null);
						num = 3;
						continue;
					case 2:
						goto IL_007A;
					case 3:
						goto IL_008E;
					}
					goto IL_0034;
				}
				IL_0057:
				num = 1;
			}
		}
		IL_007A:
		IL_008E:
		this.ᜀ(spr_u1BAD);
	}

	// Token: 0x06004621 RID: 17953 RVA: 0x003804C4 File Offset: 0x0037F4C4
	private void ᜀ(spr\u2262 A_0)
	{
		sprᠨ sprᠨ;
		for (;;)
		{
			IL_0034:
			if (true)
			{
			}
			sprᠨ = new sprᠨ();
			int num = 3;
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
						goto IL_007A;
					case 1:
						goto IL_008E;
					case 2:
						sprᠨ.ᜀ(GdiPenStyle.Null);
						num = 1;
						continue;
					case 3:
						if (spr\u2262.ᜁ(A_0, spr\u2262.ទ))
						{
							goto IL_0057;
						}
						sprᠨ.ᜁ(A_0);
						num = 0;
						continue;
					}
					goto IL_0034;
				}
				IL_0057:
				num = 2;
			}
		}
		IL_007A:
		IL_008E:
		this.ᜀ(sprᠨ);
	}

	// Token: 0x06004622 RID: 17954 RVA: 0x00380568 File Offset: 0x0037F568
	private void ᜀ(string A_0)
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
		sprῂ sprῂ = new sprῂ();
		sprῂ.ᜁ(A_0);
		this.ᜀ(sprῂ);
	}

	// Token: 0x06004623 RID: 17955 RVA: 0x003805B8 File Offset: 0x0037F5B8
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
		spr\u1D4B spr_u1D4B = new spr\u1D4B();
		this.ᜀ(spr_u1D4B);
	}

	// Token: 0x06004624 RID: 17956 RVA: 0x00380600 File Offset: 0x0037F600
	public void ᜂ()
	{
		int num = 19;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		this.ᜁ(spr\u2262.ឌ);
		this.ᜁ(spr\u2262.ᜋ);
		this.ᜁ(spr\u2262.\u1735);
		this.ᜁ(new spr\u2262(64, 64, 64));
		this.ᜁ(spr\u2262.ᜋ);
		this.ᜁ(spr\u2262.ទ);
		this.ᜀ(spr\u2262.ឌ);
		this.ᜀ(spr\u2262.ᜋ);
		this.ᜀ(spr\u2262.ទ);
		this.ᜀ(spr\u2262.ទ);
		this.ᜀ(PdfNamedAction.b("\udc90朗\uf694\ue596\uf698\ue89a\uf29c咽햠莢\uf6a4욦잨\ud8aa趬ﲮ풰솲\udcb4톶", num));
		this.ᜀ(PdfNamedAction.b("튐ﲒ\ue094\ue596\uf098ﺚ\uef9c뾞\uefa0욢튤", num));
		this.ᜀ(PdfNamedAction.b("\udc90朗\uf694\ue596\uf698\ue89a\uf29c咽햠莢\uf6a4욦잨\ud8aa趬ﲮ풰솲\udcb4톶", num));
		this.ᜀ(PdfNamedAction.b("얐\uf292ﶔ\uf896\uf498漢", num));
		this.ᜀ(PdfNamedAction.b("\udc90朗\uf694\ue596\uf698\ue89a\uf29c咽햠莢\uf6a4욦잨\ud8aa趬ﲮ풰솲\udcb4톶", num));
		this.ᜀ(new spr\u2615());
		this.ᜀ(PdfNamedAction.b("\udc90朗\uf694\ue596\uf698\ue89a\uf29c咽햠莢\uf6a4욦잨\ud8aa趬ﲮ풰솲\udcb4톶", num));
		this.ᜀ(PdfNamedAction.b("\udc90朗\uf694\ue596\uf698\ue89a\uf29c咽햠莢\uf6a4욦잨\ud8aa趬ﲮ풰솲\udcb4톶", num));
		this.ᜀ();
		this.ᜀ();
	}

	// Token: 0x04003297 RID: 12951
	private const int ᜀ = -2147483648;

	// Token: 0x04003298 RID: 12952
	private const int ᜁ = 19;

	// Token: 0x04003299 RID: 12953
	private readonly bool ᜂ;

	// Token: 0x0400329A RID: 12954
	private readonly Hashtable ᜃ = new Hashtable();

	// Token: 0x0400329B RID: 12955
	private int ᜄ;
}
