using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Xmp;

// Token: 0x02000732 RID: 1842
internal class sprᦘ : XmpSchema
{
	// Token: 0x06003659 RID: 13913 RVA: 0x002BE978 File Offset: 0x002BD978
	public virtual XmpSchemaType ᜄ()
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
		return XmpSchemaType.PagedTextSchema;
	}

	// Token: 0x0600365A RID: 13914 RVA: 0x002BE9B4 File Offset: 0x002BD9B4
	protected virtual string ᜃ()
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
		return PdfNamedAction.b("\uec83\uf285ﲇ憎뚋ꆍ뾏ﲑ\ue793뢕聯ﺙ\uf39bﲝ얟財잣즥얧薩풫쾭삯鶱薳颵袷閹좻醽낿ꗁ\uebc3", num);
	}

	// Token: 0x0600365B RID: 13915 RVA: 0x002BEA08 File Offset: 0x002BDA08
	protected virtual string ᜂ()
	{
		int num = 1;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return PdfNamedAction.b("ݾ\uec80\uf382톄힆\uee88", num);
	}

	// Token: 0x0600365C RID: 13916 RVA: 0x002BEA5C File Offset: 0x002BDA5C
	public spr\u207D ᜇ()
	{
		int num = 2;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		XmpStructure xmpStructure = base.ᜀ(PdfNamedAction.b("쵿\ue381ﲃ횅\ue987\ued89\ue98b\udd8d憐\ue891\uf193", num), XmpStructureType.Dimensions);
		return xmpStructure as spr\u207D;
	}

	// Token: 0x0600365D RID: 13917 RVA: 0x002BEABC File Offset: 0x002BDABC
	public int ᜅ()
	{
		int num = 17;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u1CD0 spr_u1CD = base.ᜅ(PdfNamedAction.b("솎손\uf292\uf294\uf296\uea98", num));
		return spr_u1CD.ᜁ();
	}

	// Token: 0x0600365E RID: 13918 RVA: 0x002BEB1C File Offset: 0x002BDB1C
	public new void ᜀ(int A_0)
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
		spr\u1CD0 spr_u1CD = base.ᜅ(PdfNamedAction.b("종\ud887\ueb89\ueb8b\ueb8d\ue38f", num));
		spr_u1CD.ᜀ(A_0);
	}

	// Token: 0x0600365F RID: 13919 RVA: 0x002BEB7C File Offset: 0x002BDB7C
	public spr\u17D2 ᜁ()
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
		return base.ᜀ(PdfNamedAction.b("춊\ue28c\ue18e\ue590\ue092", num), XmpArrayType.Bag);
	}

	// Token: 0x06003660 RID: 13920 RVA: 0x002BEBD8 File Offset: 0x002BDBD8
	public spr\u17D2 ᜆ()
	{
		int num = 18;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return base.ᜀ(PdfNamedAction.b("삏ﺑ\uf593\ue295ﶗ풙ﶛ\uf39d얟톡", num), XmpArrayType.Seq);
	}

	// Token: 0x06003661 RID: 13921 RVA: 0x002BEC34 File Offset: 0x002BDC34
	public new spr\u17D2 ᜀ()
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
		return base.ᜀ(PdfNamedAction.b("쾋\ue18dﲏ\ufd91\ue693\uf795\uf697\uee99\uef9b", num), XmpArrayType.Seq);
	}

	// Token: 0x06003662 RID: 13922 RVA: 0x002BEC90 File Offset: 0x002BDC90
	protected internal sprᦘ(XmpMetadata A_0)
		: base(A_0)
	{
	}

	// Token: 0x04002986 RID: 10630
	private new const string ᜀ = "xmpTPg";

	// Token: 0x04002987 RID: 10631
	private new const string ᜁ = "http://ns.adobe.com/xap/1.0/t/pg/";

	// Token: 0x04002988 RID: 10632
	private const string ᜂ = "NPages";

	// Token: 0x04002989 RID: 10633
	private new const string ᜃ = "Fonts";

	// Token: 0x0400298A RID: 10634
	private new const string ᜄ = "PlateNames";

	// Token: 0x0400298B RID: 10635
	private new const string ᜅ = "Colorants";

	// Token: 0x0400298C RID: 10636
	private new const string ᜆ = "MaxPageSize";
}
