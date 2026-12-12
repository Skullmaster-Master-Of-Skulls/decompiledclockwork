using System;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000257 RID: 599
	public class Table_prep : OpenTypeTable
	{
		// Token: 0x06000FD3 RID: 4051 RVA: 0x000E2EF0 File Offset: 0x000E1EF0
		public Table_prep(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06000FD4 RID: 4052 RVA: 0x000E2F08 File Offset: 0x000E1F08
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

		// Token: 0x06000FD5 RID: 4053 RVA: 0x000E2F50 File Offset: 0x000E1F50
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_006F;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						this.m_cache = new Table_prep.prep_cache();
						break;
					}
					num = 1;
					continue;
				}
				if (true)
				{
				}
				if (this.m_cache != null)
				{
					break;
				}
				num = 2;
			}
			IL_006F:
			return this.m_cache;
		}

		// Token: 0x02000258 RID: 600
		public class prep_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06000FD6 RID: 4054 RVA: 0x000E2FD4 File Offset: 0x000E1FD4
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
