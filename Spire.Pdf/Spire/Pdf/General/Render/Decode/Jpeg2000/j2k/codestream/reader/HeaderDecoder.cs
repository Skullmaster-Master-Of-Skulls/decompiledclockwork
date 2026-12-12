using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Color;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.decoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.decoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization.dequantizer;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.roi;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream.reader
{
	// Token: 0x0200002E RID: 46
	public class HeaderDecoder
	{
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000162 RID: 354 RVA: 0x0005E7FC File Offset: 0x0005D7FC
		public virtual int MaxCompImgHeight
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
				return this.ᜍ.sizValue.MaxCompHeight;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000163 RID: 355 RVA: 0x0005E848 File Offset: 0x0005D848
		public virtual int MaxCompImgWidth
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
				return this.ᜍ.sizValue.MaxCompWidth;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000164 RID: 356 RVA: 0x0005E894 File Offset: 0x0005D894
		public virtual int ImgWidth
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
				return this.ᜍ.sizValue.xsiz - this.ᜍ.sizValue.x0siz;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000165 RID: 357 RVA: 0x0005E8F0 File Offset: 0x0005D8F0
		public virtual int ImgHeight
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
				return this.ᜍ.sizValue.ysiz - this.ᜍ.sizValue.y0siz;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000166 RID: 358 RVA: 0x0005E94C File Offset: 0x0005D94C
		public virtual int ImgULX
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
				return this.ᜍ.sizValue.x0siz;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000167 RID: 359 RVA: 0x0005E998 File Offset: 0x0005D998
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
				return this.ᜍ.sizValue.y0siz;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000168 RID: 360 RVA: 0x0005E9E4 File Offset: 0x0005D9E4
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
				return this.ᜍ.sizValue.xtsiz;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000169 RID: 361 RVA: 0x0005EA30 File Offset: 0x0005DA30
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
				return this.ᜍ.sizValue.ytsiz;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600016A RID: 362 RVA: 0x0005EA7C File Offset: 0x0005DA7C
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
				return this.\u1718;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600016B RID: 363 RVA: 0x0005EAC0 File Offset: 0x0005DAC0
		public virtual int CbULX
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
				return this.\u1719;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600016C RID: 364 RVA: 0x0005EB04 File Offset: 0x0005DB04
		public virtual int CbULY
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
				return this.\u171A;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600016D RID: 365 RVA: 0x0005EB48 File Offset: 0x0005DB48
		public virtual DecoderSpecs DecoderSpecs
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
				return this.\u171B;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600016E RID: 366 RVA: 0x0005EB8C File Offset: 0x0005DB8C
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
				return HeaderDecoder.ᜌ;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600016F RID: 367 RVA: 0x0005EBCC File Offset: 0x0005DBCC
		public virtual int NumTiles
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
				return this.ᜏ;
			}
		}

		// Token: 0x17000077 RID: 119
		// (set) Token: 0x06000170 RID: 368 RVA: 0x0005EC10 File Offset: 0x0005DC10
		public virtual int TileOfTileParts
		{
			set
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0052;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 1:
						this.\u171D.Add(value);
						num = 2;
						continue;
					case 2:
						return;
					}
					goto IL_0042;
					IL_0052:
					num = 1;
					continue;
					IL_0042:
					if (true)
					{
					}
					if (this.\u1715 != 0)
					{
						goto IL_0052;
					}
					break;
				}
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000171 RID: 369 RVA: 0x0005EC98 File Offset: 0x0005DC98
		public virtual int NumFoundMarkSeg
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
				return this.ᜐ;
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0005ECDC File Offset: 0x0005DCDC
		public Coord getTilingOrigin(Coord co)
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
					co.x = this.ᜍ.sizValue.xt0siz;
					co.y = this.ᜍ.sizValue.yt0siz;
					return co;
				}
			}
			return new Coord(this.ᜍ.sizValue.xt0siz, this.ᜍ.sizValue.yt0siz);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0005ED70 File Offset: 0x0005DD70
		public bool isOriginalSigned(int c)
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
			return this.ᜍ.sizValue.isOrigSigned(c);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0005EDBC File Offset: 0x0005DDBC
		public int getOriginalBitDepth(int c)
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
			return this.ᜍ.sizValue.getOrigBitDepth(c);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0005EE08 File Offset: 0x0005DE08
		public int getCompSubsX(int c)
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
			return this.ᜍ.sizValue.xrsiz[c];
		}

		// Token: 0x06000176 RID: 374 RVA: 0x0005EE58 File Offset: 0x0005DE58
		public int getCompSubsY(int c)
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
			return this.ᜍ.sizValue.yrsiz[c];
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0005EEA8 File Offset: 0x0005DEA8
		public Dequantizer createDequantizer(CBlkQuantDataSrcDec src, int[] rb, DecoderSpecs decSpec2)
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
			return new StdDequantizer(src, rb, decSpec2);
		}

		// Token: 0x06000178 RID: 376 RVA: 0x0005EEEC File Offset: 0x0005DEEC
		public int getPPX(int t, int c, int rl)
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
			return this.\u171B.pss.getPPX(t, c, rl);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0005EF3C File Offset: 0x0005DF3C
		public int getPPY(int t, int c, int rl)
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
			return this.\u171B.pss.getPPY(t, c, rl);
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0005EF8C File Offset: 0x0005DF8C
		public bool precinctPartitionUsed()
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
			return this.\u171C;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0005EFD0 File Offset: 0x0005DFD0
		private SynWTFilter ᜀ(BinaryReader A_0, int[] A_1)
		{
			int num = 8;
			for (;;)
			{
				int num2 = (A_1[0] = (int)A_0.ReadByte());
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_004A;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009E;
						default:
							if (false)
							{
							}
							num3 = 2;
							continue;
						}
						break;
					case 2:
						goto IL_0080;
					case 3:
					{
						if (num2 >= 128)
						{
							num3 = 0;
							continue;
						}
						int num4 = num2;
						goto IL_009E;
					}
					case 4:
					{
						int num4;
						switch (num4)
						{
						case 0:
							goto IL_0056;
						case 1:
							goto IL_0096;
						default:
							if (true)
							{
							}
							num3 = 1;
							continue;
						}
						break;
					}
					}
					break;
					IL_009E:
					num3 = 4;
				}
			}
			IL_004A:
			throw new NotImplementedError(PdfNamedAction.b("얅ﶇ黎\uf88b\ue18dﶏ늑\uf293ﾕ\uf497\uee99鍊\uec9d펟芡쪣즥\udca7誩\udfab\udbad삯슱\udbb3쒵첷\udfb9\ud8bb", num));
			IL_0056:
			return new SynWTFilterFloatLift9x7();
			IL_0080:
			throw new CorruptedCodestreamException(PdfNamedAction.b("햅\uf887\uef89\uef8b\ue78d\uf68fﮑ\uf193\uf295뢗\ued99ﶛ\ue89d얟캡솣튥袧첩얫슭쒯ힱ욳隵횷햹좻麽調鋁臃臅\ue8c7\uf8c9ﳋﻍ\ue0cf\uf2d1ꓓ럕\uaad7껙ﳛ韝샟臡诣该飧蛩藫迭黯蛱", num));
			IL_0096:
			return new SynWTFilterIntLift5x3();
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0005F0BC File Offset: 0x0005E0BC
		public virtual void checkMarkerLength(BinaryReader ehs, string str)
		{
			int num = 13;
			for (;;)
			{
				long num2 = ehs.BaseStream.Length - ehs.BaseStream.Position;
				if (true)
				{
				}
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							if ((int)num2 != 0)
							{
								num3 = 2;
								continue;
							}
							return;
						}
						break;
					case 2:
						FacilityManager.getMsgLogger().printmsg(2, str + PdfNamedAction.b("ꮊ\ue18c\uea8eﾐ\uf492\ue194ﾖ릘\uec9aﲜ\uec9e膠킢춤좦\udba8\udfaa膬辮킰잲솴튶풸쮺즼횾꿀꓂\ue5c4돆ꛈ\uebca뿌\uaaceꋐ\uaad2믔듖\uf7d8", num));
						num3 = 0;
						continue;
					}
					break;
				}
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0005F170 File Offset: 0x0005E170
		private void ᜅ(BinaryReader A_0)
		{
			int num = 2;
			HeaderInfo.SIZ newSIZ;
			for (;;)
			{
				newSIZ = this.ᜍ.NewSIZ;
				this.ᜍ.sizValue = newSIZ;
				newSIZ.lsiz = (int)A_0.ReadUInt16();
				newSIZ.rsiz = (int)A_0.ReadUInt16();
				int num2 = 15;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (newSIZ.x0siz >= 0)
						{
							num2 = 21;
							continue;
						}
						goto IL_02D2;
					case 1:
						goto IL_01A6;
					case 2:
						goto IL_03EB;
					case 3:
						goto IL_028F;
					case 4:
						goto IL_028F;
					case 5:
						if (newSIZ.xsiz > 0)
						{
							if (true)
							{
							}
							num2 = 14;
							continue;
						}
						goto IL_014F;
					case 6:
						if (newSIZ.ysiz <= 0)
						{
							num2 = 1;
							continue;
						}
						newSIZ.x0siz = A_0.ReadInt32();
						newSIZ.y0siz = A_0.ReadInt32();
						num2 = 0;
						continue;
					case 7:
					{
						int num3;
						if (num3 >= this.\u1718)
						{
							num2 = 18;
							continue;
						}
						newSIZ.ssiz[num3] = (int)A_0.ReadByte();
						newSIZ.xrsiz[num3] = (int)A_0.ReadByte();
						newSIZ.yrsiz[num3] = (int)A_0.ReadByte();
						num3++;
						num2 = 3;
						continue;
					}
					case 8:
						if (newSIZ.yt0siz < 0)
						{
							num2 = 2;
							continue;
						}
						this.\u1718 = (newSIZ.csiz = (int)A_0.ReadUInt16());
						num2 = 19;
						continue;
					case 9:
						if (newSIZ.ytsiz <= 0)
						{
							num2 = 12;
							continue;
						}
						newSIZ.xt0siz = A_0.ReadInt32();
						newSIZ.yt0siz = A_0.ReadInt32();
						num2 = 11;
						continue;
					case 10:
						goto IL_0319;
					case 11:
						if (newSIZ.xt0siz >= 0)
						{
							num2 = 16;
							continue;
						}
						goto IL_01A8;
					case 12:
						goto IL_0412;
					case 13:
						num2 = 24;
						continue;
					case 14:
						num2 = 6;
						continue;
					case 15:
						if (newSIZ.rsiz > 2)
						{
							num2 = 22;
							continue;
						}
						newSIZ.xsiz = A_0.ReadInt32();
						newSIZ.ysiz = A_0.ReadInt32();
						num2 = 5;
						continue;
					case 16:
						num2 = 8;
						continue;
					case 17:
						if (newSIZ.xtsiz > 0)
						{
							num2 = 25;
							continue;
						}
						goto IL_01FA;
					case 18:
						goto IL_02CD;
					case 19:
						if (this.\u1718 >= 1)
						{
							num2 = 13;
							continue;
						}
						goto IL_0163;
					case 20:
						goto IL_03C4;
					case 21:
						num2 = 23;
						continue;
					case 22:
						goto IL_00CB;
					case 23:
						if (newSIZ.y0siz < 0)
						{
							num2 = 10;
							continue;
						}
						newSIZ.xtsiz = A_0.ReadInt32();
						newSIZ.ytsiz = A_0.ReadInt32();
						num2 = 17;
						continue;
					case 24:
					{
						if (this.\u1718 > 16384)
						{
							num2 = 20;
							continue;
						}
						newSIZ.ssiz = new int[this.\u1718];
						newSIZ.xrsiz = new int[this.\u1718];
						newSIZ.yrsiz = new int[this.\u1718];
						int num3 = 0;
						num2 = 4;
						continue;
					}
					case 25:
						num2 = 9;
						continue;
					}
					break;
					IL_028F:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CB;
					default:
						if (false)
						{
						}
						num2 = 7;
						break;
					}
				}
			}
			IL_00CB:
			throw new ApplicationException(PdfNamedAction.b("썿\ued81\ue083\ue385ﮇﺉﺋ\ueb8d\uf18fﾑ뒓\uf595聯\uea99ﶛﲝ즟쮡킣쾥춧\ud9a9貫삭\udfaf욱钳ﲵ\ue8b7ﾹ\ufbbb麽\uf2bf\uf2c1\uf4c3\uf6c5\ue8c7\ue7c9\ueccb黍뇏ꃑꃓ\uf6d5釗龎뿛뇝跟鋡裣迥觧蓩飫", num));
			IL_014F:
			throw new IOException(PdfNamedAction.b("쩿좁뚃뚅뢇몉겋\uea8dﾏ\uf791\ue793뚕\uf697\uf599\ue89b뺝펟힡풣횥잧\ud8a9\ud8ab躭\ud9af\udfb1햳통\uddb7즹鲻즽\ua8bf귁럃ꏅ\ue8c7뷉ꗋ\uaacd\ua4cf뫑\uf4d3럕뛗뻙\uf3db뇝鋟싡賣菥臧跩蓫髭탯鳱鯳苵\ud8f7鏹鋻\udefd瓿樁愃★稇欉戋植甏⠑㐓✕㠗㜙ㄛ㸝\u081fအ稣ᔥ\u1927\u0329īἭ", num));
			IL_0163:
			throw new ArgumentException(PdfNamedAction.b("칿\uf781\ue983\ue485\ued87\uf889겋\ue18d\uf68f늑\uf793秊\uf597\uea99\uf39b\uf09d얟첡킣蚥잧\udfa9\ud8ab躭\udfaf풱钳쒵\ud9b7풹\udbbb\udbbd\ue0bf\uf3c1\ue9c3\uebc5劉ﳉￋ\uf6cd\ue4cf\ue8d1\uf4d3", num) + this.\u1718);
			IL_01A6:
			goto IL_014F;
			IL_01A8:
			throw new IOException(PdfNamedAction.b("쩿좁뚃뚅뢇몉겋\uea8dﾏ\uf791\ue793뚕\uf697\uf599\ue89b뺝펟힡풣횥잧\ud8a9\ud8ab躭쒯\udbb1\ud8b3펵쮷骹쮻횽꾿뇁ꇃ\ue6c5Ꟈ곉\uaacb뷍뗏ꛑ\uf4d3뿕ꯗ龎닛뇝铟싡跣裥죧쫩飫蛭闯틱蛳韵雷鷹駻쓽\u20ff㈁␃⬅┇⨉␋㰍丏ℑ┓㼕㔗⬙", num));
			IL_01FA:
			throw new IOException(PdfNamedAction.b("쩿좁뚃뚅뢇몉겋\uea8dﾏ\uf791\ue793뚕\uf697\uf599\ue89b뺝펟힡풣횥잧\ud8a9\ud8ab躭쒯\udbb1\ud8b3펵쮷骹쮻횽꾿뇁ꇃ\ue6c5뿇ꏉ\ua8cb뫍룏\uf2d1뗓룕볗\uf5d9돛곝샟諡臣迥迧苩飫컭釯胱釳훵雷闹裻\udefd槿氁␃★簇戉椋⸍戏猑稓焕紗’㰛⼝\u001f༡णإ'ᠩ爫ᴭįᬱ\u1933\u0735", num));
			IL_02CD:
			this.checkMarkerLength(A_0, PdfNamedAction.b("퍿쮁\ude83ꚅ\ue587\ueb89ﺋ\ue58d\uf58f\ue091", num));
			this.ᜏ = newSIZ.NumTiles;
			this.\u171B = new DecoderSpecs(this.ᜏ, this.\u1718);
			return;
			IL_02D2:
			throw new IOException(PdfNamedAction.b("쩿좁뚃뚅뢇몉겋\uea8dﾏ\uf791\ue793뚕\uf697\uf599\ue89b뺝펟힡풣횥잧\ud8a9\ud8ab躭\ud9af\udfb1햳통\uddb7즹鲻톽ꚿ꓁럃ꏅ볇\ueac9ꋋꇍ\ua4cf\uf2d1뷓룕\uf8d7껙듛믝샟郡藣裥迧迩훫컭샯틱\ud9f3\udbf5\ud8f7틹컻ꃽ㏿㌁ⴃ⬅㤇", num));
			IL_0319:
			goto IL_02D2;
			IL_03C4:
			goto IL_0163;
			IL_03EB:
			goto IL_01A8;
			IL_0412:
			goto IL_01FA;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0005F5CC File Offset: 0x0005E5CC
		private void ᜄ(BinaryReader A_0)
		{
			int num = 7;
			for (;;)
			{
				int num2;
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_00CC:
					HeaderInfo.CRG newCRG;
					newCRG.xcrg[num2] = (int)A_0.ReadUInt16();
					newCRG.ycrg[num2] = (int)A_0.ReadUInt16();
					num2++;
					if (true)
					{
					}
					num3 = 2;
					break;
				}
				default:
				{
					if (false)
					{
					}
					HeaderInfo.CRG newCRG = this.ᜍ.NewCRG;
					this.ᜍ.crgValue = newCRG;
					newCRG.lcrg = (int)A_0.ReadUInt16();
					newCRG.xcrg = new int[this.\u1718];
					newCRG.ycrg = new int[this.\u1718];
					FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("첄\ue986\uef88\ue48aﾌ\ue28e\uf090\ue792ﲔ\uf896\uf798뮚\uf49c\uf19e膠\ue0a2\uf7a4\ue0a6覨욪첬\uddae\udab0횲잴鞶쪸\udeba\udabc튾꓀귂뇄\ue7c6ꟈ\ua4ca만\uefceꗐ닒뻔닖럘ﯚ드뇞闠賢엤蛦諨裪苬髮鿰蟲\udbf4ퟶ그鏺铼賾℀渂搄縆⤈樊欌椎琐瀒愔㜖洘猚砜㼞䔠䨢嘤圦䔨䨪听༮帰唲ᔴ䌶儸帺ᴼ嬾⑀⁂⩄⍆ⱈ⽊浌♎㱐㉒㉔㉖睘", num));
					num2 = 0;
					num3 = 3;
					break;
				}
				}
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (num2 >= this.\u1718)
						{
							num3 = 1;
							continue;
						}
						goto IL_00CC;
					case 1:
						goto IL_00CA;
					case 2:
						goto IL_00AB;
					case 3:
						goto IL_00AB;
					}
					break;
					IL_00AB:
					num3 = 0;
				}
			}
			IL_00CA:
			this.checkMarkerLength(A_0, PdfNamedAction.b("욄햆캈ꮊ\ue08c\uee8e\ue390\uf892\uf094\ue596", num));
		}

		// Token: 0x0600017F RID: 383 RVA: 0x0005F6FC File Offset: 0x0005E6FC
		private void ᜆ(BinaryReader A_0, bool A_1, int A_2, int A_3)
		{
			int num = 14;
			switch (0)
			{
			default:
				for (;;)
				{
					HeaderInfo.COM newCOM = this.ᜍ.NewCOM;
					newCOM.lcom = (int)A_0.ReadUInt16();
					newCOM.rcom = (int)A_0.ReadUInt16();
					int rcom = newCOM.rcom;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (true)
							{
							}
							if (rcom == 1)
							{
								num2 = 11;
								continue;
							}
							FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("쾋속\udd8f늑煉\uf795\uea97\uf199鍊\uec9d肟킡솣솥솧\ud9a9\ud8ab쮭슯ힱ킳隵\ud9b7즹鲻躽뢿", num) + Convert.ToString(newCOM.rcom, 16) + PdfNamedAction.b("겋ﮍﺏ撚望秊\uef97\uf499낛뺝즟얡쪣즥\udaa7쎩슫즭邯骱삳\udeb5톷즹鲻펽\ua9bfꗁ곃닅\ue8c7꧉뻋꿍ꏏ뫑\uf4d3ꋕ냗뿙ﳛ뫝藟臡诣若跧飩쳫臭苯틱郳鏵鯷闹飻鯽\u20ff持␃眅紇欉怋服搏欑㐓爕紗紙減缝䐟䜡䀣إ䜧堩ఫ䬭䘯圱娳ᘵ䴷䤹夻刽┿ㅁ㝃晅ⅇ❉ⵋ⥍㕏筑", num));
							long num3 = A_0.BaseStream.Position;
							num3 = A_0.BaseStream.Seek((long)(newCOM.lcom - 4), SeekOrigin.Current) - num3;
							num2 = 3;
							continue;
						}
						case 1:
							num2 = 4;
							continue;
						case 2:
							goto IL_0243;
						case 3:
							goto IL_00A3;
						case 4:
							goto IL_00A3;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00C1;
							default:
								if (false)
								{
								}
								goto IL_0256;
							}
							break;
						case 6:
							if (A_1)
							{
								num2 = 8;
								continue;
							}
							this.ᜍ.comValue[string.Concat(new object[]
							{
								PdfNamedAction.b("\uf88b", num),
								A_2,
								PdfNamedAction.b("펋", num),
								A_3
							})] = newCOM;
							num2 = 10;
							continue;
						case 7:
							goto IL_0256;
						case 8:
							goto IL_00C1;
						case 9:
						{
							int num4;
							if (num4 >= newCOM.lcom - 4)
							{
								num2 = 1;
								continue;
							}
							newCOM.ccom[num4] = A_0.ReadByte();
							num4++;
							num2 = 7;
							continue;
						}
						case 10:
							goto IL_01C8;
						case 11:
						{
							newCOM.ccom = new byte[newCOM.lcom - 4];
							int num4 = 0;
							num2 = 5;
							continue;
						}
						}
						break;
						IL_00A3:
						num2 = 6;
						continue;
						IL_00C1:
						this.ᜍ.comValue[PdfNamedAction.b("\ue18b\uef8d憐ﲑ쮓", num) + A_3] = newCOM;
						num2 = 2;
						continue;
						IL_0256:
						num2 = 9;
					}
				}
				IL_01C8:
				IL_0243:
				this.checkMarkerLength(A_0, PdfNamedAction.b("쾋속\udd8f늑煉\uf795\uea97\uf199鍊\uec9d", num));
				return;
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0005F99C File Offset: 0x0005E99C
		private void ᜅ(BinaryReader A_0, bool A_1, int A_2, int A_3)
		{
			int num = 13;
			switch (0)
			{
			default:
				for (;;)
				{
					float[][] array = null;
					HeaderInfo.QCD newQCD = this.ᜍ.NewQCD;
					newQCD.lqcd = (int)A_0.ReadUInt16();
					newQCD.sqcd = (int)A_0.ReadByte();
					int numGuardBits = newQCD.NumGuardBits;
					int quantType = newQCD.QuantType;
					int num2 = 23;
					for (;;)
					{
						int num3;
						int num4;
						int num5;
						int num6;
						int[][] array2;
						int num8;
						int num9;
						int num10;
						int num11;
						StdDequantizerParams stdDequantizerParams;
						int num12;
						int num14;
						int num15;
						int[][] array3;
						int[][] array4;
						int num17;
						int num18;
						int num19;
						int num20;
						int num21;
						switch (num2)
						{
						case 0:
							goto IL_0A11;
						case 1:
							if (quantType != 1)
							{
								num2 = 49;
								continue;
							}
							num2 = 56;
							continue;
						case 2:
							if (num3 > num4 - num5)
							{
								num2 = 59;
								continue;
							}
							num3 = 1;
							num2 = 26;
							continue;
						case 3:
							goto IL_0A11;
						case 4:
							num2 = 44;
							continue;
						case 5:
							goto IL_0A11;
						case 6:
							goto IL_0605;
						case 7:
							goto IL_09AF;
						case 8:
							goto IL_04E7;
						case 9:
							goto IL_09EB;
						case 10:
							if (num6 >= num4 + 1)
							{
								num2 = 46;
								continue;
							}
							array2[num6] = new int[4];
							num6++;
							num2 = 67;
							continue;
						case 11:
							goto IL_05DF;
						case 12:
							goto IL_0288;
						case 13:
							goto IL_09AF;
						case 14:
							goto IL_0605;
						case 15:
						{
							int num7;
							switch (num7)
							{
							case 0:
								goto IL_083F;
							case 1:
								this.\u171B.qts.setDefault(PdfNamedAction.b("\uef8a\ue88cﶎ\uf890\ue592\uf094\uf396", num));
								num2 = 0;
								continue;
							case 2:
								this.\u171B.qts.setDefault(PdfNamedAction.b("\uee8a\uf58cﾎﺐ\ue692ﮔ\uf396ﲘﾚ", num));
								num2 = 45;
								continue;
							default:
								num2 = 4;
								continue;
							}
							break;
						}
						case 16:
							num8 = 0;
							num9 = 1;
							if (true)
							{
							}
							num2 = 7;
							continue;
						case 17:
							goto IL_0A11;
						case 18:
							if (num10 > num11)
							{
								num2 = 65;
								continue;
							}
							num2 = 61;
							continue;
						case 19:
							this.\u171B.qsss.setDefault(stdDequantizerParams);
							this.\u171B.gbs.setDefault(numGuardBits);
							num2 = 55;
							continue;
						case 20:
							goto IL_0397;
						case 21:
							goto IL_04E7;
						case 22:
							num12 = (int)this.\u171B.dls.getDefault();
							goto IL_045E;
						case 23:
						{
							if (A_1)
							{
								num2 = 54;
								continue;
							}
							this.ᜍ.qcdValue[PdfNamedAction.b("ﾊ", num) + A_2] = newQCD;
							int num13 = quantType;
							num2 = 48;
							continue;
						}
						case 24:
							num2 = 69;
							continue;
						case 25:
						{
							if (num14 >= num15)
							{
								num2 = 62;
								continue;
							}
							int num16 = (newQCD.spqcd[num10][num14] = (int)A_0.ReadByte());
							array3[num10][num14] = (num16 >> 3) & 31;
							num14++;
							num2 = 9;
							continue;
						}
						case 26:
							goto IL_094D;
						case 27:
							newQCD.spqcd = array4;
							num10 = 0;
							num2 = 20;
							continue;
						case 28:
							goto IL_0288;
						case 29:
							if (quantType == 0)
							{
								num2 = 60;
								continue;
							}
							num2 = 1;
							continue;
						case 30:
							num12 = (int)this.\u171B.dls.getTileDef(A_2);
							goto IL_045E;
						case 31:
							goto IL_094D;
						case 32:
							if (!A_1)
							{
								num2 = 52;
								continue;
							}
							num2 = 22;
							continue;
						case 33:
							num17 = 0;
							num15 = 1;
							num2 = 28;
							continue;
						case 34:
							goto IL_0885;
						case 35:
							num18 -= num11 - num10;
							num2 = 58;
							continue;
						case 36:
							goto IL_0397;
						case 37:
							goto IL_09EB;
						case 38:
							goto IL_0551;
						case 39:
							if (num18 > num11 - num10)
							{
								num2 = 35;
								continue;
							}
							num18 = 1;
							num2 = 41;
							continue;
						case 40:
							if (num5 == 0)
							{
								num2 = 16;
								continue;
							}
							num3 = 1;
							num2 = 2;
							continue;
						case 41:
							goto IL_058A;
						case 42:
							goto IL_05DF;
						case 43:
							if (!A_1)
							{
								num2 = 57;
								continue;
							}
							num2 = 64;
							continue;
						case 44:
							goto IL_071C;
						case 45:
							goto IL_0A11;
						case 46:
							newQCD.spqcd = array2;
							num5 = 0;
							num2 = 14;
							continue;
						case 47:
							goto IL_02F8;
						case 48:
						{
							int num13;
							switch (num13)
							{
							case 0:
								this.\u171B.qts.setTileDef(A_2, PdfNamedAction.b("力\ue88c年\uf490\ue192\ue694ﺖﮘ\uf79a\uf89c", num));
								num2 = 3;
								continue;
							case 1:
								this.\u171B.qts.setTileDef(A_2, PdfNamedAction.b("\uef8a\ue88cﶎ\uf890\ue592\uf094\uf396", num));
								num2 = 51;
								continue;
							case 2:
								this.\u171B.qts.setTileDef(A_2, PdfNamedAction.b("\uee8a\uf58cﾎﺐ\ue692ﮔ\uf396ﲘﾚ", num));
								num2 = 17;
								continue;
							default:
								num2 = 24;
								continue;
							}
							break;
						}
						case 49:
							num2 = 32;
							continue;
						case 50:
							if (A_1)
							{
								num2 = 19;
								continue;
							}
							this.\u171B.qsss.setTileDef(A_2, stdDequantizerParams);
							this.\u171B.gbs.setTileDef(A_2, numGuardBits);
							num2 = 47;
							continue;
						case 51:
							goto IL_0A11;
						case 52:
							num2 = 30;
							continue;
						case 53:
							if (num19 >= num11 + 1)
							{
								num2 = 27;
								continue;
							}
							array4[num19] = new int[4];
							num19++;
							num2 = 34;
							continue;
						case 54:
						{
							this.ᜍ.qcdValue[PdfNamedAction.b("\ue68a\uec8c\ue68eﾐ", num)] = newQCD;
							int num7 = quantType;
							num2 = 15;
							continue;
						}
						case 55:
							goto IL_0243;
						case 56:
							num12 = 0;
							goto IL_045E;
						case 57:
							num2 = 66;
							continue;
						case 58:
							goto IL_058A;
						case 59:
							num3 -= num4 - num5;
							num2 = 31;
							continue;
						case 60:
							num2 = 43;
							continue;
						case 61:
							if (num10 == 0)
							{
								num2 = 33;
								continue;
							}
							num18 = 1;
							num2 = 39;
							continue;
						case 62:
							num10++;
							num2 = 36;
							continue;
						case 63:
							num5++;
							num2 = 6;
							continue;
						case 64:
							num20 = (int)this.\u171B.dls.getDefault();
							goto IL_0693;
						case 65:
							num2 = 21;
							continue;
						case 66:
							num20 = (int)this.\u171B.dls.getTileDef(A_2);
							goto IL_0693;
						case 67:
							goto IL_0551;
						case 68:
						{
							if (num21 >= num9)
							{
								num2 = 63;
								continue;
							}
							int num22 = (newQCD.spqcd[num5][num21] = (int)A_0.ReadUInt16());
							array3[num5][num21] = (num22 >> 11) & 31;
							array[num5][num21] = (-1f - (float)(num22 & 2047) / 2048f) / (float)(-1 << array3[num5][num21]);
							num21++;
							num2 = 11;
							continue;
						}
						case 69:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_083F;
							default:
								goto IL_08E6;
							}
							break;
						case 70:
							goto IL_0885;
						case 71:
							if (num5 > num4)
							{
								num2 = 8;
								continue;
							}
							num2 = 40;
							continue;
						}
						break;
						IL_0288:
						array3[num10] = new int[num15];
						num14 = num17;
						num2 = 37;
						continue;
						IL_0397:
						num2 = 18;
						continue;
						IL_045E:
						num4 = num12;
						array3 = (stdDequantizerParams.exp = new int[num4 + 1][]);
						array = (stdDequantizerParams.nStep = new float[num4 + 1][]);
						array2 = new int[num4 + 1][];
						num6 = 0;
						num2 = 38;
						continue;
						IL_04E7:
						num2 = 50;
						continue;
						IL_0551:
						num2 = 10;
						continue;
						IL_058A:
						num17 = 1 << (num18 - 1 << 1);
						num15 = 1 << (num18 << 1);
						num2 = 12;
						continue;
						IL_05DF:
						num2 = 68;
						continue;
						IL_0605:
						num2 = 71;
						continue;
						IL_0693:
						num11 = num20;
						array3 = (stdDequantizerParams.exp = new int[num11 + 1][]);
						array4 = new int[num11 + 1][];
						num19 = 0;
						num2 = 70;
						continue;
						IL_083F:
						this.\u171B.qts.setDefault(PdfNamedAction.b("力\ue88c年\uf490\ue192\ue694ﺖﮘ\uf79a\uf89c", num));
						num2 = 5;
						continue;
						IL_0885:
						num2 = 53;
						continue;
						IL_094D:
						num8 = 1 << (num3 - 1 << 1);
						num9 = 1 << (num3 << 1);
						num2 = 13;
						continue;
						IL_09AF:
						array3[num5] = new int[num9];
						array[num5] = new float[num9];
						num21 = num8;
						num2 = 42;
						continue;
						IL_09EB:
						num2 = 25;
						continue;
						IL_0A11:
						stdDequantizerParams = new StdDequantizerParams();
						num2 = 29;
					}
				}
				IL_0243:
				IL_02F8:
				goto IL_0A3B;
				IL_071C:
				throw new CorruptedCodestreamException(PdfNamedAction.b("\ude8a\ue38c\ue48eﾐﲒ\ue294練릘\uf49a\uef9c뾞풠춢횤튦\ud9a8\udbaa슬\uddae얰횲톴鞶좸캺\udcbc톾뗀ꫂ뿄ꛆ뷈ꋊꋌꇎ\uf1d0ꃒꇔ껖뗘뻚\ufddc뛞迠쏢뛤雦諨迪췬觮飰雲駴鏶헸\udbfa과볾䔀⌂栄昆笈怊栌紎ㄐ縒琔縖眘㬚甜稞䀠䜢䀤唦", num));
				IL_08E6:
				if (false)
				{
				}
				throw new CorruptedCodestreamException(PdfNamedAction.b("\ude8a\ue38c\ue48eﾐﲒ\ue294練릘\uf49a\uef9c뾞풠춢횤튦\ud9a8\udbaa슬\uddae얰횲톴鞶좸캺\udcbc톾뗀ꫂ뿄ꛆ뷈ꋊꋌꇎ\uf1d0ꃒꇔ껖뗘뻚\ufddc뛞迠쏢뛤雦諨迪췬觮飰雲駴鏶헸\udbfa과볾䔀⌂栄昆笈怊栌紎㴐㌒愔縖甘縚㴜眞䐠䈢䄤䈦嬨", num));
				IL_0A3B:
				this.checkMarkerLength(A_0, PdfNamedAction.b("\uda8a캌쮎놐ﺒ\uf494\ue596\uf298ﺚ\uef9c", num));
				return;
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x000603FC File Offset: 0x0005F3FC
		private void ᜄ(BinaryReader A_0, bool A_1, int A_2, int A_3)
		{
			int num = 3;
			switch (0)
			{
			default:
				for (;;)
				{
					float[][] array = null;
					HeaderInfo.QCC newQCC = this.ᜍ.NewQCC;
					newQCC.lqcc = (int)A_0.ReadUInt16();
					int num2 = 58;
					for (;;)
					{
						int num3;
						int num4;
						int num5;
						int num6;
						int num7;
						int num9;
						int[][] array2;
						int num10;
						int num11;
						StdDequantizerParams stdDequantizerParams;
						int num13;
						int num14;
						int num15;
						int num16;
						int num17;
						int num20;
						int[][] array3;
						int[][] array4;
						int num21;
						int num22;
						switch (num2)
						{
						case 0:
							goto IL_04A4;
						case 1:
							goto IL_080F;
						case 2:
							goto IL_06C6;
						case 3:
							if (num3 > num4 - num5)
							{
								num2 = 37;
								continue;
							}
							num3 = 1;
							num2 = 17;
							continue;
						case 4:
						{
							if (num6 >= num7)
							{
								num2 = 24;
								continue;
							}
							int num8 = (newQCC.spqcc[num9][num6] = (int)A_0.ReadUInt16());
							array2[num9][num6] = (num8 >> 11) & 31;
							array[num9][num6] = (-1f - (float)(num8 & 2047) / 2048f) / (float)(-1 << array2[num9][num6]);
							num6++;
							num2 = 64;
							continue;
						}
						case 5:
							num2 = 46;
							continue;
						case 6:
							goto IL_043B;
						case 7:
							goto IL_08D8;
						case 8:
							num10 = 0;
							num11 = 1;
							num2 = 26;
							continue;
						case 9:
						{
							int num12;
							this.\u171B.qsss.setCompDef(num12, stdDequantizerParams);
							int numGuardBits;
							this.\u171B.gbs.setCompDef(num12, numGuardBits);
							num2 = 42;
							continue;
						}
						case 10:
							if (num13 > num14 - num9)
							{
								num2 = 72;
								continue;
							}
							num13 = 1;
							num2 = 11;
							continue;
						case 11:
							goto IL_080F;
						case 12:
							goto IL_0A6E;
						case 13:
							goto IL_0A6E;
						case 14:
							num15 = 0;
							goto IL_04FC;
						case 15:
							num2 = 44;
							continue;
						case 16:
							if (true)
							{
							}
							goto IL_0838;
						case 17:
							goto IL_05A6;
						case 18:
							goto IL_0AA8;
						case 19:
							goto IL_06EA;
						case 20:
							if (!A_1)
							{
								num2 = 29;
								continue;
							}
							num2 = 51;
							continue;
						case 21:
							goto IL_043B;
						case 22:
							num2 = 35;
							continue;
						case 23:
							goto IL_01DD;
						case 24:
							num9++;
							num2 = 12;
							continue;
						case 25:
							goto IL_06C6;
						case 26:
							goto IL_05F1;
						case 27:
						{
							int num12;
							num15 = (int)this.\u171B.dls.getCompDef(num12);
							goto IL_04FC;
						}
						case 28:
							if (num9 > num14)
							{
								num2 = 65;
								continue;
							}
							num2 = 61;
							continue;
						case 29:
							num2 = 33;
							continue;
						case 30:
							num16 = 0;
							num7 = 1;
							num2 = 55;
							continue;
						case 31:
						{
							int num12 = (newQCC.cqcc = (int)A_0.ReadByte());
							num2 = 2;
							continue;
						}
						case 32:
							num5++;
							num2 = 7;
							continue;
						case 33:
						{
							int num12;
							num17 = (int)this.\u171B.dls.getTileCompVal(A_2, num12);
							goto IL_09AB;
						}
						case 34:
							if (num5 == 0)
							{
								num2 = 8;
								continue;
							}
							num3 = 1;
							num2 = 3;
							continue;
						case 35:
							goto IL_049F;
						case 36:
							goto IL_0838;
						case 37:
							num3 -= num4 - num5;
							num2 = 53;
							continue;
						case 38:
						{
							int quantType;
							if (quantType == 0)
							{
								num2 = 60;
								continue;
							}
							num2 = 56;
							continue;
						}
						case 39:
						{
							int num12;
							this.ᜍ.qccValue[PdfNamedAction.b("\uec80\ue282\uec84\ue986횈\ue88a", num) + num12] = newQCC;
							int quantType;
							int num18 = quantType;
							num2 = 77;
							continue;
						}
						case 40:
						{
							int num19;
							switch (num19)
							{
							case 0:
							{
								int num12;
								this.\u171B.qts.setTileCompVal(A_2, num12, PdfNamedAction.b("\uf380\ue682\uf384\ue286ﮈ\uf88a\ue48c\ued8e\ufd90\uf692", num));
								num2 = 48;
								continue;
							}
							case 1:
							{
								int num12;
								this.\u171B.qts.setTileCompVal(A_2, num12, PdfNamedAction.b("\ue580\ue682\uf784\uee86ﾈ\uee8a\ue98c", num));
								num2 = 62;
								continue;
							}
							case 2:
							{
								int num12;
								this.\u171B.qts.setTileCompVal(A_2, num12, PdfNamedAction.b("\ue480ﮂ\uf584\ue886ﲈ\ue58a\ue98c\uea8e\uf590", num));
								num2 = 47;
								continue;
							}
							default:
								num2 = 22;
								continue;
							}
							break;
						}
						case 41:
							if (num20 >= num11)
							{
								num2 = 32;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_04A4;
							default:
							{
								if (false)
								{
								}
								int num8 = (newQCC.spqcc[num5][num20] = (int)A_0.ReadByte());
								array2[num5][num20] = (num8 >> 3) & 31;
								num20++;
								num2 = 45;
								continue;
							}
							}
							break;
						case 42:
							goto IL_080A;
						case 43:
							num2 = 63;
							continue;
						case 44:
							if (!A_1)
							{
								num2 = 43;
								continue;
							}
							num2 = 27;
							continue;
						case 45:
							goto IL_035C;
						case 46:
							goto IL_0988;
						case 47:
							goto IL_043B;
						case 48:
							goto IL_043B;
						case 49:
							goto IL_035C;
						case 50:
							goto IL_043B;
						case 51:
						{
							int num12;
							num17 = (int)this.\u171B.dls.getCompDef(num12);
							goto IL_09AB;
						}
						case 52:
						{
							if (A_1)
							{
								num2 = 39;
								continue;
							}
							int num12;
							this.ᜍ.qccValue[string.Concat(new object[]
							{
								PdfNamedAction.b("\uf580", num),
								A_2,
								PdfNamedAction.b("\ude80\ue082", num),
								num12
							})] = newQCC;
							int quantType;
							int num19 = quantType;
							num2 = 40;
							continue;
						}
						case 53:
							goto IL_05A6;
						case 54:
							newQCC.spqcc = array3;
							num5 = 0;
							num2 = 66;
							continue;
						case 55:
							goto IL_0B09;
						case 56:
						{
							int quantType;
							if (quantType != 1)
							{
								num2 = 15;
								continue;
							}
							num2 = 14;
							continue;
						}
						case 57:
							newQCC.spqcc = array4;
							num9 = 0;
							num2 = 13;
							continue;
						case 58:
						{
							if (this.\u1718 < 257)
							{
								num2 = 31;
								continue;
							}
							int num12 = (newQCC.cqcc = (int)A_0.ReadUInt16());
							num2 = 25;
							continue;
						}
						case 59:
							if (num21 >= num4 + 1)
							{
								num2 = 54;
								continue;
							}
							array3[num21] = new int[4];
							num21++;
							num2 = 16;
							continue;
						case 60:
							num2 = 20;
							continue;
						case 61:
							if (num9 == 0)
							{
								num2 = 30;
								continue;
							}
							num13 = 1;
							num2 = 10;
							continue;
						case 62:
							goto IL_043B;
						case 63:
						{
							int num12;
							num15 = (int)this.\u171B.dls.getTileCompVal(A_2, num12);
							goto IL_04FC;
						}
						case 64:
							goto IL_0AA8;
						case 65:
							goto IL_0988;
						case 66:
							goto IL_08D8;
						case 67:
							goto IL_0B09;
						case 68:
							num2 = 76;
							continue;
						case 69:
							goto IL_05F1;
						case 70:
							goto IL_04A4;
						case 71:
						{
							if (A_1)
							{
								num2 = 9;
								continue;
							}
							int num12;
							this.\u171B.qsss.setTileCompVal(A_2, num12, stdDequantizerParams);
							int numGuardBits;
							this.\u171B.gbs.setTileCompVal(A_2, num12, numGuardBits);
							num2 = 23;
							continue;
						}
						case 72:
							num13 -= num14 - num9;
							num2 = 1;
							continue;
						case 73:
							if (num5 > num4)
							{
								num2 = 5;
								continue;
							}
							num2 = 34;
							continue;
						case 74:
							if (num22 >= num14 + 1)
							{
								num2 = 57;
								continue;
							}
							array4[num22] = new int[4];
							num22++;
							num2 = 0;
							continue;
						case 75:
						{
							int num12;
							if (num12 >= this.\u1718)
							{
								num2 = 19;
								continue;
							}
							newQCC.sqcc = (int)A_0.ReadByte();
							int numGuardBits = newQCC.NumGuardBits;
							int quantType = newQCC.QuantType;
							num2 = 52;
							continue;
						}
						case 76:
							goto IL_08B8;
						case 77:
						{
							int num18;
							switch (num18)
							{
							case 0:
							{
								int num12;
								this.\u171B.qts.setCompDef(num12, PdfNamedAction.b("\uf380\ue682\uf384\ue286ﮈ\uf88a\ue48c\ued8e\ufd90\uf692", num));
								num2 = 6;
								continue;
							}
							case 1:
							{
								int num12;
								this.\u171B.qts.setCompDef(num12, PdfNamedAction.b("\ue580\ue682\uf784\uee86ﾈ\uee8a\ue98c", num));
								num2 = 21;
								continue;
							}
							case 2:
							{
								int num12;
								this.\u171B.qts.setCompDef(num12, PdfNamedAction.b("\ue480ﮂ\uf584\ue886ﲈ\ue58a\ue98c\uea8e\uf590", num));
								num2 = 50;
								continue;
							}
							default:
								num2 = 68;
								continue;
							}
							break;
						}
						}
						break;
						IL_035C:
						num2 = 41;
						continue;
						IL_043B:
						stdDequantizerParams = new StdDequantizerParams();
						num2 = 38;
						continue;
						IL_04A4:
						num2 = 74;
						continue;
						IL_04FC:
						num14 = num15;
						array = (stdDequantizerParams.nStep = new float[num14 + 1][]);
						array2 = (stdDequantizerParams.exp = new int[num14 + 1][]);
						array4 = new int[num14 + 1][];
						num22 = 0;
						num2 = 70;
						continue;
						IL_05A6:
						num10 = 1 << (num3 - 1 << 1);
						num11 = 1 << (num3 << 1);
						num2 = 69;
						continue;
						IL_05F1:
						array2[num5] = new int[num11];
						num20 = num10;
						num2 = 49;
						continue;
						IL_06C6:
						num2 = 75;
						continue;
						IL_080F:
						num16 = 1 << (num13 - 1 << 1);
						num7 = 1 << (num13 << 1);
						num2 = 67;
						continue;
						IL_0838:
						num2 = 59;
						continue;
						IL_08D8:
						num2 = 73;
						continue;
						IL_0988:
						num2 = 71;
						continue;
						IL_09AB:
						num4 = num17;
						array2 = (stdDequantizerParams.exp = new int[num4 + 1][]);
						array3 = new int[num4 + 1][];
						num21 = 0;
						num2 = 36;
						continue;
						IL_0A6E:
						num2 = 28;
						continue;
						IL_0AA8:
						num2 = 4;
						continue;
						IL_0B09:
						array2[num9] = new int[num7];
						array[num9] = new float[num7];
						num6 = num16;
						num2 = 18;
					}
				}
				IL_01DD:
				goto IL_0B57;
				IL_049F:
				throw new CorruptedCodestreamException(PdfNamedAction.b("풀\ued82\uee84\ue986\ue688ﲊ\ue38c꾎ﺐ\ue192떔\ue296\uf798\ue89a\ue89c\uef9e토첢\ud7a4펦첨쾪趬\udeae쒰튲\udbb4쎶킸솺\udcbc쮾\ua8c0곂ꯄ\ue7c6뫈뿊듌ꏎ듐\uf3d2볔맖律裚곜볞藠쏢菤軦賨蟪觬쏮퇰ꋲ뛴돶\ud9f8雺鳼跾樀昂眄⬆⤈昊氌明缐㌒純爖砘缚砜洞", num));
				IL_06EA:
				throw new CorruptedCodestreamException(PdfNamedAction.b("좀\ued82\uf384\ue686\ue588\ue28a\ue98c꾎\uf290ﲒ\uf894\ue796\uf698\uf59a\uf89c\uf19e햠莢첤즦춨캪햬辮\ud8b0\uddb2閴\ue6b6視\uf8ba鶼튾ꃀ뇂껄ꋆ믈", num));
				IL_080A:
				goto IL_0B57;
				IL_08B8:
				throw new CorruptedCodestreamException(PdfNamedAction.b("풀\ued82\uee84\ue986\ue688ﲊ\ue38c꾎ﺐ\ue192떔\ue296\uf798\ue89a\ue89c\uef9e토첢\ud7a4펦첨쾪趬\udeae쒰튲\udbb4쎶킸솺\udcbc쮾\ua8c0곂ꯄ\ue7c6뫈뿊듌ꏎ듐\uf3d2볔맖律裚곜볞藠쏢菤軦賨蟪觬쏮퇰ꋲ뛴돶\ud9f8雺鳼跾樀昂眄⬆⤈昊氌明缐㌒純爖砘缚砜洞", num));
				IL_0B57:
				this.checkMarkerLength(A_0, PdfNamedAction.b("킀삂욄Ꞇ\ue488\uea8aﾌ\ue48e\uf490\ue192", num));
				return;
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00060F78 File Offset: 0x0005FF78
		private void ᜃ(BinaryReader A_0, bool A_1, int A_2, int A_3)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				HeaderInfo.COD newCOD;
				int num7;
				int num11;
				SynWTFilter[][] array5;
				for (;;)
				{
					newCOD = this.ᜍ.NewCOD;
					newCOD.lcod = (int)A_0.ReadUInt16();
					int num2 = (newCOD.scod = (int)A_0.ReadByte());
					int num3 = 77;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_046F;
						case 1:
							goto IL_075F;
						case 2:
							if (A_1)
							{
								num3 = 76;
								continue;
							}
							this.ᜍ.codValue[PdfNamedAction.b("\ue590", num) + A_2] = newCOD;
							num3 = 82;
							continue;
						case 3:
							this.\u171B.sops.setDefault(PdfNamedAction.b("\ue590\ue192\ue094\uf296", num).ToUpper().Equals(PdfNamedAction.b("얐솒삔튖", num)));
							num2 &= -3;
							num3 = 67;
							continue;
						case 4:
							goto IL_038E;
						case 5:
						{
							ArrayList[] array;
							this.\u171B.pss.setDefault(array);
							num3 = 60;
							continue;
						}
						case 6:
							if (true)
							{
							}
							num3 = 18;
							continue;
						case 7:
							if ((num2 & 24) != 0)
							{
								num3 = 57;
								continue;
							}
							goto IL_0719;
						case 8:
							if (this.\u1719 == 0)
							{
								num3 = 38;
								continue;
							}
							goto IL_0D7A;
						case 9:
							goto IL_0340;
						case 10:
							this.\u171B.sops.setTileDef(A_2, PdfNamedAction.b("\ue590\ue192\ue094\uf296", num).ToUpper().Equals(PdfNamedAction.b("얐솒삔튖", num)));
							num2 &= -3;
							num3 = 29;
							continue;
						case 11:
							goto IL_0616;
						case 12:
						{
							int num5;
							int num4 = 1 << (num5 & 15);
							ArrayList[] array;
							array[0].Add(num4);
							int num6 = 1 << ((num5 & 240) >> 4);
							array[1].Add(num6);
							num3 = 49;
							continue;
						}
						case 13:
							goto IL_0525;
						case 14:
						{
							if (!this.\u171C)
							{
								num3 = 12;
								continue;
							}
							newCOD.spcod_ps = new int[num7 + 1];
							int num8 = num7;
							num3 = 9;
							continue;
						}
						case 15:
							goto IL_0430;
						case 16:
							this.\u171B.ephs.setDefault(PdfNamedAction.b("\ue590\ue192\ue094\uf296", num).ToUpper().Equals(PdfNamedAction.b("얐솒삔튖", num)));
							num2 &= -5;
							num3 = 13;
							continue;
						case 17:
							if (this.\u1719 == 1)
							{
								num3 = 11;
								continue;
							}
							goto IL_0A07;
						case 18:
							if ((num2 & 4) != 0)
							{
								num3 = 16;
								continue;
							}
							this.\u171B.ephs.setDefault(PdfNamedAction.b("\uf790\uf292璉\ue496ﲘ", num).ToUpper().Equals(PdfNamedAction.b("얐솒삔튖", num)));
							num3 = 65;
							continue;
						case 19:
							goto IL_0AD6;
						case 20:
							goto IL_027E;
						case 21:
							goto IL_0CA2;
						case 22:
							num3 = 64;
							continue;
						case 23:
							if ((num2 & 4) != 0)
							{
								num3 = 58;
								continue;
							}
							this.\u171B.ephs.setTileDef(A_2, PdfNamedAction.b("\uf790\uf292璉\ue496ﲘ", num).ToUpper().Equals(PdfNamedAction.b("얐솒삔튖", num)));
							num3 = 80;
							continue;
						case 24:
							num3 = 8;
							continue;
						case 25:
							num3 = 47;
							continue;
						case 26:
						{
							int num8;
							if (num8 < 0)
							{
								num3 = 44;
								continue;
							}
							int num5 = (newCOD.spcod_ps[num7 - num8] = (int)A_0.ReadByte());
							int num9 = 1 << (num5 & 15);
							ArrayList[] array;
							array[0].Insert(0, num9);
							int num10 = 1 << ((num5 & 240) >> 4);
							array[1].Insert(0, num10);
							num8--;
							num3 = 33;
							continue;
						}
						case 27:
							num3 = 37;
							continue;
						case 28:
							if (newCOD.sgcod_nl > 65535)
							{
								num3 = 4;
								continue;
							}
							newCOD.sgcod_mct = (int)A_0.ReadByte();
							num7 = (newCOD.spcod_ndl = (int)A_0.ReadByte());
							num3 = 83;
							continue;
						case 29:
							goto IL_08F6;
						case 30:
							goto IL_0A02;
						case 31:
							goto IL_0CE0;
						case 32:
							goto IL_0764;
						case 33:
							goto IL_0340;
						case 34:
							num3 = 50;
							continue;
						case 35:
							this.\u171C = true;
							num2 &= -2;
							num3 = 32;
							continue;
						case 36:
							goto IL_0BB2;
						case 37:
							if (this.\u171A == 1)
							{
								num3 = 1;
								continue;
							}
							goto IL_0C43;
						case 38:
							goto IL_064F;
						case 39:
							if (newCOD.sgcod_nl > 0)
							{
								num3 = 52;
								continue;
							}
							goto IL_0BCB;
						case 40:
						{
							if (A_1)
							{
								num3 = 73;
								continue;
							}
							int[] array2;
							this.\u171B.cblks.setTileDef(A_2, array2);
							num3 = 20;
							continue;
						}
						case 41:
							goto IL_0525;
						case 42:
							if ((num2 & 2) != 0)
							{
								num3 = 3;
								continue;
							}
							this.\u171B.sops.setDefault(PdfNamedAction.b("\uf790\uf292璉\ue496ﲘ", num).ToUpper().Equals(PdfNamedAction.b("얐솒삔튖", num)));
							num3 = 85;
							continue;
						case 43:
							goto IL_0719;
						case 44:
							goto IL_0AFD;
						case 45:
							if (A_1)
							{
								num3 = 70;
								continue;
							}
							goto IL_0E4F;
						case 46:
							num3 = 56;
							continue;
						case 47:
						{
							int[] array2;
							if (array2[1] > StdEntropyCoderOptions.MAX_CB_DIM)
							{
								num3 = 31;
								continue;
							}
							num3 = 72;
							continue;
						}
						case 48:
							num3 = 75;
							continue;
						case 49:
							goto IL_0AFD;
						case 50:
							if (this.\u171A != -1)
							{
								num3 = 46;
								continue;
							}
							goto IL_0C5B;
						case 51:
							if ((num2 & 8) != 0)
							{
								num3 = 22;
								continue;
							}
							num3 = 79;
							continue;
						case 52:
							num3 = 28;
							continue;
						case 53:
						{
							if (A_1)
							{
								num3 = 5;
								continue;
							}
							ArrayList[] array;
							this.\u171B.pss.setTileDef(A_2, array);
							num3 = 15;
							continue;
						}
						case 54:
							goto IL_0215;
						case 55:
							num3 = 17;
							continue;
						case 56:
							if (this.\u171A == 0)
							{
								num3 = 21;
								continue;
							}
							goto IL_0C5B;
						case 57:
							FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("튐ﲒ\uf194\uf296뒘連\uf19c\uf09e슠좢薤\ud7a6좨\ud9aa\ud9ac욮얰\udab2\udab4\ud9b6馸풺쾼횾ꛀꫂꯄ\ue7c6귈ꋊꯌ\ua9ce듐ꇒ냔맖귘ﯚ믜귞軠転엤쿦\ud9e8쟪\uddec웮\udff0폲ꇴ鿶郸裺\uddfc雾爀⌂愄戆漈戊挌樎甐㌒簔礖㤘儚䴜娞映\u0322ᜤᜦ\u1928ᬪബ弮倰䄲䄴᜶ସ\u1b3a尼儾╀捂⡄♆え歊⍌⁎═獒㝔㉖祘⡚⡜⽞ᅠ\u0c62ᝤ፦౨ཪ䵬൮ࡰ卲ᑴ᭶ᕸ孺㝼⽾쒀쒂ꖄ떆릈뮊붌꾎\uf590\uf692\uf694\uf896ﶘﺚ\uef9c\uec9e辠", num));
							num3 = 43;
							continue;
						case 58:
							this.\u171B.ephs.setTileDef(A_2, PdfNamedAction.b("\ue590\ue192\ue094\uf296", num).ToUpper().Equals(PdfNamedAction.b("얐솒삔튖", num)));
							num2 &= -5;
							num3 = 41;
							continue;
						case 59:
						{
							int[] array2;
							if (array2[1] >= StdEntropyCoderOptions.MIN_CB_DIM)
							{
								num3 = 25;
								continue;
							}
							goto IL_0C2B;
						}
						case 60:
							goto IL_0430;
						case 61:
							goto IL_0764;
						case 62:
						{
							int[] array2;
							if (array2[0] >= StdEntropyCoderOptions.MIN_CB_DIM)
							{
								num3 = 48;
								continue;
							}
							goto IL_0328;
						}
						case 63:
							if (this.\u171A != -1)
							{
								num3 = 27;
								continue;
							}
							goto IL_0C43;
						case 64:
							if (this.\u1719 != -1)
							{
								num3 = 24;
								continue;
							}
							goto IL_0D7A;
						case 65:
							goto IL_0525;
						case 66:
						{
							if ((num11 & ~((StdEntropyCoderOptions.OPT_BYPASS | StdEntropyCoderOptions.OPT_RESET_MQ | StdEntropyCoderOptions.OPT_TERM_PASS | StdEntropyCoderOptions.OPT_VERT_STR_CAUSAL | StdEntropyCoderOptions.OPT_PRED_TERM | StdEntropyCoderOptions.OPT_SEG_SYMBOLS) != 0)) != 0)
							{
								num3 = 81;
								continue;
							}
							SynWTFilter[] array3 = new SynWTFilter[1];
							SynWTFilter[] array4 = new SynWTFilter[1];
							array3[0] = this.ᜀ(A_0, newCOD.spcod_t);
							array4[0] = array3[0];
							array5 = new SynWTFilter[][] { array3, array4 };
							ArrayList[] array = new ArrayList[]
							{
								ArrayList.Synchronized(new ArrayList(10)),
								ArrayList.Synchronized(new ArrayList(10))
							};
							int num5 = 65535;
							num3 = 14;
							continue;
						}
						case 67:
							goto IL_08F6;
						case 68:
							goto IL_08F6;
						case 69:
							goto IL_0215;
						case 70:
							goto IL_046A;
						case 71:
							goto IL_046F;
						case 72:
						{
							int[] array2;
							if (array2[0] * array2[1] > StdEntropyCoderOptions.MAX_CB_AREA)
							{
								num3 = 19;
								continue;
							}
							num3 = 40;
							continue;
						}
						case 73:
						{
							int[] array2;
							this.\u171B.cblks.setDefault(array2);
							num3 = 78;
							continue;
						}
						case 74:
							if ((num2 & 16) != 0)
							{
								num3 = 34;
								continue;
							}
							num3 = 63;
							continue;
						case 75:
						{
							int[] array2;
							if (array2[0] > StdEntropyCoderOptions.MAX_CB_DIM)
							{
								num3 = 30;
								continue;
							}
							newCOD.spcod_ch = (int)A_0.ReadByte();
							array2[1] = 1 << newCOD.spcod_ch + 2;
							num3 = 59;
							continue;
						}
						case 76:
							goto IL_0E0A;
						case 77:
							if ((num2 & 1) != 0)
							{
								num3 = 35;
								continue;
							}
							this.\u171C = false;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0E0A;
							default:
								if (false)
								{
								}
								num3 = 61;
								continue;
							}
							break;
						case 78:
							goto IL_027E;
						case 79:
							if (this.\u1719 != -1)
							{
								num3 = 55;
								continue;
							}
							goto IL_0A07;
						case 80:
							goto IL_0525;
						case 81:
							goto IL_02D6;
						case 82:
							if ((num2 & 2) != 0)
							{
								num3 = 10;
								continue;
							}
							this.\u171B.sops.setTileDef(A_2, PdfNamedAction.b("\uf790\uf292璉\ue496ﲘ", num).ToUpper().Equals(PdfNamedAction.b("얐솒삔튖", num)));
							num3 = 68;
							continue;
						case 83:
						{
							if (num7 > 32)
							{
								num3 = 36;
								continue;
							}
							int[] array2 = new int[2];
							newCOD.spcod_cw = (int)A_0.ReadByte();
							array2[0] = 1 << newCOD.spcod_cw + 2;
							num3 = 62;
							continue;
						}
						case 84:
							if (A_1)
							{
								num3 = 6;
								continue;
							}
							num3 = 23;
							continue;
						case 85:
							goto IL_08F6;
						}
						break;
						IL_0215:
						newCOD.sgcod_po = (int)A_0.ReadByte();
						newCOD.sgcod_nl = (int)A_0.ReadUInt16();
						num3 = 39;
						continue;
						IL_027E:
						num11 = (newCOD.spcod_cs = (int)A_0.ReadByte());
						num3 = 66;
						continue;
						IL_0340:
						num3 = 26;
						continue;
						IL_0430:
						this.\u171C = true;
						this.checkMarkerLength(A_0, PdfNamedAction.b("튐\udc92톔랖\uf498漢\uef9c\uf49e쒠톢", num));
						num3 = 45;
						continue;
						IL_046F:
						num3 = 74;
						continue;
						IL_0525:
						num3 = 7;
						continue;
						IL_0719:
						num3 = 51;
						continue;
						IL_0764:
						num3 = 2;
						continue;
						IL_08F6:
						num3 = 84;
						continue;
						IL_0A07:
						this.\u1719 = 0;
						num3 = 71;
						continue;
						IL_0AFD:
						num3 = 53;
						continue;
						IL_0C43:
						this.\u171A = 0;
						num3 = 69;
						continue;
						IL_0C5B:
						this.\u171A = 1;
						num2 &= -17;
						num3 = 54;
						continue;
						IL_0D7A:
						this.\u1719 = 1;
						num2 &= -9;
						num3 = 0;
						continue;
						IL_0E0A:
						this.ᜍ.codValue[PdfNamedAction.b("ﲐ\uf292ﲔ練", num)] = newCOD;
						num3 = 42;
					}
				}
				IL_02D6:
				throw new CorruptedCodestreamException(PdfNamedAction.b("쒐ﶒﺔ練\uf698\uec9a\uf39c뾞莠삢쪤쎦첨蚪쾬쎮\udeb0킲\udeb4鞶쪸쾺쒼펾꓀\ue1c2\ue5c4껆ꟈ\uebca黌鿎닐볒뇔\uf7d6뿘닚룜돞藠쿢엤ꓦꛨ꿪췬苮郰臲黴鋶诸쇺\uddfc쿾礀", num) + Convert.ToString(num11, 16));
				IL_0328:
				string text = PdfNamedAction.b("\udf90ﲒﮔ몖\uef98漢\uf19c\uf69e얠莢욤좦춨캪肬춮\uddb0\udcb2횴\udcb6馸첺풼\udbbe뗀ꯂ\ue5c4껆ꟈ\uebca黌鿎닐볒뇔\uf7d6뿘닚룜돞藠쿢엤ꓦꛨ꿪췬苮郰臲黴鋶诸", num);
				throw new CorruptedCodestreamException(text);
				IL_038E:
				goto IL_0BCB;
				IL_046A:
				this.\u171B.wfs.setDefault(array5);
				this.\u171B.dls.setDefault(num7);
				this.\u171B.ecopts.setDefault(num11);
				this.\u171B.cts.setDefault(newCOD.sgcod_mct);
				this.\u171B.nls.setDefault(newCOD.sgcod_nl);
				this.\u171B.pos.setDefault(newCOD.sgcod_po);
				return;
				IL_0616:
				throw new ArgumentException(PdfNamedAction.b("튐ﲒ\uf194\uf296뒘連\uf19c\uf09e슠좢薤\ud7a6좨\ud9aa\ud9ac욮얰\udab2\udab4\ud9b6馸풺쾼횾ꛀꫂꯄ\ue7c6믈껊꧌\uaace럐뫒믔닖뷘ﯚ드뇞쇠跢胤郦짨\ua8eaꋬ\uabee퇰黲铴藶鋸黺迼\udffe爀昂戄樆氈攊礌ℎㄐ崒稔挖㤘栚栜漞儠䰢圤匦䰨伪ബ䴮䠰ጲ缴紶ସ\u0b3a\u0d3c\u0f3e", num));
				IL_064F:
				throw new ArgumentException(PdfNamedAction.b("튐ﲒ\uf194\uf296뒘連\uf19c\uf09e슠좢薤\ud7a6좨\ud9aa\ud9ac욮얰\udab2\udab4\ud9b6馸풺쾼횾ꛀꫂꯄ\ue7c6믈껊꧌\uaace럐뫒믔닖뷘ﯚ드뇞쇠跢胤郦짨\ua8eaꋬ\uabee퇰黲铴藶鋸黺迼\udffe爀昂戄樆氈攊礌ℎㄐ崒稔挖㤘栚栜漞儠䰢圤匦䰨伪ബ䴮䠰ጲ缴紶ସ\u0b3a\u0d3c\u0f3e", num));
				IL_075F:
				throw new ArgumentException(PdfNamedAction.b("튐ﲒ\uf194\uf296뒘連\uf19c\uf09e슠좢薤\ud7a6좨\ud9aa\ud9ac욮얰\udab2\udab4\ud9b6馸풺쾼횾ꛀꫂꯄ\ue7c6믈껊꧌\uaace럐뫒믔닖뷘ﯚ드뇞쇠跢胤郦짨\ua8eaꋬ\uabee퇰黲铴藶鋸黺迼\udffe爀昂戄樆氈攊礌ℎㄐ崒稔挖㤘栚栜漞儠䰢圤匦䰨伪ബ䴮䠰ጲ缴紶ସ\u0b3a\u0d3c\u0f3e", num));
				IL_0A02:
				goto IL_0328;
				IL_0AD6:
				text = PdfNamedAction.b("\udf90ﲒﮔ몖\uef98漢\uf19c\uf69e얠莢욤좦춨캪肬춮\uddb0\udcb2횴\udcb6馸\udaba쾼\udabeꃀ\ue3c2계꧆\ue9c8飊鷌곎뻐럒\uf5d4뇖냘뻚뇜믞췠쏢ꛤ\ua8e6귨쯪胬軮菰飲郴藶", num);
				throw new CorruptedCodestreamException(text);
				IL_0BB2:
				throw new CorruptedCodestreamException(PdfNamedAction.b("\udf90\ue692\uf894\uf596ﲘ\ue99a붜\uf09e잠莢솤슦쪨쒪사\udfae\udeb0삲\udcb4쎶킸풺펼龾귀ꛂ도ꋆꗈ룊\uedccꃎꓐ\ua7d2\uf5d4룖뿘ﯚ꿜뻞迠蓢胤\udde6짨\udbea샬싮싰쇲", num));
				IL_0BCB:
				throw new CorruptedCodestreamException(PdfNamedAction.b("\udf90\ue692\uf894\uf596ﲘ\ue99a붜\uf09e잠莢즤욦킨캪\udfac\udcae醰\udcb2살쎶馸풺\udbbc龾돀ꋂꯄꃆ곈\uf1ca\uedccﻎﳐﻒ\ue3d4\ue2d6\uecd8\ue8da\ue8dc", num));
				IL_0C2B:
				text = PdfNamedAction.b("\udf90ﲒﮔ몖\uef98漢\uf19c\uf69e얠莢욤좦춨캪肬춮\uddb0\udcb2횴\udcb6馸펺\ud8bc횾ꛀꯂ뇄\ue7c6ꃈꗊ\uedcc鳎臐냒뫔돖律뷚드뫞跠蟢짤쟦ꫨꓪꧬ쿮鳰鋲蟴鳶鳸觺", num);
				throw new CorruptedCodestreamException(text);
				IL_0CA2:
				throw new ArgumentException(PdfNamedAction.b("튐ﲒ\uf194\uf296뒘連\uf19c\uf09e슠좢薤\ud7a6좨\ud9aa\ud9ac욮얰\udab2\udab4\ud9b6馸풺쾼횾ꛀꫂꯄ\ue7c6믈껊꧌\uaace럐뫒믔닖뷘ﯚ드뇞쇠跢胤郦짨\ua8eaꋬ\uabee퇰黲铴藶鋸黺迼\udffe爀昂戄樆氈攊礌ℎㄐ崒稔挖㤘栚栜漞儠䰢圤匦䰨伪ബ䴮䠰ጲ缴紶ସ\u0b3a\u0d3c\u0f3e", num));
				IL_0CE0:
				goto IL_0C2B;
				IL_0E4F:
				this.\u171B.wfs.setTileDef(A_2, array5);
				this.\u171B.dls.setTileDef(A_2, num7);
				this.\u171B.ecopts.setTileDef(A_2, num11);
				this.\u171B.cts.setTileDef(A_2, newCOD.sgcod_mct);
				this.\u171B.nls.setTileDef(A_2, newCOD.sgcod_nl);
				this.\u171B.pos.setTileDef(A_2, newCOD.sgcod_po);
				return;
			}
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00061E70 File Offset: 0x00060E70
		private void ᜂ(BinaryReader A_0, bool A_1, int A_2, int A_3)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				HeaderInfo.COC newCOC;
				int num3;
				SynWTFilter[][] array4;
				int num5;
				int num12;
				for (;;)
				{
					newCOC = this.ᜍ.NewCOC;
					newCOC.lcoc = (int)A_0.ReadUInt16();
					int num2 = 36;
					for (;;)
					{
						int[] array;
						switch (num2)
						{
						case 0:
							if (array[0] > StdEntropyCoderOptions.MAX_CB_DIM)
							{
								num2 = 7;
								continue;
							}
							newCOC.spcoc_ch = (int)A_0.ReadByte();
							array[1] = 1 << newCOC.spcoc_ch + 2;
							num2 = 28;
							continue;
						case 1:
						{
							if ((num3 & ~((StdEntropyCoderOptions.OPT_BYPASS | StdEntropyCoderOptions.OPT_RESET_MQ | StdEntropyCoderOptions.OPT_TERM_PASS | StdEntropyCoderOptions.OPT_VERT_STR_CAUSAL | StdEntropyCoderOptions.OPT_PRED_TERM | StdEntropyCoderOptions.OPT_SEG_SYMBOLS) != 0)) != 0)
							{
								num2 = 15;
								continue;
							}
							SynWTFilter[] array2 = new SynWTFilter[1];
							SynWTFilter[] array3 = new SynWTFilter[1];
							array2[0] = this.ᜀ(A_0, newCOC.spcoc_t);
							array3[0] = array2[0];
							array4 = new SynWTFilter[][] { array2, array3 };
							ArrayList[] array5 = new ArrayList[]
							{
								ArrayList.Synchronized(new ArrayList(10)),
								ArrayList.Synchronized(new ArrayList(10))
							};
							int num4 = 65535;
							num2 = 31;
							continue;
						}
						case 2:
						{
							ArrayList[] array5;
							this.\u171B.pss.setCompDef(num5, array5);
							num2 = 20;
							continue;
						}
						case 3:
							if (array[0] >= StdEntropyCoderOptions.MIN_CB_DIM)
							{
								num2 = 11;
								continue;
							}
							goto IL_0446;
						case 4:
							goto IL_04EE;
						case 5:
						{
							int num4;
							int num6 = 1 << (num4 & 15);
							ArrayList[] array5;
							array5[0].Add(num6);
							int num7 = 1 << ((num4 & 240) >> 4);
							array5[1].Add(num7);
							num2 = 32;
							continue;
						}
						case 6:
							num2 = 35;
							continue;
						case 7:
							goto IL_0595;
						case 8:
							goto IL_0733;
						case 9:
						{
							if (A_1)
							{
								num2 = 2;
								continue;
							}
							ArrayList[] array5;
							this.\u171B.pss.setTileCompVal(A_2, num5, array5);
							num2 = 14;
							continue;
						}
						case 10:
						{
							this.\u171C = true;
							int num8;
							num8 &= -2;
							num2 = 37;
							continue;
						}
						case 11:
							num2 = 0;
							continue;
						case 12:
							goto IL_03BF;
						case 13:
						{
							int num8;
							if ((num8 & 1) != 0)
							{
								num2 = 10;
								continue;
							}
							this.\u171C = false;
							num2 = 16;
							continue;
						}
						case 14:
							goto IL_06FC;
						case 15:
							goto IL_054E;
						case 16:
							goto IL_02A1;
						case 17:
							num5 = (newCOC.ccoc = (int)A_0.ReadByte());
							num2 = 27;
							continue;
						case 18:
							goto IL_04E9;
						case 19:
						{
							int num9;
							if (num9 < 0)
							{
								num2 = 23;
								continue;
							}
							int num4 = (newCOC.spcoc_ps[num9] = (int)A_0.ReadByte());
							int num10 = 1 << (num4 & 15);
							ArrayList[] array5;
							array5[0].Insert(0, num10);
							int num11 = 1 << ((num4 & 240) >> 4);
							array5[1].Insert(0, num11);
							num9--;
							num2 = 34;
							continue;
						}
						case 20:
							goto IL_06FC;
						case 21:
							goto IL_059A;
						case 22:
							if (array[0] * array[1] > StdEntropyCoderOptions.MAX_CB_AREA)
							{
								num2 = 18;
								continue;
							}
							num2 = 30;
							continue;
						case 23:
							goto IL_045E;
						case 24:
							this.\u171B.cblks.setCompDef(num5, array);
							num2 = 38;
							continue;
						case 25:
							if (A_1)
							{
								num2 = 8;
								continue;
							}
							goto IL_0738;
						case 26:
							goto IL_0192;
						case 27:
							goto IL_059A;
						case 28:
							if (array[1] >= StdEntropyCoderOptions.MIN_CB_DIM)
							{
								num2 = 6;
								continue;
							}
							goto IL_04A6;
						case 29:
						{
							if (num5 >= this.\u1718)
							{
								num2 = 33;
								continue;
							}
							int num8 = (newCOC.scoc = (int)A_0.ReadByte());
							if (true)
							{
							}
							num2 = 13;
							continue;
						}
						case 30:
							if (A_1)
							{
								num2 = 24;
								continue;
							}
							this.\u171B.cblks.setTileCompVal(A_2, num5, array);
							num2 = 4;
							continue;
						case 31:
						{
							if (!this.\u171C)
							{
								num2 = 5;
								continue;
							}
							newCOC.spcoc_ps = new int[num12 + 1];
							int num9 = num12;
							num2 = 26;
							continue;
						}
						case 32:
							goto IL_045E;
						case 33:
							goto IL_05BE;
						case 34:
							goto IL_0192;
						case 35:
							if (array[1] > StdEntropyCoderOptions.MAX_CB_DIM)
							{
								num2 = 12;
								continue;
							}
							num2 = 22;
							continue;
						case 36:
							if (this.\u1718 < 257)
							{
								num2 = 17;
								continue;
							}
							num5 = (newCOC.ccoc = (int)A_0.ReadUInt16());
							num2 = 21;
							continue;
						case 37:
							goto IL_02A1;
						case 38:
							goto IL_04EE;
						}
						break;
						IL_0192:
						num2 = 19;
						continue;
						IL_02A1:
						num12 = (newCOC.spcoc_ndl = (int)A_0.ReadByte());
						array = new int[2];
						newCOC.spcoc_cw = (int)A_0.ReadByte();
						array[0] = 1 << newCOC.spcoc_cw + 2;
						num2 = 3;
						continue;
						IL_045E:
						num2 = 9;
						continue;
						IL_04EE:
						num3 = (newCOC.spcoc_cs = (int)A_0.ReadByte());
						num2 = 1;
						continue;
						IL_059A:
						num2 = 29;
						continue;
						IL_06FC:
						this.\u171C = true;
						this.checkMarkerLength(A_0, PdfNamedAction.b("슀첂솄Ꞇ\ue488\uea8aﾌ\ue48e\uf490\ue192", num));
						num2 = 25;
					}
				}
				IL_03BF:
				goto IL_04A6;
				IL_0446:
				string text = PdfNamedAction.b("쾀\uec82\ueb84ꪆﾈ\uea8a\ue18c\ue68e\uf590뎒\uf694\uf896ﶘﺚ난ﶞ춠첢욤첦覨\udcaa쒬쮮얰\udbb2閴\udeb6ힸ鮺\ueebc\uefbeꋀ곂ꇄ\ue7c6꿈ꋊ\ua8ccꏎ뗐ￒ\uf5d4铖雘飚\ufddc닞胠釢軤苦鯨", num);
				throw new CorruptedCodestreamException(text);
				IL_04A6:
				text = PdfNamedAction.b("쾀\uec82\ueb84ꪆﾈ\uea8a\ue18c\ue68e\uf590뎒\uf694\uf896ﶘﺚ난ﶞ춠첢욤첦覨쎪좬욮횰\udbb2솴鞶킸햺鶼\uecbe釀ꃂ\uaac4ꏆ\ue9c8귊\ua4cc\uaace뷐럒倫\uf7d6高铚黜\uffde賠苢韤賦賨駪", num);
				throw new CorruptedCodestreamException(text);
				IL_04E9:
				text = PdfNamedAction.b("쾀\uec82\ueb84ꪆﾈ\uea8a\ue18c\ue68e\uf590뎒\uf694\uf896ﶘﺚ난ﶞ춠첢욤첦覨쪪\udfac쪮킰鎲\udcb4\ud9b6馸\ue8ba\uedbc\udcbe껀Ꟃ\ue5c4ꇆꃈ껊ꇌꯎ\ufdd0\uf3d2雔飖高ﯚ냜뻞鏠裢胤闦", num);
				throw new CorruptedCodestreamException(text);
				IL_054E:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0595:
					goto IL_0446;
				default:
					if (false)
					{
					}
					throw new CorruptedCodestreamException(PdfNamedAction.b("풀\ued82\uee84\ue986\ue688ﲊ\ue38c꾎뎐\uf092杖\uf396ﲘ뚚ﾜ\uf39e캠삢캤螦쪨쒪쎬\udbae풰쮲솴閶馸튺펼龾鋀鏂ꛄ\ua8c6\uaac8\uebcaꯌꛎ듐뿒뇔ﯖ律飚鋜鳞쇠転蓤闦苨軪鿬헮퇰쏲跴", num) + Convert.ToString(num3, 16));
				}
				IL_05BE:
				throw new CorruptedCodestreamException(PdfNamedAction.b("좀\ued82\uf384\ue686\ue588\ue28a\ue98c꾎\uf290ﲒ\uf894\ue796\uf698\uf59a\uf89c\uf19e햠莢첤즦춨캪햬辮\ud8b0\uddb2閴\ue6b6視\uf8ba鶼튾ꃀ뇂껄ꋆ믈", num));
				IL_0733:
				this.ᜍ.cocValue[PdfNamedAction.b("\uec80\ue282\uec84\ue986횈\ue88a", num) + num5] = newCOC;
				this.\u171B.wfs.setCompDef(num5, array4);
				this.\u171B.dls.setCompDef(num5, num12);
				this.\u171B.ecopts.setCompDef(num5, num3);
				return;
				IL_0738:
				this.ᜍ.cocValue[string.Concat(new object[]
				{
					PdfNamedAction.b("\uf580", num),
					A_2,
					PdfNamedAction.b("\ude80\ue082", num),
					num5
				})] = newCOC;
				this.\u171B.wfs.setTileCompVal(A_2, num5, array4);
				this.\u171B.dls.setTileCompVal(A_2, num5, num12);
				this.\u171B.ecopts.setTileCompVal(A_2, num5, num3);
				return;
			}
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00062654 File Offset: 0x00061654
		private void ᜁ(BinaryReader A_0, bool A_1, int A_2, int A_3)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				int num2 = 35;
				int[][] array;
				HeaderInfo.POC poc;
				for (;;)
				{
					int num4;
					bool flag;
					int num6;
					bool flag2;
					switch (num2)
					{
					case 0:
						goto IL_04EA;
					case 1:
					{
						int num3;
						if (num3 >= num4)
						{
							num2 = 10;
							continue;
						}
						int[][] array2;
						array[num3] = array2[num3];
						int[] array3;
						array3[num3] = poc.rspoc[num3];
						int[] array4;
						array4[num3] = poc.cspoc[num3];
						int[] array5;
						array5[num3] = poc.lyepoc[num3];
						int[] array6;
						array6[num3] = poc.repoc[num3];
						int[] array7;
						array7[num3] = poc.cepoc[num3];
						int[] array8;
						array8[num3] = poc.ppoc[num3];
						num3++;
						num2 = 5;
						continue;
					}
					case 2:
						goto IL_075A;
					case 3:
					{
						if (flag)
						{
							num2 = 32;
							continue;
						}
						if (true)
						{
						}
						int num5 = (poc.cepoc[num6] = (int)A_0.ReadByte());
						num2 = 38;
						continue;
					}
					case 4:
						goto IL_0301;
					case 5:
						goto IL_075A;
					case 6:
						if (!A_1)
						{
							num2 = 9;
							continue;
						}
						goto IL_0182;
					case 7:
						goto IL_081C;
					case 8:
						if (array[num6][2] < 1)
						{
							num2 = 19;
							continue;
						}
						array[num6][3] = (poc.repoc[num6] = (int)A_0.ReadByte());
						num2 = 43;
						continue;
					case 9:
						num2 = 26;
						continue;
					case 10:
					{
						int[] array3;
						poc.rspoc = array3;
						int[] array4;
						poc.cspoc = array4;
						int[] array5;
						poc.lyepoc = array5;
						int[] array6;
						poc.repoc = array6;
						int[] array7;
						poc.cepoc = array7;
						int[] array8;
						poc.ppoc = array8;
						num2 = 20;
						continue;
					}
					case 11:
						goto IL_0201;
					case 12:
					{
						int[][] array9;
						array = array9;
						int num7;
						poc.rspoc = new int[num7];
						poc.cspoc = new int[num7];
						poc.lyepoc = new int[num7];
						poc.repoc = new int[num7];
						poc.cepoc = new int[num7];
						poc.ppoc = new int[num7];
						num2 = 0;
						continue;
					}
					case 13:
						if (flag)
						{
							num2 = 17;
							continue;
						}
						array[num6][1] = (poc.cspoc[num6] = (int)A_0.ReadByte());
						num2 = 29;
						continue;
					case 14:
						num2 = 23;
						continue;
					case 15:
					{
						int num8;
						if (num6 >= num8)
						{
							num2 = 48;
							continue;
						}
						array[num6][0] = (poc.rspoc[num6] = (int)A_0.ReadByte());
						num2 = 13;
						continue;
					}
					case 16:
						goto IL_01DE;
					case 17:
						array[num6][1] = (poc.cspoc[num6] = (int)A_0.ReadUInt16());
						num2 = 11;
						continue;
					case 18:
						if (array[num6][4] <= array[num6][1])
						{
							num2 = 7;
							continue;
						}
						array[num6][5] = (poc.ppoc[num6] = (int)A_0.ReadByte());
						num6++;
						num2 = 4;
						continue;
					case 19:
						goto IL_0241;
					case 20:
						goto IL_04EA;
					case 21:
						array[num6][4] = 0;
						num2 = 22;
						continue;
					case 22:
						goto IL_07F1;
					case 23:
						flag2 = false;
						goto IL_0821;
					case 24:
						goto IL_01DE;
					case 25:
						flag2 = true;
						goto IL_0821;
					case 26:
						if (this.ᜍ.pocValue[PdfNamedAction.b("\uf681", num) + A_2] == null)
						{
							num2 = 34;
							continue;
						}
						poc = (HeaderInfo.POC)this.ᜍ.pocValue[PdfNamedAction.b("\uf681", num) + A_2];
						num4 = poc.rspoc.Length;
						num2 = 41;
						continue;
					case 27:
						goto IL_0156;
					case 28:
					{
						int[][] array10;
						array = array10;
						int num8;
						int[] array3 = new int[num8];
						int[] array4 = new int[num8];
						int[] array5 = new int[num8];
						int[] array6 = new int[num8];
						int[] array7 = new int[num8];
						int[] array8 = new int[num8];
						int[][] array2 = (int[][])this.\u171B.pcs.getTileDef(A_2);
						int num3 = 0;
						num2 = 2;
						continue;
					}
					case 29:
						goto IL_0201;
					case 30:
						goto IL_07F1;
					case 31:
					{
						int num7 = (poc.lpoc - 2) / (5 + (flag ? 4 : 2));
						int num8 = num4 + num7;
						num2 = 47;
						continue;
					}
					case 32:
						array[num6][4] = (poc.cepoc[num6] = (int)A_0.ReadUInt16());
						num2 = 33;
						continue;
					case 33:
						goto IL_07F1;
					case 34:
						goto IL_0182;
					case 36:
						if (A_1)
						{
							num2 = 42;
							continue;
						}
						goto IL_08CE;
					case 37:
						goto IL_07C5;
					case 38:
					{
						int num5;
						if (num5 == 0)
						{
							num2 = 21;
							continue;
						}
						array[num6][4] = num5;
						num2 = 30;
						continue;
					}
					case 39:
					{
						int num8;
						int num9;
						if (num9 >= num8)
						{
							num2 = 28;
							continue;
						}
						int[][] array10;
						array10[num9] = new int[6];
						num9++;
						num2 = 24;
						continue;
					}
					case 40:
						goto IL_0301;
					case 41:
						goto IL_0156;
					case 42:
						goto IL_03CC;
					case 43:
						if (array[num6][3] <= array[num6][0])
						{
							num2 = 37;
							continue;
						}
						num2 = 3;
						continue;
					case 44:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0322;
						default:
						{
							if (false)
							{
							}
							int num7;
							int num10;
							if (num10 >= num7)
							{
								num2 = 12;
								continue;
							}
							int[][] array9;
							array9[num10] = new int[6];
							num10++;
							num2 = 45;
							continue;
						}
						}
						break;
					case 45:
						goto IL_019C;
					case 46:
					{
						int num8;
						int[][] array10 = new int[num8][];
						int num9 = 0;
						num2 = 16;
						continue;
					}
					case 47:
					{
						if (num4 != 0)
						{
							num2 = 46;
							continue;
						}
						int num7;
						int[][] array9 = new int[num7][];
						int num10 = 0;
						num2 = 49;
						continue;
					}
					case 48:
						goto IL_0322;
					case 49:
						goto IL_019C;
					}
					if (this.\u1718 < 256)
					{
						num2 = 14;
						continue;
					}
					num2 = 25;
					continue;
					IL_0156:
					poc.lpoc = (int)A_0.ReadUInt16();
					num2 = 31;
					continue;
					IL_0182:
					poc = this.ᜍ.NewPOC;
					num2 = 27;
					continue;
					IL_019C:
					num2 = 44;
					continue;
					IL_01DE:
					num2 = 39;
					continue;
					IL_0201:
					array[num6][2] = (poc.lyepoc[num6] = (int)A_0.ReadUInt16());
					num2 = 8;
					continue;
					IL_0301:
					num2 = 15;
					continue;
					IL_0322:
					this.checkMarkerLength(A_0, PdfNamedAction.b("튁쮃얅ꢇ\ue789\ued8bﲍﮏ\uf791\ue693", num));
					num2 = 36;
					continue;
					IL_04EA:
					num6 = num4;
					num2 = 40;
					continue;
					IL_075A:
					num2 = 1;
					continue;
					IL_07F1:
					num2 = 18;
					continue;
					IL_0821:
					flag = flag2;
					num4 = 0;
					num2 = 6;
				}
				IL_0241:
				throw new CorruptedCodestreamException(string.Concat(new object[]
				{
					PdfNamedAction.b("캁\udd83쎅\uf887\ue589\uef8b꺍\ue68f\uf391\uf893\ue395ﶗ몙\uf19b\ueb9d펟횡蒣쒥춧誩쮫\udcad햯펱삳펵쪷骹좻횽ꆿ곁\ue4c3\uf7c5\ue8c7ꏉꋋ\ueecd胏鷑韓\uf6d5뗗믙껛뗝藟郡쓣闥跧跩臫语黯蛱퓳駵黷\udaf9裻韽泿朁␃", num),
					A_2,
					PdfNamedAction.b("꺁ꒃ\uf285\ue187\ue689\ue98bꎍ\ue08f\uf391\ue693\ue295뢗", num),
					A_3
				}));
				IL_03CC:
				this.ᜍ.pocValue[PdfNamedAction.b("\uef81\ue583\uef85\ue687", num)] = poc;
				this.\u171B.pcs.setDefault(array);
				return;
				IL_07C5:
				throw new CorruptedCodestreamException(string.Concat(new object[]
				{
					PdfNamedAction.b("킁솃\uf685\ue787\ue989겋\uf88d\uf18fﺑ\ue193\uf395뢗\uf799\ue99b\ued9d풟芡욣쎥袧충\udeab쮭톯욱톳쒵颷캹풻\udfbd꺿\ue2c1雃闅룇ꗉ꿋\ueecd맏병\uf4d3蛕韗駙ﳛ돝臟郡迣菥髧쫩鿫语韯鿱釳飵賷\udaf9鏻飽\u20ff瘁洃樅洇⨉", num),
					A_2,
					PdfNamedAction.b("꺁ꒃ\uf285\ue187\ue689\ue98bꎍ\ue08f\uf391\ue693\ue295뢗", num),
					A_3
				}));
				IL_081C:
				throw new CorruptedCodestreamException(string.Concat(new object[]
				{
					PdfNamedAction.b("솁솃\uf685\ue787\ue989겋\uf88d\uf18fﺑ\ue193\uf395뢗\uf799\ue99b\ued9d풟芡욣쎥袧충\udeab쮭톯욱톳쒵颷캹풻\udfbd꺿\ue2c1蟃闅룇ꗉ꿋\ueecd맏병\uf4d3蛕韗駙ﳛ돝臟郡迣菥髧쫩鿫语韯鿱釳飵賷\udaf9鏻飽\u20ff瘁洃樅洇⨉", num),
					A_2,
					PdfNamedAction.b("꺁ꒃ\uf285\ue187\ue689\ue98bꎍ\ue08f\uf391\ue693\ue295뢗", num),
					A_3
				}));
				IL_08CE:
				this.ᜍ.pocValue[PdfNamedAction.b("\uf681", num) + A_2] = poc;
				this.\u171B.pcs.setTileDef(A_2, array);
				return;
			}
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00062F6C File Offset: 0x00061F6C
		private void ᜃ(BinaryReader A_0)
		{
			int num = 9;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			int num2 = (int)A_0.ReadUInt16();
			long num3 = A_0.BaseStream.Position;
			num3 = A_0.BaseStream.Seek((long)(num2 - 2), SeekOrigin.Current) - num3;
			FacilityManager.getMsgLogger().printmsg(1, PdfNamedAction.b("풆\ue288\ue28aﶌﾎ\uf890ﶒ\uf294랖\uec98\uf59a\uee9c\uea9e토펢쪤햦\udda8캪즬辮\ue5b0ﾲ\uf8b4鞶풸\udaba쾼풾꓀뇂", num));
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00062FF4 File Offset: 0x00061FF4
		private void ᜂ(BinaryReader A_0)
		{
			int num = 1;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			int num2 = (int)A_0.ReadUInt16();
			long num3 = A_0.BaseStream.Position;
			num3 = A_0.BaseStream.Seek((long)(num2 - 2), SeekOrigin.Current) - num3;
			FacilityManager.getMsgLogger().printmsg(1, PdfNamedAction.b("Ȿ\uea80\uea82\uf584\uf786\ue088\ue58a\uea8c꾎\ue490ﶒ\ue694\ue296\ue998\ueb9a\uf29c\ued9e햠욢솤螦令\ue7aa\ue0ac辮\udcb0튲잴\udcb6\udcb8즺", num));
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0006307C File Offset: 0x0006207C
		private void ᜁ(BinaryReader A_0)
		{
			int num = 18;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			int num2 = (int)A_0.ReadUInt16();
			long num3 = A_0.BaseStream.Position;
			num3 = A_0.BaseStream.Seek((long)(num2 - 2), SeekOrigin.Current) - num3;
			FacilityManager.getMsgLogger().printmsg(1, PdfNamedAction.b("쎏撚ﶓ\ue695\ue897\uf399\uf29b劣肟힡쪣향\udda7\udaa9\udcab솭슯욱톳튵颷\ueab9\uf0bb\ueabd\ue0bf꿁ꗃ듅ꏇ꿉뻋", num));
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00063104 File Offset: 0x00062104
		private void ᜀ(BinaryReader A_0, bool A_1, int A_2, int A_3)
		{
			int num = 0;
			int num3;
			for (;;)
			{
				HeaderInfo.RGN newRGN = this.ᜍ.NewRGN;
				newRGN.lrgn = (int)A_0.ReadUInt16();
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (A_1)
						{
							num2 = 2;
							continue;
						}
						this.ᜍ.rgnValue[string.Concat(new object[]
						{
							PdfNamedAction.b("\u0a7d", num),
							A_2,
							PdfNamedAction.b("ⅽ\ue37f", num),
							num3
						})] = newRGN;
						this.\u171B.rois.setTileCompVal(A_2, num3, newRGN.sprgn);
						num2 = 5;
						continue;
					case 1:
						goto IL_015E;
					case 2:
						if (true)
						{
						}
						this.ᜍ.rgnValue[PdfNamedAction.b("\u137d\ue17f\ueb81\uea83\ud985\ueb87", num) + num3] = newRGN;
						this.\u171B.rois.setCompDef(num3, newRGN.sprgn);
						num2 = 4;
						continue;
					case 3:
						if (num3 >= this.\u1718)
						{
							num2 = 12;
							continue;
						}
						newRGN.srgn = (int)A_0.ReadByte();
						num2 = 10;
						continue;
					case 4:
						goto IL_014E;
					case 5:
						goto IL_0202;
					case 6:
						this.\u171B.rois = new MaxShiftSpec(this.ᜏ, this.\u1718, 2);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 7:
						goto IL_00D6;
					case 8:
						num2 = 7;
						continue;
					case 9:
						num3 = (newRGN.crgn = (int)((this.\u1718 < 257) ? ((ushort)A_0.ReadByte()) : A_0.ReadUInt16()));
						num2 = 3;
						continue;
					case 10:
						if (newRGN.srgn != 0)
						{
							num2 = 8;
							continue;
						}
						num2 = 11;
						continue;
					case 11:
						if (this.\u171B.rois == null)
						{
							num2 = 6;
							continue;
						}
						goto IL_015E;
					case 12:
						goto IL_025C;
					}
					break;
					IL_015E:
					newRGN.sprgn = (int)A_0.ReadByte();
					num2 = 0;
				}
			}
			IL_00D6:
			throw new CorruptedCodestreamException(PdfNamedAction.b("⭽\uee7f\ue981\uea83\ue985ﾇ\ue489겋\ue18d\ue28f늑\ue193\uf895\ueb97\uef99\uec9b\uee9d쾟킡킣쎥첧誩ﾫ\udcad\ud7af\udcb1钳욵\ud9b7좹\uddbb펽ꖿ뛁ꇃ듅\ue8c7ꏉꋋ\ueecd苏鷑鷓\uf6d5뗗믙껛뗝藟郡", num));
			IL_014E:
			IL_0202:
			goto IL_02A8;
			IL_025C:
			throw new CorruptedCodestreamException(PdfNamedAction.b("㝽\uee7f\uf481\ue583\uea85\ue187\uee89겋\ued8dﾏﾑ\ue493秊\uf697ﾙ\uf29b\uea9d肟쮡쪣슥춧튩貫잭\udeaf銱\ue6b3\uf1b5\uf6b7骹톻\udfbd늿꧁ꇃ듅", num) + num3);
			IL_02A8:
			this.checkMarkerLength(A_0, PdfNamedAction.b("ⱽ읿첁ꒃ\ueb85\ue987\uf889\ue78b\ueb8d\ue28f", num));
		}

		// Token: 0x06000189 RID: 393 RVA: 0x000633D0 File Offset: 0x000623D0
		private void ᜀ(BinaryReader A_0)
		{
			int num = 16;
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
					switch (num2)
					{
					case 0:
						goto IL_0094;
					case 2:
						this.\u171E = new byte[this.\u1715][];
						this.\u171D = ArrayList.Synchronized(new ArrayList(10));
						this.\u171B.pphs.setDefault(true);
						num2 = 0;
						continue;
					}
					if (this.\u171E != null)
					{
						goto IL_00A8;
					}
					num2 = 2;
				}
				IL_0094:
				if (true)
				{
				}
				break;
			}
			}
			IL_00A8:
			int num3 = (int)A_0.ReadUInt16();
			int num4 = num3 - 3;
			int num5 = (int)A_0.ReadByte();
			this.\u171E[num5] = new byte[num4];
			A_0.BaseStream.Read(this.\u171E[num5], 0, num4);
			this.checkMarkerLength(A_0, PdfNamedAction.b("\ude8d삏\udf91뒓ﮕ聯\ue899\uf79bﮝ튟", num));
		}

		// Token: 0x0600018A RID: 394 RVA: 0x000634D0 File Offset: 0x000624D0
		private void ᜀ(BinaryReader A_0, int A_1, int A_2)
		{
			int num = 9;
			for (;;)
			{
				IL_0009:
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						if (this.ᜟ[A_1][A_2] == null)
						{
							num2 = 4;
							continue;
						}
						goto IL_0132;
					case 2:
						this.ᜟ = new byte[this.ᜏ][][][];
						num2 = 5;
						continue;
					case 3:
						this.ᜟ[A_1] = new byte[this.nTileParts[A_1]][][];
						num2 = 6;
						continue;
					case 4:
						this.ᜟ[A_1][A_2] = new byte[this.\u1716[A_1][A_2]][];
						num2 = 7;
						continue;
					case 5:
						goto IL_010A;
					case 6:
						goto IL_0080;
					case 7:
						goto IL_0108;
					case 8:
						if (this.ᜟ[A_1] == null)
						{
							num2 = 3;
							continue;
						}
						goto IL_0080;
					}
					if (true)
					{
					}
					if (this.ᜟ != null)
					{
						goto IL_010A;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					IL_0080:
					num2 = 1;
					continue;
					IL_010A:
					num2 = 8;
				}
			}
			IL_0108:
			IL_0132:
			int num3 = (int)A_0.ReadUInt16();
			int num4 = (int)A_0.ReadByte();
			byte[] array = new byte[num3 - 3];
			A_0.BaseStream.Read(array, 0, array.Length);
			this.ᜟ[A_1][A_2][num4] = array;
			this.checkMarkerLength(A_0, PdfNamedAction.b("힆\ud988\udf8a권\ue28e\uf090\ue192ﺔ\uf296\ueb98", num));
			this.\u171B.pphs.setTileDef(A_1, true);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00063670 File Offset: 0x00062670
		private void ᜀ(short A_0, RandomAccessIO A_1)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				int num2 = 25;
				for (;;)
				{
					string text;
					byte[] array;
					switch (num2)
					{
					case 0:
						this.\u1717 = Hashtable.Synchronized(new Hashtable());
						num2 = 18;
						continue;
					case 1:
						num2 = 35;
						continue;
					case 2:
						if ((this.ᜐ & 32) != 0)
						{
							num2 = 48;
							continue;
						}
						FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("큿캁즃ꚅ\ue587\ueb89ﺋ\ue58d\uf58f\ue091뒓\ue595ﶗﶙ\uf19bﮝ캟횡蒣삥잧\udfa9슫쪭邯킱솳습颷풹펻쪽\ue0bf럁럃ꏅ곇\ueac9껋럍\uf0cf냑귓\uf6d5鋗郙\ueedb\ueedd탟틡쓣若跧觩菫諭闯胱\udaf3", num));
						this.ᜐ |= 32;
						text = PdfNamedAction.b("큿캁즃", num);
						num2 = 41;
						continue;
					case 3:
						goto IL_069B;
					case 4:
						goto IL_0206;
					case 5:
						goto IL_069B;
					case 6:
						num2 = 10;
						continue;
					case 7:
						num2 = 4;
						continue;
					case 8:
						if ((this.ᜐ & 65536) != 0)
						{
							num2 = 14;
							continue;
						}
						goto IL_0911;
					case 9:
						goto IL_069B;
					case 10:
						switch (A_0)
						{
						case -175:
							num2 = 44;
							continue;
						case -174:
							num2 = 23;
							continue;
						case -173:
							this.ᜐ |= 4;
							text = PdfNamedAction.b("썿춁잃", num) + this.ᜑ++;
							num2 = 46;
							continue;
						case -172:
						case -170:
						case -167:
						case -166:
						case -165:
						case -158:
							goto IL_0206;
						case -171:
							num2 = 43;
							continue;
						case -169:
							num2 = 2;
							continue;
						case -168:
							goto IL_02D3;
						case -164:
							num2 = 39;
							continue;
						case -163:
							this.ᜐ |= 256;
							text = PdfNamedAction.b("텿솁잃", num) + this.\u1712++;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0911;
							default:
								if (false)
								{
								}
								num2 = 49;
								continue;
							}
							break;
						case -162:
							this.ᜐ |= 512;
							text = PdfNamedAction.b("퉿얁쪃", num) + this.\u1714++;
							num2 = 38;
							continue;
						case -161:
							num2 = 11;
							continue;
						case -160:
							this.ᜐ |= 16384;
							text = PdfNamedAction.b("큿튁즃", num) + this.\u1715++;
							num2 = 27;
							continue;
						case -159:
							goto IL_03EE;
						case -157:
							num2 = 8;
							continue;
						case -156:
							this.ᜐ |= 2048;
							text = PdfNamedAction.b("썿춁즃", num) + this.\u1713++;
							num2 = 29;
							continue;
						default:
							num2 = 1;
							continue;
						}
						break;
					case 11:
						if ((this.ᜐ & 1024) != 0)
						{
							num2 = 42;
							continue;
						}
						this.ᜐ |= 1024;
						text = PdfNamedAction.b("큿춁잃", num);
						num2 = 5;
						continue;
					case 12:
						goto IL_069B;
					case 13:
						goto IL_0201;
					case 14:
						goto IL_086D;
					case 15:
						if (this.\u1717 == null)
						{
							num2 = 0;
							continue;
						}
						goto IL_06C0;
					case 16:
						goto IL_069B;
					case 17:
						num2 = 36;
						continue;
					case 18:
						goto IL_06C0;
					case 19:
						if (A_0 <= -112)
						{
							num2 = 6;
							continue;
						}
						num2 = 51;
						continue;
					case 20:
						this.\u1717[text] = array;
						num2 = 52;
						continue;
					case 21:
						num2 = 54;
						continue;
					case 22:
						goto IL_0206;
					case 23:
						if ((this.ᜐ & 2) != 0)
						{
							num2 = 32;
							continue;
						}
						this.ᜐ |= 2;
						text = PdfNamedAction.b("썿춁삃", num);
						num2 = 45;
						continue;
					case 24:
						num2 = 40;
						continue;
					case 26:
						goto IL_02CE;
					case 27:
						goto IL_069B;
					case 28:
						num2 = 22;
						continue;
					case 29:
						goto IL_069B;
					case 30:
						goto IL_04EE;
					case 31:
						if (A_0 >= -208)
						{
							num2 = 24;
							continue;
						}
						goto IL_02E7;
					case 32:
						goto IL_043B;
					case 33:
						if (!text.Equals(PdfNamedAction.b("핿첁쾃종잇\udd89슋", num)))
						{
							num2 = 20;
							continue;
						}
						return;
					case 34:
						goto IL_0968;
					case 35:
						if (A_0 != -112)
						{
							num2 = 28;
							continue;
						}
						num2 = 37;
						continue;
					case 36:
						if (A_0 != -39)
						{
							num2 = 7;
							continue;
						}
						goto IL_0464;
					case 37:
						if ((this.ᜐ & 64) != 0)
						{
							num2 = 30;
							continue;
						}
						goto IL_0440;
					case 38:
						goto IL_069B;
					case 39:
						if ((this.ᜐ & 8) != 0)
						{
							num2 = 34;
							continue;
						}
						this.ᜐ |= 8;
						text = PdfNamedAction.b("텿솁삃", num);
						num2 = 3;
						continue;
					case 40:
						if (A_0 > -193)
						{
							num2 = 53;
							continue;
						}
						return;
					case 41:
						goto IL_069B;
					case 42:
						goto IL_04C3;
					case 43:
						if ((this.ᜐ & 16) != 0)
						{
							num2 = 13;
							continue;
						}
						this.ᜐ |= 16;
						num2 = 9;
						continue;
					case 44:
						if ((this.ᜐ & 1) != 0)
						{
							num2 = 26;
							continue;
						}
						this.ᜐ |= 1;
						text = PdfNamedAction.b("퍿쮁\ude83", num);
						num2 = 12;
						continue;
					case 45:
						goto IL_069B;
					case 46:
						goto IL_069B;
					case 47:
						goto IL_069B;
					case 48:
						goto IL_07EA;
					case 49:
						goto IL_069B;
					case 50:
						goto IL_0385;
					case 51:
						if (A_0 != -109)
						{
							num2 = 17;
							continue;
						}
						goto IL_04F3;
					case 52:
						goto IL_088B;
					case 53:
						goto IL_02E7;
					case 54:
						if (A_0 != -175)
						{
							num2 = 50;
							continue;
						}
						goto IL_06E4;
					}
					if (this.ᜐ == 0)
					{
						num2 = 21;
						continue;
					}
					goto IL_06E4;
					IL_0206:
					text = PdfNamedAction.b("핿첁쾃종잇\udd89슋", num);
					FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("칿\ued81\uea83ꚅ慎\uef89\uef8b\ue18d\uf78fﲑﶓ\uec95ﶗﺙ벛\uf39d솟킡쾣쎥\udaa7誩\udfab쮭\ud7af\udfb1톳\ud8b5첷骹钻躽뢿", num) + Convert.ToString(A_0, 16) + PdfNamedAction.b("\ua97fꊁ\ued83\ue885ꢇ\ue789\ued8b\ue78dﺏ늑ﲓ\uf395聯ﺙ鍊\uec9d膟", num));
					num2 = 47;
					continue;
					IL_02E7:
					int num3 = A_1.readUnsignedShort();
					array = new byte[num3];
					array[0] = (byte)((num3 >> 8) & 255);
					array[1] = (byte)(num3 & 255);
					A_1.readFully(array, 2, num3 - 2);
					num2 = 33;
					continue;
					IL_069B:
					num2 = 31;
					continue;
					IL_06C0:
					num2 = 19;
					continue;
					IL_06E4:
					text = "";
					num2 = 15;
					continue;
					IL_0911:
					this.ᜐ |= 65536;
					text = PdfNamedAction.b("썿킁쎃", num);
					num2 = 16;
				}
				IL_0201:
				throw new CorruptedCodestreamException(PdfNamedAction.b("쵿\ued81\uf683\ue385ꢇﺉ\ue48b\uef8dﺏ늑ﮓ\uf895ﶗ몙좛튝\ued9f芡즣장\udaa7솩즫\udcad邯풱\udbb3쎵횷\udeb9鲻ힽ꺿\ue2c1꧃Ʂꇇ\ua4c9\ueccbꛍ뗏돑냓돕\uaad7", num));
				IL_02CE:
				throw new CorruptedCodestreamException(PdfNamedAction.b("쵿\ued81\uf683\ue385ꢇﺉ\ue48b\uef8dﺏ늑ﮓ\uf895ﶗ몙쾛힝犯芡즣장\udaa7솩즫\udcad邯솱톳통햷\udfb9튻쪽\ue0bf꓁ꯃ독ꛇ껉\ueccbꟍ뻏\uf2d1맓럕뇗듙ﳛ뛝藟菡胣菥髧", num));
				IL_02D3:
				throw new CorruptedCodestreamException(PdfNamedAction.b("큿캁킃ꚅ\uee87\ue589曆\ue08d\uf48f늑ﶓ\uf895뢗\uf799ﶛ\uf79d캟芡첣쎥즧캩즫\udcad", num));
				IL_0385:
				if (true)
				{
				}
				throw new CorruptedCodestreamException(PdfNamedAction.b("왿\ueb81\uf683\uf585ﲇꪉ\ue18b\uef8d\ue28f撚\uf193\ue495뢗ﮙ瀞\uea9d얟킡蒣\uf5a5\ue7a7\ue9a9貫쎭얯솱삳隵\udab7\udfb9鲻\uedbd覿飁\ue4c3", num) + Convert.ToString(A_0, 16));
				IL_03EE:
				throw new CorruptedCodestreamException(PdfNamedAction.b("큿튁킃ꚅ\uee87\ue589曆\ue08d\uf48f늑ﶓ\uf895뢗\uf799ﶛ\uf79d캟芡첣쎥즧캩즫\udcad", num));
				IL_043B:
				throw new CorruptedCodestreamException(PdfNamedAction.b("쵿\ued81\uf683\ue385ꢇﺉ\ue48b\uef8dﺏ늑ﮓ\uf895ﶗ몙\udf9b톝\ue49f芡즣장\udaa7솩즫\udcad邯풱\udbb3쎵횷\udeb9鲻ힽ꺿\ue2c1꧃Ʂꇇ\ua4c9\ueccbꛍ뗏돑냓돕\uaad7", num));
				IL_0440:
				this.ᜐ |= 64;
				return;
				IL_0464:
				throw new CorruptedCodestreamException(PdfNamedAction.b("앿춁잃ꚅ\uee87\ue589曆\ue08d\uf48f늑ﶓ\uf895뢗\uf799ﶛ\uf79d캟芡첣쎥즧캩즫\udcad", num));
				IL_04C3:
				throw new CorruptedCodestreamException(PdfNamedAction.b("쵿\ued81\uf683\ue385ꢇﺉ\ue48b\uef8dﺏ늑ﮓ\uf895ﶗ몙첛톝\ue39f芡즣장\udaa7솩즫\udcad邯솱톳통햷\udfb9튻쪽\ue0bf꓁ꯃ독ꛇ껉\ueccbꟍ뻏\uf2d1맓럕뇗듙ﳛ뛝藟菡胣菥髧", num));
				IL_04EE:
				throw new CorruptedCodestreamException(PdfNamedAction.b("쵿\ued81\uf683\ue385ꢇﺉ\ue48b\uef8dﺏ늑ﮓ\uf895ﶗ몙쾛톝\uf49f芡즣장\udaa7솩즫\udcad邯풱\udbb3쎵횷\udeb9鲻첽\ua9bfꗁ곃닅\ue8c7ꯉ\uaacb뫍뗏ꃑ\uf4d3믕맗동닛ﻝ迟郡쓣鋥臧蛩觫컭飯韱闳鋵鷷裹", num));
				IL_04F3:
				throw new CorruptedCodestreamException(PdfNamedAction.b("퍿춁삃ꚅ\uee87\ue589曆\ue08d\uf48f늑ﶓ\uf895뢗\uf799ﶛ\uf79d캟芡첣쎥즧캩즫\udcad", num));
				IL_07EA:
				throw new CorruptedCodestreamException(PdfNamedAction.b("쵿\ued81\uf683\ue385ꢇﺉ\ue48b\uef8dﺏ늑ﮓ\uf895ﶗ몙첛튝\ued9f芡즣장\udaa7솩즫\udcad邯풱\udbb3쎵횷\udeb9鲻ힽ꺿\ue2c1꧃Ʂꇇ\ua4c9\ueccbꛍ뗏돑냓돕\uaad7", num));
				IL_086D:
				throw new CorruptedCodestreamException(PdfNamedAction.b("쵿\ued81\uf683\ue385ꢇﺉ\ue48b\uef8dﺏ늑ﮓ\uf895ﶗ몙\udf9b첝\ue79f芡즣장\udaa7솩즫\udcad邯풱\udbb3쎵횷\udeb9鲻ힽ꺿\ue2c1꧃Ʂꇇ\ua4c9\ueccbꛍ뗏돑냓돕\uaad7", num));
				IL_088B:
				return;
				IL_0968:
				throw new CorruptedCodestreamException(PdfNamedAction.b("쵿\ued81\uf683\ue385ꢇﺉ\ue48b\uef8dﺏ늑ﮓ\uf895ﶗ몙춛\udd9d\ue49f芡즣장\udaa7솩즫\udcad邯풱\udbb3쎵횷\udeb9鲻ힽ꺿\ue2c1꧃Ʂꇇ\ua4c9\ueccbꛍ뗏돑냓돕\uaad7", num));
			}
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00063FEC File Offset: 0x00062FEC
		public virtual void extractTilePartMarkSeg(short marker, RandomAccessIO ehs, int tileIdx, int tilePartIdx)
		{
			int num = 12;
			switch (0)
			{
			default:
				for (;;)
				{
					string text = "";
					int num2 = 2;
					for (;;)
					{
						byte[] array;
						switch (num2)
						{
						case 0:
							if ((this.ᜐ & 2) != 0)
							{
								num2 = 26;
								continue;
							}
							this.ᜐ |= 2;
							text = PdfNamedAction.b("즉쎋쪍", num);
							num2 = 25;
							continue;
						case 1:
							if (marker != -109)
							{
								num2 = 37;
								continue;
							}
							goto IL_039A;
						case 2:
							if (this.\u1717 == null)
							{
								num2 = 13;
								continue;
							}
							goto IL_0556;
						case 3:
							if (marker != -112)
							{
								num2 = 7;
								continue;
							}
							goto IL_016E;
						case 4:
							goto IL_070E;
						case 5:
							goto IL_02D4;
						case 6:
							goto IL_05EA;
						case 7:
							num2 = 27;
							continue;
						case 8:
							goto IL_04B0;
						case 9:
							goto IL_070E;
						case 10:
							if (this.\u1716 == null)
							{
								num2 = 12;
								continue;
							}
							goto IL_01C5;
						case 11:
							goto IL_070E;
						case 12:
							this.\u1716 = new int[this.ᜏ][];
							num2 = 15;
							continue;
						case 13:
							this.\u1717 = Hashtable.Synchronized(new Hashtable());
							num2 = 31;
							continue;
						case 14:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0764;
							default:
								if (false)
								{
								}
								goto IL_070E;
							}
							break;
						case 15:
							goto IL_01C5;
						case 16:
							if (marker != -39)
							{
								num2 = 24;
								continue;
							}
							goto IL_04C9;
						case 17:
							this.\u1717[text] = array;
							num2 = 5;
							continue;
						case 18:
							if ((this.ᜐ & 32) != 0)
							{
								num2 = 22;
								continue;
							}
							FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("\uda89삋\uda8d낏ﾑ\uf593\ue495\uf397ﾙ\uee9b뺝펟잡쎣쮥춧쒩\ud8ab躭횯\uddb1솳\ud8b5\udcb7骹\udebb쮽뒿\ue2c1\uaac3꧅볇\ueac9맋뷍뗏뛑\uf4d3듕ꇗ龎雛铝틟틡퓣훥죧軩觫跭鿯雱釳蓵훷", num));
							text = PdfNamedAction.b("\udf89슋얍\ude8f\udd91쎓\ud895", num);
							num2 = 35;
							continue;
						case 19:
							switch (marker)
							{
							case -175:
								goto IL_0293;
							case -174:
								num2 = 0;
								continue;
							case -173:
								this.ᜐ |= 4;
								text = PdfNamedAction.b("즉쎋춍", num) + this.ᜑ++;
								num2 = 9;
								continue;
							case -172:
							case -170:
							case -167:
							case -166:
							case -165:
							case -158:
								goto IL_05EA;
							case -171:
								goto IL_035B;
							case -169:
								goto IL_0446;
							case -168:
								num2 = 18;
								continue;
							case -164:
								num2 = 20;
								continue;
							case -163:
								this.ᜐ |= 256;
								text = PdfNamedAction.b("\udb89쾋춍", num) + this.\u1712++;
								num2 = 14;
								continue;
							case -162:
								this.ᜐ |= 512;
								text = PdfNamedAction.b("\ud889쮋삍", num) + this.\u1714++;
								num2 = 11;
								continue;
							case -161:
								if (true)
								{
								}
								num2 = 36;
								continue;
							case -160:
								goto IL_04B5;
							case -159:
								this.ᜐ |= 32768;
								num2 = 10;
								continue;
							case -157:
								goto IL_057D;
							case -156:
								this.ᜐ |= 2048;
								text = PdfNamedAction.b("즉쎋쎍", num) + this.\u1713++;
								num2 = 33;
								continue;
							default:
								num2 = 28;
								continue;
							}
							break;
						case 20:
							if ((this.ᜐ & 8) != 0)
							{
								num2 = 30;
								continue;
							}
							this.ᜐ |= 8;
							text = PdfNamedAction.b("\udb89쾋쪍", num);
							num2 = 21;
							continue;
						case 21:
							goto IL_070E;
						case 22:
							goto IL_0395;
						case 23:
							this.\u1716[tileIdx] = new int[this.nTileParts[tileIdx]];
							num2 = 40;
							continue;
						case 24:
							num2 = 6;
							continue;
						case 25:
							goto IL_070E;
						case 26:
							goto IL_0502;
						case 27:
							goto IL_05EA;
						case 28:
							num2 = 3;
							continue;
						case 29:
							if (marker <= -112)
							{
								num2 = 34;
								continue;
							}
							num2 = 1;
							continue;
						case 30:
							goto IL_05E8;
						case 31:
							goto IL_0556;
						case 32:
							if (this.\u1716[tileIdx] == null)
							{
								num2 = 23;
								continue;
							}
							goto IL_07C5;
						case 33:
							goto IL_070E;
						case 34:
							num2 = 19;
							continue;
						case 35:
							goto IL_070E;
						case 36:
							if ((this.ᜐ & 1024) != 0)
							{
								num2 = 8;
								continue;
							}
							this.ᜐ |= 1024;
							text = PdfNamedAction.b("\uda89쎋춍", num);
							num2 = 4;
							continue;
						case 37:
							num2 = 16;
							continue;
						case 38:
							goto IL_070E;
						case 39:
							goto IL_070E;
						case 40:
							goto IL_07C5;
						case 41:
							if (!text.Equals(PdfNamedAction.b("\udf89슋얍\ude8f\udd91쎓\ud895", num)))
							{
								goto IL_0764;
							}
							return;
						}
						break;
						IL_01C5:
						num2 = 32;
						continue;
						IL_0556:
						num2 = 29;
						continue;
						IL_05EA:
						text = PdfNamedAction.b("\udf89슋얍\ude8f\udd91쎓\ud895", num);
						FacilityManager.getMsgLogger().printmsg(2, string.Concat(new object[]
						{
							PdfNamedAction.b("쒉\ue38b\ue08d낏\ue091\uf193\uf595\uf797ﶙ\uf29b\uf79d\uda9f잡삣蚥얧쮩\udeab얭햯삱钳억\uddb7\uddb9톻\udbbd꺿뛁\ue4c3\ueec5\uf8c7닉", num),
							Convert.ToString(marker, 16),
							PdfNamedAction.b("ꎉ겋\ue78dﺏ늑\ue093ﾕ\uf497ﾙ놛\uee9d솟킡킣蚥삧쾩춫쪭햯삱钳\ud9b5\udeb7骹좻ힽ겿ꟁ\ue4c3", num),
							tileIdx,
							PdfNamedAction.b("ꪉ궋", num)
						}));
						num2 = 38;
						continue;
						IL_070E:
						int num3 = ehs.readUnsignedShort();
						array = new byte[num3];
						array[0] = (byte)((num3 >> 8) & 255);
						array[1] = (byte)(num3 & 255);
						ehs.readFully(array, 2, num3 - 2);
						num2 = 41;
						continue;
						IL_0764:
						num2 = 17;
						continue;
						IL_07C5:
						text = PdfNamedAction.b("\uda89\udc8b\uda8d", num) + this.\u1716[tileIdx][tilePartIdx]++;
						num2 = 39;
					}
				}
				IL_016E:
				throw new CorruptedCodestreamException(PdfNamedAction.b("\ud989\ue98b\ued8dﾏﲑ\uf093뚕쮗햙좛뺝춟쎡횣춥춧\ud8a9貫\uddad햯햱\ud9b3펵횷캹鲻\ud8bd꾿럁\uaac3ꋅ\ue8c7ꏉꋋ\ueecd\ua4cf믑룓돕\uf5d7\uaad9뷛곝铟싡賣菥觧軩觫鳭", num));
				IL_0293:
				throw new CorruptedCodestreamException(PdfNamedAction.b("\ud989얋풍낏\uf491ﮓ\ue395\uf697ﺙ벛\uf79d캟芡킣쾥쒧쾩膫\udead톯삱삳隵킷\udfb9\uddbb\udabdꖿ냁", num));
				IL_02D4:
				return;
				IL_035B:
				throw new CorruptedCodestreamException(PdfNamedAction.b("\ude89삋쎍낏\uf491ﮓ\ue395\uf697ﺙ벛\uf79d캟芡킣쾥쒧쾩膫\udead톯삱삳隵킷\udfb9\uddbb\udabdꖿ냁", num));
				IL_0395:
				throw new CorruptedCodestreamException(PdfNamedAction.b("\uda89삋\uda8d낏ﾑ\uf593\ue495\uf397ﾙ\uee9b뺝욟춡톣좥첧誩즫\ud8ad햯\udcb1삳\udeb5ힷ쾹\udbbb횽\ue0bf鋁裃诅\ue8c7Ꟊ귋볍믏럑ꛓ\uf6d5뻗뗙\ua9db냝蓟싡跣裥죧蟩跫蟭黯틱鳳鏵駷黹駻賽", num));
				IL_039A:
				this.ᜐ |= 8192;
				return;
				IL_0446:
				throw new CorruptedCodestreamException(PdfNamedAction.b("\uda89삋쎍낏\uf491ﮓ\ue395\uf697ﺙ벛\uf79d캟芡킣쾥쒧쾩膫\udead톯삱삳隵킷\udfb9\uddbb\udabdꖿ냁", num));
				IL_04B0:
				throw new CorruptedCodestreamException(PdfNamedAction.b("잉\ue38bﲍ\uf58f늑\ue093ﺕ聯\uf499벛\uf19d캟잡蒣\uf6a5\ue7a7\ue9a9貫쎭톯삱\udfb3펵쪷骹쾻\udbbdꞿ꿁ꇃ\ua8c5볇\ueac9\uaacbꇍꗏ병냓\uf6d5뇗듙ﳛꫝ觟軡臣쯥飧诩黫髭탯髱釳韵鳷鿹軻", num));
				IL_04B5:
				throw new CorruptedCodestreamException(PdfNamedAction.b("\uda89\udc8b쎍낏\uf491ﮓ\ue395\uf697ﺙ벛\uf79d캟芡킣쾥쒧쾩膫\udead톯삱삳隵킷\udfb9\uddbb\udabdꖿ냁", num));
				IL_04C9:
				throw new CorruptedCodestreamException(PdfNamedAction.b("쾉쎋춍낏\uf491ﮓ\ue395\uf697ﺙ벛\uf79d캟芡킣쾥쒧쾩膫\udead톯삱삳隵킷\udfb9\uddbb\udabdꖿ냁", num));
				IL_0502:
				throw new CorruptedCodestreamException(PdfNamedAction.b("잉\ue38bﲍ\uf58f늑\ue093ﺕ聯\uf499벛\uf19d캟잡蒣\ue5a5\ue7a7\ueea9貫쎭톯삱\udfb3펵쪷骹\udabb톽떿곁ꃃ\ue6c5ꇇ\ua4c9\ueccb뫍맏뻑뇓ﯕ꣗믙껛ꫝ샟諡臣蟥賧迩黫", num));
				IL_057D:
				throw new CorruptedCodestreamException(PdfNamedAction.b("즉\ude8b즍낏ﾑ\uf593\ue495\uf397ﾙ\uee9b뺝욟춡톣좥첧誩얫삭邯욱\uddb3\udab5\uddb7鞹첻\udfbd늿뛁\ue4c3껅귇ꯉ\ua8cbꯍꋏ", num));
				IL_05E8:
				throw new CorruptedCodestreamException(PdfNamedAction.b("잉\ue38bﲍ\uf58f늑\ue093ﺕ聯\uf499벛\uf19d캟잡蒣\uf7a5\ueba7\ueea9貫쎭톯삱\udfb3펵쪷骹\udabb톽떿곁ꃃ\ue6c5ꇇ\ua4c9\ueccb뫍맏뻑뇓ﯕ꣗믙껛ꫝ샟諡臣蟥賧迩黫", num));
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0006480C File Offset: 0x0006380C
		private void ᜀ()
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				int num2 = 25;
				for (;;)
				{
					int num4;
					switch (num2)
					{
					case 0:
					{
						MemoryStream memoryStream = new MemoryStream((byte[])this.\u1717[PdfNamedAction.b("⽾캀삂", num)]);
						this.ᜁ(new sprᢼ(memoryStream, true), true, 0, 0);
						num2 = 1;
						continue;
					}
					case 1:
						goto IL_02DE;
					case 2:
					{
						int num3;
						if (num3 >= this.ᜑ)
						{
							num2 = 29;
							continue;
						}
						MemoryStream memoryStream = new MemoryStream((byte[])this.\u1717[PdfNamedAction.b("㱾캀삂", num) + num3]);
						this.ᜂ(new sprᢼ(memoryStream, true), true, 0, 0);
						num3++;
						num2 = 17;
						continue;
					}
					case 3:
						if ((this.ᜐ & 4) != 0)
						{
							num2 = 8;
							continue;
						}
						goto IL_05DD;
					case 4:
						if ((this.ᜐ & 65536) != 0)
						{
							num2 = 30;
							continue;
						}
						goto IL_02B4;
					case 5:
					{
						MemoryStream memoryStream = new MemoryStream((byte[])this.\u1717[PdfNamedAction.b("㱾캀잂", num)]);
						this.ᜃ(new sprᢼ(memoryStream, true), true, 0, 0);
						num2 = 7;
						continue;
					}
					case 6:
						if ((this.ᜐ & 16384) != 0)
						{
							num2 = 24;
							continue;
						}
						goto IL_06E1;
					case 7:
						goto IL_0437;
					case 8:
					{
						int num3 = 0;
						num2 = 16;
						continue;
					}
					case 9:
						goto IL_030C;
					case 10:
					{
						MemoryStream memoryStream = new MemoryStream((byte[])this.\u1717[PdfNamedAction.b("Ȿ좀\ud982", num)]);
						this.ᜅ(new sprᢼ(memoryStream, true));
						num2 = 32;
						continue;
					}
					case 11:
						goto IL_0112;
					case 12:
						if ((this.ᜐ & 256) != 0)
						{
							num2 = 28;
							continue;
						}
						goto IL_0461;
					case 13:
						goto IL_05B3;
					case 14:
						goto IL_02B4;
					case 15:
						goto IL_0644;
					case 16:
						goto IL_04EE;
					case 17:
						goto IL_04EE;
					case 18:
					{
						if (num4 >= this.\u1713)
						{
							num2 = 23;
							continue;
						}
						MemoryStream memoryStream = new MemoryStream((byte[])this.\u1717[PdfNamedAction.b("㱾캀캂", num) + num4]);
						this.ᜆ(new sprᢼ(memoryStream, true), true, 0, num4);
						num4++;
						num2 = 20;
						continue;
					}
					case 19:
					{
						int num5;
						if (num5 >= this.\u1712)
						{
							num2 = 34;
							continue;
						}
						MemoryStream memoryStream = new MemoryStream((byte[])this.\u1717[PdfNamedAction.b("\u2e7e슀삂", num) + num5]);
						this.ᜄ(new sprᢼ(memoryStream, true), true, 0, 0);
						num5++;
						num2 = 13;
						continue;
					}
					case 20:
						goto IL_040E;
					case 21:
						goto IL_030C;
					case 22:
						if ((this.ᜐ & 2) != 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_0437;
					case 23:
						goto IL_013B;
					case 24:
					{
						int num6 = 0;
						num2 = 9;
						continue;
					}
					case 26:
						goto IL_040E;
					case 27:
					{
						MemoryStream memoryStream = new MemoryStream((byte[])this.\u1717[PdfNamedAction.b("\u2e7e슀잂", num)]);
						this.ᜅ(new sprᢼ(memoryStream, true), true, 0, 0);
						num2 = 31;
						continue;
					}
					case 28:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0644;
						default:
						{
							if (false)
							{
							}
							int num5 = 0;
							num2 = 33;
							continue;
						}
						}
						break;
					case 29:
						goto IL_05DD;
					case 30:
					{
						MemoryStream memoryStream = new MemoryStream((byte[])this.\u1717[PdfNamedAction.b("㱾펀쒂", num)]);
						this.ᜄ(new sprᢼ(memoryStream, true));
						num2 = 14;
						continue;
					}
					case 31:
						goto IL_0202;
					case 32:
						goto IL_061B;
					case 33:
						goto IL_05B3;
					case 34:
						goto IL_0461;
					case 35:
					{
						int num7;
						if (num7 >= this.\u1714)
						{
							num2 = 38;
							continue;
						}
						MemoryStream memoryStream = new MemoryStream((byte[])this.\u1717[PdfNamedAction.b("\u2d7e욀춂", num) + num7]);
						this.ᜀ(new sprᢼ(memoryStream, true), true, 0, 0);
						num7++;
						num2 = 39;
						continue;
					}
					case 36:
						if ((this.ᜐ & 512) != 0)
						{
							num2 = 42;
							continue;
						}
						goto IL_0527;
					case 37:
						if ((this.ᜐ & 8) != 0)
						{
							num2 = 27;
							continue;
						}
						goto IL_0202;
					case 38:
						goto IL_0527;
					case 39:
						goto IL_0112;
					case 40:
						goto IL_0331;
					case 41:
					{
						int num6;
						if (num6 >= this.\u1715)
						{
							num2 = 40;
							continue;
						}
						MemoryStream memoryStream = new MemoryStream((byte[])this.\u1717[PdfNamedAction.b("⽾톀캂", num) + num6]);
						this.ᜀ(new sprᢼ(memoryStream));
						num6++;
						num2 = 21;
						continue;
					}
					case 42:
					{
						int num7 = 0;
						num2 = 11;
						continue;
					}
					case 43:
						if ((this.ᜐ & 1024) != 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_02DE;
					case 44:
						if ((this.ᜐ & 2048) != 0)
						{
							num2 = 15;
							continue;
						}
						goto IL_013B;
					}
					if ((this.ᜐ & 1) != 0)
					{
						num2 = 10;
						continue;
					}
					goto IL_061B;
					IL_0112:
					num2 = 35;
					continue;
					IL_013B:
					num2 = 4;
					continue;
					IL_0202:
					num2 = 12;
					continue;
					IL_02B4:
					num2 = 22;
					continue;
					IL_02DE:
					num2 = 6;
					continue;
					IL_030C:
					num2 = 41;
					continue;
					IL_040E:
					num2 = 18;
					continue;
					IL_0437:
					num2 = 3;
					continue;
					IL_0461:
					if (true)
					{
					}
					num2 = 43;
					continue;
					IL_04EE:
					num2 = 2;
					continue;
					IL_0527:
					num2 = 37;
					continue;
					IL_05B3:
					num2 = 19;
					continue;
					IL_05DD:
					num2 = 36;
					continue;
					IL_061B:
					num2 = 44;
					continue;
					IL_0644:
					num4 = 0;
					num2 = 26;
				}
				IL_0331:
				IL_06E1:
				this.\u1717 = null;
				return;
			}
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00064F04 File Offset: 0x00063F04
		public virtual void readFoundTilePartMarkSeg(int tileIdx, int tpIdx)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2 = 13;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_02D3;
					case 1:
					{
						int num3;
						if (num3 >= this.\u1713)
						{
							num2 = 37;
							continue;
						}
						MemoryStream memoryStream = new MemoryStream((byte[])this.\u1717[PdfNamedAction.b("쮇얉솋", num) + num3]);
						this.ᜆ(new sprᢼ(memoryStream, true), false, tileIdx, num3);
						num3++;
						num2 = 30;
						continue;
					}
					case 2:
						goto IL_0191;
					case 3:
						if ((this.ᜐ & 4) != 0)
						{
							num2 = 6;
							continue;
						}
						goto IL_0382;
					case 4:
					{
						MemoryStream memoryStream = new MemoryStream((byte[])this.\u1717[PdfNamedAction.b("쮇얉좋", num)]);
						this.ᜃ(new sprᢼ(memoryStream, true), false, tileIdx, tpIdx);
						num2 = 12;
						continue;
					}
					case 5:
					{
						MemoryStream memoryStream = new MemoryStream((byte[])this.\u1717[PdfNamedAction.b("\ud887얉쾋", num)]);
						this.ᜁ(new sprᢼ(memoryStream, true), false, tileIdx, tpIdx);
						num2 = 33;
						continue;
					}
					case 6:
					{
						int num4 = 0;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_05EF;
						default:
							if (false)
							{
							}
							num2 = 38;
							continue;
						}
						break;
					}
					case 7:
						goto IL_0404;
					case 8:
					{
						int num5 = 0;
						num2 = 0;
						continue;
					}
					case 9:
						goto IL_0404;
					case 10:
						if ((this.ᜐ & 256) != 0)
						{
							num2 = 28;
							continue;
						}
						goto IL_04C2;
					case 11:
						goto IL_02FC;
					case 12:
						goto IL_0544;
					case 14:
					{
						int num4;
						if (num4 >= this.ᜑ)
						{
							num2 = 32;
							continue;
						}
						MemoryStream memoryStream = new MemoryStream((byte[])this.\u1717[PdfNamedAction.b("쮇얉쾋", num) + num4]);
						this.ᜂ(new sprᢼ(memoryStream, true), false, tileIdx, tpIdx);
						num4++;
						num2 = 24;
						continue;
					}
					case 15:
					{
						int num6;
						if (num6 >= this.\u1714)
						{
							num2 = 35;
							continue;
						}
						MemoryStream memoryStream = new MemoryStream((byte[])this.\u1717[PdfNamedAction.b("\uda87춉슋", num) + num6]);
						this.ᜀ(new sprᢼ(memoryStream, true), false, tileIdx, tpIdx);
						num6++;
						num2 = 7;
						continue;
					}
					case 16:
					{
						int num3 = 0;
						num2 = 2;
						continue;
					}
					case 17:
						if ((this.ᜐ & 512) != 0)
						{
							num2 = 36;
							continue;
						}
						goto IL_0301;
					case 18:
						goto IL_04C2;
					case 19:
					{
						int num5;
						if (num5 >= this.\u1716[tileIdx][tpIdx])
						{
							num2 = 11;
							continue;
						}
						MemoryStream memoryStream = new MemoryStream((byte[])this.\u1717[PdfNamedAction.b("\ud887\uda89\ud88b", num) + num5]);
						this.ᜀ(new sprᢼ(memoryStream, true), tileIdx, tpIdx);
						num5++;
						num2 = 26;
						continue;
					}
					case 20:
					{
						MemoryStream memoryStream = new MemoryStream((byte[])this.\u1717[PdfNamedAction.b("\ud987즉좋", num)]);
						this.ᜅ(new sprᢼ(memoryStream, true), false, tileIdx, tpIdx);
						num2 = 25;
						continue;
					}
					case 21:
						goto IL_05C6;
					case 22:
						if ((this.ᜐ & 32768) != 0)
						{
							num2 = 8;
							continue;
						}
						goto IL_05EF;
					case 23:
					{
						int num7;
						if (num7 >= this.\u1712)
						{
							num2 = 18;
							continue;
						}
						MemoryStream memoryStream = new MemoryStream((byte[])this.\u1717[PdfNamedAction.b("\ud987즉쾋", num) + num7]);
						this.ᜄ(new sprᢼ(memoryStream, true), false, tileIdx, tpIdx);
						num7++;
						num2 = 21;
						continue;
					}
					case 24:
						goto IL_0168;
					case 25:
						goto IL_0497;
					case 26:
						goto IL_02D3;
					case 27:
						if ((this.ᜐ & 1024) != 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_00E6;
					case 28:
					{
						int num7 = 0;
						num2 = 34;
						continue;
					}
					case 29:
						if ((this.ᜐ & 2048) != 0)
						{
							num2 = 16;
							continue;
						}
						goto IL_02A5;
					case 30:
						goto IL_0191;
					case 31:
						if ((this.ᜐ & 8) != 0)
						{
							num2 = 20;
							continue;
						}
						goto IL_0497;
					case 32:
						goto IL_0382;
					case 33:
						goto IL_00E6;
					case 34:
						goto IL_05C6;
					case 35:
						goto IL_0301;
					case 36:
					{
						int num6 = 0;
						num2 = 9;
						continue;
					}
					case 37:
						goto IL_02A5;
					case 38:
						goto IL_0168;
					}
					if ((this.ᜐ & 2) != 0)
					{
						num2 = 4;
						continue;
					}
					goto IL_0544;
					IL_00E6:
					num2 = 29;
					continue;
					IL_0168:
					num2 = 14;
					continue;
					IL_0191:
					num2 = 1;
					continue;
					IL_02A5:
					num2 = 22;
					continue;
					IL_02D3:
					num2 = 19;
					continue;
					IL_0301:
					if (true)
					{
					}
					num2 = 31;
					continue;
					IL_0382:
					num2 = 17;
					continue;
					IL_0404:
					num2 = 15;
					continue;
					IL_0497:
					num2 = 10;
					continue;
					IL_04C2:
					num2 = 27;
					continue;
					IL_0544:
					num2 = 3;
					continue;
					IL_05C6:
					num2 = 23;
				}
				IL_02FC:
				IL_05EF:
				this.\u1717 = null;
				return;
			}
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00065508 File Offset: 0x00064508
		public HeaderDecoder(RandomAccessIO ehs, ParameterList pl, HeaderInfo hi)
		{
			int num = 12;
			this.ᜎ = "";
			this.\u1719 = -1;
			this.\u171A = -1;
			base..ctor();
			this.ᜍ = hi;
			pl.checkList('H', ParameterList.toNameArray(HeaderDecoder.ᜌ));
			this.mainHeadOff = ehs.Pos;
			if (ehs.readShort() != -177)
			{
				throw new CorruptedCodestreamException(PdfNamedAction.b("\ud989쎋춍낏ﾑ\uf593\ue495\uf397ﾙ\uee9b뺝펟잡쎣쮥춧쒩\ud8ab躭\udeaf\uddb1삳隵颷\udcb9펻쮽꺿ꛁ\ue4c3Ʂ볇\ueac9룋ꛍ뗏\uf2d1뛓돕뿗동닛냝觟賡菣웥蟧賩쳫髭飯韱퓳闵韷黹駻跽瓿瀁愃朅攇␉", num));
			}
			this.ᜐ = 0;
			do
			{
				this.ᜀ(ehs.readShort(), ehs);
			}
			while ((this.ᜐ & 64) == 0);
			ehs.seek(ehs.Pos - 2);
			this.ᜀ();
		}

		// Token: 0x06000190 RID: 400 RVA: 0x000655BC File Offset: 0x000645BC
		public virtual EntropyDecoder createEntropyDecoder(CodedCBlkDataSrcDec src, ParameterList pl)
		{
			int num = 7;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			pl.checkList('C', ParameterList.toNameArray(EntropyDecoder.ParameterInfo));
			bool booleanParameter = pl.getBooleanParameter(PdfNamedAction.b("욄\ue286ﮈ", num));
			bool booleanParameter2 = pl.getBooleanParameter(PdfNamedAction.b("욄\uf186\uec88力\uef8c\uea8e\ue390", num));
			int intParameter = pl.getIntParameter(PdfNamedAction.b("\ue884\ud886\uf888ﺊ\ue48cﮎ", num));
			return new StdEntropyDecoder(src, this.\u171B, booleanParameter, booleanParameter2, intParameter);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00065660 File Offset: 0x00064660
		public virtual BlkImgDataSrc createColorSpaceMapper(BlkImgDataSrc src, ColorSpace csMap)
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
			return ColorSpaceMapper.createInstance(src, csMap);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x000656A4 File Offset: 0x000646A4
		public virtual BlkImgDataSrc createChannelDefinitionMapper(BlkImgDataSrc src, ColorSpace csMap)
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
			return ChannelDefinitionMapper.createInstance(src, csMap);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x000656E8 File Offset: 0x000646E8
		public virtual BlkImgDataSrc createPalettizedColorSpaceMapper(BlkImgDataSrc src, ColorSpace csMap)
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
			return PalettizedColorSpaceMapper.createInstance(src, csMap);
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0006572C File Offset: 0x0006472C
		public virtual BlkImgDataSrc createResampler(BlkImgDataSrc src, ColorSpace csMap)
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
			return Resampler.createInstance(src, csMap);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00065770 File Offset: 0x00064770
		public virtual ROIDeScaler createROIDeScaler(CBlkQuantDataSrcDec src, ParameterList pl, DecoderSpecs decSpec2)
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
			return ROIDeScaler.createInstance(src, pl, decSpec2);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000657B4 File Offset: 0x000647B4
		public virtual void resetHeaderMarkers()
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
			this.ᜐ &= 16416;
			this.ᜑ = 0;
			this.\u1712 = 0;
			this.\u1713 = 0;
			this.\u1714 = 0;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00065820 File Offset: 0x00064820
		public override string ToString()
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
			return this.ᜎ;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00065864 File Offset: 0x00064864
		public virtual MemoryStream getPackedPktHead(int tile)
		{
			switch (0)
			{
			default:
			{
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_017E;
					case 1:
					{
						int num2;
						int count;
						if (num2 >= count)
						{
							num = 16;
							continue;
						}
						int num3 = (int)this.\u171D[num2];
						MemoryStream memoryStream;
						int num4 = (memoryStream.ReadByte() << 24) | (memoryStream.ReadByte() << 16) | (memoryStream.ReadByte() << 8) | memoryStream.ReadByte();
						byte[] array = new byte[num4];
						memoryStream.Read(array, 0, array.Length);
						byte[] array2 = array;
						this.ᜠ[num3].Write(array2, 0, array2.Length);
						num2++;
						num = 0;
						continue;
					}
					case 2:
					{
						int num3;
						int num5;
						if (num5 >= this.nTileParts[num3])
						{
							num = 13;
							continue;
						}
						int num2 = 0;
						num = 26;
						continue;
					}
					case 3:
						num = 11;
						continue;
					case 4:
						goto IL_017E;
					case 6:
					{
						int num2;
						int num3;
						int num5;
						if (num2 >= this.\u1716[num3][num5])
						{
							num = 28;
							continue;
						}
						byte[] array3 = this.ᜟ[num3][num5][num2];
						this.ᜠ[num3].Write(array3, 0, array3.Length);
						num2++;
						num = 18;
						continue;
					}
					case 7:
					{
						int num2;
						if (num2 >= this.\u1715)
						{
							num = 15;
							continue;
						}
						byte[] array4 = this.\u171E[num2];
						MemoryStream memoryStream2;
						memoryStream2.Write(array4, 0, array4.Length);
						num2++;
						num = 24;
						continue;
					}
					case 8:
						goto IL_022F;
					case 9:
						goto IL_00F4;
					case 10:
						goto IL_01C8;
					case 11:
					{
						if (this.\u1715 != 0)
						{
							num = 19;
							continue;
						}
						int num3 = this.ᜏ - 1;
						num = 20;
						continue;
					}
					case 12:
					{
						int num2;
						if (num2 < 0)
						{
							num = 3;
							continue;
						}
						this.ᜠ[num2] = new MemoryStream();
						num2--;
						num = 25;
						continue;
					}
					case 13:
					{
						int num3;
						num3--;
						num = 23;
						continue;
					}
					case 14:
					{
						this.ᜠ = new MemoryStream[this.ᜏ];
						int num2 = this.ᜏ - 1;
						num = 22;
						continue;
					}
					case 15:
					{
						MemoryStream memoryStream2;
						MemoryStream memoryStream = new MemoryStream(memoryStream2.ToArray());
						int num2 = 0;
						num = 4;
						continue;
					}
					case 16:
						num = 9;
						continue;
					case 17:
					{
						int num3;
						if (num3 >= 0)
						{
							int num5 = 0;
							num = 27;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E3;
						default:
							if (false)
							{
							}
							num = 8;
							continue;
						}
						break;
					}
					case 18:
						goto IL_00E3;
					case 19:
					{
						int count = this.\u171D.Count;
						MemoryStream memoryStream2 = new MemoryStream();
						int num2 = 0;
						num = 21;
						continue;
					}
					case 20:
						goto IL_01F4;
					case 21:
						goto IL_0399;
					case 22:
						goto IL_0138;
					case 23:
						goto IL_01F4;
					case 24:
						goto IL_0399;
					case 25:
						goto IL_0138;
					case 26:
						goto IL_0357;
					case 27:
						goto IL_01C8;
					case 28:
					{
						int num5;
						num5++;
						num = 10;
						continue;
					}
					}
					if (this.ᜠ == null)
					{
						num = 14;
						continue;
					}
					break;
					IL_0138:
					num = 12;
					continue;
					IL_017E:
					num = 1;
					continue;
					IL_01C8:
					num = 2;
					continue;
					IL_01F4:
					num = 17;
					continue;
					IL_0357:
					num = 6;
					continue;
					IL_00E3:
					goto IL_0357;
					IL_0399:
					num = 7;
				}
				IL_00F4:
				IL_022F:
				if (true)
				{
				}
				return new MemoryStream(this.ᜠ[tile].ToArray());
			}
			}
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00065C68 File Offset: 0x00064C68
		// Note: this type is marked as 'beforefieldinit'.
		static HeaderDecoder()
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

		// Token: 0x040001DB RID: 475
		public const char OPT_PREFIX = 'H';

		// Token: 0x040001DC RID: 476
		private const int ᜀ = 1;

		// Token: 0x040001DD RID: 477
		private const int ᜁ = 2;

		// Token: 0x040001DE RID: 478
		private const int ᜂ = 4;

		// Token: 0x040001DF RID: 479
		private string \u2593\u0083\u0097\u0091;

		// Token: 0x040001E0 RID: 480
		private const int ᜃ = 8;

		// Token: 0x040001E1 RID: 481
		private const int ᜄ = 16;

		// Token: 0x040001E2 RID: 482
		private const int ᜅ = 32;

		// Token: 0x040001E3 RID: 483
		private const int ᜆ = 64;

		// Token: 0x040001E4 RID: 484
		private const int ᜇ = 128;

		// Token: 0x040001E5 RID: 485
		private const int ᜈ = 256;

		// Token: 0x040001E6 RID: 486
		private const int ᜉ = 512;

		// Token: 0x040001E7 RID: 487
		private const int ᜊ = 1024;

		// Token: 0x040001E8 RID: 488
		private const int ᜋ = 2048;

		// Token: 0x040001E9 RID: 489
		public const int SOD_FOUND = 8192;

		// Token: 0x040001EA RID: 490
		public const int PPM_FOUND = 16384;

		// Token: 0x040001EB RID: 491
		public const int PPT_FOUND = 32768;

		// Token: 0x040001EC RID: 492
		public const int CRG_FOUND = 65536;

		// Token: 0x040001ED RID: 493
		private static readonly string[][] ᜌ;

		// Token: 0x040001EE RID: 494
		private HeaderInfo ᜍ;

		// Token: 0x040001EF RID: 495
		private string ᜎ;

		// Token: 0x040001F0 RID: 496
		private bool \u25D9\u00A6\u00AB\u0096;

		// Token: 0x040001F1 RID: 497
		private int ᜏ;

		// Token: 0x040001F2 RID: 498
		public int[] nTileParts;

		// Token: 0x040001F3 RID: 499
		private int ᜐ;

		// Token: 0x040001F4 RID: 500
		private int ᜑ;

		// Token: 0x040001F5 RID: 501
		private int \u1712;

		// Token: 0x040001F6 RID: 502
		private int \u1713;

		// Token: 0x040001F7 RID: 503
		private int \u1714;

		// Token: 0x040001F8 RID: 504
		private long[] \u25D8\u00A1\u009Eª;

		// Token: 0x040001F9 RID: 505
		private int \u1715;

		// Token: 0x040001FA RID: 506
		private int[][] \u1716;

		// Token: 0x040001FB RID: 507
		private Hashtable \u1717;

		// Token: 0x040001FC RID: 508
		private int \u1718;

		// Token: 0x040001FD RID: 509
		private int \u1719;

		// Token: 0x040001FE RID: 510
		private int \u171A;

		// Token: 0x040001FF RID: 511
		private DecoderSpecs \u171B;

		// Token: 0x04000200 RID: 512
		internal bool \u171C;

		// Token: 0x04000201 RID: 513
		public int mainHeadOff;

		// Token: 0x04000202 RID: 514
		private ArrayList \u171D;

		// Token: 0x04000203 RID: 515
		private byte[][] \u171E;

		// Token: 0x04000204 RID: 516
		private float[] \u2593\u00A7\u0094\u0088;

		// Token: 0x04000205 RID: 517
		private byte[][][][] ᜟ;

		// Token: 0x04000206 RID: 518
		private MemoryStream[] ᜠ;
	}
}
