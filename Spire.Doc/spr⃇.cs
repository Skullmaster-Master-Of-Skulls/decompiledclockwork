using System;
using Spire.Doc.Documents;
using Spire.Doc.Formatting;
using Spire.Doc.Interface;

// Token: 0x020003D5 RID: 981
internal class spr\u20C7 : FormatBase
{
	// Token: 0x0600374D RID: 14157 RVA: 0x0033BD20 File Offset: 0x0033AD20
	internal bool ᜂ()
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
		return (bool)this.ᜀ(4);
	}

	// Token: 0x0600374E RID: 14158 RVA: 0x0033BD68 File Offset: 0x0033AD68
	internal void ᜂ(bool A_0)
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
		this.ᜀ(4, A_0);
	}

	// Token: 0x0600374F RID: 14159 RVA: 0x0033BDB0 File Offset: 0x0033ADB0
	internal bool ᜅ()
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
		return (bool)this.ᜀ(5);
	}

	// Token: 0x06003750 RID: 14160 RVA: 0x0033BDF8 File Offset: 0x0033ADF8
	internal void ᜀ(bool A_0)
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
		this.ᜀ(5, A_0);
	}

	// Token: 0x06003751 RID: 14161 RVA: 0x0033BE40 File Offset: 0x0033AE40
	internal bool ᜄ()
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
		return (bool)this.ᜀ(106);
	}

	// Token: 0x06003752 RID: 14162 RVA: 0x0033BE88 File Offset: 0x0033AE88
	internal void ᜁ(bool A_0)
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
		this.ᜀ(106, A_0);
	}

	// Token: 0x06003753 RID: 14163 RVA: 0x0033BED4 File Offset: 0x0033AED4
	internal float ᜀ()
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
		return (float)this.ᜀ(52);
	}

	// Token: 0x06003754 RID: 14164 RVA: 0x0033BF1C File Offset: 0x0033AF1C
	internal void ᜀ(float A_0)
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
		this.ᜀ(52, A_0);
	}

	// Token: 0x06003755 RID: 14165 RVA: 0x0033BF68 File Offset: 0x0033AF68
	internal RowAlignment ᜁ()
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
		return (RowAlignment)this.ᜀ(105);
	}

	// Token: 0x06003756 RID: 14166 RVA: 0x0033BFB0 File Offset: 0x0033AFB0
	internal void ᜀ(RowAlignment A_0)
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
		this.ᜀ(105, A_0);
	}

	// Token: 0x06003757 RID: 14167 RVA: 0x0033BFFC File Offset: 0x0033AFFC
	internal spr\u20C7(IDocument A_0)
		: base(A_0)
	{
	}

	// Token: 0x06003758 RID: 14168 RVA: 0x0033C010 File Offset: 0x0033B010
	internal FormatBase ᜃ()
	{
		RowFormat rowFormat;
		for (;;)
		{
			rowFormat = new RowFormat();
			rowFormat.ᜄ(this);
			int num = 1;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					rowFormat.ApplyBase((base.BaseFormat as spr\u20C7).ᜃ());
					num = 2;
					continue;
				case 1:
					IL_0031:
					if (base.BaseFormat != null)
					{
						num = 0;
						continue;
					}
					goto IL_0063;
				case 2:
					goto IL_0063;
				}
				break;
				IL_0063:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0031;
				default:
					goto IL_0083;
				}
			}
		}
		IL_0083:
		if (false)
		{
		}
		return rowFormat;
	}

	// Token: 0x06003759 RID: 14169 RVA: 0x0033C0A8 File Offset: 0x0033B0A8
	internal object ᜀ(int A_0)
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
		this.ᜁ(A_0);
		return base[A_0];
	}

	// Token: 0x0600375A RID: 14170 RVA: 0x0033C0F4 File Offset: 0x0033B0F4
	internal void ᜀ(int A_0, object A_1)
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
		base[A_0] = A_1;
	}

	// Token: 0x0600375B RID: 14171 RVA: 0x0033C138 File Offset: 0x0033B138
	internal void ᜁ(int A_0)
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
		base.IsPropertyUpdated(A_0);
	}

	// Token: 0x0600375C RID: 14172 RVA: 0x0033C17C File Offset: 0x0033B17C
	internal virtual bool ᜃ(int A_0)
	{
		if (base.HasKey(A_0))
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
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600375D RID: 14173 RVA: 0x0033C1C8 File Offset: 0x0033B1C8
	protected virtual object ᜂ(int A_0)
	{
		for (;;)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0074:
				num = 2;
				break;
			default:
				if (false)
				{
				}
				num = 6;
				break;
			}
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_00EE;
				case 1:
					num = 5;
					continue;
				case 2:
					if (A_0 != 52)
					{
						num = 1;
						continue;
					}
					goto IL_00D1;
				case 3:
					goto IL_0074;
				case 4:
					num = 0;
					continue;
				case 5:
					switch (A_0)
					{
					case 105:
						goto IL_00AD;
					case 106:
						goto IL_0076;
					default:
						num = 4;
						continue;
					}
					break;
				case 6:
					switch (A_0)
					{
					case 4:
						goto IL_00DC;
					case 5:
						goto IL_007D;
					default:
						num = 3;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_0076:
		return true;
		IL_007D:
		return false;
		IL_00AD:
		return RowAlignment.Left;
		IL_00D1:
		return -1f;
		IL_00DC:
		return false;
		IL_00EE:
		throw new NotImplementedException();
	}

	// Token: 0x040029EB RID: 10731
	internal new const int ᜀ = 52;

	// Token: 0x040029EC RID: 10732
	internal const int ᜁ = 4;

	// Token: 0x040029ED RID: 10733
	internal new const int ᜂ = 5;

	// Token: 0x040029EE RID: 10734
	internal new const int ᜃ = 106;

	// Token: 0x040029EF RID: 10735
	internal new const int ᜄ = 105;
}
