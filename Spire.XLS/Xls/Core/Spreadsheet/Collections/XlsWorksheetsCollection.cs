using System;
using System.Collections.Generic;
using System.IO;
using Spire.Xls.Core.Spreadsheet.Security;
using Spire.Xls.Core.Spreadsheet.Shapes;

namespace Spire.Xls.Core.Spreadsheet.Collections
{
	// Token: 0x0200002B RID: 43
	public class XlsWorksheetsCollection : CollectionExtended<IWorksheet>, IWorksheets, ICloneParent
	{
		// Token: 0x060002D6 RID: 726 RVA: 0x000194C4 File Offset: 0x000184C4
		internal XlsWorksheetsCollection(spr\u1DF5 A_0, object A_1)
		{
			int num = 14;
			this.ᜀ = new Dictionary<string, IWorksheet>(StringComparer.CurrentCultureIgnoreCase);
			this.ᜂ = true;
			base..ctor(A_0, A_1);
			this.ᜁ = base.FindParent(typeof(XlsWorkbook)) as XlsWorkbook;
			if (this.ᜁ == null)
			{
				throw new ArgumentNullException(RecordTableEnumerator.b("\u0743❅♇浉㡋湍㙏㭑㩓㉕硗⩙㵛ⱝ՟ౡ\u1063䙥ὧթṫխቯᵱ\u1b73ᵵ噷", num));
			}
			this.ᜁ.Objects.TabSheetMoved += this.ᜀ;
		}

