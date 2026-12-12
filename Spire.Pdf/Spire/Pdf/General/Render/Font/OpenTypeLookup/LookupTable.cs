using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Font.OpenTypeFile;

namespace Spire.Pdf.General.Render.Font.OpenTypeLookup
{
	// Token: 0x02000EAB RID: 3755
	public class LookupTable
	{
		// Token: 0x06006DF1 RID: 28145 RVA: 0x0059359C File Offset: 0x0059259C
		public LookupTable(ushort offset, MBOBuffer bufTable, OTTag tag)
		{
			this.m_offsetLookupTable = offset;
			this.m_bufTable = bufTable;
			this.m_tag = tag;
		}

		// Token: 0x06006DF2 RID: 28146 RVA: 0x005935C4 File Offset: 0x005925C4
		public virtual SubTable GetSubTable(uint i)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				uint num3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00C2;
					case 1:
					{
						ushort lookupType;
						switch (lookupType)
						{
						case 1:
							goto IL_0190;
						case 2:
							goto IL_00C7;
						case 3:
							goto IL_0156;
						case 4:
							goto IL_0200;
						case 5:
							goto IL_01AB;
						case 6:
							goto IL_017D;
						case 7:
							goto IL_01DF;
						case 8:
							goto IL_01D2;
						case 9:
							goto IL_026B;
						default:
							num2 = 2;
							continue;
						}
						break;
					}
					case 2:
						num2 = 3;
						continue;
					case 3:
					{
						SubTable subTable;
						return subTable;
					}
					case 4:
					{
						SubTable subTable;
						return subTable;
					}
					case 5:
					{
						if (this.m_tag != PdfNamedAction.b("솅\udb87\udf89캋", num))
						{
							num2 = 0;
							continue;
						}
						ushort lookupType2 = this.LookupType;
						num2 = 7;
						continue;
					}
					case 7:
					{
						ushort lookupType2;
						switch (lookupType2)
						{
						case 1:
							goto IL_007D;
						case 2:
							goto IL_01C5;
						case 3:
							goto IL_01B8;
						case 4:
							goto IL_00D4;
						case 5:
							goto IL_0163;
						case 6:
							goto IL_025E;
						case 7:
							goto IL_0147;
						case 8:
							goto IL_0170;
						default:
							num2 = 9;
							continue;
						}
						break;
					}
					case 8:
					{
						ushort lookupType = this.LookupType;
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C2;
						default:
							if (false)
							{
							}
							num2 = 4;
							continue;
						}
						break;
					case 10:
						goto IL_0078;
					case 11:
						if (this.m_tag == PdfNamedAction.b("솅\ud887얉\udf8b", num))
						{
							num2 = 8;
							continue;
						}
						num2 = 5;
						continue;
					}
					if (i >= (uint)this.SubTableCount)
					{
						num2 = 10;
					}
					else
					{
						SubTable subTable = null;
						num3 = (uint)(this.m_offsetLookupTable + this.GetSubTableOffset(i));
						num2 = 11;
					}
				}
				IL_0078:
				throw new ArgumentOutOfRangeException();
				IL_007D:
				return new Table_GSUB.SingleSubst(num3, this.m_bufTable);
				IL_00C2:
				throw new InvalidOperationException(PdfNamedAction.b("\uf385\ue687\ue189\ue28b\ue18d\ue78fﲑ뒓\ue295聯\uf899\uf09bﮝ肟횡\udda3횥춧", num));
				IL_00C7:
				return new Table_GPOS.PairPos(num3, this.m_bufTable);
				IL_00D4:
				return new Table_GSUB.LigatureSubst(num3, this.m_bufTable);
				IL_0147:
				return new Table_GSUB.ExtensionSubst(num3, this.m_bufTable);
				IL_0156:
				return new Table_GPOS.CursivePos(num3, this.m_bufTable);
				IL_0163:
				return new Table_GSUB.ContextSubst(num3, this.m_bufTable);
				IL_0170:
				return new Table_GSUB.ReverseChainSubst(num3, this.m_bufTable);
				IL_017D:
				return new Table_GPOS.MarkMarkPos(num3, this.m_bufTable);
				IL_0190:
				return new Table_GPOS.SinglePos(num3, this.m_bufTable);
				IL_01AB:
				return new Table_GPOS.MarkLigPos(num3, this.m_bufTable);
				IL_01B8:
				return new Table_GSUB.AlternateSubst(num3, this.m_bufTable);
				IL_01C5:
				return new Table_GSUB.MultipleSubst(num3, this.m_bufTable);
				IL_01D2:
				return new Table_GPOS.ChainContextPos(num3, this.m_bufTable);
				IL_01DF:
				return new Table_GPOS.ContextPos(num3, this.m_bufTable);
				IL_0200:
				return new Table_GPOS.MarkBasePos(num3, this.m_bufTable);
				IL_025E:
				return new Table_GSUB.ChainContextSubst(num3, this.m_bufTable);
				IL_026B:
				return new Table_GPOS.ExtensionPos(num3, this.m_bufTable);
			}
			}
		}

		// Token: 0x06006DF3 RID: 28147 RVA: 0x005938B4 File Offset: 0x005928B4
		public ushort GetSubTableOffset(uint i)
		{
			if (i < (uint)this.SubTableCount)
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetLookupTable + 6) + i * 2U);
				}
			}
			if (true)
			{
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x06006DF4 RID: 28148 RVA: 0x00593918 File Offset: 0x00592918
		public ushort LookupFlag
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
				return this.m_bufTable.GetUshort((uint)(this.m_offsetLookupTable + 2));
			}
		}

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06006DF5 RID: 28149 RVA: 0x00593968 File Offset: 0x00592968
		public ushort LookupType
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
				return this.m_bufTable.GetUshort((uint)this.m_offsetLookupTable);
			}
		}

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06006DF6 RID: 28150 RVA: 0x005939B4 File Offset: 0x005929B4
		public ushort SubTableCount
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
				return this.m_bufTable.GetUshort((uint)(this.m_offsetLookupTable + 4));
			}
		}

		// Token: 0x04005BA4 RID: 23460
		protected MBOBuffer m_bufTable;

		// Token: 0x04005BA5 RID: 23461
		protected ushort m_offsetLookupTable;

		// Token: 0x04005BA6 RID: 23462
		protected OTTag m_tag;

		// Token: 0x02000EAC RID: 3756
		public enum FieldOffsets
		{
			// Token: 0x04005BA8 RID: 23464
			LookupFlag = 2,
			// Token: 0x04005BA9 RID: 23465
			LookupType = 0,
			// Token: 0x04005BAA RID: 23466
			SubTableCount = 4,
			// Token: 0x04005BAB RID: 23467
			SubTableOffsetArray = 6
		}
	}
}
