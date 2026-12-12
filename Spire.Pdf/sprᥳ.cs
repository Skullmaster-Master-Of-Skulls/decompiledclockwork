using System;
using System.Drawing;

// Token: 0x0200055F RID: 1375
internal class sprᥳ
{
	// Token: 0x0600256A RID: 9578 RVA: 0x001CE2EC File Offset: 0x001CD2EC
	public sprᥳ()
	{
	}

	// Token: 0x0600256B RID: 9579 RVA: 0x001CE32C File Offset: 0x001CD32C
	public sprᥳ(double A_0, double A_1, double A_2, double A_3)
	{
		this.ᜀ = spr᪉.ᜀ(A_3);
		this.ᜁ = spr᪉.ᜀ(A_0);
		this.ᜂ = spr᪉.ᜀ(A_2);
		this.ᜃ = spr᪉.ᜀ(A_1);
	}

	// Token: 0x0600256C RID: 9580 RVA: 0x001CE39C File Offset: 0x001CD39C
	public sprᥳ(spr᪉ A_0, spr᪉ A_1, spr᪉ A_2, spr᪉ A_3)
	{
		this.ᜀ = A_3;
		this.ᜁ = A_0;
		this.ᜂ = A_2;
		this.ᜃ = A_1;
	}

	// Token: 0x0600256D RID: 9581 RVA: 0x001CE3F8 File Offset: 0x001CD3F8
	public spr᪉ ᜀ()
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
		return this.ᜀ;
	}

	// Token: 0x0600256E RID: 9582 RVA: 0x001CE43C File Offset: 0x001CD43C
	public void ᜁ(spr᪉ A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x0600256F RID: 9583 RVA: 0x001CE480 File Offset: 0x001CD480
	public spr᪉ ᜂ()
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
		return this.ᜃ;
	}

	// Token: 0x06002570 RID: 9584 RVA: 0x001CE4C4 File Offset: 0x001CD4C4
	public void ᜀ(spr᪉ A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x06002571 RID: 9585 RVA: 0x001CE508 File Offset: 0x001CD508
	public spr᪉ ᜅ()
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

	// Token: 0x06002572 RID: 9586 RVA: 0x001CE54C File Offset: 0x001CD54C
	public void ᜃ(spr᪉ A_0)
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

	// Token: 0x06002573 RID: 9587 RVA: 0x001CE590 File Offset: 0x001CD590
	public spr᪉ ᜄ()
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

	// Token: 0x06002574 RID: 9588 RVA: 0x001CE5D4 File Offset: 0x001CD5D4
	public void ᜂ(spr᪉ A_0)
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

	// Token: 0x06002575 RID: 9589 RVA: 0x001CE618 File Offset: 0x001CD618
	public bool ᜀ(sprᥳ A_0)
	{
		for (;;)
		{
			IL_0000:
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return false;
				case 1:
					if (object.Equals(A_0.ᜂ, this.ᜂ))
					{
						num = 7;
						continue;
					}
					return false;
				case 2:
					if (object.ReferenceEquals(this, A_0))
					{
						num = 6;
						continue;
					}
					num = 8;
					continue;
				case 3:
					num = 1;
					continue;
				case 4:
					if (object.Equals(A_0.ᜁ, this.ᜁ))
					{
						num = 3;
						continue;
					}
					return false;
				case 6:
					return true;
				case 7:
					goto IL_0123;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						if (object.Equals(A_0.ᜀ, this.ᜀ))
						{
							num = 9;
							continue;
						}
						return false;
					}
					break;
				case 9:
					if (true)
					{
					}
					num = 4;
					continue;
				}
				if (object.ReferenceEquals(null, A_0))
				{
					num = 0;
				}
				else
				{
					num = 2;
				}
			}
		}
		return false;
		IL_0123:
		return object.Equals(A_0.ᜃ, this.ᜃ);
	}

	// Token: 0x06002576 RID: 9590 RVA: 0x001CE758 File Offset: 0x001CD758
	public virtual bool ᜀ(object A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (object.ReferenceEquals(this, A_0))
				{
					num = 5;
					continue;
				}
				num = 1;
				continue;
			case 1:
				if (A_0.GetType() != typeof(sprᥳ))
				{
					num = 4;
					continue;
				}
				goto IL_00AE;
			case 3:
				return false;
			case 4:
				return false;
			case 5:
				goto IL_0088;
			}
			if (object.ReferenceEquals(null, A_0))
			{
				num = 3;
			}
			else
			{
				num = 0;
			}
		}
		return false;
		IL_0088:
		if (true)
		{
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return false;
		default:
			if (false)
			{
			}
			return true;
		}
		IL_00AE:
		return this.ᜀ((sprᥳ)A_0);
	}

	// Token: 0x06002577 RID: 9591 RVA: 0x001CE820 File Offset: 0x001CD820
	public virtual int ᜃ()
	{
		int num = 1;
		int num2;
		for (;;)
		{
			if (true)
			{
			}
			int num3;
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					num2 = (num2 * 397) ^ ((this.ᜂ != null) ? this.ᜂ.GetHashCode() : 0);
					num = 2;
					continue;
				}
				break;
			case 2:
				goto IL_00F1;
			case 3:
				num3 = this.ᜀ.GetHashCode();
				goto IL_0066;
			case 4:
				num2 = (num2 * 397) ^ ((this.ᜁ != null) ? this.ᜁ.GetHashCode() : 0);
				num = 0;
				continue;
			case 5:
				num = 6;
				continue;
			case 6:
				num3 = 0;
				goto IL_0066;
			}
			if (this.ᜀ == null)
			{
				num = 5;
				continue;
			}
			num = 3;
			continue;
			IL_0066:
			num2 = num3;
			num = 4;
		}
		IL_00F1:
		num2 = (num2 * 397) ^ ((this.ᜃ != null) ? this.ᜃ.GetHashCode() : 0);
		return num2;
	}

	// Token: 0x06002578 RID: 9592 RVA: 0x001CE944 File Offset: 0x001CD944
	public sprᥳ ᜁ()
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
		sprᥳ sprᥳ = new sprᥳ();
		sprᥳ.ᜀ(this.ᜂ());
		sprᥳ.ᜁ(this.ᜀ());
		sprᥳ.ᜃ(this.ᜅ());
		sprᥳ.ᜂ(this.ᜄ());
		return sprᥳ;
	}

	// Token: 0x06002579 RID: 9593 RVA: 0x001CE9B8 File Offset: 0x001CD9B8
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
		float width = A_0.Width;
		float height = A_0.Height;
		float num = (float)((double)A_0.Left + (double)width * this.ᜅ().ᜀ());
		float num2 = (float)((double)A_0.Right - (double)width * this.ᜄ().ᜀ());
		float num3 = (float)((double)A_0.Top + (double)height * this.ᜂ().ᜀ());
		float num4 = (float)((double)A_0.Bottom - (double)height * this.ᜀ().ᜀ());
		return RectangleF.FromLTRB(num, num3, num2, num4);
	}

	// Token: 0x04001EEB RID: 7915
	private spr᪉ ᜀ = new spr᪉();

	// Token: 0x04001EEC RID: 7916
	private spr᪉ ᜁ = new spr᪉();

	// Token: 0x04001EED RID: 7917
	private spr᪉ ᜂ = new spr᪉();

	// Token: 0x04001EEE RID: 7918
	private spr᪉ ᜃ = new spr᪉();
}
