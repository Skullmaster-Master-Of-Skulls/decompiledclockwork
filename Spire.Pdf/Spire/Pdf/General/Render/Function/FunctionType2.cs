using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Function
{
	// Token: 0x020003C5 RID: 965
	public class FunctionType2 : PDFFunction
	{
		// Token: 0x06001655 RID: 5717 RVA: 0x00111CE4 File Offset: 0x00110CE4
		public FunctionType2()
			: base(2)
		{
			float[] array = new float[1];
			this.ᜀ = array;
			this.ᜁ = new float[] { 1f };
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x00111D1C File Offset: 0x00110D1C
		internal override void Parse(spr\u23E2 obj)
		{
			int num = 18;
			switch (0)
			{
			default:
				for (;;)
				{
					spr\u23E2 spr_u23E = spr\u1AFE.ᜁ(obj, PdfNamedAction.b("\ude8f", num));
					int num2 = 21;
					for (;;)
					{
						spr\u2077 spr_u;
						float[] array;
						spr\u23E2 spr_u23E3;
						spr\u2077 spr_u2;
						int num3;
						spr\u2077 spr_u3;
						float[] array2;
						int num4;
						spr\u2077 spr_u4;
						switch (num2)
						{
						case 0:
						{
							spr\u23E2 spr_u23E2;
							spr_u = spr_u23E2 as spr\u2077;
							goto IL_0274;
						}
						case 1:
							num2 = 0;
							continue;
						case 2:
							goto IL_00B3;
						case 3:
							this.C1 = array;
							num2 = 4;
							continue;
						case 4:
							return;
						case 5:
							spr_u2 = spr_u23E3 as spr\u2077;
							goto IL_0237;
						case 6:
							goto IL_01E5;
						case 7:
							if (num3 >= spr_u3.ᜈ())
							{
								num2 = 15;
								continue;
							}
							array2[num3] = (spr_u3.ᜂ(num3) as spr\u22BC).ᜂ();
							num3++;
							num2 = 6;
							continue;
						case 8:
						{
							spr\u23E2 spr_u23E2;
							if (!(spr_u23E2 is spr\u1736))
							{
								num2 = 1;
								continue;
							}
							num2 = 19;
							continue;
						}
						case 9:
							if (num4 >= spr_u4.ᜈ())
							{
								num2 = 3;
								continue;
							}
							array[num4] = (spr_u4.ᜂ(num4) as spr\u22BC).ᜂ();
							num4++;
							if (true)
							{
							}
							num2 = 11;
							continue;
						case 10:
							num2 = 5;
							continue;
						case 11:
							goto IL_01BD;
						case 12:
							spr_u2 = (spr_u23E3 as spr\u1736).ᜅ() as spr\u2077;
							goto IL_0237;
						case 13:
							goto IL_01E5;
						case 14:
							if (!(spr_u23E3 is spr\u1736))
							{
								num2 = 10;
								continue;
							}
							num2 = 12;
							continue;
						case 15:
							this.C0 = array2;
							num2 = 22;
							continue;
						case 16:
							goto IL_01BD;
						case 17:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_024A;
							default:
								if (false)
								{
								}
								num2 = 14;
								continue;
							}
							break;
						case 18:
							if (spr_u23E3 != null)
							{
								num2 = 17;
								continue;
							}
							return;
						case 19:
						{
							spr\u23E2 spr_u23E2;
							spr_u = (spr_u23E2 as spr\u1736).ᜅ() as spr\u2077;
							goto IL_0274;
						}
						case 20:
							num2 = 8;
							continue;
						case 21:
						{
							if (spr_u23E == null)
							{
								num2 = 2;
								continue;
							}
							this.N = (spr_u23E as spr\u22BC).ᜂ();
							spr\u23E2 spr_u23E2 = spr\u1AFE.ᜁ(obj, PdfNamedAction.b("펏ꊑ", num));
							num2 = 23;
							continue;
						}
						case 22:
							goto IL_00D0;
						case 23:
						{
							spr\u23E2 spr_u23E2;
							if (spr_u23E2 != null)
							{
								num2 = 20;
								continue;
							}
							goto IL_00D0;
						}
						}
						break;
						IL_00D0:
						spr_u23E3 = spr\u1AFE.ᜁ(obj, PdfNamedAction.b("펏ꎑ", num));
						num2 = 18;
						continue;
						IL_01BD:
						num2 = 9;
						continue;
						IL_01E5:
						num2 = 7;
						continue;
						IL_024A:
						num2 = 16;
						continue;
						IL_0237:
						spr_u4 = spr_u2;
						array = new float[spr_u4.ᜈ()];
						num4 = 0;
						goto IL_024A;
						IL_0274:
						spr_u3 = spr_u;
						array2 = new float[spr_u3.ᜈ()];
						num3 = 0;
						num2 = 13;
					}
				}
				IL_00B3:
				throw new Exception(PdfNamedAction.b("햏\uea91\ue493秊\uf697ﾙ\uf29b\uea9d肟킡솣\ud7a5\udda7쎩\udeab쮭풯銱튳\ud9b5쪷骹\udabb쮽꺿ꇁ냃꿅Ꟈ\ua4c9\ueccb뫍ꧏꋑ뇓\uf6d5\uead7ﯙ", num));
			}
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x00112084 File Offset: 0x00111084
		protected internal override void DoFunction(float[] inputs, int inputOffset, float[] outputs, int outputOffset)
		{
			for (;;)
			{
				IL_0018:
				float num = inputs[inputOffset];
				int num2 = 0;
				for (;;)
				{
					int num3 = 2;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (num2 >= base.NumOutputs)
							{
								num3 = 1;
								continue;
							}
							outputs[num2 + outputOffset] = this.GetC0(num2) + (float)(Math.Pow((double)num, (double)this.N) * (double)(this.GetC1(num2) - this.GetC0(num2)));
							num2++;
							num3 = 3;
							continue;
						case 1:
							goto IL_0053;
						case 2:
							if (true)
							{
							}
							goto IL_003A;
						case 3:
							goto IL_003A;
						}
						goto IL_0018;
						IL_003A:
						num3 = 0;
					}
					IL_0053:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0069;
					}
				}
			}
			IL_0069:
			if (false)
			{
			}
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06001658 RID: 5720 RVA: 0x00112144 File Offset: 0x00111144
		// (set) Token: 0x06001659 RID: 5721 RVA: 0x00112188 File Offset: 0x00111188
		public float N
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
				return this.ᜂ;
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
				this.ᜂ = value;
			}
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x001121CC File Offset: 0x001111CC
		public float GetC0(int index)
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
			return this.ᜀ[index];
		}

		// Token: 0x17000763 RID: 1891
		// (set) Token: 0x0600165B RID: 5723 RVA: 0x00112210 File Offset: 0x00111210
		protected internal float[] C0
		{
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

		// Token: 0x0600165C RID: 5724 RVA: 0x00112254 File Offset: 0x00111254
		public float GetC1(int index)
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
			return this.ᜁ[index];
		}

		// Token: 0x17000764 RID: 1892
		// (set) Token: 0x0600165D RID: 5725 RVA: 0x00112298 File Offset: 0x00111298
		protected internal float[] C1
		{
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
				this.ᜁ = value;
			}
		}

		// Token: 0x0400155A RID: 5466
		private bool \u25D8\u0089\u0080\u0081;

		// Token: 0x0400155B RID: 5467
		private new float[] ᜀ;

		// Token: 0x0400155C RID: 5468
		private float[] \u25D9\u008C\u00A4\u00A3;

		// Token: 0x0400155D RID: 5469
		private float[] ᜁ;

		// Token: 0x0400155E RID: 5470
		private float ᜂ;
	}
}
