using System;
using System.IO;

// Token: 0x02000529 RID: 1321
internal class spr\u2540 : sprᲾ
{
	// Token: 0x060023DB RID: 9179 RVA: 0x001BBE20 File Offset: 0x001BAE20
	internal ushort ᜀ()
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

	// Token: 0x060023DC RID: 9180 RVA: 0x001BBE64 File Offset: 0x001BAE64
	internal void ᜀ(ushort A_0)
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
			if (true)
			{
			}
			this.ᜀ = A_0;
			this.ᜁ = null;
			switch (this.ᜀ)
			{
			case 1:
				this.ᜁ = new spr\u2526();
				return;
			case 2:
				this.ᜁ = new spr\u25D2();
				return;
			case 3:
				break;
			case 4:
				this.ᜁ = new sprᥭ();
				return;
			default:
				return;
			}
			break;
		}
		this.ᜁ = new spr\u226F();
	}

	// Token: 0x060023DD RID: 9181 RVA: 0x001BBF00 File Offset: 0x001BAF00
	internal sprᲾ ᜁ()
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
		return this.ᜁ;
	}

	// Token: 0x060023DE RID: 9182 RVA: 0x001BBF44 File Offset: 0x001BAF44
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			IL_0000:
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 1:
					this.ᜁ().ᜉ(A_0);
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
					return;
				}
				if (this.ᜁ() == null)
				{
					return;
				}
				num = 1;
			}
		}
	}

	// Token: 0x060023DF RID: 9183 RVA: 0x001BBFC4 File Offset: 0x001BAFC4
	protected override void ᜀ(BinaryWriter A_0)
	{
		for (;;)
		{
			IL_0000:
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 1:
					return;
				case 2:
					if (true)
					{
					}
					this.ᜁ().ᜉ(A_0);
					num = 1;
					continue;
				}
				if (this.ᜁ() == null)
				{
					return;
				}
				num = 2;
			}
		}
	}

	// Token: 0x04001E25 RID: 7717
	private new ushort ᜀ;

	// Token: 0x04001E26 RID: 7718
	private sprᲾ ᜁ;
}
