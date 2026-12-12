using System;
using System.Collections;
using System.Drawing.Drawing2D;
using Spire.Pdf.General.Paper.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Outlines;

// Token: 0x020004DF RID: 1247
internal abstract class spr\u2480
{
	// Token: 0x06002166 RID: 8550 RVA: 0x0019DBA8 File Offset: 0x0019CBA8
	static spr\u2480()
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
		spr\u2480.ᜀ = new Hashtable();
		spr\u2480.ᜁ = new Hashtable();
		spr\u19FA.ᜁ(new object[]
		{
			DmlLineEndType.ArrowHead,
			PsLineEndType.Open,
			DmlLineEndType.Diamond,
			PsLineEndType.Diamond,
			DmlLineEndType.None,
			PsLineEndType.None,
			DmlLineEndType.Oval,
			PsLineEndType.Oval,
			DmlLineEndType.StealthArrow,
			PsLineEndType.Stealth,
			DmlLineEndType.TriangleArrowHead,
			PsLineEndType.Arrow
		}, spr\u2480.ᜀ, null);
		spr\u19FA.ᜁ(new object[]
		{
			DmlLineEndSize.Large,
			PsLineEndSize.Large,
			DmlLineEndSize.Medium,
			PsLineEndSize.Medium,
			DmlLineEndSize.Small,
			PsLineEndSize.Small
		}, spr\u2480.ᜁ, null);
	}

	// Token: 0x06002167 RID: 8551 RVA: 0x0019DCC4 File Offset: 0x0019CCC4
	public DmlLineEndSize ᜃ()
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

	// Token: 0x06002168 RID: 8552 RVA: 0x0019DD08 File Offset: 0x0019CD08
	public void ᜁ(DmlLineEndSize A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x06002169 RID: 8553 RVA: 0x0019DD4C File Offset: 0x0019CD4C
	public DmlLineEndSize ᜄ()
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
		return this.ᜄ;
	}

	// Token: 0x0600216A RID: 8554 RVA: 0x0019DD90 File Offset: 0x0019CD90
	public void ᜀ(DmlLineEndSize A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x0600216B RID: 8555 RVA: 0x0019DDD4 File Offset: 0x0019CDD4
	public DmlLineEndType ᜅ()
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

	// Token: 0x0600216C RID: 8556 RVA: 0x0019DE18 File Offset: 0x0019CE18
	public void ᜀ(DmlLineEndType A_0)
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

	// Token: 0x0600216D RID: 8557
	public abstract void ᜀ(spr\u23F1 A_0);

	// Token: 0x0600216E RID: 8558
	public abstract spr\u2480 ᜀ();

	// Token: 0x0600216F RID: 8559 RVA: 0x0019DE5C File Offset: 0x0019CE5C
	protected void ᜀ(spr\u2480 A_0)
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
		A_0.ᜁ(this.ᜃ());
		A_0.ᜀ(this.ᜄ());
		A_0.ᜀ(this.ᜅ());
	}

	// Token: 0x06002170 RID: 8560 RVA: 0x0019DEBC File Offset: 0x0019CEBC
	protected LineCap ᜁ()
	{
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return LineCap.DiamondAnchor;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				DmlLineEndType dmlLineEndType = this.ᜅ();
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_008A;
					case 1:
						num = 0;
						continue;
					case 2:
						switch (dmlLineEndType)
						{
						case DmlLineEndType.None:
							return LineCap.Flat;
						case DmlLineEndType.ArrowHead:
						case DmlLineEndType.StealthArrow:
						case DmlLineEndType.TriangleArrowHead:
							return LineCap.ArrowAnchor;
						case DmlLineEndType.Diamond:
							return LineCap.DiamondAnchor;
						case DmlLineEndType.Oval:
							return LineCap.RoundAnchor;
						default:
							num = 1;
							continue;
						}
						break;
					}
					break;
				}
				break;
			}
			}
		}
		return LineCap.RoundAnchor;
		IL_008A:
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x06002171 RID: 8561 RVA: 0x0019DF60 File Offset: 0x0019CF60
	protected sprᦕ ᜂ()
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
		sprᦕ sprᦕ = new sprᦕ();
		sprᦕ.ᜀ((PsLineEndType)spr\u19FA.ᜁ(spr\u2480.ᜀ, this.ᜅ()));
		sprᦕ.ᜁ((PsLineEndSize)spr\u19FA.ᜁ(spr\u2480.ᜁ, this.ᜃ()));
		sprᦕ.ᜀ((PsLineEndSize)spr\u19FA.ᜁ(spr\u2480.ᜁ, this.ᜄ()));
		return sprᦕ;
	}

	// Token: 0x04001CDD RID: 7389
	private static readonly Hashtable ᜀ;

	// Token: 0x04001CDE RID: 7390
	private static readonly Hashtable ᜁ;

	// Token: 0x04001CDF RID: 7391
	private DmlLineEndSize ᜂ;

	// Token: 0x04001CE0 RID: 7392
	private DmlLineEndType ᜃ;

	// Token: 0x04001CE1 RID: 7393
	private DmlLineEndSize ᜄ;
}
