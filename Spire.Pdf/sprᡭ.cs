using System;
using System.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x020004D3 RID: 1235
internal class sprᡭ : sprᡢ
{
	// Token: 0x06002140 RID: 8512 RVA: 0x0019D1D8 File Offset: 0x0019C1D8
	public sprᡭ(spr\u2002 A_0)
		: base(A_0)
	{
	}

	// Token: 0x06002141 RID: 8513 RVA: 0x0019D1EC File Offset: 0x0019C1EC
	protected override bool ᜁ()
	{
		for (;;)
		{
			GdiWmfRecordType gdiWmfRecordType;
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0096:
				if (gdiWmfRecordType == GdiWmfRecordType.WmfStretchDib)
				{
					goto IL_00AB;
				}
				num = 3;
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				gdiWmfRecordType = base.ᜡ().ᜅ();
				num = 0;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch (gdiWmfRecordType)
					{
					case GdiWmfRecordType.WmfSetWindowOrg:
					case GdiWmfRecordType.WmfSetWindowExt:
						return true;
					default:
						num = 4;
						continue;
					}
					break;
				case 1:
					return false;
				case 2:
					goto IL_0096;
				case 3:
					num = 1;
					continue;
				case 4:
					num = 2;
					continue;
				}
				break;
			}
		}
		return true;
		IL_00AB:
		base.ᜣ().BaseStream.Position += 22L;
		int num2 = base.ᜡ().ᜀ() - 22;
		this.ᜀ = spr\u2075.ᜀ(base.ᜣ(), num2);
		return false;
	}

	// Token: 0x06002142 RID: 8514 RVA: 0x0019D2E4 File Offset: 0x0019C2E4
	internal byte[] ᜀ()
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
		base.ᜀ(default(SizeF), false);
		return this.ᜀ;
	}

	// Token: 0x04001CD3 RID: 7379
	private new byte[] ᜀ;
}