		// Token: 0x17000115 RID: 277
		public IWorksheet this[int Index]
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
				return base.InnerList[Index];
			}
		}

		// Token: 0x17000116 RID: 278
		public IWorksheet this[string sheetName]
		{
			get
			{
				IWorksheet worksheet;
				for (;;)
				{
					IL_0000:
					switch (0)
					{
					default:
						for (;;)
						{
							worksheet = null;
							int num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									IWorksheet worksheet2;
									worksheet = worksheet2;
									num = 5;
									continue;
								}
								case 1:
									goto IL_00CE;
								case 2:
									goto IL_00CE;
								case 3:
								{
									IWorksheet worksheet2;
									StringComparer currentCultureIgnoreCase;
									if (currentCultureIgnoreCase.Compare(worksheet2.Name, sheetName) == 0)
									{
										num = 0;
										continue;
									}
									int num2;
									num2++;
									if (true)
									{
									}
									num = 1;
									continue;
								}
								case 4:
								{
									if (this.ᜂ)
									{
										num = 8;
										continue;
									}
									List<IWorksheet> innerList = base.InnerList;
									StringComparer currentCultureIgnoreCase = StringComparer.CurrentCultureIgnoreCase;
									int num2 = 0;
									int count = innerList.Count;
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0000;
									default:
										if (false)
										{
										}
										num = 2;
										continue;
									}
									break;
								}
								case 5:
									return worksheet;
								case 6:
									return worksheet;
								case 7:
									return worksheet;
								case 8:
									this.ᜀ.TryGetValue(sheetName, out worksheet);
									num = 6;
									continue;
								case 9:
								{
									int num2;
									int count;
									if (num2 >= count)
									{
										num = 7;
										continue;
									}
									List<IWorksheet> innerList;
									IWorksheet worksheet2 = innerList[num2];
									num = 3;
									continue;
								}
								}
								break;
								IL_00CE:
								num = 9;
							}
						}
						break;
					}
				}
				return worksheet;
			}
		}

		/// <summary>
		/// Indicates whether all created range objects should be cached.
		/// </summary>
		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x000196E8 File Offset: 0x000186E8
		// (set) Token: 0x060002DA RID: 730 RVA: 0x00019808 File Offset: 0x00018808
		public bool UseRangesCache
		{
			get
			{
				switch (0)
				{
				default:
				{
					int num = 4;
					bool useRangesCache2;
					for (;;)
					{
						int num2;
						int count;
						List<IWorksheet> innerList;
						switch (num)
						{
						case 0:
							goto IL_005E;
						case 1:
							if (num2 >= count)
							{
								num = 2;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return false;
							default:
							{
								if (false)
								{
								}
								IWorksheet worksheet = innerList[num2];
								bool useRangesCache = worksheet.UseRangesCache;
								num = 5;
								continue;
							}
							}
							break;
						case 2:
							goto IL_00DA;
						case 3:
							return false;
						case 5:
						{
							bool useRangesCache;
							if (useRangesCache != useRangesCache2)
							{
								num = 3;
								continue;
							}
							num2++;
							num = 7;
							continue;
						}
						case 6:
							goto IL_00BE;
						case 7:
							goto IL_00BE;
						}
						if (base.Count == 0)
						{
							num = 0;
							continue;
						}
						innerList = base.InnerList;
						useRangesCache2 = innerList[0].UseRangesCache;
						num2 = 1;
						count = innerList.Count;
						num = 6;
						continue;
						IL_00BE:
						num = 1;
					}
					IL_005E:
					return false;
					IL_00DA:
					if (true)
					{
					}
					return useRangesCache2;
				}
				}
			}
			set
			{
				switch (0)
				{
				default:
					for (;;)
					{
						List<IWorksheet> innerList = base.InnerList;
						int num = 0;
						int count = innerList.Count;
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_004B;
								default:
									if (true)
									{
									}
									if (false)
									{
									}
									goto IL_0042;
								}
								break;
							case 1:
								return;
							case 2:
								goto IL_0042;
							case 3:
								goto IL_004B;
							}
							break;
							IL_0042:
							num2 = 3;
							continue;
							IL_004B:
							if (num >= count)
							{
								num2 = 1;
							}
							else
							{
								IWorksheet worksheet = innerList[num];
								worksheet.UseRangesCache = value;
								num++;
								num2 = 0;
							}
						}
					}
					return;
				}
			}
		}

		/// <summary>
		/// Toggles worksheet search algorithm when searching worksheet by name.
		/// </summary>
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060002DB RID: 731 RVA: 0x000198BC File Offset: 0x000188BC
		// (set) Token: 0x060002DC RID: 732 RVA: 0x00019900 File Offset: 0x00018900
		public bool UseHashForWorksheetLookup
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
				return this.ᜂ;
			}
			set
			{
				switch (0)
				{
				default:
				{
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00F1;
						case 1:
							if (value)
							{
								num = 2;
								continue;
							}
							this.ᜀ.Clear();
							num = 0;
							continue;
						case 2:
						{
							List<IWorksheet> innerList = base.InnerList;
							int num2 = 0;
							int count = base.Count;
							num = 8;
							continue;
						}
						case 4:
						{
							int num2;
							int count;
							if (num2 >= count)
							{
								num = 5;
								continue;
							}
							List<IWorksheet> innerList;
							IWorksheet worksheet = innerList[num2];
							this.ᜀ.Add(worksheet.Name, worksheet);
							num2++;
							num = 7;
							continue;
						}
						case 5:
							return;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								this.ᜂ = value;
								num = 1;
								continue;
							}
							break;
						case 7:
							goto IL_0111;
						case 8:
							goto IL_0111;
						}
						if (this.ᜂ != value)
						{
							num = 6;
							continue;
						}
						break;
						IL_0111:
						num = 4;
					}
					IL_00F1:
					return;
				}
				}
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00019A44 File Offset: 0x00018A44
		internal new IWorksheet ᜁ(IWorksheet A_0)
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
			this.ᜁ.Objects.ᜀ((spr\u252A)A_0);
			base.Add(A_0);
			return A_0;
		}

		// Token: 0x060002DE RID: 734 RVA: 0x00019AA0 File Offset: 0x00018AA0
		protected internal void RemoveLocal(string name)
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
			IWorksheet worksheet = this[name];
			base.Remove(worksheet);
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00019AEC File Offset: 0x00018AEC
		public void Move(int oldIndex, int newIndex)
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				int num2 = 10;
				for (;;)
				{
					int count;
					switch (num2)
					{
					case 0:
						goto IL_00F6;
					case 1:
					{
						if (newIndex >= count)
						{
							num2 = 0;
							continue;
						}
						this.ᜁ.Objects.Move(oldIndex, newIndex);
						XlsWorksheet xlsWorksheet = this[oldIndex] as XlsWorksheet;
						base.InnerList.RemoveAt(oldIndex);
						base.InnerList.Insert(newIndex, xlsWorksheet);
						int num3 = Math.Min(newIndex, oldIndex);
						int num4 = Math.Max(newIndex, oldIndex);
						int num5 = num3;
						num2 = 3;
						continue;
					}
					case 2:
						if (oldIndex >= 0)
						{
							num2 = 9;
							continue;
						}
						goto IL_01AC;
					case 3:
						goto IL_0167;
					case 4:
					{
						int num4;
						int num5;
						if (num5 <= num4)
						{
							XlsWorksheet xlsWorksheet = this[num5] as XlsWorksheet;
							xlsWorksheet.Index = num5;
							num5++;
							num2 = 8;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01DC;
						default:
							if (false)
							{
							}
							num2 = 13;
							continue;
						}
						break;
					}
					case 5:
						if (newIndex >= 0)
						{
							num2 = 11;
							continue;
						}
						goto IL_0153;
					case 6:
						if (oldIndex >= count)
						{
							num2 = 7;
							continue;
						}
						num2 = 5;
						continue;
					case 7:
						goto IL_01DC;
					case 8:
						goto IL_0167;
					case 9:
						num2 = 6;
						continue;
					case 11:
						if (true)
						{
						}
						num2 = 1;
						continue;
					case 12:
						return;
					case 13:
						return;
					}
					if (oldIndex == newIndex)
					{
						num2 = 12;
						continue;
					}
					count = base.InnerList.Count;
					num2 = 2;
					continue;
					IL_0167:
					num2 = 4;
				}
				return;
				IL_00F6:
				IL_0153:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⭄≆㹈Ɋ⍌⭎㑐⭒", num));
				IL_01AC:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⩄⭆ⵈɊ⍌⭎㑐⭒", num));
				IL_01DC:
				goto IL_01AC;
			}
			}
		}

		/// <summary>
		/// Updates sheet index after move/insert operation.
		/// </summary>
		/// <param name="sheet">Sheet that was changed.</param>
		/// <param name="iOldRealIndex">Old sheet index in the TabSheets collection.</param>
		// Token: 0x060002E0 RID: 736 RVA: 0x00019CFC File Offset: 0x00018CFC
		public void UpdateSheetIndex(XlsWorksheet sheet, int iOldRealIndex)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				int num2 = 4;
				for (;;)
				{
					int realIndex;
					int num3;
					int num4;
					int num5;
					ITabSheet tabSheet;
					switch (num2)
					{
					case 0:
						if (iOldRealIndex > realIndex)
						{
							num2 = 15;
							continue;
						}
						num2 = 2;
						continue;
					case 1:
						goto IL_0080;
					case 2:
						if (iOldRealIndex < realIndex)
						{
							num2 = 3;
							continue;
						}
						goto IL_0189;
					case 3:
						num3 = realIndex - 1;
						num4 = -1;
						num2 = 9;
						continue;
					case 5:
						goto IL_0184;
					case 6:
						goto IL_00A2;
					case 7:
						num5 += num4;
						num2 = 12;
						continue;
					case 8:
						if (tabSheet is XlsWorksheet)
						{
							num2 = 14;
							continue;
						}
						num2 = 13;
						continue;
					case 9:
						goto IL_00A2;
					case 10:
						goto IL_00E9;
					case 11:
					{
						ITabSheet tabSheet2;
						XlsWorksheet xlsWorksheet = (XlsWorksheet)tabSheet2;
						int index = sheet.Index;
						int index2 = xlsWorksheet.Index;
						this.ᜀ(index, index2);
						num2 = 5;
						continue;
					}
					case 12:
						if (true)
						{
						}
						goto IL_01E1;
					case 13:
						if (num5 != iOldRealIndex)
						{
							num2 = 7;
							continue;
						}
						goto IL_00E9;
					case 14:
					{
						ITabSheet tabSheet2 = tabSheet;
						num2 = 10;
						continue;
					}
					case 15:
						num3 = realIndex + 1;
						num4 = 1;
						num2 = 6;
						continue;
					case 16:
					{
						ITabSheet tabSheet2;
						if (tabSheet2 != null)
						{
							num2 = 11;
							continue;
						}
						return;
					}
					case 17:
						goto IL_01E1;
					}
					if (sheet == null)
					{
						num2 = 1;
						continue;
					}
					realIndex = sheet.RealIndex;
					num4 = 0;
					num3 = -1;
					ITabSheets tabSheets = this.ᜁ.TabSheets;
					num2 = 0;
					continue;
					IL_00A2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
					{
						if (false)
						{
						}
						ITabSheet tabSheet2 = null;
						num5 = num3;
						num2 = 17;
						continue;
					}
					}
					IL_00E9:
					num2 = 16;
					continue;
					IL_01E1:
					tabSheet = tabSheets[num5];
					num2 = 8;
				}
				IL_0080:
				throw new ArgumentNullException(RecordTableEnumerator.b("㉀⭂⁄≆㵈", num));
				IL_0184:
				return;
				IL_0189:
				throw new NotImplementedException(RecordTableEnumerator.b("ᙀⱂ㝄ⱆ㩈⍊⡌⩎═獒≔㙖⩘㕚穜⭞䅠\u0e62\u0a64ᅦ౨ཪ䵬\u0e6eհ卲ᑴ᭶ᕸ", num));
			}
			}
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00019F48 File Offset: 0x00018F48
		private new void ᜀ(int A_0, int A_1)
		{
			int num = 16;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				for (;;)
				{
					int count;
					switch (num2)
					{
					case 0:
						if (A_0 >= count)
						{
							num2 = 11;
							continue;
						}
						num2 = 3;
						continue;
					case 1:
						return;
					case 2:
						goto IL_00E1;
					case 3:
						if (A_1 >= 0)
						{
							num2 = 8;
							continue;
						}
						goto IL_013E;
					case 4:
						goto IL_0152;
					case 5:
						num2 = 0;
						continue;
					case 6:
						if (true)
						{
						}
						break;
					case 7:
						if (A_0 >= 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_0197;
					case 8:
						num2 = 9;
						continue;
					case 9:
					{
						if (A_1 >= count)
						{
							num2 = 2;
							continue;
						}
						XlsWorksheet xlsWorksheet = this[A_0] as XlsWorksheet;
						base.InnerList.RemoveAt(A_0);
						base.InnerList.Insert(A_1, xlsWorksheet);
						int num3 = Math.Min(A_1, A_0);
						int num4 = Math.Max(A_1, A_0);
						int num5 = num3;
						num2 = 10;
						continue;
					}
					case 10:
						goto IL_0152;
					case 11:
						goto IL_01C7;
					case 12:
					{
						int num4;
						int num5;
						if (num5 <= num4)
						{
							XlsWorksheet xlsWorksheet = this[num5] as XlsWorksheet;
							xlsWorksheet.Index = num5;
							num5++;
							num2 = 4;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01C7;
						default:
							if (false)
							{
							}
							num2 = 13;
							continue;
						}
						break;
					}
					case 13:
						return;
					}
					if (A_0 == A_1)
					{
						num2 = 1;
						continue;
					}
					count = base.InnerList.Count;
					num2 = 7;
					continue;
					IL_0152:
					num2 = 12;
				}
				return;
				IL_00E1:
				IL_013E:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⽅ه⽉㭋ݍ㹏㙑ㅓ⹕", num));
				IL_0197:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⽅\u0747♉⡋ݍ㹏㙑ㅓ⹕", num));
				IL_01C7:
				goto IL_0197;
			}
			}
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0001A144 File Offset: 0x00019144
		protected internal IXLSRange FindFirst(string findValue, FindType flags)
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
			return this.FindFirst(findValue, flags, ExcelFindOptions.None);
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0001A188 File Offset: 0x00019188
		public IXLSRange FindFirst(string findValue, FindType flags, ExcelFindOptions findOptions)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				int num2 = 10;
				for (;;)
				{
					bool flag;
					int num3;
					int count;
					IList<IWorksheet> innerList;
					bool flag2;
					bool flag3;
					bool flag4;
					switch (num2)
					{
					case 0:
						goto IL_016B;
					case 1:
						if (flag)
						{
							goto IL_01AD;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_017F;
						default:
							if (false)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					case 2:
					{
						IXLSRange ixlsrange;
						if (ixlsrange != null)
						{
							num2 = 15;
							continue;
						}
						num3++;
						num2 = 4;
						continue;
					}
					case 3:
						goto IL_0075;
					case 4:
						goto IL_014A;
					case 5:
						num2 = 9;
						continue;
					case 6:
						num2 = 13;
						continue;
					case 7:
						num2 = 12;
						continue;
					case 8:
					{
						if (num3 >= count)
						{
							num2 = 0;
							continue;
						}
						IXLSRange ixlsrange = (innerList[num3] as XlsWorksheet).ᜀ(findValue, flags, findOptions);
						num2 = 2;
						continue;
					}
					case 9:
						if (!flag2)
						{
							num2 = 6;
							continue;
						}
						goto IL_01AD;
					case 11:
						goto IL_018B;
					case 12:
						if (!flag3)
						{
							goto IL_017F;
						}
						goto IL_01AD;
					case 13:
						if (!flag4)
						{
							num2 = 7;
							continue;
						}
						goto IL_01AD;
					case 14:
						goto IL_014A;
					case 15:
					{
						IXLSRange ixlsrange;
						return ixlsrange;
					}
					}
					if (findValue == null)
					{
						num2 = 3;
						continue;
					}
					flag = (flags & FindType.Formula) == FindType.Formula;
					flag2 = (flags & FindType.Text) == FindType.Text;
					flag4 = (flags & FindType.FormulaStringValue) == FindType.FormulaStringValue;
					flag3 = (flags & FindType.Error) == FindType.Error;
					num2 = 1;
					continue;
					IL_014A:
					num2 = 8;
					continue;
					IL_017F:
					num2 = 11;
					continue;
					IL_01AD:
					innerList = base.InnerList;
					num3 = 0;
					count = innerList.Count;
					num2 = 14;
				}
				IL_0075:
				return null;
				IL_016B:
				return null;
				IL_018B:
				if (true)
				{
				}
				throw new ArgumentException(RecordTableEnumerator.b("樹崻䰽ℿ⽁⅃㉅ⵇ㡉汋❍⍏牑㩓㥕ⱗ穙⩛㽝\u0c5fୡc䡥", num));
			}
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0001A388 File Offset: 0x00019388
		protected internal IXLSRange FindFirst(double findValue, FindType flags)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				IXLSRange ixlsrange;
				for (;;)
				{
					bool flag = (flags & FindType.FormulaValue) == FindType.FormulaValue;
					bool flag2 = (flags & FindType.Number) == FindType.Number;
					int num2 = 7;
					for (;;)
					{
						int num3;
						int count;
						IList<IWorksheet> innerList;
						switch (num2)
						{
						case 0:
							goto IL_0105;
						case 1:
							return ixlsrange;
						case 2:
							if (ixlsrange == null)
							{
								num3++;
								num2 = 5;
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
								num2 = 1;
								continue;
							}
							break;
						case 3:
							num2 = 8;
							continue;
						case 4:
							if (num3 >= count)
							{
								num2 = 0;
								continue;
							}
							ixlsrange = ((XlsWorksheet)innerList[num3]).FindOne(findValue, flags);
							if (true)
							{
							}
							num2 = 2;
							continue;
						case 5:
							goto IL_00E8;
						case 6:
							goto IL_00E8;
						case 7:
							if (!flag)
							{
								num2 = 3;
								continue;
							}
							goto IL_0140;
						case 8:
							if (!flag2)
							{
								num2 = 9;
								continue;
							}
							goto IL_0140;
						case 9:
							goto IL_0122;
						}
						break;
						IL_00E8:
						num2 = 4;
						continue;
						IL_0140:
						innerList = base.InnerList;
						num3 = 0;
						count = innerList.Count;
						num2 = 6;
					}
				}
				return ixlsrange;
				IL_0105:
				return null;
				IL_0122:
				throw new ArgumentException(RecordTableEnumerator.b("昵夷䠹崻匽┿㙁⅃㑅桇⍉㽋湍㹏㵑⁓癕⹗㭙せ㝝џ䱡", num));
			}
			}
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0001A4F8 File Offset: 0x000194F8
		protected internal IXLSRange FindFirst(bool findValue)
		{
			switch (0)
			{
			default:
			{
				IXLSRange ixlsrange;
				for (;;)
				{
					IList<IWorksheet> innerList = base.InnerList;
					int num = 0;
					int count = innerList.Count;
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00AF;
						case 1:
							goto IL_00CB;
						case 2:
							if (ixlsrange != null)
							{
								num2 = 3;
								continue;
							}
							for (;;)
							{
								num++;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									goto IL_0064;
								}
							}
							IL_0064:
							if (false)
							{
							}
							if (true)
							{
							}
							num2 = 0;
							continue;
						case 3:
							return ixlsrange;
						case 4:
							goto IL_00AF;
						case 5:
							if (num >= count)
							{
								num2 = 1;
								continue;
							}
							ixlsrange = ((XlsWorksheet)innerList[num]).FindOne(findValue);
							num2 = 2;
							continue;
						}
						break;
						IL_00AF:
						num2 = 5;
					}
				}
				return ixlsrange;
				IL_00CB:
				return null;
			}
			}
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0001A5E0 File Offset: 0x000195E0
		protected internal IXLSRange FindFirst(DateTime findValue)
		{
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				IXLSRange ixlsrange;
				for (;;)
				{
					IList<IWorksheet> innerList = base.InnerList;
					int num = 0;
					int count = innerList.Count;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00AF;
						case 1:
							goto IL_00AF;
						case 2:
							if (num >= count)
							{
								num2 = 5;
								continue;
							}
							ixlsrange = ((XlsWorksheet)innerList[num]).FindOne(findValue);
							num2 = 3;
							continue;
						case 3:
							if (ixlsrange != null)
							{
								num2 = 4;
								continue;
							}
							for (;;)
							{
								num++;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									goto IL_006C;
								}
							}
							IL_006C:
							if (false)
							{
							}
							num2 = 1;
							continue;
						case 4:
							return ixlsrange;
						case 5:
							goto IL_00CB;
						}
						break;
						IL_00AF:
						num2 = 2;
					}
				}
				return ixlsrange;
				IL_00CB:
				return null;
			}
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0001A6C8 File Offset: 0x000196C8
		protected internal IXLSRange FindFirst(TimeSpan findValue)
		{
			switch (0)
			{
			default:
			{
				IXLSRange ixlsrange;
				for (;;)
				{
					IList<IWorksheet> innerList = base.InnerList;
					int num = 0;
					int count = innerList.Count;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00A7;
						case 1:
							return ixlsrange;
						case 2:
							goto IL_00A7;
						case 3:
							if (num >= count)
							{
								num2 = 4;
								continue;
							}
							ixlsrange = ((XlsWorksheet)innerList[num]).FindOne(findValue);
							num2 = 5;
							continue;
						case 4:
							goto IL_00CB;
						case 5:
							if (ixlsrange != null)
							{
								num2 = 1;
								continue;
							}
							for (;;)
							{
								num++;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									goto IL_0064;
								}
							}
							IL_0064:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
						IL_00A7:
						if (true)
						{
						}
						num2 = 3;
					}
				}
				return ixlsrange;
				IL_00CB:
				return null;
			}
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0001A7B0 File Offset: 0x000197B0
		protected internal CellRange[] FindAll(string findValue, FindType flags)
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
			return this.FindAll(findValue, flags, ExcelFindOptions.None);
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0001A7F4 File Offset: 0x000197F4
		public CellRange[] FindAll(string findValue, FindType flags, ExcelFindOptions findOptions)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				int num2 = 16;
				List<CellRange> list;
				for (;;)
				{
					int num3;
					int count;
					IList<IWorksheet> innerList;
					bool flag;
					bool flag2;
					bool flag3;
					bool flag4;
					switch (num2)
					{
					case 0:
					{
						if (num3 >= count)
						{
							num2 = 14;
							continue;
						}
						IWorksheet worksheet = innerList[num3];
						CellRange[] array = ((XlsWorksheet)worksheet).ᜁ(findValue, flags, findOptions);
						num2 = 7;
						continue;
					}
					case 1:
						if (!flag)
						{
							num2 = 15;
							continue;
						}
						goto IL_01BE;
					case 2:
						if (!flag2)
						{
							num2 = 3;
							continue;
						}
						goto IL_01BE;
					case 3:
						num2 = 5;
						continue;
					case 4:
						goto IL_015B;
					case 5:
						if (!flag3)
						{
							num2 = 6;
							continue;
						}
						goto IL_01BE;
					case 6:
						num2 = 1;
						continue;
					case 7:
					{
						CellRange[] array;
						if (array != null)
						{
							num2 = 10;
							continue;
						}
						goto IL_0124;
					}
					case 8:
						goto IL_0122;
					case 9:
						goto IL_015B;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0122;
						default:
						{
							if (false)
							{
							}
							CellRange[] array;
							list.AddRange(array);
							num2 = 13;
							continue;
						}
						}
						break;
					case 11:
						goto IL_0079;
					case 12:
						if (!flag4)
						{
							num2 = 8;
							continue;
						}
						goto IL_01BE;
					case 13:
						goto IL_0124;
					case 14:
						goto IL_017C;
					case 15:
						goto IL_019C;
					}
					if (findValue == null)
					{
						num2 = 11;
						continue;
					}
					flag4 = (flags & FindType.Formula) == FindType.Formula;
					flag2 = (flags & FindType.Text) == FindType.Text;
					flag3 = (flags & FindType.FormulaStringValue) == FindType.FormulaStringValue;
					flag = (flags & FindType.Error) == FindType.Error;
					num2 = 12;
					continue;
					IL_0122:
					num2 = 2;
					continue;
					IL_0124:
					num3++;
					num2 = 9;
					continue;
					IL_015B:
					num2 = 0;
					continue;
					IL_01BE:
					list = new List<CellRange>();
					innerList = base.InnerList;
					num3 = 0;
					count = innerList.Count;
					num2 = 4;
				}
				IL_0079:
				return null;
				IL_017C:
				if (true)
				{
				}
				return list.ToArray();
				IL_019C:
				throw new ArgumentException(RecordTableEnumerator.b("样嬹主弽ⴿ❁ぃ⍅㩇橉╋㵍灏㱑㭓≕硗ⱙ㵛㉝य़١䩣", num));
			}
			}
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0001AA1C File Offset: 0x00019A1C
		protected internal CellRange[] FindAll(double findValue, FindType flags)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				List<CellRange> list;
				for (;;)
				{
					bool flag = (flags & FindType.FormulaValue) == FindType.FormulaValue;
					bool flag2 = (flags & FindType.Number) == FindType.Number;
					int num2 = 11;
					for (;;)
					{
						int num3;
						int count;
						IList<IWorksheet> innerList;
						switch (num2)
						{
						case 0:
							goto IL_0131;
						case 1:
							goto IL_008B;
						case 2:
						{
							CellRange[] array;
							list.AddRange(array);
							num2 = 8;
							continue;
						}
						case 3:
							num2 = 4;
							continue;
						case 4:
							goto IL_0122;
						case 5:
							goto IL_0114;
						case 6:
						{
							if (num3 >= count)
							{
								num2 = 9;
								continue;
							}
							IWorksheet worksheet = innerList[num3];
							CellRange[] array = ((XlsWorksheet)worksheet).FindAll(findValue, flags);
							num2 = 12;
							continue;
						}
						case 7:
							goto IL_008B;
						case 8:
							goto IL_0133;
						case 9:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0122;
							default:
								if (false)
								{
								}
								num2 = 10;
								continue;
							}
							break;
						case 10:
							if (list.Count == 0)
							{
								num2 = 5;
								continue;
							}
							goto IL_01BA;
						case 11:
							if (true)
							{
							}
							if (!flag)
							{
								num2 = 3;
								continue;
							}
							goto IL_0191;
						case 12:
						{
							CellRange[] array;
							if (array != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0133;
						}
						}
						break;
						IL_008B:
						num2 = 6;
						continue;
						IL_0122:
						if (!flag2)
						{
							num2 = 0;
							continue;
						}
						goto IL_0191;
						IL_0133:
						num3++;
						num2 = 7;
						continue;
						IL_0191:
						list = new List<CellRange>();
						innerList = base.InnerList;
						num3 = 0;
						count = innerList.Count;
						num2 = 1;
					}
				}
				IL_0114:
				return null;
				IL_0131:
				throw new ArgumentException(RecordTableEnumerator.b("᥈⩊㽌⹎㱐㙒⅔㉖⭘筚㑜ⱞ䅠\u0d62\u0a64፦䥨ᵪ౬\u036eᡰ\u1772孴", num));
				IL_01BA:
				return list.ToArray();
			}
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0001ABEC File Offset: 0x00019BEC
		protected internal CellRange[] FindAll(bool findValue)
		{
			switch (0)
			{
			default:
			{
				List<CellRange> list;
				for (;;)
				{
					list = new List<CellRange>();
					IList<IWorksheet> innerList = base.InnerList;
					int num = 0;
					int count = innerList.Count;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0114;
						case 1:
							goto IL_0114;
						case 2:
							goto IL_007E;
						case 3:
						{
							CellRange[] array;
							if (array != null)
							{
								goto IL_00BD;
							}
							goto IL_007E;
						}
						case 4:
							num2 = 6;
							continue;
						case 5:
						{
							CellRange[] array;
							list.AddRange(array);
							num2 = 2;
							continue;
						}
						case 6:
							if (list.Count == 0)
							{
								num2 = 7;
								continue;
							}
							goto IL_0138;
						case 7:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00BD;
							default:
								goto IL_00F3;
							}
							break;
						case 8:
						{
							if (num >= count)
							{
								num2 = 4;
								continue;
							}
							IWorksheet worksheet = innerList[num];
							CellRange[] array = ((XlsWorksheet)worksheet).FindAll(findValue).ToArray();
							num2 = 3;
							continue;
						}
						}
						break;
						IL_007E:
						num++;
						num2 = 1;
						continue;
						IL_00BD:
						num2 = 5;
						continue;
						IL_0114:
						num2 = 8;
					}
				}
				IL_00F3:
				if (false)
				{
				}
				return null;
				IL_0138:
				return list.ToArray();
			}
			}
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0001AD38 File Offset: 0x00019D38
		protected internal CellRange[] FindAll(DateTime findValue)
		{
			switch (0)
			{
			default:
			{
				List<CellRange> list;
				for (;;)
				{
					list = new List<CellRange>();
					IList<IWorksheet> innerList = base.InnerList;
					int num = 0;
					int count = innerList.Count;
					int num2 = 5;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 6;
							continue;
						case 1:
						{
							CellRange[] array;
							if (array != null)
							{
								goto IL_00B8;
							}
							goto IL_007E;
						}
						case 2:
						{
							CellRange[] array;
							list.AddRange(array);
							num2 = 3;
							continue;
						}
						case 3:
							if (true)
							{
							}
							goto IL_007E;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00B8;
							default:
								goto IL_00E6;
							}
							break;
						case 5:
							goto IL_010F;
						case 6:
							if (list.Count == 0)
							{
								num2 = 4;
								continue;
							}
							goto IL_0133;
						case 7:
							goto IL_010F;
						case 8:
						{
							if (num >= count)
							{
								num2 = 0;
								continue;
							}
							IWorksheet worksheet = innerList[num];
							CellRange[] array = ((XlsWorksheet)worksheet).FindAll(findValue);
							num2 = 1;
							continue;
						}
						}
						break;
						IL_007E:
						num++;
						num2 = 7;
						continue;
						IL_00B8:
						num2 = 2;
						continue;
						IL_010F:
						num2 = 8;
					}
				}
				IL_00E6:
				if (false)
				{
				}
				return null;
				IL_0133:
				return list.ToArray();
			}
			}
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0001AE80 File Offset: 0x00019E80
		protected internal CellRange[] FindAll(TimeSpan findValue)
		{
			switch (0)
			{
			default:
			{
				List<CellRange> list;
				for (;;)
				{
					list = new List<CellRange>();
					IList<IWorksheet> innerList = base.InnerList;
					int num = 0;
					int count = innerList.Count;
					int num2 = 4;
					for (;;)
					{
						if (true)
						{
						}
						switch (num2)
						{
						case 0:
						{
							CellRange[] array;
							if (array != null)
							{
								goto IL_00C0;
							}
							goto IL_0086;
						}
						case 1:
							goto IL_010F;
						case 2:
							if (list.Count == 0)
							{
								num2 = 5;
								continue;
							}
							goto IL_0133;
						case 3:
						{
							if (num >= count)
							{
								num2 = 6;
								continue;
							}
							IWorksheet worksheet = innerList[num];
							CellRange[] array = ((XlsWorksheet)worksheet).FindAll(findValue);
							num2 = 0;
							continue;
						}
						case 4:
							goto IL_010F;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00C0;
							default:
								goto IL_00EE;
							}
							break;
						case 6:
							num2 = 2;
							continue;
						case 7:
							goto IL_0086;
						case 8:
						{
							CellRange[] array;
							list.AddRange(array);
							num2 = 7;
							continue;
						}
						}
						break;
						IL_0086:
						num++;
						num2 = 1;
						continue;
						IL_00C0:
						num2 = 8;
						continue;
						IL_010F:
						num2 = 3;
					}
				}
				IL_00EE:
				if (false)
				{
				}
				return null;
				IL_0133:
				return list.ToArray();
			}
			}
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0001AFC8 File Offset: 0x00019FC8
		internal new IWorksheet ᜀ(sprἛ A_0, ExcelParseOptions A_1, bool A_2, Dictionary<int, int> A_3, IDecryptor A_4)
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
			IWorksheet worksheet = base.AppImplementation.ᜀ(this, A_0, A_1, A_2, A_3, A_4);
			return this.ᜁ(worksheet);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0001B020 File Offset: 0x0001A020
		public IWorksheet Add(string sheetName)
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
			IWorksheet worksheet = base.AppImplementation.ᜁ(this);
			((XlsWorksheet)worksheet).RealIndex = this.ᜁ.ObjectCount;
			worksheet.Name = sheetName;
			return this.ᜁ(worksheet);
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0001B08C File Offset: 0x0001A08C
		public IWorksheet AddCopy(int sheetIndex)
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
			return this.AddCopy(sheetIndex, WorksheetCopyType.CopyAll);
		}

		/// <summary>
		/// Add a copy of the specified worksheet to the worksheet collection.
		/// </summary>
		/// <param name="sheetIndex">Index of the workbook that should be copied</param>
		/// <param name="flags">Represents copy options flags.</param>
		/// <returns>Returns copied sheet.</returns>
		// Token: 0x060002F1 RID: 753 RVA: 0x0001B0D4 File Offset: 0x0001A0D4
		public IWorksheet AddCopy(int sheetIndex, WorksheetCopyType flags)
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
			return this.ᜀ(this[sheetIndex], flags, true);
		}

		/// <summary>
		/// Adds copy of worksheet.
		/// </summary>
		/// <param name="sheet">Worksheet to copy.</param>
		/// <returns>Copy of worksheet that was added.</returns>
		// Token: 0x060002F2 RID: 754 RVA: 0x0001B120 File Offset: 0x0001A120
		public IWorksheet AddCopy(IWorksheet sheet)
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
			return this.AddCopy(sheet, WorksheetCopyType.CopyAll);
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0001B168 File Offset: 0x0001A168
		public IWorksheet AddCopy(IWorksheet sheet, WorksheetCopyType flags)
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
			return this.ᜀ(sheet, flags, false);
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0001B1AC File Offset: 0x0001A1AC
		private new IWorksheet ᜀ(IWorksheet A_0, WorksheetCopyType A_1, bool A_2)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				XlsWorksheet xlsWorksheet;
				XlsWorksheet xlsWorksheet2;
				Dictionary<string, string> dictionary4;
				for (;;)
				{
					xlsWorksheet = (XlsWorksheet)A_0;
					WorksheetVisibility visibility = xlsWorksheet.Visibility;
					int num2 = 14;
					for (;;)
					{
						XlsWorkbook xlsWorkbook;
						ExcelVersion version2;
						ExcelVersion version3;
						switch (num2)
						{
						case 0:
						{
							ExcelVersion version;
							if (version != this.ᜁ.Version)
							{
								num2 = 18;
								continue;
							}
							goto IL_0205;
						}
						case 1:
						{
							ExcelVersion version;
							if (version > this.ᜁ.Version)
							{
								num2 = 5;
								continue;
							}
							goto IL_0205;
						}
						case 2:
							goto IL_0200;
						case 3:
							if ((A_1 & WorksheetCopyType.CopyPalette) != WorksheetCopyType.None)
							{
								num2 = 7;
								continue;
							}
							goto IL_02B9;
						case 4:
						{
							if (A_0.Workbook.Worksheets == this)
							{
								num2 = 8;
								continue;
							}
							ExcelVersion version = A_0.Workbook.Version;
							num2 = 0;
							continue;
						}
						case 5:
							goto IL_029B;
						case 6:
							num2 = 4;
							continue;
						case 7:
							xlsWorkbook.ᜀ(this.ᜁ);
							num2 = 12;
							continue;
						case 8:
							goto IL_0367;
						case 9:
							xlsWorksheet2.Version = version2;
							num2 = 17;
							continue;
						case 10:
							this.ᜀ(xlsWorksheet, A_1);
							num2 = 11;
							continue;
						case 11:
							goto IL_00A8;
						case 12:
							goto IL_02B9;
						case 13:
							if (A_1 == WorksheetCopyType.CopyShapes)
							{
								num2 = 10;
								continue;
							}
							goto IL_00A8;
						case 14:
							if (!A_2)
							{
								num2 = 6;
								continue;
							}
							goto IL_016B;
						case 15:
							if (visibility != xlsWorksheet2.Visibility)
							{
								num2 = 19;
								continue;
							}
							return xlsWorksheet2;
						case 16:
							if (version3 != version2)
							{
								num2 = 9;
								continue;
							}
							goto IL_0142;
						case 17:
							goto IL_0142;
						case 18:
							goto IL_0271;
						case 19:
							xlsWorksheet2.Visibility = visibility;
							num2 = 2;
							continue;
						}
						break;
						IL_00A8:
						if (true)
						{
						}
						version3 = xlsWorksheet2.Version;
						version2 = this.ᜁ.Version;
						num2 = 16;
						continue;
						IL_0142:
						num2 = 15;
						continue;
						IL_0205:
						Dictionary<int, int> dictionary2;
						Dictionary<int, int> dictionary3;
						Dictionary<string, string> dictionary;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0271:
							num2 = 1;
							continue;
						default:
							if (false)
							{
							}
							dictionary = this.ᜁ.InnerStyles.ᜀ(A_0.Workbook, StyleMergeType.CreateDiffName, out dictionary2, out dictionary3);
							xlsWorkbook = (XlsWorkbook)xlsWorksheet.Workbook;
							num2 = 3;
							continue;
						}
						IL_02B9:
						dictionary4 = new Dictionary<string, string>();
						Dictionary<int, int> dictionary5 = new Dictionary<int, int>();
						Dictionary<int, int> dictionary6 = this.ᜁ.ExternWorkbooks.ᜀ(xlsWorkbook.ExternWorkbooks);
						Dictionary<int, int> dictionary7 = this.ᜁ.ᜀ(xlsWorkbook.ExternSheet, dictionary6);
						xlsWorksheet2 = this.ᜀ(A_0.Name, dictionary4);
						xlsWorksheet2.CopyFrom(xlsWorksheet, dictionary, dictionary4, dictionary2, A_1, dictionary3, dictionary5, dictionary7);
						num2 = 13;
					}
				}
				IL_016B:
				xlsWorksheet2 = base.AppImplementation.ᜁ(this);
				dictionary4 = new Dictionary<string, string>(1);
				xlsWorksheet2.Name = CollectionExtended<IWorksheet>.GenerateDefaultName(base.List, xlsWorksheet.Name + RecordTableEnumerator.b("愽", num));
				dictionary4.Add(xlsWorksheet.Name, xlsWorksheet2.Name);
				this.ᜁ(xlsWorksheet2);
				xlsWorksheet2.ᜀ(xlsWorksheet, new Dictionary<string, string>(), dictionary4, null, A_1);
				return xlsWorksheet2;
				IL_0200:
				return xlsWorksheet2;
				IL_029B:
				throw new InvalidOperationException();
				IL_0367:
				goto IL_016B;
			}
			}
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0001B52C File Offset: 0x0001A52C
		private new void ᜀ(XlsWorksheet A_0, WorksheetCopyType A_1)
		{
			int num = 3;
			Stream stream;
			Stream stream2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (stream != null)
					{
						num = 6;
						continue;
					}
					goto IL_0104;
				case 1:
					goto IL_008D;
				case 2:
					if (stream2 != null)
					{
						num = 1;
						continue;
					}
					this.ᜁ.ControlsStream = stream;
					num = 5;
					continue;
				case 3:
					if (true)
					{
					}
					break;
				case 4:
				{
					XlsWorkbook xlsWorkbook;
					stream = xlsWorkbook.ControlsStream;
					goto IL_00E6;
				}
				case 5:
					goto IL_0104;
				case 6:
					stream2 = this.ᜁ.ControlsStream;
					num = 2;
					continue;
				case 7:
					if (this.ᜀ(A_0))
					{
						num = 4;
						continue;
					}
					goto IL_0104;
				case 8:
				{
					XlsWorkbook xlsWorkbook = A_0.Workbook as XlsWorkbook;
					num = 7;
					continue;
				}
				}
				if ((A_1 & WorksheetCopyType.CopyShapes) != WorksheetCopyType.None)
				{
					num = 8;
					continue;
				}
				goto IL_0104;
				IL_00E6:
				num = 0;
				continue;
				IL_0104:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E6;
				default:
					goto IL_011A;
				}
			}
			IL_008D:
			stream.Position = 0L;
			stream2.Position = stream2.Length;
			UtilityMethods.ᜀ(stream, stream2);
			return;
			IL_011A:
			if (false)
			{
			}
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0001B65C File Offset: 0x0001A65C
		private new bool ᜀ(IWorksheet A_0)
		{
			bool flag;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				switch (0)
				{
				default:
				{
					spr\u1D9B spr_u1D9B = (A_0 as XlsWorksheet).Shapes as spr\u1D9B;
					IEnumerator<IShape> enumerator = spr_u1D9B.GetEnumerator();
					try
					{
						int num = 6;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00D7;
							case 1:
								goto IL_00E2;
							case 2:
							{
								if (!enumerator.MoveNext())
								{
									num = 5;
									continue;
								}
								XlsShape xlsShape = (XlsShape)enumerator.Current;
								num = 4;
								continue;
							}
							case 3:
								flag = true;
								num = 0;
								continue;
							case 4:
							{
								XlsShape xlsShape;
								if (xlsShape.IsActiveX)
								{
									num = 3;
									continue;
								}
								break;
							}
							case 5:
								num = 1;
								continue;
							}
							IL_0088:
							num = 2;
							continue;
							goto IL_0088;
						}
						IL_00D7:
						break;
						IL_00E2:
						goto IL_004E;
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
								goto IL_0122;
							}
							if (enumerator == null)
							{
								break;
							}
							num = 0;
						}
						IL_0122:;
					}
					break;
					IL_004E:
					if (true)
					{
					}
					return false;
				}
				}
				break;
			}
			return flag;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0001B7A0 File Offset: 0x0001A7A0
		public void AddCopy(IWorksheets worksheets)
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
			this.AddCopy(worksheets, WorksheetCopyType.CopyAll);
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0001B7E8 File Offset: 0x0001A7E8
		public void AddCopy(IWorksheets worksheets, WorksheetCopyType flags)
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				int num2 = 8;
				for (;;)
				{
					int count;
					int num5;
					XlsWorkbook xlsWorkbook;
					switch (num2)
					{
					case 0:
						goto IL_0183;
					case 1:
					{
						int num3;
						if (num3 >= count)
						{
							goto IL_0324;
						}
						XlsWorksheet[] array;
						Dictionary<string, string> dictionary;
						array[num3] = this.ᜀ(worksheets[num3].Name, dictionary);
						num3++;
						num2 = 3;
						continue;
					}
					case 2:
						goto IL_012E;
					case 3:
						goto IL_0310;
					case 4:
						goto IL_0310;
					case 5:
					{
						int num4 = 0;
						num2 = 15;
						continue;
					}
					case 6:
						goto IL_024D;
					case 7:
						flags &= ~WorksheetCopyType.CopyNames;
						num2 = 2;
						continue;
					case 9:
						goto IL_0094;
					case 10:
						goto IL_024D;
					case 11:
						goto IL_0215;
					case 12:
					{
						if (num5 >= count)
						{
							num2 = 14;
							continue;
						}
						if (true)
						{
						}
						XlsWorksheet[] array;
						Dictionary<string, string> dictionary;
						Dictionary<string, string> dictionary2;
						Dictionary<int, int> dictionary3;
						Dictionary<int, int> dictionary4;
						Dictionary<int, int> dictionary5;
						array[num5].ᜀ((XlsWorksheet)worksheets[num5], dictionary2, dictionary, dictionary3, flags, dictionary4, dictionary5);
						num5++;
						num2 = 10;
						continue;
					}
					case 13:
						num2 = 20;
						continue;
					case 14:
						return;
					case 15:
						goto IL_0183;
					case 16:
					{
						if (worksheets == this)
						{
							num2 = 17;
							continue;
						}
						XlsWorksheet[] array = new XlsWorksheet[count];
						Dictionary<string, string> dictionary = new Dictionary<string, string>();
						Dictionary<int, int> dictionary5 = new Dictionary<int, int>();
						Dictionary<int, int> dictionary6 = this.ᜁ.ExternWorkbooks.ᜀ(xlsWorkbook.ExternWorkbooks);
						Dictionary<int, int> dictionary7 = this.ᜁ.ᜀ(xlsWorkbook.ExternSheet, dictionary6);
						Dictionary<int, int> dictionary3;
						Dictionary<int, int> dictionary4;
						Dictionary<string, string> dictionary2 = this.ᜁ.InnerStyles.ᜀ(worksheets[0].Workbook, StyleMergeType.CreateDiffName, out dictionary3, out dictionary4);
						int num3 = 0;
						num2 = 4;
						continue;
					}
					case 17:
					{
						int num6 = 0;
						num2 = 11;
						continue;
					}
					case 18:
						goto IL_0215;
					case 19:
					{
						int num4;
						if (num4 >= count)
						{
							num2 = 7;
							continue;
						}
						XlsWorksheet[] array;
						Dictionary<string, string> dictionary;
						Dictionary<string, string> dictionary2;
						Dictionary<int, int> dictionary3;
						Dictionary<int, int> dictionary4;
						Dictionary<int, int> dictionary5;
						Dictionary<int, int> dictionary7;
						array[num4].CopyFrom((XlsWorksheet)worksheets[num4], dictionary2, dictionary, dictionary3, WorksheetCopyType.CopyNames, dictionary4, dictionary5, dictionary7);
						num4++;
						num2 = 0;
						continue;
					}
					case 20:
						if ((flags & WorksheetCopyType.CopyNames) != WorksheetCopyType.None)
						{
							num2 = 5;
							continue;
						}
						goto IL_012E;
					case 21:
						return;
					case 22:
					{
						int num6;
						if (num6 >= count)
						{
							num2 = 21;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0324;
						default:
							if (false)
							{
							}
							this.AddCopy(num6);
							num6++;
							num2 = 18;
							continue;
						}
						break;
					}
					}
					if (worksheets == null)
					{
						num2 = 9;
						continue;
					}
					count = worksheets.Count;
					xlsWorkbook = ((XlsWorksheetsCollection)worksheets).ᜁ;
					num2 = 16;
					continue;
					IL_012E:
					num5 = 0;
					num2 = 6;
					continue;
					IL_0183:
					num2 = 19;
					continue;
					IL_0215:
					num2 = 22;
					continue;
					IL_024D:
					num2 = 12;
					continue;
					IL_0310:
					num2 = 1;
					continue;
					IL_0324:
					num2 = 13;
				}
				IL_0094:
				throw new ArgumentNullException(RecordTableEnumerator.b("う♈㥊♌㱎㥐㙒ご⍖⩘", num));
			}
			}
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0001BB40 File Offset: 0x0001AB40
		private new XlsWorksheet ᜀ(string A_0, Dictionary<string, string> A_1)
		{
			int num = 6;
			XlsWorksheet xlsWorksheet;
			string text;
			for (;;)
			{
				xlsWorksheet = base.AppImplementation.ᜁ(this);
				text = A_0;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0086;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0086;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							A_1 = new Dictionary<string, string>();
							num2 = 2;
							continue;
						}
						break;
					case 2:
						goto IL_0056;
					case 3:
						if (A_1 == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0056;
					case 4:
						if (this[A_0] != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_00E8;
					case 5:
						num2 = 3;
						continue;
					}
					break;
					IL_0056:
					text = CollectionExtended<IWorksheet>.GenerateDefaultName(base.List, text + RecordTableEnumerator.b("挻", num));
					A_1.Add(A_0, text);
					num2 = 0;
				}
			}
			IL_0086:
			IL_00E8:
			xlsWorksheet.Name = text;
			this.ᜁ(xlsWorksheet);
			return xlsWorksheet;
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0001BC48 File Offset: 0x0001AC48
		public IWorksheet AddCopyBefore(IWorksheet toCopy)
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
			return this.AddCopyBefore(toCopy, toCopy);
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0001BC8C File Offset: 0x0001AC8C
		public IWorksheet AddCopyBefore(IWorksheet toCopy, IWorksheet sheetAfter)
		{
			int num = 3;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_008B;
				case 1:
					goto IL_0034;
				case 2:
					if (sheetAfter == null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00A1;
				}
				if (toCopy == null)
				{
					num2 = 1;
				}
				else
				{
					num2 = 2;
				}
			}
			IL_0034:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴸吺縼倾ㅀ㩂", num));
			IL_008B:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0034;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("䨸区堼娾㕀ɂ⍄㍆ⱈ㥊", num));
			}
			IL_00A1:
			int index = sheetAfter.Index;
			XlsWorksheet xlsWorksheet = (XlsWorksheet)this.AddCopy(toCopy);
			xlsWorksheet.MoveWorksheet(index);
			xlsWorksheet.Activate();
			return xlsWorksheet;
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0001BD5C File Offset: 0x0001AD5C
		public IWorksheet AddCopyAfter(IWorksheet toCopy)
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
			return this.AddCopyAfter(toCopy, toCopy);
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0001BDA0 File Offset: 0x0001ADA0
		public IWorksheet AddCopyAfter(IWorksheet toCopy, IWorksheet sheetBefore)
		{
			int num = 15;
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
						goto IL_0058;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 1:
					if (sheetBefore == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0097;
				case 2:
					goto IL_0081;
				case 3:
					goto IL_0058;
				}
				if (toCopy == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 1;
				}
			}
			IL_0058:
			throw new ArgumentNullException(RecordTableEnumerator.b("ㅄ⡆\u0a48⑊㵌㙎", num));
			IL_0081:
			throw new ArgumentNullException(RecordTableEnumerator.b("㙄⽆ⱈ⹊㥌ൎ㑐㕒㩔╖㱘", num));
			IL_0097:
			int index = sheetBefore.Index;
			XlsWorksheet xlsWorksheet = (XlsWorksheet)this.AddCopy(toCopy);
			xlsWorksheet.MoveWorksheet(index + 1);
			xlsWorksheet.Activate();
			return xlsWorksheet;
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0001BE74 File Offset: 0x0001AE74
		protected override void OnInsertComplete(int index, IWorksheet value)
		{
			for (;;)
			{
				(value as XlsWorksheet).NameChanged += this.ᜀ;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007D;
						default:
							if (false)
							{
							}
							if (this.ᜂ)
							{
								num = 1;
								continue;
							}
							goto IL_0092;
						}
						break;
					case 1:
						this.ᜀ[value.Name] = value;
						goto IL_007D;
					case 2:
						goto IL_0088;
					}
					break;
					IL_007D:
					num = 2;
				}
			}
			IL_0088:
			if (true)
			{
			}
			IL_0092:
			base.OnInsertComplete(index, value);
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0001BF1C File Offset: 0x0001AF1C
		protected override void OnSetComplete(int index, IWorksheet oldValue, IWorksheet newValue)
		{
			for (;;)
			{
				if (true)
				{
				}
				(oldValue as XlsWorksheet).NameChanged -= this.ᜀ;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜀ.Remove(oldValue.Name);
						this.ᜀ[newValue.Name] = newValue;
						goto IL_0097;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0097;
						default:
							if (false)
							{
							}
							if (this.ᜂ)
							{
								num = 0;
								continue;
							}
							goto IL_00A4;
						}
						break;
					case 2:
						goto IL_00A2;
					}
					break;
					IL_0097:
					num = 2;
				}
			}
			IL_00A2:
			IL_00A4:
			base.OnSetComplete(index, oldValue, newValue);
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0001BFD8 File Offset: 0x0001AFD8
		protected override void OnRemoveComplete(int index, IWorksheet value)
		{
			for (;;)
			{
				(value as XlsWorksheet).NameChanged -= this.ᜀ;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0090;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0085;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							if (this.ᜂ)
							{
								num = 2;
								continue;
							}
							goto IL_0092;
						}
						break;
					case 2:
						this.ᜀ.Remove(value.Name);
						goto IL_0085;
					}
					break;
					IL_0085:
					num = 0;
				}
			}
			IL_0090:
			IL_0092:
			base.OnRemoveComplete(index, value);
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0001C080 File Offset: 0x0001B080
		protected override void OnClearComplete()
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
			base.OnClearComplete();
			this.ᜀ.Clear();
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0001C0CC File Offset: 0x0001B0CC
		private new void ᜀ(object A_0, XlsEventArgs A_1)
		{
			int num = 14;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.ᜀ.ContainsKey((string)A_1.newValue))
					{
						num2 = 2;
						continue;
					}
					this.ᜀ.Remove((string)A_1.oldValue);
					this.ᜀ[(string)A_1.newValue] = (IWorksheet)A_0;
					if (true)
					{
					}
					num2 = 4;
					continue;
				case 1:
					num2 = 0;
					continue;
				case 2:
					goto IL_00F2;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 4:
					goto IL_00A1;
				}
				if (!this.ᜂ)
				{
					break;
				}
				num2 = 1;
			}
			IL_00A1:
			return;
			IL_00F2:
			throw new ArgumentException(RecordTableEnumerator.b("C㍅㡇♉╋ⵍㅏ♑ㅓ㉕硗㑙㵛㍝՟䉡\u0b63e䡧ᵩ\u036bᱭ\u1b6fűᱳ፵ᵷ\u0e79屻ᙽ\ue17f\uf181ꒃ\ue485\ued87\uef89\ue28b꺍\uf68f\ufd91\ue193\uf895ﲗ몙\uf59b\uf09d肟햡쮣풥쎧좩쎫솭\udbaf鲱", num));
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0001C1D0 File Offset: 0x0001B1D0
		public IWorksheet Create(string name)
		{
			int num = 12;
			while (name == null)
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
					throw new ArgumentNullException(RecordTableEnumerator.b("ⱁ╃⭅ⵇ", num));
				}
			}
			IWorksheet worksheet = base.AppImplementation.ᜁ(this);
			worksheet.Name = name;
			return this.ᜁ(worksheet);
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0001C248 File Offset: 0x0001B248
		public IWorksheet Create()
		{
			int num = 4;
			IWorksheet worksheet;
			string text;
			for (;;)
			{
				IL_003D:
				if (true)
				{
				}
				worksheet = base.AppImplementation.ᜁ(this);
				int num2 = base.InnerList.Count;
				text = RecordTableEnumerator.b("椹吻嬽┿㙁", num) + num2;
				int num3 = 3;
				for (;;)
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
						switch (num3)
						{
						case 0:
							goto IL_0082;
						case 1:
							goto IL_009E;
						case 2:
							if (this[text] == null)
							{
								num3 = 1;
								continue;
							}
							num2++;
							text = RecordTableEnumerator.b("椹吻嬽┿㙁", num) + num2;
							num3 = 0;
							continue;
						case 3:
							goto IL_0082;
						}
						goto IL_003D;
					}
					IL_0082:
					num3 = 2;
				}
			}
			IL_009E:
			worksheet.Name = text;
			return this.ᜁ(worksheet);
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0001C338 File Offset: 0x0001B338
		public new void Remove(IWorksheet sheet)
		{
			int num = 5;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0063;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 1:
					goto IL_009C;
				case 2:
					if (this.ᜁ.Objects.Count == 1)
					{
						num2 = 1;
						continue;
					}
					goto IL_00B2;
				case 3:
					goto IL_0063;
				}
				if (true)
				{
				}
				if (!base.InnerList.Contains(sheet))
				{
					num2 = 3;
				}
				else
				{
					num2 = 2;
				}
			}
			IL_0063:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䰺刼䴾⩀あⵄ≆ⱈ㽊浌ⱎぐ㵒㭔㡖ⵘ筚㽜㩞䅠բ\u0a64ቦݨཪ䵬ٮὰ卲ɴᡶ\u0b78ၺὼၾ\uee80\ue882ꮄ", num));
			IL_009C:
			throw new ArgumentException(RecordTableEnumerator.b("砺尼儾⽀ⱂㅄ杆㭈⹊⁌⁎❐㙒畔㭖㡘⡚⥜罞ᙠ\u0c62ᝤ౦\u1a68\u036a\u086c੮հ嵲", num));
			IL_00B2:
			sheet.Remove();
		}

		/// <summary>
		/// Removes specified worksheet from the collection.
		/// </summary>
		/// <param name="sheetName">Name of the sheet to remove.</param>
		// Token: 0x06000306 RID: 774 RVA: 0x0001C408 File Offset: 0x0001B408
		public void Remove(string sheetName)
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
			this.Remove(this[sheetName]);
		}

		/// <summary>
		/// Removes specified worksheet from the collection.
		/// </summary>
		/// <param name="index">Index of the sheet to remove.</param>
		// Token: 0x06000307 RID: 775 RVA: 0x0001C450 File Offset: 0x0001B450
		public void Remove(int index)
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
			this.Remove(this[index]);
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0001C498 File Offset: 0x0001B498
		public void UpdateStringIndexes(List<int> newIndexes)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					for (;;)
					{
						List<IWorksheet> innerList = base.InnerList;
						int num = 0;
						int count = base.Count;
						int num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_004C;
							case 1:
								return;
							case 2:
							{
								if (num >= count)
								{
									num2 = 1;
									continue;
								}
								XlsWorksheet xlsWorksheet = (XlsWorksheet)innerList[num];
								xlsWorksheet.UpdateStringIndexes(newIndexes);
								num++;
								num2 = 3;
								continue;
							}
							case 3:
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
									goto IL_004C;
								}
								break;
							}
							break;
							IL_004C:
							num2 = 2;
						}
					}
				}
				return;
			}
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0001C550 File Offset: 0x0001B550
		protected internal void InnerRemove(int index)
		{
			int num = 8;
			switch (0)
			{
			default:
				for (;;)
				{
					int count = base.Count;
					int num2 = 7;
					for (;;)
					{
						int num4;
						switch (num2)
						{
						case 0:
						{
							IWorksheet worksheet;
							if (this.ᜁ.ActiveSheet == worksheet)
							{
								num2 = 9;
								continue;
							}
							goto IL_023A;
						}
						case 1:
							goto IL_01A5;
						case 2:
							goto IL_023A;
						case 3:
						{
							if (this.ᜁ.Objects.Count == 1)
							{
								num2 = 12;
								continue;
							}
							IWorksheet worksheet = this[index];
							int realIndex = ((spr\u252A)worksheet).get_RealIndex();
							base.RemoveAt(index);
							XlsWorkbookObjectsCollection objects = this.ᜁ.Objects;
							objects.RemoveAt(realIndex);
							int num3 = realIndex;
							int count2 = objects.Count;
							num2 = 5;
							continue;
						}
						case 4:
							goto IL_0235;
						case 5:
							goto IL_00D0;
						case 6:
							goto IL_00D0;
						case 7:
							if (index < 0)
							{
								goto IL_0155;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00BF;
							default:
								if (false)
								{
								}
								num2 = 10;
								continue;
							}
							break;
						case 8:
							return;
						case 9:
							this.ᜁ.SetActiveWorksheet(this[0] as XlsWorksheetBase);
							goto IL_00BF;
						case 10:
							num2 = 11;
							continue;
						case 11:
							if (index > count - 1)
							{
								num2 = 4;
								continue;
							}
							num2 = 3;
							continue;
						case 12:
							goto IL_0124;
						case 13:
							num2 = 0;
							continue;
						case 14:
							if (num4 >= count)
							{
								num2 = 8;
								continue;
							}
							((XlsWorksheet)this[num4 - 1]).Index = num4 - 1;
							num4++;
							num2 = 1;
							continue;
						case 15:
							goto IL_01A5;
						case 16:
						{
							int num3;
							int count2;
							if (num3 >= count2)
							{
								num2 = 13;
								continue;
							}
							XlsWorkbookObjectsCollection objects;
							objects[num3].set_RealIndex(num3);
							num3++;
							num2 = 6;
							continue;
						}
						}
						break;
						IL_00BF:
						num2 = 2;
						continue;
						IL_00D0:
						num2 = 16;
						continue;
						IL_01A5:
						num2 = 14;
						continue;
						IL_023A:
						num4 = index + 1;
						if (true)
						{
						}
						num2 = 15;
					}
				}
				IL_0124:
				throw new ArgumentException(RecordTableEnumerator.b("紽ℿⱁ⩃⥅㱇橉㹋⭍㵏㵑≓㍕硗㙙㵛ⵝᑟ䉡፣॥\u1a67ũὫ٭ᕯ\u1771s塵", num), RecordTableEnumerator.b("䴽⠿❁⅃㉅", num));
				IL_0155:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("圽⸿♁⅃㹅", num), RecordTableEnumerator.b("栽ℿ⹁ㅃ⍅桇⥉ⵋ⁍㹏㵑⁓癕㩗㽙籛㉝՟ᅡᝣ䙥ᱧɩ൫m偯䉱味\u1775ᙷṹ屻\u197d\uf27f\ue781\ue583\uf285\ued87\uf889겋揄\uf88f\uf391望뚕ﮗ\uf599\ue99b\uf09d풟財", num));
				IL_0235:
				goto IL_0155;
			}
		}

		/// <summary>
		/// Adds worksheet into internal collection.
		/// </summary>
		/// <param name="sheet">Worksheet to add.</param>
		// Token: 0x0600030A RID: 778 RVA: 0x0001C808 File Offset: 0x0001B808
		public void InnerAdd(IWorksheet sheet)
		{
			int num = 4;
			while (sheet == null)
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
					throw new ArgumentNullException(RecordTableEnumerator.b("䤹吻嬽┿㙁", num));
				}
			}
			base.Add(sheet);
		}

		/// <summary>
		/// Indicates whether worksheet is displayed right to left.
		/// </summary>
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0001C86C File Offset: 0x0001B86C
		// (set) Token: 0x0600030C RID: 780 RVA: 0x0001C98C File Offset: 0x0001B98C
		public bool IsRightToLeft
		{
			get
			{
				switch (0)
				{
				default:
					for (;;)
					{
						List<IWorksheet> innerList = base.InnerList;
						bool isRightToLeft = innerList[0].IsRightToLeft;
						int num = 1;
						int count = innerList.Count;
						if (true)
						{
						}
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								bool isRightToLeft2;
								if (isRightToLeft2 == isRightToLeft)
								{
									num2 = 3;
									continue;
								}
								return false;
							}
							case 1:
							{
								if (num >= count)
								{
									num2 = 4;
									continue;
								}
								ITabSheet tabSheet = innerList[num];
								bool isRightToLeft2 = tabSheet.IsRightToLeft;
								num2 = 0;
								continue;
							}
							case 2:
								goto IL_00A9;
							case 3:
								num2 = 7;
								continue;
							case 4:
								return isRightToLeft;
							case 5:
								goto IL_00A9;
							case 6:
								goto IL_010B;
							case 7:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									if (!isRightToLeft)
									{
										num2 = 6;
										continue;
									}
									num++;
									num2 = 5;
									continue;
								}
								break;
							}
							break;
							IL_00A9:
							num2 = 1;
						}
					}
					return false;
					IL_010B:
					return false;
				}
			}
			set
			{
				switch (0)
				{
				default:
					for (;;)
					{
						for (;;)
						{
							List<IWorksheet> innerList = base.InnerList;
							int num = 0;
							int count = innerList.Count;
							int num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									goto IL_0062;
								case 1:
									goto IL_004C;
								case 2:
								{
									if (num >= count)
									{
										num2 = 0;
										continue;
									}
									ITabSheet tabSheet = innerList[num];
									tabSheet.IsRightToLeft = value;
									num++;
									num2 = 3;
									continue;
								}
								case 3:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										goto IL_004C;
									}
									break;
								}
								break;
								IL_004C:
								num2 = 2;
							}
						}
					}
					IL_0062:
					if (true)
					{
					}
					return;
				}
			}
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0001CA40 File Offset: 0x0001BA40
		private new void ᜀ(object A_0, TabSheetMovedEventArgs A_1)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					for (;;)
					{
						ITabSheets tabSheets = (ITabSheets)A_0;
						int newIndex = A_1.NewIndex;
						XlsWorksheet xlsWorksheet = tabSheets[newIndex] as XlsWorksheet;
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
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (xlsWorksheet != null)
									{
										if (true)
										{
										}
										num = 2;
										continue;
									}
									return;
								case 1:
									return;
								case 2:
								{
									int oldIndex = A_1.OldIndex;
									this.UpdateSheetIndex(xlsWorksheet, oldIndex);
									num = 1;
									continue;
								}
								}
								break;
							}
							break;
						}
						}
					}
				}
				return;
			}
		}

		// Token: 0x0400008B RID: 139
		private new Dictionary<string, IWorksheet> ᜀ;

		// Token: 0x0400008C RID: 140
		private new XlsWorkbook ᜁ;

		// Token: 0x0400008D RID: 141
		private bool \u2609\u0097\u00AF\u00A1;

		// Token: 0x0400008E RID: 142
		private new bool ᜂ;
	}
}
