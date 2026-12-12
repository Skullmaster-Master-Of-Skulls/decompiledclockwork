using System;
using System.Collections;
using System.Collections.Generic;
using Spire.Xls.Collections;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.PivotTables;

namespace Spire.Xls.Core.Spreadsheet.Collections
{
	// Token: 0x020001E6 RID: 486
	public class XlsPivotTablesCollection : CollectionExtended<object>, ICloneParent
	{
		// Token: 0x06001BB9 RID: 7097 RVA: 0x000EEB00 File Offset: 0x000EDB00
		internal XlsPivotTablesCollection(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
		}

		// Token: 0x06001BBA RID: 7098 RVA: 0x000EEB18 File Offset: 0x000EDB18
		public int SerilizeDataFromList(IList data, int pos)
		{
			int num = 16;
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_004C;
				case 1:
					goto IL_00CA;
				case 2:
				{
					BiffRecordRaw biffRecordRaw;
					if (biffRecordRaw.TypeCode != TBIFFRecord.PivotViewDefinition)
					{
						num2 = 4;
						continue;
					}
					XlsPivotTable xlsPivotTable = new XlsPivotTable(base.ReservedHandle, this);
					pos = xlsPivotTable.Parse(data, pos);
					biffRecordRaw = (BiffRecordRaw)data[pos];
					base.List.Add(xlsPivotTable);
					num2 = 1;
					continue;
				}
				case 3:
					if (true)
					{
					}
					goto IL_00CA;
				case 4:
					goto IL_00ED;
				case 5:
				{
					if (pos > data.Count - 1)
					{
						num2 = 9;
						continue;
					}
					BiffRecordRaw biffRecordRaw = (BiffRecordRaw)data[pos];
					num2 = 3;
					continue;
				}
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return pos;
					default:
						if (false)
						{
						}
						if (pos >= 0)
						{
							num2 = 8;
							continue;
						}
						goto IL_0070;
					}
					break;
				case 8:
					num2 = 5;
					continue;
				case 9:
					goto IL_0171;
				}
				if (data == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 7;
				continue;
				IL_00CA:
				num2 = 2;
			}
			IL_004C:
			throw new ArgumentNullException(RecordTableEnumerator.b("≅⥇㹉ⵋ", num));
			IL_0070:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㙅❇㥉", num), RecordTableEnumerator.b("၅⥇♉㥋⭍灏ㅑ㕓㡕㙗㕙⡛繝ɟݡ䑣\u0a65൧ᥩὫ乭ѯ\u1a71ᕳᡵ塷䩹屻ώ\uee7f\ue681ꒃ\ue185慎\uef89\ued8b揄\uf58f\ue091뒓\ue295\uf097ﮙ\uf29b뺝쒟쎡킣장袧용즫삭\ud7af욱\udcb3颵", num));
			IL_00ED:
			return pos;
			IL_0171:
			goto IL_0070;
		}

		// Token: 0x06001BBB RID: 7099 RVA: 0x000EEC9C File Offset: 0x000EDC9C
		internal new void ᜀ(RecordArrayList A_0)
		{
			int num = 5;
			int num2 = 0;
			for (;;)
			{
				int num3;
				int count;
				switch (num2)
				{
				case 1:
					goto IL_003C;
				case 2:
					return;
				case 3:
				{
					if (num3 >= count)
					{
						num2 = 2;
						continue;
					}
					if (true)
					{
					}
					XlsPivotTable xlsPivotTable = (XlsPivotTable)base.InnerList[num3];
					xlsPivotTable.Serialize(A_0);
					num3++;
					num2 = 4;
					continue;
				}
				case 4:
					goto IL_0094;
				case 5:
					goto IL_0094;
				}
				IL_0031:
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				num3 = 0;
				count = base.Count;
				num2 = 5;
				continue;
				IL_0094:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0031;
				default:
					if (false)
					{
					}
					num2 = 3;
					break;
				}
			}
			IL_003C:
			throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼尾⹀ㅂ⅄㑆", num));
		}

		// Token: 0x06001BBC RID: 7100 RVA: 0x000EED84 File Offset: 0x000EDD84
		public PivotTablesCollection Clone(XlsWorksheet worksheet, Dictionary<string, string> hashWorksheetNames)
		{
			switch (0)
			{
			default:
			{
				PivotTablesCollection pivotTablesCollection;
				for (;;)
				{
					pivotTablesCollection = new PivotTablesCollection((spr\u2158)worksheet.AppImplementation, worksheet);
					XlsWorkbook parentWorkbook = worksheet.ParentWorkbook;
					int num = 0;
					int count = base.Count;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (num >= count)
							{
								num2 = 1;
								continue;
							}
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
								if (true)
								{
								}
								XlsPivotTable xlsPivotTable = (XlsPivotTable)base[num];
								xlsPivotTable = xlsPivotTable.ᜀ(pivotTablesCollection, hashWorksheetNames);
								pivotTablesCollection.ᜁ(xlsPivotTable);
								num++;
								num2 = 2;
								continue;
							}
							}
							break;
						case 1:
							return pivotTablesCollection;
						case 2:
							goto IL_0054;
						case 3:
							goto IL_0054;
						}
						break;
						IL_0054:
						num2 = 0;
					}
				}
				return pivotTablesCollection;
			}
			}
		}

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06001BBD RID: 7101 RVA: 0x000EEE5C File Offset: 0x000EDE5C
		internal XlsWorksheet ParentWorksheet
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
				return base.FindParent(typeof(XlsWorksheet)) as XlsWorksheet;
			}
		}
	}
}
