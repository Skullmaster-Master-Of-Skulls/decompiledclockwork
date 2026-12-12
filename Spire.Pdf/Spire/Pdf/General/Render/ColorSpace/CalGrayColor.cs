using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.ColorSpace
{
	// Token: 0x02000E88 RID: 3720
	[Serializable]
	public class CalGrayColor : PDFColorSpace
	{
		// Token: 0x06006D97 RID: 28055 RVA: 0x00590E34 File Offset: 0x0058FE34
		internal CalGrayColor(spr\u23E2 A_0)
		{
			int num = 2;
			base..ctor();
			this.ᜀ = new float[] { 1f, 1f, 1f };
			float[] array = new float[3];
			this.ᜁ = array;
			this.ᜂ = 1f;
			spr\u23E2 spr_u23E = spr\u1AFE.ᜁ(A_0, PdfNamedAction.b("흿\uea81\ued83\uf285\ued87\uda89\ue38b\ue78dﺏ\ue691", num));
			spr_u23E = ((spr_u23E is spr\u1736) ? (spr_u23E as spr\u1736).ᜅ() : spr_u23E);
			if (spr_u23E != null)
			{
				for (int i = 0; i < 3; i++)
				{
					this.ᜀ[i] = ((spr_u23E as spr\u2077).ᜂ(i) as spr\u22BC).ᜂ();
				}
			}
			spr_u23E = spr\u1AFE.ᜁ(A_0, PdfNamedAction.b("쉿\uee81\ue583\ue585\ue387\uda89\ue38b\ue78dﺏ\ue691", num));
			spr_u23E = ((spr_u23E is spr\u1736) ? (spr_u23E as spr\u1736).ᜅ() : spr_u23E);
			if (spr_u23E != null)
			{
				for (int j = 0; j < 3; j++)
				{
					this.ᜁ[j] = ((spr_u23E as spr\u2077).ᜂ(j) as spr\u22BC).ᜂ();
				}
			}
			spr\u23E2 spr_u23E2 = spr\u1AFE.ᜁ(A_0, PdfNamedAction.b("읿\ue381\ue983\ueb85\ue987", num));
			if (spr_u23E2 != null)
			{
				this.ᜂ = (spr_u23E2 as spr\u22BC).ᜂ();
			}
		}

		// Token: 0x06006D98 RID: 28056 RVA: 0x00590F80 File Offset: 0x0058FF80
		public CalGrayColor()
		{
			this.ᜀ = new float[] { 1f, 1f, 1f };
			float[] array = new float[3];
			this.ᜁ = array;
			this.ᜂ = 1f;
		}

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06006D99 RID: 28057 RVA: 0x00590FC4 File Offset: 0x0058FFC4
		public override int NumComponents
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
				return 1;
			}
		}

		// Token: 0x06006D9A RID: 28058 RVA: 0x00591000 File Offset: 0x00590000
		public override float[] ToRGB(float[] comp)
		{
			if (comp.Length != 1)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					return this.ᜁ;
				}
			}
			if (true)
			{
			}
			float num = (float)Math.Pow((double)comp[0], (double)this.ᜂ);
			float[] array = new float[3];
			array[0] = this.ᜀ[0] * num;
			float[] array2 = array;
			return spr\u1AFE.ᜀ(array2);
		}

		// Token: 0x06006D9B RID: 28059 RVA: 0x0059107C File Offset: 0x0059007C
		public float[] FromRGB(float[] rgbvalue)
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
			return new float[1];
		}

		// Token: 0x06006D9C RID: 28060 RVA: 0x005910C0 File Offset: 0x005900C0
		public float[] FromCIEXYZ(float[] colorvalue)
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
			return new float[1];
		}

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06006D9D RID: 28061 RVA: 0x00591104 File Offset: 0x00590104
		public override ColorSpaceType ColorSpace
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
				return ColorSpaceType.Gray;
			}
		}

		// Token: 0x06006D9E RID: 28062 RVA: 0x00591140 File Offset: 0x00590140
		public float[] ToCIEXYZ(float[] colorvalue)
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
			return new float[3];
		}

		// Token: 0x04005B13 RID: 23315
		internal new float[] ᜀ;

		// Token: 0x04005B14 RID: 23316
		internal float[] ᜁ;

		// Token: 0x04005B15 RID: 23317
		private string \u2609\u0097\u0097\u0094;

		// Token: 0x04005B16 RID: 23318
		internal float ᜂ;
	}
}
