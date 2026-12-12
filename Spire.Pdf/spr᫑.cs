using System;
using System.IO;
using Spire.Pdf.General.Paper.Word.Doc.Structures;

// Token: 0x02000B85 RID: 2949
internal class spr\u1AD1 : sprᲾ
{
	// Token: 0x06005C4A RID: 23626 RVA: 0x0049DD84 File Offset: 0x0049CD84
	internal spr\u1DF8 ᜂ()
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

	// Token: 0x06005C4B RID: 23627 RVA: 0x0049DDC8 File Offset: 0x0049CDC8
	internal void ᜁ(spr\u1DF8 A_0)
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

	// Token: 0x06005C4C RID: 23628 RVA: 0x0049DE0C File Offset: 0x0049CE0C
	internal spr\u1DF8 ᜀ()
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

	// Token: 0x06005C4D RID: 23629 RVA: 0x0049DE50 File Offset: 0x0049CE50
	internal void ᜀ(spr\u1DF8 A_0)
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

	// Token: 0x06005C4E RID: 23630 RVA: 0x0049DE94 File Offset: 0x0049CE94
	internal Ipat ᜄ()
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

	// Token: 0x06005C4F RID: 23631 RVA: 0x0049DED8 File Offset: 0x0049CED8
	internal void ᜀ(Ipat A_0)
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

	// Token: 0x06005C50 RID: 23632 RVA: 0x0049DF1C File Offset: 0x0049CF1C
	internal bool ᜁ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜁ.ᜁ() == 31)
				{
					num = 2;
					continue;
				}
				return false;
			case 2:
				goto IL_0095;
			case 3:
				num = 0;
				continue;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0067;
			}
			if (false)
			{
			}
			if (this.ᜀ.ᜁ() != 31)
			{
				return false;
			}
			num = 3;
		}
		IL_0067:
		return (byte)this.ᜂ == 63;
		IL_0095:
		goto IL_0067;
	}

	// Token: 0x06005C51 RID: 23633 RVA: 0x0049DFC4 File Offset: 0x0049CFC4
	protected override void ᜀ(BinaryReader A_0)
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
		ushort num = A_0.ReadUInt16();
		this.ᜂ().ᜀ((byte)(num & 31));
		this.ᜀ().ᜀ((byte)((num >> 5) & 31));
		this.ᜀ((Ipat)(num >> 10));
	}

	// Token: 0x06005C52 RID: 23634 RVA: 0x0049E034 File Offset: 0x0049D034
	internal spr\u2463 ᜃ()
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
		spr\u2463 spr_u = new spr\u2463();
		spr_u.ᜁ(this.ᜀ().ᜀ());
		spr_u.ᜀ(this.ᜂ().ᜀ());
		spr_u.ᜀ(this.ᜄ());
		return spr_u;
	}

	// Token: 0x06005C53 RID: 23635 RVA: 0x0049E0A4 File Offset: 0x0049D0A4
	protected override void ᜀ(BinaryWriter A_0)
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
		this.ᜂ().ᜁ();
		this.ᜀ().ᜁ();
		this.ᜄ();
	}

	// Token: 0x04003FDB RID: 16347
	private new spr\u1DF8 ᜀ = new spr\u1DF8();

	// Token: 0x04003FDC RID: 16348
	private spr\u1DF8 ᜁ = new spr\u1DF8();

	// Token: 0x04003FDD RID: 16349
	private Ipat ᜂ;
}
