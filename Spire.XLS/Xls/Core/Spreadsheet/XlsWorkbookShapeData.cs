using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Parser.Biff_Records.MsoDrawing;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;

namespace Spire.Xls.Core.Spreadsheet
{
	// Token: 0x0200062A RID: 1578
	public class XlsWorkbookShapeData : XlsObject, ICloneParent
	{
		// Token: 0x06006084 RID: 24708 RVA: 0x003D0D40 File Offset: 0x003CFD40
		static XlsWorkbookShapeData()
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
			XlsWorkbookShapeData.ᜀ = new MsoBlipType[]
			{
				MsoBlipType.msoblipEMF,
				MsoBlipType.msoblipWMF,
				MsoBlipType.msoblipPICT
			};
			XlsWorkbookShapeData.ᜇ = new Dictionary<MsoBlipType, XlsWorkbookShapeData.ᜀ>();
			XlsWorkbookShapeData.ᜇ.Add(MsoBlipType.msoblipEMF, new XlsWorkbookShapeData.ᜀ(980, 4, 2, 61466));
			XlsWorkbookShapeData.ᜇ.Add(MsoBlipType.msoblipWMF, new XlsWorkbookShapeData.ᜀ(534, 4, 3, 61467));
			XlsWorkbookShapeData.ᜇ.Add(MsoBlipType.msoblipPNG, new XlsWorkbookShapeData.ᜀ(1760, 6, 6, 61470));
			XlsWorkbookShapeData.ᜇ.Add(MsoBlipType.msoblipJPEG, new XlsWorkbookShapeData.ᜀ(1130, 5, 5, 61469));
		}

		// Token: 0x06006085 RID: 24709 RVA: 0x003D0E10 File Offset: 0x003CFE10
		internal XlsWorkbookShapeData(spr\u1DF5 A_0, object A_1, XlsWorkbook.ᜁ A_2)
		{
			int num = 1;
			this.ᜁ = new List<sprᜪ>();
			this.ᜂ = new List<spr\u1D3B>();
			this.ᜄ = new Dictionary<spr\u1DD2, sprᜪ>();
			base..ctor(A_0, A_1);
			if (A_2 == null)
			{
				throw new ArgumentNullException(RecordTableEnumerator.b("䐶儸娺䴼娾ـ♂ㅄ㍆ⱈ㥊", num));
			}
			this.ᜅ = A_2;
			this.ᜀ();
		}

		// Token: 0x06006086 RID: 24710 RVA: 0x003D0E78 File Offset: 0x003CFE78
		private void ᜀ()
		{
			int num = 12;
			for (;;)
			{
				this.ᜃ = base.FindParent(typeof(XlsWorkbook)) as XlsWorkbook;
				if (this.ᜃ == null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0078;
				}
			}
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㉁╃㑅ⵇ⑉㡋", num), RecordTableEnumerator.b("ቁ╃㑅ⵇ⑉㡋湍㽏け㹓㍕㭗⹙籛㵝şౡ\u0a63॥ᱧ䩩\u0e6b୭偯ᑱ\u1b73\u0375ᙷṹ剻", num));
			IL_0078:
			if (false)
			{
			}
		}

