using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image
{
	// Token: 0x0200013C RID: 316
	public class ImgDataJoiner : BlkImgDataSrc
	{
		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000A14 RID: 2580 RVA: 0x000B5644 File Offset: 0x000B4644
		public virtual int TileWidth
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

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x000B5688 File Offset: 0x000B4688
		public virtual int TileHeight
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

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000A16 RID: 2582 RVA: 0x000B56CC File Offset: 0x000B46CC
		public virtual int NomTileWidth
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
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000A17 RID: 2583 RVA: 0x000B5710 File Offset: 0x000B4710
		public virtual int NomTileHeight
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
				return this.ᜁ;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000A18 RID: 2584 RVA: 0x000B5754 File Offset: 0x000B4754
		public virtual int ImgWidth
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

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000A19 RID: 2585 RVA: 0x000B5798 File Offset: 0x000B4798
		public virtual int ImgHeight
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

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000A1A RID: 2586 RVA: 0x000B57DC File Offset: 0x000B47DC
		public virtual int NumComps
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
				return this.ᜂ;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x000B5820 File Offset: 0x000B4820
		public virtual int TileIdx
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
				return 0;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000A1C RID: 2588 RVA: 0x000B585C File Offset: 0x000B485C
		public virtual int TilePartULX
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
				return 0;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x000B5898 File Offset: 0x000B4898
		public virtual int TilePartULY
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
				return 0;
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x06000A1E RID: 2590 RVA: 0x000B58D4 File Offset: 0x000B48D4
		public virtual int ImgULX
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return 0;
			}
		}

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x000B5910 File Offset: 0x000B4910
		public virtual int ImgULY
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
				return 0;
			}
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x000B594C File Offset: 0x000B494C
		public ImgDataJoiner(BlkImgDataSrc[] imD, int[] cIdx)
		{
			int num = 16;
			base..ctor();
			this.ᜃ = imD;
			this.ᜄ = cIdx;
			if (this.ᜃ.Length != this.ᜄ.Length)
			{
				throw new ArgumentException(PdfNamedAction.b("\ue78dﶏ횑뒓\uf795\uf697ﺙ벛ﶝ\ue99f욡\udca3蚥얧\udfa9\udfab\udaad邯\udab1햳삵\uddb7骹좻횽ꖿ\ue2c1럃Ʂꗇ꿉\ueccbꋍ뗏병돓ꋕ냗", num));
			}
			this.ᜂ = imD.Length;
			this.ᜅ = new int[this.ᜂ];
			this.ᜆ = new int[this.ᜂ];
			int i = 0;
			while (i < this.ᜂ)
			{
				if (imD[i].getNumTiles() == 1 && imD[i].getCompULX(cIdx[i]) == 0)
				{
					if (imD[i].getCompULY(cIdx[i]) == 0)
					{
						i++;
						continue;
					}
				}
				throw new ArgumentException(PdfNamedAction.b("쾍ﲏﺑ뒓ﾕ\uf697\uea99\ue99b\uea9d肟송쮣쮥\ud8a7얩슫쮭\udeaf욱잳隵햷쾹쾻쪽\uecbf\ue2c1\uaac3꧅볇\ueac9맋뷍뗏\uf2d1ꃓ뿕듗뿙꿛ﻝ臟賡胣웥藧鿩鿫髭탯髱闳胵鷷\udaf9裻雽旿∁欃琅愇洉攋怍』猑怓㘕気爙礛㸝䌟䌡䨣倥䤧天ఫ䄭䈯嬱匳張嘷", num));
			}
			int num2 = 0;
			int num3 = 0;
			for (i = 0; i < this.ᜂ; i++)
			{
				if (imD[i].getCompImgWidth(cIdx[i]) > num2)
				{
					num2 = imD[i].getCompImgWidth(cIdx[i]);
				}
				if (imD[i].getCompImgHeight(cIdx[i]) > num3)
				{
					num3 = imD[i].getCompImgHeight(cIdx[i]);
				}
			}
			this.ᜀ = num2;
			this.ᜁ = num3;
			i = 0;
			while (i < this.ᜂ)
			{
				this.ᜅ[i] = (num2 + imD[i].getCompImgWidth(cIdx[i]) - 1) / imD[i].getCompImgWidth(cIdx[i]);
				this.ᜆ[i] = (num3 + imD[i].getCompImgHeight(cIdx[i]) - 1) / imD[i].getCompImgHeight(cIdx[i]);
				if ((num2 + this.ᜅ[i] - 1) / this.ᜅ[i] == imD[i].getCompImgWidth(cIdx[i]))
				{
					if ((num3 + this.ᜆ[i] - 1) / this.ᜆ[i] == imD[i].getCompImgHeight(cIdx[i]))
					{
						i++;
						continue;
					}
				}
				throw new ApplicationException(PdfNamedAction.b("춍\uf18fﲑ뒓\uf895\uf797\uee99벛ﶝ쾟쾡풣펥\udca7쾩貫춭\udfaf\udfb1쒳\ud9b5횷\udfb9튻쪽\ue0bf뇁뇃꓅믇ꯉꇋ뻍볏믑뫓뇕\uf8d7볙뷛뷝铟跡難闥틧쫩鿫髭苯鏱髳釵鷷\udaf9迻诽拿焁攃欅砇昉攋怍眏㰑", num));
			}
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x000B5B70 File Offset: 0x000B4B70
		public virtual int getCompSubsX(int c)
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
			return this.ᜅ[c];
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x000B5BB4 File Offset: 0x000B4BB4
		public virtual int getCompSubsY(int c)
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
			return this.ᜆ[c];
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x000B5BF8 File Offset: 0x000B4BF8
		public virtual int getTileCompWidth(int t, int c)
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
			return this.ᜃ[c].getTileCompWidth(t, this.ᜄ[c]);
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x000B5C4C File Offset: 0x000B4C4C
		public virtual int getTileCompHeight(int t, int c)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return this.ᜃ[c].getTileCompHeight(t, this.ᜄ[c]);
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x000B5CA0 File Offset: 0x000B4CA0
		public virtual int getCompImgWidth(int c)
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
			return this.ᜃ[c].getCompImgWidth(this.ᜄ[c]);
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x000B5CF0 File Offset: 0x000B4CF0
		public virtual int getCompImgHeight(int n)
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
			return this.ᜃ[n].getCompImgHeight(this.ᜄ[n]);
		}

		// Token: 0x06000A27 RID: 2599 RVA: 0x000B5D40 File Offset: 0x000B4D40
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
			return this.ᜃ[c].getNomRangeBits(this.ᜄ[c]);
		}

		// Token: 0x06000A28 RID: 2600 RVA: 0x000B5D90 File Offset: 0x000B4D90
		public virtual int getFixedPoint(int c)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return this.ᜃ[c].getFixedPoint(this.ᜄ[c]);
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x000B5DE0 File Offset: 0x000B4DE0
		public virtual DataBlk getInternCompData(DataBlk blk, int c)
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
			return this.ᜃ[c].getInternCompData(blk, this.ᜄ[c]);
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x000B5E34 File Offset: 0x000B4E34
		public virtual DataBlk getCompData(DataBlk blk, int c)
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
			return this.ᜃ[c].getCompData(blk, this.ᜄ[c]);
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x000B5E88 File Offset: 0x000B4E88
		public virtual void setTile(int x, int y)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					break;
				case 1:
					goto IL_004E;
				case 2:
					goto IL_0033;
				case 3:
					if (y != 0)
					{
						num = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0033;
					default:
						goto IL_0066;
					}
					break;
				}
				if (x == 0)
				{
					num = 2;
					continue;
				}
				break;
				IL_0033:
				num = 3;
			}
			IL_0035:
			throw new ArgumentException();
			IL_004E:
			goto IL_0035;
			IL_0066:
			if (false)
			{
			}
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x000B5F0C File Offset: 0x000B4F0C
		public virtual void nextTile()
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
			throw new NoNextElementException();
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x000B5F4C File Offset: 0x000B4F4C
		public virtual Coord getTile(Coord co)
		{
			while (co != null)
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
					co.x = 0;
					co.y = 0;
					return co;
				}
			}
			if (true)
			{
			}
			return new Coord(0, 0);
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x000B5FA4 File Offset: 0x000B4FA4
		public virtual int getCompULX(int c)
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
			return 0;
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x000B5FE0 File Offset: 0x000B4FE0
		public virtual int getCompULY(int c)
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
			return 0;
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x000B601C File Offset: 0x000B501C
		public virtual Coord getNumTiles(Coord co)
		{
			while (co != null)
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
					if (true)
					{
					}
					co.x = 1;
					co.y = 1;
					return co;
				}
			}
			return new Coord(1, 1);
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x000B6074 File Offset: 0x000B5074
		public virtual int getNumTiles()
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

		// Token: 0x06000A32 RID: 2610 RVA: 0x000B60B0 File Offset: 0x000B50B0
		public override string ToString()
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					if (true)
					{
					}
					text = string.Concat(new object[]
					{
						PdfNamedAction.b("㝽\ued7f\ue581삃\ue785ﲇ\ueb89욋\ue18d憐ﲑ\uf193\ue495ꊗ몙쮛\ue69d\ue89f芡馣蚥", num),
						this.ᜀ,
						PdfNamedAction.b("ٽ", num),
						this.ᜁ
					});
					int num2 = 0;
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_0091;
						case 1:
							goto IL_0091;
						case 2:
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
								if (num2 >= this.ᜂ)
								{
									num3 = 3;
									continue;
								}
								object obj = text;
								text = string.Concat(new object[]
								{
									obj,
									PdfNamedAction.b("瑽굿ꊁ잃\ue985\ue587憎\ue38b\ue08d\uf58fﲑ\ue093뚕", num),
									num2,
									PdfNamedAction.b("幽", num),
									this.ᜃ[num2]
								});
								num2++;
								num3 = 1;
								continue;
							}
							}
							break;
						case 3:
							return text;
						}
						break;
						IL_0091:
						num3 = 2;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x04000960 RID: 2400
		private int ᜀ;

		// Token: 0x04000961 RID: 2401
		private int ᜁ;

		// Token: 0x04000962 RID: 2402
		private float \u25D8\u0088\u0084\u00B0;

		// Token: 0x04000963 RID: 2403
		private string[] \u25D8\u009B\u00A7\u008A;

		// Token: 0x04000964 RID: 2404
		private int ᜂ;

		// Token: 0x04000965 RID: 2405
		private BlkImgDataSrc[] ᜃ;

		// Token: 0x04000966 RID: 2406
		private int[] ᜄ;

		// Token: 0x04000967 RID: 2407
		private int[] ᜅ;

		// Token: 0x04000968 RID: 2408
		private int[] ᜆ;
	}
}
