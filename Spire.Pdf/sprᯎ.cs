using System;
using System.Collections;
using System.Reflection;

// Token: 0x0200060B RID: 1547
[DefaultMember("Item")]
internal class sprᯎ
{
	// Token: 0x06002C60 RID: 11360 RVA: 0x002220A4 File Offset: 0x002210A4
	public sprᯎ()
		: this(1f)
	{
	}

	// Token: 0x06002C61 RID: 11361 RVA: 0x002220BC File Offset: 0x002210BC
	public sprᯎ(float A_0)
	{
		this.ᜀ = new ArrayList();
		this.ᜁ = A_0;
	}

	// Token: 0x06002C62 RID: 11362 RVA: 0x002220E4 File Offset: 0x002210E4
	public sprᯕ ᜀ(int A_0)
	{
		int num = 0;
		for (;;)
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
				switch (num)
				{
				case 1:
					if (A_0 >= this.ᜀ.Count)
					{
						num = 3;
						continue;
					}
					goto IL_007E;
				case 2:
					num = 1;
					continue;
				case 3:
					goto IL_007C;
				}
				if (A_0 < 0)
				{
					goto IL_005C;
				}
				break;
			}
			num = 2;
		}
		IL_005C:
		return null;
		IL_007C:
		goto IL_005C;
		IL_007E:
		return (sprᯕ)this.ᜀ[A_0];
	}

	// Token: 0x06002C63 RID: 11363 RVA: 0x00222180 File Offset: 0x00221180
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
		return this.ᜀ.Count;
	}

	// Token: 0x06002C64 RID: 11364 RVA: 0x002221C8 File Offset: 0x002211C8
	private sprᯕ ᜀ()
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
		return this.ᜀ(this.ᜀ.Count - 1);
	}

	// Token: 0x06002C65 RID: 11365 RVA: 0x00222218 File Offset: 0x00221218
	public void ᜀ(int A_0, int A_1, bool A_2, bool A_3, bool A_4)
	{
		int num = 0;
		sprᯕ sprᯕ;
		for (;;)
		{
			int num2;
			int num3;
			switch (num)
			{
			case 1:
				num2 = spr\u1AD4.ᜋ((double)((float)A_0 * this.ᜁ));
				num3 = spr\u1AD4.ᜋ((double)((float)A_1 * this.ᜁ));
				num = 4;
				continue;
			case 2:
				return;
			case 3:
				if (this.ᜀ().ᜂ())
				{
					num = 7;
					continue;
				}
				goto IL_018A;
			case 4:
				goto IL_006C;
			case 5:
				if (this.ᜀ() != null)
				{
					num = 6;
					continue;
				}
				goto IL_018A;
			case 6:
				if (true)
				{
				}
				num = 3;
				continue;
			case 7:
				num = 9;
				continue;
			case 8:
				goto IL_006C;
			case 9:
				goto IL_0054;
			}
			if (!A_4)
			{
				num = 1;
				continue;
			}
			num2 = spr\u1AD4.ᜋ((double)((float)A_0 * this.ᜁ)) - this.ᜂ;
			num3 = spr\u1AD4.ᜋ((double)((float)A_1 * this.ᜁ)) - this.ᜃ;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num = 8;
				continue;
			}
			IL_0054:
			if (sprᯕ.ᜂ())
			{
				num = 2;
				continue;
			}
			goto IL_018A;
			IL_006C:
			this.ᜂ += num2;
			this.ᜃ += num3;
			sprᯕ = new sprᯕ(num2, num3, this.ᜂ, this.ᜃ, A_2, A_3);
			num = 5;
		}
		return;
		IL_018A:
		this.ᜀ.Add(sprᯕ);
	}

	// Token: 0x04002308 RID: 8968
	private readonly ArrayList ᜀ;

	// Token: 0x04002309 RID: 8969
	private readonly float ᜁ;

	// Token: 0x0400230A RID: 8970
	private int ᜂ;

	// Token: 0x0400230B RID: 8971
	private int ᜃ;
}
