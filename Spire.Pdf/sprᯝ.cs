using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using Spire.Pdf.Actions;

// Token: 0x02000C22 RID: 3106
[DefaultMember("Item")]
internal class sprᯝ : IDictionary, ICloneable
{
	// Token: 0x06005F6C RID: 24428 RVA: 0x004BCD4C File Offset: 0x004BBD4C
	public sprᯝ()
	{
		this.ᜁ = new object[16];
		this.ᜂ = new Dictionary<object, object>(16);
	}

	// Token: 0x06005F6D RID: 24429 RVA: 0x004BCD7C File Offset: 0x004BBD7C
	public sprᯝ(int A_0)
	{
		int num = 17;
		base..ctor();
		if (A_0 < 0)
		{
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue68eﾐ朗\ue194ﺖ\uf898\uf79a\ude9cﺞ토슢욤캦\udda8튪", num));
		}
		this.ᜁ = new object[A_0];
		this.ᜂ = new Dictionary<object, object>(A_0);
	}

	// Token: 0x06005F6E RID: 24430 RVA: 0x004BCDCC File Offset: 0x004BBDCC
	public sprᯝ(IComparer A_0)
		: this()
	{
		if (A_0 != null)
		{
			this.ᜅ = A_0;
		}
	}

	// Token: 0x06005F6F RID: 24431 RVA: 0x004BCDF0 File Offset: 0x004BBDF0
	public sprᯝ(IComparer A_0, int A_1)
		: this(A_0)
	{
		this.ᜄ(A_1);
	}

	// Token: 0x06005F70 RID: 24432 RVA: 0x004BCE0C File Offset: 0x004BBE0C
	public sprᯝ(IDictionary A_0)
		: this(A_0, null)
	{
	}

