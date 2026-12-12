using System;
using System.Drawing.Drawing2D;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Outlines;

// Token: 0x02000800 RID: 2048
internal class spr\u1B61 : spr\u200D
{
	// Token: 0x06003E89 RID: 16009 RVA: 0x003299CC File Offset: 0x003289CC
	public DmlPresetDashType ᜁ()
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

	// Token: 0x06003E8A RID: 16010 RVA: 0x00329A10 File Offset: 0x00328A10
	public void ᜀ(DmlPresetDashType A_0)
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
		this.ᜆ = A_0;
	}

	// Token: 0x06003E8B RID: 16011 RVA: 0x00329A54 File Offset: 0x00328A54
	public override void ᜀ(spr\u23F1 A_0)
	{
		for (;;)
		{
			IL_0014:
			DmlPresetDashType dmlPresetDashType = this.ᜁ();
			for (;;)
			{
				IL_0025:
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00E7;
					case 1:
						switch (dmlPresetDashType)
						{
						case DmlPresetDashType.Solid:
							goto IL_00B4;
						case DmlPresetDashType.Dash:
							goto IL_0094;
						case DmlPresetDashType.DashDot:
							goto IL_00BC;
						case DmlPresetDashType.Dot:
							goto IL_0088;
						case DmlPresetDashType.LargeDash:
							goto IL_00F1;
						case DmlPresetDashType.LargeDashDot:
							goto IL_00A8;
						case DmlPresetDashType.LargeDashDotDot:
							goto IL_00C8;
						case DmlPresetDashType.SystemDash:
							goto IL_00A0;
						case DmlPresetDashType.SystemDashDot:
							goto IL_0105;
						case DmlPresetDashType.SystemDashDotDot:
							goto IL_00D4;
						case DmlPresetDashType.SystemDot:
							goto IL_00FD;
						default:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0025;
							default:
								if (false)
								{
								}
								num = 2;
								continue;
							}
							break;
						}
						break;
					case 2:
						num = 0;
						continue;
					}
					goto IL_0014;
				}
			}
		}
		IL_0088:
		A_0.ᜁ(spr\u1B61.ᜂ);
		return;
		IL_0094:
		A_0.ᜁ(spr\u1B61.ᜁ);
		return;
		IL_00A0:
		A_0.ᜀ(DashStyle.Dash);
		return;
		IL_00A8:
		A_0.ᜁ(spr\u1B61.ᜄ);
		return;
		IL_00B4:
		A_0.ᜀ(DashStyle.Solid);
		return;
		IL_00BC:
		A_0.ᜁ(spr\u1B61.ᜀ);
		return;
		IL_00C8:
		A_0.ᜁ(spr\u1B61.ᜃ);
		return;
		IL_00D4:
		A_0.ᜀ(DashStyle.DashDotDot);
		return;
		IL_00E7:
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException();
		IL_00F1:
		A_0.ᜁ(spr\u1B61.ᜅ);
		return;
		IL_00FD:
		A_0.ᜀ(DashStyle.Dot);
		return;
		IL_0105:
		A_0.ᜀ(DashStyle.DashDot);
	}

	// Token: 0x06003E8C RID: 16012 RVA: 0x00329B74 File Offset: 0x00328B74
	public override spr\u200D ᜀ()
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
		spr\u1B61 spr_u1B = new spr\u1B61();
		spr_u1B.ᜀ(this.ᜁ());
		return spr_u1B;
	}

	// Token: 0x06003E8E RID: 16014 RVA: 0x00329BD8 File Offset: 0x00328BD8
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1B61()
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
		spr\u1B61.ᜀ = new float[] { 4f, 3f, 1f, 3f };
		spr\u1B61.ᜁ = new float[] { 4f, 3f };
		spr\u1B61.ᜂ = new float[] { 1f, 3f };
		spr\u1B61.ᜃ = new float[] { 8f, 3f, 1f, 3f, 1f, 3f };
		spr\u1B61.ᜄ = new float[] { 8f, 3f, 1f, 3f };
		spr\u1B61.ᜅ = new float[] { 8f, 3f };
	}

	// Token: 0x04002CA1 RID: 11425
	private new static readonly float[] ᜀ;

	// Token: 0x04002CA2 RID: 11426
	private static readonly float[] ᜁ;

	// Token: 0x04002CA3 RID: 11427
	private static readonly float[] ᜂ;

	// Token: 0x04002CA4 RID: 11428
	private static readonly float[] ᜃ;

	// Token: 0x04002CA5 RID: 11429
	private static readonly float[] ᜄ;

	// Token: 0x04002CA6 RID: 11430
	private static readonly float[] ᜅ;

	// Token: 0x04002CA7 RID: 11431
	private DmlPresetDashType ᜆ;
}
