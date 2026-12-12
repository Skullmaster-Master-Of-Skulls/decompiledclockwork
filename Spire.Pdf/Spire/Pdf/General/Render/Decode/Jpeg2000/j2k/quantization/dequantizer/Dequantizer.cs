using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.decoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image.invcomptransf;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization.dequantizer
{
	// Token: 0x02000E22 RID: 3618
	public abstract class Dequantizer : MultiResImgDataAdapter, CBlkWTDataSrcDec
	{
		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06006B7B RID: 27515 RVA: 0x0056FEC8 File Offset: 0x0056EEC8
		public virtual int CbULX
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
				return this.src.CbULX;
			}
		}

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06006B7C RID: 27516 RVA: 0x0056FF10 File Offset: 0x0056EF10
		public virtual int CbULY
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
				return this.src.CbULY;
			}
		}

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06006B7D RID: 27517 RVA: 0x0056FF58 File Offset: 0x0056EF58
		public static string[][] ParameterInfo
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
				return Dequantizer.ᜀ;
			}
		}

		// Token: 0x06006B7E RID: 27518 RVA: 0x0056FF98 File Offset: 0x0056EF98
		public Dequantizer(CBlkQuantDataSrcDec src, int[] utrb, DecoderSpecs decSpec)
			: base(src)
		{
			if (utrb.Length != src.NumComps)
			{
				throw new ArgumentException();
			}
			this.src = src;
			this.utrb = utrb;
			this.ᜁ = decSpec.cts;
			this.ᜂ = decSpec.wfs;
		}

		// Token: 0x06006B7F RID: 27519 RVA: 0x0056FFE8 File Offset: 0x0056EFE8
		public virtual int getNomRangeBits(int c)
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
			return this.rb[c];
		}

		// Token: 0x06006B80 RID: 27520 RVA: 0x0057002C File Offset: 0x0056F02C
		public override SubbandSyn getSynSubbandTree(int t, int c)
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
			return this.src.getSynSubbandTree(t, c);
		}

		// Token: 0x06006B81 RID: 27521 RVA: 0x00570074 File Offset: 0x0056F074
		public override void setTile(int x, int y)
		{
			int num = 12;
			switch (0)
			{
			default:
				for (;;)
				{
					this.src.setTile(x, y);
					this.tIdx = this.TileIdx;
					int num2 = 0;
					int num3 = 12;
					for (;;)
					{
						int num4;
						int num5;
						int num6;
						int num7;
						int num8;
						switch (num3)
						{
						case 0:
							num2 = 1;
							num3 = 10;
							continue;
						case 1:
							num2 = 2;
							num3 = 17;
							continue;
						case 2:
							if (num4 == 0)
							{
								num3 = 1;
								continue;
							}
							goto IL_026C;
						case 3:
							if (this.src.NumComps <= 3)
							{
								num3 = 6;
								continue;
							}
							num3 = 11;
							continue;
						case 4:
							num4 += (this.ᜂ.isReversible(this.tIdx, num5) ? 1 : 0);
							num5++;
							num3 = 16;
							continue;
						case 5:
							goto IL_0290;
						case 6:
							num3 = 18;
							continue;
						case 7:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0154;
							default:
								goto IL_02D9;
							}
							break;
						case 8:
							num3 = 15;
							continue;
						case 9:
							num3 = 7;
							continue;
						case 10:
							goto IL_0290;
						case 11:
							num6 = 3;
							goto IL_0120;
						case 12:
							if ((int)this.ᜁ.getTileDef(this.tIdx) == 0)
							{
								num3 = 14;
								continue;
							}
							num3 = 3;
							continue;
						case 13:
							if (num5 >= num7)
							{
								num3 = 8;
								continue;
							}
							num3 = 4;
							continue;
						case 14:
							goto IL_0154;
						case 15:
							if (num4 == 3)
							{
								num3 = 0;
								continue;
							}
							num3 = 2;
							continue;
						case 16:
							goto IL_0194;
						case 17:
							goto IL_0290;
						case 18:
							num6 = this.src.NumComps;
							goto IL_0120;
						case 19:
							goto IL_0194;
						case 20:
							switch (num8)
							{
							case 0:
								goto IL_01B8;
							case 1:
								goto IL_01D9;
							case 2:
								goto IL_0234;
							default:
								num3 = 9;
								continue;
							}
							break;
						}
						break;
						IL_0120:
						num7 = num6;
						num4 = 0;
						num5 = 0;
						if (true)
						{
						}
						num3 = 19;
						continue;
						IL_0154:
						num2 = 0;
						num3 = 5;
						continue;
						IL_0194:
						num3 = 13;
						continue;
						IL_0290:
						num8 = num2;
						num3 = 20;
					}
				}
				IL_01B8:
				this.rb = this.utrb;
				return;
				IL_01D9:
				this.rb = InvCompTransf.calcMixedBitDepths(this.utrb, 1, null);
				return;
				IL_0234:
				this.rb = InvCompTransf.calcMixedBitDepths(this.utrb, 2, null);
				return;
				IL_026C:
				throw new ArgumentException(PdfNamedAction.b("\udd89\ued8b\uf88d\uf58fﺑ\uf193\ue295뢗\uee99\uee9bﾝ캟톡슣즥\udaa7잩춫\udaad\ud9af\uddb1\udab3隵\ud9b7풹\ud8bb麽ꎿ귁꧃뛅Ꟈ\ua4c9꧋ꃍ\ua4cf\uf2d1ꃓꓕ맗듙꿛룝迟郡解蟥鳧菩菫胭탯鳱鯳苵\ud8f7駹鏻雽旿瀁愃栅簇⨉攋怍』昑紓稕紗", num) + this.tIdx);
				IL_02D9:
				if (false)
				{
				}
				throw new ArgumentException(PdfNamedAction.b("쒉\ue38b\ue08d낏\ud891쒓펕\udf97몙꺛꺝邟銡蒣횥즧\ud8a9\ud8ab躭羚銱ힳ\ud9b5햷쪹펻킽ꖿ곁냃\ue6c5볇룉귋ꃍꏏ듑믓ꓕ뗗믙\ua8db럝迟賡쓣胥蟧飩쳫髭駯黱釳쳵\ud8f7", num) + this.tIdx);
			}
		}

		// Token: 0x06006B82 RID: 27522 RVA: 0x00570384 File Offset: 0x0056F384
		public override void nextTile()
		{
			int num = 3;
			for (;;)
			{
				for (;;)
				{
					this.src.nextTile();
					this.tIdx = this.TileIdx;
					int num2 = (int)this.ᜁ.getTileDef(this.tIdx);
					int num3 = num2;
					int num4 = 2;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							goto IL_00AF;
						case 1:
							num4 = 0;
							continue;
						case 2:
							if (true)
							{
							}
							switch (num3)
							{
							case 0:
								goto IL_0097;
							case 1:
								goto IL_0083;
							case 2:
								goto IL_00B1;
							default:
								num4 = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				IL_00B1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00C7;
				}
			}
			IL_0083:
			this.rb = InvCompTransf.calcMixedBitDepths(this.utrb, 1, null);
			return;
			IL_0097:
			this.rb = this.utrb;
			return;
			IL_00AF:
			throw new ArgumentException(PdfNamedAction.b("쾀\uec82\ueb84Ꞇ쎈\udb8a좌좎놐ꆒꖔꞖꦘ뮚\ued9cﺞ펠힢薤\ueea6覨좪슬슮솰\udcb2\udbb4튶ힸ쾺鶼쮾돀ꋂꯄ듆꿈\ua4ca뿌ꋎ냐\ua7d2볔룖럘ﯚ믜냞鏠쏢釤軦藨軪ퟬ쿮", num) + this.tIdx);
			IL_00C7:
			if (false)
			{
			}
			this.rb = InvCompTransf.calcMixedBitDepths(this.utrb, 2, null);
		}

		// Token: 0x06006B83 RID: 27523
		public abstract DataBlk getCodeBlock(int param1, int param2, int param3, SubbandSyn param4, DataBlk param5);

		// Token: 0x06006B84 RID: 27524
		public abstract int getFixedPoint(int param1);

		// Token: 0x06006B85 RID: 27525
		public abstract DataBlk getInternCodeBlock(int param1, int param2, int param3, SubbandSyn param4, DataBlk param5);

		// Token: 0x06006B86 RID: 27526 RVA: 0x00570498 File Offset: 0x0056F498
		// Note: this type is marked as 'beforefieldinit'.
		static Dequantizer()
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
		}

		// Token: 0x0400557F RID: 21887
		private int \u25D9\u00A9\u00A2\u00AF;

		// Token: 0x04005580 RID: 21888
		private bool[] \u25D8\u0089\u00A6\u008F;

		// Token: 0x04005581 RID: 21889
		public const char OPT_PREFIX = 'Q';

		// Token: 0x04005582 RID: 21890
		private float[] \u2609\u0087\u008A\u00AF;

		// Token: 0x04005583 RID: 21891
		private static readonly string[][] ᜀ;

		// Token: 0x04005584 RID: 21892
		protected internal CBlkQuantDataSrcDec src;

		// Token: 0x04005585 RID: 21893
		protected internal int[] rb;

		// Token: 0x04005586 RID: 21894
		protected internal int[] utrb;

		// Token: 0x04005587 RID: 21895
		private int[] \u2593ª\u0088\u0092;

		// Token: 0x04005588 RID: 21896
		private CompTransfSpec ᜁ;

		// Token: 0x04005589 RID: 21897
		private SynWTFilterSpec ᜂ;
	}
}
