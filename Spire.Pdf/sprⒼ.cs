using System;
using System.IO;
using System.Text;

// Token: 0x0200051C RID: 1308
internal class spr\u24BC : sprᲾ
{
	// Token: 0x0600238A RID: 9098 RVA: 0x001BA0B0 File Offset: 0x001B90B0
	internal spr\u1921 ᜁ()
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

	// Token: 0x0600238B RID: 9099 RVA: 0x001BA0F4 File Offset: 0x001B90F4
	internal void ᜀ(spr\u1921 A_0)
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

	// Token: 0x0600238C RID: 9100 RVA: 0x001BA138 File Offset: 0x001B9138
	internal string ᜀ()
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

	// Token: 0x0600238D RID: 9101 RVA: 0x001BA17C File Offset: 0x001B917C
	internal void ᜀ(string A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x0600238E RID: 9102 RVA: 0x001BA1C0 File Offset: 0x001B91C0
	internal spr\u261B ᜂ()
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

	// Token: 0x0600238F RID: 9103 RVA: 0x001BA204 File Offset: 0x001B9204
	internal void ᜀ(spr\u261B A_0)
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

	// Token: 0x06002390 RID: 9104 RVA: 0x001BA248 File Offset: 0x001B9248
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			this.ᜁ().ᜉ(A_0);
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					short num2 = sprῖ.ᜀ(A_0);
					this.ᜀ(Encoding.ASCII.GetString(A_0.ReadBytes((int)num2)));
					goto IL_0092;
				}
				case 1:
					if (this.ᜁ().ᜀ().ᜀ() != 102)
					{
						goto IL_009F;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0092;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 2:
					goto IL_009D;
				}
				break;
				IL_0092:
				num = 2;
			}
		}
		IL_009D:
		IL_009F:
		this.ᜂ().ᜉ(A_0);
	}

	// Token: 0x06002391 RID: 9105 RVA: 0x001BA300 File Offset: 0x001B9300
	protected override void ᜀ(BinaryWriter A_0)
	{
		for (;;)
		{
			this.ᜁ().ᜉ(A_0);
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00A1;
				case 1:
					if (this.ᜁ().ᜀ().ᜀ() != 102)
					{
						goto IL_00A3;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0096;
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
				case 2:
				{
					byte[] bytes = Encoding.ASCII.GetBytes(this.ᜀ());
					sprῖ.ᜀ(A_0, (short)bytes.Length);
					A_0.Write(bytes);
					goto IL_0096;
				}
				}
				break;
				IL_0096:
				num = 0;
			}
		}
		IL_00A1:
		IL_00A3:
		this.ᜂ().ᜉ(A_0);
	}

	// Token: 0x04001DF0 RID: 7664
	private new spr\u1921 ᜀ = new spr\u1921();

	// Token: 0x04001DF1 RID: 7665
	private string ᜁ = "";

	// Token: 0x04001DF2 RID: 7666
	private spr\u261B ᜂ = new spr\u261B();
}
