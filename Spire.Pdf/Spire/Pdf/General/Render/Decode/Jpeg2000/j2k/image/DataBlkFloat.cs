using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image
{
	// Token: 0x0200013A RID: 314
	public class DataBlkFloat : DataBlk
	{
		// Token: 0x170002FA RID: 762
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x000B4048 File Offset: 0x000B3048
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
				return 4;
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x060009F4 RID: 2548 RVA: 0x000B4084 File Offset: 0x000B3084
		// (set) Token: 0x060009F5 RID: 2549 RVA: 0x000B40C8 File Offset: 0x000B30C8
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
				return this.ᜀ;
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
				this.ᜀ = (float[])value;
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x060009F6 RID: 2550 RVA: 0x000B4110 File Offset: 0x000B3110
		// (set) Token: 0x060009F7 RID: 2551 RVA: 0x000B4154 File Offset: 0x000B3154
		public virtual float[] DataFloat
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
				return this.ᜀ;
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
				this.ᜀ = value;
			}
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x000B4198 File Offset: 0x000B3198
		public DataBlkFloat()
		{
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x000B41AC File Offset: 0x000B31AC
		public DataBlkFloat(int ulx, int uly, int w, int h)
		{
			this.ulx = ulx;
			this.uly = uly;
			this.w = w;
			this.h = h;
			this.offset = 0;
			this.scanw = w;
			this.ᜀ = new float[w * h];
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x000B41FC File Offset: 0x000B31FC
		public DataBlkFloat(DataBlkFloat src)
		{
			this.ulx = src.ulx;
			this.uly = src.uly;
			this.w = src.w;
			this.h = src.h;
			this.offset = 0;
			this.scanw = this.w;
			this.ᜀ = new float[this.w * this.h];
			for (int i = 0; i < this.h; i++)
			{
				Array.Copy(src.ᜀ, i * src.scanw, this.ᜀ, i * this.scanw, this.w);
			}
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x000B42A8 File Offset: 0x000B32A8
		public override string ToString()
		{
			int num = 2;
			string text;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_006C:
				object obj = text;
				text = string.Concat(new object[]
				{
					obj,
					PdfNamedAction.b("걿\ue681\ue583\uf285\ue987랉", num),
					this.ᜀ.Length,
					PdfNamedAction.b("ꁿ\ue081ﶃ\uf285\ued87黎", num)
				});
				num2 = 2;
				break;
			}
			default:
				if (false)
				{
				}
				goto IL_0041;
			}
			for (;;)
			{
				IL_0027:
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					if (this.ᜀ != null)
					{
						num2 = 1;
						continue;
					}
					return text;
				case 1:
					goto IL_006A;
				case 2:
					return text;
				}
				goto IL_0041;
			}
			IL_006A:
			goto IL_006C;
			IL_0041:
			text = base.ToString();
			num2 = 0;
			goto IL_0027;
		}

		// Token: 0x04000949 RID: 2377
		private string \u2460\u0090\u0090\u008C;

		// Token: 0x0400094A RID: 2378
		private long \u2460\u009A\u0082\u00A6;

		// Token: 0x0400094B RID: 2379
		private float[] ᜀ;
	}
}
