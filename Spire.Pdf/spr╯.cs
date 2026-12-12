using System;
using System.IO;

// Token: 0x020006D4 RID: 1748
internal class spr\u256F : sprᲾ
{
	// Token: 0x060033A5 RID: 13221 RVA: 0x002A7C20 File Offset: 0x002A6C20
	public bool ᜀ()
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

	// Token: 0x060033A6 RID: 13222 RVA: 0x002A7C64 File Offset: 0x002A6C64
	public void ᜀ(bool A_0)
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

	// Token: 0x060033A7 RID: 13223 RVA: 0x002A7CA8 File Offset: 0x002A6CA8
	internal short ᜁ()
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

	// Token: 0x060033A8 RID: 13224 RVA: 0x002A7CEC File Offset: 0x002A6CEC
	internal void ᜀ(short A_0)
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

	// Token: 0x060033A9 RID: 13225 RVA: 0x002A7D30 File Offset: 0x002A6D30
	internal spr\u187C ᜂ()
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

	// Token: 0x060033AA RID: 13226 RVA: 0x002A7D74 File Offset: 0x002A6D74
	internal void ᜀ(spr\u187C A_0)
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

	// Token: 0x060033AB RID: 13227 RVA: 0x002A7DB8 File Offset: 0x002A6DB8
	protected override void ᜀ(BinaryReader A_0)
	{
		this.ᜀ(A_0.ReadInt16());
		if (this.ᜁ() == 0)
		{
			for (;;)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_003E;
				}
			}
			IL_003E:
			if (false)
			{
			}
			return;
		}
		this.ᜂ = false;
		this.ᜂ().ᜉ(A_0);
	}

	// Token: 0x060033AC RID: 13228 RVA: 0x002A7E20 File Offset: 0x002A6E20
	protected override void ᜀ(BinaryWriter A_0)
	{
		for (;;)
		{
			A_0.Write(this.ᜁ());
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜁ() == 0)
					{
						return;
					}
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
						num = 2;
						continue;
					}
					break;
				case 1:
					return;
				case 2:
					this.ᜂ().ᜉ(A_0);
					num = 1;
					continue;
				}
				break;
			}
		}
	}

	// Token: 0x04002859 RID: 10329
	private new short ᜀ;

	// Token: 0x0400285A RID: 10330
	private spr\u187C ᜁ = new spr\u187C();

	// Token: 0x0400285B RID: 10331
	private bool ᜂ = true;
}
