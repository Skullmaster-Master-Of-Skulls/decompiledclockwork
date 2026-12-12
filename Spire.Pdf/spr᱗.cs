using System;
using System.IO;

// Token: 0x02000527 RID: 1319
internal class spr᱗ : sprᲾ
{
	// Token: 0x060023D4 RID: 9172 RVA: 0x001BBB90 File Offset: 0x001BAB90
	public int ᜀ()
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

	// Token: 0x060023D5 RID: 9173 RVA: 0x001BBBD4 File Offset: 0x001BABD4
	public byte ᜁ()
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

	// Token: 0x060023D6 RID: 9174 RVA: 0x001BBC18 File Offset: 0x001BAC18
	public spr\u20EA ᜂ()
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
		return this.ᜅ;
	}

	// Token: 0x060023D7 RID: 9175 RVA: 0x001BBC5C File Offset: 0x001BAC5C
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			this.ᜀ = A_0.ReadInt32();
			uint num = A_0.ReadUInt32();
			this.ᜁ = (byte)(num & 15U);
			this.ᜂ = (num & 16U) == 16U;
			this.ᜃ = (num & 32U) == 32U;
			this.ᜄ = (byte)((num >> 6) & 255U);
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.ᜅ = new spr\u20EA();
					this.ᜅ.ᜉ(A_0);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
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
				case 1:
					return;
				case 2:
					if (this.ᜃ)
					{
						num2 = 0;
						continue;
					}
					return;
				}
				break;
			}
		}
	}

	// Token: 0x060023D8 RID: 9176 RVA: 0x001BBD34 File Offset: 0x001BAD34
	protected override void ᜀ(BinaryWriter A_0)
	{
		for (;;)
		{
			A_0.Write(this.ᜀ);
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					A_0.Write((uint)((int)(this.ᜁ | (this.ᜂ ? 16 : 0) | (this.ᜃ ? 32 : 0)) | ((int)this.ᜄ << 6)));
					num = 2;
					continue;
				case 1:
					goto IL_00AD;
				case 2:
					if (this.ᜃ)
					{
						num = 3;
						continue;
					}
					goto IL_00AD;
				case 3:
					if (true)
					{
					}
					this.ᜅ.ᜉ(A_0);
					goto IL_00A0;
				}
				break;
				IL_00A0:
				num = 1;
				continue;
				IL_00AD:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A0;
				default:
					goto IL_00C3;
				}
			}
		}
		IL_00C3:
		if (false)
		{
		}
	}

	// Token: 0x04001E1F RID: 7711
	private new int ᜀ;

	// Token: 0x04001E20 RID: 7712
	private byte ᜁ;

	// Token: 0x04001E21 RID: 7713
	private bool ᜂ;

	// Token: 0x04001E22 RID: 7714
	private bool ᜃ;

	// Token: 0x04001E23 RID: 7715
	private byte ᜄ;

	// Token: 0x04001E24 RID: 7716
	private spr\u20EA ᜅ;
}
