using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Font.OpenTypeLookup;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x0200028F RID: 655
	public class Table_JSTF : OpenTypeTable
	{
		// Token: 0x06001135 RID: 4405 RVA: 0x000EE190 File Offset: 0x000ED190
		public Table_JSTF(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x000EE1A8 File Offset: 0x000ED1A8
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.m_cache = new Table_JSTF.JSTF_cache();
					num = 1;
					continue;
				case 1:
					goto IL_006F;
				}
				IL_0026:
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
					num = 0;
					continue;
				}
				goto IL_0026;
			}
			IL_006F:
			return this.m_cache;
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x000EE22C File Offset: 0x000ED22C
		public Table_JSTF.JstfScriptRecord GetJstfScriptRecord(uint i)
		{
			Table_JSTF.JstfScriptRecord jstfScriptRecord;
			for (;;)
			{
				jstfScriptRecord = null;
				if (true)
				{
				}
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return jstfScriptRecord;
					case 1:
						goto IL_0053;
					case 2:
						if (i >= (uint)this.JstfScriptCount)
						{
							return jstfScriptRecord;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0053;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					}
					break;
					IL_0053:
					uint num2 = 6U + i * 6U;
					jstfScriptRecord = new Table_JSTF.JstfScriptRecord((ushort)num2, this.m_bufTable);
					num = 0;
				}
			}
			return jstfScriptRecord;
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06001138 RID: 4408 RVA: 0x000EE2B8 File Offset: 0x000ED2B8
		public ushort JstfScriptCount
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
				return this.m_bufTable.GetUshort(4U);
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06001139 RID: 4409 RVA: 0x000EE300 File Offset: 0x000ED300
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

		// Token: 0x02000290 RID: 656
		public class ExtenderGlyph
		{
			// Token: 0x0600113A RID: 4410 RVA: 0x000EE348 File Offset: 0x000ED348
			public ExtenderGlyph(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetExtenderGlyph = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x0600113B RID: 4411 RVA: 0x000EE36C File Offset: 0x000ED36C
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
				return (uint)(2 + this.GlyphCount * 2);
			}

			// Token: 0x0600113C RID: 4412 RVA: 0x000EE3B4 File Offset: 0x000ED3B4
			public ushort GetExtenderGlyph(uint i)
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
					if (i >= (uint)this.GlyphCount)
					{
						throw new ArgumentOutOfRangeException();
					}
					break;
				}
				return this.m_bufTable.GetUshort((uint)(this.m_offsetExtenderGlyph + 2) + i * 2U);
			}

			// Token: 0x17000598 RID: 1432
			// (get) Token: 0x0600113D RID: 4413 RVA: 0x000EE418 File Offset: 0x000ED418
			public ushort GlyphCount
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
					return this.m_bufTable.GetUshort((uint)this.m_offsetExtenderGlyph);
				}
			}

			// Token: 0x04001148 RID: 4424
			protected MBOBuffer m_bufTable;

			// Token: 0x04001149 RID: 4425
			protected ushort m_offsetExtenderGlyph;

			// Token: 0x02000291 RID: 657
			public enum FieldOffsets
			{
				// Token: 0x0400114B RID: 4427
				ExtenderGlyphs = 2,
				// Token: 0x0400114C RID: 4428
				GlyphCount = 0
			}
		}

		// Token: 0x02000292 RID: 658
		public enum FieldOffsets
		{
			// Token: 0x0400114E RID: 4430
			JstfScriptCount = 4,
			// Token: 0x0400114F RID: 4431
			JstfScriptRecords = 6,
			// Token: 0x04001150 RID: 4432
			Version = 0
		}

		// Token: 0x02000293 RID: 659
		public class JSTF_cache : OpenTypeTable.DataCache
		{
			// Token: 0x0600113E RID: 4414 RVA: 0x000EE464 File Offset: 0x000ED464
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

		// Token: 0x02000294 RID: 660
		public class JstfGPOSModList
		{
			// Token: 0x06001140 RID: 4416 RVA: 0x000EE4B4 File Offset: 0x000ED4B4
			public JstfGPOSModList(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetJstfGPOSModList = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06001141 RID: 4417 RVA: 0x000EE4D8 File Offset: 0x000ED4D8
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
				return (uint)(2 + this.LookupCount * 2);
			}

			// Token: 0x06001142 RID: 4418 RVA: 0x000EE520 File Offset: 0x000ED520
			public ushort GetGPOSLookupIndex(uint i)
			{
				if (i >= (uint)this.LookupCount)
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
						break;
					}
					throw new ArgumentOutOfRangeException();
				}
				return this.m_bufTable.GetUshort((uint)(this.m_offsetJstfGPOSModList + 2) + i * 2U);
			}

			// Token: 0x17000599 RID: 1433
			// (get) Token: 0x06001143 RID: 4419 RVA: 0x000EE584 File Offset: 0x000ED584
			public ushort LookupCount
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
					return this.m_bufTable.GetUshort((uint)this.m_offsetJstfGPOSModList);
				}
			}

			// Token: 0x04001151 RID: 4433
			protected MBOBuffer m_bufTable;

			// Token: 0x04001152 RID: 4434
			protected ushort m_offsetJstfGPOSModList;

			// Token: 0x02000295 RID: 661
			public enum FieldOffsets
			{
				// Token: 0x04001154 RID: 4436
				GPOSLookupIndex = 2,
				// Token: 0x04001155 RID: 4437
				LookupCount = 0
			}
		}

		// Token: 0x02000296 RID: 662
		public class JstfGSUBModList
		{
			// Token: 0x06001144 RID: 4420 RVA: 0x000EE5D0 File Offset: 0x000ED5D0
			public JstfGSUBModList(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetJstfGSUBModList = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06001145 RID: 4421 RVA: 0x000EE5F4 File Offset: 0x000ED5F4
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
				return (uint)(2 + this.LookupCount * 2);
			}

			// Token: 0x06001146 RID: 4422 RVA: 0x000EE63C File Offset: 0x000ED63C
			public ushort GetGSUBLookupIndex(uint i)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003F;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				if (i >= (uint)this.LookupCount)
				{
					throw new ArgumentOutOfRangeException();
				}
				IL_003F:
				return this.m_bufTable.GetUshort((uint)(this.m_offsetJstfGSUBModList + 2) + i * 2U);
			}

			// Token: 0x1700059A RID: 1434
			// (get) Token: 0x06001147 RID: 4423 RVA: 0x000EE6A0 File Offset: 0x000ED6A0
			public ushort LookupCount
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
					return this.m_bufTable.GetUshort((uint)this.m_offsetJstfGSUBModList);
				}
			}

			// Token: 0x04001156 RID: 4438
			protected MBOBuffer m_bufTable;

			// Token: 0x04001157 RID: 4439
			protected ushort m_offsetJstfGSUBModList;

			// Token: 0x02000297 RID: 663
			public enum FieldOffsets
			{
				// Token: 0x04001159 RID: 4441
				GSUBLookupIndex = 2,
				// Token: 0x0400115A RID: 4442
				LookupCount = 0
			}
		}

		// Token: 0x02000298 RID: 664
		public class JstfLangSys
		{
			// Token: 0x06001148 RID: 4424 RVA: 0x000EE6EC File Offset: 0x000ED6EC
			public JstfLangSys(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetJstfLangSys = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06001149 RID: 4425 RVA: 0x000EE710 File Offset: 0x000ED710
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
				return (uint)(2 + this.JstfPriorityCount * 2);
			}

			// Token: 0x0600114A RID: 4426 RVA: 0x000EE758 File Offset: 0x000ED758
			public ushort GetJstfPriorityOffset(uint i)
			{
				if (i >= (uint)this.JstfPriorityCount)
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
					throw new ArgumentOutOfRangeException();
				}
				return this.m_bufTable.GetUshort((uint)(this.m_offsetJstfLangSys + 2) + i * 2U);
			}

			// Token: 0x0600114B RID: 4427 RVA: 0x000EE7BC File Offset: 0x000ED7BC
			public Table_JSTF.JstfPriority GetJstfPriorityTable(uint i)
			{
				Table_JSTF.JstfPriority jstfPriority;
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0044:
					if (i >= (uint)this.JstfPriorityCount)
					{
						return jstfPriority;
					}
					num = 2;
					break;
				default:
					if (false)
					{
					}
					goto IL_003A;
				}
				for (;;)
				{
					IL_001E:
					switch (num)
					{
					case 0:
						goto IL_0044;
					case 1:
						goto IL_0084;
					case 2:
					{
						uint num2 = (uint)(this.m_offsetJstfLangSys + this.GetJstfPriorityOffset(i));
						jstfPriority = new Table_JSTF.JstfPriority((ushort)num2, this.m_bufTable);
						if (true)
						{
						}
						num = 1;
						continue;
					}
					}
					goto IL_003A;
				}
				IL_0084:
				return jstfPriority;
				IL_003A:
				jstfPriority = null;
				num = 0;
				goto IL_001E;
			}

			// Token: 0x1700059B RID: 1435
			// (get) Token: 0x0600114C RID: 4428 RVA: 0x000EE850 File Offset: 0x000ED850
			public ushort JstfPriorityCount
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
					return this.m_bufTable.GetUshort((uint)this.m_offsetJstfLangSys);
				}
			}

			// Token: 0x0400115B RID: 4443
			protected MBOBuffer m_bufTable;

			// Token: 0x0400115C RID: 4444
			protected ushort m_offsetJstfLangSys;

			// Token: 0x02000299 RID: 665
			public enum FieldOffsets
			{
				// Token: 0x0400115E RID: 4446
				JstfPriorityCount,
				// Token: 0x0400115F RID: 4447
				JstfPriorityOffsets = 2
			}
		}

		// Token: 0x0200029A RID: 666
		public class JstfMax
		{
			// Token: 0x0600114D RID: 4429 RVA: 0x000EE89C File Offset: 0x000ED89C
			public JstfMax(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetJstfMax = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x0600114E RID: 4430 RVA: 0x000EE8C0 File Offset: 0x000ED8C0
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
				return (uint)(2 + this.LookupCount * 2);
			}

			// Token: 0x0600114F RID: 4431 RVA: 0x000EE908 File Offset: 0x000ED908
			public ushort GetLookupOffset(uint i)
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
					if (i >= (uint)this.LookupCount)
					{
						throw new ArgumentOutOfRangeException();
					}
					break;
				}
				return this.m_bufTable.GetUshort((uint)(this.m_offsetJstfMax + 2) + i * 2U);
			}

			// Token: 0x06001150 RID: 4432 RVA: 0x000EE96C File Offset: 0x000ED96C
			public LookupTable GetLookupTable(uint i)
			{
				int num = 0;
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return new LookupTable(this.m_offsetJstfMax + this.GetLookupOffset(i), this.m_bufTable, PdfNamedAction.b("㥽큿춁힃", num));
			}

			// Token: 0x1700059C RID: 1436
			// (get) Token: 0x06001151 RID: 4433 RVA: 0x000EE9E0 File Offset: 0x000ED9E0
			public ushort LookupCount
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
					return this.m_bufTable.GetUshort((uint)this.m_offsetJstfMax);
				}
			}

			// Token: 0x04001160 RID: 4448
			protected MBOBuffer m_bufTable;

			// Token: 0x04001161 RID: 4449
			protected ushort m_offsetJstfMax;

			// Token: 0x0200029B RID: 667
			public enum FieldOffsets
			{
				// Token: 0x04001163 RID: 4451
				LookupCount,
				// Token: 0x04001164 RID: 4452
				LookupOffsets = 2
			}
		}

		// Token: 0x0200029C RID: 668
		public class JstfPriority
		{
			// Token: 0x06001152 RID: 4434 RVA: 0x000EEA2C File Offset: 0x000EDA2C
			public JstfPriority(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetJstfPriority = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06001153 RID: 4435 RVA: 0x000EEA50 File Offset: 0x000EDA50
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
				return 20U;
			}

			// Token: 0x06001154 RID: 4436 RVA: 0x000EEA90 File Offset: 0x000EDA90
			public Table_JSTF.JstfGPOSModList GetExtensionDisableGPOSTable()
			{
				Table_JSTF.JstfGPOSModList jstfGPOSModList;
				for (;;)
				{
					jstfGPOSModList = null;
					if (true)
					{
					}
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return jstfGPOSModList;
						case 1:
							goto IL_0026;
						case 2:
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0026;
							}
							if (false)
							{
							}
							uint num2 = (uint)(this.m_offsetJstfPriority + this.ExtensionDisableGPOSOffset);
							jstfGPOSModList = new Table_JSTF.JstfGPOSModList((ushort)num2, this.m_bufTable);
							num = 0;
							continue;
						}
						}
						break;
						IL_0026:
						if (this.ExtensionDisableGPOSOffset == 0)
						{
							return jstfGPOSModList;
						}
						num = 2;
					}
				}
				return jstfGPOSModList;
			}

			// Token: 0x06001155 RID: 4437 RVA: 0x000EEB24 File Offset: 0x000EDB24
			public Table_JSTF.JstfGSUBModList GetExtensionDisableGSUBTable()
			{
				Table_JSTF.JstfGSUBModList jstfGSUBModList;
				for (;;)
				{
					jstfGSUBModList = null;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return jstfGSUBModList;
						case 1:
							goto IL_001E;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_001E;
							default:
							{
								if (false)
								{
								}
								uint num2 = (uint)(this.m_offsetJstfPriority + this.ExtensionDisableGSUBOffset);
								jstfGSUBModList = new Table_JSTF.JstfGSUBModList((ushort)num2, this.m_bufTable);
								if (true)
								{
								}
								num = 0;
								continue;
							}
							}
							break;
						}
						break;
						IL_001E:
						if (this.ExtensionDisableGSUBOffset == 0)
						{
							return jstfGSUBModList;
						}
						num = 2;
					}
				}
				return jstfGSUBModList;
			}

			// Token: 0x06001156 RID: 4438 RVA: 0x000EEBB8 File Offset: 0x000EDBB8
			public Table_JSTF.JstfGPOSModList GetExtensionEnableGPOSTable()
			{
				Table_JSTF.JstfGPOSModList jstfGPOSModList;
				for (;;)
				{
					jstfGPOSModList = null;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_001E;
						case 1:
							return jstfGPOSModList;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_001E;
							default:
							{
								if (false)
								{
								}
								uint num2 = (uint)(this.m_offsetJstfPriority + this.ExtensionEnableGPOSOffset);
								jstfGPOSModList = new Table_JSTF.JstfGPOSModList((ushort)num2, this.m_bufTable);
								if (true)
								{
								}
								num = 1;
								continue;
							}
							}
							break;
						}
						break;
						IL_001E:
						if (this.ExtensionEnableGPOSOffset == 0)
						{
							return jstfGPOSModList;
						}
						num = 2;
					}
				}
				return jstfGPOSModList;
			}

			// Token: 0x06001157 RID: 4439 RVA: 0x000EEC4C File Offset: 0x000EDC4C
			public Table_JSTF.JstfGSUBModList GetExtensionEnableGSUBTable()
			{
				Table_JSTF.JstfGSUBModList jstfGSUBModList;
				for (;;)
				{
					jstfGSUBModList = null;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_001E;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_001E;
							default:
							{
								if (false)
								{
								}
								if (true)
								{
								}
								uint num2 = (uint)(this.m_offsetJstfPriority + this.ExtensionEnableGSUBOffset);
								jstfGSUBModList = new Table_JSTF.JstfGSUBModList((ushort)num2, this.m_bufTable);
								num = 2;
								continue;
							}
							}
							break;
						case 2:
							return jstfGSUBModList;
						}
						break;
						IL_001E:
						if (this.ExtensionEnableGSUBOffset == 0)
						{
							return jstfGSUBModList;
						}
						num = 1;
					}
				}
				return jstfGSUBModList;
			}

			// Token: 0x06001158 RID: 4440 RVA: 0x000EECE0 File Offset: 0x000EDCE0
			public Table_JSTF.JstfMax GetExtensionJstfMaxTable()
			{
				Table_JSTF.JstfMax jstfMax;
				for (;;)
				{
					jstfMax = null;
					if (true)
					{
					}
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return jstfMax;
						case 1:
							goto IL_0026;
						case 2:
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0026;
							}
							if (false)
							{
							}
							uint num2 = (uint)(this.m_offsetJstfPriority + this.ExtensionJstfMaxOffset);
							jstfMax = new Table_JSTF.JstfMax((ushort)num2, this.m_bufTable);
							num = 0;
							continue;
						}
						}
						break;
						IL_0026:
						if (this.ExtensionJstfMaxOffset == 0)
						{
							return jstfMax;
						}
						num = 2;
					}
				}
				return jstfMax;
			}

			// Token: 0x06001159 RID: 4441 RVA: 0x000EED74 File Offset: 0x000EDD74
			public Table_JSTF.JstfGPOSModList GetShrinkageDisableGPOSTable()
			{
				Table_JSTF.JstfGPOSModList jstfGPOSModList;
				for (;;)
				{
					jstfGPOSModList = null;
					if (true)
					{
					}
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return jstfGPOSModList;
						case 1:
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0026;
							}
							if (false)
							{
							}
							uint num2 = (uint)(this.m_offsetJstfPriority + this.ShrinkageDisableGPOSOffset);
							jstfGPOSModList = new Table_JSTF.JstfGPOSModList((ushort)num2, this.m_bufTable);
							num = 0;
							continue;
						}
						case 2:
							goto IL_0026;
						}
						break;
						IL_0026:
						if (this.ShrinkageDisableGPOSOffset == 0)
						{
							return jstfGPOSModList;
						}
						num = 1;
					}
				}
				return jstfGPOSModList;
			}

			// Token: 0x0600115A RID: 4442 RVA: 0x000EEE08 File Offset: 0x000EDE08
			public Table_JSTF.JstfGSUBModList GetShrinkageDisableGSUBTable()
			{
				Table_JSTF.JstfGSUBModList jstfGSUBModList;
				for (;;)
				{
					jstfGSUBModList = null;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_001E;
							default:
							{
								if (true)
								{
								}
								if (false)
								{
								}
								uint num2 = (uint)(this.m_offsetJstfPriority + this.ShrinkageDisableGSUBOffset);
								jstfGSUBModList = new Table_JSTF.JstfGSUBModList((ushort)num2, this.m_bufTable);
								num = 1;
								continue;
							}
							}
							break;
						case 1:
							return jstfGSUBModList;
						case 2:
							goto IL_001E;
						}
						break;
						IL_001E:
						if (this.ShrinkageDisableGSUBOffset == 0)
						{
							return jstfGSUBModList;
						}
						num = 0;
					}
				}
				return jstfGSUBModList;
			}

			// Token: 0x0600115B RID: 4443 RVA: 0x000EEE9C File Offset: 0x000EDE9C
			public Table_JSTF.JstfGPOSModList GetShrinkageEnableGPOSTable()
			{
				Table_JSTF.JstfGPOSModList jstfGPOSModList;
				for (;;)
				{
					if (true)
					{
					}
					jstfGPOSModList = null;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0026;
							}
							if (false)
							{
							}
							uint num2 = (uint)(this.m_offsetJstfPriority + this.ShrinkageEnableGPOSOffset);
							jstfGPOSModList = new Table_JSTF.JstfGPOSModList((ushort)num2, this.m_bufTable);
							num = 2;
							continue;
						}
						case 1:
							goto IL_0026;
						case 2:
							return jstfGPOSModList;
						}
						break;
						IL_0026:
						if (this.ShrinkageEnableGPOSOffset == 0)
						{
							return jstfGPOSModList;
						}
						num = 0;
					}
				}
				return jstfGPOSModList;
			}

			// Token: 0x0600115C RID: 4444 RVA: 0x000EEF30 File Offset: 0x000EDF30
			public Table_JSTF.JstfGSUBModList GetShrinkageEnableGSUBTable()
			{
				Table_JSTF.JstfGSUBModList jstfGSUBModList;
				for (;;)
				{
					jstfGSUBModList = null;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_001E;
						case 1:
							return jstfGSUBModList;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_001E;
							default:
							{
								if (false)
								{
								}
								uint num2 = (uint)(this.m_offsetJstfPriority + this.ShrinkageEnableGSUBOffset);
								jstfGSUBModList = new Table_JSTF.JstfGSUBModList((ushort)num2, this.m_bufTable);
								if (true)
								{
								}
								num = 1;
								continue;
							}
							}
							break;
						}
						break;
						IL_001E:
						if (this.ShrinkageEnableGSUBOffset == 0)
						{
							return jstfGSUBModList;
						}
						num = 2;
					}
				}
				return jstfGSUBModList;
			}

			// Token: 0x0600115D RID: 4445 RVA: 0x000EEFC4 File Offset: 0x000EDFC4
			public Table_JSTF.JstfMax GetShrinkageJstfMaxTable()
			{
				Table_JSTF.JstfMax jstfMax;
				for (;;)
				{
					jstfMax = null;
					int num = 2;
					for (;;)
					{
						if (true)
						{
						}
						switch (num)
						{
						case 0:
							return jstfMax;
						case 1:
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0026;
							}
							if (false)
							{
							}
							uint num2 = (uint)(this.m_offsetJstfPriority + this.ShrinkageJstfMaxOffset);
							jstfMax = new Table_JSTF.JstfMax((ushort)num2, this.m_bufTable);
							num = 0;
							continue;
						}
						case 2:
							goto IL_0026;
						}
						break;
						IL_0026:
						if (this.ShrinkageJstfMaxOffset == 0)
						{
							return jstfMax;
						}
						num = 1;
					}
				}
				return jstfMax;
			}

			// Token: 0x1700059D RID: 1437
			// (get) Token: 0x0600115E RID: 4446 RVA: 0x000EF058 File Offset: 0x000EE058
			public ushort ExtensionDisableGPOSOffset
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetJstfPriority + 16));
				}
			}

			// Token: 0x1700059E RID: 1438
			// (get) Token: 0x0600115F RID: 4447 RVA: 0x000EF0A8 File Offset: 0x000EE0A8
			public ushort ExtensionDisableGSUBOffset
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetJstfPriority + 12));
				}
			}

			// Token: 0x1700059F RID: 1439
			// (get) Token: 0x06001160 RID: 4448 RVA: 0x000EF0F8 File Offset: 0x000EE0F8
			public ushort ExtensionEnableGPOSOffset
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetJstfPriority + 14));
				}
			}

			// Token: 0x170005A0 RID: 1440
			// (get) Token: 0x06001161 RID: 4449 RVA: 0x000EF148 File Offset: 0x000EE148
			public ushort ExtensionEnableGSUBOffset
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetJstfPriority + 10));
				}
			}

			// Token: 0x170005A1 RID: 1441
			// (get) Token: 0x06001162 RID: 4450 RVA: 0x000EF198 File Offset: 0x000EE198
			public ushort ExtensionJstfMaxOffset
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetJstfPriority + 18));
				}
			}

			// Token: 0x170005A2 RID: 1442
			// (get) Token: 0x06001163 RID: 4451 RVA: 0x000EF1E8 File Offset: 0x000EE1E8
			public ushort ShrinkageDisableGPOSOffset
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetJstfPriority + 6));
				}
			}

			// Token: 0x170005A3 RID: 1443
			// (get) Token: 0x06001164 RID: 4452 RVA: 0x000EF238 File Offset: 0x000EE238
			public ushort ShrinkageDisableGSUBOffset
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetJstfPriority + 2));
				}
			}

			// Token: 0x170005A4 RID: 1444
			// (get) Token: 0x06001165 RID: 4453 RVA: 0x000EF288 File Offset: 0x000EE288
			public ushort ShrinkageEnableGPOSOffset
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetJstfPriority + 4));
				}
			}

			// Token: 0x170005A5 RID: 1445
			// (get) Token: 0x06001166 RID: 4454 RVA: 0x000EF2D8 File Offset: 0x000EE2D8
			public ushort ShrinkageEnableGSUBOffset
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
					return this.m_bufTable.GetUshort((uint)this.m_offsetJstfPriority);
				}
			}

			// Token: 0x170005A6 RID: 1446
			// (get) Token: 0x06001167 RID: 4455 RVA: 0x000EF324 File Offset: 0x000EE324
			public ushort ShrinkageJstfMaxOffset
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetJstfPriority + 8));
				}
			}

			// Token: 0x04001165 RID: 4453
			protected MBOBuffer m_bufTable;

			// Token: 0x04001166 RID: 4454
			protected ushort m_offsetJstfPriority;

			// Token: 0x0200029D RID: 669
			public enum FieldOffsets
			{
				// Token: 0x04001168 RID: 4456
				ExtensionDisableGPOSOffset = 16,
				// Token: 0x04001169 RID: 4457
				ExtensionDisableGSUBOffset = 12,
				// Token: 0x0400116A RID: 4458
				ExtensionEnableGPOSOffset = 14,
				// Token: 0x0400116B RID: 4459
				ExtensionEnableGSUBOffset = 10,
				// Token: 0x0400116C RID: 4460
				ExtensionJstfMaxOffset = 18,
				// Token: 0x0400116D RID: 4461
				ShrinkageDisableGPOSOffset = 6,
				// Token: 0x0400116E RID: 4462
				ShrinkageDisableGSUBOffset = 2,
				// Token: 0x0400116F RID: 4463
				ShrinkageEnableGPOSOffset = 4,
				// Token: 0x04001170 RID: 4464
				ShrinkageEnableGSUBOffset = 0,
				// Token: 0x04001171 RID: 4465
				ShrinkageJstfMaxOffset = 8
			}
		}

		// Token: 0x0200029E RID: 670
		public class JstfScript
		{
			// Token: 0x06001168 RID: 4456 RVA: 0x000EF374 File Offset: 0x000EE374
			public JstfScript(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetJstfScript = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06001169 RID: 4457 RVA: 0x000EF398 File Offset: 0x000EE398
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
				return (uint)(6 + this.JstfLangSysCount * 6);
			}

			// Token: 0x0600116A RID: 4458 RVA: 0x000EF3E0 File Offset: 0x000EE3E0
			public Table_JSTF.JstfLangSys GetDefJstfLangSysTable()
			{
				Table_JSTF.JstfLangSys jstfLangSys;
				for (;;)
				{
					IL_0014:
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_004A:
						num = 2;
						break;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						jstfLangSys = null;
						num = 0;
						break;
					}
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0042;
						case 1:
							return jstfLangSys;
						case 2:
						{
							uint num2 = (uint)(this.m_offsetJstfScript + this.DefJstfLangSysOffset);
							jstfLangSys = new Table_JSTF.JstfLangSys((ushort)num2, this.m_bufTable);
							num = 1;
							continue;
						}
						}
						goto IL_0014;
					}
					IL_0042:
					if (this.DefJstfLangSysOffset != 0)
					{
						goto IL_004A;
					}
					break;
				}
				return jstfLangSys;
			}

			// Token: 0x0600116B RID: 4459 RVA: 0x000EF474 File Offset: 0x000EE474
			public Table_JSTF.ExtenderGlyph GetExtenderGlyphTable()
			{
				Table_JSTF.ExtenderGlyph extenderGlyph;
				for (;;)
				{
					IL_0014:
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0042:
						num = 0;
						break;
					default:
						if (false)
						{
						}
						extenderGlyph = null;
						num = 2;
						break;
					}
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							uint num2 = (uint)(this.m_offsetJstfScript + this.ExtenderGlyphOffset);
							extenderGlyph = new Table_JSTF.ExtenderGlyph((ushort)num2, this.m_bufTable);
							if (true)
							{
							}
							num = 1;
							continue;
						}
						case 1:
							return extenderGlyph;
						case 2:
							goto IL_003A;
						}
						goto IL_0014;
					}
					IL_003A:
					if (this.ExtenderGlyphOffset != 0)
					{
						goto IL_0042;
					}
					break;
				}
				return extenderGlyph;
			}

			// Token: 0x0600116C RID: 4460 RVA: 0x000EF508 File Offset: 0x000EE508
			public Table_JSTF.JstfScript.JstfLangSysRecord GetJstfLangSysRecord(uint i)
			{
				Table_JSTF.JstfScript.JstfLangSysRecord jstfLangSysRecord;
				for (;;)
				{
					IL_0014:
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0043:
						num = 2;
						break;
					default:
						if (false)
						{
						}
						jstfLangSysRecord = null;
						num = 1;
						break;
					}
					for (;;)
					{
						switch (num)
						{
						case 0:
							return jstfLangSysRecord;
						case 1:
							goto IL_003A;
						case 2:
						{
							uint num2 = (uint)(this.m_offsetJstfScript + 6) + i * 6U;
							jstfLangSysRecord = new Table_JSTF.JstfScript.JstfLangSysRecord((ushort)num2, this.m_bufTable);
							if (true)
							{
							}
							num = 0;
							continue;
						}
						}
						goto IL_0014;
					}
					IL_003A:
					if (i < (uint)this.JstfLangSysCount)
					{
						goto IL_0043;
					}
					break;
				}
				return jstfLangSysRecord;
			}

			// Token: 0x0600116D RID: 4461 RVA: 0x000EF59C File Offset: 0x000EE59C
			public Table_JSTF.JstfLangSys GetJstfLangSysTable(Table_JSTF.JstfScript.JstfLangSysRecord jlsr)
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
				uint num = (uint)(this.m_offsetJstfScript + jlsr.JstfLangSysOffset);
				return new Table_JSTF.JstfLangSys((ushort)num, this.m_bufTable);
			}

			// Token: 0x170005A7 RID: 1447
			// (get) Token: 0x0600116E RID: 4462 RVA: 0x000EF5F4 File Offset: 0x000EE5F4
			public ushort DefJstfLangSysOffset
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetJstfScript + 2));
				}
			}

			// Token: 0x170005A8 RID: 1448
			// (get) Token: 0x0600116F RID: 4463 RVA: 0x000EF644 File Offset: 0x000EE644
			public ushort ExtenderGlyphOffset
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
					return this.m_bufTable.GetUshort((uint)this.m_offsetJstfScript);
				}
			}

			// Token: 0x170005A9 RID: 1449
			// (get) Token: 0x06001170 RID: 4464 RVA: 0x000EF690 File Offset: 0x000EE690
			public ushort JstfLangSysCount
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetJstfScript + 4));
				}
			}

			// Token: 0x04001172 RID: 4466
			protected MBOBuffer m_bufTable;

			// Token: 0x04001173 RID: 4467
			protected ushort m_offsetJstfScript;

			// Token: 0x0200029F RID: 671
			public enum FieldOffsets
			{
				// Token: 0x04001175 RID: 4469
				DefJstfLangSysOffset = 2,
				// Token: 0x04001176 RID: 4470
				ExtenderGlyphOffset = 0,
				// Token: 0x04001177 RID: 4471
				JstfLangSysCount = 4,
				// Token: 0x04001178 RID: 4472
				JstfLangSysRecords = 6
			}

			// Token: 0x020002A0 RID: 672
			public class JstfLangSysRecord
			{
				// Token: 0x06001171 RID: 4465 RVA: 0x000EF6E0 File Offset: 0x000EE6E0
				public JstfLangSysRecord(ushort offset, MBOBuffer bufTable)
				{
					this.m_offsetJstfLangSysRecord = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x170005AA RID: 1450
				// (get) Token: 0x06001172 RID: 4466 RVA: 0x000EF704 File Offset: 0x000EE704
				public ushort JstfLangSysOffset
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
						return this.m_bufTable.GetUshort((uint)(this.m_offsetJstfLangSysRecord + 4));
					}
				}

				// Token: 0x170005AB RID: 1451
				// (get) Token: 0x06001173 RID: 4467 RVA: 0x000EF754 File Offset: 0x000EE754
				public OTTag JstfLangSysTag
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
						return this.m_bufTable.GetTag((uint)this.m_offsetJstfLangSysRecord);
					}
				}

				// Token: 0x04001179 RID: 4473
				protected MBOBuffer m_bufTable;

				// Token: 0x0400117A RID: 4474
				protected ushort m_offsetJstfLangSysRecord;

				// Token: 0x020002A1 RID: 673
				public enum FieldOffsets
				{
					// Token: 0x0400117C RID: 4476
					JstfLangSysOffset = 4,
					// Token: 0x0400117D RID: 4477
					JstfLangSysTag = 0
				}
			}
		}

		// Token: 0x020002A2 RID: 674
		public class JstfScriptRecord
		{
			// Token: 0x06001174 RID: 4468 RVA: 0x000EF7A0 File Offset: 0x000EE7A0
			public JstfScriptRecord(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetJstfScriptRecord = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06001175 RID: 4469 RVA: 0x000EF7C4 File Offset: 0x000EE7C4
			public Table_JSTF.JstfScript GetJstfScriptTable()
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
				return new Table_JSTF.JstfScript(this.JstfScriptOffset, this.m_bufTable);
			}

			// Token: 0x170005AC RID: 1452
			// (get) Token: 0x06001176 RID: 4470 RVA: 0x000EF810 File Offset: 0x000EE810
			public ushort JstfScriptOffset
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetJstfScriptRecord + 4));
				}
			}

			// Token: 0x170005AD RID: 1453
			// (get) Token: 0x06001177 RID: 4471 RVA: 0x000EF860 File Offset: 0x000EE860
			public OTTag JstfScriptTag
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
					return this.m_bufTable.GetTag((uint)this.m_offsetJstfScriptRecord);
				}
			}

			// Token: 0x0400117E RID: 4478
			protected MBOBuffer m_bufTable;

			// Token: 0x0400117F RID: 4479
			protected ushort m_offsetJstfScriptRecord;

			// Token: 0x020002A3 RID: 675
			public enum FieldOffsets
			{
				// Token: 0x04001181 RID: 4481
				JstfScriptOffset = 4,
				// Token: 0x04001182 RID: 4482
				JstfScriptTag = 0
			}
		}
	}
}
