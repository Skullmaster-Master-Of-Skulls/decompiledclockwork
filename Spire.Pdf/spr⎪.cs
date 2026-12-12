using System;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.Doc.Structures;

// Token: 0x020007CA RID: 1994
internal class spr\u23AA : sprᲾ
{
	// Token: 0x06003D67 RID: 15719 RVA: 0x00322464 File Offset: 0x00321464
	internal bool ᜃ()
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

	// Token: 0x06003D68 RID: 15720 RVA: 0x003224A8 File Offset: 0x003214A8
	internal void ᜀ(bool A_0)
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

	// Token: 0x06003D69 RID: 15721 RVA: 0x003224EC File Offset: 0x003214EC
	internal short ᜅ()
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

	// Token: 0x06003D6A RID: 15722 RVA: 0x00322530 File Offset: 0x00321530
	internal void ᜀ(short A_0)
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

	// Token: 0x06003D6B RID: 15723 RVA: 0x00322574 File Offset: 0x00321574
	internal spr\u23AA.SgcType ᜄ()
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

	// Token: 0x06003D6C RID: 15724 RVA: 0x003225B8 File Offset: 0x003215B8
	internal void ᜀ(spr\u23AA.SgcType A_0)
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

	// Token: 0x06003D6D RID: 15725 RVA: 0x003225FC File Offset: 0x003215FC
	internal spr\u23AA.SpraType ᜁ()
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

	// Token: 0x06003D6E RID: 15726 RVA: 0x00322640 File Offset: 0x00321640
	internal void ᜀ(spr\u23AA.SpraType A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x06003D6F RID: 15727 RVA: 0x00322684 File Offset: 0x00321684
	public spr\u23AA(int A_0)
	{
		this.ᜀ(A_0);
	}

	// Token: 0x06003D70 RID: 15728 RVA: 0x003226A0 File Offset: 0x003216A0
	public spr\u23AA()
	{
	}

	// Token: 0x06003D71 RID: 15729 RVA: 0x003226B4 File Offset: 0x003216B4
	public virtual string ᜂ()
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
		return string.Format(PdfNamedAction.b("ﾃ뚅\uf587", num), (SprmEnum)this.ᜀ());
	}

