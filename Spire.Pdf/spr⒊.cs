using System;
using System.Collections;
using System.Reflection;
using Spire.Pdf.Actions;

// Token: 0x02000427 RID: 1063
[DefaultMember("Item")]
internal abstract class spr\u248A : spr᪑
{
	// Token: 0x06001B00 RID: 6912 RVA: 0x00153308 File Offset: 0x00152308
	public spr᪑ ᜀ(int A_0)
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
		return (spr᪑)this.ᜀ[A_0];
	}

	// Token: 0x06001B01 RID: 6913 RVA: 0x00153354 File Offset: 0x00152354
	public int ᜉ()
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

	// Token: 0x06001B02 RID: 6914 RVA: 0x0015339C File Offset: 0x0015239C
	public override void ᜀ(sprᢿ A_0)
	{
		for (;;)
		{
			int i = 0;
			int num = 3;
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					while (i < this.ᜀ.Count)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							if (false)
							{
							}
							if (true)
							{
							}
							spr᪑ spr᪑ = (spr᪑)this.ᜀ[i];
							spr᪑.ᜀ(A_0);
							i++;
							num = 2;
							goto IL_0002;
						}
						}
					}
					num = 1;
					continue;
				case 1:
					return;
				case 2:
					goto IL_0024;
				case 3:
					goto IL_0024;
				}
				break;
				IL_0024:
				num = 0;
			}
		}
	}

	// Token: 0x06001B03 RID: 6915 RVA: 0x00153448 File Offset: 0x00152448
	public void ᜀ(int A_0, spr᪑ A_1)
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
		A_1.ᜀ(this);
		this.ᜀ.Insert(A_0, A_1);
	}

	// Token: 0x06001B04 RID: 6916 RVA: 0x00153498 File Offset: 0x00152498
	public int ᜁ(spr᪑ A_0)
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
		A_0.ᜀ(this);
		return this.ᜀ.Add(A_0);
	}

	// Token: 0x06001B05 RID: 6917 RVA: 0x001534E8 File Offset: 0x001524E8
	public void ᜀ(spr᪑[] A_0)
	{
		for (;;)
		{
			int i = 0;
			int num = 2;
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					while (i < A_0.Length)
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
							this.ᜁ(A_0[i]);
							i++;
							num = 3;
							goto IL_0002;
						}
					}
					num = 1;
					continue;
				case 1:
					return;
				case 2:
					if (true)
					{
					}
					goto IL_002C;
				case 3:
					goto IL_002C;
				}
				break;
				IL_002C:
				num = 0;
			}
		}
	}

	// Token: 0x06001B06 RID: 6918 RVA: 0x00153578 File Offset: 0x00152578
	public void ᜁ(int A_0)
	{
		int num = 18;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_009A;
			case 2:
				num2 = 3;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0035;
				default:
					if (false)
					{
					}
					if (A_0 >= this.ᜀ.Count)
					{
						num2 = 1;
						continue;
					}
					goto IL_009C;
				}
				break;
			}
			goto IL_0029;
			IL_0035:
			num2 = 2;
			continue;
			IL_0029:
			if (true)
			{
			}
			if (0 <= A_0)
			{
				goto IL_0035;
			}
			break;
		}
		IL_003F:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("憐ﲑ\uf093\uf395\ue097", num));
		IL_009A:
		goto IL_003F;
		IL_009C:
		this.ᜀ.RemoveAt(A_0);
	}

	// Token: 0x06001B07 RID: 6919 RVA: 0x00153630 File Offset: 0x00152630
	public void ᜈ()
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
		this.ᜀ.Clear();
	}

	// Token: 0x06001B08 RID: 6920 RVA: 0x00153678 File Offset: 0x00152678
	public int ᜀ(spr᪑ A_0)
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
		return this.ᜀ.IndexOf(A_0);
	}

	// Token: 0x06001B09 RID: 6921 RVA: 0x001536C0 File Offset: 0x001526C0
	public override spr᪑ ᜄ()
	{
		switch (0)
		{
		default:
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_006A:
				goto IL_006C;
			default:
				if (false)
				{
				}
				goto IL_004D;
			}
			int num;
			int num2;
			ArrayList arrayList;
			for (;;)
			{
				IL_0036:
				switch (num)
				{
				case 0:
					goto IL_00C5;
				case 1:
				{
					if (num2 >= this.ᜀ.Count)
					{
						num = 2;
						continue;
					}
					if (true)
					{
					}
					spr᪑ spr᪑ = (spr᪑)this.ᜀ[num2];
					arrayList.Insert(num2, spr᪑.ᜄ());
					num2++;
					num = 0;
					continue;
				}
				case 2:
					goto IL_008C;
				case 3:
					goto IL_006A;
				}
				goto IL_004D;
			}
			IL_008C:
			spr\u248A spr_u248A;
			spr_u248A.ᜀ = arrayList;
			return spr_u248A;
			IL_00C5:
			goto IL_006C;
			IL_004D:
			spr_u248A = (spr\u248A)base.MemberwiseClone();
			arrayList = new ArrayList();
			num2 = 0;
			num = 3;
			goto IL_0036;
			IL_006C:
			num = 1;
			goto IL_0036;
		}
		}
	}

	// Token: 0x04001908 RID: 6408
	private new ArrayList ᜀ = new ArrayList();
}
