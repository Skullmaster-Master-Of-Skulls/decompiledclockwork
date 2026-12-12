using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis
{
	// Token: 0x02000D18 RID: 3352
	public class SubbandAn : Subband
	{
		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06006576 RID: 25974 RVA: 0x0050BFF4 File Offset: 0x0050AFF4
		public override Subband Parent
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
				return this.parentband;
			}
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06006577 RID: 25975 RVA: 0x0050C038 File Offset: 0x0050B038
		public override Subband LL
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
				return this.subb_LL;
			}
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06006578 RID: 25976 RVA: 0x0050C07C File Offset: 0x0050B07C
		public override Subband HL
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
				return this.subb_HL;
			}
		}

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06006579 RID: 25977 RVA: 0x0050C0C0 File Offset: 0x0050B0C0
		public override Subband LH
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
				return this.subb_LH;
			}
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x0600657A RID: 25978 RVA: 0x0050C104 File Offset: 0x0050B104
		public override Subband HH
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
				return this.subb_HH;
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x0600657B RID: 25979 RVA: 0x0050C148 File Offset: 0x0050B148
		public override WaveletFilter HorWFilter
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
				return this.hFilter;
			}
		}

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x0600657C RID: 25980 RVA: 0x0050C18C File Offset: 0x0050B18C
		public override WaveletFilter VerWFilter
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
				return this.hFilter;
			}
		}

		// Token: 0x0600657D RID: 25981 RVA: 0x0050C1D0 File Offset: 0x0050B1D0
		public SubbandAn()
		{
		}

		// Token: 0x0600657E RID: 25982 RVA: 0x0050C1EE File Offset: 0x0050B1EE
		public SubbandAn(int w, int h, int ulcx, int ulcy, int lvls, WaveletFilter[] hfilters, WaveletFilter[] vfilters)
			: base(w, h, ulcx, ulcy, lvls, hfilters, vfilters)
		{
			this.ᜀ();
		}

		// Token: 0x0600657F RID: 25983 RVA: 0x0050C214 File Offset: 0x0050B214
		protected internal override Subband split(WaveletFilter hfilter, WaveletFilter vfilter)
		{
			if (!this.isNode)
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
					this.isNode = true;
					this.hFilter = (AnWTFilter)hfilter;
					this.vFilter = (AnWTFilter)vfilter;
					this.subb_LL = new SubbandAn();
					this.subb_LH = new SubbandAn();
					this.subb_HL = new SubbandAn();
					this.subb_HH = new SubbandAn();
					this.subb_LL.parentband = this;
					this.subb_HL.parentband = this;
					this.subb_LH.parentband = this;
					this.subb_HH.parentband = this;
					this.initChilds();
					return this.subb_LL;
				}
			}
			throw new ArgumentException();
		}

		// Token: 0x06006580 RID: 25984 RVA: 0x0050C2E8 File Offset: 0x0050B2E8
		private void ᜀ(float[][] A_0)
		{
			int num = 4;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.subb_LL.l2Norm < 0f)
					{
						num2 = 4;
						continue;
					}
					num2 = 7;
					continue;
				case 1:
					if (this.isNode)
					{
						num2 = 8;
						continue;
					}
					goto IL_0183;
				case 3:
					goto IL_00AF;
				case 4:
					goto IL_0116;
				case 5:
					num2 = 1;
					continue;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DB;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						if (this.subb_HH.l2Norm < 0f)
						{
							num2 = 3;
							continue;
						}
						goto IL_011B;
					}
					break;
				case 7:
					if (this.subb_HL.l2Norm < 0f)
					{
						num2 = 11;
						continue;
					}
					num2 = 10;
					continue;
				case 8:
					num2 = 0;
					continue;
				case 9:
					goto IL_00E6;
				case 10:
					if (this.subb_LH.l2Norm < 0f)
					{
						goto IL_00DB;
					}
					num2 = 6;
					continue;
				case 11:
					goto IL_0268;
				}
				if (this.l2Norm < 0f)
				{
					num2 = 5;
					continue;
				}
				goto IL_026D;
				IL_00DB:
				num2 = 9;
			}
			IL_00AF:
			this.subb_HH.ᜀ(A_0);
			A_0[0] = this.hFilter.getHPSynWaveForm(A_0[0], null);
			A_0[1] = this.vFilter.getHPSynWaveForm(A_0[1], null);
			return;
			IL_00E6:
			this.subb_LH.ᜀ(A_0);
			A_0[0] = this.hFilter.getLPSynWaveForm(A_0[0], null);
			A_0[1] = this.vFilter.getHPSynWaveForm(A_0[1], null);
			return;
			IL_0116:
			this.subb_LL.ᜀ(A_0);
			A_0[0] = this.hFilter.getLPSynWaveForm(A_0[0], null);
			A_0[1] = this.vFilter.getLPSynWaveForm(A_0[1], null);
			return;
			IL_011B:
			throw new ApplicationException(PdfNamedAction.b("\udb81\ueb83\uf385ꢇ\ue289\ued8b\uf88d\uf58f늑\uf293秊\ued97\uf499\uf89b뺝솟芡욣펥쾧誩얫삭邯\uf8b1ﺳ蒵袷誹費龽", num));
			IL_0183:
			A_0[0] = new float[1];
			A_0[0][0] = 1f;
			A_0[1] = new float[1];
			A_0[1][0] = 1f;
			return;
			IL_0268:
			this.subb_HL.ᜀ(A_0);
			A_0[0] = this.hFilter.getHPSynWaveForm(A_0[0], null);
			A_0[1] = this.vFilter.getLPSynWaveForm(A_0[1], null);
			return;
			IL_026D:
			throw new ApplicationException(PdfNamedAction.b("\udb81\ueb83\uf385ꢇ\ue289\ued8b\uf88d\uf58f늑\uf293秊\ued97\uf499\uf89b뺝솟芡욣펥쾧誩얫삭邯\uf8b1ﺳ蒵袷誹費龽", num));
		}

		// Token: 0x06006581 RID: 25985 RVA: 0x0050C578 File Offset: 0x0050B578
		private void ᜀ(float A_0)
		{
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					if (this.subb_LL.l2Norm < 0f)
					{
						num2 = 7;
						continue;
					}
					num2 = 3;
					continue;
				case 2:
					num2 = 1;
					continue;
				case 3:
					if (this.subb_HL.l2Norm < 0f)
					{
						num2 = 9;
						continue;
					}
					num2 = 11;
					continue;
				case 4:
					if (true)
					{
					}
					if (this.subb_HH.l2Norm < 0f)
					{
						num2 = 5;
						continue;
					}
					goto IL_0196;
				case 5:
					this.subb_HH.ᜀ(A_0);
					num2 = 10;
					continue;
				case 6:
					num2 = 8;
					continue;
				case 7:
					goto IL_00ED;
				case 8:
					if (this.isNode)
					{
						num2 = 2;
						continue;
					}
					goto IL_00B0;
				case 9:
					goto IL_0194;
				case 10:
					if (this.subb_HH.l2Norm >= 0f)
					{
						num2 = 13;
						continue;
					}
					return;
				case 11:
					if (this.subb_LH.l2Norm < 0f)
					{
						num2 = 12;
						continue;
					}
					num2 = 4;
					continue;
				case 12:
					goto IL_0167;
				case 13:
					goto IL_0126;
				}
				if (this.l2Norm >= 0f)
				{
					goto IL_012B;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0196;
				default:
					if (false)
					{
					}
					num2 = 6;
					break;
				}
			}
			IL_00B0:
			this.l2Norm = A_0;
			return;
			IL_00ED:
			this.subb_LL.ᜀ(A_0);
			return;
			IL_0126:
			this.l2Norm = 0f;
			return;
			IL_012B:
			throw new ApplicationException(PdfNamedAction.b("❽\uef7f\uf781ꒃ\uee85\ue987ﲉ\ue98b꺍\uf68f\ufd91\ue193\uf895ﲗ몙ﶛ뺝슟힡쎣蚥솧쒩貫\ue4ad絛肱蒳蚵袷鮹", num));
			IL_0167:
			this.subb_LH.ᜀ(A_0);
			return;
			IL_0194:
			this.subb_HL.ᜀ(A_0);
			return;
			IL_0196:
			throw new ApplicationException(PdfNamedAction.b("❽\uef7f\uf781ꒃ\uee85\ue987ﲉ\ue98b꺍\uf68f\ufd91\ue193\uf895ﲗ몙ﶛ뺝슟힡쎣蚥솧쒩貫\ue4ad絛肱蒳蚵袷鮹", num));
		}

		// Token: 0x06006582 RID: 25986 RVA: 0x0050C798 File Offset: 0x0050B798
		private void ᜀ()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					float[][] array = new float[2][];
					int num = 11;
					for (;;)
					{
						if (true)
						{
						}
						switch (num)
						{
						case 0:
						{
							if (this.l2Norm >= 0f)
							{
								num = 3;
								continue;
							}
							this.ᜀ(array);
							double num2 = 0.0;
							int num3 = array[0].Length - 1;
							num = 2;
							continue;
						}
						case 1:
						{
							int num3;
							if (num3 < 0)
							{
								num = 4;
								continue;
							}
							double num2;
							num2 += (double)(array[0][num3] * array[0][num3]);
							num3--;
							num = 5;
							continue;
						}
						case 2:
							goto IL_0190;
						case 3:
							return;
						case 4:
						{
							double num2;
							float num4 = (float)Math.Sqrt(num2);
							num2 = 0.0;
							int num3 = array[1].Length - 1;
							num = 6;
							continue;
						}
						case 5:
							goto IL_0190;
						case 6:
							goto IL_0061;
						case 7:
							goto IL_0061;
						case 8:
						{
							double num2;
							float num4;
							num4 *= (float)Math.Sqrt(num2);
							array[0] = null;
							array[1] = null;
							this.ᜀ(num4);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_008F;
							default:
								if (false)
								{
								}
								num = 9;
								continue;
							}
							break;
						}
						case 9:
							goto IL_00C1;
						case 10:
						{
							int num3;
							if (num3 < 0)
							{
								num = 8;
								continue;
							}
							double num2;
							num2 += (double)(array[1][num3] * array[1][num3]);
							num3--;
							goto IL_008F;
						}
						case 11:
							goto IL_00C1;
						}
						break;
						IL_0061:
						num = 10;
						continue;
						IL_008F:
						num = 7;
						continue;
						IL_00C1:
						num = 0;
						continue;
						IL_0190:
						num = 1;
					}
				}
				return;
			}
		}

		// Token: 0x04004B7B RID: 19323
		public SubbandAn parentband;

		// Token: 0x04004B7C RID: 19324
		private int[] \u2609\u00A5\u00B0\u008C;

		// Token: 0x04004B7D RID: 19325
		public SubbandAn subb_LL;

		// Token: 0x04004B7E RID: 19326
		private long \u2460\u00A3\u0080\u0088;

		// Token: 0x04004B7F RID: 19327
		private bool \u2460\u00A2\u009A\u009D;

		// Token: 0x04004B80 RID: 19328
		public SubbandAn subb_HL;

		// Token: 0x04004B81 RID: 19329
		private long[] \u25D9\u0090\u008D\u0095;

		// Token: 0x04004B82 RID: 19330
		public SubbandAn subb_LH;

		// Token: 0x04004B83 RID: 19331
		public SubbandAn subb_HH;

		// Token: 0x04004B84 RID: 19332
		public AnWTFilter hFilter;

		// Token: 0x04004B85 RID: 19333
		public AnWTFilter vFilter;

		// Token: 0x04004B86 RID: 19334
		public float l2Norm = -1f;

		// Token: 0x04004B87 RID: 19335
		public float stepWMSE;
	}
}