	// Token: 0x06003D72 RID: 15730 RVA: 0x00322718 File Offset: 0x00321718
	protected override void ᜀ(BinaryReader A_0)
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
		int num = sprῖ.ᜁ(A_0);
		this.ᜀ(num);
	}

	// Token: 0x06003D73 RID: 15731 RVA: 0x00322764 File Offset: 0x00321764
	protected override void ᜀ(BinaryWriter A_0)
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
		A_0.Write(this.ᜀ());
	}

	// Token: 0x06003D74 RID: 15732 RVA: 0x003227AC File Offset: 0x003217AC
	private void ᜀ(int A_0)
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
		this.ᜀ((short)(A_0 & 511));
		this.ᜀ((A_0 & 512) == 512);
		this.ᜀ((spr\u23AA.SgcType)((A_0 >> 10) & 7));
		this.ᜀ((spr\u23AA.SpraType)((A_0 >> 13) & 7));
	}

	// Token: 0x06003D75 RID: 15733 RVA: 0x00322824 File Offset: 0x00321824
	public int ᜀ()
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
		return (int)(((int)this.ᜁ() << 13) | (spr\u23AA.SpraType)((int)this.ᜄ() << 10) | (this.ᜃ() ? ((spr\u23AA.SpraType)512) : spr\u23AA.SpraType.ToggleOperand) | (spr\u23AA.SpraType)this.ᜅ());
	}

	// Token: 0x06003D76 RID: 15734 RVA: 0x00322890 File Offset: 0x00321890
	internal static spr\u2279 ᜀ(SprmEnum A_0, byte[] A_1)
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
		spr\u2279 spr_u = new spr\u2279();
		spr_u.ᜀ(new spr\u23AA((int)A_0));
		spr_u.ᜀ(A_1);
		return spr_u;
	}

	// Token: 0x06003D77 RID: 15735 RVA: 0x003228E8 File Offset: 0x003218E8
	private static int ᜁ(SprmEnum A_0, int A_1)
	{
		for (;;)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0 != SprmEnum.sprmCHps)
					{
						num = 20;
						continue;
					}
					num = 5;
					continue;
				case 1:
					if (A_1 > 31681)
					{
						num = 17;
						continue;
					}
					return A_1;
				case 2:
					switch (A_0)
					{
					case SprmEnum.sprmPDyaBefore:
					case SprmEnum.sprmPDyaAfter:
						num = 13;
						continue;
					default:
						num = 16;
						continue;
					}
					break;
				case 3:
					A_1 = -31679;
					num = 18;
					continue;
				case 4:
					num = 2;
					continue;
				case 5:
					if (A_1 < 2)
					{
						num = 11;
						continue;
					}
					num = 6;
					continue;
				case 6:
					if (A_1 > 3276)
					{
						num = 9;
						continue;
					}
					return A_1;
				case 7:
					A_1 = 0;
					num = 22;
					continue;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_018C;
					default:
						goto IL_00B9;
					}
					break;
				case 9:
					if (true)
					{
					}
					A_1 = 3276;
					num = 10;
					continue;
				case 10:
					return A_1;
				case 11:
					A_1 = 2;
					num = 12;
					continue;
				case 12:
					return A_1;
				case 13:
					if (A_1 < 0)
					{
						num = 7;
						continue;
					}
					num = 21;
					continue;
				case 14:
					if (A_1 < -31679)
					{
						num = 3;
						continue;
					}
					num = 1;
					continue;
				case 15:
					return A_1;
				case 16:
					num = 19;
					continue;
				case 17:
					A_1 = 31681;
					num = 15;
					continue;
				case 18:
					return A_1;
				case 19:
					return A_1;
				case 20:
					num = 24;
					continue;
				case 21:
					if (A_1 > 31680)
					{
						num = 23;
						continue;
					}
					return A_1;
				case 22:
					return A_1;
				case 23:
					A_1 = 31680;
					num = 8;
					continue;
				case 24:
					switch (A_0)
					{
					case SprmEnum.sprmPDxaAbs:
					case SprmEnum.sprmPDyaAbs:
						goto IL_018C;
					default:
						num = 4;
						continue;
					}
					break;
				}
				break;
				IL_018C:
				num = 14;
			}
		}
		IL_00B9:
		if (false)
		{
		}
		return A_1;
	}

	// Token: 0x06003D78 RID: 15736 RVA: 0x00322B74 File Offset: 0x00321B74
	internal static spr\u2279 ᜀ(SprmEnum A_0, short A_1)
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
		A_1 = (short)spr\u23AA.ᜁ(A_0, (int)A_1);
		spr\u2279 spr_u = new spr\u2279();
		spr_u.ᜀ(new spr\u23AA((int)A_0));
		spr_u.ᜀ(sprῖ.ᜀ(A_1));
		return spr_u;
	}

	// Token: 0x06003D79 RID: 15737 RVA: 0x00322BD8 File Offset: 0x00321BD8
	internal static spr\u2279 ᜀ(SprmEnum A_0, int A_1)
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
		A_1 = spr\u23AA.ᜁ(A_0, A_1);
		spr\u2279 spr_u = new spr\u2279();
		spr_u.ᜀ(new spr\u23AA((int)A_0));
		spr_u.ᜀ(sprῖ.ᜀ((float)A_1));
		return spr_u;
	}

	// Token: 0x04002C0D RID: 11277
	private new bool ᜀ;

	// Token: 0x04002C0E RID: 11278
	private short ᜁ;

	// Token: 0x04002C0F RID: 11279
	private spr\u23AA.SgcType ᜂ;

	// Token: 0x04002C10 RID: 11280
	private spr\u23AA.SpraType ᜃ;

	// Token: 0x020007CB RID: 1995
	internal enum SgcType
	{
		// Token: 0x04002C12 RID: 11282
		Paragraph = 1,
		// Token: 0x04002C13 RID: 11283
		Character,
		// Token: 0x04002C14 RID: 11284
		Picture,
		// Token: 0x04002C15 RID: 11285
		Section,
		// Token: 0x04002C16 RID: 11286
		Table
	}

	// Token: 0x020007CC RID: 1996
	internal enum SpraType
	{
		// Token: 0x04002C18 RID: 11288
		ToggleOperand,
		// Token: 0x04002C19 RID: 11289
		Byte1,
		// Token: 0x04002C1A RID: 11290
		Byte2,
		// Token: 0x04002C1B RID: 11291
		Byte4,
		// Token: 0x04002C1C RID: 11292
		Byte24,
		// Token: 0x04002C1D RID: 11293
		Byte25,
		// Token: 0x04002C1E RID: 11294
		Variable,
		// Token: 0x04002C1F RID: 11295
		Byte3
	}
}
