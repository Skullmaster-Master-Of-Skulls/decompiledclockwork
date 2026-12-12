using System;
using System.Collections;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000288 RID: 648
	public class Table_EBSC : OpenTypeTable
	{
		// Token: 0x060010FF RID: 4351 RVA: 0x000EBEAC File Offset: 0x000EAEAC
		public Table_EBSC(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06001100 RID: 4352 RVA: 0x000EBEC4 File Offset: 0x000EAEC4
		public Table_EBSC.bitmapScaleTable GetBitmapScaleTable(uint i)
		{
			switch (0)
			{
			default:
			{
				Table_EBSC.bitmapScaleTable bitmapScaleTable;
				for (;;)
				{
					if (true)
					{
					}
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_005C:
						if (i >= this.numSizes)
						{
							return bitmapScaleTable;
						}
						num = 2;
						break;
					default:
						if (false)
						{
						}
						bitmapScaleTable = null;
						num = 0;
						break;
					}
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_005C;
						case 1:
							return bitmapScaleTable;
						case 2:
						{
							bitmapScaleTable = new Table_EBSC.bitmapScaleTable();
							uint num2 = 8U + i * Table_EBSC.bitmapScaleTable.length;
							uint num3 = num2;
							bitmapScaleTable.hori.ascender = this.m_bufTable.GetSbyte(num3);
							bitmapScaleTable.hori.descender = this.m_bufTable.GetSbyte(num3 + 1U);
							bitmapScaleTable.hori.widthMax = this.m_bufTable.GetByte(num3 + 2U);
							bitmapScaleTable.hori.caretSlopeNumerator = this.m_bufTable.GetSbyte(num3 + 3U);
							bitmapScaleTable.hori.caretSlopeDenominator = this.m_bufTable.GetSbyte(num3 + 4U);
							bitmapScaleTable.hori.caretOffset = this.m_bufTable.GetSbyte(num3 + 5U);
							bitmapScaleTable.hori.minOriginSB = this.m_bufTable.GetSbyte(num3 + 6U);
							bitmapScaleTable.hori.minAdvanceSB = this.m_bufTable.GetSbyte(num3 + 7U);
							bitmapScaleTable.hori.maxBeforeBL = this.m_bufTable.GetSbyte(num3 + 8U);
							bitmapScaleTable.hori.minAfterBL = this.m_bufTable.GetSbyte(num3 + 9U);
							bitmapScaleTable.hori.pad1 = this.m_bufTable.GetSbyte(num3 + 10U);
							bitmapScaleTable.hori.pad2 = this.m_bufTable.GetSbyte(num3 + 11U);
							uint num4 = num2 + 12U;
							bitmapScaleTable.vert.ascender = this.m_bufTable.GetSbyte(num4);
							bitmapScaleTable.vert.descender = this.m_bufTable.GetSbyte(num4 + 1U);
							bitmapScaleTable.vert.widthMax = this.m_bufTable.GetByte(num4 + 2U);
							bitmapScaleTable.vert.caretSlopeNumerator = this.m_bufTable.GetSbyte(num4 + 3U);
							bitmapScaleTable.vert.caretSlopeDenominator = this.m_bufTable.GetSbyte(num4 + 4U);
							bitmapScaleTable.vert.caretOffset = this.m_bufTable.GetSbyte(num4 + 5U);
							bitmapScaleTable.vert.minOriginSB = this.m_bufTable.GetSbyte(num4 + 6U);
							bitmapScaleTable.vert.minAdvanceSB = this.m_bufTable.GetSbyte(num4 + 7U);
							bitmapScaleTable.vert.maxBeforeBL = this.m_bufTable.GetSbyte(num4 + 8U);
							bitmapScaleTable.vert.minAfterBL = this.m_bufTable.GetSbyte(num4 + 9U);
							bitmapScaleTable.vert.pad1 = this.m_bufTable.GetSbyte(num4 + 10U);
							bitmapScaleTable.vert.pad2 = this.m_bufTable.GetSbyte(num4 + 11U);
							bitmapScaleTable.ppemX = this.m_bufTable.GetByte(num2 + 24U);
							bitmapScaleTable.ppemY = this.m_bufTable.GetByte(num2 + 25U);
							bitmapScaleTable.substitutePpemX = this.m_bufTable.GetByte(num2 + 26U);
							bitmapScaleTable.substitutePpemY = this.m_bufTable.GetByte(num2 + 27U);
							num = 1;
							continue;
						}
						}
						break;
					}
				}
				return bitmapScaleTable;
			}
			}
		}

		// Token: 0x06001101 RID: 4353 RVA: 0x000EC218 File Offset: 0x000EB218
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.m_cache = new Table_EBSC.EBSC_cache(this);
					num = 1;
					continue;
				case 1:
					goto IL_0070;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0072;
				default:
					if (false)
					{
					}
					if (this.m_cache != null)
					{
						goto IL_0072;
					}
					num = 0;
					break;
				}
			}
			IL_0070:
			IL_0072:
			return this.m_cache;
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x000EC2A0 File Offset: 0x000EB2A0
		public uint numSizes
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
				return this.m_bufTable.GetUint(4U);
			}
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06001103 RID: 4355 RVA: 0x000EC2E8 File Offset: 0x000EB2E8
		public OTFixed version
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

		// Token: 0x02000289 RID: 649
		public class bitmapScaleTable
		{
			// Token: 0x06001105 RID: 4357 RVA: 0x000EC344 File Offset: 0x000EB344
			// Note: this type is marked as 'beforefieldinit'.
			static bitmapScaleTable()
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
				Table_EBSC.bitmapScaleTable.length = 28U;
			}

			// Token: 0x04001124 RID: 4388
			public Table_EBLC.sbitLineMetrics hori;

			// Token: 0x04001125 RID: 4389
			public static uint length;

			// Token: 0x04001126 RID: 4390
			public byte ppemX;

			// Token: 0x04001127 RID: 4391
			public byte ppemY;

			// Token: 0x04001128 RID: 4392
			public byte substitutePpemX;

			// Token: 0x04001129 RID: 4393
			public byte substitutePpemY;

			// Token: 0x0400112A RID: 4394
			public Table_EBLC.sbitLineMetrics vert;

			// Token: 0x0200028A RID: 650
			public enum FieldOffsets
			{
				// Token: 0x0400112C RID: 4396
				hori,
				// Token: 0x0400112D RID: 4397
				ppemX = 24,
				// Token: 0x0400112E RID: 4398
				ppemY,
				// Token: 0x0400112F RID: 4399
				substitutePpemX,
				// Token: 0x04001130 RID: 4400
				substitutePpemY,
				// Token: 0x04001131 RID: 4401
				vert = 12
			}
		}

		// Token: 0x0200028B RID: 651
		public class EBSC_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06001106 RID: 4358 RVA: 0x000EC388 File Offset: 0x000EB388
			public EBSC_cache(Table_EBSC OwnerTable)
			{
				this.m_version = OwnerTable.version;
				this.m_numSizes = OwnerTable.numSizes;
				this.m_bitmapScaleTables = new ArrayList((int)this.m_numSizes);
				for (uint num = 0U; num < this.m_numSizes; num += 1U)
				{
					this.m_bitmapScaleTables.Add(OwnerTable.GetBitmapScaleTable(num));
				}
			}

			// Token: 0x06001107 RID: 4359 RVA: 0x000EC3EC File Offset: 0x000EB3EC
			public bool addBitmapScaleTable(Table_EBSC.bitmapScaleTable cBitmapScaleTable, uint nIndex)
			{
				int num = 12;
				bool flag;
				for (;;)
				{
					flag = true;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							if (cBitmapScaleTable == null)
							{
								num2 = 2;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_008D;
							default:
								if (false)
								{
								}
								num2 = 3;
								continue;
							}
							break;
						case 1:
							goto IL_0098;
						case 2:
							goto IL_0048;
						case 3:
							if (nIndex > this.m_numSizes)
							{
								goto IL_008D;
							}
							goto IL_00A2;
						}
						break;
						IL_008D:
						num2 = 1;
					}
				}
				IL_0048:
				throw new ArgumentNullException();
				IL_0098:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("쎉\ue28b\uea8d\uf58f\uea91뒓ﾕ\ueb97몙ﮛ\uec9d얟쎡킣쎥\udaa7誩\ud8ab욭톯\udcb1钳\ud8b5춷ힹ\udebb\udbbd늿\ue2c1ꯃꃅ\ue8c7막ꗋ듍뗏ꇑ䀘", num));
				IL_00A2:
				Table_EBSC.bitmapScaleTable bitmapScaleTable = new Table_EBSC.bitmapScaleTable();
				bitmapScaleTable.hori.ascender = cBitmapScaleTable.hori.ascender;
				bitmapScaleTable.hori.descender = cBitmapScaleTable.hori.descender;
				bitmapScaleTable.hori.widthMax = cBitmapScaleTable.hori.widthMax;
				bitmapScaleTable.hori.caretSlopeNumerator = cBitmapScaleTable.hori.caretSlopeNumerator;
				bitmapScaleTable.hori.caretSlopeDenominator = cBitmapScaleTable.hori.caretSlopeDenominator;
				bitmapScaleTable.hori.caretOffset = cBitmapScaleTable.hori.caretOffset;
				bitmapScaleTable.hori.minOriginSB = cBitmapScaleTable.hori.minOriginSB;
				bitmapScaleTable.hori.minAdvanceSB = cBitmapScaleTable.hori.minAdvanceSB;
				bitmapScaleTable.hori.maxBeforeBL = cBitmapScaleTable.hori.maxBeforeBL;
				bitmapScaleTable.hori.minAfterBL = cBitmapScaleTable.hori.minAfterBL;
				bitmapScaleTable.hori.pad1 = cBitmapScaleTable.hori.pad1;
				bitmapScaleTable.hori.pad2 = cBitmapScaleTable.hori.pad2;
				bitmapScaleTable.vert.ascender = cBitmapScaleTable.vert.ascender;
				bitmapScaleTable.vert.descender = cBitmapScaleTable.vert.descender;
				bitmapScaleTable.vert.widthMax = cBitmapScaleTable.vert.widthMax;
				bitmapScaleTable.vert.caretSlopeNumerator = cBitmapScaleTable.vert.caretSlopeNumerator;
				bitmapScaleTable.vert.caretSlopeDenominator = cBitmapScaleTable.vert.caretSlopeDenominator;
				bitmapScaleTable.vert.caretOffset = cBitmapScaleTable.vert.caretOffset;
				bitmapScaleTable.vert.minOriginSB = cBitmapScaleTable.vert.minOriginSB;
				bitmapScaleTable.vert.minAdvanceSB = cBitmapScaleTable.vert.minAdvanceSB;
				bitmapScaleTable.vert.maxBeforeBL = cBitmapScaleTable.vert.maxBeforeBL;
				bitmapScaleTable.vert.minAfterBL = cBitmapScaleTable.vert.minAfterBL;
				bitmapScaleTable.vert.pad1 = cBitmapScaleTable.vert.pad1;
				bitmapScaleTable.vert.pad2 = cBitmapScaleTable.vert.pad2;
				bitmapScaleTable.ppemX = cBitmapScaleTable.ppemX;
				bitmapScaleTable.ppemY = cBitmapScaleTable.ppemY;
				bitmapScaleTable.substitutePpemX = cBitmapScaleTable.substitutePpemX;
				bitmapScaleTable.substitutePpemY = cBitmapScaleTable.substitutePpemY;
				this.m_bitmapScaleTables.Insert((int)nIndex, cBitmapScaleTable);
				this.m_bDirty = true;
				return flag;
			}

			// Token: 0x06001108 RID: 4360 RVA: 0x000EC6F8 File Offset: 0x000EB6F8
			public override OpenTypeTable GenerateTable()
			{
				int num = 14;
				MBOBuffer mbobuffer;
				for (;;)
				{
					mbobuffer = new MBOBuffer(8U + Table_EBSC.bitmapScaleTable.length * this.m_numSizes);
					mbobuffer.SetFixed(this.m_version, 0U);
					mbobuffer.SetUint(this.m_numSizes, 4U);
					uint num2 = 0U;
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (true)
							{
							}
							goto IL_0070;
						case 1:
						{
							if (num2 >= this.m_numSizes)
							{
								num3 = 3;
								continue;
							}
							Table_EBSC.bitmapScaleTable bitmapScaleTable = (Table_EBSC.bitmapScaleTable)this.m_bitmapScaleTables[(int)num2];
							mbobuffer.SetSbyte(bitmapScaleTable.hori.ascender, 8U + num2 * Table_EBSC.bitmapScaleTable.length);
							mbobuffer.SetSbyte(bitmapScaleTable.hori.descender, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 1U);
							mbobuffer.SetByte(bitmapScaleTable.hori.widthMax, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 2U);
							mbobuffer.SetSbyte(bitmapScaleTable.hori.caretSlopeNumerator, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 3U);
							mbobuffer.SetSbyte(bitmapScaleTable.hori.caretSlopeDenominator, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 4U);
							mbobuffer.SetSbyte(bitmapScaleTable.hori.caretOffset, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 5U);
							mbobuffer.SetSbyte(bitmapScaleTable.hori.minOriginSB, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 6U);
							mbobuffer.SetSbyte(bitmapScaleTable.hori.minAdvanceSB, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 7U);
							mbobuffer.SetSbyte(bitmapScaleTable.hori.maxBeforeBL, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 8U);
							mbobuffer.SetSbyte(bitmapScaleTable.hori.minAfterBL, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 9U);
							mbobuffer.SetSbyte(bitmapScaleTable.hori.pad1, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 10U);
							mbobuffer.SetSbyte(bitmapScaleTable.hori.pad2, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 11U);
							mbobuffer.SetSbyte(bitmapScaleTable.vert.ascender, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 12U);
							mbobuffer.SetSbyte(bitmapScaleTable.vert.descender, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 13U);
							mbobuffer.SetByte(bitmapScaleTable.vert.widthMax, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 14U);
							mbobuffer.SetSbyte(bitmapScaleTable.vert.caretSlopeNumerator, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 15U);
							mbobuffer.SetSbyte(bitmapScaleTable.vert.caretSlopeDenominator, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 16U);
							mbobuffer.SetSbyte(bitmapScaleTable.vert.caretOffset, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 17U);
							mbobuffer.SetSbyte(bitmapScaleTable.vert.minOriginSB, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 18U);
							mbobuffer.SetSbyte(bitmapScaleTable.vert.minAdvanceSB, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 19U);
							mbobuffer.SetSbyte(bitmapScaleTable.vert.maxBeforeBL, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 20U);
							mbobuffer.SetSbyte(bitmapScaleTable.vert.minAfterBL, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 21U);
							mbobuffer.SetSbyte(bitmapScaleTable.vert.pad1, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 22U);
							mbobuffer.SetSbyte(bitmapScaleTable.vert.pad2, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 23U);
							mbobuffer.SetByte(bitmapScaleTable.ppemX, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 24U);
							mbobuffer.SetByte(bitmapScaleTable.ppemY, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 25U);
							mbobuffer.SetByte(bitmapScaleTable.substitutePpemX, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 26U);
							mbobuffer.SetByte(bitmapScaleTable.substitutePpemY, 8U + num2 * Table_EBSC.bitmapScaleTable.length + 27U);
							num2 += 1U;
							num3 = 2;
							continue;
						}
						case 2:
							goto IL_0070;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0070;
							default:
								goto IL_00A5;
							}
							break;
						}
						break;
						IL_0070:
						num3 = 1;
					}
				}
				IL_00A5:
				if (false)
				{
				}
				return new Table_EBSC(PdfNamedAction.b("즋첍쎏톑", num), mbobuffer);
			}

			// Token: 0x06001109 RID: 4361 RVA: 0x000ECB04 File Offset: 0x000EBB04
			public Table_EBSC.bitmapScaleTable getBitmapScaleTable(uint nIndex)
			{
				int num = 8;
				if (nIndex > this.m_numSizes)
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
						throw new ArgumentOutOfRangeException(PdfNamedAction.b("쾅\ue687\uee89\ue98b\uf68d낏ﮑ\ue793뚕ﾗ\ue899鍊ﾝ풟잡횣蚥\udca7슩춫삭邯\udcb1솳\udbb5\udab7\udfb9캻麽꾿꓁\ue4c3뗅ꇇ냉꧋뷍ﻏ", num));
					}
				}
				return (Table_EBSC.bitmapScaleTable)this.m_bitmapScaleTables[(int)nIndex];
			}

			// Token: 0x0600110A RID: 4362 RVA: 0x000ECB78 File Offset: 0x000EBB78
			public bool removeBitmapScaleTable(uint nIndex)
			{
				int num = 14;
				bool flag = true;
				if (nIndex > this.m_numSizes)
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
						throw new ArgumentOutOfRangeException(PdfNamedAction.b("얋\ue08d\uf48f\uf791\uec93뚕\uf197\ue999벛劣튟잡얣튥춧\ud8a9貫\udaad\ud8af펱\udab3隵횷쾹톻\udcbdꖿ냁\ue4c3꧅껇\ueac9뿋ꟍ\uaacf럑ꟓ\uf8d5", num));
					}
				}
				this.m_bitmapScaleTables.RemoveAt((int)nIndex);
				return flag;
			}

			// Token: 0x0600110B RID: 4363 RVA: 0x000ECBEC File Offset: 0x000EBBEC
			public bool setBitmapScaleTable(Table_EBSC.bitmapScaleTable cBitmapScaleTable, uint nIndex)
			{
				int num = 16;
				bool flag;
				for (;;)
				{
					flag = true;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0036;
						case 1:
							if (nIndex > this.m_numSizes)
							{
								goto IL_008D;
							}
							goto IL_00A2;
						case 2:
							if (cBitmapScaleTable == null)
							{
								num2 = 0;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_008D;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						case 3:
							goto IL_0098;
						}
						break;
						IL_008D:
						num2 = 3;
					}
				}
				IL_0036:
				throw new ArgumentNullException();
				IL_0098:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("잍ﺏ\uf691\uf193\uee95뢗\uf399\uef9b뺝잟킡솣장\udca7쾩\udeab躭쒯\udab1햳\ud8b5颷풹즻펽ꊿꟁ뛃\ue6c5Ꟈ곉\ueccb뷍맏꣑뇓ꗕ\uf6d7", num));
				IL_00A2:
				Table_EBSC.bitmapScaleTable bitmapScaleTable = new Table_EBSC.bitmapScaleTable
				{
					hori = 
					{
						ascender = cBitmapScaleTable.hori.ascender,
						descender = cBitmapScaleTable.hori.descender,
						widthMax = cBitmapScaleTable.hori.widthMax,
						caretSlopeNumerator = cBitmapScaleTable.hori.caretSlopeNumerator,
						caretSlopeDenominator = cBitmapScaleTable.hori.caretSlopeDenominator,
						caretOffset = cBitmapScaleTable.hori.caretOffset,
						minOriginSB = cBitmapScaleTable.hori.minOriginSB,
						minAdvanceSB = cBitmapScaleTable.hori.minAdvanceSB,
						maxBeforeBL = cBitmapScaleTable.hori.maxBeforeBL,
						minAfterBL = cBitmapScaleTable.hori.minAfterBL,
						pad1 = cBitmapScaleTable.hori.pad1,
						pad2 = cBitmapScaleTable.hori.pad2
					},
					vert = 
					{
						ascender = cBitmapScaleTable.vert.ascender,
						descender = cBitmapScaleTable.vert.descender,
						widthMax = cBitmapScaleTable.vert.widthMax,
						caretSlopeNumerator = cBitmapScaleTable.vert.caretSlopeNumerator,
						caretSlopeDenominator = cBitmapScaleTable.vert.caretSlopeDenominator,
						caretOffset = cBitmapScaleTable.vert.caretOffset,
						minOriginSB = cBitmapScaleTable.vert.minOriginSB,
						minAdvanceSB = cBitmapScaleTable.vert.minAdvanceSB,
						maxBeforeBL = cBitmapScaleTable.vert.maxBeforeBL,
						minAfterBL = cBitmapScaleTable.vert.minAfterBL,
						pad1 = cBitmapScaleTable.vert.pad1,
						pad2 = cBitmapScaleTable.vert.pad2
					},
					ppemX = cBitmapScaleTable.ppemX,
					ppemY = cBitmapScaleTable.ppemY,
					substitutePpemX = cBitmapScaleTable.substitutePpemX,
					substitutePpemY = cBitmapScaleTable.substitutePpemY
				};
				this.m_bitmapScaleTables[(int)nIndex] = bitmapScaleTable;
				this.m_bDirty = true;
				return flag;
			}

			// Token: 0x17000594 RID: 1428
			// (get) Token: 0x0600110C RID: 4364 RVA: 0x000ECEF8 File Offset: 0x000EBEF8
			public uint numSizes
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
					return this.m_numSizes;
				}
			}

			// Token: 0x17000595 RID: 1429
			// (get) Token: 0x0600110D RID: 4365 RVA: 0x000ECF3C File Offset: 0x000EBF3C
			// (set) Token: 0x0600110E RID: 4366 RVA: 0x000ECF80 File Offset: 0x000EBF80
			public OTFixed version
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
					return this.m_version;
				}
				set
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
					this.m_version = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x04001132 RID: 4402
			private int \u25D9\u0090\u009A\u009C;

			// Token: 0x04001133 RID: 4403
			private long \u2460\u00A3\u00A9\u00A5;

			// Token: 0x04001134 RID: 4404
			private long[] \u2593\u0093\u00A0\u0081;

			// Token: 0x04001135 RID: 4405
			protected ArrayList m_bitmapScaleTables;

			// Token: 0x04001136 RID: 4406
			protected uint m_numSizes;

			// Token: 0x04001137 RID: 4407
			private float \u2609\u0082\u009D\u00A1;

			// Token: 0x04001138 RID: 4408
			private float[] \u2609\u0080\u0086\u00A2;

			// Token: 0x04001139 RID: 4409
			private long \u25D8\u008D\u00A0ª;

			// Token: 0x0400113A RID: 4410
			protected OTFixed m_version;
		}

		// Token: 0x0200028C RID: 652
		public enum FieldOffsets
		{
			// Token: 0x0400113C RID: 4412
			FirstBitmapScaleTable = 8,
			// Token: 0x0400113D RID: 4413
			numSizes = 4,
			// Token: 0x0400113E RID: 4414
			version = 0
		}
	}
}
