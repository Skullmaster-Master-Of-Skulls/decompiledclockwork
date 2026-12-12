using System;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.Security;

// Token: 0x020006B1 RID: 1713
internal class spr\u243E : sprℓ
{
	// Token: 0x06003221 RID: 12833 RVA: 0x00295A08 File Offset: 0x00294A08
	public bool ᜌ()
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
		return this.ᜌ.ᜐ();
	}

	// Token: 0x06003222 RID: 12834 RVA: 0x00295A50 File Offset: 0x00294A50
	public void ᜀ(bool A_0)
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
		this.ᜌ.ᜅ(A_0);
	}

	// Token: 0x06003223 RID: 12835 RVA: 0x00295A98 File Offset: 0x00294A98
	internal spr\u243E(PdfDocumentBase A_0, PdfSignature A_1, PdfCertificate A_2)
	{
		int num = 19;
		this.ᜌ = new spr\u1C3E();
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uf590ﲒ\uf694", num));
		}
		if (A_1 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\ue290朗\uf294", num));
		}
		if (A_2 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uf290\uf692\ue794\ue396", num));
		}
		this.ᜄ = A_0;
		this.ᜅ = A_1;
		this.ᜆ = A_2;
		A_0.DocumentSaved += this.ᜀ;
		this.ᜌ.ᜁ(new sprỨ(this.ᜀ));
	}

	// Token: 0x06003224 RID: 12836 RVA: 0x00295B48 File Offset: 0x00294B48
	private void ᜋ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 4;
				continue;
			case 2:
				for (;;)
				{
					this.ᜀ();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0057;
					}
				}
				IL_0057:
				if (false)
				{
				}
				num = 3;
				continue;
			case 3:
				goto IL_0065;
			case 4:
				if (true)
				{
				}
				if (this.ᜁ())
				{
					num = 2;
					continue;
				}
				goto IL_0096;
			}
			if (!this.ᜅ.Certificated)
			{
				break;
			}
			num = 0;
		}
		IL_0065:
		IL_0096:
		this.ᜇ();
		this.ᜆ();
		this.ᜅ();
		this.ᜃ();
		this.ᜂ();
	}

	// Token: 0x06003225 RID: 12837 RVA: 0x00295C0C File Offset: 0x00294C0C
	private void ᜊ()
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
		this.ᜄ();
		this.ᜉ();
		this.ᜈ();
	}

	// Token: 0x06003226 RID: 12838 RVA: 0x00295C5C File Offset: 0x00294C5C
	private void ᜉ()
	{
		int num = 9;
		int num2 = 2;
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
				switch (num2)
				{
				case 0:
					return;
				case 1:
					if (true)
					{
					}
					this.ᜌ.ᜁ(PdfNamedAction.b("쮆\ue688\ue88a\uec8cﮎ\uf890ﲒﮔ", num), new sprᡧ(this.ᜅ.LocationInfo));
					num2 = 0;
					continue;
				}
				break;
			}
			if (this.ᜅ.LocationInfo == null)
			{
				break;
			}
			num2 = 1;
		}
	}

	// Token: 0x06003227 RID: 12839 RVA: 0x00295D0C File Offset: 0x00294D0C
	private void ᜈ()
	{
		int num = 16;
		int num2 = 2;
		for (;;)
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
				switch (num2)
				{
				case 0:
					this.ᜌ.ᜁ(PdfNamedAction.b("춍ﾏﲑ\ue093\uf795ﮗ\uee99햛\uf09d욟춡", num), new sprᡧ(this.ᜅ.ContactInfo));
					num2 = 1;
					continue;
				case 1:
					return;
				}
				break;
			}
			if (this.ᜅ.ContactInfo == null)
			{
				break;
			}
			num2 = 0;
		}
	}

	// Token: 0x06003228 RID: 12840 RVA: 0x00295DBC File Offset: 0x00294DBC
	private void ᜇ()
	{
		int num = 0;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜌ.ᜀ(PdfNamedAction.b("⩽勵\uf281\ue183", num), PdfNamedAction.b("\u2d7d\ue97f\ue581", num));
	}

	// Token: 0x06003229 RID: 12841 RVA: 0x00295E28 File Offset: 0x00294E28
	private void ᜆ()
	{
		int num = 10;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜌ.ᜁ(PdfNamedAction.b("욇\ueb89\ue18b\ueb8d", num), new sprᡧ(this.ᜆ.IssuerName));
	}

	// Token: 0x0600322A RID: 12842 RVA: 0x00295E98 File Offset: 0x00294E98
	private void ᜅ()
	{
		int num = 14;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		string text = string.Format(PdfNamedAction.b("좋뒍\ueb8fꊑ꺓\uef95\ue197\ue399\ue59b펝\ued9f욡삣\ueea5\ue0a7잩솫\uddad쎯쾱", num), DateTime.Now);
		this.ᜌ.ᜁ(PdfNamedAction.b("솋", num), new sprᡧ(text));
	}

	// Token: 0x0600322B RID: 12843 RVA: 0x00295F1C File Offset: 0x00294F1C
	private void ᜄ()
	{
		int num = 5;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				return;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					this.ᜌ.ᜁ(PdfNamedAction.b("톂\ue084\ue686愈\ue48a\ue38c", num), new sprᡧ(this.ᜅ.Reason));
					break;
				}
				if (true)
				{
				}
				num2 = 1;
				continue;
			}
			if (this.ᜅ.Reason == null)
			{
				break;
			}
			num2 = 2;
		}
	}

	// Token: 0x0600322C RID: 12844 RVA: 0x00295FCC File Offset: 0x00294FCC
	private void ᜃ()
	{
		int num = 0;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜌ.ᜀ(PdfNamedAction.b("㡽\ue97f\uee81\uf083\ue385慎", num), PdfNamedAction.b("㽽\ue47f\ued81\ue683\ue385ꚇ\uda89\udc8b얍\udd8f솑", num));
	}

	// Token: 0x0600322D RID: 12845 RVA: 0x00296038 File Offset: 0x00295038
	private void ᜂ()
	{
		int num = 8;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜌ.ᜀ(PdfNamedAction.b("햅ﶇ\ue889쪋\ue78dﲏ\ue691\uf193\ue495", num), PdfNamedAction.b("\ue785\uec87\ue889\ue98bꂍ\ue08f撚\uf793\ue595꾗뒙\uf89bﮝ풟쎡잣캥춧캩", num));
	}

	// Token: 0x0600322E RID: 12846 RVA: 0x002960A4 File Offset: 0x002950A4
	private void ᜂ(spr\u24E7 A_0)
	{
		int num = 3;
		uint num2;
		for (;;)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (true)
					{
					}
					if (false)
					{
					}
					A_0.ᜀ(PdfNamedAction.b("꺀삂\uea84\ue986ﶈ\uee8a\ue38cﮎ\ue290뎒", num));
					this.ᜇ = (int)A_0.ᜀ();
					num2 = this.ᜆ.ᜁ() * 2U + 2U;
					int num3 = 3;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_00B3;
						case 1:
							goto IL_00C1;
						case 2:
							num3 = 1;
							continue;
						case 3:
							if (!(this.ᜅ.TimeStampServer == null))
							{
								num3 = 2;
								continue;
							}
							num3 = 0;
							continue;
						}
						break;
					}
					break;
				}
				}
			}
		}
		IL_00B3:
		int num4 = 0;
		goto IL_00C8;
		IL_00C1:
		num4 = 10000;
		IL_00C8:
		int num5 = num4;
		byte[] array = new byte[(ulong)num2 + (ulong)((long)num5)];
		A_0.ᜀ(array);
		this.ᜈ = (int)A_0.ᜀ();
		A_0.ᜀ(PdfNamedAction.b("貀覂", num));
	}

	// Token: 0x0600322F RID: 12847 RVA: 0x002961B0 File Offset: 0x002951B0
	private void ᜁ(spr\u24E7 A_0)
	{
		int num = 2;
		for (;;)
		{
			A_0.ᜀ(PdfNamedAction.b("꽿삁ﶃ\uf285\ued87\ud889\ued8b\ue08d\uf78f\uf791뒓축", num));
			this.ᜉ = (int)A_0.ᜀ();
			int num2 = 0;
			int num3 = 3;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (num2 >= 32)
					{
						num3 = 2;
						continue;
					}
					A_0.ᜀ(PdfNamedAction.b("ꁿ", num));
					num2++;
					num3 = 1;
					continue;
				case 1:
					goto IL_0060;
				case 2:
					goto IL_0094;
				case 3:
					if (true)
					{
					}
					goto IL_0060;
				}
				break;
				IL_0060:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BB;
				default:
					if (false)
					{
					}
					num3 = 0;
					break;
				}
			}
		}
		IL_0094:
		IL_00BB:
		A_0.ᜀ(PdfNamedAction.b("\udd7f辁躃", num));
	}

	// Token: 0x06003230 RID: 12848 RVA: 0x0029628C File Offset: 0x0029528C
	private bool ᜁ()
	{
		int num = 6;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u1C3E spr_u1C3E = spr\u202B.ᜂ(this.ᜄ.Catalog.ᜈ(PdfNamedAction.b("풃\ue385慎\ue789ﾋ", num))) as spr\u1C3E;
		spr\u23E2 spr_u23E = spr\u202B.ᜂ(spr_u1C3E.ᜈ(PdfNamedAction.b("삃\ue985\ueb87잉좋\ude8d", num)));
		spr\u23E2 spr_u23E2 = this.ᜌ;
		return spr_u23E2.Equals(spr_u23E);
	}

	// Token: 0x06003231 RID: 12849 RVA: 0x00296324 File Offset: 0x00295324
	private void ᜀ(spr\u24E7 A_0)
	{
		int num = 7;
		for (;;)
		{
			IL_0009:
			if (true)
			{
			}
			switch (0)
			{
			default:
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0009;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 2:
					{
						spr\u1C3E spr_u1C3E = A_0.ᜂ().Catalog;
						A_0.ᜀ(new spr\u2017(PdfNamedAction.b("힄\ue286\uef88\uee8aﾌ\uea8eﾐ\uf092\uf094", num)));
						A_0.ᜀ(PdfNamedAction.b("\ude84", num));
						A_0.ᜀ(PdfNamedAction.b("름뮆", num));
						A_0.ᜀ(PdfNamedAction.b("ꪄ펆ﮈ\uea8a\ue38cﲎ\uf790ﲒ\ue794殺즘漢\uef9cﺞ철킢", num));
						spr\u1C3E spr_u1C3E2 = new spr\u1C3E();
						int documentPermissions = (int)this.ᜅ.DocumentPermissions;
						spr_u1C3E2.ᜀ(PdfNamedAction.b("펄", num), new spr\u2017(PdfNamedAction.b("뒄ꦆ뮈", num)));
						spr_u1C3E2.ᜀ(PdfNamedAction.b("햄", num), new spr\u22BC(documentPermissions));
						spr_u1C3E2.ᜀ(PdfNamedAction.b("톄ﺆ麗\uee8a", num), new spr\u2017(PdfNamedAction.b("톄\uf586\ue888\ue58aﺌ\ue98eﺐ\ue192\uf894잖\uf898\ue99aﲜ\uf29e튠", num)));
						A_0.ᜀ(spr_u1C3E2);
						A_0.ᜀ(new spr\u2017(PdfNamedAction.b("톄\uf586\ue888\ue58aﺌ\ue98eﺐ\ue192\uf894\uda96ﲘ\uef9a\uf59c\uf09e얠", num)));
						A_0.ᜀ(new spr\u2017(PdfNamedAction.b("솄\ue886\uea88욊즌\udf8e", num)));
						A_0.ᜀ(new spr\u2017(PdfNamedAction.b("톄ﺆ麗\uee8a", num)));
						A_0.ᜀ(new spr\u2017(PdfNamedAction.b("횄\uee86\uee88\ud98a\ue88c\ue98e", num)));
						A_0.ᜀ(new spr\u2017(PdfNamedAction.b("솄\uee86\uee88\uee8aﺌﮎ자\uf292璉\ue296ﲘ", num)));
						int num3 = (int)A_0.ᜀ();
						this.ᜊ = num3;
						A_0.ᜀ(new sprᡧ(new byte[16]));
						spr\u2077 spr_u = new spr\u2077();
						spr_u.ᜃ(new spr\u22BC(num3));
						spr_u.ᜃ(new spr\u22BC(34));
						A_0.ᜀ(new spr\u2017(PdfNamedAction.b("솄\uee86\uee88\uee8aﺌﮎ\udd90ﲒ\uf694\uf696\ued98\uf29a\uf29c\uf19e", num)));
						A_0.ᜀ(spr_u);
						A_0.ᜀ(new spr\u2017(PdfNamedAction.b("솄\uee86\uee88\uee8aﺌﮎ\udc90\uf692\ue194ﾖ\uf698ﾚ", num)));
						A_0.ᜀ(new spr\u2017(PdfNamedAction.b("좄쎆번", num)));
						A_0.ᜀ(new spr\u2017(PdfNamedAction.b("솄\ue686ﶈ\uea8a", num)));
						spr\u1736 spr_u2 = new spr\u1736(spr_u1C3E);
						A_0.ᜀ(PdfNamedAction.b("ꖄ", num));
						A_0.ᜀ(spr_u2);
						A_0.ᜀ(PdfNamedAction.b("뮄릆", num));
						A_0.ᜀ(PdfNamedAction.b("름뮆", num));
						A_0.ᜀ(new spr\u2017(PdfNamedAction.b("톄\uf586\ue888\ue58aﺌ\ue98eﺐ\ue192\uf894잖\uf898\ue99aﲜ\uf29e튠", num)));
						spr_u1C3E2 = new spr\u1C3E();
						spr_u1C3E2.ᜀ(PdfNamedAction.b("펄", num), new spr\u2017(PdfNamedAction.b("뒄ꦆ뮈", num)));
						spr\u2077 spr_u3 = new spr\u2077();
						spr_u3.ᜃ(new sprᡧ(this.ᜅ.Field.Name));
						spr_u1C3E2.ᜀ(PdfNamedAction.b("쎄\uee86\uec88\ue78a\ue98cﲎ", num), spr_u3);
						spr_u1C3E2.ᜀ(PdfNamedAction.b("톄ﺆ麗\uee8a", num), new spr\u2017(PdfNamedAction.b("톄\uf586\ue888\ue58aﺌ\ue98eﺐ\ue192\uf894잖\uf898\ue99aﲜ\uf29e튠", num)));
						spr_u1C3E2.ᜀ(PdfNamedAction.b("쒄\ue486ﶈ\ue28a\ue28c\ue18e", num), new spr\u2017(PdfNamedAction.b("첄\ue986\uea88\ue78a\uf88c\ueb8e\uf490", num)));
						A_0.ᜀ(spr_u1C3E2);
						A_0.ᜀ(new spr\u2017(PdfNamedAction.b("톄\uf586\ue888\ue58aﺌ\ue98eﺐ\ue192\uf894\uda96ﲘ\uef9a\uf59c\uf09e얠", num)));
						A_0.ᜀ(new spr\u2017(PdfNamedAction.b("쎄\uee86\uec88\ue78a\ue98c슎햐쎒", num)));
						A_0.ᜀ(new spr\u2017(PdfNamedAction.b("톄ﺆ麗\uee8a", num)));
						A_0.ᜀ(new spr\u2017(PdfNamedAction.b("횄\uee86\uee88\ud98a\ue88c\ue98e", num)));
						A_0.ᜀ(new spr\u2017(PdfNamedAction.b("솄\uee86\uee88\uee8aﺌﮎ자\uf292璉\ue296ﲘ", num)));
						num3 = (int)A_0.ᜀ();
						this.ᜋ = num3;
						A_0.ᜀ(new sprᡧ(new byte[16]));
						spr_u = new spr\u2077();
						spr_u.ᜃ(new spr\u22BC(num3));
						spr_u.ᜃ(new spr\u22BC(34));
						A_0.ᜀ(new spr\u2017(PdfNamedAction.b("솄\uee86\uee88\uee8aﺌﮎ\udd90ﲒ\uf694\uf696\ued98\uf29a\uf29c\uf19e", num)));
						A_0.ᜀ(spr_u);
						A_0.ᜀ(new spr\u2017(PdfNamedAction.b("솄\uee86\uee88\uee8aﺌﮎ\udc90\uf692\ue194ﾖ\uf698ﾚ", num)));
						A_0.ᜀ(new spr\u2017(PdfNamedAction.b("좄쎆번", num)));
						A_0.ᜀ(new spr\u2017(PdfNamedAction.b("솄\ue686ﶈ\uea8a", num)));
						A_0.ᜀ(PdfNamedAction.b("ꖄ", num));
						A_0.ᜀ(new spr\u1736(spr_u1C3E));
						A_0.ᜀ(PdfNamedAction.b("뮄릆", num));
						A_0.ᜀ(PdfNamedAction.b("\ud884", num));
						A_0.ᜀ(PdfNamedAction.b("ꖄ", num));
						num2 = 0;
						continue;
					}
					}
					if (!this.ᜁ())
					{
						return;
					}
					num2 = 2;
				}
				break;
			}
			}
		}
	}

	// Token: 0x06003232 RID: 12850 RVA: 0x00296870 File Offset: 0x00295870
	private void ᜀ(object A_0, sprᨰ A_1)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			bool flag;
			for (;;)
			{
				byte[] array;
				spr\u256B spr_u256B2;
				byte[] array3;
				byte[] array4;
				switch (num2)
				{
				case 0:
					num2 = 3;
					continue;
				case 1:
					goto IL_01D8;
				case 2:
					goto IL_0156;
				case 3:
					if (this.ᜁ())
					{
						goto IL_0127;
					}
					goto IL_01F1;
				case 4:
					goto IL_0072;
				case 5:
				{
					string text = sprᡧ.ᜁ(array);
					spr\u256B spr_u256B = A_1.ᜀ();
					spr_u256B.ᜁ(spr_u256B.ᜄ() - 1L);
					A_1.ᜀ().ᜀ(text);
					int num3 = (this.ᜈ - (int)A_1.ᜀ().ᜄ()) / 2;
					A_1.ᜀ().ᜀ(sprᡧ.ᜁ(new byte[num3]));
					A_1.ᜀ().ᜀ(PdfNamedAction.b("늋", num));
					num2 = 1;
					continue;
				}
				case 6:
					if (this.ᜅ.Certificated)
					{
						num2 = 0;
						continue;
					}
					goto IL_01F1;
				case 7:
				{
					spr\u2425 spr_u = new spr\u2425();
					byte[] array2 = spr_u.ᜀ(A_1.ᜀ().ᜆ());
					A_1.ᜀ().ᜁ((long)this.ᜊ);
					A_1.ᜀ().ᜀ(new sprᡧ(array2));
					spr_u = new spr\u2425();
					array2 = spr_u.ᜀ(this.ᜅ.Field.Page as PdfNewPage);
					A_1.ᜀ().ᜁ((long)this.ᜋ);
					A_1.ᜀ().ᜀ(new sprᡧ(array2));
					num2 = 9;
					continue;
				}
				case 9:
					goto IL_01F1;
				case 10:
					if (array != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0420;
				case 11:
				{
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					flag = this.ᜄ.Security.Enabled;
					this.ᜄ.Security.Enabled = false;
					spr_u256B2 = A_1.ᜀ();
					array3 = new byte[this.ᜇ];
					int num4 = (int)A_1.ᜀ().ᜅ() - this.ᜈ;
					array4 = new byte[num4];
					string text2 = PdfNamedAction.b("벋꺍", num);
					string text3 = this.ᜇ.ToString() + PdfNamedAction.b("겋", num);
					string text4 = this.ᜈ.ToString() + PdfNamedAction.b("겋", num);
					string text5 = num4.ToString();
					int num5 = this.ᜀ(spr_u256B2, text2, this.ᜉ);
					num5 = this.ᜀ(spr_u256B2, text3, num5);
					num5 = this.ᜀ(spr_u256B2, text4, num5);
					this.ᜀ(A_1.ᜀ(), text5, num5);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0127;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				}
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 11;
				continue;
				IL_0127:
				num2 = 7;
				continue;
				IL_01F1:
				Stream stream = spr_u256B2.ᜂ();
				spr_u256B2.ᜁ(0L);
				stream.Read(array3, 0, array3.Length);
				spr_u256B2.ᜁ((long)this.ᜈ);
				stream.Read(array4, 0, array4.Length);
				byte[][] array5 = new byte[][] { array3, array4 };
				byte[] array6 = this.ᜆ.ᜀ(array5);
				sprᡧ sprᡧ = new sprᡧ(array6);
				A_1.ᜀ().ᜁ((long)this.ᜇ);
				A_1.ᜀ().ᜀ(sprᡧ.ᜀ(spr_u256B2.ᜆ()));
				byte[] array7 = new byte[array3.Length + array4.Length];
				array3.CopyTo(array7, 0);
				array4.CopyTo(array7, array3.Length);
				array = this.ᜀ(array7);
				num2 = 10;
			}
			IL_0072:
			throw new ArgumentNullException(PdfNamedAction.b("ﾋ\ueb8dﺏ\uf691\uf193\ue495", num));
			IL_0156:
			throw new ArgumentNullException(PdfNamedAction.b("\ue98b", num));
			IL_01D8:
			IL_0420:
			this.ᜄ.Security.Enabled = flag;
			return;
		}
		}
	}

	// Token: 0x06003233 RID: 12851 RVA: 0x00296CB0 File Offset: 0x00295CB0
	private int ᜀ(spr\u256B A_0, string A_1, int A_2)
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
		byte[] bytes = Encoding.UTF8.GetBytes(A_1);
		A_0.ᜁ((long)A_2);
		Stream stream = A_0.ᜂ();
		stream.Write(bytes, 0, bytes.Length);
		return A_2 + A_1.Length;
	}

	// Token: 0x06003234 RID: 12852 RVA: 0x00296D1C File Offset: 0x00295D1C
	private void ᜀ()
	{
		int num = 3;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		spr\u1C3E spr_u1C3E = new spr\u1C3E();
		spr\u1C3E spr_u1C3E2 = new spr\u1C3E();
		spr\u2077 spr_u = new spr\u2077();
		int documentPermissions = (int)this.ᜅ.DocumentPermissions;
		spr_u1C3E.ᜀ(PdfNamedAction.b("힀", num), new spr\u2017(PdfNamedAction.b("낀궂랄", num)));
		spr_u1C3E.ᜀ(PdfNamedAction.b("톀", num), new spr\u22BC(documentPermissions));
		spr_u1C3E.ᜀ(PdfNamedAction.b("햀廒\uf584\ue286", num), new spr\u2017(PdfNamedAction.b("햀\uf182\ue484\ue986愈\ued8a\ue28cﶎﲐ쎒\uf494\ue596\uf898\uf69a\uee9c", num)));
		spr_u1C3E2.ᜀ(PdfNamedAction.b("햀\uf182\ue484\ue986愈\ued8a\ue28cﶎﲐ\ude92\uf094\ue396\uf198\uf49a列", num), new spr\u2017(PdfNamedAction.b("얀\uec82\ue684쪆춈\udb8a", num)));
		spr_u1C3E2.ᜀ(PdfNamedAction.b("햀廒\uf584\ue286", num), new spr\u2017(PdfNamedAction.b("튀\uea82\ue284햆\uec88\ued8a", num)));
		spr_u1C3E2.ᜀ(PdfNamedAction.b("햀\uf182\ue484\ue986愈\ued8a\ue28cﶎﲐ쎒\uf494\ue596\uf898\uf69a\uee9c", num), spr_u1C3E);
		spr_u.ᜃ(spr_u1C3E2);
		this.ᜌ.ᜁ(PdfNamedAction.b("펀\ue682\ue384\ue286ﮈ\uee8a\ue38c\uec8e\uf490", num), spr_u);
	}

	// Token: 0x06003235 RID: 12853 RVA: 0x00296E6C File Offset: 0x00295E6C
	private byte[] ᜀ(byte[] A_0)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			WebResponse response;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					if (A_0 == null)
					{
						num2 = 7;
						continue;
					}
					WebRequest webRequest = WebRequest.Create(this.ᜅ.TimeStampServer);
					SHA1 sha = SHA1.Create();
					webRequest.ContentType = PdfNamedAction.b("\ue583\uf685\uf887\ue689\ue58b\ued8d\uf18f\ue691ﶓ秊\uf697떙\ue89b\uf79d춟잡힣튥즧잩\udcab莭솯잱톳쒵솷", num);
					webRequest.Method = PdfNamedAction.b("풃즅\udb87\ude89", num);
					byte[] array = sha.ComputeHash(A_0);
					webRequest.ContentLength = 41L;
					Stream requestStream = webRequest.GetRequestStream();
					this.ᜀ(array, requestStream);
					requestStream.Close();
					response = webRequest.GetResponse();
					string text = response.ContentType.ToUpper();
					goto IL_0141;
				}
				case 1:
					num2 = 6;
					continue;
				case 2:
					num2 = 0;
					continue;
				case 4:
					goto IL_00C0;
				case 5:
				{
					string text;
					if (!(text == PdfNamedAction.b("얃횅\ud887욉얋춍톏욑\udd93\ud995횗떙좛힝\ued9f\ue7a1\uf7a3\uf2a5\ue9a7\ue7a9ﲫ莭\ue2af\uf7b1\ue7b3\ue6b5\uf7b7\uf4b9\uefbb\ufbbd", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_019F;
				}
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0141;
					default:
					{
						if (false)
						{
						}
						string text;
						if (text == PdfNamedAction.b("얃횅\ud887욉얋춍톏욑\udd93\ud995횗떙좛힝\ued9f\ue7a1\uf7a3\uf2a5\ue9a7\ue7a9ﲫ莭\ue2af\uf7b1\ue4b3蝹\ue1b7", num))
						{
							num2 = 4;
							continue;
						}
						goto IL_01D4;
					}
					}
					break;
				case 7:
					goto IL_019D;
				}
				if (true)
				{
				}
				if (!(this.ᜅ.TimeStampServer == null))
				{
					num2 = 2;
					continue;
				}
				goto IL_01D2;
				IL_0141:
				num2 = 5;
			}
			IL_00C0:
			goto IL_019F;
			IL_019D:
			goto IL_01D2;
			IL_019F:
			Stream responseStream = response.GetResponseStream();
			int num3 = (int)response.ContentLength;
			byte[] array2 = new byte[num3];
			responseStream.Read(array2, 0, num3);
			responseStream.Close();
			return array2;
			IL_01D2:
			return null;
			IL_01D4:
			return null;
		}
		}
	}

	// Token: 0x06003236 RID: 12854 RVA: 0x00297050 File Offset: 0x00296050
	private int ᜀ(byte[] A_0, Stream A_1)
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
		byte[] array = new byte[]
		{
			48, 39, 2, 1, 1, 48, 31, 48, 7, 6,
			5, 43, 14, 3, 2, 26, 4, 20
		};
		byte[] array2 = new byte[] { 1, 1, byte.MaxValue };
		A_1.Write(array, 0, array.Length);
		A_1.Write(A_0, 0, A_0.Length);
		A_1.Write(array2, 0, array2.Length);
		return array.Length + A_0.Length + array2.Length;
	}

	// Token: 0x06003237 RID: 12855 RVA: 0x002970E0 File Offset: 0x002960E0
	private void ᜀ(object A_0, spr\u2353 A_1)
	{
		bool flag;
		for (;;)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					flag = this.ᜄ.Security.Enabled;
					this.ᜌ.ᜃ(flag);
					this.ᜋ();
					this.ᜊ();
					this.ᜄ.Security.Enabled = false;
					this.ᜂ(A_1.ᜀ());
					this.ᜁ(A_1.ᜀ());
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00D0;
						case 1:
							if (this.ᜅ.Certificated)
							{
								num = 2;
								continue;
							}
							goto IL_00D2;
						case 2:
							this.ᜀ(A_1.ᜀ());
							if (true)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
				}
			}
		}
		IL_00D0:
		IL_00D2:
		this.ᜄ.Security.Enabled = flag;
	}

	// Token: 0x06003238 RID: 12856 RVA: 0x002971D0 File Offset: 0x002961D0
	spr\u23E2 sprℓ.ᜍ()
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
		return this.ᜌ;
	}

	// Token: 0x040027B2 RID: 10162
	private const string ᜀ = "Sig";

	// Token: 0x040027B3 RID: 10163
	private const string ᜁ = "adbe.pkcs7.detached";

	// Token: 0x040027B4 RID: 10164
	private const string ᜂ = "DocMDP";

	// Token: 0x040027B5 RID: 10165
	private const string ᜃ = "TransformParams";

	// Token: 0x040027B6 RID: 10166
	private PdfDocumentBase ᜄ;

	// Token: 0x040027B7 RID: 10167
	private PdfSignature ᜅ;

	// Token: 0x040027B8 RID: 10168
	private PdfCertificate ᜆ;

	// Token: 0x040027B9 RID: 10169
	private int ᜇ;

	// Token: 0x040027BA RID: 10170
	private int ᜈ;

	// Token: 0x040027BB RID: 10171
	private int ᜉ;

	// Token: 0x040027BC RID: 10172
	private int ᜊ;

	// Token: 0x040027BD RID: 10173
	private int ᜋ;

	// Token: 0x040027BE RID: 10174
	private spr\u1C3E ᜌ;
}
