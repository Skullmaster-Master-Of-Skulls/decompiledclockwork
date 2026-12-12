using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.decoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.decoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization.dequantizer;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream.reader
{
	// Token: 0x0200002A RID: 42
	public abstract class BitstreamReaderAgent : CodedCBlkDataSrcDec
	{
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00052E04 File Offset: 0x00051E04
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
				return this.hd.CbULX;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00052E4C File Offset: 0x00051E4C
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
				return this.hd.CbULY;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00052E94 File Offset: 0x00051E94
		public virtual int NumComps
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
				return this.nc;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00052ED8 File Offset: 0x00051ED8
		public virtual int TileIdx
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
				return this.ctY * this.ntX + this.ctX;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00052F28 File Offset: 0x00051F28
		public static string[][] ParameterInfo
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
				return BitstreamReaderAgent.ᜀ;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00052F68 File Offset: 0x00051F68
		public virtual int ImgRes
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
				return this.targetRes;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00052FAC File Offset: 0x00051FAC
		public virtual float TargetRate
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
				return this.trate;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00052FF0 File Offset: 0x00051FF0
		public virtual float ActualRate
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
				this.arate = (float)this.anbytes * 8f / (float)this.hd.MaxCompImgWidth / (float)this.hd.MaxCompImgHeight;
				return this.arate;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600012B RID: 299 RVA: 0x00053060 File Offset: 0x00052060
		public virtual int TargetNbytes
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
				return this.tnbytes;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600012C RID: 300 RVA: 0x000530A4 File Offset: 0x000520A4
		public virtual int ActualNbytes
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
				return this.anbytes;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600012D RID: 301 RVA: 0x000530E8 File Offset: 0x000520E8
		public virtual int TilePartULX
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
				return this.hd.getTilingOrigin(null).x;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00053134 File Offset: 0x00052134
		public virtual int TilePartULY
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
				return this.hd.getTilingOrigin(null).y;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600012F RID: 303 RVA: 0x00053180 File Offset: 0x00052180
		public virtual int NomTileWidth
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
				return this.hd.NomTileWidth;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000130 RID: 304 RVA: 0x000531C8 File Offset: 0x000521C8
		public virtual int NomTileHeight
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
				return this.hd.NomTileHeight;
			}
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00053210 File Offset: 0x00052210
		protected internal BitstreamReaderAgent(HeaderDecoder hd, DecoderSpecs decSpec)
		{
			this.decSpec = decSpec;
			this.hd = hd;
			this.nc = hd.NumComps;
			this.offX = new int[this.nc];
			this.offY = new int[this.nc];
			this.culx = new int[this.nc];
			this.culy = new int[this.nc];
			this.imgW = hd.ImgWidth;
			this.imgH = hd.ImgHeight;
			this.ax = hd.ImgULX;
			this.ay = hd.ImgULY;
			Coord tilingOrigin = hd.getTilingOrigin(null);
			this.px = tilingOrigin.x;
			this.py = tilingOrigin.y;
			this.ntW = hd.NomTileWidth;
			this.ntH = hd.NomTileHeight;
			this.ntX = (this.ax + this.imgW - this.px + this.ntW - 1) / this.ntW;
			this.ntY = (this.ay + this.imgH - this.py + this.ntH - 1) / this.ntH;
			this.nt = this.ntX * this.ntY;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00053350 File Offset: 0x00052350
		public int getCompSubsX(int c)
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
			return this.hd.getCompSubsX(c);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00053398 File Offset: 0x00052398
		public virtual int getCompSubsY(int c)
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
			return this.hd.getCompSubsY(c);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x000533E0 File Offset: 0x000523E0
		public virtual int getTileWidth(int rl)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				int num3;
				int num5;
				for (;;)
				{
					int minInTile = this.decSpec.dls.getMinInTile(this.TileIdx);
					int num2 = 0;
					for (;;)
					{
						int num4;
						switch (num2)
						{
						case 0:
							if (rl > minInTile)
							{
								num2 = 7;
								continue;
							}
							num3 = minInTile - rl;
							num2 = 3;
							continue;
						case 1:
							num2 = 8;
							continue;
						case 2:
							num2 = 5;
							continue;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00EA;
							default:
								if (false)
								{
								}
								if (this.ctX != 0)
								{
									num2 = 1;
									continue;
								}
								num2 = 6;
								continue;
							}
							break;
						case 4:
							if (this.ctX >= this.ntX - 1)
							{
								num2 = 2;
								continue;
							}
							num2 = 9;
							continue;
						case 5:
							goto IL_0111;
						case 6:
							num4 = this.ax;
							goto IL_0198;
						case 7:
							goto IL_0075;
						case 8:
							num4 = this.px + this.ctX * this.ntW;
							goto IL_0198;
						case 9:
							goto IL_00EA;
						}
						break;
						IL_0198:
						num5 = num4;
						if (true)
						{
						}
						num2 = 4;
					}
				}
				IL_0075:
				throw new ArgumentException(string.Concat(new object[]
				{
					PdfNamedAction.b("킁\ue183\uf785ﶇ\uef89ﾋ揄\uf58f\uf691뒓\ue495ﶗ\ue999\uf39b\uf29d햟횡춣즥욧誩삫쮭욯ힱ\ud8b3隵톷즹鲻킽꾿뛁\ue4c3Ʂ뻇ꯉꗋꋍ뇏냑룓돕\uf8d7볙돛곝쳟싡藣鋥죧蛩觫迭華蛱\ud8f3훵韷铹駻\udefd揿洁椃瘅朇搉椋怍搏㈑紓砕㠗渙甛爝䔟ᠡУ", num),
					this.ctX,
					PdfNamedAction.b("嬨", num),
					this.ctY
				}));
				IL_00EA:
				int num6 = this.px + (this.ctX + 1) * this.ntW;
				goto IL_01D1;
				IL_0111:
				num6 = this.ax + this.imgW;
				IL_01D1:
				int num7 = num6;
				return (num7 + (1 << num3) - 1) / (1 << num3) - (num5 + (1 << num3) - 1) / (1 << num3);
			}
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x000535E4 File Offset: 0x000525E4
		public virtual int getTileHeight(int rl)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				int num4;
				int num5;
				for (;;)
				{
					int minInTile = this.decSpec.dls.getMinInTile(this.TileIdx);
					int num2 = 4;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							goto IL_0075;
						case 1:
							goto IL_00F2;
						case 2:
							num3 = this.py + this.ctY * this.ntH;
							goto IL_01A0;
						case 3:
							goto IL_0119;
						case 4:
							if (rl > minInTile)
							{
								num2 = 0;
								continue;
							}
							num4 = minInTile - rl;
							num2 = 7;
							continue;
						case 5:
							num2 = 2;
							continue;
						case 6:
							num2 = 3;
							continue;
						case 7:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00F2;
							default:
								if (false)
								{
								}
								if (this.ctY != 0)
								{
									num2 = 5;
									continue;
								}
								num2 = 8;
								continue;
							}
							break;
						case 8:
							num3 = this.ay;
							goto IL_01A0;
						case 9:
							if (this.ctY >= this.ntY - 1)
							{
								num2 = 6;
								continue;
							}
							num2 = 1;
							continue;
						}
						break;
						IL_01A0:
						num5 = num3;
						num2 = 9;
					}
				}
				IL_0075:
				throw new ArgumentException(string.Concat(new object[]
				{
					PdfNamedAction.b("횃\ue385驪ﾉ\ue98bﶍ\ue48f\uf791\uf093뚕\uea97ﾙ\uef9b\uf19d첟힡킣쾥잧쒩貫슭햯쒱톳\udab5颷펹쾻麽꺿귁냃\ue6c5꧇볉귋ꟍ볏돑뛓뫕뷗龎뫛뇝鋟컡쓣蟥鳧쫩胫语釯臱胳\udaf5\ud8f7闹鋻鯽\u20ff愁欃欅砇攉戋欍縏昑㐓缕瘗㨙栛眝䰟䜡ḣإ", num),
					this.ctX,
					PdfNamedAction.b("ﲃ", num),
					this.ctY
				}));
				IL_00F2:
				int num6 = this.py + (this.ctY + 1) * this.ntH;
				goto IL_01D1;
				IL_0119:
				num6 = this.ay + this.imgH;
				IL_01D1:
				int num7 = num6;
				return (num7 + (1 << num4) - 1) / (1 << num4) - (num5 + (1 << num4) - 1) / (1 << num4);
			}
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000537E8 File Offset: 0x000527E8
		public virtual int getImgWidth(int rl)
		{
			int num = 17;
			int min = this.decSpec.dls.Min;
			if (rl > min)
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0040;
					}
				}
				IL_0040:
				if (false)
				{
				}
				throw new ArgumentException(PdfNamedAction.b("\udd8e\uf490\ue292\ue094\uf296\uea98\uef9a\uf89cﮞ膠톢삤풦욨잪\ud8ac\udbae\ud8b0\udcb2\udbb4鞶햸\udeba쮼\udabe귀\ue3c2계듆\ue9c8ꗊꋌ믎\uf1d0닒ꏔ뛖냘럚볜뷞跠蛢엤臦蛨駪쇬쿮郰蟲헴鯶鳸髺軼课ⴀ⌂樄椆氈⬊礌明紐瘒㠔琖瘘瘚洜瀞传䘢䬤匦", num));
			}
			if (true)
			{
			}
			int num2 = min - rl;
			return (this.ax + this.imgW + (1 << num2) - 1) / (1 << num2) - (this.ax + (1 << num2) - 1) / (1 << num2);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00053890 File Offset: 0x00052890
		public virtual int getImgHeight(int rl)
		{
			int num = 10;
			int min = this.decSpec.dls.Min;
			if (rl > min)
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
						goto IL_0048;
					}
				}
				IL_0048:
				if (false)
				{
				}
				throw new ArgumentException(PdfNamedAction.b("\uda87\uef89ﶋﮍ\uf58f\ue191\ue093\uf395ﲗ몙\uee9bﮝ펟춡좣펥\udca7쎩쎫삭邯\udeb1톳삵\uddb7횹鲻ힽ뎿\ue2c1\uaac3꧅볇\ueac9귋룍뇏믑룓럕뫗뛙맛ﻝ蛟跡難쫥죧诩飫컭鳯韱闳藵賷훹\udcfb釽滿朁␃爅愇昉椋⌍猏紑礓昕眗琙礛瀝吟", num));
			}
			int num2 = min - rl;
			return (this.ay + this.imgH + (1 << num2) - 1) / (1 << num2) - (this.ay + (1 << num2) - 1) / (1 << num2);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00053938 File Offset: 0x00052938
		public virtual int getImgULX(int rl)
		{
			int num = 0;
			int min = this.decSpec.dls.Min;
			if (rl > min)
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0040;
					}
				}
				IL_0040:
				if (true)
				{
				}
				if (false)
				{
				}
				throw new ArgumentException(PdfNamedAction.b("ⱽ\ue57f\uf381\uf183\ue385ﮇﺉ\ue98b\uea8d낏\ue091\uf193\ue595\uf797\uf699\ue99b\uea9d즟춡쪣蚥쒧쾩\udaab쮭\udcaf銱\uddb3억颷풹펻쪽\ue0bfꏁ닃Ʂꇇꛉ귋곍볏럑\uf4d3냕럗꣙\uf0dbﻝ臟雡쓣諥跧诩鿫髭\udcef틱鯳飵鷷\udaf9裻韽泿朁⤃攅朇有簋愍縏眑稓戕", num));
			}
			int num2 = min - rl;
			return (this.ax + (1 << num2) - 1) / (1 << num2);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x000539C4 File Offset: 0x000529C4
		public virtual int getImgULY(int rl)
		{
			int num = 14;
			int min = this.decSpec.dls.Min;
			if (rl > min)
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0040;
					}
				}
				IL_0040:
				if (false)
				{
				}
				if (true)
				{
				}
				throw new ArgumentException(PdfNamedAction.b("\ude8b\ueb8d\ue18f\ue791\uf193\ue595\uec97ﾙ\uf89b뺝튟잡힣즥쒧\udfa9\ud8ab잭\udfaf\udcb1钳\udab5\uddb7첹\ud9bb튽\ue0bfꯁ럃\ue6c5ꛇꗉ룋\ueecd뇏ꓑ뗓뿕듗믙뻛닝藟싡苣觥髧웩쳫迭蓯틱飳鏵駷觹裻틽\u20ff洁樃挅⠇縉攋戍甏㼑眓礕甗標猛瀝䔟䰡倣", num));
			}
			int num2 = min - rl;
			return (this.ay + (1 << num2) - 1) / (1 << num2);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00053A50 File Offset: 0x00052A50
		public int getTileCompWidth(int t, int c, int rl)
		{
			int num = 15;
			int num3;
			for (;;)
			{
				int tileIdx = this.TileIdx;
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
					int num2 = 1;
					for (;;)
					{
						if (true)
						{
						}
						switch (num2)
						{
						case 0:
							if (this.ctX >= this.ntX - 1)
							{
								num2 = 3;
								continue;
							}
							num2 = 5;
							continue;
						case 1:
							if (t != tileIdx)
							{
								num2 = 4;
								continue;
							}
							num3 = this.mdl[c] - rl;
							num2 = 0;
							continue;
						case 2:
							goto IL_007C;
						case 3:
							num2 = 2;
							continue;
						case 4:
							goto IL_0072;
						case 5:
							goto IL_00DD;
						}
						break;
					}
					break;
				}
				}
			}
			IL_0072:
			throw new ApplicationException(PdfNamedAction.b("첌ﲎ敖朗ﮔ\uf096릘\uef9a\uf59c爵膠힢첤쮦첨蚪캬삮\udcb0쎲\udab4\ud9b6\udcb8햺즼龾뛀ꫂꇄ돆ꇈ\uebcaꋌ\ua9ce\uf1d0닒\uf5d4ꏖ냘럚룜\uffde藠諢菤臦賨駪裬臮藰폲헴釶诸铺郼\udffe甀欂怄✆樈縊缌紎琐紒愔㜖瘘甚砜ㄞ", num));
			IL_007C:
			int num4 = this.ax + this.imgW;
			goto IL_00F5;
			IL_00DD:
			num4 = this.px + (this.ctX + 1) * this.ntW;
			IL_00F5:
			int num5 = num4;
			num5 = (num5 + this.hd.getCompSubsX(c) - 1) / this.hd.getCompSubsX(c);
			return (num5 + (1 << num3) - 1) / (1 << num3) - (this.culx[c] + (1 << num3) - 1) / (1 << num3);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00053B9C File Offset: 0x00052B9C
		public int getTileCompHeight(int t, int c, int rl)
		{
			int num = 15;
			int num3;
			for (;;)
			{
				int tileIdx = this.TileIdx;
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
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.ctY >= this.ntY - 1)
							{
								num2 = 4;
								continue;
							}
							num2 = 5;
							continue;
						case 1:
							goto IL_0074;
						case 2:
							goto IL_006A;
						case 3:
							if (t != tileIdx)
							{
								num2 = 2;
								continue;
							}
							num3 = this.mdl[c] - rl;
							num2 = 0;
							continue;
						case 4:
							if (true)
							{
							}
							num2 = 1;
							continue;
						case 5:
							goto IL_00DD;
						}
						break;
					}
					break;
				}
				}
			}
			IL_006A:
			throw new ApplicationException(PdfNamedAction.b("첌ﲎ敖朗ﮔ\uf096릘\uef9a\uf59c爵膠힢첤쮦첨蚪캬삮\udcb0쎲\udab4\ud9b6\udcb8햺즼龾뛀ꫂꇄ돆ꇈ\uebcaꋌ\ua9ce\uf1d0닒\uf5d4ꏖ냘럚룜\uffde藠諢菤臦賨駪裬臮藰폲헴釶诸铺郼\udffe甀欂怄✆樈縊缌紎琐紒愔㜖瘘甚砜ㄞ", num));
			IL_0074:
			int num4 = this.ay + this.imgH;
			goto IL_00F5;
			IL_00DD:
			num4 = this.py + (this.ctY + 1) * this.ntH;
			IL_00F5:
			int num5 = num4;
			num5 = (num5 + this.hd.getCompSubsY(c) - 1) / this.hd.getCompSubsY(c);
			return (num5 + (1 << num3) - 1) / (1 << num3) - (this.culy[c] + (1 << num3) - 1) / (1 << num3);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00053CE8 File Offset: 0x00052CE8
		public int getCompImgWidth(int c, int rl)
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
			int num = this.decSpec.dls.getMinInComp(c) - rl;
			int num2 = (this.ax + this.hd.getCompSubsX(c) - 1) / this.hd.getCompSubsX(c);
			int num3 = (this.ax + this.imgW + this.hd.getCompSubsX(c) - 1) / this.hd.getCompSubsX(c);
			return (num3 + (1 << num) - 1) / (1 << num) - (num2 + (1 << num) - 1) / (1 << num);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00053DA8 File Offset: 0x00052DA8
		public int getCompImgHeight(int c, int rl)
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
			int num = this.decSpec.dls.getMinInComp(c) - rl;
			int num2 = (this.ay + this.hd.getCompSubsY(c) - 1) / this.hd.getCompSubsY(c);
			int num3 = (this.ay + this.imgH + this.hd.getCompSubsY(c) - 1) / this.hd.getCompSubsY(c);
			return (num3 + (1 << num) - 1) / (1 << num) - (num2 + (1 << num) - 1) / (1 << num);
		}

		// Token: 0x0600013E RID: 318
		public abstract void setTile(int x, int y);

		// Token: 0x0600013F RID: 319
		public abstract void nextTile();

		// Token: 0x06000140 RID: 320 RVA: 0x00053E68 File Offset: 0x00052E68
		public Coord getTile(Coord co)
		{
			if (co != null)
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
						goto IL_002D;
					}
				}
				IL_002D:
				if (false)
				{
				}
				co.x = this.ctX;
				co.y = this.ctY;
				return co;
			}
			return new Coord(this.ctX, this.ctY);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00053ED4 File Offset: 0x00052ED4
		public int getResULX(int c, int rl)
		{
			int num = 0;
			int num2 = this.mdl[c] - rl;
			if (num2 < 0)
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_003A;
					}
				}
				IL_003A:
				if (false)
				{
				}
				if (true)
				{
				}
				throw new ArgumentException(string.Concat(new object[]
				{
					PdfNamedAction.b("ⱽ\ue57f\uf381\uf183\ue385ﮇﺉ\ue98b\uea8d낏\ue091\uf193\ue595\uf797\uf699\ue99b\uea9d즟춡쪣蚥쒧쾩\udaab쮭\udcaf銱\uddb3억颷풹펻쪽\ue0bfꏁ닃Ʂꇇꛉ귋곍볏럑\uf4d3냕럗꣙\uf0dbﻝ臟雡쓣諥跧诩鿫髭\udcef틱鯳飵鷷\udaf9鿻釽淿爁欃栅洇搉砋⸍礏簑㐓戕焗瘙礛␝\u001f", num),
					this.ctX,
					PdfNamedAction.b("ٽ", num),
					this.ctY
				}));
			}
			int num3 = Math.Max(this.px + this.ctX * this.ntW, this.ax);
			int num4 = (int)Math.Ceiling((double)num3 / (double)this.getCompSubsX(c));
			return (int)Math.Ceiling((double)num4 / (double)(1 << num2));
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00053FBC File Offset: 0x00052FBC
		public int getResULY(int c, int rl)
		{
			int num = 0;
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
				int num2 = this.mdl[c] - rl;
				if (num2 >= 0)
				{
					int num3 = Math.Max(this.py + this.ctY * this.ntH, this.ay);
					int num4 = (int)Math.Ceiling((double)num3 / (double)this.getCompSubsY(c));
					return (int)Math.Ceiling((double)num4 / (double)(1 << num2));
				}
				break;
			}
			}
			if (true)
			{
			}
			throw new ArgumentException(string.Concat(new object[]
			{
				PdfNamedAction.b("ⱽ\ue57f\uf381\uf183\ue385ﮇﺉ\ue98b\uea8d낏\ue091\uf193\ue595\uf797\uf699\ue99b\uea9d즟춡쪣蚥쒧쾩\udaab쮭\udcaf銱\uddb3억颷풹펻쪽\ue0bfꏁ닃Ʂꇇꛉ귋곍볏럑\uf4d3냕럗꣙\uf0dbﻝ臟雡쓣諥跧诩鿫髭\udcef틱鯳飵鷷\udaf9鿻釽淿爁欃栅洇搉砋⸍礏簑㐓戕焗瘙礛␝\u001f", num),
				this.ctX,
				PdfNamedAction.b("ٽ", num),
				this.ctY
			}));
		}

		// Token: 0x06000143 RID: 323 RVA: 0x000540A4 File Offset: 0x000530A4
		public Coord getNumTiles(Coord co)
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
				if (co == null)
				{
					return new Coord(this.ntX, this.ntY);
				}
				break;
			}
			co.x = this.ntX;
			co.y = this.ntY;
			return co;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00054110 File Offset: 0x00053110
		public int getNumTiles()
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
			return this.ntX * this.ntY;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00054158 File Offset: 0x00053158
		public SubbandSyn getSynSubbandTree(int t, int c)
		{
			int num = 10;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (c >= 0)
					{
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					goto IL_00B7;
				case 1:
					goto IL_0067;
				case 2:
					num2 = 4;
					continue;
				case 4:
					if (c >= this.nc)
					{
						num2 = 1;
						continue;
					}
					goto IL_00CB;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0044;
					default:
						goto IL_009D;
					}
					break;
				}
				goto IL_003B;
				IL_0044:
				num2 = 5;
				continue;
				IL_003B:
				if (t != this.TileIdx)
				{
					goto IL_0044;
				}
				num2 = 0;
			}
			IL_0067:
			goto IL_00B7;
			IL_009D:
			if (false)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("쮇\ueb89\ue28b꺍ﺏ\ufd91\ue093뚕\uea97ﾙ\ued9b\ueb9d얟톡킣蚥\udba7\udfa9캫청톯\udcb1킳隵첷좹\ud9bb\udbbd\ue0bf귁ꋃ\ue6c5꧇\ueac9\ua8cbꟍ뛏듑뇓ꓕ뷗듙\ua8dbﻝ铟诡裣菥죧黩蓫迭黯틱胳黵鷷\udaf9鿻诽狿瀁愃栅簇⨉挋怍甏", num));
			IL_00B7:
			throw new ArgumentException(PdfNamedAction.b("쮇\ue589\ue18bﺍﾏﲑ\uf193\uf895\uec97몙\uf59b\uf09d쒟잡\udca3蚥잧\udfa9\ud8ab躭\udfaf풱钳쒵\ud9b7풹\udbbb\udbbd", num));
			IL_00CB:
			return this.subbTrees[c];
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00054238 File Offset: 0x00053238
		public static BitstreamReaderAgent createInstance(RandomAccessIO in_Renamed, HeaderDecoder hd, ParameterList pl, DecoderSpecs decSpec, bool cdstrInfo, HeaderInfo hi)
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
			pl.checkList('B', ParameterList.toNameArray(BitstreamReaderAgent.ParameterInfo));
			return new FileBitstreamReaderAgent(hd, in_Renamed, decSpec, pl, cdstrInfo, hi);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00054294 File Offset: 0x00053294
		public int getPPX(int t, int c, int rl)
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
			return this.decSpec.pss.getPPX(t, c, rl);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x000542E4 File Offset: 0x000532E4
		public int getPPY(int t, int c, int rl)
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
			return this.decSpec.pss.getPPY(t, c, rl);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00054334 File Offset: 0x00053334
		protected internal virtual void initSubbandsFields(int c, SubbandSyn sb)
		{
			int num = 9;
			switch (0)
			{
			default:
				for (;;)
				{
					int num2;
					int tileIdx;
					int resLvl;
					int cblkWidth;
					int cblkHeight;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_01A2:
						if (true)
						{
						}
						num2 = 18;
						break;
					default:
						if (false)
						{
						}
						tileIdx = this.TileIdx;
						resLvl = sb.resLvl;
						cblkWidth = this.decSpec.cblks.getCBlkWidth(3, tileIdx, c);
						cblkHeight = this.decSpec.cblks.getCBlkHeight(3, tileIdx, c);
						num2 = 32;
						break;
					}
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							int sbandIdx;
							switch (sbandIdx)
							{
							case 0:
								goto IL_03FC;
							case 1:
							{
								int num3 = 0;
								num2 = 21;
								continue;
							}
							case 2:
							{
								int num4 = 0;
								num2 = 1;
								continue;
							}
							case 3:
							{
								int num3 = 0;
								int num4 = 0;
								num2 = 15;
								continue;
							}
							default:
								num2 = 8;
								continue;
							}
							break;
						}
						case 1:
							goto IL_03FC;
						case 2:
							num2 = 6;
							continue;
						case 3:
							goto IL_02AB;
						case 4:
						{
							int resLvl2;
							if (resLvl2 == 0)
							{
								goto IL_01A2;
							}
							num2 = 23;
							continue;
						}
						case 5:
						{
							int num5;
							int num6;
							sb.nomCBlkH = ((num5 < num6 - 1) ? (1 << num5) : (1 << num6 - 1));
							num2 = 26;
							continue;
						}
						case 6:
						{
							int num4;
							if (sb.ulcy - num4 < 0)
							{
								num2 = 24;
								continue;
							}
							int num3;
							int num7 = sb.ulcx - num3 + sb.nomCBlkW;
							sb.numCb.x = (num7 + sb.w - 1) / sb.nomCBlkW - (num7 / sb.nomCBlkW - 1);
							num7 = sb.ulcy - num4 + sb.nomCBlkH;
							sb.numCb.y = (num7 + sb.h - 1) / sb.nomCBlkH - (num7 / sb.nomCBlkH - 1);
							num2 = 29;
							continue;
						}
						case 7:
						{
							int num3;
							if (sb.ulcx - num3 >= 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_0448;
						}
						case 8:
							num2 = 20;
							continue;
						case 9:
							goto IL_032A;
						case 10:
						{
							int num5;
							int num6;
							sb.nomCBlkH = ((num5 < num6) ? (1 << num5) : (1 << num6));
							num2 = 22;
							continue;
						}
						case 11:
							goto IL_0502;
						case 12:
							sb.numCb = new Coord();
							num2 = 14;
							continue;
						case 13:
							if (this.hd.precinctPartitionUsed())
							{
								num2 = 16;
								continue;
							}
							sb.nomCBlkW = cblkWidth;
							sb.nomCBlkH = cblkHeight;
							num2 = 3;
							continue;
						case 14:
							goto IL_02E6;
						case 15:
							goto IL_03FC;
						case 16:
						{
							int num8 = MathUtil.log2(this.getPPX(tileIdx, c, resLvl));
							int num6 = MathUtil.log2(this.getPPY(tileIdx, c, resLvl));
							int num9 = MathUtil.log2(cblkWidth);
							int num5 = MathUtil.log2(cblkHeight);
							int resLvl2 = sb.resLvl;
							num2 = 4;
							continue;
						}
						case 17:
							goto IL_04E0;
						case 18:
							num2 = 27;
							continue;
						case 19:
							if (this.derived[c])
							{
								num2 = 11;
								continue;
							}
							goto IL_0537;
						case 20:
							goto IL_03B0;
						case 21:
							goto IL_03FC;
						case 22:
							goto IL_02AB;
						case 23:
						{
							int num8;
							int num9;
							sb.nomCBlkW = ((num9 < num8 - 1) ? (1 << num9) : (1 << num8 - 1));
							num2 = 5;
							continue;
						}
						case 24:
							goto IL_0446;
						case 25:
							num2 = 28;
							continue;
						case 26:
							goto IL_02AB;
						case 27:
						{
							int num8;
							int num9;
							sb.nomCBlkW = ((num9 < num8) ? (1 << num9) : (1 << num8));
							num2 = 10;
							continue;
						}
						case 28:
						{
							if (sb.h == 0)
							{
								num2 = 9;
								continue;
							}
							int cbULX = this.CbULX;
							int cbULY = this.CbULY;
							int num3 = cbULX;
							int num4 = cbULY;
							int sbandIdx = sb.sbandIdx;
							num2 = 0;
							continue;
						}
						case 29:
							goto IL_04E0;
						case 30:
							if (sb.w != 0)
							{
								num2 = 25;
								continue;
							}
							goto IL_032A;
						case 31:
							num2 = 13;
							continue;
						case 32:
							if (!sb.isNode)
							{
								num2 = 31;
								continue;
							}
							goto IL_0564;
						case 33:
							if (sb.numCb == null)
							{
								num2 = 12;
								continue;
							}
							goto IL_02E6;
						}
						break;
						IL_02AB:
						num2 = 33;
						continue;
						IL_02E6:
						num2 = 30;
						continue;
						IL_032A:
						sb.numCb.x = 0;
						sb.numCb.y = 0;
						num2 = 17;
						continue;
						IL_03FC:
						num2 = 7;
						continue;
						IL_04E0:
						num2 = 19;
					}
				}
				IL_03B0:
				throw new ApplicationException(PdfNamedAction.b("캆\ue788ﾊ\ue88cﶎﾐ\uf292璉랖페톚꾜꾞醠鎢薤슦\udba8\ud9aa슬\uddae", num));
				IL_0446:
				IL_0448:
				throw new ArgumentException(PdfNamedAction.b("캆\ue788ﶊ\uec8c\ue38e\uf890\uf792떔\uf496\uf698ﾚ\uf89c늞쎠쾢쪤쒦슨\ud8aa趬\udfae킰솲솴\udeb6춸튺튼톾\ue1c0곂럄껆껈ꋊꏌ\uefce뻐ꇒ\uf5d4뻖듘뫚뫜뫞쇠賢菤臦髨軪駬쿮飰鷲헴菶釸黺\uddfc跾搀攂怄甆氈攊渌樎ㄐ琒朔縖紘㔚", num));
				IL_0502:
				sb.magbits = this.gb[c] + (this.params_Renamed[c].exp[0][0] - (this.mdl[c] - sb.level)) - 1;
				return;
				IL_0537:
				sb.magbits = this.gb[c] + this.params_Renamed[c].exp[sb.resLvl][sb.sbandIdx] - 1;
				return;
				IL_0564:
				this.initSubbandsFields(c, (SubbandSyn)sb.LL);
				this.initSubbandsFields(c, (SubbandSyn)sb.HL);
				this.initSubbandsFields(c, (SubbandSyn)sb.LH);
				this.initSubbandsFields(c, (SubbandSyn)sb.HH);
				return;
			}
		}

		// Token: 0x0600014A RID: 330
		public abstract DecLyrdCBlk getCodeBlock(int param1, int param2, int param3, SubbandSyn param4, int param5, int param6, DecLyrdCBlk param7);

		// Token: 0x0600014B RID: 331 RVA: 0x000548F0 File Offset: 0x000538F0
		// Note: this type is marked as 'beforefieldinit'.
		static BitstreamReaderAgent()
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

		// Token: 0x0400018D RID: 397
		public const char OPT_PREFIX = 'B';

		// Token: 0x0400018E RID: 398
		private float[] \u2609\u0088\u0083\u009E;

		// Token: 0x0400018F RID: 399
		protected internal DecoderSpecs decSpec;

		// Token: 0x04000190 RID: 400
		protected internal bool[] derived;

		// Token: 0x04000191 RID: 401
		protected internal int[] gb;

		// Token: 0x04000192 RID: 402
		protected internal StdDequantizerParams[] params_Renamed;

		// Token: 0x04000193 RID: 403
		private static readonly string[][] ᜀ;

		// Token: 0x04000194 RID: 404
		protected internal int[] mdl;

		// Token: 0x04000195 RID: 405
		protected internal int nc;

		// Token: 0x04000196 RID: 406
		protected internal int targetRes;

		// Token: 0x04000197 RID: 407
		protected internal SubbandSyn[] subbTrees;

		// Token: 0x04000198 RID: 408
		private long \u2460\u0093\u00AE\u00AF;

		// Token: 0x04000199 RID: 409
		protected internal int imgW;

		// Token: 0x0400019A RID: 410
		protected internal int imgH;

		// Token: 0x0400019B RID: 411
		protected internal int ax;

		// Token: 0x0400019C RID: 412
		protected internal int ay;

		// Token: 0x0400019D RID: 413
		private long \u25D8\u00A8\u0087\u00A3;

		// Token: 0x0400019E RID: 414
		protected internal int px;

		// Token: 0x0400019F RID: 415
		protected internal int py;

		// Token: 0x040001A0 RID: 416
		protected internal int[] offX;

		// Token: 0x040001A1 RID: 417
		protected internal int[] offY;

		// Token: 0x040001A2 RID: 418
		protected internal int[] culx;

		// Token: 0x040001A3 RID: 419
		protected internal int[] culy;

		// Token: 0x040001A4 RID: 420
		private int[] \u25D9\u00A3\u00A3\u00A0;

		// Token: 0x040001A5 RID: 421
		protected internal int ntW;

		// Token: 0x040001A6 RID: 422
		protected internal int ntH;

		// Token: 0x040001A7 RID: 423
		protected internal int ntX;

		// Token: 0x040001A8 RID: 424
		protected internal int ntY;

		// Token: 0x040001A9 RID: 425
		private long \u2460\u009D\u0097\u0093;

		// Token: 0x040001AA RID: 426
		protected internal int nt;

		// Token: 0x040001AB RID: 427
		protected internal int ctX;

		// Token: 0x040001AC RID: 428
		protected internal int ctY;

		// Token: 0x040001AD RID: 429
		protected internal HeaderDecoder hd;

		// Token: 0x040001AE RID: 430
		protected internal int tnbytes;

		// Token: 0x040001AF RID: 431
		protected internal int anbytes;

		// Token: 0x040001B0 RID: 432
		protected internal float trate;

		// Token: 0x040001B1 RID: 433
		protected internal float arate;
	}
}
