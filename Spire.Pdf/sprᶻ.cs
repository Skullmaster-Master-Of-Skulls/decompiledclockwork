using System;
using System.Collections;
using System.Drawing;
using System.Reflection;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement;

// Token: 0x02000A21 RID: 2593
[DefaultMember("Item")]
internal class spr\u1DBB : IEnumerator, IEnumerable, spr\u25AA
{
	// Token: 0x06005007 RID: 20487 RVA: 0x0040A7E4 File Offset: 0x004097E4
	internal spr\u1DBB()
	{
		this.ᜅ = false;
	}

	// Token: 0x06005008 RID: 20488 RVA: 0x0040A80C File Offset: 0x0040980C
	internal spr\u1DBB(PageElementSortDimensionEnum A_0, bool A_1)
	{
		this.ᜃ = A_0;
		this.ᜄ = A_1;
		this.ᜅ = false;
	}

	// Token: 0x06005009 RID: 20489 RVA: 0x0040A840 File Offset: 0x00409840
	internal void ᜅ()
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
		this.ᜅ = false;
		this.ᜀ.Clear();
	}

	// Token: 0x0600500A RID: 20490 RVA: 0x0040A890 File Offset: 0x00409890
	internal bool ᜁ()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			bool flag = false;
			IEnumerator enumerator = this.ᜎ();
			try
			{
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00C0;
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num = 6;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						num = 2;
						continue;
					}
					case 2:
					{
						sprᠡ sprᠡ;
						if (sprᠡ.ᜇ() is sprឫ)
						{
							num = 0;
							continue;
						}
						break;
					}
					case 3:
						goto IL_00DC;
					case 4:
						goto IL_00D0;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C0;
						default:
							if (false)
							{
							}
							goto IL_00D0;
						}
						break;
					}
					IL_0088:
					num = 1;
					continue;
					goto IL_0088;
					IL_00C0:
					flag = true;
					num = 4;
					continue;
					IL_00D0:
					num = 3;
				}
				IL_00DC:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (disposable != null)
							{
								num = 1;
								continue;
							}
							goto IL_0122;
						case 1:
							disposable.Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_0120;
						}
						break;
					}
				}
				IL_0120:
				IL_0122:;
			}
			return flag;
		}
		}
	}

	// Token: 0x0600500B RID: 20491 RVA: 0x0040A9D4 File Offset: 0x004099D4
	internal double ᜀ(sprἂ A_0)
	{
		switch (0)
		{
		default:
		{
			double num;
			float num2;
			for (;;)
			{
				num = 0.0;
				num2 = 0f;
				IEnumerator enumerator = this.ᜎ();
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (num2 != 0f)
						{
							num3 = 2;
							continue;
						}
						goto IL_0162;
					case 1:
						try
						{
							num3 = 1;
							for (;;)
							{
								switch (num3)
								{
								case 0:
									goto IL_00C6;
								case 2:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_00C6;
									default:
										goto IL_00F8;
									}
									break;
								case 3:
									num3 = 2;
									continue;
								}
								goto IL_008D;
								IL_00C6:
								if (!enumerator.MoveNext())
								{
									num3 = 3;
									continue;
								}
								sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
								num2 += 1f;
								num += spr\u2499.\u1713(sprᠡ.ᜇ(), A_0);
								num3 = 4;
								continue;
								IL_00BD:
								num3 = 0;
								continue;
								IL_008D:
								goto IL_00BD;
							}
							IL_00F8:
							if (false)
							{
							}
							goto IL_0045;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num3 = 1;
								for (;;)
								{
									switch (num3)
									{
									case 0:
										disposable.Dispose();
										num3 = 2;
										continue;
									case 1:
										if (disposable != null)
										{
											num3 = 0;
											continue;
										}
										goto IL_0152;
									case 2:
										goto IL_0148;
									}
									break;
								}
							}
							IL_0148:
							if (true)
							{
							}
							IL_0152:;
						}
						goto IL_0153;
						IL_0045:
						num3 = 0;
						continue;
					case 2:
						goto IL_0062;
					}
					break;
				}
			}
			IL_0062:
			IL_0153:
			return num / (double)num2;
			IL_0162:
			return double.PositiveInfinity;
		}
		}
	}

	// Token: 0x0600500C RID: 20492 RVA: 0x0040AB5C File Offset: 0x00409B5C
	public IEnumerator ᜎ()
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
		((IEnumerator)this).Reset();
		this.ᜂ.Reset();
		return this;
	}

	// Token: 0x0600500D RID: 20493 RVA: 0x0040ABAC File Offset: 0x00409BAC
	internal spr\u25AA ᜏ()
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
		((spr\u25AA)this).ᜀ();
		return this;
	}

	// Token: 0x0600500E RID: 20494 RVA: 0x0040ABF0 File Offset: 0x00409BF0
	internal bool ᜇ()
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
		return this.ᜀ.Count == 0;
	}

	// Token: 0x0600500F RID: 20495 RVA: 0x0040AC3C File Offset: 0x00409C3C
	internal void ᜌ()
	{
		IEnumerator enumerator = this.ᜎ();
		try
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0053;
				case 2:
					num = 4;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0053;
					default:
						goto IL_0083;
					}
					break;
				}
				goto IL_002D;
				IL_0053:
				if (!enumerator.MoveNext())
				{
					num = 2;
					continue;
				}
				sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
				sprᠡ.ᜆ();
				num = 3;
				continue;
				IL_004B:
				num = 0;
				continue;
				IL_002D:
				goto IL_004B;
			}
			IL_0083:
			if (false)
			{
			}
		}
		finally
		{
			for (;;)
			{
				if (true)
				{
				}
				IDisposable disposable = enumerator as IDisposable;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						disposable.Dispose();
						num = 1;
						continue;
					case 1:
						goto IL_00D1;
					case 2:
						if (disposable != null)
						{
							num = 0;
							continue;
						}
						goto IL_00D3;
					}
					break;
				}
			}
			IL_00D1:
			IL_00D3:;
		}
	}

	// Token: 0x06005010 RID: 20496 RVA: 0x0040AD38 File Offset: 0x00409D38
	internal void ᜄ(sprᠡ A_0)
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
		this.ᜀ.Add(A_0);
		this.ᜅ = false;
	}

	// Token: 0x06005011 RID: 20497 RVA: 0x0040AD88 File Offset: 0x00409D88
	internal void ᜁ(spr\u1DBB A_0)
	{
		for (;;)
		{
			int num = A_0.ᜐ() - 1;
			int num2 = 1;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_0033;
				case 1:
					goto IL_0033;
				case 2:
					goto IL_0047;
				case 3:
					if (num < 0)
					{
						num2 = 2;
						continue;
					}
					this.ᜂ((sprᠡ)A_0.ᜀ[num]);
					num--;
					num2 = 0;
					continue;
				}
				break;
				IL_0033:
				num2 = 3;
			}
		}
		for (;;)
		{
			IL_0047:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_008E;
			}
		}
		IL_008E:
		if (false)
		{
		}
	}

	// Token: 0x06005012 RID: 20498 RVA: 0x0040AE2C File Offset: 0x00409E2C
	internal void ᜂ(sprᠡ A_0)
	{
		for (;;)
		{
			for (;;)
			{
				int num = this.ᜀ.IndexOf(A_0);
				int num2 = 1;
				for (;;)
				{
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
							this.ᜀ.RemoveAt(num);
							num2 = 2;
							continue;
						}
						break;
					case 1:
						if (true)
						{
						}
						if (num != -1)
						{
							num2 = 0;
							continue;
						}
						return;
					case 2:
						return;
					}
					break;
				}
			}
		}
	}

	// Token: 0x06005013 RID: 20499 RVA: 0x0040AEB4 File Offset: 0x00409EB4
	internal void ᜀ(int A_0)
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
		this.ᜀ.RemoveAt(A_0);
	}

	// Token: 0x06005014 RID: 20500 RVA: 0x0040AEFC File Offset: 0x00409EFC
	internal RectangleF ᜄ()
	{
		RectangleF rectangleF;
		for (;;)
		{
			IL_0030:
			rectangleF = default(RectangleF);
			int num = 0;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0044;
				case 1:
					if (num >= this.ᜐ())
					{
						num2 = 5;
						continue;
					}
					num2 = 6;
					continue;
				case 2:
					goto IL_009E;
				case 3:
					goto IL_0044;
				case 4:
					goto IL_009E;
				case 5:
					goto IL_00BD;
				case 6:
					if (!(this.ᜁ(num).ᜇ() is sprṛ))
					{
						num2 = 9;
						continue;
					}
					goto IL_0044;
				case 7:
					if (rectangleF.IsEmpty)
					{
						num2 = 8;
						continue;
					}
					rectangleF = RectangleF.Union(rectangleF, this.ᜁ(num).ᜇ().ᜆ());
					num2 = 3;
					continue;
				case 8:
					rectangleF = this.ᜁ(num).ᜇ().ᜆ();
					if (true)
					{
					}
					num2 = 0;
					continue;
				case 9:
					num2 = 7;
					continue;
				}
				goto IL_0030;
				IL_0044:
				num++;
				num2 = 2;
				continue;
				IL_009E:
				num2 = 1;
			}
			IL_00BD:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_012B;
			}
		}
		IL_012B:
		if (false)
		{
		}
		return rectangleF;
	}

	// Token: 0x06005015 RID: 20501 RVA: 0x0040B03C File Offset: 0x0040A03C
	internal void ᜃ(sprᠡ A_0)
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
		this.ᜀ.Insert(0, A_0);
		this.ᜅ = false;
	}

	// Token: 0x06005016 RID: 20502 RVA: 0x0040B08C File Offset: 0x0040A08C
	internal bool ᜀ(sprᠡ A_0)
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
		return this.ᜀ.Contains(A_0);
	}

	// Token: 0x06005017 RID: 20503 RVA: 0x0040B0D4 File Offset: 0x0040A0D4
	internal bool ᜃ()
	{
		bool flag;
		for (;;)
		{
			flag = true;
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0095;
				case 1:
					goto IL_0095;
				case 2:
					return flag;
				case 3:
					return flag;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0088;
					default:
						if (false)
						{
						}
						flag = false;
						num2 = 2;
						continue;
					}
					break;
				case 5:
					if (!this.ᜁ(num).ᜅ())
					{
						goto IL_0088;
					}
					num++;
					num2 = 1;
					continue;
				case 6:
					if (num >= this.ᜐ())
					{
						num2 = 3;
						continue;
					}
					num2 = 5;
					continue;
				}
				break;
				IL_0088:
				num2 = 4;
				continue;
				IL_0095:
				if (true)
				{
				}
				num2 = 6;
			}
		}
		return flag;
	}

	// Token: 0x06005018 RID: 20504 RVA: 0x0040B1A0 File Offset: 0x0040A1A0
	internal void ᜂ(spr\u1DBB A_0)
	{
		for (;;)
		{
			bool flag = false;
			int num = this.ᜀ.Count - 1;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 6;
					continue;
				case 1:
					return;
				case 2:
					this.ᜂ = null;
					this.ᜁ = null;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0065;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 3:
					goto IL_0065;
				case 4:
					this.ᜀ.RemoveAt(num);
					flag = true;
					num2 = 3;
					continue;
				case 5:
					goto IL_0109;
				case 6:
					if (flag)
					{
						num2 = 2;
						continue;
					}
					return;
				case 7:
					if (!A_0.ᜀ.Contains(this.ᜁ(num)))
					{
						num2 = 4;
						continue;
					}
					goto IL_0065;
				case 8:
					if (num < 0)
					{
						num2 = 0;
						continue;
					}
					num2 = 7;
					continue;
				case 9:
					goto IL_0109;
				}
				break;
				IL_0065:
				num--;
				if (true)
				{
				}
				num2 = 9;
				continue;
				IL_0109:
				num2 = 8;
			}
		}
	}

	// Token: 0x06005019 RID: 20505 RVA: 0x0040B2D8 File Offset: 0x0040A2D8
	internal bool ᜀ(spr\u1DBB A_0)
	{
		bool flag;
		for (;;)
		{
			flag = false;
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= A_0.ᜀ.Count)
					{
						num2 = 3;
						continue;
					}
					num2 = 6;
					continue;
				case 1:
					goto IL_00AB;
				case 2:
					this.ᜄ(A_0.ᜁ(num));
					flag = true;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008A;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				case 3:
					goto IL_00CF;
				case 4:
					goto IL_0032;
				case 5:
					goto IL_00AB;
				case 6:
					goto IL_008A;
				}
				break;
				IL_0032:
				num++;
				num2 = 5;
				continue;
				IL_00AB:
				num2 = 0;
				continue;
				IL_008A:
				if (this.ᜀ.Contains(A_0.ᜁ(num)))
				{
					goto IL_0032;
				}
				num2 = 2;
			}
		}
		IL_00CF:
		if (true)
		{
		}
		return flag;
	}

	// Token: 0x0600501A RID: 20506 RVA: 0x0040B3C0 File Offset: 0x0040A3C0
	internal bool ᜁ(sprᠡ A_0)
	{
		if (this.ᜀ.Contains(A_0))
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_000E;
			}
			if (false)
			{
			}
			return false;
		}
		IL_000E:
		if (true)
		{
		}
		this.ᜄ(A_0);
		return true;
	}

	// Token: 0x0600501B RID: 20507 RVA: 0x0040B418 File Offset: 0x0040A418
	void IEnumerator.ᜊ()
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
		this.ᜋ();
		this.ᜂ = this.ᜀ.GetEnumerator();
		this.ᜂ.Reset();
	}

	// Token: 0x0600501C RID: 20508 RVA: 0x0040B478 File Offset: 0x0040A478
	void spr\u25AA.ᜍ()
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
		this.ᜃ = PageElementSortDimensionEnum.Default;
		this.ᜋ();
		this.ᜁ = new sprể(this.ᜎ());
	}

	// Token: 0x0600501D RID: 20509 RVA: 0x0040B4D4 File Offset: 0x0040A4D4
	bool IEnumerator.ᜀ()
	{
		bool flag;
		for (;;)
		{
			if (true)
			{
			}
			flag = false;
			int num = 6;
			for (;;)
			{
				bool flag2;
				switch (num)
				{
				case 0:
					if (!(((sprᠡ)this.ᜂ.Current).ᜇ() is sprṛ))
					{
						num = 10;
						continue;
					}
					goto IL_00B2;
				case 1:
					if (flag2)
					{
						num = 8;
						continue;
					}
					goto IL_0057;
				case 2:
					if (flag2)
					{
						num = 9;
						continue;
					}
					goto IL_00B2;
				case 3:
					return flag;
				case 4:
					goto IL_0057;
				case 5:
					IL_00BD:
					if (!flag2)
					{
						num = 3;
						continue;
					}
					goto IL_008B;
				case 6:
					goto IL_008B;
				case 7:
					return flag;
				case 8:
					((sprᠡ)this.ᜂ.Current).ᜁ();
					num = 4;
					continue;
				case 9:
					num = 0;
					continue;
				case 10:
					flag = true;
					num = 7;
					continue;
				}
				break;
				IL_0057:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BD;
				default:
					if (false)
					{
					}
					num = 2;
					continue;
				}
				IL_008B:
				flag2 = this.ᜂ.MoveNext();
				num = 1;
				continue;
				IL_00B2:
				num = 5;
			}
		}
		return flag;
	}

	// Token: 0x0600501E RID: 20510 RVA: 0x0040B618 File Offset: 0x0040A618
	bool spr\u25AA.ᜂ()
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
		return this.ᜁ.ᜃ();
	}

	// Token: 0x0600501F RID: 20511 RVA: 0x0040B660 File Offset: 0x0040A660
	bool spr\u25AA.ᜉ()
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
		return this.ᜁ.ᜀ();
	}

	// Token: 0x06005020 RID: 20512 RVA: 0x0040B6A8 File Offset: 0x0040A6A8
	internal void ᜀ(PageElementSortDimensionEnum A_0, bool A_1)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 1;
				continue;
			case 1:
				if (this.ᜃ == A_0)
				{
					if (true)
					{
					}
					num = 6;
					continue;
				}
				goto IL_0048;
			case 2:
				return;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008C;
				default:
					if (false)
					{
					}
					goto IL_0048;
				}
				break;
			case 5:
				if (this.ᜄ != A_1)
				{
					goto IL_008C;
				}
				return;
			case 6:
				num = 5;
				continue;
			}
			if (this.ᜅ)
			{
				num = 0;
				continue;
			}
			IL_0048:
			this.ᜃ = A_0;
			this.ᜄ = A_1;
			this.ᜂ = null;
			this.ᜁ = null;
			this.ᜅ = false;
			this.ᜋ();
			num = 2;
			continue;
			IL_008C:
			num = 4;
		}
	}

	// Token: 0x06005021 RID: 20513 RVA: 0x0040B798 File Offset: 0x0040A798
	internal void ᜀ(PageElementSortDimensionEnum A_0)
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
		this.ᜀ(A_0, false);
	}

	// Token: 0x06005022 RID: 20514 RVA: 0x0040B7DC File Offset: 0x0040A7DC
	internal void ᜋ()
	{
		int num = 1;
		for (;;)
		{
			IComparer comparer;
			switch (num)
			{
			case 0:
				goto IL_003D;
			case 2:
				comparer = sprὧ.ᜀ(this.ᜃ);
				num = 0;
				continue;
			case 3:
				goto IL_006E;
			case 4:
				goto IL_003D;
			case 5:
				if (!this.ᜄ)
				{
					goto IL_0058;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006E;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num = 2;
					continue;
				}
				break;
			}
			if (!this.ᜅ)
			{
				num = 3;
				continue;
			}
			break;
			IL_0058:
			comparer = sprὧ.ᜁ(this.ᜃ);
			num = 4;
			continue;
			try
			{
				IL_003D:
				this.ᜀ.Sort(comparer);
				this.ᜅ = true;
				break;
			}
			catch (Exception)
			{
				break;
			}
			goto IL_0058;
			IL_006E:
			num = 5;
		}
	}

	// Token: 0x06005023 RID: 20515 RVA: 0x0040B8D0 File Offset: 0x0040A8D0
	object IEnumerator.ᜆ()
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
		return this.ᜂ.Current;
	}

	// Token: 0x06005024 RID: 20516 RVA: 0x0040B918 File Offset: 0x0040A918
	sprᠡ spr\u25AA.ᜈ()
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
		return this.ᜁ.ᜁ();
	}

	// Token: 0x06005025 RID: 20517 RVA: 0x0040B960 File Offset: 0x0040A960
	internal int ᜐ()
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
		return this.ᜀ.Count;
	}

	// Token: 0x06005026 RID: 20518 RVA: 0x0040B9A8 File Offset: 0x0040A9A8
	internal sprᠡ ᜁ(int A_0)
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
		return (sprᠡ)this.ᜀ[A_0];
	}

	// Token: 0x040039DB RID: 14811
	private readonly ArrayList ᜀ = new ArrayList();

	// Token: 0x040039DC RID: 14812
	private sprể ᜁ;

	// Token: 0x040039DD RID: 14813
	private IEnumerator ᜂ;

	// Token: 0x040039DE RID: 14814
	private PageElementSortDimensionEnum ᜃ;

	// Token: 0x040039DF RID: 14815
	private bool ᜄ;

	// Token: 0x040039E0 RID: 14816
	private bool ᜅ;
}
