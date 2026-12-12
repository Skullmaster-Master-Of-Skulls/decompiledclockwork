using System;
using Spire.Pdf.General.Render.Function;

namespace Spire.Pdf.General.Render.ColorSpace
{
	// Token: 0x02000E8A RID: 3722
	public class AlternateColorSpace : PDFColorSpace
	{
		// Token: 0x06006DA7 RID: 28071 RVA: 0x005915A8 File Offset: 0x005905A8
		public AlternateColorSpace(PDFColorSpace alternate_0, PDFFunction function_1)
		{
			this.ᜀ = alternate_0;
			this.ᜁ = function_1;
		}

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06006DA8 RID: 28072 RVA: 0x005915CC File Offset: 0x005905CC
		public override int NumComponents
		{
			get
			{
				if (this.ᜁ != null)
				{
					for (;;)
					{
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0028;
						}
					}
					IL_0028:
					if (false)
					{
					}
					return this.ᜁ.NumInputs;
				}
				return this.ᜀ.NumComponents;
			}
		}

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x06006DA9 RID: 28073 RVA: 0x00591628 File Offset: 0x00590628
		internal PDFFunction Function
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
				return this.ᜁ;
			}
		}

		// Token: 0x06006DAA RID: 28074 RVA: 0x0059166C File Offset: 0x0059066C
		public override float[] ToRGB(float[] colorElement)
		{
			float[] array;
			for (;;)
			{
				array = colorElement;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						array = this.ᜁ.Calculate(colorElement);
						num = 2;
						continue;
					case 1:
						if (this.ᜁ != null)
						{
							num = 0;
							continue;
						}
						goto IL_0075;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_0065;
						}
						break;
					}
					break;
				}
			}
			IL_0065:
			if (true)
			{
			}
			if (false)
			{
			}
			IL_0075:
			return this.ᜀ.ToRGB(array);
		}

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x06006DAB RID: 28075 RVA: 0x005916FC File Offset: 0x005906FC
		public override ColorSpaceType ColorSpace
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
				return this.ᜀ.ColorSpace;
			}
		}

		// Token: 0x04005B1D RID: 23325
		private byte \u2609\u00A8\u0099\u00A6;

		// Token: 0x04005B1E RID: 23326
		private new PDFColorSpace ᜀ;

		// Token: 0x04005B1F RID: 23327
		private PDFFunction ᜁ;
	}
}
