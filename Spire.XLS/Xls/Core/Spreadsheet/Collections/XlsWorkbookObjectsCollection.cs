using System;
using System.Collections.Generic;
using System.Threading;
using Spire.Xls.Core.Interfaces;

namespace Spire.Xls.Core.Spreadsheet.Collections
{
	// Token: 0x02000037 RID: 55
	public class XlsWorkbookObjectsCollection : CollectionExtended<object>, ITabSheets
	{
		// Token: 0x060003D6 RID: 982 RVA: 0x00022CE0 File Offset: 0x00021CE0
		internal XlsWorkbookObjectsCollection(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
			this.ᜀ();
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00022D08 File Offset: 0x00021D08
		internal new void ᜀ(spr\u252A A_0)
		{
			int num = 19;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0090;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0052;
					}
					break;
				case 2:
					if (A_0.get_Name() == null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00A6;
				}
				IL_0029:
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				num2 = 2;
				continue;
				goto IL_0029;
			}
			IL_0052:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㹈⑊㽌\u244e㍐㱒㩔㱖", num));
			IL_0090:
			throw new ArgumentNullException(RecordTableEnumerator.b("❈⩊⁌⩎", num));
			IL_00A6:
			int count = base.List.Count;
			A_0.set_RealIndex(count);
			this.ᜀ.Add(A_0.get_Name(), count);
			base.InnerList.Add(A_0);
			A_0.add_NameChanged(new XlsEventHandler(this.ᜀ));
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00022E00 File Offset: 0x00021E00
		public void Move(int iOldIndex, int iNewIndex)
		{
			switch (0)
			{
			default:
			{
				int num = 7;
				for (;;)
				{
					int num2;
					int num3;
					switch (num)
					{
					case 0:
						if (this.ᜂ != null)
						{
							num = 5;
							continue;
						}
						return;
					case 1:
						goto IL_014C;
					case 2:
						goto IL_014C;
					case 3:
						if (num2 > num3)
						{
							num = 4;
							continue;
						}
						this[num2].set_RealIndex(num2);
						num2++;
						num = 1;
						continue;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_010B;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							this.ᜁ.MoveSheetIndex(iOldIndex, iNewIndex);
							this.ᜁ.UpdateActiveSheetAfterMove(iOldIndex, iNewIndex);
							num = 0;
							continue;
						}
						break;
					case 5:
					{
						TabSheetMovedEventArgs e = new TabSheetMovedEventArgs(iOldIndex, iNewIndex);
						this.ᜂ(this, e);
						num = 8;
						continue;
					}
					case 6:
						return;
					case 8:
						return;
					}
					if (iOldIndex == iNewIndex)
					{
						num = 6;
						continue;
					}
					IL_010B:
					spr\u252A spr_u252A = this[iOldIndex];
					base.InnerList.RemoveAt(iOldIndex);
					base.InnerList.Insert(iNewIndex, spr_u252A);
					int num4 = Math.Min(iNewIndex, iOldIndex);
					num3 = Math.Max(iNewIndex, iOldIndex);
					num2 = num4;
					num = 2;
					continue;
					IL_014C:
					num = 3;
				}
				return;
			}
			}
		}

