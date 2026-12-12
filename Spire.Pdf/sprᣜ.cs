using System;
using System.Drawing;

// Token: 0x02000C68 RID: 3176
internal class sprᣜ : spr\u1BAB
{
	// Token: 0x0600625B RID: 25179 RVA: 0x004E2BC4 File Offset: 0x004E1BC4
	public sprᣜ(spr\u2002 A_0, sprᤔ A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x0600625C RID: 25180 RVA: 0x004E2BDC File Offset: 0x004E1BDC
	protected override spr\u24A6 ᜃ()
	{
		spr\u24A6 spr_u24A2;
		try
		{
			switch (0)
			{
			default:
				for (;;)
				{
					SizeF sizeF = new SizeF(base.ᜨ().ᜅ(), base.ᜨ().ᜈ());
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_007D;
						case 1:
							sizeF = new SizeF(sizeF.Width, sizeF.Width);
							num = 8;
							continue;
						case 2:
							if (sizeF.Height == 0f)
							{
								num = 7;
								continue;
							}
							goto IL_020E;
						case 3:
							goto IL_020E;
						case 4:
							if (sizeF.Width == 0f)
							{
								num = 5;
								continue;
							}
							goto IL_020E;
						case 5:
							sizeF = new SizeF(96f, 96f);
							num = 14;
							continue;
						case 6:
							if (sizeF.Height != 0f)
							{
								num = 10;
								continue;
							}
							goto IL_009F;
						case 7:
							num = 4;
							continue;
						case 8:
							goto IL_020E;
						case 9:
							sizeF = new SizeF(sizeF.Height, sizeF.Height);
							if (true)
							{
							}
							num = 3;
							continue;
						case 10:
							num = 15;
							continue;
						case 11:
							goto IL_02A1;
						case 12:
							if (sizeF.Width != 0f)
							{
								num = 1;
								continue;
							}
							goto IL_01E3;
						case 13:
							num = 12;
							continue;
						case 14:
							goto IL_020E;
						case 15:
							if (sizeF.Width != 0f)
							{
								goto IL_009F;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_007D;
							default:
								if (false)
								{
								}
								num = 9;
								continue;
							}
							break;
						}
						break;
						IL_007D:
						if (sizeF.Height == 0f)
						{
							num = 13;
							continue;
						}
						goto IL_01E3;
						IL_009F:
						num = 2;
						continue;
						IL_01E3:
						num = 6;
						continue;
						IL_020E:
						base.ᜨ().\u1712().Position = 0L;
						byte[] array = spr\u205F.ᜀ(base.ᜨ().\u1712(), sizeF);
						SizeF sizeF2 = spr\u2075.\u171A(array).ᜆ();
						spr\u1DB3 spr_u1DB = new spr\u1DB3(default(PointF), sizeF2, array);
						spr\u24A6 spr_u24A = new spr\u24A6();
						spr_u24A.ᜁ(spr_u1DB);
						spr_u24A.ᜀ(spr\u25FD.ᜀ(new RectangleF(default(PointF), sizeF2), new RectangleF(default(PointF), base.ᜥ())));
						spr_u24A2 = spr_u24A;
						num = 11;
					}
				}
				IL_02A1:
				break;
			}
		}
		catch (Exception)
		{
			base.ᜤ().ᜀ(true);
			spr_u24A2 = null;
		}
		return spr_u24A2;
	}
}
