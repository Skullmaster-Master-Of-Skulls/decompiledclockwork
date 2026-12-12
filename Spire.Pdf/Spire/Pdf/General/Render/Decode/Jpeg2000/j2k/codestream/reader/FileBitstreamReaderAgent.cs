using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.decoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.decoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization.dequantizer;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream.reader
{
	// Token: 0x0200002C RID: 44
	public class FileBitstreamReaderAgent : BitstreamReaderAgent
	{
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600014D RID: 333 RVA: 0x0005492C File Offset: 0x0005392C
		public virtual CBlkInfo[][][][][] CBlkInfo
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
				return this.\u1719;
			}
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00054970 File Offset: 0x00053970
		public virtual int getNumTileParts(int t)
		{
			int num = 2;
			int num2 = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 1:
					num2 = 3;
					continue;
				case 2:
					goto IL_00B3;
				case 3:
					if (this.ᜃ[t] == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_00B5;
				}
				if (this.ᜃ == null)
				{
					break;
				}
				num2 = 1;
			}
			IL_0069:
			throw new ApplicationException(PdfNamedAction.b("푿\ueb81\ue883\ue385ꢇ", num) + t + PdfNamedAction.b("ꁿ\uec81\ueb83\uf285ꢇ\uec89\ue38bﮍﺏ\uf691뒓ﾕ\uf697몙\uf59b\uf09d킟힡킣蚥쮧얩좫쮭쎯욱욳펵\ud9b7ힹ銻", num));
			IL_00B3:
			goto IL_0069;
			IL_00B5:
			return this.ᜃ[t].Length;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00054A3C File Offset: 0x00053A3C
		public FileBitstreamReaderAgent(HeaderDecoder hd, RandomAccessIO ehs, DecoderSpecs decSpec, ParameterList pl, bool cdstrInfo, HeaderInfo hi)
		{
			int num = 3;
			this.ᜀ = true;
			base..ctor(hd, decSpec);
			this.ᜁ = pl;
			this.ᜅ = cdstrInfo;
			this.\u1718 = hi;
			string text = PdfNamedAction.b("슀\uec82\ue184\ue286愈ﾊﾌ\uea8e\uf090ﺒ떔\uf296\uf598ﺚ\uf09c爵쾠힢횤螦삨얪쮬삮쎰\udeb2풴쎶킸풺펼龾\ua8c0귂\ue5c4ꗆ냈뿊\ua8cc볎\uf1d0\ufbd2뫔뇖뿘\ua8da룜ꯞ췠쏢釤裦鷨諪臬쿮鷰雲鯴郶跸鏺퇼\udffe椀昂搄挆氈礊ⴌ挎琐紒爔挖焘㈚✜ᔞ⬠", num);
			this.\u171B = pl.getBooleanParameter(PdfNamedAction.b("\uf180\uec82\ue684\ud886\uf888ﺊ\ue48cﮎ", num));
			pl.getBooleanParameter(PdfNamedAction.b("\uf180\ue282\uf784\uf486\ue088\ue58a\uea8c", num));
			try
			{
				this.trate = pl.getFloatParameter(PdfNamedAction.b("\uf380\ue282\uf184\ue286", num));
				if (this.trate == -1f)
				{
					this.trate = float.MaxValue;
				}
				goto IL_0DA8;
			}
			catch (FormatException)
			{
				throw new ApplicationException(PdfNamedAction.b("좀\ued82\uf384\ue686\ue588\ue28a\ue98c꾎\ue790\uf292璉\ue296ﲘ뮚\uf49c\uf19e膠蒢\ud7a4욦\udda8캪説辮\udeb0쎲솴\udeb6횸햺螼龾", num) + pl.getParameter(PdfNamedAction.b("\uf380\ue282\uf184\ue286", num)));
			}
			catch (ArgumentException)
			{
				throw new ApplicationException(PdfNamedAction.b("Ꚁ\uf182\ue484\uf386\uec88겊권\ue08e\ue190\ue792ﲔ\uf896\uf798뮚\uf49c\uec9e膠캢첤풦\udaa8슪쎬좮", num));
			}
			goto IL_0264;
			IL_01AE:
			this.ᜐ = !pl.getBooleanParameter(PdfNamedAction.b("\uf180\ue282\uf784\uf486\ue088\ue58a\uea8c", num));
			int intParameter;
			try
			{
				intParameter = pl.getIntParameter(PdfNamedAction.b("\uef80\ue082\ue784\ud886\uf888ﺊ\ue48cﮎ", num));
				goto IL_03D5;
			}
			catch (FormatException)
			{
				throw new ApplicationException(PdfNamedAction.b("좀\ued82\uf384\ue686\ue588\ue28a\ue98c꾎\ue790\uf292璉\ue296ﲘ뮚\uf49c\uf19e膠蒢쮤쒦쮨\uf4aa\udcac\udaae\ud8b0잲銴鞶횸쮺즼횾껀귂ￄ\ue7c6", num) + pl.getParameter(PdfNamedAction.b("\uef80\ue082\ue784\ud886\uf888ﺊ\ue48cﮎ", num)));
			}
			catch (ArgumentException)
			{
				throw new ApplicationException(PdfNamedAction.b("Ꚁ\ued82\ue684\ue586횈慠\uf88c\ue68e\ue590뒒떔\uf896\ue998\uef9a\uf49c\uf09e쾠莢첤풦覨욪쒬\udcae슰\udab2\udbb4킶", num));
			}
			goto IL_02F2;
			IL_0264:
			this.trate = (float)this.tnbytes * 8f / (float)hd.MaxCompImgWidth / (float)hd.MaxCompImgHeight;
			goto IL_01AE;
			IL_02F2:
			int num2;
			this.ᜆ[num2] = this.ᜄ[num2];
			if (this.ᜅ)
			{
				MsgLogger msgLogger = FacilityManager.getMsgLogger();
				string text2;
				if ((text2 = hi.toStringTileHeader(num2, this.ᜇ[num2].Length)) == null)
				{
					text2 = "";
				}
				msgLogger.println(text2, 2, 2);
			}
			num2++;
			goto IL_069F;
			Block_10:
			try
			{
				IL_0371:
				this.\u171A = pl.getIntParameter(PdfNamedAction.b("\ued80\udc82\uf484\uf286\ue088ﾊ", num));
				goto IL_0448;
			}
			catch (FormatException)
			{
				throw new ApplicationException(PdfNamedAction.b("좀\ued82\uf384\ue686\ue588\ue28a\ue98c꾎\ue790\uf292璉\ue296ﲘ뮚\uf49c\uf19e膠蒢즤\uf8a6\ud8a8\udeaa쒬\udbae隰鎲\udab4잶춸튺튼톾\ufbc0\ue3c2", num) + pl.getParameter(PdfNamedAction.b("\ued80\udc82\uf484\uf286\ue088ﾊ", num)));
			}
			catch (ArgumentException)
			{
				throw new ApplicationException(PdfNamedAction.b("Ꚁ\uef82\uda84\uf686ﲈ\ue28a歷ꢎ놐ﲒ\ue594\ue396\uf098\uf49a\uf39c뾞좠킢薤쪦삨\ud8aa\udeac욮\udfb0풲", num));
			}
			goto IL_03D5;
			IL_0448:
			this.ᜂ = ehs;
			this.pktDec = new PktDecoder(decSpec, hd, ehs, this, this.ᜐ, intParameter);
			this.\u1714 = new int[this.nt];
			this.ᜈ = new int[this.nt];
			this.ᜇ = new int[this.nt][];
			this.\u1716 = new int[this.nt][];
			this.ᜃ = new int[this.nt][];
			this.\u1712 = new int[this.nt];
			this.ᜉ = new int[this.nt];
			this.ᜎ = new int[this.nt][];
			this.ᜄ = new int[this.nt];
			this.ᜆ = new int[this.nt];
			hd.nTileParts = new int[this.nt];
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int mainHeadOff = hd.mainHeadOff;
			this.ᜌ = this.ᜂ.Pos - mainHeadOff;
			this.ᜍ = this.ᜌ;
			if (intParameter == -1)
			{
				this.anbytes = this.ᜌ;
			}
			else
			{
				this.anbytes = 0;
			}
			object obj = text;
			text = string.Concat(new object[]
			{
				obj,
				PdfNamedAction.b("첀\ue282\uec84\ue986ꦈ\ue38a\ue88c\uee8e\uf590\uf692\ue794랖\uf598ﺚ\uf39c\uf89e햠쮢薤螦覨讪鞬辮", num),
				mainHeadOff,
				PdfNamedAction.b("궀ꎂ", num),
				this.ᜌ,
				PdfNamedAction.b("궀ꎂ", num),
				this.ᜌ,
				PdfNamedAction.b("讀", num)
			});
			if (this.anbytes > this.tnbytes)
			{
				throw new ApplicationException(PdfNamedAction.b("펀\ue682\uf484\uf286\uec88\uf88a歷\uea8e\uf590뎒\uf794ﺖ\ued98\ue99aﲜ\ueb9e쒠莢첤풦覨\udfaa슬삮醰삲\ud8b4횶햸ힺ鎼", num));
			}
			bool flag = false;
			this.ᜋ = 0.0;
			this.ᜑ = this.nt;
			int num6 = this.nt;
			int num8;
			for (;;)
			{
				try
				{
					while (this.ᜑ != 0)
					{
						int pos = this.ᜂ.Pos;
						try
						{
							num3 = this.ᜀ();
							if (this.\u1717)
							{
								break;
							}
							num4 = this.\u1712[num3];
							if (this.ᜀ)
							{
								this.ᜇ[num3][num4] = this.ᜂ.length() - 2 - pos;
							}
						}
						catch (EndOfStreamException ex)
						{
							this.ᜃ[num3][num4] = this.ᜂ.length();
							throw ex;
						}
						int pos2 = this.ᜂ.Pos;
						if (this.ᜐ && intParameter == -1 && pos2 - mainHeadOff > this.tnbytes)
						{
							this.ᜃ[num3][num4] = this.ᜂ.length();
							flag = true;
							break;
						}
						this.ᜃ[num3][num4] = pos2;
						this.ᜎ[num3][num4] = pos2 - pos;
						object obj2 = text;
						text = string.Concat(new object[]
						{
							obj2,
							PdfNamedAction.b("햀\uea82\ue984\ue286ꒈﮊ\uec8cﶎ\ue590뎒", num),
							num4,
							PdfNamedAction.b("ꆀ\uec82\ue384Ꞇﶈ\ue28a\ue18c\uea8e놐", num),
							num3,
							PdfNamedAction.b("ꆀ릂ꖄ", num),
							pos,
							PdfNamedAction.b("궀ꎂ", num),
							this.ᜇ[num3][num4],
							PdfNamedAction.b("궀ꎂ", num),
							this.ᜎ[num3][num4],
							PdfNamedAction.b("讀", num)
						});
						this.ᜈ[num3] += this.ᜇ[num3][num4];
						this.ᜉ[num3] += this.ᜎ[num3][num4];
						this.ᜋ += (double)this.ᜇ[num3][num4];
						if (this.ᜐ)
						{
							if (this.anbytes + this.ᜇ[num3][num4] > this.tnbytes)
							{
								this.anbytes += this.ᜎ[num3][num4];
								this.ᜍ += this.ᜎ[num3][num4];
								flag = true;
								this.ᜄ[num3] += this.tnbytes - this.anbytes;
								break;
							}
							this.anbytes += this.ᜎ[num3][num4];
							this.ᜍ += this.ᜎ[num3][num4];
							this.ᜄ[num3] += this.ᜇ[num3][num4] - this.ᜎ[num3][num4];
						}
						else
						{
							if (this.anbytes + this.ᜎ[num3][num4] > this.tnbytes)
							{
								break;
							}
							this.anbytes += this.ᜎ[num3][num4];
							this.ᜍ += this.ᜎ[num3][num4];
						}
						if (num5 == 0)
						{
							this.ᜊ = this.ᜎ[num3][num4];
						}
						this.\u1712[num3]++;
						this.ᜂ.seek(pos + this.ᜇ[num3][num4]);
						this.ᜑ--;
						num6--;
						num5++;
						if (this.ᜀ)
						{
							if (this.ᜑ != 0)
							{
								FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("튀\uec82\ue884\ue286ꦈﾊ\ue48c\ue38e\uf490뺒\ue594\uf696\ueb98\uef9a\uee9c뾞즠슢펤슦覨얪슬\udbae醰톲킴튶ힸ鮺\udbbc킾듀귂ꇄ\ue9c6\ue9c8鿊ꗌ\uaace\uf1d0냒뫔돖볘\ua8da\ua9dc귞蓠苢裤쟦蓨諪铬쿮鏰雲헴银雸觺迼諾焀眂怄挆✈", num));
								break;
							}
							break;
						}
					}
					goto IL_0188;
				}
				catch (EndOfStreamException)
				{
					if (this.ᜅ)
					{
						FacilityManager.getMsgLogger().printmsg(1, text);
					}
					FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("슀\uec82\ue184\ue286愈ﾊﾌ\uea8e\uf090ﺒ떔\ue396\ueb98\uee9a\uf39cﲞ삠힢삤쎦覨슪쎬辮얰\udab2\ud9b4튶馸", num) + num3);
					int num7 = this.ᜂ.length();
					if (num7 < this.tnbytes)
					{
						this.tnbytes = num7;
						this.trate = (float)this.tnbytes * 8f / (float)hd.MaxCompImgWidth / (float)hd.MaxCompImgHeight;
					}
					if (!this.ᜐ)
					{
						this.ᜁ();
					}
					while (pl.getParameter(PdfNamedAction.b("\uf380\ue682\uf684", num)) != null)
					{
						try
						{
							this.targetRes = pl.getIntParameter(PdfNamedAction.b("\uf380\ue682\uf684", num));
							if (this.targetRes < 0)
							{
								throw new ArgumentException(PdfNamedAction.b("튀\uf382\ue084\ue486\ue088\ued8a\ue48c\uea8e\uf590뎒ﮔ\uf296ﺘ漢\ue99c\uf69e힠욢薤햦첨\ud8aa슬쎮쒰잲\udcb4\ud8b6ힸ鮺톼\udabe럀ꛂ꧄\ue7c6ꃈꗊ꧌\uaace꧐\ue9d2\uf5d4", num) + this.targetRes);
							}
							goto IL_0D0C;
						}
						catch (FormatException)
						{
							throw new ArgumentException(PdfNamedAction.b("좀\ued82\uf384\ue686\ue588\ue28a\ue98c꾎\ue390\uf692\ue694\uf896\uf598\uee9a\ue99c\uf69e캠춢薤쮦첨\uddaa좬쎮醰\udab2\udbb4펶\udcb8쎺鶼鞾\ue6c0\ueec2럄ꋆ뫈\uecca\uedccꃎꇐ\ua7d2볔룖럘\uf2da\ufddc", num) + pl.getParameter(PdfNamedAction.b("\uf380\ue682\uf684", num)));
						}
						continue;
						IL_0D0C:
						num8 = decSpec.dls.Min;
						if (this.targetRes > num8)
						{
							FacilityManager.getMsgLogger().printmsg(2, string.Concat(new object[]
							{
								PdfNamedAction.b("튀\uf382\ue084\ue486\ue088\ued8a\ue48c\uea8e\uf590뎒\ue794\uf296\uea98\uf49a\uf19c\uea9e햠쪢쪤즦覨잪좬\ud9ae풰\udfb2閴龶", num),
								this.targetRes,
								PdfNamedAction.b("\ua880ꎂ\uec84\uf486ꦈ\ue78a\uec8cﶎ\uf690\uf692\ue794랖\ued98\uf39aﲜ\uf19e膠힢춤슦覨욪첬\ud7ae\ud8b0\udeb2살\udab6馸춺\udcbc펾듀ꛂ\uebc4\ue7c6髈껊만믎룐뷒닔\uf7d6냘꿚\ufddcꯞ軠쏢", num),
								num8,
								PdfNamedAction.b("ꆀꮂ\ue884\ue686\uf188\ue28a\ue08c搜ﲐ뎒\ue394\uf696\uf598\uee9a\uf89c뚞", num)
							}));
							this.targetRes = num8;
						}
						for (int i = 0; i < this.nt; i++)
						{
							this.ᜆ[i] = this.ᜄ[i];
						}
						return;
					}
					this.targetRes = decSpec.dls.Min;
					goto IL_0D0C;
				}
				break;
				IL_0188:
				this.ᜑ = 0;
				if (pl.getParameter(PdfNamedAction.b("\uf380\ue682\uf684", num)) == null)
				{
					break;
				}
				try
				{
					this.targetRes = pl.getIntParameter(PdfNamedAction.b("\uf380\ue682\uf684", num));
					if (this.targetRes < 0)
					{
						throw new ArgumentException(PdfNamedAction.b("튀\uf382\ue084\ue486\ue088\ued8a\ue48c\uea8e\uf590뎒ﮔ\uf296ﺘ漢\ue99c\uf69e힠욢薤햦첨\ud8aa슬쎮쒰잲\udcb4\ud8b6ힸ鮺톼\udabe럀ꛂ꧄\ue7c6ꃈꗊ꧌\uaace꧐\ue9d2\uf5d4", num) + this.targetRes);
					}
					goto IL_0E0C;
				}
				catch (FormatException)
				{
					throw new ArgumentException(PdfNamedAction.b("좀\ued82\uf384\ue686\ue588\ue28a\ue98c꾎\ue390\uf692\ue694\uf896\uf598\uee9a\ue99c\uf69e캠춢薤쮦첨\uddaa좬쎮醰\udab2\udbb4펶\udcb8쎺鶼鞾\ue6c0\ueec2럄ꋆ뫈\uecca\uedccꃎꇐ\ua7d2볔룖럘\uf2da\ufddc", num) + pl.getParameter(PdfNamedAction.b("\uf380\ue682\uf684", num)));
				}
			}
			this.targetRes = decSpec.dls.Min;
			goto IL_0E0C;
			IL_03D5:
			if (intParameter != -1 && !this.ᜐ)
			{
				throw new ApplicationException(PdfNamedAction.b("슀\ue282\ueb84\ue986\ue688ﾊ권搜\ue290\uf692떔몖\ue998漢\uef9c\uec9e좠춢스螦좨얪즬辮鲰\uddb2횴햶\ue6b8쪺좼횾뗀\ue3c2ꛄ\ua8c6ꟈ꿊\ua4cc믎룐볒믔\uf7d6룘꿚\ufddcꯞ觠蛢엤铦裨蛪裬쿮藰髲飴鋶ퟸ", num));
			}
			goto IL_0371;
			IL_069F:
			if (num2 >= this.nt)
			{
				return;
			}
			goto IL_02F2;
			try
			{
				IL_0DA8:
				this.tnbytes = pl.getIntParameter(PdfNamedAction.b("\uef80\ue182ﲄ\uf386\uec88\uf88a", num));
				goto IL_00C0;
			}
			catch (FormatException)
			{
				throw new ApplicationException(PdfNamedAction.b("좀\ued82\uf384\ue686\ue588\ue28a\ue98c꾎\ue790\uf292璉\ue296ﲘ뮚\uf49c\uf19e膠蒢쮤얦킨\udfaa좬\udcae隰鎲\udab4잶춸튺튼톾\ufbc0\ue3c2", num) + pl.getParameter(PdfNamedAction.b("\uef80\ue182ﲄ\uf386\uec88\uf88a", num)));
			}
			catch (ArgumentException)
			{
				throw new ApplicationException(PdfNamedAction.b("Ꚁ\ued82\ue784ﺆﶈ\uee8aﺌꢎ놐ﲒ\ue594\ue396\uf098\uf49a\uf39c뾞좠킢薤쪦삨\ud8aa\udeac욮\udfb0풲", num));
			}
			goto IL_0E0C;
			IL_00C0:
			ParameterList defaultParameterList = pl.DefaultParameterList;
			bool flag2 = (float)this.tnbytes != defaultParameterList.getFloatParameter(PdfNamedAction.b("\uef80\ue182ﲄ\uf386\uec88\uf88a", num));
			if (flag2)
			{
				goto IL_0264;
			}
			this.tnbytes = (int)(this.trate * (float)hd.MaxCompImgWidth * (float)hd.MaxCompImgHeight) / 8;
			if (this.tnbytes < 0)
			{
				this.tnbytes = int.MaxValue;
				goto IL_01AE;
			}
			goto IL_01AE;
			IL_0E0C:
			num8 = decSpec.dls.Min;
			if (this.targetRes > num8)
			{
				FacilityManager.getMsgLogger().printmsg(2, string.Concat(new object[]
				{
					PdfNamedAction.b("튀\uf382\ue084\ue486\ue088\ued8a\ue48c\uea8e\uf590뎒\ue794\uf296\uea98\uf49a\uf19c\uea9e햠쪢쪤즦覨잪좬\ud9ae풰\udfb2閴龶", num),
					this.targetRes,
					PdfNamedAction.b("\ua880ꎂ\uec84\uf486ꦈ\ue78a\uec8cﶎ\uf690\uf692\ue794랖\ued98\uf39aﲜ\uf19e膠힢춤슦覨욪첬\ud7ae\ud8b0\udeb2살\udab6馸쮺튼첾닀ꫂꟄꯆ곈\ue5ca\uedcc鳎듐\ua7d2ꇔ뻖럘볚\ufddc뛞闠쏢釤裦짨", num),
					num8,
					PdfNamedAction.b("ꆀꮂ\ue884\ue686\uf188\ue28a\ue08c搜ﲐ뎒\ue594\uf896\uea98\ue89a\uf49cﶞ춠욢貤", num)
				}));
				this.targetRes = num8;
			}
			if (this.ᜅ)
			{
				FacilityManager.getMsgLogger().printmsg(1, text);
			}
			if (!this.\u1717 && !this.ᜀ)
			{
				try
				{
					if (!flag && !this.ᜀ && this.ᜂ.readShort() != -39)
					{
						FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("쒀첂욄Ꞇ\ue488\uea8aﾌ\ue48e\uf490\ue192떔練\uf698\uef9a붜咽캠횢쮤쎦螨讪\ueeac삮햰횲운쎶쮸\udeba\udcbc튾\ue1c0ꫂ뛄\ue7c6\uaac8\ua4ca뿌뷎ꓐꏒꇔ닖뷘\uf5da", num));
					}
					goto IL_03E9;
				}
				catch (EndOfStreamException)
				{
					FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("쒀첂욄Ꞇ\ue488\uea8aﾌ\ue48e\uf490\ue192떔ﺖ\uea98뮚\uf09c\uf69e튠킢첤즦캨", num));
					goto IL_03E9;
				}
				goto Block_10;
			}
			IL_03E9:
			if (!this.ᜐ)
			{
				this.ᜁ();
			}
			else if (this.ᜂ.Pos >= this.tnbytes)
			{
				this.anbytes += 2;
			}
			num2 = 0;
			goto IL_069F;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x000559B0 File Offset: 0x000549B0
		private void ᜁ()
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				int num4;
				for (;;)
				{
					int tnbytes = this.tnbytes;
					this.anbytes += 2;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							int num3;
							if (num3 <= 0)
							{
								num2 = 5;
								continue;
							}
							int num5;
							num4 -= (this.ᜄ[num3] = (int)((double)num5 * ((double)this.ᜈ[num3] / this.ᜋ)));
							num3--;
							num2 = 1;
							continue;
						}
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_005F;
							default:
								if (false)
								{
								}
								goto IL_00FF;
							}
							break;
						case 2:
							goto IL_0068;
						case 3:
						{
							if (this.anbytes > tnbytes)
							{
								goto IL_005F;
							}
							num4 = tnbytes - this.anbytes;
							int num5 = num4;
							int num3 = this.nt - 1;
							num2 = 4;
							continue;
						}
						case 4:
							goto IL_00FF;
						case 5:
							goto IL_0126;
						}
						break;
						IL_005F:
						num2 = 2;
						continue;
						IL_00FF:
						if (true)
						{
						}
						num2 = 0;
					}
				}
				IL_0068:
				throw new ApplicationException(PdfNamedAction.b("횃\ue385驪ﾉ\ue98bﶍ\ue48f\uf791\uf093뚕流\uf399\ue89b\uec9d솟횡솣蚥솧\ud9a9貫\udaad\udfaf\uddb1钳억햷\udbb9킻튽\ue0bf꓁ꯃ듅\ue8c7뫉귋볍ꏏ믑뫓뇕", num));
				IL_0126:
				this.ᜄ[0] = num4;
				return;
			}
			}
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00055AF0 File Offset: 0x00054AF0
		private int ᜀ()
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num5;
				int num7;
				int num10;
				int num13;
				int num14;
				for (;;)
				{
					HeaderInfo.SOT newSOT = this.\u1718.NewSOT;
					short num2 = this.ᜂ.readShort();
					int num3 = 16;
					for (;;)
					{
						int[] array2;
						int num11;
						int num17;
						switch (num3)
						{
						case 0:
						{
							int num4;
							if (num4 >= this.\u1714[num5] - 1)
							{
								num3 = 25;
								continue;
							}
							int[] array;
							this.ᜇ[num5][num4] = array[num4];
							num4++;
							num3 = 55;
							continue;
						}
						case 1:
							num3 = 8;
							continue;
						case 2:
							goto IL_0A33;
						case 3:
						{
							int num6;
							if (num6 >= this.\u1714[num5] - 1)
							{
								num3 = 7;
								continue;
							}
							int[] array;
							this.ᜎ[num5][num6] = array[num6];
							num6++;
							num3 = 29;
							continue;
						}
						case 4:
						{
							array2 = this.ᜎ[num5];
							this.ᜎ[num5] = new int[num7];
							int num8 = 0;
							num3 = 24;
							continue;
						}
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0828;
							default:
							{
								if (false)
								{
								}
								array2 = this.\u1716[num5];
								this.\u1716[num5] = new int[num7];
								int num9 = 0;
								num3 = 63;
								continue;
							}
							}
							break;
						case 6:
							if (num10 > 254)
							{
								num3 = 50;
								continue;
							}
							num7 = (int)(this.ᜂ.read() + 1);
							newSOT.tnsot = num7;
							this.\u1718.sotValue[string.Concat(new object[]
							{
								PdfNamedAction.b("ﲇ", num),
								num5,
								PdfNamedAction.b("힇ﺉﲋ", num),
								num10
							})] = newSOT;
							num3 = 21;
							continue;
						case 7:
							goto IL_041C;
						case 8:
							goto IL_041C;
						case 9:
							goto IL_065F;
						case 10:
							if (this.\u1714[num5] == this.ᜇ.Length)
							{
								num3 = 46;
								continue;
							}
							num11 = 1;
							num3 = 26;
							continue;
						case 11:
						{
							int num12;
							if (num12 >= this.\u1714[num5] - 1)
							{
								num3 = 65;
								continue;
							}
							int[] array;
							this.ᜃ[num5][num12] = array[num12];
							num12++;
							num3 = 12;
							continue;
						}
						case 12:
							goto IL_0789;
						case 13:
							goto IL_0739;
						case 14:
							if (num5 > 65534)
							{
								num3 = 23;
								continue;
							}
							num13 = this.ᜂ.readInt();
							newSOT.psot = num13;
							num3 = 40;
							continue;
						case 15:
							num3 = 10;
							continue;
						case 16:
							if (num2 != -112)
							{
								num3 = 67;
								continue;
							}
							this.\u1717 = false;
							num14 = this.ᜂ.readUnsignedShort();
							newSOT.lsot = num14;
							num3 = 27;
							continue;
						case 17:
							num3 = 33;
							continue;
						case 18:
							if (this.\u1714[num5] != 0)
							{
								num3 = 15;
								continue;
							}
							goto IL_098A;
						case 19:
						{
							array2 = this.ᜃ[num5];
							this.ᜃ[num5] = new int[num7];
							int num15 = 0;
							num3 = 44;
							continue;
						}
						case 20:
							goto IL_09D3;
						case 21:
							if (num7 == 0)
							{
								num3 = 38;
								continue;
							}
							num3 = 62;
							continue;
						case 22:
							goto IL_07DE;
						case 23:
							goto IL_085E;
						case 24:
							goto IL_0305;
						case 25:
						{
							int[] array = this.\u1716[num5];
							this.\u1716[num5] = new int[num7];
							int num16 = 0;
							num3 = 36;
							continue;
						}
						case 26:
							goto IL_08B7;
						case 27:
							if (num14 != 10)
							{
								num3 = 61;
								continue;
							}
							goto IL_0828;
						case 28:
							goto IL_08B7;
						case 29:
							goto IL_032E;
						case 30:
						{
							int num9;
							if (num9 >= num7 - num11)
							{
								num3 = 19;
								continue;
							}
							this.\u1716[num5][num9] = array2[num9];
							num9++;
							num3 = 52;
							continue;
						}
						case 31:
							goto IL_0305;
						case 32:
							if (num2 == -39)
							{
								num3 = 41;
								continue;
							}
							goto IL_0A59;
						case 33:
							if (num10 >= 0)
							{
								num3 = 60;
								continue;
							}
							goto IL_02C3;
						case 34:
							if ((this.hd.NumFoundMarkSeg & 8192) != 0)
							{
								num3 = 9;
								continue;
							}
							goto IL_0615;
						case 35:
							goto IL_0739;
						case 36:
							goto IL_09D3;
						case 37:
							if (num17 >= num7 - num11)
							{
								num3 = 5;
								continue;
							}
							this.ᜇ[num5][num17] = array2[num17];
							num17++;
							num3 = 35;
							continue;
						case 38:
							num3 = 18;
							continue;
						case 39:
							if (num13 < 0)
							{
								num3 = 57;
								continue;
							}
							num10 = (int)this.ᜂ.read();
							newSOT.tpsot = num10;
							num3 = 56;
							continue;
						case 40:
							this.ᜀ = num13 == 0;
							if (true)
							{
							}
							num3 = 39;
							continue;
						case 41:
							goto IL_018D;
						case 42:
							this.ᜑ += num7 - 1;
							this.\u1714[num5] = num7;
							this.ᜇ[num5] = new int[num7];
							this.\u1716[num5] = new int[num7];
							this.ᜃ[num5] = new int[num7];
							this.ᜎ[num5] = new int[num7];
							num3 = 58;
							continue;
						case 43:
							goto IL_0615;
						case 44:
							goto IL_0A33;
						case 45:
						{
							int num8;
							if (num8 >= num7 - num11)
							{
								num3 = 1;
								continue;
							}
							this.ᜎ[num5][num8] = array2[num8];
							num8++;
							num3 = 31;
							continue;
						}
						case 46:
							goto IL_098A;
						case 47:
							if (this.\u1714[num5] != num7)
							{
								num3 = 64;
								continue;
							}
							goto IL_041C;
						case 48:
							goto IL_050D;
						case 49:
						{
							int[] array = this.ᜃ[num5];
							this.ᜃ[num5] = new int[num7];
							int num12 = 0;
							num3 = 66;
							continue;
						}
						case 50:
							goto IL_04D6;
						case 51:
						{
							int num16;
							if (num16 >= this.\u1714[num5] - 1)
							{
								num3 = 49;
								continue;
							}
							int[] array;
							this.\u1716[num5][num16] = array[num16];
							num16++;
							num3 = 20;
							continue;
						}
						case 52:
							goto IL_0AC4;
						case 53:
						{
							int num15;
							if (num15 >= num7 - num11)
							{
								num3 = 4;
								continue;
							}
							this.ᜃ[num5][num15] = array2[num15];
							num15++;
							num3 = 2;
							continue;
						}
						case 54:
							if (this.\u1714[num5] > num7)
							{
								num3 = 22;
								continue;
							}
							this.ᜑ += num7 - this.\u1714[num5];
							num3 = 47;
							continue;
						case 55:
							goto IL_050D;
						case 56:
							if (num10 == this.\u1712[num5])
							{
								num3 = 17;
								continue;
							}
							goto IL_02C3;
						case 57:
							goto IL_0A2E;
						case 58:
							goto IL_041C;
						case 59:
							goto IL_032E;
						case 60:
							num3 = 6;
							continue;
						case 61:
							goto IL_0411;
						case 62:
							if (this.\u1714[num5] == 0)
							{
								num3 = 42;
								continue;
							}
							num3 = 54;
							continue;
						case 63:
							goto IL_0AC4;
						case 64:
						{
							int[] array = this.ᜇ[num5];
							this.ᜇ[num5] = new int[num7];
							int num4 = 0;
							num3 = 48;
							continue;
						}
						case 65:
						{
							int[] array = this.ᜎ[num5];
							this.ᜎ[num5] = new int[num7];
							int num6 = 0;
							num3 = 59;
							continue;
						}
						case 66:
							goto IL_0789;
						case 67:
							num3 = 32;
							continue;
						}
						break;
						IL_0305:
						num3 = 45;
						continue;
						IL_032E:
						num3 = 3;
						continue;
						IL_041C:
						this.hd.resetHeaderMarkers();
						this.hd.nTileParts[num5] = num7;
						num3 = 43;
						continue;
						IL_050D:
						num3 = 0;
						continue;
						IL_0615:
						this.hd.extractTilePartMarkSeg(this.ᜂ.readShort(), this.ᜂ, num5, num10);
						num3 = 34;
						continue;
						IL_0739:
						num3 = 37;
						continue;
						IL_0789:
						num3 = 11;
						continue;
						IL_0828:
						num5 = this.ᜂ.readUnsignedShort();
						newSOT.isot = num5;
						num3 = 14;
						continue;
						IL_08B7:
						this.\u1714[num5] += num11;
						num7 = this.\u1714[num5];
						FacilityManager.getMsgLogger().printmsg(2, string.Concat(new object[]
						{
							PdfNamedAction.b("삇\uef89\ued8b\uea8d\uf58f\ue091뒓秊ﺗ몙\ue89b\uf79d첟잡覣횥즧\ud8a9\ud8ab躭", num),
							num10,
							PdfNamedAction.b("ꢇ\ue589\uea8b꺍\ue48fﮑ\uf893\uf395뢗", num),
							num5,
							PdfNamedAction.b("ꒇꪉ\ue88b\ue18d\uf58f\ue191뒓\uf895\uf797\uee99벛\uf79d캟욡춣얥즧\udea9즫躭쒯\udab1톳隵첷햹좻\udfbd겿\ue2c1\uaac3독ꗇ\ua8c9꧋볍\uf0cf뷑닓\uf6d5곗동냛믝췟鋡藣铥鳧駩싫컭뇯臱蟳菵闷鏹鋻駽\u20ff瘁氃朅簇⨉砋昍甏怑焓㘕礗栙礛㸝", num),
							num7,
							PdfNamedAction.b("ꢇﺉ\ue58b\ue28d\uf58f뾑\ue493\uf795\uea97\uee99\uef9b뺝욟춡횣蚥\udca7슩얫\uddad邯욱\uddb3\udab5\uddb7钹", num)
						}));
						array2 = this.ᜇ[num5];
						this.ᜇ[num5] = new int[num7];
						num17 = 0;
						num3 = 13;
						continue;
						IL_098A:
						num11 = 2;
						this.ᜑ++;
						num3 = 28;
						continue;
						IL_09D3:
						num3 = 51;
						continue;
						IL_0A33:
						num3 = 53;
						continue;
						IL_0AC4:
						num3 = 30;
					}
				}
				IL_018D:
				this.\u1717 = true;
				return -1;
				IL_02C3:
				throw new CorruptedCodestreamException(PdfNamedAction.b("잇ﾉ\uf88b꺍ﾏ\uf491뒓秊\uea97ﺙ鍊\uec9d肟횡춣쪥춧螩\udcab쾭슯욱", num));
				IL_0411:
				throw new CorruptedCodestreamException(PdfNamedAction.b("\udf87\uf889\ue38b\ue08d\uf78f늑\uf893\uf395\uf697ﶙ\ue89b\uf69d肟쒡쮣풥袧囹\ue3ab節邯\udfb1햳쒵펷\udfb9캻麽뎿ꟁꏃꯅ귇\ua4c9룋\uf4cd\uf0cf", num) + num14);
				IL_04D6:
				goto IL_02C3;
				IL_065F:
				this.hd.readFoundTilePartMarkSeg(num5, num10);
				this.ᜇ[num5][num10] = num13;
				this.\u1716[num5][num10] = this.\u1713;
				this.\u1713++;
				this.hd.TileOfTileParts = num5;
				return num5;
				IL_07DE:
				throw new CorruptedCodestreamException(string.Concat(new object[]
				{
					PdfNamedAction.b("솇\ue489懲\uef8dﲏﮑ\uf093뚕\uf697\uef99\uf19bﲝ얟킡蒣즥캧誩\ud8ab잭\udcafힱ馳욵\ud9b7좹좻춽\ue0bfꯁ\uaac3\ue6c5볇ꏉꃋꯍ\uf0cf", num),
					num5,
					PdfNamedAction.b("늇ꪉ", num),
					num7
				}));
				IL_085E:
				throw new CorruptedCodestreamException(PdfNamedAction.b("\udc87\ue389\ue08b\ueb8d낏ﮑ望\uf295ﶗ\ue299벛\uea9d쾟춡蒣캥솧충쒫躭\ud9af\udcb1钳습톷횹\ud9bb鎽낿ꏁ뛃닅\ue6c7", num));
				IL_0A2E:
				throw new NotImplementedError(PdfNamedAction.b("\udc87\ue389\ue08b\ueb8d낏ﺑ\uf193\uf895ﾗ\uee99\uf49b뺝첟쎡횣솥춧\ud8a9貫\udaad\ud8af펱\udab3隵햷\udbb9쒻ힽ궿럁꧃\ue6c5믇뿉볋뻍뿏ꃑꃓ돕볗", num));
				IL_0A59:
				throw new CorruptedCodestreamException(PdfNamedAction.b("\udb87얉\ud88b꺍\ue48f\uf391\uf393뚕\uf697\uf599\ue89b뺝욟춡톣좥첧誩얫삭邯욱\uddb3\udab5\uddb7鞹첻\udfbd늿뛁\ue4c3뗅볇ꯉ뻋뫍", num));
			}
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00056674 File Offset: 0x00055674
		private bool ᜄ(int[][] A_0, int A_1, int A_2, int A_3, int A_4, int A_5)
		{
			int num = 5;
			switch (0)
			{
			default:
				for (;;)
				{
					int num2 = 10000;
					int num3 = A_4;
					int num4 = 33;
					for (;;)
					{
						int num5;
						int num6;
						int num7;
						int num9;
						bool flag2;
						int num11;
						switch (num4)
						{
						case 0:
							goto IL_05AB;
						case 1:
							num4 = 5;
							continue;
						case 2:
							if (num5 >= A_3)
							{
								num4 = 31;
								continue;
							}
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0305;
							default:
								if (false)
								{
								}
								num4 = 35;
								continue;
							}
							break;
						case 3:
						{
							bool flag = true;
							num4 = 56;
							continue;
						}
						case 4:
							goto IL_0852;
						case 5:
							if (num6 < A_0[num7].Length)
							{
								num4 = 26;
								continue;
							}
							goto IL_0859;
						case 6:
						{
							bool flag;
							if (flag)
							{
								num4 = 48;
								continue;
							}
							goto IL_0699;
						}
						case 7:
							goto IL_03E4;
						case 8:
						{
							int pos;
							int num8;
							if (pos > num8)
							{
								num4 = 20;
								continue;
							}
							goto IL_05AB;
						}
						case 9:
						{
							int tileIdx;
							if ((bool)this.decSpec.pphs.getTileDef(tileIdx))
							{
								num4 = 3;
								continue;
							}
							goto IL_0332;
						}
						case 10:
						{
							int num10;
							if (num9 >= num10)
							{
								num4 = 70;
								continue;
							}
							int pos = this.ᜂ.Pos;
							num4 = 6;
							continue;
						}
						case 11:
							if (this.ᜅ)
							{
								num4 = 71;
								continue;
							}
							return true;
						case 12:
							return true;
						case 13:
							if (num7 < this.mdl.Length)
							{
								num4 = 1;
								continue;
							}
							goto IL_0859;
						case 14:
							num4 = 32;
							continue;
						case 15:
							num6++;
							num4 = 63;
							continue;
						case 16:
						{
							string text;
							FacilityManager.getMsgLogger().printmsg(1, text);
							num4 = 4;
							continue;
						}
						case 17:
							if (flag2)
							{
								num4 = 36;
								continue;
							}
							num9++;
							num4 = 65;
							continue;
						case 18:
							goto IL_02E4;
						case 19:
						{
							this.\u1715++;
							int tileIdx;
							this.ᜂ.seek(this.ᜃ[tileIdx][this.\u1715]);
							int num8 = this.ᜂ.Pos + this.ᜇ[tileIdx][this.\u1715] - 1 - this.ᜎ[tileIdx][this.\u1715];
							num4 = 0;
							continue;
						}
						case 20:
							num4 = 64;
							continue;
						case 21:
							num5 = A_2;
							num4 = 45;
							continue;
						case 22:
							goto IL_0346;
						case 23:
							goto IL_0406;
						case 24:
							if (this.ᜅ)
							{
								num4 = 16;
								continue;
							}
							return true;
						case 25:
							if (this.ᜅ)
							{
								num4 = 41;
								continue;
							}
							return true;
						case 26:
							num4 = 66;
							continue;
						case 27:
							if (num11 >= A_1)
							{
								num4 = 60;
								continue;
							}
							num6 = A_2;
							num4 = 18;
							continue;
						case 28:
							if (num5 < A_0[num3].Length)
							{
								num4 = 14;
								continue;
							}
							goto IL_02A7;
						case 29:
							if (num3 < this.mdl.Length)
							{
								num4 = 21;
								continue;
							}
							goto IL_0596;
						case 30:
							goto IL_0305;
						case 31:
							goto IL_0596;
						case 32:
							if (A_0[num3][num5] < num2)
							{
								num4 = 34;
								continue;
							}
							goto IL_02A7;
						case 33:
							goto IL_03E4;
						case 34:
							num2 = A_0[num3][num5];
							num4 = 53;
							continue;
						case 35:
							if (A_0[num3] != null)
							{
								num4 = 39;
								continue;
							}
							goto IL_02A7;
						case 36:
							num4 = 11;
							continue;
						case 37:
							return false;
						case 38:
						{
							int num10 = this.pktDec.getNumPrecinct(num7, num6);
							num9 = 0;
							num4 = 67;
							continue;
						}
						case 39:
							num4 = 28;
							continue;
						case 40:
							num4 = 25;
							continue;
						case 41:
						{
							string text;
							FacilityManager.getMsgLogger().printmsg(1, text);
							num4 = 62;
							continue;
						}
						case 42:
							if (flag2)
							{
								num4 = 40;
								continue;
							}
							num4 = 58;
							continue;
						case 43:
							if (num6 >= A_3)
							{
								num4 = 30;
								continue;
							}
							num7 = A_4;
							num4 = 49;
							continue;
						case 44:
						{
							if (flag2)
							{
								num4 = 61;
								continue;
							}
							int pos;
							int num12 = this.ᜂ.Pos - pos;
							this.ᜏ.Add(num12);
							flag2 = this.pktDec.readPktBody(num11, num6, num7, num9, this.\u1719[num7][num6], this.ᜄ);
							int num13 = this.ᜂ.Pos - pos;
							string text;
							object obj = text;
							text = string.Concat(new object[]
							{
								obj,
								PdfNamedAction.b("ꎂ햄\uec86ﶈꮊ\ue18c늎", num),
								num11,
								PdfNamedAction.b("꾂\uf784몆", num),
								num6,
								PdfNamedAction.b("꾂\ue684몆", num),
								num7,
								PdfNamedAction.b("꾂\uf584몆", num),
								num9,
								PdfNamedAction.b("릂ꖄ", num),
								pos,
								PdfNamedAction.b("꾂ꖄ", num),
								num13,
								PdfNamedAction.b("꾂ꖄ", num),
								num12,
								PdfNamedAction.b("覂", num)
							});
							num4 = 17;
							continue;
						}
						case 45:
							goto IL_0406;
						case 46:
							num4 = 51;
							continue;
						case 47:
							num4 = 52;
							continue;
						case 48:
							this.pktDec.readPktHead(num11, num6, num7, num9, this.\u1719[num7][num6], this.ᜄ);
							num4 = 54;
							continue;
						case 49:
							goto IL_0346;
						case 50:
							if (num7 >= A_5)
							{
								num4 = 15;
								continue;
							}
							num4 = 13;
							continue;
						case 51:
							if (num11 >= A_0[num7][num6])
							{
								num4 = 47;
								continue;
							}
							goto IL_0859;
						case 52:
						{
							int num14;
							if (num11 < num14)
							{
								num4 = 38;
								continue;
							}
							goto IL_0859;
						}
						case 53:
							goto IL_02A7;
						case 54:
							goto IL_0699;
						case 55:
							if (this.ᜅ)
							{
								num4 = 72;
								continue;
							}
							return false;
						case 56:
							goto IL_0332;
						case 57:
							if (num3 >= A_5)
							{
								num4 = 59;
								continue;
							}
							num4 = 29;
							continue;
						case 58:
						{
							bool flag;
							if (!flag)
							{
								num4 = 74;
								continue;
							}
							goto IL_0A09;
						}
						case 59:
						{
							int tileIdx = this.TileIdx;
							flag2 = false;
							int num8 = this.ᜃ[tileIdx][this.\u1715] + this.ᜇ[tileIdx][this.\u1715] - 1 - this.ᜎ[tileIdx][this.\u1715];
							int num14 = (int)this.decSpec.nls.getTileDef(tileIdx);
							int num10 = 1;
							string text = string.Concat(new object[]
							{
								PdfNamedAction.b("힂\uec84\ueb86\uec88ꮊ", num),
								this.TileIdx,
								PdfNamedAction.b("ꎂ궄\uf386\ue088\ue78a\ue88cꊎ\ue190\uf292\ue794\ue396ꎘ", num),
								this.\u1715,
								PdfNamedAction.b("ꪂ뾄Ꞇ\ue688\ued8a\ueb8cﲎ\uf490\ue792릔랖\uf598ﺚ\uf39c\uf89e햠쮢覤螦솨캪첬쮮풰솲閴\udbb6\udcb8햺\udabc쮾\ua9c0짂", num)
							});
							bool flag = false;
							num4 = 9;
							continue;
						}
						case 60:
							num4 = 55;
							continue;
						case 61:
							num4 = 24;
							continue;
						case 62:
							goto IL_0184;
						case 63:
							goto IL_02E4;
						case 64:
						{
							int tileIdx;
							if (this.\u1715 < this.ᜃ[tileIdx].Length - 1)
							{
								num4 = 19;
								continue;
							}
							goto IL_05AB;
						}
						case 65:
							goto IL_0281;
						case 66:
							if (num6 <= this.mdl[num7])
							{
								num4 = 46;
								continue;
							}
							goto IL_0859;
						case 67:
							goto IL_0281;
						case 68:
							goto IL_0744;
						case 69:
							goto IL_0744;
						case 70:
							goto IL_0859;
						case 71:
						{
							string text;
							FacilityManager.getMsgLogger().printmsg(1, text);
							num4 = 12;
							continue;
						}
						case 72:
						{
							string text;
							FacilityManager.getMsgLogger().printmsg(1, text);
							num4 = 37;
							continue;
						}
						case 73:
							goto IL_0A09;
						case 74:
							flag2 = this.pktDec.readPktHead(num11, num6, num7, num9, this.\u1719[num7][num6], this.ᜄ);
							num4 = 73;
							continue;
						}
						break;
						IL_0281:
						num4 = 10;
						continue;
						IL_02A7:
						num5++;
						num4 = 23;
						continue;
						IL_02E4:
						num4 = 43;
						continue;
						IL_0305:
						num11++;
						num4 = 68;
						continue;
						IL_0332:
						num11 = num2;
						num4 = 69;
						continue;
						IL_0346:
						num4 = 50;
						continue;
						IL_03E4:
						num4 = 57;
						continue;
						IL_0406:
						num4 = 2;
						continue;
						IL_0596:
						num3++;
						num4 = 7;
						continue;
						IL_05AB:
						flag2 = this.pktDec.readSOPMarker(this.ᜄ, num9, num7, num6);
						num4 = 42;
						continue;
						IL_0699:
						num4 = 8;
						continue;
						IL_0744:
						num4 = 27;
						continue;
						IL_0859:
						num7++;
						num4 = 22;
						continue;
						IL_0A09:
						num4 = 44;
					}
				}
				return true;
				IL_0184:
				return true;
				IL_0852:
				return true;
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00057100 File Offset: 0x00056100
		private bool ᜃ(int[][] A_0, int A_1, int A_2, int A_3, int A_4, int A_5)
		{
			int num = 5;
			switch (0)
			{
			default:
				for (;;)
				{
					int tileIdx = this.TileIdx;
					bool flag = false;
					int num2 = this.ᜃ[tileIdx][this.\u1715] + this.ᜇ[tileIdx][this.\u1715] - 1 - this.ᜎ[tileIdx][this.\u1715];
					int num3 = 10000;
					int num4 = A_4;
					int num5 = 13;
					for (;;)
					{
						int num6;
						int num7;
						int num8;
						int num11;
						int num14;
						switch (num5)
						{
						case 0:
						{
							bool flag2;
							if (flag2)
							{
								num5 = 60;
								continue;
							}
							goto IL_0811;
						}
						case 1:
						{
							string text;
							FacilityManager.getMsgLogger().printmsg(1, text);
							num5 = 16;
							continue;
						}
						case 2:
							goto IL_026E;
						case 3:
							if (flag)
							{
								num5 = 70;
								continue;
							}
							num6++;
							num5 = 49;
							continue;
						case 4:
							num5 = 65;
							continue;
						case 5:
							num7++;
							num5 = 71;
							continue;
						case 6:
							if (num8 >= A_3)
							{
								num5 = 38;
								continue;
							}
							num5 = 20;
							continue;
						case 7:
							num5 = 25;
							continue;
						case 8:
							num5 = 30;
							continue;
						case 9:
							IL_05EC:
							if (flag)
							{
								num5 = 67;
								continue;
							}
							num5 = 10;
							continue;
						case 10:
						{
							bool flag2;
							if (!flag2)
							{
								num5 = 21;
								continue;
							}
							goto IL_0A3D;
						}
						case 11:
							goto IL_038F;
						case 12:
							goto IL_0A3D;
						case 13:
							goto IL_01F0;
						case 14:
						{
							int num9;
							int num10;
							if (num9 < num10)
							{
								num5 = 73;
								continue;
							}
							goto IL_088F;
						}
						case 15:
							if (num8 < A_0[num4].Length)
							{
								num5 = 4;
								continue;
							}
							goto IL_0378;
						case 16:
							goto IL_01C3;
						case 17:
							goto IL_088F;
						case 18:
							goto IL_07C3;
						case 19:
							goto IL_0811;
						case 20:
							if (num8 <= this.mdl[num4])
							{
								num5 = 58;
								continue;
							}
							goto IL_0378;
						case 21:
						{
							int num9;
							flag = this.pktDec.readPktHead(num9, num7, num11, num6, this.\u1719[num11][num7], this.ᜄ);
							num5 = 12;
							continue;
						}
						case 22:
							num5 = 14;
							continue;
						case 23:
							if (A_0[num4] != null)
							{
								num5 = 28;
								continue;
							}
							goto IL_0378;
						case 24:
							if (num7 < A_0[num11].Length)
							{
								num5 = 8;
								continue;
							}
							goto IL_088F;
						case 25:
							if (num7 <= this.mdl[num11])
							{
								num5 = 27;
								continue;
							}
							goto IL_088F;
						case 26:
						{
							string text;
							FacilityManager.getMsgLogger().printmsg(1, text);
							num5 = 53;
							continue;
						}
						case 27:
							num5 = 24;
							continue;
						case 28:
							num5 = 15;
							continue;
						case 29:
						{
							int pos;
							if (pos > num2)
							{
								num5 = 75;
								continue;
							}
							goto IL_05C8;
						}
						case 30:
						{
							int num9;
							if (num9 >= A_0[num11][num7])
							{
								num5 = 22;
								continue;
							}
							goto IL_088F;
						}
						case 31:
							if (this.ᜅ)
							{
								num5 = 1;
								continue;
							}
							return true;
						case 32:
							if (this.ᜅ)
							{
								num5 = 64;
								continue;
							}
							return true;
						case 33:
							goto IL_05C8;
						case 34:
						{
							string text = string.Concat(new object[]
							{
								PdfNamedAction.b("힂\uec84\ueb86\uec88ꮊ", num),
								this.TileIdx,
								PdfNamedAction.b("ꎂ궄\uf386\ue088\ue78a\ue88cꊎ\ue190\uf292\ue794\ue396ꎘ", num),
								this.\u1715,
								PdfNamedAction.b("ꪂ뾄Ꞇ\ue688\ued8a\ueb8cﲎ\uf490\ue792릔랖\uf598ﺚ\uf39c\uf89e햠쮢覤螦솨캪첬쮮풰솲閴\udbb6\udcb8햺\udabc쮾\ua9c0짂", num)
							});
							int num10 = (int)this.decSpec.nls.getTileDef(tileIdx);
							bool flag2 = false;
							num5 = 48;
							continue;
						}
						case 35:
							if (num11 < this.mdl.Length)
							{
								num5 = 7;
								continue;
							}
							goto IL_088F;
						case 36:
							if (this.ᜅ)
							{
								num5 = 26;
								continue;
							}
							return false;
						case 37:
							goto IL_054C;
						case 38:
							goto IL_0361;
						case 39:
						{
							if (num7 >= A_3)
							{
								num5 = 68;
								continue;
							}
							int num9 = num3;
							num5 = 2;
							continue;
						}
						case 40:
							goto IL_02C5;
						case 41:
							goto IL_0773;
						case 42:
							if (num11 >= A_5)
							{
								num5 = 50;
								continue;
							}
							num5 = 35;
							continue;
						case 43:
						{
							if (flag)
							{
								num5 = 72;
								continue;
							}
							int pos;
							int num12 = this.ᜂ.Pos - pos;
							this.ᜏ.Add(num12);
							int num9;
							flag = this.pktDec.readPktBody(num9, num7, num11, num6, this.\u1719[num11][num7], this.ᜄ);
							int num13 = this.ᜂ.Pos - pos;
							string text;
							object obj = text;
							text = string.Concat(new object[]
							{
								obj,
								PdfNamedAction.b("ꎂ햄\uec86ﶈꮊ\ue18c늎", num),
								num9,
								PdfNamedAction.b("꾂\uf784몆", num),
								num7,
								PdfNamedAction.b("꾂\ue684몆", num),
								num11,
								PdfNamedAction.b("꾂\uf584몆", num),
								num6,
								PdfNamedAction.b("릂ꖄ", num),
								pos,
								PdfNamedAction.b("꾂ꖄ", num),
								num13,
								PdfNamedAction.b("꾂ꖄ", num),
								num12,
								PdfNamedAction.b("覂", num)
							});
							num5 = 3;
							continue;
						}
						case 44:
							goto IL_07C3;
						case 45:
							goto IL_026E;
						case 46:
							goto IL_0378;
						case 47:
							goto IL_02C5;
						case 48:
							if ((bool)this.decSpec.pphs.getTileDef(tileIdx))
							{
								num5 = 52;
								continue;
							}
							goto IL_038F;
						case 49:
							goto IL_054C;
						case 50:
						{
							int num9;
							num9++;
							if (true)
							{
							}
							num5 = 45;
							continue;
						}
						case 51:
							if (num4 >= A_5)
							{
								num5 = 34;
								continue;
							}
							num5 = 66;
							continue;
						case 52:
						{
							bool flag2 = true;
							num5 = 11;
							continue;
						}
						case 53:
							goto IL_0A3B;
						case 54:
							if (this.\u1715 < this.ᜃ[tileIdx].Length - 1)
							{
								num5 = 59;
								continue;
							}
							goto IL_05C8;
						case 55:
							if (this.ᜅ)
							{
								num5 = 69;
								continue;
							}
							return true;
						case 56:
							num8 = A_2;
							num5 = 44;
							continue;
						case 57:
							return true;
						case 58:
							num5 = 23;
							continue;
						case 59:
							this.\u1715++;
							this.ᜂ.seek(this.ᜃ[tileIdx][this.\u1715]);
							num2 = this.ᜂ.Pos + this.ᜇ[tileIdx][this.\u1715] - 1 - this.ᜎ[tileIdx][this.\u1715];
							num5 = 33;
							continue;
						case 60:
						{
							int num9;
							this.pktDec.readPktHead(num9, num7, num11, num6, this.\u1719[num11][num7], this.ᜄ);
							num5 = 19;
							continue;
						}
						case 61:
							num3 = A_0[num4][num8];
							num5 = 46;
							continue;
						case 62:
						{
							int num9;
							if (num9 >= A_1)
							{
								num5 = 5;
								continue;
							}
							num11 = A_4;
							num5 = 40;
							continue;
						}
						case 63:
							goto IL_02AC;
						case 64:
						{
							string text;
							FacilityManager.getMsgLogger().printmsg(1, text);
							num5 = 57;
							continue;
						}
						case 65:
							if (A_0[num4][num8] < num3)
							{
								num5 = 61;
								continue;
							}
							goto IL_0378;
						case 66:
							if (num4 < this.mdl.Length)
							{
								num5 = 56;
								continue;
							}
							goto IL_0361;
						case 67:
							num5 = 55;
							continue;
						case 68:
							num5 = 36;
							continue;
						case 69:
						{
							string text;
							FacilityManager.getMsgLogger().printmsg(1, text);
							num5 = 63;
							continue;
						}
						case 70:
							num5 = 32;
							continue;
						case 71:
							goto IL_0773;
						case 72:
							num5 = 31;
							continue;
						case 73:
							num14 = this.pktDec.getNumPrecinct(num11, num7);
							num6 = 0;
							num5 = 37;
							continue;
						case 74:
						{
							if (num6 >= num14)
							{
								num5 = 17;
								continue;
							}
							int pos = this.ᜂ.Pos;
							num5 = 0;
							continue;
						}
						case 75:
							num5 = 54;
							continue;
						case 76:
							goto IL_01F0;
						}
						break;
						IL_01F0:
						num5 = 51;
						continue;
						IL_026E:
						num5 = 62;
						continue;
						IL_02C5:
						num5 = 42;
						continue;
						IL_0361:
						num4++;
						num5 = 76;
						continue;
						IL_0378:
						num8++;
						num5 = 18;
						continue;
						IL_038F:
						num14 = 1;
						num7 = A_2;
						num5 = 41;
						continue;
						IL_054C:
						num5 = 74;
						continue;
						IL_05C8:
						flag = this.pktDec.readSOPMarker(this.ᜄ, num6, num11, num7);
						num5 = 9;
						continue;
						IL_0811:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_05EC;
						default:
							if (false)
							{
							}
							num5 = 29;
							continue;
						}
						IL_0773:
						num5 = 39;
						continue;
						IL_07C3:
						num5 = 6;
						continue;
						IL_088F:
						num11++;
						num5 = 47;
						continue;
						IL_0A3D:
						num5 = 43;
					}
				}
				IL_01C3:
				return true;
				IL_02AC:
				return true;
				IL_0A3B:
				return false;
			}
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00057BBC File Offset: 0x00056BBC
		private bool ᜂ(int[][] A_0, int A_1, int A_2, int A_3, int A_4, int A_5)
		{
			int num = 4;
			switch (0)
			{
			default:
				for (;;)
				{
					Coord numTiles = base.getNumTiles(null);
					Coord tile = base.getTile(null);
					int imgULX = this.hd.ImgULX;
					int imgULY = this.hd.ImgULY;
					int num2 = imgULX + this.hd.ImgWidth;
					int num3 = imgULY + this.hd.ImgHeight;
					int tilePartULX = this.TilePartULX;
					int tilePartULY = this.TilePartULY;
					int nomTileWidth = this.NomTileWidth;
					int nomTileHeight = this.NomTileHeight;
					int num4 = 50;
					for (;;)
					{
						int num6;
						int num7;
						int num8;
						int[][] array;
						int num9;
						int num10;
						int tileIdx;
						int num12;
						int num13;
						int num15;
						int num17;
						int num18;
						int num19;
						int num21;
						bool flag;
						int num22;
						int num23;
						int num24;
						int num25;
						int num26;
						int num27;
						int num28;
						int num31;
						int num33;
						int num34;
						switch (num4)
						{
						case 0:
						{
							string text;
							FacilityManager.getMsgLogger().printmsg(1, text);
							num4 = 78;
							continue;
						}
						case 1:
						{
							int num5 = num6 + num7 * num8;
							num4 = 16;
							continue;
						}
						case 2:
							goto IL_11B2;
						case 3:
							goto IL_0825;
						case 4:
							if (array[num9][num10] < this.pktDec.getNumPrecinct(num9, num10))
							{
								num4 = 51;
								continue;
							}
							goto IL_09E8;
						case 5:
							num4 = 47;
							continue;
						case 6:
							num4 = 137;
							continue;
						case 7:
						{
							this.\u1715++;
							this.ᜂ.seek(this.ᜃ[tileIdx][this.\u1715]);
							int num11 = this.ᜂ.Pos + this.ᜇ[tileIdx][this.\u1715] - 1 - this.ᜎ[tileIdx][this.\u1715];
							num4 = 112;
							continue;
						}
						case 8:
							array[num12] = new int[this.mdl[num12] + 1];
							num4 = 17;
							continue;
						case 9:
						{
							int num14;
							if (num13 < num14)
							{
								num4 = 114;
								continue;
							}
							goto IL_04F4;
						}
						case 10:
						{
							if (num15 == 0)
							{
								num4 = 29;
								continue;
							}
							int num16 = (num17 - num18) / num19 + 1;
							int num20 = (num21 - num6) / num8 + 1;
							flag = false;
							int num11 = this.ᜃ[tileIdx][this.\u1715] + this.ᜇ[tileIdx][this.\u1715] - 1 - this.ᜎ[tileIdx][this.\u1715];
							int num14 = (int)this.decSpec.nls.getTileDef(tileIdx);
							string text = string.Concat(new object[]
							{
								PdfNamedAction.b("횁\ued83\uea85\ued87ꪉ", num),
								this.TileIdx,
								PdfNamedAction.b("ꊁ것\uf285\ue187\ue689\ue98bꎍ\ue08f\uf391\ue693\ue295ꊗ", num),
								this.\u1715,
								PdfNamedAction.b("ꮁ뺃ꚅ\ue787\uec89\uea8bﶍ\uf58f\ue691뢓뚕\uf497ﾙ\uf29b劣풟쪡袣蚥삧쾩춫쪭햯삱钳\udab5\uddb7풹\udbbb쪽\ua8bf죁", num)
							});
							bool flag2 = false;
							num4 = 132;
							continue;
						}
						case 11:
							goto IL_1010;
						case 12:
							num4 = 27;
							continue;
						case 13:
							if (flag)
							{
								num4 = 12;
								continue;
							}
							goto IL_04F4;
						case 14:
							num4 = 119;
							continue;
						case 15:
							num4 = 113;
							continue;
						case 16:
							goto IL_1123;
						case 17:
							if (A_0[num12] != null)
							{
								num4 = 25;
								continue;
							}
							goto IL_0C19;
						case 18:
							goto IL_0AAA;
						case 19:
							goto IL_09E8;
						case 20:
							if (A_0[num12][num22] < num23)
							{
								num4 = 75;
								continue;
							}
							goto IL_0C19;
						case 21:
							goto IL_0A78;
						case 22:
							goto IL_10BB;
						case 23:
							num12++;
							num4 = 68;
							continue;
						case 24:
							num4 = 99;
							continue;
						case 25:
							num4 = 42;
							continue;
						case 26:
							goto IL_0EA7;
						case 27:
							if (this.ᜅ)
							{
								num4 = 98;
								continue;
							}
							return true;
						case 28:
						{
							PrecInfo precInfo;
							if (precInfo.rgulx > num21)
							{
								num4 = 90;
								continue;
							}
							goto IL_09BD;
						}
						case 29:
							goto IL_0FC5;
						case 30:
							goto IL_0A78;
						case 31:
							goto IL_0DB2;
						case 32:
						{
							bool flag2 = true;
							num4 = 11;
							continue;
						}
						case 33:
							num24 = imgULX;
							goto IL_0CF2;
						case 34:
							goto IL_1245;
						case 35:
							goto IL_0D4A;
						case 36:
							goto IL_0AE9;
						case 37:
							goto IL_11B2;
						case 38:
							num25 = tilePartULY + (tile.y + 1) * nomTileHeight;
							goto IL_11D7;
						case 39:
							if (num9 < this.mdl.Length)
							{
								num4 = 45;
								continue;
							}
							goto IL_09E8;
						case 40:
							goto IL_08DB;
						case 41:
							goto IL_0BCC;
						case 42:
							if (num22 < A_0[num12].Length)
							{
								num4 = 89;
								continue;
							}
							goto IL_0C19;
						case 43:
							goto IL_0FA1;
						case 44:
							if (num12 < this.mdl.Length)
							{
								num4 = 24;
								continue;
							}
							goto IL_0DB2;
						case 45:
							num4 = 63;
							continue;
						case 46:
							goto IL_1067;
						case 47:
							num26 = tilePartULY + tile.y * nomTileHeight;
							goto IL_1166;
						case 48:
						{
							bool flag2;
							if (flag2)
							{
								num4 = 97;
								continue;
							}
							goto IL_0EA7;
						}
						case 49:
						{
							PrecInfo precInfo;
							num6 = precInfo.rgulx;
							num4 = 35;
							continue;
						}
						case 50:
							if (tile.x != 0)
							{
								num4 = 69;
								continue;
							}
							num4 = 33;
							continue;
						case 51:
						{
							PrecInfo precInfo = this.pktDec.getPrecInfo(num9, num10, array[num9][num10]);
							num4 = 95;
							continue;
						}
						case 52:
							return true;
						case 53:
							if (num13 >= A_1)
							{
								num4 = 87;
								continue;
							}
							num4 = 123;
							continue;
						case 54:
							num26 = imgULY;
							goto IL_1166;
						case 55:
						{
							bool flag2;
							if (!flag2)
							{
								num4 = 107;
								continue;
							}
							goto IL_0825;
						}
						case 56:
							if (num12 >= A_5)
							{
								num4 = 106;
								continue;
							}
							num22 = A_2;
							num4 = 136;
							continue;
						case 57:
							num4 = 9;
							continue;
						case 58:
							if (num9 >= A_5)
							{
								num4 = 61;
								continue;
							}
							num4 = 39;
							continue;
						case 59:
							num24 = tilePartULX + tile.x * nomTileWidth;
							goto IL_0CF2;
						case 60:
							goto IL_1123;
						case 61:
							num4 = 65;
							continue;
						case 62:
						{
							int num11;
							int pos;
							if (pos > num11)
							{
								num4 = 126;
								continue;
							}
							goto IL_1024;
						}
						case 63:
							if (num10 <= this.mdl[num9])
							{
								num4 = 130;
								continue;
							}
							goto IL_09E8;
						case 64:
							if (this.ᜅ)
							{
								num4 = 82;
								continue;
							}
							return false;
						case 65:
						{
							int num20;
							if (num7 != num20)
							{
								num4 = 1;
								continue;
							}
							int num5 = num27;
							num4 = 60;
							continue;
						}
						case 66:
							goto IL_0C19;
						case 67:
							if (num22 >= A_3)
							{
								num4 = 23;
								continue;
							}
							num4 = 44;
							continue;
						case 68:
							goto IL_0BCC;
						case 69:
							num4 = 59;
							continue;
						case 70:
							goto IL_121F;
						case 71:
							num28 = tilePartULX + (tile.x + 1) * nomTileWidth;
							goto IL_0A2C;
						case 72:
							goto IL_0431;
						case 73:
							goto IL_09BD;
						case 74:
							num13 = num23;
							num4 = 37;
							continue;
						case 75:
							num23 = A_0[num12][num22];
							num4 = 66;
							continue;
						case 76:
						{
							if (flag)
							{
								num4 = 6;
								continue;
							}
							int pos;
							int num29 = this.ᜂ.Pos - pos;
							this.ᜏ.Add(num29);
							flag = this.pktDec.readPktBody(num13, num10, num9, array[num9][num10], this.\u1719[num9][num10], this.ᜄ);
							int num30 = this.ᜂ.Pos - pos;
							string text;
							object obj = text;
							text = string.Concat(new object[]
							{
								obj,
								PdfNamedAction.b("ꊁ풃\ued85ﲇꪉ\ue08b뎍", num),
								num13,
								PdfNamedAction.b("꺁\uf683뮅", num),
								num10,
								PdfNamedAction.b("꺁\ue783뮅", num),
								num9,
								PdfNamedAction.b("꺁\uf483뮅", num),
								array[num9][num10],
								PdfNamedAction.b("뢁ꒃ", num),
								pos,
								PdfNamedAction.b("꺁ꒃ", num),
								num30,
								PdfNamedAction.b("꺁ꒃ", num),
								num29,
								PdfNamedAction.b("袁", num)
							});
							num4 = 13;
							continue;
						}
						case 77:
						{
							PrecInfo precInfo;
							if (precInfo.rguly < num18)
							{
								num4 = 127;
								continue;
							}
							goto IL_0431;
						}
						case 78:
							goto IL_08BA;
						case 79:
						{
							string text;
							FacilityManager.getMsgLogger().printmsg(1, text);
							num4 = 43;
							continue;
						}
						case 80:
							goto IL_10BB;
						case 81:
							num4 = 64;
							continue;
						case 82:
						{
							string text;
							FacilityManager.getMsgLogger().printmsg(1, text);
							num4 = 36;
							continue;
						}
						case 83:
							if (num13 >= A_0[num9][num10])
							{
								num4 = 57;
								continue;
							}
							goto IL_04F4;
						case 84:
						{
							int num16;
							if (num31 != num16)
							{
								num4 = 133;
								continue;
							}
							int num32 = num33;
							num4 = 96;
							continue;
						}
						case 85:
							num10++;
							num4 = 109;
							continue;
						case 86:
						{
							PrecInfo precInfo;
							if (precInfo.rgulx != num27)
							{
								num4 = 93;
								continue;
							}
							goto IL_09BD;
						}
						case 87:
							array[num9][num10]++;
							num4 = 19;
							continue;
						case 88:
							num4 = 124;
							continue;
						case 89:
							num4 = 20;
							continue;
						case 90:
						{
							PrecInfo precInfo;
							num21 = precInfo.rgulx;
							num4 = 73;
							continue;
						}
						case 91:
							goto IL_0332;
						case 92:
							if (flag)
							{
								num4 = 15;
								continue;
							}
							num4 = 55;
							continue;
						case 93:
							num4 = 131;
							continue;
						case 94:
							goto IL_1245;
						case 95:
						{
							int num5;
							PrecInfo precInfo;
							if (precInfo.rgulx == num5)
							{
								num4 = 121;
								continue;
							}
							goto IL_09E8;
						}
						case 96:
							goto IL_08DB;
						case 97:
							this.pktDec.readPktHead(num13, num10, num9, array[num9][num10], this.\u1719[num9][num10], this.ᜄ);
							num4 = 26;
							continue;
						case 98:
						{
							string text;
							FacilityManager.getMsgLogger().printmsg(1, text);
							num4 = 52;
							continue;
						}
						case 99:
							if (num22 <= this.mdl[num12])
							{
								num4 = 8;
								continue;
							}
							goto IL_0DB2;
						case 100:
							goto IL_0AAA;
						case 101:
						{
							PrecInfo precInfo;
							num17 = precInfo.rguly;
							num4 = 108;
							continue;
						}
						case 102:
						{
							PrecInfo precInfo;
							int num32;
							if (precInfo.rguly == num32)
							{
								num4 = 74;
								continue;
							}
							goto IL_09E8;
						}
						case 103:
							if (tile.x == numTiles.x - 1)
							{
								num4 = 88;
								continue;
							}
							num4 = 71;
							continue;
						case 104:
							num4 = 83;
							continue;
						case 105:
							num4 = 77;
							continue;
						case 106:
							num4 = 10;
							continue;
						case 107:
							flag = this.pktDec.readPktHead(num13, num10, num9, array[num9][num10], this.\u1719[num9][num10], this.ᜄ);
							num4 = 3;
							continue;
						case 108:
							goto IL_07E5;
						case 109:
							goto IL_0332;
						case 110:
						{
							PrecInfo precInfo;
							if (precInfo.rguly > num17)
							{
								num4 = 101;
								continue;
							}
							goto IL_07E5;
						}
						case 111:
							goto IL_121F;
						case 112:
							goto IL_1024;
						case 113:
							if (this.ᜅ)
							{
								num4 = 79;
								continue;
							}
							return true;
						case 114:
						{
							int pos = this.ᜂ.Pos;
							num4 = 48;
							continue;
						}
						case 115:
						{
							PrecInfo precInfo;
							num8 = precInfo.rgw;
							num19 = precInfo.rgh;
							num4 = 21;
							continue;
						}
						case 116:
						{
							int num20;
							if (num7 > num20)
							{
								num4 = 118;
								continue;
							}
							num9 = A_4;
							num4 = 100;
							continue;
						}
						case 117:
						{
							if (num34 < 0)
							{
								num4 = 31;
								continue;
							}
							PrecInfo precInfo = this.pktDec.getPrecInfo(num12, num22, num34);
							num4 = 86;
							continue;
						}
						case 118:
							num4 = 84;
							continue;
						case 119:
							num25 = num3;
							goto IL_11D7;
						case 120:
							if (this.\u1715 < this.ᜃ[tileIdx].Length - 1)
							{
								num4 = 7;
								continue;
							}
							goto IL_1024;
						case 121:
							num4 = 102;
							continue;
						case 122:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0F01;
							default:
							{
								if (false)
								{
								}
								if (num15 == 0)
								{
									num4 = 115;
									continue;
								}
								PrecInfo precInfo;
								num8 = MathUtil.gcd(num8, precInfo.rgw);
								num19 = MathUtil.gcd(num19, precInfo.rgh);
								num4 = 30;
								continue;
							}
							}
							break;
						case 123:
							if (num10 < A_0[num9].Length)
							{
								num4 = 104;
								continue;
							}
							goto IL_04F4;
						case 124:
							num28 = num2;
							goto IL_0A2C;
						case 125:
						{
							if (num10 >= A_3)
							{
								num4 = 81;
								continue;
							}
							int num32 = num33;
							int num5 = num27;
							num31 = 0;
							num4 = 111;
							continue;
						}
						case 126:
							num4 = 120;
							continue;
						case 127:
						{
							PrecInfo precInfo;
							num18 = precInfo.rguly;
							goto IL_0F01;
						}
						case 128:
						{
							PrecInfo precInfo;
							if (precInfo.rguly != num33)
							{
								num4 = 105;
								continue;
							}
							goto IL_07E5;
						}
						case 129:
							if (tile.y == numTiles.y - 1)
							{
								num4 = 14;
								continue;
							}
							num4 = 38;
							continue;
						case 130:
							num4 = 4;
							continue;
						case 131:
						{
							PrecInfo precInfo;
							if (precInfo.rgulx < num6)
							{
								num4 = 49;
								continue;
							}
							goto IL_0D4A;
						}
						case 132:
							if ((bool)this.decSpec.pphs.getTileDef(tileIdx))
							{
								num4 = 32;
								continue;
							}
							goto IL_1010;
						case 133:
						{
							int num32 = num18 + num31 * num19;
							num4 = 40;
							continue;
						}
						case 134:
						{
							int num16;
							if (num31 > num16)
							{
								num4 = 85;
								continue;
							}
							num7 = 0;
							num4 = 94;
							continue;
						}
						case 135:
							if (tile.y != 0)
							{
								num4 = 5;
								continue;
							}
							num4 = 54;
							continue;
						case 136:
							goto IL_1067;
						case 137:
							if (this.ᜅ)
							{
								num4 = 0;
								continue;
							}
							return true;
						}
						break;
						IL_0332:
						num4 = 125;
						continue;
						IL_0431:
						num4 = 110;
						continue;
						IL_04F4:
						num13++;
						num4 = 2;
						continue;
						IL_07E5:
						num4 = 122;
						continue;
						IL_0825:
						num4 = 76;
						continue;
						IL_08DB:
						num31++;
						num4 = 70;
						continue;
						IL_09BD:
						num4 = 128;
						continue;
						IL_09E8:
						num9++;
						num4 = 18;
						continue;
						IL_0A2C:
						int num35 = num28;
						num4 = 129;
						continue;
						IL_0A78:
						num15++;
						num34--;
						num4 = 80;
						continue;
						IL_0AAA:
						num4 = 58;
						continue;
						IL_0BCC:
						num4 = 56;
						continue;
						IL_0C19:
						num34 = this.pktDec.getNumPrecinct(num12, num22) - 1;
						num4 = 22;
						continue;
						IL_0CF2:
						num27 = num24;
						num4 = 135;
						continue;
						IL_0D4A:
						num4 = 28;
						continue;
						IL_0DB2:
						num22++;
						num4 = 46;
						continue;
						IL_0EA7:
						num4 = 62;
						continue;
						IL_0F01:
						num4 = 72;
						continue;
						IL_1010:
						num10 = A_2;
						num4 = 91;
						continue;
						IL_1024:
						flag = this.pktDec.readSOPMarker(this.ᜄ, array[num9][num10], num9, num10);
						num4 = 92;
						continue;
						IL_1067:
						num4 = 67;
						continue;
						IL_10BB:
						num4 = 117;
						continue;
						IL_1123:
						num7++;
						num4 = 34;
						continue;
						IL_1166:
						num33 = num26;
						num4 = 103;
						continue;
						IL_11B2:
						num4 = 53;
						continue;
						IL_11D7:
						int num36 = num25;
						tileIdx = this.TileIdx;
						num8 = 0;
						num19 = 0;
						num15 = 0;
						array = new int[A_5][];
						num23 = 100000;
						num6 = num35;
						num18 = num36;
						num21 = num27;
						num17 = num33;
						num12 = A_4;
						num4 = 41;
						continue;
						IL_121F:
						num4 = 134;
						continue;
						IL_1245:
						num4 = 116;
					}
				}
				return true;
				IL_08BA:
				if (true)
				{
				}
				return true;
				IL_0AE9:
				return false;
				IL_0FA1:
				return true;
				IL_0FC5:
				throw new ApplicationException(PdfNamedAction.b("쮁\ue983\ue785\uef87\uef89겋\ued8d\uf18fﲑ望秊\uec97몙\uf49bﾝ횟잡蒣좥잧誩\udcab\udcad햯톱\uddb3\ud8b5\udbb7캹", num));
			}
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00058E38 File Offset: 0x00057E38
		private bool ᜁ(int[][] A_0, int A_1, int A_2, int A_3, int A_4, int A_5)
		{
			int num = 10;
			switch (0)
			{
			default:
				for (;;)
				{
					Coord numTiles = base.getNumTiles(null);
					Coord tile = base.getTile(null);
					int imgULX = this.hd.ImgULX;
					int imgULY = this.hd.ImgULY;
					int num2 = imgULX + this.hd.ImgWidth;
					int num3 = imgULY + this.hd.ImgHeight;
					int tilePartULX = this.TilePartULX;
					int tilePartULY = this.TilePartULY;
					int nomTileWidth = this.NomTileWidth;
					int nomTileHeight = this.NomTileHeight;
					int num4 = 31;
					for (;;)
					{
						int num5;
						int num6;
						int num7;
						int num8;
						int num9;
						int num10;
						int num11;
						int num12;
						int num13;
						int num14;
						int num15;
						int[][] array;
						int num17;
						int num18;
						int num16;
						int num19;
						int num20;
						bool flag2;
						int tileIdx;
						int num25;
						int num27;
						int num26;
						int num28;
						int num29;
						int num30;
						int num31;
						int num34;
						switch (num4)
						{
						case 0:
							goto IL_07E4;
						case 1:
							goto IL_0ABD;
						case 2:
						{
							PrecInfo precInfo;
							if (precInfo.rgulx > num5)
							{
								num4 = 81;
								continue;
							}
							goto IL_09B4;
						}
						case 3:
							num4 = 109;
							continue;
						case 4:
							if (num6 < A_0[num7].Length)
							{
								num4 = 6;
								continue;
							}
							goto IL_0C3D;
						case 5:
							if (num6 >= A_3)
							{
								num4 = 47;
								continue;
							}
							num4 = 25;
							continue;
						case 6:
							num4 = 123;
							continue;
						case 7:
							if (this.ᜅ)
							{
								num4 = 58;
								continue;
							}
							return true;
						case 8:
						{
							bool flag = true;
							num4 = 130;
							continue;
						}
						case 9:
						{
							if (num8 == 0)
							{
								num4 = 132;
								continue;
							}
							PrecInfo precInfo;
							num9 = MathUtil.gcd(num9, precInfo.rgw);
							num10 = MathUtil.gcd(num10, precInfo.rgh);
							num4 = 38;
							continue;
						}
						case 10:
							num11 = A_0[num7][num6];
							num4 = 71;
							continue;
						case 11:
							num12 = tilePartULY + tile.y * nomTileHeight;
							goto IL_1188;
						case 12:
							num4 = 34;
							continue;
						case 13:
							if (num6 <= this.mdl[num7])
							{
								num4 = 62;
								continue;
							}
							goto IL_0DB7;
						case 14:
							goto IL_0A8B;
						case 15:
						{
							string text;
							FacilityManager.getMsgLogger().printmsg(1, text);
							num4 = 50;
							continue;
						}
						case 16:
							goto IL_0FF5;
						case 17:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_09F1;
							default:
								if (false)
								{
								}
								goto IL_09B4;
							}
							break;
						case 18:
							if (tile.y != 0)
							{
								num4 = 137;
								continue;
							}
							num4 = 33;
							continue;
						case 19:
						{
							bool flag;
							if (flag)
							{
								num4 = 23;
								continue;
							}
							goto IL_0E9D;
						}
						case 20:
							num4 = 120;
							continue;
						case 21:
							goto IL_10B3;
						case 22:
							num4 = 4;
							continue;
						case 23:
							this.pktDec.readPktHead(num13, num14, num15, array[num15][num14], this.\u1719[num15][num14], this.ᜄ);
							num4 = 64;
							continue;
						case 24:
						{
							PrecInfo precInfo = this.pktDec.getPrecInfo(num15, num14, array[num15][num14]);
							num4 = 65;
							continue;
						}
						case 25:
							if (num7 < this.mdl.Length)
							{
								num4 = 121;
								continue;
							}
							goto IL_0DB7;
						case 26:
							if (num14 >= A_3)
							{
								num4 = 107;
								continue;
							}
							num4 = 134;
							continue;
						case 27:
							num4 = 46;
							continue;
						case 28:
							num16 = num17 + num18 * num9;
							num4 = 105;
							continue;
						case 29:
							num4 = 32;
							continue;
						case 30:
						{
							PrecInfo precInfo;
							num19 = precInfo.rguly;
							num4 = 0;
							continue;
						}
						case 31:
							if (tile.x != 0)
							{
								num4 = 3;
								continue;
							}
							num4 = 108;
							continue;
						case 32:
						{
							PrecInfo precInfo;
							if (precInfo.rguly < num20)
							{
								num4 = 112;
								continue;
							}
							goto IL_0430;
						}
						case 33:
							num12 = imgULY;
							goto IL_1188;
						case 34:
						{
							if (num8 == 0)
							{
								num4 = 94;
								continue;
							}
							int num21 = (num19 - num20) / num10 + 1;
							int num22 = (num5 - num17) / num9 + 1;
							flag2 = false;
							int num23 = this.ᜃ[tileIdx][this.\u1715] + this.ᜇ[tileIdx][this.\u1715] - 1 - this.ᜎ[tileIdx][this.\u1715];
							int num24 = (int)this.decSpec.nls.getTileDef(tileIdx);
							string text = string.Concat(new object[]
							{
								PdfNamedAction.b("\udc87\ue389\ue08b\ueb8d낏", num),
								this.TileIdx,
								PdfNamedAction.b("ꢇꊉ\uf88b\ue78dﲏ\uf791릓\ue695聯\ue899\ue89b꒝", num),
								this.\u1715,
								PdfNamedAction.b("ꆇ낉겋\ue18d\uf68f\uf491\ue793\uf395\uec97뚙벛\uf29d얟첡쎣튥삧蚩貫욭햯펱킳펵쪷骹킻\udbbd꺿ꗁ냃껅싇", num)
							});
							bool flag = false;
							num4 = 43;
							continue;
						}
						case 35:
							goto IL_0BF0;
						case 36:
							num4 = 42;
							continue;
						case 37:
						{
							int num23;
							int pos;
							if (pos > num23)
							{
								num4 = 101;
								continue;
							}
							goto IL_1037;
						}
						case 38:
							goto IL_0A8B;
						case 39:
						{
							int num21;
							if (num25 > num21)
							{
								num4 = 51;
								continue;
							}
							num18 = 0;
							num4 = 21;
							continue;
						}
						case 40:
							if (tile.y == numTiles.y - 1)
							{
								num4 = 76;
								continue;
							}
							num4 = 119;
							continue;
						case 41:
							return true;
						case 42:
						{
							int num21;
							if (num25 != num21)
							{
								num4 = 124;
								continue;
							}
							num26 = num27;
							num4 = 96;
							continue;
						}
						case 43:
							if ((bool)this.decSpec.pphs.getTileDef(tileIdx))
							{
								num4 = 8;
								continue;
							}
							goto IL_101B;
						case 44:
							goto IL_0331;
						case 45:
						{
							if (num28 < 0)
							{
								num4 = 95;
								continue;
							}
							PrecInfo precInfo = this.pktDec.getPrecInfo(num7, num6, num28);
							num4 = 92;
							continue;
						}
						case 46:
						{
							PrecInfo precInfo;
							if (precInfo.rguly == num26)
							{
								num4 = 82;
								continue;
							}
							goto IL_09DF;
						}
						case 47:
							num7++;
							num4 = 35;
							continue;
						case 48:
							goto IL_0BF0;
						case 49:
						{
							int num22;
							if (num18 != num22)
							{
								num4 = 28;
								continue;
							}
							num16 = num29;
							num4 = 57;
							continue;
						}
						case 50:
							goto IL_0FA1;
						case 51:
							num4 = 75;
							continue;
						case 52:
						{
							string text;
							FacilityManager.getMsgLogger().printmsg(1, text);
							num4 = 103;
							continue;
						}
						case 53:
						{
							PrecInfo precInfo;
							num17 = precInfo.rgulx;
							num4 = 61;
							continue;
						}
						case 54:
							goto IL_10D9;
						case 55:
							flag2 = this.pktDec.readPktHead(num13, num14, num15, array[num15][num14], this.\u1719[num15][num14], this.ᜄ);
							num4 = 100;
							continue;
						case 56:
						{
							int num22;
							if (num18 > num22)
							{
								num4 = 36;
								continue;
							}
							num15 = A_4;
							num4 = 16;
							continue;
						}
						case 57:
							goto IL_0D89;
						case 58:
						{
							string text;
							FacilityManager.getMsgLogger().printmsg(1, text);
							num4 = 41;
							continue;
						}
						case 59:
							goto IL_0C61;
						case 60:
							if (num15 < this.mdl.Length)
							{
								num4 = 77;
								continue;
							}
							goto IL_0E86;
						case 61:
							goto IL_0D5E;
						case 62:
							array[num7] = new int[this.mdl[num7] + 1];
							num4 = 133;
							continue;
						case 63:
							num4 = 106;
							continue;
						case 64:
							goto IL_0E9D;
						case 65:
						{
							PrecInfo precInfo;
							if (precInfo.rgulx == num16)
							{
								num4 = 27;
								continue;
							}
							goto IL_09DF;
						}
						case 66:
							num4 = 67;
							continue;
						case 67:
						{
							int num24;
							if (num13 < num24)
							{
								num4 = 115;
								continue;
							}
							goto IL_04F3;
						}
						case 68:
							goto IL_09F1;
						case 69:
							num4 = 97;
							continue;
						case 70:
						{
							string text;
							FacilityManager.getMsgLogger().printmsg(1, text);
							num4 = 126;
							continue;
						}
						case 71:
							goto IL_0C3D;
						case 72:
							num30 = num3;
							goto IL_11F9;
						case 73:
							if (num13 >= A_1)
							{
								num4 = 91;
								continue;
							}
							num4 = 118;
							continue;
						case 74:
							if (num15 >= A_5)
							{
								num4 = 98;
								continue;
							}
							num4 = 60;
							continue;
						case 75:
							if (this.ᜅ)
							{
								num4 = 70;
								continue;
							}
							return false;
						case 76:
							num4 = 72;
							continue;
						case 77:
							num14 = A_2;
							if (true)
							{
							}
							num4 = 1;
							continue;
						case 78:
							goto IL_0FF5;
						case 79:
							goto IL_11D4;
						case 80:
							if (flag2)
							{
								num4 = 20;
								continue;
							}
							num4 = 88;
							continue;
						case 81:
						{
							PrecInfo precInfo;
							num5 = precInfo.rgulx;
							num4 = 17;
							continue;
						}
						case 82:
							num13 = num11;
							num4 = 79;
							continue;
						case 83:
						{
							PrecInfo precInfo;
							if (precInfo.rguly > num19)
							{
								num4 = 30;
								continue;
							}
							goto IL_07E4;
						}
						case 84:
							goto IL_107A;
						case 85:
							num4 = 110;
							continue;
						case 86:
							goto IL_107A;
						case 87:
							goto IL_10B3;
						case 88:
						{
							bool flag;
							if (!flag)
							{
								num4 = 55;
								continue;
							}
							goto IL_0808;
						}
						case 89:
							goto IL_0331;
						case 90:
							num31 = tilePartULX + (tile.x + 1) * nomTileWidth;
							goto IL_0A23;
						case 91:
							array[num15][num14]++;
							num4 = 102;
							continue;
						case 92:
						{
							PrecInfo precInfo;
							if (precInfo.rgulx != num29)
							{
								num4 = 129;
								continue;
							}
							goto IL_09B4;
						}
						case 93:
							num4 = 7;
							continue;
						case 94:
							goto IL_0FC5;
						case 95:
							goto IL_0DB7;
						case 96:
							goto IL_0C61;
						case 97:
							if (num13 >= A_0[num15][num14])
							{
								num4 = 66;
								continue;
							}
							goto IL_04F3;
						case 98:
							num4 = 49;
							continue;
						case 99:
							if (tile.x == numTiles.x - 1)
							{
								num4 = 85;
								continue;
							}
							num4 = 90;
							continue;
						case 100:
							goto IL_0808;
						case 101:
							num4 = 128;
							continue;
						case 102:
							goto IL_09DF;
						case 103:
							goto IL_089D;
						case 104:
						{
							if (flag2)
							{
								num4 = 136;
								continue;
							}
							int pos;
							int num32 = this.ᜂ.Pos - pos;
							this.ᜏ.Add(num32);
							flag2 = this.pktDec.readPktBody(num13, num14, num15, array[num15][num14], this.\u1719[num15][num14], this.ᜄ);
							int num33 = this.ᜂ.Pos - pos;
							string text;
							object obj = text;
							text = string.Concat(new object[]
							{
								obj,
								PdfNamedAction.b("ꢇ\uda89\ue78b揄낏ﺑꦓ", num),
								num13,
								PdfNamedAction.b("ꒇ\uf889놋", num),
								num14,
								PdfNamedAction.b("ꒇ\ue989놋", num),
								num15,
								PdfNamedAction.b("ꒇ憎놋", num),
								array[num15][num14],
								PdfNamedAction.b("늇ꪉ", num),
								pos,
								PdfNamedAction.b("ꒇꪉ", num),
								num33,
								PdfNamedAction.b("ꒇꪉ", num),
								num32,
								PdfNamedAction.b("芇", num)
							});
							num4 = 125;
							continue;
						}
						case 105:
							goto IL_0D89;
						case 106:
							if (array[num15][num14] < this.pktDec.getNumPrecinct(num15, num14))
							{
								num4 = 24;
								continue;
							}
							goto IL_09DF;
						case 107:
							goto IL_0E86;
						case 108:
							num34 = imgULX;
							goto IL_0D16;
						case 109:
							num34 = tilePartULX + tile.x * nomTileWidth;
							goto IL_0D16;
						case 110:
							num31 = num2;
							goto IL_0A23;
						case 111:
							goto IL_0430;
						case 112:
						{
							PrecInfo precInfo;
							num20 = precInfo.rguly;
							num4 = 111;
							continue;
						}
						case 113:
							goto IL_10D9;
						case 114:
							if (this.ᜅ)
							{
								num4 = 52;
								continue;
							}
							return true;
						case 115:
						{
							int pos = this.ᜂ.Pos;
							num4 = 19;
							continue;
						}
						case 116:
							if (num7 >= A_5)
							{
								num4 = 12;
								continue;
							}
							num6 = A_2;
							num4 = 86;
							continue;
						case 117:
						{
							PrecInfo precInfo;
							if (precInfo.rgulx < num17)
							{
								num4 = 53;
								continue;
							}
							goto IL_0D5E;
						}
						case 118:
							if (num14 < A_0[num15].Length)
							{
								num4 = 69;
								continue;
							}
							goto IL_04F3;
						case 119:
							num30 = tilePartULY + (tile.y + 1) * nomTileHeight;
							goto IL_11F9;
						case 120:
							if (this.ᜅ)
							{
								num4 = 15;
								continue;
							}
							return true;
						case 121:
							num4 = 13;
							continue;
						case 122:
						{
							this.\u1715++;
							this.ᜂ.seek(this.ᜃ[tileIdx][this.\u1715]);
							int num23 = this.ᜂ.Pos + this.ᜇ[tileIdx][this.\u1715] - 1 - this.ᜎ[tileIdx][this.\u1715];
							num4 = 135;
							continue;
						}
						case 123:
							if (A_0[num7][num6] < num11)
							{
								num4 = 10;
								continue;
							}
							goto IL_0C3D;
						case 124:
							num26 = num20 + num25 * num10;
							num4 = 59;
							continue;
						case 125:
							if (flag2)
							{
								num4 = 93;
								continue;
							}
							goto IL_04F3;
						case 126:
							goto IL_0AFC;
						case 127:
						{
							PrecInfo precInfo;
							if (precInfo.rguly != num27)
							{
								num4 = 29;
								continue;
							}
							goto IL_07E4;
						}
						case 128:
							if (this.\u1715 < this.ᜃ[tileIdx].Length - 1)
							{
								num4 = 122;
								continue;
							}
							goto IL_1037;
						case 129:
							num4 = 117;
							continue;
						case 130:
							goto IL_101B;
						case 131:
							goto IL_11D4;
						case 132:
						{
							PrecInfo precInfo;
							num9 = precInfo.rgw;
							num10 = precInfo.rgh;
							num4 = 14;
							continue;
						}
						case 133:
							if (A_0[num7] != null)
							{
								num4 = 22;
								continue;
							}
							goto IL_0C3D;
						case 134:
							if (num14 <= this.mdl[num15])
							{
								num4 = 63;
								continue;
							}
							goto IL_09DF;
						case 135:
							goto IL_1037;
						case 136:
							num4 = 114;
							continue;
						case 137:
							num4 = 11;
							continue;
						}
						break;
						IL_0331:
						num4 = 39;
						continue;
						IL_0430:
						num4 = 83;
						continue;
						IL_04F3:
						num13++;
						num4 = 131;
						continue;
						IL_07E4:
						num4 = 9;
						continue;
						IL_0808:
						num4 = 104;
						continue;
						IL_09B4:
						num4 = 127;
						continue;
						IL_09DF:
						num14++;
						num4 = 68;
						continue;
						IL_0A23:
						int num35 = num31;
						num4 = 40;
						continue;
						IL_0A8B:
						num8++;
						num28--;
						num4 = 113;
						continue;
						IL_0ABD:
						num4 = 26;
						continue;
						IL_09F1:
						goto IL_0ABD;
						IL_0BF0:
						num4 = 116;
						continue;
						IL_0C3D:
						num28 = this.pktDec.getNumPrecinct(num7, num6) - 1;
						num4 = 54;
						continue;
						IL_0C61:
						num25++;
						num4 = 89;
						continue;
						IL_0D16:
						num29 = num34;
						num4 = 18;
						continue;
						IL_0D5E:
						num4 = 2;
						continue;
						IL_0D89:
						num18++;
						num4 = 87;
						continue;
						IL_0DB7:
						num6++;
						num4 = 84;
						continue;
						IL_0E86:
						num15++;
						num4 = 78;
						continue;
						IL_0E9D:
						num4 = 37;
						continue;
						IL_0FF5:
						num4 = 74;
						continue;
						IL_101B:
						num26 = num27;
						num16 = num29;
						num25 = 0;
						num4 = 44;
						continue;
						IL_1037:
						flag2 = this.pktDec.readSOPMarker(this.ᜄ, array[num15][num14], num15, num14);
						num4 = 80;
						continue;
						IL_107A:
						num4 = 5;
						continue;
						IL_10B3:
						num4 = 56;
						continue;
						IL_10D9:
						num4 = 45;
						continue;
						IL_1188:
						num27 = num12;
						num4 = 99;
						continue;
						IL_11D4:
						num4 = 73;
						continue;
						IL_11F9:
						int num36 = num30;
						tileIdx = this.TileIdx;
						num9 = 0;
						num10 = 0;
						num8 = 0;
						array = new int[A_5][];
						num11 = 100000;
						num17 = num35;
						num20 = num36;
						num5 = num29;
						num19 = num27;
						num7 = A_4;
						num4 = 48;
					}
				}
				return true;
				IL_089D:
				return true;
				IL_0AFC:
				return false;
				IL_0FA1:
				return true;
				IL_0FC5:
				throw new ApplicationException(PdfNamedAction.b("솇\ue789\ued8b\ue98d\uf58f늑\uf793\uf795\uf697\uf499\uf39b\uea9d肟쪡얣킥춧誩슫솭邯슱욳펵\udbb7펹튻\uddbd뒿", num));
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0005A0B4 File Offset: 0x000590B4
		private bool ᜀ(int[][] A_0, int A_1, int A_2, int A_3, int A_4, int A_5)
		{
			int num = 13;
			switch (0)
			{
			default:
				for (;;)
				{
					Coord numTiles = base.getNumTiles(null);
					Coord tile = base.getTile(null);
					int imgULX = this.hd.ImgULX;
					int imgULY = this.hd.ImgULY;
					int num2 = imgULX + this.hd.ImgWidth;
					int num3 = imgULY + this.hd.ImgHeight;
					int tilePartULX = this.TilePartULX;
					int tilePartULY = this.TilePartULY;
					int nomTileWidth = this.NomTileWidth;
					int nomTileHeight = this.NomTileHeight;
					int num4 = 94;
					for (;;)
					{
						int num6;
						int num7;
						int num8;
						int num9;
						int num10;
						int num11;
						int num12;
						int[][] array;
						int num13;
						int num14;
						int num15;
						int num17;
						int num18;
						int num19;
						int num21;
						int num22;
						int num23;
						int num25;
						int num26;
						int num27;
						int tileIdx;
						int num28;
						bool flag2;
						int num32;
						int num34;
						switch (num4)
						{
						case 0:
						{
							int num5 = num6 + num7 * num8;
							num4 = 76;
							continue;
						}
						case 1:
							goto IL_1093;
						case 2:
							num4 = 29;
							continue;
						case 3:
							goto IL_102A;
						case 4:
							num4 = 52;
							continue;
						case 5:
							if (true)
							{
							}
							num4 = 6;
							continue;
						case 6:
							if (num9 <= this.mdl[num10])
							{
								num4 = 103;
								continue;
							}
							goto IL_0637;
						case 7:
						{
							int pos = this.ᜂ.Pos;
							num4 = 90;
							continue;
						}
						case 8:
							if (tile.x == numTiles.x - 1)
							{
								num4 = 134;
								continue;
							}
							num4 = 114;
							continue;
						case 9:
						{
							bool flag = true;
							num4 = 117;
							continue;
						}
						case 10:
							goto IL_0E04;
						case 11:
							num11 = imgULX;
							goto IL_0AB5;
						case 12:
							num12 = tilePartULY + tile.y * nomTileHeight;
							goto IL_11C0;
						case 13:
							goto IL_09D6;
						case 14:
							if (array[num13][num14] < this.pktDec.getNumPrecinct(num13, num14))
							{
								num4 = 53;
								continue;
							}
							goto IL_0790;
						case 15:
							if (A_0[num10] != null)
							{
								num4 = 86;
								continue;
							}
							goto IL_09D6;
						case 16:
							num4 = 28;
							continue;
						case 17:
							num10++;
							num4 = 100;
							continue;
						case 18:
							goto IL_1152;
						case 19:
						{
							PrecInfo precInfo;
							num15 = precInfo.rgw;
							num8 = precInfo.rgh;
							num4 = 110;
							continue;
						}
						case 20:
						{
							int pos;
							int num16;
							if (pos > num16)
							{
								num4 = 65;
								continue;
							}
							goto IL_1050;
						}
						case 21:
							goto IL_0351;
						case 22:
							goto IL_0351;
						case 23:
							goto IL_0404;
						case 24:
							if (num14 <= this.mdl[num13])
							{
								num4 = 30;
								continue;
							}
							goto IL_0790;
						case 25:
							num4 = 12;
							continue;
						case 26:
							if (this.ᜅ)
							{
								num4 = 92;
								continue;
							}
							return true;
						case 27:
							goto IL_08D8;
						case 28:
							if (this.ᜅ)
							{
								num4 = 133;
								continue;
							}
							return true;
						case 29:
							num17 = num3;
							goto IL_1178;
						case 30:
							num4 = 14;
							continue;
						case 31:
							num12 = imgULY;
							goto IL_11C0;
						case 32:
							num11 = tilePartULX + tile.x * nomTileWidth;
							goto IL_0AB5;
						case 33:
							goto IL_102A;
						case 34:
						{
							PrecInfo precInfo;
							if (precInfo.rgulx != num18)
							{
								num4 = 4;
								continue;
							}
							goto IL_0476;
						}
						case 35:
							num19 = num2;
							goto IL_07E0;
						case 36:
						{
							PrecInfo precInfo;
							int num20;
							if (precInfo.rgulx == num20)
							{
								num4 = 38;
								continue;
							}
							goto IL_0790;
						}
						case 37:
						{
							bool flag;
							if (!flag)
							{
								num4 = 115;
								continue;
							}
							goto IL_05BA;
						}
						case 38:
							num4 = 129;
							continue;
						case 39:
						{
							PrecInfo precInfo;
							if (precInfo.rguly < num6)
							{
								num4 = 102;
								continue;
							}
							goto IL_10F5;
						}
						case 40:
						{
							PrecInfo precInfo;
							num21 = precInfo.rgulx;
							num4 = 127;
							continue;
						}
						case 41:
							num22 = A_0[num10][num9];
							num4 = 13;
							continue;
						case 42:
							num4 = 32;
							continue;
						case 43:
						{
							string text;
							FacilityManager.getMsgLogger().printmsg(1, text);
							num4 = 73;
							continue;
						}
						case 44:
							if (A_0[num10][num9] < num22)
							{
								num4 = 41;
								continue;
							}
							goto IL_09D6;
						case 45:
						{
							int num24;
							if (num23 > num24)
							{
								num4 = 124;
								continue;
							}
							num14 = A_2;
							num4 = 101;
							continue;
						}
						case 46:
						{
							PrecInfo precInfo;
							if (precInfo.rgulx > num21)
							{
								num4 = 40;
								continue;
							}
							goto IL_0476;
						}
						case 47:
							goto IL_1152;
						case 48:
						{
							string text;
							FacilityManager.getMsgLogger().printmsg(1, text);
							num4 = 27;
							continue;
						}
						case 49:
							if (num10 < this.mdl.Length)
							{
								num4 = 5;
								continue;
							}
							goto IL_0637;
						case 50:
							if (num14 < A_0[num13].Length)
							{
								num4 = 64;
								continue;
							}
							goto IL_050E;
						case 51:
							goto IL_1013;
						case 52:
						{
							PrecInfo precInfo;
							if (precInfo.rgulx < num25)
							{
								num4 = 89;
								continue;
							}
							goto IL_0812;
						}
						case 53:
						{
							PrecInfo precInfo = this.pktDec.getPrecInfo(num13, num14, array[num13][num14]);
							num4 = 36;
							continue;
						}
						case 54:
							goto IL_0688;
						case 55:
							if (this.ᜅ)
							{
								num4 = 43;
								continue;
							}
							return true;
						case 56:
							if (num9 >= A_3)
							{
								num4 = 17;
								continue;
							}
							num4 = 49;
							continue;
						case 57:
							if (num13 < this.mdl.Length)
							{
								num4 = 63;
								continue;
							}
							goto IL_09FA;
						case 58:
						{
							int num20 = num25 + num23 * num15;
							num4 = 51;
							continue;
						}
						case 59:
						{
							if (num26 == 0)
							{
								num4 = 19;
								continue;
							}
							PrecInfo precInfo;
							num15 = MathUtil.gcd(num15, precInfo.rgw);
							num8 = MathUtil.gcd(num8, precInfo.rgh);
							num4 = 1;
							continue;
						}
						case 60:
							goto IL_0A7C;
						case 61:
							goto IL_1013;
						case 62:
							goto IL_0812;
						case 63:
						{
							int num5 = num27;
							int num20 = num18;
							num7 = 0;
							num4 = 108;
							continue;
						}
						case 64:
							num4 = 125;
							continue;
						case 65:
							num4 = 126;
							continue;
						case 66:
						{
							this.\u1715++;
							this.ᜂ.seek(this.ᜃ[tileIdx][this.\u1715]);
							int num16 = this.ᜂ.Pos + this.ᜇ[tileIdx][this.\u1715] - 1 - this.ᜎ[tileIdx][this.\u1715];
							num4 = 87;
							continue;
						}
						case 67:
							if (num28 >= A_1)
							{
								num4 = 120;
								continue;
							}
							num4 = 50;
							continue;
						case 68:
							goto IL_0522;
						case 69:
						{
							if (flag2)
							{
								num4 = 16;
								continue;
							}
							int pos;
							int num29 = this.ᜂ.Pos - pos;
							this.ᜏ.Add(num29);
							flag2 = this.pktDec.readPktBody(num28, num14, num13, array[num13][num14], this.\u1719[num13][num14], this.ᜄ);
							int num30 = this.ᜂ.Pos - pos;
							string text;
							object obj = text;
							text = string.Concat(new object[]
							{
								obj,
								PdfNamedAction.b("ꮊ\udd8c\ue48e\ue590뎒璉ꪖ", num),
								num28,
								PdfNamedAction.b("\ua78aﾌ늎", num),
								num14,
								PdfNamedAction.b("\ua78a\uee8c늎", num),
								num13,
								PdfNamedAction.b("\ua78aﶌ늎", num),
								array[num13][num14],
								PdfNamedAction.b("놊권", num),
								pos,
								PdfNamedAction.b("\ua78a권", num),
								num30,
								PdfNamedAction.b("\ua78a권", num),
								num29,
								PdfNamedAction.b("膊", num)
							});
							num4 = 84;
							continue;
						}
						case 70:
							if (tile.y != 0)
							{
								num4 = 25;
								continue;
							}
							num4 = 31;
							continue;
						case 71:
							num4 = 39;
							continue;
						case 72:
						{
							int num31;
							if (num7 != num31)
							{
								num4 = 0;
								continue;
							}
							int num5 = num27;
							num4 = 54;
							continue;
						}
						case 73:
							goto IL_03DC;
						case 74:
							goto IL_0429;
						case 75:
						{
							int num24;
							if (num23 != num24)
							{
								num4 = 58;
								continue;
							}
							int num20 = num18;
							num4 = 61;
							continue;
						}
						case 76:
							goto IL_0688;
						case 77:
						{
							if (num26 == 0)
							{
								num4 = 104;
								continue;
							}
							int num31 = (num32 - num6) / num8 + 1;
							int num24 = (num21 - num25) / num15 + 1;
							flag2 = false;
							int num16 = this.ᜃ[tileIdx][this.\u1715] + this.ᜇ[tileIdx][this.\u1715] - 1 - this.ᜎ[tileIdx][this.\u1715];
							int num33 = (int)this.decSpec.nls.getTileDef(tileIdx);
							string text = string.Concat(new object[]
							{
								PdfNamedAction.b("\udf8a\ue48c\ue38e\uf490뎒", num),
								this.TileIdx,
								PdfNamedAction.b("ꮊꖌﮎ\uf890ﾒ\uf094몖\ue998漢\uef9c\ueb9e鮠", num),
								this.\u1715,
								PdfNamedAction.b("ꊊ람꾎ﺐ\uf592\uf394\ue496ﲘ\uef9a놜뾞춠욢쮤삦\udda8쎪膬辮\ud9b0횲풴펶\udcb8즺鶼펾꓀귂ꋄ돆ꇈ쇊", num)
							});
							bool flag = false;
							num4 = 107;
							continue;
						}
						case 78:
							if (this.ᜅ)
							{
								num4 = 48;
								continue;
							}
							return false;
						case 79:
						{
							PrecInfo precInfo;
							if (precInfo.rguly != num27)
							{
								num4 = 71;
								continue;
							}
							goto IL_0429;
						}
						case 80:
							num28 = num22;
							num4 = 135;
							continue;
						case 81:
							goto IL_120D;
						case 82:
							this.pktDec.readPktHead(num28, num14, num13, array[num13][num14], this.\u1719[num13][num14], this.ᜄ);
							num4 = 10;
							continue;
						case 83:
							if (tile.y == numTiles.y - 1)
							{
								num4 = 2;
								continue;
							}
							num4 = 105;
							continue;
						case 84:
							if (flag2)
							{
								num4 = 23;
								continue;
							}
							goto IL_050E;
						case 85:
							num4 = 26;
							continue;
						case 86:
							num4 = 113;
							continue;
						case 87:
							goto IL_1050;
						case 88:
							goto IL_09FA;
						case 89:
						{
							PrecInfo precInfo;
							num25 = precInfo.rgulx;
							num4 = 62;
							continue;
						}
						case 90:
						{
							bool flag;
							if (flag)
							{
								num4 = 82;
								continue;
							}
							goto IL_0E04;
						}
						case 91:
							goto IL_090E;
						case 92:
						{
							string text;
							FacilityManager.getMsgLogger().printmsg(1, text);
							num4 = 116;
							continue;
						}
						case 93:
							goto IL_0CF0;
						case 94:
							if (tile.x != 0)
							{
								num4 = 42;
								continue;
							}
							num4 = 11;
							continue;
						case 95:
							num4 = 44;
							continue;
						case 96:
						{
							PrecInfo precInfo;
							num32 = precInfo.rguly;
							num4 = 74;
							continue;
						}
						case 97:
						{
							int num31;
							if (num7 > num31)
							{
								num4 = 88;
								continue;
							}
							num23 = 0;
							num4 = 47;
							continue;
						}
						case 98:
							goto IL_10F5;
						case 99:
							goto IL_0CF0;
						case 100:
							goto IL_0A7C;
						case 101:
							goto IL_090E;
						case 102:
						{
							PrecInfo precInfo;
							num6 = precInfo.rguly;
							num4 = 98;
							continue;
						}
						case 103:
							array[num10] = new int[this.mdl[num10] + 1];
							num4 = 15;
							continue;
						case 104:
							goto IL_0632;
						case 105:
							num17 = tilePartULY + (tile.y + 1) * nomTileHeight;
							goto IL_1178;
						case 106:
							num4 = 78;
							continue;
						case 107:
							if ((bool)this.decSpec.pphs.getTileDef(tileIdx))
							{
								num4 = 9;
								continue;
							}
							goto IL_02F9;
						case 108:
							goto IL_120D;
						case 109:
							if (flag2)
							{
								num4 = 85;
								continue;
							}
							num4 = 37;
							continue;
						case 110:
							goto IL_1093;
						case 111:
							if (num13 >= A_5)
							{
								num4 = 106;
								continue;
							}
							num4 = 57;
							continue;
						case 112:
							goto IL_0637;
						case 113:
							if (num9 < A_0[num10].Length)
							{
								num4 = 95;
								continue;
							}
							goto IL_09D6;
						case 114:
							num19 = tilePartULX + (tile.x + 1) * nomTileWidth;
							goto IL_07E0;
						case 115:
							flag2 = this.pktDec.readPktHead(num28, num14, num13, array[num13][num14], this.\u1719[num13][num14], this.ᜄ);
							num4 = 128;
							continue;
						case 116:
							goto IL_06E3;
						case 117:
							goto IL_02F9;
						case 118:
						{
							if (num34 < 0)
							{
								num4 = 112;
								continue;
							}
							PrecInfo precInfo = this.pktDec.getPrecInfo(num10, num9, num34);
							num4 = 34;
							continue;
						}
						case 119:
							if (num10 >= A_5)
							{
								num4 = 122;
								continue;
							}
							num9 = A_2;
							num4 = 3;
							continue;
						case 120:
							array[num13][num14]++;
							num4 = 121;
							continue;
						case 121:
							goto IL_0790;
						case 122:
							num4 = 77;
							continue;
						case 123:
						{
							PrecInfo precInfo;
							if (precInfo.rguly > num32)
							{
								num4 = 96;
								continue;
							}
							goto IL_0429;
						}
						case 124:
							num4 = 72;
							continue;
						case 125:
							if (num28 >= A_0[num13][num14])
							{
								num4 = 7;
								continue;
							}
							goto IL_050E;
						case 126:
							if (this.\u1715 < this.ᜃ[tileIdx].Length - 1)
							{
								num4 = 66;
								continue;
							}
							goto IL_1050;
						case 127:
							goto IL_0476;
						case 128:
							goto IL_05BA;
						case 129:
						{
							int num5;
							PrecInfo precInfo;
							if (precInfo.rguly == num5)
							{
								num4 = 80;
								continue;
							}
							goto IL_0790;
						}
						case 130:
							num4 = 75;
							continue;
						case 131:
							if (num14 >= A_3)
							{
								num4 = 130;
								continue;
							}
							num4 = 24;
							continue;
						case 132:
							goto IL_0EC4;
						case 133:
						{
							string text;
							FacilityManager.getMsgLogger().printmsg(1, text);
							num4 = 132;
							continue;
						}
						case 134:
							num4 = 35;
							continue;
						case 135:
							goto IL_0522;
						}
						break;
						IL_02F9:
						num13 = A_4;
						num4 = 22;
						continue;
						IL_0351:
						num4 = 111;
						continue;
						IL_0404:
						num4 = 55;
						continue;
						IL_0637:
						num9++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0404;
						default:
							if (false)
							{
							}
							num4 = 33;
							continue;
						}
						IL_0429:
						num4 = 59;
						continue;
						IL_0476:
						num4 = 79;
						continue;
						IL_050E:
						num28++;
						num4 = 68;
						continue;
						IL_0522:
						num4 = 67;
						continue;
						IL_05BA:
						num4 = 69;
						continue;
						IL_0688:
						num7++;
						num4 = 81;
						continue;
						IL_0790:
						num14++;
						num4 = 91;
						continue;
						IL_07E0:
						int num35 = num19;
						num4 = 83;
						continue;
						IL_0812:
						num4 = 46;
						continue;
						IL_090E:
						num4 = 131;
						continue;
						IL_09D6:
						num34 = this.pktDec.getNumPrecinct(num10, num9) - 1;
						num4 = 93;
						continue;
						IL_09FA:
						num13++;
						num4 = 21;
						continue;
						IL_0A7C:
						num4 = 119;
						continue;
						IL_0AB5:
						num18 = num11;
						num4 = 70;
						continue;
						IL_0CF0:
						num4 = 118;
						continue;
						IL_0E04:
						num4 = 20;
						continue;
						IL_1013:
						num23++;
						num4 = 18;
						continue;
						IL_102A:
						num4 = 56;
						continue;
						IL_1050:
						flag2 = this.pktDec.readSOPMarker(this.ᜄ, array[num13][num14], num13, num14);
						num4 = 109;
						continue;
						IL_1093:
						num26++;
						num34--;
						num4 = 99;
						continue;
						IL_10F5:
						num4 = 123;
						continue;
						IL_1152:
						num4 = 45;
						continue;
						IL_1178:
						int num36 = num17;
						tileIdx = this.TileIdx;
						num15 = 0;
						num8 = 0;
						num26 = 0;
						array = new int[A_5][];
						num22 = 100000;
						num25 = num35;
						num6 = num36;
						num21 = num18;
						num32 = num27;
						num10 = A_4;
						num4 = 60;
						continue;
						IL_11C0:
						num27 = num12;
						num4 = 8;
						continue;
						IL_120D:
						num4 = 97;
					}
				}
				return true;
				IL_03DC:
				return true;
				IL_0632:
				throw new ApplicationException(PdfNamedAction.b("슊\ue08c\uee8e\uf690\uf692떔\uf496\uf898\uf59a\uf39c\uf09e햠莢춤욦\udfa8캪趬솮\udeb0鎲어얶\udcb8\ud8ba풼톾ꋀ럂", num));
				IL_06E3:
				return true;
				IL_08D8:
				return false;
				IL_0EC4:
				return true;
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0005B2F8 File Offset: 0x0005A2F8
		private void ᜀ(int A_0)
		{
			int num = 0;
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜏ = ArrayList.Synchronized(new ArrayList(10));
					int num2 = (int)this.decSpec.nls.getTileDef(A_0);
					int num3 = 137;
					for (;;)
					{
						int num4;
						int num5;
						int num7;
						int[][] array;
						int num8;
						int num9;
						int num10;
						int[][] array2;
						bool flag;
						int num18;
						int[][] array3;
						bool flag2;
						int num22;
						int num25;
						int num26;
						CBlkInfo cblkInfo;
						int num29;
						int num31;
						int num34;
						switch (num3)
						{
						case 0:
							num4 = 1;
							goto IL_1319;
						case 1:
						{
							int num6;
							if (this.\u1719[num5][num6][num7] != null)
							{
								num3 = 136;
								continue;
							}
							goto IL_13E1;
						}
						case 2:
							if (array != null)
							{
								num3 = 51;
								continue;
							}
							num3 = 0;
							continue;
						case 3:
							if (this.\u1719[num8] != null)
							{
								num3 = 36;
								continue;
							}
							goto IL_0ECC;
						case 4:
						{
							int num6;
							if (this.\u1719[num9][num6][num7] != null)
							{
								num3 = 102;
								continue;
							}
							goto IL_0E36;
						}
						case 5:
						{
							int num6;
							num10 = this.\u1719[num8][num6][num7].Length;
							num3 = 108;
							continue;
						}
						case 6:
						{
							int num11;
							if (num5 >= num11)
							{
								num3 = 49;
								continue;
							}
							num3 = 58;
							continue;
						}
						case 7:
						{
							int num6;
							if (this.\u1719[num9][num6] != null)
							{
								num3 = 23;
								continue;
							}
							goto IL_0E36;
						}
						case 8:
							goto IL_1449;
						case 9:
							goto IL_104E;
						case 10:
							goto IL_0D3F;
						case 11:
							num3 = 62;
							continue;
						case 12:
							try
							{
								for (;;)
								{
									int num12 = 0;
									num3 = 8;
									for (;;)
									{
										int num13;
										int num15;
										int num20;
										switch (num3)
										{
										case 0:
											goto IL_06BA;
										case 1:
											goto IL_067A;
										case 2:
										{
											int num14;
											num13 = num14;
											num3 = 19;
											continue;
										}
										case 3:
											goto IL_067A;
										case 4:
											num12++;
											num3 = 13;
											continue;
										case 5:
											goto IL_0579;
										case 6:
											goto IL_067A;
										case 7:
											goto IL_067A;
										case 8:
											goto IL_071B;
										case 9:
											if (num13 < array2[num15].Length)
											{
												num3 = 29;
												continue;
											}
											goto IL_051D;
										case 10:
											goto IL_0559;
										case 11:
										{
											int num16;
											if (num15 >= num16)
											{
												num3 = 26;
												continue;
											}
											num3 = 21;
											continue;
										}
										case 12:
										{
											int num17;
											if (num13 >= num17)
											{
												num3 = 5;
												continue;
											}
											num3 = 9;
											continue;
										}
										case 13:
											goto IL_071B;
										case 14:
											goto IL_051D;
										case 15:
											goto IL_0801;
										case 16:
											goto IL_080D;
										case 17:
											if (!flag)
											{
												num3 = 27;
												continue;
											}
											goto IL_0801;
										case 18:
											goto IL_067A;
										case 19:
											goto IL_0559;
										case 20:
											num3 = 0;
											continue;
										case 21:
											if (num15 < array2.Length)
											{
												num3 = 2;
												continue;
											}
											goto IL_0579;
										case 22:
											if (num12 < num18)
											{
												int num19 = array3[num12][1];
												int num14 = array3[num12][2];
												int num17 = array3[num12][3];
												num20 = array3[num12][4];
												int num16 = array3[num12][5];
												int num21 = array3[num12][0];
												num3 = 24;
												continue;
											}
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_0652;
											default:
												if (false)
												{
												}
												num3 = 15;
												continue;
											}
											break;
										case 23:
											goto IL_06BC;
										case 24:
										{
											int num21;
											switch (num21)
											{
											case 0:
											{
												int num14;
												int num16;
												int num17;
												int num19;
												flag = this.ᜄ(array2, num19, num14, num17, num20, num16);
												num3 = 1;
												continue;
											}
											case 1:
											{
												int num14;
												int num16;
												int num17;
												int num19;
												flag = this.ᜃ(array2, num19, num14, num17, num20, num16);
												num3 = 3;
												continue;
											}
											case 2:
											{
												int num14;
												int num16;
												int num17;
												int num19;
												flag = this.ᜂ(array2, num19, num14, num17, num20, num16);
												num3 = 6;
												continue;
											}
											case 3:
											{
												int num14;
												int num16;
												int num17;
												int num19;
												flag = this.ᜁ(array2, num19, num14, num17, num20, num16);
												num3 = 7;
												continue;
											}
											case 4:
											{
												int num14;
												int num16;
												int num17;
												int num19;
												flag = this.ᜀ(array2, num19, num14, num17, num20, num16);
												num3 = 18;
												continue;
											}
											default:
												num3 = 20;
												continue;
											}
											break;
										}
										case 25:
											goto IL_06BC;
										case 26:
											num3 = 17;
											continue;
										case 27:
											num3 = 28;
											continue;
										case 28:
											if (!this.\u171B)
											{
												num3 = 4;
												continue;
											}
											goto IL_0801;
										case 29:
										{
											int num19;
											array2[num15][num13] = num19;
											goto IL_0652;
										}
										}
										break;
										IL_051D:
										num13++;
										num3 = 10;
										continue;
										IL_0559:
										num3 = 12;
										continue;
										IL_0579:
										num15++;
										num3 = 23;
										continue;
										IL_0652:
										num3 = 14;
										continue;
										IL_067A:
										num15 = num20;
										num3 = 25;
										continue;
										IL_06BC:
										num3 = 11;
										continue;
										IL_071B:
										num3 = 22;
										continue;
										IL_0801:
										num3 = 16;
									}
								}
								IL_06BA:
								throw new ArgumentException(PdfNamedAction.b("ぽ\uef7f\uf681ꒃ\uf485\ued87\ue989\ue38b\ue98dﺏﮑ\uee93\uf395ﲗ몙\uec9b\uec9d쾟얡횣쎥\udba7\ud9a9얫솭\udeaf銱삳쾵좷\udfb9", num));
								IL_080D:
								goto IL_0315;
							}
							catch (EndOfStreamException ex)
							{
								throw ex;
							}
							goto IL_0817;
							IL_0315:
							num3 = 134;
							continue;
						case 13:
							if (!flag2)
							{
								num3 = 67;
								continue;
							}
							goto IL_108C;
						case 14:
							if (flag)
							{
								num3 = 46;
								continue;
							}
							return;
						case 15:
							goto IL_0E4D;
						case 16:
							num3 = 132;
							continue;
						case 17:
						{
							int num6;
							num6++;
							num3 = 52;
							continue;
						}
						case 18:
							goto IL_0E4D;
						case 19:
							this.ᜄ[A_0 + 1] += this.ᜄ[A_0] - (this.ᜈ[A_0] - this.ᜉ[A_0]);
							num3 = 96;
							continue;
						case 20:
						{
							int num6 = 0;
							num3 = 74;
							continue;
						}
						case 21:
							num7 = 0;
							num3 = 93;
							continue;
						case 22:
							this.anbytes += num22 - this.ᜄ[A_0];
							num3 = 14;
							continue;
						case 23:
							num3 = 4;
							continue;
						case 24:
							goto IL_0BA2;
						case 25:
							num3 = 7;
							continue;
						case 26:
						{
							bool flag3 = false;
							int[] array4 = new int[this.ᜏ.Count];
							int num23 = this.ᜏ.Count - 1;
							num3 = 123;
							continue;
						}
						case 27:
							return;
						case 28:
						{
							int num24;
							num24++;
							num3 = 15;
							continue;
						}
						case 29:
							goto IL_0CB9;
						case 30:
							goto IL_0361;
						case 31:
							if (num7 != 0)
							{
								num3 = 106;
								continue;
							}
							goto IL_039A;
						case 32:
							goto IL_13E1;
						case 33:
							goto IL_1336;
						case 34:
							num3 = 124;
							continue;
						case 35:
							goto IL_0D1A;
						case 36:
							num3 = 131;
							continue;
						case 37:
							if (num7 == 0)
							{
								num3 = 99;
								continue;
							}
							goto IL_039A;
						case 38:
							num3 = 104;
							continue;
						case 39:
						{
							int num6;
							if (this.\u1719[num25][num6] != null)
							{
								num3 = 42;
								continue;
							}
							goto IL_104E;
						}
						case 40:
						{
							int num6;
							if (num6 == 0)
							{
								num3 = 50;
								continue;
							}
							goto IL_0FDC;
						}
						case 41:
							goto IL_0C7F;
						case 42:
							num3 = 75;
							continue;
						case 43:
							num4 = array.Length;
							goto IL_1319;
						case 44:
						{
							int num11;
							if (num9 >= num11)
							{
								num3 = 28;
								continue;
							}
							num3 = 73;
							continue;
						}
						case 45:
							num3 = 79;
							continue;
						case 46:
							goto IL_09ED;
						case 47:
							if (num26 >= num18)
							{
								num3 = 101;
								continue;
							}
							array3[num26] = new int[6];
							num26++;
							num3 = 54;
							continue;
						case 48:
							if (A_0 < base.getNumTiles() - 1)
							{
								num3 = 19;
								continue;
							}
							return;
						case 49:
						{
							int num24 = 0;
							num3 = 18;
							continue;
						}
						case 50:
							num3 = 37;
							continue;
						case 51:
							num3 = 43;
							continue;
						case 52:
							goto IL_1011;
						case 53:
						{
							int num27;
							if (num27 >= num10)
							{
								num3 = 138;
								continue;
							}
							int num28 = 0;
							num5 = 0;
							num3 = 107;
							continue;
						}
						case 54:
							goto IL_0D1A;
						case 55:
							if (this.\u1719 != null)
							{
								num3 = 68;
								continue;
							}
							goto IL_14A4;
						case 56:
							this.ᜄ[A_0] -= cblkInfo.len[num29];
							this.anbytes += cblkInfo.len[num29];
							num3 = 84;
							continue;
						case 57:
						{
							int num6;
							int num27;
							int num28 = this.\u1719[num5][num6][num7][num27].Length;
							num3 = 32;
							continue;
						}
						case 58:
							if (this.\u1719[num5] != null)
							{
								num3 = 34;
								continue;
							}
							goto IL_13E1;
						case 59:
						{
							bool flag3;
							if (!flag3)
							{
								num3 = 135;
								continue;
							}
							goto IL_108C;
						}
						case 60:
							goto IL_02EF;
						case 61:
							goto IL_0B7C;
						case 62:
							if (cblkInfo.len[num29] < this.ᜄ[A_0])
							{
								num3 = 72;
								continue;
							}
							goto IL_0DC5;
						case 63:
						{
							int num27;
							num27++;
							num3 = 8;
							continue;
						}
						case 64:
							goto IL_0A47;
						case 65:
						{
							int num6;
							int num27;
							if (this.\u1719[num9][num6][num7][num27] != null)
							{
								num3 = 70;
								continue;
							}
							goto IL_0E36;
						}
						case 66:
							flag2 = false;
							num29 = 0;
							num3 = 82;
							continue;
						case 67:
							num3 = 92;
							continue;
						case 68:
						{
							int num11 = this.\u1719.Length;
							int num30 = 0;
							num31 = 0;
							num3 = 133;
							continue;
						}
						case 69:
						{
							bool flag3 = true;
							flag2 = true;
							num3 = 128;
							continue;
						}
						case 70:
							num3 = 114;
							continue;
						case 71:
						{
							int num6;
							int num27;
							if (this.\u1719[num5][num6][num7][num27] != null)
							{
								num3 = 38;
								continue;
							}
							goto IL_13E1;
						}
						case 72:
							num3 = 98;
							continue;
						case 73:
							if (this.\u1719[num9] != null)
							{
								num3 = 25;
								continue;
							}
							goto IL_0E36;
						case 74:
							goto IL_1011;
						case 75:
						{
							int num6;
							int num32;
							if (this.\u1719[num25][num6].Length > num32)
							{
								num3 = 100;
								continue;
							}
							goto IL_104E;
						}
						case 76:
							if (this.ᜄ[A_0] < this.ᜈ[A_0] - this.ᜉ[A_0])
							{
								num3 = 26;
								continue;
							}
							this.anbytes += this.ᜈ[A_0] - this.ᜉ[A_0];
							num3 = 48;
							continue;
						case 77:
						{
							int num30 = this.\u1719[num31].Length;
							num3 = 143;
							continue;
						}
						case 78:
							if (this.\u1719[num25] != null)
							{
								num3 = 86;
								continue;
							}
							goto IL_104E;
						case 79:
						{
							int num6;
							if (this.\u1719[num8][num6][num7].Length > num10)
							{
								num3 = 5;
								continue;
							}
							goto IL_0ECC;
						}
						case 80:
						{
							int num11;
							if (num8 >= num11)
							{
								num3 = 116;
								continue;
							}
							num3 = 3;
							continue;
						}
						case 81:
							num3 = 90;
							continue;
						case 82:
							goto IL_1424;
						case 83:
							goto IL_0BA2;
						case 84:
							goto IL_0E36;
						case 85:
							num3 = 31;
							continue;
						case 86:
							num3 = 39;
							continue;
						case 87:
						{
							MemoryStream packedPktHead = this.hd.getPackedPktHead(A_0);
							this.\u1719 = this.pktDec.restart(this.nc, this.mdl, num2, this.\u1719, true, packedPktHead);
							num3 = 121;
							continue;
						}
						case 88:
							if (cblkInfo.len[num29] != 0)
							{
								num3 = 11;
								continue;
							}
							goto IL_0E36;
						case 89:
							goto IL_1449;
						case 90:
						{
							int num30;
							if (this.\u1719[num31].Length > num30)
							{
								num3 = 77;
								continue;
							}
							goto IL_1561;
						}
						case 91:
						{
							int num6;
							int num30;
							if (num6 >= num30)
							{
								num3 = 127;
								continue;
							}
							int num32 = 0;
							num25 = 0;
							num3 = 139;
							continue;
						}
						case 92:
						{
							int[] array4;
							if (this.ᜄ[A_0] < array4[cblkInfo.pktIdx[num29]])
							{
								num3 = 69;
								continue;
							}
							num3 = 59;
							continue;
						}
						case 93:
							goto IL_0CB9;
						case 94:
							goto IL_0B04;
						case 95:
							goto IL_0D3F;
						case 96:
							return;
						case 97:
						{
							int num24;
							int num28;
							if (num24 >= num28)
							{
								num3 = 63;
								continue;
							}
							num9 = 0;
							num3 = 61;
							continue;
						}
						case 98:
							if (!flag2)
							{
								num3 = 56;
								continue;
							}
							goto IL_0DC5;
						case 99:
							goto IL_0FDC;
						case 100:
						{
							int num6;
							int num32 = this.\u1719[num25][num6].Length;
							num3 = 9;
							continue;
						}
						case 101:
						{
							int num33 = 0;
							array3[0][1] = 0;
							num3 = 103;
							continue;
						}
						case 102:
							num3 = 65;
							continue;
						case 103:
						{
							if (array == null)
							{
								num3 = 119;
								continue;
							}
							int num33 = 0;
							num3 = 140;
							continue;
						}
						case 104:
						{
							int num6;
							int num27;
							int num28;
							if (this.\u1719[num5][num6][num7][num27].Length > num28)
							{
								num3 = 57;
								continue;
							}
							goto IL_13E1;
						}
						case 105:
						{
							int num33;
							if (num33 >= num18)
							{
								num3 = 24;
								continue;
							}
							array3[num33][0] = array[num33][5];
							array3[num33][1] = array[num33][2];
							array3[num33][2] = array[num33][0];
							array3[num33][3] = array[num33][3];
							array3[num33][4] = array[num33][1];
							array3[num33][5] = array[num33][4];
							num33++;
							num3 = 30;
							continue;
						}
						case 106:
							goto IL_1037;
						case 107:
							goto IL_1336;
						case 108:
							goto IL_0ECC;
						case 109:
							goto IL_0E36;
						case 110:
						{
							int num32;
							if (num7 >= num32)
							{
								num3 = 17;
								continue;
							}
							num3 = 40;
							continue;
						}
						case 111:
							if (num34 >= this.nc)
							{
								num3 = 12;
								continue;
							}
							array2[num34] = new int[(int)this.decSpec.dls.getTileCompVal(A_0, num34) + 1];
							num34++;
							num3 = 10;
							continue;
						case 112:
							if (num29 >= num2)
							{
								num3 = 27;
								continue;
							}
							num3 = 55;
							continue;
						case 113:
						{
							int num6;
							int num24;
							int num27;
							cblkInfo = this.\u1719[num9][num6][num7][num27][num24];
							num3 = 13;
							continue;
						}
						case 114:
						{
							int num6;
							int num24;
							int num27;
							if (this.\u1719[num9][num6][num7][num27][num24] != null)
							{
								num3 = 113;
								continue;
							}
							goto IL_0E36;
						}
						case 115:
							goto IL_0B7C;
						case 116:
						{
							int num27 = 0;
							num3 = 89;
							continue;
						}
						case 117:
							if (this.\u1719[num31] != null)
							{
								num3 = 81;
								continue;
							}
							goto IL_1561;
						case 118:
						{
							int num11;
							if (num25 >= num11)
							{
								num3 = 21;
								continue;
							}
							num3 = 78;
							continue;
						}
						case 119:
						{
							int num33;
							array3[num33][0] = (int)this.decSpec.pos.getTileDef(A_0);
							array3[num33][1] = num2;
							array3[num33][2] = 0;
							array3[num33][3] = this.decSpec.dls.getMaxInTile(A_0) + 1;
							array3[num33][4] = 0;
							array3[num33][5] = this.nc;
							num3 = 83;
							continue;
						}
						case 120:
							goto IL_02EF;
						case 121:
							goto IL_0C7F;
						case 122:
						{
							int num23;
							if (num23 < 0)
							{
								num3 = 66;
								continue;
							}
							int[] array4;
							array4[num23] = (int)this.ᜏ[num23];
							num23--;
							num3 = 64;
							continue;
						}
						case 123:
							goto IL_0A47;
						case 124:
						{
							int num6;
							if (this.\u1719[num5][num6] != null)
							{
								num3 = 125;
								continue;
							}
							goto IL_13E1;
						}
						case 125:
							num3 = 1;
							continue;
						case 126:
							goto IL_041B;
						case 127:
							goto IL_14A4;
						case 128:
							goto IL_108C;
						case 129:
						{
							int num6;
							if (num6 != 0)
							{
								num3 = 85;
								continue;
							}
							goto IL_1037;
						}
						case 130:
						{
							int num11;
							if (num31 >= num11)
							{
								num3 = 20;
								continue;
							}
							num3 = 117;
							continue;
						}
						case 131:
						{
							int num6;
							if (this.\u1719[num8][num6] != null)
							{
								num3 = 16;
								continue;
							}
							goto IL_0ECC;
						}
						case 132:
						{
							if (true)
							{
							}
							int num6;
							if (this.\u1719[num8][num6][num7] != null)
							{
								num3 = 45;
								continue;
							}
							goto IL_0ECC;
						}
						case 133:
							goto IL_0B04;
						case 134:
							if (this.ᜐ)
							{
								num3 = 22;
								continue;
							}
							num3 = 76;
							continue;
						case 135:
						{
							int[] array4;
							this.ᜄ[A_0] -= array4[cblkInfo.pktIdx[num29]];
							this.anbytes += array4[cblkInfo.pktIdx[num29]];
							array4[cblkInfo.pktIdx[num29]] = 0;
							num3 = 142;
							continue;
						}
						case 136:
							num3 = 71;
							continue;
						case 137:
							if ((bool)this.decSpec.pphs.getTileDef(A_0))
							{
								num3 = 87;
								continue;
							}
							this.\u1719 = this.pktDec.restart(this.nc, this.mdl, num2, this.\u1719, false, null);
							num3 = 41;
							continue;
						case 138:
							goto IL_039A;
						case 139:
							goto IL_041B;
						case 140:
							goto IL_0361;
						case 141:
							goto IL_1424;
						case 142:
							goto IL_108C;
						case 143:
							goto IL_1561;
						}
						break;
						IL_02EF:
						num3 = 80;
						continue;
						IL_0361:
						num3 = 105;
						continue;
						IL_039A:
						num7++;
						num3 = 29;
						continue;
						IL_041B:
						num3 = 118;
						continue;
						IL_0817:
						this.\u1715 = 0;
						flag = false;
						num22 = this.ᜄ[A_0];
						array2 = new int[this.nc][];
						num34 = 0;
						num3 = 95;
						continue;
						try
						{
							IL_0BA2:
							num3 = 4;
							for (;;)
							{
								switch (num3)
								{
								case 0:
									goto IL_0BF5;
								case 1:
									num3 = 6;
									continue;
								case 2:
									if (this.ᜃ[A_0] == null)
									{
										num3 = 5;
										continue;
									}
									this.ᜂ.seek(this.ᜃ[A_0][0]);
									num3 = 3;
									continue;
								case 3:
									goto IL_0C50;
								case 5:
									goto IL_0BE7;
								case 6:
									if (this.ᜃ != null)
									{
										num3 = 0;
										continue;
									}
									goto IL_0BE7;
								case 7:
									goto IL_0BF0;
								}
								if (this.ᜐ)
								{
									num3 = 1;
									continue;
								}
								goto IL_0BF5;
								IL_0BE7:
								num3 = 7;
								continue;
								IL_0BF5:
								num3 = 2;
							}
							IL_0BF0:
							return;
							IL_0C50:
							goto IL_0817;
						}
						catch (EndOfStreamException)
						{
							FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("㵽\uef7f\ue681\ue183\uf585ﲇ\uf889\ue98b\uef8dﶏ늑\ue093\ue495\ued97\uf499ﾛﾝ풟잡삣蚥솧쒩貫\udaad\ud9af\udeb1톳隵", num) + A_0);
							return;
						}
						goto IL_0C7F;
						IL_0A47:
						num3 = 122;
						continue;
						IL_0B04:
						num3 = 130;
						continue;
						IL_0B7C:
						num3 = 44;
						continue;
						IL_0C7F:
						array = (int[][])this.decSpec.pcs.getTileDef(A_0);
						num3 = 2;
						continue;
						IL_0CB9:
						num3 = 110;
						continue;
						IL_0D1A:
						num3 = 47;
						continue;
						IL_0D3F:
						num3 = 111;
						continue;
						IL_0DC5:
						cblkInfo.len[num29] = (cblkInfo.off[num29] = (cblkInfo.ntp[num29] = 0));
						flag2 = true;
						num3 = 109;
						continue;
						IL_0E36:
						num9++;
						num3 = 115;
						continue;
						IL_0E4D:
						num3 = 97;
						continue;
						IL_0ECC:
						num8++;
						num3 = 120;
						continue;
						IL_0FDC:
						num3 = 129;
						continue;
						IL_1011:
						num3 = 91;
						continue;
						IL_1037:
						num10 = 0;
						num8 = 0;
						num3 = 60;
						continue;
						IL_104E:
						num25++;
						num3 = 126;
						continue;
						IL_108C:
						num3 = 88;
						continue;
						IL_1319:
						num18 = num4;
						array3 = new int[num18][];
						num26 = 0;
						num3 = 35;
						continue;
						IL_1336:
						num3 = 6;
						continue;
						IL_13E1:
						num5++;
						num3 = 33;
						continue;
						IL_1424:
						num3 = 112;
						continue;
						IL_1449:
						num3 = 53;
						continue;
						IL_14A4:
						num29++;
						num3 = 141;
						continue;
						IL_1561:
						num31++;
						num3 = 94;
					}
				}
				IL_09ED:
				this.ᜄ[A_0] = 0;
				return;
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0005C958 File Offset: 0x0005B958
		public override void setTile(int x, int y)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				int num2 = 15;
				for (;;)
				{
					int num5;
					int num6;
					int num7;
					int num8;
					int num9;
					int num10;
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 >= this.nc)
						{
							num2 = 5;
							continue;
						}
						int num4;
						this.derived[num3] = this.decSpec.qts.isDerived(num4, num3);
						this.params_Renamed[num3] = (StdDequantizerParams)this.decSpec.qsss.getTileCompVal(num4, num3);
						this.gb[num3] = (int)this.decSpec.gbs.getTileCompVal(num4, num3);
						this.mdl[num3] = (int)this.decSpec.dls.getTileCompVal(num4, num3);
						this.subbTrees[num3] = new SubbandSyn(base.getTileCompWidth(num4, num3, this.mdl[num3]), base.getTileCompHeight(num4, num3, this.mdl[num3]), base.getResULX(num3, this.mdl[num3]), base.getResULY(num3, this.mdl[num3]), this.mdl[num3], this.decSpec.wfs.getHFilters(num4, num3), this.decSpec.wfs.getVFilters(num4, num3));
						this.initSubbandsFields(num3, this.subbTrees[num3]);
						num3++;
						num2 = 32;
						continue;
					}
					case 1:
						goto IL_01E5;
					case 2:
						num5 = this.py + y * this.ntH;
						goto IL_045D;
					case 3:
						num2 = 2;
						continue;
					case 4:
						num5 = this.ay;
						goto IL_045D;
					case 5:
						try
						{
							int num4;
							this.ᜀ(num4);
							return;
						}
						catch (IOException ex)
						{
							spr\u238D.ᜀ(ex, Console.Error);
							throw new ApplicationException(string.Concat(new object[]
							{
								PdfNamedAction.b("㝽콿ꊁ솃\uf485慎\ue589ﺋ꺍\ue78f晴\uf193\uf895뢗\ue899鍊ﾝ쒟쮡쪣솥袧\udea9얫슭햯銱", num),
								x,
								PdfNamedAction.b("幽\uf87fꊁ", num),
								y
							}));
						}
						goto IL_045D;
					case 6:
						goto IL_0153;
					case 7:
						goto IL_0269;
					case 8:
						goto IL_05FF;
					case 9:
						this.anbytes += 2;
						num2 = 26;
						continue;
					case 10:
						this.anbytes = this.ᜍ;
						num2 = 17;
						continue;
					case 11:
					{
						int num4;
						if (num4 == 0)
						{
							num2 = 10;
							continue;
						}
						goto IL_0479;
					}
					case 12:
						goto IL_01E5;
					case 13:
						if (y != 0)
						{
							num2 = 3;
							continue;
						}
						num2 = 4;
						continue;
					case 14:
						if (x != 0)
						{
							num2 = 24;
							continue;
						}
						num2 = 23;
						continue;
					case 16:
						if (x < this.ntX)
						{
							num2 = 18;
							continue;
						}
						goto IL_0263;
					case 17:
						if (!this.ᜐ)
						{
							num2 = 9;
							continue;
						}
						goto IL_0123;
					case 18:
						num2 = 30;
						continue;
					case 19:
						num2 = 21;
						continue;
					case 20:
					{
						this.subbTrees = new SubbandSyn[this.nc];
						this.mdl = new int[this.nc];
						this.derived = new bool[this.nc];
						this.params_Renamed = new StdDequantizerParams[this.nc];
						this.gb = new int[this.nc];
						int num3 = 0;
						num2 = 7;
						continue;
					}
					case 21:
						if (y >= 0)
						{
							goto IL_018A;
						}
						goto IL_0263;
					case 22:
						goto IL_0479;
					case 23:
						num6 = this.ax;
						goto IL_01C1;
					case 24:
						num2 = 27;
						continue;
					case 25:
						num2 = 16;
						continue;
					case 26:
						goto IL_0123;
					case 27:
						num6 = this.px + x * this.ntW;
						goto IL_01C1;
					case 28:
						if (num7 >= this.nt)
						{
							num2 = 22;
							continue;
						}
						this.ᜄ[num7] = this.ᜆ[num7];
						num7++;
						num2 = 1;
						continue;
					case 29:
						if (num8 < 0)
						{
							num2 = 20;
							continue;
						}
						this.culx[num8] = (num9 + this.hd.getCompSubsX(num8) - 1) / this.hd.getCompSubsX(num8);
						this.culy[num8] = (num10 + this.hd.getCompSubsY(num8) - 1) / this.hd.getCompSubsY(num8);
						this.offX[num8] = (this.px + x * this.ntW + this.hd.getCompSubsX(num8) - 1) / this.hd.getCompSubsX(num8);
						this.offY[num8] = (this.py + y * this.ntH + this.hd.getCompSubsY(num8) - 1) / this.hd.getCompSubsY(num8);
						num8--;
						num2 = 31;
						continue;
					case 30:
					{
						if (y >= this.ntY)
						{
							num2 = 8;
							continue;
						}
						int num4 = y * this.ntX + x;
						num2 = 11;
						continue;
					}
					case 31:
						goto IL_0153;
					case 32:
						goto IL_0269;
					}
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_018A:
						num2 = 25;
						continue;
					default:
						if (false)
						{
						}
						if (x >= 0)
						{
							num2 = 19;
							continue;
						}
						goto IL_0263;
					}
					IL_0123:
					num7 = 0;
					num2 = 12;
					continue;
					IL_0153:
					num2 = 29;
					continue;
					IL_01C1:
					num9 = num6;
					num2 = 13;
					continue;
					IL_01E5:
					num2 = 28;
					continue;
					IL_0269:
					num2 = 0;
					continue;
					IL_045D:
					num10 = num5;
					num8 = this.nc - 1;
					num2 = 6;
					continue;
					IL_0479:
					this.ctX = x;
					this.ctY = y;
					num2 = 14;
				}
				IL_0263:
				throw new ArgumentException();
				IL_05FF:
				goto IL_0263;
			}
			}
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0005CFA8 File Offset: 0x0005BFA8
		public override void nextTile()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					if (this.ctX < this.ntX - 1)
					{
						num = 3;
						continue;
					}
					goto IL_00D2;
				case 2:
					if (this.ctY != this.ntY - 1)
					{
						goto IL_004C;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num = 4;
						continue;
					}
					break;
				case 3:
					goto IL_0074;
				case 4:
					goto IL_00BB;
				case 5:
					num = 2;
					continue;
				}
				IL_0028:
				if (this.ctX == this.ntX - 1)
				{
					num = 5;
					continue;
				}
				goto IL_004C;
				goto IL_0028;
				IL_004C:
				if (true)
				{
				}
				num = 1;
			}
			IL_0074:
			this.setTile(this.ctX + 1, this.ctY);
			return;
			IL_00BB:
			throw new NoNextElementException();
			IL_00D2:
			this.setTile(0, this.ctY + 1);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0005D098 File Offset: 0x0005C098
		public override DecLyrdCBlk getCodeBlock(int c, int m, int n, SubbandSyn sb, int fl, int nl, DecLyrdCBlk ccb)
		{
			int num = 6;
			switch (0)
			{
			default:
				for (;;)
				{
					int tileIdx = this.TileIdx;
					int resLvl = sb.resLvl;
					int sbandIdx = sb.sbandIdx;
					int num2 = (int)this.decSpec.nls.getTileDef(tileIdx);
					int num3 = (int)this.decSpec.ecopts.getTileCompVal(tileIdx, c);
					int num4 = 35;
					for (;;)
					{
						CBlkInfo cblkInfo;
						int num6;
						int num7;
						int num8;
						int num9;
						int num10;
						int num11;
						int resLvl2;
						int num12;
						int num13;
						switch (num4)
						{
						case 0:
							goto IL_0423;
						case 1:
							goto IL_0750;
						case 2:
							num4 = 10;
							continue;
						case 3:
						{
							int num5;
							if (num5 == 2)
							{
								num4 = 19;
								continue;
							}
							goto IL_06EA;
						}
						case 4:
							try
							{
								this.ᜂ.seek(cblkInfo.off[num6]);
								this.ᜂ.readFully(ccb.data, num7 + 1, cblkInfo.len[num6]);
								num7 += cblkInfo.len[num6];
								goto IL_0D66;
							}
							catch (IOException ex)
							{
								JJ2KExceptionHandler.handleException(ex);
								goto IL_0D66;
							}
							goto IL_0CFE;
							IL_0D66:
							num4 = 21;
							continue;
						case 5:
							goto IL_0701;
						case 6:
							num4 = 49;
							continue;
						case 7:
							if (num8 == 1)
							{
								num4 = 6;
								continue;
							}
							goto IL_0779;
						case 8:
							goto IL_03E0;
						case 9:
							num4 = 59;
							continue;
						case 10:
							goto IL_03E0;
						case 11:
							if ((num3 & StdEntropyCoderOptions.OPT_TERM_PASS) != 0)
							{
								num4 = 60;
								continue;
							}
							num9 = 0;
							num4 = 38;
							continue;
						case 12:
							num4 = 98;
							continue;
						case 13:
							if (ccb.nTrunc <= StdEntropyCoderOptions.FIRST_BYPASS_PASS_IDX)
							{
								num4 = 43;
								continue;
							}
							num8 = 1;
							num10 = ccb.ftpIdx;
							num4 = 93;
							continue;
						case 14:
							if ((num3 & (StdEntropyCoderOptions.OPT_BYPASS | StdEntropyCoderOptions.OPT_TERM_PASS)) == StdEntropyCoderOptions.OPT_BYPASS)
							{
								num4 = 109;
								continue;
							}
							goto IL_0EFF;
						case 15:
							goto IL_0EFF;
						case 16:
							num4 = 54;
							continue;
						case 17:
							goto IL_031C;
						case 18:
							if (num11 < num8)
							{
								num4 = 51;
								continue;
							}
							goto IL_03B2;
						case 19:
							goto IL_06AB;
						case 20:
							if (true)
							{
							}
							ccb.tsLengths[num11++] = cblkInfo.segLen[num6][num9];
							num4 = 57;
							continue;
						case 21:
							if (num8 != 1)
							{
								num4 = 41;
								continue;
							}
							goto IL_03B2;
						case 22:
							goto IL_03B2;
						case 23:
							if (cblkInfo.segLen[num6] != null)
							{
								num4 = 16;
								continue;
							}
							goto IL_0B41;
						case 24:
							if (num6 >= num2)
							{
								num4 = 37;
								continue;
							}
							num4 = 44;
							continue;
						case 25:
							if (ccb == null)
							{
								num4 = 80;
								continue;
							}
							goto IL_07D8;
						case 26:
							if (resLvl > this.targetRes + resLvl2 - this.decSpec.dls.Min)
							{
								num4 = 32;
								continue;
							}
							try
							{
								for (;;)
								{
									cblkInfo = this.\u1719[c][resLvl][sbandIdx][m][n];
									num4 = 1;
									for (;;)
									{
										switch (num4)
										{
										case 0:
											if (fl <= num2)
											{
												num4 = 6;
												continue;
											}
											goto IL_08F1;
										case 1:
											if (fl >= 1)
											{
												num4 = 3;
												continue;
											}
											goto IL_08F1;
										case 2:
											goto IL_08D2;
										case 3:
											num4 = 0;
											continue;
										case 4:
											if (fl + nl - 1 > num2)
											{
												num4 = 2;
												continue;
											}
											num4 = 5;
											continue;
										case 5:
											goto IL_0903;
										case 6:
											num4 = 4;
											continue;
										}
										break;
									}
								}
								IL_08D2:
								IL_08F1:
								throw new ArgumentException();
								IL_0903:
								goto IL_072C;
							}
							catch (IndexOutOfRangeException)
							{
								throw new ArgumentException(string.Concat(new object[]
								{
									PdfNamedAction.b("잃\ue985\uec87\uef89ꆋ\uec8dﲏ\ufd91\uf793ﶕ뢗늙\ue89b꒝", num),
									tileIdx,
									PdfNamedAction.b("ꢃꚅ\ueb87낉", num),
									c,
									PdfNamedAction.b("ꢃꚅ慎낉", num),
									resLvl,
									PdfNamedAction.b("ꢃꚅﮇ낉", num),
									sbandIdx,
									PdfNamedAction.b("ꢃꚅ", num),
									m,
									PdfNamedAction.b("ﲃ", num),
									n,
									PdfNamedAction.b("궃ꚅ\ue687\ue589\uf88b꺍\uf68f\ufd91\ue193\uf895ﲗ몙\uf59b\uf09d肟송쮣슥춧\ud9a9\ud8ab\udcad햯펱\ud9b3", num)
								}));
							}
							catch (NullReferenceException)
							{
								throw new ArgumentException(string.Concat(new object[]
								{
									PdfNamedAction.b("잃\ue985\uec87\uef89ꆋ\uec8dﲏ\ufd91\uf793ﶕ뢗늙\ue89b꒝", num),
									tileIdx,
									PdfNamedAction.b("ꢃꚅ\ueb87낉", num),
									c,
									PdfNamedAction.b("ꢃꚅ慎낉", num),
									resLvl,
									PdfNamedAction.b("ꢃꚅﮇ낉", num),
									sbandIdx,
									PdfNamedAction.b("ꢃꚅ", num),
									m,
									PdfNamedAction.b("ﲃ", num),
									n,
									PdfNamedAction.b("궃ꚅ\ue687\ue589\uf88b꺍\uf68f\ufd91\ue193\uf895ﲗ몙\uf59b\uf09d肟삡춣튥袧\ud9a9\ud8ab\udcad햯펱\ud9b3", num)
								}));
							}
							goto IL_0AB2;
							IL_072C:
							num4 = 25;
							continue;
						case 27:
							goto IL_0FC9;
						case 28:
							num4 = 113;
							continue;
						case 29:
							if (num12 < num2 - 1)
							{
								num4 = 107;
								continue;
							}
							return ccb;
						case 30:
							goto IL_081E;
						case 31:
							if (num10 >= num13)
							{
								num4 = 63;
								continue;
							}
							num4 = 53;
							continue;
						case 32:
							goto IL_0F75;
						case 33:
							if (num6 >= fl + nl - 1)
							{
								num4 = 90;
								continue;
							}
							ccb.nl++;
							ccb.dl += cblkInfo.len[num6];
							ccb.nTrunc += cblkInfo.ntp[num6];
							num6++;
							num4 = 27;
							continue;
						case 34:
							if (ccb.tsLengths != null)
							{
								num4 = 81;
								continue;
							}
							goto IL_0DD5;
						case 35:
							if (nl < 0)
							{
								num4 = 77;
								continue;
							}
							goto IL_0750;
						case 36:
							goto IL_0387;
						case 37:
							return ccb;
						case 38:
							goto IL_1033;
						case 39:
							if (ccb.tsLengths.Length < num8)
							{
								num4 = 89;
								continue;
							}
							goto IL_0E33;
						case 40:
							if (num6 < cblkInfo.len.Length)
							{
								num4 = 9;
								continue;
							}
							goto IL_057A;
						case 41:
							num4 = 11;
							continue;
						case 42:
							ccb.tsLengths[num11] += cblkInfo.segLen[num6][num9];
							cblkInfo.len[num6] -= cblkInfo.segLen[num6][num9];
							num4 = 22;
							continue;
						case 43:
							num8 = 1;
							num4 = 110;
							continue;
						case 44:
							if (cblkInfo.len[num6] != 0)
							{
								num4 = 74;
								continue;
							}
							goto IL_03C9;
						case 45:
							if (ccb.data != null)
							{
								num4 = 28;
								continue;
							}
							goto IL_0DB1;
						case 46:
							if (this.\u171A != -1)
							{
								num4 = 52;
								continue;
							}
							goto IL_0F2E;
						case 47:
							goto IL_04DD;
						case 48:
							if (num10 >= StdEntropyCoderOptions.FIRST_BYPASS_PASS_IDX - 1)
							{
								num4 = 84;
								continue;
							}
							goto IL_06EA;
						case 49:
							if (ccb.tsLengths != null)
							{
								num4 = 108;
								continue;
							}
							goto IL_0779;
						case 50:
							num4 = 13;
							continue;
						case 51:
							ccb.tsLengths[num11] += cblkInfo.len[num6];
							cblkInfo.len[num6] = 0;
							num4 = 69;
							continue;
						case 52:
							num4 = 97;
							continue;
						case 53:
							if (cblkInfo.segLen[num6] != null)
							{
								num4 = 20;
								continue;
							}
							ccb.tsLengths[num11++] = cblkInfo.len[num6];
							num4 = 65;
							continue;
						case 54:
							if (num9 < cblkInfo.segLen[num6].Length)
							{
								num4 = 42;
								continue;
							}
							goto IL_0B41;
						case 55:
							goto IL_03E0;
						case 56:
							goto IL_03C9;
						case 57:
							goto IL_10B6;
						case 58:
							num4 = 7;
							continue;
						case 59:
							if (cblkInfo.len[num6] != 0)
							{
								num4 = 101;
								continue;
							}
							goto IL_0AB2;
						case 60:
							num9 = 0;
							num4 = 92;
							continue;
						case 61:
							nl = this.\u171A - fl;
							num4 = 91;
							continue;
						case 62:
						{
							int num5;
							if (num5 != 0)
							{
								num4 = 12;
								continue;
							}
							goto IL_04DD;
						}
						case 63:
							num4 = 79;
							continue;
						case 64:
							if (num8 > 1)
							{
								num4 = 88;
								continue;
							}
							goto IL_0E33;
						case 65:
							goto IL_10B6;
						case 66:
							if (num8 > 1)
							{
								num4 = 86;
								continue;
							}
							goto IL_0EFF;
						case 67:
							goto IL_1125;
						case 68:
							goto IL_0CFE;
						case 69:
							goto IL_03B2;
						case 70:
							goto IL_0505;
						case 71:
							goto IL_06EA;
						case 72:
							num8 = ccb.nTrunc - ccb.ftpIdx;
							num4 = 55;
							continue;
						case 73:
							goto IL_0423;
						case 74:
							ccb.prog = true;
							num4 = 56;
							continue;
						case 75:
							num4 = 3;
							continue;
						case 76:
							if (num10 >= StdEntropyCoderOptions.FIRST_BYPASS_PASS_IDX - 1)
							{
								num4 = 95;
								continue;
							}
							goto IL_04DD;
						case 77:
							nl = num2 - fl + 1;
							num4 = 1;
							continue;
						case 78:
						{
							int num5;
							if (num5 != 1)
							{
								num4 = 75;
								continue;
							}
							goto IL_06AB;
						}
						case 79:
							goto IL_03B2;
						case 80:
							ccb = new DecLyrdCBlk();
							num4 = 112;
							continue;
						case 81:
							num4 = 39;
							continue;
						case 82:
							if (cblkInfo.len[num6] != 0)
							{
								num4 = 4;
								continue;
							}
							goto IL_03B2;
						case 83:
							if ((num3 & StdEntropyCoderOptions.OPT_BYPASS) != 0)
							{
								num4 = 50;
								continue;
							}
							num8 = 1;
							num4 = 8;
							continue;
						case 84:
						{
							int num5 = (num10 + StdEntropyCoderOptions.NUM_EMPTY_PASSES_IN_MS_BP) % StdEntropyCoderOptions.NUM_PASSES;
							num4 = 78;
							continue;
						}
						case 85:
							goto IL_0779;
						case 86:
							num4 = 14;
							continue;
						case 87:
							goto IL_1125;
						case 88:
							num4 = 34;
							continue;
						case 89:
							goto IL_0DD5;
						case 90:
							num4 = 103;
							continue;
						case 91:
							goto IL_0F2E;
						case 92:
							goto IL_031C;
						case 93:
							goto IL_0505;
						case 94:
							num4 = 23;
							continue;
						case 95:
						{
							int num5 = (num10 + StdEntropyCoderOptions.NUM_EMPTY_PASSES_IN_MS_BP) % StdEntropyCoderOptions.NUM_PASSES;
							num4 = 62;
							continue;
						}
						case 96:
							if (num10 >= ccb.nTrunc)
							{
								num4 = 2;
								continue;
							}
							num4 = 48;
							continue;
						case 97:
							if (fl + nl > this.\u171A)
							{
								num4 = 61;
								continue;
							}
							goto IL_0F2E;
						case 98:
							if (cblkInfo.segLen[num6] != null)
							{
								num4 = 68;
								continue;
							}
							ccb.tsLengths[num11++] += cblkInfo.len[num6];
							cblkInfo.len[num6] = 0;
							num4 = 47;
							continue;
						case 99:
							goto IL_1033;
						case 100:
							goto IL_04DD;
						case 101:
							goto IL_057A;
						case 102:
							goto IL_0DB1;
						case 103:
							if ((num3 & StdEntropyCoderOptions.OPT_TERM_PASS) != 0)
							{
								num4 = 72;
								continue;
							}
							num4 = 83;
							continue;
						case 104:
							if (num6 >= fl + nl - 1)
							{
								num4 = 58;
								continue;
							}
							num13 += cblkInfo.ntp[num6];
							num4 = 82;
							continue;
						case 105:
							goto IL_0EFF;
						case 106:
							goto IL_0E58;
						case 107:
							num6 = num12 + 1;
							num4 = 87;
							continue;
						case 108:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0FC9;
							default:
								if (false)
								{
								}
								ccb.tsLengths[0] = ccb.dl;
								num4 = 85;
								continue;
							}
							break;
						case 109:
							ArrayUtil.intArraySet(ccb.tsLengths, 0);
							num4 = 15;
							continue;
						case 110:
							goto IL_03E0;
						case 111:
							if (cblkInfo == null)
							{
								num4 = 30;
								continue;
							}
							ccb.skipMSBP = cblkInfo.msbSkipped;
							ccb.ulx = cblkInfo.ulx;
							ccb.uly = cblkInfo.uly;
							ccb.w = cblkInfo.w;
							ccb.h = cblkInfo.h;
							ccb.ftpIdx = 0;
							num6 = 0;
							num4 = 0;
							continue;
						case 112:
							goto IL_07D8;
						case 113:
							if (ccb.data.Length < ccb.dl)
							{
								num4 = 102;
								continue;
							}
							goto IL_0E58;
						case 114:
							goto IL_0701;
						case 115:
							if (num10 >= num13)
							{
								num4 = 94;
								continue;
							}
							num4 = 76;
							continue;
						}
						break;
						IL_031C:
						num4 = 31;
						continue;
						IL_0387:
						num4 = 33;
						continue;
						IL_0FC9:
						goto IL_0387;
						IL_03B2:
						num6++;
						num4 = 5;
						continue;
						IL_03C9:
						num6++;
						num4 = 67;
						continue;
						IL_03E0:
						num4 = 45;
						continue;
						IL_0423:
						num4 = 40;
						continue;
						IL_04DD:
						num10++;
						num4 = 99;
						continue;
						IL_0505:
						num4 = 96;
						continue;
						IL_057A:
						num6 = fl - 1;
						num4 = 36;
						continue;
						IL_06AB:
						num8++;
						num4 = 71;
						continue;
						IL_06EA:
						num10++;
						num4 = 70;
						continue;
						IL_0701:
						num4 = 104;
						continue;
						IL_0750:
						num4 = 46;
						continue;
						IL_0779:
						num12 = fl + nl - 1;
						num4 = 29;
						continue;
						IL_07D8:
						ccb.m = m;
						ccb.n = n;
						ccb.nl = 0;
						ccb.dl = 0;
						ccb.nTrunc = 0;
						num4 = 111;
						continue;
						IL_0AB2:
						ccb.ftpIdx += cblkInfo.ntp[num6];
						num6++;
						num4 = 73;
						continue;
						IL_0B41:
						num4 = 18;
						continue;
						IL_0CFE:
						ccb.tsLengths[num11++] += cblkInfo.segLen[num6][num9++];
						cblkInfo.len[num6] -= cblkInfo.segLen[num6][num9 - 1];
						num4 = 100;
						continue;
						IL_0DB1:
						ccb.data = new byte[ccb.dl];
						num4 = 106;
						continue;
						IL_0DD5:
						ccb.tsLengths = new int[num8];
						num4 = 105;
						continue;
						IL_0E33:
						num4 = 66;
						continue;
						IL_0E58:
						num4 = 64;
						continue;
						IL_0EFF:
						num7 = -1;
						num10 = ccb.ftpIdx;
						num13 = ccb.ftpIdx;
						num11 = 0;
						num6 = fl - 1;
						num4 = 114;
						continue;
						IL_0F2E:
						resLvl2 = base.getSynSubbandTree(tileIdx, c).resLvl;
						num4 = 26;
						continue;
						IL_1033:
						num4 = 115;
						continue;
						IL_10B6:
						num9++;
						num10++;
						num4 = 17;
						continue;
						IL_1125:
						num4 = 24;
					}
				}
				IL_081E:
				ccb.skipMSBP = 0;
				ccb.prog = false;
				ccb.w = (ccb.h = (ccb.ulx = (ccb.uly = 0)));
				return ccb;
				IL_0F75:
				throw new ApplicationException(PdfNamedAction.b("캃첅몇몉벋뺍낏\uf791\ue693\ue495\uf797\ue899ꚛ뺝튟잡햣펥춧\ud9a9\ud8ab잭\udeaf햱钳ힵ颷\ud9b9펻\udabdꖿ\uefc1ꛃ\uaac5Ꟈ꧉Ɤ\ueecd듏믑ꟓ럕듗뛙돛\ua9dd藟蛡쓣蓥釧쫩飫蛭闯틱폳\udbf5諷鿹迻\ud9fd\u20ff洁球爅愇攉戋\u200d", num));
			}
		}

		// Token: 0x040001B2 RID: 434
		private bool ᜀ;

		// Token: 0x040001B3 RID: 435
		public PktDecoder pktDec;

		// Token: 0x040001B4 RID: 436
		private ParameterList ᜁ;

		// Token: 0x040001B5 RID: 437
		private RandomAccessIO ᜂ;

		// Token: 0x040001B6 RID: 438
		private int[][] ᜃ;

		// Token: 0x040001B7 RID: 439
		private int[] ᜄ;

		// Token: 0x040001B8 RID: 440
		private bool ᜅ;

		// Token: 0x040001B9 RID: 441
		private int[] ᜆ;

		// Token: 0x040001BA RID: 442
		private int[][] ᜇ;

		// Token: 0x040001BB RID: 443
		private int[] ᜈ;

		// Token: 0x040001BC RID: 444
		private int[] ᜉ;

		// Token: 0x040001BD RID: 445
		private int ᜊ;

		// Token: 0x040001BE RID: 446
		private double ᜋ;

		// Token: 0x040001BF RID: 447
		private int ᜌ;

		// Token: 0x040001C0 RID: 448
		private int ᜍ;

		// Token: 0x040001C1 RID: 449
		private long[] \u2460\u008B\u0092\u0089;

		// Token: 0x040001C2 RID: 450
		private int[][] ᜎ;

		// Token: 0x040001C3 RID: 451
		private ArrayList ᜏ;

		// Token: 0x040001C4 RID: 452
		private bool ᜐ;

		// Token: 0x040001C5 RID: 453
		private int ᜑ;

		// Token: 0x040001C6 RID: 454
		private float \u2460\u0091\u0085\u009D;

		// Token: 0x040001C7 RID: 455
		private int[] \u1712;

		// Token: 0x040001C8 RID: 456
		private bool \u2609\u00B0\u0080\u00A2;

		// Token: 0x040001C9 RID: 457
		private int \u1713;

		// Token: 0x040001CA RID: 458
		private int[] \u1714;

		// Token: 0x040001CB RID: 459
		private int \u1715;

		// Token: 0x040001CC RID: 460
		private int[][] \u1716;

		// Token: 0x040001CD RID: 461
		private long[] \u2593\u008C\u0085\u00A3;

		// Token: 0x040001CE RID: 462
		private bool \u1717;

		// Token: 0x040001CF RID: 463
		private long \u2460\u009B\u0094\u008A;

		// Token: 0x040001D0 RID: 464
		private HeaderInfo \u1718;

		// Token: 0x040001D1 RID: 465
		private CBlkInfo[][][][][] \u1719;

		// Token: 0x040001D2 RID: 466
		private int \u171A;

		// Token: 0x040001D3 RID: 467
		private bool \u171B;
	}
}
