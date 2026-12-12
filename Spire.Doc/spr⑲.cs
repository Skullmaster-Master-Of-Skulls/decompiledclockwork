using System;
using Spire.CompoundFile.Doc;

// Token: 0x020003FB RID: 1019
[CLSCompliant(false)]
internal class spr\u2472 : spr\u23F8
{
	// Token: 0x060038EC RID: 14572 RVA: 0x003530C8 File Offset: 0x003520C8
	internal spr\u2472()
	{
	}

	// Token: 0x060038ED RID: 14573 RVA: 0x003530DC File Offset: 0x003520DC
	internal spr\u2472(byte[] A_0, int A_1, int A_2)
		: base(A_0, A_1, A_2)
	{
	}

	// Token: 0x060038EE RID: 14574 RVA: 0x003530F4 File Offset: 0x003520F4
	internal byte[] ᜀ()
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

	// Token: 0x060038EF RID: 14575 RVA: 0x00353138 File Offset: 0x00352138
	internal override int ᜇ()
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
		return this.ᜀ.Length;
	}

	// Token: 0x060038F0 RID: 14576 RVA: 0x0035317C File Offset: 0x0035217C
	internal override void ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 8;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_009D;
			case 1:
				if (true)
				{
				}
				if (A_1 > A_0.Length)
				{
					num2 = 11;
					continue;
				}
				num2 = 13;
				continue;
			case 2:
				num2 = 1;
				continue;
			case 3:
				goto IL_0060;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01AB;
				default:
					if (false)
					{
					}
					if (this.ᜀ.Length != A_2)
					{
						num2 = 10;
						continue;
					}
					goto IL_01BB;
				}
				break;
			case 5:
				num2 = 4;
				continue;
			case 6:
				if (this.ᜀ != null)
				{
					num2 = 5;
					continue;
				}
				goto IL_0138;
			case 7:
				num2 = 14;
				continue;
			case 8:
				if (A_1 >= 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_0151;
			case 10:
				goto IL_0138;
			case 11:
				goto IL_0197;
			case 12:
				goto IL_014F;
			case 13:
				if (A_2 >= 0)
				{
					goto IL_01AB;
				}
				goto IL_0124;
			case 14:
				if (A_2 + A_1 > A_0.Length)
				{
					num2 = 0;
					continue;
				}
				num2 = 6;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			num2 = 8;
			continue;
			IL_0138:
			this.ᜀ = new byte[A_2];
			num2 = 12;
			continue;
			IL_01AB:
			num2 = 7;
		}
		IL_0060:
		throw new ArgumentNullException(ClipboardData.b("\u0f6dɯqび\u1775౷᭹", num));
		IL_009D:
		IL_0124:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ݭ㍯ᵱųᡵ౷", num));
		IL_014F:
		goto IL_01BB;
		IL_0151:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ݭ㽯ᑱታյᵷ\u0e79", num), ClipboardData.b("㡭ᅯṱų፵塷\u1979ᵻၽꁿ\uec81\ueb83\uf285ꢇ\ue889\ue98b꺍ﲏ\uf791\ue793\ue595뢗ꪙ벛ﾝ캟욡蒣솥\udaa7쾩춫\udaad햯삱钳ힵ쪷좹\uf8bb\udfbd뒿ꏁ\ueac3諅귇\ua4c9ꯋ뫍룏", num));
		IL_0197:
		goto IL_0151;
		IL_01BB:
		Array.Copy(A_0, A_1, this.ᜀ, 0, A_2);
	}

	// Token: 0x04002A98 RID: 10904
	private new byte[] ᜀ;
}
