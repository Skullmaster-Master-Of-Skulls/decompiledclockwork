using System;
using Spire.Pdf.General.Render.Font.OpenTypeLookup;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000267 RID: 615
	public class Table_GDEF : OpenTypeTable
	{
		// Token: 0x06001050 RID: 4176 RVA: 0x000E79E4 File Offset: 0x000E69E4
		public Table_GDEF(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x000E79FC File Offset: 0x000E69FC
		public Table_GDEF.AttachListTable GetAttachListTable()
		{
			Table_GDEF.AttachListTable attachListTable;
			for (;;)
			{
				attachListTable = null;
				if (true)
				{
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.AttachListOffset != 0)
						{
							num = 1;
							continue;
						}
						return attachListTable;
					case 1:
						attachListTable = new Table_GDEF.AttachListTable(this.AttachListOffset, this.m_bufTable);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 2:
						return attachListTable;
					}
					break;
				}
			}
			return attachListTable;
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x000E7A84 File Offset: 0x000E6A84
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					this.m_cache = new Table_GDEF.GDEF_cache();
					goto IL_0067;
				case 2:
					goto IL_006F;
				}
				if (true)
				{
				}
				if (this.m_cache != null)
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
					num = 1;
					continue;
				}
				IL_0067:
				num = 2;
			}
			IL_006F:
			return this.m_cache;
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x000E7B08 File Offset: 0x000E6B08
		public ClassDefTable GetGlyphClassDefTable()
		{
			ClassDefTable classDefTable;
			for (;;)
			{
				classDefTable = null;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						classDefTable = new ClassDefTable((uint)this.GlyphClassDefOffset, this.m_bufTable);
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
							num = 2;
							continue;
						}
						break;
					case 1:
						if (this.GlyphClassDefOffset != 0)
						{
							num = 0;
							continue;
						}
						return classDefTable;
					case 2:
						return classDefTable;
					}
					break;
				}
			}
			return classDefTable;
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x000E7B90 File Offset: 0x000E6B90
		public Table_GDEF.LigCaretListTable GetLigCaretListTable()
		{
			Table_GDEF.LigCaretListTable ligCaretListTable;
			for (;;)
			{
				ligCaretListTable = null;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return ligCaretListTable;
					case 1:
						if (this.LigCaretListOffset != 0)
						{
							num = 2;
							continue;
						}
						return ligCaretListTable;
					case 2:
						ligCaretListTable = new Table_GDEF.LigCaretListTable(this.LigCaretListOffset, this.m_bufTable);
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
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
			return ligCaretListTable;
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x000E7C18 File Offset: 0x000E6C18
		public ClassDefTable GetMarkAttachClassDefTable()
		{
			ClassDefTable classDefTable;
			for (;;)
			{
				classDefTable = null;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						classDefTable = new ClassDefTable((uint)this.MarkAttachClassDefOffset, this.m_bufTable);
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
							num = 1;
							continue;
						}
						break;
					case 1:
						return classDefTable;
					case 2:
						if (this.MarkAttachClassDefOffset != 0)
						{
							num = 0;
							continue;
						}
						return classDefTable;
					}
					break;
				}
			}
			return classDefTable;
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06001056 RID: 4182 RVA: 0x000E7CA0 File Offset: 0x000E6CA0
		public ushort AttachListOffset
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
				return this.m_bufTable.GetUshort(6U);
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06001057 RID: 4183 RVA: 0x000E7CE8 File Offset: 0x000E6CE8
		public ushort GlyphClassDefOffset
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
				return this.m_bufTable.GetUshort(4U);
			}
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06001058 RID: 4184 RVA: 0x000E7D30 File Offset: 0x000E6D30
		public ushort LigCaretListOffset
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
				return this.m_bufTable.GetUshort(8U);
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06001059 RID: 4185 RVA: 0x000E7D78 File Offset: 0x000E6D78
		public ushort MarkAttachClassDefOffset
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
				return this.m_bufTable.GetUshort(10U);
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x0600105A RID: 4186 RVA: 0x000E7DC0 File Offset: 0x000E6DC0
		public OTFixed Version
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
				return this.m_bufTable.GetFixed(0U);
			}
		}

		// Token: 0x02000268 RID: 616
		public class AttachListTable
		{
			// Token: 0x0600105B RID: 4187 RVA: 0x000E7E08 File Offset: 0x000E6E08
			public AttachListTable(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetAttachListTable = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x0600105C RID: 4188 RVA: 0x000E7E2C File Offset: 0x000E6E2C
			public uint CalcLength()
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
				return (uint)(4 + this.GlyphCount * 2);
			}

			// Token: 0x0600105D RID: 4189 RVA: 0x000E7E74 File Offset: 0x000E6E74
			public ushort GetAttachPointOffset(uint i)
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
				return this.m_bufTable.GetUshort((uint)(this.m_offsetAttachListTable + 4) + i * 2U);
			}

			// Token: 0x0600105E RID: 4190 RVA: 0x000E7EC8 File Offset: 0x000E6EC8
			public Table_GDEF.AttachPointTable GetAttachPointTable(uint i)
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
				return new Table_GDEF.AttachPointTable(this.GetAttachPointOffset(i), this.m_bufTable);
			}

			// Token: 0x0600105F RID: 4191 RVA: 0x000E7F18 File Offset: 0x000E6F18
			public CoverageTable GetCoverageTable()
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
				return new CoverageTable((uint)(this.m_offsetAttachListTable + this.CoverageOffset), this.m_bufTable);
			}

			// Token: 0x1700054E RID: 1358
			// (get) Token: 0x06001060 RID: 4192 RVA: 0x000E7F6C File Offset: 0x000E6F6C
			public ushort CoverageOffset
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
					return this.m_bufTable.GetUshort((uint)this.m_offsetAttachListTable);
				}
			}

			// Token: 0x1700054F RID: 1359
			// (get) Token: 0x06001061 RID: 4193 RVA: 0x000E7FB8 File Offset: 0x000E6FB8
			public ushort GlyphCount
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetAttachListTable + 2));
				}
			}

			// Token: 0x040010AC RID: 4268
			protected MBOBuffer m_bufTable;

			// Token: 0x040010AD RID: 4269
			protected ushort m_offsetAttachListTable;

			// Token: 0x02000269 RID: 617
			public enum FieldOffsets
			{
				// Token: 0x040010AF RID: 4271
				AttachPointOffsets = 4,
				// Token: 0x040010B0 RID: 4272
				CoverageOffset = 0,
				// Token: 0x040010B1 RID: 4273
				GlyphCount = 2
			}
		}

		// Token: 0x0200026A RID: 618
		public class AttachPointTable
		{
			// Token: 0x06001062 RID: 4194 RVA: 0x000E8008 File Offset: 0x000E7008
			public AttachPointTable(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetAttachPointTable = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06001063 RID: 4195 RVA: 0x000E802C File Offset: 0x000E702C
			public ushort GetPointIndex(uint i)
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
				return this.m_bufTable.GetUshort((uint)(this.m_offsetAttachPointTable + 2) + i * 2U);
			}

			// Token: 0x17000550 RID: 1360
			// (get) Token: 0x06001064 RID: 4196 RVA: 0x000E8080 File Offset: 0x000E7080
			public ushort PointCount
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
					return this.m_bufTable.GetUshort((uint)this.m_offsetAttachPointTable);
				}
			}

			// Token: 0x040010B2 RID: 4274
			protected MBOBuffer m_bufTable;

			// Token: 0x040010B3 RID: 4275
			protected ushort m_offsetAttachPointTable;

			// Token: 0x0200026B RID: 619
			public enum FieldOffsets
			{
				// Token: 0x040010B5 RID: 4277
				PointCount,
				// Token: 0x040010B6 RID: 4278
				PointIndexArray = 2
			}
		}

		// Token: 0x0200026C RID: 620
		public class CaretValueTable
		{
			// Token: 0x06001065 RID: 4197 RVA: 0x000E80CC File Offset: 0x000E70CC
			public CaretValueTable(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetCaretValueTable = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06001066 RID: 4198 RVA: 0x000E80F0 File Offset: 0x000E70F0
			public DeviceTable F3GetDeviceTable()
			{
				while (this.CaretValueFormat != 3)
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
						if (false)
						{
						}
						throw new InvalidOperationException();
					}
				}
				return new DeviceTable((uint)(this.m_offsetCaretValueTable + this.F3DeviceTableOffset), this.m_bufTable);
			}

			// Token: 0x17000551 RID: 1361
			// (get) Token: 0x06001067 RID: 4199 RVA: 0x000E8158 File Offset: 0x000E7158
			public ushort CaretValueFormat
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
					return this.m_bufTable.GetUshort((uint)this.m_offsetCaretValueTable);
				}
			}

			// Token: 0x17000552 RID: 1362
			// (get) Token: 0x06001068 RID: 4200 RVA: 0x000E81A4 File Offset: 0x000E71A4
			public ushort F1Coordinate
			{
				get
				{
					while (this.CaretValueFormat != 1)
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
							if (true)
							{
							}
							throw new InvalidOperationException();
						}
					}
					return this.m_bufTable.GetUshort((uint)(this.m_offsetCaretValueTable + 2));
				}
			}

			// Token: 0x17000553 RID: 1363
			// (get) Token: 0x06001069 RID: 4201 RVA: 0x000E8204 File Offset: 0x000E7204
			public ushort F2CaretValuePoint
			{
				get
				{
					while (this.CaretValueFormat != 2)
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
							if (true)
							{
							}
							throw new InvalidOperationException();
						}
					}
					return this.m_bufTable.GetUshort((uint)(this.m_offsetCaretValueTable + 2));
				}
			}

			// Token: 0x17000554 RID: 1364
			// (get) Token: 0x0600106A RID: 4202 RVA: 0x000E8264 File Offset: 0x000E7264
			public ushort F3Coordinate
			{
				get
				{
					while (this.CaretValueFormat != 3)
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
							throw new InvalidOperationException();
						}
					}
					return this.m_bufTable.GetUshort((uint)(this.m_offsetCaretValueTable + 2));
				}
			}

			// Token: 0x17000555 RID: 1365
			// (get) Token: 0x0600106B RID: 4203 RVA: 0x000E82C4 File Offset: 0x000E72C4
			public ushort F3DeviceTableOffset
			{
				get
				{
					while (this.CaretValueFormat != 3)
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
							if (false)
							{
							}
							throw new InvalidOperationException();
						}
					}
					return this.m_bufTable.GetUshort((uint)(this.m_offsetCaretValueTable + 3));
				}
			}

			// Token: 0x040010B7 RID: 4279
			protected MBOBuffer m_bufTable;

			// Token: 0x040010B8 RID: 4280
			protected ushort m_offsetCaretValueTable;

			// Token: 0x0200026D RID: 621
			public enum FieldOffsets
			{
				// Token: 0x040010BA RID: 4282
				CaretValueFormat
			}

			// Token: 0x0200026E RID: 622
			public enum FieldOffsets1
			{
				// Token: 0x040010BC RID: 4284
				Coordinate = 2
			}

			// Token: 0x0200026F RID: 623
			public enum FieldOffsets2
			{
				// Token: 0x040010BE RID: 4286
				CaretValuePoint = 2
			}

			// Token: 0x02000270 RID: 624
			public enum FieldOffsets3
			{
				// Token: 0x040010C0 RID: 4288
				Coordinate = 2,
				// Token: 0x040010C1 RID: 4289
				DeviceTableOffset
			}
		}

		// Token: 0x02000271 RID: 625
		public enum FieldOffsets
		{
			// Token: 0x040010C3 RID: 4291
			AttachListOffset = 6,
			// Token: 0x040010C4 RID: 4292
			GlyphClassDefOffset = 4,
			// Token: 0x040010C5 RID: 4293
			LigCaretListOffset = 8,
			// Token: 0x040010C6 RID: 4294
			MarkAttachClassDefOffset = 10,
			// Token: 0x040010C7 RID: 4295
			Version = 0
		}

		// Token: 0x02000272 RID: 626
		public class GDEF_cache : OpenTypeTable.DataCache
		{
			// Token: 0x0600106C RID: 4204 RVA: 0x000E8324 File Offset: 0x000E7324
			public override OpenTypeTable GenerateTable()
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
				return null;
			}
		}

		// Token: 0x02000273 RID: 627
		public class LigCaretListTable
		{
			// Token: 0x0600106E RID: 4206 RVA: 0x000E8374 File Offset: 0x000E7374
			public LigCaretListTable(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetLigCaretListTable = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x0600106F RID: 4207 RVA: 0x000E8398 File Offset: 0x000E7398
			public uint CalcLength()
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
				return (uint)(4 + this.LigGlyphCount * 2);
			}

			// Token: 0x06001070 RID: 4208 RVA: 0x000E83E0 File Offset: 0x000E73E0
			public CoverageTable GetCoverageTable()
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
				return new CoverageTable((uint)(this.m_offsetLigCaretListTable + this.CoverageOffset), this.m_bufTable);
			}

			// Token: 0x06001071 RID: 4209 RVA: 0x000E8434 File Offset: 0x000E7434
			public ushort GetLigGlyphOffset(uint i)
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
				return this.m_bufTable.GetUshort((uint)(this.m_offsetLigCaretListTable + 4) + i * 2U);
			}

			// Token: 0x06001072 RID: 4210 RVA: 0x000E8488 File Offset: 0x000E7488
			public Table_GDEF.LigGlyphTable GetLigGlyphTable(uint i)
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
				ushort ligGlyphOffset = this.GetLigGlyphOffset(i);
				return new Table_GDEF.LigGlyphTable(this.m_offsetLigCaretListTable + ligGlyphOffset, this.m_bufTable);
			}

			// Token: 0x17000556 RID: 1366
			// (get) Token: 0x06001073 RID: 4211 RVA: 0x000E84E0 File Offset: 0x000E74E0
			public ushort CoverageOffset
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
					return this.m_bufTable.GetUshort((uint)this.m_offsetLigCaretListTable);
				}
			}

			// Token: 0x17000557 RID: 1367
			// (get) Token: 0x06001074 RID: 4212 RVA: 0x000E852C File Offset: 0x000E752C
			public ushort LigGlyphCount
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetLigCaretListTable + 2));
				}
			}

			// Token: 0x040010C8 RID: 4296
			protected MBOBuffer m_bufTable;

			// Token: 0x040010C9 RID: 4297
			protected ushort m_offsetLigCaretListTable;

			// Token: 0x02000274 RID: 628
			public enum FieldOffsets
			{
				// Token: 0x040010CB RID: 4299
				CoverageOffset,
				// Token: 0x040010CC RID: 4300
				LigGlyphCount = 2,
				// Token: 0x040010CD RID: 4301
				LigGlyphOffsets = 4
			}
		}

		// Token: 0x02000275 RID: 629
		public class LigGlyphTable
		{
			// Token: 0x06001075 RID: 4213 RVA: 0x000E857C File Offset: 0x000E757C
			public LigGlyphTable(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetLigGlyphTable = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06001076 RID: 4214 RVA: 0x000E85A0 File Offset: 0x000E75A0
			public uint CalcLength()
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
				return (uint)(2 + this.CaretCount * 2);
			}

			// Token: 0x06001077 RID: 4215 RVA: 0x000E85E8 File Offset: 0x000E75E8
			public ushort GetCaretValueOffset(uint i)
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
				return this.m_bufTable.GetUshort((uint)(this.m_offsetLigGlyphTable + 2) + i * 2U);
			}

			// Token: 0x06001078 RID: 4216 RVA: 0x000E863C File Offset: 0x000E763C
			public Table_GDEF.CaretValueTable GetCaretValueTable(uint i)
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
				return new Table_GDEF.CaretValueTable(this.m_offsetLigGlyphTable + this.GetCaretValueOffset(i), this.m_bufTable);
			}

			// Token: 0x17000558 RID: 1368
			// (get) Token: 0x06001079 RID: 4217 RVA: 0x000E8694 File Offset: 0x000E7694
			public ushort CaretCount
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
					return this.m_bufTable.GetUshort((uint)this.m_offsetLigGlyphTable);
				}
			}

			// Token: 0x040010CE RID: 4302
			protected MBOBuffer m_bufTable;

			// Token: 0x040010CF RID: 4303
			protected ushort m_offsetLigGlyphTable;

			// Token: 0x02000276 RID: 630
			public enum FieldOffsets
			{
				// Token: 0x040010D1 RID: 4305
				CaretCount,
				// Token: 0x040010D2 RID: 4306
				CaretValueOffsets = 2
			}
		}
	}
}
