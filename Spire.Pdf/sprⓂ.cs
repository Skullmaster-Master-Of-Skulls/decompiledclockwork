using System;
using System.Drawing;
using System.Drawing.Drawing2D;

// Token: 0x02000458 RID: 1112
internal class spr\u24C2
{
	// Token: 0x06001C46 RID: 7238 RVA: 0x00159DA0 File Offset: 0x00158DA0
	private spr\u24C2()
	{
	}

	// Token: 0x06001C47 RID: 7239 RVA: 0x00159DB4 File Offset: 0x00158DB4
	internal static Pen ᜀ(spr\u23F1 A_0)
	{
		Brush brush = spr\u23C3.ᜀ(A_0.ᜌ());
		Pen pen2;
		try
		{
			for (;;)
			{
				Pen pen = new Pen(brush);
				pen.Width = A_0.ᜀ();
				pen.StartCap = A_0.ᜁ();
				pen.EndCap = A_0.ᜃ();
				pen.LineJoin = A_0.ᜄ();
				pen.MiterLimit = A_0.ᜅ();
				pen.DashOffset = A_0.ᜂ();
				pen.DashCap = A_0.ᜇ();
				pen.Alignment = A_0.ᜆ();
				pen.DashStyle = A_0.ᜍ();
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (A_0.ᜍ() == DashStyle.Custom)
						{
							goto IL_00C1;
						}
						goto IL_0124;
					case 1:
						goto IL_0175;
					case 2:
						if (pen.Alignment != PenAlignment.Inset)
						{
							num = 8;
							continue;
						}
						goto IL_0168;
					case 3:
						goto IL_0124;
					case 4:
						if (A_0.ᜊ().Length > 0)
						{
							num = 7;
							continue;
						}
						goto IL_0168;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C1;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							pen.DashPattern = A_0.ᜋ();
							num = 3;
							continue;
						}
						break;
					case 6:
						goto IL_0168;
					case 7:
						num = 2;
						continue;
					case 8:
						pen.CompoundArray = A_0.ᜊ();
						num = 6;
						continue;
					}
					break;
					IL_00C1:
					num = 5;
					continue;
					IL_0124:
					num = 4;
					continue;
					IL_0168:
					pen2 = pen;
					num = 1;
				}
			}
			IL_0175:;
		}
		finally
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_01AE;
				case 2:
					((IDisposable)brush).Dispose();
					num = 1;
					continue;
				}
				if (brush == null)
				{
					break;
				}
				num = 2;
			}
			IL_01AE:;
		}
		return pen2;
	}
}
