using System;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000379 RID: 889
	public class Table_cvt : OpenTypeTable
	{
		// Token: 0x0600155E RID: 5470 RVA: 0x00109B68 File Offset: 0x00108B68
		public Table_cvt(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x00109B80 File Offset: 0x00108B80
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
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
						break;
					}
					this.m_cache = new Table_cvt.cvt_cache();
					num = 0;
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

		// Token: 0x06001560 RID: 5472 RVA: 0x00109C04 File Offset: 0x00108C04
		public short GetValue(uint i)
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
			return this.m_bufTable.GetShort(i * 2U);
		}

		// Token: 0x0200037A RID: 890
		public class cvt_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06001561 RID: 5473 RVA: 0x00109C50 File Offset: 0x00108C50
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
