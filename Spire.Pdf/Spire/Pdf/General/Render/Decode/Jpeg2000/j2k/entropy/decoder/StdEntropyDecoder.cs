using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.decoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.decoder
{
	// Token: 0x02000D21 RID: 3361
	public class StdEntropyDecoder : EntropyDecoder
	{
		// Token: 0x060065D3 RID: 26067 RVA: 0x00510394 File Offset: 0x0050F394
		public StdEntropyDecoder(CodedCBlkDataSrcDec src, DecoderSpecs decSpec, bool doer, bool verber, int mQuit)
			: base(src)
		{
			this.ᜡ = decSpec;
			this.ᜣ = doer;
			this.ᜤ = verber;
			this.ᝂ = mQuit;
			this.ᜫ = new int[(decSpec.cblks.MaxCBlkWidth + 2) * ((decSpec.cblks.MaxCBlkHeight + 1) / 2 + 2)];
		}

		// Token: 0x060065D4 RID: 26068 RVA: 0x005103F0 File Offset: 0x0050F3F0
		public override DataBlk getCodeBlock(int c, int m, int n, SubbandSyn sb, DataBlk cblk)
		{
			int num = 5;
			switch (0)
			{
			default:
				for (;;)
				{
					ByteInputBuffer byteInputBuffer = null;
					this.ᝁ = this.src.getCodeBlock(c, m, n, sb, 1, -1, this.ᝁ);
					this.ᜢ = (int)this.ᜡ.ecopts.getTileCompVal(this.tIdx, c);
					ArrayUtil.intArraySet(this.ᜫ, 0);
					int num2 = 65;
					for (;;)
					{
						bool flag;
						int num3;
						int num4;
						int num5;
						bool flag2;
						int num6;
						int num7;
						bool flag3;
						bool flag4;
						bool flag5;
						bool flag6;
						int orientation;
						int[] array;
						int[] array2;
						switch (num2)
						{
						case 0:
							goto IL_10E6;
						case 1:
							goto IL_095A;
						case 2:
							goto IL_0620;
						case 3:
							goto IL_086D;
						case 4:
							cblk = new DataBlkInt();
							num2 = 51;
							continue;
						case 5:
							if (flag)
							{
								num2 = 125;
								continue;
							}
							goto IL_0599;
						case 6:
							byteInputBuffer = new ByteInputBuffer(this.ᝁ.data, 0, num3);
							this.ᜠ = new MQDecoder(byteInputBuffer, 19, StdEntropyDecoder.ᜪ);
							num2 = 20;
							continue;
						case 7:
							num4 = this.ᝁ.tsLengths[0];
							goto IL_0BBC;
						case 8:
							if (this.ᜤ)
							{
								num2 = 72;
								continue;
							}
							goto IL_06A0;
						case 9:
							if (num5 < 31 - StdEntropyCoderOptions.NUM_NON_BYPASS_MS_BP - this.ᝁ.skipMSBP)
							{
								num2 = 41;
								continue;
							}
							goto IL_048E;
						case 10:
							num2 = 112;
							continue;
						case 11:
							num2 = 27;
							continue;
						case 12:
							num4 = this.ᝁ.dl;
							goto IL_0BBC;
						case 13:
							goto IL_1070;
						case 14:
							if (!this.ᜣ)
							{
								num2 = 86;
								continue;
							}
							goto IL_1114;
						case 15:
							if (this.ᜣ)
							{
								num2 = 77;
								continue;
							}
							return cblk;
						case 16:
							num2 = 42;
							continue;
						case 17:
							flag2 = 31 - StdEntropyCoderOptions.NUM_NON_BYPASS_MS_BP - this.ᝁ.skipMSBP >= num5;
							goto IL_080B;
						case 18:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_BYPASS) != 0)
							{
								num2 = 87;
								continue;
							}
							num2 = 74;
							continue;
						case 19:
							goto IL_06B5;
						case 20:
							goto IL_0D3A;
						case 21:
							if (num6 > 0)
							{
								num2 = 117;
								continue;
							}
							goto IL_1114;
						case 22:
							this.ᜟ.ᜀ(null, -1, this.ᝁ.tsLengths[++num7]);
							num2 = 56;
							continue;
						case 23:
							goto IL_11C3;
						case 24:
							goto IL_09A6;
						case 25:
							goto IL_09A6;
						case 26:
							if (num5 >= 0)
							{
								num2 = 16;
								continue;
							}
							goto IL_086D;
						case 27:
							if (num5 < 31 - StdEntropyCoderOptions.NUM_NON_BYPASS_MS_BP - this.ᝁ.skipMSBP)
							{
								num2 = 70;
								continue;
							}
							goto IL_10E6;
						case 28:
							flag3 = false;
							goto IL_07B1;
						case 29:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_BYPASS) != 0)
							{
								num2 = 119;
								continue;
							}
							goto IL_048E;
						case 30:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_TERM_PASS) != 0)
							{
								num2 = 22;
								continue;
							}
							goto IL_0CDF;
						case 31:
							if (!this.ᜣ)
							{
								num2 = 54;
								continue;
							}
							goto IL_1114;
						case 32:
							if (this.ᝁ.nTrunc <= 0)
							{
								num2 = 2;
								continue;
							}
							num2 = 49;
							continue;
						case 33:
							flag3 = true;
							goto IL_07B1;
						case 34:
							this.ᜠ.nextSegment(null, -1, this.ᝁ.tsLengths[++num7]);
							num2 = 66;
							continue;
						case 35:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_TERM_PASS) == 0)
							{
								num2 = 58;
								continue;
							}
							num2 = 33;
							continue;
						case 36:
							num2 = 123;
							continue;
						case 37:
							goto IL_0C75;
						case 38:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_BYPASS) != 0)
							{
								num2 = 135;
								continue;
							}
							num2 = 61;
							continue;
						case 39:
							if (this.ᜟ == null)
							{
								num2 = 121;
								continue;
							}
							goto IL_090B;
						case 40:
							flag2 = true;
							goto IL_080B;
						case 41:
							this.ᜟ.ᜀ(null, -1, this.ᝁ.tsLengths[++num7]);
							flag4 = (this.ᜢ & StdEntropyCoderOptions.OPT_TERM_PASS) != 0;
							flag = this.ᜁ(cblk, this.ᜟ, num5, this.ᜫ, flag4);
							num6--;
							num2 = 78;
							continue;
						case 42:
							if (num6 > 0)
							{
								num2 = 120;
								continue;
							}
							goto IL_086D;
						case 43:
							num2 = 18;
							continue;
						case 44:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_BYPASS) != 0)
							{
								num2 = 52;
								continue;
							}
							num2 = 28;
							continue;
						case 45:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_TERM_PASS) != 0)
							{
								num2 = 34;
								continue;
							}
							goto IL_04BC;
						case 46:
							num2 = 14;
							continue;
						case 47:
							goto IL_06BA;
						case 48:
							flag5 = 31 - StdEntropyCoderOptions.NUM_NON_BYPASS_MS_BP - this.ᝁ.skipMSBP > num5;
							goto IL_0F54;
						case 49:
							if (this.ᝁ.tsLengths != null)
							{
								num2 = 131;
								continue;
							}
							num2 = 12;
							continue;
						case 50:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_TERM_PASS) == 0)
							{
								num2 = 106;
								continue;
							}
							goto IL_03D9;
						case 51:
							goto IL_0B1C;
						case 52:
							num2 = 92;
							continue;
						case 53:
							goto IL_08E7;
						case 54:
							goto IL_0E3A;
						case 55:
							num2 = 115;
							continue;
						case 56:
							goto IL_0CDF;
						case 57:
							goto IL_0DB7;
						case 58:
							num2 = 44;
							continue;
						case 59:
							goto IL_06A0;
						case 60:
							goto IL_0DB7;
						case 61:
							flag5 = false;
							goto IL_0F54;
						case 62:
							num2 = 15;
							continue;
						case 63:
							if (num6 <= 0)
							{
								num2 = 96;
								continue;
							}
							num2 = 29;
							continue;
						case 64:
							if (!this.ᜣ)
							{
								num2 = 130;
								continue;
							}
							goto IL_1114;
						case 65:
							if (cblk == null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0B1C;
						case 66:
							goto IL_04BC;
						case 67:
							flag6 = true;
							goto IL_0E65;
						case 68:
							num2 = 39;
							continue;
						case 69:
							if (flag)
							{
								num2 = 46;
								continue;
							}
							goto IL_095A;
						case 70:
							goto IL_03D9;
						case 71:
							goto IL_095A;
						case 72:
							FacilityManager.getMsgLogger().printmsg(2, string.Concat(new object[]
							{
								PdfNamedAction.b("욂\uf784\uf586\ue688力권\ueb8e\uf490\ue792\uf094\uf496\ued98ﺚ列뾞삠힢薤얦삨\udfaa肬\udfae\uddb0튲\udbb4튶馸", num),
								num5,
								PdfNamedAction.b("ꎂ\uec84\ue986ꦈ\ue88a\ue28c\ueb8e\uf490뺒\uf794ﮖ\uf698\uf89a\uf69c뾞覠", num),
								m,
								PdfNamedAction.b("꾂", num),
								n,
								PdfNamedAction.b("ꪂꦄꞆ愈\ue98a튌\ue68e\uf590\ueb92떔", num),
								sb.sbandIdx,
								PdfNamedAction.b("꾂ꖄ\uf586\uec88\uf88aꎌ꾎\ufd90\uf692\ue394\uf296\uf598뮚", num),
								sb.resLvl,
								PdfNamedAction.b("궂ꖄ쒆\ue688\ue58a\uee8c\uea8e\uf090ﾒﲔ練ﺘ떚뎜놞", num)
							}));
							num2 = 59;
							continue;
						case 73:
							goto IL_084F;
						case 74:
							flag6 = false;
							goto IL_0E65;
						case 75:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_BYPASS) != 0)
							{
								num2 = 11;
								continue;
							}
							goto IL_10E6;
						case 76:
							num2 = 105;
							continue;
						case 77:
							num2 = 8;
							continue;
						case 78:
							if (num6 > 0)
							{
								num2 = 85;
								continue;
							}
							goto IL_1114;
						case 79:
							flag2 = false;
							goto IL_080B;
						case 80:
							num2 = 38;
							continue;
						case 81:
							this.ᜠ.nextSegment(null, -1, this.ᝁ.tsLengths[++num7]);
							num2 = 93;
							continue;
						case 82:
							num2 = 64;
							continue;
						case 83:
							if (this.ᝂ != -1)
							{
								num2 = 126;
								continue;
							}
							goto IL_08E7;
						case 84:
							num2 = 63;
							continue;
						case 85:
							num2 = 90;
							continue;
						case 86:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_11C3;
							default:
								if (false)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						case 87:
							num2 = 97;
							continue;
						case 88:
							if (this.ᜠ == null)
							{
								num2 = 6;
								continue;
							}
							this.ᜠ.nextSegment(this.ᝁ.data, 0, num3);
							this.ᜠ.resetCtxts();
							num2 = 114;
							continue;
						case 89:
							if (!this.ᜣ)
							{
								num2 = 124;
								continue;
							}
							goto IL_1114;
						case 90:
							if (flag)
							{
								num2 = 23;
								continue;
							}
							goto IL_0E3A;
						case 91:
							if (num5 >= 0)
							{
								num2 = 84;
								continue;
							}
							goto IL_1114;
						case 92:
							flag3 = 31 - StdEntropyCoderOptions.NUM_NON_BYPASS_MS_BP - this.ᝁ.skipMSBP > num5;
							goto IL_07B1;
						case 93:
							goto IL_040A;
						case 94:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_TERM_PASS) == 0)
							{
								num2 = 100;
								continue;
							}
							num2 = 40;
							continue;
						case 95:
							if (num6 > 0)
							{
								num2 = 36;
								continue;
							}
							goto IL_1114;
						case 96:
							goto IL_1114;
						case 97:
							flag6 = 31 - StdEntropyCoderOptions.NUM_NON_BYPASS_MS_BP - this.ᝁ.skipMSBP >= num5;
							goto IL_0E65;
						case 98:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_BYPASS) != 0)
							{
								num2 = 68;
								continue;
							}
							goto IL_090B;
						case 99:
							num2 = 118;
							continue;
						case 100:
							num2 = 101;
							continue;
						case 101:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_BYPASS) != 0)
							{
								num2 = 136;
								continue;
							}
							num2 = 79;
							continue;
						case 102:
							switch (orientation)
							{
							case 0:
							case 2:
								array = StdEntropyDecoder.ᜥ;
								num2 = 24;
								continue;
							case 1:
								array = StdEntropyDecoder.ᜦ;
								num2 = 138;
								continue;
							case 3:
								array = StdEntropyDecoder.ᜧ;
								num2 = 25;
								continue;
							default:
								num2 = 10;
								continue;
							}
							break;
						case 103:
							byteInputBuffer = this.ᜠ.ByteInputBuffer;
							num2 = 73;
							continue;
						case 104:
							if (byteInputBuffer == null)
							{
								num2 = 103;
								continue;
							}
							goto IL_084F;
						case 105:
							if (!this.ᜣ)
							{
								num2 = 133;
								continue;
							}
							goto IL_1114;
						case 106:
							num2 = 75;
							continue;
						case 107:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_TERM_PASS) != 0)
							{
								num2 = 81;
								continue;
							}
							goto IL_040A;
						case 108:
							if (flag)
							{
								num2 = 62;
								continue;
							}
							return cblk;
						case 109:
							if (flag)
							{
								num2 = 76;
								continue;
							}
							goto IL_0EF1;
						case 110:
							goto IL_0C75;
						case 111:
							num2 = 32;
							continue;
						case 112:
							goto IL_0EEC;
						case 113:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_TERM_PASS) == 0)
							{
								num2 = 43;
								continue;
							}
							num2 = 67;
							continue;
						case 114:
							goto IL_0D3A;
						case 115:
							if (array2.Length < this.ᝁ.w * this.ᝁ.h)
							{
								num2 = 13;
								continue;
							}
							ArrayUtil.intArraySet(array2, 0);
							num2 = 60;
							continue;
						case 116:
							goto IL_090B;
						case 117:
							num2 = 109;
							continue;
						case 118:
							if (!this.ᜣ)
							{
								num2 = 47;
								continue;
							}
							goto IL_086D;
						case 119:
							num2 = 9;
							continue;
						case 120:
							num2 = 113;
							continue;
						case 121:
							num2 = 104;
							continue;
						case 122:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_TERM_PASS) == 0)
							{
								num2 = 80;
								continue;
							}
							num2 = 127;
							continue;
						case 123:
							if (flag)
							{
								num2 = 82;
								continue;
							}
							goto IL_0399;
						case 124:
							goto IL_0599;
						case 125:
							num2 = 89;
							continue;
						case 126:
							num2 = 128;
							continue;
						case 127:
							flag5 = true;
							goto IL_0F54;
						case 128:
							if (this.ᝂ * 3 - 2 < num6)
							{
								num2 = 129;
								continue;
							}
							goto IL_08E7;
						case 129:
							num6 = this.ᝂ * 3 - 2;
							num2 = 53;
							continue;
						case 130:
							goto IL_0399;
						case 131:
							num2 = 7;
							continue;
						case 132:
							if (flag)
							{
								num2 = 99;
								continue;
							}
							goto IL_06BA;
						case 133:
							goto IL_0EF1;
						case 134:
							if (this.ᝁ.nl > 0)
							{
								num2 = 111;
								continue;
							}
							return cblk;
						case 135:
							num2 = 48;
							continue;
						case 136:
							num2 = 17;
							continue;
						case 137:
							if (array2 != null)
							{
								num2 = 55;
								continue;
							}
							goto IL_1070;
						case 138:
							goto IL_09A6;
						}
						break;
						IL_0399:
						num2 = 45;
						continue;
						IL_03D9:
						this.ᜠ.nextSegment(null, -1, this.ᝁ.tsLengths[++num7]);
						num2 = 0;
						continue;
						IL_040A:
						flag4 = (this.ᜢ & StdEntropyCoderOptions.OPT_TERM_PASS) != 0;
						flag = this.ᜁ(cblk, this.ᜠ, num5, this.ᜫ, array, flag4);
						num6--;
						num2 = 95;
						continue;
						IL_048E:
						num2 = 107;
						continue;
						IL_04BC:
						num2 = 122;
						continue;
						IL_0599:
						num5--;
						num2 = 71;
						continue;
						IL_06A0:
						this.ᜀ(cblk, num5);
						num2 = 19;
						continue;
						IL_06BA:
						if (true)
						{
						}
						num5--;
						num2 = 3;
						continue;
						IL_07B1:
						flag4 = flag3;
						flag = this.ᜀ(cblk, this.ᜟ, num5, this.ᜫ, flag4);
						num2 = 37;
						continue;
						IL_080B:
						flag4 = flag2;
						flag = this.ᜀ(cblk, this.ᜠ, num5, this.ᜫ, array, flag4);
						num6--;
						num2 = 5;
						continue;
						IL_084F:
						this.ᜟ = new ByteToBitInput(byteInputBuffer);
						num2 = 116;
						continue;
						IL_086D:
						num2 = 69;
						continue;
						IL_08E7:
						num2 = 26;
						continue;
						IL_090B:
						orientation = sb.orientation;
						num2 = 102;
						continue;
						IL_095A:
						num2 = 91;
						continue;
						IL_09A6:
						num5 = 30 - this.ᝁ.skipMSBP;
						num2 = 83;
						continue;
						IL_0B1C:
						cblk.progressive = this.ᝁ.prog;
						cblk.ulx = this.ᝁ.ulx;
						cblk.uly = this.ᝁ.uly;
						cblk.w = this.ᝁ.w;
						cblk.h = this.ᝁ.h;
						cblk.offset = 0;
						cblk.scanw = cblk.w;
						array2 = (int[])cblk.Data;
						num2 = 137;
						continue;
						IL_0BBC:
						num3 = num4;
						num7 = 0;
						num6 = this.ᝁ.nTrunc;
						num2 = 88;
						continue;
						IL_0C75:
						num6--;
						num2 = 21;
						continue;
						IL_0CDF:
						num2 = 35;
						continue;
						IL_0D3A:
						flag = false;
						num2 = 98;
						continue;
						IL_0DB7:
						num2 = 134;
						continue;
						IL_0E3A:
						num2 = 30;
						continue;
						IL_0E65:
						flag4 = flag6;
						flag = this.ᜀ(cblk, this.ᜠ, num5, this.ᜫ, array, flag4);
						num6--;
						num2 = 132;
						continue;
						IL_0EF1:
						num2 = 50;
						continue;
						IL_0F54:
						flag4 = flag5;
						flag = this.ᜀ(cblk, this.ᜠ, num5, this.ᜫ, flag4);
						num2 = 110;
						continue;
						IL_1070:
						array2 = new int[this.ᝁ.w * this.ᝁ.h];
						cblk.Data = array2;
						num2 = 57;
						continue;
						IL_10E6:
						num2 = 94;
						continue;
						IL_1114:
						num2 = 108;
						continue;
						IL_11C3:
						num2 = 31;
					}
				}
				IL_0620:
				return cblk;
				IL_06B5:
				return cblk;
				IL_0EEC:
				throw new ApplicationException(PdfNamedAction.b("즂쾄떆릈뮊붌꾎\uf890ﶒ\ue194\uf296\ueb98\uf59aﲜ\uf39e膠욢\ud7a4햦욨\ud9aa", num));
			}
		}

		// Token: 0x060065D5 RID: 26069 RVA: 0x005115EC File Offset: 0x005105EC
		public override DataBlk getInternCodeBlock(int c, int m, int n, SubbandSyn sb, DataBlk cblk)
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
			return this.getCodeBlock(c, m, n, sb, cblk);
		}

		// Token: 0x060065D6 RID: 26070 RVA: 0x00511634 File Offset: 0x00510634
		private bool ᜁ(DataBlk A_0, MQDecoder A_1, int A_2, int[] A_3, int[] A_4, bool A_5)
		{
			switch (0)
			{
			default:
			{
				bool flag2;
				for (;;)
				{
					int scanw = A_0.scanw;
					int num = A_0.w + 2;
					int num2 = num * StdEntropyCoderOptions.STRIPE_HEIGHT / 2 - A_0.w;
					int num3 = scanw * StdEntropyCoderOptions.STRIPE_HEIGHT - A_0.w;
					int num4 = 1 << A_2;
					int num5 = num4 >> 1;
					int num6 = num4 | num5;
					int[] array = (int[])A_0.Data;
					int num7 = (A_0.h + StdEntropyCoderOptions.STRIPE_HEIGHT - 1) / StdEntropyCoderOptions.STRIPE_HEIGHT;
					bool flag = (this.ᜢ & StdEntropyCoderOptions.OPT_VERT_STR_CAUSAL) != 0;
					int num8 = -num - 1;
					int num9 = -num + 1;
					int num10 = num + 1;
					int num11 = num - 1;
					int num12 = A_0.offset;
					int num13 = num + 1;
					int num14 = num7 - 1;
					int num15 = 46;
					for (;;)
					{
						int num16;
						int num17;
						int num19;
						int num20;
						int num22;
						switch (num15)
						{
						case 0:
							if (A_1.decodeSymbol(A_4[num16 & 255]) != 0)
							{
								num15 = 47;
								continue;
							}
							num16 |= 16384;
							num15 = 20;
							continue;
						case 1:
							goto IL_0410;
						case 2:
							if (num17 >= 3)
							{
								num15 = 22;
								continue;
							}
							goto IL_0C38;
						case 3:
							goto IL_0C38;
						case 4:
						{
							int num18;
							num18 += scanw;
							num15 = 74;
							continue;
						}
						case 5:
							goto IL_0C38;
						case 6:
							if (A_5)
							{
								num15 = 63;
								continue;
							}
							goto IL_0410;
						case 7:
							num15 = 57;
							continue;
						case 8:
							num15 = 0;
							continue;
						case 9:
							goto IL_02BD;
						case 10:
							if (!flag)
							{
								num15 = 73;
								continue;
							}
							goto IL_037B;
						case 11:
							if (num12 >= num19)
							{
								num15 = 60;
								continue;
							}
							num20 = num13;
							num16 = A_3[num20];
							num15 = 28;
							continue;
						case 12:
							num16 |= 49152 | StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1736 | StdEntropyDecoder.ᜱ;
							num15 = 10;
							continue;
						case 13:
							if (num17 < 4)
							{
								num15 = 66;
								continue;
							}
							num15 = 67;
							continue;
						case 14:
							num16 |= 49152 | StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1736 | StdEntropyDecoder.ᜱ;
							A_3[num20 - num] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1737 | StdEntropyDecoder.\u1732;
							A_3[num20 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 128 | 4096 | StdEntropyDecoder.\u1738;
							A_3[num20 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 64 | 2048 | StdEntropyDecoder.\u1739;
							num15 = 42;
							continue;
						case 15:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_RESET_MQ) != 0)
							{
								num15 = 36;
								continue;
							}
							return flag2;
						case 16:
							if (num14 == 0)
							{
								num15 = 61;
								continue;
							}
							num15 = 39;
							continue;
						case 17:
							goto IL_0CA8;
						case 18:
						{
							int num21;
							if (num21 != 0)
							{
								num15 = 12;
								continue;
							}
							num16 |= 49152 | StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1736;
							num15 = 25;
							continue;
						}
						case 19:
							if (num14 < 0)
							{
								num15 = 35;
								continue;
							}
							num15 = 16;
							continue;
						case 20:
							goto IL_0902;
						case 21:
							goto IL_0C38;
						case 22:
							num20 += num;
							num16 = A_3[num20];
							num15 = 31;
							continue;
						case 23:
							num22 = A_0.h - (num7 - 1) * StdEntropyCoderOptions.STRIPE_HEIGHT;
							goto IL_0C4E;
						case 24:
							goto IL_0902;
						case 25:
							if (!flag)
							{
								num15 = 64;
								continue;
							}
							goto IL_0863;
						case 26:
							goto IL_0CA8;
						case 27:
							goto IL_04FB;
						case 28:
							if ((~(num16 != 0) & (num16 << 2) & StdEntropyDecoder.\u173C) != 0)
							{
								num15 = 50;
								continue;
							}
							goto IL_0984;
						case 29:
							A_3[num20 + num8] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u173B;
							A_3[num20 + num9] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u173A;
							num15 = 27;
							continue;
						case 30:
							goto IL_0C83;
						case 31:
							if ((~(num16 != 0) & (num16 << 2) & StdEntropyDecoder.\u173C) != 0)
							{
								num15 = 70;
								continue;
							}
							goto IL_0C38;
						case 32:
							goto IL_02BD;
						case 33:
						{
							int num23 = StdEntropyDecoder.ᜨ[spr\u238D.ᜀ(num16, StdEntropyDecoder.\u173F) & StdEntropyDecoder.ᝀ];
							int num21 = A_1.decodeSymbol(num23 & 15) ^ spr\u238D.ᜀ(num23, 31);
							int num18;
							array[num18] = (num21 << 31) | num6;
							A_3[num20 + num11] |= 8196;
							A_3[num20 + num10] |= 8200;
							num15 = 68;
							continue;
						}
						case 34:
						{
							int num18;
							num18 += scanw;
							num15 = 55;
							continue;
						}
						case 35:
							flag2 = false;
							num15 = 6;
							continue;
						case 36:
							A_1.resetCtxts();
							num15 = 77;
							continue;
						case 37:
							num16 |= StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜭ | 8192 | 16 | 512;
							A_3[num20 + num] |= 9248;
							A_3[num20 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 2 | StdEntropyDecoder.\u1734 | StdEntropyDecoder.ᜯ;
							A_3[num20 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 1 | StdEntropyDecoder.\u1735 | StdEntropyDecoder.ᜰ;
							num15 = 17;
							continue;
						case 38:
						{
							int num21;
							if (num21 != 0)
							{
								num15 = 48;
								continue;
							}
							num16 |= StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜭ | 8192 | 16;
							A_3[num20 + num] |= 8224;
							A_3[num20 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 2 | StdEntropyDecoder.\u1734;
							A_3[num20 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 1 | StdEntropyDecoder.\u1735;
							num15 = 49;
							continue;
						}
						case 39:
							num22 = StdEntropyCoderOptions.STRIPE_HEIGHT;
							goto IL_0C4E;
						case 40:
							goto IL_0902;
						case 41:
							goto IL_05A4;
						case 42:
							goto IL_0C83;
						case 43:
							if (!flag)
							{
								num15 = 29;
								continue;
							}
							goto IL_04FB;
						case 44:
							if ((num16 & 40960) == 8192)
							{
								num15 = 8;
								continue;
							}
							goto IL_0902;
						case 45:
							goto IL_0CA8;
						case 46:
							goto IL_05A4;
						case 47:
						{
							int num23 = StdEntropyDecoder.ᜨ[spr\u238D.ᜀ(num16, 4) & StdEntropyDecoder.ᝀ];
							int num21 = A_1.decodeSymbol(num23 & 15) ^ spr\u238D.ᜀ(num23, 31);
							int num18;
							array[num18] = (num21 << 31) | num6;
							num15 = 43;
							continue;
						}
						case 48:
							num16 |= StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜭ | 8192 | 16 | 512;
							A_3[num20 + num] |= 9248;
							A_3[num20 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 2 | StdEntropyDecoder.\u1734 | StdEntropyDecoder.ᜯ;
							A_3[num20 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 1 | StdEntropyDecoder.\u1735 | StdEntropyDecoder.ᜰ;
							num15 = 32;
							continue;
						case 49:
							goto IL_02BD;
						case 50:
						{
							int num18 = num12;
							num15 = 44;
							continue;
						}
						case 51:
							A_3[num20] = num16;
							num15 = 21;
							continue;
						case 52:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return flag2;
							default:
								if (false)
								{
								}
								if ((num16 & (StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜮ)) == StdEntropyDecoder.ᜮ)
								{
									num15 = 4;
									continue;
								}
								goto IL_0CA8;
							}
							break;
						case 53:
							goto IL_0863;
						case 54:
							goto IL_0CC7;
						case 55:
							if (A_1.decodeSymbol(A_4[spr\u238D.ᜀ(num16, 16) & 255]) != 0)
							{
								num15 = 62;
								continue;
							}
							num16 |= StdEntropyDecoder.ᜭ;
							num15 = 9;
							continue;
						case 56:
							if ((num16 & 40960) == 8192)
							{
								num15 = 7;
								continue;
							}
							goto IL_0C83;
						case 57:
							if (A_1.decodeSymbol(A_4[num16 & 255]) != 0)
							{
								num15 = 71;
								continue;
							}
							num16 |= 16384;
							num15 = 30;
							continue;
						case 58:
							goto IL_037B;
						case 59:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_PRED_TERM) != 0)
							{
								num15 = 76;
								continue;
							}
							goto IL_0410;
						case 60:
							num14--;
							num12 += num3;
							num13 += num2;
							num15 = 41;
							continue;
						case 61:
							num15 = 23;
							continue;
						case 62:
						{
							int num23 = StdEntropyDecoder.ᜨ[spr\u238D.ᜀ(num16, StdEntropyDecoder.\u173F) & StdEntropyDecoder.ᝀ];
							int num21 = A_1.decodeSymbol(num23 & 15) ^ spr\u238D.ᜀ(num23, 31);
							int num18;
							array[num18] = (num21 << 31) | num6;
							A_3[num20 + num11] |= 8196;
							A_3[num20 + num10] |= 8200;
							num15 = 38;
							continue;
						}
						case 63:
							num15 = 59;
							continue;
						case 64:
							A_3[num20 - num] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1737;
							num15 = 53;
							continue;
						case 65:
							goto IL_0C83;
						case 66:
							A_3[num20] = num16;
							num15 = 5;
							continue;
						case 67:
							if ((num16 & (StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜮ)) == StdEntropyDecoder.ᜮ)
							{
								num15 = 34;
								continue;
							}
							goto IL_02BD;
						case 68:
						{
							int num21;
							if (num21 != 0)
							{
								num15 = 37;
								continue;
							}
							num16 |= StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜭ | 8192 | 16;
							A_3[num20 + num] |= 8224;
							A_3[num20 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 2 | StdEntropyDecoder.\u1734;
							A_3[num20 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 1 | StdEntropyDecoder.\u1735;
							num15 = 26;
							continue;
						}
						case 69:
							goto IL_0984;
						case 70:
						{
							int num18 = num12 + (scanw << 1);
							num15 = 56;
							continue;
						}
						case 71:
						{
							int num23 = StdEntropyDecoder.ᜨ[spr\u238D.ᜀ(num16, 4) & StdEntropyDecoder.ᝀ];
							int num21 = A_1.decodeSymbol(num23 & 15) ^ spr\u238D.ᜀ(num23, 31);
							int num18;
							array[num18] = (num21 << 31) | num6;
							A_3[num20 + num8] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u173B;
							A_3[num20 + num9] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u173A;
							num15 = 72;
							continue;
						}
						case 72:
						{
							int num21;
							if (num21 != 0)
							{
								num15 = 14;
								continue;
							}
							num16 |= 49152 | StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1736;
							A_3[num20 - num] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1737;
							A_3[num20 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 128 | StdEntropyDecoder.\u1738;
							A_3[num20 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 64 | StdEntropyDecoder.\u1739;
							num15 = 65;
							continue;
						}
						case 73:
							A_3[num20 - num] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1737 | StdEntropyDecoder.\u1732;
							num15 = 58;
							continue;
						case 74:
							if (A_1.decodeSymbol(A_4[spr\u238D.ᜀ(num16, 16) & 255]) != 0)
							{
								num15 = 33;
								continue;
							}
							num16 |= StdEntropyDecoder.ᜭ;
							num15 = 45;
							continue;
						case 75:
							if (num17 < 2)
							{
								num15 = 51;
								continue;
							}
							num15 = 52;
							continue;
						case 76:
							flag2 = A_1.checkPredTerm();
							num15 = 1;
							continue;
						case 77:
							return flag2;
						case 78:
							goto IL_0CC7;
						}
						break;
						IL_02BD:
						A_3[num20] = num16;
						num15 = 3;
						continue;
						IL_037B:
						A_3[num20 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 128 | 4096 | StdEntropyDecoder.\u1738;
						A_3[num20 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 64 | 2048 | StdEntropyDecoder.\u1739;
						num15 = 40;
						continue;
						IL_0410:
						num15 = 15;
						continue;
						IL_04FB:
						num15 = 18;
						continue;
						IL_05A4:
						num15 = 19;
						continue;
						IL_0863:
						A_3[num20 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 128 | StdEntropyDecoder.\u1738;
						A_3[num20 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 64 | StdEntropyDecoder.\u1739;
						num15 = 24;
						continue;
						IL_0902:
						num15 = 75;
						continue;
						IL_0984:
						num15 = 2;
						continue;
						IL_0C38:
						num12++;
						num13++;
						num15 = 78;
						continue;
						IL_0C4E:
						num17 = num22;
						num19 = num12 + A_0.w;
						num15 = 54;
						continue;
						IL_0C83:
						num15 = 13;
						continue;
						IL_0CA8:
						if (true)
						{
						}
						A_3[num20] = num16;
						num15 = 69;
						continue;
						IL_0CC7:
						num15 = 11;
					}
				}
				return flag2;
			}
			}
		}

		// Token: 0x060065D7 RID: 26071 RVA: 0x005125CC File Offset: 0x005115CC
		private bool ᜁ(DataBlk A_0, ByteToBitInput A_1, int A_2, int[] A_3, bool A_4)
		{
			switch (0)
			{
			default:
			{
				bool flag2;
				for (;;)
				{
					int scanw = A_0.scanw;
					int num = A_0.w + 2;
					int num2 = num * StdEntropyCoderOptions.STRIPE_HEIGHT / 2 - A_0.w;
					int num3 = scanw * StdEntropyCoderOptions.STRIPE_HEIGHT - A_0.w;
					int num4 = 3 << A_2 >> 1;
					int[] array = (int[])A_0.Data;
					int num5 = (A_0.h + StdEntropyCoderOptions.STRIPE_HEIGHT - 1) / StdEntropyCoderOptions.STRIPE_HEIGHT;
					bool flag = (this.ᜢ & StdEntropyCoderOptions.OPT_VERT_STR_CAUSAL) != 0;
					int num6 = -num - 1;
					int num7 = -num + 1;
					int num8 = num + 1;
					int num9 = num - 1;
					int num10 = A_0.offset;
					int num11 = num + 1;
					int num12 = num5 - 1;
					int num13 = 16;
					for (;;)
					{
						int num14;
						int num17;
						int num18;
						int num19;
						int num20;
						switch (num13)
						{
						case 0:
							if ((num14 & 40960) == 8192)
							{
								num13 = 65;
								continue;
							}
							goto IL_0DB7;
						case 1:
						{
							int num15 = A_1.readBit();
							int num16;
							array[num16] = (num15 << 31) | num4;
							A_3[num17 + num9] |= 8196;
							A_3[num17 + num8] |= 8200;
							num13 = 4;
							continue;
						}
						case 2:
							if ((~(num14 != 0) & (num14 << 2) & StdEntropyDecoder.\u173C) != 0)
							{
								num13 = 25;
								continue;
							}
							goto IL_08D8;
						case 3:
							goto IL_0CB2;
						case 4:
						{
							int num15;
							if (num15 != 0)
							{
								num13 = 55;
								continue;
							}
							num14 |= StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜭ | 8192 | 16;
							A_3[num17 + num] |= 8224;
							A_3[num17 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 2 | StdEntropyDecoder.\u1734;
							A_3[num17 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 1 | StdEntropyDecoder.\u1735;
							num13 = 35;
							continue;
						}
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0E47;
							default:
								if (false)
								{
								}
								goto IL_034F;
							}
							break;
						case 6:
						{
							int num15 = A_1.readBit();
							int num16;
							array[num16] = (num15 << 31) | num4;
							A_3[num17 + num9] |= 8196;
							A_3[num17 + num8] |= 8200;
							num13 = 59;
							continue;
						}
						case 7:
							num14 |= 49152 | StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1736 | StdEntropyDecoder.ᜱ;
							A_3[num17 - num] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1737 | StdEntropyDecoder.\u1732;
							A_3[num17 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 128 | 4096 | StdEntropyDecoder.\u1738;
							A_3[num17 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 64 | 2048 | StdEntropyDecoder.\u1739;
							num13 = 64;
							continue;
						case 8:
							goto IL_0CB2;
						case 9:
							if (A_1.readBit() != 0)
							{
								num13 = 6;
								continue;
							}
							num14 |= StdEntropyDecoder.ᜭ;
							num13 = 3;
							continue;
						case 10:
							if (A_1.readBit() != 0)
							{
								num13 = 1;
								continue;
							}
							num14 |= StdEntropyDecoder.ᜭ;
							num13 = 41;
							continue;
						case 11:
							goto IL_0DB7;
						case 12:
							goto IL_04EE;
						case 13:
							num13 = 70;
							continue;
						case 14:
							if (A_4)
							{
								num13 = 26;
								continue;
							}
							return flag2;
						case 15:
							num14 |= StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜭ | 8192 | 16 | 512;
							A_3[num17 + num] |= 9248;
							A_3[num17 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 2 | StdEntropyDecoder.\u1734 | StdEntropyDecoder.ᜯ;
							A_3[num17 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 1 | StdEntropyDecoder.\u1735 | StdEntropyDecoder.ᜰ;
							num13 = 31;
							continue;
						case 16:
							goto IL_0B1F;
						case 17:
							A_3[num17 - num] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1737 | StdEntropyDecoder.\u1732;
							num13 = 5;
							continue;
						case 18:
							if (num18 >= 3)
							{
								num13 = 60;
								continue;
							}
							goto IL_03C3;
						case 19:
							num13 = 39;
							continue;
						case 20:
						{
							int num16 = num10 + (scanw << 1);
							num13 = 24;
							continue;
						}
						case 21:
							if ((num14 & (StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜮ)) == StdEntropyDecoder.ᜮ)
							{
								num13 = 36;
								continue;
							}
							goto IL_0CB2;
						case 22:
							A_3[num17 - num] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1737;
							num13 = 47;
							continue;
						case 23:
							if (num18 < 2)
							{
								num13 = 63;
								continue;
							}
							num13 = 38;
							continue;
						case 24:
							if ((num14 & 40960) == 8192)
							{
								num13 = 13;
								continue;
							}
							goto IL_0C60;
						case 25:
						{
							int num16 = num10;
							num13 = 0;
							continue;
						}
						case 26:
							num13 = 34;
							continue;
						case 27:
						{
							int num15 = A_1.readBit();
							int num16;
							array[num16] = (num15 << 31) | num4;
							A_3[num17 + num6] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u173B;
							A_3[num17 + num7] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u173A;
							num13 = 50;
							continue;
						}
						case 28:
							if (!flag)
							{
								num13 = 17;
								continue;
							}
							goto IL_034F;
						case 29:
							if (num10 >= num19)
							{
								num13 = 73;
								continue;
							}
							num17 = num11;
							num14 = A_3[num17];
							num13 = 2;
							continue;
						case 30:
							A_3[num17 + num6] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u173B;
							A_3[num17 + num7] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u173A;
							num13 = 42;
							continue;
						case 31:
							goto IL_0CB2;
						case 32:
							if ((~(num14 != 0) & (num14 << 2) & StdEntropyDecoder.\u173C) != 0)
							{
								num13 = 20;
								continue;
							}
							goto IL_03C3;
						case 33:
							if (!flag)
							{
								num13 = 22;
								continue;
							}
							goto IL_07E8;
						case 34:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_PRED_TERM) != 0)
							{
								num13 = 40;
								continue;
							}
							return flag2;
						case 35:
							goto IL_091F;
						case 36:
						{
							int num16;
							num16 += scanw;
							num13 = 9;
							continue;
						}
						case 37:
							return flag2;
						case 38:
							if ((num14 & (StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜮ)) == StdEntropyDecoder.ᜮ)
							{
								num13 = 52;
								continue;
							}
							goto IL_091F;
						case 39:
							num20 = A_0.h - (num5 - 1) * StdEntropyCoderOptions.STRIPE_HEIGHT;
							goto IL_0C28;
						case 40:
							flag2 = A_1.checkBytePadding();
							num13 = 37;
							continue;
						case 41:
							goto IL_091F;
						case 42:
							goto IL_045B;
						case 43:
							goto IL_0DB7;
						case 44:
							if (A_1.readBit() != 0)
							{
								num13 = 45;
								continue;
							}
							num14 |= 16384;
							num13 = 57;
							continue;
						case 45:
						{
							int num15 = A_1.readBit();
							int num16;
							array[num16] = (num15 << 31) | num4;
							num13 = 67;
							continue;
						}
						case 46:
							if (num12 == 0)
							{
								num13 = 19;
								continue;
							}
							num13 = 66;
							continue;
						case 47:
							goto IL_07E8;
						case 48:
							if (num18 < 4)
							{
								num13 = 54;
								continue;
							}
							num13 = 21;
							continue;
						case 49:
							goto IL_04EE;
						case 50:
						{
							int num15;
							if (num15 != 0)
							{
								goto IL_0E47;
							}
							num14 |= 49152 | StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1736;
							A_3[num17 - num] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1737;
							A_3[num17 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 128 | StdEntropyDecoder.\u1738;
							A_3[num17 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 64 | StdEntropyDecoder.\u1739;
							num13 = 69;
							continue;
						}
						case 51:
							goto IL_091F;
						case 52:
						{
							int num16;
							num16 += scanw;
							num13 = 10;
							continue;
						}
						case 53:
							goto IL_0C60;
						case 54:
							A_3[num17] = num14;
							num13 = 71;
							continue;
						case 55:
							num14 |= StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜭ | 8192 | 16 | 512;
							A_3[num17 + num] |= 9248;
							A_3[num17 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 2 | StdEntropyDecoder.\u1734 | StdEntropyDecoder.ᜯ;
							A_3[num17 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 1 | StdEntropyDecoder.\u1735 | StdEntropyDecoder.ᜰ;
							num13 = 51;
							continue;
						case 56:
							goto IL_0B1F;
						case 57:
							goto IL_0DB7;
						case 58:
							if (num12 < 0)
							{
								num13 = 75;
								continue;
							}
							num13 = 46;
							continue;
						case 59:
						{
							int num15;
							if (num15 != 0)
							{
								num13 = 15;
								continue;
							}
							num14 |= StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜭ | 8192 | 16;
							A_3[num17 + num] |= 8224;
							A_3[num17 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 2 | StdEntropyDecoder.\u1734;
							A_3[num17 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 1 | StdEntropyDecoder.\u1735;
							num13 = 8;
							continue;
						}
						case 60:
							num17 += num;
							num14 = A_3[num17];
							num13 = 32;
							continue;
						case 61:
							num14 |= 49152 | StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1736 | StdEntropyDecoder.ᜱ;
							num13 = 28;
							continue;
						case 62:
						{
							int num15;
							if (num15 != 0)
							{
								num13 = 61;
								continue;
							}
							num14 |= 49152 | StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1736;
							num13 = 33;
							continue;
						}
						case 63:
							A_3[num17] = num14;
							num13 = 68;
							continue;
						case 64:
							goto IL_0C60;
						case 65:
							num13 = 44;
							continue;
						case 66:
							num20 = StdEntropyCoderOptions.STRIPE_HEIGHT;
							goto IL_0C28;
						case 67:
							if (!flag)
							{
								num13 = 30;
								continue;
							}
							goto IL_045B;
						case 68:
							goto IL_03C3;
						case 69:
							goto IL_0C60;
						case 70:
							if (A_1.readBit() != 0)
							{
								num13 = 27;
								continue;
							}
							num14 |= 16384;
							num13 = 53;
							continue;
						case 71:
							goto IL_03C3;
						case 72:
							goto IL_08D8;
						case 73:
							num12--;
							num10 += num3;
							num11 += num2;
							num13 = 56;
							continue;
						case 74:
							goto IL_03C3;
						case 75:
							flag2 = false;
							num13 = 14;
							continue;
						}
						break;
						IL_034F:
						A_3[num17 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 128 | 4096 | StdEntropyDecoder.\u1738;
						A_3[num17 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 64 | 2048 | StdEntropyDecoder.\u1739;
						num13 = 11;
						continue;
						IL_03C3:
						num10++;
						num11++;
						num13 = 49;
						continue;
						IL_045B:
						num13 = 62;
						continue;
						IL_04EE:
						num13 = 29;
						continue;
						IL_07E8:
						A_3[num17 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 128 | StdEntropyDecoder.\u1738;
						A_3[num17 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 64 | StdEntropyDecoder.\u1739;
						num13 = 43;
						continue;
						IL_08D8:
						num13 = 18;
						continue;
						IL_091F:
						A_3[num17] = num14;
						num13 = 72;
						continue;
						IL_0B1F:
						num13 = 58;
						continue;
						IL_0C28:
						num18 = num20;
						num19 = num10 + A_0.w;
						num13 = 12;
						continue;
						IL_0C60:
						if (true)
						{
						}
						num13 = 48;
						continue;
						IL_0CB2:
						A_3[num17] = num14;
						num13 = 74;
						continue;
						IL_0DB7:
						num13 = 23;
						continue;
						IL_0E47:
						num13 = 7;
					}
				}
				return flag2;
			}
			}
		}

		// Token: 0x060065D8 RID: 26072 RVA: 0x00513434 File Offset: 0x00512434
		private bool ᜀ(DataBlk A_0, MQDecoder A_1, int A_2, int[] A_3, bool A_4)
		{
			switch (0)
			{
			default:
			{
				bool flag;
				for (;;)
				{
					int scanw = A_0.scanw;
					int num = A_0.w + 2;
					int num2 = num * StdEntropyCoderOptions.STRIPE_HEIGHT / 2 - A_0.w;
					int num3 = scanw * StdEntropyCoderOptions.STRIPE_HEIGHT - A_0.w;
					int num4 = 1 << A_2 >> 1;
					int num5 = -1 << A_2 + 1;
					int[] array = (int[])A_0.Data;
					int num6 = (A_0.h + StdEntropyCoderOptions.STRIPE_HEIGHT - 1) / StdEntropyCoderOptions.STRIPE_HEIGHT;
					int num7 = A_0.offset;
					int num8 = num + 1;
					int num9 = num6 - 1;
					int num10 = 5;
					for (;;)
					{
						int num11;
						int num12;
						int num13;
						int num14;
						int num15;
						int num16;
						int num17;
						switch (num10)
						{
						case 0:
							goto IL_019E;
						case 1:
							if ((num11 & 49152) == 32768)
							{
								num10 = 31;
								continue;
							}
							goto IL_02F1;
						case 2:
							if (A_4)
							{
								num10 = 6;
								continue;
							}
							goto IL_043C;
						case 3:
							goto IL_02F1;
						case 4:
							num9--;
							num7 += num3;
							num8 += num2;
							num10 = 34;
							continue;
						case 5:
							goto IL_041A;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_033C;
							default:
								if (false)
								{
								}
								num10 = 21;
								continue;
							}
							break;
						case 7:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_RESET_MQ) != 0)
							{
								num10 = 12;
								continue;
							}
							return flag;
						case 8:
							goto IL_019E;
						case 9:
							goto IL_04CF;
						case 10:
							flag = false;
							num10 = 2;
							continue;
						case 11:
							num12 = num7 + (scanw << 1);
							num10 = 35;
							continue;
						case 12:
							A_1.resetCtxts();
							num10 = 19;
							continue;
						case 13:
							num12 += scanw;
							num13 = A_1.decodeSymbol(StdEntropyDecoder.ᜩ[spr\u238D.ᜀ(num11, 16) & 511]);
							array[num12] &= num5;
							array[num12] |= (num13 << A_2) | num4;
							num11 |= StdEntropyDecoder.\u1733;
							num10 = 41;
							continue;
						case 14:
							num12 = num7;
							num10 = 1;
							continue;
						case 15:
							num13 = A_1.decodeSymbol(StdEntropyDecoder.ᜩ[num11 & 511]);
							array[num12] &= num5;
							array[num12] |= (num13 << A_2) | num4;
							num11 |= 256;
							num10 = 9;
							continue;
						case 16:
							if (num9 < 0)
							{
								num10 = 10;
								continue;
							}
							num10 = 37;
							continue;
						case 17:
							goto IL_0401;
						case 18:
							if (num14 < 4)
							{
								if (true)
								{
								}
								num10 = 25;
								continue;
							}
							num10 = 28;
							continue;
						case 19:
							return flag;
						case 20:
							if ((num11 & (StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜭ)) == StdEntropyDecoder.ᜬ)
							{
								num10 = 30;
								continue;
							}
							goto IL_03C6;
						case 21:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_PRED_TERM) != 0)
							{
								num10 = 43;
								continue;
							}
							goto IL_043C;
						case 22:
							goto IL_0401;
						case 23:
							num15 = A_0.h - (num6 - 1) * StdEntropyCoderOptions.STRIPE_HEIGHT;
							goto IL_05A0;
						case 24:
							goto IL_0401;
						case 25:
							A_3[num16] = num11;
							num10 = 24;
							continue;
						case 26:
							A_3[num16] = num11;
							num10 = 22;
							continue;
						case 27:
							if ((spr\u238D.ᜀ(num11, 1) & ~(num11 != 0) & StdEntropyDecoder.\u173D) != 0)
							{
								num10 = 14;
								continue;
							}
							goto IL_05EB;
						case 28:
							if ((A_3[num16] & (StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜭ)) == StdEntropyDecoder.ᜬ)
							{
								num10 = 13;
								continue;
							}
							goto IL_05BD;
						case 29:
							if (num14 >= 3)
							{
								num10 = 40;
								continue;
							}
							goto IL_0401;
						case 30:
							num12 += scanw;
							num13 = A_1.decodeSymbol(StdEntropyDecoder.ᜩ[spr\u238D.ᜀ(num11, 16) & 511]);
							array[num12] &= num5;
							array[num12] |= (num13 << A_2) | num4;
							num11 |= StdEntropyDecoder.\u1733;
							num10 = 38;
							continue;
						case 31:
							goto IL_033C;
						case 32:
							if (num7 >= num17)
							{
								num10 = 4;
								continue;
							}
							num16 = num8;
							num11 = A_3[num16];
							num10 = 27;
							continue;
						case 33:
							if (num14 < 2)
							{
								num10 = 26;
								continue;
							}
							num10 = 20;
							continue;
						case 34:
							goto IL_041A;
						case 35:
							if ((num11 & 49152) == 32768)
							{
								num10 = 15;
								continue;
							}
							goto IL_04CF;
						case 36:
							num10 = 23;
							continue;
						case 37:
							if (num9 == 0)
							{
								num10 = 36;
								continue;
							}
							num10 = 45;
							continue;
						case 38:
							goto IL_03C6;
						case 39:
							if ((spr\u238D.ᜀ(num11, 1) & ~(num11 != 0) & StdEntropyDecoder.\u173D) != 0)
							{
								num10 = 11;
								continue;
							}
							goto IL_0401;
						case 40:
							num16 += num;
							num11 = A_3[num16];
							num10 = 39;
							continue;
						case 41:
							goto IL_05BD;
						case 42:
							goto IL_05EB;
						case 43:
							flag = A_1.checkPredTerm();
							num10 = 44;
							continue;
						case 44:
							goto IL_043C;
						case 45:
							num15 = StdEntropyCoderOptions.STRIPE_HEIGHT;
							goto IL_05A0;
						}
						break;
						IL_019E:
						num10 = 32;
						continue;
						IL_02F1:
						num10 = 33;
						continue;
						IL_033C:
						num13 = A_1.decodeSymbol(StdEntropyDecoder.ᜩ[num11 & 511]);
						array[num12] &= num5;
						array[num12] |= (num13 << A_2) | num4;
						num11 |= 256;
						num10 = 3;
						continue;
						IL_03C6:
						A_3[num16] = num11;
						num10 = 42;
						continue;
						IL_0401:
						num7++;
						num8++;
						num10 = 0;
						continue;
						IL_041A:
						num10 = 16;
						continue;
						IL_043C:
						num10 = 7;
						continue;
						IL_04CF:
						num10 = 18;
						continue;
						IL_05A0:
						num14 = num15;
						num17 = num7 + A_0.w;
						num10 = 8;
						continue;
						IL_05BD:
						A_3[num16] = num11;
						num10 = 17;
						continue;
						IL_05EB:
						num10 = 29;
					}
				}
				return flag;
			}
			}
		}

		// Token: 0x060065D9 RID: 26073 RVA: 0x00513B30 File Offset: 0x00512B30
		private bool ᜀ(DataBlk A_0, ByteToBitInput A_1, int A_2, int[] A_3, bool A_4)
		{
			switch (0)
			{
			default:
			{
				bool flag;
				for (;;)
				{
					int scanw = A_0.scanw;
					int num = A_0.w + 2;
					int num2 = num * StdEntropyCoderOptions.STRIPE_HEIGHT / 2 - A_0.w;
					int num3 = scanw * StdEntropyCoderOptions.STRIPE_HEIGHT - A_0.w;
					int num4 = 1 << A_2 >> 1;
					int num5 = -1 << A_2 + 1;
					int[] array = (int[])A_0.Data;
					int num6 = (A_0.h + StdEntropyCoderOptions.STRIPE_HEIGHT - 1) / StdEntropyCoderOptions.STRIPE_HEIGHT;
					int num7 = A_0.offset;
					int num8 = num + 1;
					int num9 = num6 - 1;
					int num10 = 16;
					for (;;)
					{
						int num13;
						int num16;
						int num17;
						switch (num10)
						{
						case 0:
						{
							int num11;
							num11 += num;
							int num12 = A_3[num11];
							num10 = 3;
							continue;
						}
						case 1:
							num13 = A_0.h - (num6 - 1) * StdEntropyCoderOptions.STRIPE_HEIGHT;
							goto IL_041B;
						case 2:
							goto IL_028B;
						case 3:
						{
							int num12;
							if ((spr\u238D.ᜀ(num12, 1) & ~(num12 != 0) & StdEntropyDecoder.\u173D) != 0)
							{
								num10 = 27;
								continue;
							}
							goto IL_0266;
						}
						case 4:
							if (A_4)
							{
								num10 = 24;
								continue;
							}
							return flag;
						case 5:
							if (num9 < 0)
							{
								num10 = 6;
								continue;
							}
							num10 = 14;
							continue;
						case 6:
							flag = false;
							num10 = 4;
							continue;
						case 7:
						{
							int num12;
							if ((spr\u238D.ᜀ(num12, 1) & ~(num12 != 0) & StdEntropyDecoder.\u173D) != 0)
							{
								num10 = 38;
								continue;
							}
							goto IL_04B5;
						}
						case 8:
							goto IL_04B5;
						case 9:
						{
							int num14;
							num14 += scanw;
							int num15 = A_1.readBit();
							array[num14] &= num5;
							array[num14] |= (num15 << A_2) | num4;
							num10 = 8;
							continue;
						}
						case 10:
							num10 = 15;
							continue;
						case 11:
							goto IL_0529;
						case 12:
							goto IL_05AF;
						case 13:
							goto IL_0438;
						case 14:
							if (num9 == 0)
							{
								num10 = 30;
								continue;
							}
							num10 = 21;
							continue;
						case 15:
						{
							int num11;
							if ((A_3[num11] & (StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜭ)) == StdEntropyDecoder.ᜬ)
							{
								num10 = 36;
								continue;
							}
							goto IL_0266;
						}
						case 16:
							goto IL_022B;
						case 17:
						{
							int num15 = A_1.readBit();
							int num14;
							array[num14] &= num5;
							array[num14] |= (num15 << A_2) | num4;
							num10 = 11;
							continue;
						}
						case 18:
						{
							if (true)
							{
							}
							int num12;
							if ((num12 & 49152) == 32768)
							{
								num10 = 17;
								continue;
							}
							goto IL_0529;
						}
						case 19:
							num10 = 22;
							continue;
						case 20:
							return flag;
						case 21:
							num13 = StdEntropyCoderOptions.STRIPE_HEIGHT;
							goto IL_041B;
						case 22:
						{
							int num12;
							if ((num12 & (StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜭ)) == StdEntropyDecoder.ᜬ)
							{
								num10 = 9;
								continue;
							}
							goto IL_04B5;
						}
						case 23:
						{
							if (num7 >= num16)
							{
								num10 = 31;
								continue;
							}
							int num11 = num8;
							int num12 = A_3[num11];
							num10 = 7;
							continue;
						}
						case 24:
							num10 = 2;
							continue;
						case 25:
							if (num17 >= 3)
							{
								num10 = 0;
								continue;
							}
							goto IL_0266;
						case 26:
						{
							int num12;
							if ((num12 & 49152) == 32768)
							{
								num10 = 34;
								continue;
							}
							goto IL_0438;
						}
						case 27:
						{
							int num14 = num7 + (scanw << 1);
							num10 = 18;
							continue;
						}
						case 28:
							if (num17 >= 2)
							{
								num10 = 19;
								continue;
							}
							goto IL_0266;
						case 29:
							goto IL_0266;
						case 30:
							num10 = 1;
							continue;
						case 31:
							num9--;
							num7 += num3;
							num8 += num2;
							num10 = 32;
							continue;
						case 32:
							goto IL_022B;
						case 33:
							flag = A_1.checkBytePadding();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_028B;
							default:
								if (false)
								{
								}
								num10 = 20;
								continue;
							}
							break;
						case 34:
						{
							int num15 = A_1.readBit();
							int num14;
							array[num14] &= num5;
							array[num14] |= (num15 << A_2) | num4;
							num10 = 13;
							continue;
						}
						case 35:
							goto IL_05AF;
						case 36:
						{
							int num14;
							num14 += scanw;
							int num15 = A_1.readBit();
							array[num14] &= num5;
							array[num14] |= (num15 << A_2) | num4;
							num10 = 29;
							continue;
						}
						case 37:
							if (num17 >= 4)
							{
								num10 = 10;
								continue;
							}
							goto IL_0266;
						case 38:
						{
							int num14 = num7;
							num10 = 26;
							continue;
						}
						}
						break;
						IL_022B:
						num10 = 5;
						continue;
						IL_0266:
						num7++;
						num8++;
						num10 = 35;
						continue;
						IL_028B:
						if ((this.ᜢ & StdEntropyCoderOptions.OPT_PRED_TERM) != 0)
						{
							num10 = 33;
							continue;
						}
						return flag;
						IL_041B:
						num17 = num13;
						num16 = num7 + A_0.w;
						num10 = 12;
						continue;
						IL_0438:
						num10 = 28;
						continue;
						IL_04B5:
						num10 = 25;
						continue;
						IL_0529:
						num10 = 37;
						continue;
						IL_05AF:
						num10 = 23;
					}
				}
				return flag;
			}
			}
		}

		// Token: 0x060065DA RID: 26074 RVA: 0x00514114 File Offset: 0x00513114
		private bool ᜀ(DataBlk A_0, MQDecoder A_1, int A_2, int[] A_3, int[] A_4, bool A_5)
		{
			switch (0)
			{
			default:
			{
				bool flag2;
				for (;;)
				{
					int scanw = A_0.scanw;
					int num = A_0.w + 2;
					int num2 = num * StdEntropyCoderOptions.STRIPE_HEIGHT / 2 - A_0.w;
					int num3 = scanw * StdEntropyCoderOptions.STRIPE_HEIGHT - A_0.w;
					int num4 = 3 << A_2 >> 1;
					int[] array = (int[])A_0.Data;
					int num5 = (A_0.h + StdEntropyCoderOptions.STRIPE_HEIGHT - 1) / StdEntropyCoderOptions.STRIPE_HEIGHT;
					bool flag = (this.ᜢ & StdEntropyCoderOptions.OPT_VERT_STR_CAUSAL) != 0;
					int num6 = -num - 1;
					int num7 = -num + 1;
					int num8 = num + 1;
					int num9 = num - 1;
					int num10 = A_0.offset;
					int num11 = num + 1;
					int num12 = num5 - 1;
					int num13 = 85;
					for (;;)
					{
						int num14;
						int num15;
						int num20;
						int num21;
						int num22;
						switch (num13)
						{
						case 0:
							num14 |= StdEntropyDecoder.ᜬ | 8192 | 16 | 512;
							A_3[num15 + num] |= 9248;
							A_3[num15 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 2 | StdEntropyDecoder.\u1734 | StdEntropyDecoder.ᜯ;
							A_3[num15 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 1 | StdEntropyDecoder.\u1735 | StdEntropyDecoder.ᜰ;
							num13 = 77;
							continue;
						case 1:
							num13 = 44;
							continue;
						case 2:
							goto IL_13AC;
						case 3:
							A_3[num15 + num6] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u173B;
							A_3[num15 + num7] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u173A;
							num13 = 42;
							continue;
						case 4:
							if ((((num14 >> 1) | num14) & StdEntropyDecoder.\u173D) != StdEntropyDecoder.\u173D)
							{
								num13 = 9;
								continue;
							}
							goto IL_0EDA;
						case 5:
						{
							int num16 = StdEntropyDecoder.ᜨ[spr\u238D.ᜀ(num14, 4) & StdEntropyDecoder.ᝀ];
							int num17 = A_1.decodeSymbol(num16 & 15) ^ spr\u238D.ᜀ(num16, 31);
							int num18;
							array[num18] = (num17 << 31) | num4;
							num13 = 51;
							continue;
						}
						case 6:
						{
							int num18 = num10;
							num13 = 103;
							continue;
						}
						case 7:
							goto IL_0A98;
						case 8:
							num15 += num;
							num14 = A_3[num15];
							num13 = 70;
							continue;
						case 9:
						{
							int num18 = num10 + (scanw << 1);
							num13 = 46;
							continue;
						}
						case 10:
							num14 |= 49152 | StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1736 | StdEntropyDecoder.ᜱ;
							num13 = 71;
							continue;
						case 11:
							goto IL_0E21;
						case 12:
						{
							int num17;
							if (num17 != 0)
							{
								num13 = 0;
								continue;
							}
							num14 |= StdEntropyDecoder.ᜬ | 8192 | 16;
							A_3[num15 + num] |= 8224;
							A_3[num15 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 2 | StdEntropyDecoder.\u1734;
							A_3[num15 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 1 | StdEntropyDecoder.\u1735;
							num13 = 48;
							continue;
						}
						case 13:
							goto IL_12DF;
						case 14:
							num13 = 102;
							continue;
						case 15:
							goto IL_14E6;
						case 16:
							if (!flag)
							{
								num13 = 26;
								continue;
							}
							goto IL_0B5A;
						case 17:
						{
							int num19;
							if (num19 > 1)
							{
								num13 = 104;
								continue;
							}
							goto IL_0AFE;
						}
						case 18:
							goto IL_0597;
						case 19:
							num13 = 100;
							continue;
						case 20:
							if (num20 < 2)
							{
								num13 = 57;
								continue;
							}
							num13 = 92;
							continue;
						case 21:
							if (num20 == StdEntropyCoderOptions.STRIPE_HEIGHT)
							{
								num13 = 19;
								continue;
							}
							goto IL_0733;
						case 22:
							goto IL_0646;
						case 23:
							A_1.resetCtxts();
							num13 = 79;
							continue;
						case 24:
							if (A_3[num15 + num] != 0)
							{
								goto IL_0733;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_1250;
							default:
								if (false)
								{
								}
								num13 = 64;
								continue;
							}
							break;
						case 25:
						{
							int num19;
							if (num19 >> 1 == 0)
							{
								num13 = 8;
								continue;
							}
							goto IL_0E21;
						}
						case 26:
							goto IL_08F5;
						case 27:
							goto IL_0AD9;
						case 28:
						{
							int num19;
							if (num19 == 0)
							{
								num13 = 80;
								continue;
							}
							goto IL_0F30;
						}
						case 29:
							goto IL_0E21;
						case 30:
						{
							int num18;
							num18 += scanw;
							num13 = 110;
							continue;
						}
						case 31:
							if (A_1.decodeSymbol(A_4[spr\u238D.ᜀ(num14, 16) & 255]) != 0)
							{
								num13 = 75;
								continue;
							}
							goto IL_0790;
						case 32:
							A_3[num15 - num] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1737 | StdEntropyDecoder.\u1732;
							num13 = 33;
							continue;
						case 33:
							goto IL_0992;
						case 34:
							goto IL_0A98;
						case 35:
							num13 = 106;
							continue;
						case 36:
							goto IL_0E21;
						case 37:
							if (num20 >= 3)
							{
								num13 = 39;
								continue;
							}
							goto IL_0E21;
						case 38:
							goto IL_14E6;
						case 39:
							num15 += num;
							num14 = A_3[num15];
							num13 = 86;
							continue;
						case 40:
							num21 = A_0.h - (num5 - 1) * StdEntropyCoderOptions.STRIPE_HEIGHT;
							goto IL_146A;
						case 41:
							num13 = 13;
							continue;
						case 42:
							goto IL_11CE;
						case 43:
							num13 = 40;
							continue;
						case 44:
							if (A_1.decodeSymbol(A_4[num14 & 255]) != 0)
							{
								num13 = 60;
								continue;
							}
							goto IL_0A98;
						case 45:
							if (!flag)
							{
								num13 = 84;
								continue;
							}
							goto IL_1673;
						case 46:
							if ((num14 & 49152) == 0)
							{
								num13 = 1;
								continue;
							}
							goto IL_0A98;
						case 47:
							num21 = StdEntropyCoderOptions.STRIPE_HEIGHT;
							goto IL_146A;
						case 48:
							goto IL_1487;
						case 49:
						{
							int num18;
							num18 += scanw;
							num13 = 31;
							continue;
						}
						case 50:
							goto IL_06CF;
						case 51:
							if (!flag)
							{
								num13 = 3;
								continue;
							}
							goto IL_11CE;
						case 52:
							num14 |= 49152 | StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1736 | StdEntropyDecoder.ᜱ;
							num13 = 28;
							continue;
						case 53:
							goto IL_08CF;
						case 54:
							if (num10 >= num22)
							{
								num13 = 117;
								continue;
							}
							num15 = num11;
							num14 = A_3[num15];
							num13 = 55;
							continue;
						case 55:
							if (num14 == 0)
							{
								num13 = 112;
								continue;
							}
							goto IL_0733;
						case 56:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_SEG_SYMBOLS) != 0)
							{
								num13 = 91;
								continue;
							}
							flag2 = false;
							num13 = 15;
							continue;
						case 57:
							num14 &= ~(16384 | StdEntropyDecoder.ᜭ);
							A_3[num15] = num14;
							num13 = 36;
							continue;
						case 58:
							goto IL_0C90;
						case 59:
							goto IL_0EDA;
						case 60:
						{
							int num16 = StdEntropyDecoder.ᜨ[(num14 >> 4) & StdEntropyDecoder.ᝀ];
							int num17 = A_1.decodeSymbol(num16 & 15) ^ spr\u238D.ᜀ(num16, 31);
							int num18;
							array[num18] = (num17 << 31) | num4;
							A_3[num15 + num6] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u173B;
							A_3[num15 + num7] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u173A;
							num13 = 69;
							continue;
						}
						case 61:
							num13 = 81;
							continue;
						case 62:
							goto IL_0502;
						case 63:
							num14 &= ~(16384 | StdEntropyDecoder.ᜭ);
							A_3[num15] = num14;
							num13 = 11;
							continue;
						case 64:
							num13 = 21;
							continue;
						case 65:
						{
							int num19;
							if (num19 == 0)
							{
								num13 = 35;
								continue;
							}
							goto IL_0C90;
						}
						case 66:
						{
							int num19;
							if (num19 >> 1 != 0)
							{
								num13 = 41;
								continue;
							}
							goto IL_0733;
						}
						case 67:
							if (num12 == 0)
							{
								num13 = 43;
								continue;
							}
							num13 = 47;
							continue;
						case 68:
							flag2 = A_1.checkPredTerm();
							num13 = 18;
							continue;
						case 69:
						{
							int num17;
							if (num17 != 0)
							{
								num13 = 101;
								continue;
							}
							num14 |= 49152 | StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1736;
							A_3[num15 - num] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1737;
							A_3[num15 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 128 | StdEntropyDecoder.\u1738;
							A_3[num15 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 64 | StdEntropyDecoder.\u1739;
							num13 = 7;
							continue;
						}
						case 70:
							goto IL_12DF;
						case 71:
							if (!flag)
							{
								num13 = 32;
								continue;
							}
							goto IL_0992;
						case 72:
							num14 |= StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜭ | 8192 | 16 | 512;
							A_3[num15 + num] |= 9248;
							A_3[num15 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 2 | StdEntropyDecoder.\u1734 | StdEntropyDecoder.ᜯ;
							A_3[num15 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 1 | StdEntropyDecoder.\u1735 | StdEntropyDecoder.ᜰ;
							num13 = 97;
							continue;
						case 73:
							goto IL_0F30;
						case 74:
						{
							int num17;
							if (num17 != 0)
							{
								num13 = 52;
								continue;
							}
							num14 |= 49152 | StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1736;
							num13 = 108;
							continue;
						}
						case 75:
						{
							int num16 = StdEntropyDecoder.ᜨ[spr\u238D.ᜀ(num14, StdEntropyDecoder.\u173F) & StdEntropyDecoder.ᝀ];
							int num17 = A_1.decodeSymbol(num16 & 15) ^ spr\u238D.ᜀ(num16, 31);
							int num18;
							array[num18] = (num17 << 31) | num4;
							A_3[num15 + num9] |= 8196;
							A_3[num15 + num8] |= 8200;
							num13 = 88;
							continue;
						}
						case 76:
							goto IL_08CF;
						case 77:
							goto IL_1487;
						case 78:
							num13 = 16;
							continue;
						case 79:
							return flag2;
						case 80:
							num13 = 109;
							continue;
						case 81:
							if (A_1.decodeSymbol(A_4[num14 & 255]) != 0)
							{
								num13 = 5;
								continue;
							}
							goto IL_13AC;
						case 82:
							num14 |= StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜭ | 8192 | 16 | 512;
							A_3[num15 + num] |= 9248;
							A_3[num15 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 2 | StdEntropyDecoder.\u1734 | StdEntropyDecoder.ᜯ;
							A_3[num15 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 1 | StdEntropyDecoder.\u1735 | StdEntropyDecoder.ᜰ;
							num13 = 94;
							continue;
						case 83:
							goto IL_0790;
						case 84:
							A_3[num15 - num] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1737;
							num13 = 87;
							continue;
						case 85:
							goto IL_06CF;
						case 86:
							goto IL_12DF;
						case 87:
							goto IL_1673;
						case 88:
						{
							int num17;
							if (num17 != 0)
							{
								num13 = 82;
								continue;
							}
							num14 |= StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜭ | 8192 | 16;
							A_3[num15 + num] |= 8224;
							A_3[num15 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 2 | StdEntropyDecoder.\u1734;
							A_3[num15 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 1 | StdEntropyDecoder.\u1735;
							num13 = 83;
							continue;
						}
						case 89:
						{
							int num17;
							if (num17 != 0)
							{
								num13 = 10;
								continue;
							}
							num14 |= 49152 | StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1736;
							num13 = 45;
							continue;
						}
						case 90:
						{
							int num16 = StdEntropyDecoder.ᜨ[(num14 >> 4) & StdEntropyDecoder.ᝀ];
							int num17 = A_1.decodeSymbol(num16 & 15) ^ spr\u238D.ᜀ(num16, 31);
							int num18;
							array[num18] = (num17 << 31) | num4;
							num13 = 65;
							continue;
						}
						case 91:
						{
							int num17 = A_1.decodeSymbol(0) << 3;
							num17 |= A_1.decodeSymbol(0) << 2;
							num17 |= A_1.decodeSymbol(0) << 1;
							num17 |= A_1.decodeSymbol(0);
							flag2 = num17 != 10;
							num13 = 38;
							continue;
						}
						case 92:
							if ((num14 & (StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜭ)) == 0)
							{
								num13 = 49;
								continue;
							}
							goto IL_0790;
						case 93:
							goto IL_13AC;
						case 94:
							goto IL_0790;
						case 95:
							goto IL_0AD9;
						case 96:
							if ((this.ᜢ & StdEntropyCoderOptions.OPT_RESET_MQ) != 0)
							{
								num13 = 23;
								continue;
							}
							return flag2;
						case 97:
							goto IL_0EDA;
						case 98:
							goto IL_0B5A;
						case 99:
						{
							int num17;
							if (num17 != 0)
							{
								num13 = 72;
								continue;
							}
							num14 |= StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜭ | 8192 | 16;
							A_3[num15 + num] |= 8224;
							A_3[num15 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 2 | StdEntropyDecoder.\u1734;
							A_3[num15 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 1 | StdEntropyDecoder.\u1735;
							num13 = 59;
							continue;
						}
						case 100:
							if (A_1.decodeSymbol(1) != 0)
							{
								num13 = 111;
								continue;
							}
							goto IL_0E21;
						case 101:
							num14 |= 49152 | StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1736 | StdEntropyDecoder.ᜱ;
							A_3[num15 - num] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1737 | StdEntropyDecoder.\u1732;
							A_3[num15 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 128 | 4096 | StdEntropyDecoder.\u1738;
							A_3[num15 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 64 | 2048 | StdEntropyDecoder.\u1739;
							num13 = 34;
							continue;
						case 102:
							goto IL_1250;
						case 103:
							if ((num14 & 49152) == 0)
							{
								num13 = 61;
								continue;
							}
							goto IL_13AC;
						case 104:
							num15 += num;
							num14 = A_3[num15];
							num13 = 118;
							continue;
						case 105:
							if (num12 < 0)
							{
								num13 = 116;
								continue;
							}
							num13 = 67;
							continue;
						case 106:
							if (!flag)
							{
								num13 = 58;
								continue;
							}
							goto IL_0646;
						case 107:
							if (num20 < 4)
							{
								num13 = 63;
								continue;
							}
							num13 = 114;
							continue;
						case 108:
						{
							int num19;
							if (num19 == 0)
							{
								num13 = 78;
								continue;
							}
							goto IL_08F5;
						}
						case 109:
							if (!flag)
							{
								num13 = 73;
								continue;
							}
							goto IL_0502;
						case 110:
							if (A_1.decodeSymbol(A_4[spr\u238D.ᜀ(num14, 16) & 255]) != 0)
							{
								num13 = 113;
								continue;
							}
							goto IL_0EDA;
						case 111:
						{
							int num19 = A_1.decodeSymbol(0) << 1;
							num19 |= A_1.decodeSymbol(0);
							int num18 = num10 + num19 * scanw;
							num13 = 17;
							continue;
						}
						case 112:
							num13 = 24;
							continue;
						case 113:
						{
							int num16 = StdEntropyDecoder.ᜨ[spr\u238D.ᜀ(num14, StdEntropyDecoder.\u173F) & StdEntropyDecoder.ᝀ];
							int num17 = A_1.decodeSymbol(num16 & 15) ^ spr\u238D.ᜀ(num16, 31);
							int num18;
							array[num18] = (num17 << 31) | num4;
							A_3[num15 + num9] |= 8196;
							A_3[num15 + num8] |= 8200;
							num13 = 99;
							continue;
						}
						case 114:
							if ((num14 & (StdEntropyDecoder.ᜬ | StdEntropyDecoder.ᜭ)) == 0)
							{
								num13 = 30;
								continue;
							}
							goto IL_0EDA;
						case 115:
							if (A_5)
							{
								num13 = 14;
								continue;
							}
							goto IL_0597;
						case 116:
							num13 = 56;
							continue;
						case 117:
							num12--;
							num10 += num3;
							num11 += num2;
							num13 = 50;
							continue;
						case 118:
							goto IL_0AFE;
						case 119:
						{
							int num19;
							if ((num19 & 1) == 0)
							{
								num13 = 90;
								continue;
							}
							int num16 = StdEntropyDecoder.ᜨ[(num14 >> StdEntropyDecoder.\u173F) & StdEntropyDecoder.ᝀ];
							int num17 = A_1.decodeSymbol(num16 & 15) ^ spr\u238D.ᜀ(num16, 31);
							int num18;
							array[num18] = (num17 << 31) | num4;
							A_3[num15 + num9] |= 8196;
							A_3[num15 + num8] |= 8200;
							num13 = 12;
							continue;
						}
						case 120:
							if ((((num14 >> 1) | num14) & StdEntropyDecoder.\u173D) != StdEntropyDecoder.\u173D)
							{
								num13 = 6;
								continue;
							}
							goto IL_0790;
						}
						break;
						IL_0502:
						A_3[num15 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 128 | 4096 | StdEntropyDecoder.\u1738;
						A_3[num15 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 64 | 2048 | StdEntropyDecoder.\u1739;
						num13 = 76;
						continue;
						IL_0597:
						num13 = 96;
						continue;
						IL_1250:
						if ((this.ᜢ & StdEntropyCoderOptions.OPT_PRED_TERM) != 0)
						{
							num13 = 68;
							continue;
						}
						goto IL_0597;
						IL_0646:
						num13 = 74;
						continue;
						IL_06CF:
						num13 = 105;
						continue;
						IL_0733:
						num13 = 120;
						continue;
						IL_0790:
						num14 &= ~(16384 | StdEntropyDecoder.ᜭ);
						A_3[num15] = num14;
						if (true)
						{
						}
						num13 = 37;
						continue;
						IL_08CF:
						num13 = 66;
						continue;
						IL_08F5:
						A_3[num15 - num] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1737;
						num13 = 98;
						continue;
						IL_0992:
						A_3[num15 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 128 | 4096 | StdEntropyDecoder.\u1738;
						A_3[num15 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 64 | 2048 | StdEntropyDecoder.\u1739;
						num13 = 93;
						continue;
						IL_0A98:
						num13 = 107;
						continue;
						IL_0AD9:
						num13 = 54;
						continue;
						IL_0AFE:
						num13 = 119;
						continue;
						IL_0B5A:
						A_3[num15 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 128 | StdEntropyDecoder.\u1738;
						A_3[num15 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 64 | StdEntropyDecoder.\u1739;
						num13 = 53;
						continue;
						IL_0C90:
						A_3[num15 + num6] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u173B;
						A_3[num15 + num7] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u173A;
						num13 = 22;
						continue;
						IL_0E21:
						num10++;
						num11++;
						num13 = 95;
						continue;
						IL_0EDA:
						num14 &= ~(16384 | StdEntropyDecoder.ᜭ);
						A_3[num15] = num14;
						num13 = 29;
						continue;
						IL_0F30:
						A_3[num15 - num] |= StdEntropyDecoder.ᜮ | StdEntropyDecoder.\u1737 | StdEntropyDecoder.\u1732;
						num13 = 62;
						continue;
						IL_11CE:
						num13 = 89;
						continue;
						IL_12DF:
						num13 = 4;
						continue;
						IL_13AC:
						num13 = 20;
						continue;
						IL_146A:
						num20 = num21;
						num22 = num10 + A_0.w;
						num13 = 27;
						continue;
						IL_1487:
						A_3[num15] = num14;
						num13 = 25;
						continue;
						IL_14E6:
						num13 = 115;
						continue;
						IL_1673:
						A_3[num15 + 1] |= 8192 | StdEntropyDecoder.ᜮ | 128 | StdEntropyDecoder.\u1738;
						A_3[num15 - 1] |= 8192 | StdEntropyDecoder.ᜮ | 64 | StdEntropyDecoder.\u1739;
						num13 = 2;
					}
				}
				return flag2;
			}
			}
		}

		// Token: 0x060065DB RID: 26075 RVA: 0x00515814 File Offset: 0x00514814
		private void ᜀ(DataBlk A_0, int A_1)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int num = 1 << A_1;
					int num2 = -1 << A_1;
					int[] array = (int[])A_0.Data;
					int num3 = A_0.h - 1;
					int num4 = A_0.offset;
					int num5;
					int num6;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_00FA:
						array[num4] = (num5 & num2) | num;
						num6 = 2;
						break;
					default:
						if (false)
						{
						}
						num6 = 8;
						break;
					}
					for (;;)
					{
						switch (num6)
						{
						case 0:
						{
							if (num3 < 0)
							{
								if (true)
								{
								}
								num6 = 9;
								continue;
							}
							int num7 = num4 + A_0.w;
							num6 = 6;
							continue;
						}
						case 1:
						{
							int num7;
							if (num4 >= num7)
							{
								num6 = 11;
								continue;
							}
							num5 = array[num4];
							num6 = 7;
							continue;
						}
						case 2:
							goto IL_00BF;
						case 3:
							goto IL_00BF;
						case 4:
							goto IL_00FA;
						case 5:
							goto IL_009E;
						case 6:
							goto IL_009E;
						case 7:
							if ((num5 & num2 & 2147483647) != 0)
							{
								num6 = 4;
								continue;
							}
							array[num4] = 0;
							num6 = 3;
							continue;
						case 8:
							goto IL_00FF;
						case 9:
							return;
						case 10:
							goto IL_00FF;
						case 11:
							num4 += A_0.scanw - A_0.w;
							num3--;
							num6 = 10;
							continue;
						}
						break;
						IL_009E:
						num6 = 1;
						continue;
						IL_00BF:
						num4++;
						num6 = 5;
						continue;
						IL_00FF:
						num6 = 0;
					}
				}
				return;
			}
		}

		// Token: 0x060065DC RID: 26076 RVA: 0x005159C0 File Offset: 0x005149C0
		static StdEntropyDecoder()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					StdEntropyDecoder.ᜥ = new int[256];
					StdEntropyDecoder.ᜦ = new int[256];
					StdEntropyDecoder.ᜧ = new int[256];
					StdEntropyDecoder.ᜨ = new int[512];
					StdEntropyDecoder.ᜩ = new int[512];
					StdEntropyDecoder.ᜪ = new int[]
					{
						46, 3, 4, 0, 0, 0, 0, 0, 0, 0,
						0, 0, 0, 0, 0, 0, 0, 0, 0
					};
					StdEntropyDecoder.ᜬ = int.MinValue;
					StdEntropyDecoder.ᜭ = 1073741824;
					StdEntropyDecoder.ᜮ = 536870912;
					StdEntropyDecoder.ᜯ = 268435456;
					StdEntropyDecoder.ᜰ = 134217728;
					StdEntropyDecoder.ᜱ = 67108864;
					StdEntropyDecoder.\u1732 = 33554432;
					StdEntropyDecoder.\u1733 = 16777216;
					StdEntropyDecoder.\u1734 = 8388608;
					StdEntropyDecoder.\u1735 = 4194304;
					StdEntropyDecoder.\u1736 = 2097152;
					StdEntropyDecoder.\u1737 = 1048576;
					StdEntropyDecoder.\u1738 = 524288;
					StdEntropyDecoder.\u1739 = 262144;
					StdEntropyDecoder.\u173A = 131072;
					StdEntropyDecoder.\u173B = 65536;
					StdEntropyDecoder.\u173C = 32768 | StdEntropyDecoder.ᜬ;
					StdEntropyDecoder.\u173D = 16384 | StdEntropyDecoder.ᜭ;
					StdEntropyDecoder.\u173E = 32768 | StdEntropyDecoder.ᜬ | 16384 | StdEntropyDecoder.ᜭ | 8192 | StdEntropyDecoder.ᜮ;
					StdEntropyDecoder.\u173F = 20;
					StdEntropyDecoder.ᝀ = 511;
					StdEntropyDecoder.ᜥ[0] = 2;
					int num = 1;
					int num2 = 61;
					for (;;)
					{
						int num3;
						int[] array;
						int num5;
						int num6;
						int num7;
						int num8;
						int num11;
						int num12;
						int num15;
						int num16;
						int num17;
						switch (num2)
						{
						case 0:
							return;
						case 1:
							num3 = 1;
							goto IL_07EE;
						case 2:
							goto IL_0E11;
						case 3:
							goto IL_0DED;
						case 4:
						{
							int num4;
							num4++;
							num2 = 54;
							continue;
						}
						case 5:
							goto IL_0519;
						case 6:
							goto IL_0C75;
						case 7:
							num = 1;
							num2 = 3;
							continue;
						case 8:
							goto IL_0CC7;
						case 9:
							num = 0;
							num2 = 56;
							continue;
						case 10:
							goto IL_0B75;
						case 11:
							StdEntropyDecoder.ᜦ[32] = 7;
							StdEntropyDecoder.ᜦ[16] = 7;
							num = 1;
							num2 = 22;
							continue;
						case 12:
							goto IL_0F64;
						case 13:
							num2 = 105;
							continue;
						case 14:
							goto IL_1010;
						case 15:
							goto IL_07B4;
						case 16:
							array = null;
							StdEntropyDecoder.ᜩ[0] = 16;
							num = 1;
							num2 = 45;
							continue;
						case 17:
							num2 = 1;
							continue;
						case 18:
							goto IL_059A;
						case 19:
							goto IL_0A1C;
						case 20:
							if (num5 > 1)
							{
								num2 = 52;
								continue;
							}
							num2 = 80;
							continue;
						case 21:
							goto IL_08CE;
						case 22:
							goto IL_0683;
						case 23:
							num = 0;
							num2 = 63;
							continue;
						case 24:
							goto IL_092D;
						case 25:
							goto IL_078C;
						case 26:
							if (num6 > 1)
							{
								num2 = 17;
								continue;
							}
							num2 = 96;
							continue;
						case 27:
							num++;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0724;
							default:
								if (false)
								{
								}
								num2 = 21;
								continue;
							}
							break;
						case 28:
						{
							int num4;
							if (num4 >= 16)
							{
								num2 = 126;
								continue;
							}
							StdEntropyDecoder.ᜦ[(num << 6) | 32 | num4] = 9;
							StdEntropyDecoder.ᜦ[(num << 6) | 16 | num4] = 9;
							num4++;
							num2 = 19;
							continue;
						}
						case 29:
						{
							int[] array2;
							if (num >= array2.Length)
							{
								num2 = 34;
								continue;
							}
							int num4 = 0;
							num2 = 58;
							continue;
						}
						case 30:
						{
							int[] array3;
							if (num >= array3.Length)
							{
								num2 = 83;
								continue;
							}
							StdEntropyDecoder.ᜧ[array3[num] << 4] = 3;
							num++;
							num2 = 108;
							continue;
						}
						case 31:
							num = 0;
							num2 = 79;
							continue;
						case 32:
							goto IL_09BF;
						case 33:
						{
							if (num >= 16)
							{
								num2 = 50;
								continue;
							}
							int num4 = 0;
							num2 = 59;
							continue;
						}
						case 34:
							num = 0;
							num2 = 110;
							continue;
						case 35:
						{
							if (num >= 511)
							{
								num2 = 16;
								continue;
							}
							num7 = num & 1;
							num8 = (num >> 1) & 1;
							int num9 = (num >> 2) & 1;
							int num10 = (num >> 3) & 1;
							num11 = (num >> 5) & 1;
							num12 = (num >> 6) & 1;
							int num13 = (num >> 7) & 1;
							int num14 = (num >> 8) & 1;
							num5 = num10 * (1 - 2 * num14) + num9 * (1 - 2 * num13);
							num2 = 69;
							continue;
						}
						case 36:
							goto IL_0A53;
						case 37:
							num15 = 1;
							goto IL_0FD5;
						case 38:
							goto IL_0E35;
						case 39:
							num = 1;
							num2 = 12;
							continue;
						case 40:
							num = 0;
							num2 = 18;
							continue;
						case 41:
						{
							if (num >= 16)
							{
								num2 = 4;
								continue;
							}
							int num4;
							int[] array4;
							StdEntropyDecoder.ᜧ[(num << 4) | array4[num4]] = 9;
							num++;
							num2 = 89;
							continue;
						}
						case 42:
						{
							int num4;
							int[] array3;
							if (num4 >= array3.Length)
							{
								num2 = 102;
								continue;
							}
							StdEntropyDecoder.ᜧ[(array3[num] << 4) | array3[num4]] = 6;
							num4++;
							num2 = 128;
							continue;
						}
						case 43:
							goto IL_0519;
						case 44:
							goto IL_0683;
						case 45:
							goto IL_03E5;
						case 46:
							goto IL_0BDA;
						case 47:
						{
							int num4;
							int[] array4;
							if (num4 >= array4.Length)
							{
								num2 = 66;
								continue;
							}
							num = 1;
							num2 = 95;
							continue;
						}
						case 48:
							goto IL_0C75;
						case 49:
							goto IL_0FAE;
						case 50:
							array = new int[36];
							array[18] = 15;
							array[17] = 14;
							array[16] = 13;
							array[10] = 12;
							array[9] = 11;
							array[8] = -2147483636;
							array[2] = -2147483635;
							array[1] = -2147483634;
							array[0] = -2147483633;
							num = 0;
							num2 = 43;
							continue;
						case 51:
							goto IL_0DED;
						case 52:
							num2 = 37;
							continue;
						case 53:
							if (num >= 16)
							{
								num2 = 84;
								continue;
							}
							StdEntropyDecoder.ᜦ[num] = 4;
							num++;
							num2 = 107;
							continue;
						case 54:
							goto IL_07B4;
						case 55:
							goto IL_03E5;
						case 56:
							goto IL_0E11;
						case 57:
							goto IL_04A0;
						case 58:
							goto IL_092D;
						case 59:
							goto IL_0C28;
						case 60:
							num = 0;
							num2 = 111;
							continue;
						case 61:
							goto IL_09BF;
						case 62:
						{
							int num4 = 0;
							num2 = 15;
							continue;
						}
						case 63:
							goto IL_0D22;
						case 64:
							num++;
							num2 = 94;
							continue;
						case 65:
						{
							int num4;
							if (num4 >= 16)
							{
								num2 = 64;
								continue;
							}
							StdEntropyDecoder.ᜥ[128 | (num << 4) | num4] = 9;
							StdEntropyDecoder.ᜥ[64 | (num << 4) | num4] = 9;
							num4++;
							num2 = 71;
							continue;
						}
						case 66:
							num = 0;
							num2 = 81;
							continue;
						case 67:
						{
							int[] array3;
							if (num >= array3.Length)
							{
								num2 = 60;
								continue;
							}
							StdEntropyDecoder.ᜧ[array3[num]] = 5;
							num++;
							num2 = 38;
							continue;
						}
						case 68:
							if (num >= 64)
							{
								num2 = 78;
								continue;
							}
							StdEntropyDecoder.ᜥ[192 | num] = 10;
							num++;
							num2 = 77;
							continue;
						case 69:
							if (num5 < -1)
							{
								num2 = 13;
								continue;
							}
							num2 = 92;
							continue;
						case 70:
							if (num >= 16)
							{
								num2 = 11;
								continue;
							}
							StdEntropyDecoder.ᜦ[128 | num] = 5;
							StdEntropyDecoder.ᜦ[64 | num] = 5;
							StdEntropyDecoder.ᜦ[192 | num] = 6;
							num++;
							num2 = 57;
							continue;
						case 71:
							goto IL_0CC7;
						case 72:
							goto IL_0D8B;
						case 73:
							if (num >= 4)
							{
								num2 = 31;
								continue;
							}
							StdEntropyDecoder.ᜥ[1 << num] = 3;
							num++;
							num2 = 14;
							continue;
						case 74:
							goto IL_0C01;
						case 75:
							goto IL_0A1C;
						case 76:
						{
							int[] array3;
							if (num >= array3.Length)
							{
								num2 = 40;
								continue;
							}
							int num4 = 0;
							num2 = 74;
							continue;
						}
						case 77:
							goto IL_0D22;
						case 78:
							StdEntropyDecoder.ᜦ[0] = 2;
							num = 1;
							num2 = 97;
							continue;
						case 79:
							goto IL_0A53;
						case 80:
							num15 = num5;
							goto IL_0FD5;
						case 81:
							goto IL_08CE;
						case 82:
							if (num >= 16)
							{
								num2 = 7;
								continue;
							}
							StdEntropyDecoder.ᜦ[32 | num] = 8;
							StdEntropyDecoder.ᜦ[16 | num] = 8;
							num++;
							num2 = 44;
							continue;
						case 83:
							num = 0;
							num2 = 6;
							continue;
						case 84:
							num = 0;
							num2 = 86;
							continue;
						case 85:
							goto IL_078C;
						case 86:
							goto IL_0D67;
						case 87:
							num = 0;
							num2 = 122;
							continue;
						case 88:
							if (num >= 4)
							{
								num2 = 125;
								continue;
							}
							StdEntropyDecoder.ᜦ[1 << num] = 3;
							num++;
							num2 = 123;
							continue;
						case 89:
							goto IL_0F3F;
						case 90:
							if (num >= 16)
							{
								num2 = 39;
								continue;
							}
							StdEntropyDecoder.ᜥ[128 | num] = 8;
							StdEntropyDecoder.ᜥ[64 | num] = 8;
							num++;
							num2 = 117;
							continue;
						case 91:
							goto IL_04A0;
						case 92:
							num16 = num5;
							goto IL_10B1;
						case 93:
							if (num >= 16)
							{
								num2 = 87;
								continue;
							}
							StdEntropyDecoder.ᜥ[num] = 4;
							num++;
							num2 = 32;
							continue;
						case 94:
							goto IL_0F64;
						case 95:
							goto IL_0F3F;
						case 96:
							num3 = num6;
							goto IL_07EE;
						case 97:
							goto IL_0954;
						case 98:
							num = 0;
							num2 = 109;
							continue;
						case 99:
							if (num >= 256)
							{
								num2 = 116;
								continue;
							}
							StdEntropyDecoder.ᜩ[num] = 17;
							num++;
							num2 = 55;
							continue;
						case 100:
							goto IL_0724;
						case 101:
						{
							int[] array4;
							if (num >= array4.Length)
							{
								num2 = 62;
								continue;
							}
							StdEntropyDecoder.ᜧ[array4[num]] = 8;
							num++;
							num2 = 10;
							continue;
						}
						case 102:
							num++;
							num2 = 46;
							continue;
						case 103:
						{
							if (num >= 4)
							{
								num2 = 9;
								continue;
							}
							int num4 = 0;
							num2 = 75;
							continue;
						}
						case 104:
							goto IL_0D8B;
						case 105:
							num16 = -1;
							goto IL_10B1;
						case 106:
							if (num6 < -1)
							{
								num2 = 112;
								continue;
							}
							num2 = 130;
							continue;
						case 107:
							goto IL_0954;
						case 108:
							goto IL_0FAE;
						case 109:
							goto IL_0E35;
						case 110:
							goto IL_0B75;
						case 111:
							goto IL_0BDA;
						case 112:
							num2 = 129;
							continue;
						case 113:
						{
							if (num >= 4)
							{
								num2 = 135;
								continue;
							}
							int num4 = 0;
							num2 = 72;
							continue;
						}
						case 114:
						{
							int num4;
							int[] array5;
							if (num4 >= array5.Length)
							{
								num2 = 27;
								continue;
							}
							StdEntropyDecoder.ᜧ[(num << 4) | array5[num4]] = 10;
							num4++;
							num2 = 115;
							continue;
						}
						case 115:
							goto IL_0C28;
						case 116:
							num2 = 85;
							continue;
						case 117:
							goto IL_0EF5;
						case 118:
						{
							int[] array2;
							if (num >= array2.Length)
							{
								num2 = 98;
								continue;
							}
							StdEntropyDecoder.ᜧ[array2[num] << 4] = 4;
							num++;
							num2 = 48;
							continue;
						}
						case 119:
							num++;
							num2 = 2;
							continue;
						case 120:
						{
							int num4;
							if (num4 >= 16)
							{
								num2 = 119;
								continue;
							}
							StdEntropyDecoder.ᜦ[(num << 6) | 32 | 16 | num4] = 10;
							num4++;
							num2 = 104;
							continue;
						}
						case 121:
							goto IL_059A;
						case 122:
							goto IL_1010;
						case 123:
							goto IL_0D67;
						case 124:
							StdEntropyDecoder.ᜥ[128] = 7;
							StdEntropyDecoder.ᜥ[64] = 7;
							num = 1;
							num2 = 100;
							continue;
						case 125:
							num = 0;
							num2 = 91;
							continue;
						case 126:
							if (true)
							{
							}
							num++;
							num2 = 51;
							continue;
						case 127:
						{
							if (num >= 4)
							{
								num2 = 23;
								continue;
							}
							int num4 = 0;
							num2 = 8;
							continue;
						}
						case 128:
							goto IL_0C01;
						case 129:
							num17 = -1;
							goto IL_0E79;
						case 130:
							num17 = num6;
							goto IL_0E79;
						case 131:
						{
							int num4;
							int[] array3;
							if (num4 >= array3.Length)
							{
								num2 = 132;
								continue;
							}
							int[] array2;
							StdEntropyDecoder.ᜧ[(array2[num] << 4) | array3[num4]] = 7;
							num4++;
							num2 = 24;
							continue;
						}
						case 132:
							num++;
							num2 = 121;
							continue;
						case 133:
							if (num >= 512)
							{
								num2 = 0;
								continue;
							}
							StdEntropyDecoder.ᜩ[num] = 18;
							num++;
							num2 = 25;
							continue;
						case 134:
							if (num >= 16)
							{
								num2 = 124;
								continue;
							}
							StdEntropyDecoder.ᜥ[32 | num] = 5;
							StdEntropyDecoder.ᜥ[16 | num] = 5;
							StdEntropyDecoder.ᜥ[48 | num] = 6;
							num++;
							num2 = 36;
							continue;
						case 135:
						{
							int[] array4 = new int[] { 3, 5, 6, 9, 10, 12 };
							int[] array3 = new int[] { 1, 2, 4, 8 };
							int[] array2 = new int[]
							{
								3, 5, 6, 7, 9, 10, 11, 12, 13, 14,
								15
							};
							int[] array5 = new int[] { 7, 11, 13, 14, 15 };
							StdEntropyDecoder.ᜧ[0] = 2;
							num = 0;
							num2 = 49;
							continue;
						}
						}
						break;
						IL_03E5:
						num2 = 99;
						continue;
						IL_04A0:
						num2 = 70;
						continue;
						IL_0519:
						num2 = 35;
						continue;
						IL_059A:
						num2 = 29;
						continue;
						IL_0683:
						num2 = 82;
						continue;
						IL_078C:
						num2 = 133;
						continue;
						IL_07B4:
						num2 = 47;
						continue;
						IL_07EE:
						num6 = num3;
						StdEntropyDecoder.ᜨ[num] = array[(num5 + 1 << 3) | (num6 + 1)];
						num++;
						num2 = 5;
						continue;
						IL_08CE:
						num2 = 33;
						continue;
						IL_092D:
						num2 = 131;
						continue;
						IL_0954:
						num2 = 53;
						continue;
						IL_09BF:
						num2 = 93;
						continue;
						IL_0A1C:
						num2 = 28;
						continue;
						IL_0A53:
						num2 = 134;
						continue;
						IL_0B75:
						num2 = 101;
						continue;
						IL_0BDA:
						num2 = 76;
						continue;
						IL_0C01:
						num2 = 42;
						continue;
						IL_0C28:
						num2 = 114;
						continue;
						IL_0C75:
						num2 = 118;
						continue;
						IL_0CC7:
						num2 = 65;
						continue;
						IL_0D22:
						num2 = 68;
						continue;
						IL_0D67:
						num2 = 88;
						continue;
						IL_0D8B:
						num2 = 120;
						continue;
						IL_0DED:
						num2 = 103;
						continue;
						IL_0E11:
						num2 = 113;
						continue;
						IL_0E35:
						num2 = 67;
						continue;
						IL_0E79:
						num6 = num17;
						num2 = 26;
						continue;
						IL_0EF5:
						num2 = 90;
						continue;
						IL_0724:
						goto IL_0EF5;
						IL_0F3F:
						num2 = 41;
						continue;
						IL_0F64:
						num2 = 127;
						continue;
						IL_0FAE:
						num2 = 30;
						continue;
						IL_0FD5:
						num5 = num15;
						num6 = num8 * (1 - 2 * num12) + num7 * (1 - 2 * num11);
						num2 = 106;
						continue;
						IL_1010:
						num2 = 73;
						continue;
						IL_10B1:
						num5 = num16;
						num2 = 20;
					}
				}
				return;
			}
		}

		// Token: 0x04004BCC RID: 19404
		private const bool ᜀ = false;

		// Token: 0x04004BCD RID: 19405
		private const int ᜁ = 8;

		// Token: 0x04004BCE RID: 19406
		private const int ᜂ = 9;

		// Token: 0x04004BCF RID: 19407
		private const int ᜃ = 15;

		// Token: 0x04004BD0 RID: 19408
		private const int ᜄ = 31;

		// Token: 0x04004BD1 RID: 19409
		private const int ᜅ = -2147483648;

		// Token: 0x04004BD2 RID: 19410
		private const int ᜆ = 9;

		// Token: 0x04004BD3 RID: 19411
		private const int ᜇ = 19;

		// Token: 0x04004BD4 RID: 19412
		private byte \u2609\u00AB\u0088\u00AC;

		// Token: 0x04004BD5 RID: 19413
		private const int ᜈ = 1;

		// Token: 0x04004BD6 RID: 19414
		private const int ᜉ = 0;

		// Token: 0x04004BD7 RID: 19415
		private const int ᜊ = 10;

		// Token: 0x04004BD8 RID: 19416
		private const int ᜋ = 16;

		// Token: 0x04004BD9 RID: 19417
		private const int ᜌ = 32768;

		// Token: 0x04004BDA RID: 19418
		private const int ᜍ = 16384;

		// Token: 0x04004BDB RID: 19419
		private const int ᜎ = 8192;

		// Token: 0x04004BDC RID: 19420
		private const int ᜏ = 4096;

		// Token: 0x04004BDD RID: 19421
		private string \u2609\u0088\u009A\u0085;

		// Token: 0x04004BDE RID: 19422
		private const int ᜐ = 2048;

		// Token: 0x04004BDF RID: 19423
		private const int ᜑ = 1024;

		// Token: 0x04004BE0 RID: 19424
		private const int \u1712 = 512;

		// Token: 0x04004BE1 RID: 19425
		private const int \u1713 = 256;

		// Token: 0x04004BE2 RID: 19426
		private const int \u1714 = 128;

		// Token: 0x04004BE3 RID: 19427
		private const int \u1715 = 64;

		// Token: 0x04004BE4 RID: 19428
		private const int \u1716 = 32;

		// Token: 0x04004BE5 RID: 19429
		private const int \u1717 = 16;

		// Token: 0x04004BE6 RID: 19430
		private const int \u1718 = 8;

		// Token: 0x04004BE7 RID: 19431
		private const int \u1719 = 4;

		// Token: 0x04004BE8 RID: 19432
		private float[] \u2609\u00A0\u0088\u0092;

		// Token: 0x04004BE9 RID: 19433
		private const int \u171A = 2;

		// Token: 0x04004BEA RID: 19434
		private const int \u171B = 1;

		// Token: 0x04004BEB RID: 19435
		private const int \u171C = 255;

		// Token: 0x04004BEC RID: 19436
		private const int \u171D = 4;

		// Token: 0x04004BED RID: 19437
		private const int \u171E = 511;

		// Token: 0x04004BEE RID: 19438
		private ByteToBitInput ᜟ;

		// Token: 0x04004BEF RID: 19439
		private MQDecoder ᜠ;

		// Token: 0x04004BF0 RID: 19440
		private DecoderSpecs ᜡ;

		// Token: 0x04004BF1 RID: 19441
		private int ᜢ;

		// Token: 0x04004BF2 RID: 19442
		private bool ᜣ;

		// Token: 0x04004BF3 RID: 19443
		private bool ᜤ;

		// Token: 0x04004BF4 RID: 19444
		private static readonly int[] ᜥ;

		// Token: 0x04004BF5 RID: 19445
		private static readonly int[] ᜦ;

		// Token: 0x04004BF6 RID: 19446
		private static readonly int[] ᜧ;

		// Token: 0x04004BF7 RID: 19447
		private static readonly int[] ᜨ;

		// Token: 0x04004BF8 RID: 19448
		private static readonly int[] ᜩ;

		// Token: 0x04004BF9 RID: 19449
		private static readonly int[] ᜪ;

		// Token: 0x04004BFA RID: 19450
		private int[] ᜫ;

		// Token: 0x04004BFB RID: 19451
		private static readonly int ᜬ;

		// Token: 0x04004BFC RID: 19452
		private static readonly int ᜭ;

		// Token: 0x04004BFD RID: 19453
		private static readonly int ᜮ;

		// Token: 0x04004BFE RID: 19454
		private static readonly int ᜯ;

		// Token: 0x04004BFF RID: 19455
		private static readonly int ᜰ;

		// Token: 0x04004C00 RID: 19456
		private static readonly int ᜱ;

		// Token: 0x04004C01 RID: 19457
		private static readonly int \u1732;

		// Token: 0x04004C02 RID: 19458
		private static readonly int \u1733;

		// Token: 0x04004C03 RID: 19459
		private static readonly int \u1734;

		// Token: 0x04004C04 RID: 19460
		private static readonly int \u1735;

		// Token: 0x04004C05 RID: 19461
		private static readonly int \u1736;

		// Token: 0x04004C06 RID: 19462
		private static readonly int \u1737;

		// Token: 0x04004C07 RID: 19463
		private static readonly int \u1738;

		// Token: 0x04004C08 RID: 19464
		private static readonly int \u1739;

		// Token: 0x04004C09 RID: 19465
		private static readonly int \u173A;

		// Token: 0x04004C0A RID: 19466
		private static readonly int \u173B;

		// Token: 0x04004C0B RID: 19467
		private static readonly int \u173C;

		// Token: 0x04004C0C RID: 19468
		private static readonly int \u173D;

		// Token: 0x04004C0D RID: 19469
		private static readonly int \u173E;

		// Token: 0x04004C0E RID: 19470
		private byte \u25D9\u0084\u0095\u008C;

		// Token: 0x04004C0F RID: 19471
		private static readonly int \u173F;

		// Token: 0x04004C10 RID: 19472
		private static readonly int ᝀ;

		// Token: 0x04004C11 RID: 19473
		private DecLyrdCBlk ᝁ;

		// Token: 0x04004C12 RID: 19474
		private int ᝂ;
	}
}
