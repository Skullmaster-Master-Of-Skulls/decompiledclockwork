using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.Actions;

// Token: 0x020006F4 RID: 1780
internal class sprℎ : spr\u1DB1
{
	// Token: 0x06003451 RID: 13393 RVA: 0x002AE64C File Offset: 0x002AD64C
	static sprℎ()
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
		sprℎ.ᜀ = spr\u1ABE.ᜁ().ᜀ(PdfNamedAction.b("킃\uef85\ue587\uef89ﾋ꺍\ude8f\uf791\ue393뚕쪗\uf599\uf19bﾝ캟", num), 12f, FontStyle.Regular);
	}

	// Token: 0x06003452 RID: 13394 RVA: 0x002AE6B4 File Offset: 0x002AD6B4
	public sprℎ(PointF A_0, string A_1, ArrayList A_2, int A_3)
		: base(new PointF(A_0.X - 1.75f, A_0.Y), A_1)
	{
		this.ᜁ = A_2;
		this.ᜂ = A_3;
	}

	// Token: 0x06003453 RID: 13395 RVA: 0x002AE6FC File Offset: 0x002AD6FC
	public sprᝊ ᜃ()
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

	// Token: 0x06003454 RID: 13396 RVA: 0x002AE740 File Offset: 0x002AD740
	public void ᜀ(sprᝊ A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x06003455 RID: 13397 RVA: 0x002AE784 File Offset: 0x002AD784
	public ArrayList ᜂ()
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

	// Token: 0x06003456 RID: 13398 RVA: 0x002AE7C8 File Offset: 0x002AD7C8
	public new int ᜁ()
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

	// Token: 0x06003457 RID: 13399 RVA: 0x002AE80C File Offset: 0x002AD80C
	public override RectangleF ᜀ()
	{
		switch (0)
		{
		default:
		{
			float num;
			float num2;
			for (;;)
			{
				num = this.ᜃ.ᜐ();
				num2 = this.ᜃ.ᜐ();
				int num3 = 0;
				int num4 = 9;
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						SizeF sizeF;
						if (sizeF.Height > num2)
						{
							num4 = 2;
							continue;
						}
						goto IL_0067;
					}
					case 1:
					{
						SizeF sizeF;
						if (sizeF.Width > num)
						{
							num4 = 3;
							continue;
						}
						goto IL_0076;
					}
					case 2:
					{
						SizeF sizeF;
						num2 = sizeF.Height;
						num4 = 6;
						continue;
					}
					case 3:
					{
						SizeF sizeF;
						num = sizeF.Width;
						num4 = 4;
						continue;
					}
					case 4:
						goto IL_0076;
					case 5:
					{
						if (num3 >= this.ᜁ.Count)
						{
							num4 = 7;
							continue;
						}
						string text = (string)this.ᜁ[num3];
						SizeF sizeF = this.ᜃ.ᜃ(text);
						num4 = 1;
						continue;
					}
					case 6:
						goto IL_0067;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006B;
						default:
							goto IL_0160;
						}
						break;
					case 8:
						goto IL_00F0;
					case 9:
						goto IL_00F0;
					}
					break;
					IL_006B:
					num4 = 8;
					continue;
					IL_0067:
					num3++;
					goto IL_006B;
					IL_0076:
					if (true)
					{
					}
					num4 = 0;
					continue;
					IL_00F0:
					num4 = 5;
				}
			}
			IL_0160:
			if (false)
			{
			}
			return new RectangleF(base.ᜌ(), new SizeF(num + 3.5f, num2));
		}
		}
	}

	// Token: 0x06003458 RID: 13400 RVA: 0x002AE998 File Offset: 0x002AD998
	public override void ᜀ(sprᢿ A_0)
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
		A_0.ᜀ(this);
	}

	// Token: 0x040028A1 RID: 10401
	private new static readonly sprᝊ ᜀ;

	// Token: 0x040028A2 RID: 10402
	private new readonly ArrayList ᜁ;

	// Token: 0x040028A3 RID: 10403
	private readonly int ᜂ;

	// Token: 0x040028A4 RID: 10404
	private sprᝊ ᜃ = sprℎ.ᜀ;
}