		/// <summary>
		/// Moves specified tab sheet before another tab sheet.
		/// </summary>
		/// <param name="sheetToMove">The tab sheet to move.</param>
		/// <param name="sheetForPlacement">The tab sheet to locate new position.</param>
		// Token: 0x060003D9 RID: 985 RVA: 0x00022F80 File Offset: 0x00021F80
		public void MoveBefore(ITabSheet sheetToMove, ITabSheet sheetForPlacement)
		{
			switch (0)
			{
			default:
			{
				int realIndex;
				int realIndex2;
				for (;;)
				{
					spr\u252A spr_u252A = (spr\u252A)sheetToMove;
					spr\u252A spr_u252A2 = (spr\u252A)sheetForPlacement;
					realIndex = spr_u252A.get_RealIndex();
					realIndex2 = spr_u252A2.get_RealIndex();
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0081:
						num = 1;
						break;
					default:
						if (false)
						{
						}
						num = 2;
						break;
					}
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00A1;
						case 1:
							goto IL_008A;
						case 2:
							if (realIndex <= realIndex2)
							{
								num = 3;
								continue;
							}
							goto IL_0081;
						case 3:
							num = 0;
							continue;
						}
						break;
					}
				}
				IL_008A:
				if (true)
				{
				}
				int num2 = realIndex2;
				goto IL_00A6;
				IL_00A1:
				num2 = realIndex2 - 1;
				IL_00A6:
				int num3 = num2;
				this.Move(realIndex, num3);
				return;
			}
			}
		}

		/// <summary>
		/// Moves specified tab sheet after another tab sheet.
		/// </summary>
		/// <param name="sheetToMove">The tab sheet to move.</param>
		/// <param name="sheetForPlacement">The tab sheet to locate new position.</param>
		// Token: 0x060003DA RID: 986 RVA: 0x00023040 File Offset: 0x00022040
		public void MoveAfter(ITabSheet sheetToMove, ITabSheet sheetForPlacement)
		{
			switch (0)
			{
			default:
			{
				int realIndex;
				int realIndex2;
				for (;;)
				{
					spr\u252A spr_u252A = (spr\u252A)sheetToMove;
					spr\u252A spr_u252A2 = (spr\u252A)sheetForPlacement;
					realIndex = spr_u252A.get_RealIndex();
					realIndex2 = spr_u252A2.get_RealIndex();
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0081:
						num = 3;
						break;
					default:
						if (false)
						{
						}
						num = 1;
						break;
					}
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00A3;
						case 1:
							if (realIndex <= realIndex2)
							{
								num = 2;
								continue;
							}
							goto IL_0081;
						case 2:
							if (true)
							{
							}
							num = 0;
							continue;
						case 3:
							goto IL_008A;
						}
						break;
					}
				}
				IL_008A:
				int num2 = realIndex2 + 1;
				goto IL_00A6;
				IL_00A3:
				num2 = realIndex2;
				IL_00A6:
				int num3 = num2;
				this.Move(realIndex, num3);
				return;
			}
			}
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00023100 File Offset: 0x00022100
		public void DisposeInternalData()
		{
			for (;;)
			{
				int num = 0;
				int count = base.Count;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_002B;
					case 1:
						goto IL_002B;
					case 2:
					{
						if (num >= count)
						{
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						XlsWorksheetBase xlsWorksheetBase = base.InnerList[num] as XlsWorksheetBase;
						xlsWorksheetBase.Dispose();
						num++;
						num2 = 0;
						continue;
					}
					case 3:
						return;
					}
					break;
					IL_002B:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 2;
						break;
					}
				}
			}
		}

		// Token: 0x1700014C RID: 332
		internal spr\u252A this[int A_0]
		{
			get
			{
				int num = 14;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 1;
						continue;
					case 1:
						goto IL_0081;
					case 2:
						goto IL_009A;
					}
					if (A_0 < 0)
					{
						break;
					}
					if (true)
					{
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
						num2 = 0;
						continue;
					}
					IL_0081:
					if (A_0 < base.List.Count)
					{
						goto IL_009C;
					}
					num2 = 2;
				}
				IL_0065:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ⵃ⡅ⱇ⽉㑋", num));
				IL_009A:
				goto IL_0065;
				IL_009C:
				return base.List[A_0] as spr\u252A;
			}
		}

		// Token: 0x1700014D RID: 333
		public INamedObject this[string name]
		{
			get
			{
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
					int num;
					if (this.ᜀ.TryGetValue(name, out num))
					{
						return this[num];
					}
					break;
				}
				}
				return null;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060003DE RID: 990 RVA: 0x000232BC File Offset: 0x000222BC
		public IWorkbook Workbook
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
				return this.ᜁ;
			}
		}

		// Token: 0x060003DF RID: 991 RVA: 0x00023300 File Offset: 0x00022300
		public override object Clone(object parent)
		{
			switch (0)
			{
			default:
			{
				XlsWorkbookObjectsCollection xlsWorkbookObjectsCollection;
				for (;;)
				{
					xlsWorkbookObjectsCollection = new XlsWorkbookObjectsCollection(base.AppImplementation, parent);
					List<object> innerList = base.InnerList;
					IList<object> list = xlsWorkbookObjectsCollection.List;
					xlsWorkbookObjectsCollection.ᜁ.Objects = xlsWorkbookObjectsCollection;
					int num = 0;
					int count = innerList.Count;
					int num2 = 2;
					for (;;)
					{
						int num3;
						int count2;
						switch (num2)
						{
						case 0:
							goto IL_012B;
						case 1:
							if (num3 >= count2)
							{
								num2 = 6;
								continue;
							}
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_016B;
							default:
							{
								if (false)
								{
								}
								XlsWorksheetBase xlsWorksheetBase = innerList[num3] as XlsWorksheetBase;
								XlsWorksheetBase xlsWorksheetBase2 = list[num3] as XlsWorksheetBase;
								xlsWorksheetBase.ᜁ(xlsWorksheetBase2);
								num3++;
								num2 = 5;
								continue;
							}
							}
							break;
						case 2:
							goto IL_014E;
						case 3:
						{
							if (num >= count)
							{
								num2 = 4;
								continue;
							}
							XlsWorksheetBase xlsWorksheetBase3 = innerList[num] as XlsWorksheetBase;
							object obj = xlsWorksheetBase3.Clone(xlsWorkbookObjectsCollection, false);
							list.Add(obj);
							num++;
							num2 = 7;
							continue;
						}
						case 4:
							goto IL_016B;
						case 5:
							goto IL_012B;
						case 6:
							return xlsWorkbookObjectsCollection;
						case 7:
							goto IL_014E;
						}
						break;
						IL_012B:
						num2 = 1;
						continue;
						IL_014E:
						num2 = 3;
						continue;
						IL_016B:
						num3 = 0;
						count2 = innerList.Count;
						num2 = 0;
					}
				}
				return xlsWorkbookObjectsCollection;
			}
			}
		}

		/// <summary>
		/// Returns single entry from the collection.
		/// </summary>
		// Token: 0x1700014F RID: 335
		ITabSheet ITabSheets.this[int index]
		{
			get
			{
				int num = 12;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00A5;
					case 1:
						num2 = 2;
						continue;
					case 2:
						goto IL_0087;
					}
					if (index < 0)
					{
						break;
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
					IL_0087:
					if (true)
					{
					}
					if (index <= base.Count - 1)
					{
						goto IL_00A7;
					}
					num2 = 0;
				}
				IL_005D:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⭁⩃≅ⵇ㉉", num), RecordTableEnumerator.b("ᑁ╃⩅㵇⽉汋ⵍㅏ㱑㩓㥕ⱗ穙㹛㭝䁟\u0e61ţᕥ᭧䩩ᡫ٭ᅯᱱ味䙵塷᭹ቻ\u1a7dꁿ\ue581\uf683\ue385\ue987ﺉ\ue98bﲍ낏\ue691ﲓ\uf795\uf697몙\udf9b\uf19d햟첡킣蚥薧誩鶫肭", num));
				IL_00A5:
				goto IL_005D;
				IL_00A7:
				return (ITabSheet)base.InnerList[index];
			}
		}

		// Token: 0x060003E1 RID: 993 RVA: 0x00023548 File Offset: 0x00022548
		private new void ᜀ()
		{
			int num = 13;
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_005A;
			}
			if (false)
			{
			}
			this.ᜁ = base.FindParent(typeof(XlsWorkbook)) as XlsWorkbook;
			if (this.ᜁ != null)
			{
				return;
			}
			IL_005A:
			throw new ArgumentNullException(RecordTableEnumerator.b("ፂ⑄㕆ⱈ╊㥌潎㹐ㅒ㽔㉖㩘⽚絜㱞`\u0d62\u0b64ࡦᵨ䭪ཬ੮兰ᕲ\u1a74ɶ\u1778ὺ卼", num));
		}

		// Token: 0x060003E2 RID: 994 RVA: 0x000235C8 File Offset: 0x000225C8
		protected override void OnInsertComplete(int index, object value)
		{
			for (;;)
			{
				spr\u252A spr_u252A = (spr\u252A)value;
				spr_u252A.add_NameChanged(new XlsEventHandler(this.ᜀ));
				this.ᜀ[spr_u252A.get_Name()] = index;
				int num = index;
				int count = base.List.Count;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						goto IL_0063;
					case 1:
						goto IL_0063;
					case 2:
						goto IL_0099;
					case 3:
						if (num >= count)
						{
							num2 = 2;
							continue;
						}
						this[index].set_RealIndex(num);
						num++;
						num2 = 1;
						continue;
					}
					break;
					IL_0063:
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
						break;
					}
				}
			}
			IL_0099:
			this.ᜁ.IncreaseSheetIndex(index);
			base.OnInsertComplete(index, value);
		}

		// Token: 0x060003E3 RID: 995 RVA: 0x000236AC File Offset: 0x000226AC
		protected override void OnSetComplete(int index, object oldValue, object newValue)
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
			XlsWorksheet xlsWorksheet = (XlsWorksheet)oldValue;
			XlsWorksheet xlsWorksheet2 = (XlsWorksheet)newValue;
			xlsWorksheet.NameChanged -= this.ᜀ;
			this.ᜀ.Remove(xlsWorksheet.Name);
			this.ᜀ[xlsWorksheet2.Name] = index;
			base.OnSetComplete(index, oldValue, newValue);
		}

		// Token: 0x060003E4 RID: 996 RVA: 0x00023734 File Offset: 0x00022734
		protected override void OnRemoveComplete(int index, object value)
		{
			switch (0)
			{
			default:
			{
				int num3;
				for (;;)
				{
					spr\u252A spr_u252A = (spr\u252A)value;
					spr_u252A.remove_NameChanged(new XlsEventHandler(this.ᜀ));
					this.ᜀ.Remove(spr_u252A.get_Name());
					int count = base.List.Count;
					int num = index;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_011F;
							}
							if (false)
							{
							}
							if (true)
							{
							}
							this.ᜁ.DecreaseSheetIndex(index);
							num3 = this.ᜁ.ActiveSheetIndex;
							num2 = 4;
							continue;
						case 1:
							goto IL_0147;
						case 2:
							if (index == count)
							{
								num2 = 9;
								continue;
							}
							goto IL_01BB;
						case 3:
							goto IL_0149;
						case 4:
							if (index >= this.ᜁ.ActiveSheetIndex)
							{
								num2 = 6;
								continue;
							}
							goto IL_012D;
						case 5:
							goto IL_0149;
						case 6:
							num2 = 10;
							continue;
						case 7:
							num2 = 2;
							continue;
						case 8:
						{
							if (num >= count)
							{
								num2 = 0;
								continue;
							}
							spr\u252A spr_u252A2 = this[index];
							spr_u252A2.set_RealIndex(num);
							this.ᜀ[spr_u252A2.get_Name()] = num;
							num++;
							goto IL_011F;
						}
						case 9:
							goto IL_012D;
						case 10:
							if (index == this.ᜁ.ActiveSheetIndex)
							{
								num2 = 7;
								continue;
							}
							goto IL_01BB;
						}
						break;
						IL_011F:
						num2 = 5;
						continue;
						IL_012D:
						num3--;
						this.ᜀ(num3);
						num2 = 1;
						continue;
						IL_0149:
						num2 = 8;
					}
				}
				IL_0147:
				IL_01BB:
				(this[num3] as ITabSheet).Activate();
				base.OnRemoveComplete(index, value);
				return;
			}
			}
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00023918 File Offset: 0x00022918
		private new void ᜀ(int A_0)
		{
			switch (0)
			{
			default:
			{
				int num = 17;
				int num4;
				for (;;)
				{
					int num3;
					switch (num)
					{
					case 0:
					{
						int num2;
						int count;
						if (num2 >= count)
						{
							num = 7;
							continue;
						}
						num = 14;
						continue;
					}
					case 1:
						if ((this[num3] as ITabSheet).Visibility == WorksheetVisibility.Visible)
						{
							num = 11;
							continue;
						}
						num3--;
						num = 16;
						continue;
					case 2:
						goto IL_00BC;
					case 3:
						if (num4 == -1)
						{
							num = 10;
							continue;
						}
						goto IL_0204;
					case 4:
						if (num3 < 0)
						{
							num = 9;
							continue;
						}
						num = 1;
						continue;
					case 5:
						goto IL_0087;
					case 6:
						goto IL_01CB;
					case 7:
						goto IL_019C;
					case 8:
						goto IL_017D;
					case 9:
						goto IL_00BC;
					case 10:
					{
						int num2 = A_0 + 1;
						int count = base.Count;
						num = 8;
						continue;
					}
					case 11:
						num4 = num3;
						num = 2;
						continue;
					case 12:
						goto IL_01CD;
					case 13:
						goto IL_017D;
					case 14:
					{
						int num2;
						if ((this[num2] as ITabSheet).Visibility == WorksheetVisibility.Visible)
						{
							num = 15;
							continue;
						}
						if (true)
						{
						}
						num2--;
						num = 13;
						continue;
					}
					case 15:
					{
						int num2;
						num4 = num2;
						num = 6;
						continue;
					}
					case 16:
						goto IL_01CD;
					}
					if ((this[A_0] as ITabSheet).Visibility == WorksheetVisibility.Visible)
					{
						num = 5;
						continue;
					}
					num4 = -1;
					num3 = A_0 - 1;
					num = 12;
					continue;
					IL_00BC:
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
					IL_017D:
					num = 0;
					continue;
					IL_01CD:
					num = 4;
				}
				IL_0087:
				this.ᜁ.ActiveSheetIndex = A_0;
				return;
				IL_019C:
				IL_01CB:
				IL_0204:
				this.ᜁ.ActiveSheetIndex = num4;
				return;
			}
			}
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00023B38 File Offset: 0x00022B38
		protected override void OnClearComplete()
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
			base.OnClearComplete();
			this.ᜀ.Clear();
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00023B84 File Offset: 0x00022B84
		private new void ᜀ(object A_0, XlsEventArgs A_1)
		{
			int num = 9;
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
				string text = (string)A_1.newValue;
				if (!this.ᜀ.ContainsKey(text))
				{
					string text2 = (string)A_1.oldValue;
					int num2 = this.ᜀ[text2];
					this.ᜀ.Remove(text2);
					this.ᜀ[text] = num2;
					return;
				}
				break;
			}
			}
			if (true)
			{
			}
			throw new ArgumentException(RecordTableEnumerator.b("焾\u2040⹂⁄杆♈ⵊ浌㡎㹐⅒㹔\u2456ㅘ㹚㡜⭞䅠\u0e62\u1064ᑦᵨ䭪ཬ੮兰ٲ᭴Ṷࡸ\u0e7a\u187c彾\ue880\ued82ꖄ\ue686ꦈﲊ\ue28cﶎ敖\uf192杖\uf896\uf298떚", num));
		}

		/// <summary>
		///
		/// </summary>
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x060003E8 RID: 1000 RVA: 0x00023C2C File Offset: 0x00022C2C
		// (remove) Token: 0x060003E9 RID: 1001 RVA: 0x00023CC0 File Offset: 0x00022CC0
		public event TabSheetMovedEventHandler TabSheetMoved
		{
			add
			{
				for (;;)
				{
					TabSheetMovedEventHandler tabSheetMovedEventHandler = this.ᜂ;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return;
						case 1:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0078;
							default:
								if (false)
								{
								}
								goto IL_0053;
							}
							break;
						case 2:
							goto IL_0078;
						}
						break;
						IL_0053:
						TabSheetMovedEventHandler tabSheetMovedEventHandler2 = tabSheetMovedEventHandler;
						TabSheetMovedEventHandler tabSheetMovedEventHandler3 = (TabSheetMovedEventHandler)Delegate.Combine(tabSheetMovedEventHandler2, value);
						tabSheetMovedEventHandler = Interlocked.CompareExchange<TabSheetMovedEventHandler>(ref this.ᜂ, tabSheetMovedEventHandler3, tabSheetMovedEventHandler2);
						num = 2;
						continue;
						IL_0078:
						if (tabSheetMovedEventHandler != tabSheetMovedEventHandler2)
						{
							goto IL_0053;
						}
						num = 0;
					}
				}
			}
			remove
			{
				for (;;)
				{
					TabSheetMovedEventHandler tabSheetMovedEventHandler = this.ᜂ;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0070;
						case 1:
							goto IL_007C;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0070;
							default:
								if (false)
								{
								}
								goto IL_004B;
							}
							break;
						}
						break;
						IL_004B:
						TabSheetMovedEventHandler tabSheetMovedEventHandler2 = tabSheetMovedEventHandler;
						TabSheetMovedEventHandler tabSheetMovedEventHandler3 = (TabSheetMovedEventHandler)Delegate.Remove(tabSheetMovedEventHandler2, value);
						tabSheetMovedEventHandler = Interlocked.CompareExchange<TabSheetMovedEventHandler>(ref this.ᜂ, tabSheetMovedEventHandler3, tabSheetMovedEventHandler2);
						num = 0;
						continue;
						IL_0070:
						if (tabSheetMovedEventHandler != tabSheetMovedEventHandler2)
						{
							goto IL_004B;
						}
						num = 1;
					}
				}
				IL_007C:
				if (true)
				{
				}
			}
		}

		// Token: 0x040000A6 RID: 166
		private new Dictionary<string, int> ᜀ = new Dictionary<string, int>();

		// Token: 0x040000A7 RID: 167
		private new XlsWorkbook ᜁ;

		// Token: 0x040000A8 RID: 168
		private long \u2609\u00A9\u00A6\u0084;

		// Token: 0x040000A9 RID: 169
		private new TabSheetMovedEventHandler ᜂ;
	}
}
