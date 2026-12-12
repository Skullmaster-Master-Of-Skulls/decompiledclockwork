using System;
using System.Diagnostics;
using System.Reflection;
using Spire.Pdf.Actions;

// Token: 0x02000A72 RID: 2674
[DebuggerStepThrough]
[DefaultMember("Item")]
internal class sprᢚ
{
	// Token: 0x0600535A RID: 21338 RVA: 0x00434290 File Offset: 0x00433290
	public sprᢚ()
	{
		this.ᜂ = new int[16];
		this.ᜃ = new object[16];
	}

	// Token: 0x0600535B RID: 21339 RVA: 0x004342C0 File Offset: 0x004332C0
	public sprᢚ(int A_0)
	{
		int num = 19;
		base..ctor();
		if (A_0 < 0)
		{
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf890ﶒﲔ\ue396\uf098漢\uf19c\udc9e삠펢쒤쒦삨\udfaa풬", num));
		}
		this.ᜂ = new int[A_0];
		this.ᜃ = new object[A_0];
	}

	// Token: 0x0600535C RID: 21340 RVA: 0x00434310 File Offset: 0x00433310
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
		return this.ᜂ.Length;
	}

	// Token: 0x0600535D RID: 21341 RVA: 0x00434354 File Offset: 0x00433354
	public void ᜈ(int A_0)
	{
		int num = 14;
		int num2 = 6;
		int[] array;
		object[] array2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 < this.ᜁ)
				{
					num2 = 7;
					continue;
				}
				num2 = 9;
				continue;
			case 1:
				num2 = 0;
				continue;
			case 2:
				goto IL_0131;
			case 3:
				goto IL_010E;
			case 4:
				if (true)
				{
				}
				array = new int[A_0];
				array2 = new object[A_0];
				num2 = 5;
				continue;
			case 5:
				if (this.ᜁ > 0)
				{
					num2 = 8;
					continue;
				}
				goto IL_0131;
			case 7:
				goto IL_012F;
			case 8:
				Array.Copy(this.ᜂ, 0, array, 0, this.ᜁ);
				Array.Copy(this.ᜃ, 0, array2, 0, this.ᜁ);
				num2 = 2;
				continue;
			case 9:
				if (A_0 > 0)
				{
					num2 = 4;
					continue;
				}
				this.ᜂ = new int[16];
				this.ᜃ = new object[16];
				num2 = 3;
				continue;
			}
			goto IL_0041;
			IL_004F:
			num2 = 1;
			continue;
			IL_0041:
			if (A_0 != this.ᜂ.Length)
			{
				goto IL_004F;
			}
			break;
			IL_0131:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_004F;
			default:
				goto IL_0147;
			}
		}
		IL_010E:
		return;
		IL_012F:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("懲\uef8dﲏ\ue791\uf193", num));
		IL_0147:
		if (false)
		{
		}
		this.ᜂ = array;
		this.ᜃ = array2;
	}

	// Token: 0x0600535E RID: 21342 RVA: 0x004344E0 File Offset: 0x004334E0
	public int ᜁ()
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

	// Token: 0x0600535F RID: 21343 RVA: 0x00434524 File Offset: 0x00433524
	public object ᜇ(int A_0)
	{
		int num = this.ᜉ(A_0);
		if (num < 0)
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
			return null;
		}
		return this.ᜃ[num];
	}

	// Token: 0x06005360 RID: 21344 RVA: 0x00434578 File Offset: 0x00433578
	public void ᜁ(int A_0, object A_1)
	{
		int num = sprὊ.ᜀ(this.ᜂ, 0, this.ᜁ, A_0);
		if (num >= 0)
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
				break;
			}
			this.ᜃ[num] = A_1;
			return;
		}
		this.ᜀ(~num, A_0, A_1);
	}

	// Token: 0x06005361 RID: 21345 RVA: 0x004345E4 File Offset: 0x004335E4
	public void ᜂ(int A_0, object A_1)
	{
		int num = 9;
		int num2 = sprὊ.ᜀ(this.ᜂ, 0, this.ᜁ, A_0);
		if (num2 >= 0)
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
				break;
			}
			throw new ArgumentException(PdfNamedAction.b("\ue386ﲈﮊ\ue18c\ue68e\uf290\uf292\ue194\uf296", num));
		}
		this.ᜀ(~num2, A_0, A_1);
	}

	// Token: 0x06005362 RID: 21346 RVA: 0x00434660 File Offset: 0x00433660
	public void ᜄ()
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
		this.ᜁ = 0;
		this.ᜂ = new int[16];
		this.ᜃ = new object[16];
	}

	// Token: 0x06005363 RID: 21347 RVA: 0x004346BC File Offset: 0x004336BC
	protected sprᢚ ᜀ()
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
		sprᢚ sprᢚ = (sprᢚ)base.MemberwiseClone();
		sprᢚ.ᜁ = 0;
		sprᢚ.ᜂ = new int[this.ᜂ.Length];
		sprᢚ.ᜃ = new object[this.ᜃ.Length];
		return sprᢚ;
	}

	// Token: 0x06005364 RID: 21348 RVA: 0x00434734 File Offset: 0x00433734
	public bool ᜃ(int A_0)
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
		return this.ᜉ(A_0) >= 0;
	}

	// Token: 0x06005365 RID: 21349 RVA: 0x0043477C File Offset: 0x0043377C
	public bool ᜄ(int A_0)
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
		return this.ᜉ(A_0) >= 0;
	}

	// Token: 0x06005366 RID: 21350 RVA: 0x004347C4 File Offset: 0x004337C4
	public bool ᜀ(object A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return this.ᜁ(A_0) >= 0;
	}

	// Token: 0x06005367 RID: 21351 RVA: 0x0043480C File Offset: 0x0043380C
	private void ᜀ(int A_0)
	{
		int num = 1;
		int num3;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				goto IL_00AC;
			case 2:
				num2 = this.ᜂ.Length * 2;
				goto IL_0091;
			case 3:
				num2 = 16;
				goto IL_0091;
			case 4:
				goto IL_008F;
			case 5:
				num = 2;
				continue;
			case 6:
				if (num3 < A_0)
				{
					num = 0;
					continue;
				}
				goto IL_00BD;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00AC:
				num3 = A_0;
				num = 4;
				continue;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				if (this.ᜂ.Length != 0)
				{
					num = 5;
					continue;
				}
				num = 3;
				continue;
			}
			IL_0091:
			num3 = num2;
			num = 6;
		}
		IL_008F:
		IL_00BD:
		this.ᜈ(num3);
	}

	// Token: 0x06005368 RID: 21352 RVA: 0x004348E0 File Offset: 0x004338E0
	public object ᜁ(int A_0)
	{
		int num = 2;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 >= this.ᜁ)
				{
					num2 = 2;
					continue;
				}
				goto IL_0094;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			case 2:
				goto IL_0092;
			}
			IL_0029:
			if (true)
			{
			}
			if (A_0 >= 0)
			{
				num2 = 1;
				continue;
			}
			break;
			goto IL_0029;
		}
		IL_003F:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue97f\uec81\ue083\ue385\uf087", num));
		IL_0092:
		goto IL_003F;
		IL_0094:
		return this.ᜃ[A_0];
	}

	// Token: 0x06005369 RID: 21353 RVA: 0x0043498C File Offset: 0x0043398C
	public int ᜅ(int A_0)
	{
		int num = 0;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0092;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			case 3:
				if (A_0 >= this.ᜁ)
				{
					num2 = 0;
					continue;
				}
				goto IL_0094;
			}
			IL_0029:
			if (A_0 >= 0)
			{
				if (true)
				{
				}
				num2 = 1;
				continue;
			}
			break;
			goto IL_0029;
		}
		IL_003F:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\u177d\uee7f\ue681\ue183ﺅ", num));
		IL_0092:
		goto IL_003F;
		IL_0094:
		return this.ᜂ[A_0];
	}

	// Token: 0x0600536A RID: 21354 RVA: 0x00434A38 File Offset: 0x00433A38
	public int ᜉ(int A_0)
	{
		int num = sprὊ.ᜀ(this.ᜂ, 0, this.ᜁ, A_0);
		if (num < 0)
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
				break;
			}
			return -1;
		}
		return num;
	}

	// Token: 0x0600536B RID: 21355 RVA: 0x00434A90 File Offset: 0x00433A90
	public int ᜁ(object A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return Array.IndexOf<object>(this.ᜃ, A_0, 0, this.ᜁ);
	}

	// Token: 0x0600536C RID: 21356 RVA: 0x00434AE0 File Offset: 0x00433AE0
	private void ᜀ(int A_0, int A_1, object A_2)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				Array.Copy(this.ᜂ, A_0, this.ᜂ, A_0 + 1, this.ᜁ - A_0);
				Array.Copy(this.ᜃ, A_0, this.ᜃ, A_0 + 1, this.ᜁ - A_0);
				num = 2;
				continue;
			case 2:
				goto IL_0091;
			case 3:
				goto IL_00F1;
			case 4:
				if (A_0 < this.ᜁ)
				{
					num = 0;
					continue;
				}
				goto IL_00F3;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00F1;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					this.ᜀ(this.ᜁ + 1);
					num = 3;
					continue;
				}
				break;
			}
			if (this.ᜁ == this.ᜂ.Length)
			{
				num = 5;
				continue;
			}
			IL_0093:
			num = 4;
			continue;
			IL_00F1:
			goto IL_0093;
		}
		IL_0091:
		IL_00F3:
		this.ᜂ[A_0] = A_1;
		this.ᜃ[A_0] = A_2;
		this.ᜁ++;
	}

	// Token: 0x0600536D RID: 21357 RVA: 0x00434C00 File Offset: 0x00433C00
	public void ᜂ(int A_0)
	{
		int num = 15;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0117;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					Array.Copy(this.ᜂ, A_0 + 1, this.ᜂ, A_0, this.ᜁ - A_0);
					Array.Copy(this.ᜃ, A_0 + 1, this.ᜃ, A_0, this.ᜁ - A_0);
					num2 = 0;
					continue;
				}
				break;
			case 2:
				if (A_0 >= this.ᜁ)
				{
					num2 = 4;
					continue;
				}
				this.ᜁ--;
				if (true)
				{
				}
				num2 = 5;
				continue;
			case 3:
				num2 = 2;
				continue;
			case 4:
				goto IL_00D0;
			case 5:
				if (A_0 < this.ᜁ)
				{
					num2 = 1;
					continue;
				}
				goto IL_0119;
			}
			if (A_0 < 0)
			{
				break;
			}
			num2 = 3;
		}
		IL_009D:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue48c\ue18e\uf590\uf692\ued94", num));
		IL_00D0:
		goto IL_009D;
		IL_0117:
		IL_0119:
		this.ᜂ[this.ᜁ] = 0;
		this.ᜃ[this.ᜁ] = null;
	}

	// Token: 0x0600536E RID: 21358 RVA: 0x00434D44 File Offset: 0x00433D44
	public void ᜆ(int A_0)
	{
		for (;;)
		{
			int num = this.ᜉ(A_0);
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0032;
					default:
						goto IL_0061;
					}
					break;
				case 1:
					this.ᜂ(num);
					num2 = 0;
					continue;
				case 2:
					if (num >= 0)
					{
						goto IL_0032;
					}
					goto IL_0069;
				}
				break;
				IL_0032:
				num2 = 1;
			}
		}
		IL_0061:
		if (false)
		{
		}
		IL_0069:
		if (true)
		{
		}
	}

	// Token: 0x0600536F RID: 21359 RVA: 0x00434DC4 File Offset: 0x00433DC4
	public void ᜀ(int A_0, object A_1)
	{
		int num = 18;
		int num2 = 2;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				break;
			case 1:
				if (A_0 >= this.ᜁ)
				{
					num2 = 3;
					continue;
				}
				goto IL_0094;
			case 3:
				goto IL_0092;
			}
			IL_0031:
			if (A_0 >= 0)
			{
				num2 = 0;
				continue;
			}
			break;
			goto IL_0031;
		}
		IL_003F:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("憐ﲑ\uf093\uf395\ue097", num));
		IL_0092:
		goto IL_003F;
		IL_0094:
		this.ᜃ[A_0] = A_1;
	}

	// Token: 0x06005370 RID: 21360 RVA: 0x00434E70 File Offset: 0x00433E70
	public void ᜂ()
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
		this.ᜈ(this.ᜁ);
	}

	// Token: 0x04003BE0 RID: 15328
	private const int ᜀ = 16;

	// Token: 0x04003BE1 RID: 15329
	private int ᜁ;

	// Token: 0x04003BE2 RID: 15330
	private int[] ᜂ;

	// Token: 0x04003BE3 RID: 15331
	private object[] ᜃ;
}
