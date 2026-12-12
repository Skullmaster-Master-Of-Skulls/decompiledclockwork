using System;
using System.Threading;

// Token: 0x02000512 RID: 1298
internal class sprᤀ
{
	// Token: 0x06002321 RID: 8993 RVA: 0x001B352C File Offset: 0x001B252C
	public void ᜀ(EventHandler A_0)
	{
		for (;;)
		{
			EventHandler eventHandler = this.ᜄ;
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_005C;
				case 1:
					goto IL_002D;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005C;
					default:
						goto IL_007E;
					}
					break;
				}
				break;
				IL_002D:
				EventHandler eventHandler2 = eventHandler;
				EventHandler eventHandler3 = (EventHandler)Delegate.Combine(eventHandler2, A_0);
				eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.ᜄ, eventHandler3, eventHandler2);
				num = 0;
				continue;
				IL_005C:
				if (eventHandler != eventHandler2)
				{
					goto IL_002D;
				}
				num = 2;
			}
		}
		IL_007E:
		if (false)
		{
		}
	}

	// Token: 0x06002322 RID: 8994 RVA: 0x001B35C0 File Offset: 0x001B25C0
	public void ᜁ(EventHandler A_0)
	{
		for (;;)
		{
			EventHandler eventHandler = this.ᜄ;
			if (true)
			{
			}
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005C;
					default:
						goto IL_007E;
					}
					break;
				case 1:
					goto IL_005C;
				case 2:
					goto IL_002D;
				}
				break;
				IL_002D:
				EventHandler eventHandler2 = eventHandler;
				EventHandler eventHandler3 = (EventHandler)Delegate.Remove(eventHandler2, A_0);
				eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.ᜄ, eventHandler3, eventHandler2);
				num = 1;
				continue;
				IL_005C:
				if (eventHandler != eventHandler2)
				{
					goto IL_002D;
				}
				num = 0;
			}
		}
		IL_007E:
		if (false)
		{
		}
	}

	// Token: 0x06002323 RID: 8995 RVA: 0x001B3654 File Offset: 0x001B2654
	public int ᜄ()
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

	// Token: 0x06002324 RID: 8996 RVA: 0x001B3698 File Offset: 0x001B2698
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

	// Token: 0x06002325 RID: 8997 RVA: 0x001B36DC File Offset: 0x001B26DC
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
		return this.ᜁ;
	}

	// Token: 0x06002326 RID: 8998 RVA: 0x001B3720 File Offset: 0x001B2720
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
		this.ᜁ = A_0;
	}

	// Token: 0x06002327 RID: 8999 RVA: 0x001B3764 File Offset: 0x001B2764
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

	// Token: 0x06002328 RID: 9000 RVA: 0x001B37A8 File Offset: 0x001B27A8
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

	// Token: 0x06002329 RID: 9001 RVA: 0x001B37EC File Offset: 0x001B27EC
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
		return this.ᜃ;
	}

	// Token: 0x0600232A RID: 9002 RVA: 0x001B3830 File Offset: 0x001B2830
	public void ᜂ(int A_0)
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

	// Token: 0x0600232B RID: 9003 RVA: 0x001B3874 File Offset: 0x001B2874
	public void ᜀ()
	{
		if (true)
		{
		}
		int num = 1;
		for (;;)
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
				switch (num)
				{
				case 0:
					goto IL_0052;
				case 2:
					return;
				}
				if (this.ᜄ != null)
				{
					num = 0;
					continue;
				}
				return;
			}
			IL_0052:
			this.ᜄ(this, new EventArgs());
			num = 2;
		}
	}

	// Token: 0x04001DC3 RID: 7619
	private int ᜀ;

	// Token: 0x04001DC4 RID: 7620
	private int ᜁ;

	// Token: 0x04001DC5 RID: 7621
	private int ᜂ;

	// Token: 0x04001DC6 RID: 7622
	private int ᜃ;

	// Token: 0x04001DC7 RID: 7623
	private EventHandler ᜄ;
}
