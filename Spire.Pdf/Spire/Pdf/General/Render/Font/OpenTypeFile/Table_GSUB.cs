using System;
using Spire.Pdf.General.Render.Font.OpenTypeLookup;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000316 RID: 790
	public class Table_GSUB : OpenTypeTable
	{
		// Token: 0x06001341 RID: 4929 RVA: 0x000FC7FC File Offset: 0x000FB7FC
		public Table_GSUB(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x000FC814 File Offset: 0x000FB814
		public override OpenTypeTable.DataCache GetCache()
		{
			for (;;)
			{
				IL_0000:
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_006F;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							break;
						}
						break;
					case 2:
						this.m_cache = new Table_GSUB.GSUB_cache();
						num = 0;
						continue;
					}
					if (this.m_cache != null)
					{
						goto IL_0071;
					}
					num = 2;
				}
			}
			IL_006F:
			IL_0071:
			return this.m_cache;
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x000FC898 File Offset: 0x000FB898
		public FeatureListTable GetFeatureListTable()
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
			return new FeatureListTable(this.FeatureListOffset, this.m_bufTable);
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x000FC8E4 File Offset: 0x000FB8E4
		public LookupListTable GetLookupListTable()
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
			return new LookupListTable(this.LookupListOffset, this.m_bufTable, this.m_tag);
		}

		// Token: 0x06001345 RID: 4933 RVA: 0x000FC938 File Offset: 0x000FB938
		public ushort GetMaxContext()
		{
			switch (0)
			{
			default:
			{
				ushort num;
				for (;;)
				{
					num = 0;
					FeatureListTable featureListTable = this.GetFeatureListTable();
					int num2 = 8;
					for (;;)
					{
						uint num3;
						uint num4;
						FeatureTable featureTable;
						switch (num2)
						{
						case 0:
							goto IL_00D6;
						case 1:
							if (true)
							{
							}
							goto IL_0096;
						case 2:
							num3 = 0U;
							num2 = 12;
							continue;
						case 3:
						{
							if (num4 >= (uint)featureTable.LookupCount)
							{
								num2 = 7;
								continue;
							}
							ushort lookupListIndex = featureTable.GetLookupListIndex(num4);
							ushort maxContextFromLookup = this.GetMaxContextFromLookup((uint)lookupListIndex);
							num2 = 4;
							continue;
						}
						case 4:
						{
							ushort maxContextFromLookup;
							if (maxContextFromLookup > num)
							{
								num2 = 6;
								continue;
							}
							goto IL_0096;
						}
						case 5:
							goto IL_00E2;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00E2;
							default:
							{
								if (false)
								{
								}
								ushort maxContextFromLookup;
								num = maxContextFromLookup;
								num2 = 1;
								continue;
							}
							}
							break;
						case 7:
							num3 += 1U;
							num2 = 0;
							continue;
						case 8:
							if (featureListTable != null)
							{
								num2 = 2;
								continue;
							}
							return num;
						case 9:
							return num;
						case 10:
							goto IL_0071;
						case 11:
							goto IL_0071;
						case 12:
							goto IL_00D6;
						}
						break;
						IL_0071:
						num2 = 3;
						continue;
						IL_0096:
						num4 += 1U;
						num2 = 11;
						continue;
						IL_00E2:
						if (num3 >= (uint)featureListTable.FeatureCount)
						{
							num2 = 9;
							continue;
						}
						FeatureListTable.FeatureRecord featureRecord = featureListTable.GetFeatureRecord(num3);
						featureTable = featureListTable.GetFeatureTable(featureRecord);
						num4 = 0U;
						num2 = 10;
						continue;
						IL_00D6:
						num2 = 5;
					}
				}
				return num;
			}
			}
		}

		// Token: 0x06001346 RID: 4934 RVA: 0x000FCAD4 File Offset: 0x000FBAD4
		protected ushort GetMaxContextFromLookup(uint iLookup)
		{
			switch (0)
			{
			default:
			{
				ushort num;
				for (;;)
				{
					num = 0;
					LookupListTable lookupListTable = this.GetLookupListTable();
					int num2 = 6;
					for (;;)
					{
						uint num4;
						switch (num2)
						{
						case 0:
							goto IL_009D;
						case 1:
							goto IL_009D;
						case 2:
						{
							ushort num3;
							if (num < num3)
							{
								num2 = 3;
								continue;
							}
							goto IL_0068;
						}
						case 3:
						{
							ushort num3;
							num = num3;
							num2 = 4;
							continue;
						}
						case 4:
							goto IL_0068;
						case 5:
							return num;
						case 6:
							if (lookupListTable != null)
							{
								num2 = 8;
								continue;
							}
							return num;
						case 7:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
							{
								if (true)
								{
								}
								if (false)
								{
								}
								LookupTable lookupTable;
								if (num4 >= (uint)lookupTable.SubTableCount)
								{
									num2 = 5;
									continue;
								}
								ushort num3 = (ushort)lookupTable.GetSubTable(num4).GetMaxContextLength();
								num2 = 2;
								continue;
							}
							}
							break;
						case 8:
						{
							LookupTable lookupTable = lookupListTable.GetLookupTable(iLookup);
							num4 = 0U;
							num2 = 1;
							continue;
						}
						}
						break;
						IL_0068:
						num4 += 1U;
						num2 = 0;
						continue;
						IL_009D:
						num2 = 7;
					}
				}
				return num;
			}
			}
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x000FCBFC File Offset: 0x000FBBFC
		public ScriptListTable GetScriptListTable()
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
			return new ScriptListTable(this.ScriptListOffset, this.m_bufTable);
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06001348 RID: 4936 RVA: 0x000FCC48 File Offset: 0x000FBC48
		public ushort FeatureListOffset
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

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06001349 RID: 4937 RVA: 0x000FCC90 File Offset: 0x000FBC90
		public ushort LookupListOffset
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

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x0600134A RID: 4938 RVA: 0x000FCCD8 File Offset: 0x000FBCD8
		public ushort ScriptListOffset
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

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x0600134B RID: 4939 RVA: 0x000FCD20 File Offset: 0x000FBD20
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

		// Token: 0x02000317 RID: 791
		public class AlternateSubst : SubTable
		{
			// Token: 0x0600134C RID: 4940 RVA: 0x000FCD68 File Offset: 0x000FBD68
			public AlternateSubst(uint offset, MBOBuffer bufTable)
				: base(offset, bufTable)
			{
				this.m_offsetAlternateSubst = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x0600134D RID: 4941 RVA: 0x000FCD8C File Offset: 0x000FBD8C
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
				return (uint)(6 + this.AlternateSetCount * 2);
			}

			// Token: 0x0600134E RID: 4942 RVA: 0x000FCDD4 File Offset: 0x000FBDD4
			public ushort GetAlternateSetOffset(uint i)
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
				uint num = this.m_offsetAlternateSubst + 6U + i * 2U;
				return this.m_bufTable.GetUshort(num);
			}

			// Token: 0x0600134F RID: 4943 RVA: 0x000FCE28 File Offset: 0x000FBE28
			public Table_GSUB.AlternateSubst.AlternateSet GetAlternateSetTable(uint i)
			{
				Table_GSUB.AlternateSubst.AlternateSet alternateSet;
				for (;;)
				{
					alternateSet = null;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return alternateSet;
						case 1:
							alternateSet = new Table_GSUB.AlternateSubst.AlternateSet(this.m_offsetAlternateSubst + (uint)this.GetAlternateSetOffset(i), this.m_bufTable);
							if (true)
							{
							}
							num = 0;
							continue;
						case 2:
							if (i >= (uint)this.AlternateSetCount)
							{
								return alternateSet;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return alternateSet;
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
					}
				}
				return alternateSet;
			}

			// Token: 0x06001350 RID: 4944 RVA: 0x000FCEBC File Offset: 0x000FBEBC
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
				return new CoverageTable(this.m_offsetAlternateSubst + (uint)this.CoverageOffset, this.m_bufTable);
			}

			// Token: 0x06001351 RID: 4945 RVA: 0x000FCF10 File Offset: 0x000FBF10
			public override uint GetMaxContextLength()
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
				return 1U;
			}

			// Token: 0x17000663 RID: 1635
			// (get) Token: 0x06001352 RID: 4946 RVA: 0x000FCF4C File Offset: 0x000FBF4C
			public ushort AlternateSetCount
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
					return this.m_bufTable.GetUshort(this.m_offsetAlternateSubst + 4U);
				}
			}

			// Token: 0x17000664 RID: 1636
			// (get) Token: 0x06001353 RID: 4947 RVA: 0x000FCF9C File Offset: 0x000FBF9C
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
					return this.m_bufTable.GetUshort(this.m_offsetAlternateSubst + 2U);
				}
			}

			// Token: 0x17000665 RID: 1637
			// (get) Token: 0x06001354 RID: 4948 RVA: 0x000FCFEC File Offset: 0x000FBFEC
			public ushort SubstFormat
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
					return this.m_bufTable.GetUshort(this.m_offsetAlternateSubst);
				}
			}

			// Token: 0x0400133C RID: 4924
			protected uint m_offsetAlternateSubst;

			// Token: 0x02000318 RID: 792
			public class AlternateSet
			{
				// Token: 0x06001355 RID: 4949 RVA: 0x000FD038 File Offset: 0x000FC038
				public AlternateSet(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetAlternateSet = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x06001356 RID: 4950 RVA: 0x000FD05C File Offset: 0x000FC05C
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

				// Token: 0x06001357 RID: 4951 RVA: 0x000FD0A4 File Offset: 0x000FC0A4
				public ushort GetAlternateGlyphID(uint i)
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
					uint num = this.m_offsetAlternateSet + 2U + i * 2U;
					return this.m_bufTable.GetUshort(num);
				}

				// Token: 0x17000666 RID: 1638
				// (get) Token: 0x06001358 RID: 4952 RVA: 0x000FD0F8 File Offset: 0x000FC0F8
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
						return this.m_bufTable.GetUshort(this.m_offsetAlternateSet);
					}
				}

				// Token: 0x0400133D RID: 4925
				protected MBOBuffer m_bufTable;

				// Token: 0x0400133E RID: 4926
				protected uint m_offsetAlternateSet;

				// Token: 0x02000319 RID: 793
				public enum FieldOffsets
				{
					// Token: 0x04001340 RID: 4928
					AlternateGlyphIDs = 2,
					// Token: 0x04001341 RID: 4929
					GlyphCount = 0
				}
			}

			// Token: 0x0200031A RID: 794
			public enum FieldOffsets
			{
				// Token: 0x04001343 RID: 4931
				AlternateSetCount = 4,
				// Token: 0x04001344 RID: 4932
				AlternateSetOffsets = 6,
				// Token: 0x04001345 RID: 4933
				CoverageOffset = 2,
				// Token: 0x04001346 RID: 4934
				SubstFormat = 0
			}
		}

		// Token: 0x0200031B RID: 795
		public class ChainContextSubst : SubTable
		{
			// Token: 0x06001359 RID: 4953 RVA: 0x000FD144 File Offset: 0x000FC144
			public ChainContextSubst(uint offset, MBOBuffer bufTable)
				: base(offset, bufTable)
			{
				this.m_offsetChainContextSubst = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x0600135A RID: 4954 RVA: 0x000FD168 File Offset: 0x000FC168
			public Table_GSUB.ChainContextSubst.ChainContextSubstFormat1 GetChainContextSubstFormat1()
			{
				if (this.SubstFormat != 1)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0039;
					}
					if (true)
					{
					}
					if (false)
					{
					}
					IL_0039:
					throw new InvalidOperationException();
				}
				return new Table_GSUB.ChainContextSubst.ChainContextSubstFormat1(this.m_offsetChainContextSubst, this.m_bufTable);
			}

			// Token: 0x0600135B RID: 4955 RVA: 0x000FD1C8 File Offset: 0x000FC1C8
			public Table_GSUB.ChainContextSubst.ChainContextSubstFormat2 GetChainContextSubstFormat2()
			{
				if (this.SubstFormat != 2)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0039;
					}
					if (true)
					{
					}
					if (false)
					{
					}
					IL_0039:
					throw new InvalidOperationException();
				}
				return new Table_GSUB.ChainContextSubst.ChainContextSubstFormat2(this.m_offsetChainContextSubst, this.m_bufTable);
			}

			// Token: 0x0600135C RID: 4956 RVA: 0x000FD228 File Offset: 0x000FC228
			public Table_GSUB.ChainContextSubst.ChainContextSubstFormat3 GetChainContextSubstFormat3()
			{
				if (this.SubstFormat != 3)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0031;
					}
					if (false)
					{
					}
					IL_0031:
					if (true)
					{
					}
					throw new InvalidOperationException();
				}
				return new Table_GSUB.ChainContextSubst.ChainContextSubstFormat3(this.m_offsetChainContextSubst, this.m_bufTable);
			}

			// Token: 0x0600135D RID: 4957 RVA: 0x000FD288 File Offset: 0x000FC288
			public override uint GetMaxContextLength()
			{
				switch (0)
				{
				default:
				{
					uint num;
					for (;;)
					{
						num = 0U;
						int num2 = 18;
						for (;;)
						{
							uint num3;
							uint num6;
							uint num7;
							uint num9;
							switch (num2)
							{
							case 0:
							{
								Table_GSUB.ChainContextSubst.ChainContextSubstFormat1.ChainSubRuleSet chainSubRuleSetTable;
								if (num3 >= (uint)chainSubRuleSetTable.ChainSubRuleCount)
								{
									num2 = 27;
									continue;
								}
								Table_GSUB.ChainContextSubst.ChainContextSubstFormat1.ChainSubRuleSet.ChainSubRule chainSubRuleTable = chainSubRuleSetTable.GetChainSubRuleTable(num3);
								uint num4 = (uint)(chainSubRuleTable.InputGlyphCount + chainSubRuleTable.LookaheadGlyphCount);
								num2 = 30;
								continue;
							}
							case 1:
							{
								if (true)
								{
								}
								uint num5;
								if (num5 > num)
								{
									num2 = 10;
									continue;
								}
								goto IL_00D1;
							}
							case 2:
								goto IL_0146;
							case 3:
							{
								Table_GSUB.ChainContextSubst.ChainContextSubstFormat2.ChainSubClassSet chainSubClassSetTable;
								if (chainSubClassSetTable != null)
								{
									num2 = 5;
									continue;
								}
								goto IL_03DC;
							}
							case 4:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_039D;
								default:
									if (false)
									{
									}
									goto IL_0146;
								}
								break;
							case 5:
								num6 = 0U;
								num2 = 4;
								continue;
							case 6:
							{
								uint num4;
								num = num4;
								num2 = 12;
								continue;
							}
							case 7:
								goto IL_02E5;
							case 8:
								return num;
							case 9:
							{
								Table_GSUB.ChainContextSubst.ChainContextSubstFormat2 chainContextSubstFormat = this.GetChainContextSubstFormat2();
								num7 = 0U;
								num2 = 28;
								continue;
							}
							case 10:
							{
								uint num5;
								num = num5;
								num2 = 21;
								continue;
							}
							case 11:
								goto IL_0227;
							case 12:
								goto IL_01DB;
							case 13:
							{
								Table_GSUB.ChainContextSubst.ChainContextSubstFormat3 chainContextSubstFormat2 = this.GetChainContextSubstFormat3();
								uint num8 = (uint)(chainContextSubstFormat2.InputGlyphCount + chainContextSubstFormat2.LookaheadGlyphCount);
								num2 = 17;
								continue;
							}
							case 14:
								goto IL_022C;
							case 15:
							{
								Table_GSUB.ChainContextSubst.ChainContextSubstFormat1 chainContextSubstFormat3 = this.GetChainContextSubstFormat1();
								num9 = 0U;
								num2 = 23;
								continue;
							}
							case 16:
								return num;
							case 17:
							{
								uint num8;
								if (num8 > num)
								{
									num2 = 20;
									continue;
								}
								return num;
							}
							case 18:
								if (this.SubstFormat == 1)
								{
									num2 = 15;
									continue;
								}
								num2 = 33;
								continue;
							case 19:
							{
								Table_GSUB.ChainContextSubst.ChainContextSubstFormat2 chainContextSubstFormat;
								if (num7 >= (uint)chainContextSubstFormat.ChainSubClassSetCount)
								{
									num2 = 16;
									continue;
								}
								Table_GSUB.ChainContextSubst.ChainContextSubstFormat2.ChainSubClassSet chainSubClassSetTable = chainContextSubstFormat.GetChainSubClassSetTable(num7);
								num2 = 3;
								continue;
							}
							case 20:
							{
								uint num8;
								num = num8;
								num2 = 11;
								continue;
							}
							case 21:
								goto IL_00D1;
							case 22:
								goto IL_03DC;
							case 23:
								goto IL_022C;
							case 24:
								if (this.SubstFormat == 3)
								{
									num2 = 13;
									continue;
								}
								return num;
							case 25:
								goto IL_026C;
							case 26:
							{
								Table_GSUB.ChainContextSubst.ChainContextSubstFormat2.ChainSubClassSet chainSubClassSetTable;
								if (num6 >= (uint)chainSubClassSetTable.ChainSubClassRuleCount)
								{
									num2 = 22;
									continue;
								}
								Table_GSUB.ChainContextSubst.ChainContextSubstFormat2.ChainSubClassSet.ChainSubClassRule chainSubClassRuleTable = chainSubClassSetTable.GetChainSubClassRuleTable(num6);
								uint num5 = (uint)(chainSubClassRuleTable.InputGlyphCount + chainSubClassRuleTable.LookaheadGlyphCount);
								num2 = 1;
								continue;
							}
							case 27:
								goto IL_02D0;
							case 28:
								goto IL_02E5;
							case 29:
								goto IL_026C;
							case 30:
							{
								uint num4;
								if (num4 > num)
								{
									num2 = 6;
									continue;
								}
								goto IL_01DB;
							}
							case 31:
							{
								Table_GSUB.ChainContextSubst.ChainContextSubstFormat1 chainContextSubstFormat3;
								if (num9 >= (uint)chainContextSubstFormat3.ChainSubRuleSetCount)
								{
									num2 = 8;
									continue;
								}
								Table_GSUB.ChainContextSubst.ChainContextSubstFormat1.ChainSubRuleSet chainSubRuleSetTable = chainContextSubstFormat3.GetChainSubRuleSetTable(num9);
								goto IL_039D;
							}
							case 32:
							{
								Table_GSUB.ChainContextSubst.ChainContextSubstFormat1.ChainSubRuleSet chainSubRuleSetTable;
								if (chainSubRuleSetTable != null)
								{
									num2 = 34;
									continue;
								}
								goto IL_02D0;
							}
							case 33:
								if (this.SubstFormat == 2)
								{
									num2 = 9;
									continue;
								}
								num2 = 24;
								continue;
							case 34:
								num3 = 0U;
								num2 = 25;
								continue;
							}
							break;
							IL_00D1:
							num6 += 1U;
							num2 = 2;
							continue;
							IL_0146:
							num2 = 26;
							continue;
							IL_01DB:
							num3 += 1U;
							num2 = 29;
							continue;
							IL_022C:
							num2 = 31;
							continue;
							IL_026C:
							num2 = 0;
							continue;
							IL_02D0:
							num9 += 1U;
							num2 = 14;
							continue;
							IL_02E5:
							num2 = 19;
							continue;
							IL_039D:
							num2 = 32;
							continue;
							IL_03DC:
							num7 += 1U;
							num2 = 7;
						}
					}
					IL_0227:
					return num;
				}
				}
			}

			// Token: 0x17000667 RID: 1639
			// (get) Token: 0x0600135E RID: 4958 RVA: 0x000FD68C File Offset: 0x000FC68C
			public ushort SubstFormat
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
					return this.m_bufTable.GetUshort(this.m_offsetChainContextSubst);
				}
			}

			// Token: 0x04001347 RID: 4935
			protected uint m_offsetChainContextSubst;

			// Token: 0x0200031C RID: 796
			public class ChainContextSubstFormat1
			{
				// Token: 0x0600135F RID: 4959 RVA: 0x000FD6D8 File Offset: 0x000FC6D8
				public ChainContextSubstFormat1(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetChainContextSubst = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x06001360 RID: 4960 RVA: 0x000FD6FC File Offset: 0x000FC6FC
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
					return (uint)(6 + this.ChainSubRuleSetCount * 2);
				}

				// Token: 0x06001361 RID: 4961 RVA: 0x000FD744 File Offset: 0x000FC744
				public ushort GetChainSubRuleSetOffset(uint i)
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
					uint num = this.m_offsetChainContextSubst + 6U + i * 2U;
					return this.m_bufTable.GetUshort(num);
				}

				// Token: 0x06001362 RID: 4962 RVA: 0x000FD798 File Offset: 0x000FC798
				public Table_GSUB.ChainContextSubst.ChainContextSubstFormat1.ChainSubRuleSet GetChainSubRuleSetTable(uint i)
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
					return new Table_GSUB.ChainContextSubst.ChainContextSubstFormat1.ChainSubRuleSet(this.m_offsetChainContextSubst + (uint)this.GetChainSubRuleSetOffset(i), this.m_bufTable);
				}

				// Token: 0x06001363 RID: 4963 RVA: 0x000FD7EC File Offset: 0x000FC7EC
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
					return new CoverageTable(this.m_offsetChainContextSubst + (uint)this.CoverageOffset, this.m_bufTable);
				}

				// Token: 0x17000668 RID: 1640
				// (get) Token: 0x06001364 RID: 4964 RVA: 0x000FD840 File Offset: 0x000FC840
				public ushort ChainSubRuleSetCount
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextSubst + 4U);
					}
				}

				// Token: 0x17000669 RID: 1641
				// (get) Token: 0x06001365 RID: 4965 RVA: 0x000FD890 File Offset: 0x000FC890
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextSubst + 2U);
					}
				}

				// Token: 0x1700066A RID: 1642
				// (get) Token: 0x06001366 RID: 4966 RVA: 0x000FD8E0 File Offset: 0x000FC8E0
				public ushort SubstFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextSubst);
					}
				}

				// Token: 0x04001348 RID: 4936
				protected MBOBuffer m_bufTable;

				// Token: 0x04001349 RID: 4937
				protected uint m_offsetChainContextSubst;

				// Token: 0x0200031D RID: 797
				public class ChainSubRuleSet
				{
					// Token: 0x06001367 RID: 4967 RVA: 0x000FD92C File Offset: 0x000FC92C
					public ChainSubRuleSet(uint offset, MBOBuffer bufTable)
					{
						this.m_offsetChainSubRuleSet = offset;
						this.m_bufTable = bufTable;
					}

					// Token: 0x06001368 RID: 4968 RVA: 0x000FD950 File Offset: 0x000FC950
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
						return (uint)(2 + this.ChainSubRuleCount * 2);
					}

					// Token: 0x06001369 RID: 4969 RVA: 0x000FD998 File Offset: 0x000FC998
					public ushort GetChainSubRuleOffset(uint i)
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
						uint num = this.m_offsetChainSubRuleSet + 2U + i * 2U;
						return this.m_bufTable.GetUshort(num);
					}

					// Token: 0x0600136A RID: 4970 RVA: 0x000FD9EC File Offset: 0x000FC9EC
					public Table_GSUB.ChainContextSubst.ChainContextSubstFormat1.ChainSubRuleSet.ChainSubRule GetChainSubRuleTable(uint i)
					{
						Table_GSUB.ChainContextSubst.ChainContextSubstFormat1.ChainSubRuleSet.ChainSubRule chainSubRule;
						for (;;)
						{
							chainSubRule = null;
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									IL_001E:
									if (i < (uint)this.ChainSubRuleCount)
									{
										num = 1;
										continue;
									}
									goto IL_005F;
								case 1:
									chainSubRule = new Table_GSUB.ChainContextSubst.ChainContextSubstFormat1.ChainSubRuleSet.ChainSubRule(this.m_offsetChainSubRuleSet + (uint)this.GetChainSubRuleOffset(i), this.m_bufTable);
									num = 2;
									continue;
								case 2:
									goto IL_005F;
								}
								break;
								IL_005F:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_001E;
								default:
									goto IL_0075;
								}
							}
						}
						IL_0075:
						if (true)
						{
						}
						if (false)
						{
						}
						return chainSubRule;
					}

					// Token: 0x1700066B RID: 1643
					// (get) Token: 0x0600136B RID: 4971 RVA: 0x000FDA80 File Offset: 0x000FCA80
					public ushort ChainSubRuleCount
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
							return this.m_bufTable.GetUshort(this.m_offsetChainSubRuleSet);
						}
					}

					// Token: 0x0400134A RID: 4938
					protected MBOBuffer m_bufTable;

					// Token: 0x0400134B RID: 4939
					protected uint m_offsetChainSubRuleSet;

					// Token: 0x0200031E RID: 798
					public class ChainSubRule
					{
						// Token: 0x0600136C RID: 4972 RVA: 0x000FDACC File Offset: 0x000FCACC
						public ChainSubRule(uint offset, MBOBuffer bufTable)
						{
							this.m_offsetChainSubRule = offset;
							this.m_bufTable = bufTable;
						}

						// Token: 0x0600136D RID: 4973 RVA: 0x000FDAF0 File Offset: 0x000FCAF0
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
							return (uint)(2 + this.BacktrackGlyphCount * 2 + 2 + (this.InputGlyphCount - 1) * 2 + 2 + this.LookaheadGlyphCount * 2 + 2 + this.SubstCount * 4);
						}

						// Token: 0x0600136E RID: 4974 RVA: 0x000FDB58 File Offset: 0x000FCB58
						public ushort GetBacktrackGlyphID(uint i)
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
							uint num = this.m_offsetChainSubRule + 2U + i * 2U;
							return this.m_bufTable.GetUshort(num);
						}

						// Token: 0x0600136F RID: 4975 RVA: 0x000FDBAC File Offset: 0x000FCBAC
						public ushort GetInputGlyphID(uint i)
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
							uint num = (uint)((ulong)(this.m_offsetChainSubRule + 2U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL) + i * 2U;
							return this.m_bufTable.GetUshort(num);
						}

						// Token: 0x06001370 RID: 4976 RVA: 0x000FDC10 File Offset: 0x000FCC10
						public ushort GetLookaheadGlyphID(uint i)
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
							uint num = (uint)((ulong)(this.m_offsetChainSubRule + 2U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)((this.InputGlyphCount - 1) * 2)) + 2UL) + i * 2U;
							return this.m_bufTable.GetUshort(num);
						}

						// Token: 0x06001371 RID: 4977 RVA: 0x000FDC84 File Offset: 0x000FCC84
						public Table_GSUB.ChainContextSubst.SubstLookupRecord GetSubstLookupRecord(uint i)
						{
							Table_GSUB.ChainContextSubst.SubstLookupRecord substLookupRecord;
							for (;;)
							{
								substLookupRecord = null;
								int num = 0;
								for (;;)
								{
									switch (num)
									{
									case 0:
										if (i < (uint)this.SubstCount)
										{
											num = 1;
											continue;
										}
										goto IL_0095;
									case 1:
									{
										uint num2 = (uint)((ulong)(this.m_offsetChainSubRule + 2U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)((this.InputGlyphCount - 1) * 2)) + 2UL + (ulong)((long)(this.LookaheadGlyphCount * 2)) + 2UL) + i * 4U;
										substLookupRecord = new Table_GSUB.ChainContextSubst.SubstLookupRecord(num2, this.m_bufTable);
										num = 2;
										continue;
									}
									case 2:
										if (true)
										{
										}
										goto IL_0095;
									}
									break;
									IL_0095:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										goto IL_00AB;
									}
								}
							}
							IL_00AB:
							if (false)
							{
							}
							return substLookupRecord;
						}

						// Token: 0x1700066C RID: 1644
						// (get) Token: 0x06001372 RID: 4978 RVA: 0x000FDD44 File Offset: 0x000FCD44
						public ushort BacktrackGlyphCount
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
								return this.m_bufTable.GetUshort(this.m_offsetChainSubRule);
							}
						}

						// Token: 0x1700066D RID: 1645
						// (get) Token: 0x06001373 RID: 4979 RVA: 0x000FDD90 File Offset: 0x000FCD90
						public ushort InputGlyphCount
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
								uint num = this.m_offsetChainSubRule + 2U + (uint)(this.BacktrackGlyphCount * 2);
								return this.m_bufTable.GetUshort(num);
							}
						}

						// Token: 0x1700066E RID: 1646
						// (get) Token: 0x06001374 RID: 4980 RVA: 0x000FDDEC File Offset: 0x000FCDEC
						public ushort LookaheadGlyphCount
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
								uint num = (uint)((ulong)(this.m_offsetChainSubRule + 2U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)((this.InputGlyphCount - 1) * 2)));
								return this.m_bufTable.GetUshort(num);
							}
						}

						// Token: 0x1700066F RID: 1647
						// (get) Token: 0x06001375 RID: 4981 RVA: 0x000FDE58 File Offset: 0x000FCE58
						public ushort SubstCount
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
								uint num = (uint)((ulong)(this.m_offsetChainSubRule + 2U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)((this.InputGlyphCount - 1) * 2)) + 2UL + (ulong)((long)(this.LookaheadGlyphCount * 2)));
								return this.m_bufTable.GetUshort(num);
							}
						}

						// Token: 0x0400134C RID: 4940
						protected MBOBuffer m_bufTable;

						// Token: 0x0400134D RID: 4941
						protected uint m_offsetChainSubRule;

						// Token: 0x0200031F RID: 799
						public enum FieldOffsets
						{
							// Token: 0x0400134F RID: 4943
							BacktrackGlyphCount,
							// Token: 0x04001350 RID: 4944
							BacktrackGlyphIDs = 2
						}
					}

					// Token: 0x02000320 RID: 800
					public enum FieldOffsets
					{
						// Token: 0x04001352 RID: 4946
						ChainSubRuleCount,
						// Token: 0x04001353 RID: 4947
						ChainSubRuleOffsets = 2
					}
				}

				// Token: 0x02000321 RID: 801
				public enum FieldOffsets
				{
					// Token: 0x04001355 RID: 4949
					ChainSubRuleSetCount = 4,
					// Token: 0x04001356 RID: 4950
					ChainSubRuleSetOffsets = 6,
					// Token: 0x04001357 RID: 4951
					CoverageOffset = 2,
					// Token: 0x04001358 RID: 4952
					SubstFormat = 0
				}
			}

			// Token: 0x02000322 RID: 802
			public class ChainContextSubstFormat2
			{
				// Token: 0x06001376 RID: 4982 RVA: 0x000FDED0 File Offset: 0x000FCED0
				public ChainContextSubstFormat2(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetChainContextSubst = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x06001377 RID: 4983 RVA: 0x000FDEF4 File Offset: 0x000FCEF4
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
					return (uint)(12 + this.ChainSubClassSetCount * 2);
				}

				// Token: 0x06001378 RID: 4984 RVA: 0x000FDF3C File Offset: 0x000FCF3C
				public ClassDefTable GetBacktrackClassDefTable()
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
					return new ClassDefTable(this.m_offsetChainContextSubst + (uint)this.BacktrackClassDefOffset, this.m_bufTable);
				}

				// Token: 0x06001379 RID: 4985 RVA: 0x000FDF90 File Offset: 0x000FCF90
				public ushort GetChainSubClassSetOffset(uint i)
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
					return this.m_bufTable.GetUshort(this.m_offsetChainContextSubst + 12U + i * 2U);
				}

				// Token: 0x0600137A RID: 4986 RVA: 0x000FDFE4 File Offset: 0x000FCFE4
				public Table_GSUB.ChainContextSubst.ChainContextSubstFormat2.ChainSubClassSet GetChainSubClassSetTable(uint i)
				{
					Table_GSUB.ChainContextSubst.ChainContextSubstFormat2.ChainSubClassSet chainSubClassSet;
					for (;;)
					{
						chainSubClassSet = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (this.GetChainSubClassSetOffset(i) != 0)
								{
									num = 1;
									continue;
								}
								return chainSubClassSet;
							case 1:
								for (;;)
								{
									chainSubClassSet = new Table_GSUB.ChainContextSubst.ChainContextSubstFormat2.ChainSubClassSet(this.m_offsetChainContextSubst + (uint)this.GetChainSubClassSetOffset(i), this.m_bufTable);
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										goto IL_006B;
									}
								}
								IL_006B:
								if (false)
								{
								}
								if (true)
								{
								}
								num = 2;
								continue;
							case 2:
								return chainSubClassSet;
							}
							break;
						}
					}
					return chainSubClassSet;
				}

				// Token: 0x0600137B RID: 4987 RVA: 0x000FE078 File Offset: 0x000FD078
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
					return new CoverageTable(this.m_offsetChainContextSubst + (uint)this.CoverageOffset, this.m_bufTable);
				}

				// Token: 0x0600137C RID: 4988 RVA: 0x000FE0CC File Offset: 0x000FD0CC
				public ClassDefTable GetInputClassDefTable()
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
					return new ClassDefTable(this.m_offsetChainContextSubst + (uint)this.InputClassDefOffset, this.m_bufTable);
				}

				// Token: 0x0600137D RID: 4989 RVA: 0x000FE120 File Offset: 0x000FD120
				public ClassDefTable GetLookaheadClassDefTable()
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
					return new ClassDefTable(this.m_offsetChainContextSubst + (uint)this.LookaheadClassDefOffset, this.m_bufTable);
				}

				// Token: 0x17000670 RID: 1648
				// (get) Token: 0x0600137E RID: 4990 RVA: 0x000FE174 File Offset: 0x000FD174
				public ushort BacktrackClassDefOffset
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextSubst + 4U);
					}
				}

				// Token: 0x17000671 RID: 1649
				// (get) Token: 0x0600137F RID: 4991 RVA: 0x000FE1C4 File Offset: 0x000FD1C4
				public ushort ChainSubClassSetCount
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextSubst + 10U);
					}
				}

				// Token: 0x17000672 RID: 1650
				// (get) Token: 0x06001380 RID: 4992 RVA: 0x000FE214 File Offset: 0x000FD214
				public ushort CoverageOffset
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextSubst + 2U);
					}
				}

				// Token: 0x17000673 RID: 1651
				// (get) Token: 0x06001381 RID: 4993 RVA: 0x000FE264 File Offset: 0x000FD264
				public ushort InputClassDefOffset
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextSubst + 6U);
					}
				}

				// Token: 0x17000674 RID: 1652
				// (get) Token: 0x06001382 RID: 4994 RVA: 0x000FE2B4 File Offset: 0x000FD2B4
				public ushort LookaheadClassDefOffset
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextSubst + 8U);
					}
				}

				// Token: 0x17000675 RID: 1653
				// (get) Token: 0x06001383 RID: 4995 RVA: 0x000FE304 File Offset: 0x000FD304
				public ushort SubstFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextSubst);
					}
				}

				// Token: 0x04001359 RID: 4953
				protected MBOBuffer m_bufTable;

				// Token: 0x0400135A RID: 4954
				protected uint m_offsetChainContextSubst;

				// Token: 0x02000323 RID: 803
				public class ChainSubClassSet
				{
					// Token: 0x06001384 RID: 4996 RVA: 0x000FE350 File Offset: 0x000FD350
					public ChainSubClassSet(uint offset, MBOBuffer bufTable)
					{
						this.m_offsetChainSubClassSet = offset;
						this.m_bufTable = bufTable;
					}

					// Token: 0x06001385 RID: 4997 RVA: 0x000FE374 File Offset: 0x000FD374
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
						return (uint)(2 + this.ChainSubClassRuleCount * 2);
					}

					// Token: 0x06001386 RID: 4998 RVA: 0x000FE3BC File Offset: 0x000FD3BC
					public ushort GetChainSubClassRuleOffset(uint i)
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
						uint num = this.m_offsetChainSubClassSet + 2U + i * 2U;
						return this.m_bufTable.GetUshort(num);
					}

					// Token: 0x06001387 RID: 4999 RVA: 0x000FE410 File Offset: 0x000FD410
					public Table_GSUB.ChainContextSubst.ChainContextSubstFormat2.ChainSubClassSet.ChainSubClassRule GetChainSubClassRuleTable(uint i)
					{
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0067:
							if (true)
							{
							}
							num = 2;
							break;
						default:
							if (false)
							{
							}
							goto IL_0030;
						}
						Table_GSUB.ChainContextSubst.ChainContextSubstFormat2.ChainSubClassSet.ChainSubClassRule chainSubClassRule;
						for (;;)
						{
							IL_001E:
							switch (num)
							{
							case 0:
								if (i < (uint)this.ChainSubClassRuleCount)
								{
									num = 1;
									continue;
								}
								return chainSubClassRule;
							case 1:
								goto IL_004B;
							case 2:
								return chainSubClassRule;
							}
							goto IL_0030;
						}
						IL_004B:
						chainSubClassRule = new Table_GSUB.ChainContextSubst.ChainContextSubstFormat2.ChainSubClassSet.ChainSubClassRule(this.m_offsetChainSubClassSet + (uint)this.GetChainSubClassRuleOffset(i), this.m_bufTable);
						goto IL_0067;
						IL_0030:
						chainSubClassRule = null;
						num = 0;
						goto IL_001E;
					}

					// Token: 0x17000676 RID: 1654
					// (get) Token: 0x06001388 RID: 5000 RVA: 0x000FE4A4 File Offset: 0x000FD4A4
					public ushort ChainSubClassRuleCount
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
							return this.m_bufTable.GetUshort(this.m_offsetChainSubClassSet);
						}
					}

					// Token: 0x0400135B RID: 4955
					protected MBOBuffer m_bufTable;

					// Token: 0x0400135C RID: 4956
					protected uint m_offsetChainSubClassSet;

					// Token: 0x02000324 RID: 804
					public class ChainSubClassRule
					{
						// Token: 0x06001389 RID: 5001 RVA: 0x000FE4F0 File Offset: 0x000FD4F0
						public ChainSubClassRule(uint offset, MBOBuffer bufTable)
						{
							this.m_offsetChainSubClassRule = offset;
							this.m_bufTable = bufTable;
						}

						// Token: 0x0600138A RID: 5002 RVA: 0x000FE514 File Offset: 0x000FD514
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
							return (uint)(2 + this.BacktrackGlyphCount * 2 + 2 + (this.InputGlyphCount - 1) * 2 + 2 + this.LookaheadGlyphCount * 2 + 2 + this.SubstCount * 4);
						}

						// Token: 0x0600138B RID: 5003 RVA: 0x000FE57C File Offset: 0x000FD57C
						public ushort GetBacktrackClass(uint i)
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
							uint num = this.m_offsetChainSubClassRule + 2U + i * 2U;
							return this.m_bufTable.GetUshort(num);
						}

						// Token: 0x0600138C RID: 5004 RVA: 0x000FE5D0 File Offset: 0x000FD5D0
						public ushort GetInputClass(uint i)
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
							uint num = (uint)((ulong)(this.m_offsetChainSubClassRule + 2U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL) + i * 2U;
							return this.m_bufTable.GetUshort(num);
						}

						// Token: 0x0600138D RID: 5005 RVA: 0x000FE634 File Offset: 0x000FD634
						public ushort GetLookaheadClass(uint i)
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
							uint num = (uint)((ulong)(this.m_offsetChainSubClassRule + 2U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)((this.InputGlyphCount - 1) * 2)) + 2UL) + i * 2U;
							return this.m_bufTable.GetUshort(num);
						}

						// Token: 0x0600138E RID: 5006 RVA: 0x000FE6A8 File Offset: 0x000FD6A8
						public Table_GSUB.ChainContextSubst.SubstLookupRecord GetSubstLookupRecord(uint i)
						{
							Table_GSUB.ChainContextSubst.SubstLookupRecord substLookupRecord;
							for (;;)
							{
								substLookupRecord = null;
								int num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
									{
										uint num2 = (uint)((ulong)(this.m_offsetChainSubClassRule + 2U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)((this.InputGlyphCount - 1) * 2)) + 2UL + (ulong)((long)(this.LookaheadGlyphCount * 2)) + 2UL) + i * 4U;
										substLookupRecord = new Table_GSUB.ChainContextSubst.SubstLookupRecord(num2, this.m_bufTable);
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_001E;
										default:
											if (true)
											{
											}
											if (false)
											{
											}
											num = 2;
											continue;
										}
										break;
									}
									case 1:
										goto IL_001E;
									case 2:
										return substLookupRecord;
									}
									break;
									IL_001E:
									if (i >= (uint)this.SubstCount)
									{
										return substLookupRecord;
									}
									num = 0;
								}
							}
							return substLookupRecord;
						}

						// Token: 0x17000677 RID: 1655
						// (get) Token: 0x0600138F RID: 5007 RVA: 0x000FE76C File Offset: 0x000FD76C
						public ushort BacktrackGlyphCount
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
								return this.m_bufTable.GetUshort(this.m_offsetChainSubClassRule);
							}
						}

						// Token: 0x17000678 RID: 1656
						// (get) Token: 0x06001390 RID: 5008 RVA: 0x000FE7B8 File Offset: 0x000FD7B8
						public ushort InputGlyphCount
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
								uint num = this.m_offsetChainSubClassRule + 2U + (uint)(this.BacktrackGlyphCount * 2);
								return this.m_bufTable.GetUshort(num);
							}
						}

						// Token: 0x17000679 RID: 1657
						// (get) Token: 0x06001391 RID: 5009 RVA: 0x000FE814 File Offset: 0x000FD814
						public ushort LookaheadGlyphCount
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
								uint num = (uint)((ulong)(this.m_offsetChainSubClassRule + 2U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)((this.InputGlyphCount - 1) * 2)));
								return this.m_bufTable.GetUshort(num);
							}
						}

						// Token: 0x1700067A RID: 1658
						// (get) Token: 0x06001392 RID: 5010 RVA: 0x000FE880 File Offset: 0x000FD880
						public ushort SubstCount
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
								uint num = (uint)((ulong)(this.m_offsetChainSubClassRule + 2U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)((this.InputGlyphCount - 1) * 2)) + 2UL + (ulong)((long)(this.LookaheadGlyphCount * 2)));
								return this.m_bufTable.GetUshort(num);
							}
						}

						// Token: 0x0400135D RID: 4957
						protected MBOBuffer m_bufTable;

						// Token: 0x0400135E RID: 4958
						protected uint m_offsetChainSubClassRule;

						// Token: 0x02000325 RID: 805
						public enum FieldOffsets
						{
							// Token: 0x04001360 RID: 4960
							BacktrackClasses = 2,
							// Token: 0x04001361 RID: 4961
							BacktrackGlyphCount = 0
						}
					}

					// Token: 0x02000326 RID: 806
					public enum FieldOffsets
					{
						// Token: 0x04001363 RID: 4963
						ChainSubClassRuleCount,
						// Token: 0x04001364 RID: 4964
						ChainSubClassRuleOffsets = 2
					}
				}

				// Token: 0x02000327 RID: 807
				public enum FieldOffsets
				{
					// Token: 0x04001366 RID: 4966
					BacktrackClassDefOffset = 4,
					// Token: 0x04001367 RID: 4967
					ChainSubClassSetCount = 10,
					// Token: 0x04001368 RID: 4968
					ChainSubClassSetOffsets = 12,
					// Token: 0x04001369 RID: 4969
					CoverageOffset = 2,
					// Token: 0x0400136A RID: 4970
					InputClassDefOffset = 6,
					// Token: 0x0400136B RID: 4971
					LookaheadClassDefOffset = 8,
					// Token: 0x0400136C RID: 4972
					SubstFormat = 0
				}
			}

			// Token: 0x02000328 RID: 808
			public class ChainContextSubstFormat3
			{
				// Token: 0x06001393 RID: 5011 RVA: 0x000FE8F8 File Offset: 0x000FD8F8
				public ChainContextSubstFormat3(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetChainContextSubst = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x06001394 RID: 5012 RVA: 0x000FE91C File Offset: 0x000FD91C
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
					return (uint)(4 + this.BacktrackGlyphCount * 2 + 2 + this.InputGlyphCount * 2 + 2 + this.LookaheadGlyphCount * 2 + 2 + this.SubstCount * 4);
				}

				// Token: 0x06001395 RID: 5013 RVA: 0x000FE984 File Offset: 0x000FD984
				public ushort GetBacktrackCoverageOffset(uint i)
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
					uint num = this.m_offsetChainContextSubst + 4U + i * 2U;
					return this.m_bufTable.GetUshort(num);
				}

				// Token: 0x06001396 RID: 5014 RVA: 0x000FE9D8 File Offset: 0x000FD9D8
				public CoverageTable GetBacktrackCoverageTable(uint i)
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
					return new CoverageTable(this.m_offsetChainContextSubst + (uint)this.GetBacktrackCoverageOffset(i), this.m_bufTable);
				}

				// Token: 0x06001397 RID: 5015 RVA: 0x000FEA2C File Offset: 0x000FDA2C
				public ushort GetInputCoverageOffset(uint i)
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
					uint num = (uint)((ulong)(this.m_offsetChainContextSubst + 4U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL) + i * 2U;
					return this.m_bufTable.GetUshort(num);
				}

				// Token: 0x06001398 RID: 5016 RVA: 0x000FEA90 File Offset: 0x000FDA90
				public CoverageTable GetInputCoverageTable(uint i)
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
					return new CoverageTable(this.m_offsetChainContextSubst + (uint)this.GetInputCoverageOffset(i), this.m_bufTable);
				}

				// Token: 0x06001399 RID: 5017 RVA: 0x000FEAE4 File Offset: 0x000FDAE4
				public ushort GetLookaheadCoverageOffset(uint i)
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
					uint num = (uint)((ulong)(this.m_offsetChainContextSubst + 4U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)(this.InputGlyphCount * 2)) + 2UL) + i * 2U;
					return this.m_bufTable.GetUshort(num);
				}

				// Token: 0x0600139A RID: 5018 RVA: 0x000FEB54 File Offset: 0x000FDB54
				public CoverageTable GetLookaheadCoverageTable(uint i)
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
					return new CoverageTable(this.m_offsetChainContextSubst + (uint)this.GetLookaheadCoverageOffset(i), this.m_bufTable);
				}

				// Token: 0x0600139B RID: 5019 RVA: 0x000FEBA8 File Offset: 0x000FDBA8
				public Table_GSUB.ChainContextSubst.SubstLookupRecord GetSubstLookupRecord(uint i)
				{
					Table_GSUB.ChainContextSubst.SubstLookupRecord substLookupRecord;
					for (;;)
					{
						IL_0014:
						substLookupRecord = null;
						for (;;)
						{
							IL_0016:
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									return substLookupRecord;
								case 1:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0016;
									}
									if (false)
									{
									}
									if (i < (uint)this.SubstCount)
									{
										if (true)
										{
										}
										num = 2;
										continue;
									}
									return substLookupRecord;
								case 2:
								{
									uint num2 = (uint)((ulong)(this.m_offsetChainContextSubst + 4U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)(this.InputGlyphCount * 2)) + 2UL + (ulong)((long)(this.LookaheadGlyphCount * 2)) + 2UL) + i * 4U;
									substLookupRecord = new Table_GSUB.ChainContextSubst.SubstLookupRecord(num2, this.m_bufTable);
									num = 0;
									continue;
								}
								}
								goto IL_0014;
							}
						}
					}
					return substLookupRecord;
				}

				// Token: 0x1700067B RID: 1659
				// (get) Token: 0x0600139C RID: 5020 RVA: 0x000FEC68 File Offset: 0x000FDC68
				public ushort BacktrackGlyphCount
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextSubst + 2U);
					}
				}

				// Token: 0x1700067C RID: 1660
				// (get) Token: 0x0600139D RID: 5021 RVA: 0x000FECB8 File Offset: 0x000FDCB8
				public ushort InputGlyphCount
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
						uint num = this.m_offsetChainContextSubst + 4U + (uint)(this.BacktrackGlyphCount * 2);
						return this.m_bufTable.GetUshort(num);
					}
				}

				// Token: 0x1700067D RID: 1661
				// (get) Token: 0x0600139E RID: 5022 RVA: 0x000FED14 File Offset: 0x000FDD14
				public ushort LookaheadGlyphCount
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
						uint num = (uint)((ulong)(this.m_offsetChainContextSubst + 4U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)(this.InputGlyphCount * 2)));
						return this.m_bufTable.GetUshort(num);
					}
				}

				// Token: 0x1700067E RID: 1662
				// (get) Token: 0x0600139F RID: 5023 RVA: 0x000FED80 File Offset: 0x000FDD80
				public ushort SubstCount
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
						uint num = (uint)((ulong)(this.m_offsetChainContextSubst + 4U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)(this.InputGlyphCount * 2)) + 2UL + (ulong)((long)(this.LookaheadGlyphCount * 2)));
						return this.m_bufTable.GetUshort(num);
					}
				}

				// Token: 0x1700067F RID: 1663
				// (get) Token: 0x060013A0 RID: 5024 RVA: 0x000FEDF8 File Offset: 0x000FDDF8
				public ushort SubstFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextSubst);
					}
				}

				// Token: 0x0400136D RID: 4973
				protected MBOBuffer m_bufTable;

				// Token: 0x0400136E RID: 4974
				protected uint m_offsetChainContextSubst;

				// Token: 0x02000329 RID: 809
				public enum FieldOffsets
				{
					// Token: 0x04001370 RID: 4976
					BacktrackCoverageOffsets = 4,
					// Token: 0x04001371 RID: 4977
					BacktrackGlyphCount = 2,
					// Token: 0x04001372 RID: 4978
					SubstFormat = 0
				}
			}

			// Token: 0x0200032A RID: 810
			public enum FieldOffsets
			{
				// Token: 0x04001374 RID: 4980
				SubstFormat
			}

			// Token: 0x0200032B RID: 811
			public class SubstLookupRecord
			{
				// Token: 0x060013A1 RID: 5025 RVA: 0x000FEE44 File Offset: 0x000FDE44
				public SubstLookupRecord(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetSubstLookupRecord = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x17000680 RID: 1664
				// (get) Token: 0x060013A2 RID: 5026 RVA: 0x000FEE68 File Offset: 0x000FDE68
				public ushort LookupListIndex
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
						return this.m_bufTable.GetUshort(this.m_offsetSubstLookupRecord + 2U);
					}
				}

				// Token: 0x17000681 RID: 1665
				// (get) Token: 0x060013A3 RID: 5027 RVA: 0x000FEEB8 File Offset: 0x000FDEB8
				public ushort SequenceIndex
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
						return this.m_bufTable.GetUshort(this.m_offsetSubstLookupRecord);
					}
				}

				// Token: 0x04001375 RID: 4981
				protected MBOBuffer m_bufTable;

				// Token: 0x04001376 RID: 4982
				protected uint m_offsetSubstLookupRecord;

				// Token: 0x0200032C RID: 812
				public enum FieldOffsets
				{
					// Token: 0x04001378 RID: 4984
					LookupListIndex = 2,
					// Token: 0x04001379 RID: 4985
					SequenceIndex = 0
				}
			}
		}

		// Token: 0x0200032D RID: 813
		public class ContextSubst : SubTable
		{
			// Token: 0x060013A4 RID: 5028 RVA: 0x000FEF04 File Offset: 0x000FDF04
			public ContextSubst(uint offset, MBOBuffer bufTable)
				: base(offset, bufTable)
			{
				this.m_offsetContextSubst = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x060013A5 RID: 5029 RVA: 0x000FEF28 File Offset: 0x000FDF28
			public Table_GSUB.ContextSubst.ContextSubstFormat1 GetContextSubstFormat1()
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
					if (this.SubstFormat == 1)
					{
						return new Table_GSUB.ContextSubst.ContextSubstFormat1(this.m_offsetContextSubst, this.m_bufTable);
					}
					break;
				}
				throw new InvalidOperationException();
			}

			// Token: 0x060013A6 RID: 5030 RVA: 0x000FEF88 File Offset: 0x000FDF88
			public Table_GSUB.ContextSubst.ContextSubstFormat2 GetContextSubstFormat2()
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
					if (this.SubstFormat == 2)
					{
						return new Table_GSUB.ContextSubst.ContextSubstFormat2(this.m_offsetContextSubst, this.m_bufTable);
					}
					break;
				}
				throw new InvalidOperationException();
			}

			// Token: 0x060013A7 RID: 5031 RVA: 0x000FEFE8 File Offset: 0x000FDFE8
			public Table_GSUB.ContextSubst.ContextSubstFormat3 GetContextSubstFormat3()
			{
				if (this.SubstFormat == 3)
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
						return new Table_GSUB.ContextSubst.ContextSubstFormat3(this.m_offsetContextSubst, this.m_bufTable);
					}
				}
				throw new InvalidOperationException();
			}

			// Token: 0x060013A8 RID: 5032 RVA: 0x000FF048 File Offset: 0x000FE048
			public override uint GetMaxContextLength()
			{
				switch (0)
				{
				default:
				{
					uint num;
					for (;;)
					{
						num = 0U;
						int num2 = 14;
						for (;;)
						{
							uint num3;
							uint num4;
							uint num5;
							uint num6;
							switch (num2)
							{
							case 0:
							{
								Table_GSUB.ContextSubst.ContextSubstFormat1.SubRuleSet.SubRule subRuleTable;
								if ((uint)subRuleTable.GlyphCount > num)
								{
									num2 = 2;
									continue;
								}
								goto IL_01CD;
							}
							case 1:
								goto IL_00D1;
							case 2:
							{
								Table_GSUB.ContextSubst.ContextSubstFormat1.SubRuleSet.SubRule subRuleTable;
								num = (uint)subRuleTable.GlyphCount;
								num2 = 33;
								continue;
							}
							case 3:
							{
								Table_GSUB.ContextSubst.ContextSubstFormat1 contextSubstFormat = this.GetContextSubstFormat1();
								num3 = 0U;
								num2 = 30;
								continue;
							}
							case 4:
							{
								Table_GSUB.ContextSubst.ContextSubstFormat3 contextSubstFormat2;
								num = (uint)contextSubstFormat2.GlyphCount;
								num2 = 10;
								continue;
							}
							case 5:
								goto IL_0125;
							case 6:
								goto IL_0266;
							case 7:
							{
								Table_GSUB.ContextSubst.ContextSubstFormat1 contextSubstFormat;
								if (num3 >= (uint)contextSubstFormat.SubRuleSetCount)
								{
									num2 = 23;
									continue;
								}
								Table_GSUB.ContextSubst.ContextSubstFormat1.SubRuleSet subRuleSetTable = contextSubstFormat.GetSubRuleSetTable(num3);
								num2 = 29;
								continue;
							}
							case 8:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									num4 = 0U;
									num2 = 16;
									continue;
								}
								break;
							case 9:
							{
								Table_GSUB.ContextSubst.ContextSubstFormat3 contextSubstFormat2;
								if ((uint)contextSubstFormat2.GlyphCount > num)
								{
									num2 = 4;
									continue;
								}
								return num;
							}
							case 10:
								goto IL_0221;
							case 11:
								num5 = 0U;
								num2 = 6;
								continue;
							case 12:
							{
								Table_GSUB.ContextSubst.ContextSubstFormat2.SubClassSet subClassSetTable;
								if (subClassSetTable != null)
								{
									num2 = 8;
									continue;
								}
								goto IL_03CD;
							}
							case 13:
							{
								Table_GSUB.ContextSubst.ContextSubstFormat3 contextSubstFormat2 = this.GetContextSubstFormat3();
								num2 = 9;
								continue;
							}
							case 14:
								if (this.SubstFormat == 1)
								{
									num2 = 3;
									continue;
								}
								num2 = 28;
								continue;
							case 15:
							{
								Table_GSUB.ContextSubst.ContextSubstFormat2.SubClassSet subClassSetTable;
								if (num4 >= (uint)subClassSetTable.SubClassRuleCount)
								{
									num2 = 25;
									continue;
								}
								Table_GSUB.ContextSubst.ContextSubstFormat2.SubClassSet.SubClassRule subClassRuleTable = subClassSetTable.GetSubClassRuleTable(num4);
								num2 = 17;
								continue;
							}
							case 16:
								goto IL_0125;
							case 17:
							{
								if (true)
								{
								}
								Table_GSUB.ContextSubst.ContextSubstFormat2.SubClassSet.SubClassRule subClassRuleTable;
								if ((uint)subClassRuleTable.GlyphCount > num)
								{
									num2 = 34;
									continue;
								}
								goto IL_00D1;
							}
							case 18:
								goto IL_02BE;
							case 19:
								goto IL_02D3;
							case 20:
								return num;
							case 21:
								if (this.SubstFormat == 3)
								{
									num2 = 13;
									continue;
								}
								return num;
							case 22:
							{
								Table_GSUB.ContextSubst.ContextSubstFormat2 contextSubstFormat3 = this.GetContextSubstFormat2();
								num6 = 0U;
								num2 = 26;
								continue;
							}
							case 23:
								return num;
							case 24:
								goto IL_0226;
							case 25:
								goto IL_03CD;
							case 26:
								goto IL_02D3;
							case 27:
							{
								Table_GSUB.ContextSubst.ContextSubstFormat2 contextSubstFormat3;
								if (num6 >= (uint)contextSubstFormat3.SubClassSetCount)
								{
									num2 = 20;
									continue;
								}
								Table_GSUB.ContextSubst.ContextSubstFormat2.SubClassSet subClassSetTable = contextSubstFormat3.GetSubClassSetTable(num6);
								num2 = 12;
								continue;
							}
							case 28:
								if (this.SubstFormat == 2)
								{
									num2 = 22;
									continue;
								}
								num2 = 21;
								continue;
							case 29:
							{
								Table_GSUB.ContextSubst.ContextSubstFormat1.SubRuleSet subRuleSetTable;
								if (subRuleSetTable != null)
								{
									num2 = 11;
									continue;
								}
								goto IL_02BE;
							}
							case 30:
								goto IL_0226;
							case 31:
								goto IL_0266;
							case 32:
							{
								Table_GSUB.ContextSubst.ContextSubstFormat1.SubRuleSet subRuleSetTable;
								if (num5 >= (uint)subRuleSetTable.SubRuleCount)
								{
									num2 = 18;
									continue;
								}
								Table_GSUB.ContextSubst.ContextSubstFormat1.SubRuleSet.SubRule subRuleTable = subRuleSetTable.GetSubRuleTable(num5);
								num2 = 0;
								continue;
							}
							case 33:
								goto IL_01CD;
							case 34:
							{
								Table_GSUB.ContextSubst.ContextSubstFormat2.SubClassSet.SubClassRule subClassRuleTable;
								num = (uint)subClassRuleTable.GlyphCount;
								num2 = 1;
								continue;
							}
							}
							break;
							IL_00D1:
							num4 += 1U;
							num2 = 5;
							continue;
							IL_0125:
							num2 = 15;
							continue;
							IL_01CD:
							num5 += 1U;
							num2 = 31;
							continue;
							IL_0226:
							num2 = 7;
							continue;
							IL_0266:
							num2 = 32;
							continue;
							IL_02BE:
							num3 += 1U;
							num2 = 24;
							continue;
							IL_02D3:
							num2 = 27;
							continue;
							IL_03CD:
							num6 += 1U;
							num2 = 19;
						}
					}
					IL_0221:
					return num;
				}
				}
			}

			// Token: 0x17000682 RID: 1666
			// (get) Token: 0x060013A9 RID: 5033 RVA: 0x000FF43C File Offset: 0x000FE43C
			public ushort SubstFormat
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
					return this.m_bufTable.GetUshort(this.m_offsetContextSubst);
				}
			}

			// Token: 0x0400137A RID: 4986
			protected uint m_offsetContextSubst;

			// Token: 0x0200032E RID: 814
			public class ContextSubstFormat1
			{
				// Token: 0x060013AA RID: 5034 RVA: 0x000FF488 File Offset: 0x000FE488
				public ContextSubstFormat1(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetContextSubst = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x060013AB RID: 5035 RVA: 0x000FF4AC File Offset: 0x000FE4AC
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
					return (uint)(6 + this.SubRuleSetCount * 2);
				}

				// Token: 0x060013AC RID: 5036 RVA: 0x000FF4F4 File Offset: 0x000FE4F4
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
					return new CoverageTable(this.m_offsetContextSubst + (uint)this.CoverageOffset, this.m_bufTable);
				}

				// Token: 0x060013AD RID: 5037 RVA: 0x000FF548 File Offset: 0x000FE548
				public ushort GetSubRuleSetOffset(uint i)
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
					return this.m_bufTable.GetUshort(this.m_offsetContextSubst + 6U + i * 2U);
				}

				// Token: 0x060013AE RID: 5038 RVA: 0x000FF59C File Offset: 0x000FE59C
				public Table_GSUB.ContextSubst.ContextSubstFormat1.SubRuleSet GetSubRuleSetTable(uint i)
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
					return new Table_GSUB.ContextSubst.ContextSubstFormat1.SubRuleSet(this.m_offsetContextSubst + (uint)this.GetSubRuleSetOffset(i), this.m_bufTable);
				}

				// Token: 0x17000683 RID: 1667
				// (get) Token: 0x060013AF RID: 5039 RVA: 0x000FF5F0 File Offset: 0x000FE5F0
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
						return this.m_bufTable.GetUshort(this.m_offsetContextSubst + 2U);
					}
				}

				// Token: 0x17000684 RID: 1668
				// (get) Token: 0x060013B0 RID: 5040 RVA: 0x000FF640 File Offset: 0x000FE640
				public ushort SubRuleSetCount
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
						return this.m_bufTable.GetUshort(this.m_offsetContextSubst + 4U);
					}
				}

				// Token: 0x17000685 RID: 1669
				// (get) Token: 0x060013B1 RID: 5041 RVA: 0x000FF690 File Offset: 0x000FE690
				public ushort SubstFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetContextSubst);
					}
				}

				// Token: 0x0400137B RID: 4987
				protected MBOBuffer m_bufTable;

				// Token: 0x0400137C RID: 4988
				protected uint m_offsetContextSubst;

				// Token: 0x0200032F RID: 815
				public enum FieldOffsets
				{
					// Token: 0x0400137E RID: 4990
					CoverageOffset = 2,
					// Token: 0x0400137F RID: 4991
					SubRuleSetCount = 4,
					// Token: 0x04001380 RID: 4992
					SubRuleSetOffsets = 6,
					// Token: 0x04001381 RID: 4993
					SubstFormat = 0
				}

				// Token: 0x02000330 RID: 816
				public class SubRuleSet
				{
					// Token: 0x060013B2 RID: 5042 RVA: 0x000FF6DC File Offset: 0x000FE6DC
					public SubRuleSet(uint offset, MBOBuffer bufTable)
					{
						this.m_offsetSubRuleSet = offset;
						this.m_bufTable = bufTable;
					}

					// Token: 0x060013B3 RID: 5043 RVA: 0x000FF700 File Offset: 0x000FE700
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
						return (uint)(2 + this.SubRuleCount * 2);
					}

					// Token: 0x060013B4 RID: 5044 RVA: 0x000FF748 File Offset: 0x000FE748
					public ushort GetSubRuleOffset(uint i)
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
						uint num = this.m_offsetSubRuleSet + 2U + i * 2U;
						return this.m_bufTable.GetUshort(num);
					}

					// Token: 0x060013B5 RID: 5045 RVA: 0x000FF79C File Offset: 0x000FE79C
					public Table_GSUB.ContextSubst.ContextSubstFormat1.SubRuleSet.SubRule GetSubRuleTable(uint i)
					{
						Table_GSUB.ContextSubst.ContextSubstFormat1.SubRuleSet.SubRule subRule;
						for (;;)
						{
							subRule = null;
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (i < (uint)this.SubRuleCount)
									{
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											continue;
										}
										if (false)
										{
										}
										num = 1;
										continue;
									}
									return subRule;
								case 1:
									subRule = new Table_GSUB.ContextSubst.ContextSubstFormat1.SubRuleSet.SubRule(this.m_offsetSubRuleSet + (uint)this.GetSubRuleOffset(i), this.m_bufTable);
									if (true)
									{
									}
									num = 2;
									continue;
								case 2:
									return subRule;
								}
								break;
							}
						}
						return subRule;
					}

					// Token: 0x17000686 RID: 1670
					// (get) Token: 0x060013B6 RID: 5046 RVA: 0x000FF830 File Offset: 0x000FE830
					public ushort SubRuleCount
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
							return this.m_bufTable.GetUshort(this.m_offsetSubRuleSet);
						}
					}

					// Token: 0x04001382 RID: 4994
					protected MBOBuffer m_bufTable;

					// Token: 0x04001383 RID: 4995
					protected uint m_offsetSubRuleSet;

					// Token: 0x02000331 RID: 817
					public enum FieldOffsets
					{
						// Token: 0x04001385 RID: 4997
						SubRuleCount,
						// Token: 0x04001386 RID: 4998
						SubRuleOffsets = 2
					}

					// Token: 0x02000332 RID: 818
					public class SubRule
					{
						// Token: 0x060013B7 RID: 5047 RVA: 0x000FF87C File Offset: 0x000FE87C
						public SubRule(uint offset, MBOBuffer bufTable)
						{
							this.m_offsetSubRule = offset;
							this.m_bufTable = bufTable;
						}

						// Token: 0x060013B8 RID: 5048 RVA: 0x000FF8A0 File Offset: 0x000FE8A0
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
							return (uint)(4 + (this.GlyphCount - 1) * 2);
						}

						// Token: 0x060013B9 RID: 5049 RVA: 0x000FF8E8 File Offset: 0x000FE8E8
						public ushort GetInputGlyphID(uint i)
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
							uint num = this.m_offsetSubRule + 4U + i * 2U;
							return this.m_bufTable.GetUshort(num);
						}

						// Token: 0x060013BA RID: 5050 RVA: 0x000FF93C File Offset: 0x000FE93C
						public Table_GSUB.ContextSubst.SubstLookupRecord GetSubstLookupRecord(uint i)
						{
							Table_GSUB.ContextSubst.SubstLookupRecord substLookupRecord;
							for (;;)
							{
								substLookupRecord = null;
								int num = 0;
								for (;;)
								{
									switch (num)
									{
									case 0:
										if (i < (uint)this.SubstCount)
										{
											num = 2;
											continue;
										}
										return substLookupRecord;
									case 1:
										goto IL_005E;
									case 2:
									{
										uint num2 = this.m_offsetSubRule + 4U + (uint)((this.GlyphCount - 1) * 2) + i * 4U;
										substLookupRecord = new Table_GSUB.ContextSubst.SubstLookupRecord(num2, this.m_bufTable);
										num = 1;
										continue;
									}
									}
									break;
								}
							}
							IL_005E:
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
							return substLookupRecord;
						}

						// Token: 0x17000687 RID: 1671
						// (get) Token: 0x060013BB RID: 5051 RVA: 0x000FF9D8 File Offset: 0x000FE9D8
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
								return this.m_bufTable.GetUshort(this.m_offsetSubRule);
							}
						}

						// Token: 0x17000688 RID: 1672
						// (get) Token: 0x060013BC RID: 5052 RVA: 0x000FFA24 File Offset: 0x000FEA24
						public ushort SubstCount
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
								return this.m_bufTable.GetUshort(this.m_offsetSubRule + 2U);
							}
						}

						// Token: 0x04001387 RID: 4999
						protected MBOBuffer m_bufTable;

						// Token: 0x04001388 RID: 5000
						protected uint m_offsetSubRule;

						// Token: 0x02000333 RID: 819
						public enum FieldOffsets
						{
							// Token: 0x0400138A RID: 5002
							GlyphCount,
							// Token: 0x0400138B RID: 5003
							InputGlyphIds = 4,
							// Token: 0x0400138C RID: 5004
							SubstCount = 2
						}
					}
				}
			}

			// Token: 0x02000334 RID: 820
			public class ContextSubstFormat2
			{
				// Token: 0x060013BD RID: 5053 RVA: 0x000FFA74 File Offset: 0x000FEA74
				public ContextSubstFormat2(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetContextSubst = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x060013BE RID: 5054 RVA: 0x000FFA98 File Offset: 0x000FEA98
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
					return (uint)(8 + this.SubClassSetCount * 2);
				}

				// Token: 0x060013BF RID: 5055 RVA: 0x000FFAE0 File Offset: 0x000FEAE0
				public ClassDefTable GetClassDefTable()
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
					return new ClassDefTable(this.m_offsetContextSubst + (uint)this.ClassDefOffset, this.m_bufTable);
				}

				// Token: 0x060013C0 RID: 5056 RVA: 0x000FFB34 File Offset: 0x000FEB34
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
					return new CoverageTable(this.m_offsetContextSubst + (uint)this.CoverageOffset, this.m_bufTable);
				}

				// Token: 0x060013C1 RID: 5057 RVA: 0x000FFB88 File Offset: 0x000FEB88
				public ushort GetSubClassSetOffset(uint i)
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
					uint num = this.m_offsetContextSubst + 8U + i * 2U;
					return this.m_bufTable.GetUshort(num);
				}

				// Token: 0x060013C2 RID: 5058 RVA: 0x000FFBDC File Offset: 0x000FEBDC
				public Table_GSUB.ContextSubst.ContextSubstFormat2.SubClassSet GetSubClassSetTable(uint i)
				{
					Table_GSUB.ContextSubst.ContextSubstFormat2.SubClassSet subClassSet;
					for (;;)
					{
						IL_0014:
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0043:
							num = 1;
							break;
						default:
							if (false)
							{
							}
							subClassSet = null;
							num = 0;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_003A;
							case 1:
								if (true)
								{
								}
								subClassSet = new Table_GSUB.ContextSubst.ContextSubstFormat2.SubClassSet(this.m_offsetContextSubst + (uint)this.GetSubClassSetOffset(i), this.m_bufTable);
								num = 2;
								continue;
							case 2:
								return subClassSet;
							}
							goto IL_0014;
						}
						IL_003A:
						if (this.GetSubClassSetOffset(i) != 0)
						{
							goto IL_0043;
						}
						break;
					}
					return subClassSet;
				}

				// Token: 0x17000689 RID: 1673
				// (get) Token: 0x060013C3 RID: 5059 RVA: 0x000FFC70 File Offset: 0x000FEC70
				public ushort ClassDefOffset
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
						return this.m_bufTable.GetUshort(this.m_offsetContextSubst + 4U);
					}
				}

				// Token: 0x1700068A RID: 1674
				// (get) Token: 0x060013C4 RID: 5060 RVA: 0x000FFCC0 File Offset: 0x000FECC0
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
						return this.m_bufTable.GetUshort(this.m_offsetContextSubst + 2U);
					}
				}

				// Token: 0x1700068B RID: 1675
				// (get) Token: 0x060013C5 RID: 5061 RVA: 0x000FFD10 File Offset: 0x000FED10
				public ushort SubClassSetCount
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
						return this.m_bufTable.GetUshort(this.m_offsetContextSubst + 6U);
					}
				}

				// Token: 0x1700068C RID: 1676
				// (get) Token: 0x060013C6 RID: 5062 RVA: 0x000FFD60 File Offset: 0x000FED60
				public ushort SubstFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetContextSubst);
					}
				}

				// Token: 0x0400138D RID: 5005
				protected MBOBuffer m_bufTable;

				// Token: 0x0400138E RID: 5006
				protected uint m_offsetContextSubst;

				// Token: 0x02000335 RID: 821
				public enum FieldOffsets
				{
					// Token: 0x04001390 RID: 5008
					ClassDefOffset = 4,
					// Token: 0x04001391 RID: 5009
					CoverageOffset = 2,
					// Token: 0x04001392 RID: 5010
					SubClassSetCount = 6,
					// Token: 0x04001393 RID: 5011
					SubClassSetOffsets = 8,
					// Token: 0x04001394 RID: 5012
					SubstFormat = 0
				}

				// Token: 0x02000336 RID: 822
				public class SubClassSet
				{
					// Token: 0x060013C7 RID: 5063 RVA: 0x000FFDAC File Offset: 0x000FEDAC
					public SubClassSet(uint offset, MBOBuffer bufTable)
					{
						this.m_offsetSubClassSet = offset;
						this.m_bufTable = bufTable;
					}

					// Token: 0x060013C8 RID: 5064 RVA: 0x000FFDD0 File Offset: 0x000FEDD0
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
						return (uint)(2 + this.SubClassRuleCount * 2);
					}

					// Token: 0x060013C9 RID: 5065 RVA: 0x000FFE18 File Offset: 0x000FEE18
					public ushort GetSubClassRuleOffset(uint i)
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
						uint num = this.m_offsetSubClassSet + 2U + i * 2U;
						return this.m_bufTable.GetUshort(num);
					}

					// Token: 0x060013CA RID: 5066 RVA: 0x000FFE6C File Offset: 0x000FEE6C
					public Table_GSUB.ContextSubst.ContextSubstFormat2.SubClassSet.SubClassRule GetSubClassRuleTable(uint i)
					{
						Table_GSUB.ContextSubst.ContextSubstFormat2.SubClassSet.SubClassRule subClassRule;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0057:
							subClassRule = new Table_GSUB.ContextSubst.ContextSubstFormat2.SubClassSet.SubClassRule(this.m_offsetSubClassSet + (uint)this.GetSubClassRuleOffset(i), this.m_bufTable);
							if (true)
							{
							}
							num = 1;
							break;
						case 1:
							goto IL_0020;
						default:
							goto IL_0020;
						}
						for (;;)
						{
							IL_0028:
							switch (num)
							{
							case 0:
								goto IL_0055;
							case 1:
								return subClassRule;
							case 2:
								if (i < (uint)this.SubClassRuleCount)
								{
									num = 0;
									continue;
								}
								return subClassRule;
							}
							goto IL_003A;
						}
						IL_0055:
						goto IL_0057;
						IL_0020:
						if (false)
						{
						}
						IL_003A:
						subClassRule = null;
						num = 2;
						goto IL_0028;
					}

					// Token: 0x1700068D RID: 1677
					// (get) Token: 0x060013CB RID: 5067 RVA: 0x000FFF00 File Offset: 0x000FEF00
					public ushort SubClassRuleCount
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
							return this.m_bufTable.GetUshort(this.m_offsetSubClassSet);
						}
					}

					// Token: 0x04001395 RID: 5013
					protected MBOBuffer m_bufTable;

					// Token: 0x04001396 RID: 5014
					protected uint m_offsetSubClassSet;

					// Token: 0x02000337 RID: 823
					public enum FieldOffsets
					{
						// Token: 0x04001398 RID: 5016
						SubClassRuleCount,
						// Token: 0x04001399 RID: 5017
						SubClassRuleOffsets = 2
					}

					// Token: 0x02000338 RID: 824
					public class SubClassRule
					{
						// Token: 0x060013CC RID: 5068 RVA: 0x000FFF4C File Offset: 0x000FEF4C
						public SubClassRule(uint offset, MBOBuffer bufTable)
						{
							this.m_offsetSubClassRule = offset;
							this.m_bufTable = bufTable;
						}

						// Token: 0x060013CD RID: 5069 RVA: 0x000FFF70 File Offset: 0x000FEF70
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
							return (uint)(4 + (this.GlyphCount - 1) * 2 + this.SubstCount * 4);
						}

						// Token: 0x060013CE RID: 5070 RVA: 0x000FFFC0 File Offset: 0x000FEFC0
						public ushort GetClass(uint i)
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
							uint num = this.m_offsetSubClassRule + 4U + i * 2U;
							return this.m_bufTable.GetUshort(num);
						}

						// Token: 0x060013CF RID: 5071 RVA: 0x00100014 File Offset: 0x000FF014
						public Table_GSUB.ContextSubst.SubstLookupRecord GetSubstLookupRecord(uint i)
						{
							Table_GSUB.ContextSubst.SubstLookupRecord substLookupRecord;
							for (;;)
							{
								for (;;)
								{
									substLookupRecord = null;
									int num = 1;
									for (;;)
									{
										switch (num)
										{
										case 0:
											goto IL_0068;
										case 1:
											if (i < (uint)this.SubstCount)
											{
												num = 2;
												continue;
											}
											return substLookupRecord;
										case 2:
										{
											uint num2 = this.m_offsetSubClassRule + 4U + (uint)((this.GlyphCount - 1) * 2) + i * 4U;
											substLookupRecord = new Table_GSUB.ContextSubst.SubstLookupRecord(num2, this.m_bufTable);
											num = 0;
											continue;
										}
										}
										break;
									}
								}
								IL_0068:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									goto IL_007E;
								}
							}
							IL_007E:
							if (true)
							{
							}
							if (false)
							{
							}
							return substLookupRecord;
						}

						// Token: 0x1700068E RID: 1678
						// (get) Token: 0x060013D0 RID: 5072 RVA: 0x001000B0 File Offset: 0x000FF0B0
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
								return this.m_bufTable.GetUshort(this.m_offsetSubClassRule);
							}
						}

						// Token: 0x1700068F RID: 1679
						// (get) Token: 0x060013D1 RID: 5073 RVA: 0x001000FC File Offset: 0x000FF0FC
						public ushort SubstCount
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
								return this.m_bufTable.GetUshort(this.m_offsetSubClassRule + 2U);
							}
						}

						// Token: 0x0400139A RID: 5018
						protected MBOBuffer m_bufTable;

						// Token: 0x0400139B RID: 5019
						protected uint m_offsetSubClassRule;

						// Token: 0x02000339 RID: 825
						public enum FieldOffsets
						{
							// Token: 0x0400139D RID: 5021
							ClassArray = 4,
							// Token: 0x0400139E RID: 5022
							GlyphCount = 0,
							// Token: 0x0400139F RID: 5023
							SubstCount = 2
						}
					}
				}
			}

			// Token: 0x0200033A RID: 826
			public class ContextSubstFormat3
			{
				// Token: 0x060013D2 RID: 5074 RVA: 0x0010014C File Offset: 0x000FF14C
				public ContextSubstFormat3(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetContextSubst = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x060013D3 RID: 5075 RVA: 0x00100170 File Offset: 0x000FF170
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
					return (uint)(6 + this.GlyphCount * 2 + this.SubstCount * 4);
				}

				// Token: 0x060013D4 RID: 5076 RVA: 0x001001C0 File Offset: 0x000FF1C0
				public ushort GetCoverageOffset(uint i)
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
					uint num = this.m_offsetContextSubst + 6U + i * 2U;
					return this.m_bufTable.GetUshort(num);
				}

				// Token: 0x060013D5 RID: 5077 RVA: 0x00100214 File Offset: 0x000FF214
				public CoverageTable GetCoverageTable(uint i)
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
					return new CoverageTable(this.m_offsetContextSubst + (uint)this.GetCoverageOffset(i), this.m_bufTable);
				}

				// Token: 0x060013D6 RID: 5078 RVA: 0x00100268 File Offset: 0x000FF268
				public Table_GSUB.ContextSubst.SubstLookupRecord GetSubstLookupRecord(uint i)
				{
					Table_GSUB.ContextSubst.SubstLookupRecord substLookupRecord;
					for (;;)
					{
						IL_0014:
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0043:
							num = 0;
							break;
						default:
							if (false)
							{
							}
							substLookupRecord = null;
							num = 2;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
							{
								uint num2 = this.m_offsetContextSubst + 6U + (uint)(this.GlyphCount * 2) + i * 4U;
								substLookupRecord = new Table_GSUB.ContextSubst.SubstLookupRecord(num2, this.m_bufTable);
								if (true)
								{
								}
								num = 1;
								continue;
							}
							case 1:
								return substLookupRecord;
							case 2:
								goto IL_003A;
							}
							goto IL_0014;
						}
						IL_003A:
						if (i < (uint)this.SubstCount)
						{
							goto IL_0043;
						}
						break;
					}
					return substLookupRecord;
				}

				// Token: 0x17000690 RID: 1680
				// (get) Token: 0x060013D7 RID: 5079 RVA: 0x00100308 File Offset: 0x000FF308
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
						return this.m_bufTable.GetUshort(this.m_offsetContextSubst + 2U);
					}
				}

				// Token: 0x17000691 RID: 1681
				// (get) Token: 0x060013D8 RID: 5080 RVA: 0x00100358 File Offset: 0x000FF358
				public ushort SubstCount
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
						return this.m_bufTable.GetUshort(this.m_offsetContextSubst + 4U);
					}
				}

				// Token: 0x17000692 RID: 1682
				// (get) Token: 0x060013D9 RID: 5081 RVA: 0x001003A8 File Offset: 0x000FF3A8
				public ushort SubstFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetContextSubst);
					}
				}

				// Token: 0x040013A0 RID: 5024
				protected MBOBuffer m_bufTable;

				// Token: 0x040013A1 RID: 5025
				protected uint m_offsetContextSubst;

				// Token: 0x0200033B RID: 827
				public enum FieldOffsets
				{
					// Token: 0x040013A3 RID: 5027
					CoverageOffsets = 6,
					// Token: 0x040013A4 RID: 5028
					GlyphCount = 2,
					// Token: 0x040013A5 RID: 5029
					SubstCount = 4,
					// Token: 0x040013A6 RID: 5030
					SubstFormat = 0
				}
			}

			// Token: 0x0200033C RID: 828
			public enum FieldOffsets
			{
				// Token: 0x040013A8 RID: 5032
				SubstFormat
			}

			// Token: 0x0200033D RID: 829
			public class SubstLookupRecord
			{
				// Token: 0x060013DA RID: 5082 RVA: 0x001003F4 File Offset: 0x000FF3F4
				public SubstLookupRecord(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetSubstLookupRecord = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x17000693 RID: 1683
				// (get) Token: 0x060013DB RID: 5083 RVA: 0x00100418 File Offset: 0x000FF418
				public ushort LookupListIndex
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
						return this.m_bufTable.GetUshort(this.m_offsetSubstLookupRecord + 2U);
					}
				}

				// Token: 0x17000694 RID: 1684
				// (get) Token: 0x060013DC RID: 5084 RVA: 0x00100468 File Offset: 0x000FF468
				public ushort SequenceIndex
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
						return this.m_bufTable.GetUshort(this.m_offsetSubstLookupRecord);
					}
				}

				// Token: 0x040013A9 RID: 5033
				protected MBOBuffer m_bufTable;

				// Token: 0x040013AA RID: 5034
				protected uint m_offsetSubstLookupRecord;

				// Token: 0x0200033E RID: 830
				public enum FieldOffsets
				{
					// Token: 0x040013AC RID: 5036
					LookupListIndex = 2,
					// Token: 0x040013AD RID: 5037
					SequenceIndex = 0
				}
			}
		}

		// Token: 0x0200033F RID: 831
		public class ExtensionSubst : SubTable
		{
			// Token: 0x060013DD RID: 5085 RVA: 0x001004B4 File Offset: 0x000FF4B4
			public ExtensionSubst(uint offset, MBOBuffer bufTable)
				: base(offset, bufTable)
			{
				this.m_offsetExtensionSubst = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x060013DE RID: 5086 RVA: 0x001004D8 File Offset: 0x000FF4D8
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
				return 8U;
			}

			// Token: 0x060013DF RID: 5087 RVA: 0x00100514 File Offset: 0x000FF514
			public override uint GetMaxContextLength()
			{
				uint num;
				for (;;)
				{
					num = 0U;
					SubTable subTable = null;
					ushort extensionLookupType = this.ExtensionLookupType;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00F5;
						case 1:
							num2 = 6;
							continue;
						case 2:
							if (subTable != null)
							{
								num2 = 7;
								continue;
							}
							return num;
						case 3:
							switch (extensionLookupType)
							{
							case 1:
								subTable = new Table_GSUB.SingleSubst(this.m_offsetExtensionSubst + this.ExtensionOffset, this.m_bufTable);
								num2 = 8;
								continue;
							case 2:
								subTable = new Table_GSUB.MultipleSubst(this.m_offsetExtensionSubst + this.ExtensionOffset, this.m_bufTable);
								num2 = 0;
								continue;
							case 3:
								subTable = new Table_GSUB.AlternateSubst(this.m_offsetExtensionSubst + this.ExtensionOffset, this.m_bufTable);
								num2 = 11;
								continue;
							case 4:
								subTable = new Table_GSUB.LigatureSubst(this.m_offsetExtensionSubst + this.ExtensionOffset, this.m_bufTable);
								if (true)
								{
								}
								num2 = 10;
								continue;
							case 5:
								subTable = new Table_GSUB.ContextSubst(this.m_offsetExtensionSubst + this.ExtensionOffset, this.m_bufTable);
								num2 = 5;
								continue;
							case 6:
								subTable = new Table_GSUB.ChainContextSubst(this.m_offsetExtensionSubst + this.ExtensionOffset, this.m_bufTable);
								num2 = 4;
								continue;
							default:
								num2 = 1;
								continue;
							}
							break;
						case 4:
							goto IL_00F5;
						case 5:
							goto IL_00F5;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								goto IL_00F5;
							}
							break;
						case 7:
							num = subTable.GetMaxContextLength();
							num2 = 9;
							continue;
						case 8:
							goto IL_00F5;
						case 9:
							return num;
						case 10:
							goto IL_00F5;
						case 11:
							goto IL_00F5;
						}
						break;
						IL_00F5:
						num2 = 2;
					}
				}
				return num;
			}

			// Token: 0x17000695 RID: 1685
			// (get) Token: 0x060013E0 RID: 5088 RVA: 0x001006F8 File Offset: 0x000FF6F8
			public ushort ExtensionLookupType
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
					return this.m_bufTable.GetUshort(this.m_offsetExtensionSubst + 2U);
				}
			}

			// Token: 0x17000696 RID: 1686
			// (get) Token: 0x060013E1 RID: 5089 RVA: 0x00100748 File Offset: 0x000FF748
			public uint ExtensionOffset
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
					return this.m_bufTable.GetUint(this.m_offsetExtensionSubst + 4U);
				}
			}

			// Token: 0x17000697 RID: 1687
			// (get) Token: 0x060013E2 RID: 5090 RVA: 0x00100798 File Offset: 0x000FF798
			public ushort SubstFormat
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
					return this.m_bufTable.GetUshort(this.m_offsetExtensionSubst);
				}
			}

			// Token: 0x040013AE RID: 5038
			protected uint m_offsetExtensionSubst;

			// Token: 0x02000340 RID: 832
			public enum FieldOffsets
			{
				// Token: 0x040013B0 RID: 5040
				ExtensionLookupType = 2,
				// Token: 0x040013B1 RID: 5041
				ExtensionOffset = 4,
				// Token: 0x040013B2 RID: 5042
				SubstFormat = 0
			}
		}

		// Token: 0x02000341 RID: 833
		public enum FieldOffsets
		{
			// Token: 0x040013B4 RID: 5044
			FeatureListOffset = 6,
			// Token: 0x040013B5 RID: 5045
			LookupListOffset = 8,
			// Token: 0x040013B6 RID: 5046
			ScriptListOffset = 4,
			// Token: 0x040013B7 RID: 5047
			Version = 0
		}

		// Token: 0x02000342 RID: 834
		public class GSUB_cache : OpenTypeTable.DataCache
		{
			// Token: 0x060013E3 RID: 5091 RVA: 0x001007E4 File Offset: 0x000FF7E4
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

		// Token: 0x02000343 RID: 835
		public class LigatureSubst : SubTable
		{
			// Token: 0x060013E5 RID: 5093 RVA: 0x00100834 File Offset: 0x000FF834
			public LigatureSubst(uint offset, MBOBuffer bufTable)
				: base(offset, bufTable)
			{
				this.m_offsetLigatureSubst = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x060013E6 RID: 5094 RVA: 0x00100858 File Offset: 0x000FF858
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
				return (uint)(6 + this.LigSetCount * 2);
			}

			// Token: 0x060013E7 RID: 5095 RVA: 0x001008A0 File Offset: 0x000FF8A0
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
				return new CoverageTable(this.m_offsetLigatureSubst + (uint)this.CoverageOffset, this.m_bufTable);
			}

			// Token: 0x060013E8 RID: 5096 RVA: 0x001008F4 File Offset: 0x000FF8F4
			public ushort GetLigatureSetOffset(uint i)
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
				uint num = this.m_offsetLigatureSubst + 6U + i * 2U;
				return this.m_bufTable.GetUshort(num);
			}

			// Token: 0x060013E9 RID: 5097 RVA: 0x00100948 File Offset: 0x000FF948
			public Table_GSUB.LigatureSubst.LigatureSet GetLigatureSetTable(uint i)
			{
				Table_GSUB.LigatureSubst.LigatureSet ligatureSet;
				for (;;)
				{
					IL_0014:
					ligatureSet = null;
					for (;;)
					{
						IL_0016:
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								ligatureSet = new Table_GSUB.LigatureSubst.LigatureSet(this.m_offsetLigatureSubst + (uint)this.GetLigatureSetOffset(i), this.m_bufTable);
								if (true)
								{
								}
								num = 1;
								continue;
							case 1:
								return ligatureSet;
							case 2:
								if (i >= (uint)this.LigSetCount)
								{
									return ligatureSet;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0016;
								default:
									if (false)
									{
									}
									num = 0;
									continue;
								}
								break;
							}
							goto IL_0014;
						}
					}
				}
				return ligatureSet;
			}

			// Token: 0x060013EA RID: 5098 RVA: 0x001009DC File Offset: 0x000FF9DC
			public override uint GetMaxContextLength()
			{
				switch (0)
				{
				default:
				{
					uint num;
					for (;;)
					{
						num = 0U;
						uint num2 = 0U;
						int num3 = 8;
						for (;;)
						{
							uint num4;
							switch (num3)
							{
							case 0:
							{
								if (num2 >= (uint)this.LigSetCount)
								{
									if (true)
									{
									}
									num3 = 10;
									continue;
								}
								Table_GSUB.LigatureSubst.LigatureSet ligatureSetTable = this.GetLigatureSetTable(num2);
								num4 = 0U;
								num3 = 4;
								continue;
							}
							case 1:
							{
								Table_GSUB.LigatureSubst.LigatureSet ligatureSetTable;
								if (num4 >= (uint)ligatureSetTable.LigatureCount)
								{
									num3 = 6;
									continue;
								}
								Table_GSUB.LigatureSubst.LigatureSet.Ligature ligatureTable = ligatureSetTable.GetLigatureTable(num4);
								num3 = 9;
								continue;
							}
							case 2:
								goto IL_0072;
							case 3:
							{
								Table_GSUB.LigatureSubst.LigatureSet.Ligature ligatureTable;
								num = (uint)ligatureTable.CompCount;
								num3 = 2;
								continue;
							}
							case 4:
								IL_010B:
								goto IL_0052;
							case 5:
								goto IL_0052;
							case 6:
								num2 += 1U;
								num3 = 7;
								continue;
							case 7:
								goto IL_00AE;
							case 8:
								goto IL_00AE;
							case 9:
							{
								Table_GSUB.LigatureSubst.LigatureSet.Ligature ligatureTable;
								if ((uint)ligatureTable.CompCount > num)
								{
									num3 = 3;
									continue;
								}
								goto IL_0072;
							}
							case 10:
								return num;
							}
							break;
							IL_0052:
							num3 = 1;
							continue;
							IL_0072:
							num4 += 1U;
							num3 = 5;
							continue;
							IL_00AE:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_010B;
							default:
								if (false)
								{
								}
								num3 = 0;
								break;
							}
						}
					}
					return num;
				}
				}
			}

			// Token: 0x17000698 RID: 1688
			// (get) Token: 0x060013EB RID: 5099 RVA: 0x00100B30 File Offset: 0x000FFB30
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
					return this.m_bufTable.GetUshort(this.m_offsetLigatureSubst + 2U);
				}
			}

			// Token: 0x17000699 RID: 1689
			// (get) Token: 0x060013EC RID: 5100 RVA: 0x00100B80 File Offset: 0x000FFB80
			public ushort LigSetCount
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
					return this.m_bufTable.GetUshort(this.m_offsetLigatureSubst + 4U);
				}
			}

			// Token: 0x1700069A RID: 1690
			// (get) Token: 0x060013ED RID: 5101 RVA: 0x00100BD0 File Offset: 0x000FFBD0
			public ushort SubstFormat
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
					return this.m_bufTable.GetUshort(this.m_offsetLigatureSubst);
				}
			}

			// Token: 0x040013B8 RID: 5048
			protected uint m_offsetLigatureSubst;

			// Token: 0x02000344 RID: 836
			public enum FieldOffsets
			{
				// Token: 0x040013BA RID: 5050
				CoverageOffset = 2,
				// Token: 0x040013BB RID: 5051
				LigatureSetOffsets = 6,
				// Token: 0x040013BC RID: 5052
				LigSetCount = 4,
				// Token: 0x040013BD RID: 5053
				SubstFormat = 0
			}

			// Token: 0x02000345 RID: 837
			public class LigatureSet
			{
				// Token: 0x060013EE RID: 5102 RVA: 0x00100C1C File Offset: 0x000FFC1C
				public LigatureSet(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetLigatureSet = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x060013EF RID: 5103 RVA: 0x00100C40 File Offset: 0x000FFC40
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
					return (uint)(2 + this.LigatureCount * 2);
				}

				// Token: 0x060013F0 RID: 5104 RVA: 0x00100C88 File Offset: 0x000FFC88
				public ushort GetLigatureOffset(uint i)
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
					uint num = this.m_offsetLigatureSet + 2U + i * 2U;
					return this.m_bufTable.GetUshort(num);
				}

				// Token: 0x060013F1 RID: 5105 RVA: 0x00100CDC File Offset: 0x000FFCDC
				public Table_GSUB.LigatureSubst.LigatureSet.Ligature GetLigatureTable(uint i)
				{
					Table_GSUB.LigatureSubst.LigatureSet.Ligature ligature;
					for (;;)
					{
						for (;;)
						{
							ligature = null;
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (i < (uint)this.LigatureCount)
									{
										num = 1;
										continue;
									}
									goto IL_005F;
								case 1:
									ligature = new Table_GSUB.LigatureSubst.LigatureSet.Ligature(this.m_offsetLigatureSet + (uint)this.GetLigatureOffset(i), this.m_bufTable);
									num = 2;
									continue;
								case 2:
									goto IL_005D;
								}
								break;
							}
						}
						IL_005F:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_0075;
						}
						IL_005D:
						goto IL_005F;
					}
					IL_0075:
					if (true)
					{
					}
					if (false)
					{
					}
					return ligature;
				}

				// Token: 0x1700069B RID: 1691
				// (get) Token: 0x060013F2 RID: 5106 RVA: 0x00100D70 File Offset: 0x000FFD70
				public ushort LigatureCount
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
						return this.m_bufTable.GetUshort(this.m_offsetLigatureSet);
					}
				}

				// Token: 0x040013BE RID: 5054
				protected MBOBuffer m_bufTable;

				// Token: 0x040013BF RID: 5055
				protected uint m_offsetLigatureSet;

				// Token: 0x02000346 RID: 838
				public enum FieldOffsets
				{
					// Token: 0x040013C1 RID: 5057
					LigatureCount,
					// Token: 0x040013C2 RID: 5058
					LigatureOffsets = 2
				}

				// Token: 0x02000347 RID: 839
				public class Ligature
				{
					// Token: 0x060013F3 RID: 5107 RVA: 0x00100DBC File Offset: 0x000FFDBC
					public Ligature(uint offset, MBOBuffer bufTable)
					{
						this.m_offsetLigature = offset;
						this.m_bufTable = bufTable;
					}

					// Token: 0x060013F4 RID: 5108 RVA: 0x00100DE0 File Offset: 0x000FFDE0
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
						return (uint)(4 + (this.CompCount - 1) * 2);
					}

					// Token: 0x060013F5 RID: 5109 RVA: 0x00100E28 File Offset: 0x000FFE28
					public ushort GetComponentGlyphID(uint i)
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
						uint num = this.m_offsetLigature + 4U + i * 2U;
						return this.m_bufTable.GetUshort(num);
					}

					// Token: 0x1700069C RID: 1692
					// (get) Token: 0x060013F6 RID: 5110 RVA: 0x00100E7C File Offset: 0x000FFE7C
					public ushort CompCount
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
							return this.m_bufTable.GetUshort(this.m_offsetLigature + 2U);
						}
					}

					// Token: 0x1700069D RID: 1693
					// (get) Token: 0x060013F7 RID: 5111 RVA: 0x00100ECC File Offset: 0x000FFECC
					public ushort LigGlyph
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
							return this.m_bufTable.GetUshort(this.m_offsetLigature);
						}
					}

					// Token: 0x040013C3 RID: 5059
					protected MBOBuffer m_bufTable;

					// Token: 0x040013C4 RID: 5060
					protected uint m_offsetLigature;

					// Token: 0x02000348 RID: 840
					public enum FieldOffsets
					{
						// Token: 0x040013C6 RID: 5062
						CompCount = 2,
						// Token: 0x040013C7 RID: 5063
						ComponentGlyphIDs = 4,
						// Token: 0x040013C8 RID: 5064
						LigGlyph = 0
					}
				}
			}
		}

		// Token: 0x02000349 RID: 841
		public class MultipleSubst : SubTable
		{
			// Token: 0x060013F8 RID: 5112 RVA: 0x00100F18 File Offset: 0x000FFF18
			public MultipleSubst(uint offset, MBOBuffer bufTable)
				: base(offset, bufTable)
			{
				this.m_offsetMultipleSubst = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x060013F9 RID: 5113 RVA: 0x00100F3C File Offset: 0x000FFF3C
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
				return (uint)(6 + this.SequenceCount * 2);
			}

			// Token: 0x060013FA RID: 5114 RVA: 0x00100F84 File Offset: 0x000FFF84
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
				return new CoverageTable(this.m_offsetMultipleSubst + (uint)this.CoverageOffset, this.m_bufTable);
			}

			// Token: 0x060013FB RID: 5115 RVA: 0x00100FD8 File Offset: 0x000FFFD8
			public override uint GetMaxContextLength()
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
				return 1U;
			}

			// Token: 0x060013FC RID: 5116 RVA: 0x00101014 File Offset: 0x00100014
			public ushort GetSequenceOffset(uint i)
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
				uint num = this.m_offsetMultipleSubst + 6U + i * 2U;
				return this.m_bufTable.GetUshort(num);
			}

			// Token: 0x060013FD RID: 5117 RVA: 0x00101068 File Offset: 0x00100068
			public Table_GSUB.MultipleSubst.SequenceTable GetSequenceTable(uint i)
			{
				Table_GSUB.MultipleSubst.SequenceTable sequenceTable;
				for (;;)
				{
					sequenceTable = null;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (true)
							{
							}
							sequenceTable = new Table_GSUB.MultipleSubst.SequenceTable(this.m_offsetMultipleSubst + (uint)this.GetSequenceOffset(i), this.m_bufTable);
							num = 2;
							continue;
						case 1:
							if (i >= (uint)this.SequenceCount)
							{
								return sequenceTable;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return sequenceTable;
							default:
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						case 2:
							return sequenceTable;
						}
						break;
					}
				}
				return sequenceTable;
			}

			// Token: 0x1700069E RID: 1694
			// (get) Token: 0x060013FE RID: 5118 RVA: 0x001010FC File Offset: 0x001000FC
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
					return this.m_bufTable.GetUshort(this.m_offsetMultipleSubst + 2U);
				}
			}

			// Token: 0x1700069F RID: 1695
			// (get) Token: 0x060013FF RID: 5119 RVA: 0x0010114C File Offset: 0x0010014C
			public ushort SequenceCount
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
					return this.m_bufTable.GetUshort(this.m_offsetMultipleSubst + 4U);
				}
			}

			// Token: 0x170006A0 RID: 1696
			// (get) Token: 0x06001400 RID: 5120 RVA: 0x0010119C File Offset: 0x0010019C
			public ushort SubstFormat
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
					return this.m_bufTable.GetUshort(this.m_offsetMultipleSubst);
				}
			}

			// Token: 0x040013C9 RID: 5065
			protected uint m_offsetMultipleSubst;

			// Token: 0x0200034A RID: 842
			public enum FieldOffsets
			{
				// Token: 0x040013CB RID: 5067
				CoverageOffset = 2,
				// Token: 0x040013CC RID: 5068
				SequenceCount = 4,
				// Token: 0x040013CD RID: 5069
				SequenceOffsets = 6,
				// Token: 0x040013CE RID: 5070
				SubstFormat = 0
			}

			// Token: 0x0200034B RID: 843
			public class SequenceTable
			{
				// Token: 0x06001401 RID: 5121 RVA: 0x001011E8 File Offset: 0x001001E8
				public SequenceTable(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetSequence = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x06001402 RID: 5122 RVA: 0x0010120C File Offset: 0x0010020C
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

				// Token: 0x06001403 RID: 5123 RVA: 0x00101254 File Offset: 0x00100254
				public ushort GetSubstituteGlyphID(uint i)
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
					uint num = this.m_offsetSequence + 2U + i * 2U;
					return this.m_bufTable.GetUshort(num);
				}

				// Token: 0x170006A1 RID: 1697
				// (get) Token: 0x06001404 RID: 5124 RVA: 0x001012A8 File Offset: 0x001002A8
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
						return this.m_bufTable.GetUshort(this.m_offsetSequence);
					}
				}

				// Token: 0x040013CF RID: 5071
				protected MBOBuffer m_bufTable;

				// Token: 0x040013D0 RID: 5072
				protected uint m_offsetSequence;

				// Token: 0x0200034C RID: 844
				public enum FieldOffsets
				{
					// Token: 0x040013D2 RID: 5074
					GlyphCount,
					// Token: 0x040013D3 RID: 5075
					SubstituteGlyphIDs = 2
				}
			}
		}

		// Token: 0x0200034D RID: 845
		public class ReverseChainSubst : SubTable
		{
			// Token: 0x06001405 RID: 5125 RVA: 0x001012F4 File Offset: 0x001002F4
			public ReverseChainSubst(uint offset, MBOBuffer bufTable)
				: base(offset, bufTable)
			{
				this.m_offsetReverseChainSubst = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06001406 RID: 5126 RVA: 0x00101318 File Offset: 0x00100318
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
				return 8U;
			}

			// Token: 0x06001407 RID: 5127 RVA: 0x00101354 File Offset: 0x00100354
			public ushort GetBacktrackCoverageOffset(uint i)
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
				uint num = this.m_offsetReverseChainSubst + 6U + i * 2U;
				return this.m_bufTable.GetUshort(num);
			}

			// Token: 0x06001408 RID: 5128 RVA: 0x001013A8 File Offset: 0x001003A8
			public CoverageTable GetBacktrackCoverageTable(uint i)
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
				return new CoverageTable(this.m_offsetReverseChainSubst + (uint)this.GetBacktrackCoverageOffset(i), this.m_bufTable);
			}

			// Token: 0x06001409 RID: 5129 RVA: 0x001013FC File Offset: 0x001003FC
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
				return new CoverageTable(this.m_offsetReverseChainSubst + (uint)this.CoverageOffset, this.m_bufTable);
			}

			// Token: 0x0600140A RID: 5130 RVA: 0x00101450 File Offset: 0x00100450
			public ushort GetLookaheadCoverageOffset(uint i)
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
				uint num = (uint)((ulong)(this.m_offsetReverseChainSubst + 6U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL) + i * 2U;
				return this.m_bufTable.GetUshort(num);
			}

			// Token: 0x0600140B RID: 5131 RVA: 0x001014B4 File Offset: 0x001004B4
			public CoverageTable GetLookaheadCoverageTable(uint i)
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
				return new CoverageTable(this.m_offsetReverseChainSubst + (uint)this.GetLookaheadCoverageOffset(i), this.m_bufTable);
			}

			// Token: 0x0600140C RID: 5132 RVA: 0x00101508 File Offset: 0x00100508
			public override uint GetMaxContextLength()
			{
				uint num;
				for (;;)
				{
					num = 0U;
					uint num2 = (uint)(this.BacktrackGlyphCount + this.LookaheadGlyphCount);
					if (true)
					{
					}
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_0056;
						case 1:
							if (num2 > num)
							{
								num3 = 2;
								continue;
							}
							return num;
						case 2:
							num = num2;
							num3 = 0;
							continue;
						}
						break;
					}
				}
				IL_0056:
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
				return num;
			}

			// Token: 0x0600140D RID: 5133 RVA: 0x0010158C File Offset: 0x0010058C
			public ushort GetSubstituteGlyphID(uint i)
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
				uint num = (uint)((ulong)(this.m_offsetReverseChainSubst + 6U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)(this.LookaheadGlyphCount * 2)) + 2UL) + i * 2U;
				return this.m_bufTable.GetUshort(num);
			}

			// Token: 0x170006A2 RID: 1698
			// (get) Token: 0x0600140E RID: 5134 RVA: 0x001015FC File Offset: 0x001005FC
			public ushort BacktrackGlyphCount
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
					return this.m_bufTable.GetUshort(this.m_offsetReverseChainSubst + 4U);
				}
			}

			// Token: 0x170006A3 RID: 1699
			// (get) Token: 0x0600140F RID: 5135 RVA: 0x0010164C File Offset: 0x0010064C
			public ushort CoverageOffset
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
					return this.m_bufTable.GetUshort(this.m_offsetReverseChainSubst + 2U);
				}
			}

			// Token: 0x170006A4 RID: 1700
			// (get) Token: 0x06001410 RID: 5136 RVA: 0x0010169C File Offset: 0x0010069C
			public ushort LookaheadGlyphCount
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
					uint num = this.m_offsetReverseChainSubst + 6U + (uint)(this.BacktrackGlyphCount * 2);
					return this.m_bufTable.GetUshort(num);
				}
			}

			// Token: 0x170006A5 RID: 1701
			// (get) Token: 0x06001411 RID: 5137 RVA: 0x001016F8 File Offset: 0x001006F8
			public ushort SubstFormat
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
					return this.m_bufTable.GetUshort(this.m_offsetReverseChainSubst);
				}
			}

			// Token: 0x170006A6 RID: 1702
			// (get) Token: 0x06001412 RID: 5138 RVA: 0x00101744 File Offset: 0x00100744
			public ushort SubstituteGlyphCount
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
					uint num = (uint)((ulong)(this.m_offsetReverseChainSubst + 6U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)(this.LookaheadGlyphCount * 2)));
					return this.m_bufTable.GetUshort(num);
				}
			}

			// Token: 0x040013D4 RID: 5076
			protected uint m_offsetReverseChainSubst;

			// Token: 0x0200034E RID: 846
			public enum FieldOffsets
			{
				// Token: 0x040013D6 RID: 5078
				BacktrackCoverageOffsets = 6,
				// Token: 0x040013D7 RID: 5079
				BacktrackGlyphCount = 4,
				// Token: 0x040013D8 RID: 5080
				CoverageOffset = 2,
				// Token: 0x040013D9 RID: 5081
				SubstFormat = 0
			}
		}

		// Token: 0x0200034F RID: 847
		public class SingleSubst : SubTable
		{
			// Token: 0x06001413 RID: 5139 RVA: 0x001017B0 File Offset: 0x001007B0
			public SingleSubst(uint offset, MBOBuffer bufTable)
				: base(offset, bufTable)
			{
				this.m_offsetSingleSubst = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06001414 RID: 5140 RVA: 0x001017D4 File Offset: 0x001007D4
			public override uint GetMaxContextLength()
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
				return 1U;
			}

			// Token: 0x06001415 RID: 5141 RVA: 0x00101810 File Offset: 0x00100810
			public Table_GSUB.SingleSubst.SingleSubstFormat1 GetSingleSubstFormat1()
			{
				if (this.SubstFormat != 1)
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
				return new Table_GSUB.SingleSubst.SingleSubstFormat1(this.m_offsetSingleSubst, this.m_bufTable);
			}

			// Token: 0x06001416 RID: 5142 RVA: 0x00101870 File Offset: 0x00100870
			public Table_GSUB.SingleSubst.SingleSubstFormat2 GetSingleSubstFormat2()
			{
				if (this.SubstFormat != 2)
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
				return new Table_GSUB.SingleSubst.SingleSubstFormat2(this.m_offsetSingleSubst, this.m_bufTable);
			}

			// Token: 0x170006A7 RID: 1703
			// (get) Token: 0x06001417 RID: 5143 RVA: 0x001018D0 File Offset: 0x001008D0
			public ushort SubstFormat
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
					return this.m_bufTable.GetUshort(this.m_offsetSingleSubst);
				}
			}

			// Token: 0x040013DA RID: 5082
			protected uint m_offsetSingleSubst;

			// Token: 0x02000350 RID: 848
			public enum FieldOffsets
			{
				// Token: 0x040013DC RID: 5084
				SubstFormat
			}

			// Token: 0x02000351 RID: 849
			public class SingleSubstFormat1
			{
				// Token: 0x06001418 RID: 5144 RVA: 0x0010191C File Offset: 0x0010091C
				public SingleSubstFormat1(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetSingleSubst = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x06001419 RID: 5145 RVA: 0x00101940 File Offset: 0x00100940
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
					return 6U;
				}

				// Token: 0x0600141A RID: 5146 RVA: 0x0010197C File Offset: 0x0010097C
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
					return new CoverageTable(this.m_offsetSingleSubst + (uint)this.CoverageOffset, this.m_bufTable);
				}

				// Token: 0x170006A8 RID: 1704
				// (get) Token: 0x0600141B RID: 5147 RVA: 0x001019D0 File Offset: 0x001009D0
				public ushort CoverageOffset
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
						return this.m_bufTable.GetUshort(this.m_offsetSingleSubst + 2U);
					}
				}

				// Token: 0x170006A9 RID: 1705
				// (get) Token: 0x0600141C RID: 5148 RVA: 0x00101A20 File Offset: 0x00100A20
				public ushort DeltaGlyphID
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
						return this.m_bufTable.GetUshort(this.m_offsetSingleSubst + 4U);
					}
				}

				// Token: 0x170006AA RID: 1706
				// (get) Token: 0x0600141D RID: 5149 RVA: 0x00101A70 File Offset: 0x00100A70
				public ushort SubstFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetSingleSubst);
					}
				}

				// Token: 0x040013DD RID: 5085
				protected MBOBuffer m_bufTable;

				// Token: 0x040013DE RID: 5086
				protected uint m_offsetSingleSubst;

				// Token: 0x02000352 RID: 850
				public enum FieldOffsets
				{
					// Token: 0x040013E0 RID: 5088
					CoverageOffset = 2,
					// Token: 0x040013E1 RID: 5089
					DeltaGlyphID = 4,
					// Token: 0x040013E2 RID: 5090
					SubstFormat = 0
				}
			}

			// Token: 0x02000353 RID: 851
			public class SingleSubstFormat2
			{
				// Token: 0x0600141E RID: 5150 RVA: 0x00101ABC File Offset: 0x00100ABC
				public SingleSubstFormat2(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetSingleSubst = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x0600141F RID: 5151 RVA: 0x00101AE0 File Offset: 0x00100AE0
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
					return (uint)(6 + this.GlyphCount * 2);
				}

				// Token: 0x06001420 RID: 5152 RVA: 0x00101B28 File Offset: 0x00100B28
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
					return new CoverageTable(this.m_offsetSingleSubst + (uint)this.CoverageOffset, this.m_bufTable);
				}

				// Token: 0x06001421 RID: 5153 RVA: 0x00101B7C File Offset: 0x00100B7C
				public ushort GetSubstituteGlyphID(uint i)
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
					uint num = this.m_offsetSingleSubst + 6U + i * 2U;
					return this.m_bufTable.GetUshort(num);
				}

				// Token: 0x170006AB RID: 1707
				// (get) Token: 0x06001422 RID: 5154 RVA: 0x00101BD0 File Offset: 0x00100BD0
				public ushort CoverageOffset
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
						return this.m_bufTable.GetUshort(this.m_offsetSingleSubst + 2U);
					}
				}

				// Token: 0x170006AC RID: 1708
				// (get) Token: 0x06001423 RID: 5155 RVA: 0x00101C20 File Offset: 0x00100C20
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
						return this.m_bufTable.GetUshort(this.m_offsetSingleSubst + 4U);
					}
				}

				// Token: 0x170006AD RID: 1709
				// (get) Token: 0x06001424 RID: 5156 RVA: 0x00101C70 File Offset: 0x00100C70
				public ushort SubstFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetSingleSubst);
					}
				}

				// Token: 0x040013E3 RID: 5091
				protected MBOBuffer m_bufTable;

				// Token: 0x040013E4 RID: 5092
				protected uint m_offsetSingleSubst;

				// Token: 0x02000354 RID: 852
				public enum FieldOffsets
				{
					// Token: 0x040013E6 RID: 5094
					CoverageOffset = 2,
					// Token: 0x040013E7 RID: 5095
					GlyphCount = 4,
					// Token: 0x040013E8 RID: 5096
					SubstFormat = 0,
					// Token: 0x040013E9 RID: 5097
					SubstituteGlyphIDs = 6
				}
			}
		}
	}
}
