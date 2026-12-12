using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image.output
{
	// Token: 0x02000F57 RID: 3927
	public abstract class ImgWriter
	{
		// Token: 0x06007477 RID: 29815
		public abstract void close();

		// Token: 0x06007478 RID: 29816
		public abstract void flush();

		// Token: 0x06007479 RID: 29817 RVA: 0x005E252C File Offset: 0x005E152C
		~ImgWriter()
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
			this.flush();
		}

		// Token: 0x0600747A RID: 29818
		public abstract void write();

		// Token: 0x0600747B RID: 29819 RVA: 0x005E2588 File Offset: 0x005E1588
		public virtual void writeAll()
		{
			for (;;)
			{
				Coord numTiles = this.src.getNumTiles(null);
				int num = 0;
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_004F;
					case 1:
						goto IL_004F;
					case 2:
						goto IL_00B8;
					case 3:
						num++;
						goto IL_0045;
					case 4:
					{
						int num3;
						if (num3 >= numTiles.x)
						{
							num2 = 3;
							continue;
						}
						this.src.setTile(num3, num);
						this.write();
						num3++;
						num2 = 1;
						continue;
					}
					case 5:
						goto IL_0076;
					case 6:
						goto IL_0076;
					case 7:
						if (num < numTiles.y)
						{
							int num3 = 0;
							num2 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0045;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					}
					break;
					IL_0045:
					num2 = 5;
					continue;
					IL_004F:
					num2 = 4;
					continue;
					IL_0076:
					num2 = 7;
				}
			}
			IL_00B8:
			if (true)
			{
			}
		}

		// Token: 0x0600747C RID: 29820
		public abstract void write(int ulx, int uly, int w, int h);

		// Token: 0x04006010 RID: 24592
		public const int DEF_STRIP_HEIGHT = 64;

		// Token: 0x04006011 RID: 24593
		protected internal BlkImgDataSrc src;

		// Token: 0x04006012 RID: 24594
		protected internal int w;

		// Token: 0x04006013 RID: 24595
		private float[] \u25D9\u0093\u0082\u0093;

		// Token: 0x04006014 RID: 24596
		protected internal int h;
	}
}
