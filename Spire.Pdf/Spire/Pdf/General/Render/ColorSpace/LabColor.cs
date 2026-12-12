using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.ColorSpace
{
	// Token: 0x02000E89 RID: 3721
	[Serializable]
	public class LabColor : PDFColorSpace
	{
		// Token: 0x06006D9F RID: 28063 RVA: 0x00591184 File Offset: 0x00590184
		internal LabColor(spr\u23E2 A_0)
		{
			int num = 13;
			base..ctor();
			this.ᜀ = new float[] { 1f, 1f, 1f };
			float[] array = new float[3];
			this.ᜁ = array;
			this.ᜂ = new float[] { -100f, 100f, -100f, 100f };
			spr\u23E2 spr_u23E = spr\u1AFE.ᜁ(A_0, PdfNamedAction.b("\udc8a\ue58c\ue68e\ue590\uf692얔\uf896\uf098\uf59a\ue99c", num));
			spr_u23E = ((spr_u23E is spr\u1736) ? (spr_u23E as spr\u1736).ᜅ() : spr_u23E);
			if (spr_u23E != null)
			{
				for (int i = 0; i < 3; i++)
				{
					this.ᜀ[i] = ((spr_u23E as spr\u2077).ᜂ(i) as spr\u22BC).ᜂ();
				}
			}
			spr_u23E = spr\u1AFE.ᜁ(A_0, PdfNamedAction.b("즊\ue18c\uee8e\uf290\uf892얔\uf896\uf098\uf59a\ue99c", num));
			spr_u23E = ((spr_u23E is spr\u1736) ? (spr_u23E as spr\u1736).ᜅ() : spr_u23E);
			if (spr_u23E != null)
			{
				for (int j = 0; j < 3; j++)
				{
					this.ᜁ[j] = ((spr_u23E as spr\u2077).ᜂ(j) as spr\u22BC).ᜂ();
				}
			}
			spr_u23E = spr\u1AFE.ᜁ(A_0, PdfNamedAction.b("\ud98a\uec8c\ue18e\uf690\uf692", num));
			spr_u23E = ((spr_u23E is spr\u1736) ? (spr_u23E as spr\u1736).ᜅ() : spr_u23E);
			if (spr_u23E != null)
			{
				for (int k = 0; k < 4; k++)
				{
					this.ᜂ[k] = ((spr_u23E as spr\u2077).ᜂ(k) as spr\u22BC).ᜂ();
				}
			}
		}

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06006DA0 RID: 28064 RVA: 0x00591328 File Offset: 0x00590328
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
				return 3;
			}
		}

		// Token: 0x06006DA1 RID: 28065 RVA: 0x00591364 File Offset: 0x00590364
		public float Stage2(float s1)
		{
			while (s1 < 0.20689656f)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					return 0.12841855f * (s1 - 0.13793103f);
				}
			}
			return s1 * s1 * s1;
		}

		// Token: 0x06006DA2 RID: 28066 RVA: 0x005913BC File Offset: 0x005903BC
		public override float[] ToRGB(float[] comp)
		{
			while (comp.Length == 3)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					if (true)
					{
					}
					float num = (comp[0] + 16f) / 116f + comp[1] / 500f;
					float num2 = (comp[0] + 16f) / 116f;
					float num3 = (comp[0] + 16f) / 116f - comp[2] / 200f;
					float[] array = new float[]
					{
						this.ᜀ[0] * this.Stage2(num),
						this.ᜀ[0] * this.Stage2(num2),
						this.ᜀ[0] * this.Stage2(num3)
					};
					return spr\u1AFE.ᜀ(array);
				}
				}
			}
			return this.ᜁ;
		}

		// Token: 0x06006DA3 RID: 28067 RVA: 0x005914A0 File Offset: 0x005904A0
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
			return new float[3];
		}

		// Token: 0x06006DA4 RID: 28068 RVA: 0x005914E4 File Offset: 0x005904E4
		public float[] FromCIEXYZ(float[] colorvalue)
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

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06006DA5 RID: 28069 RVA: 0x00591528 File Offset: 0x00590528
		public new ColorSpaceType ColorSpace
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
				return ColorSpaceType.Lab;
			}
		}

		// Token: 0x06006DA6 RID: 28070 RVA: 0x00591564 File Offset: 0x00590564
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

		// Token: 0x04005B17 RID: 23319
		private long \u2609\u0091\u00AE\u00A7;

		// Token: 0x04005B18 RID: 23320
		internal new float[] ᜀ;

		// Token: 0x04005B19 RID: 23321
		private bool \u25D9\u00AE\u0088\u008D;

		// Token: 0x04005B1A RID: 23322
		internal float[] ᜁ;

		// Token: 0x04005B1B RID: 23323
		private float \u25D9\u008Cª\u008A;

		// Token: 0x04005B1C RID: 23324
		internal float[] ᜂ;
	}
}