		// Token: 0x06006087 RID: 24711 RVA: 0x003D0F04 File Offset: 0x003CFF04
		internal void ᜀ(spr\u23E6 A_0)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 8;
				for (;;)
				{
					int num3;
					int count;
					List<spr\u1D3B> list;
					switch (num2)
					{
					case 0:
						goto IL_0075;
					case 1:
						goto IL_008D;
					case 2:
					{
						MsoRecords msoRecords;
						if (msoRecords != MsoRecords.msofbtOPT)
						{
							num2 = 7;
							continue;
						}
						goto IL_00CA;
					}
					case 3:
						num2 = 2;
						continue;
					case 4:
					{
						MsoRecords msoRecords;
						if (msoRecords != MsoRecords.msofbtBstoreContainer)
						{
							num2 = 11;
							continue;
						}
						spr\u1D3B spr_u1D3B;
						spr\u1C27 spr_u1C = (spr\u1C27)spr_u1D3B;
						this.ᜀ(spr_u1C);
						num2 = 14;
						continue;
					}
					case 5:
					{
						if (num3 >= count)
						{
							num2 = 15;
							continue;
						}
						spr\u1D3B spr_u1D3B = list[num3];
						MsoRecords msoRecords = spr_u1D3B.\u1717();
						num2 = 4;
						continue;
					}
					case 6:
						goto IL_00CA;
					case 7:
						num2 = 9;
						continue;
					case 9:
					{
						spr\u1D3B spr_u1D3B;
						this.ᜂ.Add(spr_u1D3B);
						num2 = 6;
						continue;
					}
					case 10:
						goto IL_0115;
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008D;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num2 = 12;
							continue;
						}
						break;
					case 12:
					{
						MsoRecords msoRecords;
						if (msoRecords != MsoRecords.msofbtDgg)
						{
							num2 = 3;
							continue;
						}
						spr\u1D3B spr_u1D3B;
						this.ᜈ = (spr\u2412)spr_u1D3B;
						num2 = 1;
						continue;
					}
					case 13:
						goto IL_0115;
					case 14:
						goto IL_00CA;
					case 15:
						return;
					}
					if (A_0 == null)
					{
						num2 = 0;
						continue;
					}
					sprᬈ sprᬈ = (sprᬈ)A_0.ᜃ()[0];
					list = sprᬈ.ᜀ();
					num3 = 0;
					count = list.Count;
					num2 = 10;
					continue;
					IL_00CA:
					num3++;
					num2 = 13;
					continue;
					IL_008D:
					goto IL_00CA;
					IL_0115:
					num2 = 5;
				}
				IL_0075:
				throw new ArgumentNullException(RecordTableEnumerator.b("娽㈿⍁㍃Ņ㩇╉㥋㹍", num));
			}
			}
		}

		// Token: 0x06006088 RID: 24712 RVA: 0x003D1114 File Offset: 0x003D0114
		private void ᜀ(spr\u1C27 A_0)
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				int num2 = 3;
				for (;;)
				{
					int num3;
					int count;
					List<spr\u1D3B> list;
					switch (num2)
					{
					case 0:
						goto IL_00C2;
					case 1:
						goto IL_0069;
					case 2:
						return;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E4;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 4:
						goto IL_00C2;
					case 5:
					{
						if (true)
						{
						}
						if (num3 >= count)
						{
							goto IL_00E4;
						}
						sprᜪ sprᜪ = list[num3] as sprᜪ;
						this.ᜁ.Add(sprᜪ);
						num3++;
						num2 = 0;
						continue;
					}
					}
					if (A_0 == null)
					{
						num2 = 1;
						continue;
					}
					list = A_0.ᜀ();
					num3 = 0;
					count = list.Count;
					num2 = 4;
					continue;
					IL_00C2:
					num2 = 5;
					continue;
					IL_00E4:
					num2 = 2;
				}
				IL_0069:
				throw new ArgumentNullException(RecordTableEnumerator.b("❄ᑆ㵈⑊㽌⩎", num));
			}
			}
		}

		// Token: 0x06006089 RID: 24713 RVA: 0x003D1214 File Offset: 0x003D0214
		internal void ᜀ(RecordArrayList A_0, TBIFFRecord A_1, sprᦎ A_2)
		{
			switch (0)
			{
			default:
			{
				sprᬈ sprᬈ;
				spr\u23E6 spr_u23E;
				for (;;)
				{
					bool needMsoDrawingGroup = this.NeedMsoDrawingGroup;
					int num = 1;
					for (;;)
					{
						int num2;
						int num3;
						switch (num)
						{
						case 0:
							return;
						case 1:
							if (!needMsoDrawingGroup)
							{
								num = 11;
								continue;
							}
							goto IL_007C;
						case 2:
							goto IL_01FB;
						case 3:
							if (num2 > 0)
							{
								num = 9;
								continue;
							}
							goto IL_00CD;
						case 4:
							if (this.ᜁ == null)
							{
								num = 10;
								continue;
							}
							num = 5;
							continue;
						case 5:
							num3 = this.ᜁ.Count;
							goto IL_01B8;
						case 6:
							this.ᜀ(sprᬈ);
							num = 8;
							continue;
						case 7:
							if (needMsoDrawingGroup)
							{
								num = 6;
								continue;
							}
							goto IL_0221;
						case 8:
							goto IL_01F9;
						case 9:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_013D;
							default:
							{
								if (false)
								{
								}
								if (true)
								{
								}
								spr\u1C27 spr_u1C = new spr\u1C27(sprᬈ);
								sprᬈ.ᜀ(spr_u1C);
								int num4 = 0;
								num = 2;
								continue;
							}
							}
							break;
						case 10:
							num = 15;
							continue;
						case 11:
							num = 16;
							continue;
						case 12:
							goto IL_01FB;
						case 13:
						{
							int num4;
							if (num4 >= num2)
							{
								num = 14;
								continue;
							}
							sprᜪ sprᜪ = this.ᜁ[num4];
							spr\u1C27 spr_u1C;
							spr_u1C.ᜀ(sprᜪ);
							num4++;
							goto IL_013D;
						}
						case 14:
							goto IL_00CD;
						case 15:
							num3 = 0;
							goto IL_01B8;
						case 16:
							if (this.ᜈ == null)
							{
								num = 0;
								continue;
							}
							goto IL_007C;
						}
						break;
						IL_007C:
						spr_u23E = (spr\u23E6)spr\u175E.ᜀ(A_1);
						sprᬈ = new sprᬈ(null);
						spr\u2412 spr_u = new spr\u2412(sprᬈ);
						sprᬈ.ᜀ(spr_u);
						this.ᜀ(spr_u, this.ᜅ, A_2);
						num = 4;
						continue;
						IL_00CD:
						num = 7;
						continue;
						IL_013D:
						num = 12;
						continue;
						IL_01B8:
						num2 = num3;
						num = 3;
						continue;
						IL_01FB:
						num = 13;
					}
				}
				return;
				IL_01F9:
				IL_0221:
				sprᬈ.ᜀ(this.ᜂ);
				spr_u23E.ᜀ(sprᬈ);
				A_0.ᜀ(spr_u23E);
				return;
			}
			}
		}

		// Token: 0x0600608A RID: 24714 RVA: 0x003D1460 File Offset: 0x003D0460
		private void ᜀ(sprᬈ A_0)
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
			spr\u23E7 spr_u23E = new spr\u23E7(A_0);
			this.ᜀ(spr_u23E);
			A_0.ᜀ(spr_u23E);
		}

		// Token: 0x0600608B RID: 24715 RVA: 0x003D14B0 File Offset: 0x003D04B0
		private void ᜀ(spr\u23E7 A_0)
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
			spr\u23E7.ᜀ ᜀ = new spr\u23E7.ᜀ();
			ᜀ.ᜀ(MsoOptions.SizeTextToFitShape);
			ᜀ.ᜁ(false);
			ᜀ.ᜀ(false);
			ᜀ.ᜀ(524296U);
			A_0.ᜁ(ᜀ);
			ᜀ = new spr\u23E7.ᜀ();
			ᜀ.ᜀ(MsoOptions.ForeColor);
			ᜀ.ᜁ(false);
			ᜀ.ᜀ(false);
			ᜀ.ᜀ(134217793U);
			A_0.ᜁ(ᜀ);
			ᜀ = new spr\u23E7.ᜀ();
			ᜀ.ᜀ(MsoOptions.LineColor);
			ᜀ.ᜁ(false);
			ᜀ.ᜀ(false);
			ᜀ.ᜀ(134217792U);
			A_0.ᜁ(ᜀ);
		}

		// Token: 0x0600608C RID: 24716 RVA: 0x003D1580 File Offset: 0x003D0580
		internal void ᜀ(spr\u2412 A_0, XlsWorkbook.ᜁ A_1, sprᦎ A_2)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				int num2 = 20;
				uint num3;
				uint num9;
				uint num10;
				for (;;)
				{
					XlsWorksheet worksheet;
					uint num4;
					uint num5;
					int num8;
					XlsWorkbookObjectsCollection objects;
					ShapeCollectionBase shapeCollectionBase;
					switch (num2)
					{
					case 0:
						if (A_2 == null)
						{
							num2 = 21;
							continue;
						}
						goto IL_00C7;
					case 1:
						if (worksheet.InnerDVTable != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_0385;
					case 2:
						num3 = num3 - num4 + 1024U;
						num2 = 12;
						continue;
					case 3:
						goto IL_0256;
					case 4:
						if (worksheet != null)
						{
							num2 = 10;
							continue;
						}
						goto IL_0385;
					case 5:
						num5 += (uint)(worksheet.InnerDVTable.Count + 1);
						num2 = 24;
						continue;
					case 6:
						goto IL_031D;
					case 7:
					{
						int num6 = A_2.ᜀ();
						num3 = (uint)num6;
						int num7 = 1024;
						num2 = 11;
						continue;
					}
					case 8:
						if (num4 != 0U)
						{
							num2 = 2;
							continue;
						}
						goto IL_0165;
					case 9:
						goto IL_00AB;
					case 10:
						num2 = 1;
						continue;
					case 11:
						goto IL_0256;
					case 12:
						goto IL_0165;
					case 13:
						num2 = 27;
						continue;
					case 14:
						goto IL_00B0;
					case 15:
					{
						int count;
						if (num8 >= count)
						{
							num2 = 13;
							continue;
						}
						goto IL_01EA;
					}
					case 16:
						goto IL_0343;
					case 17:
					{
						if (this.ᜈ != null)
						{
							num2 = 6;
							continue;
						}
						num9 = 0U;
						num10 = 0U;
						num3 = 1024U;
						uint num11 = 0U;
						objects = this.ᜃ.Objects;
						num8 = 0;
						int count = objects.Count;
						num2 = 16;
						continue;
					}
					case 18:
						goto IL_0277;
					case 19:
						goto IL_00C7;
					case 21:
					{
						uint num11;
						A_0.ᜀ(num11, num5);
						num2 = 19;
						continue;
					}
					case 22:
					{
						uint num11;
						num11 += 1U;
						num10 += 1U;
						num9 += (uint)shapeCollectionBase.ShapesCount;
						num5 = (uint)shapeCollectionBase.ShapesCount;
						num2 = 4;
						continue;
					}
					case 23:
						goto IL_0343;
					case 24:
						goto IL_0385;
					case 25:
					{
						int num6;
						int num7;
						if (num7 >= num6)
						{
							num2 = 18;
							continue;
						}
						int num12 = A_2.ᜄ(num7);
						int num13 = A_2.ᜈ(num12);
						A_0.ᜀ((uint)num12, (uint)num13);
						num7 += 1024;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01EA;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					case 26:
						if (shapeCollectionBase.ShapesCount != 0)
						{
							num2 = 22;
							continue;
						}
						goto IL_00B0;
					case 27:
						if (A_2 != null)
						{
							num2 = 7;
							continue;
						}
						goto IL_03A8;
					}
					if (A_0 == null)
					{
						num2 = 9;
						continue;
					}
					num2 = 17;
					continue;
					IL_00B0:
					num8++;
					num2 = 23;
					continue;
					IL_00C7:
					num4 = num3 % 1024U;
					num2 = 8;
					continue;
					IL_0165:
					num3 += num5;
					num2 = 14;
					continue;
					IL_01EA:
					XlsWorksheetBase xlsWorksheetBase = objects[num8] as XlsWorksheetBase;
					shapeCollectionBase = A_1(xlsWorksheetBase);
					worksheet = shapeCollectionBase.Worksheet;
					num2 = 26;
					continue;
					IL_0256:
					num2 = 25;
					continue;
					IL_0343:
					num2 = 15;
					continue;
					IL_0385:
					num2 = 0;
				}
				IL_00AB:
				throw new ArgumentNullException(RecordTableEnumerator.b("ⵈⱊ⩌", num));
				IL_0277:
				if (true)
				{
				}
				goto IL_03A8;
				IL_031D:
				this.ᜀ(this.ᜈ, A_0);
				return;
				IL_03A8:
				A_0.ᜂ(num9);
				A_0.ᜁ(num10);
				A_0.ᜀ(num3);
				return;
			}
			}
		}

		// Token: 0x0600608D RID: 24717 RVA: 0x003D194C File Offset: 0x003D094C
		private void ᜀ(spr\u2412 A_0, spr\u2412 A_1)
		{
			for (;;)
			{
				spr\u2412.ᜀ[] array = A_0.ᜄ();
				int num = 0;
				if (true)
				{
				}
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0033;
					case 1:
						goto IL_0033;
					case 2:
					{
						if (num >= array.Length)
						{
							num2 = 3;
							continue;
						}
						spr\u2412.ᜀ ᜀ = array[num];
						A_1.ᜀ(ᜀ.ᜄ(), ᜀ.ᜂ());
						num++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					}
					case 3:
						goto IL_0049;
					}
					break;
					IL_0033:
					num2 = 2;
				}
			}
			IL_0049:
			A_1.ᜀ(A_0.ᜁ());
			A_1.ᜁ(A_0.ᜃ());
			A_1.ᜂ(A_0.ᜆ());
		}

		// Token: 0x0600608E RID: 24718 RVA: 0x003D1A18 File Offset: 0x003D0A18
		public int AddPicture(Image image, ImageFormatType imageFormat, string strPictureName)
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0070:
					num2 = 3;
					break;
				default:
					if (false)
					{
					}
					num2 = 8;
					break;
				}
				sprᜪ sprᜪ;
				sprᜪ sprᜪ2;
				sprẫ sprẫ3;
				spr\u1DD2 spr_u1DD;
				for (;;)
				{
					sprẫ sprẫ2;
					switch (num2)
					{
					case 0:
					{
						sprẫ sprẫ = new spr\u17B7(sprᜪ);
						num2 = 2;
						continue;
					}
					case 1:
						if (!XlsWorkbookShapeData.ᜀ(sprᜪ.ᜉ()))
						{
							num2 = 0;
							continue;
						}
						num2 = 6;
						continue;
					case 2:
					{
						sprẫ sprẫ;
						sprẫ2 = sprẫ;
						goto IL_0191;
					}
					case 3:
						goto IL_0079;
					case 4:
						if (sprᜪ2.ᜉ() == sprᜪ.ᜉ())
						{
							num2 = 7;
							continue;
						}
						goto IL_0201;
					case 5:
						num2 = 4;
						continue;
					case 6:
						sprẫ2 = new spr៣(sprᜪ);
						goto IL_0191;
					case 7:
						goto IL_015F;
					case 9:
						if (sprᜪ2 != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_0201;
					}
					if (image == null)
					{
						goto IL_0070;
					}
					sprᜪ = new sprᜪ(null);
					sprᜪ.ᜁ(strPictureName);
					sprᜪ.ᜁ(XlsWorkbookShapeData.ᜀ(image.RawFormat, imageFormat));
					sprᜪ.ᜀ(MsoBlipUsage.msoblipUsageDefault);
					XlsWorkbookShapeData.ᜀ ᜀ = XlsWorkbookShapeData.ᜀ(sprᜪ);
					sprᜪ.ᜁ(ᜀ.ᜁ);
					spr\u1D3B spr_u1D3B = sprᜪ;
					byte b;
					sprᜪ.ᜀ(b = ᜀ.ᜂ);
					spr_u1D3B.ᜈ((int)b);
					sprᜪ.ᜉ(2);
					sprᜪ.ᜂ(1U);
					num2 = 1;
					continue;
					IL_0191:
					sprẫ3 = sprẫ2;
					(sprẫ3 as spr\u1D3B).ᜈ(ᜀ.ᜀ);
					(sprẫ3 as spr\u1D3B).ᜀ((MsoRecords)ᜀ.ᜃ);
					sprẫ3.ᜀ(image);
					spr_u1DD = new spr\u1DD2(sprẫ3.ᜁ());
					this.ᜄ.TryGetValue(spr_u1DD, out sprᜪ2);
					num2 = 9;
				}
				IL_0079:
				if (true)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("⹆⑈⩊⩌⩎", num));
				IL_015F:
				sprᜪ sprᜪ3 = sprᜪ2;
				sprᜪ3.ᜂ(sprᜪ3.ᜍ() + 1U);
				return sprᜪ2.ᜎ() + 1;
				IL_0201:
				sprᜪ.ᜀ(sprẫ3);
				this.ᜄ.Add(spr_u1DD, sprᜪ);
				return this.ᜁ(sprᜪ);
			}
			}
		}

		// Token: 0x0600608F RID: 24719 RVA: 0x003D1C44 File Offset: 0x003D0C44
		internal int ᜁ(sprᜪ A_0)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			int count = this.ᜁ.Count;
			A_0.ᜀ(count);
			this.ᜁ.Add(A_0);
			return count + 1;
		}

		// Token: 0x06006090 RID: 24720 RVA: 0x003D1CA4 File Offset: 0x003D0CA4
		internal sprᜪ ᜀ(int A_0)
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
			return this.ᜁ[A_0 - 1];
		}

		// Token: 0x06006091 RID: 24721 RVA: 0x003D1CF0 File Offset: 0x003D0CF0
		[CLSCompliant(false)]
		public void RemovePicture(uint id, bool removeImage)
		{
			switch (0)
			{
			default:
			{
				int num = 26;
				for (;;)
				{
					int num3;
					int num4;
					int count3;
					switch (num)
					{
					case 0:
						goto IL_00A8;
					case 1:
					{
						XlsWorkbookObjectsCollection objects = this.ᜃ.Objects;
						int num2 = 0;
						int count = objects.Count;
						num = 12;
						continue;
					}
					case 2:
						goto IL_01AF;
					case 3:
					{
						XlsBitmapShape xlsBitmapShape;
						if (xlsBitmapShape.BlipId > id)
						{
							num = 6;
							continue;
						}
						goto IL_0220;
					}
					case 4:
					{
						spr\u1DD2 spr_u1DD;
						this.ᜄ.Remove(spr_u1DD);
						num = 23;
						continue;
					}
					case 5:
						goto IL_01AF;
					case 6:
					{
						XlsBitmapShape xlsBitmapShape;
						xlsBitmapShape.SetBlipId(xlsBitmapShape.BlipId - 1U);
						num = 7;
						continue;
					}
					case 7:
						goto IL_0220;
					case 8:
						num = 24;
						continue;
					case 9:
					{
						int num2;
						num2++;
						num = 10;
						continue;
					}
					case 10:
						goto IL_0237;
					case 11:
						goto IL_0143;
					case 12:
						goto IL_0237;
					case 13:
						if (!removeImage)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A8;
						default:
							if (false)
							{
							}
							num = 15;
							continue;
						}
						break;
					case 14:
					{
						int num2;
						int count;
						if (num2 >= count)
						{
							num = 27;
							continue;
						}
						XlsWorkbookObjectsCollection objects;
						XlsWorksheetBase xlsWorksheetBase = objects[num2] as XlsWorksheetBase;
						ShapeCollectionBase shapeCollectionBase = this.ᜅ(xlsWorksheetBase);
						num3 = 0;
						int count2 = shapeCollectionBase.Count;
						num = 11;
						continue;
					}
					case 15:
					{
						if (true)
						{
						}
						this.ᜁ.RemoveAt((int)(id - 1U));
						sprᜪ sprᜪ;
						byte[] array = sprᜪ.ᜄ().ᜁ();
						spr\u1DD2 spr_u1DD = new spr\u1DD2(array);
						num = 25;
						continue;
					}
					case 16:
					{
						sprᜪ sprᜪ;
						if (sprᜪ.ᜍ() <= 0U)
						{
							num = 20;
							continue;
						}
						return;
					}
					case 17:
						goto IL_02A7;
					case 18:
						goto IL_0143;
					case 19:
					{
						if (num4 >= count3)
						{
							num = 1;
							continue;
						}
						sprᜪ sprᜪ2 = this.ᜁ[num4];
						sprᜪ sprᜪ3 = sprᜪ2;
						sprᜪ3.ᜀ(sprᜪ3.ᜎ() - 1);
						num4++;
						num = 2;
						continue;
					}
					case 20:
						num = 13;
						continue;
					case 21:
					{
						XlsBitmapShape xlsBitmapShape;
						if (xlsBitmapShape != null)
						{
							num = 0;
							continue;
						}
						goto IL_0220;
					}
					case 22:
					{
						int count2;
						if (num3 >= count2)
						{
							num = 9;
							continue;
						}
						ShapeCollectionBase shapeCollectionBase;
						XlsBitmapShape xlsBitmapShape = shapeCollectionBase[num3] as XlsBitmapShape;
						num = 21;
						continue;
					}
					case 23:
						goto IL_025D;
					case 24:
					{
						if ((ulong)id > (ulong)((long)this.ᜁ.Count))
						{
							num = 17;
							continue;
						}
						sprᜪ sprᜪ = this.ᜁ[(int)(id - 1U)];
						sprᜪ sprᜪ4 = sprᜪ;
						sprᜪ4.ᜂ(sprᜪ4.ᜍ() - 1U);
						num = 16;
						continue;
					}
					case 25:
					{
						spr\u1DD2 spr_u1DD;
						if (this.ᜄ.ContainsKey(spr_u1DD))
						{
							num = 4;
							continue;
						}
						goto IL_025D;
					}
					case 27:
						goto IL_0258;
					}
					if (id >= 1U)
					{
						num = 8;
						continue;
					}
					break;
					IL_00A8:
					num = 3;
					continue;
					IL_0143:
					num = 22;
					continue;
					IL_01AF:
					num = 19;
					continue;
					IL_0220:
					num3++;
					num = 18;
					continue;
					IL_0237:
					num = 14;
					continue;
					IL_025D:
					num4 = (int)(id - 1U);
					count3 = this.ᜁ.Count;
					num = 5;
				}
				return;
				IL_0258:
				return;
				IL_02A7:
				return;
			}
			}
		}

		// Token: 0x06006092 RID: 24722 RVA: 0x003D20A8 File Offset: 0x003D10A8
		public void Clear()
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
			this.ᜁ.Clear();
			this.ᜂ.Clear();
		}

		// Token: 0x06006093 RID: 24723 RVA: 0x003D20FC File Offset: 0x003D10FC
		public object Clone(object parent)
		{
			int num = 13;
			if (parent == null)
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
					throw new ArgumentNullException(RecordTableEnumerator.b("㍂⑄㕆ⱈ╊㥌", num));
				}
			}
			XlsWorkbookShapeData xlsWorkbookShapeData = (XlsWorkbookShapeData)base.MemberwiseClone();
			xlsWorkbookShapeData.SetParent(parent);
			xlsWorkbookShapeData.ᜀ();
			xlsWorkbookShapeData.ᜁ = spr\u1CD3.ᜀ<sprᜪ>(this.ᜁ);
			xlsWorkbookShapeData.ᜂ = spr\u1CD3.ᜀ<spr\u1D3B>(this.ᜂ);
			xlsWorkbookShapeData.ᜄ = spr\u1CD3.ᜀ<spr\u1DD2, sprᜪ>(this.ᜄ);
			return xlsWorkbookShapeData;
		}

		// Token: 0x06006094 RID: 24724 RVA: 0x003D21A8 File Offset: 0x003D11A8
		internal int ᜃ()
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜆ++;
			return this.ᜆ;
		}

		// Token: 0x17000FE2 RID: 4066
		// (get) Token: 0x06006095 RID: 24725 RVA: 0x003D21F8 File Offset: 0x003D11F8
		internal List<sprᜪ> Pictures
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
				return this.ᜁ;
			}
		}

		// Token: 0x17000FE3 RID: 4067
		// (get) Token: 0x06006096 RID: 24726 RVA: 0x003D223C File Offset: 0x003D123C
		protected bool NeedMsoDrawingGroup
		{
			get
			{
				XlsWorkbookObjectsCollection objects = this.ᜃ.Objects;
				IEnumerator<ShapeCollectionBase> enumerator = this.ᜃ.ᜃ(this.ᜅ).GetEnumerator();
				bool flag;
				try
				{
					int num = 6;
					for (;;)
					{
						switch (num)
						{
						case 0:
							flag = true;
							num = 4;
							continue;
						case 1:
						{
							if (!enumerator.MoveNext())
							{
								num = 8;
								continue;
							}
							ShapeCollectionBase shapeCollectionBase = enumerator.Current;
							num = 7;
							continue;
						}
						case 2:
							goto IL_00FC;
						case 3:
							num = 5;
							continue;
						case 4:
							goto IL_00CE;
						case 5:
						{
							ShapeCollectionBase shapeCollectionBase;
							if (shapeCollectionBase.Count > 0)
							{
								num = 0;
								continue;
							}
							break;
						}
						case 7:
						{
							ShapeCollectionBase shapeCollectionBase;
							if (shapeCollectionBase != null)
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
									num = 3;
									continue;
								}
							}
							break;
						}
						case 8:
							num = 2;
							continue;
						}
						IL_006F:
						num = 1;
						continue;
						goto IL_006F;
					}
					IL_00CE:
					return flag;
					IL_00FC:
					goto IL_0025;
				}
				finally
				{
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							enumerator.Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_0138;
						}
						if (enumerator == null)
						{
							break;
						}
						num = 0;
					}
					IL_0138:;
				}
				return flag;
				IL_0025:
				if (true)
				{
				}
				return false;
			}
		}

		// Token: 0x17000FE4 RID: 4068
		// (get) Token: 0x06006097 RID: 24727 RVA: 0x003D2398 File Offset: 0x003D1398
		internal spr\u2412 PreservedClusters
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
				return this.ᜈ;
			}
		}

		// Token: 0x06006098 RID: 24728 RVA: 0x003D23DC File Offset: 0x003D13DC
		internal void ᜄ()
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜈ = null;
		}

		// Token: 0x06006099 RID: 24729 RVA: 0x003D2420 File Offset: 0x003D1420
		internal static MsoBlipType ᜀ(ImageFormat A_0)
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return MsoBlipType.msoblipEMF;
				case 1:
					return MsoBlipType.msoblipJPEG;
				case 2:
					if (A_0.Equals(ImageFormat.Jpeg))
					{
						if (true)
						{
						}
						num = 1;
						continue;
					}
					num = 6;
					continue;
				case 3:
					return MsoBlipType.msoblipDIB;
				case 4:
					if (A_0.Equals(ImageFormat.Emf))
					{
						num = 0;
						continue;
					}
					return MsoBlipType.msoblipPNG;
				case 6:
					if (A_0.Equals(ImageFormat.Png))
					{
						num = 7;
						continue;
					}
					num = 4;
					continue;
				case 7:
					return MsoBlipType.msoblipPNG;
				}
				IL_0030:
				if (!A_0.Equals(ImageFormat.Bmp))
				{
					num = 2;
					continue;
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
					num = 3;
					continue;
				}
				goto IL_0030;
			}
			return MsoBlipType.msoblipDIB;
		}

		// Token: 0x0600609A RID: 24730 RVA: 0x003D2514 File Offset: 0x003D1514
		internal static MsoBlipType ᜀ(ImageFormat A_0, ImageFormatType A_1)
		{
			MsoBlipType msoBlipType;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				msoBlipType = XlsWorkbookShapeData.ᜀ(A_0);
				if (A_1 != ImageFormatType.Original)
				{
					return (MsoBlipType)A_1;
				}
				break;
			}
			if (true)
			{
			}
			return msoBlipType;
		}

		// Token: 0x0600609B RID: 24731 RVA: 0x003D2560 File Offset: 0x003D1560
		internal static bool ᜀ(MsoBlipType A_0)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return Array.IndexOf<MsoBlipType>(XlsWorkbookShapeData.ᜀ, A_0) == -1;
		}

		// Token: 0x0600609C RID: 24732 RVA: 0x003D25AC File Offset: 0x003D15AC
		internal static XlsWorkbookShapeData.ᜀ ᜀ(sprᜪ A_0)
		{
			MsoBlipType msoBlipType;
			for (;;)
			{
				msoBlipType = A_0.ᜉ();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_006C;
						case 1:
							num = 3;
							continue;
						case 2:
							if (!XlsWorkbookShapeData.ᜇ.ContainsKey(msoBlipType))
							{
								num = 1;
								continue;
							}
							num = 0;
							continue;
						case 3:
							goto IL_008C;
						}
						break;
					}
					break;
				}
				}
			}
			IL_006C:
			if (true)
			{
			}
			return XlsWorkbookShapeData.ᜇ[msoBlipType];
			IL_008C:
			return XlsWorkbookShapeData.ᜇ[MsoBlipType.msoblipPNG];
		}

		// Token: 0x04002E45 RID: 11845
		private static readonly MsoBlipType[] ᜀ;

		// Token: 0x04002E46 RID: 11846
		private List<sprᜪ> ᜁ;

		// Token: 0x04002E47 RID: 11847
		private List<spr\u1D3B> ᜂ;

		// Token: 0x04002E48 RID: 11848
		private XlsWorkbook ᜃ;

		// Token: 0x04002E49 RID: 11849
		private Dictionary<spr\u1DD2, sprᜪ> ᜄ;

		// Token: 0x04002E4A RID: 11850
		private XlsWorkbook.ᜁ ᜅ;

		// Token: 0x04002E4B RID: 11851
		private int ᜆ;

		// Token: 0x04002E4C RID: 11852
		private static readonly Dictionary<MsoBlipType, XlsWorkbookShapeData.ᜀ> ᜇ;

		// Token: 0x04002E4D RID: 11853
		private spr\u2412 ᜈ;

		// Token: 0x0200062B RID: 1579
		internal class ᜀ
		{
			// Token: 0x0600609D RID: 24733 RVA: 0x003D2654 File Offset: 0x003D1654
			public ᜀ(int A_0, byte A_1, byte A_2, int A_3)
			{
				this.ᜀ = A_0;
				this.ᜁ = A_1;
				this.ᜂ = A_2;
				this.ᜃ = A_3;
			}

			// Token: 0x04002E4E RID: 11854
			public int ᜀ;

			// Token: 0x04002E4F RID: 11855
			public byte ᜁ;

			// Token: 0x04002E50 RID: 11856
			public byte ᜂ;

			// Token: 0x04002E51 RID: 11857
			public int ᜃ;
		}
	}
}
