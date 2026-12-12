using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image
{
	// Token: 0x0200013B RID: 315
	public class Tiler : ImgDataAdapter, BlkImgDataSrc
	{
		// Token: 0x170002FD RID: 765
		// (get) Token: 0x060009FC RID: 2556 RVA: 0x000B4378 File Offset: 0x000B3378
		public override int TileWidth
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

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x060009FD RID: 2557 RVA: 0x000B43BC File Offset: 0x000B33BC
		public override int TileHeight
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
				return this.ᜐ;
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x060009FE RID: 2558 RVA: 0x000B4400 File Offset: 0x000B3400
		public override int TileIdx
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
				return this.ᜎ * this.ᜇ + this.ᜍ;
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x060009FF RID: 2559 RVA: 0x000B4450 File Offset: 0x000B3450
		public override int TilePartULX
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

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000A00 RID: 2560 RVA: 0x000B4494 File Offset: 0x000B3494
		public override int TilePartULY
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

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000A01 RID: 2561 RVA: 0x000B44D8 File Offset: 0x000B34D8
		public override int ImgULX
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

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000A02 RID: 2562 RVA: 0x000B451C File Offset: 0x000B351C
		public override int ImgULY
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

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000A03 RID: 2563 RVA: 0x000B4560 File Offset: 0x000B3560
		public override int NomTileWidth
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
				return this.ᜅ;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000A04 RID: 2564 RVA: 0x000B45A4 File Offset: 0x000B35A4
		public override int NomTileHeight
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
				return this.ᜆ;
			}
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x000B45E8 File Offset: 0x000B35E8
		public Tiler(BlkImgDataSrc src, int ax, int ay, int px, int py, int nw, int nh)
		{
			int num = 12;
			base..ctor(src);
			this.ᜀ = src;
			this.ᜁ = ax;
			this.ᜂ = ay;
			this.ᜃ = px;
			this.ᜄ = py;
			this.ᜅ = nw;
			this.ᜆ = nh;
			if (src.getNumTiles() != 1)
			{
				throw new ArgumentException(PdfNamedAction.b("\ud989\ue38bﮍ\ue28f\uf191\uf193뚕\uf197\ue999벛\uea9d즟캡솣슥", num));
			}
			if (src.ImgULX == 0)
			{
				if (src.ImgULY == 0)
				{
					if (this.ᜁ >= 0 && this.ᜂ >= 0 && this.ᜃ >= 0 && this.ᜄ >= 0 && this.ᜅ >= 0 && this.ᜆ >= 0 && this.ᜃ <= this.ᜁ)
					{
						if (this.ᜄ <= this.ᜂ)
						{
							if (this.ᜅ == 0)
							{
								this.ᜅ = this.ᜁ + src.ImgWidth - this.ᜃ;
							}
							if (this.ᜆ == 0)
							{
								this.ᜆ = this.ᜂ + src.ImgHeight - this.ᜄ;
							}
							if (this.ᜁ - this.ᜃ >= this.ᜅ)
							{
								this.ᜃ += (this.ᜁ - this.ᜃ) / this.ᜅ * this.ᜅ;
							}
							if (this.ᜂ - this.ᜄ >= this.ᜆ)
							{
								this.ᜄ += (this.ᜂ - this.ᜄ) / this.ᜆ * this.ᜆ;
							}
							if (this.ᜁ - this.ᜃ < this.ᜅ)
							{
								if (this.ᜂ - this.ᜄ < this.ᜆ)
								{
									goto IL_02B5;
								}
							}
							FacilityManager.getMsgLogger().printmsg(1, string.Concat(new object[]
							{
								PdfNamedAction.b("쮉曆揄ﾏﾑ\uf593\ue295\uf197蓮ﶛ\uf29d첟\udba1蒣장첧삩\ud9ab\uddad쒯ힱ킳隵첷펹킻ힽ꺿ꗁ\ue4c3꧅뫇ꏉꯋꟍ뻏\uf2d1ꃓ맕\uf8d7뿙귛ꯝ觟铡藣諥跧蓩飫컭鿯鳱釳훵탷", num),
								this.ᜃ,
								PdfNamedAction.b("ꚉ", num),
								this.ᜄ,
								PdfNamedAction.b("ꎉ겋ﶍﾏ늑\ue093ﺕ聯\uee99벛\uf89d즟킡힣튥袧\udea9얫슭햯銱\udbb3삵\uddb7좹킻\udfbd낿뇁\ue4c3닅ꃇ꿉\ueccbꟍ뷏돑돓돕", num)
							}));
							IL_02B5:
							this.ᜇ = (int)Math.Ceiling((double)(this.ᜁ + src.ImgWidth) / (double)this.ᜅ);
							this.ᜈ = (int)Math.Ceiling((double)(this.ᜂ + src.ImgHeight) / (double)this.ᜆ);
							return;
						}
					}
					throw new ArgumentException(PdfNamedAction.b("쎉\ue28b\uf88d\uf18fﺑﶓ\uf295뢗\uf399\uf19bﾝ잟잡蒣즥\udaa7쎩쮫잭\udeaf麱钳습톷횹햻킽ꞿ\ue2c1ꯃ듅ꇇ귉ꗋꃍ\uf0cf뷑ꛓ\uf6d5뛗뗙뇛럝軟菡裣웥鳧菩胫语탯臱鷳賵鷷", num));
				}
			}
			throw new ArgumentException(PdfNamedAction.b("\ud989\ue38bﮍ\ue28f\uf191\uf193뚕\uf197\ue999벛벝쎟쎡쪣킥즧\ud9a9즫쪭銯", num));
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x000B48F0 File Offset: 0x000B38F0
		public override int getTileCompWidth(int t, int c)
		{
			int num = 9;
			while (t != this.TileIdx)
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
					throw new ApplicationException(PdfNamedAction.b("욆愈\ue08a\ue48c\ue18e\uf690뎒\ue194ﾖﲘ뮚\uea9c\uf69e얠힢춤螦욨춪趬캮醰잲\udcb4\udbb6\udcb8隺\udebc킾곀돂\uaac4꧆곈ꗊ만\uefceꛐ믒볔듖뇘ﯚ드곞쇠跢諤鏦짨苪菬쿮藰鯲郴ퟶ髸軺迼跾搀洂焄✆紈戊愌樎ㄐ㬒瘔瘖甘眚㴜氞䐠圢焤並䔨个Ԭخᄰ尲䜴᜶圸帺䔼䬾ᕀ⩂⥄≆慈扊浌≎㑐❒㵔㡖㵘⡚絜㵞Ѡբ\u0a64ᕦ౨䉪䍬", num));
				}
			}
			return this.ᜉ[c];
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x000B495C File Offset: 0x000B395C
		public override int getTileCompHeight(int t, int c)
		{
			int num = 18;
			for (;;)
			{
				if (true)
				{
				}
				if (t != this.TileIdx)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
				}
				goto IL_0056;
			}
			if (false)
			{
			}
			throw new ApplicationException(PdfNamedAction.b("톏\ue191ﾓﾕ\uf697ﶙ벛\uea9d좟잡蒣톥솧캩\ud8ab욭邯\uddb1튳隵\ud9b7骹좻ힽ겿ꟁ\ue9c3ꗅꟇꟉ볋ꇍ뻏럑뫓ꋕ\uf8d7귙듛럝菟諡쓣迥鯧쫩苫臭蓯틱鷳飵\ud8f7軹铻鯽\u20ff愁焃琅稇漉戋稍』昑紓稕紗㨙㐛紝䄟両䠣إ嬧伩堫稭夯帱儳ḵᄷᨹ医䰽怿ⱁ⅃㹅㱇ṉ╋≍㕏穑絓癕㕗㽙⡛㙝ཟ١ᝣ䙥੧ཀྵ੫ŭɯ\u1771嵳塵", num));
			IL_0056:
			return this.ᜊ[c];
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x000B49C8 File Offset: 0x000B39C8
		public virtual int getFixedPoint(int c)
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
			return this.ᜀ.getFixedPoint(c);
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x000B4A10 File Offset: 0x000B3A10
		public DataBlk getInternCompData(DataBlk blk, int c)
		{
			int num = 5;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (blk.w <= this.ᜉ[c])
					{
						num2 = 5;
						continue;
					}
					goto IL_00C9;
				case 1:
					num2 = 0;
					continue;
				case 2:
					if (true)
					{
					}
					num2 = 6;
					continue;
				case 3:
					if (blk.h > this.ᜊ[c])
					{
						num2 = 4;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A9;
					default:
						goto IL_00F3;
					}
					break;
				case 4:
					goto IL_0077;
				case 5:
					num2 = 3;
					continue;
				case 6:
					goto IL_00A9;
				}
				if (blk.ulx >= 0)
				{
					num2 = 2;
					continue;
				}
				break;
				IL_00A9:
				if (blk.uly < 0)
				{
					break;
				}
				num2 = 1;
			}
			IL_0077:
			IL_00C9:
			throw new ArgumentException(PdfNamedAction.b("솂\ue984\ue886\uea88\ue08a권\ue68e\ue290뎒杖\ue296\ued98\ue89a\uf49cﮞ쒠莢톤쾦첨讪\ud9ac욮\uddb0횲", num));
			IL_00F3:
			if (false)
			{
			}
			int num3 = (int)Math.Ceiling((double)this.ᜁ / (double)this.ᜀ.getCompSubsX(c));
			int num4 = (int)Math.Ceiling((double)this.ᜂ / (double)this.ᜀ.getCompSubsY(c));
			blk.ulx -= num3;
			blk.uly -= num4;
			blk = this.ᜀ.getInternCompData(blk, c);
			blk.ulx += num3;
			blk.uly += num4;
			return blk;
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x000B4B98 File Offset: 0x000B3B98
		public DataBlk getCompData(DataBlk blk, int c)
		{
			int num = 4;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00A9;
				case 1:
					goto IL_0077;
				case 3:
					num2 = 0;
					continue;
				case 4:
					if (blk.w <= this.ᜉ[c])
					{
						num2 = 6;
						continue;
					}
					goto IL_00C9;
				case 5:
					if (blk.h > this.ᜊ[c])
					{
						num2 = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A9;
					default:
						goto IL_00F3;
					}
					break;
				case 6:
					if (true)
					{
					}
					num2 = 5;
					continue;
				case 7:
					num2 = 4;
					continue;
				}
				if (blk.ulx >= 0)
				{
					num2 = 3;
					continue;
				}
				break;
				IL_00A9:
				if (blk.uly < 0)
				{
					break;
				}
				num2 = 7;
			}
			IL_0077:
			IL_00C9:
			throw new ArgumentException(PdfNamedAction.b("삁\ue883\ue985\ueb87\ue189겋\ue78d\ue38f늑ﮓ\ue395\uec97\ue999\uf59b瞧얟芡킣캥춧誩\ud8ab잭\udcafힱ", num));
			IL_00F3:
			if (false)
			{
			}
			int num3 = (int)Math.Ceiling((double)this.ᜁ / (double)this.ᜀ.getCompSubsX(c));
			int num4 = (int)Math.Ceiling((double)this.ᜂ / (double)this.ᜀ.getCompSubsY(c));
			blk.ulx -= num3;
			blk.uly -= num4;
			blk = this.ᜀ.getCompData(blk, c);
			blk.ulx += num3;
			blk.uly += num4;
			return blk;
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x000B4D20 File Offset: 0x000B3D20
		public override void setTile(int x, int y)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				int num2 = 39;
				for (;;)
				{
					int num3;
					int num4;
					int numComps;
					int num5;
					int num6;
					int num7;
					int num8;
					int num9;
					int num10;
					int num11;
					switch (num2)
					{
					case 0:
						if (y >= 0)
						{
							num2 = 37;
							continue;
						}
						goto IL_023F;
					case 1:
						goto IL_01AB;
					case 2:
						num3 = this.ᜄ + (y + 1) * this.ᜆ;
						goto IL_045E;
					case 3:
						if (num4 >= numComps)
						{
							num2 = 13;
							continue;
						}
						this.ᜋ[num4] = (int)Math.Ceiling((double)num5 / (double)this.ᜀ.getCompSubsX(num4));
						this.ᜌ[num4] = (int)Math.Ceiling((double)num6 / (double)this.ᜀ.getCompSubsY(num4));
						this.ᜉ[num4] = (int)Math.Ceiling((double)num7 / (double)this.ᜀ.getCompSubsX(num4)) - this.ᜋ[num4];
						this.ᜊ[num4] = (int)Math.Ceiling((double)num8 / (double)this.ᜀ.getCompSubsY(num4)) - this.ᜌ[num4];
						num4++;
						num2 = 1;
						continue;
					case 4:
						num3 = this.ᜂ + this.ᜀ.ImgHeight;
						goto IL_045E;
					case 5:
						if (this.ᜌ == null)
						{
							num2 = 11;
							continue;
						}
						goto IL_02F5;
					case 6:
						num9 = this.ᜁ + this.ᜀ.ImgWidth;
						goto IL_01ED;
					case 7:
						if (x == 0)
						{
							num2 = 19;
							continue;
						}
						num2 = 21;
						continue;
					case 8:
						this.ᜋ = new int[numComps];
						num2 = 32;
						continue;
					case 9:
						if (y >= this.ᜈ)
						{
							num2 = 23;
							continue;
						}
						this.ᜍ = x;
						this.ᜎ = y;
						num2 = 7;
						continue;
					case 10:
						if (true)
						{
						}
						goto IL_04C4;
					case 11:
						this.ᜌ = new int[numComps];
						num2 = 14;
						continue;
					case 12:
						if (x == this.ᜇ - 1)
						{
							num2 = 26;
							continue;
						}
						num2 = 24;
						continue;
					case 13:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01EE;
						default:
							goto IL_01E2;
						}
						break;
					case 14:
						goto IL_02F5;
					case 15:
						num2 = 4;
						continue;
					case 16:
						this.ᜉ = new int[numComps];
						num2 = 17;
						continue;
					case 17:
						goto IL_0130;
					case 18:
						num2 = 29;
						continue;
					case 19:
						num2 = 25;
						continue;
					case 20:
						if (this.ᜉ == null)
						{
							num2 = 16;
							continue;
						}
						goto IL_0130;
					case 21:
						num10 = this.ᜃ + x * this.ᜅ;
						goto IL_0309;
					case 22:
						if (this.ᜋ == null)
						{
							num2 = 8;
							continue;
						}
						goto IL_0290;
					case 23:
						goto IL_012B;
					case 24:
						num9 = this.ᜃ + (x + 1) * this.ᜅ;
						goto IL_01ED;
					case 25:
						num10 = this.ᜁ;
						goto IL_0309;
					case 26:
						num2 = 6;
						continue;
					case 27:
						goto IL_01AB;
					case 28:
						this.ᜊ = new int[numComps];
						num2 = 10;
						continue;
					case 29:
						num11 = this.ᜂ;
						goto IL_017F;
					case 30:
						if (y == 0)
						{
							num2 = 18;
							continue;
						}
						num2 = 33;
						continue;
					case 31:
						num2 = 0;
						continue;
					case 32:
						goto IL_0290;
					case 33:
						num11 = this.ᜄ + y * this.ᜆ;
						goto IL_017F;
					case 34:
						if (this.ᜊ == null)
						{
							num2 = 28;
							continue;
						}
						goto IL_04C4;
					case 35:
						if (y == this.ᜈ - 1)
						{
							num2 = 15;
							continue;
						}
						num2 = 2;
						continue;
					case 36:
						if (x < this.ᜇ)
						{
							num2 = 38;
							continue;
						}
						goto IL_023F;
					case 37:
						num2 = 36;
						continue;
					case 38:
						num2 = 9;
						continue;
					}
					if (x >= 0)
					{
						num2 = 31;
						continue;
					}
					break;
					IL_0130:
					num2 = 34;
					continue;
					IL_017F:
					num6 = num11;
					num2 = 12;
					continue;
					IL_01AB:
					num2 = 3;
					continue;
					IL_01EE:
					num2 = 35;
					continue;
					IL_01ED:
					num7 = num9;
					goto IL_01EE;
					IL_0290:
					num2 = 5;
					continue;
					IL_02F5:
					num4 = 0;
					num2 = 27;
					continue;
					IL_0309:
					num5 = num10;
					num2 = 30;
					continue;
					IL_045E:
					num8 = num3;
					this.ᜏ = num7 - num5;
					this.ᜐ = num8 - num6;
					numComps = this.ᜀ.NumComps;
					num2 = 20;
					continue;
					IL_04C4:
					num2 = 22;
				}
				IL_012B:
				goto IL_023F;
				IL_01E2:
				if (false)
				{
				}
				return;
				IL_023F:
				throw new ArgumentException(PdfNamedAction.b("\udd88\ue28a\ue18c\uea8e뚐\ue092떔ﺖ\uf798ﾚ\uf89c\ue79e쒠킢薤좦\udca8\udfaa趬삮ힰ鎲ힴ\ud8b6첸햺\ud9bc첾", num));
			}
			}
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x000B527C File Offset: 0x000B427C
		public override void nextTile()
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_007A;
				case 1:
					if (this.ᜍ < this.ᜇ - 1)
					{
						num = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007A;
					default:
						goto IL_00C9;
					}
					break;
				case 2:
					goto IL_0092;
				case 3:
					goto IL_006A;
				case 4:
					num = 0;
					continue;
				case 5:
					if (true)
					{
					}
					break;
				}
				if (this.ᜍ == this.ᜇ - 1)
				{
					num = 4;
					continue;
				}
				IL_004A:
				num = 1;
				continue;
				IL_007A:
				if (this.ᜎ != this.ᜈ - 1)
				{
					goto IL_004A;
				}
				num = 2;
			}
			IL_006A:
			this.setTile(this.ᜍ + 1, this.ᜎ);
			return;
			IL_0092:
			throw new NoNextElementException();
			IL_00C9:
			if (false)
			{
			}
			this.setTile(0, this.ᜎ + 1);
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x000B5368 File Offset: 0x000B4368
		public override Coord getTile(Coord co)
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
				if (co == null)
				{
					return new Coord(this.ᜍ, this.ᜎ);
				}
				break;
			}
			if (true)
			{
			}
			co.x = this.ᜍ;
			co.y = this.ᜎ;
			return co;
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x000B53D4 File Offset: 0x000B43D4
		public override int getCompULX(int c)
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
			return this.ᜋ[c];
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x000B5418 File Offset: 0x000B4418
		public override int getCompULY(int c)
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
			return this.ᜌ[c];
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x000B545C File Offset: 0x000B445C
		public override Coord getNumTiles(Coord co)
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
					return new Coord(this.ᜇ, this.ᜈ);
				}
				break;
			}
			co.x = this.ᜇ;
			co.y = this.ᜈ;
			return co;
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x000B54C8 File Offset: 0x000B44C8
		public override int getNumTiles()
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
			return this.ᜇ * this.ᜈ;
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x000B5510 File Offset: 0x000B4510
		public Coord getTilingOrigin(Coord co)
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
				if (co == null)
				{
					return new Coord(this.ᜃ, this.ᜄ);
				}
				break;
			}
			if (true)
			{
			}
			co.x = this.ᜃ;
			co.y = this.ᜄ;
			return co;
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x000B557C File Offset: 0x000B457C
		public override string ToString()
		{
			int num = 2;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return string.Concat(new object[]
			{
				PdfNamedAction.b("푿\ueb81\ue883\ue385慎낉겋ﶍﾏ\ue791\ue693\uf595ﶗꞙ벛", num),
				this.ᜀ,
				PdfNamedAction.b("詿", num),
				this.getNumTiles(),
				PdfNamedAction.b("ꁿ\uf681\ued83\uea85\ued87ꊉﾋꞍ벏늑望秊\uf597\uf399\uf29bﾝ첟芡펣쾥첧\udea9쒫鎭", num),
				this.ᜅ,
				PdfNamedAction.b("걿ꊁ\uea83\ue985\ue587\ue389\ue28b\uef8dﲏ늑ﲓ\uf395\uf197ﶙ\uf49b\uea9d鶟", num),
				this.ᜆ
			});
		}

		// Token: 0x0400094C RID: 2380
		private BlkImgDataSrc ᜀ;

		// Token: 0x0400094D RID: 2381
		private int ᜁ;

		// Token: 0x0400094E RID: 2382
		private int ᜂ;

		// Token: 0x0400094F RID: 2383
		private int ᜃ;

		// Token: 0x04000950 RID: 2384
		private int ᜄ;

		// Token: 0x04000951 RID: 2385
		private string[] \u2460\u00AC\u00A5\u0097;

		// Token: 0x04000952 RID: 2386
		private bool \u2460\u008C\u0087\u009D;

		// Token: 0x04000953 RID: 2387
		private int ᜅ;

		// Token: 0x04000954 RID: 2388
		private int ᜆ;

		// Token: 0x04000955 RID: 2389
		private int ᜇ;

		// Token: 0x04000956 RID: 2390
		private int ᜈ;

		// Token: 0x04000957 RID: 2391
		private int[] ᜉ;

		// Token: 0x04000958 RID: 2392
		private int[] ᜊ;

		// Token: 0x04000959 RID: 2393
		private int[] ᜋ;

		// Token: 0x0400095A RID: 2394
		private int[] ᜌ;

		// Token: 0x0400095B RID: 2395
		private int ᜍ;

		// Token: 0x0400095C RID: 2396
		private int ᜎ;

		// Token: 0x0400095D RID: 2397
		private bool \u25D9\u008F\u009C\u0084;

		// Token: 0x0400095E RID: 2398
		private int ᜏ;

		// Token: 0x0400095F RID: 2399
		private int ᜐ;
	}
}
