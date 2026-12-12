using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using Spire.Pdf.Actions;
using Spire.Pdf.Native;

// Token: 0x02000A81 RID: 2689
internal class sprẽ
{
	// Token: 0x06005459 RID: 21593 RVA: 0x0043B3B0 File Offset: 0x0043A3B0
	static sprẽ()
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
		sprẽ.ᜂ = new Hashtable();
		sprẽ.ᜂ.Add(0, Brushes.White.Clone() as Brush);
		sprẽ.ᜂ.Add(1, Brushes.LightGray.Clone() as Brush);
		sprẽ.ᜂ.Add(2, Brushes.Gray.Clone() as Brush);
		sprẽ.ᜂ.Add(3, Brushes.DarkGray.Clone() as Brush);
		sprẽ.ᜂ.Add(4, Brushes.Black.Clone() as Brush);
		sprẽ.ᜂ.Add(5, Brushes.Transparent.Clone() as Brush);
		sprẽ.ᜂ.Add(6, Pens.White.Clone() as Pen);
		sprẽ.ᜂ.Add(7, Pens.Black.Clone() as Pen);
		sprẽ.ᜂ.Add(8, Pens.Transparent.Clone() as Pen);
		sprẽ.ᜂ.Add(10, Control.DefaultFont.Clone() as Font);
		sprẽ.ᜂ.Add(11, Control.DefaultFont.Clone() as Font);
		sprẽ.ᜂ.Add(12, Control.DefaultFont.Clone() as Font);
		sprẽ.ᜂ.Add(13, Control.DefaultFont.Clone() as Font);
		sprẽ.ᜂ.Add(14, Control.DefaultFont.Clone() as Font);
		sprẽ.ᜂ.Add(15, Control.DefaultFont.Clone() as Font);
		sprẽ.ᜂ.Add(16, Control.DefaultFont.Clone() as Font);
		sprẽ.ᜂ.Add(17, Control.DefaultFont.Clone() as Font);
		sprẽ.ᜂ.Add(18, Brushes.White.Clone() as Brush);
		sprẽ.ᜂ.Add(19, Pens.Black.Clone() as Pen);
	}

	// Token: 0x0600545A RID: 21594 RVA: 0x0043B64C File Offset: 0x0043A64C
	protected internal Hashtable ᜂ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜃ = new Hashtable();
				num = 2;
				continue;
			case 2:
				goto IL_0053;
			}
			if (true)
			{
			}
			if (this.ᜃ != null)
			{
				goto IL_0071;
			}
			num = 0;
		}
		IL_0053:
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
		IL_0071:
		return this.ᜃ;
	}

	// Token: 0x0600545B RID: 21595 RVA: 0x0043B6D0 File Offset: 0x0043A6D0
	private ArrayList ᜀ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜄ = new ArrayList();
				num = 1;
				continue;
			case 1:
				goto IL_004B;
			}
			if (this.ᜄ != null)
			{
				goto IL_0071;
			}
			num = 0;
		}
		IL_004B:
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
		IL_0071:
		return this.ᜄ;
	}

	// Token: 0x0600545C RID: 21596 RVA: 0x0043B754 File Offset: 0x0043A754
	public void ᜀ(object A_0, int A_1)
	{
		int num = 13;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("ﶊ\uec8c\ue38e\ue490\uf692", num));
			}
			break;
		}
		this.ᜂ()[A_1] = A_0;
	}

	// Token: 0x0600545D RID: 21597 RVA: 0x0043B7C4 File Offset: 0x0043A7C4
	public void ᜀ(object A_0)
	{
		int num = 11;
		int num2 = 5;
		int num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0046;
			case 1:
				goto IL_00E7;
			case 2:
				goto IL_008A;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008C;
				default:
					if (false)
					{
					}
					num3 = (int)this.ᜀ()[0];
					this.ᜀ().RemoveAt(0);
					num2 = 2;
					continue;
				}
				break;
			case 4:
				if (true)
				{
				}
				if (this.ᜀ().Count > 0)
				{
					num2 = 3;
					continue;
				}
				num3 = this.ᜂ().Count;
				num2 = 1;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			IL_008C:
			num3 = 0;
			num2 = 4;
		}
		IL_0046:
		throw new ArgumentNullException(PdfNamedAction.b("ﾈ\uea8a\ue18c搜\uf490", num));
		IL_008A:
		IL_00E7:
		this.ᜀ(A_0, num3);
	}

	// Token: 0x0600545E RID: 21598 RVA: 0x0043B8C4 File Offset: 0x0043A8C4
	public object ᜂ(int A_0)
	{
		object obj;
		for (;;)
		{
			obj = null;
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return obj;
				case 1:
					goto IL_0044;
				case 2:
					return obj;
				case 3:
					if (this.ᜀ().Contains(A_0))
					{
						num = 6;
						continue;
					}
					goto IL_0044;
				case 4:
					num = 3;
					continue;
				case 5:
					if (!this.ᜁ(A_0))
					{
						num = 4;
						continue;
					}
					obj = this.ᜀ(A_0);
					num = 0;
					continue;
				case 6:
					this.ᜀ().Remove(A_0);
					goto IL_00A2;
				}
				break;
				IL_0044:
				if (true)
				{
				}
				obj = this.ᜂ()[A_0];
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00A2:
					num = 1;
					break;
				default:
					if (false)
					{
					}
					num = 2;
					break;
				}
			}
		}
		return obj;
	}

	// Token: 0x0600545F RID: 21599 RVA: 0x0043B9C4 File Offset: 0x0043A9C4
	public object ᜃ(int A_0)
	{
		object obj;
		for (;;)
		{
			IL_0014:
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0081:
				num = 1;
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				obj = this.ᜂ()[A_0];
				this.ᜂ()[A_0] = null;
				num = 2;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					return obj;
				case 1:
					this.ᜀ().Add(A_0);
					num = 0;
					continue;
				case 2:
					goto IL_0064;
				}
				goto IL_0014;
			}
			IL_0064:
			if (!this.ᜀ().Contains(A_0))
			{
				goto IL_0081;
			}
			break;
		}
		return obj;
	}

	// Token: 0x06005460 RID: 21600 RVA: 0x0043BA80 File Offset: 0x0043AA80
	public void ᜁ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				if (true)
				{
				}
				this.ᜄ.Clear();
				num = 5;
				continue;
			case 2:
				IL_0038:
				this.ᜃ.Clear();
				num = 4;
				continue;
			case 3:
				if (this.ᜄ != null)
				{
					num = 1;
					continue;
				}
				goto IL_0093;
			case 4:
				goto IL_0059;
			case 5:
				goto IL_0093;
			}
			if (this.ᜃ != null)
			{
				num = 2;
				continue;
			}
			goto IL_0059;
			IL_0093:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0038;
			default:
				goto IL_00A9;
			}
			IL_0059:
			num = 3;
		}
		IL_00A9:
		if (false)
		{
		}
	}

	// Token: 0x06005461 RID: 21601 RVA: 0x0043BB3C File Offset: 0x0043AB3C
	public bool ᜁ(object A_0)
	{
		int num = 3;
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
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf780\ue282\ue984\uf286\uec88", num));
			}
			break;
		}
		return sprẽ.ᜂ.ContainsValue(A_0);
	}

	// Token: 0x06005462 RID: 21602 RVA: 0x0043BBA4 File Offset: 0x0043ABA4
	public object ᜀ(STOCK A_0)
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
		return sprẽ.ᜂ[(int)A_0];
	}

	// Token: 0x06005463 RID: 21603 RVA: 0x0043BBF0 File Offset: 0x0043ABF0
	private bool ᜁ(int A_0)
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
		return ((long)A_0 & (long)((ulong)int.MinValue)) != 0L;
	}

	// Token: 0x06005464 RID: 21604 RVA: 0x0043BC3C File Offset: 0x0043AC3C
	private object ᜀ(int A_0)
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
		A_0 &= int.MaxValue;
		return sprẽ.ᜂ[A_0];
	}

	// Token: 0x04003C42 RID: 15426
	private const uint ᜀ = 2147483648U;

	// Token: 0x04003C43 RID: 15427
	private const int ᜁ = 2147483647;

	// Token: 0x04003C44 RID: 15428
	private static Hashtable ᜂ;

	// Token: 0x04003C45 RID: 15429
	private Hashtable ᜃ;

	// Token: 0x04003C46 RID: 15430
	private ArrayList ᜄ;
}