	// Token: 0x06005F71 RID: 24433 RVA: 0x004BCE24 File Offset: 0x004BBE24
	public sprᯝ(IDictionary A_0, IComparer A_1)
	{
		int num = 0;
		this..ctor(A_1, (A_0 != null) ? A_0.Count : 0);
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\u1a7d", num));
		}
		throw new NotImplementedException();
	}

	// Token: 0x06005F72 RID: 24434 RVA: 0x004BCE70 File Offset: 0x004BBE70
	public virtual int ᜀ()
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
		return this.ᜁ.Length;
	}

	// Token: 0x06005F73 RID: 24435 RVA: 0x004BCEB4 File Offset: 0x004BBEB4
	public virtual void ᜄ(int A_0)
	{
		int num = 4;
		int num2 = 6;
		object[] array;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0135;
			case 1:
				if (true)
				{
				}
				array = new object[A_0];
				num2 = 5;
				continue;
			case 2:
				Array.Copy(this.ᜁ, 0, array, 0, this.ᜃ);
				num2 = 8;
				continue;
			case 3:
				goto IL_0120;
			case 4:
				num2 = 9;
				continue;
			case 5:
				if (this.ᜃ > 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_0122;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0135;
				default:
					goto IL_00F9;
				}
				break;
			case 8:
				goto IL_0078;
			case 9:
				if (A_0 < this.ᜃ)
				{
					num2 = 3;
					continue;
				}
				num2 = 0;
				continue;
			}
			if (A_0 != this.ᜁ.Length)
			{
				num2 = 4;
				continue;
			}
			return;
			IL_0135:
			if (A_0 > 0)
			{
				num2 = 1;
			}
			else
			{
				this.ᜁ = new object[16];
				num2 = 7;
			}
		}
		IL_0078:
		goto IL_0122;
		IL_00F9:
		if (false)
		{
		}
		return;
		IL_0120:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf481\ue583\uea85ﶇ\uef89", num));
		IL_0122:
		this.ᜁ = array;
	}

	// Token: 0x06005F74 RID: 24436 RVA: 0x004BD00C File Offset: 0x004BC00C
	public virtual int get_Count()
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
		return this.ᜃ;
	}

	// Token: 0x06005F75 RID: 24437 RVA: 0x004BD050 File Offset: 0x004BC050
	public virtual ICollection ᜋ()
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
		return this.ᜆ();
	}

	// Token: 0x06005F76 RID: 24438 RVA: 0x004BD094 File Offset: 0x004BC094
	public virtual ICollection ᜌ()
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
		return this.ᜈ();
	}

	// Token: 0x06005F77 RID: 24439 RVA: 0x004BD0D8 File Offset: 0x004BC0D8
	public virtual bool ᜃ()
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
		return false;
	}

	// Token: 0x06005F78 RID: 24440 RVA: 0x004BD114 File Offset: 0x004BC114
	public virtual bool ᜁ()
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
		return false;
	}

	// Token: 0x06005F79 RID: 24441 RVA: 0x004BD150 File Offset: 0x004BC150
	public virtual bool get_IsSynchronized()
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
		return false;
	}

	// Token: 0x06005F7A RID: 24442 RVA: 0x004BD18C File Offset: 0x004BC18C
	public virtual object get_SyncRoot()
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
		return this;
	}

	// Token: 0x06005F7B RID: 24443 RVA: 0x004BD1C8 File Offset: 0x004BC1C8
	public virtual object ᜅ(object A_0)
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
		return this.ᜂ[A_0];
	}

	// Token: 0x06005F7C RID: 24444 RVA: 0x004BD210 File Offset: 0x004BC210
	public virtual void ᜀ(object A_0, object A_1)
	{
		int num = 4;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				this.ᜂ[A_0] = A_1;
				num2 = 1;
				continue;
			case 1:
				goto IL_005B;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BF;
				default:
					goto IL_009D;
				}
				break;
			case 3:
				if (true)
				{
				}
				break;
			case 4:
				if (this.ᜂ.ContainsKey(A_0))
				{
					num2 = 0;
					continue;
				}
				this.ᜁ(A_0, A_1);
				goto IL_00BF;
			case 5:
				goto IL_00CA;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 4;
			continue;
			IL_00BF:
			num2 = 5;
		}
		IL_005B:
		goto IL_00CC;
		IL_009D:
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue981\ue183ﾅ", num));
		IL_00CA:
		IL_00CC:
		this.ᜄ++;
	}

	// Token: 0x06005F7D RID: 24445 RVA: 0x004BD2F8 File Offset: 0x004BC2F8
	public static sprᯝ ᜀ(sprᯝ A_0)
	{
		int num = 15;
		if (A_0 == null)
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
			throw new ArgumentNullException(PdfNamedAction.b("\ue18c\ue68e\ue290\ue792", num));
		}
		return new sprᯝ.ᜀ(A_0);
	}

	// Token: 0x06005F7E RID: 24446 RVA: 0x004BD35C File Offset: 0x004BC35C
	public virtual void ᜁ(object A_0, object A_1)
	{
		int num = 10;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (this.ᜂ.ContainsKey(A_0))
				{
					num2 = 2;
					continue;
				}
				goto IL_00AC;
			case 2:
				goto IL_007A;
			case 3:
				goto IL_003C;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_003C:
		throw new ArgumentNullException(PdfNamedAction.b("\ue387\uef89\uf58b", num));
		IL_007A:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			IL_00AC:
			int num3 = Array.BinarySearch(this.ᜁ, 0, this.ᜃ, A_0, this.ᜅ);
			this.ᜀ(~num3, A_0, A_1);
			return;
		}
		default:
			if (false)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("첇ﾉﲋ\ue28d憐\uf191\uf593\ue295ﶗﺙ", num));
		}
	}

	// Token: 0x06005F7F RID: 24447 RVA: 0x004BD43C File Offset: 0x004BC43C
	public virtual void ᜄ()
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
		this.ᜄ++;
		this.ᜃ = 0;
		this.ᜁ = new object[16];
		this.ᜂ = new Dictionary<object, object>(16);
	}

	// Token: 0x06005F80 RID: 24448 RVA: 0x004BD4A8 File Offset: 0x004BC4A8
	public virtual object ᜅ()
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
		sprᯝ sprᯝ = new sprᯝ(this.ᜃ);
		Array.Copy(this.ᜁ, 0, sprᯝ.ᜁ, 0, this.ᜃ);
		sprᯝ.ᜂ = new Dictionary<object, object>(this.ᜂ);
		sprᯝ.ᜃ = this.ᜃ;
		sprᯝ.ᜄ = this.ᜄ;
		sprᯝ.ᜅ = this.ᜅ;
		return sprᯝ;
	}

	// Token: 0x06005F81 RID: 24449 RVA: 0x004BD540 File Offset: 0x004BC540
	public sprᯝ ᜉ()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			sprᯝ sprᯝ;
			for (;;)
			{
				int count = this.get_Count();
				sprᯝ = new sprᯝ(count + 1);
				int num = 0;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_004C;
					case 1:
						goto IL_004C;
					case 2:
					{
						IL_0071:
						if (num >= count)
						{
							num2 = 3;
							continue;
						}
						object obj = this.ᜂ(num);
						obj = ((ICloneable)obj).Clone();
						sprᯝ.ᜁ(this.ᜁ(num), obj);
						num++;
						num2 = 0;
						continue;
					}
					case 3:
						return sprᯝ;
					}
					break;
					IL_004C:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0071;
					default:
						if (false)
						{
						}
						num2 = 2;
						break;
					}
				}
			}
			return sprᯝ;
		}
		}
	}

	// Token: 0x06005F82 RID: 24450 RVA: 0x004BD60C File Offset: 0x004BC60C
	public virtual bool ᜀ(object A_0)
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
		return this.ᜂ.ContainsKey(A_0);
	}

	// Token: 0x06005F83 RID: 24451 RVA: 0x004BD654 File Offset: 0x004BC654
	public virtual bool ᜁ(object A_0)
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
		return this.ᜂ.ContainsKey(A_0);
	}

	// Token: 0x06005F84 RID: 24452 RVA: 0x004BD69C File Offset: 0x004BC69C
	public virtual bool ᜃ(object A_0)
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
		return this.ᜂ.ContainsValue(A_0);
	}

	// Token: 0x06005F85 RID: 24453 RVA: 0x004BD6E4 File Offset: 0x004BC6E4
	public virtual void CopyTo(Array array, int arrayIndex)
	{
		int num = 15;
		int num2 = 10;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00FC;
				default:
					goto IL_0114;
				}
				break;
			case 1:
				if (arrayIndex < 0)
				{
					num2 = 9;
					continue;
				}
				num2 = 6;
				continue;
			case 2:
			{
				int num3;
				if (num3 >= this.get_Count())
				{
					num2 = 4;
					continue;
				}
				DictionaryEntry dictionaryEntry = new DictionaryEntry(this.ᜁ[num3], this.ᜂ[this.ᜁ[num3]]);
				array.SetValue(dictionaryEntry, num3 + arrayIndex);
				num3++;
				num2 = 8;
				continue;
			}
			case 3:
				goto IL_0134;
			case 4:
				return;
			case 5:
				if (array.Rank != 1)
				{
					num2 = 7;
					continue;
				}
				num2 = 1;
				continue;
			case 6:
			{
				if (array.Length - arrayIndex < this.get_Count())
				{
					num2 = 11;
					continue;
				}
				int num3 = 0;
				num2 = 3;
				continue;
			}
			case 7:
				goto IL_00B7;
			case 8:
				goto IL_00FC;
			case 9:
				goto IL_017F;
			case 11:
				goto IL_0090;
			}
			if (array == null)
			{
				if (true)
				{
				}
				num2 = 0;
				continue;
			}
			num2 = 5;
			continue;
			IL_0134:
			num2 = 2;
			continue;
			IL_00FC:
			goto IL_0134;
		}
		IL_0090:
		throw new ArgumentException();
		IL_00B7:
		throw new ArgumentException();
		IL_0114:
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\uec8cﶎ\ue390\uf292\uec94", num));
		IL_017F:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uec8cﶎ\ue390\uf292\uec94\ude96\uf798ﾚ\uf89c\ue79e", num));
	}

	// Token: 0x06005F86 RID: 24454 RVA: 0x004BD88C File Offset: 0x004BC88C
	public virtual object ᜂ(int A_0)
	{
		int num = 16;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_006C;
			case 1:
				if (A_0 >= this.ᜃ)
				{
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004B;
				default:
					goto IL_008E;
				}
				break;
			case 2:
				goto IL_004B;
			}
			if (A_0 >= 0)
			{
				num2 = 2;
				continue;
			}
			break;
			IL_004B:
			num2 = 1;
		}
		IL_0037:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue78dﺏ\uf691\uf193\uee95", num));
		IL_006C:
		goto IL_0037;
		IL_008E:
		if (false)
		{
		}
		return this.ᜂ[this.ᜁ[A_0]];
	}

	// Token: 0x06005F87 RID: 24455 RVA: 0x004BD940 File Offset: 0x004BC940
	public virtual object ᜁ(int A_0)
	{
		int num = 6;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 >= this.ᜃ)
				{
					num2 = 2;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004B;
				default:
					goto IL_0086;
				}
				break;
			case 1:
				goto IL_004B;
			case 2:
				goto IL_0064;
			}
			if (A_0 >= 0)
			{
				num2 = 1;
				continue;
			}
			break;
			IL_004B:
			num2 = 0;
		}
		IL_0037:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ued83\ue885\uec87\uef89\uf48b", num));
		IL_0064:
		goto IL_0037;
		IL_0086:
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜁ[A_0];
	}

	// Token: 0x06005F88 RID: 24456 RVA: 0x004BD9EC File Offset: 0x004BC9EC
	public virtual IList ᜆ()
	{
		if (true)
		{
		}
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0056;
					}
				}
				IL_0056:
				if (false)
				{
				}
				this.ᜆ = new sprᯝ.ᜂ(this);
				num = 1;
				continue;
			case 1:
				goto IL_0070;
			}
			if (this.ᜆ != null)
			{
				break;
			}
			num = 0;
		}
		IL_0070:
		return this.ᜆ;
	}

	// Token: 0x06005F89 RID: 24457 RVA: 0x004BDA74 File Offset: 0x004BCA74
	public virtual IList ᜈ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0063;
			case 1:
				goto IL_0061;
			case 3:
				goto IL_007F;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0063:
				if (true)
				{
				}
				this.ᜇ = new sprᯝ.ᜃ(this);
				num = 3;
				break;
			default:
				if (false)
				{
				}
				if (this.ᜇ == null)
				{
					num = 0;
				}
				else
				{
					this.ᜇ.ᜀ();
					num = 1;
				}
				break;
			}
		}
		IL_0061:
		IL_007F:
		return this.ᜇ;
	}

	// Token: 0x06005F8A RID: 24458 RVA: 0x004BDB14 File Offset: 0x004BCB14
	public virtual int ᜆ(object A_0)
	{
		int num = 2;
		int num2 = 0;
		int num3;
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
				switch (num2)
				{
				case 1:
					goto IL_0050;
				case 2:
					if (num3 < 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_0098;
				case 3:
					return -1;
				}
				if (A_0 != null)
				{
					num3 = Array.BinarySearch(this.ᜁ, 0, this.ᜃ, A_0, this.ᜅ);
					num2 = 2;
					continue;
				}
				break;
			}
			num2 = 1;
		}
		IL_0050:
		throw new ArgumentNullException(PdfNamedAction.b("\ueb7f\ue781ﶃ", num));
		IL_0098:
		if (true)
		{
		}
		return num3;
	}

	// Token: 0x06005F8B RID: 24459 RVA: 0x004BDBCC File Offset: 0x004BCBCC
	public virtual int ᜂ(object A_0)
	{
		object obj;
		for (;;)
		{
			obj = null;
			IDictionaryEnumerator dictionaryEnumerator = this.ᜂ.GetEnumerator();
			dictionaryEnumerator.Reset();
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (obj == null)
					{
						goto IL_0059;
					}
					goto IL_00EA;
				case 1:
					goto IL_004B;
				case 2:
					return -1;
				case 3:
					if (dictionaryEnumerator.Value.Equals(A_0))
					{
						num = 7;
						continue;
					}
					goto IL_0063;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0059;
					default:
						if (false)
						{
						}
						goto IL_004B;
					}
					break;
				case 5:
					goto IL_0063;
				case 6:
					if (!dictionaryEnumerator.MoveNext())
					{
						num = 4;
						continue;
					}
					num = 3;
					continue;
				case 7:
					if (true)
					{
					}
					obj = dictionaryEnumerator.Key;
					num = 1;
					continue;
				}
				break;
				IL_004B:
				num = 0;
				continue;
				IL_0059:
				num = 2;
				continue;
				IL_0063:
				num = 6;
			}
		}
		return -1;
		IL_00EA:
		return Array.IndexOf<object>(this.ᜁ, obj, 0, this.ᜃ);
	}

	// Token: 0x06005F8C RID: 24460 RVA: 0x004BDCD8 File Offset: 0x004BCCD8
	public virtual void ᜀ(int A_0)
	{
		int num = 1;
		int num2 = 1;
		object obj;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0106;
			case 2:
				goto IL_00DC;
			case 3:
				if (A_0 >= this.ᜃ)
				{
					num2 = 2;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00DC;
				default:
					if (false)
					{
					}
					this.ᜃ--;
					obj = this.ᜁ[A_0];
					num2 = 5;
					continue;
				}
				break;
			case 4:
				if (true)
				{
				}
				num2 = 3;
				continue;
			case 5:
				if (A_0 < this.ᜃ)
				{
					num2 = 6;
					continue;
				}
				goto IL_0108;
			case 6:
				Array.Copy(this.ᜁ, A_0 + 1, this.ᜁ, A_0, this.ᜃ - A_0);
				num2 = 0;
				continue;
			}
			if (A_0 < 0)
			{
				break;
			}
			num2 = 4;
		}
		IL_00A6:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("ᙾ\uef80\ue782\ue084ﾆ", num));
		IL_00DC:
		goto IL_00A6;
		IL_0106:
		IL_0108:
		this.ᜁ[this.ᜃ] = null;
		this.ᜂ.Remove(obj);
		this.ᜄ++;
	}

	// Token: 0x06005F8D RID: 24461 RVA: 0x004BDE18 File Offset: 0x004BCE18
	public virtual void ᜄ(object A_0)
	{
		for (;;)
		{
			int num = this.ᜆ(A_0);
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.ᜀ(num);
					num2 = 2;
					continue;
				case 1:
					if (num >= 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_004D;
				case 2:
					goto IL_004D;
				}
				break;
				IL_004D:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_006B;
				}
			}
		}
		IL_006B:
		if (false)
		{
		}
	}

	// Token: 0x06005F8E RID: 24462 RVA: 0x004BDE98 File Offset: 0x004BCE98
	public virtual void ᜀ(int A_0, object A_1)
	{
		int num = 4;
		int num2 = 1;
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
					break;
				}
				break;
			case 2:
				num2 = 3;
				continue;
			case 3:
				if (A_0 >= this.ᜃ)
				{
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				goto IL_0094;
			}
			if (A_0 < 0)
			{
				break;
			}
			num2 = 2;
		}
		IL_0053:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ueb81\uea83\ue285\ued87\uf289", num));
		IL_0092:
		goto IL_0053;
		IL_0094:
		this.ᜂ[this.ᜁ[A_0]] = A_1;
		this.ᜄ++;
	}

	// Token: 0x06005F8F RID: 24463 RVA: 0x004BDF5C File Offset: 0x004BCF5C
	public virtual void ᜂ()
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
		this.ᜄ(this.ᜃ);
	}

	// Token: 0x06005F90 RID: 24464 RVA: 0x004BDFA4 File Offset: 0x004BCFA4
	public virtual IDictionaryEnumerator ᜇ()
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
		return new sprᯝ.ᜁ(this, 0, this.ᜃ, 3);
	}

	// Token: 0x06005F91 RID: 24465 RVA: 0x004BDFF0 File Offset: 0x004BCFF0
	IEnumerator IEnumerable.ᜊ()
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
		return new sprᯝ.ᜁ(this, 0, this.ᜃ, 3);
	}

	// Token: 0x06005F92 RID: 24466 RVA: 0x004BE03C File Offset: 0x004BD03C
	private void ᜀ(int A_0, object A_1, object A_2)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				Array.Copy(this.ᜁ, A_0, this.ᜁ, A_0 + 1, this.ᜃ - A_0);
				num = 5;
				continue;
			case 1:
				this.ᜃ(this.ᜃ + 1);
				goto IL_00A7;
			case 2:
				goto IL_007B;
			case 4:
				if (A_0 < this.ᜃ)
				{
					num = 0;
					continue;
				}
				goto IL_00B4;
			case 5:
				goto IL_00B4;
			}
			if (this.ᜃ == this.ᜁ.Length)
			{
				if (true)
				{
				}
				num = 1;
				continue;
			}
			IL_007B:
			num = 4;
			continue;
			IL_00A7:
			num = 2;
			continue;
			IL_00B4:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00A7;
			default:
				goto IL_00CA;
			}
		}
		IL_00CA:
		if (false)
		{
		}
		this.ᜁ[A_0] = A_1;
		this.ᜂ[A_1] = A_2;
		this.ᜃ++;
		this.ᜄ++;
	}

	// Token: 0x06005F93 RID: 24467 RVA: 0x004BE14C File Offset: 0x004BD14C
	private void ᜃ(int A_0)
	{
		int num = 5;
		int num3;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				goto IL_005E;
			case 1:
				num2 = this.ᜁ.Length * 2;
				goto IL_0068;
			case 2:
				num = 1;
				continue;
			case 3:
				num3 = A_0;
				num = 0;
				continue;
			case 4:
				if (num3 < A_0)
				{
					goto IL_007F;
				}
				goto IL_00B4;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007F;
				default:
					if (false)
					{
					}
					num2 = 16;
					goto IL_0068;
				}
				break;
			}
			if (this.ᜁ.Length != 0)
			{
				num = 2;
				continue;
			}
			num = 6;
			continue;
			IL_0068:
			num3 = num2;
			num = 4;
			continue;
			IL_007F:
			num = 3;
		}
		IL_005E:
		if (true)
		{
		}
		IL_00B4:
		this.ᜄ(num3);
	}

	// Token: 0x040042CB RID: 17099
	private const int ᜀ = 16;

	// Token: 0x040042CC RID: 17100
	private object[] ᜁ;

	// Token: 0x040042CD RID: 17101
	private Dictionary<object, object> ᜂ;

	// Token: 0x040042CE RID: 17102
	private int ᜃ;

	// Token: 0x040042CF RID: 17103
	private int ᜄ;

	// Token: 0x040042D0 RID: 17104
	private IComparer ᜅ;

	// Token: 0x040042D1 RID: 17105
	private sprᯝ.ᜂ ᜆ;

	// Token: 0x040042D2 RID: 17106
	private sprᯝ.ᜃ ᜇ;

	// Token: 0x02000C23 RID: 3107
	[DefaultMember("Item")]
	private class ᜀ : sprᯝ
	{
		// Token: 0x06005F94 RID: 24468 RVA: 0x004BE214 File Offset: 0x004BD214
		internal ᜀ(sprᯝ A_0)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_0.get_SyncRoot();
		}

		// Token: 0x06005F95 RID: 24469 RVA: 0x004BE23C File Offset: 0x004BD23C
		public override int ᜀ()
		{
			int num;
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
				lock (this.ᜁ)
				{
					num = this.ᜀ.ᜀ();
				}
				break;
			}
			return num;
		}

		// Token: 0x06005F96 RID: 24470 RVA: 0x004BE2AC File Offset: 0x004BD2AC
		public override int get_Count()
		{
			int count;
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
				lock (this.ᜁ)
				{
					count = this.ᜀ.get_Count();
				}
				break;
			}
			return count;
		}

		// Token: 0x06005F97 RID: 24471 RVA: 0x004BE31C File Offset: 0x004BD31C
		public override object get_SyncRoot()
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

		// Token: 0x06005F98 RID: 24472 RVA: 0x004BE360 File Offset: 0x004BD360
		public override bool ᜃ()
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
			return this.ᜀ.ᜃ();
		}

		// Token: 0x06005F99 RID: 24473 RVA: 0x004BE3A8 File Offset: 0x004BD3A8
		public override bool ᜁ()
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
			return this.ᜀ.ᜁ();
		}

		// Token: 0x06005F9A RID: 24474 RVA: 0x004BE3F0 File Offset: 0x004BD3F0
		public override bool get_IsSynchronized()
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
			return true;
		}

		// Token: 0x06005F9B RID: 24475 RVA: 0x004BE42C File Offset: 0x004BD42C
		public override object ᜅ(object A_0)
		{
			object obj2;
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
				lock (this.ᜁ)
				{
					obj2 = this.ᜀ.ᜅ(A_0);
				}
				break;
			}
			return obj2;
		}

		// Token: 0x06005F9C RID: 24476 RVA: 0x004BE4A0 File Offset: 0x004BD4A0
		public override void ᜀ(object A_0, object A_1)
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
				lock (this.ᜁ)
				{
					if (true)
					{
					}
					this.ᜀ.ᜀ(A_0, A_1);
				}
				break;
			}
		}

		// Token: 0x06005F9D RID: 24477 RVA: 0x004BE510 File Offset: 0x004BD510
		public override void ᜁ(object A_0, object A_1)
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
				object obj;
				Monitor.Enter(obj = this.ᜁ);
				try
				{
					this.ᜀ.ᜁ(A_0, A_1);
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(obj);
				}
				break;
			}
			}
		}

		// Token: 0x06005F9E RID: 24478 RVA: 0x004BE580 File Offset: 0x004BD580
		public override void ᜄ()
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
				lock (this.ᜁ)
				{
					this.ᜀ.ᜄ();
				}
				break;
			}
		}

		// Token: 0x06005F9F RID: 24479 RVA: 0x004BE5F0 File Offset: 0x004BD5F0
		public override object ᜅ()
		{
			object obj2;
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
				lock (this.ᜁ)
				{
					obj2 = this.ᜀ.ᜅ();
				}
				break;
			}
			return obj2;
		}

		// Token: 0x06005FA0 RID: 24480 RVA: 0x004BE660 File Offset: 0x004BD660
		public override bool ᜀ(object A_0)
		{
			bool flag;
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
				lock (this.ᜁ)
				{
					flag = this.ᜀ.ᜀ(A_0);
				}
				break;
			}
			return flag;
		}

		// Token: 0x06005FA1 RID: 24481 RVA: 0x004BE6D4 File Offset: 0x004BD6D4
		public override bool ᜁ(object A_0)
		{
			bool flag;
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
				lock (this.ᜁ)
				{
					flag = this.ᜀ.ᜁ(A_0);
				}
				break;
			}
			return flag;
		}

		// Token: 0x06005FA2 RID: 24482 RVA: 0x004BE748 File Offset: 0x004BD748
		public override bool ᜃ(object A_0)
		{
			if (true)
			{
			}
			bool flag;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				lock (this.ᜁ)
				{
					flag = this.ᜀ.ᜃ(A_0);
				}
				break;
			}
			return flag;
		}

		// Token: 0x06005FA3 RID: 24483 RVA: 0x004BE7BC File Offset: 0x004BD7BC
		public override void CopyTo(Array array, int index)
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
				object obj;
				Monitor.Enter(obj = this.ᜁ);
				try
				{
					this.ᜀ.CopyTo(array, index);
				}
				finally
				{
					if (true)
					{
					}
					Monitor.Exit(obj);
				}
				break;
			}
			}
		}

		// Token: 0x06005FA4 RID: 24484 RVA: 0x004BE82C File Offset: 0x004BD82C
		public override object ᜂ(int A_0)
		{
			object obj2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				lock (this.ᜁ)
				{
					obj2 = this.ᜀ.ᜂ(A_0);
				}
				break;
			}
			if (true)
			{
			}
			return obj2;
		}

		// Token: 0x06005FA5 RID: 24485 RVA: 0x004BE8A0 File Offset: 0x004BD8A0
		public override IDictionaryEnumerator ᜇ()
		{
			IDictionaryEnumerator dictionaryEnumerator;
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
				lock (this.ᜁ)
				{
					dictionaryEnumerator = this.ᜀ.ᜇ();
				}
				break;
			}
			return dictionaryEnumerator;
		}

		// Token: 0x06005FA6 RID: 24486 RVA: 0x004BE910 File Offset: 0x004BD910
		public override object ᜁ(int A_0)
		{
			object obj2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				lock (this.ᜁ)
				{
					if (true)
					{
					}
					obj2 = this.ᜀ.ᜁ(A_0);
				}
				break;
			}
			return obj2;
		}

		// Token: 0x06005FA7 RID: 24487 RVA: 0x004BE984 File Offset: 0x004BD984
		public override IList ᜆ()
		{
			if (true)
			{
			}
			IList list;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return list;
			}
			if (false)
			{
			}
			lock (this.ᜁ)
			{
				list = this.ᜀ.ᜆ();
			}
			return list;
		}

		// Token: 0x06005FA8 RID: 24488 RVA: 0x004BE9F4 File Offset: 0x004BD9F4
		public override IList ᜈ()
		{
			IList list;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return list;
			}
			if (false)
			{
			}
			object obj;
			Monitor.Enter(obj = this.ᜁ);
			try
			{
				list = this.ᜀ.ᜈ();
			}
			finally
			{
				if (true)
				{
				}
				Monitor.Exit(obj);
			}
			return list;
		}

		// Token: 0x06005FA9 RID: 24489 RVA: 0x004BEA64 File Offset: 0x004BDA64
		public override int ᜆ(object A_0)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				lock (this.ᜁ)
				{
					num = this.ᜀ.ᜆ(A_0);
				}
				break;
			}
			if (true)
			{
			}
			return num;
		}

		// Token: 0x06005FAA RID: 24490 RVA: 0x004BEAD8 File Offset: 0x004BDAD8
		public override int ᜂ(object A_0)
		{
			int num;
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
				lock (this.ᜁ)
				{
					num = this.ᜀ.ᜂ(A_0);
				}
				break;
			}
			return num;
		}

		// Token: 0x06005FAB RID: 24491 RVA: 0x004BEB4C File Offset: 0x004BDB4C
		public override void ᜀ(int A_0)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			}
			if (false)
			{
			}
			object obj;
			Monitor.Enter(obj = this.ᜁ);
			try
			{
				this.ᜀ.ᜀ(A_0);
			}
			finally
			{
				if (true)
				{
				}
				Monitor.Exit(obj);
			}
		}

		// Token: 0x06005FAC RID: 24492 RVA: 0x004BEBBC File Offset: 0x004BDBBC
		public override void ᜄ(object A_0)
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
				lock (this.ᜁ)
				{
					this.ᜀ.ᜄ(A_0);
				}
				break;
			}
		}

		// Token: 0x06005FAD RID: 24493 RVA: 0x004BEC2C File Offset: 0x004BDC2C
		public override void ᜀ(int A_0, object A_1)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			}
			if (false)
			{
			}
			lock (this.ᜁ)
			{
				this.ᜀ.ᜀ(A_0, A_1);
			}
		}

		// Token: 0x06005FAE RID: 24494 RVA: 0x004BEC9C File Offset: 0x004BDC9C
		public override void ᜂ()
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			}
			if (false)
			{
			}
			lock (this.ᜁ)
			{
				if (true)
				{
				}
				this.ᜀ.ᜂ();
			}
		}

		// Token: 0x040042D3 RID: 17107
		private new sprᯝ ᜀ;

		// Token: 0x040042D4 RID: 17108
		private new object ᜁ;
	}

	// Token: 0x02000C24 RID: 3108
	private class ᜁ : IDictionaryEnumerator, ICloneable
	{
		// Token: 0x06005FAF RID: 24495 RVA: 0x004BED0C File Offset: 0x004BDD0C
		internal ᜁ(sprᯝ A_0, int A_1, int A_2, int A_3)
		{
			this.ᜃ = A_0;
			this.ᜆ = A_1;
			this.ᜇ = A_1;
			this.ᜈ = A_1 + A_2;
			this.ᜉ = A_0.ᜄ;
			this.ᜋ = A_3;
			this.ᜊ = false;
		}

		// Token: 0x06005FB0 RID: 24496 RVA: 0x004BED58 File Offset: 0x004BDD58
		public object ᜀ()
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
			return base.MemberwiseClone();
		}

		// Token: 0x06005FB1 RID: 24497 RVA: 0x004BED9C File Offset: 0x004BDD9C
		public virtual object ᜁ()
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_007F;
				case 1:
					if (!this.ᜊ)
					{
						num = 0;
						continue;
					}
					goto IL_0091;
				case 3:
					goto IL_0043;
				}
				if (this.ᜉ != this.ᜃ.ᜄ)
				{
					if (true)
					{
					}
					num = 3;
				}
				else
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008B;
					default:
						if (false)
						{
						}
						num = 1;
						break;
					}
				}
			}
			IL_0043:
			goto IL_008B;
			IL_007F:
			throw new InvalidOperationException();
			IL_008B:
			throw new InvalidOperationException();
			IL_0091:
			return this.ᜄ;
		}

		// Token: 0x06005FB2 RID: 24498 RVA: 0x004BEE40 File Offset: 0x004BDE40
		public virtual bool MoveNext()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_003B;
				case 2:
					if (this.ᜆ < this.ᜈ)
					{
						if (true)
						{
						}
						num = 3;
						continue;
					}
					goto IL_00E8;
				case 3:
					goto IL_00D3;
				}
				if (this.ᜉ != this.ᜃ.ᜄ)
				{
					num = 1;
				}
				else
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E2;
					default:
						if (false)
						{
						}
						num = 2;
						break;
					}
				}
			}
			IL_003B:
			goto IL_00E2;
			IL_00D3:
			this.ᜄ = this.ᜃ.ᜁ[this.ᜆ];
			this.ᜅ = this.ᜃ.ᜂ[this.ᜄ];
			this.ᜆ++;
			this.ᜊ = true;
			return true;
			IL_00E2:
			throw new InvalidOperationException();
			IL_00E8:
			this.ᜄ = null;
			this.ᜅ = null;
			this.ᜊ = false;
			return false;
		}

		// Token: 0x06005FB3 RID: 24499 RVA: 0x004BEF4C File Offset: 0x004BDF4C
		public virtual DictionaryEntry ᜂ()
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (!this.ᜊ)
					{
						num = 1;
						continue;
					}
					goto IL_0091;
				case 1:
					goto IL_0077;
				case 2:
					goto IL_003B;
				}
				if (this.ᜉ != this.ᜃ.ᜄ)
				{
					num = 2;
				}
				else
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008B;
					default:
						if (false)
						{
						}
						num = 0;
						break;
					}
				}
			}
			IL_003B:
			goto IL_008B;
			IL_0077:
			if (true)
			{
			}
			throw new InvalidOperationException();
			IL_008B:
			throw new InvalidOperationException();
			IL_0091:
			return new DictionaryEntry(this.ᜄ, this.ᜅ);
		}

		// Token: 0x06005FB4 RID: 24500 RVA: 0x004BEFFC File Offset: 0x004BDFFC
		public virtual object get_Current()
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜋ == 2)
					{
						num = 5;
						continue;
					}
					goto IL_00B2;
				case 1:
					if (true)
					{
					}
					if (this.ᜋ == 1)
					{
						num = 2;
						continue;
					}
					num = 0;
					continue;
				case 2:
					goto IL_008A;
				case 3:
					goto IL_0038;
				case 5:
					goto IL_0053;
				}
				if (!this.ᜊ)
				{
					num = 3;
				}
				else
				{
					num = 1;
				}
			}
			IL_0038:
			throw new InvalidOperationException();
			IL_0053:
			return this.ᜅ;
			IL_008A:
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
			return this.ᜄ;
			IL_00B2:
			return new DictionaryEntry(this.ᜄ, this.ᜅ);
		}

		// Token: 0x06005FB5 RID: 24501 RVA: 0x004BF0D4 File Offset: 0x004BE0D4
		public virtual object ᜃ()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_0043;
				case 2:
					if (!this.ᜊ)
					{
						num = 3;
						continue;
					}
					goto IL_0091;
				case 3:
					goto IL_007F;
				}
				if (this.ᜉ != this.ᜃ.ᜄ)
				{
					if (true)
					{
					}
					num = 1;
				}
				else
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008B;
					default:
						if (false)
						{
						}
						num = 2;
						break;
					}
				}
			}
			IL_0043:
			goto IL_008B;
			IL_007F:
			throw new InvalidOperationException();
			IL_008B:
			throw new InvalidOperationException();
			IL_0091:
			return this.ᜅ;
		}

		// Token: 0x06005FB6 RID: 24502 RVA: 0x004BF178 File Offset: 0x004BE178
		public virtual void Reset()
		{
			if (this.ᜉ != this.ᜃ.ᜄ)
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
					throw new InvalidOperationException();
				}
			}
			this.ᜆ = this.ᜇ;
			this.ᜊ = false;
			this.ᜄ = null;
			this.ᜅ = null;
		}

		// Token: 0x040042D5 RID: 17109
		internal const int ᜀ = 1;

		// Token: 0x040042D6 RID: 17110
		internal const int ᜁ = 2;

		// Token: 0x040042D7 RID: 17111
		internal const int ᜂ = 3;

		// Token: 0x040042D8 RID: 17112
		private sprᯝ ᜃ;

		// Token: 0x040042D9 RID: 17113
		private object ᜄ;

		// Token: 0x040042DA RID: 17114
		private object ᜅ;

		// Token: 0x040042DB RID: 17115
		private int ᜆ;

		// Token: 0x040042DC RID: 17116
		private int ᜇ;

		// Token: 0x040042DD RID: 17117
		private int ᜈ;

		// Token: 0x040042DE RID: 17118
		private int ᜉ;

		// Token: 0x040042DF RID: 17119
		private bool ᜊ;

		// Token: 0x040042E0 RID: 17120
		private int ᜋ;
	}

	// Token: 0x02000C25 RID: 3109
	[DefaultMember("Item")]
	private class ᜂ : IList
	{
		// Token: 0x06005FB7 RID: 24503 RVA: 0x004BF1F0 File Offset: 0x004BE1F0
		internal ᜂ(sprᯝ A_0)
		{
			this.ᜀ = A_0;
		}

		// Token: 0x06005FB8 RID: 24504 RVA: 0x004BF20C File Offset: 0x004BE20C
		public virtual int get_Count()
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
			return this.ᜀ.ᜃ;
		}

		// Token: 0x06005FB9 RID: 24505 RVA: 0x004BF254 File Offset: 0x004BE254
		public virtual bool ᜀ()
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
			return true;
		}

		// Token: 0x06005FBA RID: 24506 RVA: 0x004BF290 File Offset: 0x004BE290
		public virtual bool ᜁ()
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
			return true;
		}

		// Token: 0x06005FBB RID: 24507 RVA: 0x004BF2CC File Offset: 0x004BE2CC
		public virtual bool get_IsSynchronized()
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
			return this.ᜀ.get_IsSynchronized();
		}

		// Token: 0x06005FBC RID: 24508 RVA: 0x004BF314 File Offset: 0x004BE314
		public virtual object get_SyncRoot()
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
			return this.ᜀ.get_SyncRoot();
		}

		// Token: 0x06005FBD RID: 24509 RVA: 0x004BF35C File Offset: 0x004BE35C
		public virtual int ᜃ(object A_0)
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
			throw new NotSupportedException();
		}

		// Token: 0x06005FBE RID: 24510 RVA: 0x004BF39C File Offset: 0x004BE39C
		public virtual void ᜂ()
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
			throw new NotSupportedException();
		}

		// Token: 0x06005FBF RID: 24511 RVA: 0x004BF3DC File Offset: 0x004BE3DC
		public virtual bool ᜀ(object A_0)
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
			return this.ᜀ.ᜀ(A_0);
		}

		// Token: 0x06005FC0 RID: 24512 RVA: 0x004BF424 File Offset: 0x004BE424
		public virtual void CopyTo(Array array, int arrayIndex)
		{
			for (;;)
			{
				IL_0000:
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_007A;
					case 2:
						num = 3;
						continue;
					case 3:
						if (array.Rank != 1)
						{
							num = 1;
							continue;
						}
						goto IL_007C;
					}
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						if (array == null)
						{
							goto IL_007C;
						}
						num = 2;
						break;
					}
				}
			}
			IL_007A:
			throw new ArgumentException();
			IL_007C:
			Array.Copy(this.ᜀ.ᜁ, 0, array, arrayIndex, this.ᜀ.get_Count());
		}

		// Token: 0x06005FC1 RID: 24513 RVA: 0x004BF4CC File Offset: 0x004BE4CC
		public virtual void ᜁ(int A_0, object A_1)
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
			throw new NotSupportedException();
		}

		// Token: 0x06005FC2 RID: 24514 RVA: 0x004BF50C File Offset: 0x004BE50C
		public virtual object ᜀ(int A_0)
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
			return this.ᜀ.ᜁ(A_0);
		}

		// Token: 0x06005FC3 RID: 24515 RVA: 0x004BF554 File Offset: 0x004BE554
		public virtual void ᜀ(int A_0, object A_1)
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
			throw new NotSupportedException();
		}

		// Token: 0x06005FC4 RID: 24516 RVA: 0x004BF594 File Offset: 0x004BE594
		public virtual IEnumerator GetEnumerator()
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
			return new sprᯝ.ᜁ(this.ᜀ, 0, this.ᜀ.get_Count(), 1);
		}

		// Token: 0x06005FC5 RID: 24517 RVA: 0x004BF5E8 File Offset: 0x004BE5E8
		public virtual int ᜁ(object A_0)
		{
			int num = 10;
			int num2 = 1;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_0046;
				case 2:
					if (num3 >= 0)
					{
						num2 = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00B3;
					}
					break;
				case 3:
					return num3;
				}
				IL_0029:
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				num3 = Array.BinarySearch(this.ᜀ.ᜁ, 0, this.ᜀ.get_Count(), A_0, this.ᜀ.ᜅ);
				num2 = 2;
				continue;
				goto IL_0029;
			}
			IL_0046:
			throw new ArgumentNullException(PdfNamedAction.b("\ue387\uef89\uf58b", num));
			IL_00B3:
			if (false)
			{
			}
			return -1;
		}

		// Token: 0x06005FC6 RID: 24518 RVA: 0x004BF6B0 File Offset: 0x004BE6B0
		public virtual void ᜂ(object A_0)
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
			throw new NotSupportedException();
		}

		// Token: 0x06005FC7 RID: 24519 RVA: 0x004BF6F0 File Offset: 0x004BE6F0
		public virtual void ᜁ(int A_0)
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
			throw new NotSupportedException();
		}

		// Token: 0x040042E1 RID: 17121
		private sprᯝ ᜀ;
	}

	// Token: 0x02000C26 RID: 3110
	[DefaultMember("Item")]
	private class ᜃ : IList
	{
		// Token: 0x06005FC8 RID: 24520 RVA: 0x004BF730 File Offset: 0x004BE730
		internal ᜃ(sprᯝ A_0)
		{
			this.ᜀ = A_0;
			this.ᜀ();
		}

		// Token: 0x06005FC9 RID: 24521 RVA: 0x004BF750 File Offset: 0x004BE750
		public virtual void ᜀ()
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
			int count = this.ᜀ.get_Count();
			this.ᜁ = new object[count];
			throw new NotImplementedException();
		}

		// Token: 0x06005FCA RID: 24522 RVA: 0x004BF7A8 File Offset: 0x004BE7A8
		public virtual int get_Count()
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
			return this.ᜀ.ᜃ;
		}

		// Token: 0x06005FCB RID: 24523 RVA: 0x004BF7F0 File Offset: 0x004BE7F0
		public virtual bool ᜁ()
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
			return true;
		}

		// Token: 0x06005FCC RID: 24524 RVA: 0x004BF82C File Offset: 0x004BE82C
		public virtual bool ᜂ()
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
			return true;
		}

		// Token: 0x06005FCD RID: 24525 RVA: 0x004BF868 File Offset: 0x004BE868
		public virtual bool get_IsSynchronized()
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
			return this.ᜀ.get_IsSynchronized();
		}

		// Token: 0x06005FCE RID: 24526 RVA: 0x004BF8B0 File Offset: 0x004BE8B0
		public virtual object get_SyncRoot()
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
			return this.ᜀ.get_SyncRoot();
		}

		// Token: 0x06005FCF RID: 24527 RVA: 0x004BF8F8 File Offset: 0x004BE8F8
		public virtual int ᜃ(object A_0)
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
			throw new NotSupportedException();
		}

		// Token: 0x06005FD0 RID: 24528 RVA: 0x004BF938 File Offset: 0x004BE938
		public virtual void ᜃ()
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
			throw new NotSupportedException();
		}

		// Token: 0x06005FD1 RID: 24529 RVA: 0x004BF978 File Offset: 0x004BE978
		public virtual bool ᜀ(object A_0)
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
			return this.ᜀ.ᜃ(A_0);
		}

		// Token: 0x06005FD2 RID: 24530 RVA: 0x004BF9C0 File Offset: 0x004BE9C0
		public virtual void CopyTo(Array array, int arrayIndex)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_007A;
				case 1:
					num = 2;
					continue;
				case 2:
					if (true)
					{
					}
					if (array.Rank != 1)
					{
						num = 0;
						continue;
					}
					goto IL_007C;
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
					if (array == null)
					{
						goto IL_007C;
					}
					break;
				}
				num = 1;
			}
			IL_007A:
			throw new ArgumentException();
			IL_007C:
			Array.Copy(this.ᜁ, 0, array, arrayIndex, this.ᜀ.get_Count());
		}

		// Token: 0x06005FD3 RID: 24531 RVA: 0x004BFA64 File Offset: 0x004BEA64
		public virtual void ᜁ(int A_0, object A_1)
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
			throw new NotSupportedException();
		}

		// Token: 0x06005FD4 RID: 24532 RVA: 0x004BFAA4 File Offset: 0x004BEAA4
		public virtual object ᜀ(int A_0)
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
			return this.ᜀ.ᜂ(A_0);
		}

		// Token: 0x06005FD5 RID: 24533 RVA: 0x004BFAEC File Offset: 0x004BEAEC
		public virtual void ᜀ(int A_0, object A_1)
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
			this.ᜀ.ᜀ(A_0, A_1);
		}

		// Token: 0x06005FD6 RID: 24534 RVA: 0x004BFB34 File Offset: 0x004BEB34
		public virtual IEnumerator GetEnumerator()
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
			return new sprᯝ.ᜁ(this.ᜀ, 0, this.ᜀ.get_Count(), 2);
		}

		// Token: 0x06005FD7 RID: 24535 RVA: 0x004BFB88 File Offset: 0x004BEB88
		public virtual int ᜁ(object A_0)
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
			return Array.IndexOf(this.ᜁ, A_0, 0, this.ᜀ.get_Count());
		}

		// Token: 0x06005FD8 RID: 24536 RVA: 0x004BFBDC File Offset: 0x004BEBDC
		public virtual void ᜂ(object A_0)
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
			throw new NotSupportedException();
		}

		// Token: 0x06005FD9 RID: 24537 RVA: 0x004BFC1C File Offset: 0x004BEC1C
		public virtual void ᜁ(int A_0)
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
			throw new NotSupportedException();
		}

		// Token: 0x040042E2 RID: 17122
		private sprᯝ ᜀ;

		// Token: 0x040042E3 RID: 17123
		private Array ᜁ;
	}
}
