using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.ComplexTypes;

// Token: 0x02000ADD RID: 2781
internal class sprᨏ
{
	// Token: 0x0600572D RID: 22317 RVA: 0x0045BA90 File Offset: 0x0045AA90
	private sprᨏ(spr\u24A6 A_0, RectangleF A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x0600572E RID: 22318 RVA: 0x0045BAB4 File Offset: 0x0045AAB4
	internal spr\u24A6 ᜀ()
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

	// Token: 0x0600572F RID: 22319 RVA: 0x0045BAF8 File Offset: 0x0045AAF8
	internal RectangleF ᜁ()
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
		return this.ᜁ;
	}

	// Token: 0x06005730 RID: 22320 RVA: 0x0045BB3C File Offset: 0x0045AB3C
	internal static sprᨏ ᜀ(sprỢ A_0, sprᣙ A_1, spr\u2494 A_2, sprᢒ A_3, float A_4, sprᝨ A_5, spr\u209E A_6, bool A_7)
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			spr᪑ spr᪑;
			RectangleF rectangleF2;
			spr\u1B70 spr_u1B;
			for (;;)
			{
				sprᢒ sprᢒ;
				sprᢒ sprᢒ2;
				switch (num)
				{
				case 0:
					sprᢒ = new sprᢒ();
					goto IL_0259;
				case 1:
					goto IL_0289;
				case 3:
				{
					try
					{
						num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
							{
								IEnumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num = 4;
									continue;
								}
								spr\u2150 spr_u = (spr\u2150)enumerator.Current;
								spr_u.ᜂ().ᜈ().ᜀ(sprᢒ2);
								num = 1;
								continue;
							}
							case 3:
								goto IL_01B8;
							case 4:
								num = 3;
								continue;
							}
							IL_0169:
							num = 0;
							continue;
							goto IL_0169;
						}
						IL_01B8:
						goto IL_0054;
					}
					finally
					{
						for (;;)
						{
							IEnumerator enumerator;
							IDisposable disposable = enumerator as IDisposable;
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (disposable != null)
									{
										num = 1;
										continue;
									}
									goto IL_0205;
								case 1:
									disposable.Dispose();
									num = 2;
									continue;
								case 2:
									goto IL_0203;
								}
								break;
							}
						}
						IL_0203:
						IL_0205:;
					}
					goto IL_0206;
					IL_0054:
					spr\u1DD7 spr_u1DD = new spr\u1DD7(0.0, 0.0, null, null, A_6.ᜅ(), new spr\u2452());
					spr\u20FE spr_u20FE = new spr\u20FE(A_5.ᜅ());
					sprḸ sprḸ;
					RectangleF rectangleF;
					spr᪑ = sprḸ.ᜀ(spr_u20FE, rectangleF, spr_u1DD);
					spr\u197E spr_u197E = new spr\u197E();
					rectangleF2 = spr_u197E.ᜀ(spr᪑);
					float num2 = A_5.ᜃ().ᜀ / 2f;
					spr_u1B = spr\u1B70.ᜀ(new RectangleF(rectangleF2.X - num2, rectangleF2.Y, rectangleF2.Width + 2f * num2, rectangleF2.Height + 2f * num2));
					spr_u1B.ᜀ(spr\u1806.ᜀ(A_2, A_6, 0, spr_u1B));
					num = 7;
					continue;
				}
				case 4:
				{
					if (A_0.ᜁ() == DmlChartTxType.SeriesText)
					{
						if (true)
						{
						}
						num = 1;
						continue;
					}
					RectangleF rectangleF = new RectangleF(0f, 0f, A_4, A_5.ᜂ().Height);
					sprḸ sprḸ = new sprḸ();
					sprḸ.ᜀ(A_0.ᜂ());
					IEnumerator enumerator = sprḸ.ᜂ().ᜂ().GetEnumerator();
					goto IL_02DC;
				}
				case 5:
					sprᢒ = A_1.ᜁ();
					goto IL_0259;
				case 6:
					num = 0;
					continue;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02DC;
					default:
						goto IL_012D;
					}
					break;
				}
				if (A_1 == null)
				{
					num = 6;
					continue;
				}
				IL_0206:
				num = 5;
				continue;
				IL_0259:
				sprᢒ2 = sprᢒ;
				sprᢒ2.ᜀ(A_3);
				num = 4;
				continue;
				IL_02DC:
				num = 3;
			}
			IL_012D:
			if (false)
			{
			}
			spr_u1B.ᜀ(spr\u1806.ᜀ(A_7 ? A_2 : new spr\u2494(), A_6, 0));
			spr\u24A6 spr_u24A = new spr\u24A6();
			spr_u24A.ᜁ(spr_u1B);
			spr_u24A.ᜁ(spr᪑);
			spr_u24A.ᜀ(new spr\u25FD());
			spr_u24A.ᜀ().ᜀ(-rectangleF2.X, -rectangleF2.Y);
			return new sprᨏ(spr_u24A, new RectangleF(0f, 0f, rectangleF2.Width, rectangleF2.Height));
			IL_0289:
			return sprᨏ.ᜀ(spr\u1806.ᜀ(A_0.ᜃ()), A_1, A_2, A_3, A_4, A_5, A_6, A_7);
		}
		}
	}

	// Token: 0x04003DD7 RID: 15831
	private readonly spr\u24A6 ᜀ;

	// Token: 0x04003DD8 RID: 15832
	private readonly RectangleF ᜁ;
}
