using System;

// Token: 0x0200057D RID: 1405
internal class spr\u2186
{
	// Token: 0x06002665 RID: 9829 RVA: 0x001D5D94 File Offset: 0x001D4D94
	internal spr\u2186(spr\u25CD A_0, int A_1, int A_2)
	{
		this.ᜁ = new spr\u205A[A_1];
		for (int i = 0; i < this.ᜁ.Length; i++)
		{
			this.ᜁ[i] = new spr\u205A(A_0);
		}
		int num = A_2 - A_1;
		this.ᜀ = new short[num];
		for (int j = 0; j < this.ᜀ.Length; j++)
		{
			this.ᜀ[j] = A_0.ᜅ();
		}
	}

	// Token: 0x06002666 RID: 9830 RVA: 0x001D5E18 File Offset: 0x001D4E18
	internal spr\u205A ᜀ(int A_0)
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
			if (A_0 >= this.ᜁ.Length)
			{
				spr\u205A spr_u205A = this.ᜁ[this.ᜁ.Length - 1];
				short num = this.ᜀ[A_0 - this.ᜁ.Length];
				return new spr\u205A(spr_u205A.ᜀ, num);
			}
			break;
		}
		return this.ᜁ[A_0];
	}

	// Token: 0x04001F42 RID: 8002
	internal short[] ᜀ;

	// Token: 0x04001F43 RID: 8003
	internal spr\u205A[] ᜁ;
}
