using System;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Tiff.Enums;
using Spire.Pdf.General.Render.Decode.Tiff.Internal;

// Token: 0x02000C36 RID: 3126
internal class spr\u1B6B : spr\u1C31
{
	// Token: 0x060060CA RID: 24778 RVA: 0x004CEEF4 File Offset: 0x004CDEF4
	public override bool ᜀ(sprὋ A_0, TiffTag A_1, sprᨌ[] A_2)
	{
		int num = 8;
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u22B6 spr_u22B = A_0.ᜨ as spr\u22B6;
				int num2 = 23;
				for (;;)
				{
					sprᜃ sprᜃ;
					switch (num2)
					{
					case 0:
						goto IL_0156;
					case 1:
					{
						uint num3;
						if (num3 > 3U)
						{
							num2 = 5;
							continue;
						}
						spr_u22B.ᜑ = (byte)num3;
						uint[] array = A_2[1].ᜌ();
						uint num4 = 0U;
						num2 = 35;
						continue;
					}
					case 2:
						if (true)
						{
						}
						if (sprᜃ != null)
						{
							num2 = 11;
							continue;
						}
						return false;
					case 3:
						goto IL_042D;
					case 4:
					{
						uint num3;
						if (num3 != 0U)
						{
							num2 = 18;
							continue;
						}
						goto IL_0211;
					}
					case 5:
						goto IL_0199;
					case 6:
						goto IL_0561;
					case 7:
					{
						uint num3;
						uint num4;
						if (num4 >= num3)
						{
							num2 = 30;
							continue;
						}
						uint[] array;
						spr_u22B.\u1716[(int)((UIntPtr)num4)] = array[(int)((UIntPtr)num4)];
						num4 += 1U;
						num2 = 20;
						continue;
					}
					case 8:
						goto IL_0156;
					case 9:
						goto IL_0211;
					case 10:
						goto IL_0572;
					case 11:
						A_0.ᜐ((int)sprᜃ.ᜄ());
						num2 = 33;
						continue;
					case 12:
						num2 = 1;
						continue;
					case 13:
						num2 = 27;
						continue;
					case 14:
						goto IL_048F;
					case 15:
						goto IL_0211;
					case 16:
					{
						uint num3;
						if (num3 > 3U)
						{
							num2 = 3;
							continue;
						}
						spr_u22B.\u1712 = (byte)num3;
						uint[] array = A_2[1].ᜌ();
						uint num4 = 0U;
						num2 = 0;
						continue;
					}
					case 17:
						num2 = 24;
						continue;
					case 18:
						IL_02E8:
						num2 = 16;
						continue;
					case 19:
					{
						uint num3;
						uint num4;
						if (num4 >= num3)
						{
							num2 = 13;
							continue;
						}
						uint[] array;
						spr_u22B.\u1714[(int)((UIntPtr)num4)] = array[(int)((UIntPtr)num4)];
						num4 += 1U;
						num2 = 14;
						continue;
					}
					case 20:
						goto IL_03EA;
					case 21:
					{
						uint num3;
						uint num4;
						if (num4 >= num3)
						{
							num2 = 36;
							continue;
						}
						uint[] array;
						spr_u22B.\u1715[(int)((UIntPtr)num4)] = array[(int)((UIntPtr)num4)];
						num4 += 1U;
						num2 = 8;
						continue;
					}
					case 22:
						goto IL_0211;
					case 23:
						switch (A_1)
						{
						case TiffTag.JPEGPROC:
							spr_u22B.ᜌ = A_2[0].ᜂ();
							num2 = 39;
							continue;
						case TiffTag.JPEGIFOFFSET:
							spr_u22B.ᜊ = A_2[0].ᜆ();
							num2 = 9;
							continue;
						case TiffTag.JPEGIFBYTECOUNT:
							spr_u22B.ᜋ = A_2[0].ᜆ();
							num2 = 25;
							continue;
						case TiffTag.JPEGRESTARTINTERVAL:
							spr_u22B.\u1717 = A_2[0].ᜅ();
							num2 = 15;
							continue;
						case (TiffTag)516:
						case TiffTag.JPEGLOSSLESSPREDICTORS:
						case TiffTag.JPEGPOINTTRANSFORM:
							goto IL_02B1;
						case TiffTag.JPEGQTABLES:
						{
							uint num3 = A_2[0].ᜆ();
							num2 = 32;
							continue;
						}
						case TiffTag.JPEGDCTABLES:
						{
							uint num3 = A_2[0].ᜆ();
							num2 = 4;
							continue;
						}
						case TiffTag.JPEGACTABLES:
						{
							uint num3 = A_2[0].ᜆ();
							num2 = 26;
							continue;
						}
						default:
							num2 = 38;
							continue;
						}
						break;
					case 24:
					{
						uint num3;
						if (num3 > 3U)
						{
							num2 = 6;
							continue;
						}
						spr_u22B.\u1713 = (byte)num3;
						uint[] array = A_2[1].ᜌ();
						uint num4 = 0U;
						num2 = 29;
						continue;
					}
					case 25:
						goto IL_0211;
					case 26:
					{
						uint num3;
						if (num3 != 0U)
						{
							num2 = 17;
							continue;
						}
						goto IL_0211;
					}
					case 27:
						goto IL_0211;
					case 28:
						num2 = 10;
						continue;
					case 29:
						goto IL_03EA;
					case 30:
						num2 = 34;
						continue;
					case 31:
						if (A_1 != TiffTag.YCBCRSUBSAMPLING)
						{
							num2 = 28;
							continue;
						}
						spr_u22B.ᜎ = true;
						spr_u22B.ᜏ = A_2[0].ᜂ();
						spr_u22B.ᜐ = A_2[1].ᜂ();
						A_0.ᜣ.ᜧ[0] = (short)spr_u22B.ᜏ;
						A_0.ᜣ.ᜧ[1] = (short)spr_u22B.ᜐ;
						num2 = 22;
						continue;
					case 32:
					{
						uint num3;
						if (num3 != 0U)
						{
							num2 = 12;
							continue;
						}
						goto IL_0211;
					}
					case 33:
						goto IL_05C3;
					case 34:
						goto IL_0211;
					case 35:
						goto IL_048F;
					case 36:
						num2 = 37;
						continue;
					case 37:
						goto IL_0211;
					case 38:
						num2 = 31;
						continue;
					case 39:
						goto IL_0211;
					}
					break;
					IL_0156:
					num2 = 21;
					continue;
					IL_0211:
					sprᜃ = A_0.ᜂ(A_1);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02E8;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					IL_03EA:
					num2 = 7;
					continue;
					IL_048F:
					num2 = 19;
				}
			}
			IL_0199:
			sprὋ.ᜁ(A_0, A_0.ᜮ, PdfNamedAction.b("즅슇\uda89즋즍욏솑\uf193\ue295\ude97\uf399鍊\uf29d쒟", num), PdfNamedAction.b("첅\uf887\uef89\ueb8b\udf8d쒏\uf391\uf693歹ﶗ\ue999벛\uea9d솟얡蒣캥즧\ud9a9貫잭\udeaf톱\udbb3쒵쪷\udfb9\udfbb쪽\ue0bfꇁꯃ독ꛇ뻉", num), new object[0]);
			return false;
			IL_02B1:
			return base.ᜀ(A_0, A_1, A_2);
			IL_042D:
			sprὋ.ᜁ(A_0, A_0.ᜮ, PdfNamedAction.b("즅슇\uda89즋즍욏솑\uf193\ue295\ude97\uf399鍊\uf29d쒟", num), PdfNamedAction.b("첅\uf887\uef89\ueb8b쪍\uf38f욑\uf593\uf495\uf497ﾙ\uef9b뺝풟쎡쎣蚥삧쮩\udfab躭\ud9af\udcb1ힳ\ud9b5쪷좹\ud9bb\uddbd뒿\ue2c1ꟃ꧅뷇\ua4c9룋", num), new object[0]);
			return false;
			IL_0561:
			sprὋ.ᜁ(A_0, A_0.ᜮ, PdfNamedAction.b("즅슇\uda89즋즍욏솑\uf193\ue295\ude97\uf399鍊\uf29d쒟", num), PdfNamedAction.b("첅\uf887\uef89\ueb8b쾍\uf38f욑\uf593\uf495\uf497ﾙ\uef9b뺝풟쎡쎣蚥삧쮩\udfab躭\ud9af\udcb1ힳ\ud9b5쪷좹\ud9bb\uddbd뒿\ue2c1ꟃ꧅뷇\ua4c9룋", num), new object[0]);
			return false;
			IL_0572:
			goto IL_02B1;
			IL_05C3:
			A_0.ᜡ |= TiffFlags.DIRTYDIRECT;
			return true;
		}
	}

	// Token: 0x060060CB RID: 24779 RVA: 0x004CF4D8 File Offset: 0x004CE4D8
	public override sprᨌ[] ᜀ(sprὋ A_0, TiffTag A_1)
	{
		sprᨌ[] array;
		for (;;)
		{
			spr\u22B6 spr_u22B = A_0.ᜨ as spr\u22B6;
			array = null;
			int num = 13;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0094;
					default:
						goto IL_0170;
					}
					break;
				case 1:
					goto IL_01F4;
				case 2:
					return array;
				case 3:
					goto IL_0124;
				case 4:
					spr_u22B.\u171E();
					num = 9;
					continue;
				case 5:
					return array;
				case 6:
					goto IL_00DF;
				case 7:
					goto IL_01A4;
				case 8:
					if (!spr_u22B.ᜍ)
					{
						num = 4;
						continue;
					}
					goto IL_00E4;
				case 9:
					goto IL_00E4;
				case 10:
					num = 15;
					continue;
				case 11:
					return array;
				case 12:
					num = 14;
					continue;
				case 13:
					switch (A_1)
					{
					case TiffTag.JPEGPROC:
						array = new sprᨌ[1];
						array[0].ᜀ(spr_u22B.ᜌ);
						num = 5;
						continue;
					case TiffTag.JPEGIFOFFSET:
						array = new sprᨌ[1];
						array[0].ᜀ(spr_u22B.ᜊ);
						num = 0;
						continue;
					case TiffTag.JPEGIFBYTECOUNT:
						array = new sprᨌ[1];
						array[0].ᜀ(spr_u22B.ᜋ);
						num = 2;
						continue;
					case TiffTag.JPEGRESTARTINTERVAL:
						array = new sprᨌ[1];
						array[0].ᜀ(spr_u22B.\u1717);
						num = 7;
						continue;
					case (TiffTag)516:
					case TiffTag.JPEGLOSSLESSPREDICTORS:
					case TiffTag.JPEGPOINTTRANSFORM:
						goto IL_01F9;
					case TiffTag.JPEGQTABLES:
						array = new sprᨌ[2];
						array[0].ᜀ(spr_u22B.ᜑ);
						array[1].ᜀ(spr_u22B.\u1714);
						num = 11;
						continue;
					case TiffTag.JPEGDCTABLES:
						array = new sprᨌ[2];
						array[0].ᜀ(spr_u22B.\u1712);
						array[1].ᜀ(spr_u22B.\u1715);
						num = 1;
						continue;
					case TiffTag.JPEGACTABLES:
						array = new sprᨌ[2];
						array[0].ᜀ(spr_u22B.\u1713);
						array[1].ᜀ(spr_u22B.\u1716);
						num = 6;
						continue;
					}
					goto IL_0094;
				case 14:
					if (A_1 != TiffTag.YCBCRSUBSAMPLING)
					{
						num = 10;
						continue;
					}
					num = 8;
					continue;
				case 15:
					goto IL_01B4;
				}
				break;
				IL_0094:
				num = 12;
				continue;
				IL_00E4:
				array = new sprᨌ[2];
				array[0].ᜀ(spr_u22B.ᜏ);
				array[1].ᜀ(spr_u22B.ᜐ);
				num = 3;
			}
		}
		IL_00DF:
		IL_0124:
		return array;
		IL_0170:
		if (false)
		{
		}
		IL_01A4:
		return array;
		IL_01B4:
		goto IL_01F9;
		IL_01F4:
		return array;
		IL_01F9:
		return base.ᜀ(A_0, A_1);
	}

	// Token: 0x060060CC RID: 24780 RVA: 0x004CF7F0 File Offset: 0x004CE7F0
	public override void ᜀ(sprὋ A_0, Stream A_1, TiffPrintFlags A_2)
	{
		int num = 19;
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u22B6 spr_u22B = A_0.ᜨ as spr\u22B6;
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						sprὋ.ᜀ(A_1, PdfNamedAction.b("놐뎒\udf94\ue796ﲘﲚ출\ued9e캠삢龤螦튨鮪킬ꖮ", num), new object[] { spr_u22B.ᜌ });
						num2 = 18;
						continue;
					case 1:
						sprὋ.ᜀ(A_1, PdfNamedAction.b("鮐", num), new object[0]);
						num2 = 5;
						continue;
					case 2:
					{
						byte b;
						if (b >= spr_u22B.\u1713)
						{
							num2 = 1;
							continue;
						}
						sprὋ.ᜀ(A_1, PdfNamedAction.b("놐\ue892ꖔ\uea96", num), new object[] { spr_u22B.\u1716[(int)b] });
						b += 1;
						goto IL_0111;
					}
					case 3:
						goto IL_03D8;
					case 4:
						goto IL_0454;
					case 5:
						goto IL_017A;
					case 6:
						goto IL_03D8;
					case 7:
					{
						byte b2;
						if (b2 >= spr_u22B.ᜑ)
						{
							num2 = 32;
							continue;
						}
						sprὋ.ᜀ(A_1, PdfNamedAction.b("놐\ue892ꖔ\uea96", num), new object[] { spr_u22B.\u1714[(int)b2] });
						b2 += 1;
						num2 = 6;
						continue;
					}
					case 8:
						sprὋ.ᜀ(A_1, PdfNamedAction.b("鮐", num), new object[0]);
						num2 = 22;
						continue;
					case 9:
						if (A_0.\u1712(66))
						{
							num2 = 31;
							continue;
						}
						goto IL_051B;
					case 10:
						goto IL_04C8;
					case 11:
						if (A_0.\u1712(68))
						{
							num2 = 17;
							continue;
						}
						goto IL_0349;
					case 12:
						sprὋ.ᜀ(A_1, PdfNamedAction.b("놐뎒\udf94\ue796ﲘﲚ쾜爵튠힢쒤햦\udda8\ue2aa쎬\udbae풰솲쎴횶햸膺鶼쒾\uf1c0뻂쿄", num), new object[] { spr_u22B.\u1717 });
						num2 = 15;
						continue;
					case 13:
						goto IL_051B;
					case 14:
						sprὋ.ᜀ(A_1, PdfNamedAction.b("놐뎒\udf94\ue796ﲘﲚ풜\uf19e햠욢\ud7a4쒦솨쪪쎬좮풰\uf5b2\udab4얶풸\udaba즼\uf3be꓀귂ꋄ돆ꇈ\uf1ca\uedcc듎\ue1d0껒\udfd4", num), new object[] { spr_u22B.ᜋ });
						num2 = 25;
						continue;
					case 15:
						return;
					case 16:
						if (A_0.\u1712(72))
						{
							num2 = 12;
							continue;
						}
						return;
					case 17:
					{
						sprὋ.ᜀ(A_1, PdfNamedAction.b("놐뎒\udf94\ue796ﲘﲚ천쮞삠솢즤슦\udaa8醪", num), new object[0]);
						byte b2 = 0;
						num2 = 3;
						continue;
					}
					case 18:
						goto IL_0219;
					case 19:
						if (A_0.\u1712(67))
						{
							num2 = 14;
							continue;
						}
						goto IL_03B1;
					case 20:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0111;
						default:
						{
							if (false)
							{
							}
							if (true)
							{
							}
							sprὋ.ᜀ(A_1, PdfNamedAction.b("놐뎒\udf94\ue796ﲘﲚ\ud99cﲞ\uf5a0슢잤쮦첨\ud8aa鞬", num), new object[0]);
							byte b3 = 0;
							num2 = 10;
							continue;
						}
						}
						break;
					case 21:
					{
						sprὋ.ᜀ(A_1, PdfNamedAction.b("놐뎒\udf94\ue796ﲘﲚ\udc9cﲞ\uf5a0슢잤쮦첨\ud8aa鞬", num), new object[0]);
						byte b = 0;
						num2 = 4;
						continue;
					}
					case 22:
						goto IL_04F1;
					case 23:
						if (A_0.\u1712(70))
						{
							num2 = 21;
							continue;
						}
						goto IL_017A;
					case 24:
						if (A_0.\u1712(69))
						{
							num2 = 20;
							continue;
						}
						goto IL_04F1;
					case 25:
						goto IL_03B1;
					case 26:
						goto IL_04C8;
					case 27:
					{
						byte b3;
						if (b3 >= spr_u22B.\u1712)
						{
							num2 = 8;
							continue;
						}
						sprὋ.ᜀ(A_1, PdfNamedAction.b("놐\ue892ꖔ\uea96", num), new object[] { spr_u22B.\u1715[(int)b3] });
						b3 += 1;
						num2 = 26;
						continue;
					}
					case 28:
						if (A_0.\u1712(71))
						{
							num2 = 0;
							continue;
						}
						goto IL_0219;
					case 29:
						goto IL_0454;
					case 30:
						goto IL_0349;
					case 31:
						sprὋ.ᜀ(A_1, PdfNamedAction.b("놐뎒\udf94\ue796ﲘﲚ풜\uf19e햠욢\ud7a4쒦솨쪪쎬좮풰\uf5b2\udab4얶풸\udaba즼薾\ue1c0룂\uf5c4뫆쏈", num), new object[] { spr_u22B.ᜊ });
						num2 = 13;
						continue;
					case 32:
						sprὋ.ᜀ(A_1, PdfNamedAction.b("鮐", num), new object[0]);
						num2 = 30;
						continue;
					}
					break;
					IL_0111:
					num2 = 29;
					continue;
					IL_017A:
					num2 = 28;
					continue;
					IL_0219:
					num2 = 16;
					continue;
					IL_0349:
					num2 = 24;
					continue;
					IL_03B1:
					num2 = 11;
					continue;
					IL_03D8:
					num2 = 7;
					continue;
					IL_0454:
					num2 = 2;
					continue;
					IL_04C8:
					num2 = 27;
					continue;
					IL_04F1:
					num2 = 23;
					continue;
					IL_051B:
					num2 = 19;
				}
			}
			return;
		}
	}
}
