using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement;

// Token: 0x020008B6 RID: 2230
internal class sprẕ
{
	// Token: 0x06004546 RID: 17734 RVA: 0x0037925C File Offset: 0x0037825C
	internal static void ᜀ(spr᮱ A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			spr᮱ spr᮱ = new spr᮱();
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num = 7;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						spr\u1DBB spr_u1DBB;
						if (spr_u1DBB.ᜐ() > 1)
						{
							num = 6;
							continue;
						}
						break;
					}
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num = 8;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						RectangleF rectangleF = sprᠡ.ᜇ().ᜆ();
						num = 5;
						continue;
					}
					case 3:
					{
						sprᠡ sprᠡ;
						spr\u1DBB spr_u1DBB = sprẕ.ᜀ(sprᠡ, A_0);
						num = 0;
						continue;
					}
					case 4:
						goto IL_0116;
					case 5:
					{
						RectangleF rectangleF;
						if (!rectangleF.IsEmpty)
						{
							num = 3;
							continue;
						}
						break;
					}
					case 6:
					{
						spr\u1DBB spr_u1DBB;
						spr\u1758 spr_u = sprẕ.ᜁ(spr_u1DBB);
						spr᮱.ᜀ(spr_u);
						spr_u1DBB.ᜌ();
						num = 2;
						continue;
					}
					case 8:
						num = 4;
						continue;
					}
					IL_009F:
					num = 1;
					continue;
					goto IL_009F;
				}
				IL_0116:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							disposable.Dispose();
							num = 1;
							continue;
						case 1:
							goto IL_0160;
						case 2:
							IL_013F:
							if (disposable != null)
							{
								num = 0;
								continue;
							}
							goto IL_0160;
						}
						break;
						IL_0160:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_013F;
						default:
							goto IL_0176;
						}
					}
				}
				IL_0176:
				if (false)
				{
				}
			}
			A_0.ᜢ();
			A_0.ᜀ(spr᮱);
			return;
		}
		}
	}

	// Token: 0x06004547 RID: 17735 RVA: 0x00379404 File Offset: 0x00378404
	private static spr\u1DBB ᜀ(sprᠡ A_0, spr᮱ A_1)
	{
		spr\u1DBB spr_u1DBB;
		for (;;)
		{
			spr_u1DBB = new spr\u1DBB();
			spr\u1758 spr_u = A_0.ᜇ() as spr\u1758;
			if (true)
			{
			}
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					spr_u1DBB.ᜄ(A_0);
					sprẕ.ᜀ(spr_u1DBB, A_1);
					num = 1;
					continue;
				case 1:
					goto IL_0065;
				case 2:
					IL_0040:
					if (spr_u != null)
					{
						num = 0;
						continue;
					}
					goto IL_0065;
				}
				break;
				IL_0065:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0040;
				default:
					goto IL_007B;
				}
			}
		}
		IL_007B:
		if (false)
		{
		}
		return spr_u1DBB;
	}

	// Token: 0x06004548 RID: 17736 RVA: 0x00379494 File Offset: 0x00378494
	private static void ᜀ(spr\u1DBB A_0, spr᮱ A_1)
	{
		for (;;)
		{
			RectangleF rectangleF;
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_007F:
				rectangleF.X = 0f;
				num = 3;
				break;
			default:
				if (false)
				{
				}
				rectangleF = RectangleF.Inflate(A_0.ᜄ(), 2f, 2f);
				num = 4;
				break;
			}
			for (;;)
			{
				spr\u1DBB spr_u1DBB;
				switch (num)
				{
				case 0:
					if (rectangleF.Y < 0f)
					{
						num = 8;
						continue;
					}
					goto IL_0081;
				case 1:
					goto IL_007F;
				case 2:
					sprẕ.ᜀ(A_0, A_1);
					num = 5;
					continue;
				case 3:
					goto IL_0106;
				case 4:
					if (rectangleF.X < 0f)
					{
						num = 1;
						continue;
					}
					goto IL_0106;
				case 5:
					goto IL_00FC;
				case 6:
					goto IL_0081;
				case 7:
					if (A_0.ᜀ(spr_u1DBB))
					{
						num = 2;
						continue;
					}
					return;
				case 8:
					rectangleF.Y = 0f;
					num = 6;
					continue;
				}
				break;
				IL_0081:
				spr_u1DBB = A_1.ᜁ(rectangleF, false);
				num = 7;
				continue;
				IL_0106:
				num = 0;
			}
		}
		IL_00FC:
		if (true)
		{
		}
	}

	// Token: 0x06004549 RID: 17737 RVA: 0x003795D0 File Offset: 0x003785D0
	private static spr\u1758 ᜁ(spr\u1DBB A_0)
	{
		switch (0)
		{
		default:
		{
			RectangleF rectangleF = A_0.ᜄ();
			PointF pointF = sprẕ.ᜀ(A_0);
			Bitmap bitmap = new Bitmap(Math.Max((int)rectangleF.Width, 10), Math.Max((int)rectangleF.Height, 10));
			bitmap.SetResolution(1f, 1f);
			Graphics graphics = Graphics.FromImage(bitmap);
			IEnumerator enumerator = A_0.ᜎ();
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						spr\u1758 spr_u;
						if (spr_u != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					case 2:
					{
						spr\u1758 spr_u;
						Bitmap bitmap2 = new Bitmap(new MemoryStream(spr_u.ᜇ()));
						bitmap2.SetResolution(1f, 1f);
						graphics.DrawImage(bitmap2, (float)Math.Floor((double)(spr_u.ᜂ().X - pointF.X)) * 1f, (float)Math.Floor((double)(spr_u.ᜂ().Y - pointF.Y)) * 1f);
						num = 1;
						continue;
					}
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num = 6;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						spr\u1758 spr_u = sprᠡ.ᜇ() as spr\u1758;
						num = 0;
						continue;
					}
					case 5:
						goto IL_017E;
					case 6:
						num = 5;
						continue;
					}
					IL_00C8:
					num = 3;
					continue;
					goto IL_00C8;
				}
				IL_017E:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							IL_01A7:
							if (disposable != null)
							{
								num = 2;
								continue;
							}
							goto IL_01C8;
						case 1:
							goto IL_01C8;
						case 2:
							disposable.Dispose();
							num = 1;
							continue;
						}
						break;
						IL_01C8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01A7;
						default:
							goto IL_01DE;
						}
					}
				}
				IL_01DE:
				if (false)
				{
				}
			}
			if (true)
			{
			}
			MemoryStream memoryStream = new MemoryStream();
			bitmap.Save(memoryStream, ImageFormat.Png);
			return new spr\u1758(new spr\u1DB3(pointF, new SizeF(rectangleF.Size.Width * 1f, rectangleF.Size.Height * 1f), memoryStream.ToArray()));
		}
		}
	}

	// Token: 0x0600454A RID: 17738 RVA: 0x00379848 File Offset: 0x00378848
	private static PointF ᜀ(spr\u1DBB A_0)
	{
		switch (0)
		{
		default:
		{
			A_0.ᜀ(PageElementSortDimensionEnum.Default);
			PointF pointF = A_0.ᜁ(0).ᜇ().ᜂ();
			IEnumerator enumerator = A_0.ᜎ();
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						sprᠡ sprᠡ;
						pointF.X = sprᠡ.ᜇ().ᜂ().X;
						num = 8;
						continue;
					}
					case 1:
						goto IL_016E;
					case 3:
					{
						sprᠡ sprᠡ;
						if (pointF.Y > sprᠡ.ᜇ().ᜂ().Y)
						{
							num = 6;
							continue;
						}
						break;
					}
					case 5:
					{
						if (!enumerator.MoveNext())
						{
							num = 7;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						num = 9;
						continue;
					}
					case 6:
					{
						sprᠡ sprᠡ;
						pointF.Y = sprᠡ.ᜇ().ᜂ().Y;
						num = 2;
						continue;
					}
					case 7:
						num = 1;
						continue;
					case 8:
						goto IL_0128;
					case 9:
					{
						sprᠡ sprᠡ;
						if (pointF.X > sprᠡ.ᜇ().ᜂ().X)
						{
							num = 0;
							continue;
						}
						goto IL_0128;
					}
					}
					IL_0095:
					num = 5;
					continue;
					goto IL_0095;
					IL_0128:
					num = 3;
				}
				IL_016E:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					if (true)
					{
					}
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							disposable.Dispose();
							num = 2;
							continue;
						case 1:
							IL_019E:
							if (disposable != null)
							{
								num = 0;
								continue;
							}
							goto IL_01BF;
						case 2:
							goto IL_01BF;
						}
						break;
						IL_01BF:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_019E;
						default:
							goto IL_01D5;
						}
					}
				}
				IL_01D5:
				if (false)
				{
				}
			}
			return pointF;
		}
		}
	}

	// Token: 0x040031AE RID: 12718
	private const float ᜀ = 2f;
}
