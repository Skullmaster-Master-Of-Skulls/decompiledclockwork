using System;
using System.Collections.Generic;
using System.IO;

namespace Spire.Xls.Core.Spreadsheet.Collections
{
	// Token: 0x02000029 RID: 41
	public class XlsAddInFunctionsCollection : CollectionExtended<XlsAddInFunction>, IAddInFunctions
	{
		// Token: 0x060002B8 RID: 696 RVA: 0x000185B8 File Offset: 0x000175B8
		internal XlsAddInFunctionsCollection(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
			this.ᜀ();
			this.ᜃ.ExternWorkbooks.Inserted += this.ᜀ;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x000185FC File Offset: 0x000175FC
		private new void ᜀ()
		{
			int num = 3;
			this.ᜃ = base.FindParent(typeof(XlsWorkbook)) as XlsWorkbook;
			if (this.ᜃ == null)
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
					throw new ArgumentNullException(RecordTableEnumerator.b("吸携弼倾⹀⡂", num));
				}
			}
		}

		// Token: 0x17000112 RID: 274
		public IAddInFunction this[int index]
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
				return base.List[index];
			}
		}

		/// <summary>
		/// Adds new add-in function.
		/// </summary>
		/// <param name="fileName">File name.</param>
		/// <param name="functionName">Function name.</param>
		/// <returns>Index of the new function.</returns>
		// Token: 0x060002BB RID: 699 RVA: 0x000186C4 File Offset: 0x000176C4
		public int Add(string fileName, string functionName)
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				int num2 = 15;
				XlsExternWorkbook xlsExternWorkbook;
				int num4;
				for (;;)
				{
					int num3;
					XlsExternBookCollection externWorkbooks;
					switch (num2)
					{
					case 0:
						goto IL_01B2;
					case 1:
						if (fileName == null)
						{
							num2 = 7;
							continue;
						}
						num2 = 6;
						continue;
					case 2:
						goto IL_01B7;
					case 3:
						if (fileName != null)
						{
							num2 = 11;
							continue;
						}
						goto IL_022D;
					case 4:
						goto IL_0114;
					case 5:
						num3 = this.ᜄ.Index;
						goto IL_0116;
					case 6:
						num3 = this.ᜂ[fileName];
						goto IL_0116;
					case 7:
						num2 = 5;
						continue;
					case 8:
						goto IL_0085;
					case 9:
						xlsExternWorkbook.IsAddInFunctions = true;
						num2 = 17;
						continue;
					case 10:
						if (functionName.Length == 0)
						{
							num2 = 4;
							continue;
						}
						num2 = 3;
						continue;
					case 11:
						fileName = Path.GetFullPath(fileName);
						if (true)
						{
						}
						num2 = 12;
						continue;
					case 12:
						goto IL_022D;
					case 13:
						if (this.Contains(fileName))
						{
							num2 = 16;
							continue;
						}
						num4 = externWorkbooks.Add(fileName);
						num2 = 18;
						continue;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0239;
						default:
							if (false)
							{
							}
							if (fileName == null)
							{
								num2 = 9;
								continue;
							}
							goto IL_017F;
						}
						break;
					case 16:
						num2 = 1;
						continue;
					case 17:
						goto IL_017F;
					case 18:
						goto IL_01B7;
					case 19:
						if (xlsExternWorkbook.ExternNames.ᜀ(functionName))
						{
							num2 = 0;
							continue;
						}
						goto IL_027E;
					}
					if (functionName == null)
					{
						num2 = 8;
						continue;
					}
					num2 = 10;
					continue;
					IL_0116:
					num4 = num3;
					num2 = 2;
					continue;
					IL_017F:
					num2 = 19;
					continue;
					IL_01B7:
					xlsExternWorkbook = externWorkbooks[num4];
					num2 = 14;
					continue;
					IL_0239:
					num2 = 13;
					continue;
					IL_022D:
					externWorkbooks = this.ᜃ.ExternWorkbooks;
					goto IL_0239;
				}
				IL_0085:
				throw new ArgumentNullException(RecordTableEnumerator.b("ⅆ㱈╊⹌㭎㡐㱒㭔ᥖ㡘㙚㡜", num));
				IL_0114:
				throw new ArgumentException(RecordTableEnumerator.b("ᑆ㵈㥊\u244cⅎ㙐獒㙔㙖㝘㕚㉜⭞䅠Ţd䝦౨٪ᵬ\u1b6eࡰ嵲", num), RecordTableEnumerator.b("ⅆ㱈╊⹌㭎㡐㱒㭔ᥖ㡘㙚㡜", num));
				IL_01B2:
				throw new ApplicationException(RecordTableEnumerator.b("\u0346㱈㭊⅌♎㉐㉒⅔㉖㵘筚㭜⩞འbᅤ\u0e66٨ժ䵬ݮၰr啴ᕶᱸṺ፼彾\ue780\uec82\uf084\ue986\ued88ꖊ", num));
				IL_027E:
				int num5 = xlsExternWorkbook.ExternNames.ᜃ(functionName);
				base.Add(new XlsAddInFunction(base.ReservedHandle, this, num4, num5));
				return base.Count - 1;
			}
			}
		}

		/// <summary>
		/// Adds new add-in function.
		/// </summary>
		/// <param name="functionName">Function to add.</param>
		/// <returns>Index of the added function.</returns>
		// Token: 0x060002BC RID: 700 RVA: 0x00018978 File Offset: 0x00017978
		public int Add(string functionName)
		{
			int num = 16;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_008C;
				case 1:
					if (functionName.Length == 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_00B4;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002C;
					default:
						goto IL_004A;
					}
					break;
				}
				goto IL_0029;
				IL_002C:
				num2 = 2;
				continue;
				IL_0029:
				if (functionName == null)
				{
					goto IL_002C;
				}
				num2 = 1;
			}
			IL_004A:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("⁅㵇⑉⽋㩍㥏㵑㩓ᡕ㥗㝙㥛", num));
			IL_008C:
			if (true)
			{
			}
			throw new ArgumentException(RecordTableEnumerator.b("ᕅ㱇㡉╋⁍㝏牑㝓㝕㙗㑙㍛⩝䁟aţ䙥൧ݩᱫ\u1a6d९山", num), RecordTableEnumerator.b("⁅㵇⑉⽋㩍㥏㵑㩓ᡕ㥗㝙㥛", num));
			IL_00B4:
			int num3 = this.ᜃ.InnerNamesColection.ᜀ(functionName);
			XlsAddInFunction xlsAddInFunction = new ExcelAddInFunction((spr\u2158)base.ReservedHandle, this, -1, num3);
			base.Add(xlsAddInFunction);
			return base.Count - 1;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x00018A70 File Offset: 0x00017A70
		public void Add(int bookIndex, int nameIndex)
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
			XlsAddInFunction xlsAddInFunction = new ExcelAddInFunction((spr\u2158)base.ReservedHandle, this, bookIndex, nameIndex);
			base.Add(xlsAddInFunction);
		}

		/// <summary>
		/// Removes add-in function with specified index.
		/// </summary>
		/// <param name="index">Item index to remove.</param>
		// Token: 0x060002BE RID: 702 RVA: 0x00018AC8 File Offset: 0x00017AC8
		public new void RemoveAt(int index)
		{
			int num = 11;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					num2 = 2;
					continue;
				case 2:
					if (index > base.Count - 1)
					{
						num2 = 3;
						continue;
					}
					goto IL_00A7;
				case 3:
					goto IL_00A5;
				}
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
					if (index < 0)
					{
						goto IL_0065;
					}
					break;
				}
				num2 = 1;
			}
			IL_0065:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⡀ⵂ⅄≆ㅈ", num), RecordTableEnumerator.b("ᝀ≂⥄㉆ⱈ歊⹌⹎㽐㵒㩔⍖祘㥚㡜罞ൠ٢ᙤᑦ䥨Ὢլ\u0e6eὰ卲䕴坶ᡸᕺ\u197c彾\ue680\uf182\ue084\ue686ﶈ\uee8aﾌ꾎\ue590ﮒ\uf494練릘\uf89a\uf29c\uea9e쾠힢认", num));
			IL_00A5:
			goto IL_0065;
			IL_00A7:
			XlsAddInFunction xlsAddInFunction = base.List[index];
			XlsExternWorkbook xlsExternWorkbook = this.ᜃ.ExternWorkbooks[xlsAddInFunction.BookIndex];
			xlsExternWorkbook.ExternNames.RemoveAt(xlsAddInFunction.NameIndex);
		}

		// Token: 0x060002BF RID: 703 RVA: 0x00018BB4 File Offset: 0x00017BB4
		public bool Contains(string workbookName)
		{
			if (workbookName == null)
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
					return this.ᜄ != null;
				}
			}
			return this.ᜂ.ContainsKey(workbookName);
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="addinFunctions"></param>
		// Token: 0x060002C0 RID: 704 RVA: 0x00018C10 File Offset: 0x00017C10
		public void CopyFrom(XlsAddInFunctionsCollection addinFunctions)
		{
			switch (0)
			{
			default:
			{
				int num = 4;
				for (;;)
				{
					int num2;
					int count;
					List<XlsAddInFunction> innerList;
					List<XlsAddInFunction> innerList2;
					switch (num)
					{
					case 0:
						goto IL_007E;
					case 1:
						goto IL_00E7;
					case 2:
					{
						int index = addinFunctions.ᜄ.Index;
						this.ᜄ = this.ᜃ.ExternWorkbooks[index];
						if (true)
						{
						}
						num = 0;
						continue;
					}
					case 3:
						goto IL_00E7;
					case 5:
						if (num2 < count)
						{
							XlsAddInFunction xlsAddInFunction = innerList[num2];
							xlsAddInFunction = (XlsAddInFunction)xlsAddInFunction.Clone(this);
							innerList2.Add(xlsAddInFunction);
							num2++;
							num = 1;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num = 6;
							continue;
						}
						break;
					case 6:
						return;
					}
					if (addinFunctions.ᜄ != null)
					{
						num = 2;
						continue;
					}
					IL_007E:
					innerList = addinFunctions.InnerList;
					innerList2 = base.InnerList;
					num2 = 0;
					count = innerList.Count;
					num = 3;
					continue;
					IL_00E7:
					num = 5;
				}
				return;
			}
			}
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x00018D44 File Offset: 0x00017D44
		private new void ᜀ(object A_0, CollectionChangeEventArgs<XlsExternWorkbook> A_1)
		{
			int num = 15;
			XlsExternWorkbook value;
			for (;;)
			{
				IL_0051:
				value = A_1.Value;
				if (true)
				{
				}
				int num2 = 4;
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
						switch (num2)
						{
						case 0:
						{
							string url;
							if (url != RecordTableEnumerator.b("敄", num))
							{
								num2 = 3;
								continue;
							}
							return;
						}
						case 1:
							goto IL_011F;
						case 2:
						{
							string url;
							if (url == null)
							{
								num2 = 1;
								continue;
							}
							num2 = 0;
							continue;
						}
						case 3:
						{
							string url;
							this.ᜂ.Add(url, value.Index);
							goto IL_00EF;
						}
						case 4:
							if (!value.IsInternalReference)
							{
								num2 = 6;
								continue;
							}
							return;
						case 5:
						{
							string url = value.URL;
							num2 = 2;
							continue;
						}
						case 6:
							num2 = 8;
							continue;
						case 7:
							goto IL_00FA;
						case 8:
							if (value.IsAddInFunctions)
							{
								num2 = 5;
								continue;
							}
							return;
						}
						goto IL_0051;
					}
					IL_00EF:
					num2 = 7;
				}
			}
			IL_00FA:
			return;
			IL_011F:
			this.ᜄ = value;
		}

		// Token: 0x04000080 RID: 128
		private float \u25D9\u0097\u0099\u0086;

		// Token: 0x04000081 RID: 129
		private bool[] \u25D8ª\u00A7\u0086;

		// Token: 0x04000082 RID: 130
		private float \u2609\u00A2\u0097\u008B;

		// Token: 0x04000083 RID: 131
		private new const string ᜀ = "\u0001";

		// Token: 0x04000084 RID: 132
		private int[] \u2460\u0089\u008A\u009C;

		// Token: 0x04000085 RID: 133
		private new const int ᜁ = -1;

		// Token: 0x04000086 RID: 134
		private new Dictionary<string, int> ᜂ = new Dictionary<string, int>();

		// Token: 0x04000087 RID: 135
		private bool \u25D8ª\u00AF\u00AC;

		// Token: 0x04000088 RID: 136
		private long[] \u2460\u00A5\u0082\u0092;

		// Token: 0x04000089 RID: 137
		private XlsWorkbook ᜃ;

		// Token: 0x0400008A RID: 138
		private XlsExternWorkbook ᜄ;
	}
}
