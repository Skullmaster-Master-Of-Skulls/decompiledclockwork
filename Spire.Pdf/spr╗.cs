using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000851 RID: 2129
internal class spr\u2557 : sprẤ
{
	// Token: 0x0600417C RID: 16764 RVA: 0x0034B504 File Offset: 0x0034A504
	public short ᜂ()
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

	// Token: 0x0600417D RID: 16765 RVA: 0x0034B548 File Offset: 0x0034A548
	public void ᜀ(short A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x0600417E RID: 16766 RVA: 0x0034B58C File Offset: 0x0034A58C
	public short ᜁ()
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
		return this.ᜁ;
	}

	// Token: 0x0600417F RID: 16767 RVA: 0x0034B5D0 File Offset: 0x0034A5D0
	public void ᜁ(short A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06004180 RID: 16768 RVA: 0x0034B614 File Offset: 0x0034A614
	protected override int ᜀ()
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
		return (((int)this.ᜁ << 8) | (int)this.ᜂ()) << 1;
	}

	// Token: 0x06004181 RID: 16769 RVA: 0x0034B660 File Offset: 0x0034A660
	protected override void ᜀ(int A_0)
	{
		int num = 13;
		if ((A_0 & 1) == 1)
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
				throw new Exception(PdfNamedAction.b("겊ﶌﶎﲐ뒒떔\ue496\ued98\ue99a\ue89cﲞ햠횢\ud7a4슦覨슪\udeac辮\udfb0\udcb2솴鞶쾸\udaba톼횾ꗀ", num));
			}
		}
		this.ᜀ((short)((A_0 >> 1) & 127));
		this.ᜁ = (short)(A_0 >> 8);
	}

	// Token: 0x06004182 RID: 16770 RVA: 0x0034B6D8 File Offset: 0x0034A6D8
	public bool ᜁ(BinaryReader A_0)
	{
		bool flag;
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_005F:
			flag = false;
			num = 1;
			break;
		case 1:
			goto IL_0020;
		default:
			goto IL_0020;
		}
		for (;;)
		{
			IL_0028:
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				goto IL_005F;
			case 1:
				goto IL_006B;
			case 2:
				if ((A_0.ReadByte() & 1) == 1)
				{
					num = 0;
					continue;
				}
				goto IL_006D;
			}
			goto IL_0042;
		}
		IL_006B:
		IL_006D:
		A_0.BaseStream.Position -= 1L;
		return flag;
		IL_0020:
		if (false)
		{
		}
		IL_0042:
		flag = true;
		num = 2;
		goto IL_0028;
	}

	// Token: 0x06004183 RID: 16771 RVA: 0x0034B768 File Offset: 0x0034A768
	public override bool ᜀ(object A_0)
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
		spr\u2557 spr_u = A_0 as spr\u2557;
		return spr_u.ᜀ().Equals(this.ᜀ());
	}

	// Token: 0x04002E78 RID: 11896
	private new short ᜀ;

	// Token: 0x04002E79 RID: 11897
	private short ᜁ;
}
