using System;
using System.Collections;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base.Zip;
using Spire.Pdf.General.Paper.Base.Zip.Enums;

// Token: 0x02000C85 RID: 3205
internal class spr\u19E3
{
	// Token: 0x06006324 RID: 25380 RVA: 0x004E7CF0 File Offset: 0x004E6CF0
	public DateTime \u1737()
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
		return this.ᜁ.ToLocalTime();
	}

	// Token: 0x06006325 RID: 25381 RVA: 0x004E7D38 File Offset: 0x004E6D38
	public void ᜀ(DateTime A_0)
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
		this.ᜂ = this.ᜁ.ToUniversalTime();
		this.\u1719 = true;
	}

	// Token: 0x06006326 RID: 25382 RVA: 0x004E7D94 File Offset: 0x004E6D94
	private int ᜍ()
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
		return this.ᜠ.\u171E();
	}

	// Token: 0x06006327 RID: 25383 RVA: 0x004E7DDC File Offset: 0x004E6DDC
	public DateTime \u1715()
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
		return this.ᜂ;
	}

	// Token: 0x06006328 RID: 25384 RVA: 0x004E7E20 File Offset: 0x004E6E20
	public DateTime \u1714()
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

	// Token: 0x06006329 RID: 25385 RVA: 0x004E7E64 File Offset: 0x004E6E64
	public DateTime \u1733()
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
		return this.ᜄ;
	}

	// Token: 0x0600632A RID: 25386 RVA: 0x004E7EA8 File Offset: 0x004E6EA8
	public void ᜁ(DateTime A_0, DateTime A_1, DateTime A_2)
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
		this.ᜅ = true;
		this.ᜄ = A_0.ToUniversalTime();
		this.ᜃ = A_1.ToUniversalTime();
		this.ᜂ = A_2.ToUniversalTime();
		this.ᜁ = this.ᜂ;
		this.ᜆ = true;
		this.\u1719 = true;
	}

	// Token: 0x0600632B RID: 25387 RVA: 0x004E7F2C File Offset: 0x004E6F2C
	[Obsolete("Please use method SetEntryTimes(DateTime,DateTime,DateTime)")]
	public void ᜀ(DateTime A_0, DateTime A_1, DateTime A_2)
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
		this.ᜁ(A_0, A_1, A_2);
	}

	// Token: 0x0600632C RID: 25388 RVA: 0x004E7F70 File Offset: 0x004E6F70
	public bool ᜨ()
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
		return this.ᜆ;
	}

	// Token: 0x0600632D RID: 25389 RVA: 0x004E7FB4 File Offset: 0x004E6FB4
	public void ᜅ(bool A_0)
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
		this.ᜆ = A_0;
		this.\u1719 = true;
	}

	// Token: 0x0600632E RID: 25390 RVA: 0x004E8000 File Offset: 0x004E7000
	public bool ᜥ()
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
		return this.ᜇ;
	}

	// Token: 0x0600632F RID: 25391 RVA: 0x004E8044 File Offset: 0x004E7044
	public void ᜆ(bool A_0)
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
		this.ᜇ = A_0;
		this.\u1719 = true;
	}

	// Token: 0x06006330 RID: 25392 RVA: 0x004E8090 File Offset: 0x004E7090
	public ZipEntryTimestamp \u171A()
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
		return this.\u1736;
	}

	// Token: 0x06006331 RID: 25393 RVA: 0x004E80D4 File Offset: 0x004E70D4
	public FileAttributes ᜪ()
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
		return (FileAttributes)this.\u173A;
	}

	// Token: 0x06006332 RID: 25394 RVA: 0x004E8118 File Offset: 0x004E7118
	public void ᜀ(FileAttributes A_0)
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
		this.\u173A = (int)A_0;
		this.\u1738 = 45;
		this.\u1719 = true;
	}

	// Token: 0x06006333 RID: 25395 RVA: 0x004E816C File Offset: 0x004E716C
	public bool ᜧ()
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
		return this.ᜉ;
	}

	// Token: 0x06006334 RID: 25396 RVA: 0x004E81B0 File Offset: 0x004E71B0
	public void ᜇ(bool A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007B;
				default:
					goto IL_005C;
				}
				break;
			case 2:
				return;
			case 3:
				if (this.ᜉ)
				{
					goto IL_007B;
				}
				return;
			case 4:
				this.ᜀ(0);
				num = 1;
				continue;
			}
			if (A_0 == this.ᜉ)
			{
				num = 2;
				continue;
			}
			this.ᜉ = A_0;
			num = 3;
			continue;
			IL_007B:
			if (true)
			{
			}
			num = 4;
		}
		return;
		IL_005C:
		if (false)
		{
		}
	}

	// Token: 0x06006335 RID: 25397 RVA: 0x004E8258 File Offset: 0x004E7258
	internal string ᜬ()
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
		return this.ᜊ;
	}

	// Token: 0x06006336 RID: 25398 RVA: 0x004E829C File Offset: 0x004E729C
	public string \u171E()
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
		return this.ᜋ;
	}

	// Token: 0x06006337 RID: 25399 RVA: 0x004E82E0 File Offset: 0x004E72E0
	public void ᜋ(string A_0)
	{
		int num = 6;
		int num2 = 4;
		string text;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 6;
				continue;
			case 1:
				if (this.ᜋ == text)
				{
					num2 = 8;
					continue;
				}
				num2 = 7;
				continue;
			case 2:
				goto IL_00EF;
			case 3:
				this.ᜠ.ᜎ();
				num2 = 5;
				continue;
			case 5:
				goto IL_00CC;
			case 6:
				if (A_0.Length == 0)
				{
					num2 = 2;
					continue;
				}
				text = spr\u19E3.ᜂ(A_0, null);
				num2 = 1;
				continue;
			case 7:
				if (this.ᜠ.ᜮ().Contains(text))
				{
					num2 = 9;
					continue;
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
					this.ᜋ = text;
					break;
				}
				num2 = 10;
				continue;
			case 8:
				return;
			case 9:
				goto IL_00A0;
			case 10:
				if (this.ᜠ != null)
				{
					num2 = 3;
					continue;
				}
				goto IL_0173;
			}
			if (A_0 == null)
			{
				goto IL_00A2;
			}
			if (true)
			{
			}
			num2 = 0;
		}
		IL_00A0:
		throw new spr\u2263(string.Format(PdfNamedAction.b("잃\ue785\ue687\ue489\ue38b揄낏\ue091\uf193\uf895聯\uf799鍊뺝\udb9f銡\ud9a3蚥\udca7얩貫햭膯쾱辳隵\ud9b7풹鲻\udbbd꺿뛁뛃뿅\ue8c7\ua8c9뗋\ueecd\ua4cf뫑뗓ꋕ\uf8d7듙뷛돝藟싡藣諥髧迩跫諭觯틱釳軵釷觹裻跽\u20ff欁樃★簇戉椋⸍焏怑眓縕焗氙礛〝", num), this.ᜋ, text));
		IL_00A2:
		throw new spr\u2263(PdfNamedAction.b("킃\uee85\ued87ꪉ쪋\ue78dﲏ\uf791\uda93\uf795\uf597ﾙ벛\uf39d햟톡킣蚥쪧쾩貫삭\udfaf\udcb1钳펵햷쪹좻잽\ue0bfꏁ\uaac3ꋅ\ue8c7\ua4c9ꏋꃍ﷏병ꇓ뫕듗\uf4d9", num));
		IL_00CC:
		goto IL_0173;
		IL_00EF:
		goto IL_00A2;
		IL_0173:
		this.\u1719 = true;
	}

	// Token: 0x06006338 RID: 25400 RVA: 0x004E8468 File Offset: 0x004E7468
	public Stream \u1734()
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
		return this.ᜮ;
	}

	// Token: 0x06006339 RID: 25401 RVA: 0x004E84AC File Offset: 0x004E74AC
	public void ᜇ(Stream A_0)
	{
		int num = 5;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (this.ᜪ == ZipEntrySource.Stream)
			{
				this.ᜰ = true;
				this.ᜮ = A_0;
				return;
			}
			break;
		}
		if (true)
		{
		}
		throw new spr\u2263(PdfNamedAction.b("\uda82\uea84\uf286ꦈ\ue68a\uf88cﲎ\ue590뎒ﮔ\uf896\ued98뮚\uee9c爵햠莢톤쾦첨讪쒬솮솰욲솴鞶쪸쾺쾼\udabeꃀ껂\ue5c4ꇆꛈ맊\uedcc믎말뫒ꛔ\uf7d6菘닚규髞迠韢韤黦쟨", num));
	}

	// Token: 0x0600633A RID: 25402 RVA: 0x004E8520 File Offset: 0x004E7520
	public bool ᜏ()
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
		return this.ᜰ;
	}

	// Token: 0x0600633B RID: 25403 RVA: 0x004E8564 File Offset: 0x004E7564
	public ZipEntrySource \u1716()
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
		return this.ᜪ;
	}

	// Token: 0x0600633C RID: 25404 RVA: 0x004E85A8 File Offset: 0x004E75A8
	public short \u1736()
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
		return this.ᜌ;
	}

	// Token: 0x0600633D RID: 25405 RVA: 0x004E85EC File Offset: 0x004E75EC
	public string \u171D()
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
		return this.ᜏ;
	}

	// Token: 0x0600633E RID: 25406 RVA: 0x004E8630 File Offset: 0x004E7630
	public void ᜇ(string A_0)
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
		this.ᜏ = A_0;
		this.\u1719 = true;
	}

	// Token: 0x0600633F RID: 25407 RVA: 0x004E867C File Offset: 0x004E767C
	public NullableBool ᜯ()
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
		return this.\u1733;
	}

	// Token: 0x06006340 RID: 25408 RVA: 0x004E86C0 File Offset: 0x004E76C0
	public NullableBool ᜩ()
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
		return this.\u1734;
	}

	// Token: 0x06006341 RID: 25409 RVA: 0x004E8704 File Offset: 0x004E7704
	public short \u171B()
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
		return this.ᜍ;
	}

	// Token: 0x06006342 RID: 25410 RVA: 0x004E8748 File Offset: 0x004E7748
	public short \u1718()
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
		return this.ᜎ;
	}

	// Token: 0x06006343 RID: 25411 RVA: 0x004E878C File Offset: 0x004E778C
	public void ᜀ(short A_0)
	{
		int num = 5;
		int num2 = 8;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				if (this.\u171B)
				{
					num2 = 2;
					continue;
				}
				goto IL_0123;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009C;
				default:
					if (false)
					{
					}
					if (A_0 != 8)
					{
						num2 = 3;
						continue;
					}
					goto IL_0054;
				}
				break;
			case 2:
				goto IL_00D9;
			case 3:
				goto IL_0114;
			case 4:
				num2 = 0;
				continue;
			case 5:
				if (A_0 != 0)
				{
					num2 = 9;
					continue;
				}
				goto IL_0054;
			case 6:
				if (this.ᜪ == ZipEntrySource.ZipFile)
				{
					num2 = 4;
					continue;
				}
				goto IL_0123;
			case 7:
				return;
			case 9:
				goto IL_009C;
			}
			if (A_0 == this.ᜎ)
			{
				num2 = 7;
				continue;
			}
			num2 = 5;
			continue;
			IL_0054:
			num2 = 6;
			continue;
			IL_009C:
			num2 = 1;
		}
		return;
		IL_00D9:
		throw new InvalidOperationException(PdfNamedAction.b("삂\ue484\ue986\ue788\ue48a歷꾎\uf290ﮒ\uf494練ﺘﺚ붜ﲞ캠캢햤햦첨\ud8aa\udeac욮\udeb0\uddb2閴\udab6\udcb8쾺햼킾ꗀ\ue3c2\uaac4꧆\ue9c8껊ꏌ곎ꏐ\uaad2ꗔꏖ볘뿚\ufddc뫞迠韢韤軦賨飪췬鷮铰鋲釴ퟶ鿸觺鋼鋾℀戂眄搆愈戊笌樎成㴒", num));
		IL_0114:
		throw new InvalidOperationException(PdfNamedAction.b("횂\ueb84\uf486ﲈﮊﶌ\ue08e\ue390\ue792\uf094\uf396릘\uf89a\uf29c\uf29e토톢삤풦\udaa8슪슬솮醰\udeb2킴쎶톸풺\ud9bc醾\ue1c0郂뗄ꋆ\uaac8ꋊꯌ뛎\uf1d0\uebd2\uf5d4룖ꯘﯚ\ueddc\uf1de", num));
		IL_0123:
		this.ᜎ = A_0;
		this.ᜉ = this.ᜎ == 0;
		this.\u171A = true;
	}

	// Token: 0x06006344 RID: 25412 RVA: 0x004E88DC File Offset: 0x004E78DC
	public long ᜐ()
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
		return this.\u1712;
	}

	// Token: 0x06006345 RID: 25413 RVA: 0x004E8920 File Offset: 0x004E7920
	public long ᜢ()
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
		return this.\u1714;
	}

	// Token: 0x06006346 RID: 25414 RVA: 0x004E8964 File Offset: 0x004E7964
	public double \u1738()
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
			if (true)
			{
			}
			if (this.ᜢ() != 0L)
			{
				return 100.0 * (1.0 - 1.0 * (double)this.ᜐ() / (1.0 * (double)this.ᜢ()));
			}
			break;
		}
		return 0.0;
	}

	// Token: 0x06006347 RID: 25415 RVA: 0x004E89EC File Offset: 0x004E79EC
	public int ᜱ()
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
		return this.\u1717;
	}

	// Token: 0x06006348 RID: 25416 RVA: 0x004E8A30 File Offset: 0x004E7A30
	public bool \u173B()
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
		return this.ᜐ;
	}

	// Token: 0x06006349 RID: 25417 RVA: 0x004E8A74 File Offset: 0x004E7A74
	public bool \u171C()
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
		return this.ᜣ() != EncryptionAlgorithm.None;
	}

	// Token: 0x0600634A RID: 25418 RVA: 0x004E8ABC File Offset: 0x004E7ABC
	public EncryptionAlgorithm ᜣ()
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
		return this.ᜫ;
	}

	// Token: 0x0600634B RID: 25419 RVA: 0x004E8B00 File Offset: 0x004E7B00
	public void ᜀ(EncryptionAlgorithm A_0)
	{
		int num = 5;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00AC;
			case 1:
				goto IL_0067;
			case 2:
				if (this.ᜪ == ZipEntrySource.ZipFile)
				{
					num2 = 6;
					continue;
				}
				goto IL_0100;
			case 4:
				if (this.\u171B)
				{
					num2 = 1;
					continue;
				}
				goto IL_0100;
			case 5:
				return;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0092;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 4;
					continue;
				}
				break;
			case 7:
				if (A_0 == EncryptionAlgorithm.Unsupported)
				{
					num2 = 0;
					continue;
				}
				num2 = 2;
				continue;
			}
			if (A_0 == this.ᜫ)
			{
				num2 = 5;
				continue;
			}
			IL_0092:
			num2 = 7;
		}
		return;
		IL_0067:
		throw new InvalidOperationException(PdfNamedAction.b("\uda82\uea84\uf286ꦈ\ue88a\uec8c\ue18eﾐﲒ\ue194랖滛\uf39aﲜ\uf19e욠욢薤펦솨캪趬쪮\udfb0킲잴캶즸쾺풼킾꿀\ue3c2\ua8c4ꋆ뷈ꏊꋌꯎ\uf1d0볒믔\uf7d6볘뗚뻜귞飠鏢釤苦跨쯪裬臮藰臲鳴鋶諸\udbfa迼髾怀朂┄愆笈搊怌⼎瀐愒瘔编瀘洚砜氞༠", num));
		IL_00AC:
		throw new InvalidOperationException(PdfNamedAction.b("\uda82\uea84\uf286ꦈ\ue68a\uec8c\uf68e놐ﶒ杖\ue396릘\ue89a\uf89c\ueb9e膠\ue6a2쮤쒦\udba8튪\uddac\udbae\ud8b0\udcb2\udbb4鞶춸풺鶼쮾\ua9c0ꋂ뇄\ue7c6뿈\uaacaꇌ뫎듐\ufdd2", num));
		IL_0100:
		this.ᜫ = A_0;
		this.\u171A = true;
	}

	// Token: 0x0600634C RID: 25420 RVA: 0x004E8C1C File Offset: 0x004E7C1C
	public void ᜈ(string A_0)
	{
		for (;;)
		{
			this.ᜩ = A_0;
			if (true)
			{
			}
			int num = 7;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					if (!this.\u171B)
					{
						num = 2;
						continue;
					}
					goto IL_005C;
				case 2:
					this.\u171A = true;
					num = 3;
					continue;
				case 3:
					goto IL_005C;
				case 4:
					goto IL_005A;
				case 5:
					num = 1;
					continue;
				case 6:
					this.ᜫ = EncryptionAlgorithm.PkzipWeak;
					num = 0;
					continue;
				case 7:
					if (this.ᜩ == null)
					{
						num = 4;
						continue;
					}
					num = 8;
					continue;
				case 8:
					if (this.ᜪ == ZipEntrySource.ZipFile)
					{
						num = 5;
						continue;
					}
					goto IL_005C;
				case 9:
					if (this.ᜣ() == EncryptionAlgorithm.None)
					{
						num = 6;
						continue;
					}
					return;
				}
				break;
				IL_005C:
				num = 9;
			}
		}
		for (;;)
		{
			IL_005A:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_00AC;
			}
		}
		IL_00AC:
		if (false)
		{
		}
		this.ᜫ = EncryptionAlgorithm.None;
	}

	// Token: 0x0600634D RID: 25421 RVA: 0x004E8D40 File Offset: 0x004E7D40
	public bool ᜎ()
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
		return this.ᜤ() == ExtractExistingFileAction.OverwriteSilently;
	}

	// Token: 0x0600634E RID: 25422 RVA: 0x004E8D84 File Offset: 0x004E7D84
	public void ᜃ(bool A_0)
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
		this.ᜀ(A_0 ? ExtractExistingFileAction.OverwriteSilently : ExtractExistingFileAction.Throw);
	}

	// Token: 0x0600634F RID: 25423 RVA: 0x004E8DD0 File Offset: 0x004E7DD0
	[CompilerGenerated]
	public ExtractExistingFileAction ᜤ()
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
		return this.ᝀ;
	}

	// Token: 0x06006350 RID: 25424 RVA: 0x004E8E14 File Offset: 0x004E7E14
	[CompilerGenerated]
	public void ᜀ(ExtractExistingFileAction A_0)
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
		this.ᝀ = A_0;
	}

	// Token: 0x06006351 RID: 25425 RVA: 0x004E8E58 File Offset: 0x004E7E58
	[CompilerGenerated]
	public ZipErrorAction \u1717()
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
		return this.ᝁ;
	}

	// Token: 0x06006352 RID: 25426 RVA: 0x004E8E9C File Offset: 0x004E7E9C
	[CompilerGenerated]
	public void ᜀ(ZipErrorAction A_0)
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
		this.ᝁ = A_0;
	}

	// Token: 0x06006353 RID: 25427 RVA: 0x004E8EE0 File Offset: 0x004E7EE0
	public bool \u173A()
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
		return !this.\u171C;
	}

	// Token: 0x06006354 RID: 25428 RVA: 0x004E8F24 File Offset: 0x004E7F24
	[CompilerGenerated]
	public ReReadApprovalCallback \u1719()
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
		return this.ᝂ;
	}

	// Token: 0x06006355 RID: 25429 RVA: 0x004E8F68 File Offset: 0x004E7F68
	[CompilerGenerated]
	public void ᜀ(ReReadApprovalCallback A_0)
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
		this.ᝂ = A_0;
	}

	// Token: 0x06006356 RID: 25430 RVA: 0x004E8FAC File Offset: 0x004E7FAC
	[CompilerGenerated]
	public WantCompressionCallback ᜰ()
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
		return this.ᝃ;
	}

	// Token: 0x06006357 RID: 25431 RVA: 0x004E8FF0 File Offset: 0x004E7FF0
	[CompilerGenerated]
	public void ᜀ(WantCompressionCallback A_0)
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
		this.ᝃ = A_0;
	}

	// Token: 0x06006358 RID: 25432 RVA: 0x004E9034 File Offset: 0x004E8034
	public bool ᜑ()
	{
		int num = 9;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return this.\u171E == Encoding.GetEncoding(PdfNamedAction.b("튆\udd88춊ꂌ랎", num));
	}

	// Token: 0x06006359 RID: 25433 RVA: 0x004E9094 File Offset: 0x004E8094
	public void ᜁ(bool A_0)
	{
		int num = 18;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.\u171E = (A_0 ? Encoding.GetEncoding(PdfNamedAction.b("얏욑튓뮕ꂗ", num)) : sprᮏ.ᜀ);
	}

	// Token: 0x0600635A RID: 25434 RVA: 0x004E9100 File Offset: 0x004E8100
	public Encoding \u1735()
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
		return this.\u171E;
	}

	// Token: 0x0600635B RID: 25435 RVA: 0x004E9144 File Offset: 0x004E8144
	public void ᜀ(Encoding A_0)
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
		this.\u171E = A_0;
	}

	// Token: 0x0600635C RID: 25436 RVA: 0x004E9188 File Offset: 0x004E8188
	public Encoding ᜮ()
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
		return this.ᜟ;
	}

	// Token: 0x0600635D RID: 25437 RVA: 0x004E91CC File Offset: 0x004E81CC
	internal static string ᜂ(string A_0, string A_1)
	{
		int num = 9;
		int num2 = 5;
		string text;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0065;
			case 1:
				if (A_1 != null)
				{
					num2 = 7;
					continue;
				}
				goto IL_0130;
			case 2:
				return text;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0137;
				default:
					if (false)
					{
					}
					goto IL_00BF;
				}
				break;
			case 4:
				goto IL_00BF;
			case 5:
				if (true)
				{
				}
				break;
			case 6:
				if (A_1.Length == 0)
				{
					num2 = 9;
					continue;
				}
				text = Path.Combine(A_1, Path.GetFileName(A_0));
				num2 = 12;
				continue;
			case 7:
				num2 = 6;
				continue;
			case 8:
				if (!text.StartsWith(PdfNamedAction.b("ꢆ", num)))
				{
					num2 = 2;
					continue;
				}
				text = text.Substring(1);
				num2 = 3;
				continue;
			case 9:
				goto IL_0130;
			case 10:
				goto IL_0065;
			case 11:
				text = A_0;
				num2 = 0;
				continue;
			case 12:
				goto IL_0065;
			}
			if (A_1 == null)
			{
				num2 = 11;
				continue;
			}
			num2 = 1;
			continue;
			IL_0065:
			text = spr\u1FAC.ᜁ(text);
			text = spr\u1FAC.ᜂ(text);
			num2 = 4;
			continue;
			IL_00BF:
			num2 = 8;
			continue;
			IL_0137:
			num2 = 10;
			continue;
			IL_0130:
			text = Path.GetFileName(A_0);
			goto IL_0137;
		}
		return text;
	}

	// Token: 0x0600635E RID: 25438 RVA: 0x004E9344 File Offset: 0x004E8344
	internal static spr\u19E3 ᜁ(string A_0, string A_1)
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
		return spr\u19E3.ᜀ(A_0, A_1, false, null);
	}

	// Token: 0x0600635F RID: 25439 RVA: 0x004E9388 File Offset: 0x004E8388
	internal static spr\u19E3 ᜀ(string A_0, string A_1, bool A_2, Stream A_3)
	{
		int num = 4;
		int num2 = 7;
		spr\u19E3 spr_u19E;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0145;
			case 1:
				num2 = 6;
				continue;
			case 2:
				goto IL_012C;
			case 3:
				if (A_2)
				{
					num2 = 8;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01D4;
				default:
					if (false)
					{
					}
					spr_u19E.ᜪ = ZipEntrySource.FileSystem;
					spr_u19E.ᜂ = File.GetLastWriteTimeUtc(A_0);
					spr_u19E.ᜄ = File.GetCreationTimeUtc(A_0);
					spr_u19E.ᜃ = File.GetLastAccessTimeUtc(A_0);
					num2 = 5;
					continue;
				}
				break;
			case 4:
				goto IL_015C;
			case 5:
				if (!File.Exists(A_0))
				{
					num2 = 1;
					continue;
				}
				goto IL_012C;
			case 6:
				if (Directory.Exists(A_0))
				{
					goto IL_01D4;
				}
				goto IL_016D;
			case 8:
				if (true)
				{
				}
				spr_u19E.ᜪ = ZipEntrySource.Stream;
				spr_u19E.ᜮ = A_3;
				spr_u19E.ᜂ = (spr_u19E.ᜃ = (spr_u19E.ᜄ = DateTime.UtcNow));
				num2 = 0;
				continue;
			case 9:
				if (A_0.Length == 0)
				{
					num2 = 12;
					continue;
				}
				spr_u19E = new spr\u19E3();
				spr_u19E.\u1738 = 45;
				num2 = 3;
				continue;
			case 10:
				goto IL_016D;
			case 11:
				goto IL_0145;
			case 12:
				goto IL_00B6;
			case 13:
				num2 = 9;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 13;
				continue;
			}
			break;
			IL_012C:
			spr_u19E.\u173A = (int)File.GetAttributes(A_0);
			num2 = 10;
			continue;
			IL_0145:
			spr_u19E.ᜁ = spr_u19E.ᜂ;
			num2 = 4;
			continue;
			IL_016D:
			spr_u19E.ᜅ = true;
			num2 = 11;
			continue;
			IL_01D4:
			num2 = 2;
		}
		IL_005E:
		throw new spr\u2263(PdfNamedAction.b("횁\uec83\ue385ꢇ\uef89\ue28b揄\ue28f\ueb91뒓\uf895聯\uf799鍊뺝춟힡힣튥袧좩즫躭\udeaf\uddb1\udab3鮵횷쾹킻튽\ue0bfꏁ\uaac3ꋅ\ue8c7\ua4c9ꏋꃍ﷏럑맓ꛕ곗ꏙ\uf2db", num));
		IL_00B6:
		goto IL_005E;
		IL_015C:
		spr_u19E.ᜊ = (A_2 ? A_0 : Path.GetFullPath(A_0));
		spr_u19E.ᜋ = A_1.Replace('\\', '/');
		return spr_u19E;
	}

	// Token: 0x06006360 RID: 25440 RVA: 0x004E9594 File Offset: 0x004E8594
	internal void ᜫ()
	{
		int num = 12;
		if (true)
		{
		}
		for (;;)
		{
			this.ᜐ = true;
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
						break;
					default:
						if (false)
						{
						}
						if (!this.ᜋ.EndsWith(PdfNamedAction.b("ꖉ", num)))
						{
							num2 = 2;
							continue;
						}
						return;
					}
					break;
				case 2:
					this.ᜋ += PdfNamedAction.b("ꖉ", num);
					num2 = 0;
					continue;
				}
				break;
			}
		}
	}

	// Token: 0x06006361 RID: 25441 RVA: 0x004E964C File Offset: 0x004E864C
	public bool \u1739()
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
		return this.\u1735;
	}

	// Token: 0x06006362 RID: 25442 RVA: 0x004E9690 File Offset: 0x004E8690
	public void ᜂ(bool A_0)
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
		this.\u1735 = A_0;
	}

	// Token: 0x06006363 RID: 25443 RVA: 0x004E96D4 File Offset: 0x004E86D4
	public virtual string \u1713()
	{
		int num = 12;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return string.Format(PdfNamedAction.b("킉\ue58bﺍ햏ﲑ\ue093\ue495\ue197떙\ue79b꺝\udd9f", num), this.\u171E());
	}

	// Token: 0x06006364 RID: 25444 RVA: 0x004E9734 File Offset: 0x004E8734
	private void ᜌ()
	{
		int num = 16;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_008E;
		}
		if (false)
		{
		}
		long position = this.ᜡ().Position;
		try
		{
			this.ᜠ.ᜀ(this.ᜣ);
		}
		catch (IOException ex)
		{
			string text = string.Format(PdfNamedAction.b("쮍\ue88f\uf191\uf193\ue695\uec97\uf399\uf39b\uf09d肟톡솣쎥쎧쎩슫즭邯銱톳\ud8b5첷좹얻隽뮿\uf2c1맃\uefc5\ue8c7ꗉ\uaacb\ua8cdꏏ럑ꃓﻕ\ue8d7ꋙꟛ\uefdd\udadf뫡\udce3鯥쇧쫩胫语黯\udaf1쓳軵菷죹웻\ua6fd㣿缁ⴃ", num), this.\u171E(), this.ᜣ, this.ᜡ().Length);
			throw new spr\u1FCE(text, ex);
		}
		IL_008E:
		if (true)
		{
		}
		byte[] array = new byte[30];
		this.ᜡ().Read(array, 0, array.Length);
		short num2 = (short)((int)array[26] + (int)array[27] * 256);
		short num3 = (short)((int)array[28] + (int)array[29] * 256);
		this.ᜡ().Seek((long)(num2 + num3), SeekOrigin.Current);
		this.ᜥ = (int)(30 + num3 + num2) + this.ᜟ();
		this.ᜡ = this.ᜣ + (long)this.ᜥ;
		this.ᜡ().Seek(position, SeekOrigin.Begin);
	}

	// Token: 0x06006365 RID: 25445 RVA: 0x004E9870 File Offset: 0x004E8870
	internal int ᜟ()
	{
		int num = 13;
		if (true)
		{
		}
		int num2 = 3;
		for (;;)
		{
			IL_0025:
			switch (num2)
			{
			case 0:
				while (this.ᜣ() == EncryptionAlgorithm.PkzipWeak)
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
						num2 = 1;
						goto IL_0025;
					}
				}
				goto IL_008C;
			case 1:
				return 12;
			case 2:
				return 0;
			}
			if ((this.ᜍ & 1) != 1)
			{
				num2 = 2;
			}
			else
			{
				num2 = 0;
			}
		}
		return 0;
		IL_008C:
		throw new spr\u2263(PdfNamedAction.b("\ue28a\ue38cﮎ\uf490\ue192ﮔ\uf696\uf598뮚\uf89c\ued9e펠첢\ud7a4", num));
	}

	// Token: 0x06006366 RID: 25446 RVA: 0x004E991C File Offset: 0x004E891C
	internal long \u1712()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_006C;
			case 2:
				if (true)
				{
				}
				this.ᜌ();
				goto IL_0064;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0064:
				num = 1;
				break;
			default:
				if (false)
				{
				}
				if (this.ᜡ != -1L)
				{
					goto IL_006E;
				}
				num = 2;
				break;
			}
		}
		IL_006C:
		IL_006E:
		return this.ᜡ;
	}

	// Token: 0x06006367 RID: 25447 RVA: 0x004E99A0 File Offset: 0x004E89A0
	private int ᜋ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006A;
			case 1:
				if (true)
				{
				}
				this.ᜌ();
				goto IL_0062;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0062:
				num = 0;
				break;
			default:
				if (false)
				{
				}
				if (this.ᜥ != 0)
				{
					goto IL_006C;
				}
				num = 1;
				break;
			}
		}
		IL_006A:
		IL_006C:
		return this.ᜥ;
	}

	// Token: 0x06006368 RID: 25448 RVA: 0x004E9A20 File Offset: 0x004E8A20
	internal bool ᜭ()
	{
		if (this.\u1739 == 0)
		{
			for (;;)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0032;
				}
			}
			IL_0032:
			if (false)
			{
			}
			return (this.\u173A & 16) == 16;
		}
		return false;
	}

	// Token: 0x06006369 RID: 25449 RVA: 0x004E9A74 File Offset: 0x004E8A74
	internal void ᜦ()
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
		this.ᜡ = -1L;
		this.ᜥ = 0;
	}

	// Token: 0x0600636A RID: 25450 RVA: 0x004E9AC0 File Offset: 0x004E8AC0
	internal static spr\u19E3 ᜀ(sprᮏ A_0)
	{
		int num = 7;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_08F4:
			num2 = 23;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_00E7;
			}
			break;
		}
		int num3;
		spr\u19E3 spr_u19E;
		Stream stream;
		byte[] array;
		Encoding encoding;
		int num4;
		int num5;
		for (;;)
		{
			IL_0038:
			switch (num2)
			{
			case 0:
				num2 = 13;
				continue;
			case 1:
				if ((long)num3 != 101010256L)
				{
					num2 = 41;
					continue;
				}
				goto IL_05C6;
			case 2:
				spr_u19E.ᜫ();
				num2 = 11;
				continue;
			case 3:
				if (spr_u19E.ᜭ())
				{
					num2 = 16;
					continue;
				}
				goto IL_058A;
			case 4:
				if (spr_u19E.\u173D > 0)
				{
					num2 = 40;
					continue;
				}
				return spr_u19E;
			case 5:
				stream.Seek(-4L, SeekOrigin.Current);
				num2 = 1;
				continue;
			case 6:
				goto IL_0917;
			case 7:
				goto IL_073B;
			case 8:
				if (spr_u19E.ᜧ)
				{
					num2 = 30;
					continue;
				}
				spr_u19E.ᜦ += 16;
				num2 = 22;
				continue;
			case 9:
				goto IL_058A;
			case 10:
				if ((spr_u19E.ᜍ & 2048) == 2048)
				{
					num2 = 20;
					continue;
				}
				spr_u19E.ᜊ = spr\u1FAC.ᜀ(array, encoding);
				num2 = 7;
				continue;
			case 11:
				goto IL_087E;
			case 12:
				spr_u19E.ᜏ = spr\u1FAC.ᜀ(array);
				num2 = 33;
				continue;
			case 13:
				spr_u19E.ᜧ = spr_u19E.\u1712 == (long)((ulong)(-1)) || spr_u19E.\u1714 == (long)((ulong)(-1)) || spr_u19E.ᜣ == (long)((ulong)(-1));
				num4 += spr_u19E.ᜁ(spr_u19E.\u173C);
				spr_u19E.\u1713 = spr_u19E.\u1712;
				num2 = 39;
				continue;
			case 14:
				if (spr_u19E.\u173C > 0)
				{
					num2 = 0;
					continue;
				}
				goto IL_07D1;
			case 15:
				goto IL_0974;
			case 16:
				spr_u19E.ᜫ();
				if (true)
				{
				}
				num2 = 9;
				continue;
			case 17:
				if (spr\u19E3.ᜃ(num3))
				{
					num2 = 5;
					continue;
				}
				goto IL_08D9;
			case 18:
				if ((spr_u19E.ᜍ & 2048) == 2048)
				{
					num2 = 12;
					continue;
				}
				spr_u19E.ᜏ = spr\u1FAC.ᜀ(array, encoding);
				num2 = 37;
				continue;
			case 19:
				if ((spr_u19E.ᜍ & 8) == 8)
				{
					num2 = 27;
					continue;
				}
				goto IL_07A7;
			case 20:
				spr_u19E.ᜊ = spr\u1FAC.ᜀ(array);
				num2 = 36;
				continue;
			case 21:
				goto IL_0148;
			case 22:
				goto IL_07A7;
			case 23:
			{
				if (num5 != array.Length)
				{
					num2 = 6;
					continue;
				}
				int num6 = 0;
				spr_u19E = new spr\u19E3();
				spr_u19E.ᜪ = ZipEntrySource.ZipFile;
				spr_u19E.ᜭ = stream;
				spr_u19E.ᜠ = A_0;
				spr_u19E.\u1738 = (short)((int)array[num6++] + (int)array[num6++] * 256);
				spr_u19E.ᜌ = (short)((int)array[num6++] + (int)array[num6++] * 256);
				spr_u19E.ᜍ = (short)((int)array[num6++] + (int)array[num6++] * 256);
				spr_u19E.ᜎ = (short)((int)array[num6++] + (int)array[num6++] * 256);
				spr_u19E.\u1715 = (int)array[num6++] + (int)array[num6++] * 256 + (int)array[num6++] * 256 * 256 + (int)array[num6++] * 256 * 256 * 256;
				spr_u19E.ᜁ = spr\u1FAC.ᜁ(spr_u19E.\u1715);
				spr_u19E.\u1736 |= ZipEntryTimestamp.DOS;
				spr_u19E.\u1717 = (int)array[num6++] + (int)array[num6++] * 256 + (int)array[num6++] * 256 * 256 + (int)array[num6++] * 256 * 256 * 256;
				spr_u19E.\u1712 = (long)((ulong)((int)array[num6++] + (int)array[num6++] * 256 + (int)array[num6++] * 256 * 256 + (int)array[num6++] * 256 * 256 * 256));
				spr_u19E.\u1714 = (long)((ulong)((int)array[num6++] + (int)array[num6++] * 256 + (int)array[num6++] * 256 * 256 + (int)array[num6++] * 256 * 256 * 256));
				spr_u19E.\u173B = (short)((int)array[num6++] + (int)array[num6++] * 256);
				spr_u19E.\u173C = (short)((int)array[num6++] + (int)array[num6++] * 256);
				spr_u19E.\u173D = (short)((int)array[num6++] + (int)array[num6++] * 256);
				num6 += 2;
				spr_u19E.\u1739 = (short)((int)array[num6++] + (int)array[num6++] * 256);
				spr_u19E.\u173A = (int)array[num6++] + (int)array[num6++] * 256 + (int)array[num6++] * 256 * 256 + (int)array[num6++] * 256 * 256 * 256;
				spr_u19E.ᜣ = (long)((ulong)((int)array[num6++] + (int)array[num6++] * 256 + (int)array[num6++] * 256 * 256 + (int)array[num6++] * 256 * 256 * 256));
				spr_u19E.ᜂ((spr_u19E.\u1739 & 1) == 1);
				array = new byte[(int)spr_u19E.\u173B];
				num5 = stream.Read(array, 0, array.Length);
				num4 += num5;
				num2 = 10;
				continue;
			}
			case 24:
				if (num3 != 67324752)
				{
					num2 = 15;
					continue;
				}
				goto IL_05C6;
			case 25:
				spr_u19E.\u1713 -= 12L;
				num2 = 21;
				continue;
			case 26:
				if ((spr_u19E.ᜍ & 1) == 1)
				{
					num2 = 34;
					continue;
				}
				goto IL_06AA;
			case 27:
				num2 = 8;
				continue;
			case 28:
				if (spr_u19E.ᜊ.EndsWith(PdfNamedAction.b("ꪄ", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_087E;
			case 29:
				goto IL_07A7;
			case 30:
				spr_u19E.ᜦ += 24;
				num2 = 29;
				continue;
			case 31:
				if (spr_u19E.ᜫ == EncryptionAlgorithm.PkzipWeak)
				{
					num2 = 25;
					continue;
				}
				goto IL_0148;
			case 32:
				if ((long)num3 != 101075792L)
				{
					num2 = 38;
					continue;
				}
				goto IL_05C6;
			case 33:
				goto IL_06EE;
			case 34:
				spr_u19E.ᜫ = EncryptionAlgorithm.PkzipWeak;
				spr_u19E.\u171B = true;
				num2 = 35;
				continue;
			case 35:
				goto IL_06AA;
			case 36:
				goto IL_073B;
			case 37:
				goto IL_0585;
			case 38:
				num2 = 24;
				continue;
			case 39:
				goto IL_07D1;
			case 40:
				array = new byte[(int)spr_u19E.\u173D];
				num5 = stream.Read(array, 0, array.Length);
				num4 += num5;
				num2 = 18;
				continue;
			case 41:
				num2 = 32;
				continue;
			}
			goto IL_00E7;
			IL_0148:
			num2 = 19;
			continue;
			IL_058A:
			num2 = 28;
			continue;
			IL_06AA:
			num2 = 14;
			continue;
			IL_073B:
			spr_u19E.ᜋ = spr_u19E.ᜊ;
			num2 = 3;
			continue;
			IL_07A7:
			num2 = 4;
			continue;
			IL_07D1:
			num2 = 31;
			continue;
			IL_087E:
			spr_u19E.\u1713 = spr_u19E.\u1712;
			num2 = 26;
		}
		IL_0585:
		return spr_u19E;
		IL_05C6:
		return null;
		IL_06EE:
		return spr_u19E;
		IL_08D9:
		num4 = 46;
		array = new byte[42];
		num5 = stream.Read(array, 0, array.Length);
		goto IL_08F4;
		IL_0917:
		return null;
		IL_0974:
		throw new sprᜢ(string.Format(PdfNamedAction.b("ꖄꞆ펈\ue28aﶌ쪎ﾐ\ue792\ue794\uee96ꎘꆚ쾜爵삠잢\ue1a4캦\udba8\ueeaa쎬\udbae쎰쪲鶴麶莸鮺ﾼ\udebeꗀ\ue3c2뛄껆껈ꗊ곌믎ꓐꇒ냔\uf7d6\uf1d8\uebdaꗜꓞ퇠\ud9e2뷤\udfe6铨싪췬軮藰폲藴飶諸鋺觼雾渀洂┄㜆焈瀊㰌㔎䤐⬒栔", num), num3, stream.Position));
		IL_00E7:
		stream = A_0.ᜪ();
		encoding = A_0.ᜬ();
		num3 = spr\u1FAC.ᜁ(stream);
		num2 = 17;
		goto IL_0038;
	}

	// Token: 0x0600636B RID: 25451 RVA: 0x004EA448 File Offset: 0x004E9448
	internal static bool ᜃ(int A_0)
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
		return A_0 != 33639248;
	}

	// Token: 0x0600636C RID: 25452 RVA: 0x004EA490 File Offset: 0x004E9490
	public void ᜠ()
	{
		int num = 15;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜀ(PdfNamedAction.b("ꎌ", num), null, null);
	}

	// Token: 0x0600636D RID: 25453 RVA: 0x004EA4EC File Offset: 0x004E94EC
	[Obsolete("Please use method Extract(ExtractExistingFileAction)")]
	public void ᜄ(bool A_0)
	{
		int num = 12;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		this.ᜃ(A_0);
		this.ᜀ(PdfNamedAction.b("ꒉ", num), null, null);
	}

	// Token: 0x0600636E RID: 25454 RVA: 0x004EA550 File Offset: 0x004E9550
	public void ᜁ(ExtractExistingFileAction A_0)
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
		this.ᜀ(A_0);
		this.ᜀ(PdfNamedAction.b("偽", num), null, null);
	}

	// Token: 0x0600636F RID: 25455 RVA: 0x004EA5B4 File Offset: 0x004E95B4
	public void ᜊ(Stream A_0)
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
		this.ᜀ(null, A_0, null);
	}

	// Token: 0x06006370 RID: 25456 RVA: 0x004EA5F8 File Offset: 0x004E95F8
	public void ᜉ(string A_0)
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
		this.ᜀ(A_0, null, null);
	}

	// Token: 0x06006371 RID: 25457 RVA: 0x004EA63C File Offset: 0x004E963C
	[Obsolete("Please use method Extract(String,ExtractExistingFileAction)")]
	public void ᜀ(string A_0, bool A_1)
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
		this.ᜃ(A_1);
		this.ᜀ(A_0, null, null);
	}

	// Token: 0x06006372 RID: 25458 RVA: 0x004EA688 File Offset: 0x004E9688
	public void ᜀ(string A_0, ExtractExistingFileAction A_1)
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
		this.ᜀ(A_1);
		this.ᜀ(A_0, null, null);
	}

	// Token: 0x06006373 RID: 25459 RVA: 0x004EA6D4 File Offset: 0x004E96D4
	public void ᜌ(string A_0)
	{
		int num = 3;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜀ(PdfNamedAction.b("꾀", num), null, A_0);
	}

	// Token: 0x06006374 RID: 25460 RVA: 0x004EA730 File Offset: 0x004E9730
	public void ᜃ(string A_0, string A_1)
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
		this.ᜀ(A_0, null, A_1);
	}

	// Token: 0x06006375 RID: 25461 RVA: 0x004EA774 File Offset: 0x004E9774
	[Obsolete("Please use method ExtractWithPassword(ExtractExistingFileAction,String)")]
	public void ᜀ(bool A_0, string A_1)
	{
		int num = 13;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜃ(A_0);
		this.ᜀ(PdfNamedAction.b("ꖊ", num), null, A_1);
	}

	// Token: 0x06006376 RID: 25462 RVA: 0x004EA7D8 File Offset: 0x004E97D8
	public void ᜀ(ExtractExistingFileAction A_0, string A_1)
	{
		int num = 16;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜀ(A_0);
		this.ᜀ(PdfNamedAction.b("ꂍ", num), null, A_1);
	}

	// Token: 0x06006377 RID: 25463 RVA: 0x004EA83C File Offset: 0x004E983C
	[Obsolete("Please use method ExtractWithPassword(String,ExtractExistingFileAction,String)")]
	public void ᜀ(string A_0, bool A_1, string A_2)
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
		this.ᜃ(A_1);
		this.ᜀ(A_0, null, A_2);
	}

	// Token: 0x06006378 RID: 25464 RVA: 0x004EA888 File Offset: 0x004E9888
	public void ᜀ(string A_0, ExtractExistingFileAction A_1, string A_2)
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
		this.ᜀ(A_1);
		this.ᜀ(A_0, null, A_2);
	}

	// Token: 0x06006379 RID: 25465 RVA: 0x004EA8D4 File Offset: 0x004E98D4
	public void ᜀ(Stream A_0, string A_1)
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
		this.ᜀ(null, A_0, A_1);
	}

	// Token: 0x0600637A RID: 25466 RVA: 0x004EA918 File Offset: 0x004E9918
	public spr\u1CFD \u1732()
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
		return this.ᜆ((this.ᜩ != null) ? this.ᜩ : this.ᜠ.ᜈ);
	}

	// Token: 0x0600637B RID: 25467 RVA: 0x004EA978 File Offset: 0x004E9978
	public spr\u1CFD ᜊ(string A_0)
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
		return this.ᜆ(A_0);
	}

	// Token: 0x0600637C RID: 25468 RVA: 0x004EA9BC File Offset: 0x004E99BC
	private spr\u1CFD ᜆ(string A_0)
	{
		int num = 18;
		Stream stream2;
		for (;;)
		{
			if (true)
			{
			}
			this.ᜇ();
			this.ᜈ();
			this.ᜁ(A_0);
			int num2 = 3;
			for (;;)
			{
				Stream stream;
				switch (num2)
				{
				case 0:
					num2 = 2;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_011F;
					default:
						goto IL_0089;
					}
					break;
				case 2:
					goto IL_009C;
				case 3:
					if (this.ᜪ != ZipEntrySource.ZipFile)
					{
						num2 = 1;
						continue;
					}
					stream = this.ᜡ();
					this.ᜠ.ᜀ(this.\u1712());
					stream2 = stream;
					num2 = 7;
					continue;
				case 4:
					goto IL_00DC;
				case 5:
					goto IL_011F;
				case 6:
					if (this.\u1718() != 8)
					{
						num2 = 0;
						continue;
					}
					num2 = 4;
					continue;
				case 7:
					if (this.ᜣ() == EncryptionAlgorithm.PkzipWeak)
					{
						num2 = 5;
						continue;
					}
					goto IL_0121;
				case 8:
					goto IL_0121;
				}
				break;
				IL_011F:
				stream2 = new spr\u1800(stream, this.ᜀ, CryptoMode.Decrypt);
				num2 = 8;
				continue;
				IL_0121:
				num2 = 6;
			}
		}
		IL_0089:
		if (false)
		{
		}
		throw new spr\u1FCE(PdfNamedAction.b("즏\ufd91\ue193뚕\uf597\uef99\uef9b\uea9d肟송얣쪥쒧誩\uf6ab잭삯\uf4b1\uddb3\udab5\uddb7钹\uefbb\udfbd뚿ꟁ\ue4c3꓅귇곉ꏋ볍뗏\uf2d1럓럕듗뛙뗛냝蟟싡\uabe3雥跧蓩뻫语釯雱釳蓵훷", num));
		IL_009C:
		Stream stream3 = stream2;
		goto IL_0145;
		IL_00DC:
		stream3 = new sprῪ(stream2, CompressionMode.Decompress, true);
		IL_0145:
		return new spr\u1CFD(stream3, this.\u1714);
	}

	// Token: 0x0600637D RID: 25469 RVA: 0x004EAB1C File Offset: 0x004E9B1C
	internal Stream ᜡ()
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_005A;
			case 1:
				if (this.ᜠ != null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005A;
					}
					if (false)
					{
					}
					num = 2;
					continue;
				}
				goto IL_00A7;
			case 2:
				if (true)
				{
				}
				this.ᜠ.\u1712();
				this.ᜭ = this.ᜠ.ᜪ();
				num = 0;
				continue;
			case 3:
				num = 1;
				continue;
			}
			if (this.ᜭ != null)
			{
				break;
			}
			num = 3;
		}
		IL_005A:
		IL_00A7:
		return this.ᜭ;
	}

	// Token: 0x0600637E RID: 25470 RVA: 0x004EABD8 File Offset: 0x004E9BD8
	private void ᜁ(long A_0, long A_1)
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
		this.ᜱ = this.ᜠ.ᜁ(this, A_0, A_1);
	}

	// Token: 0x0600637F RID: 25471 RVA: 0x004EAC28 File Offset: 0x004E9C28
	private void ᜅ(string A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				break;
			case 1:
				goto IL_0059;
			case 2:
				IL_0039:
				this.ᜱ = this.ᜠ.ᜀ(this, A_0, true);
				num = 1;
				continue;
			}
			if (!this.ᜠ.\u171B)
			{
				num = 2;
				continue;
			}
			IL_0059:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0039;
			}
			break;
		}
		if (false)
		{
		}
	}

	// Token: 0x06006380 RID: 25472 RVA: 0x004EACB4 File Offset: 0x004E9CB4
	private void ᜄ(string A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				IL_0031:
				if (true)
				{
				}
				this.ᜠ.ᜀ(this, A_0, false);
				num = 2;
				continue;
			case 2:
				goto IL_0054;
			}
			if (!this.ᜠ.\u171B)
			{
				num = 0;
				continue;
			}
			IL_0054:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0031;
			}
			break;
		}
		if (false)
		{
		}
	}

	// Token: 0x06006381 RID: 25473 RVA: 0x004EAD3C File Offset: 0x004E9D3C
	private void ᜃ(string A_0)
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
		this.ᜱ = this.ᜠ.ᜀ(this, A_0);
	}

	// Token: 0x06006382 RID: 25474 RVA: 0x004EAD8C File Offset: 0x004E9D8C
	private void ᜀ(long A_0, long A_1)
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
		this.ᜱ = this.ᜠ.ᜀ(this, A_0, A_1);
	}

	// Token: 0x06006383 RID: 25475 RVA: 0x004EADDC File Offset: 0x004E9DDC
	private static void ᜂ(string A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				IL_002F:
				File.SetAttributes(A_0, FileAttributes.Normal);
				num = 1;
				continue;
			case 1:
				goto IL_0046;
			}
			if ((File.GetAttributes(A_0) & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
			{
				num = 0;
				continue;
			}
			IL_0046:
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_002F;
			}
			break;
		}
		if (false)
		{
		}
		File.Delete(A_0);
	}

	// Token: 0x06006384 RID: 25476 RVA: 0x004EAE64 File Offset: 0x004E9E64
	private void ᜀ(string A_0, Stream A_1, string A_2)
	{
		int num = 8;
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0017:
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0924;
					case 1:
						goto IL_0900;
					case 2:
						goto IL_005B;
					case 3:
						if (this.ᜪ == ZipEntrySource.ZipFile)
						{
							this.ᜅ(A_0);
							this.ᜱ = false;
							string text = null;
							Stream stream = null;
							bool flag = false;
							bool flag2 = false;
							num2 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0017;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					}
					if (this.ᜠ == null)
					{
						num2 = 2;
					}
					else
					{
						this.ᜠ.\u1712();
						num2 = 3;
					}
				}
			}
			IL_005B:
			if (true)
			{
			}
			throw new spr\u1FCE(PdfNamedAction.b("튅\ue087\ue389ﾋ꺍쪏ﮑ\ue493펕\uf697\uee99\uee9b\ue79d肟쮡힣蚥즧쒩貫솭슯슱\udcb3ힵ횷钹", num));
			IL_0888:
			throw new spr\u1FCE(PdfNamedAction.b("\udf85\ue787ﾉ겋\ue38d\ue58f\ue191\ue093뚕ﮗﮙ\uf09b\uf29d肟\uf8a1춣횥\ueea7쎩삫쮭麯\ue1b1햳삵\uddb7骹\udebb\udbbdꚿ귁뛃ꏅ\ue8c7꧉귋ꋍ볏믑뫓뇕\uf8d7믙닛\ua7dd샟\ua7e1鳣鋥髧诩迫髭탯鿱釳苵郷闹飻탽", num));
			IL_0900:
			goto IL_0888;
			IL_0924:
			try
			{
				try
				{
					int num4;
					for (;;)
					{
						this.ᜇ();
						this.ᜈ();
						int num2 = 46;
						for (;;)
						{
							string text;
							Stream stream;
							string text2;
							string text3;
							switch (num2)
							{
							case 0:
							{
								bool flag2;
								if (flag2)
								{
									num2 = 39;
									continue;
								}
								goto IL_0613;
							}
							case 1:
								this.ᜠ.\u1718().WriteLine(PdfNamedAction.b("\ue385\uf087ﺉﺋ\uef8d\uf38f\ue691뒓\uf295\uf197\ue899벛\ue59d邟\udfa1誣袥蚧", num), text);
								num2 = 18;
								continue;
							case 2:
								if (this.\u171E().IndexOf('/') != -1)
								{
									num2 = 43;
									continue;
								}
								goto IL_0613;
							case 3:
								goto IL_0306;
							case 4:
								goto IL_04EB;
							case 5:
								goto IL_06CE;
							case 6:
								num2 = 20;
								continue;
							case 7:
								num2 = 24;
								continue;
							case 8:
								goto IL_0370;
							case 9:
								num2 = 47;
								continue;
							case 10:
								Directory.CreateDirectory(Path.GetDirectoryName(text));
								num2 = 30;
								continue;
							case 11:
								num2 = 49;
								continue;
							case 12:
								if (this.ᜩ == null)
								{
									num2 = 9;
									continue;
								}
								num2 = 29;
								continue;
							case 13:
								if (A_2 == null)
								{
									num2 = 14;
									continue;
								}
								num2 = 17;
								continue;
							case 14:
								num2 = 12;
								continue;
							case 15:
								num2 = 45;
								continue;
							case 16:
							{
								string directoryName;
								if (this.ᜠ.ᜏ(directoryName) == null)
								{
									num2 = 54;
									continue;
								}
								goto IL_0613;
							}
							case 17:
								text2 = A_2;
								goto IL_053D;
							case 18:
								goto IL_04D8;
							case 19:
							{
								if (!Directory.Exists(Path.GetDirectoryName(text)))
								{
									num2 = 10;
									continue;
								}
								bool flag2 = this.ᜠ.\u171B;
								num2 = 52;
								continue;
							}
							case 20:
								if (this.ᜠ.\u171C())
								{
									num2 = 21;
									continue;
								}
								goto IL_0370;
							case 21:
								this.ᜠ.\u1718().WriteLine(PdfNamedAction.b("\ue385\uf087ﺉﺋ\uef8d\uf38f\ue691뒓\uf095\uf197\uf699鍊뺝\udb9f銡\ud9a3袥蚧蒩", num), text);
								num2 = 8;
								continue;
							case 22:
								goto IL_070C;
							case 23:
								this.ᜠ.\u1718().WriteLine(PdfNamedAction.b("\ue385\uf087ﺉﺋ\uef8d\uf38f\ue691뒓\uf395\uf697\uee99\uee9b\ue79d肟\ud9a1钣\udba5袧\udea9쎫躭쎯욱욳펵\ud9b7ힹ銻邽\ueebf", num), this.\u171E());
								num2 = 60;
								continue;
							case 24:
								if (((int)this.\u1738 & 65280) == 0)
								{
									num2 = 5;
									continue;
								}
								goto IL_070C;
							case 25:
								if (File.Exists(text))
								{
									num2 = 42;
									continue;
								}
								goto IL_0256;
							case 26:
								num2 = 36;
								continue;
							case 27:
								stream.Close();
								stream = null;
								this.ᜁ(text, true);
								num2 = 0;
								continue;
							case 28:
								if (text != null)
								{
									num2 = 6;
									continue;
								}
								num2 = 34;
								continue;
							case 29:
								text2 = this.ᜩ;
								goto IL_053D;
							case 30:
								goto IL_06A6;
							case 31:
								goto IL_072D;
							case 32:
								if (((int)this.\u1738 & 65280) != 2560)
								{
									num2 = 7;
									continue;
								}
								goto IL_06CE;
							case 33:
								num2 = 44;
								continue;
							case 34:
								if (this.ᜠ.\u171C())
								{
									num2 = 23;
									continue;
								}
								goto IL_0603;
							case 35:
								goto IL_0707;
							case 36:
							{
								int num3;
								if (num3 == 1)
								{
									num2 = 11;
									continue;
								}
								goto IL_0256;
							}
							case 37:
								goto IL_0613;
							case 38:
							{
								int num3;
								if (num3 != 2)
								{
									num2 = 26;
									continue;
								}
								goto IL_0721;
							}
							case 39:
								num2 = 2;
								continue;
							case 40:
								num4 = this.ᜆ(stream);
								num2 = 56;
								continue;
							case 41:
								if (this.\u171C())
								{
									num2 = 15;
									continue;
								}
								goto IL_040A;
							case 42:
							{
								bool flag = true;
								int num3 = this.ᜀ(A_0, text);
								num2 = 38;
								continue;
							}
							case 43:
							{
								string directoryName = Path.GetDirectoryName(this.\u171E());
								num2 = 16;
								continue;
							}
							case 44:
								if (this.ᜠ.\u171C())
								{
									num2 = 1;
									continue;
								}
								goto IL_04D8;
							case 45:
								if (text3 == null)
								{
									num2 = 35;
									continue;
								}
								this.ᜁ(text3);
								num2 = 57;
								continue;
							case 46:
								if (this.ᜀ(A_0, A_1, out text))
								{
									num2 = 33;
									continue;
								}
								num2 = 13;
								continue;
							case 47:
								text2 = this.ᜠ.ᜈ;
								goto IL_053D;
							case 48:
								goto IL_05D8;
							case 49:
								goto IL_0317;
							case 50:
								if (num4 != this.\u1717)
								{
									num2 = 3;
									continue;
								}
								num2 = 51;
								continue;
							case 51:
								if (text != null)
								{
									num2 = 27;
									continue;
								}
								goto IL_070C;
							case 52:
								goto IL_06A6;
							case 53:
								goto IL_0721;
							case 54:
								this.ᜁ(Path.GetDirectoryName(text), false);
								num2 = 37;
								continue;
							case 55:
								if (!this.ᜱ)
								{
									num2 = 40;
									continue;
								}
								goto IL_0721;
							case 56:
								if (!this.ᜱ)
								{
									num2 = 59;
									continue;
								}
								goto IL_0721;
							case 57:
								goto IL_040A;
							case 58:
								goto IL_05D8;
							case 59:
								num2 = 50;
								continue;
							case 60:
								goto IL_0603;
							}
							break;
							IL_0256:
							stream = new FileStream(text, FileMode.CreateNew);
							num2 = 48;
							continue;
							IL_0370:
							num2 = 19;
							continue;
							IL_040A:
							num2 = 28;
							continue;
							IL_04D8:
							this.ᜄ(A_0);
							num2 = 4;
							continue;
							IL_053D:
							text3 = text2;
							num2 = 41;
							continue;
							IL_05D8:
							num2 = 55;
							continue;
							IL_0603:
							stream = A_1;
							num2 = 58;
							continue;
							IL_0613:
							num2 = 32;
							continue;
							IL_06A6:
							num2 = 25;
							continue;
							IL_06CE:
							File.SetAttributes(text, (FileAttributes)this.\u173A);
							num2 = 22;
							continue;
							IL_070C:
							this.ᜄ(A_0);
							num2 = 53;
							continue;
							IL_0721:
							num2 = 31;
						}
					}
					IL_0306:
					throw new spr\u228F(PdfNamedAction.b("얅\uda87즉겋\ueb8d\ue28f\ue091ﮓ\ue495ꊗ몙\ue89b\uf69d얟芡슣쾥쒧쾩貫청햯\udbb1\udab3통颷\udfb9쒻쪽늿ꏁꟃ닅귇껉\ueccb꿍ꃏꋑ뇓럕\uaad7꧙ﳛꫝ迟싡蛣菥죧觩菫鳭苯蟱蓳苵鷷黹틻\udefd", num) + string.Format(PdfNamedAction.b("쎅\uf087憎\ue98b\ued8d\ue48f\uf791\uf093뚕ꢗ\ue299\ue79b꺝骟瑱鲣\udba5蒧誩\uedab춭쒯잱햳\udab5颷誹쒻얽\uf1bf\uf8c1鳃ﻅ뗇", num), this.\u1717, num4));
					IL_0317:
					IL_04EB:
					return;
					IL_0707:
					throw new spr\u2565();
					IL_072D:;
				}
				catch (Exception ex)
				{
					this.ᜱ = true;
					if (!(ex is spr\u2263))
					{
						throw new spr\u2263(PdfNamedAction.b("얅\ue987\ue489\ue28b\ue18d\ue48f늑\uf193\uee95\uec97\ue899ﶛﶝ풟", num), ex);
					}
					throw;
				}
				return;
			}
			finally
			{
				int num2 = 0;
				for (;;)
				{
					string text;
					switch (num2)
					{
					case 1:
						num2 = 7;
						continue;
					case 2:
						num2 = 12;
						continue;
					case 3:
						goto IL_085C;
					case 4:
					{
						Stream stream;
						stream.Close();
						num2 = 10;
						continue;
					}
					case 5:
						if (File.Exists(text))
						{
							num2 = 2;
							continue;
						}
						goto IL_0887;
					case 6:
						goto IL_086E;
					case 7:
					{
						Stream stream;
						if (stream != null)
						{
							num2 = 4;
							continue;
						}
						goto IL_07FD;
					}
					case 8:
						if (text != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0887;
					case 9:
						num2 = 11;
						continue;
					case 10:
						goto IL_07FD;
					case 11:
						if (this.ᜤ() == ExtractExistingFileAction.OverwriteSilently)
						{
							num2 = 3;
							continue;
						}
						goto IL_0887;
					case 12:
					{
						bool flag;
						if (flag)
						{
							num2 = 9;
							continue;
						}
						goto IL_085C;
					}
					case 13:
						num2 = 8;
						continue;
					}
					if (this.ᜱ)
					{
						num2 = 13;
						continue;
					}
					break;
					IL_07FD:
					num2 = 5;
					continue;
					IL_085C:
					File.Delete(text);
					num2 = 6;
				}
				IL_086E:
				IL_0887:;
			}
			goto IL_0888;
		}
	}

	// Token: 0x06006385 RID: 25477 RVA: 0x004EB7D0 File Offset: 0x004EA7D0
	private int ᜀ(string A_0, string A_1)
	{
		int num = 17;
		for (;;)
		{
			int num2 = 0;
			int num3 = 6;
			for (;;)
			{
				ExtractExistingFileAction extractExistingFileAction;
				switch (num3)
				{
				case 0:
					return 2;
				case 1:
					if (true)
					{
					}
					num3 = 14;
					continue;
				case 2:
					if (this.ᜠ.\u171C())
					{
						num3 = 7;
						continue;
					}
					goto IL_01F1;
				case 3:
					goto IL_01B1;
				case 4:
					goto IL_00AF;
				case 5:
					goto IL_010B;
				case 6:
					goto IL_01B1;
				case 7:
					goto IL_00DA;
				case 8:
					if (this.ᜱ)
					{
						num3 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DA;
					default:
						if (false)
						{
						}
						num2++;
						num3 = 3;
						continue;
					}
					break;
				case 9:
					switch (extractExistingFileAction)
					{
					case ExtractExistingFileAction.Throw:
						goto IL_0110;
					case ExtractExistingFileAction.OverwriteSilently:
						num3 = 2;
						continue;
					case ExtractExistingFileAction.DoNotOverwrite:
						num3 = 10;
						continue;
					case ExtractExistingFileAction.InvokeExtractProgressEvent:
						num3 = 11;
						continue;
					default:
						num3 = 1;
						continue;
					}
					break;
				case 10:
					if (this.ᜠ.\u171C())
					{
						num3 = 12;
						continue;
					}
					goto IL_01A8;
				case 11:
					if (num2 > 0)
					{
						num3 = 5;
						continue;
					}
					this.ᜃ(A_0);
					num3 = 8;
					continue;
				case 12:
					this.ᜠ.\u1718().WriteLine(PdfNamedAction.b("ﮎ戀\uf692떔\uf196\uf098\uf79a\uf89c뾞\udaa0鎢\ud8a4螦첨펪쒬\udcae얰삲躴鞶ힸ풺즼龾꓀믂뇄뗆\ua8c8\ua8ca만ꛎ뿐듒\uf5d4닖럘꿚꿜ꛞ쿠췢쯤", num), this.\u171E());
					num3 = 4;
					continue;
				case 13:
					goto IL_017C;
				case 14:
					goto IL_00E9;
				}
				break;
				IL_00DA:
				this.ᜠ.\u1718().WriteLine(PdfNamedAction.b("ﮎ戀\uf692떔\uf196\uf098\uf79a\uf89c뾞\udaa0鎢\ud8a4螦첨펪쒬\udcae얰삲躴鞶\uddb8\udeba톼\udabe뗀ꫂꯄꃆ\ue9c8ꋊ만\ue1ce\uffd0\ufdd2", num), A_1);
				num3 = 13;
				continue;
				IL_01B1:
				extractExistingFileAction = this.ᜤ();
				num3 = 9;
			}
		}
		IL_00AF:
		goto IL_01A8;
		IL_00E9:
		goto IL_0110;
		IL_010B:
		throw new spr\u2263(string.Format(PdfNamedAction.b("\udb8e戀\uf692떔\uf196\uf098\uf79a\uf89c뾞\udaa0鎢\ud8a4螦좨잪\udfac쪮킰ힲ체鞶\udcb8쎺풼첾뗀냂\uebc4", num), A_1));
		IL_0110:
		throw new spr\u2263(string.Format(PdfNamedAction.b("\udb8e戀\uf692떔\uf196\uf098\uf79a\uf89c뾞\udaa0鎢\ud8a4螦좨잪\udfac쪮킰ힲ체鞶\udcb8쎺풼첾뗀냂\uebc4", num), A_1));
		IL_017C:
		goto IL_01F1;
		IL_01A8:
		this.ᜄ(A_0);
		return 1;
		IL_01F1:
		spr\u19E3.ᜂ(A_1);
		return 0;
	}

	// Token: 0x06006386 RID: 25478 RVA: 0x004EBA08 File Offset: 0x004EAA08
	private void ᜂ(int A_0)
	{
		int num = 2;
		if (true)
		{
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
			if (A_0 != 0)
			{
				return;
			}
			break;
		}
		throw new sprᜢ(string.Format(PdfNamedAction.b("\ue27f\ue381\ue083ꚅ慎\uef89\ued8b\uea8d낏\ufd91\uf293뚕ﶗ\uf499\ue89b\uec9d\ud99f芡\udfa3隥햧誩쪫\udcad\udfaf\udfb1钳햵ힷힹ첻첽ꖿ뇁럃ꏅ곇\ueac9귋볍돏뫑뷓ꃕ뷗\uf4d9", num), this.\u171E()));
	}

	// Token: 0x06006387 RID: 25479 RVA: 0x004EBA70 File Offset: 0x004EAA70
	private int ᜆ(Stream A_0)
	{
		switch (0)
		{
		default:
		{
			int num7;
			for (;;)
			{
				Stream stream = this.ᜡ();
				this.ᜠ.ᜀ(this.\u1712());
				byte[] array = new byte[this.ᜍ()];
				int num = 11;
				for (;;)
				{
					Stream stream2;
					long num3;
					spr\u1CFD spr_u1CFD;
					long num6;
					long num8;
					switch (num)
					{
					case 0:
					{
						Stream stream3;
						stream2 = stream3;
						goto IL_027A;
					}
					case 1:
						goto IL_00D2;
					case 2:
						goto IL_0266;
					case 3:
						if (this.\u1718() != 8)
						{
							num = 6;
							continue;
						}
						num = 9;
						continue;
					case 4:
					{
						Stream stream3 = new spr\u1800(stream, this.ᜀ, CryptoMode.Decrypt);
						num = 7;
						continue;
					}
					case 5:
						try
						{
							num = 5;
							for (;;)
							{
								int num2;
								switch (num)
								{
								case 0:
									num2 = array.Length;
									goto IL_018C;
								case 1:
									num = 9;
									continue;
								case 3:
									if (num3 <= 0L)
									{
										num = 6;
										continue;
									}
									num = 4;
									continue;
								case 4:
									if (num3 <= (long)array.Length)
									{
										num = 1;
										continue;
									}
									num = 0;
									continue;
								case 6:
									goto IL_020D;
								case 7:
									if (!this.ᜱ)
									{
										num = 2;
										continue;
									}
									goto IL_020D;
								case 8:
									goto IL_0221;
								case 9:
									num2 = (int)num3;
									goto IL_018C;
								}
								goto IL_0151;
								IL_018C:
								int num4 = num2;
								int num5 = spr_u1CFD.Read(array, 0, num4);
								this.ᜂ(num5);
								A_0.Write(array, 0, num5);
								num3 -= (long)num5;
								num6 += (long)num5;
								this.ᜁ(num6, this.ᜢ());
								num = 7;
								continue;
								IL_01EB:
								num = 3;
								continue;
								IL_0151:
								goto IL_01EB;
								IL_020D:
								num7 = spr_u1CFD.ᜀ();
								num = 8;
							}
							IL_0221:
							return num7;
						}
						finally
						{
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_0263;
								case 2:
									((IDisposable)spr_u1CFD).Dispose();
									num = 0;
									continue;
								}
								if (spr_u1CFD == null)
								{
									break;
								}
								num = 2;
							}
							IL_0263:;
						}
						goto IL_0266;
					case 6:
						num = 0;
						continue;
					case 7:
						goto IL_00D2;
					case 8:
						num8 = this.\u1713;
						goto IL_02AE;
					case 9:
					{
						Stream stream3;
						stream2 = new sprῪ(stream3, CompressionMode.Decompress, true);
						goto IL_027A;
					}
					case 10:
					{
						if (this.ᜣ() == EncryptionAlgorithm.PkzipWeak)
						{
							num = 4;
							continue;
						}
						Stream stream3 = stream;
						goto IL_029D;
					}
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_029D;
						}
						if (false)
						{
						}
						if (this.\u1718() != 8)
						{
							num = 2;
							continue;
						}
						num = 12;
						continue;
					case 12:
						num8 = this.ᜢ();
						goto IL_02AE;
					}
					break;
					IL_00D2:
					if (true)
					{
					}
					num = 3;
					continue;
					IL_0266:
					num = 8;
					continue;
					IL_027A:
					Stream stream4 = stream2;
					num6 = 0L;
					spr_u1CFD = new spr\u1CFD(stream4);
					num = 5;
					continue;
					IL_029D:
					num = 1;
					continue;
					IL_02AE:
					num3 = num8;
					num = 10;
				}
			}
			return num7;
		}
		}
	}

	// Token: 0x06006388 RID: 25480 RVA: 0x004EBD9C File Offset: 0x004EAD9C
	internal void ᜁ(string A_0, bool A_1)
	{
		int num = 10;
		DateTime dateTime;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_004C;
			case 1:
				goto IL_00DC;
			case 2:
				if (File.Exists(A_0))
				{
					num = 8;
					continue;
				}
				return;
			case 3:
				if (A_1)
				{
					num = 4;
					continue;
				}
				Directory.SetLastWriteTime(A_0, dateTime);
				num = 1;
				continue;
			case 4:
				goto IL_007A;
			case 5:
				num = 2;
				continue;
			case 6:
				if (A_1)
				{
					num = 5;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004C;
				default:
					if (false)
					{
					}
					num = 7;
					continue;
				}
				break;
			case 7:
				if (Directory.Exists(A_0))
				{
					num = 9;
					continue;
				}
				return;
			case 8:
				goto IL_00C5;
			case 9:
				goto IL_0146;
			}
			if (this.ᜅ)
			{
				num = 0;
				continue;
			}
			dateTime = spr\u1FAC.ᜂ(this.\u1737());
			num = 3;
			continue;
			IL_004C:
			if (true)
			{
			}
			num = 6;
		}
		IL_007A:
		File.SetLastWriteTime(A_0, dateTime);
		return;
		IL_00C5:
		File.SetCreationTimeUtc(A_0, this.ᜄ);
		File.SetLastAccessTimeUtc(A_0, this.ᜃ);
		File.SetLastWriteTimeUtc(A_0, this.ᜂ);
		return;
		IL_00DC:
		return;
		IL_0146:
		Directory.SetCreationTimeUtc(A_0, this.ᜄ);
		Directory.SetLastAccessTimeUtc(A_0, this.ᜃ);
		Directory.SetLastWriteTimeUtc(A_0, this.ᜂ);
	}

	// Token: 0x06006389 RID: 25481 RVA: 0x004EBF1C File Offset: 0x004EAF1C
	private string ᜊ()
	{
		int num = 14;
		string text;
		for (;;)
		{
			uint num2 = this.ᜨ;
			int num3 = 32;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (num2 <= 26401U)
					{
						num3 = 24;
						continue;
					}
					num3 = 17;
					continue;
				case 1:
					goto IL_01F4;
				case 2:
					return text;
				case 3:
					return text;
				case 4:
					num3 = 27;
					continue;
				case 5:
					if (num2 <= 26115U)
					{
						num3 = 16;
						continue;
					}
					num3 = 12;
					continue;
				case 6:
					num3 = 18;
					continue;
				case 7:
					return text;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0423;
					default:
						if (false)
						{
						}
						num3 = 30;
						continue;
					}
					break;
				case 9:
					return text;
				case 10:
					num3 = 14;
					continue;
				case 11:
					num3 = 1;
					continue;
				case 12:
					if (num2 != 26121U)
					{
						num3 = 23;
						continue;
					}
					text = PdfNamedAction.b("뾋쪍햏솑릓ꞕꦗꢙ", num);
					num3 = 26;
					continue;
				case 13:
					return text;
				case 14:
					goto IL_01F4;
				case 15:
					return text;
				case 16:
					num3 = 36;
					continue;
				case 17:
					if (num2 != 26625U)
					{
						num3 = 8;
						continue;
					}
					text = PdfNamedAction.b("\ude8b춍\ua48f", num);
					num3 = 37;
					continue;
				case 18:
					switch (num2)
					{
					case 26400U:
						text = PdfNamedAction.b("캋\ue28dﾏ\ue591\uf293ﾕ\ueb97\uf299", num);
						num3 = 34;
						continue;
					case 26401U:
						text = PdfNamedAction.b("\ud88b轢ﾏ\uf491ﶓ\ue595\uf097", num);
						num3 = 28;
						continue;
					default:
						num3 = 10;
						continue;
					}
					break;
				case 19:
					goto IL_01F4;
				case 20:
					return text;
				case 21:
					num3 = 25;
					continue;
				case 22:
					if (true)
					{
					}
					num3 = 5;
					continue;
				case 23:
					num3 = 33;
					continue;
				case 24:
					num3 = 31;
					continue;
				case 25:
					switch (num2)
					{
					case 26113U:
						text = PdfNamedAction.b("좋쮍쎏", num);
						num3 = 29;
						continue;
					case 26114U:
						text = PdfNamedAction.b("\ude8b춍ꊏ", num);
						num3 = 9;
						continue;
					case 26115U:
						text = PdfNamedAction.b("뾋쪍햏솑릓ꞕ꺗ꊙ", num);
						num3 = 20;
						continue;
					default:
						num3 = 11;
						continue;
					}
					break;
				case 26:
					return text;
				case 27:
					goto IL_01F4;
				case 28:
					return text;
				case 29:
					return text;
				case 30:
					if (num2 != 65535U)
					{
						num3 = 4;
						continue;
					}
					goto IL_01F4;
				case 31:
					if (num2 != 26370U)
					{
						num3 = 6;
						continue;
					}
					text = PdfNamedAction.b("\ude8b춍ꊏ", num);
					num3 = 7;
					continue;
				case 32:
					if (num2 <= 26128U)
					{
						num3 = 22;
						continue;
					}
					num3 = 0;
					continue;
				case 33:
					switch (num2)
					{
					case 26126U:
						text = PdfNamedAction.b("\udc8b얍잏\uf391\ue693\uf395뢗\udb99\ud99b춝醟邡鲣", num);
						num3 = 38;
						continue;
					case 26127U:
						text = PdfNamedAction.b("\udc8b얍잏\uf391\ue693\uf395뢗\udb99\ud99b춝醟鮡隣", num);
						num3 = 3;
						continue;
					case 26128U:
						text = PdfNamedAction.b("\udc8b얍잏\uf391\ue693\uf395뢗\udb99\ud99b춝銟鞡銣", num);
						num3 = 2;
						continue;
					default:
						num3 = 35;
						continue;
					}
					break;
				case 34:
					return text;
				case 35:
					num3 = 19;
					continue;
				case 36:
					if (num2 != 0U)
					{
						goto IL_0423;
					}
					text = PdfNamedAction.b("ꆋꎍ", num);
					num3 = 13;
					continue;
				case 37:
					return text;
				case 38:
					return text;
				}
				break;
				IL_01F4:
				text = string.Format(PdfNamedAction.b("\ud98b\ue08dﮏﲑﮓ\ue195\uf697몙뒛꺝\ud89f\ud9a1钣鲥\uf0a7麩톫螭", num), this.ᜨ);
				num3 = 15;
				continue;
				IL_0423:
				num3 = 21;
			}
		}
		return text;
	}

	// Token: 0x0600638A RID: 25482 RVA: 0x004EC398 File Offset: 0x004EB398
	private string ᜉ()
	{
		int num = 2;
		string text;
		for (;;)
		{
			short num2 = this.ᜎ;
			int num3 = 15;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					return text;
				case 1:
					goto IL_0165;
				case 2:
					num3 = 1;
					continue;
				case 3:
					return text;
				case 4:
					return text;
				case 5:
					return text;
				case 6:
					num3 = 19;
					continue;
				case 7:
					num3 = 11;
					continue;
				case 8:
					if (num2 != 14)
					{
						num3 = 6;
						continue;
					}
					text = PdfNamedAction.b("챿\ud881즃입", num);
					num3 = 3;
					continue;
				case 9:
					return text;
				case 10:
					return text;
				case 11:
					goto IL_0165;
				case 12:
					num3 = 14;
					continue;
				case 13:
					switch (num2)
					{
					case 8:
						text = PdfNamedAction.b("쑿잁슃쪅즇\ude89즋", num);
						num3 = 0;
						continue;
					case 9:
						text = PdfNamedAction.b("쑿\ue781\ue283\uea85\ue987ﺉ\ue98b뢍\ua48f", num);
						num3 = 21;
						continue;
					default:
						num3 = 2;
						continue;
					}
					break;
				case 14:
					if (num2 != 98)
					{
						num3 = 7;
						continue;
					}
					text = PdfNamedAction.b("큿튁즃\ue285", num);
					num3 = 5;
					continue;
				case 15:
					if (num2 <= 9)
					{
						if (true)
						{
						}
						num3 = 16;
						continue;
					}
					num3 = 8;
					continue;
				case 16:
					num3 = 17;
					continue;
				case 17:
					switch (num2)
					{
					case 0:
						text = PdfNamedAction.b("퍿\uf681\ueb83\uf485\ued87", num);
						num3 = 9;
						continue;
					case 1:
						text = PdfNamedAction.b("퍿\uea81\uf683\uef85\ue687\ue189", num);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num3 = 4;
							continue;
						}
						break;
					default:
						num3 = 18;
						continue;
					}
					break;
				case 18:
					num3 = 13;
					continue;
				case 19:
					if (num2 != 19)
					{
						num3 = 12;
						continue;
					}
					text = PdfNamedAction.b("챿\ud881뎃놅", num);
					num3 = 10;
					continue;
				case 20:
					return text;
				case 21:
					return text;
				}
				break;
				IL_0165:
				text = string.Format(PdfNamedAction.b("핿\uec81\uef83\ue885\ue787ﶉ\ue28b꺍뢏ꊑ\uec93\ued95ꢗꂙ쒛ꪝ\udd9f计", num), this.ᜎ);
				num3 = 20;
			}
		}
		return text;
	}

	// Token: 0x0600638B RID: 25483 RVA: 0x004EC634 File Offset: 0x004EB634
	private void ᜈ()
	{
		int num = 19;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 4;
				continue;
			case 1:
				goto IL_00B5;
			case 2:
				num2 = 5;
				continue;
			case 4:
				if (this.ᜨ == 0U)
				{
					goto IL_00D7;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0045;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 5:
				if (this.ᜣ() != EncryptionAlgorithm.None)
				{
					num2 = 0;
					continue;
				}
				return;
			}
			goto IL_0031;
			IL_0045:
			num2 = 2;
			continue;
			IL_0031:
			if (true)
			{
			}
			if (this.ᜣ() != EncryptionAlgorithm.PkzipWeak)
			{
				goto IL_0045;
			}
			return;
		}
		IL_00B5:
		throw new spr\u2263(string.Format(PdfNamedAction.b("튐\uf292ﮔ練\uf698\uef9a붜爵\ud9a0힢\ud7a4욦쪨\udfaa鞬辮\uf4b0\uddb2솴얶삸鮺욼达변\ue3c2계듆\ue9c8껊ꏌ곎ꏐ\uaad2ꗔꏖ볘뿚\ufddc\ua8de裠韢跤쟦裨藪췬軮鷰铲髴藶郸迺闼鋾℀洂樄猆⤈砊砌缎愐簒朔挖簘缚㴜紞堠\u0322愤䠦崨攪䠬嬮欰娲䔴ശ\u1938䀺\u0c3c䈾", num), this.\u171E(), this.ᜊ()));
		IL_00D7:
		throw new spr\u2263(string.Format(PdfNamedAction.b("튐\uf292ﮔ練\uf698\uef9a붜爵\ud9a0힢\ud7a4욦쪨\udfaa鞬辮\uf4b0\uddb2솴얶삸鮺욼达변\ue3c2냄듆곈룊\uedcc껎뿐\uf3d2ꃔ맖\uaad8껚규꿞軠釢釤苦跨쯪裬臮鋰臲賴蟶跸鋺鋼釾℀戂椄怆昈礊搌笎礐縒㔔㼖战⨚✜䜞ጠ帢త", num), this.\u171E(), (int)this.ᜣ()));
	}

	// Token: 0x0600638C RID: 25484 RVA: 0x004EC744 File Offset: 0x004EB744
	private void ᜇ()
	{
		int num = 7;
		int num2 = 3;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0011;
			default:
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					if (this.\u1718() != 8)
					{
						num2 = 1;
						continue;
					}
					return;
				case 1:
					goto IL_00B8;
				case 2:
					num2 = 0;
					continue;
				case 3:
					goto IL_0011;
				}
				break;
			}
			IL_004D:
			if (this.\u1718() != 0)
			{
				num2 = 2;
				continue;
			}
			return;
			IL_0011:
			if (true)
			{
			}
			goto IL_004D;
		}
		IL_00B8:
		throw new spr\u2263(string.Format(PdfNamedAction.b("삄\ue986ﶈ力\uf48c꾎\uea90ꎒ\ue894랖\uec98\ue89a\uf89c\uec9e膠슢쮤螦\udca8얪\udeac\udaae솰쎲\udab4얶춸\udeba\ud9bc龾ꋀ곂\ua8c4럆믈껊뻌볎룐볒믔\uf7d6듘뻚\ua9dc럞軠蟢엤쿦\ud9e8鏪雬\udeee쯰꯲쟴諶헸\udbfa蛼췾簀⨂", num), this.\u171E(), this.\u1718(), this.ᜉ()));
	}

	// Token: 0x0600638D RID: 25485 RVA: 0x004EC80C File Offset: 0x004EB80C
	private void ᜁ(string A_0)
	{
		int num = 2;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			case 1:
				goto IL_002A;
			default:
				goto IL_002A;
			}
			IL_004A:
			if (A_0 == null)
			{
				num = 3;
				continue;
			}
			num = 0;
			continue;
			IL_002A:
			if (false)
			{
			}
			switch (num)
			{
			case 0:
				if (this.ᜣ() == EncryptionAlgorithm.PkzipWeak)
				{
					num = 1;
					continue;
				}
				return;
			case 1:
				this.ᜠ.ᜀ(this.\u1712() - 12L);
				this.ᜀ = spr\u1AE9.ᜀ(A_0, this);
				num = 4;
				continue;
			case 3:
				goto IL_0055;
			case 4:
				return;
			}
			goto IL_004A;
		}
		IL_0055:
		if (true)
		{
		}
	}

	// Token: 0x0600638E RID: 25486 RVA: 0x004EC8C8 File Offset: 0x004EB8C8
	private bool ᜀ(string A_0, Stream A_1, out string A_2)
	{
		int num = 14;
		int num2 = 15;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.\u171E().EndsWith(PdfNamedAction.b("ꎋ", num)))
				{
					num2 = 17;
					continue;
				}
				num2 = 25;
				continue;
			case 1:
				Directory.CreateDirectory(A_2);
				this.ᜁ(A_2, false);
				num2 = 7;
				continue;
			case 2:
				goto IL_0211;
			case 3:
				num2 = 0;
				continue;
			case 4:
				if (!this.\u173B())
				{
					num2 = 3;
					continue;
				}
				goto IL_01CC;
			case 5:
			{
				if (this.ᜠ.ᜠ())
				{
					num2 = 14;
					continue;
				}
				string text;
				A_2 = Path.Combine(A_0, text);
				num2 = 2;
				continue;
			}
			case 6:
				if (A_1 != null)
				{
					num2 = 11;
					continue;
				}
				goto IL_02F6;
			case 7:
				goto IL_011B;
			case 8:
				if (this.ᜤ() == ExtractExistingFileAction.OverwriteSilently)
				{
					num2 = 26;
					continue;
				}
				return true;
			case 9:
				num2 = 12;
				continue;
			case 10:
				goto IL_0211;
			case 11:
				A_2 = null;
				num2 = 18;
				continue;
			case 12:
				if (this.\u171E().EndsWith(PdfNamedAction.b("ꎋ", num)))
				{
					num2 = 19;
					continue;
				}
				return false;
			case 13:
			{
				string text;
				A_2 = Path.Combine(A_0, (text.IndexOf('/') != -1) ? Path.GetFileName(text) : text);
				goto IL_01BD;
			}
			case 14:
				if (true)
				{
				}
				num2 = 13;
				continue;
			case 16:
			{
				string text = this.\u171E();
				num2 = 23;
				continue;
			}
			case 17:
				goto IL_01CC;
			case 18:
				if (!this.\u173B())
				{
					num2 = 9;
					continue;
				}
				return true;
			case 19:
				goto IL_027B;
			case 20:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01BD;
				default:
					if (false)
					{
					}
					if (!Directory.Exists(A_2))
					{
						num2 = 1;
						continue;
					}
					num2 = 8;
					continue;
				}
				break;
			case 21:
			{
				string text = this.\u171E().Substring(1);
				num2 = 24;
				continue;
			}
			case 22:
				goto IL_0168;
			case 23:
			{
				string text;
				if (text.StartsWith(PdfNamedAction.b("ꎋ", num)))
				{
					num2 = 21;
					continue;
				}
				goto IL_027D;
			}
			case 24:
				goto IL_027D;
			case 25:
				return false;
			case 26:
				this.ᜁ(A_2, false);
				num2 = 22;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 16;
				continue;
			}
			num2 = 6;
			continue;
			IL_01BD:
			num2 = 10;
			continue;
			IL_01CC:
			num2 = 20;
			continue;
			IL_0211:
			num2 = 4;
			continue;
			IL_027D:
			num2 = 5;
		}
		IL_011B:
		IL_0168:
		return true;
		IL_027B:
		return true;
		IL_02F6:
		throw new spr\u2263(PdfNamedAction.b("쾋\uef8dﺏﲑﮓ\ue295뢗ﾙ\ue49b\uea9d튟쎡잣튥蚧", num), new ArgumentException(PdfNamedAction.b("얋\ue08d\ue68f\uf391\uf893ﾕﲗ몙\uf59b\uf09d킟힡킣袥", num), PdfNamedAction.b("\ue38bﮍ\ue48f\ue191\ue093\ue495ﶗﮙ\uf19b", num)));
	}

	// Token: 0x0600638F RID: 25487 RVA: 0x004ECC00 File Offset: 0x004EBC00
	private void ᜆ()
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
		this.\u173E++;
		long position = this.ᜡ().Position;
		this.ᜠ.ᜀ(this.ᜣ);
		byte[] array = new byte[30];
		this.ᜡ().Read(array, 0, array.Length);
		int num = 26;
		short num2 = (short)((int)array[num++] + (int)array[num++] * 256);
		short num3 = (short)((int)array[num++] + (int)array[num++] * 256);
		this.ᜡ().Seek((long)num2, SeekOrigin.Current);
		this.ᜁ(num3);
		this.ᜡ().Seek(position, SeekOrigin.Begin);
		this.\u173E--;
	}

	// Token: 0x06006390 RID: 25488 RVA: 0x004ECCE8 File Offset: 0x004EBCE8
	private static bool ᜀ(spr\u19E3 A_0, Encoding A_1)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			int num2;
			int num3;
			for (;;)
			{
				num2 = 0;
				A_0.ᜣ = A_0.ᜠ.ᜐ();
				num3 = spr\u1FAC.ᜁ(A_0.ᜡ());
				num2 += 4;
				int num4 = 12;
				for (;;)
				{
					bool flag;
					int num7;
					byte[] array;
					int num8;
					long num9;
					switch (num4)
					{
					case 0:
						goto IL_0989;
					case 1:
						goto IL_03E4;
					case 2:
					{
						if (!flag)
						{
							num4 = 9;
							continue;
						}
						int num5;
						num5++;
						A_0.ᜠ.ᜃ(A_0);
						long num6 = spr\u1FAC.ᜀ(A_0.ᜡ(), 134695760);
						num4 = 18;
						continue;
					}
					case 3:
						if ((A_0.ᜍ & 1) == 1)
						{
							num4 = 25;
							continue;
						}
						goto IL_09AD;
					case 4:
						goto IL_0307;
					case 5:
						return false;
					case 6:
						num4 = 34;
						continue;
					case 7:
						if (flag)
						{
							num4 = 13;
							continue;
						}
						goto IL_0989;
					case 8:
						if (spr\u19E3.ᜃ(num3))
						{
							num4 = 10;
							continue;
						}
						return false;
					case 9:
					{
						long position;
						A_0.ᜡ().Seek(position, SeekOrigin.Begin);
						num4 = 35;
						continue;
					}
					case 10:
						num4 = 23;
						continue;
					case 11:
						if (num7 != array.Length)
						{
							num4 = 33;
							continue;
						}
						num2 += num7;
						num8 = 0;
						A_0.ᜌ = (short)((int)array[num8++] + (int)array[num8++] * 256);
						A_0.ᜍ = (short)((int)array[num8++] + (int)array[num8++] * 256);
						A_0.ᜎ = (short)((int)array[num8++] + (int)array[num8++] * 256);
						A_0.\u1715 = (int)array[num8++] + (int)array[num8++] * 256 + (int)array[num8++] * 256 * 256 + (int)array[num8++] * 256 * 256 * 256;
						A_0.ᜁ = spr\u1FAC.ᜁ(A_0.\u1715);
						A_0.\u1736 |= ZipEntryTimestamp.DOS;
						A_0.\u1717 = (int)array[num8++] + (int)array[num8++] * 256 + (int)array[num8++] * 256 * 256 + (int)array[num8++] * 256 * 256 * 256;
						A_0.\u1712 = (long)((ulong)((int)array[num8++] + (int)array[num8++] * 256 + (int)array[num8++] * 256 * 256 + (int)array[num8++] * 256 * 256 * 256));
						A_0.\u1714 = (long)((ulong)((int)array[num8++] + (int)array[num8++] * 256 + (int)array[num8++] * 256 * 256 + (int)array[num8++] * 256 * 256 * 256));
						num4 = 15;
						continue;
					case 12:
						if (spr\u19E3.ᜁ(num3))
						{
							num4 = 36;
							continue;
						}
						array = new byte[26];
						num7 = A_0.ᜡ().Read(array, 0, array.Length);
						num4 = 11;
						continue;
					case 13:
						goto IL_03BC;
					case 14:
						goto IL_0281;
					case 15:
						if ((uint)A_0.\u1712 != 4294967295U)
						{
							num4 = 6;
							continue;
						}
						goto IL_0880;
					case 16:
						goto IL_078C;
					case 17:
						goto IL_0307;
					case 18:
					{
						long num6;
						if (num6 == -1L)
						{
							num4 = 26;
							continue;
						}
						num9 += num6;
						num4 = 28;
						continue;
					}
					case 19:
					{
						long position = A_0.ᜡ().Position;
						flag = true;
						num9 = 0L;
						int num5 = 0;
						num4 = 22;
						continue;
					}
					case 20:
						num4 = 21;
						continue;
					case 21:
						if ((A_0.ᜍ & 8) == 8)
						{
							num4 = 19;
							continue;
						}
						goto IL_070F;
					case 22:
						goto IL_0989;
					case 23:
						if ((long)num3 != 101010256L)
						{
							num4 = 16;
							continue;
						}
						return false;
					case 24:
						array = new byte[20];
						num7 = A_0.ᜡ().Read(array, 0, array.Length);
						num4 = 37;
						continue;
					case 25:
						A_0.ᜬ = new byte[12];
						num2 += spr\u19E3.ᜀ(A_0.ᜭ, A_0.ᜬ);
						A_0.\u1713 -= 12L;
						num4 = 29;
						continue;
					case 26:
						return false;
					case 27:
						A_0.ᜟ = (((A_0.ᜍ & 2048) == 2048) ? Encoding.UTF8 : A_1);
						A_0.ᜋ = A_0.ᜟ.GetString(array, 0, array.Length);
						A_0.ᜊ = A_0.ᜋ;
						num4 = 39;
						continue;
					case 28:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03BC;
						default:
							if (false)
							{
							}
							if (A_0.ᜧ)
							{
								num4 = 24;
								continue;
							}
							array = new byte[12];
							num7 = A_0.ᜡ().Read(array, 0, array.Length);
							num4 = 40;
							continue;
						}
						break;
					case 29:
						goto IL_0377;
					case 30:
						if (!A_0.ᜊ.EndsWith(PdfNamedAction.b("뾏", num)))
						{
							num4 = 20;
							continue;
						}
						goto IL_070F;
					case 31:
						goto IL_0880;
					case 32:
						return false;
					case 33:
						return false;
					case 34:
						if ((uint)A_0.\u1714 == 4294967295U)
						{
							num4 = 31;
							continue;
						}
						goto IL_0281;
					case 35:
						goto IL_070F;
					case 36:
						A_0.ᜡ().Seek(-4L, SeekOrigin.Current);
						num4 = 8;
						continue;
					case 37:
						if (num7 != 20)
						{
							num4 = 32;
							continue;
						}
						num8 = 0;
						A_0.\u1717 = (int)array[num8++] + (int)array[num8++] * 256 + (int)array[num8++] * 256 * 256 + (int)array[num8++] * 256 * 256 * 256;
						A_0.\u1712 = BitConverter.ToInt64(array, num8);
						num8 += 8;
						A_0.\u1714 = BitConverter.ToInt64(array, num8);
						num8 += 8;
						A_0.ᜦ += 24;
						num4 = 4;
						continue;
					case 38:
						A_0.ᜫ();
						num4 = 1;
						continue;
					case 39:
						if (A_0.ᜊ.EndsWith(PdfNamedAction.b("뾏", num)))
						{
							num4 = 38;
							continue;
						}
						goto IL_03E4;
					case 40:
						if (num7 != 12)
						{
							num4 = 5;
							continue;
						}
						num8 = 0;
						A_0.\u1717 = (int)array[num8++] + (int)array[num8++] * 256 + (int)array[num8++] * 256 * 256 + (int)array[num8++] * 256 * 256 * 256;
						A_0.\u1712 = (long)((ulong)((int)array[num8++] + (int)array[num8++] * 256 + (int)array[num8++] * 256 * 256 + (int)array[num8++] * 256 * 256 * 256));
						A_0.\u1714 = (long)((ulong)((int)array[num8++] + (int)array[num8++] * 256 + (int)array[num8++] * 256 * 256 + (int)array[num8++] * 256 * 256 * 256));
						A_0.ᜦ += 16;
						num4 = 17;
						continue;
					}
					break;
					IL_0281:
					short num10 = (short)((int)array[num8++] + (int)array[num8++] * 256);
					short num11 = (short)((int)array[num8++] + (int)array[num8++] * 256);
					array = new byte[(int)num10];
					num7 = A_0.ᜡ().Read(array, 0, array.Length);
					num2 += num7;
					num4 = 27;
					continue;
					IL_0307:
					flag = num9 != A_0.\u1712;
					num4 = 7;
					continue;
					IL_03BC:
					A_0.ᜡ().Seek(-12L, SeekOrigin.Current);
					num9 += 4L;
					num4 = 0;
					continue;
					IL_03E4:
					num2 += A_0.ᜁ(num11);
					A_0.ᜦ = 0;
					num4 = 30;
					continue;
					IL_070F:
					if (true)
					{
					}
					A_0.\u1713 = A_0.\u1712;
					num4 = 3;
					continue;
					IL_0880:
					A_0.ᜧ = true;
					num4 = 14;
					continue;
					IL_0989:
					num4 = 2;
				}
			}
			IL_0377:
			goto IL_09AD;
			IL_078C:
			throw new sprᜢ(string.Format(PdfNamedAction.b("낏늑캓ﾕ\ue897\udf99\uf29b\uea9d튟\udba1麣鲥盛쾩춫쪭\uf8afힱ햳튵\uddb7좹钻鞽謹\ue2c1蛃Ʂ곇\ueac9뿋ꟍ럏병뗓ꋕ귗꣙맛ﻝ죟틡鳣鷥\ud8e7탩듫훭路\udbf1퓳韵賷\udaf9賻釽珿欁瀃漅朇搉Ⰻ⸍\u200f樑漓✕∗䈙␛挝", num), num3, A_0.ᜡ().Position));
			IL_09AD:
			A_0.ᜥ = num2;
			A_0.ᜤ = (long)A_0.ᜥ + A_0.\u1713 + (long)A_0.ᜦ;
			return true;
		}
		}
	}

	// Token: 0x06006391 RID: 25489 RVA: 0x004ED6C8 File Offset: 0x004EC6C8
	internal static int ᜀ(Stream A_0, byte[] A_1)
	{
		int num = 9;
		int num2 = A_0.Read(A_1, 0, 12);
		if (num2 != 12)
		{
			if (true)
			{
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
				throw new spr\u2263(string.Format(PdfNamedAction.b("튆\ue788\uee8a\uf58cﾎ\uf490\uf092\ue194\uf296ﶘ뮚\uf89c\uf19e얠莢쪤솦覨쾪첬\udbae킰鎲풴쎶馸쮺튼첾\ua8c0럂계\ua8c6ꟈ\uebca\ufdcc럎\uaad0\ue3d2\uefd4迖\ue1d8ꛚ", num), A_0.Position));
			}
		}
		return num2;
	}

	// Token: 0x06006392 RID: 25490 RVA: 0x004ED744 File Offset: 0x004EC744
	private static bool ᜁ(int A_0)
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
		return A_0 != 67324752;
	}

	// Token: 0x06006393 RID: 25491 RVA: 0x004ED78C File Offset: 0x004EC78C
	internal static spr\u19E3 ᜀ(sprᮏ A_0, bool A_1)
	{
		Stream stream;
		spr\u19E3 spr_u19E;
		for (;;)
		{
			stream = A_0.ᜪ();
			Encoding encoding = A_0.ᜬ();
			spr_u19E = new spr\u19E3();
			spr_u19E.ᜪ = ZipEntrySource.ZipFile;
			spr_u19E.ᜠ = A_0;
			spr_u19E.ᜭ = stream;
			A_0.ᜀ(true, null);
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00A9;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						spr\u19E3.ᜅ(stream);
						num = 4;
						continue;
					}
					break;
				case 2:
					if (!spr\u19E3.ᜀ(spr_u19E, encoding))
					{
						num = 0;
						continue;
					}
					goto IL_00C6;
				case 3:
					if (A_1)
					{
						num = 1;
						continue;
					}
					goto IL_008A;
				case 4:
					goto IL_008A;
				}
				break;
				IL_008A:
				num = 2;
			}
		}
		IL_00A9:
		if (true)
		{
		}
		return null;
		IL_00C6:
		spr_u19E.ᜡ = spr_u19E.ᜠ.ᜐ();
		stream.Seek(spr_u19E.\u1713 + (long)spr_u19E.ᜦ, SeekOrigin.Current);
		spr\u19E3.ᜀ(spr_u19E);
		A_0.ᜃ(spr_u19E);
		A_0.ᜀ(false, spr_u19E);
		return spr_u19E;
	}

	// Token: 0x06006394 RID: 25492 RVA: 0x004ED89C File Offset: 0x004EC89C
	internal static void ᜅ(Stream A_0)
	{
		for (;;)
		{
			uint num = (uint)spr\u1FAC.ᜀ(A_0);
			if (true)
			{
			}
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					A_0.Seek(-4L, SeekOrigin.Current);
					num2 = 2;
					continue;
				case 1:
					if (num != 808471376U)
					{
						num2 = 0;
						continue;
					}
					return;
				case 2:
					goto IL_005A;
				}
				break;
			}
		}
		IL_005A:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			break;
		}
	}

	// Token: 0x06006395 RID: 25493 RVA: 0x004ED924 File Offset: 0x004EC924
	private static void ᜀ(spr\u19E3 A_0)
	{
		Stream stream;
		for (;;)
		{
			IL_0020:
			stream = A_0.ᜡ();
			uint num = (uint)spr\u1FAC.ᜀ(stream);
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00C6;
				case 1:
				{
					int num3 = spr\u1FAC.ᜀ(stream);
					num2 = 2;
					continue;
				}
				case 2:
				{
					int num3;
					if ((long)num3 == A_0.\u1714)
					{
						num2 = 0;
						continue;
					}
					goto IL_004E;
				}
				case 3:
				{
					int num3;
					if ((long)num3 == A_0.\u1712)
					{
						num2 = 1;
						continue;
					}
					goto IL_0093;
				}
				case 4:
					if ((ulong)num == (ulong)((long)A_0.\u1717))
					{
						num2 = 5;
						continue;
					}
					goto IL_00E7;
				case 5:
				{
					int num3 = spr\u1FAC.ᜀ(stream);
					num2 = 3;
					continue;
				}
				}
				goto IL_0020;
			}
			IL_00C6:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_00DC;
			}
		}
		IL_004E:
		if (true)
		{
		}
		stream.Seek(-12L, SeekOrigin.Current);
		return;
		IL_0093:
		stream.Seek(-8L, SeekOrigin.Current);
		return;
		IL_00DC:
		if (false)
		{
		}
		return;
		IL_00E7:
		stream.Seek(-4L, SeekOrigin.Current);
	}

	// Token: 0x06006396 RID: 25494 RVA: 0x004EDA24 File Offset: 0x004ECA24
	internal int ᜁ(short A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				num = 0;
				Stream stream = this.ᜡ();
				int num2 = 13;
				for (;;)
				{
					int num3;
					int num4;
					short num6;
					switch (num2)
					{
					case 0:
						goto IL_0200;
					case 1:
					{
						byte[] array;
						if (num3 >= array.Length)
						{
							num2 = 14;
							continue;
						}
						num4 = num3;
						ushort num5 = (ushort)((int)array[num3] + (int)array[num3 + 1] * 256);
						num6 = (short)((int)array[num3 + 2] + (int)array[num3 + 3] * 256);
						num3 += 4;
						ushort num7 = num5;
						num2 = 15;
						continue;
					}
					case 2:
						goto IL_0200;
					case 3:
						goto IL_0200;
					case 4:
					{
						byte[] array = (this.\u1718 = new byte[(int)A_0]);
						num = stream.Read(array, 0, array.Length);
						long num8 = stream.Position - (long)num;
						num3 = 0;
						num2 = 10;
						continue;
					}
					case 5:
						goto IL_018E;
					case 6:
						goto IL_0200;
					case 7:
						goto IL_0200;
					case 8:
						goto IL_00BF;
					case 9:
					{
						ushort num7;
						if (num7 != 10)
						{
							num2 = 18;
							continue;
						}
						if (true)
						{
						}
						byte[] array;
						long num8;
						num3 = this.ᜀ(array, num3, num6, num8);
						num2 = 0;
						continue;
					}
					case 10:
						goto IL_018E;
					case 11:
						num2 = 9;
						continue;
					case 12:
						goto IL_0200;
					case 13:
						if (A_0 > 0)
						{
							num2 = 4;
							continue;
						}
						return num;
					case 14:
						return num;
					case 15:
					{
						ushort num7;
						if (num7 <= 10)
						{
							num2 = 19;
							continue;
						}
						num2 = 22;
						continue;
					}
					case 16:
						num2 = 12;
						continue;
					case 17:
					{
						ushort num7;
						if (num7 != 1)
						{
							num2 = 11;
							continue;
						}
						byte[] array;
						long num8;
						num3 = this.ᜃ(array, num3, num6, num8);
						num2 = 7;
						continue;
					}
					case 18:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00BF;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 19:
						num2 = 17;
						continue;
					case 20:
						num2 = 24;
						continue;
					case 21:
						num2 = 23;
						continue;
					case 22:
					{
						ushort num7;
						if (num7 != 23)
						{
							num2 = 21;
							continue;
						}
						byte[] array;
						num3 = this.ᜀ(array, num3);
						num2 = 6;
						continue;
					}
					case 23:
					{
						ushort num7;
						if (num7 != 21589)
						{
							num2 = 20;
							continue;
						}
						byte[] array;
						long num8;
						num3 = this.ᜁ(array, num3, num6, num8);
						num2 = 2;
						continue;
					}
					case 24:
					{
						ushort num7;
						if (num7 != 22613)
						{
							num2 = 16;
							continue;
						}
						byte[] array;
						long num8;
						num3 = this.ᜂ(array, num3, num6, num8);
						num2 = 8;
						continue;
					}
					}
					break;
					IL_018E:
					num2 = 1;
					continue;
					IL_0200:
					num3 = num4 + (int)num6 + 4;
					num2 = 5;
					continue;
					IL_00BF:
					goto IL_0200;
				}
			}
			return num;
		}
		}
	}

	// Token: 0x06006397 RID: 25495 RVA: 0x004EDD50 File Offset: 0x004ECD50
	private int ᜀ(byte[] A_0, int A_1)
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
		A_1 += 2;
		this.ᜨ = (uint)((ushort)((int)A_0[A_1] + (int)A_0[A_1 + 1] * 256));
		A_1 += 2;
		this.ᜫ = EncryptionAlgorithm.Unsupported;
		return A_1;
	}

	// Token: 0x06006398 RID: 25496 RVA: 0x004EDDB4 File Offset: 0x004ECDB4
	private int ᜃ(byte[] A_0, int A_1, short A_2, long A_3)
	{
		int num = 12;
		for (;;)
		{
			for (;;)
			{
				this.ᜧ = true;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				if (false)
				{
				}
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.ᜣ == (long)((ulong)(-1)))
						{
							num2 = 9;
							continue;
						}
						return A_1;
					case 1:
						num2 = 8;
						continue;
					case 2:
						if (this.\u1712 == (long)((ulong)(-1)))
						{
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						goto IL_00A2;
					case 3:
						goto IL_019B;
					case 4:
					{
						int num3;
						if (num3 < 8)
						{
							num2 = 10;
							continue;
						}
						this.ᜣ = BitConverter.ToInt64(A_0, A_1);
						A_1 += 8;
						num3 -= 8;
						num2 = 5;
						continue;
					}
					case 5:
						goto IL_0196;
					case 6:
						goto IL_009D;
					case 7:
					{
						if (A_2 > 28)
						{
							num2 = 6;
							continue;
						}
						int num3 = (int)A_2;
						num2 = 14;
						continue;
					}
					case 8:
					{
						int num3;
						if (num3 < 8)
						{
							num2 = 11;
							continue;
						}
						this.\u1712 = BitConverter.ToInt64(A_0, A_1);
						A_1 += 8;
						num3 -= 8;
						num2 = 15;
						continue;
					}
					case 9:
						num2 = 4;
						continue;
					case 10:
						goto IL_0208;
					case 11:
						goto IL_00E4;
					case 12:
						goto IL_0106;
					case 13:
					{
						int num3;
						if (num3 < 8)
						{
							num2 = 12;
							continue;
						}
						this.\u1714 = BitConverter.ToInt64(A_0, A_1);
						A_1 += 8;
						num3 -= 8;
						num2 = 3;
						continue;
					}
					case 14:
						if (this.\u1714 == (long)((ulong)(-1)))
						{
							num2 = 16;
							continue;
						}
						goto IL_019B;
					case 15:
						goto IL_00A2;
					case 16:
						num2 = 13;
						continue;
					}
					break;
					IL_00A2:
					num2 = 0;
					continue;
					IL_019B:
					num2 = 2;
				}
			}
		}
		IL_009D:
		throw new sprᜢ(string.Format(PdfNamedAction.b("ꪉ겋잍ﺏ\uf191ﮓ\uf895\ueb97\uf399\uef9b\uea9d얟첡킣蚥첧쮩\ud8ab쾭쎯\udbb1캳펵颷銹費욽뮿\uf2c1ﻃ黅ﳇ량\ue5cb\ueecd뛏뷑ꛓ\uf6d5苗鏙賛\ue8dd퓟싡臣黥鳧飩跫컭雯鯱釳髵鳷\udaf9鷻諽\u20ff爁欃甅愇縉攋愍縏㈑␓渕挗⬙☛䘝ᄟᐡ夣", num), A_2, A_3));
		IL_00E4:
		throw new sprᜢ(string.Format(PdfNamedAction.b("ꪉ겋쎍憐\ue191\ue793ﾕ\uf697ﶙ벛瞧솟횡얣蚥캧얩\udeab躭\ueaafﮱ\ue4b3肵買骹\ud9bb욽뒿냁ꗃ\ue6c5껇ꏉ꧋ꋍ듏\uf2d1ﳓ闕럗럙곛곝藟釡韣菥賧쫩뿫蟭諯韱\uddf3훵駷軹\udcfb軽濿焁洃爅愇攉戋⸍\u200f樑漓✕∗䈙ⴛ⠝崟", num), A_3));
		IL_0106:
		throw new sprᜢ(string.Format(PdfNamedAction.b("ꪉ겋쎍憐\ue191\ue793ﾕ\uf697ﶙ벛瞧솟횡얣蚥캧얩\udeab躭\ueaafﮱ\ue4b3肵買骹\ud9bb욽뒿냁ꗃ\ue6c5껇ꏉ꧋ꋍ듏\uf2d1ﳓ菕뛗맙돛돝郟郡臣闥鯧迩裫컭ꏯ鯱軳鏵퇷\udaf9鷻諽\u20ff爁欃甅愇縉攋愍縏㈑␓渕挗⬙☛䘝ᄟᐡ夣", num), A_3));
		IL_0196:
		return A_1;
		IL_0208:
		throw new sprᜢ(string.Format(PdfNamedAction.b("ꪉ겋쎍憐\ue191\ue793ﾕ\uf697ﶙ벛瞧솟횡얣蚥캧얩\udeab躭\ueaafﮱ\ue4b3肵買骹\ud9bb욽뒿냁ꗃ\ue6c5껇ꏉ꧋ꋍ듏\uf2d1ﳓ蓕뷗뛙뷛ꫝ觟铡臣웥\ua7e7賩諫鷭闯蛱\uddf3훵駷軹\udcfb軽濿焁洃爅愇攉戋⸍\u200f樑漓✕∗䈙ⴛ⠝崟", num), A_3));
	}

	// Token: 0x06006399 RID: 25497 RVA: 0x004EE03C File Offset: 0x004ED03C
	private int ᜂ(byte[] A_0, int A_1, short A_2, long A_3)
	{
		int num = 3;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 2;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008C;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				goto IL_008C;
			case 3:
				goto IL_00A0;
			}
			if (A_2 != 12)
			{
				num2 = 0;
				continue;
			}
			goto IL_00A2;
			IL_008C:
			if (true)
			{
			}
			if (A_2 == 8)
			{
				goto IL_00A2;
			}
			num2 = 3;
		}
		IL_00A0:
		throw new sprᜢ(string.Format(PdfNamedAction.b("ꆀꎂ킄\ue986\uec88\uf38aﶌ\uea8e\uf290\ue792\uf094\uf396릘ﾚﲜ\ueb9e삠킢첤\udda6첨讪薬龮즰좲薴趶\ue1b8辺삼难\ue1c0ꗂ\uaac4뗆\ue9c8苊ꏌ\ua9ce뻐角볔Ꟗ律귚\uecdc\uffde蓠鯢釤闦裨쯪诬蛮铰鿲釴ퟶ飸迺\uddfc迾渀瀂氄猆怈搊挌⼎ℐ欒渔☖⌘䌚Ⱌ⤞尠", num), A_2, A_3));
		IL_00A2:
		int num3 = BitConverter.ToInt32(A_0, A_1);
		this.ᜂ = spr\u19E3.\u1737.AddSeconds((double)num3);
		A_1 += 4;
		num3 = BitConverter.ToInt32(A_0, A_1);
		this.ᜃ = spr\u19E3.\u1737.AddSeconds((double)num3);
		A_1 += 4;
		this.ᜄ = DateTime.UtcNow;
		this.ᜅ = true;
		this.\u1736 |= ZipEntryTimestamp.InfoZip1;
		return A_1;
	}

	// Token: 0x0600639A RID: 25498 RVA: 0x004EE14C File Offset: 0x004ED14C
	private int ᜁ(byte[] A_0, int A_1, short A_2, long A_3)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 19;
			for (;;)
			{
				int num4;
				byte b;
				switch (num2)
				{
				case 0:
				{
					int num3 = BitConverter.ToInt32(A_0, A_1);
					this.ᜂ = spr\u19E3.\u1737.AddSeconds((double)num3);
					A_1 += 4;
					num4 -= 4;
					num2 = 14;
					continue;
				}
				case 1:
					goto IL_02D8;
				case 2:
					if ((b & 1) != 0)
					{
						num2 = 23;
						continue;
					}
					goto IL_01CA;
				case 3:
					goto IL_00B3;
				case 4:
					goto IL_019D;
				case 5:
					if (num4 >= 4)
					{
						num2 = 10;
						continue;
					}
					goto IL_0181;
				case 6:
					if (A_2 != 9)
					{
						num2 = 11;
						continue;
					}
					goto IL_00FC;
				case 7:
					num2 = 5;
					continue;
				case 8:
					if ((b & 2) != 0)
					{
						num2 = 7;
						continue;
					}
					goto IL_0181;
				case 9:
					if ((b & 4) != 0)
					{
						num2 = 18;
						continue;
					}
					goto IL_0147;
				case 10:
				{
					int num5 = BitConverter.ToInt32(A_0, A_1);
					this.ᜃ = spr\u19E3.\u1737.AddSeconds((double)num5);
					A_1 += 4;
					num4 -= 4;
					num2 = 22;
					continue;
				}
				case 11:
					num2 = 12;
					continue;
				case 12:
					if (A_2 != 5)
					{
						num2 = 20;
						continue;
					}
					goto IL_00FC;
				case 13:
					if (A_2 != 13)
					{
						num2 = 17;
						continue;
					}
					goto IL_02D8;
				case 14:
					goto IL_01CA;
				case 15:
					return A_1;
				case 16:
					if (this.\u173E > 1)
					{
						num2 = 1;
						continue;
					}
					this.ᜆ();
					num2 = 15;
					continue;
				case 17:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AE;
					default:
						if (false)
						{
						}
						num2 = 16;
						continue;
					}
					break;
				case 18:
					num2 = 21;
					continue;
				case 20:
					goto IL_017C;
				case 21:
					if (num4 >= 4)
					{
						num2 = 28;
						continue;
					}
					goto IL_0147;
				case 22:
					goto IL_00B3;
				case 23:
					num2 = 27;
					continue;
				case 24:
					goto IL_00AE;
				case 25:
					return A_1;
				case 26:
					goto IL_019D;
				case 27:
					if (num4 >= 4)
					{
						num2 = 0;
						continue;
					}
					goto IL_01CA;
				case 28:
				{
					int num6 = BitConverter.ToInt32(A_0, A_1);
					this.ᜄ = spr\u19E3.\u1737.AddSeconds((double)num6);
					A_1 += 4;
					num4 -= 4;
					num2 = 4;
					continue;
				}
				}
				if (A_2 != 13)
				{
					num2 = 24;
					continue;
				}
				goto IL_00FC;
				IL_00AE:
				num2 = 6;
				continue;
				IL_00B3:
				num2 = 9;
				continue;
				IL_00FC:
				if (true)
				{
				}
				num4 = (int)A_2;
				num2 = 13;
				continue;
				IL_0147:
				this.ᜄ = DateTime.UtcNow;
				num2 = 26;
				continue;
				IL_0181:
				this.ᜃ = DateTime.UtcNow;
				num2 = 3;
				continue;
				IL_019D:
				this.\u1736 |= ZipEntryTimestamp.Unix;
				this.ᜅ = true;
				this.ᜇ = true;
				num2 = 25;
				continue;
				IL_01CA:
				num2 = 8;
				continue;
				IL_02D8:
				b = A_0[A_1++];
				num4--;
				num2 = 2;
			}
			IL_017C:
			throw new sprᜢ(string.Format(PdfNamedAction.b("ꚅꢇ\udf89\ue28b\ueb8d\ue88f\ue291\uf193\uf595\uec97ﾙ\uf89b뺝쒟쎡킣장\udba7쎩횫쮭邯骱蒳캵쎷誹蚻\ue6bd\uf4bf뿁\uedc3\ue6c5껇ꗉ뻋\ueecd闏\uaad1ꃓ돕뛗뻙맛뫝샟뛡跣该跧駩飫迭鷯英퓳鏵胷軹軻鿽\u20ff搁洃挅搇渉Ⰻ漍搏㈑搓礕欗猙栛眝伟䰡Уᘥ倧儩ᴫᐭ栯\u0331ȳ䬵", num), A_2, A_3));
		}
		}
	}

	// Token: 0x0600639B RID: 25499 RVA: 0x004EE4F0 File Offset: 0x004ED4F0
	private int ᜀ(byte[] A_0, int A_1, short A_2, long A_3)
	{
		int num = 19;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 5;
				continue;
			case 1:
				goto IL_0172;
			case 2:
				goto IL_004C;
			case 3:
			{
				long num3 = BitConverter.ToInt64(A_0, A_1);
				this.ᜂ = DateTime.FromFileTimeUtc(num3);
				A_1 += 8;
				num3 = BitConverter.ToInt64(A_0, A_1);
				this.ᜃ = DateTime.FromFileTimeUtc(num3);
				A_1 += 8;
				num3 = BitConverter.ToInt64(A_0, A_1);
				this.ᜄ = DateTime.FromFileTimeUtc(num3);
				A_1 += 8;
				this.ᜅ = true;
				this.\u1736 |= ZipEntryTimestamp.Windows;
				this.ᜆ = true;
				num2 = 1;
				continue;
			}
			case 5:
			{
				short num4;
				if (num4 == 24)
				{
					num2 = 3;
					continue;
				}
				goto IL_0174;
			}
			case 6:
			{
				short num5;
				if (num5 == 1)
				{
					num2 = 0;
					continue;
				}
				goto IL_0174;
			}
			}
			if (A_2 != 32)
			{
				num2 = 2;
			}
			else
			{
				A_1 += 4;
				short num5 = (short)((int)A_0[A_1] + (int)A_0[A_1 + 1] * 256);
				short num4 = (short)((int)A_0[A_1 + 2] + (int)A_0[A_1 + 3] * 256);
				A_1 += 4;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0172;
				default:
					if (false)
					{
					}
					num2 = 6;
					break;
				}
			}
		}
		IL_004C:
		throw new sprᜢ(string.Format(PdfNamedAction.b("놐뎒삔練ﲘ\ue39a\ued9c爵슠힢삤쎦覨쾪첬\udbae킰삲\udcb4춶\udcb8鮺閼达맀룂\uf5c4ﷆ釈ￊ냌\ue6ce\uf1d0뗒뫔ꗖ律闚觜駞닠쏢釤軦蓨軪黬쿮铰诲致藶飸\udbfa鯼雾搀漂愄✆栈缊ⴌ缎縐怒簔挖瀘琚猜㼞ᄠ嬢帤ᘦጨ猪\u1c2c\u192e䰰", num), A_2, A_3));
		IL_0172:
		IL_0174:
		if (true)
		{
		}
		return A_1;
	}

	// Token: 0x0600639C RID: 25500 RVA: 0x004EE67C File Offset: 0x004ED67C
	internal void ᜈ(Stream A_0)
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
		this.ᜄ(A_0);
	}

	// Token: 0x0600639D RID: 25501 RVA: 0x004EE6C0 File Offset: 0x004ED6C0
	private void ᜄ(Stream A_0)
	{
		switch (0)
		{
		default:
		{
			byte[] array;
			int num;
			for (;;)
			{
				array = new byte[4096];
				num = 0;
				array[num++] = 80;
				array[num++] = 75;
				array[num++] = 1;
				array[num++] = 2;
				array[num++] = (byte)(this.\u1738 & 255);
				array[num++] = (byte)(((int)this.\u1738 & 65280) >> 8);
				int num2 = 53;
				for (;;)
				{
					int num3;
					int num4;
					short num5;
					byte[] array2;
					short num6;
					short num7;
					int num8;
					short num9;
					short num10;
					switch (num2)
					{
					case 0:
						if (num3 != 0)
						{
							num2 = 38;
							continue;
						}
						goto IL_0966;
					case 1:
						if (this.\u1734 == NullableBool.True)
						{
							num2 = 8;
							continue;
						}
						array[num++] = (byte)(this.ᜣ & 255L);
						array[num++] = (byte)((this.ᜣ & 65280L) >> 8);
						array[num++] = (byte)((this.ᜣ & 16711680L) >> 16);
						array[num++] = (byte)((this.ᜣ & (long)((ulong)(-16777216))) >> 24);
						num2 = 37;
						continue;
					case 2:
						if (num4 >= (int)num5)
						{
							num2 = 49;
							continue;
						}
						array[num + num4] = array2[num4];
						num4++;
						num2 = 21;
						continue;
					case 3:
						num2 = 29;
						continue;
					case 4:
						if (true)
						{
						}
						goto IL_0768;
					case 5:
						goto IL_07A0;
					case 6:
						num6 = 0;
						goto IL_06B2;
					case 7:
						num4 = 0;
						num2 = 31;
						continue;
					case 8:
						num4 = 0;
						num2 = 28;
						continue;
					case 9:
						if (num4 >= 8)
						{
							num2 = 26;
							continue;
						}
						array[num++] = byte.MaxValue;
						num4++;
						num2 = 12;
						continue;
					case 10:
						if (this.ᜑ != null)
						{
							num2 = 20;
							continue;
						}
						num2 = 17;
						continue;
					case 11:
						goto IL_019B;
					case 12:
						goto IL_03FF;
					case 13:
						if (num4 >= (int)num7)
						{
							num2 = 50;
							continue;
						}
						array[num + num4] = this.\u1718[num4];
						num4++;
						num2 = 22;
						continue;
					case 14:
						if (num4 < num3)
						{
							num2 = 52;
							continue;
						}
						goto IL_07A0;
					case 15:
						num8 = this.ᜑ.Length;
						goto IL_093B;
					case 16:
						goto IL_07B6;
					case 17:
						num8 = 0;
						goto IL_093B;
					case 18:
						array[num++] = (this.\u1735 ? 1 : 0);
						array[num++] = 0;
						array[num++] = (byte)(this.\u173A & 255);
						array[num++] = (byte)((this.\u173A & 65280) >> 8);
						array[num++] = (byte)((this.\u173A & 16711680) >> 16);
						array[num++] = (byte)(((long)this.\u173A & (long)((ulong)(-16777216))) >> 24);
						num2 = 1;
						continue;
					case 19:
						goto IL_01EF;
					case 20:
						num2 = 15;
						continue;
					case 21:
						goto IL_039B;
					case 22:
						goto IL_066D;
					case 23:
						num6 = (short)this.\u1718.Length;
						goto IL_06B2;
					case 24:
						num2 = 51;
						continue;
					case 25:
						num2 = 23;
						continue;
					case 26:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_062F;
						default:
							if (false)
							{
							}
							num2 = 16;
							continue;
						}
						break;
					case 27:
						num9 = 45;
						goto IL_0506;
					case 28:
						goto IL_0768;
					case 29:
						num9 = 20;
						goto IL_0506;
					case 30:
						goto IL_0375;
					case 31:
						goto IL_03FF;
					case 32:
						goto IL_024B;
					case 33:
						if (num3 + num > array.Length)
						{
							num2 = 48;
							continue;
						}
						goto IL_019B;
					case 34:
						if (this.\u1718 != null)
						{
							num2 = 25;
							continue;
						}
						num2 = 6;
						continue;
					case 35:
						if (num + num4 >= array.Length)
						{
							num2 = 5;
							continue;
						}
						array[num + num4] = this.ᜑ[num4];
						num4++;
						num2 = 43;
						continue;
					case 36:
						if (this.\u173B())
						{
							num2 = 40;
							continue;
						}
						goto IL_024B;
					case 37:
						goto IL_0754;
					case 38:
						num4 = 0;
						num2 = 30;
						continue;
					case 39:
						goto IL_07B6;
					case 40:
						num10 &= -9;
						num2 = 32;
						continue;
					case 41:
						if (this.\u1734 == NullableBool.True)
						{
							num2 = 7;
							continue;
						}
						array[num++] = (byte)(this.\u1712 & 255L);
						array[num++] = (byte)((this.\u1712 & 65280L) >> 8);
						array[num++] = (byte)((this.\u1712 & 16711680L) >> 16);
						array[num++] = (byte)((this.\u1712 & (long)((ulong)(-16777216))) >> 24);
						array[num++] = (byte)(this.\u1714 & 255L);
						array[num++] = (byte)((this.\u1714 & 65280L) >> 8);
						array[num++] = (byte)((this.\u1714 & 16711680L) >> 16);
						array[num++] = (byte)((this.\u1714 & (long)((ulong)(-16777216))) >> 24);
						num2 = 39;
						continue;
					case 42:
						if (this.\u1718 != null)
						{
							num2 = 46;
							continue;
						}
						goto IL_01EF;
					case 43:
						goto IL_0375;
					case 44:
						if (num4 >= 4)
						{
							num2 = 24;
							continue;
						}
						array[num++] = byte.MaxValue;
						num4++;
						num2 = 4;
						continue;
					case 45:
						goto IL_039B;
					case 46:
						num4 = 0;
						num2 = 54;
						continue;
					case 47:
						goto IL_07B1;
					case 48:
						num3 = array.Length - num;
						num2 = 11;
						continue;
					case 49:
						num += num4;
						num2 = 42;
						continue;
					case 50:
						num += num4;
						goto IL_062F;
					case 51:
						goto IL_0754;
					case 52:
						num2 = 35;
						continue;
					case 53:
						if (this.\u1734 != NullableBool.True)
						{
							num2 = 3;
							continue;
						}
						num2 = 27;
						continue;
					case 54:
						goto IL_066D;
					}
					break;
					IL_019B:
					array[num++] = (byte)(num3 & 255);
					array[num++] = (byte)((num3 & 65280) >> 8);
					array[num++] = 0;
					array[num++] = 0;
					num2 = 18;
					continue;
					IL_01EF:
					num2 = 0;
					continue;
					IL_024B:
					array[num++] = (byte)(num10 & 255);
					array[num++] = (byte)(((int)num10 & 65280) >> 8);
					array[num++] = (byte)(this.\u1718() & 255);
					array[num++] = (byte)(((int)this.\u1718() & 65280) >> 8);
					array[num++] = (byte)(this.\u1715 & 255);
					array[num++] = (byte)((this.\u1715 & 65280) >> 8);
					array[num++] = (byte)((this.\u1715 & 16711680) >> 16);
					array[num++] = (byte)(((long)this.\u1715 & (long)((ulong)(-16777216))) >> 24);
					array[num++] = (byte)(this.\u1717 & 255);
					array[num++] = (byte)((this.\u1717 & 65280) >> 8);
					array[num++] = (byte)((this.\u1717 & 16711680) >> 16);
					array[num++] = (byte)(((long)this.\u1717 & (long)((ulong)(-16777216))) >> 24);
					num4 = 0;
					num2 = 41;
					continue;
					IL_0375:
					num2 = 14;
					continue;
					IL_039B:
					num2 = 2;
					continue;
					IL_03FF:
					num2 = 9;
					continue;
					IL_0506:
					short num11 = num9;
					array[num++] = (byte)(num11 & 255);
					array[num++] = (byte)(((int)num11 & 65280) >> 8);
					num10 = this.ᜍ;
					num2 = 36;
					continue;
					IL_062F:
					num2 = 19;
					continue;
					IL_066D:
					num2 = 13;
					continue;
					IL_06B2:
					num7 = num6;
					array[num++] = (byte)(num7 & 255);
					array[num++] = (byte)(((int)num7 & 65280) >> 8);
					num2 = 10;
					continue;
					IL_0754:
					num4 = 0;
					num2 = 45;
					continue;
					IL_0768:
					num2 = 44;
					continue;
					IL_07A0:
					num += num4;
					num2 = 47;
					continue;
					IL_07B6:
					array2 = this.ᜄ();
					num5 = (short)array2.Length;
					array[num++] = (byte)(num5 & 255);
					array[num++] = (byte)(((int)num5 & 65280) >> 8);
					this.\u1732 = this.\u1734 == NullableBool.True;
					this.\u1718 = this.ᜀ(true);
					num2 = 34;
					continue;
					IL_093B:
					num3 = num8;
					num2 = 33;
				}
			}
			IL_07B1:
			IL_0966:
			A_0.Write(array, 0, num);
			return;
		}
		}
	}

	// Token: 0x0600639E RID: 25502 RVA: 0x004EF03C File Offset: 0x004EE03C
	private byte[] ᜀ(bool A_0)
	{
		switch (0)
		{
		default:
		{
			byte[] array2;
			for (;;)
			{
				ArrayList arrayList = new ArrayList();
				int num = 28;
				for (;;)
				{
					int num2;
					int num3;
					byte[] array;
					int num4;
					int num8;
					int num9;
					switch (num)
					{
					case 0:
						num2 += 8;
						num = 26;
						continue;
					case 1:
						num3 = 4 + (A_0 ? 28 : 16);
						array = new byte[num3];
						num4 = 0;
						num = 5;
						continue;
					case 2:
						if (!A_0)
						{
							num = 23;
							continue;
						}
						goto IL_0529;
					case 3:
						goto IL_00E1;
					case 4:
						num2 = 9;
						num = 34;
						continue;
					case 5:
						if (this.\u1732)
						{
							num = 12;
							continue;
						}
						array[num4++] = 153;
						array[num4++] = 153;
						goto IL_02E7;
					case 6:
						goto IL_053F;
					case 7:
						goto IL_0529;
					case 8:
						goto IL_04CB;
					case 9:
						num4 += 8;
						Array.Copy(BitConverter.GetBytes(this.ᜣ), 0, array, num4, 8);
						num4 += 8;
						Array.Copy(BitConverter.GetBytes(0), 0, array, num4, 4);
						num = 16;
						continue;
					case 10:
						goto IL_01D5;
					case 11:
						num = 24;
						continue;
					case 12:
						array[num4++] = 1;
						array[num4++] = 0;
						num = 3;
						continue;
					case 13:
						if (this.ᜅ)
						{
							num = 18;
							continue;
						}
						goto IL_04FD;
					case 14:
						if (this.ᜅ)
						{
							num = 11;
							continue;
						}
						goto IL_0180;
					case 15:
						goto IL_0180;
					case 16:
						goto IL_01A5;
					case 17:
						goto IL_00E1;
					case 18:
						num = 30;
						continue;
					case 19:
						return array2;
					case 20:
					{
						int num5;
						array2 = new byte[num5];
						int num6 = 0;
						num = 32;
						continue;
					}
					case 21:
						if (A_0)
						{
							num = 9;
							continue;
						}
						goto IL_01A5;
					case 22:
					{
						int num5 = 0;
						int num7 = 0;
						int num6 = 0;
						num = 8;
						continue;
					}
					case 23:
						num8 = (int)(this.ᜃ - spr\u19E3.\u1737).TotalSeconds;
						Array.Copy(BitConverter.GetBytes(num8), 0, array, num9, 4);
						num9 += 4;
						num8 = (int)(this.ᜄ - spr\u19E3.\u1737).TotalSeconds;
						Array.Copy(BitConverter.GetBytes(num8), 0, array, num9, 4);
						num9 += 4;
						num = 7;
						continue;
					case 24:
						if (this.ᜆ)
						{
							num = 27;
							continue;
						}
						goto IL_0180;
					case 25:
						goto IL_04CB;
					case 26:
						goto IL_05DB;
					case 27:
					{
						array = new byte[36];
						int num10 = 0;
						array[num10++] = 10;
						array[num10++] = 0;
						array[num10++] = 32;
						array[num10++] = 0;
						num10 += 4;
						array[num10++] = 1;
						array[num10++] = 0;
						array[num10++] = 24;
						array[num10++] = 0;
						long num11 = this.ᜂ.ToFileTime();
						Array.Copy(BitConverter.GetBytes(num11), 0, array, num10, 8);
						num10 += 8;
						num11 = this.ᜃ.ToFileTime();
						Array.Copy(BitConverter.GetBytes(num11), 0, array, num10, 8);
						num10 += 8;
						num11 = this.ᜄ.ToFileTime();
						Array.Copy(BitConverter.GetBytes(num11), 0, array, num10, 8);
						num10 += 8;
						arrayList.Add(array);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02E7;
						default:
							if (false)
							{
							}
							num = 15;
							continue;
						}
						break;
					}
					case 28:
						if (this.ᜠ.\u171E != Zip64Option.Default)
						{
							num = 31;
							continue;
						}
						goto IL_01D5;
					case 29:
					{
						int num6;
						if (num6 >= arrayList.Count)
						{
							num = 19;
							continue;
						}
						int num7;
						Array.Copy((byte[])arrayList[num6], 0, array2, num7, ((byte[])arrayList[num6]).Length);
						num7 += ((byte[])arrayList[num6]).Length;
						num6++;
						num = 6;
						continue;
					}
					case 30:
						if (this.ᜇ)
						{
							num = 4;
							continue;
						}
						goto IL_04FD;
					case 31:
						num = 1;
						continue;
					case 32:
						goto IL_053F;
					case 33:
						goto IL_04FD;
					case 34:
						if (!A_0)
						{
							num = 0;
							continue;
						}
						goto IL_05DB;
					case 35:
					{
						if (true)
						{
						}
						int num6;
						if (num6 >= arrayList.Count)
						{
							num = 20;
							continue;
						}
						int num5;
						num5 += ((byte[])arrayList[num6]).Length;
						num6++;
						num = 25;
						continue;
					}
					case 36:
						if (arrayList.Count > 0)
						{
							num = 22;
							continue;
						}
						return array2;
					}
					break;
					IL_00E1:
					array[num4++] = (byte)(num3 - 4);
					array[num4++] = 0;
					Array.Copy(BitConverter.GetBytes(this.\u1714), 0, array, num4, 8);
					num4 += 8;
					Array.Copy(BitConverter.GetBytes(this.\u1712), 0, array, num4, 8);
					num = 21;
					continue;
					IL_0180:
					num = 13;
					continue;
					IL_01A5:
					arrayList.Add(array);
					num = 10;
					continue;
					IL_01D5:
					num = 14;
					continue;
					IL_02E7:
					num = 17;
					continue;
					IL_04CB:
					num = 35;
					continue;
					IL_04FD:
					array2 = null;
					num = 36;
					continue;
					IL_0529:
					arrayList.Add(array);
					num = 33;
					continue;
					IL_053F:
					num = 29;
					continue;
					IL_05DB:
					array = new byte[num2];
					num9 = 0;
					array[num9++] = 85;
					array[num9++] = 84;
					array[num9++] = (byte)(num2 - 4);
					array[num9++] = 0;
					array[num9++] = 7;
					num8 = (int)(this.ᜂ - spr\u19E3.\u1737).TotalSeconds;
					Array.Copy(BitConverter.GetBytes(num8), 0, array, num9, 4);
					num9 += 4;
					num = 2;
				}
			}
			return array2;
		}
		}
	}

	// Token: 0x0600639F RID: 25503 RVA: 0x004EF6C0 File Offset: 0x004EE6C0
	private Encoding ᜅ()
	{
		this.ᜑ = spr\u19E3.\u171D.GetBytes(this.ᜏ);
		string @string = spr\u19E3.\u171D.GetString(this.ᜑ, 0, this.ᜑ.Length);
		if (!(@string == this.ᜏ))
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0040;
			}
			if (false)
			{
			}
			this.ᜑ = this.\u171E.GetBytes(this.ᜏ);
			return this.\u171E;
		}
		IL_0040:
		if (true)
		{
		}
		return spr\u19E3.\u171D;
	}

	// Token: 0x060063A0 RID: 25504 RVA: 0x004EF760 File Offset: 0x004EE760
	private byte[] ᜄ()
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			string text2;
			byte[] array;
			Encoding encoding;
			for (;;)
			{
				string text = this.\u171E().Replace(PdfNamedAction.b("했", num), PdfNamedAction.b("Ꚉ", num));
				int num2 = 21;
				for (;;)
				{
					string @string;
					switch (num2)
					{
					case 0:
						if (this.\u171E().Length >= 4)
						{
							num2 = 23;
							continue;
						}
						goto IL_03A9;
					case 1:
						text2 = text.Substring(2);
						goto IL_016F;
					case 2:
						goto IL_02C1;
					case 3:
						if (this.\u171E().Length >= 3)
						{
							num2 = 16;
							continue;
						}
						goto IL_04E1;
					case 4:
						goto IL_03FF;
					case 5:
						if (this.ᜏ.Length != 0)
						{
							num2 = 18;
							continue;
						}
						goto IL_04F4;
					case 6:
						goto IL_0162;
					case 7:
						if (text[0] == '/')
						{
							num2 = 31;
							continue;
						}
						goto IL_03A9;
					case 8:
						num2 = 10;
						continue;
					case 9:
						goto IL_04DC;
					case 10:
						if (this.\u171E()[1] == ':')
						{
							num2 = 13;
							continue;
						}
						goto IL_0180;
					case 11:
						goto IL_03FF;
					case 12:
						if (text[2] == '/')
						{
							num2 = 27;
							continue;
						}
						goto IL_0180;
					case 13:
						num2 = 12;
						continue;
					case 14:
						goto IL_0476;
					case 15:
					{
						int num3 = text.IndexOf('/', 2);
						num2 = 37;
						continue;
					}
					case 16:
						num2 = 34;
						continue;
					case 17:
						if (text[1] == '/')
						{
							num2 = 15;
							continue;
						}
						goto IL_03A9;
					case 18:
						this.ᜑ = this.\u171E.GetBytes(this.ᜏ);
						num2 = 2;
						continue;
					case 19:
						if (@string == text2)
						{
							num2 = 33;
							continue;
						}
						array = this.\u171E.GetBytes(text2);
						num2 = 38;
						continue;
					case 20:
						num2 = 32;
						continue;
					case 21:
						if (this.ᜈ)
						{
							num2 = 20;
							continue;
						}
						goto IL_0180;
					case 22:
						if (this.ᜏ != null)
						{
							num2 = 25;
							continue;
						}
						goto IL_039C;
					case 23:
						num2 = 7;
						continue;
					case 24:
						goto IL_03FF;
					case 25:
						num2 = 28;
						continue;
					case 26:
						if (text[1] == '/')
						{
							num2 = 1;
							continue;
						}
						goto IL_04E1;
					case 27:
						text2 = text.Substring(3);
						num2 = 4;
						continue;
					case 28:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_016F;
						default:
							if (false)
							{
							}
							if (this.ᜏ.Length == 0)
							{
								num2 = 6;
								continue;
							}
							encoding = this.ᜅ();
							num2 = 30;
							continue;
						}
						break;
					case 29:
						num2 = 5;
						continue;
					case 30:
						if (encoding.CodePage == 437)
						{
							num2 = 9;
							continue;
						}
						goto IL_028B;
					case 31:
						num2 = 17;
						continue;
					case 32:
						if (this.\u171E().Length >= 3)
						{
							num2 = 8;
							continue;
						}
						goto IL_0180;
					case 33:
						num2 = 22;
						continue;
					case 34:
						if (text[0] == '.')
						{
							num2 = 36;
							continue;
						}
						goto IL_04E1;
					case 35:
						goto IL_03FF;
					case 36:
						num2 = 26;
						continue;
					case 37:
					{
						int num3;
						if (num3 == -1)
						{
							num2 = 14;
							continue;
						}
						text2 = text.Substring(num3 + 1);
						num2 = 24;
						continue;
					}
					case 38:
						if (this.ᜏ != null)
						{
							num2 = 29;
							continue;
						}
						goto IL_04F4;
					}
					break;
					IL_016F:
					num2 = 11;
					continue;
					IL_0180:
					num2 = 0;
					continue;
					IL_03A9:
					num2 = 3;
					continue;
					IL_03FF:
					array = spr\u19E3.\u171D.GetBytes(text2);
					@string = spr\u19E3.\u171D.GetString(array, 0, array.Length);
					this.ᜑ = null;
					num2 = 19;
					continue;
					IL_04E1:
					text2 = text;
					num2 = 35;
				}
			}
			IL_0162:
			goto IL_039C;
			IL_028B:
			this.ᜟ = encoding;
			array = encoding.GetBytes(text2);
			return array;
			IL_02C1:
			goto IL_04F4;
			IL_039C:
			this.ᜟ = spr\u19E3.\u171D;
			return array;
			IL_0476:
			throw new ArgumentException(PdfNamedAction.b("\udd88\ue38a\ue88c꾎\ue190\uf292\ue194ﾖ릘ﶚ\uf29c\ued9e膠힢춤욦\udda8讪좬솮얰솲체鞶\ud8b8쮺춼\udabeꃀ뇂뛄\ue7c6뷈\ua4ca\uedcc귎듐\uf3d2럔뛖뷘럚ꓜ\uffde蟠賢韤諦裨鿪駬諮闰", num));
			IL_04DC:
			this.ᜟ = spr\u19E3.\u171D;
			return array;
			IL_04F4:
			this.ᜟ = this.\u171E;
			return array;
		}
		}
	}

	// Token: 0x060063A1 RID: 25505 RVA: 0x004EFC70 File Offset: 0x004EEC70
	private bool ᜃ()
	{
		int num = 8;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 6;
				continue;
			case 1:
				if (this.ᜀ != null)
				{
					num = 0;
					continue;
				}
				goto IL_010B;
			case 2:
				return false;
			case 3:
				if (!this.ᜮ.CanSeek)
				{
					num = 9;
					continue;
				}
				goto IL_00EB;
			case 4:
				if (this.ᜠ.ᜭ() == CompressionLevel.None)
				{
					num = 7;
					continue;
				}
				num = 18;
				continue;
			case 5:
				return false;
			case 6:
				if (this.ᜐ() - 12L > this.ᜢ())
				{
					goto IL_010B;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
					if (false)
					{
					}
					num = 10;
					continue;
				}
				break;
			case 7:
				return false;
			case 9:
				goto IL_0226;
			case 10:
				return false;
			case 11:
				if (this.\u1719() != null)
				{
					num = 17;
					continue;
				}
				return true;
			case 12:
				if (this.ᜎ == 0)
				{
					num = 2;
					continue;
				}
				num = 4;
				continue;
			case 13:
				return false;
			case 14:
				if (this.ᜪ == ZipEntrySource.Stream)
				{
					num = 19;
					continue;
				}
				goto IL_00EB;
			case 15:
				return false;
			case 16:
				if (this.ᜧ())
				{
					num = 15;
					continue;
				}
				num = 14;
				continue;
			case 17:
				goto IL_012C;
			case 18:
				if (this.\u1712 < this.\u1714)
				{
					num = 13;
					continue;
				}
				num = 16;
				continue;
			case 19:
				num = 3;
				continue;
			}
			if (this.\u1714 < 16L)
			{
				num = 5;
				continue;
			}
			num = 12;
			continue;
			IL_00EB:
			num = 1;
			continue;
			IL_010B:
			num = 11;
		}
		return false;
		IL_012C:
		return this.\u1719()(this.\u1714, this.\u1712, this.\u171E());
		IL_0226:
		return false;
	}

	// Token: 0x060063A2 RID: 25506 RVA: 0x004EFEAC File Offset: 0x004EEEAC
	private static bool ᜀ(string A_0)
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
		return !spr\u19E3.\u173F.IsMatch(A_0);
	}

	// Token: 0x060063A3 RID: 25507 RVA: 0x004EFEF8 File Offset: 0x004EEEF8
	private bool ᜂ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_0084;
			case 2:
				goto IL_0054;
			case 3:
				if (this.ᜋ != null)
				{
					num = 1;
					continue;
				}
				return true;
			}
			if (true)
			{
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
				if (this.ᜊ != null)
				{
					num = 2;
					continue;
				}
				break;
			}
			num = 3;
		}
		IL_0054:
		return spr\u19E3.ᜀ(this.ᜊ);
		IL_0084:
		return spr\u19E3.ᜀ(this.ᜋ);
	}

	// Token: 0x060063A4 RID: 25508 RVA: 0x004EFF98 File Offset: 0x004EEF98
	private void ᜀ(int A_0)
	{
		int num = 12;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_024F;
			case 1:
			{
				long length;
				if (length == 0L)
				{
					num = 4;
					continue;
				}
				goto IL_01D7;
			}
			case 2:
				if (this.ᜮ.CanSeek)
				{
					if (true)
					{
					}
					num = 23;
					continue;
				}
				goto IL_01D7;
			case 3:
			{
				if (this.ᜪ == ZipEntrySource.Stream)
				{
					num = 11;
					continue;
				}
				FileInfo fileInfo = new FileInfo(this.ᜬ());
				long length2 = fileInfo.Length;
				num = 19;
				continue;
			}
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_018F;
				}
				break;
			case 5:
				goto IL_01CD;
			case 6:
				num = 13;
				continue;
			case 7:
				goto IL_0283;
			case 8:
				num = 2;
				continue;
			case 9:
				return;
			case 10:
				if (!this.ᜉ)
				{
					num = 6;
					continue;
				}
				goto IL_021C;
			case 11:
				num = 20;
				continue;
			case 13:
				if (this.ᜠ.ᜭ() == CompressionLevel.None)
				{
					num = 21;
					continue;
				}
				num = 15;
				continue;
			case 14:
				if (this.ᜡ != -1L)
				{
					num = 9;
					continue;
				}
				num = 3;
				continue;
			case 15:
				if (this.ᜰ() != null)
				{
					num = 22;
					continue;
				}
				num = 7;
				continue;
			case 16:
				goto IL_00A4;
			case 17:
				if (this.\u173B())
				{
					num = 16;
					continue;
				}
				num = 14;
				continue;
			case 18:
				goto IL_007C;
			case 19:
			{
				long length2;
				if (length2 == 0L)
				{
					num = 5;
					continue;
				}
				goto IL_01D7;
			}
			case 20:
				if (this.ᜮ != null)
				{
					num = 8;
					continue;
				}
				goto IL_01D7;
			case 21:
				goto IL_021A;
			case 22:
				num = 0;
				continue;
			case 23:
			{
				long length = this.ᜮ.Length;
				num = 1;
				continue;
			}
			}
			IL_0070:
			if (A_0 > 1)
			{
				num = 18;
				continue;
			}
			num = 17;
			continue;
			goto IL_0070;
			IL_01D7:
			num = 10;
		}
		IL_007C:
		this.ᜎ = 0;
		return;
		IL_00A4:
		this.ᜎ = 0;
		return;
		IL_018F:
		if (false)
		{
		}
		this.ᜎ = 0;
		return;
		IL_01CD:
		this.ᜎ = 0;
		return;
		IL_021A:
		IL_021C:
		this.ᜎ = 0;
		return;
		IL_024F:
		this.ᜎ = (this.ᜰ()(this.ᜬ(), this.ᜋ) ? 8 : 0);
		return;
		IL_0283:
		this.ᜎ = (this.ᜂ() ? 8 : 0);
	}

	// Token: 0x060063A5 RID: 25509 RVA: 0x004F0240 File Offset: 0x004EF240
	private void ᜀ(Stream A_0, int A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = 0;
				spr\u23A7 spr_u23A = A_0 as spr\u23A7;
				int num3 = 2;
				for (;;)
				{
					byte[] array;
					int num4;
					short num5;
					short num6;
					byte[] array2;
					short num7;
					switch (num3)
					{
					case 0:
						if (!this.\u1732)
						{
							num3 = 39;
							continue;
						}
						num3 = 12;
						continue;
					case 1:
						num3 = 43;
						continue;
					case 2:
						this.ᜣ = ((spr_u23A != null) ? spr_u23A.ᜆ() : A_0.Position);
						array = new byte[512];
						num4 = 0;
						array[num4++] = 80;
						array[num4++] = 75;
						array[num4++] = 3;
						array[num4++] = 4;
						num3 = 30;
						continue;
					case 3:
						num5 = (short)this.\u1718.Length;
						goto IL_06A7;
					case 4:
						if (this.\u1732)
						{
							num3 = 37;
							continue;
						}
						array[num4++] = (byte)(this.\u1712 & 255L);
						array[num4++] = (byte)((this.\u1712 & 65280L) >> 8);
						array[num4++] = (byte)((this.\u1712 & 16711680L) >> 16);
						array[num4++] = (byte)((this.\u1712 & (long)((ulong)(-16777216))) >> 24);
						array[num4++] = (byte)(this.\u1714 & 255L);
						array[num4++] = (byte)((this.\u1714 & 65280L) >> 8);
						array[num4++] = (byte)((this.\u1714 & 16711680L) >> 16);
						array[num4++] = (byte)((this.\u1714 & (long)((ulong)(-16777216))) >> 24);
						num3 = 40;
						continue;
					case 5:
						goto IL_0520;
					case 6:
						goto IL_079C;
					case 7:
						if (num2 >= num4)
						{
							num3 = 27;
							continue;
						}
						this.ᜢ[num2] = array[num2];
						num2++;
						num3 = 11;
						continue;
					case 8:
						goto IL_03DA;
					case 9:
						goto IL_06F7;
					case 10:
						goto IL_06F7;
					case 11:
						goto IL_081C;
					case 12:
						num6 = 45;
						goto IL_0236;
					case 13:
						this.\u1732 = this.ᜠ.\u171E == Zip64Option.Always || (this.ᜠ.\u171E == Zip64Option.AsNecessary && !A_0.CanSeek);
						num3 = 0;
						continue;
					case 14:
						if ((uint)this.ᜣ >= 4294967295U)
						{
							num3 = 24;
							continue;
						}
						goto IL_01B1;
					case 15:
						if (num2 >= 8)
						{
							num3 = 1;
							continue;
						}
						goto IL_0502;
					case 16:
						if (this.\u1718 != null)
						{
							num3 = 38;
							continue;
						}
						goto IL_07D3;
					case 17:
						num3 = 47;
						continue;
					case 18:
						num4 += num2;
						num3 = 23;
						continue;
					case 19:
						this.ᜍ = (short)((ushort)this.ᜍ | 8);
						num3 = 50;
						continue;
					case 20:
						num3 = 3;
						continue;
					case 21:
						this.\u1714 = 0L;
						this.\u1712 = 0L;
						this.\u1717 = 0;
						this.\u1716 = false;
						num3 = 8;
						continue;
					case 22:
						this.ᜍ = (short)((ushort)this.ᜍ | 2048);
						num3 = 46;
						continue;
					case 23:
						goto IL_07D3;
					case 24:
						goto IL_019B;
					case 25:
						if (this.ᜡ == -1L)
						{
							num3 = 21;
							continue;
						}
						goto IL_03DA;
					case 26:
						if (this.ᜮ().CodePage == Encoding.UTF8.CodePage)
						{
							num3 = 22;
							continue;
						}
						goto IL_02E8;
					case 27:
						return;
					case 28:
						if (this.\u173B())
						{
							num3 = 45;
							continue;
						}
						goto IL_0368;
					case 29:
						if (num2 >= this.\u1718.Length)
						{
							num3 = 18;
							continue;
						}
						array[num4 + num2] = this.\u1718[num2];
						num2++;
						num3 = 35;
						continue;
					case 30:
						if (this.ᜠ.\u171E == Zip64Option.Default)
						{
							num3 = 34;
							continue;
						}
						goto IL_01B1;
					case 31:
						goto IL_073A;
					case 32:
						if (num2 < array2.Length)
						{
							num3 = 17;
							continue;
						}
						goto IL_073A;
					case 33:
						num6 = 20;
						goto IL_0236;
					case 34:
						num3 = 14;
						continue;
					case 35:
						goto IL_079C;
					case 36:
						num5 = 0;
						goto IL_06A7;
					case 37:
						num2 = 0;
						num3 = 5;
						continue;
					case 38:
						num2 = 0;
						num3 = 6;
						continue;
					case 39:
						num3 = 33;
						continue;
					case 40:
						goto IL_0615;
					case 41:
						this.ᜍ = (this.\u171C() ? 1 : 0);
						num3 = 26;
						continue;
					case 42:
						goto IL_0368;
					case 43:
						goto IL_0615;
					case 44:
						if (this.\u1718 != null)
						{
							num3 = 20;
							continue;
						}
						num3 = 36;
						continue;
					case 45:
						num7 &= -9;
						num3 = 42;
						continue;
					case 46:
						if (true)
						{
						}
						goto IL_02E8;
					case 47:
						if (num4 + num2 >= array.Length)
						{
							num3 = 31;
							continue;
						}
						array[num4 + num2] = array2[num2];
						num2++;
						num3 = 9;
						continue;
					case 48:
						goto IL_0520;
					case 49:
						if (!A_0.CanSeek)
						{
							num3 = 19;
							continue;
						}
						goto IL_0328;
					case 50:
						goto IL_0328;
					case 51:
						goto IL_081C;
					}
					break;
					IL_01B1:
					num3 = 13;
					continue;
					IL_0236:
					short num8 = num6;
					array[num4++] = (byte)(num8 & 255);
					array[num4++] = (byte)(((int)num8 & 65280) >> 8);
					array2 = this.ᜄ();
					short num9 = (short)array2.Length;
					num3 = 41;
					continue;
					IL_02E8:
					num3 = 49;
					continue;
					IL_0328:
					num7 = this.ᜍ;
					num3 = 28;
					continue;
					IL_0368:
					array[num4++] = (byte)(num7 & 255);
					array[num4++] = (byte)(((int)num7 & 65280) >> 8);
					num3 = 25;
					continue;
					IL_03DA:
					this.ᜀ(A_1);
					array[num4++] = (byte)(this.\u1718() & 255);
					array[num4++] = (byte)(((int)this.\u1718() & 65280) >> 8);
					this.\u1715 = spr\u1FAC.ᜀ(this.\u1737());
					array[num4++] = (byte)(this.\u1715 & 255);
					array[num4++] = (byte)((this.\u1715 & 65280) >> 8);
					array[num4++] = (byte)((this.\u1715 & 16711680) >> 16);
					array[num4++] = (byte)(((long)this.\u1715 & (long)((ulong)(-16777216))) >> 24);
					array[num4++] = (byte)(this.\u1717 & 255);
					array[num4++] = (byte)((this.\u1717 & 65280) >> 8);
					array[num4++] = (byte)((this.\u1717 & 16711680) >> 16);
					array[num4++] = (byte)(((long)this.\u1717 & (long)((ulong)(-16777216))) >> 24);
					num3 = 4;
					continue;
					IL_0502:
					array[num4++] = byte.MaxValue;
					num2++;
					num3 = 48;
					continue;
					IL_0615:
					array[num4++] = (byte)(num9 & 255);
					array[num4++] = (byte)(((int)num9 & 65280) >> 8);
					this.\u1718 = this.ᜀ(false);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0502;
					default:
						if (false)
						{
						}
						num3 = 44;
						continue;
					}
					IL_0520:
					num3 = 15;
					continue;
					IL_06A7:
					short num10 = num5;
					array[num4++] = (byte)(num10 & 255);
					array[num4++] = (byte)(((int)num10 & 65280) >> 8);
					num2 = 0;
					num3 = 10;
					continue;
					IL_06F7:
					num3 = 32;
					continue;
					IL_073A:
					num4 += num2;
					num3 = 16;
					continue;
					IL_079C:
					num3 = 29;
					continue;
					IL_07D3:
					this.ᜥ = num4;
					A_0.Write(array, 0, num4);
					this.ᜢ = new byte[num4];
					num2 = 0;
					num3 = 51;
					continue;
					IL_081C:
					num3 = 7;
				}
			}
			IL_019B:
			throw new spr\u2263(PdfNamedAction.b("캀\ue582\ue384\uf486\uec88ﾊ권\uf88e\uf890\ue792ﶔﺖ\uf798뮚\ue99c\uf79e쒠莢\udfa4캦\ud9a8讪첬\uddae튰\udbb2\udcb4솶\udcb8鮺\ud8bc잾ꋀꛂꃄꏆ뫈\uebca\ufdcc럎韐闒鏔釖鿘鷚鯜駞쿠쏢ꛤ裦蟨飪蓬诮铰臲헴蓶鳸迺觼雾漀搂┄猆愈渊ⴌ娎成瘒伔縖椘ⴚ⤜䠞䤠䘢䬤琦䠨崪䐬䄮嘰ጲ䔴䔶嘸䬺堼䴾㕀㩂敄⡆❈歊㥌❎㑐獒པ㹖⥘ᵚ㑜㍞Ѡ䍢\u0c64०\u1a68Ὢ౬Ůተᙲ孴", num));
		}
	}

	// Token: 0x060063A6 RID: 25510 RVA: 0x004F0A88 File Offset: 0x004EFA88
	private int ᜁ()
	{
		int num = 7;
		for (;;)
		{
			Stream stream;
			switch (num)
			{
			case 0:
				stream.Close();
				num = 3;
				continue;
			case 1:
				goto IL_00EC;
			case 2:
				this.ᜀ();
				stream = this.ᜮ;
				if (true)
				{
				}
				num = 9;
				continue;
			case 3:
				goto IL_00B6;
			case 4:
				if (this.ᜮ == null)
				{
					num = 0;
					continue;
				}
				goto IL_00B6;
			case 5:
				if (this.ᜪ == ZipEntrySource.Stream)
				{
					num = 2;
					continue;
				}
				stream = File.Open(this.ᜬ(), FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
				num = 1;
				continue;
			case 6:
				goto IL_0095;
			case 8:
				goto IL_00C8;
			case 9:
				goto IL_00EC;
			}
			if (this.\u1716)
			{
				break;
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
				num = 6;
				continue;
			}
			IL_0095:
			num = 5;
			continue;
			IL_00B6:
			this.\u1716 = true;
			num = 8;
			continue;
			IL_00EC:
			sprὟ sprὟ = new sprὟ();
			this.\u1717 = sprὟ.ᜀ(stream);
			num = 4;
		}
		IL_00C8:
		return this.\u1717;
	}

	// Token: 0x060063A7 RID: 25511 RVA: 0x004F0BC8 File Offset: 0x004EFBC8
	private void ᜀ()
	{
		int num = 16;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.ᜯ.ᜀ())
				{
					num2 = 7;
					continue;
				}
				goto IL_0065;
			case 1:
				goto IL_0049;
			case 2:
				if (this.ᜮ.CanSeek)
				{
					num2 = 3;
					continue;
				}
				num2 = 6;
				continue;
			case 3:
				goto IL_0082;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0065;
				default:
					goto IL_0123;
				}
				break;
			case 6:
				if (this.ᜣ() == EncryptionAlgorithm.PkzipWeak)
				{
					num2 = 4;
					continue;
				}
				return;
			case 7:
				goto IL_00B1;
			}
			if (this.ᜮ == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 0;
			continue;
			IL_0065:
			num2 = 2;
		}
		IL_0049:
		throw new spr\u2263(string.Format(PdfNamedAction.b("\uda8d\uf88f\uf791뒓ﾕ\uf697\uea99\ue99b\uea9d肟톡킣풥춧쮩솫躭\ud9af솱钳\ud8b5춷횹킻麽ꚿ귁뛃\ue6c5귇\ua4c9룋볍ꧏ\uf2d1\uf3d3귕\ue8d7ꟙﯛ\uf0dd", num), this.\u171E()));
		IL_0082:
		this.ᜯ = new spr\u1CCA(this.ᜮ.Position);
		return;
		IL_00B1:
		this.ᜮ.Position = this.ᜯ.ᜄ();
		return;
		IL_0123:
		if (false)
		{
		}
		if (true)
		{
		}
		throw new spr\u2263(PdfNamedAction.b("잍\ue48f늑ﶓ\ue595뢗\uf499\uf39b\uea9d肟튡쮣향\udba7쎩캫슭햯銱삳\ud9b5颷쾹쾻\udbbd\ue0bf鋁迃鳅臇髉\ueccbꯍ뻏뇑ꛓ꿕꣗껙뗛뇝軟싡诣裥죧诩쳫胭鿯鳱\ud9f3藵鷷鿹韻鿽拿渁愃★笇縉縋欍焏缑", num));
	}

	// Token: 0x060063A8 RID: 25512 RVA: 0x004F0D18 File Offset: 0x004EFD18
	internal void ᜁ(spr\u19E3 A_0)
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
		this.ᜡ = A_0.ᜡ;
		this.ᜀ(A_0.\u1718());
		this.\u1713 = A_0.\u1713;
		this.\u1714 = A_0.\u1714;
		this.ᜍ = A_0.ᜍ;
		this.ᜪ = A_0.ᜪ;
		this.ᜁ = A_0.ᜁ;
		this.ᜂ = A_0.ᜂ;
		this.ᜃ = A_0.ᜃ;
		this.ᜄ = A_0.ᜄ;
		this.ᜅ = A_0.ᜅ;
		this.ᜇ = A_0.ᜇ;
		this.ᜆ = A_0.ᜆ;
	}

	// Token: 0x060063A9 RID: 25513 RVA: 0x004F0DF0 File Offset: 0x004EFDF0
	private void ᜃ(Stream A_0)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			byte[] array;
			for (;;)
			{
				Stream stream = null;
				int num2 = 35;
				for (;;)
				{
					int num5;
					switch (num2)
					{
					case 0:
						if (this.ᜠ.\u171E == Zip64Option.Default)
						{
							num2 = 8;
							continue;
						}
						goto IL_06A4;
					case 1:
						goto IL_0C09;
					case 2:
						this.\u1733 = ((this.\u1712 >= (long)((ulong)(-1)) || this.\u1714 >= (long)((ulong)(-1)) || this.ᜣ >= (long)((ulong)(-1))) ? NullableBool.True : NullableBool.False);
						num2 = 0;
						continue;
					case 3:
						if (this.ᜣ() == EncryptionAlgorithm.PkzipWeak)
						{
							if (true)
							{
							}
							num2 = 32;
							continue;
						}
						goto IL_0555;
					case 4:
					{
						this.\u1734 = ((this.ᜠ.\u171E == Zip64Option.Always || this.\u1733 == NullableBool.True) ? NullableBool.True : NullableBool.False);
						short num3 = (short)((int)this.ᜢ[26] + (int)this.ᜢ[27] * 256);
						short num4 = (short)((int)this.ᜢ[28] + (int)this.ᜢ[29] * 256);
						num2 = 28;
						continue;
					}
					case 5:
						if (this.\u1734 == NullableBool.True)
						{
							num2 = 6;
							continue;
						}
						array[num5++] = (byte)(this.\u1712 & 255L);
						array[num5++] = (byte)((this.\u1712 & 65280L) >> 8);
						array[num5++] = (byte)((this.\u1712 & 16711680L) >> 16);
						array[num5++] = (byte)((this.\u1712 & (long)((ulong)(-16777216))) >> 24);
						array[num5++] = (byte)(this.\u1714 & 255L);
						array[num5++] = (byte)((this.\u1714 & 65280L) >> 8);
						array[num5++] = (byte)((this.\u1714 & 16711680L) >> 16);
						array[num5++] = (byte)((this.\u1714 & (long)((ulong)(-16777216))) >> 24);
						num2 = 1;
						continue;
					case 6:
						Array.Copy(BitConverter.GetBytes(this.\u1712), 0, array, num5, 8);
						num5 += 8;
						Array.Copy(BitConverter.GetBytes(this.\u1714), 0, array, num5, 8);
						num5 += 8;
						num2 = 15;
						continue;
					case 7:
						if (this.ᜩ != null)
						{
							num2 = 29;
							continue;
						}
						goto IL_0555;
					case 8:
						num2 = 12;
						continue;
					case 9:
					{
						A_0.Seek(this.ᜣ, SeekOrigin.Begin);
						A_0.Write(this.ᜢ, 0, this.ᜢ.Length);
						spr\u23A7 spr_u23A = A_0 as spr\u23A7;
						num2 = 17;
						continue;
					}
					case 10:
					{
						short num4;
						if (num4 != 0)
						{
							num2 = 31;
							continue;
						}
						goto IL_09C2;
					}
					case 11:
					{
						if (this.ᜱ)
						{
							num2 = 13;
							continue;
						}
						spr\u1CFD spr_u1CFD;
						this.\u1714 = spr_u1CFD.ᜃ();
						spr\u23A7 spr_u23A2;
						this.\u1713 = spr_u23A2.ᜆ();
						this.\u1712 = this.\u1713;
						this.\u1717 = spr_u1CFD.ᜀ();
						num2 = 7;
						continue;
					}
					case 12:
						if (this.\u1733 == NullableBool.True)
						{
							num2 = 20;
							continue;
						}
						goto IL_06A4;
					case 13:
						return;
					case 14:
					{
						int num6;
						if (num6 >= 8)
						{
							num2 = 30;
							continue;
						}
						this.ᜢ[num5++] = byte.MaxValue;
						num6++;
						num2 = 18;
						continue;
					}
					case 15:
						goto IL_0B28;
					case 16:
						if ((this.ᜍ & 8) != 8)
						{
							num2 = 9;
							continue;
						}
						num2 = 25;
						continue;
					case 17:
					{
						spr\u23A7 spr_u23A;
						if (spr_u23A != null)
						{
							num2 = 19;
							continue;
						}
						goto IL_0A51;
					}
					case 18:
						goto IL_0780;
					case 19:
					{
						spr\u23A7 spr_u23A;
						spr_u23A.ᜁ((long)this.ᜢ.Length);
						num2 = 21;
						continue;
					}
					case 20:
						goto IL_068E;
					case 21:
						goto IL_0A4F;
					case 22:
					{
						this.ᜢ[4] = 45;
						this.ᜢ[5] = 0;
						int num6 = 0;
						num2 = 23;
						continue;
					}
					case 23:
						goto IL_0780;
					case 24:
					{
						short num7;
						if (num7 == 16)
						{
							num2 = 33;
							continue;
						}
						goto IL_09C2;
					}
					case 25:
						array = new byte[16 + ((this.\u1734 == NullableBool.True) ? 8 : 0)];
						num5 = 0;
						Array.Copy(BitConverter.GetBytes(134695760), 0, array, num5, 4);
						num5 += 4;
						Array.Copy(BitConverter.GetBytes(this.\u1717), 0, array, num5, 4);
						num5 += 4;
						num2 = 5;
						continue;
					case 26:
						goto IL_09C2;
					case 27:
						goto IL_09C2;
					case 28:
						if (this.\u1734 == NullableBool.True)
						{
							num2 = 22;
							continue;
						}
						this.ᜢ[4] = 20;
						this.ᜢ[5] = 0;
						num5 = 18;
						this.ᜢ[num5++] = (byte)(this.\u1712 & 255L);
						this.ᜢ[num5++] = (byte)((this.\u1712 & 65280L) >> 8);
						this.ᜢ[num5++] = (byte)((this.\u1712 & 16711680L) >> 16);
						this.ᜢ[num5++] = (byte)((this.\u1712 & (long)((ulong)(-16777216))) >> 24);
						this.ᜢ[num5++] = (byte)(this.\u1714 & 255L);
						this.ᜢ[num5++] = (byte)((this.\u1714 & 65280L) >> 8);
						this.ᜢ[num5++] = (byte)((this.\u1714 & 16711680L) >> 16);
						this.ᜢ[num5++] = (byte)((this.\u1714 & (long)((ulong)(-16777216))) >> 24);
						num2 = 10;
						continue;
					case 29:
						num2 = 3;
						continue;
					case 30:
					{
						short num3;
						num5 = (int)(30 + num3);
						this.ᜢ[num5++] = 1;
						this.ᜢ[num5++] = 0;
						num5 += 2;
						Array.Copy(BitConverter.GetBytes(this.\u1714), 0, this.ᜢ, num5, 8);
						num5 += 8;
						Array.Copy(BitConverter.GetBytes(this.\u1712), 0, this.ᜢ, num5, 8);
						num2 = 27;
						continue;
					}
					case 31:
					{
						short num3;
						num5 = (int)(30 + num3);
						short num7 = (short)((int)this.ᜢ[num5 + 2] + (int)this.ᜢ[num5 + 3] * 256);
						num2 = 24;
						continue;
					}
					case 32:
						this.\u1712 += 12L;
						num2 = 34;
						continue;
					case 33:
						this.ᜢ[num5++] = 153;
						this.ᜢ[num5++] = 153;
						num2 = 26;
						continue;
					case 34:
						goto IL_0555;
					case 35:
						try
						{
							this.ᜡ = A_0.Position;
						}
						catch
						{
						}
						try
						{
							for (;;)
							{
								long num8 = 0L;
								num2 = 7;
								for (;;)
								{
									spr\u1CFD spr_u1CFD;
									spr\u23A7 spr_u23A2;
									Stream stream2;
									sprῪ sprῪ;
									Stream stream3;
									bool flag;
									byte[] array2;
									switch (num2)
									{
									case 0:
										if (this.ᜠ.ᜭ() != CompressionLevel.None)
										{
											goto IL_026A;
										}
										goto IL_027B;
									case 1:
										sprῪ = new sprῪ(stream2, CompressionMode.Compress, this.ᜠ.ᜭ(), true);
										num2 = 2;
										continue;
									case 2:
										if (this.ᜠ.\u171A() > 0)
										{
											num2 = 21;
											continue;
										}
										goto IL_032C;
									case 3:
										goto IL_021C;
									case 4:
										stream3.Close();
										num2 = 18;
										continue;
									case 5:
										if (this.ᜣ() == EncryptionAlgorithm.PkzipWeak)
										{
											num2 = 10;
											continue;
										}
										goto IL_03E5;
									case 6:
										goto IL_030E;
									case 7:
									{
										if (this.ᜪ == ZipEntrySource.Stream)
										{
											num2 = 23;
											continue;
										}
										FileShare fileShare = FileShare.ReadWrite;
										FileInfo fileInfo = new FileInfo(this.ᜬ());
										num8 = fileInfo.Length;
										stream = File.Open(this.ᜬ(), FileMode.Open, FileAccess.Read, fileShare);
										num2 = 16;
										continue;
									}
									case 8:
										goto IL_0290;
									case 9:
										goto IL_0432;
									case 10:
										stream2 = new spr\u1800(spr_u23A2, this.ᜀ, CryptoMode.Encrypt);
										num2 = 14;
										continue;
									case 11:
										goto IL_021C;
									case 12:
										goto IL_032C;
									case 13:
										try
										{
											num8 = this.ᜮ.Length;
											goto IL_0353;
										}
										catch (NotSupportedException)
										{
											goto IL_0353;
										}
										goto IL_03E5;
									case 14:
										goto IL_03E5;
									case 15:
										if (flag)
										{
											num2 = 4;
											continue;
										}
										goto IL_0411;
									case 16:
										goto IL_0353;
									case 17:
										if (this.\u1718() == 8)
										{
											num2 = 22;
											continue;
										}
										goto IL_027B;
									case 18:
										goto IL_0411;
									case 19:
										if (!this.ᜱ)
										{
											num2 = 11;
											continue;
										}
										goto IL_0290;
									case 20:
									{
										int num9;
										if ((num9 = spr\u1FAC.ᜀ(spr_u1CFD, array2, 0, array2.Length, this.\u171E())) == 0)
										{
											num2 = 8;
											continue;
										}
										stream3.Write(array2, 0, num9);
										this.ᜀ(spr_u1CFD.ᜃ(), num8);
										num2 = 19;
										continue;
									}
									case 21:
										sprῪ.ᜀ(this.ᜠ.\u171A());
										num2 = 12;
										continue;
									case 22:
										num2 = 0;
										continue;
									case 23:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_026A;
										default:
											if (false)
											{
											}
											this.ᜀ();
											stream = this.ᜮ;
											num2 = 13;
											continue;
										}
										break;
									case 24:
										goto IL_030E;
									}
									break;
									IL_021C:
									num2 = 20;
									continue;
									IL_026A:
									num2 = 1;
									continue;
									IL_027B:
									stream3 = stream2;
									num2 = 24;
									continue;
									IL_0290:
									num2 = 15;
									continue;
									IL_030E:
									array2 = new byte[this.ᜍ()];
									num2 = 3;
									continue;
									IL_032C:
									sprῪ.ᜀ(this.ᜠ.ᜰ());
									flag = true;
									stream3 = sprῪ;
									num2 = 6;
									continue;
									IL_0353:
									spr_u1CFD = new spr\u1CFD(stream);
									spr_u23A2 = new spr\u23A7(A_0);
									stream2 = spr_u23A2;
									num2 = 5;
									continue;
									IL_03E5:
									flag = false;
									num2 = 17;
									continue;
									IL_0411:
									stream2.Flush();
									stream2.Close();
									this.ᜦ = 0;
									num2 = 9;
								}
							}
							IL_0432:;
						}
						finally
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									if (stream != null)
									{
										num2 = 1;
										continue;
									}
									goto IL_0496;
								case 1:
									stream.Close();
									num2 = 3;
									continue;
								case 3:
									goto IL_047D;
								case 4:
									num2 = 0;
									continue;
								}
								if (this.ᜪ == ZipEntrySource.Stream)
								{
									break;
								}
								num2 = 4;
							}
							IL_047D:
							IL_0496:;
						}
						num2 = 11;
						continue;
					}
					break;
					IL_0555:
					num5 = 8;
					this.ᜢ[num5++] = (byte)(this.\u1718() & 255);
					this.ᜢ[num5++] = (byte)(((int)this.\u1718() & 65280) >> 8);
					num5 = 14;
					this.ᜢ[num5++] = (byte)(this.\u1717 & 255);
					this.ᜢ[num5++] = (byte)((this.\u1717 & 65280) >> 8);
					this.ᜢ[num5++] = (byte)((this.\u1717 & 16711680) >> 16);
					this.ᜢ[num5++] = (byte)(((long)this.\u1717 & (long)((ulong)(-16777216))) >> 24);
					num2 = 2;
					continue;
					IL_06A4:
					num2 = 4;
					continue;
					IL_0780:
					num2 = 14;
					continue;
					IL_09C2:
					num2 = 16;
				}
			}
			return;
			IL_068E:
			throw new spr\u2263(PdfNamedAction.b("잃\ue985\ue587憎ﺋ\ueb8d\ue38f\ue191\uf193\uf295뢗\uf599\uee9b뺝\uf59f첡잣즥얧\udaa9\udeab쮭쎯솱톳튵颷즹햻쒽ꖿ\ueec1\ue4c3꧅뫇\ueac9ꏋ\ua8cd뛏ꇑ뇓ꋕ\uf8d7뿙ꓛ뷝藟蟡胣闥죧黩蓫语탯鿱闳軵釷韹觻鏽\u20ff琁攃樅紇漉∋⸍匏紑稓攕焗縙礛氝\u001f儡䄣別尧䌩䈫䤭\u102f䘱尳匵ᠷ漹伻嬽ᨿ⭁㑃灅籇ᵉ\u244b⭍㹏ő㕓⁕ㅗ㑙㭛繝\u105fၡ\u0b63ᙥ൧ᡩᡫ\u176d偯ᵱ\u1a73噵౷ቹ\u197b幽\uda7f\ueb81\uf483삅\ue187\ue689\ue98b꺍憐ﲑ\ue793\ue295聯\uf499ﾛﮝ躟", num));
			IL_0A4F:
			IL_0A51:
			A_0.Seek(this.\u1712, SeekOrigin.Current);
			return;
			IL_0B28:
			IL_0C09:
			A_0.Write(array, 0, array.Length);
			this.ᜦ += array.Length;
			return;
		}
		}
	}

	// Token: 0x060063AA RID: 25514 RVA: 0x004F1A74 File Offset: 0x004F0A74
	private void ᜀ(Exception A_0)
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
		this.ᜱ = this.ᜠ.ᜀ(this, A_0);
	}

	// Token: 0x060063AB RID: 25515 RVA: 0x004F1AC4 File Offset: 0x004F0AC4
	internal void ᜉ(Stream A_0)
	{
		int num = 9;
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = false;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0051;
					case 1:
						goto IL_00BD;
					case 2:
						if (this.ᜪ == ZipEntrySource.ZipFile)
						{
							num2 = 3;
							continue;
						}
						goto IL_00BF;
					case 3:
						num2 = 5;
						continue;
					case 4:
						goto IL_0086;
					case 5:
						if (!this.\u171A)
						{
							num2 = 1;
							continue;
						}
						goto IL_00BF;
					case 6:
						if (flag)
						{
							num2 = 4;
							continue;
						}
						goto IL_0051;
					}
					break;
					IL_0051:
					num2 = 2;
					continue;
					try
					{
						IL_00BF:
						num2 = 12;
						for (;;)
						{
							int num3;
							bool flag2;
							switch (num2)
							{
							case 0:
								if (num3 > 1)
								{
									num2 = 16;
									continue;
								}
								num2 = 2;
								continue;
							case 1:
							{
								A_0.Seek(this.ᜣ, SeekOrigin.Begin);
								A_0.SetLength(A_0.Position);
								spr\u23A7 spr_u23A = A_0 as spr\u23A7;
								num2 = 10;
								continue;
							}
							case 2:
								if (!A_0.CanSeek)
								{
									num2 = 17;
									continue;
								}
								flag2 = this.ᜃ();
								num2 = 5;
								continue;
							case 3:
								goto IL_01A0;
							case 4:
								goto IL_023F;
							case 5:
								goto IL_023F;
							case 6:
								this.\u1733 = ((this.ᜣ >= (long)((ulong)(-1))) ? NullableBool.True : NullableBool.False);
								num2 = 7;
								continue;
							case 7:
								this.\u1734 = ((this.ᜠ.\u171E == Zip64Option.Always || this.\u1733 == NullableBool.True) ? NullableBool.True : NullableBool.False);
								num2 = 3;
								continue;
							case 8:
								this.\u171C = false;
								flag = true;
								num2 = 9;
								continue;
							case 9:
								goto IL_02E9;
							case 10:
							{
								spr\u23A7 spr_u23A;
								if (spr_u23A != null)
								{
									num2 = 11;
									continue;
								}
								goto IL_02B4;
							}
							case 11:
							{
								spr\u23A7 spr_u23A;
								spr_u23A.ᜁ(this.ᜤ);
								num2 = 18;
								continue;
							}
							case 13:
								goto IL_023F;
							case 14:
								goto IL_01B7;
							case 15:
								if (!flag2)
								{
									num2 = 8;
									continue;
								}
								goto IL_01B7;
							case 16:
								flag2 = false;
								num2 = 4;
								continue;
							case 17:
								flag2 = false;
								num2 = 13;
								continue;
							case 18:
								goto IL_02B4;
							case 19:
								this.ᜀ(A_0, 1);
								num2 = 6;
								continue;
							case 20:
								if (flag2)
								{
									num2 = 1;
									continue;
								}
								goto IL_02B4;
							}
							if (this.\u173B())
							{
								num2 = 19;
								continue;
							}
							flag2 = true;
							num3 = 0;
							num2 = 14;
							continue;
							IL_01B7:
							num3++;
							this.ᜀ(A_0, num3);
							this.ᜂ(A_0);
							num2 = 0;
							continue;
							IL_023F:
							num2 = 20;
							continue;
							IL_02B4:
							num2 = 15;
						}
						IL_01A0:
						return;
						IL_02E9:
						goto IL_006E;
					}
					catch (Exception ex)
					{
						ZipErrorAction zipErrorAction = this.\u1717();
						int num4 = 0;
						while (this.\u1717() != ZipErrorAction.Throw)
						{
							if (this.\u1717() == ZipErrorAction.Skip)
							{
								goto IL_03E6;
							}
							IL_043B:
							if (this.\u1717() != ZipErrorAction.Retry)
							{
								if (num4 > 0)
								{
									throw;
								}
								if (this.\u1717() == ZipErrorAction.InvokeErrorEvent)
								{
									this.ᜀ(ex);
									if (this.ᜱ)
									{
										flag = true;
										goto IL_043D;
									}
								}
								num4++;
								continue;
							}
							IL_03E6:
							if (!A_0.CanSeek)
							{
								throw;
							}
							long position = A_0.Position;
							A_0.Seek(this.ᜣ, SeekOrigin.Begin);
							long position2 = A_0.Position;
							A_0.SetLength(A_0.Position);
							spr\u23A7 spr_u23A2 = A_0 as spr\u23A7;
							if (spr_u23A2 != null)
							{
								spr_u23A2.ᜁ(position - position2);
							}
							if (this.\u1717() == ZipErrorAction.Skip)
							{
								if (this.ᜠ.\u1718() != null)
								{
									this.ᜠ.\u1718().WriteLine(PdfNamedAction.b("풆\ue288\ue28aﶌﾎ\uf890ﶒ\uf294랖ﾘ\uf29a\uf19c爵膠\ud8a2閤\udaa6覨莪좬\ud7ae튰횲어쎶킸풺펼薾\ue1c0룂\uf4c4뫆\ue0c8", num), this.ᜬ(), ex);
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_043B;
								default:
									if (false)
									{
									}
									this.\u171C = true;
									flag = true;
									break;
								}
							}
							else
							{
								this.ᜀ(zipErrorAction);
							}
							IL_043D:
							goto IL_006E;
						}
						throw;
					}
					return;
					IL_006E:
					num2 = 6;
				}
			}
			IL_0086:
			if (true)
			{
			}
			return;
			IL_00BD:
			this.ᜀ(A_0);
			return;
		}
	}

	// Token: 0x060063AC RID: 25516 RVA: 0x004F1F30 File Offset: 0x004F0F30
	private void ᜂ(Stream A_0)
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
		this.ᜁ(A_0);
		this.ᜃ(A_0);
		this.ᜤ = (long)this.ᜥ + this.\u1713 + (long)this.ᜦ;
	}

	// Token: 0x060063AD RID: 25517 RVA: 0x004F1F98 File Offset: 0x004F0F98
	private void ᜁ(Stream A_0)
	{
		int num = 3;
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
				byte[] array;
				switch (num)
				{
				case 0:
				{
					this.ᜀ = spr\u1AE9.ᜀ(this.ᜩ);
					Random random = new Random();
					array = new byte[12];
					random.NextBytes(array);
					num = 8;
					continue;
				}
				case 1:
					goto IL_00DE;
				case 2:
					goto IL_00DE;
				case 4:
					return;
				case 5:
					this.\u1715 = spr\u1FAC.ᜀ(this.\u1737());
					array[11] = (byte)((this.\u1715 >> 8) & 255);
					goto IL_0169;
				case 6:
					if (this.ᜣ() == EncryptionAlgorithm.PkzipWeak)
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					return;
				case 7:
					return;
				case 8:
					if ((this.ᜍ & 8) == 8)
					{
						num = 5;
						continue;
					}
					this.ᜁ();
					array[11] = (byte)((this.\u1717 >> 24) & 255);
					num = 1;
					continue;
				}
				if (this.ᜩ == null)
				{
					num = 7;
					continue;
				}
				num = 6;
				continue;
				IL_00DE:
				byte[] array2 = this.ᜀ.ᜀ(array, array.Length);
				A_0.Write(array2, 0, array2.Length);
				this.ᜥ += array2.Length;
				num = 4;
				continue;
			}
			}
			IL_0169:
			num = 2;
		}
	}

	// Token: 0x060063AE RID: 25518 RVA: 0x004F2120 File Offset: 0x004F1120
	private void ᜀ(Stream A_0)
	{
		int num = 18;
		int num2 = 7;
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
				bool flag;
				spr\u1CFD spr_u1CFD;
				bool flag2;
				switch (num2)
				{
				case 0:
					goto IL_01D8;
				case 1:
					if (flag)
					{
						num2 = 6;
						continue;
					}
					this.ᜀ(A_0, spr_u1CFD);
					num2 = 17;
					continue;
				case 2:
					flag2 = true;
					goto IL_0187;
				case 3:
					goto IL_01CD;
				case 4:
					if (this.ᜠ.ᜥ() != Zip64Option.Default)
					{
						num2 = 5;
						continue;
					}
					goto IL_0179;
				case 5:
					goto IL_0130;
				case 6:
					this.ᜁ(A_0, spr_u1CFD);
					num2 = 3;
					continue;
				case 8:
					goto IL_0213;
				case 9:
					num2 = 16;
					continue;
				case 10:
					num2 = 4;
					continue;
				case 11:
					num2 = 12;
					continue;
				case 12:
					flag2 = this.ᜠ.ᜥ() == Zip64Option.Always;
					goto IL_0187;
				case 13:
					flag2 = false;
					goto IL_0187;
				case 14:
					if (!this.ᜧ)
					{
						num2 = 11;
						continue;
					}
					num2 = 13;
					continue;
				case 15:
					goto IL_009E;
				case 16:
					if (this.ᜧ)
					{
						num2 = 10;
						continue;
					}
					goto IL_0130;
				case 17:
					goto IL_01CD;
				case 18:
					if (true)
					{
					}
					if (!this.\u1719)
					{
						num2 = 9;
						continue;
					}
					goto IL_0179;
				}
				if (this.ᜋ() == 0)
				{
					num2 = 15;
					continue;
				}
				spr_u1CFD = new spr\u1CFD(this.ᜡ());
				num2 = 18;
				continue;
				IL_0130:
				num2 = 14;
				continue;
				IL_0179:
				num2 = 2;
				continue;
				IL_0187:
				flag = flag2;
				num2 = 1;
				continue;
				IL_01CD:
				num2 = 0;
				continue;
			}
			}
			IL_01D8:
			this.\u1733 = ((this.\u1712 >= (long)((ulong)(-1)) || this.\u1714 >= (long)((ulong)(-1)) || this.ᜣ >= (long)((ulong)(-1))) ? NullableBool.True : NullableBool.False);
			num2 = 8;
		}
		IL_009E:
		throw new spr\u1FCE(PdfNamedAction.b("튏\uf391\uf093뚕\uf097ﾙﶛ瞧얟킡蒣쪥춧쒩쮫\udaad\ud8af鲱", num));
		IL_0213:
		this.\u1734 = ((this.ᜠ.\u171E == Zip64Option.Always || this.\u1733 == NullableBool.True) ? NullableBool.True : NullableBool.False);
	}

	// Token: 0x060063AF RID: 25519 RVA: 0x004F2368 File Offset: 0x004F1368
	private void ᜁ(Stream A_0, spr\u1CFD A_1)
	{
		int num = 11;
		switch (0)
		{
		default:
			for (;;)
			{
				if (true)
				{
				}
				byte[] array = new byte[this.ᜍ()];
				Stream stream = this.ᜡ();
				long num2 = this.ᜣ;
				int num3 = this.ᜋ();
				this.ᜀ(A_0, 0);
				int num4 = 6;
				for (;;)
				{
					int num5;
					byte[] array2;
					long num6;
					int num8;
					switch (num4)
					{
					case 0:
						num5 = 16;
						num4 = 24;
						continue;
					case 1:
						goto IL_0382;
					case 2:
						goto IL_02C1;
					case 3:
						goto IL_0232;
					case 4:
						goto IL_0495;
					case 5:
						if ((this.ᜍ & 8) == 8)
						{
							num4 = 0;
							continue;
						}
						goto IL_0497;
					case 6:
						if (!this.\u171E().EndsWith(PdfNamedAction.b("Ꚉ", num)))
						{
							num4 = 11;
							continue;
						}
						goto IL_0497;
					case 7:
						A_0.Write(array2, 0, 8);
						num4 = 18;
						continue;
					case 8:
						if (num6 <= 0L)
						{
							num4 = 13;
							continue;
						}
						num4 = 17;
						continue;
					case 9:
						if (this.\u1714 > (long)((ulong)(-1)))
						{
							num4 = 22;
							continue;
						}
						A_0.Write(array2, 16, 4);
						this.ᜦ -= 8;
						num4 = 21;
						continue;
					case 10:
						if (!this.ᜱ)
						{
							num4 = 2;
							continue;
						}
						goto IL_043B;
					case 11:
					{
						long num7 = num2 + (long)num3;
						num7 -= (long)this.ᜟ();
						this.ᜥ += this.ᜟ();
						this.ᜠ.ᜀ(num7);
						num6 = this.\u1712;
						num4 = 1;
						continue;
					}
					case 12:
						num8 = (int)num6;
						goto IL_026F;
					case 13:
						goto IL_043B;
					case 14:
						num4 = 28;
						continue;
					case 15:
					{
						byte[] array3 = new byte[4];
						A_0.Write(array2, 0, 8);
						A_0.Write(array2, 8, 4);
						A_0.Write(array3, 0, 4);
						A_0.Write(array2, 12, 4);
						A_0.Write(array3, 0, 4);
						this.ᜦ += 8;
						num4 = 29;
						continue;
					}
					case 16:
						if (!this.ᜧ)
						{
							num4 = 14;
							continue;
						}
						goto IL_02F1;
					case 17:
						if (num6 <= (long)array.Length)
						{
							num4 = 23;
							continue;
						}
						num4 = 20;
						continue;
					case 18:
						if (this.\u1712 > (long)((ulong)(-1)))
						{
							num4 = 4;
							continue;
						}
						A_0.Write(array2, 8, 4);
						num4 = 9;
						continue;
					case 19:
						if (this.ᜠ.ᜥ() == Zip64Option.Default)
						{
							num4 = 7;
							continue;
						}
						goto IL_0168;
					case 20:
						num8 = array.Length;
						goto IL_026F;
					case 21:
						goto IL_0425;
					case 22:
						goto IL_01D3;
					case 23:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02C1;
						default:
							if (false)
							{
							}
							num4 = 12;
							continue;
						}
						break;
					case 24:
						if (this.ᜧ)
						{
							num4 = 26;
							continue;
						}
						goto IL_0232;
					case 25:
						goto IL_0308;
					case 26:
						num5 += 8;
						num4 = 3;
						continue;
					case 27:
						num4 = 19;
						continue;
					case 28:
						if (this.ᜠ.ᜥ() == Zip64Option.Always)
						{
							num4 = 15;
							continue;
						}
						goto IL_02F1;
					case 29:
						goto IL_022D;
					case 30:
						if (this.ᜧ)
						{
							num4 = 27;
							continue;
						}
						goto IL_0168;
					}
					break;
					IL_0168:
					num4 = 16;
					continue;
					IL_0232:
					array2 = new byte[num5];
					stream.Read(array2, 0, num5);
					num4 = 30;
					continue;
					IL_026F:
					int num9 = num8;
					int num10 = A_1.Read(array, 0, num9);
					A_0.Write(array, 0, num10);
					num6 -= (long)num10;
					this.ᜀ(A_1.ᜃ(), this.\u1712);
					num4 = 10;
					continue;
					IL_02F1:
					A_0.Write(array2, 0, num5);
					num4 = 25;
					continue;
					IL_0382:
					num4 = 8;
					continue;
					IL_02C1:
					goto IL_0382;
					IL_043B:
					num4 = 5;
				}
			}
			IL_01D3:
			throw new InvalidOperationException(PdfNamedAction.b("펈슊\udd8c릎ꖐ뎒ﲔ\ue496릘\ue99a\uf89c\uee9e풠쪢\ud7a4슦춨", num));
			IL_022D:
			IL_0308:
			IL_0425:
			goto IL_0497;
			IL_0495:
			throw new InvalidOperationException(PdfNamedAction.b("펈슊\udd8c릎ꖐ뎒ﲔ\ue496릘\ue99a\uf89c\uee9e풠쪢\ud7a4슦춨", num));
			IL_0497:
			this.ᜤ = (long)this.ᜥ + this.\u1713 + (long)this.ᜦ;
			return;
		}
	}

	// Token: 0x060063B0 RID: 25520 RVA: 0x004F2828 File Offset: 0x004F1828
	private void ᜀ(Stream A_0, spr\u1CFD A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				byte[] array = new byte[this.ᜍ()];
				this.ᜠ.ᜀ(this.ᜣ);
				int num = 6;
				for (;;)
				{
					spr\u23A7 spr_u23A;
					long num2;
					int num3;
					switch (num)
					{
					case 0:
						num = 7;
						continue;
					case 1:
						this.ᜤ = (long)this.ᜥ + this.\u1713 + (long)this.ᜦ;
						if (true)
						{
						}
						num = 9;
						continue;
					case 2:
						return;
					case 3:
						this.ᜣ = ((spr_u23A != null) ? spr_u23A.ᜆ() : A_0.Position);
						num2 = this.ᜤ;
						num = 11;
						continue;
					case 4:
						return;
					case 5:
						if (num2 <= (long)array.Length)
						{
							num = 0;
							continue;
						}
						num = 12;
						continue;
					case 6:
						if (this.ᜤ == 0L)
						{
							num = 1;
							continue;
						}
						goto IL_0091;
					case 7:
						num3 = (int)num2;
						goto IL_0176;
					case 8:
						if (this.ᜱ)
						{
							num = 2;
							continue;
						}
						goto IL_00F8;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							goto IL_0091;
						}
						break;
					case 10:
						if (num2 <= 0L)
						{
							num = 4;
							continue;
						}
						num = 5;
						continue;
					case 11:
						goto IL_00F8;
					case 12:
						num3 = array.Length;
						goto IL_0176;
					}
					break;
					IL_0091:
					spr_u23A = A_0 as spr\u23A7;
					num = 3;
					continue;
					IL_00F8:
					num = 10;
					continue;
					IL_0176:
					int num4 = num3;
					int num5 = A_1.Read(array, 0, num4);
					A_0.Write(array, 0, num5);
					num2 -= (long)num5;
					this.ᜀ(A_1.ᜃ(), this.ᜤ);
					num = 8;
				}
			}
			return;
		}
	}

	// Token: 0x060063B1 RID: 25521 RVA: 0x004F2A10 File Offset: 0x004F1A10
	public spr\u19E3()
	{
		int num = 0;
		this.ᜆ = true;
		this.ᜈ = true;
		this.\u171E = Encoding.GetEncoding(PdfNamedAction.b("㝽쉿쾁낃떅뾇", num));
		this.ᜡ = -1L;
		base..ctor();
	}

	// Token: 0x060063B2 RID: 25522 RVA: 0x004F2A5C File Offset: 0x004F1A5C
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u19E3()
	{
		int num = 1;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u19E3.\u171D = Encoding.GetEncoding(PdfNamedAction.b("㙾쎀캂놄뒆뺈", num));
		spr\u19E3.\u1737 = new DateTime(1970, 1, 1, 0, 0, 0);
		spr\u19E3.\u173F = new Regex(PdfNamedAction.b("坾뺀\uea82겄\ud986ꆈꖊꚌꚎ춐붒붔殺\ue998ꢚ\ue19c\uef9e쾠쒢\ud9a4쎦욨좪햬펮즰\udfb2운쾶언쮺춼쮾맀뿂꿄럆껈럊럌ꛎꇐ㮝\uf1d4", num));
	}

	// Token: 0x04004488 RID: 17544
	internal spr\u1AE9 ᜀ;

	// Token: 0x04004489 RID: 17545
	internal DateTime ᜁ;

	// Token: 0x0400448A RID: 17546
	private DateTime ᜂ;

	// Token: 0x0400448B RID: 17547
	private DateTime ᜃ;

	// Token: 0x0400448C RID: 17548
	private DateTime ᜄ;

	// Token: 0x0400448D RID: 17549
	private bool ᜅ;

	// Token: 0x0400448E RID: 17550
	private bool ᜆ;

	// Token: 0x0400448F RID: 17551
	private bool ᜇ;

	// Token: 0x04004490 RID: 17552
	private bool ᜈ;

	// Token: 0x04004491 RID: 17553
	private bool ᜉ;

	// Token: 0x04004492 RID: 17554
	internal string ᜊ;

	// Token: 0x04004493 RID: 17555
	private string ᜋ;

	// Token: 0x04004494 RID: 17556
	internal short ᜌ;

	// Token: 0x04004495 RID: 17557
	internal short ᜍ;

	// Token: 0x04004496 RID: 17558
	internal short ᜎ;

	// Token: 0x04004497 RID: 17559
	internal string ᜏ;

	// Token: 0x04004498 RID: 17560
	private bool ᜐ;

	// Token: 0x04004499 RID: 17561
	private byte[] ᜑ;

	// Token: 0x0400449A RID: 17562
	internal long \u1712;

	// Token: 0x0400449B RID: 17563
	internal long \u1713;

	// Token: 0x0400449C RID: 17564
	internal long \u1714;

	// Token: 0x0400449D RID: 17565
	internal int \u1715;

	// Token: 0x0400449E RID: 17566
	private bool \u1716;

	// Token: 0x0400449F RID: 17567
	internal int \u1717;

	// Token: 0x040044A0 RID: 17568
	internal byte[] \u1718;

	// Token: 0x040044A1 RID: 17569
	private bool \u1719;

	// Token: 0x040044A2 RID: 17570
	private bool \u171A;

	// Token: 0x040044A3 RID: 17571
	private bool \u171B;

	// Token: 0x040044A4 RID: 17572
	private bool \u171C;

	// Token: 0x040044A5 RID: 17573
	private static readonly Encoding \u171D;

	// Token: 0x040044A6 RID: 17574
	private Encoding \u171E;

	// Token: 0x040044A7 RID: 17575
	private Encoding ᜟ;

	// Token: 0x040044A8 RID: 17576
	internal sprᮏ ᜠ;

	// Token: 0x040044A9 RID: 17577
	internal long ᜡ;

	// Token: 0x040044AA RID: 17578
	private byte[] ᜢ;

	// Token: 0x040044AB RID: 17579
	internal long ᜣ;

	// Token: 0x040044AC RID: 17580
	private long ᜤ;

	// Token: 0x040044AD RID: 17581
	internal int ᜥ;

	// Token: 0x040044AE RID: 17582
	internal int ᜦ;

	// Token: 0x040044AF RID: 17583
	private bool ᜧ;

	// Token: 0x040044B0 RID: 17584
	private uint ᜨ;

	// Token: 0x040044B1 RID: 17585
	internal string ᜩ;

	// Token: 0x040044B2 RID: 17586
	internal ZipEntrySource ᜪ;

	// Token: 0x040044B3 RID: 17587
	internal EncryptionAlgorithm ᜫ;

	// Token: 0x040044B4 RID: 17588
	internal byte[] ᜬ;

	// Token: 0x040044B5 RID: 17589
	internal Stream ᜭ;

	// Token: 0x040044B6 RID: 17590
	private Stream ᜮ;

	// Token: 0x040044B7 RID: 17591
	private spr\u1CCA ᜯ;

	// Token: 0x040044B8 RID: 17592
	private bool ᜰ;

	// Token: 0x040044B9 RID: 17593
	private bool ᜱ;

	// Token: 0x040044BA RID: 17594
	private bool \u1732;

	// Token: 0x040044BB RID: 17595
	private NullableBool \u1733;

	// Token: 0x040044BC RID: 17596
	private NullableBool \u1734;

	// Token: 0x040044BD RID: 17597
	private bool \u1735;

	// Token: 0x040044BE RID: 17598
	private ZipEntryTimestamp \u1736;

	// Token: 0x040044BF RID: 17599
	private static DateTime \u1737;

	// Token: 0x040044C0 RID: 17600
	private short \u1738;

	// Token: 0x040044C1 RID: 17601
	private short \u1739;

	// Token: 0x040044C2 RID: 17602
	private int \u173A;

	// Token: 0x040044C3 RID: 17603
	private short \u173B;

	// Token: 0x040044C4 RID: 17604
	private short \u173C;

	// Token: 0x040044C5 RID: 17605
	private short \u173D;

	// Token: 0x040044C6 RID: 17606
	private int \u173E;

	// Token: 0x040044C7 RID: 17607
	private static readonly Regex \u173F;

	// Token: 0x040044C8 RID: 17608
	[CompilerGenerated]
	private ExtractExistingFileAction ᝀ;

	// Token: 0x040044C9 RID: 17609
	[CompilerGenerated]
	private ZipErrorAction ᝁ;

	// Token: 0x040044CA RID: 17610
	[CompilerGenerated]
	private ReReadApprovalCallback ᝂ;

	// Token: 0x040044CB RID: 17611
	[CompilerGenerated]
	private WantCompressionCallback ᝃ;
}
