using System;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Themes;

// Token: 0x02000C7A RID: 3194
internal class sprẻ : spr\u209E
{
	// Token: 0x060062C5 RID: 25285 RVA: 0x004E55B8 File Offset: 0x004E45B8
	static sprẻ()
	{
		for (;;)
		{
			sprẻ.ᜀ = new spr\u2461();
			sprẻ.ᜀ.ᜀ(1, new spr\u2367(null, new spr\u21E2(0, ThemeColor.Background1, spr\u2063.ᜁ(20.0)), null));
			sprẻ.ᜀ.ᜀ(33, new spr\u2367(null, new spr\u21E2(0, ThemeColor.Dark1, spr\u2063.ᜁ(20.0)), null));
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= spr\u2063.ᜀ.Length)
					{
						num2 = 3;
						continue;
					}
					sprẻ.ᜀ.ᜀ(35 + num, new spr\u2367(null, new spr\u21E2(0, spr\u2063.ᜀ[num], spr\u2063.ᜁ(20.0)), null));
					num++;
					num2 = 2;
					continue;
				case 1:
					if (true)
					{
					}
					goto IL_0093;
				case 2:
					goto IL_0093;
				case 3:
					goto IL_00CF;
				}
				break;
				IL_0093:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 0;
					break;
				}
			}
		}
		IL_00CF:
		sprẻ.ᜀ.ᜀ(41, new spr\u2367(null, new spr\u21E2(0, ThemeColor.Dark1, spr\u2063.ᜁ(95.0)), null));
	}

	// Token: 0x060062C6 RID: 25286 RVA: 0x004E5700 File Offset: 0x004E4700
	public sprẻ(sprᝨ A_0)
		: base(A_0)
	{
		base.ᜀ(sprẻ.ᜀ.ᜀ(A_0.ᜇ()));
	}

	// Token: 0x04004458 RID: 17496
	private new static readonly spr\u2461 ᜀ;
}
