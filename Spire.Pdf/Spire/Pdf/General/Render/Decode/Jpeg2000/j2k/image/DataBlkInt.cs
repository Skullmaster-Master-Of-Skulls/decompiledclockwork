using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image
{
	// Token: 0x02000139 RID: 313
	public class DataBlkInt : DataBlk
	{
		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x060009EA RID: 2538 RVA: 0x000B3D18 File Offset: 0x000B2D18
		public override int DataType
		{
			get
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
				return 3;
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x060009EB RID: 2539 RVA: 0x000B3D54 File Offset: 0x000B2D54
		// (set) Token: 0x060009EC RID: 2540 RVA: 0x000B3D98 File Offset: 0x000B2D98
		public override object Data
		{
			get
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
				return this.data_array;
			}
			set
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
				this.data_array = (int[])value;
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060009ED RID: 2541 RVA: 0x000B3DE0 File Offset: 0x000B2DE0
		// (set) Token: 0x060009EE RID: 2542 RVA: 0x000B3E24 File Offset: 0x000B2E24
		public virtual int[] DataInt
		{
			get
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
				return this.data_array;
			}
			set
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
				this.data_array = value;
			}
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x000B3E68 File Offset: 0x000B2E68
		public DataBlkInt()
		{
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x000B3E7C File Offset: 0x000B2E7C
		public DataBlkInt(int ulx, int uly, int w, int h)
		{
			this.ulx = ulx;
			this.uly = uly;
			this.w = w;
			this.h = h;
			this.offset = 0;
			this.scanw = w;
			this.data_array = new int[w * h];
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x000B3ECC File Offset: 0x000B2ECC
		public DataBlkInt(DataBlkInt src)
		{
			this.ulx = src.ulx;
			this.uly = src.uly;
			this.w = src.w;
			this.h = src.h;
			this.offset = 0;
			this.scanw = this.w;
			this.data_array = new int[this.w * this.h];
			for (int i = 0; i < this.h; i++)
			{
				Array.Copy(src.data_array, i * src.scanw, this.data_array, i * this.scanw, this.w);
			}
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x000B3F78 File Offset: 0x000B2F78
		public override string ToString()
		{
			int num = 7;
			string text;
			for (;;)
			{
				text = base.ToString();
				if (true)
				{
				}
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_004E;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_004E;
						default:
							goto IL_00B7;
						}
						break;
					case 2:
						if (this.data_array != null)
						{
							num2 = 0;
							continue;
						}
						return text;
					}
					break;
					IL_004E:
					object obj = text;
					text = string.Concat(new object[]
					{
						obj,
						PdfNamedAction.b("ꦄ\ue386\ue888ﾊ\uec8c늎", num),
						this.data_array.Length,
						PdfNamedAction.b("ꖄ\ue586\uf088ﾊ\ue88cﲎ", num)
					});
					num2 = 1;
				}
			}
			IL_00B7:
			if (false)
			{
			}
			return text;
		}

		// Token: 0x04000945 RID: 2373
		private bool \u25D8\u0088\u009C\u00AF;

		// Token: 0x04000946 RID: 2374
		private bool[] \u2593\u0097\u0099\u0099;

		// Token: 0x04000947 RID: 2375
		private float[] \u25D8\u00A1\u00A1\u009E;

		// Token: 0x04000948 RID: 2376
		public int[] data_array;
	}
}
