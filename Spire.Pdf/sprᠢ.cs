using System;
using System.Drawing;

// Token: 0x020005E7 RID: 1511
internal class sprᠢ
{
	// Token: 0x06002B88 RID: 11144 RVA: 0x0021987C File Offset: 0x0021887C
	public sprᠢ()
	{
	}

	// Token: 0x06002B89 RID: 11145 RVA: 0x002198BC File Offset: 0x002188BC
	public sprᠢ(int A_0, int A_1, int A_2, int A_3)
	{
		this.ᜀ = A_3;
		this.ᜁ = A_0;
		this.ᜂ = A_2;
		this.ᜃ = A_1;
	}

	// Token: 0x06002B8A RID: 11146 RVA: 0x00219918 File Offset: 0x00218918
	public int ᜁ()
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
		return this.ᜃ;
	}

	// Token: 0x06002B8B RID: 11147 RVA: 0x0021995C File Offset: 0x0021895C
	public void ᜁ(int A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x06002B8C RID: 11148 RVA: 0x002199A0 File Offset: 0x002189A0
	public int ᜀ()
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
		return this.ᜀ;
	}

	// Token: 0x06002B8D RID: 11149 RVA: 0x002199E4 File Offset: 0x002189E4
	public void ᜀ(int A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06002B8E RID: 11150 RVA: 0x00219A28 File Offset: 0x00218A28
	public int ᜃ()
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
		return this.ᜁ;
	}

	// Token: 0x06002B8F RID: 11151 RVA: 0x00219A6C File Offset: 0x00218A6C
	public void ᜂ(int A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06002B90 RID: 11152 RVA: 0x00219AB0 File Offset: 0x00218AB0
	public int ᜂ()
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
		return this.ᜂ;
	}

	// Token: 0x06002B91 RID: 11153 RVA: 0x00219AF4 File Offset: 0x00218AF4
	public void ᜃ(int A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x06002B92 RID: 11154 RVA: 0x00219B38 File Offset: 0x00218B38
	public RectangleF ᜀ(RectangleF A_0)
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
		return RectangleF.FromLTRB(A_0.Left + (float)this.ᜃ(), A_0.Top + (float)this.ᜁ(), A_0.Right - (float)this.ᜂ(), A_0.Bottom - (float)this.ᜀ());
	}

	// Token: 0x06002B93 RID: 11155 RVA: 0x00219BB4 File Offset: 0x00218BB4
	public bool ᜀ(sprᠢ A_0)
	{
		int num = 7;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (object.ReferenceEquals(this, A_0))
				{
					goto IL_00D7;
				}
				num = 8;
				continue;
			case 1:
				return true;
			case 2:
				return false;
			case 3:
				if (A_0.ᜁ != this.ᜁ)
				{
					return false;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D7;
				default:
					if (false)
					{
					}
					num = 9;
					continue;
				}
				break;
			case 4:
				if (A_0.ᜂ == this.ᜂ)
				{
					num = 5;
					continue;
				}
				return false;
			case 5:
				goto IL_0121;
			case 6:
				num = 3;
				continue;
			case 8:
				if (A_0.ᜀ == this.ᜀ)
				{
					num = 6;
					continue;
				}
				return false;
			case 9:
				if (true)
				{
				}
				num = 4;
				continue;
			}
			if (object.ReferenceEquals(null, A_0))
			{
				num = 2;
				continue;
			}
			num = 0;
			continue;
			IL_00D7:
			num = 1;
		}
		return false;
		IL_0121:
		return A_0.ᜃ == this.ᜃ;
	}

	// Token: 0x06002B94 RID: 11156 RVA: 0x00219CE8 File Offset: 0x00218CE8
	public virtual bool ᜀ(object A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00A4:
			num = 2;
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			num = 5;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				return false;
			case 1:
				return false;
			case 2:
				return true;
			case 3:
				if (A_0.GetType() != typeof(sprᠢ))
				{
					num = 0;
					continue;
				}
				goto IL_00AE;
			case 4:
				if (object.ReferenceEquals(this, A_0))
				{
					goto IL_00A4;
				}
				num = 3;
				continue;
			}
			if (object.ReferenceEquals(null, A_0))
			{
				num = 1;
			}
			else
			{
				num = 4;
			}
		}
		return false;
		IL_00AE:
		return this.ᜀ((sprᠢ)A_0);
	}

	// Token: 0x06002B95 RID: 11157 RVA: 0x00219DB0 File Offset: 0x00218DB0
	public virtual int ᜄ()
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
		int num = this.ᜀ;
		num = (num * 397) ^ this.ᜁ;
		num = (num * 397) ^ this.ᜂ;
		return (num * 397) ^ this.ᜃ;
	}

	// Token: 0x040022C2 RID: 8898
	private int ᜀ = 45720;

	// Token: 0x040022C3 RID: 8899
	private int ᜁ = 91440;

	// Token: 0x040022C4 RID: 8900
	private int ᜂ = 91440;

	// Token: 0x040022C5 RID: 8901
	private int ᜃ = 45720;
}
