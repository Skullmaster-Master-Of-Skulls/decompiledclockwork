using System;
using System.Diagnostics;

// Token: 0x02000746 RID: 1862
[DebuggerDisplay("({OperatorName}, operands={Operands.Length})")]
internal class spr\u17F6 : IDisposable
{
	// Token: 0x06003822 RID: 14370 RVA: 0x002D7794 File Offset: 0x002D6794
	public spr\u17F6(string A_0, string[] A_1)
	{
		this.ᜁ = A_0;
		this.ᜀ = A_1;
	}

	// Token: 0x06003823 RID: 14371 RVA: 0x002D77B8 File Offset: 0x002D67B8
	public spr\u17F6(string A_0, string[] A_1, sprᩏ A_2)
	{
		this.ᜁ = A_0;
		this.ᜀ = A_1;
		this.ᜂ = A_2;
	}

	// Token: 0x06003824 RID: 14372 RVA: 0x002D77E0 File Offset: 0x002D67E0
	internal string[] ᜂ()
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

	// Token: 0x06003825 RID: 14373 RVA: 0x002D7824 File Offset: 0x002D6824
	internal void ᜀ(string[] A_0)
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

	// Token: 0x06003826 RID: 14374 RVA: 0x002D7868 File Offset: 0x002D6868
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

	// Token: 0x06003827 RID: 14375 RVA: 0x002D78AC File Offset: 0x002D68AC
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

	// Token: 0x06003828 RID: 14376 RVA: 0x002D78F0 File Offset: 0x002D68F0
	internal sprᩏ ᜁ()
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

	// Token: 0x06003829 RID: 14377 RVA: 0x002D7934 File Offset: 0x002D6934
	internal void ᜀ(sprᩏ A_0)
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

	// Token: 0x0600382A RID: 14378 RVA: 0x002D7978 File Offset: 0x002D6978
	public void ᜃ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return;
			case 2:
				this.ᜂ.ᜆ().Dispose();
				this.ᜂ = null;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 1;
					continue;
				}
				break;
			}
			IL_001C:
			if (true)
			{
			}
			if (this.ᜂ != null)
			{
				num = 2;
				continue;
			}
			break;
			goto IL_001C;
		}
	}

	// Token: 0x04002A0B RID: 10763
	private string[] ᜀ;

	// Token: 0x04002A0C RID: 10764
	private string ᜁ;

	// Token: 0x04002A0D RID: 10765
	private sprᩏ ᜂ;
}
