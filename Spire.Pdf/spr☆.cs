using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

// Token: 0x020009FB RID: 2555
internal class spr\u2606
{
	// Token: 0x06004EAA RID: 20138 RVA: 0x003F70FC File Offset: 0x003F60FC
	private spr\u2606()
	{
	}

	// Token: 0x06004EAB RID: 20139 RVA: 0x003F7110 File Offset: 0x003F6110
	public static Region ᜁ(BinaryReader A_0)
	{
		GraphicsPath graphicsPath;
		for (;;)
		{
			A_0.ReadUInt32();
			A_0.ReadUInt32();
			uint num = A_0.ReadUInt32();
			A_0.ReadUInt32();
			spr\u2606.ᜀ(A_0);
			graphicsPath = new GraphicsPath();
			int num2 = 0;
			int num3 = 2;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_0075;
				case 1:
					goto IL_0055;
				case 2:
					if (true)
					{
					}
					goto IL_0055;
				case 3:
					if ((long)num2 >= (long)((ulong)num))
					{
						num3 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0055;
					default:
						if (false)
						{
						}
						graphicsPath.AddRectangle(spr\u2606.ᜀ(A_0));
						num2++;
						num3 = 1;
						continue;
					}
					break;
				}
				break;
				IL_0055:
				num3 = 3;
			}
		}
		IL_0075:
		return new Region(graphicsPath);
	}

	// Token: 0x06004EAC RID: 20140 RVA: 0x003F71D4 File Offset: 0x003F61D4
	private static RectangleF ᜀ(BinaryReader A_0)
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
		return RectangleF.FromLTRB((float)A_0.ReadInt32(), (float)A_0.ReadInt32(), (float)A_0.ReadInt32(), (float)A_0.ReadInt32());
	}

	// Token: 0x06004EAD RID: 20141 RVA: 0x003F7230 File Offset: 0x003F6230
	public static spr\u1B70 ᜀ(Region A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u1B70 spr_u1B;
			for (;;)
			{
				spr_u1B = new spr\u1B70();
				Matrix matrix = new Matrix();
				int num = 2;
				for (;;)
				{
					int num2;
					RectangleF[] array;
					switch (num)
					{
					case 0:
					{
						if (num2 >= array.Length)
						{
							num = 1;
							continue;
						}
						RectangleF rectangleF = array[num2];
						spr_u1B.ᜁ(spr\u1926.ᜀ(rectangleF));
						num2++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0040;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
						break;
					}
					case 1:
						return spr_u1B;
					case 2:
						goto IL_0040;
					case 3:
						goto IL_00F4;
					case 4:
						goto IL_00F4;
					}
					break;
					IL_0040:
					RectangleF[] regionScans;
					try
					{
						regionScans = A_0.GetRegionScans(matrix);
						goto IL_0098;
					}
					finally
					{
						num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00F1;
							case 2:
								((IDisposable)matrix).Dispose();
								num = 0;
								continue;
							}
							if (matrix == null)
							{
								break;
							}
							num = 2;
						}
						IL_00F1:;
					}
					goto IL_00F4;
					IL_0098:
					array = regionScans;
					num2 = 0;
					num = 4;
					continue;
					IL_00F4:
					if (true)
					{
					}
					num = 0;
				}
			}
			return spr_u1B;
		}
		}
	}
}
