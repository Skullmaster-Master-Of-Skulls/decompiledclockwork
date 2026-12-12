using System;
using System.Collections;
using Spire.Pdf.Actions;

// Token: 0x020006C3 RID: 1731
internal class sprể
{
	// Token: 0x06003324 RID: 13092 RVA: 0x002A4270 File Offset: 0x002A3270
	internal sprể(IEnumerator A_0)
	{
		this.ᜁ = A_0;
		this.ᜂ();
	}

	// Token: 0x06003325 RID: 13093 RVA: 0x002A429C File Offset: 0x002A329C
	internal void ᜂ()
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
		this.ᜂ.Clear();
		this.ᜁ.Reset();
		this.ᜀ = sprể.ᜄ;
		this.ᜃ = null;
	}

	// Token: 0x06003326 RID: 13094 RVA: 0x002A4300 File Offset: 0x002A3300
	internal bool ᜃ()
	{
		for (;;)
		{
			this.ᜃ = null;
			this.ᜂ.Clear();
			bool flag = true;
			int num = 9;
			for (;;)
			{
				bool flag2;
				bool flag3;
				switch (num)
				{
				case 0:
					goto IL_011B;
				case 1:
					flag2 = this.ᜀ == ((sprᠡ)this.ᜁ.Current).ᜀ();
					goto IL_0184;
				case 2:
					if (!flag3)
					{
						num = 5;
						continue;
					}
					goto IL_00FF;
				case 3:
					if (flag)
					{
						num = 18;
						continue;
					}
					num = 13;
					continue;
				case 4:
					this.ᜀ = ((sprᠡ)this.ᜁ.Current).ᜀ();
					num = 14;
					continue;
				case 5:
					goto IL_01FE;
				case 6:
					goto IL_023B;
				case 7:
					if (flag)
					{
						num = 4;
						continue;
					}
					goto IL_00FF;
				case 8:
					goto IL_0254;
				case 9:
					if (this.ᜀ == sprể.ᜄ)
					{
						num = 17;
						continue;
					}
					goto IL_00FF;
				case 10:
					goto IL_023B;
				case 11:
					if (flag)
					{
						this.ᜀ = ((sprᠡ)this.ᜁ.Current).ᜀ();
						num = 10;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_011B;
					default:
						if (false)
						{
						}
						num = 16;
						continue;
					}
					break;
				case 12:
					if (!flag)
					{
						num = 8;
						continue;
					}
					return true;
				case 13:
					flag2 = false;
					goto IL_0184;
				case 14:
					goto IL_00FF;
				case 15:
					if (flag)
					{
						num = 0;
						continue;
					}
					goto IL_01FE;
				case 16:
					this.ᜀ = sprể.ᜄ;
					num = 6;
					continue;
				case 17:
					flag = this.ᜁ.MoveNext();
					num = 7;
					continue;
				case 18:
					if (true)
					{
					}
					num = 1;
					continue;
				}
				break;
				IL_00FF:
				num = 15;
				continue;
				IL_011B:
				this.ᜂ.Enqueue(this.ᜁ.Current);
				flag = this.ᜁ.MoveNext();
				num = 3;
				continue;
				IL_0184:
				flag3 = flag2;
				num = 2;
				continue;
				IL_01FE:
				num = 11;
				continue;
				IL_023B:
				num = 12;
			}
		}
		IL_0254:
		return this.ᜂ.Count != 0;
	}

	// Token: 0x06003327 RID: 13095 RVA: 0x002A4568 File Offset: 0x002A3568
	internal bool ᜀ()
	{
		int num = 0;
		bool flag;
		for (;;)
		{
			switch (num)
			{
			case 1:
				return flag;
			case 2:
				if (true)
				{
				}
				this.ᜃ = (sprᠡ)this.ᜂ.Dequeue();
				flag = true;
				goto IL_0090;
			case 3:
				return flag;
			}
			if (this.ᜂ.Count == 0)
			{
				this.ᜃ = null;
				flag = false;
				num = 1;
				continue;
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
				num = 2;
				continue;
			}
			IL_0090:
			num = 3;
		}
		return flag;
	}

	// Token: 0x06003328 RID: 13096 RVA: 0x002A4614 File Offset: 0x002A3614
	internal sprᠡ ᜁ()
	{
		int num = 2;
		if (sprᠡ.ᜀ(this.ᜃ, null))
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
				break;
			}
			if (true)
			{
			}
			return this.ᜃ;
		}
		throw new InvalidOperationException(PdfNamedAction.b("ꁿ솁\uf183\uf485慎\uef89\ue28b揄낏슑\uf893\uf795\uf697ﾙ첛\uf19d즟첡킣쎥\udaa7誩\ud9ab삭풯ힱ튳\udfb5횷\udfb9\ud8bb邽", num));
	}

	// Token: 0x06003329 RID: 13097 RVA: 0x002A4684 File Offset: 0x002A3684
	// Note: this type is marked as 'beforefieldinit'.
	static sprể()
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
		sprể.ᜄ = -1;
	}

	// Token: 0x04002835 RID: 10293
	private int ᜀ;

	// Token: 0x04002836 RID: 10294
	private IEnumerator ᜁ;

	// Token: 0x04002837 RID: 10295
	private Queue ᜂ = new Queue();

	// Token: 0x04002838 RID: 10296
	private sprᠡ ᜃ;

	// Token: 0x04002839 RID: 10297
	private static readonly int ᜄ;
}
