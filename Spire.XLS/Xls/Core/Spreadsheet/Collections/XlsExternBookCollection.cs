using System;
using System.Collections.Generic;
using System.IO;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Security;

namespace Spire.Xls.Core.Spreadsheet.Collections
{
	// Token: 0x020001E7 RID: 487
	public class XlsExternBookCollection : CollectionExtended<XlsExternWorkbook>
	{
		// Token: 0x06001BBE RID: 7102 RVA: 0x000EEEAC File Offset: 0x000EDEAC
		internal XlsExternBookCollection(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
			this.ᜀ();
		}

		// Token: 0x17000A5E RID: 2654
		public XlsExternWorkbook this[int index]
		{
			get
			{
				int num = 18;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_008E:
					num2 = 3;
					break;
				default:
					if (false)
					{
					}
					num2 = 0;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						break;
					case 1:
						goto IL_0085;
					case 2:
						num2 = 1;
						continue;
					case 3:
						goto IL_00A0;
					}
					if (index < 0)
					{
						break;
					}
					num2 = 2;
				}
				IL_005B:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ⅇ⑉⡋⭍⡏", num), RecordTableEnumerator.b("ṇ⭉⁋㭍㕏牑㝓㝕㙗㑙㍛⩝䁟aţ䙥ѧཀྵὫᵭ偯ٱᱳ\u1775ᙷ婹䱻幽\ue17f\uec81\ue083ꚅ\uef87\uf889\ue98b\uef8d\ue48f\uf791\ue693뚕\uec97\uf299ﶛ\uf09d肟\ue1a1쮣펥욧\udea9", num));
				IL_0085:
				if (index > base.Count)
				{
					goto IL_008E;
				}
				return base.List[index];
				IL_00A0:
				goto IL_005B;
			}
		}

		// Token: 0x17000A5F RID: 2655
		public XlsExternWorkbook this[string strUrl]
		{
			get
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0063:
					num = 1;
					break;
				default:
					if (false)
					{
					}
					num = 3;
					break;
				}
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						num = 2;
						continue;
					case 1:
						goto IL_0075;
					case 2:
						goto IL_005B;
					}
					if (strUrl == null)
					{
						break;
					}
					num = 0;
				}
				IL_0051:
				return null;
				IL_005B:
				if (strUrl.Length == 0)
				{
					goto IL_0063;
				}
				XlsExternWorkbook xlsExternWorkbook;
				this.ᜄ.TryGetValue(strUrl, out xlsExternWorkbook);
				return xlsExternWorkbook;
				IL_0075:
				goto IL_0051;
			}
		}

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06001BC1 RID: 7105 RVA: 0x000EF030 File Offset: 0x000EE030
		public XlsWorkbook ParentWorkbook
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
				return this.ᜃ;
			}
		}

		// Token: 0x06001BC2 RID: 7106 RVA: 0x000EF074 File Offset: 0x000EE074
		internal new int ᜀ(BiffRecordRaw[] A_0, int A_1)
		{
			int num = 19;
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					if (A_1 > A_0.Length - 1)
					{
						num2 = 2;
						continue;
					}
					goto IL_00E4;
				case 2:
					goto IL_00CE;
				case 3:
					if (A_0[A_1].TypeCode != TBIFFRecord.SupBook)
					{
						num2 = 7;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D0;
					default:
					{
						if (false)
						{
						}
						XlsExternWorkbook xlsExternWorkbook = new XlsExternWorkbook(base.ReservedHandle, this);
						xlsExternWorkbook.Index = base.InnerList.Count;
						A_1 = xlsExternWorkbook.ᜀ(A_0, A_1);
						this.Add(xlsExternWorkbook);
						num2 = 5;
						continue;
					}
					}
					break;
				case 4:
					if (true)
					{
					}
					if (A_1 >= 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_0135;
				case 5:
					goto IL_00E4;
				case 6:
					goto IL_0055;
				case 7:
					return A_1;
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 4;
				continue;
				IL_00E4:
				num2 = 3;
			}
			IL_0055:
			goto IL_00D0;
			IL_00CE:
			goto IL_0135;
			IL_00D0:
			throw new ArgumentNullException(RecordTableEnumerator.b("⡈㥊㽌\u0b4eぐ❒㑔", num));
			IL_0135:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⁈ъ⭌⥎≐㙒⅔", num), RecordTableEnumerator.b("Ὀ⩊⅌㩎㑐獒㙔㙖㝘㕚㉜⭞䅠Ţd䝦ը\u0e6aṬᱮ兰ݲᵴᙶ\u1778孺䵼彾\ue080\ued82\ue184Ꞇ\uee88力\ue88c\uee8e\ue590\uf692\ue794랖\ued98\uf39aﲜ\uf19e膠슢\ud7a4햦\ueda8쪪\ud9ac캮龰ﾲ킴\ud9b6\udeb8쾺햼龾\uecc0\ue3c2\uf4c4", num));
		}

		// Token: 0x06001BC3 RID: 7107 RVA: 0x000EF1DC File Offset: 0x000EE1DC
		internal new void ᜀ(sprἛ A_0, IDecryptor A_1)
		{
			int num = 9;
			for (;;)
			{
				IL_0009:
				int num2 = 1;
				for (;;)
				{
					TBIFFRecord tbiffrecord;
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						goto IL_00C7;
					case 2:
					{
						if (tbiffrecord != TBIFFRecord.SupBook)
						{
							num2 = 3;
							continue;
						}
						XlsExternWorkbook xlsExternWorkbook = new XlsExternWorkbook((spr\u2158)base.ReservedHandle, this);
						xlsExternWorkbook.ᜀ(A_0, A_1);
						this.Add(xlsExternWorkbook);
						tbiffrecord = A_0.ᜉ();
						num2 = 5;
						continue;
					}
					case 3:
						return;
					case 4:
						goto IL_003C;
					case 5:
						goto IL_00C7;
					}
					if (A_0 == null)
					{
						num2 = 4;
						continue;
					}
					tbiffrecord = A_0.ᜉ();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					IL_00C7:
					num2 = 2;
				}
			}
			IL_003C:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴾⑀≂⅄≆㭈", num));
		}

		// Token: 0x06001BC4 RID: 7108 RVA: 0x000EF2D4 File Offset: 0x000EE2D4
		public void SerializeDataToList(RecordArrayList records)
		{
			int num = 19;
			for (;;)
			{
				IL_0009:
				int num2 = 0;
				for (;;)
				{
					int num3;
					int count;
					switch (num2)
					{
					case 1:
						goto IL_00B6;
					case 2:
						return;
					case 3:
						if (num3 >= count)
						{
							num2 = 2;
							continue;
						}
						if (true)
						{
						}
						base.List[num3].ᜀ(records);
						num3++;
						num2 = 4;
						continue;
					case 4:
						goto IL_00B6;
					case 5:
						goto IL_003C;
					}
					if (records == null)
					{
						num2 = 5;
						continue;
					}
					num3 = 0;
					count = base.Count;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					IL_00B6:
					num2 = 3;
				}
			}
			IL_003C:
			throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊⹌⁎⍐㝒♔", num));
		}

		// Token: 0x06001BC5 RID: 7109 RVA: 0x000EF3B8 File Offset: 0x000EE3B8
		public new int Add(XlsExternWorkbook book)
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
			book.Index = base.List.Count;
			base.Add(book);
			return base.Count - 1;
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x000EF414 File Offset: 0x000EE414
		public int Add(string fileName)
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
			return this.Add(fileName, false);
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x000EF458 File Offset: 0x000EE458
		public int Add(string fileName, bool bAddInFunctions)
		{
			switch (0)
			{
			default:
			{
				int num2;
				int num4;
				for (;;)
				{
					XlsExternWorkbook xlsExternWorkbook = new XlsExternWorkbook(base.ReservedHandle, this);
					xlsExternWorkbook.IsInternalReference = false;
					xlsExternWorkbook.IsAddInFunctions = true;
					int num = 0;
					for (;;)
					{
						int sheetNumber;
						int num3;
						switch (num)
						{
						case 0:
							xlsExternWorkbook.URL = ((fileName != null) ? Path.GetFullPath(fileName) : fileName);
							num2 = this.Add(xlsExternWorkbook);
							sheetNumber = xlsExternWorkbook.SheetNumber;
							num = 2;
							continue;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0120;
							default:
								goto IL_00B4;
							}
							break;
						case 2:
							if (sheetNumber != 0)
							{
								num = 4;
								continue;
							}
							num = 6;
							continue;
						case 3:
							goto IL_0088;
						case 4:
							num = 8;
							continue;
						case 5:
							num = 1;
							continue;
						case 6:
							num3 = 65534;
							goto IL_0113;
						case 7:
							goto IL_0120;
						case 8:
							num3 = 0;
							goto IL_0113;
						}
						break;
						IL_0120:
						if (sheetNumber != 0)
						{
							num = 5;
							continue;
						}
						if (true)
						{
						}
						num = 3;
						continue;
						IL_0113:
						num4 = num3;
						num = 7;
					}
				}
				IL_0088:
				int num5 = 65534;
				goto IL_0137;
				IL_00B4:
				if (false)
				{
				}
				num5 = 0;
				IL_0137:
				int num6 = num5;
				this.ᜃ.AddSheetReference(num2, num4, num6);
				return num2;
			}
			}
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x000EF5B0 File Offset: 0x000EE5B0
		public int AddDDEFile(string fileName)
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
			XlsExternWorkbook xlsExternWorkbook = new XlsExternWorkbook(base.ReservedHandle, this);
			xlsExternWorkbook.IsInternalReference = false;
			xlsExternWorkbook.URL = fileName;
			int num2 = this.Add(xlsExternWorkbook);
			xlsExternWorkbook.SheetNumber = 0;
			int num3 = 65534;
			int num4 = 65534;
			this.ᜃ.AddSheetReference(num2, num3, num4);
			sprᭆ sprᭆ = xlsExternWorkbook.ExternNames;
			int num5 = sprᭆ.ᜃ(RecordTableEnumerator.b("洽㐿♁C⥅⭇㽉⅋⭍㹏♑", num));
			sprἉ sprἉ = sprᭆ.ᜀ(num5);
			sprἉ.ᜄ().ᜁ(32746);
			return num2;
		}

		// Token: 0x06001BC9 RID: 7113 RVA: 0x000EF678 File Offset: 0x000EE678
		public int Add(string filePath, string fileName, List<string> sheets, string[] names)
		{
			int num = 13;
			int num2 = 4;
			XlsExternWorkbook xlsExternWorkbook;
			int num3;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_0122;
				case 1:
					goto IL_00FC;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00FC;
					default:
						if (false)
						{
						}
						if (sheets == null)
						{
							num2 = 8;
							continue;
						}
						num2 = 6;
						continue;
					}
					break;
				case 3:
					num2 = 1;
					continue;
				case 5:
					goto IL_0088;
				case 6:
					goto IL_0133;
				case 7:
					xlsExternWorkbook.URL = ((filePath == null) ? fileName : (filePath + fileName));
					num3 = this.Add(xlsExternWorkbook);
					num2 = 2;
					continue;
				case 8:
					num2 = 0;
					continue;
				case 9:
					goto IL_0090;
				}
				if (fileName != null)
				{
					num2 = 3;
					continue;
				}
				goto IL_0088;
				IL_00FC:
				if (fileName.Length == 0)
				{
					num2 = 5;
					continue;
				}
				xlsExternWorkbook = new XlsExternWorkbook(base.AppImplementation, this);
				xlsExternWorkbook.IsInternalReference = false;
				num2 = 7;
				continue;
				IL_0088:
				num2 = 9;
			}
			IL_0090:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("╂ⱄ⭆ⱈՊⱌ≎㑐", num));
			IL_0122:
			int num4 = 0;
			goto IL_013B;
			IL_0133:
			num4 = sheets.Count;
			IL_013B:
			int num5 = num4;
			xlsExternWorkbook.SheetNumber = num5;
			xlsExternWorkbook.ᜀ(sheets);
			xlsExternWorkbook.AddNames(names);
			return num3;
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x000EF7D8 File Offset: 0x000EE7D8
		public int InsertSelfSupbook()
		{
			switch (0)
			{
			default:
			{
				int num;
				XlsExternWorkbook xlsExternWorkbook;
				for (;;)
				{
					for (;;)
					{
						num = 0;
						int count = base.Count;
						int num2 = 4;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (num >= count)
								{
									num2 = 2;
									continue;
								}
								xlsExternWorkbook = this[num];
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									num2 = 3;
									continue;
								}
								break;
							case 1:
								goto IL_00D8;
							case 2:
								goto IL_00F6;
							case 3:
								if (xlsExternWorkbook.IsInternalReference)
								{
									num2 = 1;
									continue;
								}
								num++;
								if (true)
								{
								}
								num2 = 5;
								continue;
							case 4:
								goto IL_00DA;
							case 5:
								goto IL_00DA;
							}
							break;
							IL_00DA:
							num2 = 0;
						}
					}
				}
				IL_00D8:
				xlsExternWorkbook.SheetNumber = (int)((ushort)(this.ᜃ.Worksheets.Count + this.ᜃ.Charts.Count));
				return num;
				IL_00F6:
				base.Add(new XlsExternWorkbook(base.ReservedHandle, this)
				{
					Index = base.List.Count,
					IsInternalReference = true,
					SheetNumber = (int)((ushort)(this.ᜃ.Worksheets.Count + this.ᜃ.Charts.Count))
				});
				return base.Count - 1;
			}
			}
		}

		// Token: 0x06001BCB RID: 7115 RVA: 0x000EF93C File Offset: 0x000EE93C
		public bool ContainsExternName(string strName)
		{
			for (;;)
			{
				int num = 0;
				int count = base.Count;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_007D;
					case 1:
					{
						if (num >= count)
						{
							num2 = 3;
							continue;
						}
						XlsExternWorkbook xlsExternWorkbook = this[num];
						num2 = 4;
						continue;
					}
					case 2:
						return true;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0033;
						default:
							goto IL_00AD;
						}
						break;
					case 4:
					{
						XlsExternWorkbook xlsExternWorkbook;
						if (xlsExternWorkbook.ExternNames.ᜀ(strName))
						{
							num2 = 2;
							continue;
						}
						goto IL_0033;
					}
					case 5:
						goto IL_007D;
					}
					break;
					IL_0033:
					if (true)
					{
					}
					num++;
					num2 = 0;
					continue;
					IL_007D:
					num2 = 1;
				}
			}
			return true;
			IL_00AD:
			if (false)
			{
			}
			return false;
		}

		/// <summary>
		/// Checks whether any of books in this collection contains extern name.
		/// </summary>
		/// <param name="strName">Name to search.</param>
		/// <param name="iBookIndex">Output extern workbook index.</param>
		/// <param name="iNameIndex">Output name index.</param>
		/// <returns>True if name was found; false otherwise.</returns>
		// Token: 0x06001BCC RID: 7116 RVA: 0x000EFA00 File Offset: 0x000EEA00
		public bool ContainsExternName(string strName, ref int iBookIndex, ref int iNameIndex)
		{
			XlsExternWorkbook xlsExternWorkbook;
			for (;;)
			{
				int num = 0;
				int count = base.Count;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0033;
						default:
							goto IL_00D5;
						}
						break;
					case 1:
						if (iNameIndex >= 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_0033;
					case 2:
						goto IL_00A5;
					case 3:
						if (num >= count)
						{
							num2 = 0;
							continue;
						}
						xlsExternWorkbook = this[num];
						iNameIndex = xlsExternWorkbook.ExternNames.ᜂ(strName);
						num2 = 1;
						continue;
					case 4:
						goto IL_00A3;
					case 5:
						goto IL_00A5;
					}
					break;
					IL_0033:
					num++;
					if (true)
					{
					}
					num2 = 2;
					continue;
					IL_00A5:
					num2 = 3;
				}
			}
			IL_00A3:
			iBookIndex = this.ᜃ.AddSheetReference(xlsExternWorkbook.Index, 65534, 65534);
			return true;
			IL_00D5:
			if (false)
			{
			}
			return false;
		}

		// Token: 0x06001BCD RID: 7117 RVA: 0x000EFAEC File Offset: 0x000EEAEC
		public int GetNameIndexes(string strName, out int iRefIndex)
		{
			switch (0)
			{
			default:
			{
				int num;
				int num3;
				for (;;)
				{
					for (;;)
					{
						iRefIndex = -1;
						num = 0;
						int count = base.Count;
						int num2 = 4;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								if (num >= count)
								{
									num2 = 3;
									continue;
								}
								if (true)
								{
								}
								XlsExternWorkbook xlsExternWorkbook = this[num];
								num3 = xlsExternWorkbook.ExternNames.ᜂ(strName);
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									num2 = 1;
									continue;
								}
								break;
							}
							case 1:
								if (num3 != -1)
								{
									num2 = 2;
									continue;
								}
								num++;
								num2 = 5;
								continue;
							case 2:
								goto IL_00B9;
							case 3:
								return -1;
							case 4:
								goto IL_00BB;
							case 5:
								goto IL_00BB;
							}
							break;
							IL_00BB:
							num2 = 0;
						}
					}
				}
				IL_00B9:
				iRefIndex = num3;
				return num;
			}
			}
		}

		// Token: 0x06001BCE RID: 7118 RVA: 0x000EFBD4 File Offset: 0x000EEBD4
		public XlsExternWorkbook GetBookByShortName(string strShortName)
		{
			int num = 5;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_004D:
				if (strShortName == null)
				{
					num2 = 2;
				}
				else
				{
					num2 = 3;
				}
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				num2 = 0;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_0086;
				case 2:
					goto IL_0058;
				case 3:
					if (strShortName.Length == 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_00A6;
				}
				break;
			}
			goto IL_004D;
			IL_0058:
			throw new ArgumentNullException(RecordTableEnumerator.b("䠺䤼䴾ቀ⭂⩄㕆㵈Պⱌ≎㑐", num));
			IL_0086:
			throw new ArgumentException(RecordTableEnumerator.b("䠺䤼䴾ቀ⭂⩄㕆㵈Պⱌ≎㑐獒硔睖⩘⽚⽜㙞འѢ䕤Ѧࡨժ\u036cnհ卲\u1774ቶ奸Ṻၼ\u0f7e\uf580廒", num));
			IL_00A6:
			XlsExternWorkbook xlsExternWorkbook;
			this.ᜅ.TryGetValue(strShortName, out xlsExternWorkbook);
			return xlsExternWorkbook;
		}

		// Token: 0x06001BCF RID: 7119 RVA: 0x000EFC98 File Offset: 0x000EEC98
		private new void ᜀ()
		{
			int num = 8;
			for (;;)
			{
				this.ᜃ = base.FindParent(typeof(XlsWorkbook)) as XlsWorkbook;
				if (this.ᜃ != null)
				{
					return;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_004E;
				}
			}
			IL_004E:
			if (false)
			{
			}
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("匽Ἷ⁁⭃⥅⍇", num));
		}

		// Token: 0x06001BD0 RID: 7120 RVA: 0x000EFD18 File Offset: 0x000EED18
		public int GetFirstInternalIndex()
		{
			int num;
			for (;;)
			{
				IL_0020:
				num = 0;
				int count = base.List.Count;
				for (;;)
				{
					IL_002E:
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return num;
						case 1:
							return -1;
						case 2:
						{
							XlsExternWorkbook xlsExternWorkbook;
							if (xlsExternWorkbook.IsInternalReference)
							{
								num2 = 0;
								continue;
							}
							num++;
							num2 = 4;
							continue;
						}
						case 3:
							goto IL_0077;
						case 4:
							if (true)
							{
							}
							goto IL_0077;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_002E;
							default:
							{
								if (false)
								{
								}
								if (num >= count)
								{
									num2 = 1;
									continue;
								}
								XlsExternWorkbook xlsExternWorkbook = base.List[num];
								num2 = 2;
								continue;
							}
							}
							break;
						}
						goto IL_0020;
						IL_0077:
						num2 = 5;
					}
				}
			}
			return num;
		}

		// Token: 0x06001BD1 RID: 7121 RVA: 0x000EFDDC File Offset: 0x000EEDDC
		protected override void OnInsertComplete(int index, XlsExternWorkbook value)
		{
			int num = 13;
			for (;;)
			{
				base.OnInsertComplete(index, value);
				value.Index = base.List.Count - 1;
				int num2 = 11;
				for (;;)
				{
					string shortName;
					switch (num2)
					{
					case 0:
						goto IL_0086;
					case 1:
						goto IL_0137;
					case 2:
						num2 = 3;
						continue;
					case 3:
					{
						string url;
						if (url != RecordTableEnumerator.b("捂", num))
						{
							num2 = 6;
							continue;
						}
						goto IL_01B4;
					}
					case 4:
						if (!this.ᜅ.ContainsKey(shortName))
						{
							num2 = 9;
							continue;
						}
						goto IL_01B4;
					case 5:
						goto IL_015B;
					case 6:
						IL_011D:
						num2 = 13;
						continue;
					case 7:
						if (!this.ᜃ.Loading)
						{
							num2 = 0;
							continue;
						}
						goto IL_015B;
					case 8:
					{
						string url;
						if (url != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_01B4;
					}
					case 9:
						this.ᜅ.Add(shortName, value);
						num2 = 1;
						continue;
					case 10:
					{
						string url = value.URL;
						num2 = 8;
						continue;
					}
					case 11:
						if (!value.IsInternalReference)
						{
							num2 = 10;
							continue;
						}
						goto IL_01B4;
					case 12:
						num2 = 7;
						continue;
					case 13:
					{
						string url;
						if (this.ᜄ.ContainsKey(url))
						{
							num2 = 12;
							continue;
						}
						goto IL_0086;
					}
					}
					break;
					IL_0086:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_011D;
					default:
					{
						if (false)
						{
						}
						string url;
						this.ᜄ.Add(url, value);
						num2 = 5;
						continue;
					}
					}
					IL_015B:
					shortName = value.ShortName;
					num2 = 4;
				}
			}
			IL_0137:
			IL_01B4:
			if (true)
			{
			}
		}

		// Token: 0x06001BD2 RID: 7122 RVA: 0x000EFFA8 File Offset: 0x000EEFA8
		internal new Dictionary<int, int> ᜀ(XlsExternBookCollection A_0)
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				int num2 = 5;
				for (;;)
				{
					int firstInternalIndex;
					int num3;
					int count;
					int num4;
					Dictionary<int, int> dictionary;
					switch (num2)
					{
					case 0:
						if (firstInternalIndex >= 0)
						{
							num2 = 10;
							continue;
						}
						goto IL_00B1;
					case 1:
					{
						if (num3 >= count)
						{
							num2 = 13;
							continue;
						}
						XlsExternWorkbook xlsExternWorkbook = A_0[num3];
						num4 = -1;
						XlsExternWorkbook xlsExternWorkbook2 = this[xlsExternWorkbook.URL];
						num2 = 2;
						continue;
					}
					case 2:
					{
						XlsExternWorkbook xlsExternWorkbook;
						if (xlsExternWorkbook.IsInternalReference)
						{
							num2 = 11;
							continue;
						}
						goto IL_00B1;
					}
					case 3:
						goto IL_00F3;
					case 4:
					{
						XlsExternWorkbook xlsExternWorkbook = (XlsExternWorkbook)xlsExternWorkbook.Clone(this);
						num4 = this.Add(xlsExternWorkbook);
						num2 = 8;
						continue;
					}
					case 6:
					{
						XlsExternWorkbook xlsExternWorkbook2;
						if (xlsExternWorkbook2 == null)
						{
							num2 = 4;
							continue;
						}
						num4 = xlsExternWorkbook2.Index;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00CF;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					case 7:
						goto IL_0149;
					case 8:
						goto IL_00F3;
					case 9:
						goto IL_00F3;
					case 10:
						num4 = firstInternalIndex;
						num2 = 9;
						continue;
					case 11:
						num2 = 0;
						continue;
					case 12:
						goto IL_0149;
					case 13:
						return dictionary;
					case 14:
						goto IL_0079;
					}
					if (A_0 == null)
					{
						if (true)
						{
						}
						num2 = 14;
						continue;
					}
					goto IL_00CF;
					IL_00B1:
					num2 = 6;
					continue;
					IL_00CF:
					dictionary = new Dictionary<int, int>();
					firstInternalIndex = this.GetFirstInternalIndex();
					num3 = 0;
					count = A_0.Count;
					num2 = 7;
					continue;
					IL_00F3:
					dictionary.Add(num3, num4);
					num3++;
					num2 = 12;
					continue;
					IL_0149:
					num2 = 1;
				}
				IL_0079:
				throw new ArgumentNullException(RecordTableEnumerator.b("䰾㑀⅂\u0744⡆♈⁊㹌", num));
			}
			}
		}

		// Token: 0x06001BD3 RID: 7123 RVA: 0x000F01A0 File Offset: 0x000EF1A0
		internal new XlsExternWorkbook ᜀ(string A_0, string A_1)
		{
			int num = 9;
			int num2 = 1;
			XlsExternWorkbook xlsExternWorkbook;
			for (;;)
			{
				string text;
				string text2;
				switch (num2)
				{
				case 0:
					text = A_0;
					goto IL_01B5;
				case 2:
					goto IL_00B0;
				case 3:
					if (A_1 != null)
					{
						num2 = 16;
						continue;
					}
					num2 = 0;
					continue;
				case 4:
					if (true)
					{
					}
					if (A_0.Length == 0)
					{
						num2 = 5;
						continue;
					}
					num2 = 3;
					continue;
				case 5:
					goto IL_0187;
				case 6:
					goto IL_018C;
				case 7:
					text = A_1 + A_0;
					goto IL_01B5;
				case 8:
					xlsExternWorkbook = this.ᜅ[A_0];
					num2 = 9;
					continue;
				case 9:
					goto IL_00F8;
				case 10:
					if (A_0 != null)
					{
						num2 = 17;
						continue;
					}
					goto IL_018C;
				case 11:
					num2 = 4;
					continue;
				case 12:
					if (!this.ᜄ.ContainsKey(text2))
					{
						num2 = 10;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0080;
					default:
						if (false)
						{
						}
						num2 = 15;
						continue;
					}
					break;
				case 13:
					goto IL_014B;
				case 14:
					goto IL_0080;
				case 15:
					xlsExternWorkbook = this.ᜄ[text2];
					num2 = 2;
					continue;
				case 16:
					num2 = 7;
					continue;
				case 17:
					num2 = 14;
					continue;
				case 18:
					if (this.ᜅ.ContainsKey(A_0))
					{
						num2 = 8;
						continue;
					}
					goto IL_012F;
				}
				if (A_0 != null)
				{
					num2 = 11;
					continue;
				}
				goto IL_00FD;
				IL_0080:
				if (A_0.Length == 0)
				{
					num2 = 6;
					continue;
				}
				IL_012F:
				xlsExternWorkbook = this[this.Add(A_1, A_0, null, null)];
				num2 = 13;
				continue;
				IL_018C:
				num2 = 18;
				continue;
				IL_01B5:
				text2 = text;
				xlsExternWorkbook = null;
				num2 = 12;
			}
			IL_00B0:
			IL_00F8:
			return xlsExternWorkbook;
			IL_00FD:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䰾㕀ㅂ\u0744⡆♈⁊", num));
			IL_014B:
			return xlsExternWorkbook;
			IL_0187:
			goto IL_00FD;
		}

		// Token: 0x06001BD4 RID: 7124 RVA: 0x000F03C4 File Offset: 0x000EF3C4
		internal new void ᜁ()
		{
			for (;;)
			{
				IL_0018:
				int num = base.Count - 1;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0047:
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					num2 = 1;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_008C;
					case 1:
						goto IL_0045;
					case 2:
					{
						if (num < 0)
						{
							num2 = 3;
							continue;
						}
						XlsExternWorkbook xlsExternWorkbook = this[num];
						xlsExternWorkbook.Dispose();
						num--;
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					case 3:
						goto IL_0065;
					}
					goto IL_0018;
				}
				IL_0045:
				IL_008C:
				goto IL_0047;
			}
			IL_0065:
			base.Clear();
		}

		// Token: 0x06001BD5 RID: 7125 RVA: 0x000F0468 File Offset: 0x000EF468
		internal new int ᜀ(string A_0, XlsWorkbook A_1, IXLSRange A_2)
		{
			switch (0)
			{
			default:
			{
				XlsExternWorksheet xlsExternWorksheet;
				int num4;
				int num5;
				for (;;)
				{
					if (true)
					{
					}
					XlsExternWorkbook xlsExternWorkbook = new XlsExternWorkbook(base.AppImplementation, this);
					xlsExternWorkbook.IsInternalReference = false;
					xlsExternWorkbook.IsAddInFunctions = false;
					int num = 12;
					for (;;)
					{
						int num2;
						switch (num)
						{
						case 0:
							num = 4;
							continue;
						case 1:
							num = 8;
							continue;
						case 2:
						{
							XlsExternWorksheet xlsExternWorksheet2;
							xlsExternWorksheet = xlsExternWorksheet2;
							num = 14;
							continue;
						}
						case 3:
							num2 = 65534;
							goto IL_01D2;
						case 4:
							num2 = xlsExternWorksheet.Index;
							goto IL_01D2;
						case 5:
						{
							int sheetNumber = xlsExternWorkbook.SheetNumber;
							num = 15;
							continue;
						}
						case 6:
						{
							string name;
							string name2;
							if (name == name2)
							{
								num = 2;
								continue;
							}
							goto IL_00BE;
						}
						case 7:
						{
							int sheetNumber;
							if (sheetNumber != 0)
							{
								num = 1;
								continue;
							}
							num = 11;
							continue;
						}
						case 8:
							goto IL_01B7;
						case 9:
						{
							int num3;
							int count;
							if (num3 >= count)
							{
								num = 5;
								continue;
							}
							IWorksheets worksheets;
							IWorksheet worksheet = worksheets[num3];
							string name = worksheet.Name;
							XlsExternWorksheet xlsExternWorksheet2 = xlsExternWorkbook.ᜄ(name);
							num = 6;
							continue;
						}
						case 10:
							IL_01A9:
							goto IL_0210;
						case 11:
							goto IL_0209;
						case 12:
						{
							xlsExternWorkbook.URL = ((A_0 != null) ? Path.GetFullPath(A_0) : A_0);
							num4 = this.Add(xlsExternWorkbook);
							IWorksheets worksheets = A_2.Worksheet.Workbook.Worksheets;
							xlsExternWorksheet = null;
							string name2 = A_2.Worksheet.Name;
							int num3 = 0;
							int count = worksheets.Count;
							num = 10;
							continue;
						}
						case 13:
							goto IL_0210;
						case 14:
							goto IL_00BE;
						case 15:
						{
							int sheetNumber;
							if (sheetNumber != 0)
							{
								num = 0;
								continue;
							}
							num = 3;
							continue;
						}
						}
						break;
						IL_00BE:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01A9;
						default:
						{
							if (false)
							{
							}
							int num3;
							num3++;
							num = 13;
							continue;
						}
						}
						IL_01D2:
						num5 = num2;
						num = 7;
						continue;
						IL_0210:
						num = 9;
					}
				}
				IL_01B7:
				int num6 = xlsExternWorksheet.Index;
				goto IL_0236;
				IL_0209:
				num6 = 65534;
				IL_0236:
				int num7 = num6;
				xlsExternWorksheet.ᜀ(A_2);
				this.ᜃ.AddSheetReference(num4, num5, num7);
				return num4;
			}
			}
		}

		// Token: 0x04001047 RID: 4167
		private int \u2593\u0081\u00A1\u0090;

		// Token: 0x04001048 RID: 4168
		private new const int ᜀ = 32746;

		// Token: 0x04001049 RID: 4169
		private float \u2593\u0089\u009A\u00A6;

		// Token: 0x0400104A RID: 4170
		private new const int ᜁ = 65534;

		// Token: 0x0400104B RID: 4171
		internal new const string ᜂ = " ";

		// Token: 0x0400104C RID: 4172
		private XlsWorkbook ᜃ;

		// Token: 0x0400104D RID: 4173
		private int \u25D9\u0089\u00AE\u00A5;

		// Token: 0x0400104E RID: 4174
		private bool[] \u25D9\u0086\u0092\u00A6;

		// Token: 0x0400104F RID: 4175
		private Dictionary<string, XlsExternWorkbook> ᜄ = new Dictionary<string, XlsExternWorkbook>();

		// Token: 0x04001050 RID: 4176
		private Dictionary<string, XlsExternWorkbook> ᜅ = new Dictionary<string, XlsExternWorkbook>();
	}
}
