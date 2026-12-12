using System;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000277 RID: 631
	public class Table_fpgm : OpenTypeTable
	{
		// Token: 0x0600107A RID: 4218 RVA: 0x000E86E0 File Offset: 0x000E76E0
		public Table_fpgm(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x0600107B RID: 4219 RVA: 0x000E86F8 File Offset: 0x000E76F8
		public byte GetByte(uint i)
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
			return this.m_bufTable.GetByte(i);
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x000E8740 File Offset: 0x000E7740
		public override OpenTypeTable.DataCache GetCache()
		{
			for (;;)
			{
				IL_0000:
				int num = 0;
				for (;;)
				{
					switch (num)
					{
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
							this.m_cache = new Table_fpgm.fpgm_cache();
							num = 2;
							continue;
						}
						break;
					case 2:
						goto IL_006F;
					}
					if (true)
					{
					}
					if (this.m_cache != null)
					{
						goto IL_0071;
					}
					num = 1;
				}
			}
			IL_006F:
			IL_0071:
			return this.m_cache;
		}

		// Token: 0x02000278 RID: 632
		public class fpgm_cache : OpenTypeTable.DataCache
		{
			// Token: 0x0600107D RID: 4221 RVA: 0x000E87C4 File Offset: 0x000E77C4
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
	}
}
