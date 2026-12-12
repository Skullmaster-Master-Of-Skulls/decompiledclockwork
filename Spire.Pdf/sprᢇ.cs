using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using Spire.Pdf.Actions;

// Token: 0x02000C27 RID: 3111
[DefaultMember("Item")]
internal class sprᢇ<ᜀ, ᜁ> : IDictionary<ᜀ, ᜁ>, ICloneable
{
	// Token: 0x06005FDA RID: 24538 RVA: 0x004BFC5C File Offset: 0x004BEC5C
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

	// Token: 0x06005FDB RID: 24539 RVA: 0x004BFCA0 File Offset: 0x004BECA0
	public virtual void ᜄ(int A_0)
	{
		int num = 9;
		int num2 = 3;
		ᜀ[] array;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 < this.ᜃ)
				{
					num2 = 4;
					continue;
				}
				num2 = 5;
				continue;
			case 1:
				num2 = 0;
				continue;
			case 2:
				Array.Copy(this.ᜁ, 0, array, 0, this.ᜃ);
				num2 = 9;
				continue;
			case 4:
				goto IL_00F1;
			case 5:
				if (A_0 > 0)
				{
					num2 = 6;
					continue;
				}
				this.ᜁ = new ᜀ[16];
				num2 = 8;
				continue;
			case 6:
				if (true)
				{
				}
				array = new ᜀ[A_0];
				num2 = 7;
				continue;
			case 7:
				if (this.ᜃ > 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_00F3;
			case 8:
				goto IL_00D0;
			case 9:
				goto IL_00F3;
			}
			if (A_0 != this.ᜁ.Length)
			{
				num2 = 1;
				continue;
			}
			break;
			IL_00F3:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0109;
			}
		}
		IL_00D0:
		return;
		IL_00F1:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf186\ue888\ue78a\uf88c\uea8e", num));
		IL_0109:
		if (false)
		{
		}
		this.ᜁ = array;
	}

	// Token: 0x06005FDC RID: 24540 RVA: 0x004BFDF0 File Offset: 0x004BEDF0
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

	// Token: 0x06005FDD RID: 24541 RVA: 0x004BFE34 File Offset: 0x004BEE34
	public virtual IList<ᜀ> ᜊ()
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
		return this.ᜅ();
	}

	// Token: 0x06005FDE RID: 24542 RVA: 0x004BFE78 File Offset: 0x004BEE78
	ICollection<ᜀ> IDictionary<ᜀ, ᜁ>.ᜈ()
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
		return this.ᜅ();
	}

	// Token: 0x06005FDF RID: 24543 RVA: 0x004BFEBC File Offset: 0x004BEEBC
	public virtual IList<ᜁ> ᜌ()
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
		return this.ᜇ();
	}

	// Token: 0x06005FE0 RID: 24544 RVA: 0x004BFF00 File Offset: 0x004BEF00
	ICollection<ᜁ> IDictionary<ᜀ, ᜁ>.ᜋ()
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
		return this.ᜇ();
	}

	// Token: 0x06005FE1 RID: 24545 RVA: 0x004BFF44 File Offset: 0x004BEF44
	public virtual bool get_IsReadOnly()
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

	// Token: 0x06005FE2 RID: 24546 RVA: 0x004BFF80 File Offset: 0x004BEF80
	public virtual bool ᜂ()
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

	// Token: 0x06005FE3 RID: 24547 RVA: 0x004BFFBC File Offset: 0x004BEFBC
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
		return false;
	}

	// Token: 0x06005FE4 RID: 24548 RVA: 0x004BFFF8 File Offset: 0x004BEFF8
	public virtual object ᜆ()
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
		return this;
	}

	// Token: 0x06005FE5 RID: 24549 RVA: 0x004C0034 File Offset: 0x004BF034
	public virtual ᜁ ᜁ(ᜀ A_0)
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
		return this.ᜂ[A_0];
	}

	// Token: 0x06005FE6 RID: 24550 RVA: 0x004C007C File Offset: 0x004BF07C
	public virtual void ᜀ(ᜀ A_0, ᜁ A_1)
	{
		int num = 13;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_00CF;
			case 2:
				goto IL_006A;
			case 3:
				if (this.ᜂ.ContainsKey(A_0))
				{
					num2 = 5;
					continue;
				}
				this.ᜁ(A_0, A_1);
				num2 = 1;
				continue;
			case 4:
				goto IL_0041;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0041;
				default:
					if (false)
					{
					}
					this.ᜂ[A_0] = A_1;
					num2 = 2;
					continue;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 4;
			}
			else
			{
				num2 = 3;
			}
		}
		IL_0041:
		if (true)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue08a\ue88c\uf68e", num));
		IL_006A:
		IL_00CF:
		this.ᜄ++;
	}

	// Token: 0x06005FE7 RID: 24551 RVA: 0x004C0168 File Offset: 0x004BF168
	public sprᢇ()
	{
		this.ᜁ = new ᜀ[16];
		this.ᜂ = new Dictionary<ᜀ, ᜁ>(16);
		this.ᜅ = Comparer<ᜀ>.Default;
	}

	// Token: 0x06005FE8 RID: 24552 RVA: 0x004C01A0 File Offset: 0x004BF1A0
	public sprᢇ(int A_0)
	{
		int num = 6;
		base..ctor();
		if (A_0 < 0)
		{
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ued83\ue885\ue187ﺉ\ue58b\uef8dﲏ톑\uf593\ue695聯蓮\uf59b\uea9d\ud99f", num));
		}
		this.ᜁ = new ᜀ[A_0];
		this.ᜂ = new Dictionary<ᜀ, ᜁ>(A_0);
		this.ᜅ = Comparer<ᜀ>.Default;
	}

	// Token: 0x06005FE9 RID: 24553 RVA: 0x004C01FC File Offset: 0x004BF1FC
	public sprᢇ(IComparer<ᜀ> A_0)
		: this()
	{
		if (A_0 != null)
		{
			this.ᜅ = A_0;
		}
	}

	// Token: 0x06005FEA RID: 24554 RVA: 0x004C0220 File Offset: 0x004BF220
	public sprᢇ(IComparer<ᜀ> A_0, int A_1)
		: this(A_0)
	{
		this.ᜄ(A_1);
	}

	// Token: 0x06005FEB RID: 24555 RVA: 0x004C023C File Offset: 0x004BF23C
	public sprᢇ(IDictionary<ᜀ, ᜁ> A_0)
		: this(A_0, null)
	{
	}

	// Token: 0x06005FEC RID: 24556 RVA: 0x004C0254 File Offset: 0x004BF254
	public sprᢇ(IDictionary<ᜀ, ᜁ> A_0, IComparer<ᜀ> A_1)
	{
		int num = 16;
		this..ctor(A_1, (A_0 != null) ? A_0.Count : 0);
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uea8d", num));
		}
		A_0.Keys.CopyTo(this.ᜁ, 0);
		this.ᜂ = new Dictionary<ᜀ, ᜁ>(A_0);
		Array.Sort<ᜀ>(this.ᜁ, A_1);
		this.ᜃ = A_0.Count;
	}

	// Token: 0x06005FED RID: 24557 RVA: 0x004C02D0 File Offset: 0x004BF2D0
	public static sprᢇ<ᜀ, ᜁ> ᜀ(sprᢇ<ᜀ, ᜁ> A_0)
	{
		int num = 13;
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
			if (A_0 != null)
			{
				return new sprᢇ<ᜀ, ᜁ>.ᜂ(A_0);
			}
			break;
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue78a\ue48cﲎ\ue590", num));
	}

	// Token: 0x06005FEE RID: 24558 RVA: 0x004C0334 File Offset: 0x004BF334
	public virtual void ᜁ(ᜀ A_0, ᜁ A_1)
	{
		int num = 6;
		int num3;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0085:
			if (!this.ᜂ.ContainsKey(A_0))
			{
				int num2 = Array.BinarySearch<ᜀ>(this.ᜁ, 0, this.ᜃ, A_0, this.ᜅ);
				this.ᜀ(~num2, A_0, A_1);
				return;
			}
			num3 = 3;
			break;
		default:
			if (false)
			{
			}
			num3 = 1;
			break;
		}
		for (;;)
		{
			switch (num3)
			{
			case 0:
				goto IL_0085;
			case 2:
				goto IL_0067;
			case 3:
				goto IL_009B;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num3 = 2;
			}
			else
			{
				num3 = 0;
			}
		}
		IL_0067:
		throw new ArgumentNullException(PdfNamedAction.b("\uef83\ue385\uf187", num));
		IL_009B:
		throw new ArgumentException(PdfNamedAction.b("삃\uf385\uf887\ue689\ue58b\ued8d\uf18f\ue691\uf193\uf295", num));
	}

	// Token: 0x06005FEF RID: 24559 RVA: 0x004C0418 File Offset: 0x004BF418
	public virtual void Add(KeyValuePair<ᜀ, ᜁ> pair)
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
		this.ᜁ(pair.Key, pair.Value);
	}

	// Token: 0x06005FF0 RID: 24560 RVA: 0x004C0468 File Offset: 0x004BF468
	public virtual void Clear()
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
		this.ᜄ++;
		this.ᜃ = 0;
		this.ᜁ = new ᜀ[16];
		this.ᜂ = new Dictionary<ᜀ, ᜁ>(16);
	}

	// Token: 0x06005FF1 RID: 24561 RVA: 0x004C04D4 File Offset: 0x004BF4D4
	public virtual object ᜃ()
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
		sprᢇ<ᜀ, ᜁ> sprᢇ = new sprᢇ<ᜀ, ᜁ>(this.ᜃ);
		Array.Copy(this.ᜁ, 0, sprᢇ.ᜁ, 0, this.ᜃ);
		sprᢇ.ᜂ = new Dictionary<ᜀ, ᜁ>(this.ᜂ);
		sprᢇ.ᜃ = this.ᜃ;
		sprᢇ.ᜄ = this.ᜄ;
		sprᢇ.ᜅ = this.ᜅ;
		return sprᢇ;
	}

	// Token: 0x06005FF2 RID: 24562 RVA: 0x004C056C File Offset: 0x004BF56C
	public sprᢇ<ᜀ, ᜁ> ᜉ()
	{
		for (;;)
		{
			switch (0)
			{
			default:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0024;
				}
				break;
			}
		}
		IL_0024:
		if (false)
		{
		}
		sprᢇ<ᜀ, ᜁ> sprᢇ;
		for (;;)
		{
			int count = this.get_Count();
			sprᢇ = new sprᢇ<ᜀ, ᜁ>(count + 1);
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_006A;
				case 1:
					goto IL_006A;
				case 2:
					goto IL_0080;
				case 3:
				{
					if (num >= count)
					{
						num2 = 2;
						continue;
					}
					ᜁ ᜁ = this.ᜂ(num);
					ᜁ = (ᜁ)((object)((ICloneable)((object)ᜁ)).Clone());
					sprᢇ.ᜁ(this.ᜁ(num), ᜁ);
					num++;
					num2 = 0;
					continue;
				}
				}
				break;
				IL_006A:
				num2 = 3;
			}
		}
		IL_0080:
		if (true)
		{
		}
		return sprᢇ;
	}

	// Token: 0x06005FF3 RID: 24563 RVA: 0x004C0644 File Offset: 0x004BF644
	public virtual bool ᜀ(ᜀ A_0)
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
		return this.ᜂ.ContainsKey(A_0);
	}

	// Token: 0x06005FF4 RID: 24564 RVA: 0x004C068C File Offset: 0x004BF68C
	public virtual bool ᜂ(ᜀ A_0)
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

	// Token: 0x06005FF5 RID: 24565 RVA: 0x004C06D4 File Offset: 0x004BF6D4
	public virtual bool ᜀ(ᜁ A_0)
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

	// Token: 0x06005FF6 RID: 24566 RVA: 0x004C071C File Offset: 0x004BF71C
	public virtual bool Contains(KeyValuePair<ᜀ, ᜁ> pair)
	{
		bool flag;
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			IL_0063:
			ᜁ value = pair.Value;
			flag = value.Equals(this.ᜁ(pair.Key));
			num = 1;
			break;
		}
		case 1:
			goto IL_0020;
		default:
			goto IL_0020;
		}
		for (;;)
		{
			IL_0030:
			switch (num)
			{
			case 0:
				if (this.ᜂ(pair.Key))
				{
					num = 2;
					continue;
				}
				return flag;
			case 1:
				return flag;
			case 2:
				goto IL_0063;
			}
			goto IL_0042;
		}
		return flag;
		IL_0020:
		if (true)
		{
		}
		if (false)
		{
		}
		IL_0042:
		flag = false;
		num = 0;
		goto IL_0030;
	}

	// Token: 0x06005FF7 RID: 24567 RVA: 0x004C07C4 File Offset: 0x004BF7C4
	public virtual void CopyTo(KeyValuePair<ᜀ, ᜁ>[] array, int arrayIndex)
	{
		int num = 17;
		int num2 = 0;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 1:
				goto IL_00D5;
			case 2:
				return;
			case 3:
				if (arrayIndex < 0)
				{
					num2 = 9;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0140;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 4:
				goto IL_0135;
			case 5:
				if (array.Length - arrayIndex < this.get_Count())
				{
					num2 = 8;
					continue;
				}
				num3 = 0;
				num2 = 4;
				continue;
			case 6:
				if (array.Rank != 1)
				{
					num2 = 1;
					continue;
				}
				num2 = 3;
				continue;
			case 7:
				goto IL_0135;
			case 8:
				goto IL_00B1;
			case 9:
				goto IL_017B;
			case 10:
				goto IL_0054;
			case 11:
				goto IL_0140;
			}
			if (array == null)
			{
				num2 = 10;
				continue;
			}
			num2 = 6;
			continue;
			IL_0140:
			if (num3 >= this.get_Count())
			{
				if (true)
				{
				}
				num2 = 2;
				continue;
			}
			ᜀ ᜀ = this.ᜁ[num3];
			KeyValuePair<ᜀ, ᜁ> keyValuePair = new KeyValuePair<ᜀ, ᜁ>(ᜀ, this.ᜂ[ᜀ]);
			array.SetValue(keyValuePair, num3 + arrayIndex);
			num3++;
			num2 = 7;
			continue;
			IL_0135:
			num2 = 11;
		}
		IL_0054:
		throw new ArgumentNullException(PdfNamedAction.b("\uee8e\ue390\ue192\uf494\uee96", num));
		IL_00B1:
		throw new ArgumentException();
		IL_00D5:
		throw new ArgumentException();
		IL_017B:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uee8e\ue390\ue192\uf494\uee96킘\uf59a列爵\ud9a0", num));
	}

	// Token: 0x06005FF8 RID: 24568 RVA: 0x004C0968 File Offset: 0x004BF968
	public virtual ᜁ ᜂ(int A_0)
	{
		int num = 18;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0067:
			num2 = 1;
			break;
		default:
			if (false)
			{
			}
			num2 = 3;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0051;
			case 1:
				if (A_0 >= this.ᜃ)
				{
					num2 = 2;
					continue;
				}
				goto IL_0082;
			case 2:
				goto IL_0080;
			}
			if (A_0 < 0)
			{
				goto IL_0053;
			}
			num2 = 0;
		}
		IL_0051:
		goto IL_0067;
		IL_0053:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("憐ﲑ\uf093\uf395\ue097", num));
		IL_0080:
		goto IL_0053;
		IL_0082:
		if (true)
		{
		}
		return this.ᜂ[this.ᜁ[A_0]];
	}

	// Token: 0x06005FF9 RID: 24569 RVA: 0x004C0A20 File Offset: 0x004BFA20
	public virtual ᜀ ᜁ(int A_0)
	{
		int num = 8;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0067:
			num2 = 0;
			break;
		default:
			if (false)
			{
			}
			num2 = 3;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 >= this.ᜃ)
				{
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				goto IL_0094;
			case 1:
				goto IL_0088;
			case 2:
				goto IL_0051;
			}
			if (A_0 < 0)
			{
				goto IL_0053;
			}
			num2 = 2;
		}
		IL_0051:
		goto IL_0067;
		IL_0053:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uef85\ue687\uee89\ue98b\uf68d", num));
		IL_0088:
		goto IL_0053;
		IL_0094:
		return this.ᜁ[A_0];
	}

	// Token: 0x06005FFA RID: 24570 RVA: 0x004C0AD0 File Offset: 0x004BFAD0
	public virtual IList<ᜀ> ᜅ()
	{
		for (;;)
		{
			IL_0000:
			int num = 1;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0000;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					switch (num)
					{
					case 0:
						goto IL_0070;
					case 2:
						this.ᜆ = new sprᢇ<ᜀ, ᜁ>.ᜃ(this);
						num = 0;
						continue;
					}
					if (this.ᜆ != null)
					{
						goto IL_0072;
					}
					num = 2;
					break;
				}
			}
		}
		IL_0070:
		IL_0072:
		return this.ᜆ;
	}

	// Token: 0x06005FFB RID: 24571 RVA: 0x004C0B58 File Offset: 0x004BFB58
	public virtual IList<ᜁ> ᜇ()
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
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜇ = new sprᢇ<ᜀ, ᜁ>.ᜁ(this);
					num = 1;
					continue;
				case 1:
					goto IL_0089;
				case 2:
					goto IL_006B;
				}
				if (this.ᜇ == null)
				{
					num = 0;
				}
				else
				{
					this.ᜇ.ᜀ();
					num = 2;
				}
			}
			IL_0089:
			goto IL_008B;
		}
		}
		IL_006B:
		if (true)
		{
		}
		IL_008B:
		return this.ᜇ;
	}

	// Token: 0x06005FFC RID: 24572 RVA: 0x004C0BF8 File Offset: 0x004BFBF8
	public virtual int ᜃ(ᜀ A_0)
	{
		int num = 8;
		for (;;)
		{
			IL_0009:
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return -1;
				case 1:
					goto IL_005F;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 3:
				{
					int num3;
					if (num3 < 0)
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					return num3;
				}
				}
				if (A_0 == null)
				{
					num2 = 1;
				}
				else
				{
					int num3 = Array.BinarySearch<ᜀ>(this.ᜁ, 0, this.ᜃ, A_0, this.ᜅ);
					num2 = 3;
				}
			}
		}
		IL_005F:
		throw new ArgumentNullException(PdfNamedAction.b("\ued85\ued87\uf389", num));
	}

	// Token: 0x06005FFD RID: 24573 RVA: 0x004C0CB8 File Offset: 0x004BFCB8
	public virtual int ᜁ(ᜁ A_0)
	{
		switch (0)
		{
		default:
		{
			IEnumerator<KeyValuePair<ᜀ, ᜁ>> enumerator;
			for (;;)
			{
				IL_004F:
				enumerator = this.ᜂ.GetEnumerator();
				enumerator.Reset();
				int num = 1;
				for (;;)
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
						switch (num)
						{
						case 0:
							goto IL_00FA;
						case 1:
							goto IL_007B;
						case 2:
						{
							if (!enumerator.MoveNext())
							{
								goto IL_008C;
							}
							KeyValuePair<ᜀ, ᜁ> keyValuePair = enumerator.Current;
							ᜁ value = keyValuePair.Value;
							num = 4;
							continue;
						}
						case 3:
							return -1;
						case 4:
						{
							ᜁ value;
							if (value.Equals(A_0))
							{
								num = 0;
								continue;
							}
							goto IL_007B;
						}
						}
						goto IL_004F;
						IL_007B:
						num = 2;
						continue;
					}
					IL_008C:
					num = 3;
				}
			}
			return -1;
			IL_00FA:
			KeyValuePair<ᜀ, ᜁ> keyValuePair2 = enumerator.Current;
			ᜀ key = keyValuePair2.Key;
			return Array.IndexOf<ᜀ>(this.ᜁ, key, 0, this.ᜃ);
		}
		}
	}

	// Token: 0x06005FFE RID: 24574 RVA: 0x004C0DC4 File Offset: 0x004BFDC4
	public virtual void ᜀ(int A_0)
	{
		int num = 18;
		int num2 = 0;
		ᜀ ᜀ;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0067;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 1:
				goto IL_0104;
			case 2:
				num2 = 4;
				continue;
			case 3:
				Array.Copy(this.ᜁ, A_0 + 1, this.ᜁ, A_0, this.ᜃ - A_0);
				num2 = 1;
				continue;
			case 4:
				if (A_0 >= this.ᜃ)
				{
					num2 = 6;
					continue;
				}
				goto IL_0067;
			case 5:
				if (A_0 < this.ᜃ)
				{
					num2 = 3;
					continue;
				}
				goto IL_0106;
			case 6:
				goto IL_00DA;
			}
			if (A_0 >= 0)
			{
				num2 = 2;
				continue;
			}
			break;
			IL_0067:
			this.ᜃ--;
			ᜀ = this.ᜁ[A_0];
			num2 = 5;
		}
		IL_009D:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("憐ﲑ\uf093\uf395\ue097", num));
		IL_00DA:
		goto IL_009D;
		IL_0104:
		IL_0106:
		this.ᜁ[this.ᜃ] = default(ᜀ);
		this.ᜂ.Remove(ᜀ);
		this.ᜄ++;
	}

	// Token: 0x06005FFF RID: 24575 RVA: 0x004C0F0C File Offset: 0x004BFF0C
	public virtual bool ᜄ(ᜀ A_0)
	{
		int num;
		bool flag;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0060:
			this.ᜀ(num);
			flag = true;
			num2 = 0;
			break;
		case 1:
			goto IL_0020;
		default:
			goto IL_0020;
		}
		for (;;)
		{
			IL_0028:
			switch (num2)
			{
			case 0:
				return flag;
			case 1:
				goto IL_0060;
			case 2:
				if (num >= 0)
				{
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				return flag;
			}
			goto IL_003A;
		}
		return flag;
		IL_0020:
		if (false)
		{
		}
		IL_003A:
		num = this.ᜃ(A_0);
		flag = false;
		num2 = 2;
		goto IL_0028;
	}

	// Token: 0x06006000 RID: 24576 RVA: 0x004C0F90 File Offset: 0x004BFF90
	public virtual bool Remove(KeyValuePair<ᜀ, ᜁ> pair)
	{
		bool flag;
		for (;;)
		{
			for (;;)
			{
				flag = false;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						if (this.Contains(pair))
						{
							num = 1;
							continue;
						}
						return flag;
					case 1:
					{
						ᜁ value = pair.Value;
						num = 4;
						continue;
					}
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							this.ᜄ(pair.Key);
							flag = true;
							num = 3;
							continue;
						}
						break;
					case 3:
						return flag;
					case 4:
					{
						ᜁ value;
						if (value.Equals(this.ᜁ(pair.Key)))
						{
							num = 2;
							continue;
						}
						return flag;
					}
					}
					break;
				}
			}
		}
		return flag;
	}

	// Token: 0x06006001 RID: 24577 RVA: 0x004C1060 File Offset: 0x004C0060
	public virtual void ᜀ(int A_0, ᜁ A_1)
	{
		int num = 9;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_006F:
			num2 = 2;
			break;
		default:
			if (false)
			{
			}
			num2 = 0;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0059;
			case 2:
				if (A_0 >= this.ᜃ)
				{
					num2 = 3;
					continue;
				}
				goto IL_0094;
			case 3:
				goto IL_0088;
			}
			if (A_0 < 0)
			{
				goto IL_005B;
			}
			if (true)
			{
			}
			num2 = 1;
		}
		IL_0059:
		goto IL_006F;
		IL_005B:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uee86\ue788\uef8a\ue88c\uf78e", num));
		IL_0088:
		goto IL_005B;
		IL_0094:
		this.ᜂ[this.ᜁ[A_0]] = A_1;
		this.ᜄ++;
	}

	// Token: 0x06006002 RID: 24578 RVA: 0x004C1128 File Offset: 0x004C0128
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
		this.ᜄ(this.ᜃ);
	}

	// Token: 0x06006003 RID: 24579 RVA: 0x004C1170 File Offset: 0x004C0170
	public virtual IEnumerator<KeyValuePair<ᜀ, ᜁ>> GetEnumerator()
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
		return new sprᢇ<ᜀ, ᜁ>.ᜀ(this, 0, this.ᜃ);
	}

	// Token: 0x06006004 RID: 24580 RVA: 0x004C11B8 File Offset: 0x004C01B8
	IEnumerator IEnumerable.ᜍ()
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
		return this.GetEnumerator();
	}

	// Token: 0x06006005 RID: 24581 RVA: 0x004C11FC File Offset: 0x004C01FC
	public virtual bool ᜀ(ᜀ A_0, out ᜁ A_1)
	{
		bool flag;
		for (;;)
		{
			IL_0000:
			if (true)
			{
			}
			for (;;)
			{
				IL_0046:
				flag = false;
				int num = 3;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
							A_1 = this.ᜁ(A_0);
							flag = true;
							num = 1;
							continue;
						case 1:
							return flag;
						case 2:
							return flag;
						case 3:
							if (this.ᜂ(A_0))
							{
								num = 0;
								continue;
							}
							A_1 = default(ᜁ);
							num = 2;
							continue;
						}
						goto IL_0046;
					}
				}
			}
		}
		return flag;
	}

	// Token: 0x06006006 RID: 24582 RVA: 0x004C129C File Offset: 0x004C029C
	private void ᜀ(int A_0, ᜀ A_1, ᜁ A_2)
	{
		int num = 0;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0098;
			default:
				if (false)
				{
				}
				switch (num)
				{
				case 1:
					this.ᜃ(this.ᜃ + 1);
					num = 4;
					continue;
				case 2:
					goto IL_0098;
				case 3:
					if (A_0 < this.ᜃ)
					{
						num = 5;
						continue;
					}
					goto IL_00D6;
				case 4:
					goto IL_009A;
				case 5:
					Array.Copy(this.ᜁ, A_0, this.ᜁ, A_0 + 1, this.ᜃ - A_0);
					num = 2;
					continue;
				}
				if (true)
				{
				}
				if (this.ᜃ == this.ᜁ.Length)
				{
					num = 1;
					break;
				}
				IL_009A:
				num = 3;
				break;
			}
		}
		IL_0098:
		IL_00D6:
		this.ᜁ[A_0] = A_1;
		this.ᜂ[A_1] = A_2;
		this.ᜃ++;
		this.ᜄ++;
	}

	// Token: 0x06006007 RID: 24583 RVA: 0x004C13B8 File Offset: 0x004C03B8
	private void ᜃ(int A_0)
	{
		int num = 0;
		int num3;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 1:
				num = 2;
				continue;
			case 2:
				num2 = this.ᜁ.Length * 2;
				goto IL_0086;
			case 3:
				num3 = A_0;
				num = 6;
				continue;
			case 4:
				num2 = 16;
				goto IL_0086;
			case 5:
				if (num3 < A_0)
				{
					num = 3;
					continue;
				}
				goto IL_00BA;
			case 6:
				goto IL_0084;
			}
			if (this.ᜁ.Length != 0)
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
					num = 1;
					continue;
				}
			}
			if (true)
			{
			}
			num = 4;
			continue;
			IL_0086:
			num3 = num2;
			num = 5;
		}
		IL_0084:
		IL_00BA:
		this.ᜄ(num3);
	}

	// Token: 0x040042E4 RID: 17124
	private const int ᜀ = 16;

	// Token: 0x040042E5 RID: 17125
	private ᜀ[] ᜁ;

	// Token: 0x040042E6 RID: 17126
	private Dictionary<ᜀ, ᜁ> ᜂ;

	// Token: 0x040042E7 RID: 17127
	private int ᜃ;

	// Token: 0x040042E8 RID: 17128
	private int ᜄ;

	// Token: 0x040042E9 RID: 17129
	private IComparer<ᜀ> ᜅ;

	// Token: 0x040042EA RID: 17130
	private sprᢇ<ᜀ, ᜁ>.ᜃ ᜆ;

	// Token: 0x040042EB RID: 17131
	private sprᢇ<ᜀ, ᜁ>.ᜁ ᜇ;

	// Token: 0x02000C28 RID: 3112
	[DefaultMember("Item")]
	private class ᜂ : sprᢇ<ᜀ, ᜁ>
	{
		// Token: 0x06006008 RID: 24584 RVA: 0x004C1488 File Offset: 0x004C0488
		internal ᜂ(sprᢇ<ᜀ, ᜁ> A_0)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_0.ᜆ();
		}

		// Token: 0x06006009 RID: 24585 RVA: 0x004C14B0 File Offset: 0x004C04B0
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

		// Token: 0x0600600A RID: 24586 RVA: 0x004C1520 File Offset: 0x004C0520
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

		// Token: 0x0600600B RID: 24587 RVA: 0x004C1590 File Offset: 0x004C0590
		public override object ᜆ()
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

		// Token: 0x0600600C RID: 24588 RVA: 0x004C15D4 File Offset: 0x004C05D4
		public override bool get_IsReadOnly()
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
			return this.ᜀ.get_IsReadOnly();
		}

		// Token: 0x0600600D RID: 24589 RVA: 0x004C161C File Offset: 0x004C061C
		public override bool ᜂ()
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
			return this.ᜀ.ᜂ();
		}

		// Token: 0x0600600E RID: 24590 RVA: 0x004C1664 File Offset: 0x004C0664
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
			return true;
		}

		// Token: 0x0600600F RID: 24591 RVA: 0x004C16A0 File Offset: 0x004C06A0
		public override ᜁ ᜁ(ᜀ A_0)
		{
			ᜁ ᜁ;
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
					ᜁ = this.ᜀ.ᜁ(A_0);
				}
				break;
			}
			return ᜁ;
		}

		// Token: 0x06006010 RID: 24592 RVA: 0x004C1714 File Offset: 0x004C0714
		public override void ᜀ(ᜀ A_0, ᜁ A_1)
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
				this.ᜀ.ᜀ(A_0, A_1);
			}
		}

		// Token: 0x06006011 RID: 24593 RVA: 0x004C1784 File Offset: 0x004C0784
		public override void ᜁ(ᜀ A_0, ᜁ A_1)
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
				this.ᜀ.ᜁ(A_0, A_1);
			}
			finally
			{
				if (true)
				{
				}
				Monitor.Exit(obj);
			}
		}

		// Token: 0x06006012 RID: 24594 RVA: 0x004C17F4 File Offset: 0x004C07F4
		public override void Clear()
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
					this.ᜀ.Clear();
				}
				break;
			}
		}

		// Token: 0x06006013 RID: 24595 RVA: 0x004C1864 File Offset: 0x004C0864
		public override object ᜃ()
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
					obj2 = this.ᜀ.ᜃ();
				}
				break;
			}
			return obj2;
		}

		// Token: 0x06006014 RID: 24596 RVA: 0x004C18D4 File Offset: 0x004C08D4
		public override bool ᜀ(ᜀ A_0)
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

		// Token: 0x06006015 RID: 24597 RVA: 0x004C1948 File Offset: 0x004C0948
		public override bool ᜂ(ᜀ A_0)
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
					flag = this.ᜀ.ᜂ(A_0);
				}
				break;
			}
			return flag;
		}

		// Token: 0x06006016 RID: 24598 RVA: 0x004C19BC File Offset: 0x004C09BC
		public override bool ᜀ(ᜁ A_0)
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
					flag = this.ᜀ.ᜀ(A_0);
				}
				break;
			}
			return flag;
		}

		// Token: 0x06006017 RID: 24599 RVA: 0x004C1A30 File Offset: 0x004C0A30
		public override void CopyTo(KeyValuePair<ᜀ, ᜁ>[] array, int index)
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
				this.ᜀ.CopyTo(array, index);
			}
			finally
			{
				if (true)
				{
				}
				Monitor.Exit(obj);
			}
		}

		// Token: 0x06006018 RID: 24600 RVA: 0x004C1AA0 File Offset: 0x004C0AA0
		public override ᜁ ᜂ(int A_0)
		{
			ᜁ ᜁ;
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
					ᜁ = this.ᜀ.ᜂ(A_0);
				}
				break;
			}
			if (true)
			{
			}
			return ᜁ;
		}

		// Token: 0x06006019 RID: 24601 RVA: 0x004C1B14 File Offset: 0x004C0B14
		public override IEnumerator<KeyValuePair<ᜀ, ᜁ>> GetEnumerator()
		{
			IEnumerator<KeyValuePair<ᜀ, ᜁ>> enumerator;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return enumerator;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			lock (this.ᜁ)
			{
				enumerator = this.ᜀ.GetEnumerator();
			}
			return enumerator;
		}

		// Token: 0x0600601A RID: 24602 RVA: 0x004C1B84 File Offset: 0x004C0B84
		public override ᜀ ᜁ(int A_0)
		{
			ᜀ ᜀ;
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
					ᜀ = this.ᜀ.ᜁ(A_0);
				}
				break;
			}
			return ᜀ;
		}

		// Token: 0x0600601B RID: 24603 RVA: 0x004C1BF8 File Offset: 0x004C0BF8
		public override IList<ᜀ> ᜅ()
		{
			if (true)
			{
			}
			IList<ᜀ> list;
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
					list = this.ᜀ.ᜅ();
				}
				break;
			}
			return list;
		}

		// Token: 0x0600601C RID: 24604 RVA: 0x004C1C68 File Offset: 0x004C0C68
		public override IList<ᜁ> ᜇ()
		{
			IList<ᜁ> list;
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
					list = this.ᜀ.ᜇ();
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
			return list;
		}

		// Token: 0x0600601D RID: 24605 RVA: 0x004C1CD8 File Offset: 0x004C0CD8
		public override int ᜃ(ᜀ A_0)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_004B;
			}
			if (false)
			{
			}
			int num;
			lock (this.ᜁ)
			{
				num = this.ᜀ.ᜃ(A_0);
			}
			IL_004B:
			if (true)
			{
			}
			return num;
		}

		// Token: 0x0600601E RID: 24606 RVA: 0x004C1D4C File Offset: 0x004C0D4C
		public override int ᜁ(ᜁ A_0)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return num;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			lock (this.ᜁ)
			{
				num = this.ᜀ.ᜁ(A_0);
			}
			return num;
		}

		// Token: 0x0600601F RID: 24607 RVA: 0x004C1DC0 File Offset: 0x004C0DC0
		public override void ᜀ(int A_0)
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
					this.ᜀ.ᜀ(A_0);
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

		// Token: 0x06006020 RID: 24608 RVA: 0x004C1E30 File Offset: 0x004C0E30
		public override bool ᜄ(ᜀ A_0)
		{
			bool flag;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return flag;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			flag = false;
			lock (this.ᜁ)
			{
				flag = this.ᜀ.ᜄ(A_0);
			}
			return flag;
		}

		// Token: 0x06006021 RID: 24609 RVA: 0x004C1EA4 File Offset: 0x004C0EA4
		public override void ᜀ(int A_0, ᜁ A_1)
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
				if (false)
				{
				}
				lock (this.ᜁ)
				{
					this.ᜀ.ᜀ(A_0, A_1);
				}
				break;
			}
		}

		// Token: 0x06006022 RID: 24610 RVA: 0x004C1F14 File Offset: 0x004C0F14
		public override void ᜄ()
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
					this.ᜀ.ᜄ();
				}
				break;
			}
		}

		// Token: 0x040042EC RID: 17132
		private new sprᢇ<ᜀ, ᜁ> ᜀ;

		// Token: 0x040042ED RID: 17133
		private new object ᜁ;
	}

	// Token: 0x02000C29 RID: 3113
	private class ᜀ : IEnumerator<KeyValuePair<ᜀ, ᜁ>>, ICloneable
	{
		// Token: 0x06006023 RID: 24611 RVA: 0x004C1F84 File Offset: 0x004C0F84
		internal ᜀ(sprᢇ<ᜀ, ᜁ> A_0, int A_1, int A_2)
		{
			this.ᜀ = A_0;
			this.ᜃ = A_1;
			this.ᜄ = A_1;
			this.ᜅ = A_1 + A_2;
			this.ᜆ = A_0.ᜄ;
			this.ᜇ = false;
		}

		// Token: 0x06006024 RID: 24612 RVA: 0x004C1FC8 File Offset: 0x004C0FC8
		public object ᜂ()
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

		// Token: 0x06006025 RID: 24613 RVA: 0x004C200C File Offset: 0x004C100C
		public virtual ᜀ ᜃ()
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0063;
					}
					break;
				case 1:
					if (!this.ᜇ)
					{
						num = 2;
						continue;
					}
					goto IL_0091;
				case 2:
					goto IL_0089;
				}
				IL_002A:
				if (this.ᜆ != this.ᜀ.ᜄ)
				{
					if (true)
					{
					}
					num = 0;
					continue;
				}
				num = 1;
				continue;
				goto IL_002A;
			}
			IL_0063:
			if (false)
			{
			}
			throw new InvalidOperationException();
			IL_0089:
			throw new InvalidOperationException();
			IL_0091:
			return this.ᜁ;
		}

		// Token: 0x06006026 RID: 24614 RVA: 0x004C20B0 File Offset: 0x004C10B0
		public virtual bool MoveNext()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_00DE;
				case 2:
					if (this.ᜃ < this.ᜅ)
					{
						if (true)
						{
						}
						num = 1;
						continue;
					}
					goto IL_00E6;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_005B;
					}
					break;
				}
				IL_002A:
				if (this.ᜆ != this.ᜀ.ᜄ)
				{
					num = 3;
					continue;
				}
				num = 2;
				continue;
				goto IL_002A;
			}
			IL_005B:
			if (false)
			{
			}
			throw new InvalidOperationException();
			IL_00DE:
			this.ᜁ = this.ᜀ.ᜁ[this.ᜃ];
			this.ᜂ = this.ᜀ.ᜂ[this.ᜁ];
			this.ᜃ++;
			this.ᜇ = true;
			return true;
			IL_00E6:
			this.ᜁ = default(ᜀ);
			this.ᜂ = default(ᜁ);
			this.ᜇ = false;
			return false;
		}

		// Token: 0x06006027 RID: 24615 RVA: 0x004C21C4 File Offset: 0x004C11C4
		public virtual KeyValuePair<ᜀ, ᜁ> ᜄ()
		{
			if (!this.ᜇ)
			{
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0020;
					}
				}
				IL_0020:
				if (false)
				{
				}
				if (true)
				{
				}
				throw new InvalidOperationException();
			}
			return new KeyValuePair<ᜀ, ᜁ>(this.ᜁ, this.ᜂ);
		}

		// Token: 0x06006028 RID: 24616 RVA: 0x004C2220 File Offset: 0x004C1220
		public virtual ᜁ ᜀ()
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_005B;
					}
					break;
				case 1:
					goto IL_0089;
				case 2:
					if (!this.ᜇ)
					{
						num = 1;
						continue;
					}
					goto IL_0091;
				}
				IL_002A:
				if (this.ᜆ != this.ᜀ.ᜄ)
				{
					num = 0;
					continue;
				}
				if (true)
				{
				}
				num = 2;
				continue;
				goto IL_002A;
			}
			IL_005B:
			if (false)
			{
			}
			throw new InvalidOperationException();
			IL_0089:
			throw new InvalidOperationException();
			IL_0091:
			return this.ᜂ;
		}

		// Token: 0x06006029 RID: 24617 RVA: 0x004C22C4 File Offset: 0x004C12C4
		public virtual void Reset()
		{
			if (this.ᜆ != this.ᜀ.ᜄ)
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
						goto IL_0033;
					}
				}
				IL_0033:
				if (false)
				{
				}
				throw new InvalidOperationException();
			}
			this.ᜃ = this.ᜄ;
			this.ᜇ = false;
			this.ᜁ = default(ᜀ);
			this.ᜂ = default(ᜁ);
		}

		// Token: 0x0600602A RID: 24618 RVA: 0x004C2348 File Offset: 0x004C1348
		public void Dispose()
		{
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
						goto IL_0040;
					default:
						goto IL_0073;
					}
					break;
				case 1:
					goto IL_0040;
				}
				if (true)
				{
				}
				if (!this.ᜈ)
				{
					num = 1;
					continue;
				}
				return;
				IL_0040:
				this.ᜈ = true;
				this.ᜀ = null;
				this.ᜇ = false;
				num = 0;
			}
			IL_0073:
			if (false)
			{
			}
		}

		// Token: 0x0600602B RID: 24619 RVA: 0x004C23D0 File Offset: 0x004C13D0
		object IEnumerator.ᜁ()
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
			return this.ᜄ();
		}

		// Token: 0x040042EE RID: 17134
		private sprᢇ<ᜀ, ᜁ> ᜀ;

		// Token: 0x040042EF RID: 17135
		private ᜀ ᜁ;

		// Token: 0x040042F0 RID: 17136
		private ᜁ ᜂ;

		// Token: 0x040042F1 RID: 17137
		private int ᜃ;

		// Token: 0x040042F2 RID: 17138
		private int ᜄ;

		// Token: 0x040042F3 RID: 17139
		private int ᜅ;

		// Token: 0x040042F4 RID: 17140
		private int ᜆ;

		// Token: 0x040042F5 RID: 17141
		private bool ᜇ;

		// Token: 0x040042F6 RID: 17142
		private bool ᜈ;
	}

	// Token: 0x02000C2A RID: 3114
	[DefaultMember("Item")]
	private class ᜃ : IList<ᜀ>
	{
		// Token: 0x0600602C RID: 24620 RVA: 0x004C2418 File Offset: 0x004C1418
		internal ᜃ(sprᢇ<ᜀ, ᜁ> A_0)
		{
			this.ᜀ = A_0;
		}

		// Token: 0x0600602D RID: 24621 RVA: 0x004C2434 File Offset: 0x004C1434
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

		// Token: 0x0600602E RID: 24622 RVA: 0x004C247C File Offset: 0x004C147C
		public virtual bool get_IsReadOnly()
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

		// Token: 0x0600602F RID: 24623 RVA: 0x004C24B8 File Offset: 0x004C14B8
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

		// Token: 0x06006030 RID: 24624 RVA: 0x004C24F4 File Offset: 0x004C14F4
		public virtual bool ᜃ()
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
			return this.ᜀ.ᜁ();
		}

		// Token: 0x06006031 RID: 24625 RVA: 0x004C253C File Offset: 0x004C153C
		public virtual object ᜂ()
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
			return this.ᜀ.ᜆ();
		}

		// Token: 0x06006032 RID: 24626 RVA: 0x004C2584 File Offset: 0x004C1584
		public virtual void Add(ᜀ key)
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

		// Token: 0x06006033 RID: 24627 RVA: 0x004C25C4 File Offset: 0x004C15C4
		public virtual void Clear()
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

		// Token: 0x06006034 RID: 24628 RVA: 0x004C2604 File Offset: 0x004C1604
		public virtual bool Contains(ᜀ key)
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
			return this.ᜀ.ᜀ(key);
		}

		// Token: 0x06006035 RID: 24629 RVA: 0x004C264C File Offset: 0x004C164C
		public virtual void CopyTo(ᜀ[] array, int arrayIndex)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					goto IL_005E;
				case 2:
					if (array.Rank != 1)
					{
						num = 1;
						continue;
					}
					goto IL_0060;
				}
				if (true)
				{
				}
				if (array == null)
				{
					goto IL_0060;
				}
				num = 0;
			}
			IL_003F:
			throw new ArgumentException();
			IL_005E:
			goto IL_003F;
			IL_0060:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003F;
			default:
				if (false)
				{
				}
				Array.Copy(this.ᜀ.ᜁ, 0, array, arrayIndex, this.ᜀ.get_Count());
				return;
			}
		}

		// Token: 0x06006036 RID: 24630 RVA: 0x004C26F4 File Offset: 0x004C16F4
		public virtual void ᜁ(int A_0, ᜀ A_1)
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

		// Token: 0x06006037 RID: 24631 RVA: 0x004C2734 File Offset: 0x004C1734
		public virtual ᜀ ᜀ(int A_0)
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

		// Token: 0x06006038 RID: 24632 RVA: 0x004C277C File Offset: 0x004C177C
		public virtual void ᜀ(int A_0, ᜀ A_1)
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

		// Token: 0x06006039 RID: 24633 RVA: 0x004C27BC File Offset: 0x004C17BC
		public virtual IEnumerator<ᜀ> GetEnumerator()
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
			sprᢇ<ᜀ, ᜁ>.ᜃ.ᜀ ᜀ = new sprᢇ<ᜀ, ᜁ>.ᜃ.ᜀ(0);
			ᜀ.ᜂ = this;
			return ᜀ;
		}

		// Token: 0x0600603A RID: 24634 RVA: 0x004C2808 File Offset: 0x004C1808
		IEnumerator IEnumerable.ᜀ()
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
			return this.GetEnumerator();
		}

		// Token: 0x0600603B RID: 24635 RVA: 0x004C284C File Offset: 0x004C184C
		public virtual int ᜀ(ᜀ A_0)
		{
			int num = 15;
			int num2 = 2;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A3;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_005D;
					case 1:
					{
						int num3;
						return num3;
					}
					case 3:
					{
						int num3;
						if (num3 >= 0)
						{
							num2 = 1;
							continue;
						}
						return -1;
					}
					}
					if (A_0 == null)
					{
						if (true)
						{
						}
						num2 = 0;
					}
					else
					{
						int num3 = Array.BinarySearch<ᜀ>(this.ᜀ.ᜁ, 0, this.ᜀ.get_Count(), A_0, this.ᜀ.ᜅ);
						num2 = 3;
					}
					break;
				}
			}
			IL_005D:
			IL_00A3:
			throw new ArgumentNullException(PdfNamedAction.b("\ue68c\uea8e\ue890", num));
		}

		// Token: 0x0600603C RID: 24636 RVA: 0x004C291C File Offset: 0x004C191C
		public virtual bool Remove(ᜀ key)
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

		// Token: 0x0600603D RID: 24637 RVA: 0x004C295C File Offset: 0x004C195C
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

		// Token: 0x040042F7 RID: 17143
		private sprᢇ<ᜀ, ᜁ> ᜀ;

		// Token: 0x02000C2B RID: 3115
		[CompilerGenerated]
		private sealed class ᜀ : IEnumerator<ᜀ>
		{
			// Token: 0x0600603E RID: 24638 RVA: 0x004C299C File Offset: 0x004C199C
			bool IEnumerator.ᜀ()
			{
				for (;;)
				{
					int num = this.ᜁ;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00DE;
						case 1:
							if (this.ᜃ >= this.ᜂ.ᜀ.ᜃ)
							{
								num2 = 5;
								continue;
							}
							goto IL_009B;
						case 2:
							switch (num)
							{
							case 0:
								this.ᜁ = -1;
								this.ᜃ = 0;
								num2 = 0;
								continue;
							case 1:
								this.ᜁ = -1;
								this.ᜃ++;
								break;
							default:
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
									num2 = 4;
									continue;
								}
								break;
							}
							num2 = 6;
							continue;
						case 3:
							return false;
						case 4:
							num2 = 3;
							continue;
						case 5:
							return false;
						case 6:
							goto IL_00DE;
						}
						break;
						IL_00DE:
						num2 = 1;
					}
				}
				IL_009B:
				this.ᜄ = this.ᜂ.ᜀ.ᜁ[this.ᜃ];
				this.ᜀ = this.ᜄ;
				this.ᜁ = 1;
				return true;
			}

			// Token: 0x0600603F RID: 24639 RVA: 0x004C2AD4 File Offset: 0x004C1AD4
			[DebuggerHidden]
			ᜀ IEnumerator<ᜀ>.ᜁ()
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

			// Token: 0x06006040 RID: 24640 RVA: 0x004C2B18 File Offset: 0x004C1B18
			[DebuggerHidden]
			void IEnumerator.ᜃ()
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

			// Token: 0x06006041 RID: 24641 RVA: 0x004C2B58 File Offset: 0x004C1B58
			void IDisposable.ᜂ()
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
			}

			// Token: 0x06006042 RID: 24642 RVA: 0x004C2B94 File Offset: 0x004C1B94
			[DebuggerHidden]
			object IEnumerator.ᜄ()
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

			// Token: 0x06006043 RID: 24643 RVA: 0x004C2BDC File Offset: 0x004C1BDC
			[DebuggerHidden]
			public ᜀ(int A_0)
			{
				this.ᜁ = A_0;
			}

			// Token: 0x040042F8 RID: 17144
			private ᜀ ᜀ;

			// Token: 0x040042F9 RID: 17145
			private int ᜁ;

			// Token: 0x040042FA RID: 17146
			public sprᢇ<ᜀ, ᜁ>.ᜃ ᜂ;

			// Token: 0x040042FB RID: 17147
			public int ᜃ;

			// Token: 0x040042FC RID: 17148
			public ᜀ ᜄ;
		}
	}

	// Token: 0x02000C2C RID: 3116
	[DefaultMember("Item")]
	private class ᜁ : IList<ᜁ>
	{
		// Token: 0x06006044 RID: 24644 RVA: 0x004C2BF8 File Offset: 0x004C1BF8
		internal ᜁ(sprᢇ<ᜀ, ᜁ> A_0)
		{
			this.ᜀ = A_0;
			this.ᜀ();
		}

		// Token: 0x06006045 RID: 24645 RVA: 0x004C2C18 File Offset: 0x004C1C18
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
			this.ᜁ = new ᜁ[count];
			this.ᜀ.ᜂ.Values.CopyTo(this.ᜁ, 0);
			ᜀ[] array = new ᜀ[count];
			this.ᜀ.ᜂ.Keys.CopyTo(array, 0);
			Array.Sort<ᜀ, ᜁ>(array, this.ᜁ, this.ᜀ.ᜅ);
		}

		// Token: 0x06006046 RID: 24646 RVA: 0x004C2CBC File Offset: 0x004C1CBC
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

		// Token: 0x06006047 RID: 24647 RVA: 0x004C2D04 File Offset: 0x004C1D04
		public virtual bool get_IsReadOnly()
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

		// Token: 0x06006048 RID: 24648 RVA: 0x004C2D40 File Offset: 0x004C1D40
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

		// Token: 0x06006049 RID: 24649 RVA: 0x004C2D7C File Offset: 0x004C1D7C
		public virtual bool ᜄ()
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

		// Token: 0x0600604A RID: 24650 RVA: 0x004C2DC4 File Offset: 0x004C1DC4
		public virtual object ᜃ()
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
			return this.ᜀ.ᜆ();
		}

		// Token: 0x0600604B RID: 24651 RVA: 0x004C2E0C File Offset: 0x004C1E0C
		public virtual void Add(ᜁ value)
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

		// Token: 0x0600604C RID: 24652 RVA: 0x004C2E4C File Offset: 0x004C1E4C
		public virtual void Clear()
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

		// Token: 0x0600604D RID: 24653 RVA: 0x004C2E8C File Offset: 0x004C1E8C
		public virtual bool Contains(ᜁ value)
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
			return this.ᜀ.ᜀ(value);
		}

		// Token: 0x0600604E RID: 24654 RVA: 0x004C2ED4 File Offset: 0x004C1ED4
		public virtual void CopyTo(ᜁ[] array, int arrayIndex)
		{
			for (;;)
			{
				IL_0000:
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0070;
					case 1:
						if (true)
						{
						}
						if (array.Rank != 1)
						{
							num = 0;
							continue;
						}
						goto IL_0072;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					}
					if (array == null)
					{
						goto IL_0072;
					}
					num = 3;
				}
			}
			IL_0070:
			throw new ArgumentException();
			IL_0072:
			Array.Copy(this.ᜁ, 0, array, arrayIndex, this.ᜀ.get_Count());
		}

		// Token: 0x0600604F RID: 24655 RVA: 0x004C2F78 File Offset: 0x004C1F78
		public virtual void ᜁ(int A_0, ᜁ A_1)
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

		// Token: 0x06006050 RID: 24656 RVA: 0x004C2FB8 File Offset: 0x004C1FB8
		public virtual ᜁ ᜀ(int A_0)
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

		// Token: 0x06006051 RID: 24657 RVA: 0x004C3000 File Offset: 0x004C2000
		public virtual void ᜀ(int A_0, ᜁ A_1)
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

		// Token: 0x06006052 RID: 24658 RVA: 0x004C3048 File Offset: 0x004C2048
		public virtual IEnumerator<ᜁ> GetEnumerator()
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
			sprᢇ<ᜀ, ᜁ>.ᜁ.ᜀ ᜀ = new sprᢇ<ᜀ, ᜁ>.ᜁ.ᜀ(0);
			ᜀ.ᜂ = this;
			return ᜀ;
		}

		// Token: 0x06006053 RID: 24659 RVA: 0x004C3094 File Offset: 0x004C2094
		IEnumerator IEnumerable.ᜁ()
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
			return this.GetEnumerator();
		}

		// Token: 0x06006054 RID: 24660 RVA: 0x004C30D8 File Offset: 0x004C20D8
		public virtual int ᜀ(ᜁ A_0)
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
			return Array.IndexOf<ᜁ>(this.ᜁ, A_0, 0, this.ᜀ.get_Count());
		}

		// Token: 0x06006055 RID: 24661 RVA: 0x004C312C File Offset: 0x004C212C
		public virtual bool Remove(ᜁ value)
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

		// Token: 0x06006056 RID: 24662 RVA: 0x004C316C File Offset: 0x004C216C
		public virtual void ᜁ(int A_0)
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

		// Token: 0x040042FD RID: 17149
		private sprᢇ<ᜀ, ᜁ> ᜀ;

		// Token: 0x040042FE RID: 17150
		private ᜁ[] ᜁ;

		// Token: 0x02000C2D RID: 3117
		[CompilerGenerated]
		private sealed class ᜀ : IEnumerator<ᜁ>
		{
			// Token: 0x06006057 RID: 24663 RVA: 0x004C31AC File Offset: 0x004C21AC
			bool IEnumerator.ᜁ()
			{
				for (;;)
				{
					int num = this.ᜁ;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (true)
							{
							}
							num2 = 6;
							continue;
						case 1:
							if (this.ᜃ >= this.ᜂ.ᜀ.ᜃ)
							{
								num2 = 5;
								continue;
							}
							goto IL_0072;
						case 2:
							goto IL_00CD;
						case 3:
							switch (num)
							{
							case 0:
								this.ᜁ = -1;
								this.ᜃ = 0;
								this.ᜅ = this.ᜂ.ᜀ.ᜁ;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									num2 = 2;
									continue;
								}
								break;
							case 1:
								break;
							default:
								num2 = 0;
								continue;
							}
							this.ᜁ = -1;
							this.ᜃ++;
							num2 = 4;
							continue;
						case 4:
							goto IL_00CD;
						case 5:
							return false;
						case 6:
							return false;
						}
						break;
						IL_00CD:
						num2 = 1;
					}
				}
				IL_0072:
				this.ᜄ = this.ᜂ.ᜀ.ᜂ[this.ᜅ[this.ᜃ]];
				this.ᜀ = this.ᜄ;
				this.ᜁ = 1;
				return true;
			}

			// Token: 0x06006058 RID: 24664 RVA: 0x004C3304 File Offset: 0x004C2304
			[DebuggerHidden]
			ᜁ IEnumerator<ᜁ>.ᜂ()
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

			// Token: 0x06006059 RID: 24665 RVA: 0x004C3348 File Offset: 0x004C2348
			[DebuggerHidden]
			void IEnumerator.ᜃ()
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

			// Token: 0x0600605A RID: 24666 RVA: 0x004C3388 File Offset: 0x004C2388
			void IDisposable.ᜀ()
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
			}

			// Token: 0x0600605B RID: 24667 RVA: 0x004C33C4 File Offset: 0x004C23C4
			[DebuggerHidden]
			object IEnumerator.ᜄ()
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

			// Token: 0x0600605C RID: 24668 RVA: 0x004C340C File Offset: 0x004C240C
			[DebuggerHidden]
			public ᜀ(int A_0)
			{
				this.ᜁ = A_0;
			}

			// Token: 0x040042FF RID: 17151
			private ᜁ ᜀ;

			// Token: 0x04004300 RID: 17152
			private int ᜁ;

			// Token: 0x04004301 RID: 17153
			public sprᢇ<ᜀ, ᜁ>.ᜁ ᜂ;

			// Token: 0x04004302 RID: 17154
			public int ᜃ;

			// Token: 0x04004303 RID: 17155
			public ᜁ ᜄ;

			// Token: 0x04004304 RID: 17156
			public ᜀ[] ᜅ;
		}
	}
}
