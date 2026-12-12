using System;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Tiff.Enums;
using Spire.Pdf.General.Render.Decode.Tiff.Internal;

// Token: 0x02000C37 RID: 3127
internal class spr\u2261 : spr\u1C31
{
	// Token: 0x060060CE RID: 24782 RVA: 0x004CFD58 File Offset: 0x004CED58
	public override bool ᜀ(sprὋ A_0, TiffTag A_1, sprᨌ[] A_2)
	{
		sprΩ sprΩ;
		for (;;)
		{
			sprΩ = A_0.ᜨ as sprΩ;
			int num = 1;
			for (;;)
			{
				sprᜃ sprᜃ;
				switch (num)
				{
				case 0:
					if (A_1 != TiffTag.FAXMODE)
					{
						num = 13;
						continue;
					}
					goto IL_028C;
				case 1:
					if (A_1 <= TiffTag.CONSECUTIVEBADFAXLINES)
					{
						num = 15;
						continue;
					}
					num = 20;
					continue;
				case 2:
					goto IL_01D5;
				case 3:
					num = 0;
					continue;
				case 4:
					if (A_0.ᜣ.ᜊ == Compression.CCITTFAX3)
					{
						num = 16;
						continue;
					}
					goto IL_01D5;
				case 5:
					if (A_0.ᜣ.ᜊ == Compression.CCITTFAX4)
					{
						num = 25;
						continue;
					}
					goto IL_01D5;
				case 6:
					goto IL_01D5;
				case 7:
					goto IL_01D5;
				case 8:
					goto IL_01D5;
				case 9:
					switch (A_1)
					{
					case TiffTag.BADFAXLINES:
						sprΩ.ᜩ = A_2[0].ᜋ();
						num = 24;
						continue;
					case TiffTag.CLEANFAXDATA:
						sprΩ.ᜨ = (CleanFaxData)A_2[0].ᜂ();
						num = 29;
						continue;
					case TiffTag.CONSECUTIVEBADFAXLINES:
						sprΩ.ᜪ = A_2[0].ᜋ();
						num = 2;
						continue;
					default:
						num = 17;
						continue;
					}
					break;
				case 10:
					goto IL_01D5;
				case 11:
					goto IL_018E;
				case 12:
					num = 9;
					continue;
				case 13:
					num = 26;
					continue;
				case 14:
					goto IL_01D5;
				case 15:
					num = 27;
					continue;
				case 16:
					sprΩ.ᜧ = (Group3Opt)A_2[0].ᜄ();
					num = 8;
					continue;
				case 17:
					num = 18;
					continue;
				case 18:
					goto IL_0136;
				case 19:
					if (sprᜃ != null)
					{
						num = 21;
						continue;
					}
					return false;
				case 20:
					switch (A_1)
					{
					case TiffTag.FAXRECVPARAMS:
						sprΩ.ᜫ = A_2[0].ᜋ();
						num = 14;
						continue;
					case TiffTag.FAXSUBADDRESS:
						sprὋ.ᜀ(out sprΩ.ᜬ, A_2[0].ToString());
						num = 7;
						continue;
					case TiffTag.FAXRECVTIME:
						sprΩ.ᜭ = A_2[0].ᜋ();
						num = 28;
						continue;
					case TiffTag.FAXDCS:
						sprὋ.ᜀ(out sprΩ.ᜮ, A_2[0].ToString());
						num = 6;
						continue;
					}
					goto IL_027C;
				case 21:
					if (true)
					{
					}
					A_0.ᜐ((int)sprᜃ.ᜄ());
					num = 11;
					continue;
				case 22:
					goto IL_0250;
				case 23:
					num = 22;
					continue;
				case 24:
					goto IL_01D5;
				case 25:
					sprΩ.ᜧ = (Group3Opt)A_2[0].ᜄ();
					num = 10;
					continue;
				case 26:
					if (A_1 != TiffTag.FAXFILLFUNC)
					{
						num = 23;
						continue;
					}
					goto IL_01FD;
				case 27:
					switch (A_1)
					{
					case TiffTag.GROUP3OPTIONS:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_027C;
						default:
							if (false)
							{
							}
							num = 4;
							continue;
						}
						break;
					case TiffTag.GROUP4OPTIONS:
						num = 5;
						continue;
					default:
						num = 12;
						continue;
					}
					break;
				case 28:
					goto IL_01D5;
				case 29:
					goto IL_01D5;
				}
				break;
				IL_01D5:
				sprᜃ = A_0.ᜂ(A_1);
				num = 19;
				continue;
				IL_027C:
				num = 3;
			}
		}
		IL_0121:
		return base.ᜀ(A_0, A_1, A_2);
		IL_0136:
		goto IL_0121;
		IL_018E:
		A_0.ᜡ |= TiffFlags.DIRTYDIRECT;
		return true;
		IL_01FD:
		sprΩ.ᜯ = A_2[0].ᜍ() as sprὋ.ᜀ;
		return true;
		IL_0250:
		goto IL_0121;
		IL_028C:
		sprΩ.ᜦ = (FaxMode)A_2[0].ᜄ();
		return true;
	}

	// Token: 0x060060CF RID: 24783 RVA: 0x004D0170 File Offset: 0x004CF170
	public override sprᨌ[] ᜀ(sprὋ A_0, TiffTag A_1)
	{
		sprᨌ[] array;
		for (;;)
		{
			sprΩ sprΩ = A_0.ᜨ as sprΩ;
			array = new sprᨌ[1];
			int num = 23;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_01ED;
				case 1:
					goto IL_0147;
				case 2:
					num = 14;
					continue;
				case 3:
					num = 8;
					continue;
				case 4:
					goto IL_01CB;
				case 5:
					return array;
				case 6:
					switch (A_1)
					{
					case TiffTag.BADFAXLINES:
						array[0].ᜀ(sprΩ.ᜩ);
						num = 5;
						continue;
					case TiffTag.CLEANFAXDATA:
						array[0].ᜀ(sprΩ.ᜨ);
						num = 10;
						continue;
					case TiffTag.CONSECUTIVEBADFAXLINES:
						array[0].ᜀ(sprΩ.ᜪ);
						num = 7;
						continue;
					default:
						num = 3;
						continue;
					}
					break;
				case 7:
					goto IL_00C2;
				case 8:
					goto IL_028D;
				case 9:
					num = 16;
					continue;
				case 10:
					goto IL_01A9;
				case 11:
					num = 17;
					continue;
				case 12:
					goto IL_0235;
				case 13:
					goto IL_00E9;
				case 14:
					if (A_1 != TiffTag.FAXFILLFUNC)
					{
						num = 11;
						continue;
					}
					array[0].ᜀ(sprΩ.ᜯ);
					num = 0;
					continue;
				case 15:
					switch (A_1)
					{
					case TiffTag.FAXRECVPARAMS:
						array[0].ᜀ(sprΩ.ᜫ);
						num = 21;
						continue;
					case TiffTag.FAXSUBADDRESS:
						array[0].ᜀ(sprΩ.ᜬ);
						num = 12;
						continue;
					case TiffTag.FAXRECVTIME:
						array[0].ᜀ(sprΩ.ᜭ);
						num = 1;
						continue;
					case TiffTag.FAXDCS:
						array[0].ᜀ(sprΩ.ᜮ);
						num = 4;
						continue;
					default:
						num = 9;
						continue;
					}
					break;
				case 16:
					if (A_1 != TiffTag.FAXMODE)
					{
						num = 2;
						continue;
					}
					array[0].ᜀ(sprΩ.ᜦ);
					num = 18;
					continue;
				case 17:
					goto IL_024E;
				case 18:
					return array;
				case 19:
					num = 20;
					continue;
				case 20:
					switch (A_1)
					{
					case TiffTag.GROUP3OPTIONS:
					case TiffTag.GROUP4OPTIONS:
						array[0].ᜀ(sprΩ.ᜧ);
						num = 13;
						continue;
					default:
						num = 22;
						continue;
					}
					break;
				case 21:
					return array;
				case 22:
					if (true)
					{
					}
					num = 6;
					continue;
				case 23:
					if (A_1 <= TiffTag.CONSECUTIVEBADFAXLINES)
					{
						num = 19;
						continue;
					}
					num = 15;
					continue;
				}
				break;
			}
		}
		IL_00C2:
		IL_00E9:
		IL_0147:
		IL_01A9:
		IL_01CB:
		IL_01ED:
		IL_0235:
		return array;
		IL_023A:
		return base.ᜀ(A_0, A_1);
		IL_024E:
		goto IL_023A;
		IL_028D:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			goto IL_023A;
		}
		return array;
	}

	// Token: 0x060060D0 RID: 24784 RVA: 0x004D04D0 File Offset: 0x004CF4D0
	public override void ᜀ(sprὋ A_0, Stream A_1, TiffPrintFlags A_2)
	{
		int num = 18;
		for (;;)
		{
			IL_0009:
			switch (0)
			{
			default:
				for (;;)
				{
					sprΩ sprΩ = A_0.ᜨ as sprΩ;
					int num2 = 36;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (A_0.\u1712(72))
							{
								num2 = 31;
								continue;
							}
							return;
						case 1:
							sprὋ.ᜀ(A_1, PdfNamedAction.b("낏늑횓\uf795ﲗ몙\uda9bﾝ\ud89f芡\ue8a3쾥욧쾩\udfab钭邯즱蒳쮵늷", num), new object[] { sprΩ.ᜩ });
							num2 = 4;
							continue;
						case 2:
							sprὋ.ᜀ(A_1, PdfNamedAction.b("낏늑튓\uf795\ue097몙캛ﮝ쎟잡춣킥춧誩\uf8ab잭\uddafힱ躳隵쎷誹솻麽뎿ꟁꟃ뗅싇", num), new object[] { sprΩ.ᜭ });
							num2 = 41;
							continue;
						case 3:
							goto IL_0542;
						case 4:
							goto IL_0245;
						case 5:
							if ((sprΩ.ᜧ & Group3Opt.UNCOMPRESSED) != (Group3Opt)0)
							{
								num2 = 25;
								continue;
							}
							goto IL_0477;
						case 6:
							if (A_0.\u1712(66))
							{
								num2 = 1;
								continue;
							}
							goto IL_0245;
						case 7:
							return;
						case 8:
							goto IL_0477;
						case 9:
							goto IL_050A;
						case 10:
							goto IL_0151;
						case 11:
							if (A_0.\u1712(69))
							{
								num2 = 30;
								continue;
							}
							goto IL_04C4;
						case 12:
						{
							string text = PdfNamedAction.b("낏", num);
							num2 = 13;
							continue;
						}
						case 13:
							if (A_0.ᜣ.ᜊ == Compression.CCITTFAX4)
							{
								num2 = 14;
								continue;
							}
							sprὋ.ᜀ(A_1, PdfNamedAction.b("낏늑펓\ue495\uf797\uef99\uec9b뺝鎟芡\ueba3횥\udca7쎩쎫삭쎯袱", num), new object[0]);
							num2 = 35;
							continue;
						case 14:
							sprὋ.ᜀ(A_1, PdfNamedAction.b("낏늑펓\ue495\uf797\uef99\uec9b뺝钟芡\ueba3횥\udca7쎩쎫삭쎯袱", num), new object[0]);
							num2 = 20;
							continue;
						case 15:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (false)
								{
								}
								if (A_0.\u1712(70))
								{
									num2 = 18;
									continue;
								}
								goto IL_0302;
							}
							break;
						case 16:
							goto IL_02D8;
						case 17:
							goto IL_04C4;
						case 18:
							sprὋ.ᜀ(A_1, PdfNamedAction.b("낏늑튓\uf795\ue097몙쾛\ueb9d슟\ue3a1삣슥\udaa7쾩\udfab\uddad誯銱쾳蚵얷낹", num), new object[] { sprΩ.ᜬ });
							num2 = 32;
							continue;
						case 19:
							goto IL_019E;
						case 20:
							if ((sprΩ.ᜧ & Group3Opt.UNCOMPRESSED) != (Group3Opt)0)
							{
								num2 = 37;
								continue;
							}
							goto IL_0477;
						case 21:
							goto IL_0151;
						case 22:
							goto IL_0477;
						case 23:
							if (A_0.\u1712(71))
							{
								num2 = 2;
								continue;
							}
							goto IL_06DB;
						case 24:
							goto IL_0151;
						case 25:
						{
							string text;
							sprὋ.ᜀ(A_1, PdfNamedAction.b("\ueb8fꊑ\ue993\ue395\uf697蓮\uf39b\uf39d킟킡솣향\udba7쾩좫躭풯펱삳ힵ", num), new object[] { text });
							num2 = 22;
							continue;
						}
						case 26:
							goto IL_056C;
						case 27:
							goto IL_0151;
						case 28:
						{
							string text;
							sprὋ.ᜀ(A_1, PdfNamedAction.b("\ueb8fꊑ\ue993꒕떗ﺙ벛ﮝ캟송쮣슥솧쒩쮫", num), new object[] { text });
							text = PdfNamedAction.b("뮏", num);
							num2 = 19;
							continue;
						}
						case 29:
							if ((sprΩ.ᜧ & Group3Opt.FILLBITS) != (Group3Opt)0)
							{
								num2 = 38;
								continue;
							}
							goto IL_02D8;
						case 30:
							sprὋ.ᜀ(A_1, PdfNamedAction.b("낏늑튓\uf795\ue097몙캛ﮝ쎟잡춣킥춧誩ﲫ쾭슯펱\ud9b3펵첷\udfb9캻춽謹\ue2c1뿃\uf6c5\ue4c7\uf2c9\uf6cb뛍귏\ud8d1", num), new object[] { sprΩ.ᜫ });
							if (true)
							{
							}
							num2 = 17;
							continue;
						case 31:
							sprὋ.ᜀ(A_1, PdfNamedAction.b("낏늑튓\uf795\ue097몙\ud89b\udd9d\uf39f颡蒣\udda5颧\ud7a9ꚫ", num), new object[] { sprΩ.ᜮ });
							num2 = 7;
							continue;
						case 32:
							goto IL_0302;
						case 33:
						{
							CleanFaxData ᜨ;
							switch (ᜨ)
							{
							case CleanFaxData.CLEAN:
								sprὋ.ᜀ(A_1, PdfNamedAction.b("낏\uf191\uf893\uf395聯\uf499", num), new object[0]);
								num2 = 27;
								continue;
							case CleanFaxData.REGENERATED:
								sprὋ.ᜀ(A_1, PdfNamedAction.b("낏\ue091\uf193\uf595ﶗ\uf399\uea9bﮝ튟芡횣쎥쾧쾩슫쮭슯펱삳펵\udcb7", num), new object[0]);
								num2 = 10;
								continue;
							case CleanFaxData.UNCLEAN:
								sprὋ.ᜀ(A_1, PdfNamedAction.b("낏\ue791望\uf595\uf797\ue899\uee9bﮝ쎟횡솣슥袧쾩\udeab\udcad\udfaf삱잳", num), new object[0]);
								num2 = 21;
								continue;
							default:
								num2 = 42;
								continue;
							}
							break;
						}
						case 34:
						{
							sprὋ.ᜀ(A_1, PdfNamedAction.b("낏늑튓\uf795\ue097몙\ud89bﾝ풟쎡麣", num), new object[0]);
							CleanFaxData ᜨ = sprΩ.ᜨ;
							num2 = 33;
							continue;
						}
						case 35:
							if ((sprΩ.ᜧ & Group3Opt.ENCODING2D) != (Group3Opt)0)
							{
								num2 = 28;
								continue;
							}
							goto IL_019E;
						case 36:
							if (A_0.\u1712(73))
							{
								num2 = 12;
								continue;
							}
							goto IL_0542;
						case 37:
						{
							string text;
							sprὋ.ᜀ(A_1, PdfNamedAction.b("\ueb8fꊑ\ue993\ue395\uf697蓮\uf39b\uf39d킟킡솣향\udba7쾩좫躭풯펱삳ힵ", num), new object[] { text });
							num2 = 8;
							continue;
						}
						case 38:
						{
							string text;
							sprὋ.ᜀ(A_1, PdfNamedAction.b("\ueb8fꊑ\ue993펕힗횙벛\uee9d솟욡삣쾥욧충", num), new object[] { text });
							text = PdfNamedAction.b("뮏", num);
							num2 = 16;
							continue;
						}
						case 39:
							sprὋ.ᜀ(A_1, PdfNamedAction.b("낏늑힓秊\uf697\ue999鍊ﶝ햟횡춣킥춧誩\ueeab쾭풯銱\uf2b3ힵ삷骹\uf0bbힽ꺿ꟁ럃ﳅ\ue8c7뇉ﳋ돍\udacf", num), new object[] { sprΩ.ᜪ });
							num2 = 9;
							continue;
						case 40:
							if (A_0.\u1712(68))
							{
								num2 = 39;
								continue;
							}
							goto IL_050A;
						case 41:
							goto IL_06DB;
						case 42:
							num2 = 24;
							continue;
						case 43:
							if (A_0.\u1712(67))
							{
								num2 = 34;
								continue;
							}
							goto IL_056C;
						}
						break;
						IL_0151:
						sprὋ.ᜀ(A_1, PdfNamedAction.b("낏몑\uef93ꚕ\ue597몙ꆛ뺝邟\udaa1\udfa3鞥銧튩톫螭몯", num), new object[] { sprΩ.ᜨ, sprΩ.ᜨ });
						num2 = 26;
						continue;
						IL_019E:
						num2 = 29;
						continue;
						IL_0245:
						num2 = 40;
						continue;
						IL_02D8:
						num2 = 5;
						continue;
						IL_0302:
						num2 = 23;
						continue;
						IL_0477:
						sprὋ.ᜀ(A_1, PdfNamedAction.b("낏몑\uef93ꚕ\ue597몙ꆛ뺝邟\udaa1\udfa3鞥銧튩톫螭몯", num), new object[] { sprΩ.ᜧ, sprΩ.ᜧ });
						num2 = 3;
						continue;
						IL_04C4:
						num2 = 15;
						continue;
						IL_050A:
						num2 = 11;
						continue;
						IL_0542:
						num2 = 43;
						continue;
						IL_056C:
						num2 = 6;
						continue;
						IL_06DB:
						num2 = 0;
					}
				}
				break;
			}
		}
	}
}
