using System;
using System.Threading;

// Token: 0x02000A3B RID: 2619
internal class spr\u2292 : sprᦇ
{
	// Token: 0x060050E2 RID: 20706 RVA: 0x00413604 File Offset: 0x00412604
	public spr\u2292(spr\u20DA A_0)
	{
		this.ᜀ = A_0;
		if (A_0 != null && A_0.ᜐ() != null)
		{
			sprᾄ[] array = A_0.ᜐ().ᜁ(3, 1);
			if (array != null && array.Length > 0)
			{
				this.ᜅ = array[0];
			}
		}
	}

	// Token: 0x060050E3 RID: 20707 RVA: 0x0041366C File Offset: 0x0041266C
	[Obsolete("please use TTFFont.Encoding.DecodeToGID(char unicode) => GetGlyphWidth(glyphId) instead")]
	internal double ᜀ(char A_0)
	{
		for (;;)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_009D;
				case 2:
					if (A_0 != '\0')
					{
						num = 1;
						continue;
					}
					goto IL_009F;
				case 3:
					num = 2;
					continue;
				}
				if (true)
				{
				}
				if (this.ᜅ == null)
				{
					break;
				}
				num = 3;
			}
			IL_009F:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_00B5;
			}
		}
		IL_009D:
		int num2 = this.ᜅ.ᜀ(A_0);
		return (double)this.ᜀ.ᜈ().ᜁ().ᜀ(num2)
			.ᜀ / this.ᜀ.ᜁ().ᜌ();
		IL_00B5:
		if (false)
		{
		}
		return 0.0;
	}

	// Token: 0x060050E4 RID: 20708 RVA: 0x00413740 File Offset: 0x00412740
	public override double ᜀ(sprᥲ A_0)
	{
		double num2;
		for (;;)
		{
			spr\u20B8 spr_u20B = A_0 as spr\u20B8;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 5;
					continue;
				case 1:
					goto IL_012F;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F8;
					default:
						if (false)
						{
						}
						if (spr\u20B8.ᜀ(spr_u20B, null))
						{
							if (true)
							{
							}
							num = 0;
							continue;
						}
						goto IL_0160;
					}
					break;
				case 3:
					goto IL_015E;
				case 4:
					num2 = (double)this.ᜀ.ᜈ().ᜁ().ᜀ(spr_u20B.ᜂ())
						.ᜀ;
					num = 3;
					continue;
				case 5:
					if (this.ᜀ.ᜈ().ᜁ().ᜀ() == 1)
					{
						goto IL_00F8;
					}
					num = 8;
					continue;
				case 6:
					return num2;
				case 7:
					num2 = (double)this.ᜀ.ᜈ().ᜁ().ᜀ(0)
						.ᜀ;
					num = 1;
					continue;
				case 8:
					if (spr_u20B.ᜂ() <= this.ᜀ.ᜈ().ᜁ().ᜀ() - 1)
					{
						num = 4;
						continue;
					}
					num2 = (double)this.ᜀ.ᜅ().ᜂ();
					num = 6;
					continue;
				}
				break;
				IL_00F8:
				num = 7;
			}
		}
		return num2;
		IL_012F:
		IL_015E:
		return num2;
		IL_0160:
		return base.ᜀ(A_0);
	}

	// Token: 0x060050E5 RID: 20709 RVA: 0x004138B4 File Offset: 0x004128B4
	public override double ᜂ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0033;
		}
		if (false)
		{
		}
		if (this.ᜀ.ᜅ() == null)
		{
			return 0.0;
		}
		IL_0033:
		if (true)
		{
		}
		return (double)this.ᜀ.ᜅ().ᜁ();
	}

	// Token: 0x060050E6 RID: 20710 RVA: 0x0041391C File Offset: 0x0041291C
	public override void ᜁ(double A_0)
	{
		for (;;)
		{
			IL_0000:
			int num = 0;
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
					case 1:
						this.ᜀ.ᜅ().ᜀ((short)A_0);
						if (true)
						{
						}
						num = 2;
						continue;
					case 2:
						return;
					}
					if (this.ᜀ.ᜅ() == null)
					{
						return;
					}
					num = 1;
					break;
				}
			}
		}
	}

	// Token: 0x060050E7 RID: 20711 RVA: 0x004139A8 File Offset: 0x004129A8
	public override double ᜄ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0033;
		}
		if (false)
		{
		}
		if (this.ᜀ.ᜅ() == null)
		{
			return 0.0;
		}
		IL_0033:
		if (true)
		{
		}
		return (double)this.ᜀ.ᜅ().ᜄ();
	}

	// Token: 0x060050E8 RID: 20712 RVA: 0x00413A10 File Offset: 0x00412A10
	public override void ᜀ(double A_0)
	{
		for (;;)
		{
			IL_0000:
			int num = 2;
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
						this.ᜀ.ᜅ().ᜁ((short)A_0);
						num = 1;
						continue;
					case 1:
						return;
					}
					if (this.ᜀ.ᜅ() == null)
					{
						return;
					}
					num = 0;
					break;
				}
			}
		}
	}

	// Token: 0x060050E9 RID: 20713 RVA: 0x00413A9C File Offset: 0x00412A9C
	public override double ᜈ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_003B;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		if (this.ᜀ.ᜅ() == null)
		{
			return 0.0;
		}
		IL_003B:
		return (double)this.ᜀ.ᜅ().ᜀ();
	}

	// Token: 0x060050EA RID: 20714 RVA: 0x00413B04 File Offset: 0x00412B04
	public override double ᜅ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0033;
		}
		if (false)
		{
		}
		if (this.ᜀ.ᜋ() == null)
		{
			return this.ᜄ();
		}
		IL_0033:
		if (true)
		{
		}
		return (double)this.ᜀ.ᜋ().\u1719();
	}

	// Token: 0x060050EB RID: 20715 RVA: 0x00413B68 File Offset: 0x00412B68
	public override double ᜇ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_003B;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		if (this.ᜀ.ᜋ() == null)
		{
			return this.ᜈ();
		}
		IL_003B:
		return (double)this.ᜀ.ᜋ().ᜌ();
	}

	// Token: 0x060050EC RID: 20716 RVA: 0x00413BCC File Offset: 0x00412BCC
	public override double ᜆ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0033;
		}
		if (false)
		{
		}
		if (this.ᜀ.ᜋ() == null)
		{
			return this.ᜄ();
		}
		IL_0033:
		if (true)
		{
		}
		return (double)this.ᜀ.ᜋ().\u171E();
	}

	// Token: 0x060050ED RID: 20717 RVA: 0x00413C30 File Offset: 0x00412C30
	public override spr\u224C ᜃ()
	{
		for (;;)
		{
			IL_0000:
			int num = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0000;
				default:
				{
					if (false)
					{
					}
					object obj;
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						break;
					case 1:
						goto IL_0171;
					case 2:
						try
						{
							num = 5;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_015D;
								case 1:
									this.ᜁ = new spr\u224C((double)this.ᜀ.ᜁ().ᜈ(), (double)this.ᜀ.ᜁ().ᜇ(), (double)this.ᜀ.ᜁ().ᜅ(), (double)this.ᜀ.ᜁ().ᜄ());
									num = 0;
									continue;
								case 2:
									goto IL_0168;
								case 3:
									goto IL_015D;
								case 4:
									num = 6;
									continue;
								case 6:
									if (this.ᜀ.ᜁ() != null)
									{
										num = 1;
										continue;
									}
									this.ᜁ = new spr\u224C(0.0, 0.0, 0.0, 0.0);
									num = 3;
									continue;
								}
								if (this.ᜁ == null)
								{
									num = 4;
									continue;
								}
								IL_015D:
								num = 2;
							}
							IL_0168:
							goto IL_018E;
						}
						finally
						{
							Monitor.Exit(obj);
						}
						goto IL_0171;
					}
					if (this.ᜁ == null)
					{
						num = 1;
						break;
					}
					goto IL_018E;
					IL_0171:
					Monitor.Enter(obj = this.ᜃ);
					num = 2;
					break;
				}
				}
			}
		}
		IL_018E:
		return this.ᜁ;
	}

	// Token: 0x060050EE RID: 20718 RVA: 0x00413DF0 File Offset: 0x00412DF0
	public override sprἳ ᜀ()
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
				{
					if (false)
					{
					}
					if (true)
					{
					}
					object obj;
					switch (num)
					{
					case 0:
						try
						{
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 1:
									goto IL_00DB;
								case 2:
								{
									double[] array = new double[6];
									array[0] = 1.0 / this.ᜁ();
									array[3] = 1.0 / this.ᜁ();
									this.ᜂ = new sprἳ(array);
									num = 1;
									continue;
								}
								case 3:
									goto IL_00E3;
								}
								if (this.ᜂ == null)
								{
									num = 2;
									continue;
								}
								IL_00DB:
								num = 3;
							}
							IL_00E3:
							goto IL_0109;
						}
						finally
						{
							Monitor.Exit(obj);
						}
						goto IL_00EC;
					case 2:
						goto IL_00EC;
					}
					if (this.ᜂ == null)
					{
						num = 2;
						break;
					}
					goto IL_0109;
					IL_00EC:
					Monitor.Enter(obj = this.ᜄ);
					num = 0;
					break;
				}
				}
			}
		}
		IL_0109:
		return this.ᜂ;
	}

	// Token: 0x060050EF RID: 20719 RVA: 0x00413F1C File Offset: 0x00412F1C
	public override double ᜀ(sprᥲ A_0, sprᥲ A_1)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_009E;
			case 2:
				goto IL_006E;
			case 3:
				if (this.ᜀ.ᜄ().ᜀ().ᜇ.Count > 0)
				{
					num = 0;
					continue;
				}
				goto IL_00E6;
			case 4:
				if (this.ᜀ.ᜄ() != null)
				{
					num = 2;
					continue;
				}
				goto IL_00E6;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006E;
				default:
					goto IL_0066;
				}
				break;
			}
			if (this.ᜇ.Count > 0)
			{
				if (true)
				{
				}
				num = 5;
				continue;
			}
			num = 4;
			continue;
			IL_006E:
			num = 3;
		}
		IL_0066:
		if (false)
		{
		}
		return base.ᜀ(A_0, A_1);
		IL_009E:
		return this.ᜀ.ᜄ().ᜀ().ᜀ(A_0, A_1);
		IL_00E6:
		return 0.0;
	}

	// Token: 0x060050F0 RID: 20720 RVA: 0x00414018 File Offset: 0x00413018
	public override uint ᜁ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			return 1000U;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		if (this.ᜀ.ᜁ() != null)
		{
			return this.ᜀ.ᜁ().ᜌ();
		}
		return 1000U;
	}

	// Token: 0x060050F1 RID: 20721 RVA: 0x00414078 File Offset: 0x00413078
	public override void ᜀ(uint A_0)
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
					if (false)
					{
					}
					switch (num)
					{
					case 0:
						this.ᜀ.ᜁ().ᜀ(A_0);
						num = 2;
						continue;
					case 2:
						return;
					}
					if (true)
					{
					}
					if (this.ᜀ.ᜁ() == null)
					{
						return;
					}
					num = 0;
					break;
				}
			}
		}
	}

	// Token: 0x060050F2 RID: 20722 RVA: 0x00414104 File Offset: 0x00413104
	public override int ᜁ(sprᥲ A_0)
	{
		if (true)
		{
		}
		spr\u20B8 spr_u20B;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			spr_u20B = A_0 as spr\u20B8;
			if (!spr\u20B8.ᜀ(spr_u20B, null))
			{
				return A_0.GetHashCode();
			}
			break;
		}
		return spr_u20B.ᜂ().GetHashCode();
	}

	// Token: 0x04003AA6 RID: 15014
	private new spr\u20DA ᜀ;

	// Token: 0x04003AA7 RID: 15015
	private new spr\u224C ᜁ;

	// Token: 0x04003AA8 RID: 15016
	private sprἳ ᜂ;

	// Token: 0x04003AA9 RID: 15017
	private new object ᜃ = new object();

	// Token: 0x04003AAA RID: 15018
	private object ᜄ = new object();

	// Token: 0x04003AAB RID: 15019
	[Obsolete("please use TTFFont.Encoding.DecodeToGID(char unicode) => GetGlyphWidth(glyphId) instead")]
	private sprᾄ ᜅ;
}
