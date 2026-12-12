using System;
using System.Collections.Generic;
using System.IO;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Security;

namespace Spire.Xls.Core.Spreadsheet.Collections
{
	// Token: 0x02000023 RID: 35
	public class XlsVPageBreaksCollection : CollectionExtended<IVPageBreak>, IVPageBreaks, IRecordStorage
	{
		// Token: 0x17000101 RID: 257
		protected internal IVPageBreak this[IXLSRange location]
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
				return this.GetPageBreak(location.Column);
			}
		}

		// Token: 0x0600027B RID: 635 RVA: 0x000163FC File Offset: 0x000153FC
		protected internal IVPageBreak Add(IXLSRange range)
		{
			int num = 3;
			while (range == null)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				if (false)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("䬸娺匼堾⑀", num));
			}
			IVPageBreak ivpageBreak = new VPageBreak((spr\u2158)base.ReservedHandle, this, range);
			base.Add(ivpageBreak);
			return ivpageBreak;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00016474 File Offset: 0x00015474
		protected internal IVPageBreak Remove(IXLSRange location)
		{
			IVPageBreak ivpageBreak;
			for (;;)
			{
				IL_0014:
				int num = this.ᜀ(location);
				ivpageBreak = null;
				for (;;)
				{
					IL_001E:
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return ivpageBreak;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_001E;
							default:
								if (false)
								{
								}
								ivpageBreak = base.List[num];
								base.RemoveAt(num);
								if (true)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						case 2:
							if (num >= 0)
							{
								num2 = 1;
								continue;
							}
							return ivpageBreak;
						}
						goto IL_0014;
					}
				}
			}
			return ivpageBreak;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00016504 File Offset: 0x00015504
		protected internal IVPageBreak GetPageBreak(int iColumn)
		{
			switch (0)
			{
			default:
			{
				IVPageBreak ivpageBreak;
				for (;;)
				{
					int num;
					int num2;
					int count;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0065:
						num++;
						num2 = 4;
						break;
					default:
						if (false)
						{
						}
						ivpageBreak = null;
						num = 0;
						count = base.Count;
						num2 = 1;
						break;
					}
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (num >= count)
							{
								num2 = 2;
								continue;
							}
							XlsVPageBreak xlsVPageBreak = base[num] as XlsVPageBreak;
							num2 = 3;
							continue;
						}
						case 1:
							goto IL_00C0;
						case 2:
							return ivpageBreak;
						case 3:
						{
							XlsVPageBreak xlsVPageBreak;
							if (xlsVPageBreak.Location.Column == iColumn)
							{
								num2 = 6;
								continue;
							}
							goto IL_0065;
						}
						case 4:
							goto IL_00C0;
						case 5:
							return ivpageBreak;
						case 6:
						{
							XlsVPageBreak xlsVPageBreak;
							ivpageBreak = xlsVPageBreak;
							num2 = 5;
							continue;
						}
						}
						break;
						IL_00C0:
						if (true)
						{
						}
						num2 = 0;
					}
				}
				return ivpageBreak;
			}
			}
		}

		// Token: 0x0600027E RID: 638 RVA: 0x000165F8 File Offset: 0x000155F8
		private new int ᜀ(IXLSRange A_0)
		{
			switch (0)
			{
			default:
			{
				int num;
				for (;;)
				{
					for (;;)
					{
						num = -1;
						int row = A_0.Row;
						int column = A_0.Column;
						int num2 = 0;
						int count = base.Count;
						int num3 = 7;
						for (;;)
						{
							switch (num3)
							{
							case 0:
							{
								IXLSRange location;
								if (location.Row != row)
								{
									goto IL_006D;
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
									num3 = 3;
									continue;
								}
								break;
							}
							case 1:
								goto IL_00EB;
							case 2:
								return num;
							case 3:
								if (true)
								{
								}
								num3 = 8;
								continue;
							case 4:
								num = num2;
								num3 = 2;
								continue;
							case 5:
								return num;
							case 6:
							{
								if (num2 >= count)
								{
									num3 = 5;
									continue;
								}
								XlsVPageBreak xlsVPageBreak = base[num2] as XlsVPageBreak;
								IXLSRange location = xlsVPageBreak.Location;
								num3 = 0;
								continue;
							}
							case 7:
								goto IL_00EB;
							case 8:
							{
								IXLSRange location;
								if (location.Column == column)
								{
									num3 = 4;
									continue;
								}
								goto IL_006D;
							}
							}
							break;
							IL_006D:
							num2++;
							num3 = 1;
							continue;
							IL_00EB:
							num3 = 6;
						}
					}
				}
				return num;
			}
			}
		}

		/// <summary>
		/// Gets manual breaks count. Read-only.
		/// </summary>
		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600027F RID: 639 RVA: 0x0001673C File Offset: 0x0001573C
		public int ManualBreakCount
		{
			get
			{
				int num = 0;
				IEnumerator<IVPageBreak> enumerator = base.List.GetEnumerator();
				try
				{
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 5;
								continue;
							}
							XlsVPageBreak xlsVPageBreak = (XlsVPageBreak)enumerator.Current;
							if (true)
							{
							}
							num2 = 6;
							continue;
						}
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0091;
							default:
								if (false)
								{
								}
								break;
							}
							break;
						case 3:
							goto IL_00C6;
						case 4:
							goto IL_0091;
						case 5:
							num2 = 3;
							continue;
						case 6:
						{
							XlsVPageBreak xlsVPageBreak;
							if (xlsVPageBreak.Type == PageBreakType.Manual)
							{
								num2 = 4;
								continue;
							}
							break;
						}
						}
						IL_0077:
						num2 = 1;
						continue;
						goto IL_0077;
						IL_0091:
						num++;
						num2 = 2;
					}
					IL_00C6:;
				}
				finally
				{
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							enumerator.Dispose();
							num2 = 2;
							continue;
						case 2:
							goto IL_00FF;
						}
						if (enumerator == null)
						{
							break;
						}
						num2 = 1;
					}
					IL_00FF:;
				}
				return num;
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0001685C File Offset: 0x0001585C
		internal XlsVPageBreaksCollection(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
			this.ᜁ();
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00016878 File Offset: 0x00015878
		private new void ᜁ()
		{
			int num = 7;
			for (;;)
			{
				this.ᜀ = base.FindParent(typeof(XlsWorkbook)) as XlsWorkbook;
				if (this.ᜀ != null)
				{
					return;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0044;
				}
			}
			IL_0044:
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䴼帾㍀♂⭄㍆", num));
		}

		// Token: 0x06000282 RID: 642 RVA: 0x000168F8 File Offset: 0x000158F8
		internal new void ᜀ(spr\u2583 A_0)
		{
			int num = 16;
			switch (0)
			{
			default:
			{
				int num2 = 0;
				for (;;)
				{
					int num3;
					int num4;
					spr\u2583.ᜀ[] array;
					switch (num2)
					{
					case 1:
						goto IL_00BF;
					case 2:
						goto IL_00BF;
					case 3:
						goto IL_0055;
					case 4:
						return;
					case 5:
						if (num3 < num4)
						{
							spr\u2583.ᜀ ᜀ = array[num3];
							XlsVPageBreak xlsVPageBreak = new VPageBreak((spr\u2158)base.ReservedHandle, this, ᜀ);
							base.Add(xlsVPageBreak);
							num3++;
							num2 = 2;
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
							num2 = 4;
							continue;
						}
						break;
					}
					if (A_0 == null)
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					array = A_0.ᜀ();
					num3 = 0;
					num4 = array.Length;
					num2 = 1;
					continue;
					IL_00BF:
					num2 = 5;
				}
				IL_0055:
				throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⥉⍋㱍㑏", num));
			}
			}
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00016A00 File Offset: 0x00015A00
		internal new void ᜀ(RecordArrayList A_0)
		{
			int num = 8;
			int num2 = 2;
			for (;;)
			{
				spr\u2583 spr_u;
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0079;
					default:
						goto IL_004E;
					}
					break;
				case 1:
					if (spr_u != null)
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					return;
				case 3:
					A_0.ᜀ(spr_u);
					num2 = 4;
					continue;
				case 4:
					return;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				spr_u = this.ᜀ();
				IL_0079:
				num2 = 1;
			}
			IL_004E:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䰽┿⅁⭃㑅ⱇ㥉", num));
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00016ABC File Offset: 0x00015ABC
		private new spr\u2583 ᜀ()
		{
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				spr\u2583.ᜀ[] array;
				for (;;)
				{
					int count = base.Count;
					int num = 5;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00E1;
						case 1:
							goto IL_00C5;
						case 2:
						{
							int num2;
							if (num2 >= count)
							{
								num = 0;
								continue;
							}
							List<IVPageBreak> innerList;
							XlsVPageBreak xlsVPageBreak = innerList[num2] as XlsVPageBreak;
							array[num2] = xlsVPageBreak.VPageBreak;
							num2++;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00C3;
							default:
								if (false)
								{
								}
								num = 4;
								continue;
							}
							break;
						}
						case 3:
							goto IL_0053;
						case 4:
							goto IL_00C5;
						case 5:
						{
							if (count == 0)
							{
								num = 3;
								continue;
							}
							array = new spr\u2583.ᜀ[count];
							List<IVPageBreak> innerList = base.InnerList;
							int num2 = 0;
							num = 1;
							continue;
						}
						}
						break;
						IL_00C5:
						num = 2;
					}
				}
				IL_0053:
				IL_00C3:
				return null;
				IL_00E1:
				spr\u2583 spr_u = (spr\u2583)spr\u175E.ᜀ(TBIFFRecord.VerticalPageBreaks);
				spr_u.ᜀ(array);
				return spr_u;
			}
			}
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00016BC4 File Offset: 0x00015BC4
		public override object Clone(object parent)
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
			XlsVPageBreaksCollection xlsVPageBreaksCollection = (XlsVPageBreaksCollection)base.Clone(parent);
			xlsVPageBreaksCollection.ᜁ();
			return xlsVPageBreaksCollection;
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00016C14 File Offset: 0x00015C14
		internal new void ᜀ(XlsVPageBreak A_0)
		{
			int num = 6;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					return;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0053;
					default:
						if (false)
						{
						}
						if (this.ᜀ(A_0.Location) < 0)
						{
							num2 = 3;
							continue;
						}
						return;
					}
					break;
				case 3:
					base.Add(A_0);
					num2 = 1;
					continue;
				case 4:
					goto IL_0040;
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 4;
					continue;
				}
				IL_0053:
				num2 = 2;
			}
			IL_0040:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰻弽✿❁ك㑅ⵇ⭉❋", num));
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00016CD0 File Offset: 0x00015CD0
		internal new void ᜂ()
		{
			switch (0)
			{
			default:
			{
				List<XlsVPageBreak> list = new List<XlsVPageBreak>();
				IEnumerator<IVPageBreak> enumerator = base.List.GetEnumerator();
				try
				{
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0254:
						goto IL_012A;
					default:
						if (false)
						{
						}
						num = 1;
						break;
					}
					for (;;)
					{
						IL_00EA:
						switch (num)
						{
						case 0:
						{
							spr\u2583.ᜀ ᜀ;
							XlsWorkbook xlsWorkbook;
							ᜀ.ᜁ((uint)((ushort)(xlsWorkbook.MaxRowCount - 1)));
							num = 9;
							continue;
						}
						case 2:
							goto IL_0265;
						case 3:
						{
							spr\u2583.ᜀ ᜀ;
							XlsWorkbook xlsWorkbook;
							if ((ulong)ᜀ.ᜃ() > (ulong)((long)(xlsWorkbook.MaxRowCount - 1)))
							{
								num = 5;
								continue;
							}
							goto IL_012A;
						}
						case 4:
							num = 2;
							continue;
						case 5:
						{
							spr\u2583.ᜀ ᜀ;
							XlsWorkbook xlsWorkbook;
							ᜀ.ᜀ((uint)((ushort)(xlsWorkbook.MaxRowCount - 1)));
							num = 12;
							continue;
						}
						case 6:
						{
							spr\u2583.ᜀ ᜀ;
							XlsWorkbook xlsWorkbook;
							if ((ulong)ᜀ.ᜀ() > (ulong)((long)(xlsWorkbook.MaxRowCount - 1)))
							{
								num = 0;
								continue;
							}
							break;
						}
						case 7:
						{
							if (!enumerator.MoveNext())
							{
								num = 4;
								continue;
							}
							XlsVPageBreak xlsVPageBreak = (XlsVPageBreak)enumerator.Current;
							XlsWorksheet xlsWorksheet = ((XlsPageSetup)base.Parent).Worksheet;
							XlsWorkbook xlsWorkbook = (XlsWorkbook)xlsWorksheet.Workbook;
							spr\u2583.ᜀ ᜀ = xlsVPageBreak.VPageBreak;
							num = 8;
							continue;
						}
						case 8:
						{
							spr\u2583.ᜀ ᜀ;
							XlsWorkbook xlsWorkbook;
							if ((int)ᜀ.ᜁ() > xlsWorkbook.MaxColumnCount)
							{
								num = 11;
								continue;
							}
							num = 3;
							continue;
						}
						case 11:
						{
							XlsVPageBreak xlsVPageBreak;
							list.Add(xlsVPageBreak);
							num = 10;
							continue;
						}
						case 12:
							goto IL_0254;
						}
						IL_0163:
						num = 7;
						continue;
						goto IL_0163;
					}
					IL_0265:
					goto IL_00AC;
					IL_012A:
					num = 6;
					goto IL_00EA;
				}
				finally
				{
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							goto IL_02A7;
						case 2:
							enumerator.Dispose();
							num = 1;
							continue;
						}
						if (enumerator == null)
						{
							break;
						}
						num = 2;
					}
					IL_02A7:;
				}
				return;
				for (;;)
				{
					IL_00AC:
					using (List<XlsVPageBreak>.Enumerator enumerator2 = list.GetEnumerator())
					{
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 1:
								num = 4;
								continue;
							case 3:
							{
								if (true)
								{
								}
								if (!enumerator2.MoveNext())
								{
									num = 1;
									continue;
								}
								XlsVPageBreak xlsVPageBreak2 = enumerator2.Current;
								base.Remove(xlsVPageBreak2);
								num = 2;
								continue;
							}
							case 4:
								goto IL_0099;
							}
							IL_004E:
							num = 3;
							continue;
							goto IL_004E;
						}
						IL_0099:
						break;
					}
				}
				return;
			}
			}
		}

		/// <summary>
		/// Returns type code of the biff storage. Read-only.
		/// </summary>
		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000288 RID: 648 RVA: 0x00016FBC File Offset: 0x00015FBC
		public TBIFFRecord TypeCode
		{
			get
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
				return TBIFFRecord.Unknown;
			}
		}

		/// <summary>
		/// Returns code of the biff storage. Read-only.
		/// </summary>
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000289 RID: 649 RVA: 0x00016FF8 File Offset: 0x00015FF8
		public int RecordCode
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
				return 0;
			}
		}

		/// <summary>
		/// Indicates whether data array is required by this record.
		/// </summary>
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600028A RID: 650 RVA: 0x00017034 File Offset: 0x00016034
		public bool NeedDataArray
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
				return false;
			}
		}

		/// <summary>
		/// Indicates record position in stream. This is a utility member of class and
		/// is used only in the serialization process. Does not influence the data.
		/// </summary>
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600028B RID: 651 RVA: 0x00017070 File Offset: 0x00016070
		// (set) Token: 0x0600028C RID: 652 RVA: 0x000170B0 File Offset: 0x000160B0
		public long StreamPos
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
				return -1L;
			}
			set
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
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x000170EC File Offset: 0x000160EC
		public int GetStoreSize(ExcelVersion version)
		{
			int count;
			for (;;)
			{
				count = base.Count;
				if (count > 0)
				{
					goto IL_003E;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0023;
				}
			}
			IL_0023:
			if (true)
			{
			}
			if (false)
			{
			}
			return -4;
			IL_003E:
			return 6 * count + 2;
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0001713C File Offset: 0x0001613C
		public int FillStream(BinaryWriter writer, DataProvider provider, IEncryptor encryptor, int streamPosition)
		{
			spr\u2583 spr_u;
			for (;;)
			{
				spr_u = this.ᜀ();
				if (spr_u != null)
				{
					goto IL_003C;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0022;
				}
			}
			IL_0022:
			if (false)
			{
			}
			if (true)
			{
			}
			return 0;
			IL_003C:
			return spr_u.FillStream(writer, provider, encryptor, streamPosition);
		}

		// Token: 0x04000079 RID: 121
		private int \u2460\u008C\u0088\u0091;

		// Token: 0x0400007A RID: 122
		private string \u25D8\u008C\u00A3\u0086;

		// Token: 0x0400007B RID: 123
		private new XlsWorkbook ᜀ;
	}
}
