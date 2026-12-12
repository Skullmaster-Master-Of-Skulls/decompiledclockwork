using System;
using System.IO;
using System.Text;
using Spire.Xls;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x0200052D RID: 1325
[spr\u2593(TBIFFRecord.QuickTip)]
[CLSCompliant(false)]
internal class sprṲ : spr\u251F
{
	// Token: 0x060050FC RID: 20732 RVA: 0x0032C674 File Offset: 0x0032B674
	public new TAddr ᜀ()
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

	// Token: 0x060050FD RID: 20733 RVA: 0x0032C6B8 File Offset: 0x0032B6B8
	public new void ᜀ(TAddr A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x060050FE RID: 20734 RVA: 0x0032C6FC File Offset: 0x0032B6FC
	public string ᜁ()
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
		return this.ᜃ;
	}

	// Token: 0x060050FF RID: 20735 RVA: 0x0032C740 File Offset: 0x0032B740
	public new void ᜀ(string A_0)
	{
		int num = 10;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜃ = ((A_0[A_0.Length - 1] != '\0') ? (A_0 + RecordTableEnumerator.b("䀿", num)) : A_0);
	}

	// Token: 0x06005100 RID: 20736 RVA: 0x0032C7B8 File Offset: 0x0032B7B8
	public virtual int ᜃ()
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
		return 10;
	}

	// Token: 0x06005101 RID: 20737 RVA: 0x0032C7F8 File Offset: 0x0032B7F8
	public sprṲ()
	{
	}

	// Token: 0x06005102 RID: 20738 RVA: 0x0032C824 File Offset: 0x0032B824
	public sprṲ(Stream A_0, out int A_1)
		: base(A_0, out A_1)
	{
	}

	// Token: 0x06005103 RID: 20739 RVA: 0x0032C850 File Offset: 0x0032B850
	public sprṲ(int A_0)
		: base(A_0)
	{
	}

	// Token: 0x06005104 RID: 20740 RVA: 0x0032C87C File Offset: 0x0032B87C
	public override void ᜂ()
	{
		int num = 14;
		int num3;
		for (;;)
		{
			this.ᜁ = base.ᜌ(0);
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.m_iLength % 2 != 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_0086;
				case 1:
					goto IL_007A;
				case 2:
					goto IL_013A;
				case 3:
					if (this.ᜁ == 2048)
					{
						num2 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0086;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 4:
					goto IL_00E7;
				case 5:
					if (num3 != this.ᜃ.Length - 1)
					{
						num2 = 4;
						continue;
					}
					goto IL_013C;
				}
				break;
				IL_0086:
				this.ᜂ = base.\u1716(2);
				this.ᜃ = Encoding.Unicode.GetString(this.ᜀ, 10, this.m_iLength - 10);
				num3 = this.ᜃ.IndexOf('\0');
				num2 = 5;
			}
		}
		IL_007A:
		throw new sprῩ(RecordTableEnumerator.b("ᕃ㍅ⅇ⥉❋ᩍ㥏≑瑓さㅗ⡙⽛⩝䁟ᕡ\u0b63ᑥ౧䩩ū\u1b6d\u036fٱ味ᑵᵷ婹䱻ٽ끿몁뒃뚅ꚇ", num));
		IL_00E7:
		throw new sprῩ(RecordTableEnumerator.b("ṃ⍅㩇╉態㩍㕏⁑㥓㽕㙗㭙⡛㭝џ䉡ᝣብ\u1a67\u0369ɫ७偯ᙱ\u1b73፵୷婹ቻᅽ\uf47fꊁ\ue283\uef85ﲇꪉ\ue88b\uef8d\ue48f\uf391뒓\uf795\uea97\ue899ﶛ\ue79d躟", num));
		IL_013A:
		throw new sprῩ();
		IL_013C:
		this.ᜃ = this.ᜃ.Remove(num3, 1);
	}

	// Token: 0x06005105 RID: 20741 RVA: 0x0032C9D8 File Offset: 0x0032B9D8
	public override void ᜀ(ExcelVersion A_0)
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
		this.ᜀ = new byte[this.GetStoreSize(ExcelVersion.Version97to2003)];
		base.ᜀ(0, this.ᜁ);
		this.m_iLength = 2;
		base.ᜀ(this.m_iLength, this.ᜂ);
		this.m_iLength += 8;
		byte[] bytes = Encoding.Unicode.GetBytes(this.ᜃ);
		int num = bytes.Length;
		base.ᜁ(this.m_iLength, bytes);
		this.m_iLength += num;
	}

	// Token: 0x06005106 RID: 20742 RVA: 0x0032CA8C File Offset: 0x0032BA8C
	public override int ᜁ(ExcelVersion A_0)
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
		return 10 + Encoding.Unicode.GetByteCount(this.ᜃ);
	}

	// Token: 0x04002433 RID: 9267
	private new const int ᜀ = 10;

	// Token: 0x04002434 RID: 9268
	[spr\u2429(0, 2)]
	private new ushort ᜁ = 2048;

	// Token: 0x04002435 RID: 9269
	private new TAddr ᜂ;

	// Token: 0x04002436 RID: 9270
	private new string ᜃ = string.Empty;
}
