using System;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis
{
	// Token: 0x02000E55 RID: 3669
	public class SubbandSyn : Subband
	{
		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x06006CE6 RID: 27878 RVA: 0x00586C68 File Offset: 0x00585C68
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
				return this.ᜀ;
			}
		}

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x06006CE7 RID: 27879 RVA: 0x00586CAC File Offset: 0x00585CAC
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
				return this.ᜁ;
			}
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06006CE8 RID: 27880 RVA: 0x00586CF0 File Offset: 0x00585CF0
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
				return this.ᜂ;
			}
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06006CE9 RID: 27881 RVA: 0x00586D34 File Offset: 0x00585D34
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
				return this.ᜃ;
			}
		}

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x06006CEA RID: 27882 RVA: 0x00586D78 File Offset: 0x00585D78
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
				return this.ᜄ;
			}
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x06006CEB RID: 27883 RVA: 0x00586DBC File Offset: 0x00585DBC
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

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06006CEC RID: 27884 RVA: 0x00586E00 File Offset: 0x00585E00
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

		// Token: 0x06006CED RID: 27885 RVA: 0x00586E44 File Offset: 0x00585E44
		public SubbandSyn()
		{
		}

		// Token: 0x06006CEE RID: 27886 RVA: 0x00586E57 File Offset: 0x00585E57
		public SubbandSyn(int w, int h, int ulcx, int ulcy, int lvls, WaveletFilter[] hfilters, WaveletFilter[] vfilters)
			: base(w, h, ulcx, ulcy, lvls, hfilters, vfilters)
		{
		}

		// Token: 0x06006CEF RID: 27887 RVA: 0x00586E6C File Offset: 0x00585E6C
		protected internal override Subband split(WaveletFilter hfilter, WaveletFilter vfilter)
		{
			while (!this.isNode)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.isNode = true;
				this.hFilter = (SynWTFilter)hfilter;
				this.vFilter = (SynWTFilter)vfilter;
				this.ᜁ = new SubbandSyn();
				this.ᜃ = new SubbandSyn();
				this.ᜂ = new SubbandSyn();
				this.ᜄ = new SubbandSyn();
				this.ᜁ.ᜀ = this;
				this.ᜂ.ᜀ = this;
				this.ᜃ.ᜀ = this;
				this.ᜄ.ᜀ = this;
				this.initChilds();
				return this.ᜁ;
			}
			throw new ArgumentException();
		}

		// Token: 0x0400578F RID: 22415
		private SubbandSyn ᜀ;

		// Token: 0x04005790 RID: 22416
		private SubbandSyn ᜁ;

		// Token: 0x04005791 RID: 22417
		private SubbandSyn ᜂ;

		// Token: 0x04005792 RID: 22418
		private SubbandSyn ᜃ;

		// Token: 0x04005793 RID: 22419
		private SubbandSyn ᜄ;

		// Token: 0x04005794 RID: 22420
		public SynWTFilter hFilter;

		// Token: 0x04005795 RID: 22421
		public SynWTFilter vFilter;

		// Token: 0x04005796 RID: 22422
		private long[] \u2609\u008B\u009C\u00A0;

		// Token: 0x04005797 RID: 22423
		public int magbits;
	}
}
