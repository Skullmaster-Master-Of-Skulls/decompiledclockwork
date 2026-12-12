using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.encoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.analysis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image.forwcomptransf
{
	// Token: 0x02000ED5 RID: 3797
	public class ForwCompTransf : ImgDataAdapter, BlkImgDataSrc
	{
		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x06006ED2 RID: 28370 RVA: 0x0059DF40 File Offset: 0x0059CF40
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
				return ForwCompTransf.ᜉ;
			}
		}

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x06006ED3 RID: 28371 RVA: 0x0059DF80 File Offset: 0x0059CF80
		public virtual bool Reversible
		{
			get
			{
				int num = 14;
				for (;;)
				{
					IL_001D:
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_007A:
						num2 = 2;
						break;
					case 1:
						goto IL_003D;
					default:
						goto IL_003D;
					}
					int num3;
					for (;;)
					{
						IL_000B:
						switch (num2)
						{
						case 0:
							switch (num3)
							{
							case 0:
							case 1:
								return true;
							case 2:
								return false;
							default:
								num2 = 1;
								continue;
							}
							break;
						case 1:
							goto IL_0074;
						case 2:
							goto IL_0082;
						}
						goto IL_001D;
					}
					IL_0074:
					goto IL_007A;
					IL_003D:
					if (true)
					{
					}
					if (false)
					{
					}
					num3 = this.ᜃ;
					num2 = 0;
					goto IL_000B;
				}
				return false;
				IL_0082:
				throw new ArgumentException(PdfNamedAction.b("슋\ue18dﺏ늑\ude93욕\udd97\udd99벛겝邟銡钣蚥\ud8a7쮩\udeab\udaad邯ﮱ钳햵ힷힹ첻톽꺿ꟁ\uaac3닅\ue8c7뻉뻋꿍뻏ꇑ닓맕\uaad7럙뷛ꫝ觟跡諣", num));
			}
		}

		// Token: 0x06006ED4 RID: 28372 RVA: 0x0059E024 File Offset: 0x0059D024
		public ForwCompTransf(BlkImgDataSrc imgSrc, EncoderSpecs encSpec)
			: base(imgSrc)
		{
			this.ᜁ = encSpec.cts;
			this.ᜂ = encSpec.wfs;
			this.ᜀ = imgSrc;
		}

		// Token: 0x06006ED5 RID: 28373 RVA: 0x0059E058 File Offset: 0x0059D058
		public virtual int getFixedPoint(int c)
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
			return this.ᜀ.getFixedPoint(c);
		}

		// Token: 0x06006ED6 RID: 28374 RVA: 0x0059E0A0 File Offset: 0x0059D0A0
		public static int[] calcMixedBitDepths(int[] ntdepth, int ttype, int[] tdepth)
		{
			int num = 14;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0315;
				case 1:
					num = 17;
					continue;
				case 2:
					if (ntdepth.Length > 3)
					{
						num = 16;
						continue;
					}
					goto IL_0072;
				case 3:
					goto IL_017C;
				case 4:
					if (ntdepth.Length > 3)
					{
						num = 8;
						continue;
					}
					goto IL_017C;
				case 5:
					goto IL_0072;
				case 6:
					goto IL_027E;
				case 7:
					num = 6;
					continue;
				case 8:
					Array.Copy(ntdepth, 3, tdepth, 3, ntdepth.Length - 3);
					num = 3;
					continue;
				case 9:
					goto IL_0310;
				case 10:
					tdepth = new int[ntdepth.Length];
					goto IL_028D;
				case 11:
					if (tdepth == null)
					{
						num = 10;
						continue;
					}
					goto IL_0315;
				case 12:
					switch (ttype)
					{
					case 0:
						Array.Copy(ntdepth, 0, tdepth, 0, ntdepth.Length);
						num = 15;
						continue;
					case 1:
						num = 2;
						continue;
					case 2:
						num = 4;
						continue;
					default:
						num = 7;
						continue;
					}
					break;
				case 13:
					goto IL_026E;
				case 15:
					goto IL_00FB;
				case 16:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_028D;
					default:
						if (false)
						{
						}
						Array.Copy(ntdepth, 3, tdepth, 3, ntdepth.Length - 3);
						num = 5;
						continue;
					}
					break;
				case 17:
					if (true)
					{
					}
					if (ttype != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0100;
				case 18:
					goto IL_00DF;
				}
				if (ntdepth.Length < 3)
				{
					num = 1;
					continue;
				}
				goto IL_0100;
				IL_0072:
				tdepth[0] = MathUtil.log2((1 << ntdepth[0]) + (2 << ntdepth[1]) + (1 << ntdepth[2]) - 1) - 2 + 1;
				tdepth[1] = MathUtil.log2((1 << ntdepth[2]) + (1 << ntdepth[1]) - 1) + 1;
				tdepth[2] = MathUtil.log2((1 << ntdepth[0]) + (1 << ntdepth[1]) - 1) + 1;
				num = 18;
				continue;
				IL_0100:
				num = 11;
				continue;
				IL_017C:
				tdepth[0] = MathUtil.log2((int)Math.Floor((double)(1 << ntdepth[0]) * 0.299072 + (double)(1 << ntdepth[1]) * 0.586914 + (double)(1 << ntdepth[2]) * 0.114014) - 1) + 1;
				tdepth[1] = MathUtil.log2((int)Math.Floor((double)(1 << ntdepth[0]) * 0.168701 + (double)(1 << ntdepth[1]) * 0.331299 + (double)(1 << ntdepth[2]) * 0.5) - 1) + 1;
				tdepth[2] = MathUtil.log2((int)Math.Floor((double)(1 << ntdepth[0]) * 0.5 + (double)(1 << ntdepth[1]) * 0.418701 + (double)(1 << ntdepth[2]) * 0.081299) - 1) + 1;
				num = 13;
				continue;
				IL_028D:
				num = 0;
				continue;
				IL_0315:
				num = 12;
			}
			IL_00DF:
			IL_00FB:
			IL_026E:
			IL_027E:
			return tdepth;
			IL_0310:
			throw new ArgumentException();
		}

		// Token: 0x06006ED7 RID: 28375 RVA: 0x0059E3F4 File Offset: 0x0059D3F4
		private void ᜁ()
		{
			int num = 10;
			int[] array;
			for (;;)
			{
				int tileIdx = this.TileIdx;
				int num2 = 3;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_017B;
					case 1:
						goto IL_0168;
					case 2:
						goto IL_00F5;
					case 3:
						if (this.ᜀ.NumComps < 3)
						{
							num2 = 9;
							continue;
						}
						num2 = 4;
						continue;
					case 4:
						if (this.ᜀ.getTileCompWidth(tileIdx, 0) == this.ᜀ.getTileCompWidth(tileIdx, 1))
						{
							num2 = 11;
							continue;
						}
						goto IL_0154;
					case 5:
						if (this.ᜀ.getTileCompHeight(tileIdx, 0) == this.ᜀ.getTileCompHeight(tileIdx, 1))
						{
							num2 = 6;
							continue;
						}
						goto IL_0154;
					case 6:
						num2 = 13;
						continue;
					case 7:
						num2 = 5;
						continue;
					case 8:
						goto IL_018A;
					case 9:
						goto IL_0071;
					case 10:
						goto IL_0168;
					case 11:
						num2 = 12;
						continue;
					case 12:
						if (this.ᜀ.getTileCompWidth(tileIdx, 0) == this.ᜀ.getTileCompWidth(tileIdx, 2))
						{
							num2 = 7;
							continue;
						}
						goto IL_0154;
					case 13:
						if (this.ᜀ.getTileCompHeight(tileIdx, 0) != this.ᜀ.getTileCompHeight(tileIdx, 2))
						{
							num2 = 2;
							continue;
						}
						array = new int[this.ᜀ.NumComps];
						num3 = array.Length - 1;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_017B;
						default:
							if (false)
							{
							}
							num2 = 10;
							continue;
						}
						break;
					}
					break;
					IL_017B:
					if (num3 < 0)
					{
						num2 = 8;
						continue;
					}
					array[num3] = this.ᜀ.getNomRangeBits(num3);
					num3--;
					num2 = 1;
					continue;
					IL_0168:
					if (true)
					{
					}
					num2 = 0;
				}
			}
			IL_0071:
			throw new ArgumentException();
			IL_00F5:
			IL_0154:
			throw new ArgumentException(PdfNamedAction.b("쮇\ueb89\ue28b꺍ﺏ\ufd91\ue093뚕\ued97\ue999鍊뺝\uf29f\ue1a1\uf0a3蚥잧쒩貫춭\udfaf\udfb1쒳\ud9b5횷\udfb9튻쪽뎿\ue2c1돃꿅볇ꋉ\ueccb\uaacd맏듑닓돕\uaad7뿙닛ꫝ샟蛡跣该跧蓩鿫蟭鿯鳱蟳", num));
			IL_018A:
			this.ᜄ = ForwCompTransf.calcMixedBitDepths(array, 1, null);
		}

		// Token: 0x06006ED8 RID: 28376 RVA: 0x0059E60C File Offset: 0x0059D60C
		private void ᜀ()
		{
			int num = 4;
			int[] array;
			for (;;)
			{
				int tileIdx = this.TileIdx;
				int num2 = 12;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						goto IL_0170;
					case 1:
						num2 = 9;
						continue;
					case 2:
						goto IL_018A;
					case 3:
						goto IL_017B;
					case 4:
						goto IL_0170;
					case 5:
						if (this.ᜀ.getTileCompHeight(tileIdx, 0) == this.ᜀ.getTileCompHeight(tileIdx, 1))
						{
							num2 = 6;
							continue;
						}
						goto IL_015C;
					case 6:
						num2 = 8;
						continue;
					case 7:
						goto IL_00FD;
					case 8:
						if (this.ᜀ.getTileCompHeight(tileIdx, 0) != this.ᜀ.getTileCompHeight(tileIdx, 2))
						{
							num2 = 7;
							continue;
						}
						array = new int[this.ᜀ.NumComps];
						num3 = array.Length - 1;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_017B;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 9:
						if (this.ᜀ.getTileCompWidth(tileIdx, 0) == this.ᜀ.getTileCompWidth(tileIdx, 2))
						{
							num2 = 13;
							continue;
						}
						goto IL_015C;
					case 10:
						if (this.ᜀ.getTileCompWidth(tileIdx, 0) == this.ᜀ.getTileCompWidth(tileIdx, 1))
						{
							num2 = 1;
							continue;
						}
						goto IL_015C;
					case 11:
						goto IL_0071;
					case 12:
						if (this.ᜀ.NumComps < 3)
						{
							num2 = 11;
							continue;
						}
						num2 = 10;
						continue;
					case 13:
						num2 = 5;
						continue;
					}
					break;
					IL_017B:
					if (num3 < 0)
					{
						num2 = 2;
						continue;
					}
					array[num3] = this.ᜀ.getNomRangeBits(num3);
					num3--;
					num2 = 4;
					continue;
					IL_0170:
					num2 = 3;
				}
			}
			IL_0071:
			throw new ArgumentException();
			IL_00FD:
			IL_015C:
			throw new ArgumentException(PdfNamedAction.b("솁\ue583\ue885ꢇ\ue489\ue38b揄낏\ue791\ue793\uf395뢗펙\udf9b쪝肟춡쪣蚥쮧얩솫\udead\udfaf\udcb1톳\ud8b5첷즹鲻즽\ua9bf뛁곃\ue6c5곇ꏉ\uaacb\ua8cd뗏ꃑ뇓룕곗龎룛럝跟蟡諣闥臧藩苫鷭", num));
			IL_018A:
			this.ᜄ = ForwCompTransf.calcMixedBitDepths(array, 2, null);
		}

		// Token: 0x06006ED9 RID: 28377 RVA: 0x0059E824 File Offset: 0x0059D824
		public override string ToString()
		{
			int num = 1;
			for (;;)
			{
				for (;;)
				{
					int num2 = this.ᜃ;
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (true)
							{
							}
							switch (num2)
							{
							case 0:
								goto IL_0078;
							case 1:
								goto IL_005F;
							case 2:
								goto IL_0050;
							default:
								num3 = 2;
								continue;
							}
							break;
						case 1:
							goto IL_0076;
						case 2:
							num3 = 1;
							continue;
						}
						break;
					}
				}
				IL_0076:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_009D;
				}
			}
			IL_0050:
			return PdfNamedAction.b("㥾\uee80\uf182\uf284\ue686ﮈ\uef8a권욎튐잒", num);
			IL_005F:
			return PdfNamedAction.b("㥾\uee80\uf182\uf284\ue686ﮈ\uef8a권\udd8e튐잒", num);
			IL_0078:
			return PdfNamedAction.b("ㅾ\uee80ꎂ\ue684\ue886\ue488ﮊ\ue28c\ue18e\uf490ﶒ\ue194랖\ued98\ue99aﲜ\uf19e튠얢쪤햦쒨쪪\ud9ac욮\udeb0\uddb2", num);
			IL_009D:
			if (false)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("ㅾ\uee80\ued82ꖄ춆\ud988캊쪌꾎ꎐꎒꖔꞖ릘\ueb9aﲜ\ued9e햠莢\ueca4螦쪨쒪사\udfae\udeb0\uddb2킴\ud9b6춸鮺즼춾ꃀ귂뛄ꇆꛈ맊ꃌ껎ꗐ뫒뫔맖", num));
		}

		// Token: 0x06006EDA RID: 28378 RVA: 0x0059E8F4 File Offset: 0x0059D8F4
		public override int getNomRangeBits(int c)
		{
			int num = 3;
			for (;;)
			{
				IL_001D:
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_008C:
					num2 = 0;
					break;
				case 1:
					goto IL_003D;
				default:
					goto IL_003D;
				}
				int num3;
				for (;;)
				{
					IL_000B:
					switch (num2)
					{
					case 0:
						goto IL_0097;
					case 1:
						goto IL_0074;
					case 2:
						switch (num3)
						{
						case 0:
							goto IL_0076;
						case 1:
						case 2:
							goto IL_0083;
						default:
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					}
					goto IL_001D;
				}
				IL_0074:
				goto IL_008C;
				IL_003D:
				if (false)
				{
				}
				num3 = this.ᜃ;
				num2 = 2;
				goto IL_000B;
			}
			IL_0076:
			return this.ᜀ.getNomRangeBits(c);
			IL_0083:
			return this.ᜄ[c];
			IL_0097:
			throw new ArgumentException(PdfNamedAction.b("쾀\uec82\ueb84Ꞇ쎈\udb8a좌좎놐ꆒꖔꞖꦘ뮚\ued9cﺞ펠힢薤\ueea6覨좪슬슮솰\udcb2\udbb4튶ힸ쾺鶼쮾돀ꋂꯄ듆꿈\ua4ca뿌ꋎ냐\ua7d2볔룖럘", num));
		}

		// Token: 0x06006EDB RID: 28379 RVA: 0x0059E9B0 File Offset: 0x0059D9B0
		public virtual DataBlk getCompData(DataBlk blk, int c)
		{
			int num = 3;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_002A;
				default:
					goto IL_002A;
				}
				IL_007A:
				num = 0;
				continue;
				IL_002A:
				if (true)
				{
				}
				if (false)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_0082;
				case 1:
					num = 2;
					continue;
				case 2:
					if (this.ᜃ == 0)
					{
						goto IL_007A;
					}
					goto IL_0084;
				}
				if (c >= 3)
				{
					break;
				}
				num = 1;
			}
			IL_005C:
			return this.ᜀ.getCompData(blk, c);
			IL_0082:
			goto IL_005C;
			IL_0084:
			return this.getInternCompData(blk, c);
		}

		// Token: 0x06006EDC RID: 28380 RVA: 0x0059EA4C File Offset: 0x0059DA4C
		public virtual DataBlk getInternCompData(DataBlk blk, int c)
		{
			int num = 3;
			for (;;)
			{
				for (;;)
				{
					int num2 = this.ᜃ;
					int num3 = 2;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_0067;
						case 1:
							num3 = 0;
							continue;
						case 2:
							switch (num2)
							{
							case 0:
								goto IL_0051;
							case 1:
								goto IL_0048;
							case 2:
								goto IL_0069;
							default:
								num3 = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				IL_0067:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0090;
				}
			}
			IL_0048:
			return this.ᜁ(blk, c);
			IL_0051:
			return this.ᜀ.getInternCompData(blk, c);
			IL_0069:
			return this.ᜀ(blk, c);
			IL_0090:
			if (false)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("쾀\uec82\ueb84Ꞇ쎈\udb8a좌좎놐ꆒꖔꞖꦘ뮚\ued9cﺞ펠힢薤隦覨좪슬슮솰\udcb2\udbb4튶ힸ쾺鶼쮾돀ꋂꯄ듆꿈\ua4ca뿌ꋎ냐\ua7d2볔룖럘ﯚ믜냞鏠쏢釤軦藨軪ퟬ쿮", num) + this.tIdx);
		}

		// Token: 0x06006EDD RID: 28381 RVA: 0x0059EB1C File Offset: 0x0059DB1C
		private DataBlk ᜁ(DataBlk A_0, int A_1)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int w = A_0.w;
					int h = A_0.h;
					int num = 4;
					for (;;)
					{
						int[] array;
						int[] array2;
						int[] array3;
						int[] array4;
						switch (num)
						{
						case 0:
							num = 32;
							continue;
						case 1:
							if (this.ᜇ == null)
							{
								num = 45;
								continue;
							}
							goto IL_03BF;
						case 2:
							goto IL_083F;
						case 3:
							if (this.ᜈ == null)
							{
								num = 37;
								continue;
							}
							goto IL_0405;
						case 4:
							if (A_1 >= 0)
							{
								num = 14;
								continue;
							}
							goto IL_03E4;
						case 5:
							goto IL_0405;
						case 6:
						{
							A_0.progressive = this.ᜆ.progressive || this.ᜇ.progressive || this.ᜈ.progressive;
							A_0.offset = 0;
							A_0.scanw = w;
							int num2 = w * h - 1;
							int num3 = this.ᜆ.offset + (h - 1) * this.ᜆ.scanw + w - 1;
							int num4 = this.ᜇ.offset + (h - 1) * this.ᜇ.scanw + w - 1;
							int num5 = this.ᜈ.offset + (h - 1) * this.ᜈ.scanw + w - 1;
							num = 16;
							continue;
						}
						case 7:
						{
							int num3;
							num3 -= this.ᜆ.scanw - w;
							int num4;
							num4 -= this.ᜇ.scanw - w;
							int num5;
							num5 -= this.ᜈ.scanw - w;
							int num6;
							num6--;
							num = 9;
							continue;
						}
						case 8:
							num = 13;
							continue;
						case 9:
							goto IL_0618;
						case 10:
							this.ᜆ = new DataBlkInt();
							num = 33;
							continue;
						case 11:
							if (A_0.DataType != 3)
							{
								num = 35;
								continue;
							}
							goto IL_05B8;
						case 12:
							num = 27;
							continue;
						case 13:
							if (this.ᜅ.DataType != 3)
							{
								num = 53;
								continue;
							}
							goto IL_08CA;
						case 14:
							num = 19;
							continue;
						case 15:
							if (this.ᜆ == null)
							{
								num = 10;
								continue;
							}
							goto IL_0800;
						case 16:
							switch (A_1)
							{
							case 0:
							{
								int num6 = h - 1;
								num = 51;
								continue;
							}
							case 1:
							{
								int num6 = h - 1;
								num = 2;
								continue;
							}
							case 2:
							{
								int num6 = h - 1;
								goto IL_082E;
							}
							default:
								num = 41;
								continue;
							}
							break;
						case 17:
							goto IL_013A;
						case 18:
						{
							int num6;
							if (num6 < 0)
							{
								num = 43;
								continue;
							}
							int num2;
							int num7 = num2 - w;
							num = 26;
							continue;
						}
						case 19:
							if (A_1 <= 2)
							{
								num = 44;
								continue;
							}
							goto IL_03E4;
						case 20:
							if (array != null)
							{
								num = 12;
								continue;
							}
							goto IL_0864;
						case 21:
							goto IL_039D;
						case 22:
							goto IL_083F;
						case 23:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_082E;
							default:
								if (false)
								{
								}
								goto IL_08A2;
							}
							break;
						case 24:
						{
							int num6;
							if (num6 < 0)
							{
								num = 0;
								continue;
							}
							int num2;
							int num7 = num2 - w;
							num = 58;
							continue;
						}
						case 25:
							goto IL_03BF;
						case 26:
							goto IL_013A;
						case 27:
							if (array.Length < h * w)
							{
								num = 56;
								continue;
							}
							goto IL_08A2;
						case 28:
							goto IL_05B8;
						case 29:
							if (A_1 >= 3)
							{
								num = 36;
								continue;
							}
							goto IL_03B9;
						case 30:
							return A_0;
						case 31:
						{
							int num2;
							int num7;
							if (num2 <= num7)
							{
								num = 50;
								continue;
							}
							int num4;
							int num5;
							array[num2] = array2[num5] - array3[num4];
							num2--;
							num4--;
							num5--;
							num = 57;
							continue;
						}
						case 32:
							goto IL_02A3;
						case 33:
							goto IL_0800;
						case 34:
						{
							int num3;
							num3 -= this.ᜆ.scanw - w;
							int num4;
							num4 -= this.ᜇ.scanw - w;
							int num6;
							num6--;
							num = 54;
							continue;
						}
						case 35:
							num = 39;
							continue;
						case 36:
							goto IL_0400;
						case 37:
							this.ᜈ = new DataBlkInt();
							num = 5;
							continue;
						case 38:
							goto IL_0359;
						case 39:
							if (this.ᜅ != null)
							{
								num = 8;
								continue;
							}
							goto IL_0375;
						case 40:
						{
							int num6;
							if (num6 < 0)
							{
								num = 46;
								continue;
							}
							int num2;
							int num7 = num2 - w;
							num = 42;
							continue;
						}
						case 41:
							num = 30;
							continue;
						case 42:
							goto IL_05F3;
						case 43:
							num = 21;
							continue;
						case 44:
							num = 11;
							continue;
						case 45:
							this.ᜇ = new DataBlkInt();
							num = 25;
							continue;
						case 46:
							num = 38;
							continue;
						case 47:
						{
							if (true)
							{
							}
							int num2;
							int num7;
							if (num2 <= num7)
							{
								num = 34;
								continue;
							}
							int num3;
							int num4;
							array[num2] = array4[num3] - array3[num4];
							num2--;
							num3--;
							num4--;
							num = 17;
							continue;
						}
						case 48:
						{
							int num2;
							int num7;
							if (num2 <= num7)
							{
								num = 7;
								continue;
							}
							array[num2] = array4[num2] + 2 * array3[num2] + array2[num2] >> 2;
							num2--;
							int num3;
							num3--;
							int num4;
							num4--;
							int num5;
							num5--;
							num = 55;
							continue;
						}
						case 49:
							goto IL_0676;
						case 50:
						{
							int num4;
							num4 -= this.ᜇ.scanw - w;
							int num5;
							num5 -= this.ᜈ.scanw - w;
							int num6;
							num6--;
							num = 22;
							continue;
						}
						case 51:
							goto IL_0618;
						case 52:
							goto IL_08CA;
						case 53:
							goto IL_0375;
						case 54:
							goto IL_0676;
						case 55:
							goto IL_05F3;
						case 56:
							goto IL_0864;
						case 57:
							goto IL_022B;
						case 58:
							goto IL_022B;
						}
						break;
						IL_013A:
						num = 47;
						continue;
						IL_022B:
						num = 31;
						continue;
						IL_0375:
						this.ᜅ = new DataBlkInt();
						num = 52;
						continue;
						IL_03BF:
						num = 3;
						continue;
						IL_03E4:
						num = 29;
						continue;
						IL_0405:
						this.ᜆ.w = (this.ᜇ.w = (this.ᜈ.w = A_0.w));
						this.ᜆ.h = (this.ᜇ.h = (this.ᜈ.h = A_0.h));
						this.ᜆ.ulx = (this.ᜇ.ulx = (this.ᜈ.ulx = A_0.ulx));
						this.ᜆ.uly = (this.ᜇ.uly = (this.ᜈ.uly = A_0.uly));
						this.ᜆ = (DataBlkInt)this.ᜀ.getInternCompData(this.ᜆ, 0);
						array4 = (int[])this.ᜆ.Data;
						this.ᜇ = (DataBlkInt)this.ᜀ.getInternCompData(this.ᜇ, 1);
						array3 = (int[])this.ᜇ.Data;
						this.ᜈ = (DataBlkInt)this.ᜀ.getInternCompData(this.ᜈ, 2);
						array2 = (int[])this.ᜈ.Data;
						num = 6;
						continue;
						IL_05B8:
						array = (int[])A_0.Data;
						num = 20;
						continue;
						IL_05F3:
						num = 48;
						continue;
						IL_0618:
						num = 40;
						continue;
						IL_0676:
						num = 18;
						continue;
						IL_0800:
						num = 1;
						continue;
						IL_082E:
						num = 49;
						continue;
						IL_083F:
						num = 24;
						continue;
						IL_0864:
						array = new int[h * w];
						A_0.Data = array;
						num = 23;
						continue;
						IL_08A2:
						num = 15;
						continue;
						IL_08CA:
						this.ᜅ.w = w;
						this.ᜅ.h = h;
						this.ᜅ.ulx = A_0.ulx;
						this.ᜅ.uly = A_0.uly;
						A_0 = this.ᜅ;
						num = 28;
					}
				}
				IL_02A3:
				IL_0359:
				IL_039D:
				return A_0;
				IL_03B9:
				throw new ArgumentException();
				IL_0400:
				return this.ᜀ.getInternCompData(A_0, A_1);
			}
		}

		// Token: 0x06006EDE RID: 28382 RVA: 0x0059F45C File Offset: 0x0059E45C
		private DataBlk ᜀ(DataBlk A_0, int A_1)
		{
			switch (0)
			{
			default:
			{
				int w;
				DataBlkInt dataBlkInt;
				for (;;)
				{
					w = A_0.w;
					int h = A_0.h;
					int num = 59;
					for (;;)
					{
						float[] array;
						int[] array2;
						int[] array3;
						int[] array4;
						switch (num)
						{
						case 0:
							goto IL_0597;
						case 1:
							goto IL_0519;
						case 2:
							goto IL_0623;
						case 3:
							goto IL_07A8;
						case 4:
							goto IL_01FD;
						case 5:
						{
							int num2;
							num2 -= this.ᜆ.scanw - w;
							int num3;
							num3 -= this.ᜇ.scanw - w;
							int num4;
							num4 -= this.ᜈ.scanw - w;
							int num5;
							num5--;
							num = 8;
							continue;
						}
						case 6:
						{
							int num2;
							num2 -= this.ᜆ.scanw - w;
							int num3;
							num3 -= this.ᜇ.scanw - w;
							int num4;
							num4 -= this.ᜈ.scanw - w;
							int num5;
							num5--;
							num = 63;
							continue;
						}
						case 7:
						{
							int num5;
							if (num5 < 0)
							{
								num = 13;
								continue;
							}
							int num7;
							int num6 = num7 - w;
							num = 3;
							continue;
						}
						case 8:
							goto IL_0AC3;
						case 9:
							if (this.ᜅ != null)
							{
								num = 66;
								continue;
							}
							goto IL_0623;
						case 10:
							this.ᜈ = new DataBlkInt();
							num = 4;
							continue;
						case 11:
							if (A_1 >= 3)
							{
								num = 29;
								continue;
							}
							goto IL_063F;
						case 12:
						{
							A_0.progressive = this.ᜆ.progressive || this.ᜇ.progressive || this.ᜈ.progressive;
							A_0.offset = 0;
							A_0.scanw = w;
							int num7 = w * h - 1;
							int num2 = this.ᜆ.offset + (h - 1) * this.ᜆ.scanw + w - 1;
							int num3 = this.ᜇ.offset + (h - 1) * this.ᜇ.scanw + w - 1;
							int num4 = this.ᜈ.offset + (h - 1) * this.ᜈ.scanw + w - 1;
							num = 32;
							continue;
						}
						case 13:
							num = 57;
							continue;
						case 14:
							goto IL_04D0;
						case 15:
							goto IL_0AC3;
						case 16:
						{
							int num2;
							num2 -= this.ᜆ.scanw - w;
							int num3;
							num3 -= this.ᜇ.scanw - w;
							int num4;
							num4 -= this.ᜈ.scanw - w;
							int num5;
							num5--;
							num = 14;
							continue;
						}
						case 17:
						{
							int num5;
							if (num5 < 0)
							{
								num = 41;
								continue;
							}
							int num7;
							int num6 = num7 - w;
							num = 56;
							continue;
						}
						case 18:
						{
							int num2;
							num2 += dataBlkInt.w - w;
							int num5;
							num5--;
							num = 65;
							continue;
						}
						case 19:
						{
							int num5;
							if (num5 < 0)
							{
								num = 49;
								continue;
							}
							int num7;
							int num6 = num7 - w;
							num = 48;
							continue;
						}
						case 20:
							goto IL_0773;
						case 21:
							num = 58;
							continue;
						case 22:
							goto IL_045F;
						case 23:
							goto IL_083C;
						case 24:
							if (this.ᜆ == null)
							{
								num = 35;
								continue;
							}
							goto IL_05FB;
						case 25:
							if (this.ᜅ.DataType != 4)
							{
								num = 2;
								continue;
							}
							goto IL_071E;
						case 26:
						{
							int num7;
							int num6;
							if (num7 <= num6)
							{
								num = 16;
								continue;
							}
							int num2;
							int num3;
							int num4;
							array[num7] = 0.299f * (float)array2[num2] + 0.587f * (float)array3[num3] + 0.114f * (float)array4[num4];
							num7--;
							num2--;
							num3--;
							num4--;
							num = 36;
							continue;
						}
						case 27:
							goto IL_0916;
						case 28:
							goto IL_096F;
						case 29:
						{
							dataBlkInt = new DataBlkInt(A_0.ulx, A_0.uly, w, h);
							this.ᜀ.getInternCompData(dataBlkInt, A_1);
							int[] array5 = (int[])dataBlkInt.Data;
							int num7 = w * h - 1;
							int num2 = dataBlkInt.offset + (h - 1) * dataBlkInt.scanw + w - 1;
							int num5 = h - 1;
							num = 23;
							continue;
						}
						case 30:
						{
							int num5;
							if (num5 < 0)
							{
								num = 21;
								continue;
							}
							int num7;
							int num6 = num7 - w;
							num = 33;
							continue;
						}
						case 31:
							num = 24;
							continue;
						case 32:
							switch (A_1)
							{
							case 0:
							{
								int num5 = h - 1;
								num = 45;
								continue;
							}
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_096A;
								default:
								{
									if (false)
									{
									}
									int num5 = h - 1;
									num = 15;
									continue;
								}
								}
								break;
							case 2:
							{
								int num5 = h - 1;
								num = 37;
								continue;
							}
							default:
								num = 62;
								continue;
							}
							break;
						case 33:
							goto IL_04AB;
						case 34:
							if (A_1 >= 0)
							{
								num = 42;
								continue;
							}
							goto IL_0645;
						case 35:
							goto IL_096A;
						case 36:
							goto IL_07A8;
						case 37:
							goto IL_059C;
						case 38:
							if (array != null)
							{
								num = 47;
								continue;
							}
							goto IL_0773;
						case 39:
						{
							if (true)
							{
							}
							int num7;
							int num6;
							if (num7 <= num6)
							{
								num = 18;
								continue;
							}
							int num2;
							int[] array5;
							array[num7] = (float)array5[num2];
							num7--;
							num2--;
							num = 1;
							continue;
						}
						case 40:
							goto IL_05FB;
						case 41:
							num = 22;
							continue;
						case 42:
							num = 50;
							continue;
						case 43:
							goto IL_04AB;
						case 44:
							goto IL_0A9B;
						case 45:
							goto IL_04D0;
						case 46:
							if (array.Length < w * h)
							{
								num = 20;
								continue;
							}
							goto IL_03BF;
						case 47:
							num = 46;
							continue;
						case 48:
							goto IL_0519;
						case 49:
							goto IL_085C;
						case 50:
							if (A_1 <= 2)
							{
								num = 31;
								continue;
							}
							goto IL_0645;
						case 51:
						{
							int num7;
							int num6;
							if (num7 <= num6)
							{
								num = 6;
								continue;
							}
							int num2;
							int num3;
							int num4;
							array[num7] = 0.5f * (float)array2[num2] - 0.41869f * (float)array3[num3] - 0.08131f * (float)array4[num4];
							num7--;
							num2--;
							num3--;
							num4--;
							num = 28;
							continue;
						}
						case 52:
							num = 9;
							continue;
						case 53:
							goto IL_071E;
						case 54:
						{
							int num7;
							int num6;
							if (num7 <= num6)
							{
								num = 5;
								continue;
							}
							int num2;
							int num3;
							int num4;
							array[num7] = -0.16875f * (float)array2[num2] - 0.33126f * (float)array3[num3] + 0.5f * (float)array4[num4];
							num7--;
							num2--;
							num3--;
							num4--;
							num = 43;
							continue;
						}
						case 55:
							if (this.ᜇ == null)
							{
								num = 61;
								continue;
							}
							goto IL_0A9B;
						case 56:
							goto IL_096F;
						case 57:
							goto IL_044E;
						case 58:
							goto IL_080C;
						case 59:
							if (A_0.DataType != 4)
							{
								num = 52;
								continue;
							}
							goto IL_0916;
						case 60:
							goto IL_03BF;
						case 61:
							this.ᜇ = new DataBlkInt();
							num = 44;
							continue;
						case 62:
							num = 0;
							continue;
						case 63:
							goto IL_059C;
						case 64:
							if (this.ᜈ == null)
							{
								num = 10;
								continue;
							}
							goto IL_01FD;
						case 65:
							goto IL_083C;
						case 66:
							num = 25;
							continue;
						}
						break;
						IL_01FD:
						this.ᜆ.w = (this.ᜇ.w = (this.ᜈ.w = A_0.w));
						this.ᜆ.h = (this.ᜇ.h = (this.ᜈ.h = A_0.h));
						this.ᜆ.ulx = (this.ᜇ.ulx = (this.ᜈ.ulx = A_0.ulx));
						this.ᜆ.uly = (this.ᜇ.uly = (this.ᜈ.uly = A_0.uly));
						this.ᜆ = (DataBlkInt)this.ᜀ.getInternCompData(this.ᜆ, 0);
						array2 = (int[])this.ᜆ.Data;
						this.ᜇ = (DataBlkInt)this.ᜀ.getInternCompData(this.ᜇ, 1);
						array3 = (int[])this.ᜇ.Data;
						this.ᜈ = (DataBlkInt)this.ᜀ.getInternCompData(this.ᜈ, 2);
						array4 = (int[])this.ᜈ.Data;
						num = 12;
						continue;
						IL_03BF:
						num = 34;
						continue;
						IL_04AB:
						num = 54;
						continue;
						IL_04D0:
						num = 7;
						continue;
						IL_0519:
						num = 39;
						continue;
						IL_059C:
						num = 17;
						continue;
						IL_05FB:
						num = 55;
						continue;
						IL_0623:
						this.ᜅ = new DataBlkFloat();
						num = 53;
						continue;
						IL_0645:
						num = 11;
						continue;
						IL_071E:
						this.ᜅ.w = w;
						this.ᜅ.h = h;
						this.ᜅ.ulx = A_0.ulx;
						this.ᜅ.uly = A_0.uly;
						A_0 = this.ᜅ;
						num = 27;
						continue;
						IL_0773:
						array = new float[h * w];
						A_0.Data = array;
						num = 60;
						continue;
						IL_07A8:
						num = 26;
						continue;
						IL_083C:
						num = 19;
						continue;
						IL_0916:
						array = (float[])A_0.Data;
						num = 38;
						continue;
						IL_096A:
						this.ᜆ = new DataBlkInt();
						num = 40;
						continue;
						IL_096F:
						num = 51;
						continue;
						IL_0A9B:
						num = 64;
						continue;
						IL_0AC3:
						num = 30;
					}
				}
				IL_044E:
				IL_045F:
				IL_0597:
				return A_0;
				IL_063F:
				throw new ArgumentException();
				IL_080C:
				return A_0;
				IL_085C:
				A_0.progressive = dataBlkInt.progressive;
				A_0.offset = 0;
				A_0.scanw = w;
				return A_0;
			}
			}
		}

		// Token: 0x06006EDF RID: 28383 RVA: 0x0059FF54 File Offset: 0x0059EF54
		public override void setTile(int x, int y)
		{
			int num = 5;
			for (;;)
			{
				this.ᜀ.setTile(x, y);
				this.tIdx = this.TileIdx;
				string text = (string)this.ᜁ.getTileDef(this.tIdx);
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (text.Equals(PdfNamedAction.b("\uea82\ue684\uf386", num)))
						{
							num2 = 2;
							continue;
						}
						goto IL_0138;
					case 1:
						goto IL_0136;
					case 2:
						goto IL_00BB;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0112;
						}
						goto Block_3;
					case 4:
						if (text.Equals(PdfNamedAction.b("\ued82\uea84\ue986\uec88", num)))
						{
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						num2 = 5;
						continue;
					case 5:
						goto IL_0112;
					}
					break;
					IL_0112:
					if (text.Equals(PdfNamedAction.b("\uf182\ue684\uf386", num)))
					{
						num2 = 1;
					}
					else
					{
						num2 = 0;
					}
				}
			}
			IL_00BB:
			this.ᜃ = 2;
			this.ᜀ();
			return;
			Block_3:
			if (false)
			{
			}
			this.ᜃ = 0;
			return;
			IL_0136:
			this.ᜃ = 1;
			this.ᜁ();
			return;
			IL_0138:
			throw new ArgumentException(PdfNamedAction.b("삂\uea84\uea86麗\ue48a\ue38c\uea8eﾐ\ue792떔\ue396\ueb98漢\uf39c\uec9e잠첢\ud7a4쪦좨\udfaa쒬삮\udfb0鎲\udbb4\ud8b6춸鮺쾼\udabeꋀ곂ꋄ꧆ꃈ뇊\ua8ccꯎ", num));
		}

		// Token: 0x06006EE0 RID: 28384 RVA: 0x005A00AC File Offset: 0x0059F0AC
		public override void nextTile()
		{
			int num = 10;
			for (;;)
			{
				this.ᜀ.nextTile();
				this.tIdx = this.TileIdx;
				string text = (string)this.ᜁ.getTileDef(this.tIdx);
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0110;
						}
						goto Block_3;
					case 1:
						if (text.Equals(PdfNamedAction.b("\ue687\ue589\ue28b\ueb8d", num)))
						{
							num2 = 0;
							continue;
						}
						num2 = 2;
						continue;
					case 2:
						goto IL_0110;
					case 3:
						goto IL_00B9;
					case 4:
						if (text.Equals(PdfNamedAction.b("\ue187\ue989\uf88b", num)))
						{
							num2 = 3;
							continue;
						}
						goto IL_0136;
					case 5:
						goto IL_0134;
					}
					break;
					IL_0110:
					if (text.Equals(PdfNamedAction.b("慎\ue989\uf88b", num)))
					{
						num2 = 5;
					}
					else
					{
						num2 = 4;
					}
				}
			}
			IL_00B9:
			this.ᜃ = 2;
			this.ᜀ();
			return;
			Block_3:
			if (false)
			{
			}
			this.ᜃ = 0;
			return;
			IL_0134:
			this.ᜃ = 1;
			this.ᜁ();
			return;
			IL_0136:
			throw new ArgumentException(PdfNamedAction.b("쮇\ue589\ue18bﺍﾏﲑ\uf193\uf895\uec97몙\ue89b\uec9d솟첡힣삥잧\ud8a9솫쾭쒯\udbb1\udbb3\ud8b5颷풹펻쪽\ue0bf냁ꇃꗅꟇ귉ꋋꟍ\uaacf럑냓", num));
		}

		// Token: 0x06006EE1 RID: 28385 RVA: 0x005A0204 File Offset: 0x0059F204
		// Note: this type is marked as 'beforefieldinit'.
		static ForwCompTransf()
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
			string[][] array = new string[1][];
			string[][] array2 = array;
			int num2 = 0;
			string[] array3 = new string[4];
			array3[0] = PdfNamedAction.b("쪆\uea88ﾊ", num);
			array3[1] = PdfNamedAction.b("\udc86떈ﾊ\ue48c\ue38e\uf490뎒ﲔ練ﶘﺚ\ue59cꆞﲠ莢ﺤ좦잨\ud7aa슬즮ힰ\ueeb2閴馶鞸閺", num);
			array3[2] = PdfNamedAction.b("풆麗\uee8a\uee8c\ue68e\uf790朗\uf094\ue496릘\uf29a\uf39c뾞횠쮢첤쒦솨讪\ud9ac욮\uddb0횲운鞶춸풺鶼쪾닀ꛂ\ue5c4ꛆ\ue9c8ꛊ료ꏎꗐ뫒ꗔ믖볘ﯚ뻜냞賠鏢諤触賨藪駬쿮藰臲铴駶諸鷺鋼跾氀ⴂ┄䤆昈缊栌⼎攐笒琔挖㤘漚甜瘞删\u0322䠤刦䔨弪䐬弮崰嘲ᔴ吶嘸嘺䴼倾⽀♂⭄㍆楈㽊㽌⹎㽐⁒㍔㡖⭘㙚絜㱞`\u0d62䕤ࡦݨݪᑬ佮፰ᙲ啴ᙶॸ\u0b7aᅼᙾ\ue480\ue782ꖄ\uee86\ue788ꮊ歷\ue68e\ufd90\uf692\ue694랖\ued98\uf39aﲜ\ueb9e膠삢쪤즦\udda8쪪쒬솮醰튲솴鞶햸\udeba\udcbc첾뗀\ue3c2뇄꿆믈껊\ua8cc\uefce닐볒룔Ꟗ뛘뗚룜뇞闠郢엤蛦蟨迪췬飮駰鳲蛴鋶\ud9f8飺鋼鋾焀氂欄戆月缊縌⼎瀐愒瀔㜖椘椚爜簞䐠倢嘤䈦䴨ପ娬䘮䔰嬲ᔴ䌶儸帺ᴼ䰾\u2040⹂⁄杆㹈⩊㭌⩎㵐㙒⅔睖㽘㉚ㅜ⭞Ѡᅢᙤ䝦ࡨժ६佮pٲᑴ\u1976൸ቺݼṾ\uf580\uea82\uea84\ue986ꦈﾊ\uf48cﾎ\uf490붒떔\ude96ﾘ뮚\ue99c\uf79e쒠莢튤욦\udfa8캪솬쪮얰鎲솴얶\ud8b8햺캼\ud9be껀뇂\ua8c4\ue7c6ꃈ룊\uedcc뷎듐ꗒ냔ꗖ\uaad8닚뿜돞蓠쏢췤郦\udce8鏪\udeec쿮韰髲駴菶鳸觺퓼폾℀眂洄戆⤈夊栌礎琐愒昔縖笘眚砜㼞戠䰢䠤圦䘨䔪䠬䄮䔰ጲ愴䔶堸唺丼夾⹀ㅂ⡄♆㵈≊≌ⅎ煐筒ݔᑖ൘牚絜㙞በ䍢ѤᝦᥨݪѬ੮ᕰ嵲啴㹶ὸ孺፼ၾ\uf580ꎂ궄\uf086낈\uf38a몌꾎\uf790朗璉\ue396ﲘ\ue99a뒜뎞膠힢춤슦覨\ue2aa\udfac\uddae풰얲킴얶쪸튺\udfbc펾꓀\ue3c2蛄\ua8c6\ua4c8믊ꋌꇎ듐뷒ꇔ\uf7d6跘\ua9da볜뇞鋠藢諤闦蓨諪駬蛮黰鷲헴\udff6냸룺ꧼ훾℀樂瘄✆簈砊栌欎㼐", num);
			array2[num2] = array3;
			ForwCompTransf.ᜉ = array;
		}

		// Token: 0x04005CD6 RID: 23766
		public const int NONE = 0;

		// Token: 0x04005CD7 RID: 23767
		public const int FORW_RCT = 1;

		// Token: 0x04005CD8 RID: 23768
		public const int FORW_ICT = 2;

		// Token: 0x04005CD9 RID: 23769
		public const char OPT_PREFIX = 'M';

		// Token: 0x04005CDA RID: 23770
		private BlkImgDataSrc ᜀ;

		// Token: 0x04005CDB RID: 23771
		private CompTransfSpec ᜁ;

		// Token: 0x04005CDC RID: 23772
		private AnWTFilterSpec ᜂ;

		// Token: 0x04005CDD RID: 23773
		private byte[] \u25D9\u0080\u0099\u00A2;

		// Token: 0x04005CDE RID: 23774
		private int ᜃ;

		// Token: 0x04005CDF RID: 23775
		private int[] ᜄ;

		// Token: 0x04005CE0 RID: 23776
		private bool \u2460\u0089\u009A\u0082;

		// Token: 0x04005CE1 RID: 23777
		private DataBlk ᜅ;

		// Token: 0x04005CE2 RID: 23778
		private DataBlkInt ᜆ;

		// Token: 0x04005CE3 RID: 23779
		private DataBlkInt ᜇ;

		// Token: 0x04005CE4 RID: 23780
		private DataBlkInt ᜈ;

		// Token: 0x04005CE5 RID: 23781
		private static readonly string[][] ᜉ;
	}
}
