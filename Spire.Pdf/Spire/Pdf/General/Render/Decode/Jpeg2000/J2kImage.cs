using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Color;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.codestream.reader;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.decoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.entropy.decoder;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.fileformat.reader;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image.invcomptransf;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.io;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.quantization.dequantizer;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.roi;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.wavelet.synthesis;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000
{
	// Token: 0x02000ED6 RID: 3798
	public class J2kImage
	{
		// Token: 0x06006EE2 RID: 28386 RVA: 0x005A0294 File Offset: 0x0059F294
		public static Image FromFile(string filename)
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
			Stream stream = new FileStream(filename, FileMode.Open, FileAccess.Read);
			Image image = J2kImage.FromStream(stream);
			stream.Close();
			return image;
		}

		// Token: 0x06006EE3 RID: 28387 RVA: 0x005A02E8 File Offset: 0x0059F2E8
		public static Image FromBytes(byte[] j2kdata)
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
			return J2kImage.FromStream(new MemoryStream(j2kdata));
		}

		// Token: 0x06006EE4 RID: 28388 RVA: 0x005A0330 File Offset: 0x0059F330
		public static Image FromStream(Stream stream)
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
			return J2kImage.FromStream(stream, false);
		}

		// Token: 0x06006EE5 RID: 28389 RVA: 0x005A0374 File Offset: 0x0059F374
		public static Image FromStream(Stream stream, bool invertColor)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				BlkImgDataSrc blkImgDataSrc;
				int numComps;
				PixelFormat pixelFormat;
				byte[] array10;
				for (;;)
				{
					RandomAccessIO randomAccessIO = new ISRandomAccessIO(stream);
					ParameterList defaultParameterList = J2kImage.GetDefaultParameterList(J2kImage.ᜀ);
					ParameterList parameterList = new ParameterList(defaultParameterList);
					FileFormatReader fileFormatReader = new FileFormatReader(randomAccessIO);
					fileFormatReader.readFileFormat();
					int num2 = 22;
					for (;;)
					{
						int num3;
						int num5;
						int[] array2;
						InvCompTransf invCompTransf;
						Coord numTiles;
						int num7;
						int num8;
						int num12;
						int num13;
						HeaderInfo headerInfo;
						HeaderDecoder headerDecoder;
						int num14;
						int numComps2;
						int[] array7;
						DecoderSpecs decoderSpecs;
						int num24;
						BlkImgDataSrc blkImgDataSrc5;
						switch (num2)
						{
						case 0:
						{
							if (num3 < 0)
							{
								num2 = 24;
								continue;
							}
							DataBlkInt[] array;
							array[num3].ulx = 0;
							int num4;
							array[num3].uly = num4;
							int tileCompWidth;
							array[num3].w = tileCompWidth;
							array[num3].h = 1;
							num2 = 28;
							continue;
						}
						case 1:
							goto IL_0B39;
						case 2:
						{
							if (num5 < 0)
							{
								num2 = 6;
								continue;
							}
							DataBlkInt[] array;
							int tileCompWidth;
							array2[num5] = array[num5].offset + tileCompWidth - 1;
							num5--;
							num2 = 34;
							continue;
						}
						case 3:
							blkImgDataSrc = invCompTransf;
							num2 = 32;
							continue;
						case 4:
							goto IL_0319;
						case 5:
						{
							int num6;
							if (num6 >= numTiles.x)
							{
								num2 = 48;
								continue;
							}
							try
							{
								blkImgDataSrc.setTile(num6, num7);
								goto IL_0C3C;
							}
							catch
							{
								goto IL_0C3C;
							}
							goto IL_0CE8;
							IL_0C3C:
							int tileCompHeight = blkImgDataSrc.getTileCompHeight(num8, 0);
							int tileCompWidth = blkImgDataSrc.getTileCompWidth(num8, 0);
							int num9 = blkImgDataSrc.getCompULX(0) - (int)Math.Ceiling((double)blkImgDataSrc.ImgULX / (double)blkImgDataSrc.getCompSubsX(0));
							int num10 = blkImgDataSrc.getCompULY(0) - (int)Math.Ceiling((double)blkImgDataSrc.ImgULY / (double)blkImgDataSrc.getCompSubsY(0));
							DataBlkInt[] array = new DataBlkInt[numComps];
							int[] array3 = new int[numComps];
							int[] array4 = new int[numComps];
							int[] array5 = new int[numComps];
							int num11 = 0;
							num2 = 20;
							continue;
						}
						case 6:
						{
							int tileCompWidth;
							byte[] array6 = new byte[tileCompWidth * num12];
							num2 = 37;
							continue;
						}
						case 7:
							goto IL_0A02;
						case 8:
							goto IL_02A3;
						case 9:
						{
							int num4;
							int tileCompHeight;
							if (num4 >= tileCompHeight)
							{
								num2 = 14;
								continue;
							}
							goto IL_0B7F;
						}
						case 10:
							num2 = 17;
							continue;
						case 11:
							goto IL_0B51;
						case 12:
							randomAccessIO.seek(fileFormatReader.FirstCodeStreamPos);
							num2 = 15;
							continue;
						case 13:
							num13 = 3;
							goto IL_0B96;
						case 14:
						{
							int num6;
							num6++;
							num8++;
							num2 = 18;
							continue;
						}
						case 15:
							goto IL_0911;
						case 16:
							try
							{
								headerDecoder = new HeaderDecoder(randomAccessIO, parameterList, headerInfo);
								goto IL_0A7B;
							}
							catch (EndOfStreamException ex)
							{
								throw new ApplicationException(PdfNamedAction.b("쮇\ue589\ue88b\ueb8d\ue38f\ue691\ue693\uf395聯\uf799벛\uea9d쾟춡蒣향삧얩\udeab\udaad邯\uddb1욳隵\udab7\udbb9\ud8bb麽\ua8bfꟁꗃꋅ귇룉\ue0cb\ueecdꗏ병뗓듕듗뿙ﳛꫝ迟싡胣菥诧藩裫语\udeef", num), ex);
							}
							goto IL_09EF;
						case 17:
							if (parameterList.getParameter(PdfNamedAction.b("\ue687\ue589\uef8b\ue18dﲏ\ufd91\ue693\ue595\ue897ﮙﾛﮝ", num)).Equals(PdfNamedAction.b("\ue787\uec89\uea8b", num)))
							{
								num2 = 43;
								continue;
							}
							goto IL_07EE;
						case 18:
							goto IL_0976;
						case 19:
							goto IL_09A1;
						case 20:
							goto IL_02A3;
						case 21:
							if (num14 >= numComps2)
							{
								num2 = 26;
								continue;
							}
							array7[num14] = headerDecoder.getOriginalBitDepth(num14);
							num14++;
							num2 = 19;
							continue;
						case 22:
							if (fileFormatReader.JP2FFUsed)
							{
								num2 = 12;
								continue;
							}
							goto IL_0911;
						case 23:
							goto IL_09A1;
						case 24:
							goto IL_0D14;
						case 25:
							if (true)
							{
							}
							goto IL_0378;
						case 26:
						{
							BitstreamReaderAgent bitstreamReaderAgent;
							try
							{
								bitstreamReaderAgent = BitstreamReaderAgent.createInstance(randomAccessIO, headerDecoder, parameterList, decoderSpecs, false, headerInfo);
								goto IL_0B56;
							}
							catch (IOException ex2)
							{
								throw new ApplicationException(PdfNamedAction.b("춇\uf889ﺋ\ue18d\ue28f늑\ue393ﺕ\uf197\uf699鍊뺝튟잡얣슥솧쒩쮫躭튯\udbb1삳隵쮷캹캻\udbbdꆿ꿁\ue4c3껅귇ꯉ\ua8cbꯍꋏ\uf2d1믓ꓕ\uf8d7\uaad9뷛곝鏟诡諣臥죧髩跫跭鯯韱胳藵훷", num), ex2);
							}
							catch (ArgumentException ex3)
							{
								throw new ApplicationException(PdfNamedAction.b("쮇\ueb89\ue28b\ue08dﾏ\ue691뒓ﾕ\uf697\ue999\ue89bﾝ캟횡춣장\udca7쾩貫청\ud9af욱钳억첷좹\ud9bb\udfbd궿\ue2c1뛃ꏅ꧇껉꧋볍ﻏ", num), ex3);
							}
							goto IL_0252;
							try
							{
								IL_0B56:
								EntropyDecoder entropyDecoder = headerDecoder.createEntropyDecoder(bitstreamReaderAgent, parameterList);
								goto IL_01BC;
							}
							catch (ArgumentException ex4)
							{
								throw new ApplicationException(PdfNamedAction.b("쮇\ueb89\ue28b\ue08dﾏ\ue691뒓ﾕ\uf697\ue999\ue89bﾝ캟횡춣장\udca7쾩貫쮭\udeaf욱욳\ud9b5좷쎹鲻\udabdꖿꇁꯃꋅ귇룉\ue2cb", num), ex4);
							}
							goto IL_0B7F;
							try
							{
								IL_01BC:
								EntropyDecoder entropyDecoder;
								ROIDeScaler roideScaler = headerDecoder.createROIDeScaler(entropyDecoder, parameterList, decoderSpecs);
								goto IL_02C9;
							}
							catch (ArgumentException ex5)
							{
								throw new ApplicationException(PdfNamedAction.b("쮇\ueb89\ue28b\ue08dﾏ\ue691뒓ﾕ\uf697\ue999\ue89bﾝ캟횡춣장\udca7쾩貫\udcad\udfaf\udbb1钳튵\uddb7鞹쾻\uddbdꆿ껁ꇃ듅\ue6c7", num), ex5);
							}
							goto IL_01E7;
							try
							{
								IL_02C9:
								ROIDeScaler roideScaler;
								Dequantizer dequantizer = headerDecoder.createDequantizer(roideScaler, array7, decoderSpecs);
								goto IL_0350;
							}
							catch (ArgumentException ex6)
							{
								throw new ApplicationException(PdfNamedAction.b("쮇\ueb89\ue28b\ue08dﾏ\ue691뒓ﾕ\uf697\ue999\ue89bﾝ캟횡춣장\udca7쾩貫쪭햯쎱솳ힵ횷캹햻쒽ꖿ냁\ueac3", num), ex6);
							}
							goto IL_02F2;
							InverseWT inverseWT;
							try
							{
								IL_0350:
								Dequantizer dequantizer;
								inverseWT = InverseWT.createInstance(dequantizer, decoderSpecs);
								goto IL_08BF;
							}
							catch (ArgumentException ex7)
							{
								throw new ApplicationException(PdfNamedAction.b("쮇\ueb89\ue28b\ue08dﾏ\ue691뒓ﾕ\uf697\ue999\ue89bﾝ캟횡춣장\udca7쾩貫잭\udeaf쒱톳쒵쮷\udfb9鲻즽ꆿ듁ꇃ\uaac5귇뻉\ueccb뫍ꋏ돑뫓ꗕ뻗뗙껛돝컟", num), ex7);
							}
							goto IL_0378;
							IL_08BF:
							int imgRes = bitstreamReaderAgent.ImgRes;
							inverseWT.ImgResLevel = imgRes;
							ImgDataConverter imgDataConverter = new ImgDataConverter(inverseWT, 0);
							invCompTransf = new InvCompTransf(imgDataConverter, decoderSpecs, array7, parameterList);
							num2 = 50;
							continue;
						}
						case 27:
							goto IL_0C17;
						case 28:
							try
							{
								DataBlkInt[] array;
								blkImgDataSrc.getInternCompData(array[num3], num3);
								goto IL_0252;
							}
							catch
							{
								goto IL_0252;
							}
							goto IL_0D14;
						case 29:
						{
							if (num7 >= numTiles.y)
							{
								num2 = 35;
								continue;
							}
							int num6 = 0;
							num2 = 40;
							continue;
						}
						case 30:
							goto IL_0141;
						case 31:
							goto IL_01E7;
						case 32:
							goto IL_0AB7;
						case 33:
							num2 = 1;
							continue;
						case 34:
							goto IL_0C17;
						case 35:
						{
							int num15 = numComps;
							num2 = 36;
							continue;
						}
						case 36:
						{
							int num15;
							switch (num15)
							{
							case 1:
								goto IL_09EF;
							case 2:
								goto IL_0D34;
							case 3:
								pixelFormat = PixelFormat.Format24bppRgb;
								num2 = 11;
								continue;
							case 4:
								pixelFormat = PixelFormat.Format32bppArgb;
								num2 = 4;
								continue;
							default:
								num2 = 33;
								continue;
							}
							break;
						}
						case 37:
						{
							byte[] array6;
							try
							{
								for (;;)
								{
									int tileCompWidth;
									int num16 = tileCompWidth - 1;
									num2 = 5;
									for (;;)
									{
										int num21;
										int[] array9;
										switch (num2)
										{
										case 0:
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_0536;
											default:
											{
												if (false)
												{
												}
												double num17 = 0.0;
												double num18 = 0.0;
												double num19 = 0.0;
												int num20;
												J2kImage.ᜀ((double)array6[num20 + 3] / 255.0, (double)array6[num20 + 2] / 255.0, (double)array6[num20 + 1] / 255.0, (double)array6[num20] / 255.0, out num17, out num18, out num19);
												num17 = num17 * 255.0 + 0.5;
												num18 = num18 * 255.0 + 0.5;
												num19 = num19 * 255.0 + 0.5;
												array6[num20] = (byte)num19;
												array6[num20 + 1] = (byte)num18;
												array6[num20 + 2] = (byte)num17;
												array6[num20 + 3] = byte.MaxValue;
												num2 = 17;
												continue;
											}
											}
											break;
										case 1:
											goto IL_0718;
										case 2:
											goto IL_063D;
										case 3:
											goto IL_0718;
										case 4:
											goto IL_07BB;
										case 5:
											goto IL_04CB;
										case 6:
										{
											if (num21 < 0)
											{
												num2 = 19;
												continue;
											}
											int[] array8 = array9;
											int num22 = num21;
											DataBlkInt[] array;
											int[] data_array = array[num21].data_array;
											int num15 = array2[num21]--;
											int[] array3;
											int[] array5;
											array8[num22] = (data_array[num15] >> (array5[num21] & 31)) + array3[num21];
											num2 = 7;
											continue;
										}
										case 7:
											goto IL_0536;
										case 8:
											if (invertColor)
											{
												num2 = 0;
												continue;
											}
											goto IL_0718;
										case 9:
											if (blkImgDataSrc.getNomRangeBits(num21) != 8)
											{
												num2 = 12;
												continue;
											}
											goto IL_0447;
										case 10:
											num2 = 4;
											continue;
										case 11:
											if (num16 < 0)
											{
												num2 = 10;
												continue;
											}
											array9 = new int[numComps];
											num21 = numComps - 1;
											num2 = 2;
											continue;
										case 12:
											array9[num21] = (int)Math.Round((double)array9[num21] / Math.Pow(2.0, (double)blkImgDataSrc.getNomRangeBits(num21)) * 255.0);
											num2 = 13;
											continue;
										case 13:
											goto IL_0447;
										case 14:
											goto IL_0718;
										case 15:
										{
											int num15;
											switch (num15)
											{
											case 1:
											{
												int num20;
												array6[num20] = (byte)array9[0];
												array6[num20 + 1] = (byte)array9[0];
												array6[num20 + 2] = (byte)array9[0];
												num2 = 14;
												continue;
											}
											case 2:
												goto IL_0718;
											case 3:
											{
												int num20;
												array6[num20] = (byte)array9[2];
												array6[num20 + 1] = (byte)array9[1];
												array6[num20 + 2] = (byte)array9[0];
												num2 = 1;
												continue;
											}
											case 4:
											{
												int num20;
												array6[num20] = (byte)array9[3];
												array6[num20 + 1] = (byte)array9[2];
												array6[num20 + 2] = (byte)array9[1];
												array6[num20 + 3] = (byte)array9[0];
												num2 = 8;
												continue;
											}
											default:
												num2 = 18;
												continue;
											}
											break;
										}
										case 16:
											goto IL_063D;
										case 17:
											goto IL_0718;
										case 18:
											num2 = 3;
											continue;
										case 19:
										{
											int num20 = num16 * num12;
											int num15 = numComps;
											num2 = 15;
											continue;
										}
										case 20:
											goto IL_04CB;
										}
										break;
										IL_0447:
										num21--;
										num2 = 16;
										continue;
										IL_04CB:
										num2 = 11;
										continue;
										IL_0536:
										int[] array4;
										array9[num21] = ((array9[num21] < 0) ? 0 : ((array9[num21] > array4[num21]) ? array4[num21] : array9[num21]));
										num2 = 9;
										continue;
										IL_063D:
										num2 = 6;
										continue;
										IL_0718:
										num16--;
										num2 = 20;
									}
								}
								IL_07BB:
								goto IL_0888;
							}
							catch
							{
								goto IL_0888;
							}
							goto IL_07C6;
							IL_0888:
							int num4;
							int num9;
							int num10;
							int num23 = (num10 + num4) * num24 + num9 * num12;
							Array.Copy(array6, 0, array10, num23, array6.Length);
							num4++;
							num2 = 31;
							continue;
						}
						case 38:
							goto IL_0141;
						case 39:
							goto IL_0378;
						case 40:
							goto IL_0976;
						case 41:
						{
							int num4 = 0;
							num2 = 51;
							continue;
						}
						case 42:
							num13 = 4;
							goto IL_0B96;
						case 43:
							try
							{
								ColorSpace colorSpace = new ColorSpace(randomAccessIO, headerDecoder, parameterList);
								BlkImgDataSrc blkImgDataSrc2 = headerDecoder.createChannelDefinitionMapper(invCompTransf, colorSpace);
								BlkImgDataSrc blkImgDataSrc3 = headerDecoder.createResampler(blkImgDataSrc2, colorSpace);
								BlkImgDataSrc blkImgDataSrc4 = headerDecoder.createPalettizedColorSpaceMapper(blkImgDataSrc3, colorSpace);
								blkImgDataSrc5 = headerDecoder.createColorSpaceMapper(blkImgDataSrc4, colorSpace);
								goto IL_07C6;
							}
							catch (ArgumentException ex8)
							{
								throw new ApplicationException(PdfNamedAction.b("쮇\ue589曆\ue28d\uf48f늑望秊\uec97몙\uf59b\uf09d펟횡얣좥\udca7쎩춫\udaad햯銱ﶳ\uf5b5\ufbb7骹첻첽꾿꓁귃\uaac5귇룉\ue2cb", num), ex8);
							}
							catch (ColorSpaceException ex9)
							{
								throw new ApplicationException(PdfNamedAction.b("춇\uf889ﺋ\ue18d\ue28f늑\ue493\ue495\uf797蓮鍊\ued9d펟쮡쪣솥袧\ue9a9쎫슭\udfaf삱\ue7b3욵\ud9b7\ud9b9\ud9bb麽\ua9bf곁ꋃ꧅뫇Ꟊ귋뫍맏뷑뫓\uf8d5", num), ex9);
							}
							goto IL_0A7B;
						case 44:
							goto IL_07C6;
						case 45:
							num2 = 13;
							continue;
						case 46:
							if (blkImgDataSrc5 == null)
							{
								num2 = 3;
								continue;
							}
							goto IL_0AB7;
						case 47:
						{
							int num11;
							if (num11 >= numComps)
							{
								num2 = 41;
								continue;
							}
							DataBlkInt[] array;
							array[num11] = new DataBlkInt();
							int[] array3;
							array3[num11] = 1 << blkImgDataSrc.getNomRangeBits(0) - 1;
							int[] array4;
							array4[num11] = (1 << blkImgDataSrc.getNomRangeBits(0)) - 1;
							int[] array5;
							array5[num11] = blkImgDataSrc.getFixedPoint(0);
							num11++;
							num2 = 8;
							continue;
						}
						case 48:
							goto IL_02F2;
						case 49:
							if (numComps != 4)
							{
								num2 = 45;
								continue;
							}
							goto IL_0CE8;
						case 50:
							if (fileFormatReader.JP2FFUsed)
							{
								num2 = 10;
								continue;
							}
							goto IL_07EE;
						case 51:
							goto IL_01E7;
						}
						break;
						IL_0141:
						num2 = 0;
						continue;
						IL_01E7:
						num2 = 9;
						continue;
						IL_0252:
						num3--;
						num2 = 30;
						continue;
						IL_02A3:
						num2 = 47;
						continue;
						IL_02F2:
						num7++;
						num2 = 39;
						continue;
						IL_0378:
						num2 = 29;
						continue;
						IL_07C6:
						blkImgDataSrc = blkImgDataSrc5;
						num2 = 46;
						continue;
						IL_07EE:
						blkImgDataSrc5 = invCompTransf;
						num2 = 44;
						continue;
						IL_0911:
						headerInfo = new HeaderInfo();
						num2 = 16;
						continue;
						IL_0976:
						num2 = 5;
						continue;
						IL_09A1:
						num2 = 21;
						continue;
						IL_09EF:
						pixelFormat = PixelFormat.Format24bppRgb;
						num2 = 7;
						continue;
						IL_0A7B:
						numComps2 = headerDecoder.NumComps;
						int numTiles2 = headerInfo.sizValue.NumTiles;
						decoderSpecs = headerDecoder.DecoderSpecs;
						array7 = new int[numComps2];
						num14 = 0;
						num2 = 23;
						continue;
						IL_0AB7:
						numComps = blkImgDataSrc.NumComps;
						num2 = 49;
						continue;
						IL_0B7F:
						num3 = numComps - 1;
						num2 = 38;
						continue;
						IL_0B96:
						num12 = num13;
						num24 = blkImgDataSrc.ImgWidth * num12;
						array10 = new byte[num24 * blkImgDataSrc.ImgHeight];
						numTiles = blkImgDataSrc.getNumTiles(null);
						num8 = 0;
						num7 = 0;
						num2 = 25;
						continue;
						IL_0C17:
						num2 = 2;
						continue;
						IL_0CE8:
						num2 = 42;
						continue;
						IL_0D14:
						array2 = new int[numComps];
						num5 = numComps - 1;
						num2 = 27;
					}
				}
				IL_0319:
				IL_0A02:
				goto IL_0D62;
				IL_0B39:
				goto IL_0D34;
				IL_0B51:
				goto IL_0D62;
				IL_0D34:
				throw new ApplicationException(PdfNamedAction.b("\udd87\ue489ﾋﮍ\ue08f\ue291ﮓ\ue495\uec97ﾙ\uf89b뺝\uf09f쮡\udca3쎥쒧\ueca9쎫\udcad\uddaf펱삳颵颷骹", num) + numComps + PdfNamedAction.b("ꢇ\ue989\ue38b\ue38d\ue08f\ufd91望\uf395\uf697\uee99\uef9b낝", num));
				IL_0D62:
				Bitmap bitmap = new Bitmap(blkImgDataSrc.ImgWidth, blkImgDataSrc.ImgHeight, pixelFormat);
				BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, blkImgDataSrc.ImgWidth, blkImgDataSrc.ImgHeight), ImageLockMode.WriteOnly, pixelFormat);
				IntPtr scan = bitmapData.Scan0;
				Marshal.Copy(array10, 0, scan, array10.Length);
				bitmap.UnlockBits(bitmapData);
				return bitmap;
			}
			}
		}

		// Token: 0x06006EE6 RID: 28390 RVA: 0x005A1264 File Offset: 0x005A0264
		private static void ᜀ(byte[] A_0)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = string.Empty;
					int num2 = 0;
					int num3 = 2;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_0067;
						case 1:
							goto IL_0045;
						case 2:
							goto IL_0045;
						case 3:
							if (num2 >= A_0.Length)
							{
								num3 = 0;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
							{
								if (true)
								{
								}
								if (false)
								{
								}
								byte b = A_0[num2];
								text += b.ToString();
								num2++;
								num3 = 1;
								continue;
							}
							}
							break;
						}
						break;
						IL_0045:
						num3 = 3;
					}
				}
				IL_0067:
				File.AppendAllText(string.Format(PdfNamedAction.b("\uf189벋\uf38d뺏\ue691\uec93\ue295", num), PdfNamedAction.b("\ue089ﲋ벍", num)), text);
				return;
			}
			}
		}

		// Token: 0x06006EE7 RID: 28391 RVA: 0x005A134C File Offset: 0x005A034C
		internal static void ᜀ(double A_0, double A_1, double A_2, double A_3, out double A_4, out double A_5, out double A_6)
		{
			switch (0)
			{
			default:
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_008D;
					case 2:
						if (A_2 == 0.0)
						{
							num = 4;
							continue;
						}
						goto IL_010F;
					case 3:
						if (A_1 == 0.0)
						{
							num = 7;
							continue;
						}
						goto IL_010F;
					case 4:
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
							num = 6;
							continue;
						}
						break;
					case 5:
						num = 3;
						continue;
					case 6:
						if (A_3 == 1.0)
						{
							num = 0;
							continue;
						}
						goto IL_010F;
					case 7:
						num = 2;
						continue;
					}
					IL_004A:
					if (A_0 == 0.0)
					{
						num = 5;
						continue;
					}
					goto IL_010F;
					goto IL_004A;
				}
				IL_008D:
				A_4 = (A_5 = (A_6 = 0.0));
				return;
				IL_010F:
				double num2 = 1.0 - A_0;
				double num3 = 1.0 - A_1;
				double num4 = 1.0 - A_2;
				double num5 = 1.0 - A_3;
				double num6 = num2 * num3 * num4 * num5;
				A_4 = (A_5 = (A_6 = num6));
				num6 = num2 * num3 * num4 * A_3;
				A_4 += 0.1373 * num6;
				A_5 += 0.1216 * num6;
				A_6 += 0.1255 * num6;
				num6 = num2 * num3 * A_2 * num5;
				A_4 += num6;
				A_5 += 0.949 * num6;
				num6 = num2 * num3 * A_2 * A_3;
				A_4 += 0.1098 * num6;
				A_5 += 0.102 * num6;
				num6 = num2 * A_1 * num4 * num5;
				A_4 += 0.9255 * num6;
				A_6 += 0.549 * num6;
				num6 = num2 * A_1 * num4 * A_3;
				A_4 += 0.1412 * num6;
				num6 = num2 * A_1 * A_2 * num5;
				A_4 += 0.9294 * num6;
				A_5 += 0.1098 * num6;
				A_6 += 0.1412 * num6;
				num6 = num2 * A_1 * A_2 * A_3;
				A_4 += 0.1333 * num6;
				num6 = A_0 * num3 * num4 * num5;
				A_5 += 0.6784 * num6;
				A_6 += 0.9373 * num6;
				num6 = A_0 * num3 * num4 * A_3;
				A_5 += 0.0588 * num6;
				A_6 += 0.1412 * num6;
				num6 = A_0 * num3 * A_2 * num5;
				A_5 += 0.651 * num6;
				A_6 += 0.3137 * num6;
				num6 = A_0 * num3 * A_2 * A_3;
				A_5 += 0.0745 * num6;
				num6 = A_0 * A_1 * num4 * num5;
				A_4 += 0.1804 * num6;
				A_5 += 0.1922 * num6;
				A_6 += 0.5725 * num6;
				num6 = A_0 * A_1 * num4 * A_3;
				A_6 += 0.0078 * num6;
				num6 = A_0 * A_1 * A_2 * num5;
				A_4 += 0.2118 * num6;
				A_5 += 0.2119 * num6;
				A_6 += 0.2235 * num6;
				return;
			}
			}
		}

		// Token: 0x06006EE8 RID: 28392 RVA: 0x005A1734 File Offset: 0x005A0734
		public static void ToFile(Bitmap bitmap, string filename)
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
			FileStream fileStream = new FileStream(filename, FileMode.OpenOrCreate, FileAccess.ReadWrite);
			J2kImage.ToStream(bitmap, fileStream);
			fileStream.Close();
		}

		// Token: 0x06006EE9 RID: 28393 RVA: 0x005A1788 File Offset: 0x005A0788
		public static byte[] ToArray(Bitmap bitmap)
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
			MemoryStream memoryStream = new MemoryStream();
			J2kImage.ToStream(bitmap, memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x06006EEA RID: 28394 RVA: 0x005A17D8 File Offset: 0x005A07D8
		public static void ToStream(Bitmap bitmap, Stream stream)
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
			throw new NotImplementedError();
		}

		// Token: 0x06006EEB RID: 28395 RVA: 0x005A1818 File Offset: 0x005A0818
		public static ParameterList GetDefaultParameterList(string[][] pinfo)
		{
			int num = 8;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			ParameterList parameterList = new ParameterList();
			parameterList.Set(PdfNamedAction.b("얅ﺇ\uef89ﺋ\uec8d\uf58f\ue091", num), PdfNamedAction.b("\ue985\ue687", num));
			parameterList.Set(PdfNamedAction.b("얅\ued87\uf889", num), PdfNamedAction.b("\ue985\ue687", num));
			parameterList.Set(PdfNamedAction.b("풅\ue687\ue589펋ﲍﾏﮑ", num), null);
			parameterList.Set(PdfNamedAction.b("쾅\ueb87\ue589\ue08b\ue18d\ue28f솑\ue493\uf795ﮗﾙ\uf89bﮝ슟힡쎣", num), null);
			parameterList.Set(PdfNamedAction.b("\uf485\ued87黎", num), PdfNamedAction.b("뎅", num));
			parameterList.Set(PdfNamedAction.b("\uf485\ue987ﺉ\ue98b", num), PdfNamedAction.b("ꮅ릇", num));
			parameterList.Set(PdfNamedAction.b("\ue885\uea87\uf389\uf88b\ueb8d\ue38f", num), PdfNamedAction.b("ꮅ릇", num));
			parameterList.Set(PdfNamedAction.b("\uf685\ue987\uf889ﾋ\ue78dﺏ\uf591", num), PdfNamedAction.b("\ue985\ue687", num));
			parameterList.Set(PdfNamedAction.b("\ue885\ueb87\ue889펋ﾍ\ue58fﮑ\ue093", num), PdfNamedAction.b("ꮅ릇", num));
			parameterList.Set(PdfNamedAction.b("\uea85힇ﮉ曆\ue78d\ue48f", num), PdfNamedAction.b("ꮅ릇", num));
			parameterList.Set(PdfNamedAction.b("\uf685\ue787\ue989펋ﾍ\ue58fﮑ\ue093", num), PdfNamedAction.b("\ue985\uee87\uec89", num));
			parameterList.Set(PdfNamedAction.b("\ueb85힇ﮉ曆\ue78d\ue48f", num), PdfNamedAction.b("ꮅ릇", num));
			parameterList.Set(PdfNamedAction.b("\ue985\ue687\uef89펋揄\ue08f", num), PdfNamedAction.b("\ue985\uee87\uec89", num));
			parameterList.Set(PdfNamedAction.b("\ue585\ue787\ue789ﲋ톍\ue48f\ue091\uf593\uf895\ueb97ﲙ", num), PdfNamedAction.b("\ue985\ue687", num));
			parameterList.Set(PdfNamedAction.b("\ue585\uec87黎\uf88bﲍ쾏ﮑ望\uf095\uf797", num), PdfNamedAction.b("\ue985\uee87\uec89", num));
			parameterList.Set(PdfNamedAction.b("\ue885\ue787\ue989\ue38b\ue28dﾏ\ue091\ue793\ue695聯蓮鍊", num), PdfNamedAction.b("\ue985\uee87\uec89", num));
			parameterList.Set(PdfNamedAction.b("\ue585\ue787\ue689\ue38bﲍ\ue38f\ue291\uf593\uf595ﶗ얙\uf89bﮝ슟힡쎣", num), PdfNamedAction.b("\ue985\uee87\uec89", num));
			return parameterList;
		}

		// Token: 0x06006EED RID: 28397 RVA: 0x005A1AA0 File Offset: 0x005A0AA0
		// Note: this type is marked as 'beforefieldinit'.
		static J2kImage()
		{
			int num = 13;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			string[][] array = new string[20][];
			array[0] = new string[]
			{
				PdfNamedAction.b("ﺊ", num),
				PdfNamedAction.b("킊\ue28c\ue18e\ued90ﲒ\uf394\uf196쒘", num),
				PdfNamedAction.b("\udb8aﾌ\ue68eﾐ\ue792\ue694랖\uec98\ue89aﲜ\uf89e쒠莢첤즦쾨쒪\udfac슮킰잲\udcb4\ud8b6ힸ閺鶼\uf6beꟀ\ue3c2뛄럆곈\ua8ca\ua4cc\ua9ce룐뛒뇔\uf7d6룘럚뇜\uffde軠韢跤苦鯨쯪賬鷮雰蛲飴鋶韸迺軼\udffe⤀昂約搆氈笊礌⼎㘐攒㈔㸖㤘稚漜稞Ġ䨢䈤䤦䘨太䠬䬮", num),
				PdfNamedAction.b("\ue48a\ueb8c\ue98e", num)
			};
			array[1] = new string[]
			{
				PdfNamedAction.b("ﶊ", num),
				PdfNamedAction.b("킊\ue28c\ue18e\ued90ﲒ\uf394\uf196쒘", num),
				PdfNamedAction.b("\udb8aﾌ\ue68eﾐ\ue792\ue694랖\uef98ﺚ\uef9c\uec9e좠첢쮤螦좨얪즬辮튰\udcb2어캶쮸튺\udabcힾ뗀\ue3c2계꧆꿈\ua4ca뿌ꋎ냐\ua7d2볔룖럘", num),
				PdfNamedAction.b("\ue48a\ueb8c\ue98e", num)
			};
			array[2] = new string[]
			{
				PdfNamedAction.b("ﶊ\ue88cﶎ\uf390ﲒ\ue694\uf296", num),
				PdfNamedAction.b("킊\ue28c\ue18e\ued90ﲒ\uf394\uf196쒘", num),
				PdfNamedAction.b("\udb8aﾌ\ue68eﾐ\ue792\ue694랖\uf098\uf59aﮜ\uf09e펠캢쒤펦삨쒪쎬辮킰톲\udab4슶춸鮺즼ힾ꓀\ue3c2ꇄꋆ\uaac8\ua4ca꧌\uaace뗐\uf3d2뛔룖뷘뻚껜ꯞ鏠蛢蓤諦", num),
				PdfNamedAction.b("\ue48a\ue38c", num)
			};
			string[][] array2 = array;
			int num2 = 3;
			string[] array3 = new string[4];
			array3[0] = PdfNamedAction.b("ﮊ\ueb8c\ue68e\ufd90\uf692", num);
			array3[1] = PdfNamedAction.b("랊\ueb8c\ue68e\ufd90\uf692ﮔ\uf696\uf498ﺚꎜ", num);
			array3[2] = PdfNamedAction.b("잊\ue28c\uee8e\uf590\ue092떔\ue396\uf198ﺚ붜ﺞ펠쒢키쪦첨얪\ud9ac\udcae醰햲잴\ud8b6풸鮺즼ힾ꓀\ue3c2뛄럆곈\ua8ca\ua4cc\ua9ce룐뛒뇔\uf7d6뿘닚뇜뫞쿠쏢ꓤ闦軨黪胬諮鿰蟲蛴ퟶ跸鏺鳼课℀戂眄戆⤈砊紌樎爐稒猔縖簘缚㴜瀞传\u0322儤伦䰨ପ丬䀮尰帲吴夶崸\u1b3a儼嘾⽀♂敄⡆㽈⹊㽌㵎㡐㝒ご睖ⵘ㍚㡜罞\u0e60\u0d62dᑦ䥨൪Ὤnᱰ卲Ŵὶᱸ孺᭼ᙾ\ued80\ue682ꮄ趆\udd88\ue38a\ue88c꾎\uf090\ue192\uf294\ue296\uf498ﺚ\uf39c\ueb9e튠莢쎤캦얨캪趬욮슰鎲풴鞶쪸튺킼쾾귀ꛂ\ue5c4돆곈돊만\uefce럐뫒맔닖律곚드ꯞ觠쏢諤触賨쯪賬鷮雰蛲飴鋶韸迺\uddfc迾搀焂┄欆怈攊栌⼎縐甒㔔挖焘縚㴜礞丠伢䤤䠦帨䈪䌬䠮ᄰ唲娴䔶吸ĺ㜼Ἶ慀罂⑄㕆⹈㹊⁌⩎㽐❒畔㥖㡘㙚㡜慞屠形Ѥᕦ\u0e68Ṫl੮ὰݲ啴Ŷᡸ\u177aࡼ\u1a7e뾀覂첄\ue186ꦈﾊ\ue58c\uea8e놐\uf292\ue794\uf096\uec98\uf69a\uf89c\uf19e햠莢첤풦覨쒪쮬辮펰\udcb2\udab4\udbb6\udcb8\udaba펼龾뗀뫂뗄ꋆ\ue9c8\ue3ca\ua4cc\ue1ce듐\ufdd2\uf5d4뻖귘\ua8da\ufddc꿞鏠蛢雤苦蟨裪裬쿮藰蛲蟴駶諸\udbfa鳼\udffe最昂搄猆簈礊栌⼎縐紒㰔㬖㤘漚甜稞传\u0322儤伦䰨ପਬ䀮弰ᐲᔴ䄶堸场䠼娾慀㝂い㕆❈㡊浌♎═獒㩔㥖畘筚⩜㝞ࡠརd䝦ᵨ\u036a\u086c佮噰ᱲ፴ᅶ幸孺\u0b7cṾ\ued80\uf682\ue084Ꞇﶈﺊﾌ\ue18e\ue290뎒ﲔ\ue396릘\uf49aﮜ咽辠莢\uf1a4쾦첨讪첬\uddae횰욲\ud8b4튶ힸ쾺鶼톾ꃀ껂ꃄ\ue7c6귈\ua4ca\ua8cc볎\uf1d0뷒뫔ꏖ律닚돜볞跠離臤苦짨鿪藬諮퇰퓲\ud8f4탶\ud9f8铺迼\udffe☀⠂∄✆樈挊氌紎瀐瀒愔爖欘㔚㴜匞丠䴢䈤ܦ䔨䈪䌬䨮䈰ጲ嘴嘶圸\u1b3a弼娾慀⅂㝄⡆≈⹊⍌潎㡐㵒⅔㡖祘⡚㡜⥞ѠᅢѤ୦䥨ݪѬŮᑰr啴ᕶx孺ॼ\u1a7e\uf380\uee82\uec84\ue986\ue888ﾊ\ue48c\ue18e\uf690뎒\ue194ﾖﲘ\uf69a붜\ue89e좠힢춤螦躨\uf7aa説膮醰ﾲ\udcb4\ud9b6\udcb8좺鶼첾뗀ꋂ럄돆ꃈꗊ\uaacc\uefceꛐ뫒ꇔ뿖律ﳚﻜ\uf8de쇠苢韤苦짨裪苬臮苰髲釴鋶诸黺駼\udffe怀瀂┄搆昈昊怌樎缐朒昔㤖㤘会甜瘞删\u0322䨤圦崨䈪䈬䄮ᄰ娲䘴᜶圸吺䤼Ἶ㍀♂♄㉆㭈㡊\u244c㥎㑐楒畔㙖㝘≚絜硞ᅠբ\u0c64୦౨䱪䵬\u0e6eͰᑲt\u1a76ᱸᕺॼ彾\ue080\uf382\uf584\ue286\ue888力\ue48c\ue18e\uf690뎒ﲔ練릘\uef9a\uf59c爵膠얢첤쮦첨讪쒬\udcae醰\udab2튴\ud9b6횸즺\ud8bc\udbbe\uefc0", num);
			array2[num2] = array3;
			string[][] array4 = array;
			int num3 = 4;
			string[] array5 = new string[4];
			array5[0] = PdfNamedAction.b("力\ue88cﲎ", num);
			array5[1] = PdfNamedAction.b("랊ﾌ\uea8e\ue290ﲒ璉\ue296\ued98\uf29a\uf29c\uf19e膠쾢삤톦첨잪趬욮\udfb0ힲ킴쾶螸", num);
			array5[2] = PdfNamedAction.b("\udf8a\ue58c\uea8e놐\ue192\uf094\ue496\uf698\uf79a\ue89c\ueb9e좠첢쮤螦얨캪\udbac쪮\uddb0鎲풴쎶馸첺햼횾ꋀꯂ\ue5c4돆ꛈ\uebca뿌\uaace닐볒믔ꓖ귘\ua9da\ua8dc볞闠쏢釤迦賨쯪蓬苮郰铲郴ퟶ\ud9f8폺췼\udffe氀昂搄椆稈⬊礌朎琐㌒礔砖渘縚渜欞Ġ䈢匤䘦䀨䜪䰬䴮崰嘲ᔴ䔶尸䠺刼匾㑀㝂ⱄ⡆❈歊㩌❎㑐⅒ご㙖⩘筚⥜㝞Ѡ䍢ࡤ٦ᅨɪl\u1a6eᱰ卲ݴቶ\u0a78ᑺᅼ\u0a7e\uf580\uea82\uea84\ue986ꦈ\ue78a\ue88c年\uf490ﾒ떔\uf496\uf698\ue99a\uef9c爵튠펢쪤즦춨\ud8aa趬\udbae\udeb0鎲솴\udfb6\udcb8鮺튼춾\ua8c0꓂계꧆\ua8c8ꟊ\uedccꛎ볐닒닔닖律\ua9da룜곞軠迢郤鏦胨蓪菬웮\udff0폲보釶\ud9f8迺闼髾℀搂氄焆氈攊ⴌ明缐眒瀔漖㤘爚渜㼞䘠儢䀤䘦崨个弬༮䔰嬲吴夶\u1938伺唼娾慀ⵂい⩆⭈⹊㽌潎㹐㕒畔㙖⽘㩚㑜㍞`Ţ।ɦ䥨ᥪ\u086cᱮṰὲtͶၸᑺ፼彾\ued80\ue682\uf384\ue286\ue588\uf88a권\ue08e\uf790뎒\ue194ﾖﲘ뮚ﺜ\uf09e철펢\ud7a4슦\udaa8\ud8aa좬쮮醰\udab2\ud8b4횶\udeb8\udeba醼龾뗀ꯂꃄ\ue7c6ꃈꛊ곌꣎듐\uf3d2볔ꓖ律\ua9da룜볞軠跢雤鏦鯨黪軬鯮铰韲헴零跸\udbfa铼课爀⌂洄渆済挊栌簎攐㌒朔爖樘琚焜樞唠䨢䨤䤦न\u032a䰬䈮帰崲刴᜶堸场儼Ἶ㕀⩂⥄≆摈⡊≌≎⅐㱒㭔㉖㝘⽚⹜癞你䍢⭤ࡦᵨ\u0e6a䵬\u1b6eᥰቲŴ坶൸፺ᑼ౾ꆀ\uec82\uf584\uf386\ue088\ue48a\ue38c꾎\uf090\uf592\uf394\uf296滛\uef9a\uee9c뾞캠춢즤\udea6覨\udfaa얬쪮醰\udab2\udbb4솶\udcb8즺캼\udabe\ue1c0듂꓄뇆곈ꟊ\ua8cc믎\uf1d0\ua7d2\ua7d4뛖럘\ua8da믜냞鏠転엤蛦蟨迪췬臮黰蟲헴菶釸黺\uddfc釾琀渂朄戆笈⬊ⴌ怎眐㌒眔渖洘縚渜㼞匠䘢䐤䌦न䤪听༮䔰嬲倴᜶娸吺夼娾㉀㝂㝄≆⡈♊浌㽎ぐ⅒♔㉖⭘慚絜⭞ॠ\u0a62ᙤ䝦ݨṪl൮ᑰŲ啴ᡶὸ孺ὼپ\uf580\ue682\uf684Ꞇ\ued88\uee8aﶌ\uea8eﾐ\uf792\ue694랖\uf698\uf59a\uf19c\ue69e膠첢쮤螦욨\udbaa\ud9ac욮\udeb0\uddb2운鞶麸隺펼\uddbe룀럂ꃄ듆\ueec8\uebcaꋌ뷎\uf1d0\uf4d2\uf8d4ꗖ룘꿚룜\uf8de쿠", num);
			array4[num3] = array5;
			string[][] array6 = array;
			int num4 = 5;
			string[] array7 = new string[4];
			array7[0] = PdfNamedAction.b("\ue28a", num);
			array7[1] = PdfNamedAction.b("랊\ueb8c\ue68e\ufd90\uf692ﮔ\uf696\uf498ﺚ붜\uf09e펠莢키햦얨閪", num);
			array7[2] = PdfNamedAction.b("\udf8a\ue58c\uea8e놐\uf592ﲔﮖﲘ뮚ﺜ\uf09e쾠힢쒤캦잨슪쎬좮醰잲\uddb4튶馸\uf1ba\uedbc諭蛀\ue3c2\uf7c4\uf7c6杻\ufbca\uedcc곎뻐뻒ꗔꗖ볘\ua8da껜뫞藠쏢臤蛦鷨諪쏬쿮ꗰ鯲鳴蓶\ud9f8飺鳼釾℀愂怄✆氈戊礌朎琐愒㔔瘖㤘儚䴜娞映\u0322ᜤᜦ\u1928ᬪബ䰮帰圲倴䐶䴸䤺堼帾ⱀ捂⩄㕆楈⩊浌ՎŐ慒畔ㅖじ㝚㡜罞ɠ\u0c62\u0b64፦ࡨɪ\u036cٮὰᑲ啴ᙶ奸ㅺ\u2d7c㩾욀ꎂ랄랆릈뮊권\uec8eﺐ\uf792\uf094\ue496\ued98\ue99a\uf89cﺞ철趢薤\ueea6잨讪\ud9ac잮풰鎲\ud9b4횶춸쾺\ud8bc춾\ue1c0ꃂ꓄듆곈\uebca만\ua7ce듐\uf3d2돔뻖ꯘ\ua8da\ua9dc\uffde苠賢臤苦髨鿪鿬諮郰黲헴黶韸\udbfa觼韾搀⌂挄渆攈渊ⴌ砎砐缒礔㜖笘縚㴜笞䐠䀢䨤䌦䰨伪\u032c༮砰唲ᔴ嘶圸\u1b3a格派\u0d40捂ⱄ㑆楈㡊㵌⩎㉐㩒㍔㹖㱘㽚絜睞Ѡ䵢ɤ䥦䕨䭪լ\u1b6eհͲ佴塶噸啺卼兾\ua880ꎂ\uf184\uef86\uec88ꮊ\ue98c\uee8e\ue590\uf292떔\ue096\uf098\uf79a\uf19c뾞쎠욢薤쎦욨\udcaa쎬쎮\udeb0튲톴튶\uddb8鮺\udcbc톾ꗀ\ue3c2ꛄꛆ\uaac8ꏊ\ua8ccꯎ\uf1d0뫒믔\uf7d6듘뻚냜냞鏠髢엤藦賨跪苬鷮铰폲釴鋶髸铺駼雾漀搂⬄✆崈挊搌簎ㄐ稒昔㜖瀘甚検稞传䜢䀤䌦न䴪䈬崮ᄰ嘲吴䐶䀸\u1b3a䠼䰾⑀捂ⱄ⥆楈⩊㵌㽎㵐㙒⅔\u2456畘筚㽜⩞ᕠ䍢\u0c64፦䥨ɪṬ佮ὰᱲŴ坶ᡸ孺\u0b7c\u1a7e\uf380廒ꖄ\ue286\uef88\ued8a\ue48c\uec8e\uf890\uf692ﮔ\ue396릘\uec9aﲜ\ue69e膠첢쎤螦춨캪캬삮햰\udab2\udbb4킶馸햺\ud8bc쮾뛀곂럄곆\ue9c8룊\ua8cc뷎Ꟑ뛒뇔\uf7d6뷘뫚\ua9dc뻞쿠", num);
			array6[num4] = array7;
			string[][] array8 = array;
			int num5 = 6;
			string[] array9 = new string[4];
			array9[0] = PdfNamedAction.b("\ue48a", num);
			array9[1] = PdfNamedAction.b("랊\ueb8c\ue68e\ufd90\uf692ﮔ\uf696\uf498ﺚꎜ", num);
			array9[2] = PdfNamedAction.b("\udf8a\ue58c\ue68e\ue290뎒ﲔ\ue496릘\uef9a\uf59c爵膠춢쒤쪦첨讪슬즮醰잲\uddb4튶馸\uddba풼펾꓀\ue3c2뇄\ua8c6\ue9c8볊ꗌꛎ닐믒\uf5d4ꏖ뇘뻚\ufddc믞蓠胢諤諦駨駪裬鳮苰雲釴ퟶ郸雺鳼飾搀⌂氄理⤈簊缌明攐朒瀔礖㜘㬚吜礞Ġ䴢䨤ܦ䘨帪夬弮䐰䜲ᔴ儶倸场堼儾\u2040⹂⁄杆⁈㡊浌⡎㡐╒ご㥖畘筚⥜㝞Ѡ䍢\u0c64੦ࡨ౪\u086c佮ᡰr啴፶ၸࡺർ\u137e\ue080廒\ue084\ue386ꦈ\ue48a\ue38c꾎\ue590ﮒ\uf094랖\uea98\uf89a\uef9c爵쒠춢认螦\ue6a8\udeaa\ud9ac\udfae쒰잲閴톶킸ힺ\ud8bc龾Ꟁ곂럄\uaac6\ua8c8뿊\uedccꛎꋐ\uf3d2藔郖臘ﯚ뿜ꛞ쇠蟢胤臦裨黪臬鯮\udff0폲보釶\ud9f8迺闼髾℀昂約猆氈攊縌明縐紒㔔縖樘㬚㨜ㄞ儠䐢䠤&न弪䔬䨮弰ጲ吴᜶椸簺瀼Ἶ❀⩂⥄≆楈≊㹌潎♐⅒㱔⍖ⵘ㹚㍜罞`\u1062䕤ࡦᱨὪᵬ\u1a6eհ彲啴ὶᙸ౺\u187cॾ\ue480\uf182ꖄ\uf386\ue188\ue28aﺌ꾎\uf890\ue092떔\uf896\uf798\uf79a\ue49c뾞토욢\ud7a4쪦삨\udfaa\ud9ac쪮햰鎲\udcb4톶馸쾺햼\udabe\ue1c0ꃂ\uaac4\uaac6마\ua4caꏌ\uaace뿐\ua7d2\uf5d4뗖냘꿚맜뫞釠韢跤쟦跨蓪裬鳮퇰鷲髴菶\ud9f8黺藼鳾搀昂愄✆ㄈ┊ⴌ䘎眐㌒愔编簘㬚砜朞唠䘢䬤否䀨䐪䌬༮堰䀲ᔴ\u1036\u1738䬺䴼刾晀捂ㅄ⽆ⱈ╊浌⹎煐\u0352Ք\u1a56祘㵚㑜㍞Ѡ䍢\u0c64ᑦ䥨ᱪὬٮհݲ\u1074\u1976啸孺ᕼၾ\uf680\ue682\uf384\ue286ﮈꮊ歷\ue78e\uf890\ue092떔ﺖ\uea98뮚\uf29c\uf19e춠\udaa2薤\ud7a6첨\ud9aa사욮얰잲킴펶馸튺\udbbc龾뗀ꯂꃄ뗆곈\uebca곌뷎듐\uf3d2\ue6d4\uf7d6뫘듚냜꿞軠跢胤触鷨飪췬軮鿰韲헴駶雸闺飼\udffe渀攂┄猆愈渊怌⼎礐爒昔㜖砘㬚缜瘞唠䜢䀤圦崨䌪ബ䀮地ጲ場堶䬸帺ᴼ䬾⥀≂⭄杆煈敊浌\u064e㝐獒⅔㽖㱘⥚㡜罞ࡠ\u1062䕤੦٨ᥪ\u086c佮հ\u1b72ᑴ\u1976奸䩺嵼᱾\uee80\uee82\uf584\ue886\ue788\uee8a\ue38cﮎ붐뎒\ue694\ue296ﾘﶚ\uf49cﲞ쒠킢薤肦蒨骪説莮醰钲颴薶麸鞺鶼颾\uecc0\uf0c2\ue2c4\uebc6\ue9c8\ue5ca\ue3cc\ue1ce\uf1d0닒\ua7d4닖律뫚맜믞蓠蟢엤鏦蛨쯪駬蟮铰폲鏴黶闸黺\uddfc釾怀渂怄⬆⤈愊砌簎攐㌒眔爖缘琚漜稞Ġ圢䴤䈦न个唬嬮吰崲䘴帶嘸唺ᄼἾ⑀㭂♄≆㥈㽊浌⥎㹐⅒畔ݖक़ᙚ絜㥞ࡠརdᑦ䥨ᱪլ੮Ͱᙲ啴ᙶᕸ\u177a嵼\u0b7e\ue980\uf182\ue084\ue286ꦈ\ue88a\ue28c\ue28e\ue190ﲒﮔ\uf296\uf798\uef9a\uee9c뾞삠톢삤螦\udea8\ud9aa쒬\udbae얰횲\udbb4鞶춸풺鶼쮾\ua9c0ꛂ\ue5c4듆\ua8c8ꛊ\ua8cc\uefce럐뫒맔닖\uf7d8", num);
			array8[num5] = array9;
			array[7] = new string[]
			{
				PdfNamedAction.b("力\uec8cﮎ\uf490", num),
				PdfNamedAction.b("랊\ue98c\uea8e\uf290ﲒ\uf194ﺖ\uf798ﲚ붜\ued9e삠힢삤螦삨얪趬춮솰쎲讴", num),
				PdfNamedAction.b("\ud88aﶌ\uea8e\uf290朗\uf394ﺖﲘ\ue89a붜\ueb9e즠욢薤쎦첨좪슬쮮\ud8b0\uddb2튴鞶쮸\udaba즼\udabe\ue1c0ꫂꯄ\ue7c6ꯈꋊ만볎\uf1d0ꏒ냔ꗖ律ꯚ드\ua7de蓠迢엤쿦诨鯪鷬웮퇰蓲鷴鋶诸黺\uddfc课椀昂┄椆簈昊漌樎挐㌒稔焖㤘欚琜朞䐠伢嘤ܦ䀨堪ബ崮吰弲吴䌶尸强ᴼ䬾⹀捂ㅄ⽆ⱈ歊\u244c≎ぐ㑒ご灖⩘筚㉜ⵞࡠѢ\u0c64०ࡨݪ䵬ᱮᡰॲ\u1074坶典㕺ቼ\u0b7e\ue480릂ꖄ\uf386\ue188\ue28aﺌ꾎ﾐ\ue692\uf894\uf596ﲘ\ue99a붜\uf69e튠莢쮤좦\udda8讪첬즮ힰ횲횴쎶\udcb8\udfba鶼\uddbe룀\ue3c2뇄꿆곈\uebca\ueacc\ue2ceꏐ뛒ꛔ\uf0d6律듚규ꯞ裠賢诤컦쟨쯪ꓬ觮퇰髲致ퟶ郸裺\uddfc髾瀀瘂搄欆紈搊ⴌ∎‐㼒㔔挖焘縚㴜栞䤠䰢䤤䈦न䠪䈬䬮吰䀲䄴䔶尸娺值Ἶ⡀あ敄⍆ⱈ⡊≌⭎㑐㝒答睖൘㍚㡜罞ɠ\u0c62Ťɦ\u1a68ὪὬ੮ၰṲ啴Ṷ\u0a78孺\u187cᙾ\uf580\ueb82\ue084\uf586ꦈﮊ\uec8cﶎ\ue290\uf692\uf194랖놘ﾚ\uf89c咽삠횢즤펦肨讪슬\uddae醰잲잴슶ힸ\ud8ba\udcbc쮾꓀Ꟃ\ue5c4ꏆ곈믊\ua8ccꇎ뗐뫒믔냖律꿚뗜뫞쇠胢諤諦蓨諪菬诮퇰鿲鳴駶鳸\udbfa鋼迾甀樂樄椆⤈Ⰺ\u200c缎瀐愒昔縖眘簚㨜ㄞĠ眢䨤ܦ娨嬪䠬䰮堰唲䰴᜶䴸区堼Ἶ╀♂♄⡆ⵈ≊⍌⡎煐⅒㑔⍖㱘筚㑜ㅞ䅠Ţᱤ፦౨ᡪ䅬佮Ѱr\u1074坶幸噺፼ᵾ\uf880\uf782\ue084\uf486꺈ꮊ\ue28cﾎ\ue590朗杖練\uea98뮚\uf49c\uf19e튠힢삤욦춨薪", num),
				PdfNamedAction.b("Ꚋ벌", num)
			};
			array[8] = new string[]
			{
				PdfNamedAction.b("\ue58a\uef8c\uf68e\ue590\uf692\ue694", num),
				PdfNamedAction.b("랊\ue98c\uea8e\uf290ﲒ\uf194ﺖ\uf798ﲚ붜\ued9e삠힢삤螦삨얪趬춮좰잲킴쒶螸", num),
				PdfNamedAction.b("\ud88aﶌ\uea8e\uf290朗\uf394ﺖﲘ\ue89a붜\ueb9e즠욢薤쎦첨좪슬쮮\ud8b0\uddb2튴鞶쮸\udaba즼\udabe\ue1c0ꫂꯄ\ue7c6ꯈ닊만\uaaceꋐ\ufdd2\uf5d4菖뇘뻚\ufddc볞軠蟢胤铦鷨駪裬軮鳰폲鳴蓶\ud9f8黺铼课椀昂眄✆礈樊缌簎琐眒㔔㼖紘縚笜縞吠伢儤ฦन䐪弬༮䔰䄲䀴夶娸娺䤼娾╀捂⅄≆㥈⹊⍌⭎㡐㵒㉔睖ⵘ㍚㡜罞ɠ\u0c62ࡤ੦ࡨժ६佮ᵰ\u1a72᭴ቶ奸ᑺർ\u0b7e\ue880\uec82\ueb84Ꞇ꺈Ꚋﶌ\uee8e\ue390\ue092ﲔ練ﺘ벚뎜뾞\uf5a0첢薤풦\ud9a8캪캬욮ힰ쪲閴쎶톸\udeba鶼\udbbe꓀ꃂ\uaac4ꏆꃈꗊ\uaacc\uefceꏐ닒ꇔ닖律닚돜\uffde菠諢釤铦짨鯪裬鷮퇰菲鳴迶鳸韺퇼\udffe琀瀂怄✆⸈☊缌渎攐瘒㈔㜖瘘欚検瘞丠䴢嘤ܦ䀨䔪帬嬮吰刲儴\u1936", num),
				PdfNamedAction.b("Ꚋ벌", num)
			};
			array[9] = new string[]
			{
				PdfNamedAction.b("ﮊ\uec8cﶎ\ue290朗ﮔ\uf096", num),
				null,
				PdfNamedAction.b("캊\ue38c\uee8e\uf390ﾒ\uf094랖\uf698\ue99a붜\uf19e캠힢薤펦솨캪趬\udfae킰솲운\udeb6ힸ\udcba鶼튾껀Ꟃꃄ\ue7c6뻈ꏊ\ua8ccꇎ\uf1d0럒냔듖뛘뿚드뇞蛠쏢韤蛦鷨軪췬蛮苰폲蛴蟶鳸飺铼駾栀昂愄✆℈Ⰺ\u200c愎猐樒愔爖樘㰚㴜瀞匠\u0322Ȥਦ嬨䨪夬䨮ᘰጲ娴䜶䴸刺刼儾㉀橂歄杆Hⵊ浌♎═獒㱔\u2456祘㵚㱜㍞በ٢䥤䝦ᵨ\u036a\u086c佮ተᱲᅴቶ\u0a78\u0f7a\u0f7c\u1a7e\ue080\uee82ꖄ\uee86愈ꮊ\ue98c\uea8e\uf290ﲒ\uf194\uf296ﶘ뮚ﲜ\uec9e膠쪢쎤螦삨\udfaa趬\ud8ae풰솲킴鞶춸즺좼톾ꋀꋂ뇄ꋆ귈\uebca만ꃎ\uf1d0\ua7d2뷔닖律볚드꧞蓠跢엤闦裨鿪裬쇮퇰뫲鏴ퟶ郸迺\uddfc雾爀⌂焄甆簈渊ℌ⼎攐笒瀔㜖紘縚縜瀞䔠䘢圤ܦ䨨太䠬丮䔰嘲䘴\u1b36\u1938伺似䨾⽀⁂⑄㍆ⱈ㡊浌⹎㽐㝒畔㍖㱘㡚㉜㭞Ѡ\u1062䕤٦䥨ᵪѬᵮհٲᑴ᭶奸\u177aᱼپ\ue480\uf182ꖄ\uf786ﮈ\ue48a\uea8cﶎ\uf490\ue092\ue694ﺖ\uef98ﺚ붜ﲞ캠잢삤풦\udda8\ud9aa좬캮\udcb0鎲슴\udeb6춸펺鶼쮾\ua9c0ꛂ\ue5c4듆\ua8c8ꛊ\ua8cc\uefceꗐꇒꃔ맖뫘뫚\ua9dc뛞軠跢엤韦蛨苪菬鯮苰폲鳴駶\ud9f8黺鳼鳾椀⌂昄栆洈渊\u200c洎紐簒瘔簖㜘", num),
				PdfNamedAction.b("\ue48a\ue38c", num)
			};
			array[10] = new string[]
			{
				PdfNamedAction.b("\ue58a\uee8c\ued8e캐\ue292\ue094ﺖ\ued98", num),
				PdfNamedAction.b("랊\ue08c\uee8e\ue990뎒ﮔ\ue296\uf498連\uf89c\ued9e膠첢쎤螦쪨쒪즬쪮醰톲\ud9b4\ud8b6\udab8킺캼膾", num),
				PdfNamedAction.b("\ude8aﺌ\uea8e놐\ue792ﶔ\uf296릘\uf59aﺜﶞ膠슢쮤쎦覨잪쾬삮햰쪲閴욶첸튺즼龾ꋀ곂ꯄꏆꃈ뿊\ua4ccꃎ뿐ꃒﯔ\uf7d6郘뷚\ufddc곞闠苢釤苦짨苪菬觮黰臲飴零跸鋺鋼釾℀樂瘄✆漈搊砌愎甐㌒猔砖欘㬚瀜瀞匠䘢Ԥ䐦䘨伪䠬༮匰弲娴吶券䠺ᴼ䬾⥀≂⭄杆⁈㡊浌♎㽐㝒㱔㑖㡘⽚㡜㭞䅠ᑢ\u0c64፦Ũ䭪ᥬݮᡰr啴ᡶॸ\u0f7aᑼၾ\uef80꾂ꖄ\uf386\ue188\uee8a권\ueb8e\uf490\uf092杖\uf396ﲘ\ue99a붜\ue89e좠쾢즤螦춨캪캬삮햰횲閴슶쪸튺펼\ud8be\ue1c0곂ꯄꯆ냈\uebca\ua4ccꇎ럐볒\ua7d4뫖룘꿚드냞迠쏢菤裦鳨藪觬쿮鏰雲鏴飶诸黺\uddfc课椀戂焄✆礈搊搌愎攐㴒㔔䈖樘爚猜砞Ġ圢䴤並娨ପ䈬嬮堰尲嬴᜶倸嘺䴼匾⡀♂㙄杆㵈⍊ⱌ㭎煐❒㵔㉖祘籚⽜㹞ᕠ٢䉤䝦٨ᥪ䵬䡮ὰᅲ\u0c74Ͷᱸ屺嵼\u0f7e\ue080\uf182\ue484\uea86\uec88ﾊ\ue88cﶎ놐朗\ue694랖\uec98\ue89a\uf89cﮞ膠힢쪤螦삨얪즬욮튰튲솴튶馸쾺햼\udabe\ue1c0꿂Ꞔ\ua8c6귈닊\uedcc뿎냐ꇒ듔뫖볘꿚룜귞쇠铢跤軦諨菪췬蛮苰폲致鿶鳸\udbfa鏼諾氀愂怄甆⤈搊欌⼎愐爒瘔簖簘漚㴜紞丠䜢尤ܦ䬨刪夬䨮䈰ጲ䄴弶尸\u1b3a夼娾≀ⱂ⅄≆㭈歊㩌♎㵐㽒畔㍖㱘㡚㉜㭞Ѡ䵢", num),
				PdfNamedAction.b("Ꚋ벌", num)
			};
			array[11] = new string[]
			{
				PdfNamedAction.b("\ue78a튌ﺎ\ue490朗\ue194", num),
				PdfNamedAction.b("랊\ue08c\uee8e\ue990뎒ﮔ\ue296\uf498連\uf89c\ued9e膠첢쎤螦얨쪪풬쪮쎰삲讴", num),
				PdfNamedAction.b("\ud88aﶌ\uea8e\uf290朗\uf394ﺖﲘ\ue89a붜\ueb9e즠욢薤쪦좨펪쒬슮쒰\udeb2閴\ud9b6첸횺\udfbc\udabe돀\ue3c2\uaac4ꇆ\ue9c8ꟊ곌뛎듐ꇒꛔ\uf7d6귘듚\ufddc믞蓠胢諤菦賨쯪诬胮菰폲铴駶胸\udbfa黼郾攀昂⠄攆攈搊渌搎", num),
				PdfNamedAction.b("Ꚋ벌", num)
			};
			array[12] = new string[]
			{
				PdfNamedAction.b("\ue68a튌ﺎ\ue490朗\ue194", num),
				PdfNamedAction.b("랊\ue08c\uee8e\ue990뎒ﮔ\ue296\uf498連\uf89c\ued9e膠첢쎤螦쮨슪\ud9ac辮솰\udfb2풴\ud9b6\udcb8좺莼", num),
				PdfNamedAction.b("\ud88aﶌ\uea8e\uf290朗\uf394ﺖﲘ\ue89a붜\ueb9e즠욢薤쪦좨펪쒬슮쒰\udeb2閴\ud9b6첸횺\udfbc\udabe돀\ue3c2\uaac4ꇆ\ue9c8꧊\ua4cc믎\uf1d0ꏒ맔뛖럘뻚껜\uffde闠賢엤菦賨裪苬诮铰폲鏴飶诸\udbfa鳼釾砀⌂昄栆洈渊\u200c洎紐簒瘔簖", num),
				PdfNamedAction.b("Ꚋ벌", num)
			};
			array[13] = new string[]
			{
				PdfNamedAction.b("ﮊ\ue28c\uec8e캐\ue292\ue094ﺖ\ued98", num),
				null,
				PdfNamedAction.b("\ud88aﶌ\uea8e\uf290朗\uf394ﺖﲘ\ue89a붜\ueb9e즠욢薤킦솨캪\ud9ac잮풰솲閴쎶톸\udeba鶼\udbbe꓀ꃂ\uaac4ꏆ곈맊\uedcc볎말볒ꃔ믖뷘ﯚ닜뇞跠髢엤菦賨裪苬诮铰폲雴飶鷸黺탼鷾洀氂昄氆稈⬊搌愎爐缒怔猖簘缚㴜瘞传\u0322儤伦䰨ପ䬬䘮䌰䀲䄴᜶䤸䤺刼堾㍀♂㙄㑆⁈⑊⍌潎㹐⅒ㅔ㉖⭘畚", num),
				PdfNamedAction.b("\ue48a\ueb8c\ue98e", num)
			};
			array[14] = new string[]
			{
				PdfNamedAction.b("\ue48a\ue38c\uea8e캐\ue792\ue594", num),
				null,
				PdfNamedAction.b("\ud88aﶌ\uea8e\uf290朗\uf394ﺖﲘ\ue89a붜\ue89e즠욢톤쾦첨\ud9aa趬\udbae\ud9b0횲閴펶\udcb8\ud8ba튼\udbbe꓀뇂\ue5c4듆ꇈ\ua4ca료ꏎ뗐\uf3d2뫔맖뗘ꋚ\ufddc믞蓠胢諤菦賨쯪駬蟮铰폲鏴黶诸裺觼\udffe甀樂椄戆⤈笊氌紎攐㌒稔焖㤘縚簜簞䤠\u0322儤並䔨个\u032c", num),
				PdfNamedAction.b("\ue48a\ueb8c\ue98e", num)
			};
			array[15] = new string[]
			{
				PdfNamedAction.b("\ue88a\ue28c\ue28e\ue190첒\ue194\ue596\uf898\uf59a\uee9c咽", num),
				null,
				PdfNamedAction.b("\ud88aﶌ\uea8e\uf290朗\uf394ﺖﲘ\ue89a붜\ue89e즠욢톤쾦첨\ud9aa趬\udbae\ud9b0횲閴풶횸횺춼킾꿀ꛂꯄ돆\ue9c8뿊뿌껎뿐ꃒ돔룖ꯘ뛚\ufddc뛞迠蟢賤蓦裨鿪裬诮퇰髲鯴ퟶ跸鏺飼\udffe戀氂愄戆稈缊缌樎瀐縒㔔搖焘琚栜猞䔠\u0322䜤䈦न帪帬䨮唰ᴲ", num),
				PdfNamedAction.b("\ue48a\ue38c", num)
			};
			array[16] = new string[]
			{
				PdfNamedAction.b("\uef8a\ue88c\ued8e\ue490\uf492", num),
				null,
				PdfNamedAction.b("\udb8aﾌ\ue68eﾐ\ue792떔\uf396ﲘ連\ue89c\uf89e욠쪢쮤삦覨욪좬\udcae슰튲튴튶쪸鮺쪼ힾ꓀귂\ue5c4ꛆꟈ\uebca\ua8cc뷎ꏐ볒\ua7d4\uf7d6냘\ua8da\ufddc뫞迠胢諤鋦蟨鿪裬鷮铰韲\udbf4", num),
				PdfNamedAction.b("\ue48a\ueb8c\ue98e", num)
			};
			array[17] = new string[]
			{
				PdfNamedAction.b("\ue88a\ue98cﲎ\ue590\ue192쪔ﺖ\uf798ﶚ\uf29c", num),
				null,
				PdfNamedAction.b("쾊\ue48cﲎ\ue190ﾒ\uf494\uee96릘\uf29a\uf39c咽캠톢좤욦\udda8슪슬솮醰튲ힴ\ud8b6첸쾺鶼쮾\ua9c0ꛂ\ue5c4꓆ꛈ꿊\ua8cc볎ꗐꇒ냔뛖듘\uf5da\ufddc诞觠諢雤쟦胨藪诬胮菰黲铴菶郸铺鏼\udffe栀瀂㼄✆\u0308☊ⴌ䈎瀐愒縔爖欘㬚渜稞䘠丢䀤䤦崨堪ബ央倰弲䀴制\u1938刺匼Ἶⱀ≂ⱄ⥆楈⩊⍌⭎煐❒㱔㭖㱘癚ⵜ㹞፠ᝢ䕤ས౨੪६੮Ͱr奴絶呸孺⥼ᙾ\ued80\ue682ꢄ\uf786\ue888力歷꾎\ufd90\uf692ﮔ\uf096\ued98\uf39a붜ﺞ쾠잢薤\ud7a6욨\ud8aa쒬\udbae\ud8b0\udcb2\udbb4鞶캸튺즼ힾ\ua8c0귂\ue5c4돆ꇈ껊\uedcc곎뻐럒냔𥳐\uaad8꿚꿜뫞胠転쯤", num),
				PdfNamedAction.b("\ue48a\ueb8c\ue98e", num)
			};
			array[18] = new string[]
			{
				PdfNamedAction.b("\ue58a\ue28c\uec8eﺐﾒ杖\ue596\uea98\ueb9aﲜﲞ쒠", num),
				null,
				PdfNamedAction.b("슊\uea8c\ue18eﺐ\ue192\uf094랖\uf898\uf59a\ue49c뾞슠첢즤좦\udba8\ud8aa\uddac캮튰횲閴\udeb6ힸ\uddba튼춾곀ꋂ뇄껆ꛈꗊ\uedccꛎ뿐\uf3d2ꇔ뿖볘ﯚ드닞胠蓢胤짦", num),
				PdfNamedAction.b("\ue48a\ueb8c\ue98e", num)
			};
			array[19] = new string[]
			{
				PdfNamedAction.b("\ue88a\ue28c\ue38eﺐ\ue192\ue694\ue796\uf898\uf89a\uf89c삞얠욢잤튦캨", num),
				null,
				PdfNamedAction.b("\udb8aﾌ\ue68eﾐ\ue792떔\uf396ﲘ連\ue89c\uf89e욠쪢쮤삦覨욪좬\udcae슰튲튴튶쪸鮺쪼ힾ꓀귂\ue5c4ꛆꟈ\uebca\ua8cc뷎ꏐ볒\ua7d4\uf7d6냘\ua8da\ufddc뫞迠胢諤鋦蟨鿪裬鷮铰韲헴黶韸\udbfa觼韾搀⌂昄栆攈搊缌簎愐爒瘔爖㤘瘚爜笞吠伢䀤द", num),
				PdfNamedAction.b("\ue48a\ueb8c\ue98e", num)
			};
			J2kImage.ᜀ = array;
			string[][] array10 = new string[17][];
			array10[0] = new string[]
			{
				PdfNamedAction.b("\uef8a\ue88c\ued8e\ue490\uf492", num),
				null,
				PdfNamedAction.b("\udb8aﾌ\ue68eﾐ\ue792떔\uf396ﲘ連\ue89c\uf89e욠쪢쮤삦覨욪좬\udcae슰튲튴튶쪸鮺쪼ힾ꓀귂\ue5c4ꛆꟈ\uebca\ua8cc뷎ꏐ볒\ua7d4\uf7d6냘\ua8da\ufddc뫞迠胢諤鋦蟨鿪裬鷮铰韲\udbf4", num),
				PdfNamedAction.b("\ue48a\ueb8c\ue98e", num)
			};
			array10[1] = new string[]
			{
				PdfNamedAction.b("\uef8a\ue48cﲎ\uf090\uf192璉\uf296욘\uf19a\ued9c궞ﺠ욢\udda4펦첨얪\udeac욮\udeb0\uddb2", num),
				PdfNamedAction.b("킊\ue28c\ue18e\ued90ﲒ\uf394\uf196쒘", num),
				PdfNamedAction.b("솊잌붎ꆐꎒꖔ랖\uf898\uee9a\ue99c\uf09e철슢톤캦쪨쪪솬쎮좰鎲풴펶\uddb8좺鶼醾ꯀ돂\uf7c4\ue7c6곈돊만\uaace뿐ꃒ볔룖럘ﯚꫜ럞蓠跢엤鋦髨苪菬裮퇰퓲鏴黶闸黺ꋼ駾渀焂栄昆紈Ⰺ戌缎攐稒稔礖㜘㬚䤜眞䠠倢Ԥ䠦夨弪䐬䀮弰ጲ儴帶䨸娺弼匾⑀あ敄⹆㵈歊㩌❎㑐㵒畔㡖㝘畚", num),
				PdfNamedAction.b("\ue48a\ueb8c\ue98e", num)
			};
			array10[2] = new string[]
			{
				PdfNamedAction.b("\ued8a\ue48c\ue38e\uf490첒\uf394\uf896\ueb98\uf69aﲜ\ueb9e", num),
				PdfNamedAction.b("킊\ue28c\ue18e\ued90ﲒ\uf394\uf196쒘", num),
				PdfNamedAction.b("\udb8a\uf88cﮎ\ue290뎒\ue194ﾖﲘ뮚힜쾞\ue4a0\ue4a2薤閦馨鮪鶬辮튰\udcb2톴튶쪸쾺쾼\udabeꃀ껂\ue5c4껆ꟈ\uebca곌\uefce鯐菒\ue7d4\uf7d6뿘닚뇜뫞쇠藢諤闦蓨諪駬쿮蛰臲铴蟶觸黺迼퇾", num),
				PdfNamedAction.b("\ue48a\ueb8c\ue98e", num)
			};
			array10[3] = new string[]
			{
				PdfNamedAction.b("ﮊﶌ\ue78e캐\ue792ﲔﮖﲘ", num),
				PdfNamedAction.b("킊\ue28c\ue18e\ued90ﲒ\uf394\uf196쒘", num),
				PdfNamedAction.b("\udb8a\uec8c\uec8e敖\ue092떔\ue396\uf198ﺚ붜\uef9e삠삢캤슦\udda8讪얬쪮킰ힲ킴얶쪸鮺풼톾\ue1c0럂귄ꋆ\ue9c8뿊\ua4ccꏎ듐\uf3d2뷔닖룘뿚룜귞鋠췢", num),
				PdfNamedAction.b("\ue48a\ueb8c\ue98e", num)
			};
			array10[4] = new string[]
			{
				PdfNamedAction.b("ﮊﶌ\ue78e캐ﺒ\uf494ﺖ\uf798", num),
				PdfNamedAction.b("킊\ue28c\ue18e\ued90ﲒ\uf394\uf196쒘", num),
				PdfNamedAction.b("\udb8a\uec8c\uec8e敖\ue092떔\ue396\uf198ﺚ붜\uef9e삠삢캤슦\udda8讪얬쪮킰ힲ킴얶쪸鮺풼톾\ue1c0럂귄ꋆ\ue9c8ꛊ곌ꛎ뿐\uf3d2뷔닖룘뿚룜귞쿠", num),
				PdfNamedAction.b("\ue48a\ueb8c\ue98e", num)
			};
			string[][] array11 = array10;
			int num6 = 5;
			string[] array12 = new string[4];
			array12[0] = PdfNamedAction.b("ﮊ\ueb8c\ue68e\ufd90\uf692", num);
			array12[1] = PdfNamedAction.b("랊\ueb8c\ue68e\ufd90\uf692ﮔ\uf696\uf498ﺚ붜\uf09e잠莢쒤햦캨\udeaa사쪮\udfb0잲운鞶\udfb8튺톼\udabe\uffc0", num);
			array12[2] = PdfNamedAction.b("잊\ue28c\uee8e\uf590\ue092떔\ue396\uf198ﺚ붜ﺞ펠쒢키쪦첨얪\ud9ac\udcae醰햲잴\ud8b6풸鮺즼ힾ꓀\ue3c2뛄럆곈\ua8ca\ua4cc\ua9ce룐뛒뇔\uf7d6뿘닚뇜뫞쿠쏢ꓤ闦軨黪胬諮鿰蟲蛴ퟶ跸鏺鳼课℀戂眄戆⤈砊紌樎爐稒猔縖簘缚㴜瀞传\u0322儤伦䰨ପ丬䀮尰帲吴夶崸\u1b3a儼嘾⽀♂敄⡆㽈⹊㽌㵎㡐㝒ご睖ⵘ㍚㡜罞\u0e60\u0d62dᑦ䥨൪Ὤnᱰ卲Ŵὶᱸ孺᭼ᙾ\ued80\ue682ꮄ趆\udd88\ue38a\ue88c꾎\uf090\ue192\uf294\ue296\uf498ﺚ\uf39c\ueb9e튠莢쎤캦얨캪趬욮슰鎲풴鞶쪸튺킼쾾귀ꛂ\ue5c4돆곈돊만\uefce럐뫒맔닖律곚드ꯞ觠쏢諤触賨쯪賬鷮雰蛲飴鋶韸迺\uddfc迾搀焂┄欆怈攊栌⼎縐甒㔔挖焘縚㴜礞丠伢䤤䠦帨䈪䌬䠮ᄰ唲娴䔶吸ĺ㜼Ἶ慀罂⑄㕆⹈㹊⁌⩎㽐❒畔㥖㡘㙚㡜慞屠形Ѥᕦ\u0e68Ṫl੮ὰݲ啴Ŷᡸ\u177aࡼ\u1a7e뾀覂첄\ue186ꦈﾊ\ue58c\uea8e놐\uf292\ue794\uf096\uec98\uf69a\uf89c\uf19e햠莢첤풦覨쒪쮬辮펰\udcb2\udab4\udbb6\udcb8\udaba펼龾뗀뫂뗄ꋆ\ue9c8\ue3ca\ua4cc\ue1ce듐\ufdd2\uf5d4뻖귘\ua8da\ufddc꿞鏠蛢雤苦蟨裪裬쿮藰蛲蟴駶諸\udbfa鳼\udffe最昂搄猆簈礊栌⼎縐紒㰔㬖㤘漚甜稞传\u0322儤伦䰨ପਬ䀮弰ᐲᔴ䄶堸场䠼娾慀㝂い㕆❈㡊浌♎═獒㩔㥖畘筚⩜㝞ࡠརd䝦ᵨ\u036a\u086c佮噰ᱲ፴ᅶ幸孺\u0b7cṾ\ued80\uf682\ue084Ꞇﶈﺊﾌ\ue18e\ue290뎒ﲔ\ue396릘\uf49aﮜ咽辠莢\uf1a4쾦첨讪첬\uddae횰욲\ud8b4튶ힸ쾺鶼톾ꃀ껂ꃄ\ue7c6귈\ua4ca\ua8cc볎\uf1d0뷒뫔ꏖ律닚돜볞跠離臤苦짨鿪藬諮퇰퓲\ud8f4탶\ud9f8铺迼\udffe☀⠂∄✆樈挊氌紎瀐瀒愔爖欘㔚㴜匞丠䴢䈤ܦ䔨䈪䌬䨮䈰ጲ嘴嘶圸\u1b3a弼娾慀⅂㝄⡆≈⹊⍌潎㡐㵒⅔㡖祘⡚㡜⥞ѠᅢѤ୦䥨ݪѬŮᑰr啴ᕶx孺ॼ\u1a7e\uf380\uee82\uec84\ue986\ue888ﾊ\ue48c\ue18e\uf690뎒\ue194ﾖﲘ\uf69a붜\ue89e좠힢춤螦躨貪莬辮ﶰ\udab2\udbb4튶쪸鮺캼쮾ꃀ뇂뇄껆ꟈ곊\uedcc룎룐\ua7d2뷔\uf7d6ﻘ\uf8da\ufadc\uffde胠釢胤쟦諨蓪菬鳮飰韲郴藶鳸鿺\uddfc黾爀⌂昄栆搈昊栌愎攐怒㬔㜖䴘猚琜氞Ġ䰢唤匦䀨䐪䌬༮堰䀲ᔴ夶嘸伺ᴼ䴾⑀⁂い㕆㩈≊㭌⩎歐獒㑔㥖⁘筚穜⽞ݠ\u0a62।ɦ乨䭪౬ᵮᙰٲᡴቶ\u1778\u0f7a嵼Ṿ\uf180\uf382\ue084\ue686ﮈ\ue28a\ue38c\ue88e놐朗ﮔ랖\ued98\uf39a\uf89c뾞잠쪢즤슦覨슪\udeac辮\ud8b0풲\udbb4\ud8b6쮸\udeba\ud9bc醾", num);
			array11[num6] = array12;
			array10[6] = new string[]
			{
				PdfNamedAction.b("ﾊ\ue48c\ue38e\uf490첒\ue594\uf696\ueb98\uef9a\uee9c", num),
				PdfNamedAction.b("랊ﶌ\uee8e\uf290\uf892\uf094\ue396\uea98뮚\ued9c爵펠莢톤캦얨캪肬\udfae킰솲솴覶", num),
				PdfNamedAction.b("\udf8a\ue58c\ue68e\ue290뎒杖\ue796\ued98\uf29a\uf29c\uf19e膠킢햤슦쪨슪쮬욮풰삲閴쎶톸\udeba鶼튾ꃀ믂계\uaac6볈ꛊ\uedccꇎꓐ뻒럔닖ꯘﯚ닜맞쇠鏢蓤蓦苨軪駬鳮퇰蟲髴ퟶ釸髺诼髾℀樂欄✆昈攊栌⼎攐稒礔爖㐘欚簜洞唠ഢԤᜦन䘪䠬丮弰䀲ᔴ帶圸堺儼䨾╀♂敄♆╈❊浌㽎ぐげ㹔㉖ⵘ⡚絜㙞འ䍢\u0364\u0e66᭨ᡪᥬ佮հ\u1a72ᥴቶ呸\u0b7aᱼൾ\uf580ꎂ\uea84\ue186ꦈ\uee8a\uec8c\uec8e戀뎒\ue194ﺖ\uf598ﺚ", num),
				PdfNamedAction.b("뮊", num)
			};
			array10[7] = new string[]
			{
				PdfNamedAction.b("ﾊ\ue48c\ue38e\uf490\ue092", num),
				PdfNamedAction.b("랊\ue38c\ue08eﲐ朗ﮔ\uf696\uf598뮚\ue99c\uf69e춠욢薤킦삨쾪\ud9ac잮辰鎲覴\ud9b6횸횺풼톾ꃀ꿂\ue5c4돆ꃈꟊ\ua8cc\uefce말뛒볔냖뇘꿚\ue3dc", num),
				PdfNamedAction.b("\udf8a\ue58c\ue68e\ue290뎒杖\ue796\ued98\uf29a\uf29c\uf19e膠킢햤슦쪨슪쮬욮풰삲閴쎶톸\udeba鶼튾ꃀ믂계\uaac6볈ꛊ\uedcc믎룐뿒냔\uf7d6뷘닚냜뫞迠郢賤裦蟨飪췬鯮黰폲胴蓶鳸헺\uddfc뛾最⌂朄栆紈挊ⴌ欎砐縒瀔礖樘爚爜焞删\u0322䐤唦䰨ପᴬ༮䔰嬲倴夶\u1938唺刼Ἶ㕀⩂⥄⹆❈ⱊ浌♎≐獒\u2054\u2456㱘㽚獜", num),
				PdfNamedAction.b("뮊권뾎", num)
			};
			array10[8] = new string[]
			{
				PdfNamedAction.b("力\ue88c\ue98e", num),
				PdfNamedAction.b("랊\uf58c놎놐꾒\uec94ꦖ", num),
				PdfNamedAction.b("\ud88a\ue88cﮎ\ue290뎒\ue194ﾖﲘ뮚\uf29c\ued9e좠쒢첤즦覨쒪쮬辮얰\udbb2킴鞶킸횺\udcbc\ud8be꓀\ue3c2계꧆\ue9c8뿊ꗌ\uaace\uf1d0냒듔맖꿘뫚껜\uffde鋠髢雤鏦賨蛪쏬쿮룰蟲헴蓶鳸迺軼\udffe甀欂怄✆樈搊戌紎甐稒笔瘖洘縚㴜瀞䜠\u0322儤伦䰨ପ夬䀮䄰Ḳ头制弸伺ᴼ尾⹀ㅂ⭄≆㭈歊≌⥎煐❒㵔㉖祘㉚ぜ㹞٠٢䕤ᕦ౨൪\u086cᵮᑰᵲᙴቶ奸ᱺ\u0f7cᙾ\ue580꾂ꖄ\uf086\ue088ﾊ\ue58c꾎\ue390\uf692\ue694\ue796ﲘ\uf89a\ue99c뾞햠첢薤펦솨캪趬첮킰\uddb2쎴횶쪸鮺튼춾\ua8c0꓂계꧆", num),
				PdfNamedAction.b("뮊권뾎", num)
			};
			array10[9] = new string[]
			{
				PdfNamedAction.b("ﾊﾌ\uea8e\uf790", num),
				PdfNamedAction.b("랊\uf58c놎놐꾒\uec94ꦖ", num),
				PdfNamedAction.b("\ud88a\ue88cﮎ\ue290뎒\ue194ﾖﲘ뮚\uf29c\ued9e좠쒢첤즦覨쒪쮬辮얰\udbb2킴鞶춸튺톼\udabe\ue1c0돂꓄뗆뷈ꋊ만ꛎ뻐뷒볔맖뻘ﯚ닜뇞쇠韢跤苦짨駪裬觮铰臲郴駶髸黺\uddfc飾猀樂愄⬆⤈簊搌笎礐㌒朔爖樘欚砜簞唠\u0322儤䠦न弪䔬䨮ᄰ倲吴夶伸娺丼Ἶ⹀ㅂⱄ⁆⁈╊捌潎Ր㭒ご睖⽘㩚ㅜ⩞Ѡ䍢\u0a64Ŧ䥨䱪ᕬ䡮兰孲剴\u0e76幸剺嵼౾\uf180\ue682\ue684\uee86\uef88\ue28a\ue88c\ueb8e놐\uf092\uf494練릘\uf59a\uf29c\ueb9e膠솢삤螦얨쪪\udfac좮풰솲閴쎶톸\udaba펼龾뗀ꯂꃄ\ue7c6\ueec8돊\ueacc\uefce뻐뷒냔\uf7d6\uaad8ꯚ룜볞裠藢賤苦跨쯪蓬臮퇰蟲鷴鋶\ud9f8觺飼駾℀氂甄猆怈搊挌ℎ", num),
				PdfNamedAction.b("뮊권뾎", num)
			};
			array10[10] = new string[]
			{
				PdfNamedAction.b("力\uec8cﮎ\uf490", num),
				PdfNamedAction.b("랊\ue28c搜\ue590\ue392\ue094\ue396릘連\uf49c\ueb9e펠슢톤슦覨슪쎬辮펰쎲어覶", num),
				PdfNamedAction.b("\udf8a\ue58c\ue68e\ue290뎒ﲔ\ue496릘\uef9a\uf59c爵膠첢키펦\ud9a8\udeaa\ud9ac辮펰\udab2솴얶\ud8b8쾺\ud8bc龾껀ꗂ\ue5c4돆ꇈ껊\uedcc곎뻐럒냔ꓖ귘\ua9da룜뻞賠쏢賤触짨觪蓬鯮苰폲藴鋶诸\udbfa跼雾礀昂椄⤆⤈尊攌樎缐㌒瀔昖氘稚焜㼞唠䰢Ԥਦᠨܪബ䄮帰ጲ尴娶堸尺堼Ἶ⡀ⵂ⍄⡆㭈♊ⱌ㭎㡐㱒㭔睖煘㥚㡜ⱞࡠݢd䝦ᡨṪ౬Ůհ\u1a72\u0f74ᙶ൸ቺቼᅾꆀ\ue682\ue384\ue186\uec88\ue88a歷ﲎ뢐뎒ﲔ\ue496릘ﾚ\uf49c\uec9e슠슢\ud7a4쎦첨쾪趬쮮쒰솲\udcb4\ud9b6\udeb8鮺\udebc킾곀돂럄ꋆ뫈룊\ua4ccꃎ뿐\ufdd2\udfd4駖뛘꿚룜\ue5de쇠ꫢ诤쟦鷨菪裬쿮鋰鋲蛴鋶\ud9f8賺闼髾猀昂┄\u2006␈洊搌挎琐䰒猔砖欘瘚簜欞ؠ\u0322䨤圦崨䈪䈬䄮ᄰ娲䘴᜶䰸䠺堼嬾浀捂ㅄ⽆ⱈ歊㽌⩎≐♒㥔⍖じ㕚㩜罞ݠ\u0a62।ɦ䥨٪౬᙮兰\u1b72ᑴŶᱸ孺ᱼ彾\ued80\ue282\uf784\ue086\uec88力권\ued8e\uf890\ue792\ue794\uf696\ued98ﺚ뎜", num),
				PdfNamedAction.b("Ꚋ벌", num)
			};
			array10[11] = new string[]
			{
				PdfNamedAction.b("\ue78a\ue28cﲎ\ue290ﾒ\uf094\ue496\uea98", num),
				PdfNamedAction.b("킊\ue28c\ue18e\ued90ﲒ\uf394\uf196쒘", num),
				PdfNamedAction.b("\ud88aﶌ\uea8e\uf290朗\uf394ﺖﲘ\ue89a붜ﺞ膠쾢쪤풦\udaa8잪좬\udcae슰鎲횴\ud8b6풸쮺쾼\udabe닀냂계\ua8c6ꟈ\uebcaꯌꃎꏐ\uf3d2ꇔ뿖볘ﯚ룜뇞苠賢臤苦鯨엪췬믮駰髲蛴ퟶ雸诺觼雾渀洂瘄✆怈砊ⴌ樎怐昒簔愖砘眚砜焞唠\u0322儤䠦न帪帬䨮ᄰ䄲倴䄶尸䤺丼嘾⍀⽂⁄杆㡈㹊ⱌⅎ═㩒⽔㙖ⵘ㉚㉜ㅞ䅠䭢䉤䩦㡨ὪᑬὮᑰ卲ݴቶ\u0f78Ṻ\u0f7c౾\ue880\ue182\ue984\ue286꺈ꊊ권\uee8eﾐ\uf792떔ꊖ\ue198ꢚ붜\ue89e삠햢삤쮦첨\udfaa趬즮\ud8b0\udfb2솴튶쮸좺鶼쾾ꃀꫂ럄\ue7c6\ue1c8\uecca\ue0cc觎럐뫒맔ꏖ볘\ua9da껜\uffde雠훢鷤퓦컨싪쏬쿮뿰鳲致鋶\ud9f8迺闼黾甀⌂焄漆怈砊ⴌ怎愐朒簔砖眘㬚縜縞传䴢䨤匦न䤪䠬༮䐰䀲倴匶\u1938䰺吼䬾⥀捂扄橆㭈⩊㥌⩎癐絒畔Vㅘ㹚㍜罞ᕠ\u0b62\u0c64ᑦ䥨Ѫᵬ\u1b6eᡰᱲ᭴坶ၸࡺ嵼ၾ\ue780\ue582ꦄꞆﶈ\ue38a\ue88c꾎\ue090\ue692\uf494練\ued98\uf29a\ue79cﺞ햠쪢쪤즦覨\udfaa풬\udfae풰鎲풴\ud9b6\uddb8鮺즼ힾ꓀\ue3c2ꏄ껆ꗈ뿊\ua8cc뷎ꋐ\uf3d2ꗔ뛖냘\ua9da\ufddc뛞鋠쏢臤苦迨苪菬諮闰폲韴軶\ud9f8\udcfa탼껾甀稂甄戆⸈⬊氌愎甐㌒㈔㨖弘級琜猞唠䘢圤否ศପ弬䨮䈰䌲倴吶䴸刺䬼娾ⵀ㩂歄", num),
				PdfNamedAction.b("\ue48a\ueb8c\ue98e", num)
			};
			string[][] array13 = array10;
			int num7 = 12;
			string[] array14 = new string[4];
			array14[0] = PdfNamedAction.b("\ue28a", num);
			array14[1] = PdfNamedAction.b("랊\ue48c\ue28e\uf090\uf492\uf094랖ﾘ\uf29a\uf19c爵龠莢ﺤ讦閨슪사캮횰횲閴톶킸ힺ\ud8bc膾\ue1c0飂\ue9c4\ufbc6ꃈꛊ곌꣎듐\uf3d2돔뻖뗘뻚\ue3dc\uffde쿠췢쯤쟦듨뛪", num);
			array14[2] = PdfNamedAction.b("욊\uec8c\ue18e\uf590\uf292\ue194\uf896\ueb98\ue29a붜ﺞ펠쒢키쪦첨얪\ud9ac膮醰\ue7b2\uddb4\udeb6쪸鮺튼쾾뗀ꫂ\uaac4꧆\ue9c8룊뷌\uaace닐뫒돔뻖볘\ua8da\ufddcꯞ觠蛢엤触裨蛪裬쿮黰闲헴菶釸黺\uddfc雾漀猂瀄猆⤈戊怌渎瘐瘒㔔焖瀘眚砜氞༠\u0322氤䄦न堪䠬央吰䄲吴嬶\u1938刺值帾♀♂敄ⅆ⁈❊⡌㱎煐㉒❔㉖祘⭚⽜ぞᝠ\u0a62Ťɦ൨䝪䵬\u1b6eᥰᙲ\u0c74坶ᅸ\u1a7a\u0b7c\u1a7eꆀ\uf782\uea84Ꞇ\ueb88\uee8a권ﲎ\uf490\ue392\uf494\ue596\uf898\uef9a\uf89cﮞ膠솢\udca4螦쪨쒪사슮킰삲閴\udeb6ힸ鮺즼ힾ꓀\ue3c2ꛄ\ua8c6\ua4c8ꛊ곌ꇎ뗐\uf3d2맔뻖럘뻚\uf3dc\uffde닠離闤韦蛨駪駬諮闰폲鏴飶诸雺鳼课爀⌂搄甆氈⬊崌䠎尐㌒㴔攖砘氚㐜㌞Ġ猢甤樦न\u032a弬丮䘰ᨲᔴ嘶圸强ᴼ漾ـ\u1b42楄杆㹈⍊\u244cⱎ㥐獒㱔\u2456祘㩚絜ⱞࡠ\u0e62ᕤ୦౨䭪\u086cᝮհᙲ᭴Ѷၸᑺ፼彾\uee80\ue582ꖄ\uf386\ue188\uee8a권\udf8e횐\ude92떔\uf196\uf098\uf79a\uf89c뾞잠첢\ud7a4쪦좨\udfaa趬즮\udeb0솲閴쒶킸햺\udabc펾꓀\ue3c2ꛄ\ua8c6\ua4c8믊ꋌꇎ듐뷒ꇔ\uf7d6뷘뫚\ua9dc뻞쇠郢郤韦駨蓪鿬鯮飰鷲鋴ퟶ飸觺鿼雾甀焂搄甆瀈⬊漌明攐眒瀔朖洘猚渜ㄞĠ樢䌤ܦ崨䌪䠬༮吰䬲䄴制圸䠺吼倾⽀捂ⱄ㑆楈汊捌㽎㙐㹒牔策祘\u0b5a\u1a5c\u125e䱠ᅢѤၦ䥨൪Ѭ\u036eᑰ卲፴ᡶ\u0b78ᙺᱼ\u0b7eꆀ\uea82\uf684Ꞇ\ue888\uf88aﺌ搜ﲐ\uf692\uf194뮖릘\uf29aﮜ뾞햠쮢삤螦첨펪\ud9ac쪮\udfb0삲\udcb4\ud8b6ힸ鮺풼첾\ue1c0\ue4c2\uebc4럆마ꛊ\ueacc\ue3ce\uf1d0菒藔髖\uf4d8\ua9da볜\ua8de쇠藢賤详賨쯪诬胮菰黲铴菶\ud9f8鋺軼\udffe怀瀂瘄爆搈渊椌⌎ㄐ簒愔编簘椚樜瘞删䘢Ԥ眦渨猪ബ䤮堰弲倴᜶弸吺似刾\u2040㝂敄⹆㩈歊ⱌ㱎≐♒㡔㉖㵘畚絜ཞ♠\u2e62䕤٦ݨཪ䵬㽮ⅰ㹲啴ᅶၸ\u177a\u187c౾ꆀ\ue282\uf784\ue286ꦈ\uea8aﺌﲎ\ue490ﺒ\uf094\uf396릘\uef9a\uf29c뾞쎠욢薤龦覨즪쒬\udbae슰鎲톴튶\udcb8쮺鎼龾胀\ue3c2\ua8c4닆ꗈ뿊\ua4cc\ue2ce닐볒룔Ꟗ뛘뗚룜뇞闠쏢賤諦裨質裬쿮鋰鋲鯴ퟶ鯸黺\uddfc賾焀昂昄渆漈戊栌欎ㄐ焒气㜖簘爚検眞䐠儢Ԥ否夨个丬䘮地䨲尴夶常\u1b3a丼娾㝀♂㝄♆╈歊ᵌ\u1f4e᱐獒㑔㥖㵘瑚㉜ⵞ䅠㍢≤㽦䥨൪Ѭ\u036eᑰr奴坶ᙸॺ嵼ᵾ\uf880ꎂ\uf684\uf786\uec88\ue88a\ue48c\ue98e\ue890朗ﮔ\uf096릘\uf49a\uf39c爵膠\uf3a2\uf5a4\ueaa6覨춪쒬쎮풰鶲", num);
			array13[num7] = array14;
			string[][] array15 = array10;
			int num8 = 13;
			string[] array16 = new string[4];
			array16[0] = PdfNamedAction.b("\ue48a", num);
			array16[1] = PdfNamedAction.b("랊\ueb8c\ue68e\ufd90\uf692떔練\uf898\uf69a\uf89cꆞ", num);
			array16[2] = PdfNamedAction.b("욊\uec8c\ue18e\uf590\uf292\ue194\uf896\ueb98\ue29a붜ﺞ펠쒢키쪦첨얪\ud9ac膮醰\ue7b2\uddb4\udeb6쪸鮺튼쾾뗀ꫂ\uaac4꧆\ue9c8룊뷌\uaace닐뫒돔뻖볘\ua8da\ufddcꯞ觠蛢엤触裨蛪裬쿮黰闲헴菶釸黺\uddfc郾琀眂甄爆紈⬊欌明紐瘒㔔挖瘘㬚樜眞䠠䀢䴤ܦ崨䌪䠬༮到尲儴制䨸伺似娾\u2040⹂敄う⁈❊⅌潎㍐㙒畔⁖⭘㉚⥜⭞Ѡ\u0d62䭤", num);
			array15[num8] = array16;
			array10[14] = new string[]
			{
				PdfNamedAction.b("ﶊ\ue88cﶎ\uf390ﲒ\ue694\uf296", num),
				null,
				PdfNamedAction.b("\udb8aﾌ\ue68eﾐ\ue792\ue694랖\uf098\uf59aﮜ\uf09e펠캢쒤펦삨쒪쎬辮킰톲\udab4슶춸鮺즼ힾ꓀\ue3c2\uaac4ꗆ뷈\uaaca\ua4ccꇎ듐럒\uf5d4뗖냘꿚\ufddc곞闠釢胤蛦蓨엪", num),
				PdfNamedAction.b("\ue48a\ue38c", num)
			};
			array10[15] = new string[]
			{
				PdfNamedAction.b("ﶊ", num),
				PdfNamedAction.b("킊\ue28c\ue18e\ued90ﲒ\uf394\uf196쒘", num),
				PdfNamedAction.b("\udb8aﾌ\ue68eﾐ\ue792\ue694랖\uef98ﺚ\uef9c\uec9e좠첢쮤螦좨얪즬辮튰\udcb2어캶쮸튺\udabcힾ뗀\ue3c2계꧆꿈\ua4ca뿌ꋎ냐\ua7d2볔룖럘\uf5da", num),
				PdfNamedAction.b("\ue48a\ueb8c\ue98e", num)
			};
			array10[16] = new string[]
			{
				PdfNamedAction.b("ﺊ", num),
				PdfNamedAction.b("킊\ue28c\ue18e\ued90ﲒ\uf394\uf196쒘", num),
				PdfNamedAction.b("\udb8aﾌ\ue68eﾐ\ue792\ue694랖\uec98\ue89aﲜ\uf89e쒠莢첤즦쾨쒪\udfac슮킰잲\udcb4\ud8b6ힸ閺鶼\uf6beꟀ\ue3c2뛄럆곈\ua8ca\ua4cc\ua9ce룐뛒뇔\uf7d6룘럚뇜\uffde軠韢跤苦鯨쯪賬鷮雰蛲飴鋶韸迺軼\udffe⤀昂約搆氈笊礌⼎㘐攒㈔㸖㤘稚漜稞Ġ䨢䈤䤦䘨太䠬䬮", num),
				PdfNamedAction.b("\ue48a\ueb8c\ue98e", num)
			};
			J2kImage.ᜁ = array10;
		}

		// Token: 0x04005CE6 RID: 23782
		private static string[][] ᜀ;

		// Token: 0x04005CE7 RID: 23783
		private int[] \u2460\u008A\u00A4\u008D;

		// Token: 0x04005CE8 RID: 23784
		private string \u2609\u00AC\u009C\u0094;

		// Token: 0x04005CE9 RID: 23785
		private int \u2460\u00A1\u00AD\u0082;

		// Token: 0x04005CEA RID: 23786
		private long \u25D8\u00A6\u0087\u0099;

		// Token: 0x04005CEB RID: 23787
		private byte[] \u25D9\u008F\u00A9\u00A4;

		// Token: 0x04005CEC RID: 23788
		private static string[][] ᜁ;
	}
}
