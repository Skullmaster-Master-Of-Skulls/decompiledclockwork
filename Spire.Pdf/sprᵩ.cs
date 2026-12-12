using System;
using System.Collections.Generic;
using System.Reflection;
using Spire.Pdf.Actions;

// Token: 0x02000938 RID: 2360
[DefaultMember("Item")]
internal class spr\u1D69<ᜀ, ᜁ>
{
	// Token: 0x06004854 RID: 18516 RVA: 0x003A18BC File Offset: 0x003A08BC
	public spr\u1D69()
		: this(1024)
	{
	}

	// Token: 0x06004855 RID: 18517 RVA: 0x003A18D4 File Offset: 0x003A08D4
	public spr\u1D69(int A_0)
	{
		this.ᜀ = new Dictionary<object, spr\u1D69<ᜀ, ᜁ>.ᜁ<ᜀ, ᜁ>>();
		this.ᜁ = A_0;
	}

	// Token: 0x06004856 RID: 18518 RVA: 0x003A1904 File Offset: 0x003A0904
	private spr\u1D69<ᜀ, ᜁ>.ᜁ<ᜀ, ᜁ> ᜀ(ᜀ A_0)
	{
		int num = 1;
		spr\u1D69<ᜀ, ᜁ>.ᜁ<ᜀ, ᜁ> ᜁ;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (ᜁ != null)
				{
					num = 3;
					continue;
				}
				goto IL_00A5;
			case 2:
				ᜁ = this.ᜀ[A_0];
				num = 0;
				continue;
			case 3:
				goto IL_00A3;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00A5;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				if (!this.ᜀ.ContainsKey(A_0))
				{
					goto IL_00A5;
				}
				num = 2;
				break;
			}
		}
		IL_00A3:
		ᜁ.ᜀ().ᜁ();
		return ᜁ;
		IL_00A5:
		return null;
	}

	// Token: 0x06004857 RID: 18519 RVA: 0x003A19B8 File Offset: 0x003A09B8
	public ᜁ ᜁ(ᜀ A_0)
	{
		spr\u1D69<ᜀ, ᜁ>.ᜁ<ᜀ, ᜁ> ᜁ;
		for (;;)
		{
			ᜁ = this.ᜀ(A_0);
			if (ᜁ == null)
			{
				goto IL_0042;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_002B;
			}
		}
		IL_002B:
		if (false)
		{
		}
		return ᜁ.ᜁ();
		IL_0042:
		throw new KeyNotFoundException();
	}

	// Token: 0x06004858 RID: 18520 RVA: 0x003A1A0C File Offset: 0x003A0A0C
	public void ᜀ(ᜀ A_0, ᜁ A_1)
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
		this.ᜁ(A_0, A_1);
	}

	// Token: 0x06004859 RID: 18521 RVA: 0x003A1A50 File Offset: 0x003A0A50
	public bool ᜂ(ᜀ A_0)
	{
		for (;;)
		{
			spr\u1D69<ᜀ, ᜁ>.ᜁ<ᜀ, ᜁ> ᜁ = this.ᜀ(A_0);
			if (ᜁ == null)
			{
				return false;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0023;
			}
		}
		IL_0023:
		if (false)
		{
		}
		if (true)
		{
		}
		return true;
	}

	// Token: 0x0600485A RID: 18522 RVA: 0x003A1A9C File Offset: 0x003A0A9C
	public void ᜁ()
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

	// Token: 0x0600485B RID: 18523 RVA: 0x003A1AE4 File Offset: 0x003A0AE4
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
		return this.ᜀ.Count;
	}

	// Token: 0x0600485C RID: 18524 RVA: 0x003A1B2C File Offset: 0x003A0B2C
	private void ᜀ()
	{
		for (;;)
		{
			spr\u1D69<ᜀ, ᜁ>.ᜀ<ᜀ>[] array = new spr\u1D69<ᜀ, ᜁ>.ᜀ<ᜀ>[this.ᜀ.Keys.Count];
			this.ᜀ.Keys.CopyTo((object[])array, 0);
			Array.Sort<spr\u1D69<ᜀ, ᜁ>.ᜀ<ᜀ>>(array);
			int num = (int)((double)this.ᜁ * 0.25);
			int num2 = 0;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_009B;
					case 1:
						return;
					case 2:
						if (num2 >= num)
						{
							num3 = 1;
							continue;
						}
						this.ᜀ.Remove(array[num2]);
						num2++;
						num3 = 3;
						continue;
					case 3:
						goto IL_009B;
					}
					break;
					IL_009B:
					num3 = 2;
				}
				break;
			}
			}
		}
	}

	// Token: 0x0600485D RID: 18525 RVA: 0x003A1C10 File Offset: 0x003A0C10
	public void ᜁ(ᜀ A_0, ᜁ A_1)
	{
		spr\u1D69<ᜀ, ᜁ>.ᜁ<ᜀ, ᜁ> ᜁ;
		for (;;)
		{
			for (;;)
			{
				ᜁ = this.ᜀ(A_0);
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_006B;
					case 1:
						if (this.ᜀ.Count >= this.ᜁ)
						{
							num = 4;
							continue;
						}
						goto IL_00A7;
					case 2:
						goto IL_0053;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							if (ᜁ != null)
							{
								num = 2;
								continue;
							}
							num = 1;
							continue;
						}
						break;
					case 4:
						this.ᜀ();
						if (true)
						{
						}
						num = 0;
						continue;
					}
					break;
				}
			}
		}
		IL_0053:
		ᜁ.ᜀ(A_1);
		return;
		IL_006B:
		IL_00A7:
		spr\u1D69<ᜀ, ᜁ>.ᜀ<ᜀ> ᜀ = new spr\u1D69<ᜀ, ᜁ>.ᜀ<ᜀ>(A_0);
		ᜁ = new spr\u1D69<ᜀ, ᜁ>.ᜁ<ᜀ, ᜁ>(ᜀ, A_1);
		this.ᜀ[ᜀ] = ᜁ;
	}

	// Token: 0x040034A5 RID: 13477
	private Dictionary<object, spr\u1D69<ᜀ, ᜁ>.ᜁ<ᜀ, ᜁ>> ᜀ;

	// Token: 0x040034A6 RID: 13478
	private int ᜁ = 1024;

	// Token: 0x02000939 RID: 2361
	internal class ᜀ<ᜂ> : IEquatable<spr\u1D69<ᜀ, ᜁ>.ᜀ<ᜂ>>, IEquatable<ᜂ>, IComparable<spr\u1D69<ᜀ, ᜁ>.ᜀ<ᜂ>>
	{
		// Token: 0x0600485E RID: 18526 RVA: 0x003A1CE0 File Offset: 0x003A0CE0
		public ᜀ(ᜂ A_0)
		{
			int num = 12;
			this.ᜀ = default(ᜂ);
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue189\ue98b\uf78d", num));
			}
			this.ᜁ = A_0.GetHashCode();
			this.ᜀ = A_0;
			this.ᜂ = DateTime.Now;
		}

		// Token: 0x0600485F RID: 18527 RVA: 0x003A1D4C File Offset: 0x003A0D4C
		public ᜂ ᜂ()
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

		// Token: 0x06004860 RID: 18528 RVA: 0x003A1D90 File Offset: 0x003A0D90
		public void ᜁ()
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
			this.ᜂ = DateTime.Now;
		}

		// Token: 0x06004861 RID: 18529 RVA: 0x003A1DD8 File Offset: 0x003A0DD8
		public virtual int ᜀ()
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

		// Token: 0x06004862 RID: 18530 RVA: 0x003A1E1C File Offset: 0x003A0E1C
		public bool ᜀ(ᜂ A_0)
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
			ᜂ ᜂ = this.ᜂ();
			return ᜂ.Equals(A_0);
		}

		// Token: 0x06004863 RID: 18531 RVA: 0x003A1E74 File Offset: 0x003A0E74
		public bool ᜀ(spr\u1D69<ᜀ, ᜁ>.ᜀ<ᜂ> A_0)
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
			ᜂ ᜂ = this.ᜂ();
			return ᜂ.Equals(A_0.ᜂ());
		}

		// Token: 0x06004864 RID: 18532 RVA: 0x003A1ED0 File Offset: 0x003A0ED0
		public virtual bool ᜀ(object A_0)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_005E;
				case 1:
					if (A_0 is ᜂ)
					{
						num = 2;
						continue;
					}
					return false;
				case 2:
					goto IL_0085;
				}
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
					if (A_0 is spr\u1D69<ᜀ, ᜁ>.ᜀ<ᜂ>)
					{
						num = 0;
						continue;
					}
					break;
				}
				num = 1;
			}
			IL_005E:
			return this.ᜀ((spr\u1D69<ᜀ, ᜁ>.ᜀ<ᜂ>)A_0);
			IL_0085:
			return this.ᜀ((ᜂ)((object)A_0));
		}

		// Token: 0x06004865 RID: 18533 RVA: 0x003A1F74 File Offset: 0x003A0F74
		public int ᜁ(spr\u1D69<ᜀ, ᜁ>.ᜀ<ᜂ> A_0)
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
			return this.ᜂ.CompareTo(A_0.ᜂ);
		}

		// Token: 0x040034A7 RID: 13479
		private ᜂ ᜀ;

		// Token: 0x040034A8 RID: 13480
		private int ᜁ;

		// Token: 0x040034A9 RID: 13481
		private DateTime ᜂ;
	}

	// Token: 0x0200093A RID: 2362
	internal class ᜁ<ᜂ, ᜃ>
	{
		// Token: 0x06004866 RID: 18534 RVA: 0x003A1FC0 File Offset: 0x003A0FC0
		public ᜁ(spr\u1D69<ᜀ, ᜁ>.ᜀ<ᜂ> A_0, ᜃ A_1)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_1;
		}

		// Token: 0x06004867 RID: 18535 RVA: 0x003A1FF0 File Offset: 0x003A0FF0
		public spr\u1D69<ᜀ, ᜁ>.ᜀ<ᜂ> ᜀ()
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

		// Token: 0x06004868 RID: 18536 RVA: 0x003A2034 File Offset: 0x003A1034
		public ᜃ ᜁ()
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

		// Token: 0x06004869 RID: 18537 RVA: 0x003A2078 File Offset: 0x003A1078
		public void ᜀ(ᜃ A_0)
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

		// Token: 0x040034AA RID: 13482
		private spr\u1D69<ᜀ, ᜁ>.ᜀ<ᜂ> ᜀ;

		// Token: 0x040034AB RID: 13483
		private ᜃ ᜁ = default(ᜃ);
	}
}
