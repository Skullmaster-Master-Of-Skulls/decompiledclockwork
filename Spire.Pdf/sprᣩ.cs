using System;
using System.IO;

// Token: 0x02000857 RID: 2135
internal class sprᣩ : sprᲾ
{
	// Token: 0x060041B8 RID: 16824 RVA: 0x0034C9F0 File Offset: 0x0034B9F0
	public bool ᜀ()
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
		return (this.ᜅ & 512) == 512;
	}

	// Token: 0x060041B9 RID: 16825 RVA: 0x0034CA40 File Offset: 0x0034BA40
	public void ᜀ(bool A_0)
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
			if (!A_0)
			{
				this.ᜅ &= 65023;
				return;
			}
			break;
		}
		this.ᜅ |= 512;
	}

	// Token: 0x060041BA RID: 16826 RVA: 0x0034CAA8 File Offset: 0x0034BAA8
	private void ᜈ(BinaryReader A_0)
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
		this.ᜀ = sprῖ.ᜁ(A_0);
		this.ᜁ = sprῖ.ᜁ(A_0);
		this.ᜂ = sprῖ.ᜁ(A_0);
		this.ᜃ = sprῖ.ᜁ(A_0);
		this.ᜄ = sprῖ.ᜁ(A_0);
		this.ᜅ = sprῖ.ᜁ(A_0);
		this.ᜆ = sprῖ.ᜁ(A_0);
		this.ᜇ = A_0.ReadInt32();
		this.ᜈ = A_0.ReadByte();
		this.ᜉ = A_0.ReadByte();
		this.ᜊ = A_0.ReadBytes(12);
	}

	// Token: 0x060041BB RID: 16827 RVA: 0x0034CB6C File Offset: 0x0034BB6C
	private void ᜈ(BinaryWriter A_0)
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
		sprῖ.ᜀ(A_0, this.ᜀ);
		sprῖ.ᜀ(A_0, this.ᜁ);
		sprῖ.ᜀ(A_0, this.ᜂ);
		sprῖ.ᜀ(A_0, this.ᜃ);
		sprῖ.ᜀ(A_0, this.ᜄ);
		sprῖ.ᜀ(A_0, this.ᜅ);
		sprῖ.ᜀ(A_0, this.ᜆ);
		A_0.Write(this.ᜇ);
		A_0.Write(this.ᜈ);
		A_0.Write(this.ᜉ);
		A_0.Write(this.ᜊ);
	}

	// Token: 0x060041BC RID: 16828 RVA: 0x0034CC2C File Offset: 0x0034BC2C
	private void ᜇ(BinaryReader A_0)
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
		this.ᜌ = A_0.ReadBytes(26);
		this.ᜍ = sprῖ.ᜁ(A_0);
	}

	// Token: 0x060041BD RID: 16829 RVA: 0x0034CC84 File Offset: 0x0034BC84
	private void ᜇ(BinaryWriter A_0)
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
		A_0.Write(this.ᜌ);
		sprῖ.ᜀ(A_0, this.ᜍ);
	}

	// Token: 0x060041BE RID: 16830 RVA: 0x0034CCD8 File Offset: 0x0034BCD8
	private void ᜆ(BinaryReader A_0)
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
		this.ᜏ = sprῖ.ᜂ(A_0);
		this.ᜐ = A_0.ReadBytes(8);
		this.ᜑ = A_0.ReadInt32();
		this.\u1712 = A_0.ReadInt32();
		this.\u1713 = A_0.ReadInt32();
		this.\u1714 = A_0.ReadInt32();
		this.\u1715 = A_0.ReadInt32();
		this.\u1716 = A_0.ReadInt32();
		this.\u1717 = A_0.ReadInt32();
		this.\u1718 = A_0.ReadInt32();
		this.\u1719 = A_0.ReadBytes(44);
	}

	// Token: 0x060041BF RID: 16831 RVA: 0x0034CD9C File Offset: 0x0034BD9C
	private void ᜆ(BinaryWriter A_0)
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
		sprῖ.ᜀ(A_0, this.ᜏ);
		A_0.Write(this.ᜐ);
		A_0.Write(this.ᜑ);
		A_0.Write(this.\u1712);
		A_0.Write(this.\u1713);
		A_0.Write(this.\u1714);
		A_0.Write(this.\u1715);
		A_0.Write(this.\u1716);
		A_0.Write(this.\u1717);
		A_0.Write(this.\u1718);
		A_0.Write(this.\u1719);
	}

	// Token: 0x060041C0 RID: 16832 RVA: 0x0034CE5C File Offset: 0x0034BE5C
	private void ᜅ(BinaryReader A_0)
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
		this.\u171B = sprῖ.ᜂ(A_0);
		this.\u171C = sprῖ.ᜂ(A_0);
		this.\u171D = sprῖ.ᜂ(A_0);
		this.\u171E = sprῖ.ᜂ(A_0);
		this.ᜟ = sprῖ.ᜂ(A_0);
		this.ᜠ = sprῖ.ᜂ(A_0);
		this.ᜡ = sprῖ.ᜂ(A_0);
		this.ᜢ = sprῖ.ᜂ(A_0);
		this.ᜣ = sprῖ.ᜂ(A_0);
		this.ᜤ = sprῖ.ᜂ(A_0);
		this.ᜥ = sprῖ.ᜂ(A_0);
		this.ᜦ = sprῖ.ᜂ(A_0);
		this.ᜧ = sprῖ.ᜂ(A_0);
		this.ᜨ = sprῖ.ᜂ(A_0);
		this.ᜩ = sprῖ.ᜂ(A_0);
		this.ᜪ = sprῖ.ᜂ(A_0);
		this.ᜫ = sprῖ.ᜂ(A_0);
		this.ᜬ = sprῖ.ᜂ(A_0);
		this.ᜭ = sprῖ.ᜂ(A_0);
		this.ᜮ = sprῖ.ᜂ(A_0);
		this.ᜯ = sprῖ.ᜂ(A_0);
		this.ᜰ = sprῖ.ᜂ(A_0);
		this.ᜱ = sprῖ.ᜂ(A_0);
		this.\u1732 = sprῖ.ᜂ(A_0);
		this.\u1733 = sprῖ.ᜂ(A_0);
		this.\u1734 = sprῖ.ᜂ(A_0);
		this.\u1735 = sprῖ.ᜂ(A_0);
		this.\u1736 = sprῖ.ᜂ(A_0);
		this.\u1737 = sprῖ.ᜂ(A_0);
		this.\u1738 = sprῖ.ᜂ(A_0);
		this.\u1739 = sprῖ.ᜂ(A_0);
		this.\u173A = sprῖ.ᜂ(A_0);
		this.\u173B = sprῖ.ᜂ(A_0);
		this.\u173C = sprῖ.ᜂ(A_0);
		this.\u173D = sprῖ.ᜂ(A_0);
		this.\u173E = sprῖ.ᜂ(A_0);
		this.\u173F = sprῖ.ᜂ(A_0);
		this.ᝀ = sprῖ.ᜂ(A_0);
		this.ᝁ = sprῖ.ᜂ(A_0);
		this.ᝂ = sprῖ.ᜂ(A_0);
		this.ᝃ = sprῖ.ᜂ(A_0);
		this.ᝄ = sprῖ.ᜂ(A_0);
		this.ᝅ = sprῖ.ᜂ(A_0);
		this.ᝆ = sprῖ.ᜂ(A_0);
		this.ᝇ = sprῖ.ᜂ(A_0);
		this.ᝈ = sprῖ.ᜂ(A_0);
		this.ᝉ = sprῖ.ᜂ(A_0);
		this.ᝊ = sprῖ.ᜂ(A_0);
		this.ᝋ = sprῖ.ᜂ(A_0);
		this.ᝌ = sprῖ.ᜂ(A_0);
		this.ᝍ = sprῖ.ᜂ(A_0);
		this.ᝎ = sprῖ.ᜂ(A_0);
		this.ᝏ = sprῖ.ᜂ(A_0);
		this.ᝐ = sprῖ.ᜂ(A_0);
		this.ᝑ = sprῖ.ᜂ(A_0);
		this.\u1752 = sprῖ.ᜂ(A_0);
		this.\u1753 = sprῖ.ᜂ(A_0);
		this.\u1754 = sprῖ.ᜂ(A_0);
		this.\u1755 = sprῖ.ᜂ(A_0);
		this.\u1756 = sprῖ.ᜂ(A_0);
		this.\u1757 = sprῖ.ᜂ(A_0);
		this.\u1758 = sprῖ.ᜂ(A_0);
		this.\u1759 = sprῖ.ᜂ(A_0);
		this.\u175A = sprῖ.ᜂ(A_0);
		this.\u175B = sprῖ.ᜂ(A_0);
		this.\u175C = sprῖ.ᜂ(A_0);
		this.\u175D = sprῖ.ᜂ(A_0);
		this.\u175E = sprῖ.ᜂ(A_0);
		this.\u175F = sprῖ.ᜂ(A_0);
		this.ᝠ = sprῖ.ᜂ(A_0);
		this.ᝡ = sprῖ.ᜂ(A_0);
		this.ᝢ = sprῖ.ᜂ(A_0);
		this.ᝣ = sprῖ.ᜂ(A_0);
		this.ᝤ = sprῖ.ᜂ(A_0);
		this.ᝥ = sprῖ.ᜂ(A_0);
		this.ᝦ = sprῖ.ᜂ(A_0);
		this.ᝧ = sprῖ.ᜂ(A_0);
		this.ᝨ = sprῖ.ᜂ(A_0);
		this.ᝩ = sprῖ.ᜂ(A_0);
		this.ᝪ = sprῖ.ᜂ(A_0);
		this.ᝫ = sprῖ.ᜂ(A_0);
		this.ᝬ = sprῖ.ᜂ(A_0);
		this.\u176D = sprῖ.ᜂ(A_0);
		this.ᝮ = sprῖ.ᜂ(A_0);
		this.ᝯ = sprῖ.ᜂ(A_0);
		this.ᝰ = sprῖ.ᜂ(A_0);
		this.\u1771 = sprῖ.ᜂ(A_0);
		this.\u1772 = sprῖ.ᜂ(A_0);
		this.\u1773 = sprῖ.ᜂ(A_0);
		this.\u1774 = sprῖ.ᜂ(A_0);
		this.\u1775 = sprῖ.ᜂ(A_0);
		this.\u1776 = sprῖ.ᜂ(A_0);
		this.\u1777 = sprῖ.ᜂ(A_0);
		this.\u1778 = sprῖ.ᜂ(A_0);
		this.\u1779 = sprῖ.ᜂ(A_0);
		this.\u177A = sprῖ.ᜂ(A_0);
		this.\u177B = sprῖ.ᜂ(A_0);
		this.\u177C = sprῖ.ᜂ(A_0);
		this.\u177D = sprῖ.ᜂ(A_0);
		this.\u177E = sprῖ.ᜂ(A_0);
		this.\u177F = sprῖ.ᜂ(A_0);
		this.ក = sprῖ.ᜂ(A_0);
		this.ខ = sprῖ.ᜂ(A_0);
		this.គ = sprῖ.ᜂ(A_0);
		this.ឃ = sprῖ.ᜂ(A_0);
		this.ង = sprῖ.ᜂ(A_0);
		this.ច = sprῖ.ᜂ(A_0);
		this.ឆ = sprῖ.ᜂ(A_0);
		this.ជ = sprῖ.ᜂ(A_0);
		this.ឈ = sprῖ.ᜂ(A_0);
		this.ញ = sprῖ.ᜂ(A_0);
		this.ដ = sprῖ.ᜂ(A_0);
		this.ឋ = sprῖ.ᜂ(A_0);
		this.ឌ = sprῖ.ᜂ(A_0);
		this.ឍ = sprῖ.ᜂ(A_0);
		this.ណ = sprῖ.ᜂ(A_0);
		this.ត = sprῖ.ᜂ(A_0);
		this.ថ = sprῖ.ᜂ(A_0);
		this.ទ = sprῖ.ᜂ(A_0);
		this.ធ = sprῖ.ᜂ(A_0);
		this.ន = sprῖ.ᜂ(A_0);
		this.ប = sprῖ.ᜂ(A_0);
		this.ផ = sprῖ.ᜂ(A_0);
		this.ព = sprῖ.ᜂ(A_0);
		this.ភ = sprῖ.ᜂ(A_0);
		this.ម = sprῖ.ᜂ(A_0);
		this.យ = sprῖ.ᜂ(A_0);
		this.រ = sprῖ.ᜂ(A_0);
		this.ល = sprῖ.ᜂ(A_0);
		this.វ = sprῖ.ᜂ(A_0);
		this.ឝ = sprῖ.ᜂ(A_0);
		this.ឞ = sprῖ.ᜂ(A_0);
		this.ស = sprῖ.ᜂ(A_0);
		this.ហ = sprῖ.ᜂ(A_0);
		this.ឡ = sprῖ.ᜂ(A_0);
		this.អ = sprῖ.ᜂ(A_0);
		this.ឣ = sprῖ.ᜂ(A_0);
		this.ឤ = sprῖ.ᜂ(A_0);
		this.ឥ = sprῖ.ᜂ(A_0);
		this.ឦ = sprῖ.ᜂ(A_0);
		this.ឧ = sprῖ.ᜂ(A_0);
		this.ឨ = sprῖ.ᜂ(A_0);
		this.ឩ = sprῖ.ᜂ(A_0);
		this.ឪ = sprῖ.ᜂ(A_0);
		this.ឫ = sprῖ.ᜂ(A_0);
		this.ឬ = sprῖ.ᜂ(A_0);
		this.ឭ = sprῖ.ᜂ(A_0);
		this.ឮ = sprῖ.ᜂ(A_0);
		this.ឯ = sprῖ.ᜂ(A_0);
		this.ឰ = sprῖ.ᜂ(A_0);
		this.ឱ = sprῖ.ᜂ(A_0);
		this.ឲ = sprῖ.ᜂ(A_0);
		this.ឳ = sprῖ.ᜂ(A_0);
		this.\u17B4 = sprῖ.ᜂ(A_0);
		this.\u17B5 = sprῖ.ᜂ(A_0);
		this.\u17B6 = sprῖ.ᜂ(A_0);
		this.\u17B7 = sprῖ.ᜂ(A_0);
		this.\u17B8 = sprῖ.ᜂ(A_0);
		this.\u17B9 = sprῖ.ᜂ(A_0);
		this.\u17BA = sprῖ.ᜂ(A_0);
		this.\u17BB = sprῖ.ᜂ(A_0);
		this.\u17BC = sprῖ.ᜂ(A_0);
		this.\u17BD = sprῖ.ᜂ(A_0);
		this.\u17BE = sprῖ.ᜂ(A_0);
		this.\u17BF = sprῖ.ᜂ(A_0);
		this.\u17C0 = sprῖ.ᜂ(A_0);
		this.\u17C1 = sprῖ.ᜂ(A_0);
		this.\u17C2 = sprῖ.ᜂ(A_0);
		this.\u17C3 = sprῖ.ᜂ(A_0);
		this.\u17C4 = sprῖ.ᜂ(A_0);
		this.\u17C5 = sprῖ.ᜂ(A_0);
		this.\u17C6 = sprῖ.ᜂ(A_0);
		this.\u17C7 = sprῖ.ᜂ(A_0);
		this.\u17C8 = sprῖ.ᜂ(A_0);
		this.\u17C9 = sprῖ.ᜂ(A_0);
		this.\u17CA = sprῖ.ᜂ(A_0);
		this.\u17CB = sprῖ.ᜂ(A_0);
		this.\u17CC = sprῖ.ᜂ(A_0);
		this.\u17CD = sprῖ.ᜂ(A_0);
		this.\u17CE = sprῖ.ᜂ(A_0);
		this.\u17CF = sprῖ.ᜂ(A_0);
		this.\u17D0 = sprῖ.ᜂ(A_0);
		this.\u17D1 = sprῖ.ᜂ(A_0);
		this.\u17D2 = sprῖ.ᜂ(A_0);
		this.\u17D3 = sprῖ.ᜂ(A_0);
		this.\u17D4 = sprῖ.ᜂ(A_0);
	}

	// Token: 0x060041C1 RID: 16833 RVA: 0x0034D750 File Offset: 0x0034C750
	private void ᜅ(BinaryWriter A_0)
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
		sprῖ.ᜀ(A_0, this.\u171B);
		sprῖ.ᜀ(A_0, this.\u171C);
		sprῖ.ᜀ(A_0, this.\u171D);
		sprῖ.ᜀ(A_0, this.\u171E);
		sprῖ.ᜀ(A_0, this.ᜟ);
		sprῖ.ᜀ(A_0, this.ᜠ);
		sprῖ.ᜀ(A_0, this.ᜡ);
		sprῖ.ᜀ(A_0, this.ᜢ);
		sprῖ.ᜀ(A_0, this.ᜣ);
		sprῖ.ᜀ(A_0, this.ᜤ);
		sprῖ.ᜀ(A_0, this.ᜥ);
		sprῖ.ᜀ(A_0, this.ᜦ);
		sprῖ.ᜀ(A_0, this.ᜧ);
		sprῖ.ᜀ(A_0, this.ᜨ);
		sprῖ.ᜀ(A_0, this.ᜩ);
		sprῖ.ᜀ(A_0, this.ᜪ);
		sprῖ.ᜀ(A_0, this.ᜫ);
		sprῖ.ᜀ(A_0, this.ᜬ);
		sprῖ.ᜀ(A_0, this.ᜭ);
		sprῖ.ᜀ(A_0, this.ᜮ);
		sprῖ.ᜀ(A_0, this.ᜯ);
		sprῖ.ᜀ(A_0, this.ᜰ);
		sprῖ.ᜀ(A_0, this.ᜱ);
		sprῖ.ᜀ(A_0, this.\u1732);
		sprῖ.ᜀ(A_0, this.\u1733);
		sprῖ.ᜀ(A_0, this.\u1734);
		sprῖ.ᜀ(A_0, this.\u1735);
		sprῖ.ᜀ(A_0, this.\u1736);
		sprῖ.ᜀ(A_0, this.\u1737);
		sprῖ.ᜀ(A_0, this.\u1738);
		sprῖ.ᜀ(A_0, this.\u1739);
		sprῖ.ᜀ(A_0, this.\u173A);
		sprῖ.ᜀ(A_0, this.\u173B);
		sprῖ.ᜀ(A_0, this.\u173C);
		sprῖ.ᜀ(A_0, this.\u173D);
		sprῖ.ᜀ(A_0, this.\u173E);
		sprῖ.ᜀ(A_0, this.\u173F);
		sprῖ.ᜀ(A_0, this.ᝀ);
		sprῖ.ᜀ(A_0, this.ᝁ);
		sprῖ.ᜀ(A_0, this.ᝂ);
		sprῖ.ᜀ(A_0, this.ᝃ);
		sprῖ.ᜀ(A_0, this.ᝄ);
		sprῖ.ᜀ(A_0, this.ᝅ);
		sprῖ.ᜀ(A_0, this.ᝆ);
		sprῖ.ᜀ(A_0, this.ᝇ);
		sprῖ.ᜀ(A_0, this.ᝈ);
		sprῖ.ᜀ(A_0, this.ᝉ);
		sprῖ.ᜀ(A_0, this.ᝊ);
		sprῖ.ᜀ(A_0, this.ᝋ);
		sprῖ.ᜀ(A_0, this.ᝌ);
		sprῖ.ᜀ(A_0, this.ᝍ);
		sprῖ.ᜀ(A_0, this.ᝎ);
		sprῖ.ᜀ(A_0, this.ᝏ);
		sprῖ.ᜀ(A_0, this.ᝐ);
		sprῖ.ᜀ(A_0, this.ᝑ);
		sprῖ.ᜀ(A_0, this.\u1752);
		sprῖ.ᜀ(A_0, this.\u1753);
		sprῖ.ᜀ(A_0, this.\u1754);
		sprῖ.ᜀ(A_0, this.\u1755);
		sprῖ.ᜀ(A_0, this.\u1756);
		sprῖ.ᜀ(A_0, this.\u1757);
		sprῖ.ᜀ(A_0, this.\u1758);
		sprῖ.ᜀ(A_0, this.\u1759);
		sprῖ.ᜀ(A_0, this.\u175A);
		sprῖ.ᜀ(A_0, this.\u175B);
		sprῖ.ᜀ(A_0, this.\u175C);
		sprῖ.ᜀ(A_0, this.\u175D);
		sprῖ.ᜀ(A_0, this.\u175E);
		sprῖ.ᜀ(A_0, this.\u175F);
		sprῖ.ᜀ(A_0, this.ᝠ);
		sprῖ.ᜀ(A_0, this.ᝡ);
		sprῖ.ᜀ(A_0, this.ᝢ);
		sprῖ.ᜀ(A_0, this.ᝣ);
		sprῖ.ᜀ(A_0, this.ᝤ);
		sprῖ.ᜀ(A_0, this.ᝥ);
		sprῖ.ᜀ(A_0, this.ᝦ);
		sprῖ.ᜀ(A_0, this.ᝧ);
		sprῖ.ᜀ(A_0, this.ᝨ);
		sprῖ.ᜀ(A_0, this.ᝩ);
		sprῖ.ᜀ(A_0, this.ᝪ);
		sprῖ.ᜀ(A_0, this.ᝫ);
		sprῖ.ᜀ(A_0, this.ᝬ);
		sprῖ.ᜀ(A_0, this.\u176D);
		sprῖ.ᜀ(A_0, this.ᝮ);
		sprῖ.ᜀ(A_0, this.ᝯ);
		sprῖ.ᜀ(A_0, this.ᝰ);
		sprῖ.ᜀ(A_0, this.\u1771);
		sprῖ.ᜀ(A_0, this.\u1772);
		sprῖ.ᜀ(A_0, this.\u1773);
		sprῖ.ᜀ(A_0, this.\u1774);
		sprῖ.ᜀ(A_0, this.\u1775);
		sprῖ.ᜀ(A_0, this.\u1776);
		sprῖ.ᜀ(A_0, this.\u1777);
		sprῖ.ᜀ(A_0, this.\u1778);
		sprῖ.ᜀ(A_0, this.\u1779);
		sprῖ.ᜀ(A_0, this.\u177A);
		sprῖ.ᜀ(A_0, this.\u177B);
		sprῖ.ᜀ(A_0, this.\u177C);
		sprῖ.ᜀ(A_0, this.\u177D);
		sprῖ.ᜀ(A_0, this.\u177E);
		sprῖ.ᜀ(A_0, this.\u177F);
		sprῖ.ᜀ(A_0, this.ក);
		sprῖ.ᜀ(A_0, this.ខ);
		sprῖ.ᜀ(A_0, this.គ);
		sprῖ.ᜀ(A_0, this.ឃ);
		sprῖ.ᜀ(A_0, this.ង);
		sprῖ.ᜀ(A_0, this.ច);
		sprῖ.ᜀ(A_0, this.ឆ);
		sprῖ.ᜀ(A_0, this.ជ);
		sprῖ.ᜀ(A_0, this.ឈ);
		sprῖ.ᜀ(A_0, this.ញ);
		sprῖ.ᜀ(A_0, this.ដ);
		sprῖ.ᜀ(A_0, this.ឋ);
		sprῖ.ᜀ(A_0, this.ឌ);
		sprῖ.ᜀ(A_0, this.ឍ);
		sprῖ.ᜀ(A_0, this.ណ);
		sprῖ.ᜀ(A_0, this.ត);
		sprῖ.ᜀ(A_0, this.ថ);
		sprῖ.ᜀ(A_0, this.ទ);
		sprῖ.ᜀ(A_0, this.ធ);
		sprῖ.ᜀ(A_0, this.ន);
		sprῖ.ᜀ(A_0, this.ប);
		sprῖ.ᜀ(A_0, this.ផ);
		sprῖ.ᜀ(A_0, this.ព);
		sprῖ.ᜀ(A_0, this.ភ);
		sprῖ.ᜀ(A_0, this.ម);
		sprῖ.ᜀ(A_0, this.យ);
		sprῖ.ᜀ(A_0, this.រ);
		sprῖ.ᜀ(A_0, this.ល);
		sprῖ.ᜀ(A_0, this.វ);
		sprῖ.ᜀ(A_0, this.ឝ);
		sprῖ.ᜀ(A_0, this.ឞ);
		sprῖ.ᜀ(A_0, this.ស);
		sprῖ.ᜀ(A_0, this.ហ);
		sprῖ.ᜀ(A_0, this.ឡ);
		sprῖ.ᜀ(A_0, this.អ);
		sprῖ.ᜀ(A_0, this.ឣ);
		sprῖ.ᜀ(A_0, this.ឤ);
		sprῖ.ᜀ(A_0, this.ឥ);
		sprῖ.ᜀ(A_0, this.ឦ);
		sprῖ.ᜀ(A_0, this.ឧ);
		sprῖ.ᜀ(A_0, this.ឨ);
		sprῖ.ᜀ(A_0, this.ឩ);
		sprῖ.ᜀ(A_0, this.ឪ);
		sprῖ.ᜀ(A_0, this.ឫ);
		sprῖ.ᜀ(A_0, this.ឬ);
		sprῖ.ᜀ(A_0, this.ឭ);
		sprῖ.ᜀ(A_0, this.ឮ);
		sprῖ.ᜀ(A_0, this.ឯ);
		sprῖ.ᜀ(A_0, this.ឰ);
		sprῖ.ᜀ(A_0, this.ឱ);
		sprῖ.ᜀ(A_0, this.ឲ);
		sprῖ.ᜀ(A_0, this.ឳ);
		sprῖ.ᜀ(A_0, this.\u17B4);
		sprῖ.ᜀ(A_0, this.\u17B5);
		sprῖ.ᜀ(A_0, this.\u17B6);
		sprῖ.ᜀ(A_0, this.\u17B7);
		sprῖ.ᜀ(A_0, this.\u17B8);
		sprῖ.ᜀ(A_0, this.\u17B9);
		sprῖ.ᜀ(A_0, this.\u17BA);
		sprῖ.ᜀ(A_0, this.\u17BB);
		sprῖ.ᜀ(A_0, this.\u17BC);
		sprῖ.ᜀ(A_0, this.\u17BD);
		sprῖ.ᜀ(A_0, this.\u17BE);
		sprῖ.ᜀ(A_0, this.\u17BF);
		sprῖ.ᜀ(A_0, this.\u17C0);
		sprῖ.ᜀ(A_0, this.\u17C1);
		sprῖ.ᜀ(A_0, this.\u17C2);
		sprῖ.ᜀ(A_0, this.\u17C3);
		sprῖ.ᜀ(A_0, this.\u17C4);
		sprῖ.ᜀ(A_0, this.\u17C5);
		sprῖ.ᜀ(A_0, this.\u17C6);
		sprῖ.ᜀ(A_0, this.\u17C7);
		sprῖ.ᜀ(A_0, this.\u17C8);
		sprῖ.ᜀ(A_0, this.\u17C9);
		sprῖ.ᜀ(A_0, this.\u17CA);
		sprῖ.ᜀ(A_0, this.\u17CB);
		sprῖ.ᜀ(A_0, this.\u17CC);
		sprῖ.ᜀ(A_0, this.\u17CD);
		sprῖ.ᜀ(A_0, this.\u17CE);
		sprῖ.ᜀ(A_0, this.\u17CF);
		sprῖ.ᜀ(A_0, this.\u17D0);
		sprῖ.ᜀ(A_0, this.\u17D1);
		sprῖ.ᜀ(A_0, this.\u17D2);
		sprῖ.ᜀ(A_0, this.\u17D3);
		sprῖ.ᜀ(A_0, this.\u17D4);
	}

	// Token: 0x060041C2 RID: 16834 RVA: 0x0034E044 File Offset: 0x0034D044
	private void ᜄ(BinaryReader A_0)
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
		this.\u17D5 = sprῖ.ᜂ(A_0);
		this.\u17D6 = sprῖ.ᜂ(A_0);
		this.\u17D7 = sprῖ.ᜂ(A_0);
		this.\u17D8 = sprῖ.ᜂ(A_0);
		this.\u17D9 = sprῖ.ᜂ(A_0);
		this.\u17DA = sprῖ.ᜂ(A_0);
		this.\u17DB = sprῖ.ᜂ(A_0);
		this.ៜ = sprῖ.ᜂ(A_0);
		this.\u17DD = sprῖ.ᜂ(A_0);
		this.\u17DE = sprῖ.ᜂ(A_0);
		this.\u17DF = sprῖ.ᜂ(A_0);
		this.០ = sprῖ.ᜂ(A_0);
		this.១ = sprῖ.ᜂ(A_0);
		this.២ = sprῖ.ᜂ(A_0);
		this.៣ = sprῖ.ᜂ(A_0);
		this.៤ = sprῖ.ᜂ(A_0);
		this.៥ = sprῖ.ᜂ(A_0);
		this.៦ = sprῖ.ᜂ(A_0);
		this.៧ = sprῖ.ᜂ(A_0);
		this.៨ = sprῖ.ᜂ(A_0);
		this.៩ = sprῖ.ᜂ(A_0);
		this.\u17EA = sprῖ.ᜂ(A_0);
		this.\u17EB = sprῖ.ᜂ(A_0);
		this.\u17EC = sprῖ.ᜂ(A_0);
		this.\u17ED = sprῖ.ᜂ(A_0);
		this.\u17EE = sprῖ.ᜂ(A_0);
		this.\u17EF = sprῖ.ᜂ(A_0);
		this.\u17F0 = sprῖ.ᜂ(A_0);
		this.\u17F1 = sprῖ.ᜂ(A_0);
		this.\u17F2 = sprῖ.ᜂ(A_0);
	}

	// Token: 0x060041C3 RID: 16835 RVA: 0x0034E1E8 File Offset: 0x0034D1E8
	private void ᜄ(BinaryWriter A_0)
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
		sprῖ.ᜀ(A_0, this.\u17D5);
		sprῖ.ᜀ(A_0, this.\u17D6);
		sprῖ.ᜀ(A_0, this.\u17D7);
		sprῖ.ᜀ(A_0, this.\u17D8);
		sprῖ.ᜀ(A_0, this.\u17D9);
		sprῖ.ᜀ(A_0, this.\u17DA);
		sprῖ.ᜀ(A_0, this.\u17DB);
		sprῖ.ᜀ(A_0, this.ៜ);
		sprῖ.ᜀ(A_0, this.\u17DD);
		sprῖ.ᜀ(A_0, this.\u17DE);
		sprῖ.ᜀ(A_0, this.\u17DF);
		sprῖ.ᜀ(A_0, this.០);
		sprῖ.ᜀ(A_0, this.១);
		sprῖ.ᜀ(A_0, this.២);
		sprῖ.ᜀ(A_0, this.៣);
		sprῖ.ᜀ(A_0, this.៤);
		sprῖ.ᜀ(A_0, this.៥);
		sprῖ.ᜀ(A_0, this.៦);
		sprῖ.ᜀ(A_0, this.៧);
		sprῖ.ᜀ(A_0, this.៨);
		sprῖ.ᜀ(A_0, this.៩);
		sprῖ.ᜀ(A_0, this.\u17EA);
		sprῖ.ᜀ(A_0, this.\u17EB);
		sprῖ.ᜀ(A_0, this.\u17EC);
		sprῖ.ᜀ(A_0, this.\u17ED);
		sprῖ.ᜀ(A_0, this.\u17EE);
		sprῖ.ᜀ(A_0, this.\u17EF);
		sprῖ.ᜀ(A_0, this.\u17F0);
		sprῖ.ᜀ(A_0, this.\u17F1);
		sprῖ.ᜀ(A_0, this.\u17F2);
	}

	// Token: 0x060041C4 RID: 16836 RVA: 0x0034E38C File Offset: 0x0034D38C
	private void ᜃ(BinaryReader A_0)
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
		this.\u17F3 = sprῖ.ᜂ(A_0);
		this.\u17F4 = sprῖ.ᜂ(A_0);
		this.\u17F5 = sprῖ.ᜂ(A_0);
		this.\u17F6 = sprῖ.ᜂ(A_0);
		this.\u17F7 = sprῖ.ᜂ(A_0);
		this.\u17F8 = sprῖ.ᜂ(A_0);
		this.\u17F9 = sprῖ.ᜂ(A_0);
		this.\u17FA = sprῖ.ᜂ(A_0);
		this.\u17FB = sprῖ.ᜂ(A_0);
		this.\u17FC = sprῖ.ᜂ(A_0);
		this.\u17FD = sprῖ.ᜂ(A_0);
		this.\u17FE = sprῖ.ᜂ(A_0);
		this.\u17FF = sprῖ.ᜂ(A_0);
		this.\u1800 = sprῖ.ᜂ(A_0);
		this.\u1801 = sprῖ.ᜂ(A_0);
		this.\u1802 = sprῖ.ᜂ(A_0);
		this.\u1803 = sprῖ.ᜂ(A_0);
		this.\u1804 = sprῖ.ᜂ(A_0);
		this.\u1805 = sprῖ.ᜂ(A_0);
		this.\u1806 = sprῖ.ᜂ(A_0);
		this.\u1807 = sprῖ.ᜂ(A_0);
		this.\u1808 = sprῖ.ᜂ(A_0);
		this.\u1809 = sprῖ.ᜂ(A_0);
		this.\u180A = sprῖ.ᜂ(A_0);
		this.\u180B = sprῖ.ᜂ(A_0);
		this.\u180C = sprῖ.ᜂ(A_0);
		this.\u180D = sprῖ.ᜂ(A_0);
		this.\u180E = sprῖ.ᜂ(A_0);
		this.\u180F = sprῖ.ᜂ(A_0);
		this.᠐ = sprῖ.ᜂ(A_0);
		this.᠑ = sprῖ.ᜂ(A_0);
		this.᠒ = sprῖ.ᜂ(A_0);
		this.᠓ = sprῖ.ᜂ(A_0);
		this.᠔ = sprῖ.ᜂ(A_0);
		this.᠕ = sprῖ.ᜂ(A_0);
		this.᠖ = sprῖ.ᜂ(A_0);
		this.᠗ = sprῖ.ᜂ(A_0);
		this.᠘ = sprῖ.ᜂ(A_0);
		this.᠙ = sprῖ.ᜂ(A_0);
		this.\u181A = sprῖ.ᜂ(A_0);
		this.\u181B = sprῖ.ᜂ(A_0);
		this.\u181C = sprῖ.ᜂ(A_0);
		this.\u181D = sprῖ.ᜂ(A_0);
		this.\u181E = sprῖ.ᜂ(A_0);
		this.\u181F = sprῖ.ᜂ(A_0);
		this.ᠠ = sprῖ.ᜂ(A_0);
		this.ᠡ = sprῖ.ᜂ(A_0);
		this.ᠢ = sprῖ.ᜂ(A_0);
		this.ᠣ = sprῖ.ᜂ(A_0);
		this.ᠤ = sprῖ.ᜂ(A_0);
		this.ᠥ = sprῖ.ᜂ(A_0);
		this.ᠦ = sprῖ.ᜂ(A_0);
		this.ᠧ = sprῖ.ᜂ(A_0);
		this.ᠨ = sprῖ.ᜂ(A_0);
		this.ᠩ = sprῖ.ᜂ(A_0);
		this.ᠪ = sprῖ.ᜂ(A_0);
	}

	// Token: 0x060041C5 RID: 16837 RVA: 0x0034E668 File Offset: 0x0034D668
	private void ᜃ(BinaryWriter A_0)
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
		sprῖ.ᜀ(A_0, this.\u17F3);
		sprῖ.ᜀ(A_0, this.\u17F4);
		sprῖ.ᜀ(A_0, this.\u17F5);
		sprῖ.ᜀ(A_0, this.\u17F6);
		sprῖ.ᜀ(A_0, this.\u17F7);
		sprῖ.ᜀ(A_0, this.\u17F8);
		sprῖ.ᜀ(A_0, this.\u17F9);
		sprῖ.ᜀ(A_0, this.\u17FA);
		sprῖ.ᜀ(A_0, this.\u17FB);
		sprῖ.ᜀ(A_0, this.\u17FC);
		sprῖ.ᜀ(A_0, this.\u17FD);
		sprῖ.ᜀ(A_0, this.\u17FE);
		sprῖ.ᜀ(A_0, this.\u17FF);
		sprῖ.ᜀ(A_0, this.\u1800);
		sprῖ.ᜀ(A_0, this.\u1801);
		sprῖ.ᜀ(A_0, this.\u1802);
		sprῖ.ᜀ(A_0, this.\u1803);
		sprῖ.ᜀ(A_0, this.\u1804);
		sprῖ.ᜀ(A_0, this.\u1805);
		sprῖ.ᜀ(A_0, this.\u1806);
		sprῖ.ᜀ(A_0, this.\u1807);
		sprῖ.ᜀ(A_0, this.\u1808);
		sprῖ.ᜀ(A_0, this.\u1809);
		sprῖ.ᜀ(A_0, this.\u180A);
		sprῖ.ᜀ(A_0, this.\u180B);
		sprῖ.ᜀ(A_0, this.\u180C);
		sprῖ.ᜀ(A_0, this.\u180D);
		sprῖ.ᜀ(A_0, this.\u180E);
		sprῖ.ᜀ(A_0, this.\u180F);
		sprῖ.ᜀ(A_0, this.᠐);
		sprῖ.ᜀ(A_0, this.᠑);
		sprῖ.ᜀ(A_0, this.᠒);
		sprῖ.ᜀ(A_0, this.᠓);
		sprῖ.ᜀ(A_0, this.᠔);
		sprῖ.ᜀ(A_0, this.᠕);
		sprῖ.ᜀ(A_0, this.᠖);
		sprῖ.ᜀ(A_0, this.᠗);
		sprῖ.ᜀ(A_0, this.᠘);
		sprῖ.ᜀ(A_0, this.᠙);
		sprῖ.ᜀ(A_0, this.\u181A);
		sprῖ.ᜀ(A_0, this.\u181B);
		sprῖ.ᜀ(A_0, this.\u181C);
		sprῖ.ᜀ(A_0, this.\u181D);
		sprῖ.ᜀ(A_0, this.\u181E);
		sprῖ.ᜀ(A_0, this.\u181F);
		sprῖ.ᜀ(A_0, this.ᠠ);
		sprῖ.ᜀ(A_0, this.ᠡ);
		sprῖ.ᜀ(A_0, this.ᠢ);
		sprῖ.ᜀ(A_0, this.ᠣ);
		sprῖ.ᜀ(A_0, this.ᠤ);
		sprῖ.ᜀ(A_0, this.ᠥ);
		sprῖ.ᜀ(A_0, this.ᠦ);
		sprῖ.ᜀ(A_0, this.ᠧ);
		sprῖ.ᜀ(A_0, this.ᠨ);
		sprῖ.ᜀ(A_0, this.ᠩ);
		sprῖ.ᜀ(A_0, this.ᠪ);
	}

	// Token: 0x060041C6 RID: 16838 RVA: 0x0034E944 File Offset: 0x0034D944
	private void ᜂ(BinaryReader A_0)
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
		this.ᠫ = sprῖ.ᜂ(A_0);
		this.ᠬ = sprῖ.ᜂ(A_0);
		this.ᠭ = sprῖ.ᜂ(A_0);
		this.ᠮ = sprῖ.ᜂ(A_0);
		this.ᠯ = sprῖ.ᜂ(A_0);
		this.ᠰ = sprῖ.ᜂ(A_0);
		this.ᠱ = sprῖ.ᜂ(A_0);
		this.ᠲ = sprῖ.ᜂ(A_0);
		this.ᠳ = sprῖ.ᜂ(A_0);
		this.ᠴ = sprῖ.ᜂ(A_0);
		this.ᠵ = sprῖ.ᜂ(A_0);
		this.ᠶ = sprῖ.ᜂ(A_0);
		this.ᠷ = sprῖ.ᜂ(A_0);
		this.ᠸ = sprῖ.ᜂ(A_0);
		this.ᠹ = sprῖ.ᜂ(A_0);
		this.ᠺ = sprῖ.ᜂ(A_0);
		this.ᠻ = sprῖ.ᜂ(A_0);
		this.ᠼ = sprῖ.ᜂ(A_0);
		this.ᠽ = sprῖ.ᜂ(A_0);
		this.ᠾ = sprῖ.ᜂ(A_0);
		this.ᠿ = sprῖ.ᜂ(A_0);
		this.ᡀ = sprῖ.ᜂ(A_0);
		this.ᡁ = sprῖ.ᜂ(A_0);
		this.ᡂ = sprῖ.ᜂ(A_0);
		this.\u1843 = sprῖ.ᜂ(A_0);
		this.ᡄ = sprῖ.ᜂ(A_0);
		this.ᡅ = sprῖ.ᜂ(A_0);
		this.ᡆ = sprῖ.ᜂ(A_0);
		this.ᡇ = sprῖ.ᜂ(A_0);
		this.ᡈ = sprῖ.ᜂ(A_0);
		this.ᡉ = sprῖ.ᜂ(A_0);
		this.ᡊ = sprῖ.ᜂ(A_0);
		this.ᡋ = sprῖ.ᜂ(A_0);
		this.ᡌ = sprῖ.ᜂ(A_0);
		this.ᡍ = sprῖ.ᜂ(A_0);
		this.ᡎ = sprῖ.ᜂ(A_0);
		this.ᡏ = sprῖ.ᜂ(A_0);
		this.ᡐ = sprῖ.ᜂ(A_0);
		this.ᡑ = sprῖ.ᜂ(A_0);
		this.ᡒ = sprῖ.ᜂ(A_0);
		this.ᡓ = sprῖ.ᜂ(A_0);
		this.ᡔ = sprῖ.ᜂ(A_0);
		this.ᡕ = sprῖ.ᜂ(A_0);
		this.ᡖ = sprῖ.ᜂ(A_0);
		this.ᡗ = sprῖ.ᜂ(A_0);
		this.ᡘ = sprῖ.ᜂ(A_0);
		this.ᡙ = sprῖ.ᜂ(A_0);
		this.ᡚ = sprῖ.ᜂ(A_0);
		this.ᡛ = sprῖ.ᜂ(A_0);
		this.ᡜ = sprῖ.ᜂ(A_0);
		this.ᡝ = sprῖ.ᜂ(A_0);
		this.ᡞ = sprῖ.ᜂ(A_0);
		this.ᡟ = sprῖ.ᜂ(A_0);
		this.ᡠ = sprῖ.ᜂ(A_0);
		this.ᡡ = sprῖ.ᜂ(A_0);
		this.ᡢ = sprῖ.ᜂ(A_0);
	}

	// Token: 0x060041C7 RID: 16839 RVA: 0x0034EC20 File Offset: 0x0034DC20
	private void ᜂ(BinaryWriter A_0)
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
		sprῖ.ᜀ(A_0, this.ᠫ);
		sprῖ.ᜀ(A_0, this.ᠬ);
		sprῖ.ᜀ(A_0, this.ᠭ);
		sprῖ.ᜀ(A_0, this.ᠮ);
		sprῖ.ᜀ(A_0, this.ᠯ);
		sprῖ.ᜀ(A_0, this.ᠰ);
		sprῖ.ᜀ(A_0, this.ᠱ);
		sprῖ.ᜀ(A_0, this.ᠲ);
		sprῖ.ᜀ(A_0, this.ᠳ);
		sprῖ.ᜀ(A_0, this.ᠴ);
		sprῖ.ᜀ(A_0, this.ᠵ);
		sprῖ.ᜀ(A_0, this.ᠶ);
		sprῖ.ᜀ(A_0, this.ᠷ);
		sprῖ.ᜀ(A_0, this.ᠸ);
		sprῖ.ᜀ(A_0, this.ᠹ);
		sprῖ.ᜀ(A_0, this.ᠺ);
		sprῖ.ᜀ(A_0, this.ᠻ);
		sprῖ.ᜀ(A_0, this.ᠼ);
		sprῖ.ᜀ(A_0, this.ᠽ);
		sprῖ.ᜀ(A_0, this.ᠾ);
		sprῖ.ᜀ(A_0, this.ᠿ);
		sprῖ.ᜀ(A_0, this.ᡀ);
		sprῖ.ᜀ(A_0, this.ᡁ);
		sprῖ.ᜀ(A_0, this.ᡂ);
		sprῖ.ᜀ(A_0, this.\u1843);
		sprῖ.ᜀ(A_0, this.ᡄ);
		sprῖ.ᜀ(A_0, this.ᡅ);
		sprῖ.ᜀ(A_0, this.ᡆ);
		sprῖ.ᜀ(A_0, this.ᡇ);
		sprῖ.ᜀ(A_0, this.ᡈ);
		sprῖ.ᜀ(A_0, this.ᡉ);
		sprῖ.ᜀ(A_0, this.ᡊ);
		sprῖ.ᜀ(A_0, this.ᡋ);
		sprῖ.ᜀ(A_0, this.ᡌ);
		sprῖ.ᜀ(A_0, this.ᡍ);
		sprῖ.ᜀ(A_0, this.ᡎ);
		sprῖ.ᜀ(A_0, this.ᡏ);
		sprῖ.ᜀ(A_0, this.ᡐ);
		sprῖ.ᜀ(A_0, this.ᡑ);
		sprῖ.ᜀ(A_0, this.ᡒ);
		sprῖ.ᜀ(A_0, this.ᡓ);
		sprῖ.ᜀ(A_0, this.ᡔ);
		sprῖ.ᜀ(A_0, this.ᡕ);
		sprῖ.ᜀ(A_0, this.ᡖ);
		sprῖ.ᜀ(A_0, this.ᡗ);
		sprῖ.ᜀ(A_0, this.ᡘ);
		sprῖ.ᜀ(A_0, this.ᡙ);
		sprῖ.ᜀ(A_0, this.ᡚ);
		sprῖ.ᜀ(A_0, this.ᡛ);
		sprῖ.ᜀ(A_0, this.ᡜ);
		sprῖ.ᜀ(A_0, this.ᡝ);
		sprῖ.ᜀ(A_0, this.ᡞ);
		sprῖ.ᜀ(A_0, this.ᡟ);
		sprῖ.ᜀ(A_0, this.ᡠ);
		sprῖ.ᜀ(A_0, this.ᡡ);
		sprῖ.ᜀ(A_0, this.ᡢ);
	}

	// Token: 0x060041C8 RID: 16840 RVA: 0x0034EEFC File Offset: 0x0034DEFC
	private void ᜁ(BinaryReader A_0)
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
		this.ᡣ = A_0.ReadBytes(152);
	}

	// Token: 0x060041C9 RID: 16841 RVA: 0x0034EF48 File Offset: 0x0034DF48
	private void ᜁ(BinaryWriter A_0)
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
		A_0.Write(this.ᡣ);
	}

	// Token: 0x060041CA RID: 16842 RVA: 0x0034EF90 File Offset: 0x0034DF90
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			this.ᜈ(A_0);
			this.ᜋ = sprῖ.ᜁ(A_0);
			this.ᜇ(A_0);
			this.ᜎ = sprῖ.ᜁ(A_0);
			this.ᜆ(A_0);
			this.\u171A = sprῖ.ᜁ(A_0);
			this.ᜅ(A_0);
			int num = 10;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜁ >= 268)
					{
						num = 3;
						continue;
					}
					goto IL_0142;
				case 1:
					if (this.ᜁ >= 257)
					{
						num = 4;
						continue;
					}
					goto IL_00B4;
				case 2:
					if (this.ᜁ >= 274)
					{
						num = 9;
						continue;
					}
					goto IL_017E;
				case 3:
					this.ᜂ(A_0);
					num = 7;
					continue;
				case 4:
					this.ᜃ(A_0);
					num = 5;
					continue;
				case 5:
					goto IL_00B4;
				case 6:
					goto IL_012C;
				case 7:
					goto IL_0142;
				case 8:
					goto IL_00D9;
				case 9:
					this.ᜁ(A_0);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_012E;
					default:
						if (false)
						{
						}
						num = 6;
						continue;
					}
					break;
				case 10:
					if (this.ᜁ >= 217)
					{
						num = 11;
						continue;
					}
					goto IL_00D9;
				case 11:
					goto IL_012E;
				}
				break;
				IL_00B4:
				num = 0;
				continue;
				IL_00D9:
				num = 1;
				continue;
				IL_012E:
				this.ᜄ(A_0);
				num = 8;
				continue;
				IL_0142:
				num = 2;
			}
		}
		IL_012C:
		IL_017E:
		if (true)
		{
		}
	}

	// Token: 0x060041CB RID: 16843 RVA: 0x0034F130 File Offset: 0x0034E130
	protected override void ᜀ(BinaryWriter A_0)
	{
		for (;;)
		{
			this.ᜈ(A_0);
			sprῖ.ᜀ(A_0, this.ᜋ);
			this.ᜇ(A_0);
			sprῖ.ᜀ(A_0, this.ᜎ);
			this.ᜆ(A_0);
			sprῖ.ᜀ(A_0, this.\u171A);
			this.ᜅ(A_0);
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜁ(A_0);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0136;
					default:
						if (false)
						{
						}
						num = 5;
						continue;
					}
					break;
				case 1:
					if (this.ᜁ >= 257)
					{
						num = 9;
						continue;
					}
					goto IL_00BC;
				case 2:
					goto IL_0136;
				case 3:
					goto IL_00BC;
				case 4:
					if (true)
					{
					}
					if (this.ᜁ >= 217)
					{
						num = 2;
						continue;
					}
					goto IL_00E1;
				case 5:
					return;
				case 6:
					goto IL_014A;
				case 7:
					goto IL_00E1;
				case 8:
					this.ᜂ(A_0);
					num = 6;
					continue;
				case 9:
					this.ᜃ(A_0);
					num = 3;
					continue;
				case 10:
					if (this.ᜁ >= 268)
					{
						num = 8;
						continue;
					}
					goto IL_014A;
				case 11:
					if (this.ᜁ >= 274)
					{
						num = 0;
						continue;
					}
					return;
				}
				break;
				IL_00BC:
				num = 10;
				continue;
				IL_00E1:
				num = 1;
				continue;
				IL_0136:
				this.ᜄ(A_0);
				num = 7;
				continue;
				IL_014A:
				num = 11;
			}
		}
	}

	// Token: 0x060041CC RID: 16844 RVA: 0x0034F2D0 File Offset: 0x0034E2D0
	public void ᜀ(long A_0, long A_1)
	{
		int num = 91;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.\u17C5 > A_0)
				{
					num = 80;
					continue;
				}
				goto IL_0365;
			case 1:
				if (this.ᝥ > A_0)
				{
					num = 51;
					continue;
				}
				goto IL_03DB;
			case 2:
				if (this.ᝇ > A_0)
				{
					num = 25;
					continue;
				}
				goto IL_0531;
			case 3:
				if (this.ᝯ > A_0)
				{
					num = 37;
					continue;
				}
				goto IL_05C1;
			case 4:
				this.\u1739 += A_1;
				num = 93;
				continue;
			case 5:
				if (this.\u173D > A_0)
				{
					num = 83;
					continue;
				}
				goto IL_02D2;
			case 6:
				goto IL_0828;
			case 7:
				goto IL_0266;
			case 8:
				if (this.\u1753 > A_0)
				{
					num = 17;
					continue;
				}
				goto IL_0AB2;
			case 9:
				this.\u1755 += A_1;
				num = 112;
				continue;
			case 10:
				goto IL_0D92;
			case 11:
				if (this.ᝏ > A_0)
				{
					num = 102;
					continue;
				}
				goto IL_02AB;
			case 12:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_04C3;
				default:
					if (false)
					{
					}
					this.\u1759 += A_1;
					num = 64;
					continue;
				}
				break;
			case 13:
				goto IL_067E;
			case 14:
				this.\u175B += A_1;
				num = 62;
				continue;
			case 15:
				if (this.\u17D1 > A_0)
				{
					num = 124;
					continue;
				}
				goto IL_0A8B;
			case 16:
				goto IL_0C20;
			case 17:
				this.\u1753 += A_1;
				num = 116;
				continue;
			case 18:
				goto IL_0B1E;
			case 19:
				if (this.ᝋ > A_0)
				{
					num = 42;
					continue;
				}
				goto IL_02F9;
			case 20:
				goto IL_07C5;
			case 21:
				this.ញ += A_1;
				num = 105;
				continue;
			case 22:
				goto IL_02AB;
			case 23:
				goto IL_043E;
			case 24:
				if (this.ឯ > A_0)
				{
					num = 88;
					continue;
				}
				goto IL_0AD9;
			case 25:
				this.ᝇ += A_1;
				num = 39;
				continue;
			case 26:
				this.\u175D += A_1;
				num = 90;
				continue;
			case 27:
				goto IL_0975;
			case 28:
				this.\u177F += A_1;
				num = 71;
				continue;
			case 29:
				goto IL_094E;
			case 30:
				this.\u176D += A_1;
				num = 36;
				continue;
			case 31:
				goto IL_0483;
			case 32:
				goto IL_0927;
			case 33:
				this.ច += A_1;
				num = 27;
				continue;
			case 34:
				this.ភ += A_1;
				num = 125;
				continue;
			case 35:
				if (this.\u1771 > A_0)
				{
					num = 117;
					continue;
				}
				goto IL_059D;
			case 36:
				goto IL_04E6;
			case 37:
				this.ᝯ += A_1;
				num = 121;
				continue;
			case 38:
				goto IL_0320;
			case 39:
				goto IL_0531;
			case 40:
				this.ជ += A_1;
				num = 119;
				continue;
			case 41:
				this.\u1735 += A_1;
				num = 123;
				continue;
			case 42:
				this.ᝋ += A_1;
				num = 78;
				continue;
			case 43:
				goto IL_09B4;
			case 44:
				if (this.\u175D > A_0)
				{
					num = 26;
					continue;
				}
				goto IL_038C;
			case 45:
				if (this.\u176D > A_0)
				{
					num = 30;
					continue;
				}
				goto IL_04E6;
			case 46:
				this.ᝅ += A_1;
				num = 43;
				continue;
			case 47:
				if (this.ច > A_0)
				{
					num = 33;
					continue;
				}
				goto IL_0975;
			case 48:
				return;
			case 49:
				if (this.\u175B > A_0)
				{
					num = 14;
					continue;
				}
				goto IL_0DD1;
			case 50:
				goto IL_0AD9;
			case 51:
				this.ᝥ += A_1;
				num = 89;
				continue;
			case 52:
				if (this.ញ > A_0)
				{
					num = 21;
					continue;
				}
				goto IL_0D47;
			case 53:
				this.ឧ += A_1;
				num = 120;
				continue;
			case 54:
				this.ᝫ += A_1;
				num = 16;
				continue;
			case 55:
				this.ខ += A_1;
				num = 38;
				continue;
			case 56:
				if (this.ᝫ > A_0)
				{
					num = 54;
					continue;
				}
				goto IL_0C20;
			case 57:
				goto IL_02D2;
			case 58:
				if (this.\u1739 > A_0)
				{
					num = 4;
					continue;
				}
				goto IL_0C65;
			case 59:
				this.ᝉ += A_1;
				num = 10;
				continue;
			case 60:
				this.ᝁ += A_1;
				num = 18;
				continue;
			case 61:
				if (this.\u17C3 > A_0)
				{
					num = 75;
					continue;
				}
				goto IL_0266;
			case 62:
				goto IL_0DD1;
			case 63:
				goto IL_0365;
			case 64:
				goto IL_0D6E;
			case 65:
				if (this.ᝃ > A_0)
				{
					num = 72;
					continue;
				}
				goto IL_07C5;
			case 66:
				this.ᝍ += A_1;
				num = 48;
				continue;
			case 67:
				if (this.ឫ > A_0)
				{
					num = 81;
					continue;
				}
				goto IL_050A;
			case 68:
				if (this.\u177B > A_0)
				{
					num = 73;
					continue;
				}
				goto IL_0CC6;
			case 69:
				goto IL_050A;
			case 70:
				this.\u1773 += A_1;
				num = 31;
				continue;
			case 71:
				goto IL_06FF;
			case 72:
				this.ᝃ += A_1;
				num = 20;
				continue;
			case 73:
				this.\u177B += A_1;
				num = 92;
				continue;
			case 74:
				this.ន += A_1;
				num = 29;
				continue;
			case 75:
				this.\u17C3 += A_1;
				num = 7;
				continue;
			case 76:
				this.ឃ += A_1;
				num = 115;
				continue;
			case 77:
				if (this.\u177F > A_0)
				{
					num = 28;
					continue;
				}
				goto IL_06FF;
			case 78:
				goto IL_02F9;
			case 79:
				goto IL_059D;
			case 80:
				this.\u17C5 += A_1;
				num = 63;
				continue;
			case 81:
				this.ឫ += A_1;
				num = 69;
				continue;
			case 82:
				if (this.\u173F > A_0)
				{
					num = 130;
					continue;
				}
				goto IL_0927;
			case 83:
				this.\u173D += A_1;
				num = 57;
				continue;
			case 84:
				if (this.\u1759 > A_0)
				{
					num = 12;
					continue;
				}
				goto IL_0D6E;
			case 85:
				if (this.ទ > A_0)
				{
					num = 104;
					continue;
				}
				goto IL_043E;
			case 86:
				if (this.ឥ > A_0)
				{
					num = 108;
					continue;
				}
				goto IL_09DD;
			case 87:
				this.\u173B += A_1;
				num = 103;
				continue;
			case 88:
				this.ឯ += A_1;
				num = 50;
				continue;
			case 89:
				goto IL_03DB;
			case 90:
				goto IL_038C;
			case 92:
				goto IL_0CC6;
			case 93:
				goto IL_0C65;
			case 94:
				this.\u1757 += A_1;
				num = 6;
				continue;
			case 95:
				if (this.ᝑ > A_0)
				{
					num = 100;
					continue;
				}
				goto IL_067E;
			case 96:
				if (this.ᝉ > A_0)
				{
					num = 59;
					continue;
				}
				goto IL_0D92;
			case 97:
				if (this.ឧ > A_0)
				{
					num = 53;
					continue;
				}
				goto IL_023F;
			case 98:
				goto IL_09DD;
			case 99:
				if (this.ភ > A_0)
				{
					num = 34;
					continue;
				}
				goto IL_0A46;
			case 100:
				this.ᝑ += A_1;
				num = 13;
				continue;
			case 101:
				if (this.ឍ > A_0)
				{
					num = 107;
					continue;
				}
				goto IL_0558;
			case 102:
				this.ᝏ += A_1;
				num = 22;
				continue;
			case 103:
				goto IL_08A6;
			case 104:
				this.ទ += A_1;
				num = 23;
				continue;
			case 105:
				goto IL_0D47;
			case 106:
				if (this.\u1755 > A_0)
				{
					num = 9;
					continue;
				}
				goto IL_0780;
			case 107:
				this.ឍ += A_1;
				num = 131;
				continue;
			case 108:
				this.ឥ += A_1;
				num = 98;
				continue;
			case 109:
				if (this.ន > A_0)
				{
					num = 74;
					continue;
				}
				goto IL_094E;
			case 110:
				if (this.ជ > A_0)
				{
					num = 40;
					continue;
				}
				goto IL_05FD;
			case 111:
				if (this.ខ > A_0)
				{
					num = 55;
					continue;
				}
				goto IL_0320;
			case 112:
				goto IL_0780;
			case 113:
				if (this.\u1773 > A_0)
				{
					num = 70;
					continue;
				}
				goto IL_0483;
			case 114:
				if (this.ᝍ > A_0)
				{
					num = 66;
					continue;
				}
				return;
			case 115:
				goto IL_0A01;
			case 116:
				goto IL_04C3;
			case 117:
				this.\u1771 += A_1;
				num = 79;
				continue;
			case 118:
				if (this.ᝁ > A_0)
				{
					num = 60;
					continue;
				}
				goto IL_0B1E;
			case 119:
				goto IL_05FD;
			case 120:
				goto IL_023F;
			case 121:
				goto IL_05C1;
			case 122:
				if (this.\u1757 > A_0)
				{
					num = 94;
					continue;
				}
				goto IL_0828;
			case 123:
				goto IL_0B63;
			case 124:
				this.\u17D1 += A_1;
				num = 127;
				continue;
			case 125:
				goto IL_0A46;
			case 126:
				if (this.\u173B > A_0)
				{
					num = 87;
					continue;
				}
				goto IL_08A6;
			case 127:
				goto IL_0A8B;
			case 128:
				if (this.ឃ > A_0)
				{
					num = 76;
					continue;
				}
				goto IL_0A01;
			case 129:
				if (this.ᝅ > A_0)
				{
					num = 46;
					continue;
				}
				goto IL_09B4;
			case 130:
				this.\u173F += A_1;
				num = 32;
				continue;
			case 131:
				goto IL_0558;
			}
			if (this.\u1735 > A_0)
			{
				num = 41;
				continue;
			}
			goto IL_0B63;
			IL_023F:
			num = 109;
			continue;
			IL_0266:
			num = 47;
			continue;
			IL_02AB:
			num = 122;
			continue;
			IL_02D2:
			num = 85;
			continue;
			IL_02F9:
			num = 97;
			continue;
			IL_0320:
			num = 58;
			continue;
			IL_0365:
			num = 3;
			continue;
			IL_038C:
			num = 113;
			continue;
			IL_03DB:
			num = 129;
			continue;
			IL_043E:
			num = 65;
			continue;
			IL_0483:
			num = 111;
			continue;
			IL_04E6:
			num = 56;
			continue;
			IL_050A:
			num = 15;
			continue;
			IL_0531:
			num = 96;
			continue;
			IL_0558:
			num = 0;
			continue;
			IL_059D:
			num = 2;
			continue;
			IL_05C1:
			num = 35;
			continue;
			IL_05FD:
			num = 24;
			continue;
			IL_067E:
			num = 106;
			continue;
			IL_06FF:
			num = 118;
			continue;
			IL_0780:
			num = 8;
			continue;
			IL_07C5:
			num = 126;
			continue;
			IL_0828:
			num = 44;
			continue;
			IL_08A6:
			num = 101;
			continue;
			IL_0927:
			num = 5;
			continue;
			IL_094E:
			num = 95;
			continue;
			IL_0975:
			num = 128;
			continue;
			IL_09B4:
			if (true)
			{
			}
			num = 86;
			continue;
			IL_09DD:
			num = 99;
			continue;
			IL_0A01:
			num = 67;
			continue;
			IL_0A46:
			num = 110;
			continue;
			IL_0A8B:
			num = 19;
			continue;
			IL_0AB2:
			num = 11;
			continue;
			IL_04C3:
			goto IL_0AB2;
			IL_0AD9:
			num = 61;
			continue;
			IL_0B1E:
			num = 68;
			continue;
			IL_0B63:
			num = 77;
			continue;
			IL_0C20:
			num = 1;
			continue;
			IL_0C65:
			num = 84;
			continue;
			IL_0CC6:
			num = 82;
			continue;
			IL_0D47:
			num = 45;
			continue;
			IL_0D6E:
			num = 49;
			continue;
			IL_0D92:
			num = 52;
			continue;
			IL_0DD1:
			num = 114;
		}
	}

	// Token: 0x04002E8D RID: 11917
	public new int ᜀ;

	// Token: 0x04002E8E RID: 11918
	public int ᜁ;

	// Token: 0x04002E8F RID: 11919
	private int ᜂ;

	// Token: 0x04002E90 RID: 11920
	public int ᜃ;

	// Token: 0x04002E91 RID: 11921
	public int ᜄ;

	// Token: 0x04002E92 RID: 11922
	private int ᜅ;

	// Token: 0x04002E93 RID: 11923
	public int ᜆ;

	// Token: 0x04002E94 RID: 11924
	public int ᜇ;

	// Token: 0x04002E95 RID: 11925
	private byte ᜈ;

	// Token: 0x04002E96 RID: 11926
	private new byte ᜉ;

	// Token: 0x04002E97 RID: 11927
	private byte[] ᜊ;

	// Token: 0x04002E98 RID: 11928
	public int ᜋ;

	// Token: 0x04002E99 RID: 11929
	private byte[] ᜌ;

	// Token: 0x04002E9A RID: 11930
	private int ᜍ;

	// Token: 0x04002E9B RID: 11931
	public int ᜎ;

	// Token: 0x04002E9C RID: 11932
	public long ᜏ;

	// Token: 0x04002E9D RID: 11933
	private byte[] ᜐ;

	// Token: 0x04002E9E RID: 11934
	public int ᜑ;

	// Token: 0x04002E9F RID: 11935
	public int \u1712;

	// Token: 0x04002EA0 RID: 11936
	public int \u1713;

	// Token: 0x04002EA1 RID: 11937
	public int \u1714;

	// Token: 0x04002EA2 RID: 11938
	public int \u1715;

	// Token: 0x04002EA3 RID: 11939
	public int \u1716;

	// Token: 0x04002EA4 RID: 11940
	public int \u1717;

	// Token: 0x04002EA5 RID: 11941
	public int \u1718;

	// Token: 0x04002EA6 RID: 11942
	private byte[] \u1719;

	// Token: 0x04002EA7 RID: 11943
	public int \u171A;

	// Token: 0x04002EA8 RID: 11944
	private long \u171B;

	// Token: 0x04002EA9 RID: 11945
	private long \u171C;

	// Token: 0x04002EAA RID: 11946
	public long \u171D;

	// Token: 0x04002EAB RID: 11947
	public long \u171E;

	// Token: 0x04002EAC RID: 11948
	public long ᜟ;

	// Token: 0x04002EAD RID: 11949
	public long ᜠ;

	// Token: 0x04002EAE RID: 11950
	public long ᜡ;

	// Token: 0x04002EAF RID: 11951
	public long ᜢ;

	// Token: 0x04002EB0 RID: 11952
	public long ᜣ;

	// Token: 0x04002EB1 RID: 11953
	public long ᜤ;

	// Token: 0x04002EB2 RID: 11954
	public long ᜥ;

	// Token: 0x04002EB3 RID: 11955
	public long ᜦ;

	// Token: 0x04002EB4 RID: 11956
	public long ᜧ;

	// Token: 0x04002EB5 RID: 11957
	public long ᜨ;

	// Token: 0x04002EB6 RID: 11958
	private long ᜩ;

	// Token: 0x04002EB7 RID: 11959
	private long ᜪ;

	// Token: 0x04002EB8 RID: 11960
	public long ᜫ;

	// Token: 0x04002EB9 RID: 11961
	public long ᜬ;

	// Token: 0x04002EBA RID: 11962
	public long ᜭ;

	// Token: 0x04002EBB RID: 11963
	public long ᜮ;

	// Token: 0x04002EBC RID: 11964
	public long ᜯ;

	// Token: 0x04002EBD RID: 11965
	public long ᜰ;

	// Token: 0x04002EBE RID: 11966
	public long ᜱ;

	// Token: 0x04002EBF RID: 11967
	public long \u1732;

	// Token: 0x04002EC0 RID: 11968
	public long \u1733;

	// Token: 0x04002EC1 RID: 11969
	public long \u1734;

	// Token: 0x04002EC2 RID: 11970
	public long \u1735;

	// Token: 0x04002EC3 RID: 11971
	public long \u1736;

	// Token: 0x04002EC4 RID: 11972
	private long \u1737;

	// Token: 0x04002EC5 RID: 11973
	private long \u1738;

	// Token: 0x04002EC6 RID: 11974
	public long \u1739;

	// Token: 0x04002EC7 RID: 11975
	public long \u173A;

	// Token: 0x04002EC8 RID: 11976
	public long \u173B;

	// Token: 0x04002EC9 RID: 11977
	public long \u173C;

	// Token: 0x04002ECA RID: 11978
	public long \u173D;

	// Token: 0x04002ECB RID: 11979
	public long \u173E;

	// Token: 0x04002ECC RID: 11980
	public long \u173F;

	// Token: 0x04002ECD RID: 11981
	public long ᝀ;

	// Token: 0x04002ECE RID: 11982
	public long ᝁ;

	// Token: 0x04002ECF RID: 11983
	public long ᝂ;

	// Token: 0x04002ED0 RID: 11984
	private long ᝃ;

	// Token: 0x04002ED1 RID: 11985
	private long ᝄ;

	// Token: 0x04002ED2 RID: 11986
	public long ᝅ;

	// Token: 0x04002ED3 RID: 11987
	public long ᝆ;

	// Token: 0x04002ED4 RID: 11988
	public long ᝇ;

	// Token: 0x04002ED5 RID: 11989
	public long ᝈ;

	// Token: 0x04002ED6 RID: 11990
	public long ᝉ;

	// Token: 0x04002ED7 RID: 11991
	public long ᝊ;

	// Token: 0x04002ED8 RID: 11992
	public long ᝋ;

	// Token: 0x04002ED9 RID: 11993
	public long ᝌ;

	// Token: 0x04002EDA RID: 11994
	private long ᝍ;

	// Token: 0x04002EDB RID: 11995
	private long ᝎ;

	// Token: 0x04002EDC RID: 11996
	private long ᝏ;

	// Token: 0x04002EDD RID: 11997
	private long ᝐ;

	// Token: 0x04002EDE RID: 11998
	public long ᝑ;

	// Token: 0x04002EDF RID: 11999
	public long \u1752;

	// Token: 0x04002EE0 RID: 12000
	public long \u1753;

	// Token: 0x04002EE1 RID: 12001
	public long \u1754;

	// Token: 0x04002EE2 RID: 12002
	public long \u1755;

	// Token: 0x04002EE3 RID: 12003
	public long \u1756;

	// Token: 0x04002EE4 RID: 12004
	public long \u1757;

	// Token: 0x04002EE5 RID: 12005
	public long \u1758;

	// Token: 0x04002EE6 RID: 12006
	public long \u1759;

	// Token: 0x04002EE7 RID: 12007
	public long \u175A;

	// Token: 0x04002EE8 RID: 12008
	public long \u175B;

	// Token: 0x04002EE9 RID: 12009
	public long \u175C;

	// Token: 0x04002EEA RID: 12010
	public long \u175D;

	// Token: 0x04002EEB RID: 12011
	public long \u175E;

	// Token: 0x04002EEC RID: 12012
	private long \u175F;

	// Token: 0x04002EED RID: 12013
	private long ᝠ;

	// Token: 0x04002EEE RID: 12014
	private long ᝡ;

	// Token: 0x04002EEF RID: 12015
	private long ᝢ;

	// Token: 0x04002EF0 RID: 12016
	public long ᝣ;

	// Token: 0x04002EF1 RID: 12017
	public long ᝤ;

	// Token: 0x04002EF2 RID: 12018
	public long ᝥ;

	// Token: 0x04002EF3 RID: 12019
	public long ᝦ;

	// Token: 0x04002EF4 RID: 12020
	private long ᝧ;

	// Token: 0x04002EF5 RID: 12021
	private long ᝨ;

	// Token: 0x04002EF6 RID: 12022
	private long ᝩ;

	// Token: 0x04002EF7 RID: 12023
	private long ᝪ;

	// Token: 0x04002EF8 RID: 12024
	public long ᝫ;

	// Token: 0x04002EF9 RID: 12025
	public long ᝬ;

	// Token: 0x04002EFA RID: 12026
	public long \u176D;

	// Token: 0x04002EFB RID: 12027
	public long ᝮ;

	// Token: 0x04002EFC RID: 12028
	public long ᝯ;

	// Token: 0x04002EFD RID: 12029
	public long ᝰ;

	// Token: 0x04002EFE RID: 12030
	public long \u1771;

	// Token: 0x04002EFF RID: 12031
	public long \u1772;

	// Token: 0x04002F00 RID: 12032
	public long \u1773;

	// Token: 0x04002F01 RID: 12033
	public long \u1774;

	// Token: 0x04002F02 RID: 12034
	private long \u1775;

	// Token: 0x04002F03 RID: 12035
	private long \u1776;

	// Token: 0x04002F04 RID: 12036
	public long \u1777;

	// Token: 0x04002F05 RID: 12037
	public long \u1778;

	// Token: 0x04002F06 RID: 12038
	public long \u1779;

	// Token: 0x04002F07 RID: 12039
	public long \u177A;

	// Token: 0x04002F08 RID: 12040
	public long \u177B;

	// Token: 0x04002F09 RID: 12041
	public long \u177C;

	// Token: 0x04002F0A RID: 12042
	private long \u177D;

	// Token: 0x04002F0B RID: 12043
	private long \u177E;

	// Token: 0x04002F0C RID: 12044
	public long \u177F;

	// Token: 0x04002F0D RID: 12045
	public long ក;

	// Token: 0x04002F0E RID: 12046
	public long ខ;

	// Token: 0x04002F0F RID: 12047
	public long គ;

	// Token: 0x04002F10 RID: 12048
	public long ឃ;

	// Token: 0x04002F11 RID: 12049
	public long ង;

	// Token: 0x04002F12 RID: 12050
	public long ច;

	// Token: 0x04002F13 RID: 12051
	public long ឆ;

	// Token: 0x04002F14 RID: 12052
	public long ជ;

	// Token: 0x04002F15 RID: 12053
	public long ឈ;

	// Token: 0x04002F16 RID: 12054
	public long ញ;

	// Token: 0x04002F17 RID: 12055
	public long ដ;

	// Token: 0x04002F18 RID: 12056
	public long ឋ;

	// Token: 0x04002F19 RID: 12057
	public long ឌ;

	// Token: 0x04002F1A RID: 12058
	public long ឍ;

	// Token: 0x04002F1B RID: 12059
	public long ណ;

	// Token: 0x04002F1C RID: 12060
	public long ត;

	// Token: 0x04002F1D RID: 12061
	public long ថ;

	// Token: 0x04002F1E RID: 12062
	public long ទ;

	// Token: 0x04002F1F RID: 12063
	public long ធ;

	// Token: 0x04002F20 RID: 12064
	public long ន;

	// Token: 0x04002F21 RID: 12065
	public long ប;

	// Token: 0x04002F22 RID: 12066
	public long ផ;

	// Token: 0x04002F23 RID: 12067
	public long ព;

	// Token: 0x04002F24 RID: 12068
	public long ភ;

	// Token: 0x04002F25 RID: 12069
	public long ម;

	// Token: 0x04002F26 RID: 12070
	public long យ;

	// Token: 0x04002F27 RID: 12071
	public long រ;

	// Token: 0x04002F28 RID: 12072
	public long ល;

	// Token: 0x04002F29 RID: 12073
	public long វ;

	// Token: 0x04002F2A RID: 12074
	public long ឝ;

	// Token: 0x04002F2B RID: 12075
	public long ឞ;

	// Token: 0x04002F2C RID: 12076
	public long ស;

	// Token: 0x04002F2D RID: 12077
	public long ហ;

	// Token: 0x04002F2E RID: 12078
	public long ឡ;

	// Token: 0x04002F2F RID: 12079
	public long អ;

	// Token: 0x04002F30 RID: 12080
	public long ឣ;

	// Token: 0x04002F31 RID: 12081
	public long ឤ;

	// Token: 0x04002F32 RID: 12082
	private long ឥ;

	// Token: 0x04002F33 RID: 12083
	private long ឦ;

	// Token: 0x04002F34 RID: 12084
	public long ឧ;

	// Token: 0x04002F35 RID: 12085
	public long ឨ;

	// Token: 0x04002F36 RID: 12086
	public long ឩ;

	// Token: 0x04002F37 RID: 12087
	public long ឪ;

	// Token: 0x04002F38 RID: 12088
	public long ឫ;

	// Token: 0x04002F39 RID: 12089
	public long ឬ;

	// Token: 0x04002F3A RID: 12090
	public long ឭ;

	// Token: 0x04002F3B RID: 12091
	public long ឮ;

	// Token: 0x04002F3C RID: 12092
	public long ឯ;

	// Token: 0x04002F3D RID: 12093
	public long ឰ;

	// Token: 0x04002F3E RID: 12094
	public long ឱ;

	// Token: 0x04002F3F RID: 12095
	public long ឲ;

	// Token: 0x04002F40 RID: 12096
	public long ឳ;

	// Token: 0x04002F41 RID: 12097
	public long \u17B4;

	// Token: 0x04002F42 RID: 12098
	public long \u17B5;

	// Token: 0x04002F43 RID: 12099
	public long \u17B6;

	// Token: 0x04002F44 RID: 12100
	public long \u17B7;

	// Token: 0x04002F45 RID: 12101
	public long \u17B8;

	// Token: 0x04002F46 RID: 12102
	public long \u17B9;

	// Token: 0x04002F47 RID: 12103
	public long \u17BA;

	// Token: 0x04002F48 RID: 12104
	public long \u17BB;

	// Token: 0x04002F49 RID: 12105
	public long \u17BC;

	// Token: 0x04002F4A RID: 12106
	public long \u17BD;

	// Token: 0x04002F4B RID: 12107
	public long \u17BE;

	// Token: 0x04002F4C RID: 12108
	public long \u17BF;

	// Token: 0x04002F4D RID: 12109
	public long \u17C0;

	// Token: 0x04002F4E RID: 12110
	public long \u17C1;

	// Token: 0x04002F4F RID: 12111
	public long \u17C2;

	// Token: 0x04002F50 RID: 12112
	public long \u17C3;

	// Token: 0x04002F51 RID: 12113
	public long \u17C4;

	// Token: 0x04002F52 RID: 12114
	public long \u17C5;

	// Token: 0x04002F53 RID: 12115
	public long \u17C6;

	// Token: 0x04002F54 RID: 12116
	public long \u17C7;

	// Token: 0x04002F55 RID: 12117
	public long \u17C8;

	// Token: 0x04002F56 RID: 12118
	public long \u17C9;

	// Token: 0x04002F57 RID: 12119
	public long \u17CA;

	// Token: 0x04002F58 RID: 12120
	public long \u17CB;

	// Token: 0x04002F59 RID: 12121
	public long \u17CC;

	// Token: 0x04002F5A RID: 12122
	public long \u17CD;

	// Token: 0x04002F5B RID: 12123
	public long \u17CE;

	// Token: 0x04002F5C RID: 12124
	public long \u17CF;

	// Token: 0x04002F5D RID: 12125
	public long \u17D0;

	// Token: 0x04002F5E RID: 12126
	public long \u17D1;

	// Token: 0x04002F5F RID: 12127
	public long \u17D2;

	// Token: 0x04002F60 RID: 12128
	public long \u17D3;

	// Token: 0x04002F61 RID: 12129
	public long \u17D4;

	// Token: 0x04002F62 RID: 12130
	public long \u17D5;

	// Token: 0x04002F63 RID: 12131
	public long \u17D6;

	// Token: 0x04002F64 RID: 12132
	public long \u17D7;

	// Token: 0x04002F65 RID: 12133
	public long \u17D8;

	// Token: 0x04002F66 RID: 12134
	public long \u17D9;

	// Token: 0x04002F67 RID: 12135
	public long \u17DA;

	// Token: 0x04002F68 RID: 12136
	public long \u17DB;

	// Token: 0x04002F69 RID: 12137
	public long ៜ;

	// Token: 0x04002F6A RID: 12138
	public long \u17DD;

	// Token: 0x04002F6B RID: 12139
	public long \u17DE;

	// Token: 0x04002F6C RID: 12140
	public long \u17DF;

	// Token: 0x04002F6D RID: 12141
	public long ០;

	// Token: 0x04002F6E RID: 12142
	public long ១;

	// Token: 0x04002F6F RID: 12143
	public long ២;

	// Token: 0x04002F70 RID: 12144
	public long ៣;

	// Token: 0x04002F71 RID: 12145
	public long ៤;

	// Token: 0x04002F72 RID: 12146
	public long ៥;

	// Token: 0x04002F73 RID: 12147
	public long ៦;

	// Token: 0x04002F74 RID: 12148
	public long ៧;

	// Token: 0x04002F75 RID: 12149
	public long ៨;

	// Token: 0x04002F76 RID: 12150
	public long ៩;

	// Token: 0x04002F77 RID: 12151
	public long \u17EA;

	// Token: 0x04002F78 RID: 12152
	public long \u17EB;

	// Token: 0x04002F79 RID: 12153
	public long \u17EC;

	// Token: 0x04002F7A RID: 12154
	public long \u17ED;

	// Token: 0x04002F7B RID: 12155
	public long \u17EE;

	// Token: 0x04002F7C RID: 12156
	public long \u17EF;

	// Token: 0x04002F7D RID: 12157
	public long \u17F0;

	// Token: 0x04002F7E RID: 12158
	public long \u17F1;

	// Token: 0x04002F7F RID: 12159
	public long \u17F2;

	// Token: 0x04002F80 RID: 12160
	private long \u17F3;

	// Token: 0x04002F81 RID: 12161
	private long \u17F4;

	// Token: 0x04002F82 RID: 12162
	public long \u17F5;

	// Token: 0x04002F83 RID: 12163
	public long \u17F6;

	// Token: 0x04002F84 RID: 12164
	public long \u17F7;

	// Token: 0x04002F85 RID: 12165
	public long \u17F8;

	// Token: 0x04002F86 RID: 12166
	public long \u17F9;

	// Token: 0x04002F87 RID: 12167
	public long \u17FA;

	// Token: 0x04002F88 RID: 12168
	public long \u17FB;

	// Token: 0x04002F89 RID: 12169
	public long \u17FC;

	// Token: 0x04002F8A RID: 12170
	public long \u17FD;

	// Token: 0x04002F8B RID: 12171
	public long \u17FE;

	// Token: 0x04002F8C RID: 12172
	public long \u17FF;

	// Token: 0x04002F8D RID: 12173
	public long \u1800;

	// Token: 0x04002F8E RID: 12174
	public long \u1801;

	// Token: 0x04002F8F RID: 12175
	public long \u1802;

	// Token: 0x04002F90 RID: 12176
	public long \u1803;

	// Token: 0x04002F91 RID: 12177
	public long \u1804;

	// Token: 0x04002F92 RID: 12178
	public long \u1805;

	// Token: 0x04002F93 RID: 12179
	public long \u1806;

	// Token: 0x04002F94 RID: 12180
	public long \u1807;

	// Token: 0x04002F95 RID: 12181
	public long \u1808;

	// Token: 0x04002F96 RID: 12182
	public long \u1809;

	// Token: 0x04002F97 RID: 12183
	public long \u180A;

	// Token: 0x04002F98 RID: 12184
	public long \u180B;

	// Token: 0x04002F99 RID: 12185
	public long \u180C;

	// Token: 0x04002F9A RID: 12186
	public long \u180D;

	// Token: 0x04002F9B RID: 12187
	public long \u180E;

	// Token: 0x04002F9C RID: 12188
	public long \u180F;

	// Token: 0x04002F9D RID: 12189
	public long ᠐;

	// Token: 0x04002F9E RID: 12190
	public long ᠑;

	// Token: 0x04002F9F RID: 12191
	public long ᠒;

	// Token: 0x04002FA0 RID: 12192
	public long ᠓;

	// Token: 0x04002FA1 RID: 12193
	public long ᠔;

	// Token: 0x04002FA2 RID: 12194
	public long ᠕;

	// Token: 0x04002FA3 RID: 12195
	public long ᠖;

	// Token: 0x04002FA4 RID: 12196
	public long ᠗;

	// Token: 0x04002FA5 RID: 12197
	public long ᠘;

	// Token: 0x04002FA6 RID: 12198
	public long ᠙;

	// Token: 0x04002FA7 RID: 12199
	public long \u181A;

	// Token: 0x04002FA8 RID: 12200
	public long \u181B;

	// Token: 0x04002FA9 RID: 12201
	public long \u181C;

	// Token: 0x04002FAA RID: 12202
	public long \u181D;

	// Token: 0x04002FAB RID: 12203
	public long \u181E;

	// Token: 0x04002FAC RID: 12204
	public long \u181F;

	// Token: 0x04002FAD RID: 12205
	public long ᠠ;

	// Token: 0x04002FAE RID: 12206
	private long ᠡ;

	// Token: 0x04002FAF RID: 12207
	private long ᠢ;

	// Token: 0x04002FB0 RID: 12208
	public long ᠣ;

	// Token: 0x04002FB1 RID: 12209
	public long ᠤ;

	// Token: 0x04002FB2 RID: 12210
	public long ᠥ;

	// Token: 0x04002FB3 RID: 12211
	public long ᠦ;

	// Token: 0x04002FB4 RID: 12212
	public long ᠧ;

	// Token: 0x04002FB5 RID: 12213
	public long ᠨ;

	// Token: 0x04002FB6 RID: 12214
	public long ᠩ;

	// Token: 0x04002FB7 RID: 12215
	public long ᠪ;

	// Token: 0x04002FB8 RID: 12216
	public long ᠫ;

	// Token: 0x04002FB9 RID: 12217
	public long ᠬ;

	// Token: 0x04002FBA RID: 12218
	public long ᠭ;

	// Token: 0x04002FBB RID: 12219
	public long ᠮ;

	// Token: 0x04002FBC RID: 12220
	public long ᠯ;

	// Token: 0x04002FBD RID: 12221
	public long ᠰ;

	// Token: 0x04002FBE RID: 12222
	public long ᠱ;

	// Token: 0x04002FBF RID: 12223
	public long ᠲ;

	// Token: 0x04002FC0 RID: 12224
	public long ᠳ;

	// Token: 0x04002FC1 RID: 12225
	public long ᠴ;

	// Token: 0x04002FC2 RID: 12226
	public long ᠵ;

	// Token: 0x04002FC3 RID: 12227
	public long ᠶ;

	// Token: 0x04002FC4 RID: 12228
	public long ᠷ;

	// Token: 0x04002FC5 RID: 12229
	public long ᠸ;

	// Token: 0x04002FC6 RID: 12230
	public long ᠹ;

	// Token: 0x04002FC7 RID: 12231
	public long ᠺ;

	// Token: 0x04002FC8 RID: 12232
	public long ᠻ;

	// Token: 0x04002FC9 RID: 12233
	public long ᠼ;

	// Token: 0x04002FCA RID: 12234
	private long ᠽ;

	// Token: 0x04002FCB RID: 12235
	private long ᠾ;

	// Token: 0x04002FCC RID: 12236
	public long ᠿ;

	// Token: 0x04002FCD RID: 12237
	public long ᡀ;

	// Token: 0x04002FCE RID: 12238
	public long ᡁ;

	// Token: 0x04002FCF RID: 12239
	public long ᡂ;

	// Token: 0x04002FD0 RID: 12240
	public long \u1843;

	// Token: 0x04002FD1 RID: 12241
	public long ᡄ;

	// Token: 0x04002FD2 RID: 12242
	public long ᡅ;

	// Token: 0x04002FD3 RID: 12243
	public long ᡆ;

	// Token: 0x04002FD4 RID: 12244
	public long ᡇ;

	// Token: 0x04002FD5 RID: 12245
	public long ᡈ;

	// Token: 0x04002FD6 RID: 12246
	public long ᡉ;

	// Token: 0x04002FD7 RID: 12247
	public long ᡊ;

	// Token: 0x04002FD8 RID: 12248
	public long ᡋ;

	// Token: 0x04002FD9 RID: 12249
	public long ᡌ;

	// Token: 0x04002FDA RID: 12250
	public long ᡍ;

	// Token: 0x04002FDB RID: 12251
	public long ᡎ;

	// Token: 0x04002FDC RID: 12252
	public long ᡏ;

	// Token: 0x04002FDD RID: 12253
	public long ᡐ;

	// Token: 0x04002FDE RID: 12254
	public long ᡑ;

	// Token: 0x04002FDF RID: 12255
	public long ᡒ;

	// Token: 0x04002FE0 RID: 12256
	public long ᡓ;

	// Token: 0x04002FE1 RID: 12257
	public long ᡔ;

	// Token: 0x04002FE2 RID: 12258
	public long ᡕ;

	// Token: 0x04002FE3 RID: 12259
	public long ᡖ;

	// Token: 0x04002FE4 RID: 12260
	public long ᡗ;

	// Token: 0x04002FE5 RID: 12261
	public long ᡘ;

	// Token: 0x04002FE6 RID: 12262
	public long ᡙ;

	// Token: 0x04002FE7 RID: 12263
	public long ᡚ;

	// Token: 0x04002FE8 RID: 12264
	public long ᡛ;

	// Token: 0x04002FE9 RID: 12265
	public long ᡜ;

	// Token: 0x04002FEA RID: 12266
	public long ᡝ;

	// Token: 0x04002FEB RID: 12267
	public long ᡞ;

	// Token: 0x04002FEC RID: 12268
	public long ᡟ;

	// Token: 0x04002FED RID: 12269
	public long ᡠ;

	// Token: 0x04002FEE RID: 12270
	public long ᡡ;

	// Token: 0x04002FEF RID: 12271
	public long ᡢ;

	// Token: 0x04002FF0 RID: 12272
	private byte[] ᡣ;

	// Token: 0x04002FF1 RID: 12273
	public int ᡤ;

	// Token: 0x04002FF2 RID: 12274
	public int ᡥ;

	// Token: 0x04002FF3 RID: 12275
	public int ᡦ;

	// Token: 0x04002FF4 RID: 12276
	public int ᡧ;

	// Token: 0x04002FF5 RID: 12277
	public int ᡨ;

	// Token: 0x04002FF6 RID: 12278
	public int ᡩ;
}
