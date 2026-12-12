using System;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Tiff.Enums;
using Spire.Pdf.General.Render.Decode.Tiff.Internal;

// Token: 0x0200063D RID: 1597
internal class spr\u1C31
{
	// Token: 0x06002DFE RID: 11774 RVA: 0x002413B4 File Offset: 0x002403B4
	public virtual bool ᜀ(sprὋ A_0, TiffTag A_1, sprᨌ[] A_2)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			int num2;
			int num3;
			for (;;)
			{
				spr\u23C0 ᜣ = A_0.ᜣ;
				bool flag = true;
				num2 = 0;
				num3 = 0;
				bool flag2 = false;
				bool flag3 = false;
				bool flag4 = false;
				int num4 = 158;
				for (;;)
				{
					int num5;
					int num6;
					int num7;
					sprᜃ sprᜃ;
					Compression compression;
					FillOrder fillOrder;
					int num11;
					byte[] array2;
					int num12;
					int num13;
					PlanarConfig planarConfig;
					switch (num4)
					{
					case 0:
						goto IL_207A;
					case 1:
						ᜣ.ᜥ = A_2[0].ᜄ();
						sprὋ.ᜀ(out ᜣ.ᜦ, A_2[1].ᜊ(), (int)ᜣ.ᜥ);
						num4 = 191;
						continue;
					case 2:
						goto IL_09F0;
					case 3:
						goto IL_207A;
					case 4:
						goto IL_1F91;
					case 5:
						goto IL_207A;
					case 6:
						A_0.ᜯ = sprὋ.PostDecodeMethodType.pdmSwab32Bit;
						num4 = 220;
						continue;
					case 7:
						goto IL_207A;
					case 8:
						num5 = 3;
						goto IL_16AD;
					case 9:
						num4 = 204;
						continue;
					case 10:
						goto IL_207A;
					case 11:
						num4 = 134;
						continue;
					case 12:
						if (flag)
						{
							num4 = 89;
							continue;
						}
						goto IL_092B;
					case 13:
					{
						if (num6 >= ᜣ.ᜮ[num7].ᜁ)
						{
							num4 = 48;
							continue;
						}
						TiffType tiffType = sprᜃ.ᜆ();
						num4 = 164;
						continue;
					}
					case 14:
						goto IL_08B2;
					case 15:
						goto IL_207A;
					case 16:
						goto IL_1F91;
					case 17:
						goto IL_207A;
					case 18:
						num4 = 32;
						continue;
					case 19:
						if (!flag2)
						{
							num4 = 177;
							continue;
						}
						goto IL_092B;
					case 20:
						goto IL_1F91;
					case 21:
						goto IL_1A76;
					case 22:
						A_0.ᜯ = sprὋ.PostDecodeMethodType.pdmSwab16Bit;
						num4 = 71;
						continue;
					case 23:
						flag4 = true;
						num4 = 125;
						continue;
					case 24:
						goto IL_207A;
					case 25:
						if (sprᜃ.ᜁ())
						{
							num4 = 11;
							continue;
						}
						num4 = 212;
						continue;
					case 26:
						goto IL_207A;
					case 27:
					{
						Orientation orientation;
						if (Orientation.LEFTBOT < orientation)
						{
							num4 = 114;
							continue;
						}
						ᜣ.ᜎ = orientation;
						num4 = 42;
						continue;
					}
					case 28:
						A_0.ᜯ = sprὋ.PostDecodeMethodType.pdmSwab64Bit;
						num4 = 33;
						continue;
					case 29:
						goto IL_2323;
					case 30:
						goto IL_207A;
					case 31:
						if (sprᜃ != null)
						{
							num4 = 52;
							continue;
						}
						goto IL_0D9D;
					case 32:
						if (ᜣ.ᜮ[num7].ᜁ > 1)
						{
							num4 = 211;
							continue;
						}
						goto IL_12B9;
					case 33:
						goto IL_207A;
					case 34:
						if (num2 % 16 != 0)
						{
							num4 = 130;
							continue;
						}
						goto IL_22A6;
					case 35:
						if (!A_0.\u1712(2))
						{
							num4 = 166;
							continue;
						}
						goto IL_207A;
					case 36:
						num4 = 264;
						continue;
					case 37:
						if (!flag4)
						{
							num4 = 189;
							continue;
						}
						goto IL_092B;
					case 38:
						if (!flag3)
						{
							num4 = 136;
							continue;
						}
						goto IL_207A;
					case 39:
						num4 = 69;
						continue;
					case 40:
						if (sprᜃ.ᜇ() != TiffTag.DOTRANGE)
						{
							num4 = 152;
							continue;
						}
						goto IL_12B9;
					case 41:
						goto IL_2004;
					case 42:
						goto IL_207A;
					case 43:
						flag = false;
						sprὋ.ᜁ(A_0, A_0.ᜮ, PdfNamedAction.b("\uf67f\uf181\ue183\uf285\uee87\ue389\ue98b\ue28d\uf48f", num), PdfNamedAction.b("ﭿ늁旅벅ꢇ좉\ued8b\uea8d낏\uf491ﶓ\uf395\uf497ﺙ벛\uea9d\ud99f튡솣蚥펧鮩톫躭횯\uddb1욳隵骷솹躻쎽\ue2bf", num), new object[]
						{
							A_0.ᜟ,
							sprᜃ.ᜆ(),
							sprᜃ.ᜅ()
						});
						flag2 = true;
						num4 = 15;
						continue;
					case 44:
						goto IL_207A;
					case 45:
						num4 = 72;
						continue;
					case 46:
						A_0.ᜯ = sprὋ.PostDecodeMethodType.pdmSwab24Bit;
						num4 = 216;
						continue;
					case 47:
						goto IL_207A;
					case 48:
						goto IL_207A;
					case 49:
						num4 = 151;
						continue;
					case 50:
						goto IL_2323;
					case 51:
					{
						string text;
						spr\u1C31.ᜀ(out ᜣ.ᜬ, text, num3);
						ᜣ.ᜫ = num3;
						num4 = 162;
						continue;
					}
					case 52:
						num4 = 167;
						continue;
					case 53:
						if (sprᜃ.ᜈ() == -2)
						{
							num4 = 118;
							continue;
						}
						ᜣ.ᜮ[num7].ᜁ = (int)sprᜃ.ᜈ();
						num4 = 207;
						continue;
					case 54:
						goto IL_207A;
					case 55:
						goto IL_094A;
					case 56:
					{
						int num8;
						switch (num8)
						{
						case 0:
						{
							SampleFormat sampleFormat = SampleFormat.VOID;
							num4 = 97;
							continue;
						}
						case 1:
						{
							SampleFormat sampleFormat = SampleFormat.INT;
							num4 = 21;
							continue;
						}
						case 2:
						{
							SampleFormat sampleFormat = SampleFormat.UINT;
							num4 = 197;
							continue;
						}
						case 3:
						{
							SampleFormat sampleFormat = SampleFormat.IEEEFP;
							num4 = 120;
							continue;
						}
						default:
							num4 = 36;
							continue;
						}
						break;
					}
					case 57:
						goto IL_1CC0;
					case 58:
						goto IL_207A;
					case 59:
						goto IL_0C1E;
					case 60:
						goto IL_1463;
					case 61:
						if (ᜣ.ᜉ != SampleFormat.COMPLEXINT)
						{
							num4 = 49;
							continue;
						}
						goto IL_125A;
					case 62:
						goto IL_207A;
					case 63:
						goto IL_0C1E;
					case 64:
						goto IL_1463;
					case 65:
						goto IL_1A76;
					case 66:
						goto IL_22A6;
					case 67:
						goto IL_207A;
					case 68:
						goto IL_207A;
					case 69:
						switch (A_1)
						{
						case TiffTag.RESOLUTIONUNIT:
						{
							num3 = A_2[0].ᜋ();
							ResUnit resUnit = (ResUnit)num3;
							num4 = 255;
							continue;
						}
						case TiffTag.PAGENUMBER:
							ᜣ.\u171B[0] = A_2[0].ᜄ();
							ᜣ.\u171B[1] = A_2[1].ᜄ();
							num4 = 87;
							continue;
						default:
							num4 = 9;
							continue;
						}
						break;
					case 70:
						goto IL_207A;
					case 71:
						goto IL_207A;
					case 72:
						switch (A_1)
						{
						case TiffTag.COLORMAP:
							num2 = 1 << (int)ᜣ.ᜈ;
							sprὋ.ᜀ(out ᜣ.\u171C[0], A_2[0].ᜀ(), num2);
							sprὋ.ᜀ(out ᜣ.\u171C[1], A_2[1].ᜀ(), num2);
							sprὋ.ᜀ(out ᜣ.\u171C[2], A_2[2].ᜀ(), num2);
							num4 = 225;
							continue;
						case TiffTag.HALFTONEHINTS:
							ᜣ.\u171D[0] = A_2[0].ᜄ();
							ᜣ.\u171D[1] = A_2[1].ᜄ();
							num4 = 3;
							continue;
						case TiffTag.TILEWIDTH:
							num2 = A_2[0].ᜋ();
							num4 = 34;
							continue;
						case TiffTag.TILELENGTH:
							num2 = A_2[0].ᜋ();
							num4 = 236;
							continue;
						default:
							num4 = 202;
							continue;
						}
						break;
					case 73:
						goto IL_092B;
					case 74:
						flag3 = true;
						num4 = 17;
						continue;
					case 75:
						if (flag)
						{
							num4 = 94;
							continue;
						}
						flag = false;
						num4 = 0;
						continue;
					case 76:
						num4 = 123;
						continue;
					case 77:
						goto IL_207A;
					case 78:
						num4 = 219;
						continue;
					case 79:
						goto IL_0C1E;
					case 80:
						goto IL_207A;
					case 81:
						goto IL_0C1E;
					case 82:
						goto IL_207A;
					case 83:
					{
						int num9;
						if (num9 >= ᜣ.ᜭ)
						{
							num4 = 60;
							continue;
						}
						num4 = 104;
						continue;
					}
					case 84:
						goto IL_207A;
					case 85:
						goto IL_2029;
					case 86:
						sprὋ.ᜁ(A_0, A_0.ᜮ, PdfNamedAction.b("\uf67f\uf181\ue183\uf285\uee87\ue389\ue98b\ue28d\uf48f", num), PdfNamedAction.b("ﭿ늁旅벅ꢇ쎉\ue28b\uf88d\uf18fﺑﶓ\uf295뢗\ue199궛\ue39d풟쎡쎣蚥誧톩麫펭銯銱鲳\ud8b5ힷ캹鲻춽떿닁듃꧅뫇뻉꧋\uaacd\uf0cf냑귓\uf6d5믗뗙룛믝菟쯡", num), new object[]
						{
							A_0.ᜟ,
							sprὋ.ᜁ(A_1) ? PdfNamedAction.b("\uf07f\uf181\ue183\uf385\uec87\ue589ꆋ", num) : "",
							(sprᜃ != null) ? sprᜃ.ᜅ() : PdfNamedAction.b("핿\uec81\uef83\ue885\ue787ﶉ\ue28b", num)
						});
						flag = false;
						num4 = 170;
						continue;
					case 87:
						goto IL_207A;
					case 88:
						if (ᜣ.ᜈ == 32)
						{
							num4 = 102;
							continue;
						}
						goto IL_1488;
					case 89:
						A_0.ᜐ((int)A_0.ᜂ(A_1).ᜄ());
						A_0.ᜡ |= TiffFlags.DIRTYDIRECT;
						num4 = 73;
						continue;
					case 90:
						if (A_0.\u1712(7))
						{
							num4 = 78;
							continue;
						}
						goto IL_0696;
					case 91:
						goto IL_207A;
					case 92:
					{
						int num10;
						ᜣ.ᜮ[num7].ᜁ = A_2[num10++].ᜋ();
						num4 = 81;
						continue;
					}
					case 93:
						if (ᜣ.ᜉ == SampleFormat.COMPLEXINT)
						{
							num4 = 203;
							continue;
						}
						goto IL_1488;
					case 94:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0F9D;
						default:
							if (false)
							{
							}
							ᜣ.ᜊ = compression;
							num4 = 205;
							continue;
						}
						break;
					case 95:
						A_0.ᜯ = sprὋ.PostDecodeMethodType.pdmSwab32Bit;
						num4 = 165;
						continue;
					case 96:
						num4 = 29;
						continue;
					case 97:
						goto IL_1A76;
					case 98:
						num4 = 111;
						continue;
					case 99:
						goto IL_1F91;
					case 100:
						goto IL_207A;
					case 101:
						if (A_1 != TiffTag.TRANSFERFUNCTION)
						{
							num4 = 45;
							continue;
						}
						num4 = 241;
						continue;
					case 102:
						num4 = 113;
						continue;
					case 103:
						goto IL_07CA;
					case 104:
					{
						int num9;
						if (ᜣ.ᜮ[num9].ᜀ.ᜇ() == A_1)
						{
							num4 = 230;
							continue;
						}
						num9++;
						num4 = 228;
						continue;
					}
					case 105:
						num4 = 27;
						continue;
					case 106:
						if (ᜣ.ᜈ == 128)
						{
							num4 = 250;
							continue;
						}
						goto IL_207A;
					case 107:
						switch (A_1)
						{
						case TiffTag.MATTEING:
							num4 = 145;
							continue;
						case TiffTag.DATATYPE:
						{
							num3 = A_2[0].ᜋ();
							SampleFormat sampleFormat = SampleFormat.VOID;
							int num8 = num3;
							num4 = 56;
							continue;
						}
						case TiffTag.IMAGEDEPTH:
							ᜣ.ᜃ = A_2[0].ᜋ();
							num4 = 116;
							continue;
						case TiffTag.TILEDEPTH:
							num2 = A_2[0].ᜋ();
							num4 = 155;
							continue;
						default:
							num4 = 217;
							continue;
						}
						break;
					case 108:
						goto IL_207A;
					case 109:
						num4 = 261;
						continue;
					case 110:
						goto IL_207A;
					case 111:
						if (A_0.ᜯ == sprὋ.PostDecodeMethodType.pdmSwab64Bit)
						{
							num4 = 6;
							continue;
						}
						goto IL_207A;
					case 112:
						goto IL_207A;
					case 113:
						if (A_0.ᜯ == sprὋ.PostDecodeMethodType.pdmSwab32Bit)
						{
							num4 = 22;
							continue;
						}
						goto IL_1488;
					case 114:
						goto IL_1F0B;
					case 115:
						if (sprᜃ.ᜇ() != TiffTag.PAGENUMBER)
						{
							num4 = 176;
							continue;
						}
						goto IL_12B9;
					case 116:
						goto IL_207A;
					case 117:
						goto IL_0D9D;
					case 118:
						ᜣ.ᜮ[num7].ᜁ = (int)ᜣ.ᜏ;
						num4 = 79;
						continue;
					case 119:
						if (ᜣ.ᜈ == 64)
						{
							num4 = 98;
							continue;
						}
						goto IL_207A;
					case 120:
						goto IL_1A76;
					case 121:
						num4 = 85;
						continue;
					case 122:
						if ((A_0.ᜡ & TiffFlags.SWAB) == TiffFlags.SWAB)
						{
							num4 = 223;
							continue;
						}
						goto IL_207A;
					case 123:
					{
						SampleFormat sampleFormat;
						if (SampleFormat.COMPLEXIEEEFP < sampleFormat)
						{
							num4 = 124;
							continue;
						}
						ᜣ.ᜉ = sampleFormat;
						num4 = 93;
						continue;
					}
					case 124:
						goto IL_227F;
					case 125:
						goto IL_207A;
					case 126:
						if (flag4)
						{
							num4 = 213;
							continue;
						}
						return flag;
					case 127:
						if (fillOrder != FillOrder.MSB2LSB)
						{
							num4 = 181;
							continue;
						}
						goto IL_15DC;
					case 128:
					{
						Orientation orientation;
						if (orientation >= Orientation.TOPLEFT)
						{
							num4 = 105;
							continue;
						}
						goto IL_1F0B;
					}
					case 129:
						num4 = 141;
						continue;
					case 130:
						num4 = 215;
						continue;
					case 131:
						goto IL_207A;
					case 132:
						goto IL_207A;
					case 133:
						num4 = 40;
						continue;
					case 134:
					{
						if (sprᜃ.ᜈ() == -3)
						{
							num4 = 92;
							continue;
						}
						int num10;
						ᜣ.ᜮ[num7].ᜁ = A_2[num10++].ᜋ();
						num4 = 63;
						continue;
					}
					case 135:
						switch (A_1)
						{
						case TiffTag.INKNAMES:
						{
							num3 = A_2[0].ᜋ();
							string text = A_2[1].ToString();
							num3 = spr\u1C31.ᜀ(A_0, num3, text);
							flag = num3 > 0;
							num4 = 246;
							continue;
						}
						case TiffTag.NUMBEROFINKS:
						case (TiffTag)335:
						case TiffTag.DOTRANGE:
						case TiffTag.TARGETPRINTER:
							goto IL_2323;
						case TiffTag.EXTRASAMPLES:
							num4 = 195;
							continue;
						case TiffTag.SAMPLEFORMAT:
						{
							num3 = A_2[0].ᜋ();
							SampleFormat sampleFormat = (SampleFormat)num3;
							num4 = 169;
							continue;
						}
						case TiffTag.SMINSAMPLEVALUE:
							ᜣ.\u1713 = A_2[0].ᜁ();
							num4 = 201;
							continue;
						case TiffTag.SMAXSAMPLEVALUE:
							ᜣ.\u1714 = A_2[0].ᜁ();
							num4 = 229;
							continue;
						default:
							num4 = 96;
							continue;
						}
						break;
					case 136:
					{
						SampleFormat sampleFormat;
						ᜣ.ᜉ = sampleFormat;
						num4 = 54;
						continue;
					}
					case 137:
						if (sprᜃ.ᜈ() != -1)
						{
							num4 = 209;
							continue;
						}
						goto IL_210F;
					case 138:
						num4 = 107;
						continue;
					case 139:
						goto IL_1F91;
					case 140:
						flag4 = true;
						num4 = 112;
						continue;
					case 141:
						if (sprᜃ.ᜈ() != -2)
						{
							num4 = 18;
							continue;
						}
						goto IL_210F;
					case 142:
						goto IL_207A;
					case 143:
						num4 = 254;
						continue;
					case 144:
						A_0.ᜯ = sprὋ.PostDecodeMethodType.pdmSwab16Bit;
						num4 = 30;
						continue;
					case 145:
						if (A_2[0].ᜄ() != 0)
						{
							num4 = 235;
							continue;
						}
						ᜣ.\u171E = 0;
						num4 = 200;
						continue;
					case 146:
						num4 = 263;
						continue;
					case 147:
						if (sprᜃ.ᜈ() != -3)
						{
							num4 = 129;
							continue;
						}
						goto IL_210F;
					case 148:
						num4 = 193;
						continue;
					case 149:
						goto IL_06ED;
					case 150:
						if (num11 >= num3)
						{
							num4 = 239;
							continue;
						}
						sprὋ.ᜀ(out ᜣ.ᜪ[num11], A_2[0].ᜀ(), 1 << (int)ᜣ.ᜈ);
						num11++;
						num4 = 172;
						continue;
					case 151:
						if (ᜣ.ᜉ == SampleFormat.COMPLEXIEEEFP)
						{
							num4 = 190;
							continue;
						}
						goto IL_207A;
					case 152:
					{
						int num10;
						byte[] array = A_2[num10++].ᜃ();
						Buffer.BlockCopy(array, 0, ᜣ.ᜮ[num7].ᜂ, 0, ᜣ.ᜮ[num7].ᜂ.Length);
						num4 = 84;
						continue;
					}
					case 153:
						if (ᜣ.ᜈ == 64)
						{
							num4 = 28;
							continue;
						}
						num4 = 106;
						continue;
					case 154:
						goto IL_207A;
					case 155:
						if (num2 == 0)
						{
							num4 = 23;
							continue;
						}
						ᜣ.ᜆ = num2;
						num4 = 178;
						continue;
					case 156:
						goto IL_207A;
					case 157:
						num4 = 192;
						continue;
					case 158:
						if (A_1 <= TiffTag.TILELENGTH)
						{
							num4 = 256;
							continue;
						}
						num4 = 183;
						continue;
					case 159:
						switch (A_1)
						{
						case TiffTag.YCBCRSUBSAMPLING:
							ᜣ.ᜧ[0] = A_2[0].ᜄ();
							ᜣ.ᜧ[1] = A_2[1].ᜄ();
							num4 = 224;
							continue;
						case TiffTag.YCBCRPOSITIONING:
							ᜣ.ᜨ = (YCbCrPosition)A_2[0].ᜂ();
							num4 = 62;
							continue;
						case TiffTag.REFERENCEBLACKWHITE:
							sprὋ.ᜀ(out ᜣ.ᜩ, A_2[0].ᜈ(), 6);
							num4 = 100;
							continue;
						default:
							num4 = 138;
							continue;
						}
						break;
					case 160:
						num5 = 1;
						goto IL_16AD;
					case 161:
						if (num3 == 0)
						{
							num4 = 74;
							continue;
						}
						ᜣ.ᜏ = (short)num3;
						num4 = 258;
						continue;
					case 162:
						goto IL_207A;
					case 163:
						goto IL_207A;
					case 164:
					{
						TiffType tiffType;
						switch (tiffType)
						{
						case TiffType.BYTE:
						case TiffType.UNDEFINED:
						{
							int num10;
							array2[num12] = A_2[num10 + num6].ᜃ()[0];
							num4 = 99;
							continue;
						}
						case TiffType.ASCII:
							goto IL_2029;
						case TiffType.SHORT:
						{
							int num10;
							Buffer.BlockCopy(BitConverter.GetBytes(A_2[num10 + num6].ᜄ()), 0, array2, num12, num13);
							goto IL_0F9D;
						}
						case TiffType.LONG:
						case TiffType.IFD:
						{
							int num10;
							Buffer.BlockCopy(BitConverter.GetBytes(A_2[num10 + num6].ᜋ()), 0, array2, num12, num13);
							num4 = 4;
							continue;
						}
						case TiffType.RATIONAL:
						case TiffType.SRATIONAL:
						case TiffType.FLOAT:
						{
							int num10;
							Buffer.BlockCopy(BitConverter.GetBytes(A_2[num10 + num6].ᜇ()), 0, array2, num12, num13);
							num4 = 248;
							continue;
						}
						case TiffType.SBYTE:
						{
							int num10;
							array2[num12] = A_2[num10 + num6].ᜂ();
							num4 = 16;
							continue;
						}
						case TiffType.SSHORT:
						{
							int num10;
							Buffer.BlockCopy(BitConverter.GetBytes(A_2[num10 + num6].ᜄ()), 0, array2, num12, num13);
							num4 = 139;
							continue;
						}
						case TiffType.SLONG:
						{
							int num10;
							Buffer.BlockCopy(BitConverter.GetBytes(A_2[num10 + num6].ᜋ()), 0, array2, num12, num13);
							num4 = 173;
							continue;
						}
						case TiffType.DOUBLE:
						{
							int num10;
							Buffer.BlockCopy(BitConverter.GetBytes(A_2[num10 + num6].ᜁ()), 0, array2, num12, num13);
							num4 = 20;
							continue;
						}
						default:
							num4 = 121;
							continue;
						}
						break;
					}
					case 165:
						goto IL_207A;
					case 166:
						ᜣ.ᜅ = num2;
						ᜣ.ᜄ = ᜣ.ᜁ;
						num4 = 185;
						continue;
					case 167:
					{
						if (sprᜃ.ᜄ() != 65)
						{
							num4 = 117;
							continue;
						}
						num7 = -1;
						int num9 = 0;
						num4 = 149;
						continue;
					}
					case 168:
						num4 = 37;
						continue;
					case 169:
					{
						SampleFormat sampleFormat;
						if (sampleFormat >= SampleFormat.UINT)
						{
							num4 = 76;
							continue;
						}
						goto IL_227F;
					}
					case 170:
						goto IL_207A;
					case 171:
						goto IL_207A;
					case 172:
						goto IL_2004;
					case 173:
						goto IL_1F91;
					case 174:
						if ((A_0.ᜡ & TiffFlags.INSUBIFD) != TiffFlags.INSUBIFD)
						{
							num4 = 1;
							continue;
						}
						sprὋ.ᜁ(A_0, A_0.ᜮ, PdfNamedAction.b("\uf67f\uf181\ue183\uf285\uee87\ue389\ue98b\ue28d\uf48f", num), PdfNamedAction.b("ﭿ늁旅벅ꢇ\ud989\ue38bﲍ\ue28f\ueb91뢓뚕ﮗﮙ\uf29b\uf09d쾟횡蒣좥춧\ud9a9\ud8ab躭\ue3af잱횳ﾵﺷﺹ쾻", num), new object[] { A_0.ᜟ });
						flag = false;
						num4 = 108;
						continue;
					case 175:
						goto IL_0696;
					case 176:
						num4 = 244;
						continue;
					case 177:
						num4 = 184;
						continue;
					case 178:
						goto IL_207A;
					case 179:
						if (!sprᜃ.ᜁ())
						{
							num4 = 266;
							continue;
						}
						goto IL_210F;
					case 180:
						goto IL_207A;
					case 181:
						flag3 = true;
						num4 = 132;
						continue;
					case 182:
						flag3 = true;
						num4 = 154;
						continue;
					case 183:
						if (A_1 <= TiffTag.SMAXSAMPLEVALUE)
						{
							num4 = 146;
							continue;
						}
						num4 = 159;
						continue;
					case 184:
						if (!flag3)
						{
							num4 = 168;
							continue;
						}
						goto IL_092B;
					case 185:
						goto IL_207A;
					case 186:
					{
						if (num13 == 0)
						{
							num4 = 43;
							continue;
						}
						int num10 = 0;
						num4 = 25;
						continue;
					}
					case 187:
						if (planarConfig != PlanarConfig.CONTIG)
						{
							num4 = 148;
							continue;
						}
						goto IL_1241;
					case 188:
						goto IL_21B4;
					case 189:
						num4 = 12;
						continue;
					case 190:
						goto IL_125A;
					case 191:
						goto IL_207A;
					case 192:
						if (sprᜃ.ᜇ() != TiffTag.YCBCRSUBSAMPLING)
						{
							num4 = 133;
							continue;
						}
						goto IL_12B9;
					case 193:
						if (planarConfig != PlanarConfig.SEPARATE)
						{
							num4 = 182;
							continue;
						}
						goto IL_1241;
					case 194:
						flag3 = true;
						num4 = 226;
						continue;
					case 195:
						if (!spr\u1C31.ᜀ(ᜣ, ref num3, A_2))
						{
							num4 = 194;
							continue;
						}
						goto IL_207A;
					case 196:
						if (num2 == 0)
						{
							num4 = 140;
							continue;
						}
						ᜣ.ᜐ = num2;
						num4 = 35;
						continue;
					case 197:
						goto IL_1A76;
					case 198:
					{
						ᜣ.ᜭ++;
						spr៥[] array3 = sprὋ.ᜀ(ᜣ.ᜮ, ᜣ.ᜭ - 1, ᜣ.ᜭ);
						ᜣ.ᜮ = array3;
						num7 = ᜣ.ᜭ - 1;
						ᜣ.ᜮ[num7].ᜀ = sprᜃ;
						ᜣ.ᜮ[num7].ᜂ = null;
						ᜣ.ᜮ[num7].ᜁ = 0;
						num4 = 57;
						continue;
					}
					case 199:
						if (num7 == -1)
						{
							num4 = 198;
							continue;
						}
						goto IL_1CC0;
					case 200:
						goto IL_08B2;
					case 201:
						goto IL_207A;
					case 202:
						if (true)
						{
						}
						num4 = 233;
						continue;
					case 203:
						num4 = 88;
						continue;
					case 204:
						goto IL_2323;
					case 205:
						goto IL_207A;
					case 206:
						if (A_1 <= TiffTag.PAGENUMBER)
						{
							num4 = 232;
							continue;
						}
						num4 = 101;
						continue;
					case 207:
						goto IL_0C1E;
					case 208:
						if (ᜣ.ᜈ == 16)
						{
							num4 = 144;
							continue;
						}
						num4 = 252;
						continue;
					case 209:
						num4 = 147;
						continue;
					case 210:
						if (sprᜃ.ᜆ() == TiffType.ASCII)
						{
							num4 = 221;
							continue;
						}
						ᜣ.ᜮ[num7].ᜂ = new byte[num13 * ᜣ.ᜮ[num7].ᜁ];
						num4 = 179;
						continue;
					case 211:
						goto IL_210F;
					case 212:
						if (sprᜃ.ᜈ() != -1)
						{
							num4 = 247;
							continue;
						}
						goto IL_2351;
					case 213:
						goto IL_123C;
					case 214:
						if (fillOrder != FillOrder.LSB2MSB)
						{
							num4 = 234;
							continue;
						}
						goto IL_15DC;
					case 215:
						if (A_0.ᜠ != 0)
						{
							num4 = 227;
							continue;
						}
						sprὋ.ᜀ(A_0, A_0.ᜮ, A_0.ᜟ, PdfNamedAction.b("칿\ued81\uea83\uf585ﲇ\ueb89\ue28b\uea8d\uf18f\ue091\uf093뚕\uec97\uf399\uf09bﮝ肟햡춣슥\udca7슩貫햭肯쾱颳隵\udbb7햹튻좽ꖿ냁냃\ue6c5껇ꏉꃋꯍ", num), new object[] { num2 });
						num4 = 66;
						continue;
					case 216:
						goto IL_207A;
					case 217:
						num4 = 50;
						continue;
					case 218:
						switch (A_1)
						{
						case TiffTag.SUBFILETYPE:
							ᜣ.ᜇ = (FileType)A_2[0].ᜂ();
							num4 = 110;
							continue;
						case TiffTag.OSUBFILETYPE:
						case (TiffTag)260:
						case (TiffTag)261:
						case TiffTag.CELLWIDTH:
						case TiffTag.CELLLENGTH:
						case (TiffTag)267:
						case (TiffTag)268:
						case TiffTag.DOCUMENTNAME:
						case TiffTag.IMAGEDESCRIPTION:
						case TiffTag.MAKE:
						case TiffTag.MODEL:
						case TiffTag.STRIPOFFSETS:
						case (TiffTag)275:
						case (TiffTag)276:
						case TiffTag.STRIPBYTECOUNTS:
						case TiffTag.PAGENAME:
							goto IL_2323;
						case TiffTag.IMAGEWIDTH:
							ᜣ.ᜁ = A_2[0].ᜋ();
							num4 = 7;
							continue;
						case TiffTag.IMAGELENGTH:
							ᜣ.ᜂ = A_2[0].ᜋ();
							num4 = 77;
							continue;
						case TiffTag.BITSPERSAMPLE:
							ᜣ.ᜈ = A_2[0].ᜄ();
							num4 = 122;
							continue;
						case TiffTag.COMPRESSION:
							num3 = A_2[0].ᜋ() & 65535;
							compression = (Compression)num3;
							num4 = 90;
							continue;
						case TiffTag.PHOTOMETRIC:
							ᜣ.ᜋ = (Photometric)A_2[0].ᜋ();
							num4 = 163;
							continue;
						case TiffTag.THRESHHOLDING:
							ᜣ.ᜌ = (Threshold)A_2[0].ᜂ();
							num4 = 131;
							continue;
						case TiffTag.FILLORDER:
							num3 = A_2[0].ᜋ();
							fillOrder = (FillOrder)num3;
							num4 = 214;
							continue;
						case TiffTag.ORIENTATION:
						{
							num3 = A_2[0].ᜋ();
							Orientation orientation = (Orientation)num3;
							num4 = 128;
							continue;
						}
						case TiffTag.SAMPLESPERPIXEL:
							num3 = A_2[0].ᜋ();
							num4 = 161;
							continue;
						case TiffTag.ROWSPERSTRIP:
							num2 = A_2[0].ᜋ();
							num4 = 196;
							continue;
						case TiffTag.MINSAMPLEVALUE:
							ᜣ.ᜑ = A_2[0].ᜄ();
							num4 = 257;
							continue;
						case TiffTag.MAXSAMPLEVALUE:
							ᜣ.\u1712 = A_2[0].ᜄ();
							num4 = 70;
							continue;
						case TiffTag.XRESOLUTION:
							ᜣ.\u1715 = A_2[0].ᜇ();
							num4 = 10;
							continue;
						case TiffTag.YRESOLUTION:
							ᜣ.\u1716 = A_2[0].ᜇ();
							num4 = 5;
							continue;
						case TiffTag.PLANARCONFIG:
							num3 = A_2[0].ᜋ();
							planarConfig = (PlanarConfig)num3;
							num4 = 187;
							continue;
						case TiffTag.XPOSITION:
							ᜣ.\u1719 = A_2[0].ᜇ();
							num4 = 142;
							continue;
						case TiffTag.YPOSITION:
							ᜣ.\u171A = A_2[0].ᜇ();
							num4 = 238;
							continue;
						default:
							num4 = 39;
							continue;
						}
						break;
					case 219:
						if (ᜣ.ᜊ != compression)
						{
							num4 = 259;
							continue;
						}
						goto IL_207A;
					case 220:
						goto IL_207A;
					case 221:
					{
						int num10;
						string text2;
						sprὋ.ᜀ(out text2, A_2[num10++].ToString());
						ᜣ.ᜮ[num7].ᜂ = sprὋ.\u171E.GetBytes(text2);
						num4 = 80;
						continue;
					}
					case 222:
						num4 = 160;
						continue;
					case 223:
						num4 = 208;
						continue;
					case 224:
						goto IL_207A;
					case 225:
						goto IL_207A;
					case 226:
						goto IL_207A;
					case 227:
						flag4 = true;
						num4 = 67;
						continue;
					case 228:
						goto IL_06ED;
					case 229:
						goto IL_207A;
					case 230:
					{
						int num9;
						num7 = num9;
						ᜣ.ᜮ[num9].ᜂ = null;
						num4 = 64;
						continue;
					}
					case 231:
						num4 = 135;
						continue;
					case 232:
						num4 = 218;
						continue;
					case 233:
						goto IL_2323;
					case 234:
						num4 = 127;
						continue;
					case 235:
						ᜣ.\u171E = 1;
						num4 = 14;
						continue;
					case 236:
						if (num2 % 16 != 0)
						{
							num4 = 109;
							continue;
						}
						goto IL_09F0;
					case 237:
						ᜣ.ᜟ = new ExtraSample[1];
						ᜣ.ᜟ[0] = ExtraSample.ASSOCALPHA;
						num4 = 44;
						continue;
					case 238:
						goto IL_207A;
					case 239:
						num4 = 91;
						continue;
					case 240:
						goto IL_1F91;
					case 241:
						if (ᜣ.ᜏ - ᜣ.\u171E <= 1)
						{
							num4 = 222;
							continue;
						}
						num4 = 8;
						continue;
					case 242:
						goto IL_207A;
					case 243:
						if (ᜣ.ᜈ == 32)
						{
							num4 = 95;
							continue;
						}
						num4 = 153;
						continue;
					case 244:
						if (sprᜃ.ᜇ() != TiffTag.HALFTONEHINTS)
						{
							num4 = 157;
							continue;
						}
						goto IL_12B9;
					case 245:
						if (flag3)
						{
							num4 = 55;
							continue;
						}
						num4 = 126;
						continue;
					case 246:
						if (num3 > 0)
						{
							num4 = 51;
							continue;
						}
						goto IL_207A;
					case 247:
						num4 = 265;
						continue;
					case 248:
						goto IL_1F91;
					case 249:
						if (ᜣ.\u171E != 0)
						{
							num4 = 237;
							continue;
						}
						goto IL_207A;
					case 250:
						A_0.ᜯ = sprὋ.PostDecodeMethodType.pdmSwab64Bit;
						num4 = 24;
						continue;
					case 251:
						flag4 = true;
						num4 = 156;
						continue;
					case 252:
						if (ᜣ.ᜈ == 24)
						{
							num4 = 46;
							continue;
						}
						num4 = 243;
						continue;
					case 253:
						goto IL_2351;
					case 254:
					{
						ResUnit resUnit;
						if (ResUnit.CENTIMETER < resUnit)
						{
							num4 = 103;
							continue;
						}
						ᜣ.\u1717 = resUnit;
						num4 = 58;
						continue;
					}
					case 255:
					{
						ResUnit resUnit;
						if (resUnit >= ResUnit.NONE)
						{
							num4 = 143;
							continue;
						}
						goto IL_07CA;
					}
					case 256:
						num4 = 206;
						continue;
					case 257:
						goto IL_207A;
					case 258:
						goto IL_207A;
					case 259:
						A_0.ᜨ.ᜉ();
						A_0.ᜡ &= ~TiffFlags.CODERSETUP;
						num4 = 175;
						continue;
					case 260:
						goto IL_21B4;
					case 261:
						if (A_0.ᜠ != 0)
						{
							num4 = 251;
							continue;
						}
						sprὋ.ᜀ(A_0, A_0.ᜮ, A_0.ᜟ, PdfNamedAction.b("칿\ued81\uea83\uf585ﲇ\ueb89\ue28b\uea8d\uf18f\ue091\uf093뚕\uec97\uf399\uf09bﮝ肟캡솣좥쾧\udea9쒫躭쮯花즳骵颷\ud9b9펻킽뚿ꟁ뛃닅\ue8c7곉ꗋꋍ뗏", num), new object[] { num2 });
						num4 = 2;
						continue;
					case 262:
						goto IL_1F91;
					case 263:
						if (A_1 != TiffTag.SUBIFD)
						{
							num4 = 231;
							continue;
						}
						num4 = 174;
						continue;
					case 264:
						flag3 = true;
						num4 = 65;
						continue;
					case 265:
						if (sprᜃ.ᜈ() == -3)
						{
							num4 = 253;
							continue;
						}
						num4 = 53;
						continue;
					case 266:
						num4 = 137;
						continue;
					}
					break;
					IL_0696:
					flag = A_0.ᜀ(compression);
					num4 = 75;
					continue;
					IL_06ED:
					num4 = 83;
					continue;
					IL_07CA:
					flag3 = true;
					num4 = 68;
					continue;
					IL_08B2:
					num4 = 249;
					continue;
					IL_092B:
					num4 = 245;
					continue;
					IL_09F0:
					ᜣ.ᜅ = num2;
					A_0.ᜡ |= TiffFlags.ISTILED;
					num4 = 47;
					continue;
					IL_0C1E:
					num4 = 210;
					continue;
					IL_0D9D:
					num4 = 86;
					continue;
					IL_0F9D:
					num4 = 262;
					continue;
					IL_1241:
					ᜣ.\u1718 = planarConfig;
					num4 = 82;
					continue;
					IL_125A:
					num4 = 119;
					continue;
					IL_12B9:
					array2 = ᜣ.ᜮ[num7].ᜂ;
					num12 = 0;
					num6 = 0;
					num4 = 260;
					continue;
					IL_1463:
					num4 = 199;
					continue;
					IL_1488:
					num4 = 61;
					continue;
					IL_15DC:
					ᜣ.ᜍ = fillOrder;
					num4 = 242;
					continue;
					IL_16AD:
					num3 = num5;
					num11 = 0;
					num4 = 41;
					continue;
					IL_1A76:
					num4 = 38;
					continue;
					IL_1CC0:
					num13 = sprὋ.ᜀ(sprᜃ.ᜆ());
					num4 = 186;
					continue;
					IL_1F0B:
					flag3 = true;
					num4 = 171;
					continue;
					IL_1F91:
					num6++;
					num12 += num13;
					num4 = 188;
					continue;
					IL_2004:
					num4 = 150;
					continue;
					IL_2029:
					Array.Clear(array2, num12, num13);
					flag = false;
					num4 = 240;
					continue;
					IL_207A:
					num4 = 19;
					continue;
					IL_210F:
					num4 = 115;
					continue;
					IL_21B4:
					num4 = 13;
					continue;
					IL_227F:
					flag3 = true;
					num4 = 180;
					continue;
					IL_22A6:
					ᜣ.ᜄ = num2;
					A_0.ᜡ |= TiffFlags.ISTILED;
					num4 = 26;
					continue;
					IL_2323:
					sprᜃ = A_0.ᜁ(A_1, TiffType.NOTYPE);
					num4 = 31;
					continue;
					IL_2351:
					ᜣ.ᜮ[num7].ᜁ = 1;
					num4 = 59;
				}
			}
			IL_094A:
			sprὋ.ᜁ(A_0, A_0.ᜮ, PdfNamedAction.b("\uf67f\uf181\ue183\uf285\uee87\ue389\ue98b\ue28d\uf48f", num), PdfNamedAction.b("ﭿ늁旅벅ꢇ좉\ued8b\uea8d낏\ue491\uf593歹\ued97ﾙ벛\ue59d醟\udfa1蒣삥잧\ud8a9貫貭쮯肱즳钵颷캹\uddbb\ud9bd", num), new object[]
			{
				A_0.ᜟ,
				num3,
				A_0.ᜂ(A_1).ᜅ()
			});
			return false;
			IL_123C:
			sprὋ.ᜁ(A_0, A_0.ᜮ, PdfNamedAction.b("\uf67f\uf181\ue183\uf285\uee87\ue389\ue98b\ue28d\uf48f", num), PdfNamedAction.b("ﭿ늁旅벅ꢇ좉\ued8b\uea8d낏\ue491\uf593歹\ued97ﾙ벛\ue59d醟\udfa1蒣삥잧\ud8a9貫貭쮯肱즳钵颷캹\uddbb\ud9bd", num), new object[]
			{
				A_0.ᜟ,
				num2,
				A_0.ᜂ(A_1).ᜅ()
			});
			return false;
		}
		}
	}

	// Token: 0x06002DFF RID: 11775 RVA: 0x0024379C File Offset: 0x0024279C
	public virtual sprᨌ[] ᜀ(sprὋ A_0, TiffTag A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			sprᨌ[] array;
			for (;;)
			{
				spr\u23C0 ᜣ = A_0.ᜣ;
				array = null;
				int num2 = 58;
				for (;;)
				{
					sprᜃ sprᜃ;
					spr៥ spr៥;
					int num4;
					byte[] array2;
					int num5;
					byte[] array3;
					switch (num2)
					{
					case 0:
						if (sprᜃ.ᜇ() != TiffTag.DOTRANGE)
						{
							num2 = 102;
							continue;
						}
						goto IL_120B;
					case 1:
						goto IL_0486;
					case 2:
						goto IL_1387;
					case 3:
						if (sprᜃ.ᜆ() == TiffType.ASCII)
						{
							num2 = 91;
							continue;
						}
						goto IL_11EC;
					case 4:
						goto IL_0924;
					case 5:
						if (sprᜃ.ᜀ() != -2)
						{
							num2 = 116;
							continue;
						}
						goto IL_107F;
					case 6:
						if (spr៥.ᜂ[spr៥.ᜂ.Length - 1] == 0)
						{
							num2 = 89;
							continue;
						}
						goto IL_11EC;
					case 7:
						goto IL_13B1;
					case 8:
						goto IL_107F;
					case 9:
						if (sprᜃ.ᜀ() != -1)
						{
							num2 = 77;
							continue;
						}
						goto IL_107F;
					case 10:
						if (spr៥.ᜁ > 1)
						{
							num2 = 8;
							continue;
						}
						goto IL_120B;
					case 11:
						num2 = 30;
						continue;
					case 12:
						num2 = 49;
						continue;
					case 13:
						goto IL_04EE;
					case 14:
						return array;
					case 15:
						array = new sprᨌ[1];
						array[0].ᜀ(ᜣ.ᜩ);
						num2 = 105;
						continue;
					case 16:
						return array;
					case 17:
						goto IL_1387;
					case 18:
						goto IL_0886;
					case 19:
						return array;
					case 20:
						goto IL_051D;
					case 21:
						return array;
					case 22:
						array = new sprᨌ[2];
						num2 = 40;
						continue;
					case 23:
						return array;
					case 24:
						num2 = 88;
						continue;
					case 25:
						goto IL_1387;
					case 26:
						num2 = 69;
						continue;
					case 27:
						num2 = 0;
						continue;
					case 28:
						return array;
					case 29:
						if (sprᜃ.ᜇ() != TiffTag.PAGENUMBER)
						{
							num2 = 51;
							continue;
						}
						goto IL_120B;
					case 30:
						if (A_1 != TiffTag.TRANSFERFUNCTION)
						{
							num2 = 103;
							continue;
						}
						array = new sprᨌ[3];
						array[0].ᜀ(ᜣ.ᜪ[0]);
						num2 = 90;
						continue;
					case 31:
						num2 = 63;
						continue;
					case 32:
						num2 = 19;
						continue;
					case 33:
						return array;
					case 34:
						num2 = 42;
						continue;
					case 35:
						goto IL_1387;
					case 36:
						switch (A_1)
						{
						case TiffTag.YCBCRSUBSAMPLING:
							array = new sprᨌ[2];
							array[0].ᜀ(ᜣ.ᜧ[0]);
							array[1].ᜀ(ᜣ.ᜧ[1]);
							num2 = 78;
							continue;
						case TiffTag.YCBCRPOSITIONING:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.ᜨ);
							num2 = 33;
							continue;
						case TiffTag.REFERENCEBLACKWHITE:
							num2 = 81;
							continue;
						default:
							num2 = 24;
							continue;
						}
						break;
					case 37:
						return array;
					case 38:
						goto IL_0FA3;
					case 39:
						goto IL_0666;
					case 40:
						if (sprᜃ.ᜀ() == -3)
						{
							num2 = 48;
							continue;
						}
						array[0].ᜀ(spr៥.ᜁ);
						num2 = 55;
						continue;
					case 41:
					{
						int num3;
						if (num3 >= ᜣ.ᜭ)
						{
							num2 = 70;
							continue;
						}
						spr៥ = ᜣ.ᜮ[num3];
						num2 = 82;
						continue;
					}
					case 42:
						return array;
					case 43:
						goto IL_0A11;
					case 44:
						goto IL_0E12;
					case 45:
						num2 = 79;
						continue;
					case 46:
						array[0].ᜀ(ᜣ.\u171E == 1 && ᜣ.ᜟ[0] == ExtraSample.ASSOCALPHA);
						num2 = 57;
						continue;
					case 47:
						sprὋ.ᜁ(A_0, A_0.ᜮ, PdfNamedAction.b("\ude80힂첄솆쾈\udd8a쪌\uea8e\ue590햒ﲔ\uf296\uf598ﾚ", num), PdfNamedAction.b("婢뎂\uf884붆ꦈ슊\ue38c年\uf090ﾒﲔ\uf396릘\ue09a겜\ue29e햠슢스螦讨킪龬튮鎰鎲鶴\ud9b6횸쾺鶼첾듀돂뗄\ua8c6믈뿊\ua8ccꯎ\uf1d0뇒곔\uf7d6뫘듚맜뫞苠쫢", num), new object[]
						{
							A_0.ᜟ,
							sprὋ.ᜁ(A_1) ? PdfNamedAction.b("\uf180\uf082\ue084\uf286\ued88\ue48aꂌ", num) : "",
							(sprᜃ != null) ? sprᜃ.ᜅ() : PdfNamedAction.b("풀\ued82\uee84\ue986\ue688ﲊ\ue38c", num)
						});
						array = null;
						num2 = 23;
						continue;
					case 48:
						array[0].ᜀ(spr៥.ᜁ);
						num2 = 38;
						continue;
					case 49:
						if (sprᜃ.ᜇ() != TiffTag.YCBCRSUBSAMPLING)
						{
							num2 = 27;
							continue;
						}
						goto IL_120B;
					case 50:
						return array;
					case 51:
						num2 = 76;
						continue;
					case 52:
						goto IL_1387;
					case 53:
						goto IL_0DC5;
					case 54:
					{
						if (sprᜃ.ᜄ() != 65)
						{
							num2 = 44;
							continue;
						}
						array = null;
						int num3 = 0;
						num2 = 71;
						continue;
					}
					case 55:
						goto IL_0FA3;
					case 56:
						if (sprᜃ.ᜀ() != -3)
						{
							num2 = 68;
							continue;
						}
						goto IL_107F;
					case 57:
						goto IL_09D0;
					case 58:
						if (A_1 <= TiffTag.TRANSFERFUNCTION)
						{
							num2 = 120;
							continue;
						}
						num2 = 112;
						continue;
					case 59:
						goto IL_11EC;
					case 60:
						return array;
					case 61:
						goto IL_05AA;
					case 62:
						goto IL_13B1;
					case 63:
						goto IL_1377;
					case 64:
						goto IL_07AF;
					case 65:
					{
						TiffType tiffType;
						switch (tiffType)
						{
						case TiffType.BYTE:
						case TiffType.SBYTE:
						case TiffType.UNDEFINED:
							array[num4].ᜀ(array2[num5]);
							num2 = 125;
							continue;
						case TiffType.ASCII:
							goto IL_1377;
						case TiffType.SHORT:
						case TiffType.SSHORT:
							array[num4].ᜀ(BitConverter.ToInt16(array2, num5));
							num2 = 35;
							continue;
						case TiffType.LONG:
						case TiffType.SLONG:
						case TiffType.IFD:
							array[num4].ᜀ(BitConverter.ToInt32(array2, num5));
							num2 = 2;
							continue;
						case TiffType.RATIONAL:
						case TiffType.SRATIONAL:
						case TiffType.FLOAT:
							array[num4].ᜀ(BitConverter.ToSingle(array2, num5));
							num2 = 52;
							continue;
						case TiffType.DOUBLE:
							array[num4].ᜀ(BitConverter.ToDouble(array2, num5));
							num2 = 25;
							continue;
						default:
							num2 = 31;
							continue;
						}
						break;
					}
					case 66:
						goto IL_0980;
					case 67:
						num2 = 100;
						continue;
					case 68:
						num2 = 5;
						continue;
					case 69:
						if (sprᜃ.ᜁ())
						{
							num2 = 22;
							continue;
						}
						num2 = 97;
						continue;
					case 70:
						return array;
					case 71:
						goto IL_13F9;
					case 72:
						return array;
					case 73:
						goto IL_05D9;
					case 74:
						goto IL_0608;
					case 75:
						if (spr៥.ᜂ.Length > 0)
						{
							num2 = 101;
							continue;
						}
						goto IL_11EC;
					case 76:
						if (sprᜃ.ᜇ() != TiffTag.HALFTONEHINTS)
						{
							num2 = 12;
							continue;
						}
						goto IL_120B;
					case 77:
						num2 = 56;
						continue;
					case 78:
						return array;
					case 79:
						switch (A_1)
						{
						case TiffTag.RESOLUTIONUNIT:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.\u1717);
							num2 = 117;
							continue;
						case TiffTag.PAGENUMBER:
							array = new sprᨌ[2];
							array[0].ᜀ(ᜣ.\u171B[0]);
							array[1].ᜀ(ᜣ.\u171B[1]);
							num2 = 18;
							continue;
						default:
							num2 = 11;
							continue;
						}
						break;
					case 80:
						goto IL_054C;
					case 81:
						if (ᜣ.ᜩ != null)
						{
							num2 = 15;
							continue;
						}
						return array;
					case 82:
					{
						if (spr៥.ᜀ.ᜇ() == A_1)
						{
							num2 = 26;
							continue;
						}
						int num3;
						num3++;
						num2 = 110;
						continue;
					}
					case 83:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_13F7;
						default:
							goto IL_0A85;
						}
						break;
					case 84:
						goto IL_0751;
					case 85:
						goto IL_0A40;
					case 86:
						goto IL_057B;
					case 87:
						return array;
					case 88:
						switch (A_1)
						{
						case TiffTag.MATTEING:
							array = new sprᨌ[1];
							num2 = 46;
							continue;
						case TiffTag.DATATYPE:
						{
							SampleFormat ᜉ = ᜣ.ᜉ;
							num2 = 93;
							continue;
						}
						case TiffTag.IMAGEDEPTH:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.ᜃ);
							num2 = 16;
							continue;
						case TiffTag.TILEDEPTH:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.ᜆ);
							num2 = 21;
							continue;
						default:
							num2 = 67;
							continue;
						}
						break;
					case 89:
						array3 = new byte[Math.Max(spr៥.ᜂ.Length - 1, 0)];
						Buffer.BlockCopy(spr៥.ᜂ, 0, array3, 0, array3.Length);
						num2 = 59;
						continue;
					case 90:
						if (ᜣ.ᜏ - ᜣ.\u171E > 1)
						{
							num2 = 92;
							continue;
						}
						return array;
					case 91:
						num2 = 75;
						continue;
					case 92:
						array[1].ᜀ(ᜣ.ᜪ[1]);
						array[2].ᜀ(ᜣ.ᜪ[2]);
						num2 = 95;
						continue;
					case 93:
					{
						SampleFormat ᜉ;
						switch (ᜉ)
						{
						case SampleFormat.UINT:
							array = new sprᨌ[1];
							array[0].ᜀ(2);
							num2 = 87;
							continue;
						case SampleFormat.INT:
							array = new sprᨌ[1];
							array[0].ᜀ(1);
							num2 = 37;
							continue;
						case SampleFormat.IEEEFP:
							array = new sprᨌ[1];
							array[0].ᜀ(3);
							num2 = 60;
							continue;
						case SampleFormat.VOID:
							array = new sprᨌ[1];
							array[0].ᜀ(0);
							num2 = 14;
							continue;
						default:
							num2 = 32;
							continue;
						}
						break;
					}
					case 94:
						num2 = 9;
						continue;
					case 95:
						return array;
					case 96:
						return array;
					case 97:
						if (sprᜃ.ᜆ() != TiffType.ASCII)
						{
							num2 = 94;
							continue;
						}
						goto IL_107F;
					case 98:
						goto IL_07DE;
					case 99:
						num2 = 54;
						continue;
					case 100:
						goto IL_0DC5;
					case 101:
						num2 = 6;
						continue;
					case 102:
						array = new sprᨌ[1];
						array3 = spr៥.ᜂ;
						num2 = 3;
						continue;
					case 103:
						num2 = 53;
						continue;
					case 104:
						return array;
					case 105:
						return array;
					case 106:
						goto IL_080D;
					case 107:
						goto IL_0780;
					case 108:
						goto IL_0956;
					case 109:
					{
						if (num4 >= spr៥.ᜁ)
						{
							num2 = 34;
							continue;
						}
						TiffType tiffType = sprᜃ.ᜆ();
						num2 = 65;
						continue;
					}
					case 110:
						goto IL_13F7;
					case 111:
						goto IL_08D0;
					case 112:
						switch (A_1)
						{
						case TiffTag.COLORMAP:
							array = new sprᨌ[3];
							array[0].ᜀ(ᜣ.\u171C[0]);
							array[1].ᜀ(ᜣ.\u171C[1]);
							array[2].ᜀ(ᜣ.\u171C[2]);
							num2 = 4;
							continue;
						case TiffTag.HALFTONEHINTS:
							array = new sprᨌ[2];
							array[0].ᜀ(ᜣ.\u171D[0]);
							array[1].ᜀ(ᜣ.\u171D[1]);
							num2 = 111;
							continue;
						case TiffTag.TILEWIDTH:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.ᜄ);
							num2 = 85;
							continue;
						case TiffTag.TILELENGTH:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.ᜅ);
							num2 = 83;
							continue;
						case TiffTag.TILEOFFSETS:
							goto IL_0931;
						case TiffTag.TILEBYTECOUNTS:
							goto IL_095B;
						case TiffTag.BADFAXLINES:
						case TiffTag.CLEANFAXDATA:
						case TiffTag.CONSECUTIVEBADFAXLINES:
						case (TiffTag)329:
						case (TiffTag)331:
						case TiffTag.INKSET:
						case TiffTag.NUMBEROFINKS:
						case (TiffTag)335:
						case TiffTag.DOTRANGE:
						case TiffTag.TARGETPRINTER:
							goto IL_0DC5;
						case TiffTag.SUBIFD:
							array = new sprᨌ[2];
							array[0].ᜀ(ᜣ.ᜥ);
							array[1].ᜀ(ᜣ.ᜦ);
							num2 = 104;
							continue;
						case TiffTag.INKNAMES:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.ᜬ);
							num2 = 28;
							continue;
						case TiffTag.EXTRASAMPLES:
							array = new sprᨌ[2];
							array[0].ᜀ(ᜣ.\u171E);
							array[1].ᜀ(ᜣ.ᜟ);
							num2 = 43;
							continue;
						case TiffTag.SAMPLEFORMAT:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.ᜉ);
							num2 = 72;
							continue;
						case TiffTag.SMINSAMPLEVALUE:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.\u1713);
							num2 = 123;
							continue;
						case TiffTag.SMAXSAMPLEVALUE:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.\u1714);
							num2 = 115;
							continue;
						default:
							num2 = 119;
							continue;
						}
						break;
					case 113:
						if (sprᜃ != null)
						{
							num2 = 99;
							continue;
						}
						goto IL_0E12;
					case 114:
						goto IL_0695;
					case 115:
						goto IL_0722;
					case 116:
						num2 = 10;
						continue;
					case 117:
						goto IL_083C;
					case 118:
						switch (A_1)
						{
						case TiffTag.SUBFILETYPE:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.ᜇ);
							num2 = 1;
							continue;
						case TiffTag.OSUBFILETYPE:
						case (TiffTag)260:
						case (TiffTag)261:
						case TiffTag.CELLWIDTH:
						case TiffTag.CELLLENGTH:
						case (TiffTag)267:
						case (TiffTag)268:
						case TiffTag.DOCUMENTNAME:
						case TiffTag.IMAGEDESCRIPTION:
						case TiffTag.MAKE:
						case TiffTag.MODEL:
						case (TiffTag)275:
						case (TiffTag)276:
						case TiffTag.PAGENAME:
							goto IL_0DC5;
						case TiffTag.IMAGEWIDTH:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.ᜁ);
							num2 = 124;
							continue;
						case TiffTag.IMAGELENGTH:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.ᜂ);
							num2 = 13;
							continue;
						case TiffTag.BITSPERSAMPLE:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.ᜈ);
							num2 = 20;
							continue;
						case TiffTag.COMPRESSION:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.ᜊ);
							num2 = 80;
							continue;
						case TiffTag.PHOTOMETRIC:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.ᜋ);
							num2 = 86;
							continue;
						case TiffTag.THRESHHOLDING:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.ᜌ);
							num2 = 61;
							continue;
						case TiffTag.FILLORDER:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.ᜍ);
							num2 = 73;
							continue;
						case TiffTag.STRIPOFFSETS:
							goto IL_0931;
						case TiffTag.ORIENTATION:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.ᜎ);
							num2 = 74;
							continue;
						case TiffTag.SAMPLESPERPIXEL:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.ᜏ);
							num2 = 122;
							continue;
						case TiffTag.ROWSPERSTRIP:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.ᜐ);
							num2 = 39;
							continue;
						case TiffTag.STRIPBYTECOUNTS:
							goto IL_095B;
						case TiffTag.MINSAMPLEVALUE:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.ᜑ);
							num2 = 114;
							continue;
						case TiffTag.MAXSAMPLEVALUE:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.\u1712);
							num2 = 121;
							continue;
						case TiffTag.XRESOLUTION:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.\u1715);
							num2 = 84;
							continue;
						case TiffTag.YRESOLUTION:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.\u1716);
							num2 = 107;
							continue;
						case TiffTag.PLANARCONFIG:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.\u1718);
							num2 = 64;
							continue;
						case TiffTag.XPOSITION:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.\u1719);
							num2 = 98;
							continue;
						case TiffTag.YPOSITION:
							array = new sprᨌ[1];
							array[0].ᜀ(ᜣ.\u171A);
							num2 = 106;
							continue;
						default:
							num2 = 45;
							continue;
						}
						break;
					case 119:
						num2 = 36;
						continue;
					case 120:
						num2 = 118;
						continue;
					case 121:
						goto IL_06C4;
					case 122:
						goto IL_0637;
					case 123:
						goto IL_06F3;
					case 124:
						goto IL_04BF;
					case 125:
						goto IL_1387;
					}
					break;
					IL_0931:
					array = new sprᨌ[1];
					array[0].ᜀ(ᜣ.ᜢ);
					num2 = 108;
					continue;
					IL_095B:
					array = new sprᨌ[1];
					array[0].ᜀ(ᜣ.ᜣ);
					num2 = 66;
					continue;
					IL_0DC5:
					sprᜃ = A_0.ᜁ(A_1, TiffType.NOTYPE);
					num2 = 113;
					continue;
					IL_0E12:
					num2 = 47;
					continue;
					IL_0FA3:
					array[1].ᜀ(spr៥.ᜂ);
					num2 = 96;
					continue;
					IL_107F:
					num2 = 29;
					continue;
					IL_11EC:
					array[0].ᜀ(array3);
					num2 = 50;
					continue;
					IL_120B:
					array = new sprᨌ[spr៥.ᜁ];
					array2 = spr៥.ᜂ;
					num5 = 0;
					num4 = 0;
					num2 = 7;
					continue;
					IL_1377:
					array = null;
					num2 = 17;
					continue;
					IL_1387:
					num4++;
					num5 += sprὋ.ᜀ(spr៥.ᜀ.ᜆ());
					num2 = 62;
					continue;
					IL_13B1:
					num2 = 109;
					continue;
					IL_13F9:
					num2 = 41;
					continue;
					IL_13F7:
					goto IL_13F9;
				}
			}
			IL_0486:
			IL_04BF:
			IL_04EE:
			IL_051D:
			IL_054C:
			IL_057B:
			IL_05AA:
			IL_05D9:
			IL_0608:
			IL_0637:
			IL_0666:
			IL_0695:
			IL_06C4:
			IL_06F3:
			IL_0722:
			IL_0751:
			IL_0780:
			IL_07AF:
			IL_07DE:
			IL_080D:
			IL_083C:
			IL_0886:
			IL_08D0:
			return array;
			IL_0924:
			if (true)
			{
			}
			IL_0956:
			IL_0980:
			IL_09D0:
			IL_0A11:
			IL_0A40:
			return array;
			IL_0A85:
			if (false)
			{
			}
			return array;
		}
		}
	}

	// Token: 0x06002E00 RID: 11776 RVA: 0x00244BCC File Offset: 0x00243BCC
	public virtual void ᜀ(sprὋ A_0, Stream A_1, TiffPrintFlags A_2)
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
	}

	// Token: 0x06002E01 RID: 11777 RVA: 0x00244C08 File Offset: 0x00243C08
	private static bool ᜀ(spr\u23C0 A_0, ref int A_1, sprᨌ[] A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				A_1 = A_2[0].ᜋ();
				int num = 3;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						if (A_1 > 0)
						{
							num = 13;
							continue;
						}
						goto IL_01EC;
					case 1:
						if (num2 >= A_1)
						{
							num = 14;
							continue;
						}
						if (true)
						{
						}
						num = 17;
						continue;
					case 2:
					{
						int num3;
						if (num3 >= (int)A_0.\u171E)
						{
							num = 7;
							continue;
						}
						byte[] array;
						A_0.ᜟ[num3] = (ExtraSample)array[num3];
						num3++;
						num = 5;
						continue;
					}
					case 3:
					{
						if (A_1 > (int)A_0.ᜏ)
						{
							num = 12;
							continue;
						}
						byte[] array = A_2[1].ᜉ();
						num = 0;
						continue;
					}
					case 4:
						goto IL_01AE;
					case 5:
						goto IL_0145;
					case 6:
					{
						byte[] array;
						short num4 = BitConverter.ToInt16(array, num2);
						num = 10;
						continue;
					}
					case 7:
						return true;
					case 8:
					{
						byte[] array;
						if (array == null)
						{
							num = 19;
							continue;
						}
						goto IL_01EC;
					}
					case 9:
						num = 16;
						continue;
					case 10:
					{
						short num4;
						if (num4 == 999)
						{
							num = 11;
							continue;
						}
						goto IL_00A0;
					}
					case 11:
					{
						byte[] array;
						array[num2] = 2;
						num = 18;
						continue;
					}
					case 12:
						return false;
					case 13:
						num = 8;
						continue;
					case 14:
					{
						A_0.\u171E = (short)A_1;
						A_0.ᜟ = new ExtraSample[(int)A_0.\u171E];
						int num3 = 0;
						num = 15;
						continue;
					}
					case 15:
						goto IL_0145;
					case 16:
						if (num2 < A_1 - 1)
						{
							num = 6;
							continue;
						}
						return false;
					case 17:
					{
						byte[] array;
						if (array[num2] > 2)
						{
							num = 9;
							continue;
						}
						goto IL_00A0;
					}
					case 18:
						goto IL_00A0;
					case 19:
						return false;
					case 20:
						goto IL_01AE;
					}
					break;
					IL_00A0:
					num2++;
					num = 20;
					continue;
					IL_0145:
					num = 2;
					continue;
					IL_01AE:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return true;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					IL_01EC:
					num2 = 0;
					num = 4;
				}
			}
			return false;
		}
	}

	// Token: 0x06002E02 RID: 11778 RVA: 0x00244E7C File Offset: 0x00243E7C
	private static int ᜀ(sprὋ A_0, int A_1, string A_2)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			short num2;
			int num4;
			for (;;)
			{
				bool flag = false;
				num2 = A_0.ᜣ.ᜏ;
				int num3 = 10;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_00A7;
					case 1:
						flag = true;
						num3 = 2;
						continue;
					case 2:
						goto IL_00A7;
					case 3:
						goto IL_00E2;
					case 4:
						goto IL_0089;
					case 5:
						IL_014B:
						goto IL_0160;
					case 6:
						if (!flag)
						{
							num3 = 8;
							continue;
						}
						goto IL_01AF;
					case 7:
						num4++;
						num2 -= 1;
						num3 = 4;
						continue;
					case 8:
						goto IL_0100;
					case 9:
						if (A_2[num4] == '\0')
						{
							num3 = 0;
							continue;
						}
						num3 = 11;
						continue;
					case 10:
						if (A_1 > 0)
						{
							num3 = 12;
							continue;
						}
						goto IL_01AF;
					case 11:
						if (num4 >= A_1)
						{
							num3 = 1;
							continue;
						}
						num4++;
						num3 = 5;
						continue;
					case 12:
						num4 = 0;
						num3 = 15;
						continue;
					case 13:
						if (!flag)
						{
							num3 = 7;
							continue;
						}
						goto IL_00E2;
					case 14:
						if (num2 <= 0)
						{
							num3 = 3;
							continue;
						}
						goto IL_0160;
					case 15:
						goto IL_0089;
					}
					break;
					IL_0089:
					num3 = 14;
					continue;
					IL_00A7:
					num3 = 13;
					continue;
					IL_00E2:
					num3 = 6;
					continue;
					IL_0160:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_014B;
					default:
						if (false)
						{
						}
						num3 = 9;
						break;
					}
				}
			}
			IL_0100:
			if (true)
			{
			}
			return num4;
			IL_01AF:
			sprὋ.ᜁ(A_0, A_0.ᜮ, PdfNamedAction.b("\ud98c욎힐햒요\uf296\ued98\udd9a\uf49c爵춠잢", num), PdfNamedAction.b("\uf68c뾎\uec90ꦒ떔\ude96\uf798\ued9aﲜ\uf39e좠잢薤\ueea6잨삪\ue3ac캮\udcb0횲운鞶쾸\udaba톼쪾꓀\uf8c2\ue5c4ꋆ뇈믊\ua8cc곎ꗐ뫒믔냖律ꃚ\uecdcꋞ쇠跢蓤諦賨飪쇬쿮韰鳲胴駶鷸\udbfa蛼췾簀", num), new object[]
			{
				A_0.ᜟ,
				A_0.ᜣ.ᜏ,
				(int)(A_0.ᜣ.ᜏ - num2)
			});
			return 0;
		}
		}
	}

	// Token: 0x06002E03 RID: 11779 RVA: 0x002450A0 File Offset: 0x002440A0
	private static void ᜀ(out string A_0, string A_1, int A_2)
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
		A_0 = A_1.Substring(0, A_2);
	}

	// Token: 0x04002460 RID: 9312
	private const short ᜀ = 0;

	// Token: 0x04002461 RID: 9313
	private const short ᜁ = 1;

	// Token: 0x04002462 RID: 9314
	private const short ᜂ = 2;

	// Token: 0x04002463 RID: 9315
	private const short ᜃ = 3;
}
