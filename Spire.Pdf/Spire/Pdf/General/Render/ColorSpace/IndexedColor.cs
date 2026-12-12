using System;
using System.Drawing;

namespace Spire.Pdf.General.Render.ColorSpace
{
	// Token: 0x02000E86 RID: 3718
	public class IndexedColor : PDFColorSpace
	{
		// Token: 0x06006D92 RID: 28050 RVA: 0x00590B64 File Offset: 0x0058FB64
		internal IndexedColor(PDFColorSpace A_0, int A_1, sprᩏ A_2)
		{
			this.ᜂ = 1;
			A_1++;
			this.ᜁ = A_1;
			byte[] array = A_2.ᜃ();
			this.ᜂ = A_0.NumComponents;
			int num = array.Length / this.ᜂ;
			this.finalcolors = new byte[3 * A_1];
			this.ᜀ = new Color[A_1];
			float[] array2 = new float[this.ᜂ];
			int num2 = 0;
			int num3 = 0;
			for (int i = 0; i < A_1; i++)
			{
				for (int j = 0; j < array2.Length; j++)
				{
					if (num2 < array.Length)
					{
						array2[j] = (float)(array[num2++] & byte.MaxValue) / 255f;
					}
					else
					{
						array2[j] = 1f;
					}
				}
				float[] array3 = A_0.ToRGB(array2);
				this.ᜀ[i] = Color.FromArgb((int)((byte)array3[0]), (int)((byte)array3[1]), (int)((byte)array3[2]));
				this.finalcolors[num3++] = this.ᜀ[i].R;
				this.finalcolors[num3++] = this.ᜀ[i].G;
				this.finalcolors[num3++] = this.ᜀ[i].B;
			}
		}

		// Token: 0x06006D93 RID: 28051 RVA: 0x00590CCC File Offset: 0x0058FCCC
		public IndexedColor(Color[] table_0)
		{
			this.ᜂ = 1;
			this.ᜁ = table_0.Length;
			this.ᜀ = table_0;
			this.finalcolors = new byte[3 * this.ᜁ];
			this.ᜂ = 3;
			int num = 0;
			for (int i = 0; i < this.ᜁ; i++)
			{
				this.finalcolors[num++] = table_0[i].R;
				this.finalcolors[num++] = table_0[i].G;
				this.finalcolors[num++] = table_0[i].B;
			}
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06006D94 RID: 28052 RVA: 0x00590D70 File Offset: 0x0058FD70
		public int Count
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

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x06006D95 RID: 28053 RVA: 0x00590DB4 File Offset: 0x0058FDB4
		public byte[] ColorComponents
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
				return this.finalcolors;
			}
		}

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x06006D96 RID: 28054 RVA: 0x00590DF8 File Offset: 0x0058FDF8
		public override int NumComponents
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
				return 1;
			}
		}

		// Token: 0x04005B04 RID: 23300
		protected internal byte[] finalcolors;

		// Token: 0x04005B05 RID: 23301
		internal new Color[] ᜀ;

		// Token: 0x04005B06 RID: 23302
		private long \u2593\u00A6\u00A3\u00AE;

		// Token: 0x04005B07 RID: 23303
		internal int ᜁ;

		// Token: 0x04005B08 RID: 23304
		private long[] \u25D9\u008E\u008F\u00A7;

		// Token: 0x04005B09 RID: 23305
		private string \u25D9\u0082\u00A0\u00A4;

		// Token: 0x04005B0A RID: 23306
		internal int ᜂ;
	}
}
