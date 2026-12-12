using System;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Tiff.Enums;
using Spire.Pdf.General.Render.Decode.Tiff.Internal;

// Token: 0x0200063E RID: 1598
internal class spr\u1DFA : spr\u1C31
{
	// Token: 0x06002E05 RID: 11781 RVA: 0x002450FC File Offset: 0x002440FC
	public override bool ᜀ(sprὋ A_0, TiffTag A_1, sprᨌ[] A_2)
	{
		switch (0)
		{
		default:
		{
			spr\u1D67 spr_u1D;
			for (;;)
			{
				spr_u1D = A_0.ᜨ as spr\u1D67;
				int num = 16;
				for (;;)
				{
					sprᜃ sprᜃ;
					switch (num)
					{
					case 0:
						goto IL_0167;
					case 1:
						A_0.ᜐ((int)sprᜃ.ᜄ());
						num = 4;
						continue;
					case 2:
						if (true)
						{
						}
						num = 0;
						continue;
					case 3:
						switch (A_1)
						{
						case TiffTag.FAXRECVPARAMS:
							spr_u1D.ᜐ = A_2[0].ᜋ();
							num = 7;
							continue;
						case TiffTag.FAXSUBADDRESS:
							sprὋ.ᜀ(out spr_u1D.ᜑ, A_2[0].ToString());
							num = 6;
							continue;
						case TiffTag.FAXRECVTIME:
							spr_u1D.\u1712 = A_2[0].ᜋ();
							num = 8;
							continue;
						case TiffTag.FAXDCS:
							sprὋ.ᜀ(out spr_u1D.\u1713, A_2[0].ToString());
							num = 10;
							continue;
						default:
							num = 9;
							continue;
						}
						break;
					case 4:
						goto IL_01A4;
					case 5:
						if (sprᜃ != null)
						{
							num = 1;
							continue;
						}
						return false;
					case 6:
						goto IL_01F9;
					case 7:
						goto IL_01F9;
					case 8:
						goto IL_01F9;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return false;
						default:
							if (false)
							{
							}
							num = 21;
							continue;
						}
						break;
					case 10:
						goto IL_01F9;
					case 11:
						num = 13;
						continue;
					case 12:
						num = 3;
						continue;
					case 13:
						if (A_1 != TiffTag.PHOTOMETRIC)
						{
							num = 20;
							continue;
						}
						goto IL_00DA;
					case 14:
						num = 23;
						continue;
					case 15:
						return false;
					case 16:
						if (A_1 <= TiffTag.JPEGTABLES)
						{
							num = 11;
							continue;
						}
						num = 22;
						continue;
					case 17:
					{
						if (A_1 != TiffTag.JPEGTABLES)
						{
							num = 2;
							continue;
						}
						int num2 = A_2[0].ᜋ();
						num = 19;
						continue;
					}
					case 18:
						goto IL_01F9;
					case 19:
					{
						int num2;
						if (num2 == 0)
						{
							num = 15;
							continue;
						}
						spr_u1D.ᜊ = new byte[num2];
						Buffer.BlockCopy(A_2[1].ᜉ(), 0, spr_u1D.ᜊ, 0, num2);
						spr_u1D.ᜋ = num2;
						A_0.ᜐ(66);
						num = 18;
						continue;
					}
					case 20:
						num = 17;
						continue;
					case 21:
						switch (A_1)
						{
						case TiffTag.JPEGQUALITY:
							goto IL_033A;
						case TiffTag.JPEGCOLORMODE:
							goto IL_01A9;
						case TiffTag.JPEGTABLESMODE:
							goto IL_034E;
						default:
							num = 14;
							continue;
						}
						break;
					case 22:
						if (A_1 != TiffTag.YCBCRSUBSAMPLING)
						{
							num = 12;
							continue;
						}
						goto IL_02E3;
					case 23:
						goto IL_0283;
					}
					break;
					IL_01F9:
					sprᜃ = A_0.ᜂ(A_1);
					num = 5;
				}
			}
			IL_00DA:
			bool flag = base.ᜀ(A_0, A_1, A_2);
			spr_u1D.\u1719();
			return flag;
			IL_0149:
			return base.ᜀ(A_0, A_1, A_2);
			IL_0167:
			goto IL_0149;
			IL_01A4:
			A_0.ᜡ |= TiffFlags.DIRTYDIRECT;
			return true;
			IL_01A9:
			spr_u1D.ᜍ = (JpegColorMode)A_2[0].ᜄ();
			spr_u1D.\u1719();
			return true;
			IL_0283:
			goto IL_0149;
			IL_02E3:
			spr_u1D.ᜏ = true;
			return base.ᜀ(A_0, A_1, A_2);
			IL_033A:
			spr_u1D.ᜌ = A_2[0].ᜋ();
			return true;
			IL_034E:
			spr_u1D.ᜎ = (JpegTablesMode)A_2[0].ᜄ();
			return true;
		}
		}
	}

	// Token: 0x06002E06 RID: 11782 RVA: 0x002454C8 File Offset: 0x002444C8
	public override sprᨌ[] ᜀ(sprὋ A_0, TiffTag A_1)
	{
		sprᨌ[] array;
		for (;;)
		{
			spr\u1D67 spr_u1D = A_0.ᜨ as spr\u1D67;
			array = null;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0214;
				case 1:
					if (A_1 <= TiffTag.YCBCRSUBSAMPLING)
					{
						num = 11;
						continue;
					}
					num = 4;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0273;
					default:
						goto IL_023A;
					}
					break;
				case 3:
					goto IL_01C2;
				case 4:
					switch (A_1)
					{
					case TiffTag.FAXRECVPARAMS:
						array = new sprᨌ[1];
						array[0].ᜀ(spr_u1D.ᜐ);
						num = 12;
						continue;
					case TiffTag.FAXSUBADDRESS:
						array = new sprᨌ[1];
						array[0].ᜀ(spr_u1D.ᜑ);
						num = 0;
						continue;
					case TiffTag.FAXRECVTIME:
						if (true)
						{
						}
						array = new sprᨌ[1];
						array[0].ᜀ(spr_u1D.\u1712);
						num = 6;
						continue;
					case TiffTag.FAXDCS:
						array = new sprᨌ[1];
						array[0].ᜀ(spr_u1D.\u1713);
						num = 15;
						continue;
					default:
						num = 14;
						continue;
					}
					break;
				case 5:
					num = 19;
					continue;
				case 6:
					goto IL_0149;
				case 7:
					return array;
				case 8:
					num = 2;
					continue;
				case 9:
					goto IL_01B2;
				case 10:
					if (A_1 != TiffTag.JPEGTABLES)
					{
						num = 5;
						continue;
					}
					array = new sprᨌ[2];
					array[0].ᜀ(spr_u1D.ᜋ);
					array[1].ᜀ(spr_u1D.ᜊ);
					num = 16;
					continue;
				case 11:
					num = 10;
					continue;
				case 12:
					goto IL_00AE;
				case 13:
					goto IL_00DC;
				case 14:
					num = 18;
					continue;
				case 15:
					goto IL_01EB;
				case 16:
					return array;
				case 17:
					num = 3;
					continue;
				case 18:
					goto IL_0273;
				case 19:
					if (A_1 != TiffTag.YCBCRSUBSAMPLING)
					{
						num = 17;
						continue;
					}
					goto IL_0171;
				}
				break;
				IL_0273:
				switch (A_1)
				{
				case TiffTag.JPEGQUALITY:
					array = new sprᨌ[1];
					array[0].ᜀ(spr_u1D.ᜌ);
					num = 9;
					break;
				case TiffTag.JPEGCOLORMODE:
					array = new sprᨌ[1];
					array[0].ᜀ(spr_u1D.ᜍ);
					num = 13;
					break;
				case TiffTag.JPEGTABLESMODE:
					array = new sprᨌ[1];
					array[0].ᜀ(spr_u1D.ᜎ);
					num = 7;
					break;
				default:
					num = 8;
					break;
				}
			}
		}
		IL_00AE:
		IL_00DC:
		IL_0149:
		return array;
		IL_0171:
		spr\u1DFA.ᜀ(A_0);
		return base.ᜀ(A_0, A_1);
		IL_0180:
		return base.ᜀ(A_0, A_1);
		IL_01B2:
		return array;
		IL_01C2:
		goto IL_0180;
		IL_01EB:
		IL_0214:
		return array;
		IL_023A:
		if (false)
		{
		}
		goto IL_0180;
	}

	// Token: 0x06002E07 RID: 11783 RVA: 0x002457EC File Offset: 0x002447EC
	public override void ᜀ(sprὋ A_0, Stream A_1, TiffPrintFlags A_2)
	{
		int num = 15;
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u1D67 spr_u1D = A_0.ᜨ as spr\u1D67;
				int num2 = 14;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00FD;
					case 1:
						goto IL_0127;
					case 2:
						sprὋ.ᜀ(A_1, PdfNamedAction.b("권꾎힐\uf292\ued94랖쮘ﺚﺜ爵좠햢삤螦ﶨ슪사쪮记鎲캴螶쒸鮺캼\udabeꋀ냂쿄", num), new object[] { spr_u1D.\u1712 });
						num2 = 1;
						continue;
					case 3:
						sprὋ.ᜀ(A_1, PdfNamedAction.b("권꾎\udb90쎒킔킖릘쾚ﲜﶞ춠욢횤鶦覨莪횬龮첰鎲ힴ캶춸\udeba캼难쯀", num), new object[] { spr_u1D.ᜋ });
						num2 = 0;
						continue;
					case 4:
						if (!A_0.\u1712(70))
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00F8;
						default:
							if (false)
							{
							}
							num2 = 13;
							continue;
						}
						break;
					case 5:
						goto IL_020F;
					case 6:
						if (A_0.\u1712(68))
						{
							num2 = 8;
							continue;
						}
						goto IL_01A5;
					case 7:
						if (A_0.\u1712(69))
						{
							num2 = 2;
							continue;
						}
						goto IL_0127;
					case 8:
						sprὋ.ᜀ(A_1, PdfNamedAction.b("권꾎힐\uf292\ued94랖쪘\uee9aﾜ\ude9e얠잢\ud7a4슦\udaa8\ud8aa鞬辮쪰莲좴붶", num), new object[] { spr_u1D.ᜑ });
						num2 = 10;
						continue;
					case 9:
						if (A_0.\u1712(67))
						{
							num2 = 12;
							continue;
						}
						goto IL_020F;
					case 10:
						goto IL_00F8;
					case 11:
						return;
					case 12:
						sprὋ.ᜀ(A_1, PdfNamedAction.b("권꾎힐\uf292\ued94랖쮘ﺚﺜ爵좠햢삤螦令쪪\udfac캮\udcb0횲솴튶쮸좺螼龾뫀\uf3c2\ue9c4ￆ\uf3c8돊냌엎", num), new object[] { spr_u1D.ᜐ });
						num2 = 5;
						continue;
					case 13:
						sprὋ.ᜀ(A_1, PdfNamedAction.b("권꾎힐\uf292\ued94랖\udd98\ud89a캜ꖞ膠\ud8a2閤\udaa6ꎨ", num), new object[] { spr_u1D.\u1713 });
						num2 = 11;
						continue;
					case 14:
						if (A_0.\u1712(66))
						{
							num2 = 3;
							continue;
						}
						goto IL_00FD;
					}
					break;
					IL_00FD:
					num2 = 9;
					continue;
					IL_0127:
					num2 = 4;
					continue;
					IL_01A5:
					num2 = 7;
					continue;
					IL_00F8:
					goto IL_01A5;
					IL_020F:
					if (true)
					{
					}
					num2 = 6;
				}
			}
			return;
		}
	}

	// Token: 0x06002E08 RID: 11784 RVA: 0x00245A74 File Offset: 0x00244A74
	private static void ᜀ(sprὋ A_0)
	{
		spr\u1D67 spr_u1D;
		for (;;)
		{
			spr_u1D = A_0.ᜨ as spr\u1D67;
			spr_u1D.ᜀ(false, false);
			int num = 11;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					num = 8;
					continue;
				case 2:
					goto IL_00E1;
				case 3:
					if (!spr_u1D.ᜏ)
					{
						num = 7;
						continue;
					}
					return;
				case 4:
					if (!A_0.\u1715(0))
					{
						num = 6;
						continue;
					}
					goto IL_0158;
				case 5:
					if (A_0.ᜣ.ᜋ != Photometric.YCBCR)
					{
						goto IL_00D6;
					}
					spr_u1D.ᜏ = true;
					if (true)
					{
					}
					num = 9;
					continue;
				case 6:
					return;
				case 7:
					num = 5;
					continue;
				case 8:
					if (!A_0.\u1717(0))
					{
						num = 0;
						continue;
					}
					goto IL_0158;
				case 9:
					if (A_0.ᜧ())
					{
						num = 1;
						continue;
					}
					num = 4;
					continue;
				case 10:
					num = 3;
					continue;
				case 11:
					if (!spr_u1D.ᜇ.ᜂ())
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D6;
					default:
						if (false)
						{
						}
						num = 10;
						continue;
					}
					break;
				}
				break;
				IL_00D6:
				num = 2;
			}
		}
		return;
		IL_00E1:
		return;
		IL_0158:
		A_0.ᜀ(TiffTag.YCBCRSUBSAMPLING, new object[] { spr_u1D.ᜈ, spr_u1D.ᜉ });
		A_0.ᜥ = -1;
	}
}
