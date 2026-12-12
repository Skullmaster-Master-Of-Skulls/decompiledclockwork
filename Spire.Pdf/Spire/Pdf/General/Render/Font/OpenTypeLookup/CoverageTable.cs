using System;
using Spire.Pdf.General.Render.Font.OpenTypeFile;

namespace Spire.Pdf.General.Render.Font.OpenTypeLookup
{
	// Token: 0x02000E99 RID: 3737
	public class CoverageTable
	{
		// Token: 0x06006DD2 RID: 28114 RVA: 0x00592944 File Offset: 0x00591944
		public CoverageTable(uint offset, MBOBuffer bufTable)
		{
			this.m_offsetCoverageTable = offset;
			this.m_bufTable = bufTable;
		}

		// Token: 0x06006DD3 RID: 28115 RVA: 0x00592968 File Offset: 0x00591968
		public ushort F1GetGlyphID(uint iPos)
		{
			if (this.CoverageFormat != 1)
			{
				for (;;)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0033;
					}
				}
				IL_0033:
				if (false)
				{
				}
				throw new InvalidOperationException();
			}
			uint num = this.m_offsetCoverageTable + 4U + iPos * 2U;
			return this.m_bufTable.GetUshort(num);
		}

		// Token: 0x06006DD4 RID: 28116 RVA: 0x005929D0 File Offset: 0x005919D0
		public CoverageTable.RangeRecord F2GetRangeRecord(uint i)
		{
			int num = 0;
			for (;;)
			{
				CoverageTable.RangeRecord rangeRecord;
				switch (num)
				{
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009E;
					default:
					{
						if (false)
						{
						}
						rangeRecord = new CoverageTable.RangeRecord();
						uint num2 = this.m_offsetCoverageTable + 4U + i * 6U;
						rangeRecord.Start = this.m_bufTable.GetUshort(num2);
						rangeRecord.End = this.m_bufTable.GetUshort(num2 + 2U);
						rangeRecord.StartCoverageIndex = this.m_bufTable.GetUshort(num2 + 4U);
						num = 2;
						continue;
					}
					}
					break;
				case 2:
					return rangeRecord;
				case 3:
					if (i < (uint)this.F2RangeCount)
					{
						num = 1;
						continue;
					}
					return rangeRecord;
				case 4:
					goto IL_0035;
				}
				if (this.CoverageFormat != 2)
				{
					num = 4;
					continue;
				}
				rangeRecord = null;
				IL_009E:
				num = 3;
			}
			IL_0035:
			if (true)
			{
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06006DD5 RID: 28117 RVA: 0x00592ACC File Offset: 0x00591ACC
		public CoverageTable.CoverageResults GetGlyphCoverage(ushort nGlyph)
		{
			switch (0)
			{
			default:
			{
				CoverageTable.CoverageResults coverageResults;
				ushort num2;
				CoverageTable.RangeRecord rangeRecord;
				ushort num3;
				for (;;)
				{
					coverageResults.bCovered = false;
					coverageResults.CoverageIndex = 0;
					int num = 4;
					for (;;)
					{
						uint num4;
						switch (num)
						{
						case 0:
							goto IL_019C;
						case 1:
							goto IL_00B1;
						case 2:
							num = 8;
							continue;
						case 3:
						{
							ushort f1GlyphCount = this.F1GlyphCount;
							num2 = 0;
							if (true)
							{
							}
							num = 7;
							continue;
						}
						case 4:
							if (this.CoverageFormat == 1)
							{
								num = 3;
								continue;
							}
							num = 16;
							continue;
						case 5:
							goto IL_013D;
						case 6:
						{
							ushort f1GlyphCount;
							if (num2 < f1GlyphCount)
							{
								num = 14;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0149;
							default:
								if (false)
								{
								}
								num = 15;
								continue;
							}
							break;
						}
						case 7:
							goto IL_0205;
						case 8:
							if (nGlyph <= rangeRecord.End)
							{
								num = 1;
								continue;
							}
							goto IL_00F1;
						case 9:
							goto IL_0205;
						case 10:
							goto IL_0170;
						case 11:
							if (nGlyph >= rangeRecord.Start)
							{
								num = 2;
								continue;
							}
							goto IL_00F1;
						case 12:
							num3 = 0;
							num4 = 0U;
							num = 13;
							continue;
						case 13:
							goto IL_0170;
						case 14:
							if (nGlyph == this.F1GetGlyphID((uint)num2))
							{
								num = 5;
								continue;
							}
							num2 += 1;
							num = 9;
							continue;
						case 15:
							return coverageResults;
						case 16:
							if (this.CoverageFormat == 2)
							{
								num = 12;
								continue;
							}
							return coverageResults;
						case 17:
							if (num4 >= (uint)this.F2RangeCount)
							{
								num = 0;
								continue;
							}
							rangeRecord = this.F2GetRangeRecord(num4);
							goto IL_0149;
						}
						break;
						IL_00F1:
						num3 += rangeRecord.End - rangeRecord.Start + 1;
						num4 += 1U;
						num = 10;
						continue;
						IL_0149:
						num = 11;
						continue;
						IL_0170:
						num = 17;
						continue;
						IL_0205:
						num = 6;
					}
				}
				IL_00B1:
				coverageResults.bCovered = true;
				coverageResults.CoverageIndex = num3 + nGlyph - rangeRecord.Start;
				return coverageResults;
				IL_013D:
				coverageResults.bCovered = true;
				coverageResults.CoverageIndex = num2;
				return coverageResults;
				IL_019C:
				return coverageResults;
			}
			}
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x06006DD6 RID: 28118 RVA: 0x00592D20 File Offset: 0x00591D20
		public ushort CoverageFormat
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
				return this.m_bufTable.GetUshort(this.m_offsetCoverageTable);
			}
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x06006DD7 RID: 28119 RVA: 0x00592D6C File Offset: 0x00591D6C
		public ushort F1GlyphCount
		{
			get
			{
				if (this.CoverageFormat != 1)
				{
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_002B;
						}
					}
					IL_002B:
					if (true)
					{
					}
					if (false)
					{
					}
					throw new InvalidOperationException();
				}
				return this.m_bufTable.GetUshort(this.m_offsetCoverageTable + 2U);
			}
		}

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x06006DD8 RID: 28120 RVA: 0x00592DCC File Offset: 0x00591DCC
		public ushort F2RangeCount
		{
			get
			{
				if (this.CoverageFormat != 2)
				{
					for (;;)
					{
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0033;
						}
					}
					IL_0033:
					if (false)
					{
					}
					throw new InvalidOperationException();
				}
				return this.m_bufTable.GetUshort(this.m_offsetCoverageTable + 2U);
			}
		}

		// Token: 0x04005B65 RID: 23397
		protected MBOBuffer m_bufTable;

		// Token: 0x04005B66 RID: 23398
		protected uint m_offsetCoverageTable;

		// Token: 0x02000E9A RID: 3738
		public struct CoverageResults
		{
			// Token: 0x04005B67 RID: 23399
			private byte \u25D9\u0092\u0086\u008E;

			// Token: 0x04005B68 RID: 23400
			private bool[] \u25D9\u009F\u009C\u0099;

			// Token: 0x04005B69 RID: 23401
			private bool[] \u25D9\u0090\u00AF\u0081;

			// Token: 0x04005B6A RID: 23402
			private bool \u25D8\u00A0\u00A3\u00A0;

			// Token: 0x04005B6B RID: 23403
			public bool bCovered;

			// Token: 0x04005B6C RID: 23404
			public ushort CoverageIndex;
		}

		// Token: 0x02000E9B RID: 3739
		public enum FieldOffsets
		{
			// Token: 0x04005B6E RID: 23406
			CoverageFormat
		}

		// Token: 0x02000E9C RID: 3740
		public enum FieldOffsets1
		{
			// Token: 0x04005B70 RID: 23408
			GlyphArray = 4,
			// Token: 0x04005B71 RID: 23409
			GlyphCount = 2
		}

		// Token: 0x02000E9D RID: 3741
		public enum FieldOffsets2
		{
			// Token: 0x04005B73 RID: 23411
			RangeCount = 2,
			// Token: 0x04005B74 RID: 23412
			RangeRecordArray = 4
		}

		// Token: 0x02000E9E RID: 3742
		public class RangeRecord
		{
			// Token: 0x04005B75 RID: 23413
			private int \u2460\u009E\u00A0\u00B0;

			// Token: 0x04005B76 RID: 23414
			private string \u2460\u00A0\u0086\u00A8;

			// Token: 0x04005B77 RID: 23415
			public ushort End;

			// Token: 0x04005B78 RID: 23416
			private bool \u25D8\u008C\u008D\u009F;

			// Token: 0x04005B79 RID: 23417
			public ushort Start;

			// Token: 0x04005B7A RID: 23418
			public ushort StartCoverageIndex;
		}
	}
}
