using System;
using System.Collections;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.encoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.encoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization.quantizer;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.roi.encoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream.writer
{
	// Token: 0x02000018 RID: 24
	public class HeaderEncoder
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000055 RID: 85 RVA: 0x0003EDD4 File Offset: 0x0003DDD4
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
				return HeaderEncoder.ᜀ;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000056 RID: 86 RVA: 0x0003EE14 File Offset: 0x0003DE14
		protected internal virtual byte[] Buffer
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
				return this.baos.ToArray();
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000057 RID: 87 RVA: 0x0003EE5C File Offset: 0x0003DE5C
		public virtual int Length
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
				return (int)this.hbuf.BaseStream.Length;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000058 RID: 88 RVA: 0x0003EEA8 File Offset: 0x0003DEA8
		protected internal virtual int BufferLength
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
				return (int)this.baos.Length;
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x0003EEF0 File Offset: 0x0003DEF0
		public HeaderEncoder(ImgData origsrc, bool[] isorigsig, ForwardWT dwt, Tiler tiler, EncoderSpecs encSpec, ROIScaler roiSc, PostCompRateAllocator ralloc, ParameterList pl)
		{
			int num = 15;
			this.ᜄ = true;
			base..ctor();
			pl.checkList('H', ParameterList.toNameArray(HeaderEncoder.ᜀ));
			if (origsrc.NumComps != isorigsig.Length)
			{
				throw new ArgumentException();
			}
			this.origSrc = origsrc;
			this.isOrigSig = isorigsig;
			this.dwt = dwt;
			this.tiler = tiler;
			this.encSpec = encSpec;
			this.roiSc = roiSc;
			this.ralloc = ralloc;
			this.baos = new MemoryStream();
			this.hbuf = new spr\u224F(this.baos, true);
			this.ᜃ = origsrc.NumComps;
			this.ᜄ = pl.getBooleanParameter(PdfNamedAction.b("얌\ue58eﮐꆒꖔꞖꦘ쒚\ude9c킞\ueca0", num));
			this.ᜅ = pl.getParameter(PdfNamedAction.b("얌첎\ude90\ude92", num));
		}

		// Token: 0x0600005A RID: 90 RVA: 0x0003EFD0 File Offset: 0x0003DFD0
		public virtual void reset()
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
			this.baos.SetLength(0L);
			this.hbuf = new spr\u224F(this.baos, true);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0003F02C File Offset: 0x0003E02C
		public virtual void writeTo(BinaryDataOutput out_Renamed)
		{
			for (;;)
			{
				byte[] buffer = this.Buffer;
				int length = this.Length;
				int num = 0;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						IL_008E:
						goto IL_0044;
					case 1:
						if (true)
						{
						}
						goto IL_0044;
					case 2:
						return;
					case 3:
						if (num >= length)
						{
							num2 = 2;
							continue;
						}
						out_Renamed.writeByte((int)buffer[num]);
						num++;
						num2 = 0;
						continue;
					}
					break;
					IL_0044:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008E;
					default:
						if (false)
						{
						}
						num2 = 3;
						break;
					}
				}
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x0003F0CC File Offset: 0x0003E0CC
		public virtual void writeTo(Stream out_Renamed)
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
			out_Renamed.Write(this.Buffer, 0, this.BufferLength);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x0003F11C File Offset: 0x0003E11C
		private void ᜂ()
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
			this.hbuf.Write(-177);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x0003F168 File Offset: 0x0003E168
		private void ᜁ()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					this.hbuf.Write(-175);
					int num = 38 + 3 * this.ᜃ;
					this.hbuf.Write((short)num);
					this.hbuf.Write(0);
					this.hbuf.Write(this.tiler.ImgWidth + this.tiler.ImgULX);
					this.hbuf.Write(this.tiler.ImgHeight + this.tiler.ImgULY);
					this.hbuf.Write(this.tiler.ImgULX);
					this.hbuf.Write(this.tiler.ImgULY);
					this.hbuf.Write(this.tiler.NomTileWidth);
					this.hbuf.Write(this.tiler.NomTileHeight);
					Coord tilingOrigin = this.tiler.getTilingOrigin(null);
					this.hbuf.Write(tilingOrigin.x);
					this.hbuf.Write(tilingOrigin.y);
					this.hbuf.Write((short)this.ᜃ);
					int num2 = 0;
					int num3 = 3;
					for (;;)
					{
						int num4;
						switch (num3)
						{
						case 0:
							if (num2 >= this.ᜃ)
							{
								num3 = 2;
								continue;
							}
							num4 = this.origSrc.getNomRangeBits(num2) - 1;
							num3 = 4;
							continue;
						case 1:
							goto IL_01D9;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0173;
							default:
								goto IL_0213;
							}
							break;
						case 3:
							if (true)
							{
							}
							goto IL_01D9;
						case 4:
							goto IL_0173;
						}
						break;
						IL_0173:
						num4 |= (this.isOrigSig[num2] ? 1 : 0) << 7;
						this.hbuf.Write((byte)num4);
						this.hbuf.Write((byte)this.tiler.getCompSubsX(num2));
						this.hbuf.Write((byte)this.tiler.getCompSubsY(num2));
						num2++;
						num3 = 1;
						continue;
						IL_01D9:
						num3 = 0;
					}
				}
				IL_0213:
				if (false)
				{
				}
				return;
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x0003F39C File Offset: 0x0003E39C
		protected internal virtual void writeCOD(bool mh, int tileIdx)
		{
			int num = 18;
			switch (0)
			{
			default:
				for (;;)
				{
					int num2 = 0;
					int num3 = 0;
					int num4 = 0;
					int num5 = 0;
					int num6 = 1;
					for (;;)
					{
						int num7;
						Progression[] array;
						bool flag;
						int num8;
						string text;
						switch (num6)
						{
						case 0:
							num7 |= StdEntropyCoderOptions.OPT_PRED_TERM;
							num6 = 41;
							continue;
						case 1:
							if (mh)
							{
								num6 = 106;
								continue;
							}
							num2 = (int)this.encSpec.dls.getTileDef(tileIdx);
							num4 = this.encSpec.pss.getPPX(tileIdx, -1, num2);
							num5 = this.encSpec.pss.getPPY(tileIdx, -1, num2);
							array = (Progression[])this.encSpec.pocs.getTileDef(tileIdx);
							num6 = 49;
							continue;
						case 2:
							if (flag)
							{
								num6 = 42;
								continue;
							}
							return;
						case 3:
							num3 = num2 + 1;
							num6 = 47;
							continue;
						case 4:
							goto IL_0E16;
						case 5:
							if (((string)this.encSpec.css.getDefault()).Equals(PdfNamedAction.b("ﾏﲑ", num)))
							{
								num6 = 10;
								continue;
							}
							goto IL_0B5E;
						case 6:
							if (this.encSpec.sops.getTileDef(tileIdx).ToString().ToUpper()
								.Equals(PdfNamedAction.b("ﾏﲑ", num).ToUpper()))
							{
								num6 = 15;
								continue;
							}
							goto IL_023B;
						case 7:
							goto IL_0F7E;
						case 8:
						{
							ArrayList[] array2;
							if (num8 >= array2[0].Count)
							{
								num6 = 59;
								continue;
							}
							num7 = (int)array2[0][num8];
							num6 = 34;
							continue;
						}
						case 9:
							goto IL_0B39;
						case 10:
							num7 |= StdEntropyCoderOptions.OPT_VERT_STR_CAUSAL;
							num6 = 43;
							continue;
						case 11:
							goto IL_0A76;
						case 12:
							num7 |= 4;
							num6 = 94;
							continue;
						case 13:
							num7 |= StdEntropyCoderOptions.OPT_TERM_PASS;
							num6 = 108;
							continue;
						case 14:
							goto IL_084B;
						case 15:
							num7 |= 2;
							num6 = 89;
							continue;
						case 16:
							goto IL_0988;
						case 17:
							if (flag)
							{
								num6 = 3;
								continue;
							}
							goto IL_085F;
						case 18:
							num7 |= StdEntropyCoderOptions.OPT_SEG_SYMBOLS;
							num6 = 102;
							continue;
						case 19:
							goto IL_0913;
						case 20:
							num7 |= StdEntropyCoderOptions.OPT_BYPASS;
							num6 = 35;
							continue;
						case 21:
							num7 = this.encSpec.cblks.getCBlkWidth(0, -1, -1);
							this.hbuf.Write((byte)(MathUtil.log2(num7) - 2));
							num7 = this.encSpec.cblks.getCBlkHeight(0, -1, -1);
							this.hbuf.Write((byte)(MathUtil.log2(num7) - 2));
							num6 = 9;
							continue;
						case 22:
							if (num4 == 65535)
							{
								num6 = 23;
								continue;
							}
							goto IL_0EBE;
						case 23:
							num6 = 36;
							continue;
						case 24:
							goto IL_0766;
						case 25:
							num7 = 1;
							num6 = 95;
							continue;
						case 26:
							goto IL_0B39;
						case 27:
							goto IL_0ED1;
						case 28:
							if (((string)this.encSpec.bms.getDefault()).Equals(PdfNamedAction.b("ﾏﲑ", num)))
							{
								num6 = 20;
								continue;
							}
							goto IL_078F;
						case 29:
							num7 |= 8;
							num6 = 85;
							continue;
						case 30:
							goto IL_071C;
						case 31:
							num7 |= StdEntropyCoderOptions.OPT_RESET_MQ;
							num6 = 30;
							continue;
						case 32:
							goto IL_081B;
						case 33:
							num7 |= StdEntropyCoderOptions.OPT_TERM_PASS;
							num6 = 51;
							continue;
						case 34:
							goto IL_037C;
						case 35:
							goto IL_078F;
						case 36:
							if (num5 != 65535)
							{
								num6 = 90;
								continue;
							}
							flag = false;
							num6 = 56;
							continue;
						case 37:
							if (((string)this.encSpec.tts.getDefault()).Equals(PdfNamedAction.b("\ue08f\ue091\uf193\uf295\uf197蓮\ue89b", num)))
							{
								num6 = 53;
								continue;
							}
							goto IL_0BDE;
						case 38:
							num7 |= StdEntropyCoderOptions.OPT_BYPASS;
							num6 = 80;
							continue;
						case 39:
							num7 |= 2;
							num6 = 60;
							continue;
						case 40:
							goto IL_037C;
						case 41:
							goto IL_0F08;
						case 42:
						{
							ArrayList[] array2 = null;
							num6 = 73;
							continue;
						}
						case 43:
							goto IL_0B5E;
						case 44:
							goto IL_0ED1;
						case 45:
							if (((string)this.encSpec.rts.getTileDef(tileIdx)).Equals(PdfNamedAction.b("ﾏﲑ", num)))
							{
								num6 = 13;
								continue;
							}
							goto IL_0FBC;
						case 46:
							if (mh)
							{
								num6 = 64;
								continue;
							}
							num6 = 52;
							continue;
						case 47:
							goto IL_085F;
						case 48:
							if (((string)this.encSpec.rts.getDefault()).Equals(PdfNamedAction.b("ﾏﲑ", num)))
							{
								num6 = 33;
								continue;
							}
							goto IL_0DCC;
						case 49:
							goto IL_0766;
						case 50:
							this.hbuf.Write(0);
							num6 = 74;
							continue;
						case 51:
							goto IL_0DCC;
						case 52:
							if (this.encSpec.ephs.getTileDef(tileIdx).ToString().ToUpper()
								.Equals(PdfNamedAction.b("ﾏﲑ", num).ToUpper()))
							{
								num6 = 12;
								continue;
							}
							goto IL_06A0;
						case 53:
							num7 |= StdEntropyCoderOptions.OPT_PRED_TERM;
							num6 = 63;
							continue;
						case 54:
							if (((string)this.encSpec.css.getTileDef(tileIdx)).Equals(PdfNamedAction.b("ﾏﲑ", num)))
							{
								goto IL_0FF6;
							}
							goto IL_0A76;
						case 55:
							if (num8 < 0)
							{
								num6 = 109;
								continue;
							}
							num6 = 99;
							continue;
						case 56:
							goto IL_0E16;
						case 57:
							goto IL_02AF;
						case 58:
						{
							if (mh)
							{
								num6 = 97;
								continue;
							}
							AnWTFilter[][] array3 = (AnWTFilter[][])this.encSpec.wfs.getTileDef(tileIdx);
							this.hbuf.Write((byte)array3[0][0].FilterType);
							num6 = 100;
							continue;
						}
						case 59:
						{
							ArrayList[] array2;
							num7 = (int)array2[0][array2[0].Count - 1];
							num6 = 40;
							continue;
						}
						case 60:
							goto IL_023B;
						case 61:
							goto IL_084B;
						case 62:
							if (flag)
							{
								num6 = 25;
								continue;
							}
							goto IL_0965;
						case 63:
							goto IL_0BDE;
						case 64:
							num6 = 75;
							continue;
						case 65:
							goto IL_06A0;
						case 66:
							if (((string)this.encSpec.mqrs.getTileDef(tileIdx)).Equals(PdfNamedAction.b("ﾏﲑ", num)))
							{
								num6 = 88;
								continue;
							}
							goto IL_02AF;
						case 67:
						{
							ArrayList[] array2;
							num7 = (int)array2[1][array2[1].Count - 1];
							num6 = 19;
							continue;
						}
						case 68:
							if (mh)
							{
								num6 = 84;
								continue;
							}
							num6 = 81;
							continue;
						case 69:
							text = (string)this.encSpec.cts.getDefault();
							num6 = 27;
							continue;
						case 70:
							if (this.encSpec.sops.getDefault().ToString().ToUpper()
								.Equals(PdfNamedAction.b("ﾏﲑ", num).ToUpper()))
							{
								num6 = 39;
								continue;
							}
							goto IL_023B;
						case 71:
						{
							ArrayList[] array2 = (ArrayList[])this.encSpec.pss.getDefault();
							num6 = 61;
							continue;
						}
						case 72:
							if (mh)
							{
								num6 = 21;
								continue;
							}
							num7 = this.encSpec.cblks.getCBlkWidth(2, tileIdx, -1);
							this.hbuf.Write((byte)(MathUtil.log2(num7) - 2));
							num7 = this.encSpec.cblks.getCBlkHeight(2, tileIdx, -1);
							this.hbuf.Write((byte)(MathUtil.log2(num7) - 2));
							if (true)
							{
							}
							num6 = 26;
							continue;
						case 73:
						{
							if (mh)
							{
								num6 = 71;
								continue;
							}
							ArrayList[] array2 = (ArrayList[])this.encSpec.pss.getTileDef(tileIdx);
							num6 = 14;
							continue;
						}
						case 74:
							goto IL_081B;
						case 75:
							if (this.encSpec.ephs.getDefault().ToString().ToUpper()
								.Equals(PdfNamedAction.b("ﾏﲑ", num).ToUpper()))
							{
								num6 = 103;
								continue;
							}
							goto IL_06A0;
						case 76:
							goto IL_0F7E;
						case 77:
							goto IL_0913;
						case 78:
							goto IL_0E5F;
						case 79:
							num6 = 70;
							continue;
						case 80:
							goto IL_09E0;
						case 81:
							if (((string)this.encSpec.bms.getTileDef(tileIdx)).Equals(PdfNamedAction.b("ﾏﲑ", num)))
							{
								num6 = 38;
								continue;
							}
							goto IL_09E0;
						case 82:
							num7 |= StdEntropyCoderOptions.OPT_SEG_SYMBOLS;
							num6 = 16;
							continue;
						case 83:
							if (((string)this.encSpec.tts.getTileDef(tileIdx)).Equals(PdfNamedAction.b("\ue08f\ue091\uf193\uf295\uf197蓮\ue89b", num)))
							{
								num6 = 0;
								continue;
							}
							goto IL_0F08;
						case 84:
							num6 = 28;
							continue;
						case 85:
							goto IL_0673;
						case 86:
							if (mh)
							{
								num6 = 69;
								continue;
							}
							text = (string)this.encSpec.cts.getTileDef(tileIdx);
							num6 = 44;
							continue;
						case 87:
							if (((string)this.encSpec.sss.getDefault()).Equals(PdfNamedAction.b("ﾏﲑ", num)))
							{
								num6 = 82;
								continue;
							}
							goto IL_0988;
						case 88:
							num7 |= StdEntropyCoderOptions.OPT_RESET_MQ;
							num6 = 57;
							continue;
						case 89:
							goto IL_023B;
						case 90:
							goto IL_0EBE;
						case 91:
							num7 |= 16;
							num6 = 78;
							continue;
						case 92:
							if (((string)this.encSpec.sss.getTileDef(tileIdx)).Equals(PdfNamedAction.b("ﾏﲑ", num)))
							{
								num6 = 18;
								continue;
							}
							goto IL_0988;
						case 93:
							if (text.Equals(PdfNamedAction.b("ﺏ\ufd91望\uf395", num)))
							{
								num6 = 50;
								continue;
							}
							this.hbuf.Write(1);
							num6 = 32;
							continue;
						case 94:
							goto IL_06A0;
						case 95:
							goto IL_0965;
						case 96:
							num7 |= StdEntropyCoderOptions.OPT_VERT_STR_CAUSAL;
							num6 = 11;
							continue;
						case 97:
						{
							AnWTFilter[][] array3 = (AnWTFilter[][])this.encSpec.wfs.getDefault();
							this.hbuf.Write((byte)array3[0][0].FilterType);
							num6 = 104;
							continue;
						}
						case 98:
							if (this.dwt.CbULY != 0)
							{
								num6 = 91;
								continue;
							}
							goto IL_0E5F;
						case 99:
						{
							ArrayList[] array2;
							if (num8 >= array2[1].Count)
							{
								num6 = 67;
								continue;
							}
							num7 = (int)array2[1][num8];
							num6 = 77;
							continue;
						}
						case 100:
							goto IL_0DA9;
						case 101:
							if (mh)
							{
								num6 = 79;
								continue;
							}
							num6 = 6;
							continue;
						case 102:
							goto IL_0988;
						case 103:
							num7 |= 4;
							num6 = 65;
							continue;
						case 104:
							goto IL_0DA9;
						case 105:
							if (((string)this.encSpec.mqrs.getDefault()).Equals(PdfNamedAction.b("ﾏﲑ", num)))
							{
								num6 = 31;
								continue;
							}
							goto IL_071C;
						case 106:
							num2 = (int)this.encSpec.dls.getDefault();
							num4 = this.encSpec.pss.getPPX(-1, -1, num2);
							num5 = this.encSpec.pss.getPPY(-1, -1, num2);
							array = (Progression[])this.encSpec.pocs.getDefault();
							num6 = 24;
							continue;
						case 107:
							if (this.dwt.CbULX != 0)
							{
								num6 = 29;
								continue;
							}
							goto IL_0673;
						case 108:
							goto IL_0FBC;
						case 109:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0FF6;
							default:
								goto IL_0FB4;
							}
							break;
						}
						break;
						IL_023B:
						num6 = 46;
						continue;
						IL_02AF:
						num6 = 45;
						continue;
						IL_037C:
						int num9 = MathUtil.log2(num7) & 15;
						int num10;
						this.hbuf.Write((byte)(num10 | num9));
						num8--;
						num6 = 7;
						continue;
						IL_0673:
						num6 = 98;
						continue;
						IL_06A0:
						num6 = 107;
						continue;
						IL_071C:
						num6 = 48;
						continue;
						IL_0766:
						num6 = 22;
						continue;
						IL_078F:
						num6 = 105;
						continue;
						IL_081B:
						this.hbuf.Write((byte)num2);
						num6 = 72;
						continue;
						IL_084B:
						num8 = num2;
						num6 = 76;
						continue;
						IL_085F:
						this.hbuf.Write(-174);
						int num11 = 12 + num3;
						this.hbuf.Write((short)num11);
						num7 = 0;
						num6 = 62;
						continue;
						IL_0913:
						num10 = (MathUtil.log2(num7) << 4) & 240;
						num6 = 8;
						continue;
						IL_0965:
						num6 = 101;
						continue;
						IL_0988:
						this.hbuf.Write((byte)num7);
						num6 = 58;
						continue;
						IL_09E0:
						num6 = 66;
						continue;
						IL_0A76:
						num6 = 83;
						continue;
						IL_0B39:
						num7 = 0;
						num6 = 68;
						continue;
						IL_0B5E:
						num6 = 37;
						continue;
						IL_0BDE:
						num6 = 87;
						continue;
						IL_0DA9:
						num6 = 2;
						continue;
						IL_0DCC:
						num6 = 5;
						continue;
						IL_0E16:
						num6 = 17;
						continue;
						IL_0E5F:
						this.hbuf.Write((byte)num7);
						this.hbuf.Write((byte)array[0].type);
						this.hbuf.Write((short)this.ralloc.NumLayers);
						text = null;
						num6 = 86;
						continue;
						IL_0EBE:
						flag = true;
						num6 = 4;
						continue;
						IL_0ED1:
						num6 = 93;
						continue;
						IL_0F08:
						num6 = 92;
						continue;
						IL_0F7E:
						num6 = 55;
						continue;
						IL_0FBC:
						num6 = 54;
						continue;
						IL_0FF6:
						num6 = 96;
					}
				}
				IL_0FB4:
				if (false)
				{
				}
				return;
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000403B0 File Offset: 0x0003F3B0
		protected internal virtual void writeCOC(bool mh, int tileIdx, int compIdx)
		{
			int num = 6;
			switch (0)
			{
			default:
				for (;;)
				{
					int num2 = 0;
					int num3 = 0;
					int num4 = 0;
					int num5 = 0;
					int num6 = 66;
					for (;;)
					{
						int num7;
						bool flag;
						int num8;
						switch (num6)
						{
						case 0:
							goto IL_09B8;
						case 1:
							num7 = this.encSpec.cblks.getCBlkWidth(1, -1, compIdx);
							this.hbuf.Write((byte)(MathUtil.log2(num7) - 2));
							num7 = this.encSpec.cblks.getCBlkHeight(1, -1, compIdx);
							this.hbuf.Write((byte)(MathUtil.log2(num7) - 2));
							num6 = 80;
							continue;
						case 2:
							goto IL_0335;
						case 3:
							goto IL_053B;
						case 4:
							goto IL_0A28;
						case 5:
							goto IL_07DD;
						case 6:
							if (((string)this.encSpec.bms.getCompDef(compIdx)).Equals(PdfNamedAction.b("\ueb83\ue885", num)))
							{
								num6 = 43;
								continue;
							}
							goto IL_0903;
						case 7:
							goto IL_05DD;
						case 8:
							goto IL_09B8;
						case 9:
							goto IL_07B4;
						case 10:
							num7 |= StdEntropyCoderOptions.OPT_VERT_STR_CAUSAL;
							num6 = 54;
							continue;
						case 11:
							if (flag)
							{
								num6 = 64;
								continue;
							}
							return;
						case 12:
							goto IL_076C;
						case 13:
							goto IL_0335;
						case 14:
							goto IL_06B7;
						case 15:
							if (((string)this.encSpec.bms.getTileCompVal(tileIdx, compIdx)).Equals(PdfNamedAction.b("\ueb83\ue885", num)))
							{
								num6 = 72;
								continue;
							}
							goto IL_0642;
						case 16:
							if (((string)this.encSpec.sss.getCompDef(compIdx)).Equals(PdfNamedAction.b("\ueb83\ue885", num)))
							{
								num6 = 71;
								continue;
							}
							goto IL_057B;
						case 17:
							goto IL_057B;
						case 18:
							if (((string)this.encSpec.rts.getCompDef(compIdx)).Equals(PdfNamedAction.b("\ueb83\ue885", num)))
							{
								num6 = 36;
								continue;
							}
							goto IL_07DD;
						case 19:
							return;
						case 20:
							num7 |= StdEntropyCoderOptions.OPT_RESET_MQ;
							num6 = 53;
							continue;
						case 21:
							if (flag)
							{
								num6 = 69;
								continue;
							}
							goto IL_042E;
						case 22:
							if (((string)this.encSpec.rts.getTileCompVal(tileIdx, compIdx)).Equals(PdfNamedAction.b("\ueb83\ue885", num)))
							{
								num6 = 59;
								continue;
							}
							goto IL_048E;
						case 23:
							num7 |= StdEntropyCoderOptions.OPT_SEG_SYMBOLS;
							num6 = 35;
							continue;
						case 24:
							if (mh)
							{
								num6 = 58;
								continue;
							}
							num6 = 15;
							continue;
						case 25:
							num7 |= StdEntropyCoderOptions.OPT_VERT_STR_CAUSAL;
							num6 = 76;
							continue;
						case 26:
							if (mh)
							{
								num6 = 1;
								continue;
							}
							num7 = this.encSpec.cblks.getCBlkWidth(3, tileIdx, compIdx);
							this.hbuf.Write((byte)(MathUtil.log2(num7) - 2));
							num7 = this.encSpec.cblks.getCBlkHeight(3, tileIdx, compIdx);
							this.hbuf.Write((byte)(MathUtil.log2(num7) - 2));
							num6 = 61;
							continue;
						case 27:
							goto IL_07B4;
						case 28:
							goto IL_053B;
						case 29:
						{
							num2 = (int)this.encSpec.dls.getCompDef(compIdx);
							num4 = this.encSpec.pss.getPPX(-1, compIdx, num2);
							num5 = this.encSpec.pss.getPPY(-1, compIdx, num2);
							Progression[] array = (Progression[])this.encSpec.pocs.getCompDef(compIdx);
							num6 = 9;
							continue;
						}
						case 30:
							goto IL_048E;
						case 31:
							goto IL_05AB;
						case 32:
							goto IL_0A28;
						case 33:
							goto IL_09EB;
						case 34:
							num6 = 42;
							continue;
						case 35:
							goto IL_057B;
						case 36:
							num7 |= StdEntropyCoderOptions.OPT_TERM_PASS;
							num6 = 5;
							continue;
						case 37:
							goto IL_0642;
						case 38:
							if (((string)this.encSpec.sss.getTileCompVal(tileIdx, compIdx)).Equals(PdfNamedAction.b("\ueb83\ue885", num)))
							{
								num6 = 23;
								continue;
							}
							goto IL_057B;
						case 39:
							if (num8 < 0)
							{
								num6 = 19;
								continue;
							}
							num6 = 79;
							continue;
						case 40:
							if (((string)this.encSpec.tts.getTileCompVal(tileIdx, compIdx)).Equals(PdfNamedAction.b("\uf483\uf485\ued87\uee89\ue58b\ued8d\ue48f", num)))
							{
								num6 = 70;
								continue;
							}
							goto IL_05DD;
						case 41:
							if (((string)this.encSpec.mqrs.getTileCompVal(tileIdx, compIdx)).Equals(PdfNamedAction.b("\ueb83\ue885", num)))
							{
								num6 = 20;
								continue;
							}
							goto IL_0AAC;
						case 42:
							if (num5 != 65535)
							{
								num6 = 51;
								continue;
							}
							flag = false;
							num6 = 32;
							continue;
						case 43:
							num7 |= StdEntropyCoderOptions.OPT_BYPASS;
							num6 = 74;
							continue;
						case 44:
							num7 |= StdEntropyCoderOptions.OPT_RESET_MQ;
							num6 = 12;
							continue;
						case 45:
						{
							ArrayList[] array2;
							num7 = (int)array2[1][array2[1].Count - 1];
							num6 = 2;
							continue;
						}
						case 46:
							goto IL_0BF0;
						case 47:
						{
							ArrayList[] array2;
							if (num8 >= array2[0].Count)
							{
								num6 = 63;
								continue;
							}
							num7 = (int)array2[0][num8];
							num6 = 0;
							continue;
						}
						case 48:
							if (((string)this.encSpec.css.getCompDef(compIdx)).Equals(PdfNamedAction.b("\ueb83\ue885", num)))
							{
								num6 = 10;
								continue;
							}
							goto IL_0A4B;
						case 49:
							this.hbuf.Write((byte)compIdx);
							num6 = 3;
							continue;
						case 50:
							num7 |= StdEntropyCoderOptions.OPT_PRED_TERM;
							num6 = 14;
							continue;
						case 51:
							goto IL_0A18;
						case 52:
							goto IL_01A5;
						case 53:
							goto IL_0AAC;
						case 54:
							goto IL_0A4B;
						case 55:
						{
							AnWTFilter[][] array3 = (AnWTFilter[][])this.encSpec.wfs.getCompDef(compIdx);
							this.hbuf.Write((byte)array3[0][0].FilterType);
							num6 = 62;
							continue;
						}
						case 56:
						{
							ArrayList[] array2 = (ArrayList[])this.encSpec.pss.getCompDef(compIdx);
							num6 = 81;
							continue;
						}
						case 57:
							goto IL_01A5;
						case 58:
							num6 = 6;
							continue;
						case 59:
							num7 |= StdEntropyCoderOptions.OPT_TERM_PASS;
							num6 = 30;
							continue;
						case 60:
						{
							int num9 = 8 + ((this.ᜃ < 257) ? 1 : 2) + num3;
							this.hbuf.Write((short)num9);
							num6 = 77;
							continue;
						}
						case 61:
							goto IL_0310;
						case 62:
							goto IL_0BF0;
						case 63:
						{
							ArrayList[] array2;
							num7 = (int)array2[0][array2[0].Count - 1];
							num6 = 8;
							continue;
						}
						case 64:
						{
							ArrayList[] array2 = null;
							num6 = 75;
							continue;
						}
						case 65:
							num3 = num2 + 1;
							num6 = 31;
							continue;
						case 66:
						{
							if (mh)
							{
								num6 = 29;
								continue;
							}
							num2 = (int)this.encSpec.dls.getTileCompVal(tileIdx, compIdx);
							num4 = this.encSpec.pss.getPPX(tileIdx, compIdx, num2);
							num5 = this.encSpec.pss.getPPY(tileIdx, compIdx, num2);
							Progression[] array4 = (Progression[])this.encSpec.pocs.getTileCompVal(tileIdx, compIdx);
							num6 = 27;
							continue;
						}
						case 67:
							if (((string)this.encSpec.css.getTileCompVal(tileIdx, compIdx)).Equals(PdfNamedAction.b("\ueb83\ue885", num)))
							{
								num6 = 25;
								continue;
							}
							goto IL_0C3B;
						case 68:
							if (((string)this.encSpec.mqrs.getCompDef(compIdx)).ToUpper().Equals(PdfNamedAction.b("\ueb83\ue885", num).ToUpper()))
							{
								num6 = 44;
								continue;
							}
							goto IL_076C;
						case 69:
							num7 = 1;
							num6 = 78;
							continue;
						case 70:
							num7 |= StdEntropyCoderOptions.OPT_PRED_TERM;
							if (true)
							{
							}
							num6 = 7;
							continue;
						case 71:
							num7 |= StdEntropyCoderOptions.OPT_SEG_SYMBOLS;
							num6 = 17;
							continue;
						case 72:
							num7 |= StdEntropyCoderOptions.OPT_BYPASS;
							num6 = 37;
							continue;
						case 73:
							if (((string)this.encSpec.tts.getCompDef(compIdx)).Equals(PdfNamedAction.b("\uf483\uf485\ued87\uee89\ue58b\ued8d\ue48f", num)))
							{
								num6 = 50;
								continue;
							}
							goto IL_06B7;
						case 74:
							goto IL_0903;
						case 75:
						{
							if (mh)
							{
								num6 = 56;
								continue;
							}
							ArrayList[] array2 = (ArrayList[])this.encSpec.pss.getTileCompVal(tileIdx, compIdx);
							num6 = 33;
							continue;
						}
						case 76:
							goto IL_0C3B;
						case 77:
							if (this.ᜃ < 257)
							{
								num6 = 49;
								continue;
							}
							this.hbuf.Write((short)compIdx);
							num6 = 28;
							continue;
						case 78:
							goto IL_042E;
						case 79:
						{
							ArrayList[] array2;
							if (num8 >= array2[1].Count)
							{
								num6 = 45;
								continue;
							}
							num7 = (int)array2[1][num8];
							num6 = 13;
							continue;
						}
						case 80:
							IL_0536:
							goto IL_0310;
						case 81:
							goto IL_09EB;
						case 82:
							if (flag)
							{
								num6 = 65;
								continue;
							}
							goto IL_05AB;
						case 83:
							if (num4 == 65535)
							{
								num6 = 34;
								continue;
							}
							goto IL_0A18;
						case 84:
						{
							if (mh)
							{
								num6 = 55;
								continue;
							}
							AnWTFilter[][] array3 = (AnWTFilter[][])this.encSpec.wfs.getTileCompVal(tileIdx, compIdx);
							this.hbuf.Write((byte)array3[0][0].FilterType);
							num6 = 46;
							continue;
						}
						}
						break;
						IL_01A5:
						num6 = 39;
						continue;
						IL_0310:
						num7 = 0;
						num6 = 24;
						continue;
						IL_0903:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0536;
						default:
							if (false)
							{
							}
							num6 = 68;
							continue;
						}
						IL_0335:
						int num10 = (MathUtil.log2(num7) << 4) & 240;
						num6 = 47;
						continue;
						IL_042E:
						this.hbuf.Write((byte)num7);
						this.hbuf.Write((byte)num2);
						num6 = 26;
						continue;
						IL_048E:
						num6 = 67;
						continue;
						IL_053B:
						num7 = 0;
						num6 = 21;
						continue;
						IL_057B:
						this.hbuf.Write((byte)num7);
						num6 = 84;
						continue;
						IL_05AB:
						this.hbuf.Write(-173);
						num6 = 60;
						continue;
						IL_05DD:
						num6 = 38;
						continue;
						IL_0642:
						num6 = 41;
						continue;
						IL_06B7:
						num6 = 16;
						continue;
						IL_076C:
						num6 = 18;
						continue;
						IL_07B4:
						num6 = 83;
						continue;
						IL_07DD:
						num6 = 48;
						continue;
						IL_09B8:
						int num11 = MathUtil.log2(num7) & 15;
						this.hbuf.Write((byte)(num10 | num11));
						num8--;
						num6 = 57;
						continue;
						IL_09EB:
						num8 = num2;
						num6 = 52;
						continue;
						IL_0A18:
						flag = true;
						num6 = 4;
						continue;
						IL_0A28:
						num6 = 82;
						continue;
						IL_0A4B:
						num6 = 73;
						continue;
						IL_0AAC:
						num6 = 22;
						continue;
						IL_0BF0:
						num6 = 11;
						continue;
						IL_0C3B:
						num6 = 40;
					}
				}
				return;
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x0004108C File Offset: 0x0004008C
		protected internal virtual void writeMainQCD()
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				float num2;
				SubbandAn subbandAn2;
				SubbandAn anSubbandTree;
				float num19;
				for (;;)
				{
					string text = (string)this.encSpec.qts.getDefault();
					num2 = (float)this.encSpec.qsss.getDefault();
					int num3 = (int)this.encSpec.gbs.getDefault();
					bool flag = text.Equals(PdfNamedAction.b("\uec87\uef89ﺋ\ue78d\ue68f\uf791\uf093", num));
					bool flag2 = text.Equals(PdfNamedAction.b("慎\uef89懲\ueb8d\ue28f\ue191ﶓ\uf495\uf497ﾙ", num));
					int num4 = (int)this.encSpec.dls.getDefault();
					int numTiles = this.dwt.getNumTiles();
					int numComps = this.dwt.NumComps;
					int[] array = new int[2];
					bool flag3 = true;
					int num5 = 0;
					int num6 = 2;
					for (;;)
					{
						int num7;
						int num14;
						int num17;
						int num18;
						switch (num6)
						{
						case 0:
							goto IL_040D;
						case 1:
							num6 = 45;
							continue;
						case 2:
							goto IL_046A;
						case 3:
							goto IL_05B2;
						case 4:
							num7 = 1;
							goto IL_07B0;
						case 5:
						{
							SubbandAn subbandAn;
							if (subbandAn == null)
							{
								num6 = 20;
								continue;
							}
							int num8 = this.ᜁ + subbandAn.anGainExp;
							this.hbuf.Write((byte)(num8 << 3));
							subbandAn = (SubbandAn)subbandAn.nextSubband();
							num6 = 44;
							continue;
						}
						case 6:
							goto IL_06F7;
						case 7:
							num6 = 14;
							continue;
						case 8:
							goto IL_01CF;
						case 9:
						{
							int num9;
							if (num9 > num4)
							{
								num6 = 57;
								continue;
							}
							SubbandAn subbandAn = subbandAn2;
							num6 = 6;
							continue;
						}
						case 10:
							num7 = 0;
							goto IL_07B0;
						case 11:
							num6 = 49;
							continue;
						case 12:
							num7 = 2;
							goto IL_07B0;
						case 13:
						{
							int num10;
							switch (num10)
							{
							case 0:
							{
								subbandAn2 = anSubbandTree;
								subbandAn2 = (SubbandAn)subbandAn2.getSubbandByIdx(0, 0);
								int num11 = 0;
								num6 = 41;
								continue;
							}
							case 1:
								goto IL_052C;
							case 2:
							{
								subbandAn2 = anSubbandTree;
								subbandAn2 = (SubbandAn)subbandAn2.getSubbandByIdx(0, 0);
								int num9 = 0;
								num6 = 34;
								continue;
							}
							default:
								num6 = 11;
								continue;
							}
							break;
						}
						case 14:
							if (!flag)
							{
								num6 = 16;
								continue;
							}
							num6 = 4;
							continue;
						case 15:
							num6 = 46;
							continue;
						case 16:
							num6 = 12;
							continue;
						case 17:
							goto IL_05EF;
						case 18:
							if (num5 < numTiles)
							{
								num6 = 1;
								continue;
							}
							goto IL_05EF;
						case 19:
						{
							string text2;
							if (text2.Equals(text))
							{
								num6 = 40;
								continue;
							}
							goto IL_01CF;
						}
						case 20:
						{
							subbandAn2 = (SubbandAn)subbandAn2.NextResLevel;
							int num11;
							num11++;
							num6 = 35;
							continue;
						}
						case 21:
							goto IL_05B2;
						case 22:
						{
							int num13;
							int num12 = 3 + (flag2 ? num13 : (2 * num13));
							this.hbuf.Write((short)num12);
							this.hbuf.Write((byte)(num14 + (num3 << 5)));
							int num10 = num14;
							num6 = 13;
							continue;
						}
						case 23:
							goto IL_026E;
						case 24:
							return;
						case 25:
							if (!flag2)
							{
								num6 = 7;
								continue;
							}
							num6 = 10;
							continue;
						case 26:
							goto IL_0564;
						case 27:
							goto IL_07AB;
						case 28:
							goto IL_0490;
						case 29:
							goto IL_046A;
						case 30:
						{
							int num15;
							if (num15 == num4)
							{
								num6 = 52;
								continue;
							}
							goto IL_01CF;
						}
						case 31:
							if (flag3)
							{
								num6 = 54;
								continue;
							}
							anSubbandTree = this.dwt.getAnSubbandTree(array[0], array[1]);
							this.ᜁ = this.dwt.getNomRangeBits(array[1]);
							num6 = 25;
							continue;
						case 32:
							goto IL_06F7;
						case 33:
						{
							subbandAn2 = (SubbandAn)subbandAn2.NextResLevel;
							int num16;
							num16++;
							num6 = 21;
							continue;
						}
						case 34:
							goto IL_0564;
						case 35:
							goto IL_0365;
						case 36:
							goto IL_040D;
						case 37:
							goto IL_033F;
						case 38:
						{
							SubbandAn subbandAn;
							if (subbandAn == null)
							{
								num6 = 33;
								continue;
							}
							int num13;
							num13++;
							subbandAn = (SubbandAn)subbandAn.nextSubband();
							num6 = 36;
							continue;
						}
						case 39:
							num6 = 27;
							continue;
						case 40:
							array[0] = num5;
							array[1] = num17;
							flag3 = false;
							num6 = 8;
							continue;
						case 41:
							goto IL_0365;
						case 42:
							switch (num18)
							{
							case 0:
							case 2:
							{
								int num13 = 0;
								subbandAn2 = anSubbandTree;
								subbandAn2 = (SubbandAn)subbandAn2.getSubbandByIdx(0, 0);
								int num16 = 0;
								num6 = 3;
								continue;
							}
							case 1:
							{
								int num13 = 1;
								num6 = 23;
								continue;
							}
							default:
								num6 = 39;
								continue;
							}
							break;
						case 43:
						{
							SubbandAn subbandAn;
							if (subbandAn == null)
							{
								num6 = 56;
								continue;
							}
							num19 = num2 / (subbandAn.l2Norm * (float)(1 << subbandAn.anGainExp));
							this.hbuf.Write((short)StdQuantizer.convertToExpMantissa(num19));
							subbandAn = (SubbandAn)subbandAn.nextSubband();
							num6 = 32;
							continue;
						}
						case 44:
							goto IL_0490;
						case 45:
							if (!flag3)
							{
								num6 = 17;
								continue;
							}
							num17 = 0;
							num6 = 37;
							continue;
						case 46:
							goto IL_026E;
						case 47:
							goto IL_033F;
						case 48:
						{
							if (!flag3)
							{
								num6 = 55;
								continue;
							}
							int num15 = (int)this.encSpec.dls.getTileCompVal(num5, num17);
							string text2 = (string)this.encSpec.qts.getTileCompVal(num5, num17);
							num6 = 30;
							continue;
						}
						case 49:
							goto IL_04F2;
						case 50:
							num6 = 48;
							continue;
						case 51:
							if (num17 < numComps)
							{
								num6 = 50;
								continue;
							}
							goto IL_0586;
						case 52:
							num6 = 19;
							continue;
						case 53:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_05C6;
							default:
							{
								if (false)
								{
								}
								int num11;
								if (num11 > num4)
								{
									num6 = 24;
									continue;
								}
								SubbandAn subbandAn = subbandAn2;
								num6 = 28;
								continue;
							}
							}
							break;
						case 54:
							goto IL_060B;
						case 55:
							goto IL_0586;
						case 56:
						{
							subbandAn2 = (SubbandAn)subbandAn2.NextResLevel;
							int num9;
							num9++;
							num6 = 26;
							continue;
						}
						case 57:
							return;
						case 58:
						{
							int num16;
							if (num16 > num4)
							{
								goto IL_05C6;
							}
							if (true)
							{
							}
							SubbandAn subbandAn = subbandAn2;
							num6 = 0;
							continue;
						}
						}
						break;
						IL_01CF:
						num17++;
						num6 = 47;
						continue;
						IL_026E:
						num6 = 22;
						continue;
						IL_033F:
						num6 = 51;
						continue;
						IL_0365:
						num6 = 53;
						continue;
						IL_040D:
						num6 = 38;
						continue;
						IL_046A:
						num6 = 18;
						continue;
						IL_0490:
						num6 = 5;
						continue;
						IL_0564:
						num6 = 9;
						continue;
						IL_0586:
						num5++;
						num6 = 29;
						continue;
						IL_05B2:
						num6 = 58;
						continue;
						IL_05C6:
						num6 = 15;
						continue;
						IL_05EF:
						num6 = 31;
						continue;
						IL_06F7:
						num6 = 43;
						continue;
						IL_07B0:
						num14 = num7;
						this.hbuf.Write(-164);
						num18 = num14;
						num6 = 42;
					}
				}
				return;
				IL_04F2:
				throw new ApplicationException(PdfNamedAction.b("솇\ue489\uf88b\ueb8d\ue28fﲑ\uf593歹뢗킙횛겝邟銡钣蚥춧\ud8a9\udeab솭슯", num));
				IL_052C:
				subbandAn2 = anSubbandTree;
				subbandAn2 = (SubbandAn)subbandAn2.getSubbandByIdx(0, 0);
				num19 = num2 / (float)(1 << subbandAn2.level);
				this.hbuf.Write((short)StdQuantizer.convertToExpMantissa(num19));
				return;
				IL_060B:
				throw new ApplicationException(PdfNamedAction.b("첇\uef89\uea8b\uef8d\ue58fﺑ\ue093뚕\uea97ﾙ\uec9b\uec9d얟톡솣좥\udca7쮩\ud8ab잭욯ힱ钳킵ힷ좹鲻쾽떿ꏁ\uaac3닅ꇇ냉귋뫍맏뷑뫓\uf6d5곗ꏙ곛믝샟싡藣裥賧쫩苫鯭鷯郱釳蓵\ud8f7闹髻\udefd擿朁會椅攇稉挋納礏昑紓礕瘗㨙瀛笝嘟䜡䠣唥\u0827䐩䌫娭\u102f吱嬳䌵嘷帹᰻ḽ⤿ⱁ摃⭅⥇⍉≋湍ŏᅑၓ癕㕗㭙⹛㕝՟ၡ䑣ᕥ൧൩ū୭ṯٱ婳噵ⅷᕹॻ幽\ue87f\ue381\uf283\ue385ꢇ\uec89\ue38bﮍﺏ\uf691뒓\uf795뢗킙횛겝邟銡钣蚥쪧\udfa9쮫肭", num));
				IL_07AB:
				throw new ApplicationException(PdfNamedAction.b("솇\ue489\uf88b\ueb8d\ue28fﲑ\uf593歹뢗킙횛겝邟銡钣蚥춧\ud8a9\udeab솭슯", num));
			}
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000418F8 File Offset: 0x000408F8
		protected internal virtual void writeMainQCC(int compIdx)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				float num3;
				SubbandAn subbandAn2;
				SubbandAn anSubbandTree;
				float num14;
				for (;;)
				{
					int num2 = 0;
					int nomRangeBits = this.dwt.getNomRangeBits(compIdx);
					string text = (string)this.encSpec.qts.getCompDef(compIdx);
					num3 = (float)this.encSpec.qsss.getCompDef(compIdx);
					int num4 = (int)this.encSpec.gbs.getCompDef(compIdx);
					bool flag = text.Equals(PdfNamedAction.b("慎\uef89懲\ueb8d\ue28f\ue191ﶓ\uf495\uf497ﾙ", num));
					bool flag2 = text.Equals(PdfNamedAction.b("\uec87\uef89ﺋ\ue78d\ue68f\uf791\uf093", num));
					int num5 = (int)this.encSpec.dls.getCompDef(compIdx);
					int numTiles = this.dwt.getNumTiles();
					int numComps = this.dwt.NumComps;
					bool flag3 = true;
					int num6 = 0;
					int num7 = 23;
					for (;;)
					{
						int num10;
						int num12;
						int num13;
						int num16;
						int num17;
						switch (num7)
						{
						case 0:
						{
							int num8;
							if (num8 > num5)
							{
								num7 = 10;
								continue;
							}
							SubbandAn subbandAn = subbandAn2;
							num7 = 66;
							continue;
						}
						case 1:
							num7 = 28;
							continue;
						case 2:
						{
							int num9;
							if (num9 > num5)
							{
								num7 = 9;
								continue;
							}
							SubbandAn subbandAn = subbandAn2;
							num7 = 45;
							continue;
						}
						case 3:
							num7 = 59;
							continue;
						case 4:
							goto IL_047C;
						case 5:
							if (flag2)
							{
								num7 = 65;
								continue;
							}
							num10 = 2;
							num7 = 6;
							continue;
						case 6:
							goto IL_088B;
						case 7:
						{
							int num11;
							if (num11 == num5)
							{
								num7 = 30;
								continue;
							}
							goto IL_0376;
						}
						case 8:
							if (this.ᜃ < 257)
							{
								num7 = 16;
								continue;
							}
							this.hbuf.Write((short)compIdx);
							num7 = 52;
							continue;
						case 9:
							num7 = 47;
							continue;
						case 10:
							goto IL_0321;
						case 11:
							goto IL_088B;
						case 12:
							goto IL_07E7;
						case 13:
							goto IL_0907;
						case 14:
							num10 = 0;
							num7 = 39;
							continue;
						case 15:
							if (flag)
							{
								num7 = 14;
								continue;
							}
							num7 = 5;
							continue;
						case 16:
							this.hbuf.Write((byte)compIdx);
							num7 = 34;
							continue;
						case 17:
							goto IL_0376;
						case 18:
							num2 = num6;
							flag3 = false;
							num7 = 17;
							continue;
						case 19:
						{
							subbandAn2 = (SubbandAn)subbandAn2.NextResLevel;
							int num9;
							num9++;
							num7 = 12;
							continue;
						}
						case 20:
							switch (num12)
							{
							case 0:
							case 2:
								num13 = 0;
								subbandAn2 = anSubbandTree;
								num5 = subbandAn2.resLvl;
								subbandAn2 = (SubbandAn)subbandAn2.getSubbandByIdx(0, 0);
								num7 = 58;
								continue;
							case 1:
								goto IL_038D;
							default:
								num7 = 48;
								continue;
							}
							break;
						case 21:
							num7 = 50;
							continue;
						case 22:
							goto IL_0907;
						case 23:
							goto IL_0868;
						case 24:
							goto IL_026E;
						case 25:
						{
							SubbandAn subbandAn;
							if (subbandAn == null)
							{
								num7 = 57;
								continue;
							}
							num14 = num3 / (subbandAn.l2Norm * (float)(1 << subbandAn.anGainExp));
							this.hbuf.Write((short)StdQuantizer.convertToExpMantissa(num14));
							subbandAn = (SubbandAn)subbandAn.nextSubband();
							num7 = 4;
							continue;
						}
						case 26:
						{
							SubbandAn subbandAn;
							if (subbandAn == null)
							{
								num7 = 44;
								continue;
							}
							int num15 = nomRangeBits + subbandAn.anGainExp;
							this.hbuf.Write((byte)(num15 << 3));
							subbandAn = (SubbandAn)subbandAn.nextSubband();
							num7 = 38;
							continue;
						}
						case 27:
							goto IL_03D3;
						case 28:
							if (!flag3)
							{
								num7 = 33;
								continue;
							}
							num16 = 0;
							num7 = 29;
							continue;
						case 29:
							goto IL_026E;
						case 30:
							num7 = 56;
							continue;
						case 31:
							if (subbandAn2.resLvl == 0)
							{
								num7 = 61;
								continue;
							}
							subbandAn2 = subbandAn2.subb_LL;
							num7 = 64;
							continue;
						case 32:
							switch (num17)
							{
							case 0:
							{
								subbandAn2 = anSubbandTree;
								subbandAn2 = (SubbandAn)subbandAn2.getSubbandByIdx(0, 0);
								int num18 = 0;
								num7 = 22;
								continue;
							}
							case 1:
								goto IL_0657;
							case 2:
							{
								subbandAn2 = anSubbandTree;
								num5 = subbandAn2.resLvl;
								subbandAn2 = (SubbandAn)subbandAn2.getSubbandByIdx(0, 0);
								int num8 = 0;
								num7 = 35;
								continue;
							}
							default:
								num7 = 3;
								continue;
							}
							break;
						case 33:
							goto IL_03B4;
						case 34:
							goto IL_0586;
						case 35:
							goto IL_0304;
						case 36:
							goto IL_07A4;
						case 37:
							return;
						case 38:
							goto IL_080C;
						case 39:
							goto IL_088B;
						case 40:
							goto IL_02B9;
						case 41:
							goto IL_0868;
						case 42:
							if (num6 < numTiles)
							{
								num7 = 1;
								continue;
							}
							goto IL_03B4;
						case 43:
							goto IL_0774;
						case 44:
						{
							subbandAn2 = (SubbandAn)subbandAn2.NextResLevel;
							int num18;
							num18++;
							num7 = 13;
							continue;
						}
						case 45:
							goto IL_0774;
						case 46:
						{
							int num18;
							if (num18 > num5)
							{
								num7 = 37;
								continue;
							}
							SubbandAn subbandAn = subbandAn2;
							num7 = 54;
							continue;
						}
						case 47:
							goto IL_02B9;
						case 48:
							num7 = 36;
							continue;
						case 49:
						{
							int num19 = 3 + ((this.ᜃ < 257) ? 1 : 2) + (flag ? num13 : (2 * num13));
							this.hbuf.Write((short)num19);
							num7 = 8;
							continue;
						}
						case 50:
						{
							if (!flag3)
							{
								num7 = 62;
								continue;
							}
							int num11 = (int)this.encSpec.dls.getTileCompVal(num6, num16);
							string text2 = (string)this.encSpec.qts.getTileCompVal(num6, num16);
							num7 = 7;
							continue;
						}
						case 51:
						{
							SubbandAn subbandAn;
							if (subbandAn == null)
							{
								num7 = 19;
								continue;
							}
							num13++;
							subbandAn = (SubbandAn)subbandAn.nextSubband();
							num7 = 43;
							continue;
						}
						case 52:
							goto IL_0586;
						case 53:
							goto IL_07E7;
						case 54:
							goto IL_080C;
						case 55:
							if (num16 < numComps)
							{
								num7 = 21;
								continue;
							}
							goto IL_02D8;
						case 56:
						{
							string text2;
							if (text2.Equals(text))
							{
								num7 = 18;
								continue;
							}
							goto IL_0376;
						}
						case 57:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_038D;
							default:
							{
								if (false)
								{
								}
								subbandAn2 = (SubbandAn)subbandAn2.NextResLevel;
								int num8;
								num8++;
								num7 = 60;
								continue;
							}
							}
							break;
						case 58:
							goto IL_08CE;
						case 59:
							goto IL_095D;
						case 60:
							goto IL_0304;
						case 61:
						{
							int num9 = 0;
							num7 = 53;
							continue;
						}
						case 62:
							goto IL_02D8;
						case 63:
							if (flag3)
							{
								num7 = 27;
								continue;
							}
							anSubbandTree = this.dwt.getAnSubbandTree(num2, compIdx);
							num7 = 15;
							continue;
						case 64:
							goto IL_08CE;
						case 65:
							num10 = 1;
							num7 = 11;
							continue;
						case 66:
							goto IL_047C;
						}
						break;
						IL_026E:
						num7 = 55;
						continue;
						IL_02B9:
						num7 = 49;
						continue;
						IL_02D8:
						num6++;
						num7 = 41;
						continue;
						IL_0304:
						num7 = 0;
						continue;
						IL_0376:
						num16++;
						num7 = 24;
						continue;
						IL_038D:
						num13 = 1;
						num7 = 40;
						continue;
						IL_03B4:
						num7 = 63;
						continue;
						IL_047C:
						num7 = 25;
						continue;
						IL_0586:
						this.hbuf.Write((byte)(num10 + (num4 << 5)));
						num17 = num10;
						num7 = 32;
						continue;
						IL_0774:
						num7 = 51;
						continue;
						IL_07E7:
						num7 = 2;
						continue;
						IL_080C:
						num7 = 26;
						continue;
						IL_0868:
						num7 = 42;
						continue;
						IL_088B:
						this.hbuf.Write(-163);
						num12 = num10;
						num7 = 20;
						continue;
						IL_08CE:
						num7 = 31;
						continue;
						IL_0907:
						num7 = 46;
					}
				}
				IL_0321:
				if (true)
				{
				}
				return;
				IL_03D3:
				throw new ApplicationException(PdfNamedAction.b("첇\uef89\uea8b\uef8d\ue58fﺑ\ue093뚕\uea97ﾙ\uec9b\uec9d얟톡솣좥\udca7쮩\ud8ab잭욯ힱ钳킵ힷ좹鲻쾽떿ꏁ\uaac3닅ꇇ냉귋뫍맏뷑뫓\uf6d5곗ꏙ곛믝샟싡藣裥賧쫩苫鯭鷯郱釳蓵\ud8f7闹髻\udefd擿朁會椅攇稉挋納礏昑紓礕瘗㨙瀛笝嘟䜡䠣唥\u0827䐩䌫娭\u102f吱嬳䌵嘷帹᰻ḽ⤿ⱁ摃⭅⥇⍉≋湍ŏᅑ\u1753癕灗㥙慛", num) + compIdx + PdfNamedAction.b("ꆇꪉ\ue18b\uef8d\ue28f撚\uf193\ue495뢗\ue999鍊劣춟잡쪣튥蚧誩\uf5ab솭얯銱\udcb3ힵ캷\udfb9鲻\ud8bd꾿럁\uaac3ꋅ\ue8c7ꯉ\ueccb蓍髏\ue0d1\ue4d3\ue6d5\ue8d7龎뻛ꯝ蟟쳡", num));
				IL_0657:
				subbandAn2 = anSubbandTree;
				subbandAn2 = (SubbandAn)subbandAn2.getSubbandByIdx(0, 0);
				num14 = num3 / (float)(1 << subbandAn2.level);
				this.hbuf.Write((short)StdQuantizer.convertToExpMantissa(num14));
				return;
				IL_07A4:
				throw new ApplicationException(PdfNamedAction.b("솇\ue489\uf88b\ueb8d\ue28fﲑ\uf593歹뢗킙횛겝邟銡钣蚥춧\ud8a9\udeab솭슯", num));
				IL_095D:
				throw new ApplicationException(PdfNamedAction.b("솇\ue489\uf88b\ueb8d\ue28fﲑ\uf593歹뢗킙횛겝邟銡钣蚥춧\ud8a9\udeab솭슯", num));
			}
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0004227C File Offset: 0x0004127C
		protected internal virtual void writeTileQCD(int tIdx)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				float num2;
				SubbandAn subbandAn;
				SubbandAn anSubbandTree;
				float num19;
				for (;;)
				{
					string text = (string)this.encSpec.qts.getTileDef(tIdx);
					num2 = (float)this.encSpec.qsss.getTileDef(tIdx);
					int num3 = (int)this.encSpec.dls.getTileDef(tIdx);
					int numComps = this.dwt.NumComps;
					bool flag = true;
					int num4 = 0;
					int num5 = 0;
					int num6 = 27;
					for (;;)
					{
						int num10;
						int num15;
						int num17;
						switch (num6)
						{
						case 0:
							goto IL_0736;
						case 1:
						{
							subbandAn = (SubbandAn)subbandAn.NextResLevel;
							int num7;
							num7++;
							num6 = 41;
							continue;
						}
						case 2:
							num6 = 40;
							continue;
						case 3:
						{
							int num8;
							if (num8 > num3)
							{
								num6 = 20;
								continue;
							}
							SubbandAn subbandAn2 = subbandAn;
							num6 = 10;
							continue;
						}
						case 4:
							goto IL_066D;
						case 5:
							num4 = num5;
							flag = false;
							num6 = 19;
							continue;
						case 6:
							return;
						case 7:
							goto IL_05DD;
						case 8:
						{
							SubbandAn subbandAn2;
							if (subbandAn2 == null)
							{
								num6 = 1;
								continue;
							}
							int num9;
							num9++;
							subbandAn2 = (SubbandAn)subbandAn2.nextSubband();
							num6 = 32;
							continue;
						}
						case 9:
							goto IL_0702;
						case 10:
							goto IL_0234;
						case 11:
							num6 = 0;
							continue;
						case 12:
							switch (num10)
							{
							case 0:
							case 2:
							{
								int num9 = 0;
								subbandAn = anSubbandTree;
								subbandAn = (SubbandAn)subbandAn.getSubbandByIdx(0, 0);
								int num7 = 0;
								num6 = 22;
								continue;
							}
							case 1:
							{
								int num9 = 1;
								num6 = 36;
								continue;
							}
							default:
								num6 = 2;
								continue;
							}
							break;
						case 13:
						{
							if (flag)
							{
								num6 = 24;
								continue;
							}
							anSubbandTree = this.dwt.getAnSubbandTree(tIdx, num4);
							this.ᜂ = this.dwt.getNomRangeBits(num4);
							int num11 = (int)this.encSpec.gbs.getTileDef(tIdx);
							bool flag2 = text.Equals(PdfNamedAction.b("\uf590\uf692\ue794ﺖ\uef98ﺚ列", num));
							bool flag3 = text.Equals(PdfNamedAction.b("\ue390\uf692\ue394\uf296\ueb98\ue89a\uf49cﶞ춠욢", num));
							num6 = 26;
							continue;
						}
						case 14:
						{
							int num12;
							switch (num12)
							{
							case 0:
							{
								subbandAn = anSubbandTree;
								subbandAn = (SubbandAn)subbandAn.getSubbandByIdx(0, 0);
								int num13 = 0;
								num6 = 7;
								continue;
							}
							case 1:
								goto IL_01B7;
							case 2:
							{
								subbandAn = anSubbandTree;
								subbandAn = (SubbandAn)subbandAn.getSubbandByIdx(0, 0);
								int num8 = 0;
								num6 = 50;
								continue;
							}
							default:
								num6 = 11;
								continue;
							}
							break;
						}
						case 15:
						{
							int num14;
							if (num14 == num3)
							{
								num6 = 44;
								continue;
							}
							goto IL_0644;
						}
						case 16:
							num6 = 31;
							continue;
						case 17:
							num15 = 1;
							goto IL_0509;
						case 18:
							num6 = 34;
							continue;
						case 19:
							goto IL_0644;
						case 20:
							return;
						case 21:
							if (num5 < numComps)
							{
								num6 = 39;
								continue;
							}
							goto IL_0395;
						case 22:
							goto IL_0602;
						case 23:
							goto IL_0702;
						case 24:
							goto IL_03B4;
						case 25:
							goto IL_06AE;
						case 26:
						{
							if (true)
							{
							}
							bool flag3;
							if (!flag3)
							{
								num6 = 16;
								continue;
							}
							num6 = 37;
							continue;
						}
						case 27:
							goto IL_06D2;
						case 28:
						{
							int num9;
							bool flag3;
							int num16 = 3 + (flag3 ? num9 : (2 * num9));
							this.hbuf.Write((short)num16);
							int num11;
							this.hbuf.Write((byte)(num17 + (num11 << 5)));
							int num12 = num17;
							num6 = 14;
							continue;
						}
						case 29:
							goto IL_017A;
						case 30:
						{
							IL_01F7:
							if (!flag)
							{
								num6 = 46;
								continue;
							}
							int num14 = (int)this.encSpec.dls.getTileCompVal(tIdx, num5);
							string text2 = (string)this.encSpec.qts.getTileCompVal(tIdx, num5);
							num6 = 15;
							continue;
						}
						case 31:
						{
							bool flag2;
							if (!flag2)
							{
								num6 = 18;
								continue;
							}
							num6 = 17;
							continue;
						}
						case 32:
							goto IL_06AE;
						case 33:
							goto IL_0234;
						case 34:
							num15 = 2;
							goto IL_0509;
						case 35:
						{
							subbandAn = (SubbandAn)subbandAn.NextResLevel;
							int num13;
							num13++;
							num6 = 51;
							continue;
						}
						case 36:
							goto IL_017A;
						case 37:
							num15 = 0;
							goto IL_0509;
						case 38:
						{
							int num7;
							if (num7 > num3)
							{
								num6 = 43;
								continue;
							}
							SubbandAn subbandAn2 = subbandAn;
							num6 = 25;
							continue;
						}
						case 39:
							num6 = 30;
							continue;
						case 40:
							goto IL_04D6;
						case 41:
							goto IL_0602;
						case 42:
						{
							int num13;
							if (num13 > num3)
							{
								num6 = 6;
								continue;
							}
							SubbandAn subbandAn2 = subbandAn;
							num6 = 9;
							continue;
						}
						case 43:
							num6 = 29;
							continue;
						case 44:
							num6 = 49;
							continue;
						case 45:
						{
							SubbandAn subbandAn2;
							if (subbandAn2 == null)
							{
								num6 = 35;
								continue;
							}
							int num18 = this.ᜂ + subbandAn2.anGainExp;
							this.hbuf.Write((byte)(num18 << 3));
							subbandAn2 = (SubbandAn)subbandAn2.nextSubband();
							num6 = 23;
							continue;
						}
						case 46:
							goto IL_0395;
						case 47:
						{
							SubbandAn subbandAn2;
							if (subbandAn2 == null)
							{
								num6 = 48;
								continue;
							}
							num19 = num2 / (subbandAn2.l2Norm * (float)(1 << subbandAn2.anGainExp));
							this.hbuf.Write((short)StdQuantizer.convertToExpMantissa(num19));
							subbandAn2 = (SubbandAn)subbandAn2.nextSubband();
							num6 = 33;
							continue;
						}
						case 48:
						{
							subbandAn = (SubbandAn)subbandAn.NextResLevel;
							int num8;
							num8++;
							num6 = 4;
							continue;
						}
						case 49:
						{
							string text2;
							if (text2.Equals(text))
							{
								num6 = 5;
								continue;
							}
							goto IL_0644;
						}
						case 50:
							goto IL_066D;
						case 51:
							goto IL_05DD;
						case 52:
							goto IL_06D2;
						}
						break;
						IL_017A:
						num6 = 28;
						continue;
						IL_066D:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01F7;
						default:
							if (false)
							{
							}
							num6 = 3;
							continue;
						}
						IL_0234:
						num6 = 47;
						continue;
						IL_0395:
						num6 = 13;
						continue;
						IL_0509:
						num17 = num15;
						this.hbuf.Write(-164);
						num10 = num17;
						num6 = 12;
						continue;
						IL_05DD:
						num6 = 42;
						continue;
						IL_0602:
						num6 = 38;
						continue;
						IL_0644:
						num5++;
						num6 = 52;
						continue;
						IL_06AE:
						num6 = 8;
						continue;
						IL_06D2:
						num6 = 21;
						continue;
						IL_0702:
						num6 = 45;
					}
				}
				IL_01B7:
				subbandAn = anSubbandTree;
				subbandAn = (SubbandAn)subbandAn.getSubbandByIdx(0, 0);
				num19 = num2 / (float)(1 << subbandAn.level);
				this.hbuf.Write((short)StdQuantizer.convertToExpMantissa(num19));
				return;
				IL_03B4:
				throw new ApplicationException(PdfNamedAction.b("햐\uf692\uf394\uf696\uec98\uf79a\ue99c뾞펠욢햤햦첨\ud8aa좬솮얰튲솴\udeb6쾸\udeba鶼\ud9be껀뇂\ue5c4뛆볈\uaacaꏌ믎룐꧒듔ꏖ냘듚돜\uffde闠髢闤苦짨쯪賬臮闰폲鯴苶铸駺飼跾℀氂挄✆洈渊渌怎簐挒稔搖瀘漚琜瀞传\u0322䤤䈦弨个䄬尮ᄰ崲娴䌶\u1938崺刼䨾⽀❂敄杆⁈╊浌㭎㡐㽒ご睖ࡘᡚᥜ罞䥠ᝢ塤", num) + tIdx + PdfNamedAction.b("뢐뎒\uf894\uf696\ueb98\uf09a\uf89c\ued9e膠킢삤삦쒨캪쎬\udbae龰鎲\uecb4\ud8b6첸鮺햼\udebe럀ꛂ\ue5c4ꇆꛈ뻊ꏌꯎ\uf1d0닒\uf5d4鷖鏘\ue9da\ueddc\uefde퇠쏢蟤鋦軨엪", num));
				IL_04D6:
				throw new ApplicationException(PdfNamedAction.b("\ud890ﶒ\ue194\uf296\ueb98\uf59aﲜ\uf39e膠\ue9a2\uefa4閦馨鮪鶬辮풰솲잴\ud8b6쮸", num));
				IL_0736:
				throw new ApplicationException(PdfNamedAction.b("\ud890ﶒ\ue194\uf296\ueb98\uf59aﲜ\uf39e膠\ue9a2\uefa4閦馨鮪鶬辮풰솲잴\ud8b6쮸", num));
			}
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00042A3C File Offset: 0x00041A3C
		protected internal virtual void writeTileQCC(int t, int compIdx)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				SubbandAn anSubbandTree;
				float num2;
				SubbandAn subbandAn;
				float num8;
				for (;;)
				{
					anSubbandTree = this.dwt.getAnSubbandTree(t, compIdx);
					int nomRangeBits = this.dwt.getNomRangeBits(compIdx);
					string text = (string)this.encSpec.qts.getTileCompVal(t, compIdx);
					num2 = (float)this.encSpec.qsss.getTileCompVal(t, compIdx);
					int num3 = (int)this.encSpec.gbs.getTileCompVal(t, compIdx);
					bool flag = text.Equals(PdfNamedAction.b("力\ue88c年\uf490\ue192\ue694ﺖﮘ\uf79a\uf89c", num));
					bool flag2 = text.Equals(PdfNamedAction.b("\uef8a\ue88cﶎ\uf890\ue592\uf094\uf396", num));
					int num4 = (int)this.encSpec.dls.getTileCompVal(t, compIdx);
					int num5 = 19;
					for (;;)
					{
						SubbandAn subbandAn2;
						int num11;
						int num12;
						int num14;
						switch (num5)
						{
						case 0:
							goto IL_0361;
						case 1:
							goto IL_01FE;
						case 2:
							if (subbandAn.resLvl == 0)
							{
								num5 = 29;
								continue;
							}
							subbandAn = subbandAn.subb_LL;
							num5 = 47;
							continue;
						case 3:
						{
							int num6;
							if (num6 > num4)
							{
								num5 = 40;
								continue;
							}
							subbandAn2 = subbandAn;
							num5 = 37;
							continue;
						}
						case 4:
							goto IL_01FE;
						case 5:
							goto IL_03AD;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_04E1;
							default:
								goto IL_0260;
							}
							break;
						case 7:
							return;
						case 8:
							num5 = 6;
							continue;
						case 9:
						{
							subbandAn = (SubbandAn)subbandAn.NextResLevel;
							int num7;
							num7++;
							num5 = 46;
							continue;
						}
						case 10:
							goto IL_0557;
						case 11:
							if (subbandAn2 == null)
							{
								num5 = 9;
								continue;
							}
							num8 = num2 / (subbandAn2.l2Norm * (float)(1 << subbandAn2.anGainExp));
							this.hbuf.Write((short)StdQuantizer.convertToExpMantissa(num8));
							subbandAn2 = (SubbandAn)subbandAn2.nextSubband();
							num5 = 21;
							continue;
						case 12:
						{
							subbandAn = (SubbandAn)subbandAn.NextResLevel;
							int num9;
							num9++;
							num5 = 0;
							continue;
						}
						case 13:
							goto IL_02BD;
						case 14:
							goto IL_0323;
						case 15:
							this.hbuf.Write((byte)compIdx);
							num5 = 32;
							continue;
						case 16:
							goto IL_049C;
						case 17:
							goto IL_0361;
						case 18:
						{
							int num7;
							if (num7 > num4)
							{
								num5 = 7;
								continue;
							}
							subbandAn2 = subbandAn;
							num5 = 23;
							continue;
						}
						case 19:
							if (flag)
							{
								num5 = 27;
								continue;
							}
							num5 = 41;
							continue;
						case 20:
							goto IL_01FE;
						case 21:
							goto IL_0632;
						case 22:
						{
							int num9;
							if (num9 > num4)
							{
								num5 = 39;
								continue;
							}
							subbandAn2 = subbandAn;
							num5 = 24;
							continue;
						}
						case 23:
							goto IL_0632;
						case 24:
							goto IL_0323;
						case 25:
						{
							if (subbandAn2 == null)
							{
								num5 = 12;
								continue;
							}
							int num10;
							num10++;
							subbandAn2 = (SubbandAn)subbandAn2.nextSubband();
							num5 = 14;
							continue;
						}
						case 26:
						{
							subbandAn = (SubbandAn)subbandAn.NextResLevel;
							int num6;
							num6++;
							num5 = 28;
							continue;
						}
						case 27:
							num11 = 0;
							num5 = 4;
							continue;
						case 28:
							goto IL_0557;
						case 29:
						{
							int num9 = 0;
							num5 = 17;
							continue;
						}
						case 30:
							goto IL_044E;
						case 31:
							goto IL_0670;
						case 32:
							goto IL_044E;
						case 33:
							switch (num12)
							{
							case 0:
							case 2:
							{
								int num10 = 0;
								subbandAn = anSubbandTree;
								num4 = subbandAn.resLvl;
								subbandAn = (SubbandAn)subbandAn.getSubbandByIdx(0, 0);
								num5 = 13;
								continue;
							}
							case 1:
							{
								int num10 = 1;
								num5 = 38;
								continue;
							}
							default:
								num5 = 8;
								continue;
							}
							break;
						case 34:
							if (this.ᜃ < 257)
							{
								num5 = 15;
								continue;
							}
							this.hbuf.Write((short)compIdx);
							num5 = 30;
							continue;
						case 35:
							if (subbandAn2 == null)
							{
								num5 = 26;
								continue;
							}
							goto IL_04E1;
						case 36:
							num5 = 16;
							continue;
						case 37:
							goto IL_0519;
						case 38:
							goto IL_03AD;
						case 39:
							if (true)
							{
							}
							num5 = 5;
							continue;
						case 40:
							return;
						case 41:
							if (flag2)
							{
								num5 = 44;
								continue;
							}
							num11 = 2;
							num5 = 1;
							continue;
						case 42:
						{
							int num10;
							int num13 = 3 + ((this.ᜃ < 257) ? 1 : 2) + (flag ? num10 : (2 * num10));
							this.hbuf.Write((short)num13);
							num5 = 34;
							continue;
						}
						case 43:
							goto IL_0519;
						case 44:
							num11 = 1;
							num5 = 20;
							continue;
						case 45:
							switch (num14)
							{
							case 0:
							{
								subbandAn = anSubbandTree;
								subbandAn = (SubbandAn)subbandAn.getSubbandByIdx(0, 0);
								int num6 = 0;
								num5 = 10;
								continue;
							}
							case 1:
								goto IL_057A;
							case 2:
							{
								subbandAn = anSubbandTree;
								num4 = subbandAn.resLvl;
								subbandAn = (SubbandAn)subbandAn.getSubbandByIdx(0, 0);
								int num7 = 0;
								num5 = 31;
								continue;
							}
							default:
								num5 = 36;
								continue;
							}
							break;
						case 46:
							goto IL_0670;
						case 47:
							goto IL_02BD;
						}
						break;
						IL_01FE:
						this.hbuf.Write(-163);
						num12 = num11;
						num5 = 33;
						continue;
						IL_02BD:
						num5 = 2;
						continue;
						IL_0323:
						num5 = 25;
						continue;
						IL_0361:
						num5 = 22;
						continue;
						IL_03AD:
						num5 = 42;
						continue;
						IL_044E:
						this.hbuf.Write((byte)(num11 + (num3 << 5)));
						num14 = num11;
						num5 = 45;
						continue;
						IL_04E1:
						int num15 = nomRangeBits + subbandAn2.anGainExp;
						this.hbuf.Write((byte)(num15 << 3));
						subbandAn2 = (SubbandAn)subbandAn2.nextSubband();
						num5 = 43;
						continue;
						IL_0519:
						num5 = 35;
						continue;
						IL_0557:
						num5 = 3;
						continue;
						IL_0632:
						num5 = 11;
						continue;
						IL_0670:
						num5 = 18;
					}
				}
				IL_0260:
				if (false)
				{
				}
				throw new ApplicationException(PdfNamedAction.b("슊\ue38cﮎ\uf490\ue192ﮔ\uf696\uf598뮚힜햞鎠鎢閤鞦覨캪\udfac\uddae\udeb0솲", num));
				IL_049C:
				throw new ApplicationException(PdfNamedAction.b("슊\ue38cﮎ\uf490\ue192ﮔ\uf696\uf598뮚힜햞鎠鎢閤鞦覨캪\udfac\uddae\udeb0솲", num));
				IL_057A:
				subbandAn = anSubbandTree;
				subbandAn = (SubbandAn)subbandAn.getSubbandByIdx(0, 0);
				num8 = num2 / (float)(1 << subbandAn.level);
				this.hbuf.Write((short)StdQuantizer.convertToExpMantissa(num8));
				return;
			}
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000430F0 File Offset: 0x000420F0
		protected internal virtual void writePOC(bool mh, int tileIdx)
		{
			for (;;)
			{
				IL_0000:
				switch (0)
				{
				default:
					for (;;)
					{
						if (true)
						{
						}
						Progression[] array = null;
						int num = 17;
						for (;;)
						{
							int num2;
							int num3;
							int num4;
							int num5;
							switch (num)
							{
							case 0:
								goto IL_01A3;
							case 1:
								this.hbuf.Write((short)array[num2].ce);
								num = 4;
								continue;
							case 2:
								goto IL_009A;
							case 3:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0000;
								default:
									if (false)
									{
									}
									goto IL_0108;
								}
								break;
							case 4:
								goto IL_0210;
							case 5:
								goto IL_0108;
							case 6:
								if (num2 >= num3)
								{
									num = 12;
									continue;
								}
								this.hbuf.Write((byte)array[num2].rs);
								num = 18;
								continue;
							case 7:
								goto IL_0210;
							case 8:
								if (num4 == 2)
								{
									num = 1;
									continue;
								}
								this.hbuf.Write((byte)array[num2].ce);
								num = 7;
								continue;
							case 9:
								goto IL_009A;
							case 10:
								num = 15;
								continue;
							case 11:
								array = (Progression[])this.encSpec.pocs.getDefault();
								num = 3;
								continue;
							case 12:
								return;
							case 13:
								goto IL_01A3;
							case 14:
								num5 = 1;
								goto IL_02B4;
							case 15:
								num5 = 2;
								goto IL_02B4;
							case 16:
								if (this.ᜃ >= 257)
								{
									num = 10;
									continue;
								}
								num = 14;
								continue;
							case 17:
								if (mh)
								{
									num = 11;
									continue;
								}
								array = (Progression[])this.encSpec.pocs.getTileDef(tileIdx);
								num = 5;
								continue;
							case 18:
								if (num4 == 2)
								{
									num = 19;
									continue;
								}
								this.hbuf.Write((byte)array[num2].cs);
								num = 2;
								continue;
							case 19:
								this.hbuf.Write((short)array[num2].cs);
								num = 9;
								continue;
							}
							break;
							IL_009A:
							this.hbuf.Write((short)array[num2].lye);
							this.hbuf.Write((byte)array[num2].re);
							num = 8;
							continue;
							IL_0108:
							num = 16;
							continue;
							IL_01A3:
							num = 6;
							continue;
							IL_0210:
							this.hbuf.Write((byte)array[num2].type);
							num2++;
							num = 0;
							continue;
							IL_02B4:
							num4 = num5;
							this.hbuf.Write(-161);
							num3 = array.Length;
							int num6 = 2 + num3 * (1 + num4 + 2 + 1 + num4 + 1);
							this.hbuf.Write((short)num6);
							num2 = 0;
							num = 13;
						}
					}
					break;
				}
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000433F8 File Offset: 0x000423F8
		public virtual void encodeMainHeader()
		{
			int num = 9;
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜂ();
					this.ᜁ();
					bool flag = ((string)this.encSpec.tts.getDefault()).Equals(PdfNamedAction.b("\uf786ﮈ\uee8a\ue98c\ue68e\uf290\ue792", num));
					this.writeCOD(true, 0);
					int num2 = 0;
					int num3 = 11;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_02D7;
						case 1:
							num3 = 33;
							continue;
						case 2:
							num3 = 22;
							continue;
						case 3:
							num3 = 36;
							continue;
						case 4:
							num3 = 42;
							continue;
						case 5:
							if (!this.encSpec.cblks.isCompSpecified(num2))
							{
								num3 = 1;
								continue;
							}
							goto IL_0484;
						case 6:
							if (this.encSpec.gbs.isCompSpecified(num2))
							{
								num3 = 8;
								continue;
							}
							goto IL_01BA;
						case 7:
						{
							Progression[] array = (Progression[])this.encSpec.pocs.getDefault();
							num3 = 37;
							continue;
						}
						case 8:
							goto IL_043C;
						case 9:
							if (!this.encSpec.wfs.isCompSpecified(num2))
							{
								num3 = 16;
								continue;
							}
							goto IL_0484;
						case 10:
							goto IL_02D7;
						case 11:
							goto IL_027B;
						case 12:
							num3 = 32;
							continue;
						case 13:
							num3 = 35;
							continue;
						case 14:
							if (!this.encSpec.pss.isCompSpecified(num2))
							{
								num3 = 15;
								continue;
							}
							goto IL_0484;
						case 15:
							num3 = 5;
							continue;
						case 16:
							num3 = 24;
							continue;
						case 17:
							goto IL_052B;
						case 18:
							goto IL_01BA;
						case 19:
							if (num2 >= this.ᜃ)
							{
								num3 = 7;
								continue;
							}
							num3 = 20;
							continue;
						case 20:
							if (this.dwt.getNomRangeBits(num2) == this.ᜁ)
							{
								num3 = 3;
								continue;
							}
							goto IL_043C;
						case 21:
							num3 = 28;
							continue;
						case 22:
							goto IL_020E;
						case 23:
							if (!this.encSpec.sss.isCompSpecified(num2))
							{
								num3 = 12;
								continue;
							}
							goto IL_0484;
						case 24:
							if (!this.encSpec.dls.isCompSpecified(num2))
							{
								num3 = 21;
								continue;
							}
							goto IL_0484;
						case 25:
							num3 = 6;
							continue;
						case 26:
							goto IL_027B;
						case 27:
							this.writeMainQCD();
							num2 = 0;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_020E;
							default:
								if (false)
								{
								}
								num3 = 0;
								continue;
							}
							break;
						case 28:
							if (!this.encSpec.bms.isCompSpecified(num2))
							{
								num3 = 4;
								continue;
							}
							goto IL_0484;
						case 29:
							if (!this.encSpec.rts.isCompSpecified(num2))
							{
								num3 = 34;
								continue;
							}
							goto IL_0484;
						case 30:
							num3 = 14;
							continue;
						case 31:
							goto IL_0484;
						case 32:
							if (!this.encSpec.css.isCompSpecified(num2))
							{
								num3 = 30;
								continue;
							}
							goto IL_0484;
						case 33:
						{
							if (true)
							{
							}
							bool flag2;
							if (flag != flag2)
							{
								num3 = 31;
								continue;
							}
							goto IL_052B;
						}
						case 34:
							num3 = 23;
							continue;
						case 35:
							if (!this.encSpec.qsss.isCompSpecified(num2))
							{
								num3 = 2;
								continue;
							}
							goto IL_043C;
						case 36:
							if (!this.encSpec.qts.isCompSpecified(num2))
							{
								num3 = 13;
								continue;
							}
							goto IL_043C;
						case 37:
						{
							Progression[] array;
							if (array.Length > 1)
							{
								num3 = 39;
								continue;
							}
							goto IL_0573;
						}
						case 38:
							goto IL_0314;
						case 39:
							this.writePOC(true, 0);
							num3 = 38;
							continue;
						case 40:
						{
							if (num2 >= this.ᜃ)
							{
								num3 = 27;
								continue;
							}
							bool flag2 = ((string)this.encSpec.tts.getCompDef(num2)).Equals(PdfNamedAction.b("\uf786ﮈ\uee8a\ue98c\ue68e\uf290\ue792", num));
							num3 = 9;
							continue;
						}
						case 41:
							num3 = 29;
							continue;
						case 42:
							if (!this.encSpec.mqrs.isCompSpecified(num2))
							{
								num3 = 41;
								continue;
							}
							goto IL_0484;
						}
						break;
						IL_01BA:
						num2++;
						num3 = 10;
						continue;
						IL_020E:
						if (!this.encSpec.dls.isCompSpecified(num2))
						{
							num3 = 25;
							continue;
						}
						goto IL_043C;
						IL_027B:
						num3 = 40;
						continue;
						IL_02D7:
						num3 = 19;
						continue;
						IL_043C:
						this.writeMainQCC(num2);
						num3 = 18;
						continue;
						IL_0484:
						this.writeCOC(true, 0, num2);
						num3 = 17;
						continue;
						IL_052B:
						num2++;
						num3 = 26;
					}
				}
				IL_0314:
				IL_0573:
				this.ᜀ();
				return;
			}
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00043980 File Offset: 0x00042980
		private void ᜀ()
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0204:
					num2 = 7;
					break;
				default:
					if (false)
					{
					}
					num2 = 4;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_011C;
					case 2:
						goto IL_024F;
					case 3:
						goto IL_024F;
					case 5:
						goto IL_00F4;
					case 6:
						goto IL_011C;
					case 7:
					{
						spr\u238D.ᜁ ᜁ;
						if (!ᜁ.ᜃ())
						{
							num2 = 0;
							continue;
						}
						string text = ᜁ.ᜄ();
						this.hbuf.Write(-156);
						int num3 = 4 + text.Length;
						this.hbuf.Write((short)num3);
						this.hbuf.Write(1);
						byte[] bytes = Encoding.ASCII.GetBytes(text);
						int num4 = 0;
						num2 = 6;
						continue;
					}
					case 8:
					{
						int num5;
						byte[] bytes2;
						if (num5 >= bytes2.Length)
						{
							num2 = 13;
							continue;
						}
						this.hbuf.Write(bytes2[num5]);
						num5++;
						num2 = 2;
						continue;
					}
					case 9:
					{
						byte[] bytes;
						int num4;
						if (num4 >= bytes.Length)
						{
							num2 = 11;
							continue;
						}
						this.hbuf.Write(bytes[num4]);
						num4++;
						num2 = 1;
						continue;
					}
					case 10:
					{
						string text2 = PdfNamedAction.b("쪈力\ue88c\uee8e\ue590\uf692\uf194랖ﮘ\ue29aꞜ뾞\ue2a0\uf0a2\uefa4閦\ue2a8讪\udbac쪮쎰삲\udcb4\ud8b6ힸ鮺袼醾\uf0c0", num);
						this.hbuf.Write(-156);
						int num6 = 4 + text2.Length;
						this.hbuf.Write((short)num6);
						this.hbuf.Write(1);
						byte[] bytes2 = Encoding.ASCII.GetBytes(text2);
						int num5 = 0;
						num2 = 3;
						continue;
					}
					case 11:
						goto IL_013F;
					case 12:
					{
						spr\u238D.ᜁ ᜁ = new spr\u238D.ᜁ(this.ᜅ, PdfNamedAction.b("ꪈ", num));
						if (true)
						{
						}
						num2 = 5;
						continue;
					}
					case 13:
						goto IL_0227;
					case 14:
						if (this.ᜅ != null)
						{
							num2 = 12;
							continue;
						}
						return;
					}
					if (this.ᜄ)
					{
						num2 = 10;
						continue;
					}
					goto IL_0227;
					IL_011C:
					num2 = 9;
					continue;
					IL_0227:
					num2 = 14;
					continue;
					IL_024F:
					num2 = 8;
				}
				IL_00F4:
				IL_013F:
				goto IL_0204;
			}
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00043C00 File Offset: 0x00042C00
		private void ᜀ(int A_0)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0131:
				num = 6;
				break;
			default:
				if (false)
				{
				}
				goto IL_0052;
			}
			int num3;
			for (;;)
			{
				IL_0028:
				switch (num)
				{
				case 0:
					goto IL_00A4;
				case 1:
					goto IL_0156;
				case 2:
				{
					int num2 = 4 + ((this.ᜃ < 257) ? 1 : 2);
					this.hbuf.Write((short)num2);
					num = 7;
					continue;
				}
				case 3:
					this.hbuf.Write((byte)num3);
					num = 1;
					continue;
				case 4:
					if (num3 >= this.ᜃ)
					{
						num = 5;
						continue;
					}
					this.hbuf.Write(-162);
					num = 2;
					continue;
				case 5:
					goto IL_00FC;
				case 6:
					goto IL_00DA;
				case 7:
					if (this.ᜃ < 257)
					{
						num = 3;
						continue;
					}
					this.hbuf.Write((short)num3);
					num = 0;
					continue;
				case 8:
					goto IL_00DA;
				}
				goto IL_0052;
				IL_00DA:
				num = 4;
			}
			IL_00A4:
			goto IL_00FE;
			IL_00FC:
			if (true)
			{
			}
			return;
			IL_00FE:
			this.hbuf.Write(0);
			this.hbuf.Write((byte)((int)this.encSpec.rois.getTileCompVal(A_0, num3)));
			num3++;
			goto IL_0131;
			IL_0156:
			goto IL_00FE;
			IL_0052:
			num3 = 0;
			num = 8;
			goto IL_0028;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00043D74 File Offset: 0x00042D74
		public virtual void encodeTilePartHeader(int tileLength, int tileIdx)
		{
			int num = 1;
			switch (0)
			{
			default:
				for (;;)
				{
					Coord numTiles = this.ralloc.getNumTiles(null);
					this.ralloc.setTile(tileIdx % numTiles.x, tileIdx / numTiles.x);
					this.hbuf.Write((byte)spr\u238D.ᜀ(-112, 8));
					this.hbuf.Write(144);
					this.hbuf.Write(0);
					this.hbuf.Write(10);
					int num2 = 10;
					for (;;)
					{
						int num3;
						bool flag3;
						int num4;
						bool flag5;
						switch (num2)
						{
						case 0:
							num2 = 7;
							continue;
						case 1:
							num2 = 47;
							continue;
						case 2:
							goto IL_02A7;
						case 3:
							if (!this.encSpec.mqrs.isCompSpecified(num3))
							{
								num2 = 110;
								continue;
							}
							goto IL_03DC;
						case 4:
							num2 = 44;
							continue;
						case 5:
							if (!this.encSpec.dls.isCompSpecified(num3))
							{
								num2 = 4;
								continue;
							}
							goto IL_03DC;
						case 6:
							if (!this.encSpec.cblks.isCompSpecified(num3))
							{
								num2 = 72;
								continue;
							}
							goto IL_03DC;
						case 7:
							if (!this.encSpec.dls.isTileSpecified(tileIdx))
							{
								num2 = 96;
								continue;
							}
							goto IL_0397;
						case 8:
							num2 = 29;
							continue;
						case 9:
							goto IL_0C63;
						case 10:
						{
							if (tileIdx > 65534)
							{
								num2 = 2;
								continue;
							}
							this.hbuf.Write((byte)(tileIdx >> 8));
							this.hbuf.Write((byte)tileIdx);
							this.hbuf.Write((byte)(tileLength >> 24));
							this.hbuf.Write((byte)(tileLength >> 16));
							this.hbuf.Write((byte)(tileLength >> 8));
							this.hbuf.Write((byte)tileLength);
							this.hbuf.Write(0);
							this.hbuf.Write(1);
							bool flag = ((string)this.encSpec.tts.getDefault()).Equals(PdfNamedAction.b("\u0f7e\uf380\ue682\ue184\uee86\uea88ﾊ", num));
							bool flag2 = ((string)this.encSpec.tts.getTileDef(tileIdx)).Equals(PdfNamedAction.b("\u0f7e\uf380\ue682\ue184\uee86\uea88ﾊ", num));
							flag3 = false;
							num2 = 81;
							continue;
						}
						case 11:
							goto IL_02AC;
						case 12:
							if (!this.encSpec.pocs.isTileSpecified(tileIdx))
							{
								num2 = 1;
								continue;
							}
							goto IL_0642;
						case 13:
							if (!this.encSpec.sops.isTileSpecified(tileIdx))
							{
								num2 = 95;
								continue;
							}
							goto IL_0642;
						case 14:
							num2 = 113;
							continue;
						case 15:
							num2 = 62;
							continue;
						case 16:
							goto IL_02AC;
						case 17:
							if (!this.encSpec.wfs.isCompSpecified(num3))
							{
								num2 = 105;
								continue;
							}
							goto IL_03DC;
						case 18:
							num2 = 99;
							continue;
						case 19:
							num2 = 28;
							continue;
						case 20:
							num2 = 80;
							continue;
						case 21:
							if (!this.encSpec.rts.isTileCompSpecified(tileIdx, num3))
							{
								num2 = 32;
								continue;
							}
							goto IL_059B;
						case 22:
							num2 = 124;
							continue;
						case 23:
							num2 = 13;
							continue;
						case 24:
							num2 = 114;
							continue;
						case 25:
							if (!this.encSpec.css.isCompSpecified(num3))
							{
								num2 = 121;
								continue;
							}
							goto IL_03DC;
						case 26:
							if (!this.encSpec.dls.isTileCompSpecified(tileIdx, num3))
							{
								num2 = 75;
								continue;
							}
							goto IL_059B;
						case 27:
							num2 = 109;
							continue;
						case 28:
							if (!this.encSpec.qsss.isTileCompSpecified(tileIdx, num4))
							{
								num2 = 15;
								continue;
							}
							goto IL_0A7E;
						case 29:
							if (!this.encSpec.sss.isCompSpecified(num3))
							{
								num2 = 90;
								continue;
							}
							goto IL_03DC;
						case 30:
							if (((string)this.encSpec.tts.getCompDef(num3)).Equals(PdfNamedAction.b("\u0f7e\uf380\ue682\ue184\uee86\uea88ﾊ", num)))
							{
								num2 = 88;
								continue;
							}
							goto IL_0CC1;
						case 31:
						{
							bool flag;
							bool flag2;
							if (flag != flag2)
							{
								num2 = 106;
								continue;
							}
							goto IL_03F7;
						}
						case 32:
							num2 = 122;
							continue;
						case 33:
						{
							if (num3 >= this.ᜃ)
							{
								num2 = 45;
								continue;
							}
							bool flag4 = ((string)this.encSpec.tts.getTileCompVal(tileIdx, num3)).Equals(PdfNamedAction.b("\u0f7e\uf380\ue682\ue184\uee86\uea88ﾊ", num));
							num2 = 93;
							continue;
						}
						case 34:
							num2 = 91;
							continue;
						case 35:
							if (!this.encSpec.pss.isTileSpecified(tileIdx))
							{
								num2 = 23;
								continue;
							}
							goto IL_0642;
						case 36:
							if (!this.encSpec.sss.isTileCompSpecified(tileIdx, num3))
							{
								num2 = 69;
								continue;
							}
							goto IL_059B;
						case 37:
						{
							Progression[] array = (Progression[])this.encSpec.pocs.getTileDef(tileIdx);
							num2 = 48;
							continue;
						}
						case 38:
							num2 = 58;
							continue;
						case 39:
							num2 = 111;
							continue;
						case 40:
							num2 = 21;
							continue;
						case 41:
							num2 = 89;
							continue;
						case 42:
							num2 = 92;
							continue;
						case 43:
							goto IL_03F7;
						case 44:
							if (!this.encSpec.bms.isCompSpecified(num3))
							{
								num2 = 50;
								continue;
							}
							goto IL_03DC;
						case 45:
							flag5 = false;
							num2 = 46;
							continue;
						case 46:
							if (!this.encSpec.qts.isTileSpecified(tileIdx))
							{
								num2 = 115;
								continue;
							}
							goto IL_0397;
						case 47:
							if (!this.encSpec.ephs.isTileSpecified(tileIdx))
							{
								num2 = 41;
								continue;
							}
							goto IL_0642;
						case 48:
						{
							Progression[] array;
							if (array.Length > 1)
							{
								num2 = 104;
								continue;
							}
							goto IL_1040;
						}
						case 49:
							if (!this.encSpec.qsss.isTileSpecified(tileIdx))
							{
								num2 = 0;
								continue;
							}
							goto IL_0397;
						case 50:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0EE3;
							default:
								if (false)
								{
								}
								num2 = 3;
								continue;
							}
							break;
						case 51:
							if (this.encSpec.gbs.isTileSpecified(tileIdx))
							{
								num2 = 61;
								continue;
							}
							this.ᜂ = this.ᜁ;
							num2 = 11;
							continue;
						case 52:
							num2 = 94;
							continue;
						case 53:
							this.ᜀ(tileIdx);
							num2 = 73;
							continue;
						case 54:
							goto IL_0C63;
						case 55:
							goto IL_040B;
						case 56:
							num2 = 17;
							continue;
						case 57:
							num2 = 117;
							continue;
						case 58:
							if (!this.encSpec.mqrs.isTileSpecified(tileIdx))
							{
								num2 = 14;
								continue;
							}
							goto IL_0642;
						case 59:
							num2 = 100;
							continue;
						case 60:
							num2 = 26;
							continue;
						case 61:
							goto IL_0397;
						case 62:
							if (!this.encSpec.dls.isTileCompSpecified(tileIdx, num4))
							{
								num2 = 126;
								continue;
							}
							goto IL_0A7E;
						case 63:
							if (flag5)
							{
								num2 = 20;
								continue;
							}
							goto IL_054F;
						case 64:
						{
							bool flag;
							bool flag4;
							if (flag4 != flag)
							{
								goto IL_0EE3;
							}
							num2 = 87;
							continue;
						}
						case 65:
							if (this.dwt.getNomRangeBits(num4) == this.ᜂ)
							{
								num2 = 22;
								continue;
							}
							goto IL_0A7E;
						case 66:
							if (!this.encSpec.cblks.isTileCompSpecified(tileIdx, num3))
							{
								num2 = 125;
								continue;
							}
							goto IL_059B;
						case 67:
							num2 = 35;
							continue;
						case 68:
							if (this.encSpec.tts.isCompSpecified(num3))
							{
								num2 = 76;
								continue;
							}
							goto IL_0CC1;
						case 69:
							num2 = 66;
							continue;
						case 70:
							goto IL_0CC1;
						case 71:
							goto IL_059B;
						case 72:
							num2 = 68;
							continue;
						case 73:
							goto IL_0E4C;
						case 74:
							num2 = 36;
							continue;
						case 75:
							num2 = 97;
							continue;
						case 76:
							num2 = 30;
							continue;
						case 77:
							goto IL_0CC1;
						case 78:
							if (this.encSpec.pocs.isTileSpecified(tileIdx))
							{
								num2 = 37;
								continue;
							}
							goto IL_1040;
						case 79:
							if (!this.encSpec.mqrs.isTileCompSpecified(tileIdx, num3))
							{
								num2 = 40;
								continue;
							}
							goto IL_059B;
						case 80:
							if (!this.encSpec.qts.isCompSpecified(num4))
							{
								num2 = 52;
								continue;
							}
							goto IL_040B;
						case 81:
							if (!this.encSpec.wfs.isTileSpecified(tileIdx))
							{
								num2 = 27;
								continue;
							}
							goto IL_0642;
						case 82:
							num2 = 79;
							continue;
						case 83:
							num2 = 118;
							continue;
						case 84:
							if (!this.encSpec.sss.isTileSpecified(tileIdx))
							{
								num2 = 107;
								continue;
							}
							goto IL_0642;
						case 85:
							goto IL_03B2;
						case 86:
							if (!this.encSpec.pss.isCompSpecified(num3))
							{
								num2 = 119;
								continue;
							}
							goto IL_03DC;
						case 87:
							if (flag3)
							{
								num2 = 56;
								continue;
							}
							goto IL_0CC1;
						case 88:
							goto IL_03DC;
						case 89:
							if (!this.encSpec.cblks.isTileSpecified(tileIdx))
							{
								num2 = 123;
								continue;
							}
							goto IL_0642;
						case 90:
							num2 = 25;
							continue;
						case 91:
							if (!this.encSpec.bms.isTileSpecified(tileIdx))
							{
								num2 = 38;
								continue;
							}
							goto IL_0642;
						case 92:
							if (!this.encSpec.dls.isCompSpecified(num4))
							{
								num2 = 83;
								continue;
							}
							goto IL_040B;
						case 93:
							if (!this.encSpec.wfs.isTileCompSpecified(tileIdx, num3))
							{
								num2 = 60;
								continue;
							}
							goto IL_059B;
						case 94:
							if (!this.encSpec.qsss.isCompSpecified(num4))
							{
								num2 = 42;
								continue;
							}
							goto IL_040B;
						case 95:
							num2 = 84;
							continue;
						case 96:
							num2 = 51;
							continue;
						case 97:
							if (!this.encSpec.bms.isTileCompSpecified(tileIdx, num3))
							{
								num2 = 82;
								continue;
							}
							goto IL_059B;
						case 98:
							if (num4 >= this.ᜃ)
							{
								num2 = 18;
								continue;
							}
							num2 = 65;
							continue;
						case 99:
							if (this.roiSc.useRoi())
							{
								num2 = 57;
								continue;
							}
							goto IL_0E4C;
						case 100:
							if (!this.encSpec.pss.isTileCompSpecified(tileIdx, num3))
							{
								num2 = 74;
								continue;
							}
							goto IL_059B;
						case 101:
							if (this.encSpec.gbs.isTileCompSpecified(tileIdx, num4))
							{
								num2 = 112;
								continue;
							}
							num2 = 63;
							continue;
						case 102:
							if (!this.encSpec.rts.isCompSpecified(num3))
							{
								num2 = 8;
								continue;
							}
							goto IL_03DC;
						case 103:
							goto IL_054F;
						case 104:
							this.writePOC(false, tileIdx);
							num2 = 120;
							continue;
						case 105:
							num2 = 5;
							continue;
						case 106:
							goto IL_0642;
						case 107:
							num2 = 12;
							continue;
						case 108:
							goto IL_054F;
						case 109:
							if (!this.encSpec.cts.isTileSpecified(tileIdx))
							{
								num2 = 24;
								continue;
							}
							goto IL_0642;
						case 110:
							num2 = 102;
							continue;
						case 111:
							if (!this.encSpec.css.isTileSpecified(tileIdx))
							{
								num2 = 67;
								continue;
							}
							goto IL_0642;
						case 112:
							goto IL_0A7E;
						case 113:
							if (!this.encSpec.rts.isTileSpecified(tileIdx))
							{
								num2 = 39;
								continue;
							}
							goto IL_0642;
						case 114:
							if (!this.encSpec.dls.isTileSpecified(tileIdx))
							{
								num2 = 34;
								continue;
							}
							goto IL_0642;
						case 115:
							num2 = 49;
							continue;
						case 116:
							goto IL_03B2;
						case 117:
							if (!this.roiSc.BlockAligned)
							{
								num2 = 53;
								continue;
							}
							goto IL_0E4C;
						case 118:
							if (this.encSpec.gbs.isCompSpecified(num4))
							{
								num2 = 55;
								continue;
							}
							goto IL_054F;
						case 119:
							num2 = 6;
							continue;
						case 120:
							goto IL_103E;
						case 121:
							num2 = 86;
							continue;
						case 122:
							if (!this.encSpec.css.isTileCompSpecified(tileIdx, num3))
							{
								num2 = 59;
								continue;
							}
							goto IL_059B;
						case 123:
							num2 = 31;
							continue;
						case 124:
							if (!this.encSpec.qts.isTileCompSpecified(tileIdx, num4))
							{
								num2 = 19;
								continue;
							}
							goto IL_0A7E;
						case 125:
							num2 = 64;
							continue;
						case 126:
							num2 = 101;
							continue;
						}
						break;
						IL_02AC:
						num4 = 0;
						num2 = 116;
						continue;
						IL_0397:
						this.writeTileQCD(tileIdx);
						flag5 = true;
						num2 = 16;
						continue;
						IL_03B2:
						num2 = 98;
						continue;
						IL_03DC:
						this.writeCOC(false, tileIdx, num3);
						num2 = 77;
						continue;
						IL_03F7:
						num3 = 0;
						num2 = 54;
						continue;
						IL_040B:
						if (true)
						{
						}
						this.writeTileQCC(tileIdx, num4);
						num2 = 103;
						continue;
						IL_054F:
						num4++;
						num2 = 85;
						continue;
						IL_059B:
						this.writeCOC(false, tileIdx, num3);
						num2 = 70;
						continue;
						IL_0642:
						this.writeCOD(false, tileIdx);
						flag3 = true;
						num2 = 43;
						continue;
						IL_0A7E:
						this.writeTileQCC(tileIdx, num4);
						num2 = 108;
						continue;
						IL_0C63:
						num2 = 33;
						continue;
						IL_0CC1:
						num3++;
						num2 = 9;
						continue;
						IL_0E4C:
						num2 = 78;
						continue;
						IL_0EE3:
						num2 = 71;
					}
				}
				IL_02A7:
				throw new ArgumentException(PdfNamedAction.b("⭾\uf380廒\uec84\ue986\uee88ꮊ歷\ue08e놐\ue492\ue794ﺖ\ued98ﺚ붜ﺞ膠힢첤쮦첨蚪\uddac캮쎰잲閴\udfb6\udcb8\udaba\ud9bc\udabe돀\ue3c2닄꿆ꛈ룊\ua8cc\uefceꗐ뫒맔닖律닚돜믞蓠鯢엤軦髨쯪駬胮黰폲鷴黶黸鏺", num));
				IL_103E:
				IL_1040:
				this.hbuf.Write((byte)spr\u238D.ᜀ(-109, 8));
				this.hbuf.Write(147);
				return;
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00044DE8 File Offset: 0x00043DE8
		// Note: this type is marked as 'beforefieldinit'.
		static HeaderEncoder()
		{
			int num = 9;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			string[][] array = new string[2][];
			array[0] = new string[]
			{
				PdfNamedAction.b("쾆\ue388\ue18a뾌뾎ꆐꎒ쪔풖횘횚", num),
				null,
				PdfNamedAction.b("킆ﮈ\ue28a歷\uea8e\ue290뎒杖\ue596릘\uf59a\uf29c\ueb9e膠힢춤슦覨\ue1aa\ue7ac鶮膰莲薴鞶視\uf4ba\uf0bc龾곀ꋂ럄곆곈맊\uedccꛎ뿐\uf3d2ꇔ뿖볘ﯚ뻜냞藠蛢雤鏦鯨軪賬苮", num),
				PdfNamedAction.b("\ue886\uef88\ued8a", num)
			};
			string[][] array2 = array;
			int num2 = 1;
			string[] array3 = new string[4];
			array3[0] = PdfNamedAction.b("쾆쪈쒊삌", num);
			array3[1] = PdfNamedAction.b("뮆쪈\ue48a\ue08c\ue28e\uf490ﶒ\ue194랖ꢘꖚ욜벞鶠\ue0a2쪤쪦쒨캪쎬\udbae醰膲讴\uecb6骸螺ﺼ킾곀껂ꃄ꧆뷈\uf8ca\ue3cc\ue1ce\uffd0\uedd2裔論", num);
			array3[2] = PdfNamedAction.b("욆\ued88\uef8aﺌ꾎튐\udc92\ud894랖\uf498漢\uef9c\uf49e쒠톢薤풦첨첪사쪮\udfb0잲운鞶킸햺鶼쮾\ua9c0ꛂ\ue5c4꓆ꛈ꿊\ua8cc볎ꗐꇒ냔뛖듘\uf5da\ufddc鳞軠転裤苦蟨鿪黬쿮鳰蛲蛴菶\ud9f8駺飼\udffe爀昂甄昆笈樊礌樎甐㌒戔縖洘猚㴜㠞ȠТԤ䘦䜨伪ബ丮䌰嘲ᔴ䀶䬸刺䤼䬾⑀ⵂ敄⹆❈㽊≌潎㕐㩒♔⍖じ㕚㹜⭞䅠\u0e62Ѥ౦౨ᥪ䵬ᱮᑰᑲᡴቶ\u1778\u0f7a\u0e7c兾", num);
			array2[num2] = array3;
			HeaderEncoder.ᜀ = array;
		}

		// Token: 0x040000D0 RID: 208
		public const char OPT_PREFIX = 'H';

		// Token: 0x040000D1 RID: 209
		private static readonly string[][] ᜀ;

		// Token: 0x040000D2 RID: 210
		private int ᜁ;

		// Token: 0x040000D3 RID: 211
		private byte[] \u25D9\u009F\u0095\u0095;

		// Token: 0x040000D4 RID: 212
		private int ᜂ;

		// Token: 0x040000D5 RID: 213
		private int ᜃ;

		// Token: 0x040000D6 RID: 214
		private bool ᜄ;

		// Token: 0x040000D7 RID: 215
		private string ᜅ;

		// Token: 0x040000D8 RID: 216
		protected internal MemoryStream baos;

		// Token: 0x040000D9 RID: 217
		protected internal BinaryWriter hbuf;

		// Token: 0x040000DA RID: 218
		protected internal ImgData origSrc;

		// Token: 0x040000DB RID: 219
		protected internal bool[] isOrigSig;

		// Token: 0x040000DC RID: 220
		protected internal PostCompRateAllocator ralloc;

		// Token: 0x040000DD RID: 221
		protected internal ForwardWT dwt;

		// Token: 0x040000DE RID: 222
		protected internal Tiler tiler;

		// Token: 0x040000DF RID: 223
		protected internal ROIScaler roiSc;

		// Token: 0x040000E0 RID: 224
		protected internal EncoderSpecs encSpec;
	}
}
