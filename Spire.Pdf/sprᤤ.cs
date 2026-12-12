using System;
using System.Collections;
using System.Drawing;
using System.Reflection;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement;

// Token: 0x02000494 RID: 1172
[DefaultMember("Item")]
internal class spr\u1924 : sprἂ, spr\u25AA, IEnumerator, IEnumerable
{
	// Token: 0x06001F61 RID: 8033 RVA: 0x0018A5A4 File Offset: 0x001895A4
	internal spr\u1924()
	{
	}

	// Token: 0x06001F62 RID: 8034 RVA: 0x0018A5CC File Offset: 0x001895CC
	internal spr\u1924(ArrayList A_0)
	{
		foreach (object obj in A_0)
		{
			sprἂ sprἂ = (sprἂ)obj;
			this.ᜀ(sprἂ);
		}
	}

	// Token: 0x06001F63 RID: 8035 RVA: 0x0018A644 File Offset: 0x00189644
	internal virtual bool ᜀ(sprἂ A_0)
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
		this.ᜇ.ᜇ(A_0);
		A_0.ᜅ(this);
		this.\u1715();
		return true;
	}

	// Token: 0x06001F64 RID: 8036 RVA: 0x0018A69C File Offset: 0x0018969C
	internal void ᜀ(spr\u1924 A_0)
	{
		IEnumerator enumerator = A_0.GetEnumerator();
		try
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					goto IL_009B;
				case 2:
				{
					if (!enumerator.MoveNext())
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
					this.ᜀ(sprᠡ.ᜇ());
					num = 3;
					continue;
				}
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
						break;
					}
					break;
				}
				IL_006E:
				num = 2;
				continue;
				goto IL_006E;
			}
			IL_009B:;
		}
		finally
		{
			for (;;)
			{
				IDisposable disposable = enumerator as IDisposable;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						disposable.Dispose();
						num = 2;
						continue;
					case 1:
						if (disposable != null)
						{
							num = 0;
							continue;
						}
						goto IL_00DD;
					case 2:
						goto IL_00DB;
					}
					break;
				}
			}
			IL_00DB:
			IL_00DD:;
		}
	}

	// Token: 0x06001F65 RID: 8037 RVA: 0x0018A7A4 File Offset: 0x001897A4
	internal ArrayList \u171C()
	{
		ArrayList arrayList;
		for (;;)
		{
			arrayList = new ArrayList();
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					IL_00F6:
					goto IL_0048;
				case 1:
				{
					if (num >= this.ᜇ.ᜋ())
					{
						num2 = 3;
						continue;
					}
					int num3 = 0;
					num2 = 4;
					continue;
				}
				case 2:
					goto IL_007A;
				case 3:
					goto IL_00C4;
				case 4:
					goto IL_0048;
				case 5:
					num++;
					num2 = 7;
					continue;
				case 6:
				{
					int num3;
					if (num3 >= this.ᜇ.ᜀ(num).Count)
					{
						num2 = 5;
						continue;
					}
					arrayList.Add(this.ᜇ.ᜀ(num)[num3]);
					num3++;
					num2 = 0;
					continue;
				}
				case 7:
					goto IL_007A;
				}
				break;
				IL_0048:
				num2 = 6;
				continue;
				IL_007A:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00F6;
				default:
					if (false)
					{
					}
					num2 = 1;
					break;
				}
			}
		}
		IL_00C4:
		if (true)
		{
		}
		return arrayList;
	}

	// Token: 0x06001F66 RID: 8038 RVA: 0x0018A8B0 File Offset: 0x001898B0
	internal override void \u1715()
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
		this.ᜁ = Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Undefined;
		this.ᜀ = true;
		base.\u1715();
	}

	// Token: 0x06001F67 RID: 8039 RVA: 0x0018A900 File Offset: 0x00189900
	internal override void ᜀ(spr\u250B A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			PointF pointF = new PointF(this.ᜂ().X + 2f, this.ᜂ().Y);
			spr\u1B70 spr_u1B = spr\u1B70.ᜀ(this.ᜂ(), pointF);
			spr_u1B.ᜀ(new spr\u23F1(spr\u2262.ᜡ));
			A_0.ᜁ(spr_u1B);
			IEnumerator enumerator = this.GetEnumerator();
			try
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0100;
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
					{
						if (!enumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						sprᠡ.ᜇ().ᜀ(A_0);
						num = 1;
						continue;
					}
					case 4:
						num = 0;
						continue;
					}
					IL_00D7:
					num = 2;
					continue;
					goto IL_00D7;
				}
				IL_0100:;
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
							goto IL_014A;
						case 1:
							disposable.Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_0148;
						}
						break;
					}
				}
				IL_0148:
				IL_014A:;
			}
			return;
		}
		}
	}

	// Token: 0x06001F68 RID: 8040 RVA: 0x0018AA74 File Offset: 0x00189A74
	internal spr\u1DBB ᜀ(PageElementSortDimensionEnum A_0, bool A_1)
	{
		int num = 5;
		for (;;)
		{
			int num2;
			int num3;
			switch (num)
			{
			case 0:
				goto IL_0161;
			case 1:
				goto IL_0058;
			case 2:
				goto IL_0122;
			case 3:
				if (num2 < this.ᜇ.ᜀ(num3).Count)
				{
					this.ᜆ.ᜄ(new sprᠡ(num3, num2, this.ᜇ));
					num2++;
					num = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_010E;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num = 4;
					continue;
				}
				break;
			case 4:
				num3++;
				num = 7;
				continue;
			case 6:
				goto IL_0161;
			case 7:
				goto IL_0103;
			case 8:
				goto IL_010E;
			case 9:
				this.ᜆ = new spr\u1DBB(A_0, A_1);
				num = 0;
				continue;
			case 10:
				goto IL_0103;
			case 11:
				goto IL_0058;
			}
			if (this.ᜆ == null)
			{
				num = 9;
				continue;
			}
			this.ᜆ.ᜅ();
			this.ᜆ.ᜀ(A_0, A_1);
			num = 6;
			continue;
			IL_0058:
			num = 3;
			continue;
			IL_0103:
			num = 8;
			continue;
			IL_010E:
			if (num3 >= this.\u1712())
			{
				num = 2;
				continue;
			}
			num2 = 0;
			num = 11;
			continue;
			IL_0161:
			num3 = 0;
			num = 10;
		}
		IL_0122:
		this.ᜆ.ᜀ(A_0, A_1);
		return this.ᜆ;
	}

	// Token: 0x06001F69 RID: 8041 RVA: 0x0018AC04 File Offset: 0x00189C04
	internal virtual void ᜀ(ArrayList A_0)
	{
		this.ᜇ.ᜁ(A_0);
		IEnumerator enumerator = A_0.GetEnumerator();
		try
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_007A;
				case 1:
					num = 0;
					continue;
				case 2:
				{
					if (!enumerator.MoveNext())
					{
						num = 1;
						continue;
					}
					sprἂ sprἂ = (sprἂ)enumerator.Current;
					sprἂ.ᜅ(this);
					num = 3;
					continue;
				}
				}
				IL_0058:
				num = 2;
				continue;
				goto IL_0058;
			}
			IL_007A:;
		}
		finally
		{
			for (;;)
			{
				if (true)
				{
				}
				IDisposable disposable = enumerator as IDisposable;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00DE;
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
							if (disposable == null)
							{
								goto IL_00E0;
							}
							break;
						}
						num = 2;
						continue;
					case 2:
						disposable.Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
			IL_00DE:
			IL_00E0:;
		}
		this.\u1715();
	}

	// Token: 0x06001F6A RID: 8042 RVA: 0x0018AD14 File Offset: 0x00189D14
	internal bool ᜣ()
	{
		switch (0)
		{
		default:
		{
			bool flag = false;
			IEnumerator enumerator = this.GetEnumerator();
			try
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						flag = true;
						num = 5;
						continue;
					case 1:
					{
						sprᠡ sprᠡ;
						if (sprᠡ.ᜇ() is spr\u1758)
						{
							num = 0;
							continue;
						}
						break;
					}
					case 3:
						goto IL_00B5;
					case 4:
						goto IL_00A9;
					case 5:
						goto IL_00A9;
					case 6:
					{
						if (!enumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						num = 1;
						continue;
					}
					}
					IL_0080:
					num = 6;
					continue;
					goto IL_0080;
					IL_00A9:
					num = 3;
				}
				IL_00B5:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							disposable.Dispose();
							num = 2;
							continue;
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
								if (disposable == null)
								{
									goto IL_0117;
								}
								break;
							}
							num = 0;
							continue;
						case 2:
							goto IL_0115;
						}
						break;
					}
				}
				IL_0115:
				IL_0117:;
			}
			if (true)
			{
			}
			return flag;
		}
		}
	}

	// Token: 0x06001F6B RID: 8043 RVA: 0x0018AE54 File Offset: 0x00189E54
	internal void ᜃ(sprἂ A_0)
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
		this.ᜇ.ᜅ(A_0);
		this.\u1715();
	}

	// Token: 0x06001F6C RID: 8044 RVA: 0x0018AEA4 File Offset: 0x00189EA4
	void spr\u25AA.\u171E()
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
		this.ᜇ.ᜅ();
	}

	// Token: 0x06001F6D RID: 8045 RVA: 0x0018AEEC File Offset: 0x00189EEC
	public virtual void ᜥ()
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
		this.ᜇ.ᜅ();
	}

	// Token: 0x06001F6E RID: 8046 RVA: 0x0018AF34 File Offset: 0x00189F34
	bool spr\u25AA.\u1716()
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
		return this.ᜇ.ᜁ();
	}

	// Token: 0x06001F6F RID: 8047 RVA: 0x0018AF7C File Offset: 0x00189F7C
	bool spr\u25AA.ᜡ()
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
		return this.ᜇ.ᜄ();
	}

	// Token: 0x06001F70 RID: 8048 RVA: 0x0018AFC4 File Offset: 0x00189FC4
	public virtual bool \u1718()
	{
		bool flag;
		for (;;)
		{
			flag = this.ᜇ.ᜄ();
			int num = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_005D;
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
						num = 5;
						continue;
					}
					break;
				case 2:
					return flag;
				case 3:
					if (!flag)
					{
						num = 1;
						continue;
					}
					return flag;
				case 4:
					goto IL_005D;
				case 5:
					if (!this.ᜇ.ᜁ())
					{
						num = 2;
						continue;
					}
					flag = this.ᜇ.ᜄ();
					num = 4;
					continue;
				}
				break;
				IL_005D:
				num = 3;
			}
		}
		return flag;
	}

	// Token: 0x06001F71 RID: 8049 RVA: 0x0018B084 File Offset: 0x0018A084
	internal spr\u25AA \u1719()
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
		((spr\u25AA)this).ᜀ();
		return this;
	}

	// Token: 0x06001F72 RID: 8050 RVA: 0x0018B0C8 File Offset: 0x0018A0C8
	public virtual IEnumerator ᜤ()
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
		return this;
	}

	// Token: 0x06001F73 RID: 8051 RVA: 0x0018B10C File Offset: 0x0018A10C
	internal bool \u1717()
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
		return this.ᜇ.ᜃ();
	}

	// Token: 0x06001F74 RID: 8052 RVA: 0x0018B154 File Offset: 0x0018A154
	internal spr\u1DBB ᜂ(RectangleF A_0)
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
		return this.ᜁ(A_0, true);
	}

	// Token: 0x06001F75 RID: 8053 RVA: 0x0018B198 File Offset: 0x0018A198
	internal spr᮱ ᜁ(RectangleF A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u1DBB spr_u1DBB = this.ᜀ(A_0, 2f, false);
			spr᮱ spr᮱ = new spr᮱();
			IEnumerator enumerator = spr_u1DBB.ᜎ();
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						spr᮱.ᜀ(sprᠡ.ᜇ());
						sprᠡ.ᜆ();
						num = 1;
						continue;
					}
					case 2:
						num = 3;
						continue;
					case 3:
						goto IL_00A2;
					}
					IL_007D:
					num = 0;
					continue;
					goto IL_007D;
				}
				IL_00A2:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_010D;
						case 1:
							disposable.Dispose();
							if (true)
							{
							}
							num = 0;
							continue;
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
								if (disposable == null)
								{
									goto IL_010F;
								}
								break;
							}
							num = 1;
							continue;
						}
						break;
					}
				}
				IL_010D:
				IL_010F:;
			}
			this.ᜢ();
			return spr᮱;
		}
		}
	}

	// Token: 0x06001F76 RID: 8054 RVA: 0x0018B2D8 File Offset: 0x0018A2D8
	internal spr\u1DBB ᜁ(RectangleF A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num = 0;
			spr\u1DBB spr_u1DBB;
			for (;;)
			{
				IEnumerator enumerator;
				switch (num)
				{
				case 1:
					goto IL_0049;
				case 2:
					try
					{
						num = 2;
						for (;;)
						{
							sprᠡ sprᠡ;
							switch (num)
							{
							case 0:
								goto IL_00C9;
							case 1:
								if (A_1)
								{
									num = 4;
									continue;
								}
								goto IL_00C9;
							case 3:
								if (spr\u2499.ᜅ(sprᠡ.ᜇ().ᜆ(), A_0))
								{
									num = 0;
									continue;
								}
								break;
							case 4:
								num = 3;
								continue;
							case 5:
							{
								if (!enumerator.MoveNext())
								{
									num = 6;
									continue;
								}
								sprᠡ = (sprᠡ)enumerator.Current;
								RectangleF rectangleF = RectangleF.Intersect(sprᠡ.ᜇ().ᜆ(), A_0);
								num = 9;
								continue;
							}
							case 6:
								num = 10;
								continue;
							case 8:
								num = 1;
								continue;
							case 9:
							{
								RectangleF rectangleF;
								if (!rectangleF.IsEmpty)
								{
									num = 8;
									continue;
								}
								break;
							}
							case 10:
								goto IL_0153;
							}
							goto IL_008C;
							IL_00C9:
							spr_u1DBB.ᜄ(sprᠡ);
							num = 7;
							continue;
							IL_00DB:
							num = 5;
							continue;
							IL_008C:
							goto IL_00DB;
						}
						IL_0153:
						goto IL_01F1;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable = enumerator as IDisposable;
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_01B9;
								case 1:
									disposable.Dispose();
									num = 0;
									continue;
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
										if (disposable == null)
										{
											goto IL_01BB;
										}
										break;
									}
									num = 1;
									continue;
								}
								break;
							}
						}
						IL_01B9:
						IL_01BB:;
					}
					goto IL_01BC;
				}
				if (A_0.IsEmpty)
				{
					num = 1;
					continue;
				}
				IL_01BC:
				spr_u1DBB = new spr\u1DBB();
				this.ᜇ.ᜊ();
				enumerator = this.GetEnumerator();
				num = 2;
			}
			IL_0049:
			return null;
			IL_01F1:
			this.ᜇ.ᜂ();
			return spr_u1DBB;
		}
		}
	}

	// Token: 0x06001F77 RID: 8055 RVA: 0x0018B500 File Offset: 0x0018A500
	internal spr\u1DBB ᜀ(RectangleF A_0, float A_1)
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
		return this.ᜀ(A_0, A_1, true);
	}

	// Token: 0x06001F78 RID: 8056 RVA: 0x0018B544 File Offset: 0x0018A544
	internal spr\u1DBB ᜁ(RectangleF A_0, float A_1)
	{
		switch (0)
		{
		default:
		{
			spr\u1DBB spr_u1DBB = new spr\u1DBB();
			spr\u1DBB spr_u1DBB2 = this.ᜀ(A_0, A_1);
			IEnumerator enumerator = spr_u1DBB2.ᜎ();
			try
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						sprᠡ sprᠡ;
						if (sprᠡ.ᜇ() is spr\u1924)
						{
							num = 5;
							continue;
						}
						spr_u1DBB.ᜄ(sprᠡ);
						num = 7;
						continue;
					}
					case 2:
						num = 4;
						continue;
					case 4:
						goto IL_00F5;
					case 5:
					{
						sprᠡ sprᠡ;
						spr_u1DBB.ᜀ(((spr\u1924)sprᠡ.ᜇ()).ᜁ(A_0, A_1));
						num = 3;
						continue;
					}
					case 6:
					{
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						num = 0;
						continue;
					}
					}
					IL_0091:
					num = 6;
					continue;
					goto IL_0091;
				}
				IL_00F5:;
			}
			finally
			{
				for (;;)
				{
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
							goto IL_0158;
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
								if (disposable == null)
								{
									goto IL_015A;
								}
								break;
							}
							num = 0;
							continue;
						}
						break;
					}
				}
				IL_0158:
				IL_015A:;
			}
			if (true)
			{
			}
			return spr_u1DBB;
		}
		}
	}

	// Token: 0x06001F79 RID: 8057 RVA: 0x0018B6C8 File Offset: 0x0018A6C8
	internal spr\u1DBB ᜀ(RectangleF A_0, float A_1, bool A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			spr\u1DBB spr_u1DBB;
			for (;;)
			{
				IEnumerator enumerator;
				switch (num)
				{
				case 0:
					try
					{
						num = 0;
						for (;;)
						{
							sprᠡ sprᠡ;
							switch (num)
							{
							case 1:
								if (A_2)
								{
									num = 5;
									continue;
								}
								goto IL_010B;
							case 2:
								goto IL_010B;
							case 3:
								num = 1;
								continue;
							case 4:
								goto IL_00D1;
							case 5:
								num = 11;
								continue;
							case 6:
								num = 7;
								continue;
							case 7:
							{
								RectangleF rectangleF;
								if (spr\u1924.ᜀ(A_1, rectangleF))
								{
									num = 4;
									continue;
								}
								break;
							}
							case 9:
								if (!A_2)
								{
									num = 6;
									continue;
								}
								break;
							case 10:
							{
								RectangleF rectangleF;
								if (!rectangleF.IsEmpty)
								{
									num = 3;
									continue;
								}
								break;
							}
							case 11:
							{
								RectangleF rectangleF;
								if (!spr\u1924.ᜀ(sprᠡ, A_1, rectangleF, A_0))
								{
									num = 2;
									continue;
								}
								goto IL_00D1;
							}
							case 12:
								num = 14;
								continue;
							case 13:
							{
								if (!enumerator.MoveNext())
								{
									num = 12;
									continue;
								}
								sprᠡ = (sprᠡ)enumerator.Current;
								RectangleF rectangleF = RectangleF.Intersect(sprᠡ.ᜇ().ᜆ(), A_0);
								num = 10;
								continue;
							}
							case 14:
								goto IL_01A2;
							}
							goto IL_0094;
							IL_00D1:
							spr_u1DBB.ᜄ(sprᠡ);
							num = 8;
							continue;
							IL_00E6:
							num = 13;
							continue;
							IL_0094:
							goto IL_00E6;
							IL_010B:
							num = 9;
						}
						IL_01A2:
						goto IL_0248;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable = enumerator as IDisposable;
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									disposable.Dispose();
									num = 1;
									continue;
								case 1:
									goto IL_0208;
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
										if (disposable == null)
										{
											goto IL_020A;
										}
										break;
									}
									num = 0;
									continue;
								}
								break;
							}
						}
						IL_0208:
						IL_020A:;
					}
					goto IL_020B;
				case 1:
					goto IL_0041;
				}
				if (A_0.IsEmpty)
				{
					num = 1;
					continue;
				}
				IL_020B:
				spr_u1DBB = new spr\u1DBB();
				this.ᜇ.ᜊ();
				enumerator = this.GetEnumerator();
				num = 0;
			}
			IL_0041:
			if (true)
			{
			}
			return null;
			IL_0248:
			this.ᜇ.ᜂ();
			return spr_u1DBB;
		}
		}
	}

	// Token: 0x06001F7A RID: 8058 RVA: 0x0018B948 File Offset: 0x0018A948
	private static bool ᜀ(sprᠡ A_0, float A_1, RectangleF A_2, RectangleF A_3)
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
					goto IL_00CB;
				default:
					if (false)
					{
					}
					num = 7;
					continue;
				}
				break;
			case 1:
				if (spr\u2499.ᜆ(A_3, A_0.ᜇ().ᜆ()) == 1f)
				{
					num = 4;
					continue;
				}
				goto IL_004D;
			case 2:
				goto IL_0057;
			case 4:
				goto IL_007F;
			case 5:
				if (spr\u2499.ᜇ(A_0.ᜇ().ᜆ(), A_3) <= A_1)
				{
					num = 2;
					continue;
				}
				return true;
			case 6:
				goto IL_00CB;
			case 7:
				if (spr\u2499.ᜆ(A_0.ᜇ().ᜆ(), A_3) == 1f)
				{
					num = 6;
					continue;
				}
				goto IL_0057;
			}
			if (spr\u2499.ᜀ(A_2) / spr\u2499.ᜀ(A_3) <= A_1)
			{
				num = 0;
				continue;
			}
			return true;
			IL_0057:
			num = 1;
			continue;
			IL_00CB:
			num = 5;
		}
		IL_004D:
		if (true)
		{
		}
		return false;
		IL_007F:
		return spr\u2499.ᜇ(A_3, A_0.ᜇ().ᜆ()) > A_1;
	}

	// Token: 0x06001F7B RID: 8059 RVA: 0x0018BA74 File Offset: 0x0018AA74
	private static bool ᜀ(float A_0, RectangleF A_1)
	{
		if (A_1.Width > A_0)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return false;
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return A_1.Height > A_0;
		}
		return false;
	}

	// Token: 0x06001F7C RID: 8060 RVA: 0x0018BAC8 File Offset: 0x0018AAC8
	internal spr\u1DBB ᜂ(sprᠡ A_0, float A_1, float A_2)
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
		bool flag = false;
		bool flag2 = true;
		return this.ᜀ(A_0.ᜀ(), A_0.ᜈ(), A_1, A_2, flag, flag2);
	}

	// Token: 0x06001F7D RID: 8061 RVA: 0x0018BB20 File Offset: 0x0018AB20
	internal spr\u1DBB ᜁ(sprᠡ A_0, float A_1, float A_2)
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
		bool flag = false;
		bool flag2 = true;
		return this.ᜀ(A_0.ᜀ(), A_0.ᜈ(), A_1, A_2, flag, flag2, true);
	}

	// Token: 0x06001F7E RID: 8062 RVA: 0x0018BB78 File Offset: 0x0018AB78
	internal spr\u1DBB ᜇ(sprᠡ A_0, float A_1, float A_2)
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
		bool flag = true;
		bool flag2 = true;
		return this.ᜀ(A_0.ᜀ(), A_0.ᜈ(), A_1, A_2, flag, flag2, true);
	}

	// Token: 0x06001F7F RID: 8063 RVA: 0x0018BBD0 File Offset: 0x0018ABD0
	internal spr\u1DBB ᜄ(sprᠡ A_0, float A_1, float A_2)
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
		bool flag = true;
		bool flag2 = true;
		return this.ᜀ(A_0.ᜀ(), A_0.ᜈ(), A_1, A_2, flag, flag2);
	}

	// Token: 0x06001F80 RID: 8064 RVA: 0x0018BC28 File Offset: 0x0018AC28
	internal spr\u1DBB ᜅ(sprᠡ A_0, float A_1, float A_2)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			bool flag = true;
			bool flag2 = false;
			spr\u1DBB spr_u1DBB = this.ᜀ(A_0.ᜀ(), A_0.ᜈ(), A_1, A_2, flag, flag2);
			ArrayList arrayList = this.ᜀ(A_0.ᜇ(), this.ᜀ(A_0.ᜀ()), A_2, A_1);
			IEnumerator enumerator = arrayList.GetEnumerator();
			try
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_010C;
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						int num2 = (int)enumerator.Current;
						num = 4;
						continue;
					}
					case 2:
						num = 0;
						continue;
					case 4:
					{
						int num2;
						if (num2 != A_0.ᜈ())
						{
							num = 6;
							continue;
						}
						break;
					}
					case 6:
					{
						int num2;
						spr_u1DBB.ᜃ(new sprᠡ(A_0.ᜀ(), num2, this.ᜇ));
						num = 5;
						continue;
					}
					}
					IL_00BC:
					num = 1;
					continue;
					goto IL_00BC;
				}
				IL_010C:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0170;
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
								if (disposable == null)
								{
									goto IL_0172;
								}
								break;
							}
							num = 2;
							continue;
						case 2:
							disposable.Dispose();
							num = 0;
							continue;
						}
						break;
					}
				}
				IL_0170:
				IL_0172:;
			}
			return spr_u1DBB;
		}
		}
	}

	// Token: 0x06001F81 RID: 8065 RVA: 0x0018BDBC File Offset: 0x0018ADBC
	internal spr\u1DBB ᜀ(sprᠡ A_0, float A_1, float A_2)
	{
		switch (0)
		{
		default:
		{
			bool flag = false;
			bool flag2 = false;
			spr\u1DBB spr_u1DBB = this.ᜀ(A_0.ᜀ(), A_0.ᜈ(), A_1, A_2, flag, flag2);
			ArrayList arrayList = this.ᜀ(A_0.ᜇ(), this.ᜀ(A_0.ᜀ()), A_2, A_1);
			IEnumerator enumerator = arrayList.GetEnumerator();
			try
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						int num2;
						if (num2 != A_0.ᜈ())
						{
							num = 2;
							continue;
						}
						break;
					}
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							if (true)
							{
							}
							num = 4;
							continue;
						}
						int num2 = (int)enumerator.Current;
						num = 0;
						continue;
					}
					case 2:
						for (;;)
						{
							int num2;
							spr_u1DBB.ᜃ(new sprᠡ(A_0.ᜀ(), num2, this.ᜇ));
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_0108;
							}
						}
						IL_0108:
						if (false)
						{
						}
						num = 5;
						continue;
					case 4:
						num = 6;
						continue;
					case 6:
						goto IL_0128;
					}
					IL_00B4:
					num = 1;
					continue;
					goto IL_00B4;
				}
				IL_0128:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0170;
						case 1:
							disposable.Dispose();
							num = 0;
							continue;
						case 2:
							if (disposable != null)
							{
								num = 1;
								continue;
							}
							goto IL_0172;
						}
						break;
					}
				}
				IL_0170:
				IL_0172:;
			}
			return spr_u1DBB;
		}
		}
	}

	// Token: 0x06001F82 RID: 8066 RVA: 0x0018BF50 File Offset: 0x0018AF50
	internal spr\u1DBB ᜃ(sprᠡ A_0, float A_1, float A_2)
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
		bool flag = true;
		bool flag2 = false;
		return this.ᜁ(A_0.ᜀ(), A_0.ᜈ(), A_1, A_2, flag, flag2);
	}

	// Token: 0x06001F83 RID: 8067 RVA: 0x0018BFA8 File Offset: 0x0018AFA8
	internal spr\u1DBB ᜆ(sprᠡ A_0, float A_1, float A_2)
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
		bool flag = false;
		bool flag2 = false;
		return this.ᜁ(A_0.ᜀ(), A_0.ᜈ(), A_1, A_2, flag, flag2);
	}

	// Token: 0x06001F84 RID: 8068 RVA: 0x0018C000 File Offset: 0x0018B000
	internal virtual bool ᜢ()
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = this.GetEnumerator();
			try
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009F;
						default:
							goto IL_0115;
						}
						break;
					case 2:
					{
						sprᠡ sprᠡ;
						sprᠡ.ᜆ();
						num = 0;
						continue;
					}
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							goto IL_009F;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						num = 5;
						continue;
					}
					case 5:
					{
						sprᠡ sprᠡ;
						if (sprᠡ.ᜇ() is spr\u1924)
						{
							num = 8;
							continue;
						}
						break;
					}
					case 6:
						num = 1;
						continue;
					case 7:
					{
						spr\u1924 spr_u;
						if (spr_u.\u171A() == 0)
						{
							num = 2;
							continue;
						}
						break;
					}
					case 8:
					{
						sprᠡ sprᠡ;
						spr\u1924 spr_u = (spr\u1924)sprᠡ.ᜇ();
						spr_u.ᜢ();
						num = 7;
						continue;
					}
					}
					IL_008E:
					num = 4;
					continue;
					goto IL_008E;
					IL_009F:
					num = 6;
				}
				IL_0115:
				if (false)
				{
				}
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							disposable.Dispose();
							num = 2;
							continue;
						case 1:
							if (disposable != null)
							{
								num = 0;
								continue;
							}
							goto IL_0161;
						case 2:
							goto IL_015F;
						}
						break;
					}
				}
				IL_015F:
				IL_0161:;
			}
			base.\u1715();
			return this.ᜇ.ᜍ();
		}
		}
	}

	// Token: 0x06001F85 RID: 8069 RVA: 0x0018C190 File Offset: 0x0018B190
	internal sprᠡ ᜁ(int A_0, int A_1)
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
		return new sprᠡ(A_0, A_1, this.ᜇ);
	}

	// Token: 0x06001F86 RID: 8070 RVA: 0x0018C1D8 File Offset: 0x0018B1D8
	internal void \u171B()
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
		this.ᜇ.ᜈ();
	}

	// Token: 0x06001F87 RID: 8071 RVA: 0x0018C220 File Offset: 0x0018B220
	internal bool ᜟ()
	{
		bool flag;
		for (;;)
		{
			if (true)
			{
			}
			flag = true;
			int i = 0;
			int num = 2;
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					return flag;
				case 1:
					while (i < this.ᜇ.ᜋ())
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
							num = 3;
							goto IL_0002;
						}
					}
					num = 0;
					continue;
				case 2:
					goto IL_009D;
				case 3:
					if (this.ᜀ(i).ᜌ() != 0)
					{
						num = 4;
						continue;
					}
					i++;
					num = 5;
					continue;
				case 4:
					flag = false;
					num = 6;
					continue;
				case 5:
					goto IL_009D;
				case 6:
					return flag;
				}
				break;
				IL_009D:
				num = 1;
			}
		}
		return flag;
	}

	// Token: 0x06001F88 RID: 8072 RVA: 0x0018C2F4 File Offset: 0x0018B2F4
	internal void ᜄ(sprἂ A_0)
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
		this.ᜇ.ᜆ(A_0);
	}

	// Token: 0x06001F89 RID: 8073 RVA: 0x0018C33C File Offset: 0x0018B33C
	private void \u1713()
	{
		for (;;)
		{
			this.ᜇ.ᜉ();
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					((spr\u1924)base.ᜦ()).ᜄ(this);
					goto IL_006E;
				case 1:
					return;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006E;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						if (base.ᜦ() != null)
						{
							num = 0;
							continue;
						}
						return;
					}
					break;
				}
				break;
				IL_006E:
				num = 1;
			}
		}
	}

	// Token: 0x06001F8A RID: 8074 RVA: 0x0018C3CC File Offset: 0x0018B3CC
	internal static Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle ᜂ(IEnumerable A_0)
	{
		switch (0)
		{
		default:
		{
			Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle fontStyle = Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Undefined;
			bool flag = true;
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num = 8;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						if (!enumerator.MoveNext())
						{
							goto IL_008B;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						num = 7;
						continue;
					}
					case 1:
						goto IL_0121;
					case 2:
						goto IL_012D;
					case 3:
						fontStyle = Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Mixed;
						num = 1;
						continue;
					case 4:
						goto IL_00F6;
					case 5:
					{
						sprᠡ sprᠡ;
						fontStyle = sprᠡ.ᜇ().ᜈ();
						flag = false;
						num = 4;
						continue;
					}
					case 6:
					{
						sprᠡ sprᠡ;
						if (fontStyle != sprᠡ.ᜇ().ᜈ())
						{
							num = 3;
							continue;
						}
						break;
					}
					case 7:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008B;
						default:
							if (false)
							{
							}
							if (flag)
							{
								num = 5;
								continue;
							}
							goto IL_00F6;
						}
						break;
					case 9:
						goto IL_0121;
					}
					IL_007A:
					num = 0;
					continue;
					goto IL_007A;
					IL_008B:
					num = 9;
					continue;
					IL_00F6:
					num = 6;
					continue;
					IL_0121:
					num = 2;
				}
				IL_012D:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0174;
						case 1:
							disposable.Dispose();
							num = 0;
							continue;
						case 2:
							if (disposable != null)
							{
								num = 1;
								continue;
							}
							goto IL_0176;
						}
						break;
					}
				}
				IL_0174:
				IL_0176:;
			}
			return fontStyle;
		}
		}
	}

	// Token: 0x06001F8B RID: 8075 RVA: 0x0018C570 File Offset: 0x0018B570
	internal static PointF ᜁ(IEnumerable A_0)
	{
		switch (0)
		{
		default:
		{
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num4 = 0;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E0;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 1:
						num4 = 4;
						continue;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							goto IL_00E0;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						sprἂ sprἂ = sprᠡ.ᜇ();
						num += sprἂ.ᜑ().X;
						num2 += sprἂ.ᜑ().Y;
						num3 += 1f;
						num4 = 3;
						continue;
					}
					case 3:
						goto IL_00CE;
					case 4:
						goto IL_00FA;
					}
					goto IL_0076;
					IL_00CE:
					num4 = 2;
					continue;
					IL_0076:
					if (true)
					{
					}
					goto IL_00CE;
					IL_00E0:
					num4 = 1;
				}
				IL_00FA:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num4 = 1;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							disposable.Dispose();
							num4 = 2;
							continue;
						case 1:
							if (disposable != null)
							{
								num4 = 0;
								continue;
							}
							goto IL_0144;
						case 2:
							goto IL_0142;
						}
						break;
					}
				}
				IL_0142:
				IL_0144:;
			}
			return new PointF(num / num3, num2 / num3);
		}
		}
	}

	// Token: 0x06001F8C RID: 8076 RVA: 0x0018C6E0 File Offset: 0x0018B6E0
	internal static float ᜀ(IEnumerable A_0)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			float num = 0f;
			int num2 = 0;
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							goto IL_00B4;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						sprἂ sprἂ = sprᠡ.ᜇ();
						num += sprἂ.ᜍ();
						num2++;
						num3 = 0;
						continue;
					}
					case 2:
						goto IL_00C8;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B4;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 4:
						num3 = 2;
						continue;
					}
					IL_00A2:
					num3 = 1;
					continue;
					goto IL_00A2;
					IL_00B4:
					num3 = 4;
				}
				IL_00C8:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num3 = 2;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							disposable.Dispose();
							num3 = 1;
							continue;
						case 1:
							goto IL_0110;
						case 2:
							if (disposable != null)
							{
								num3 = 0;
								continue;
							}
							goto IL_0112;
						}
						break;
					}
				}
				IL_0110:
				IL_0112:;
			}
			return num / (float)num2;
		}
		}
	}

	// Token: 0x06001F8D RID: 8077 RVA: 0x0018C814 File Offset: 0x0018B814
	internal static float ᜀ(IEnumerable A_0, float A_1, float A_2)
	{
		switch (0)
		{
		default:
		{
			float num;
			for (;;)
			{
				num = 0f;
				IEnumerator enumerator = A_0.GetEnumerator();
				if (true)
				{
				}
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (A_1 * A_2 == 0f)
						{
							num2 = 1;
							continue;
						}
						goto IL_01D8;
					case 1:
						goto IL_006C;
					case 2:
						try
						{
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 2:
								{
									sprἂ sprἂ;
									num += sprἂ.ᜆ().Width * sprἂ.ᜆ().Height;
									num2 = 3;
									continue;
								}
								case 4:
								{
									sprἂ sprἂ;
									if (sprἂ is sprᾖ)
									{
										num2 = 2;
										continue;
									}
									num += sprἂ.ᜐ() * sprἂ.ᜆ().Width * sprἂ.ᜆ().Height;
									num2 = 1;
									continue;
								}
								case 5:
									if (!enumerator.MoveNext())
									{
										num2 = 7;
										continue;
									}
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_010D;
									default:
									{
										if (false)
										{
										}
										sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
										sprἂ sprἂ = sprᠡ.ᜇ();
										num2 = 4;
										continue;
									}
									}
									break;
								case 6:
									goto IL_0185;
								case 7:
									goto IL_010D;
								}
								IL_00F0:
								num2 = 5;
								continue;
								goto IL_00F0;
								IL_010D:
								num2 = 6;
							}
							IL_0185:
							goto IL_004D;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_01CF;
									case 1:
										if (disposable != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_01D1;
									case 2:
										disposable.Dispose();
										num2 = 0;
										continue;
									}
									break;
								}
							}
							IL_01CF:
							IL_01D1:;
						}
						goto IL_01D2;
						IL_004D:
						num2 = 0;
						continue;
					}
					break;
				}
			}
			IL_006C:
			IL_01D2:
			return 0f;
			IL_01D8:
			return num / (A_1 * A_2);
		}
		}
	}

	// Token: 0x06001F8E RID: 8078 RVA: 0x0018CA1C File Offset: 0x0018BA1C
	private spr\u1DBB ᜁ(int A_0, int A_1, float A_2, float A_3, bool A_4, bool A_5)
	{
		switch (0)
		{
		default:
		{
			spr\u1DBB spr_u1DBB;
			for (;;)
			{
				for (;;)
				{
					spr_u1DBB = new spr\u1DBB();
					sprἂ sprἂ = this.ᜀ(A_0).ᜀ(A_1);
					bool flag = false;
					int num = 0;
					int num2 = 27;
					for (;;)
					{
						bool flag2;
						bool flag3;
						sprἂ sprἂ2;
						bool flag4;
						bool flag5;
						int num3;
						bool flag6;
						bool flag7;
						bool flag8;
						bool flag9;
						bool flag10;
						bool flag11;
						switch (num2)
						{
						case 0:
							goto IL_03DE;
						case 1:
							goto IL_0238;
						case 2:
							if (!flag2)
							{
								num2 = 40;
								continue;
							}
							num2 = 22;
							continue;
						case 3:
							flag3 = true;
							goto IL_0470;
						case 4:
							flag4 = spr\u2499.\u1713(sprἂ, sprἂ2) <= (double)A_2;
							goto IL_0390;
						case 5:
							if (flag5)
							{
								num2 = 48;
								continue;
							}
							goto IL_0238;
						case 6:
						{
							RectangleF rectangleF = sprἂ2.ᜆ();
							num2 = 33;
							continue;
						}
						case 7:
							spr_u1DBB.ᜄ(new sprᠡ(num, num3, this.ᜇ));
							flag = true;
							num2 = 29;
							continue;
						case 8:
							goto IL_02A5;
						case 9:
							if (flag2)
							{
								num2 = 26;
								continue;
							}
							goto IL_0238;
						case 10:
							if (!A_4)
							{
								num2 = 6;
								continue;
							}
							num2 = 3;
							continue;
						case 11:
							if (flag2)
							{
								num2 = 32;
								continue;
							}
							num2 = 51;
							continue;
						case 12:
							if (!(sprἂ2 is sprṛ))
							{
								num2 = 13;
								continue;
							}
							goto IL_0238;
						case 13:
							num2 = 36;
							continue;
						case 14:
							if (true)
							{
							}
							num2 = 15;
							continue;
						case 15:
							if (A_1 == num3)
							{
								num2 = 47;
								continue;
							}
							goto IL_0348;
						case 16:
							if (!A_5)
							{
								num2 = 52;
								continue;
							}
							return spr_u1DBB;
						case 17:
							flag6 = true;
							goto IL_0524;
						case 18:
							if (flag7)
							{
								num2 = 28;
								continue;
							}
							goto IL_0238;
						case 19:
							if (!spr\u2499.ᜅ(sprἂ, sprἂ2))
							{
								num2 = 42;
								continue;
							}
							num2 = 41;
							continue;
						case 20:
							num2 = 21;
							continue;
						case 21:
							flag8 = spr\u2499.\u1714(sprἂ, sprἂ2) < (double)A_3;
							goto IL_027C;
						case 22:
							if (A_0 == num)
							{
								num2 = 14;
								continue;
							}
							goto IL_0348;
						case 23:
							flag8 = true;
							goto IL_027C;
						case 24:
							if (flag2)
							{
								num2 = 34;
								continue;
							}
							num2 = 37;
							continue;
						case 25:
							goto IL_02A5;
						case 26:
							num2 = 30;
							continue;
						case 27:
							goto IL_011B;
						case 28:
							num2 = 5;
							continue;
						case 29:
							if (!A_5)
							{
								num2 = 1;
								continue;
							}
							goto IL_0443;
						case 30:
							if (!spr\u2499.ᜆ(sprἂ, sprἂ2))
							{
								num2 = 20;
								continue;
							}
							num2 = 23;
							continue;
						case 31:
						{
							RectangleF rectangleF2;
							flag6 = rectangleF2.Right <= sprἂ.ᜆ().Right;
							goto IL_0524;
						}
						case 32:
							num2 = 53;
							continue;
						case 33:
						{
							RectangleF rectangleF;
							flag3 = rectangleF.Left >= sprἂ.ᜆ().Left;
							goto IL_0470;
						}
						case 34:
							num2 = 45;
							continue;
						case 35:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 17;
								continue;
							}
							break;
						case 36:
						{
							if (!A_4)
							{
								num2 = 35;
								continue;
							}
							RectangleF rectangleF2 = sprἂ2.ᜆ();
							num2 = 31;
							continue;
						}
						case 37:
							flag9 = false;
							goto IL_04F3;
						case 38:
							if (flag)
							{
								num2 = 46;
								continue;
							}
							goto IL_0547;
						case 39:
							if (num >= this.\u1712())
							{
								num2 = 43;
								continue;
							}
							flag2 = this.ᜇ.ᜀ(num).Count != 0;
							num3 = 0;
							num2 = 49;
							continue;
						case 40:
							goto IL_0443;
						case 41:
							flag4 = true;
							goto IL_0390;
						case 42:
							num2 = 4;
							continue;
						case 43:
							return spr_u1DBB;
						case 44:
							goto IL_011B;
						case 45:
							flag9 = num3 + 1 < this.ᜇ.ᜀ(num).Count;
							goto IL_04F3;
						case 46:
							num2 = 16;
							continue;
						case 47:
							num2 = 11;
							continue;
						case 48:
							num2 = 50;
							continue;
						case 49:
							goto IL_03DE;
						case 50:
							if (flag10)
							{
								num2 = 7;
								continue;
							}
							goto IL_0238;
						case 51:
							flag11 = false;
							goto IL_0225;
						case 52:
							goto IL_0547;
						case 53:
							flag11 = num3 + 1 < this.ᜇ.ᜀ(num).Count;
							goto IL_0225;
						}
						break;
						IL_011B:
						num2 = 39;
						continue;
						IL_0225:
						flag2 = flag11;
						num2 = 8;
						continue;
						IL_0238:
						num2 = 24;
						continue;
						IL_027C:
						flag7 = flag8;
						num2 = 19;
						continue;
						IL_02A5:
						num3++;
						num2 = 0;
						continue;
						IL_0348:
						sprἂ2 = this.ᜀ(num).ᜀ(num3);
						num2 = 12;
						continue;
						IL_0390:
						flag5 = flag4;
						num2 = 10;
						continue;
						IL_03DE:
						num2 = 2;
						continue;
						IL_0443:
						num2 = 38;
						continue;
						IL_0470:
						flag10 = flag3;
						num2 = 18;
						continue;
						IL_04F3:
						flag2 = flag9;
						num2 = 25;
						continue;
						IL_0524:
						flag2 = flag6;
						num2 = 9;
						continue;
						IL_0547:
						num++;
						num2 = 44;
					}
				}
			}
			return spr_u1DBB;
		}
		}
	}

	// Token: 0x06001F8F RID: 8079 RVA: 0x0018D001 File Offset: 0x0018C001
	private spr\u1DBB ᜀ(int A_0, int A_1, float A_2, float A_3, bool A_4, bool A_5)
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
		return this.ᜀ(A_0, A_1, A_2, A_3, A_4, A_5, false);
	}

	// Token: 0x06001F90 RID: 8080 RVA: 0x0018D044 File Offset: 0x0018C044
	private spr\u1DBB ᜀ(int A_0, int A_1, float A_2, float A_3, bool A_4, bool A_5, bool A_6)
	{
		switch (0)
		{
		default:
		{
			spr\u1DBB spr_u1DBB;
			for (;;)
			{
				spr_u1DBB = new spr\u1DBB();
				sprἂ sprἂ = this.ᜀ(A_0).ᜀ(A_1);
				int num = A_0;
				sprώ sprώ = this.ᜀ(A_0);
				int num2 = 15;
				for (;;)
				{
					bool flag;
					sprώ sprώ2;
					bool flag2;
					bool flag3;
					switch (num2)
					{
					case 0:
						if (A_6)
						{
							num2 = 6;
							continue;
						}
						goto IL_0475;
					case 1:
						flag = false;
						num2 = 23;
						continue;
					case 2:
						if (sprώ2.ᜌ() != 0)
						{
							num2 = 27;
							continue;
						}
						goto IL_0475;
					case 3:
						if (A_4)
						{
							num2 = 16;
							continue;
						}
						goto IL_0416;
					case 4:
						if (spr\u2499.\u1713(sprώ, sprώ2) > (double)A_2)
						{
							num2 = 13;
							continue;
						}
						num2 = 21;
						continue;
					case 5:
					{
						ArrayList arrayList = this.ᜀ(sprἂ, sprώ2, A_3, A_2);
						num2 = 25;
						continue;
					}
					case 6:
						goto IL_0393;
					case 7:
						if (!A_4)
						{
							num2 = 14;
							continue;
						}
						goto IL_0321;
					case 8:
						goto IL_0475;
					case 9:
						goto IL_02B1;
					case 10:
						goto IL_0184;
					case 11:
						if (!flag)
						{
							num2 = 33;
							continue;
						}
						goto IL_03E1;
					case 12:
						num2 = 0;
						continue;
					case 13:
						num2 = 31;
						continue;
					case 14:
						num2 = 30;
						continue;
					case 15:
						goto IL_03E1;
					case 16:
						num2 = 28;
						continue;
					case 17:
						if (true)
						{
						}
						goto IL_0475;
					case 18:
						goto IL_011E;
					case 19:
						if (flag2)
						{
							num2 = 5;
							continue;
						}
						num2 = 20;
						continue;
					case 20:
						if (!A_4)
						{
							num2 = 12;
							continue;
						}
						goto IL_0393;
					case 21:
						flag3 = true;
						goto IL_03A6;
					case 22:
					{
						RectangleF rectangleF;
						if (!rectangleF.IsEmpty)
						{
							num2 = 9;
							continue;
						}
						goto IL_0475;
					}
					case 23:
						goto IL_0475;
					case 24:
						goto IL_0416;
					case 25:
					{
						ArrayList arrayList;
						if (arrayList.Count != 0)
						{
							num2 = 35;
							continue;
						}
						goto IL_0475;
					}
					case 26:
						if (A_4)
						{
							num2 = 36;
							continue;
						}
						num--;
						num2 = 10;
						continue;
					case 27:
					{
						RectangleF rectangleF = sprώ2.ᜆ();
						num2 = 22;
						continue;
					}
					case 28:
						if (num >= this.\u1712())
						{
							num2 = 24;
							continue;
						}
						goto IL_011E;
					case 29:
						goto IL_0184;
					case 30:
						if (num >= 0)
						{
							num2 = 18;
							continue;
						}
						goto IL_0321;
					case 31:
						flag3 = spr\u2499.ᜅ(sprώ, sprώ2);
						goto IL_03A6;
					case 32:
						if (A_5)
						{
							num2 = 1;
							continue;
						}
						goto IL_0475;
					case 33:
						return spr_u1DBB;
					case 34:
						try
						{
							num2 = 3;
							for (;;)
							{
								switch (num2)
								{
								case 1:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 4;
										continue;
									}
									int num3 = (int)enumerator.Current;
									spr_u1DBB.ᜄ(new sprᠡ(num, num3, this.ᜇ));
									num2 = 0;
									continue;
								}
								case 2:
									goto IL_0247;
								case 4:
									num2 = 2;
									continue;
								}
								IL_01F4:
								num2 = 1;
								continue;
								goto IL_01F4;
							}
							IL_0247:
							goto IL_036F;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_0273;
										default:
											if (false)
											{
											}
											disposable.Dispose();
											num2 = 2;
											continue;
										}
										break;
									case 1:
										goto IL_0273;
									case 2:
										goto IL_02AE;
									}
									break;
									IL_0273:
									if (disposable == null)
									{
										goto IL_02B0;
									}
									num2 = 0;
								}
							}
							IL_02AE:
							IL_02B0:;
						}
						goto IL_02B1;
						IL_036F:
						num2 = 32;
						continue;
					case 35:
					{
						ArrayList arrayList;
						IEnumerator enumerator = arrayList.GetEnumerator();
						num2 = 34;
						continue;
					}
					case 36:
						num++;
						num2 = 29;
						continue;
					}
					break;
					IL_011E:
					sprώ2 = this.ᜀ(num);
					num2 = 2;
					continue;
					IL_0184:
					num2 = 3;
					continue;
					IL_02B1:
					num2 = 4;
					continue;
					IL_0321:
					flag = false;
					num2 = 17;
					continue;
					IL_0393:
					flag = false;
					num2 = 8;
					continue;
					IL_03A6:
					flag2 = flag3;
					num2 = 19;
					continue;
					IL_03E1:
					flag = true;
					num2 = 26;
					continue;
					IL_0416:
					num2 = 7;
					continue;
					IL_0475:
					num2 = 11;
				}
			}
			return spr_u1DBB;
		}
		}
	}

	// Token: 0x06001F91 RID: 8081 RVA: 0x0018D4F8 File Offset: 0x0018C4F8
	private ArrayList ᜀ(sprἂ A_0, sprώ A_1, float A_2, float A_3)
	{
		ArrayList arrayList;
		for (;;)
		{
			arrayList = new ArrayList();
			int num = 0;
			int num2 = 13;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_012D;
				case 1:
					goto IL_00C0;
				case 2:
					arrayList.Add(num);
					if (true)
					{
					}
					num2 = 12;
					continue;
				case 3:
				{
					if (num >= A_1.ᜌ())
					{
						num2 = 4;
						continue;
					}
					sprἂ sprἂ = A_1.ᜀ(num);
					num2 = 5;
					continue;
				}
				case 4:
					return arrayList;
				case 5:
				{
					sprἂ sprἂ;
					if (!(sprἂ is sprṛ))
					{
						num2 = 1;
						continue;
					}
					goto IL_012D;
				}
				case 6:
					num2 = 7;
					continue;
				case 7:
				{
					sprἂ sprἂ;
					if (spr\u2499.ᜆ(A_0, sprἂ))
					{
						num2 = 10;
						continue;
					}
					num2 = 8;
					continue;
				}
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C0;
					default:
					{
						if (false)
						{
						}
						sprἂ sprἂ;
						if (spr\u2499.\u1714(A_0, sprἂ) < (double)A_2)
						{
							num2 = 2;
							continue;
						}
						goto IL_012D;
					}
					}
					break;
				case 9:
				{
					sprἂ sprἂ;
					if (spr\u2499.\u1713(A_0, sprἂ) < (double)A_3)
					{
						num2 = 6;
						continue;
					}
					goto IL_012D;
				}
				case 10:
					arrayList.Add(num);
					num2 = 0;
					continue;
				case 11:
					goto IL_00E4;
				case 12:
					goto IL_012D;
				case 13:
					goto IL_00E4;
				}
				break;
				IL_00C0:
				num2 = 9;
				continue;
				IL_00E4:
				num2 = 3;
				continue;
				IL_012D:
				num++;
				num2 = 11;
			}
		}
		return arrayList;
	}

	// Token: 0x06001F92 RID: 8082 RVA: 0x0018D684 File Offset: 0x0018C684
	private void ᜌ()
	{
		for (;;)
		{
			this.ᜀ = false;
			if (this.ᜟ())
			{
				goto IL_0068;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0027;
			}
		}
		IL_0027:
		if (false)
		{
		}
		this.ᜇ.ᜊ();
		this.\u1713();
		this.ᜇ();
		this.ᜄ();
		this.ᜃ();
		this.ᜁ();
		this.ᜀ();
		this.ᜇ.ᜂ();
		return;
		IL_0068:
		if (true)
		{
		}
		this.ᜂ = default(PointF);
		this.ᜃ = 0f;
		this.ᜄ = default(PointF);
		this.ᜅ = 0f;
		this.ᜁ = Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle.Undefined;
	}

	// Token: 0x06001F93 RID: 8083 RVA: 0x0018D740 File Offset: 0x0018C740
	private void ᜇ()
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
		this.ᜂ = spr\u1924.ᜁ(this);
	}

	// Token: 0x06001F94 RID: 8084 RVA: 0x0018D788 File Offset: 0x0018C788
	private void ᜄ()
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
		this.ᜃ = spr\u1924.ᜀ(this);
	}

	// Token: 0x06001F95 RID: 8085 RVA: 0x0018D7D0 File Offset: 0x0018C7D0
	private void ᜃ()
	{
		int num = 7;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 3;
				continue;
			case 1:
				goto IL_00A8;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					if (this.ᜇ.ᜀ(0).Count == 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_00AA;
				}
				break;
			}
			if (true)
			{
			}
			if (this.ᜇ.ᜋ() == 0)
			{
				break;
			}
			num2 = 0;
		}
		IL_0048:
		throw new InvalidOperationException(PdfNamedAction.b("ꖄ즆ﲈ\ue78a\ue18c꾎\ue390\uf692\uf394\uf296\ueb98ﺚ\uf39cﲞ쒠莢튤쾦삨잪좬辮튰튲\ud9b4풶첸ힺ\udcbc쮾\ua8c0귂ꋄ\ue7c6蛈맊\ua4cc꣎룐뷒ﯔ", num));
		IL_00A8:
		goto IL_0048;
		IL_00AA:
		this.ᜄ = ((sprἂ)this.ᜇ.ᜀ(0)[0]).ᜂ();
	}

	// Token: 0x06001F96 RID: 8086 RVA: 0x0018D8AC File Offset: 0x0018C8AC
	private void ᜁ()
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
		this.ᜅ = spr\u1924.ᜀ(this, this.ᜆ().Width, this.ᜆ().Height);
	}

	// Token: 0x06001F97 RID: 8087 RVA: 0x0018D910 File Offset: 0x0018C910
	private void ᜀ()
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
		this.ᜁ = spr\u1924.ᜂ(this);
	}

	// Token: 0x06001F98 RID: 8088 RVA: 0x0018D958 File Offset: 0x0018C958
	internal int \u1712()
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
		return this.ᜇ.ᜋ();
	}

	// Token: 0x06001F99 RID: 8089 RVA: 0x0018D9A0 File Offset: 0x0018C9A0
	internal sprώ ᜀ(int A_0)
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
		return new sprώ(this.ᜇ.ᜀ(A_0));
	}

	// Token: 0x06001F9A RID: 8090 RVA: 0x0018D9EC File Offset: 0x0018C9EC
	internal void ᜀ(int A_0, sprώ A_1)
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
		this.ᜇ.ᜀ(A_0, A_1.\u171C());
	}

	// Token: 0x06001F9B RID: 8091 RVA: 0x0018DA3C File Offset: 0x0018CA3C
	internal override RectangleF ᜆ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0048;
			case 1:
				goto IL_006A;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0048;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			if (this.ᜀ)
			{
				num = 0;
				continue;
			}
			break;
			IL_0048:
			this.ᜌ();
			if (true)
			{
			}
			num = 1;
		}
		IL_006A:
		return this.ᜇ.ᜌ();
	}

	// Token: 0x06001F9C RID: 8092 RVA: 0x0018DAC0 File Offset: 0x0018CAC0
	internal override string ᜋ()
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder();
				int num2 = 0;
				int num3 = 4;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						try
						{
							num3 = 3;
							for (;;)
							{
								switch (num3)
								{
								case 0:
									goto IL_013B;
								case 2:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num3 = 4;
										continue;
									}
									sprἂ sprἂ = (sprἂ)enumerator.Current;
									stringBuilder.Append(sprἂ.ᜋ());
									num3 = 1;
									continue;
								}
								case 4:
									num3 = 0;
									continue;
								}
								IL_00F0:
								num3 = 2;
								continue;
								goto IL_00F0;
							}
							IL_013B:
							goto IL_004F;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num3 = 1;
								for (;;)
								{
									switch (num3)
									{
									case 0:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_0167;
										default:
											if (false)
											{
											}
											disposable.Dispose();
											num3 = 2;
											continue;
										}
										break;
									case 1:
										goto IL_0167;
									case 2:
										goto IL_01A2;
									}
									break;
									IL_0167:
									if (disposable == null)
									{
										goto IL_01A4;
									}
									num3 = 0;
								}
							}
							IL_01A2:
							IL_01A4:;
						}
						goto IL_01A5;
						IL_004F:
						stringBuilder.Append(PdfNamedAction.b("躃", num));
						num2++;
						num3 = 1;
						continue;
					case 1:
						goto IL_009D;
					case 2:
						goto IL_00C3;
					case 3:
					{
						if (num2 >= this.ᜇ.ᜋ())
						{
							num3 = 2;
							continue;
						}
						ArrayList arrayList = this.ᜇ.ᜀ(num2);
						IEnumerator enumerator = arrayList.GetEnumerator();
						num3 = 0;
						continue;
					}
					case 4:
						goto IL_009D;
					}
					break;
					IL_009D:
					num3 = 3;
				}
			}
			IL_00C3:
			IL_01A5:
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x06001F9D RID: 8093 RVA: 0x0018DC88 File Offset: 0x0018CC88
	internal override PointF ᜑ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0048;
			case 1:
				goto IL_006A;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0048;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			if (this.ᜀ)
			{
				num = 0;
				continue;
			}
			break;
			IL_0048:
			if (true)
			{
			}
			this.ᜌ();
			num = 1;
		}
		IL_006A:
		return this.ᜂ;
	}

	// Token: 0x06001F9E RID: 8094 RVA: 0x0018DD08 File Offset: 0x0018CD08
	internal override float ᜍ()
	{
		int num = 0;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0050;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 1:
				goto IL_006A;
			case 2:
				goto IL_0050;
			}
			if (this.ᜀ)
			{
				num = 2;
				continue;
			}
			break;
			IL_0050:
			this.ᜌ();
			num = 1;
		}
		IL_006A:
		return this.ᜃ;
	}

	// Token: 0x06001F9F RID: 8095 RVA: 0x0018DD88 File Offset: 0x0018CD88
	internal override PointF ᜂ()
	{
		if (true)
		{
		}
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006A;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0050;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				goto IL_0050;
			}
			if (this.ᜀ)
			{
				num = 2;
				continue;
			}
			break;
			IL_0050:
			this.ᜌ();
			num = 0;
		}
		IL_006A:
		return this.ᜄ;
	}

	// Token: 0x06001FA0 RID: 8096 RVA: 0x0018DE08 File Offset: 0x0018CE08
	internal override void ᜀ(PointF A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x06001FA1 RID: 8097 RVA: 0x0018DE4C File Offset: 0x0018CE4C
	internal override float ᜐ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006A;
			case 1:
				goto IL_0048;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0048;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			if (this.ᜀ)
			{
				num = 1;
				continue;
			}
			break;
			IL_0048:
			if (true)
			{
			}
			this.ᜌ();
			num = 0;
		}
		IL_006A:
		return this.ᜅ;
	}

	// Token: 0x06001FA2 RID: 8098 RVA: 0x0018DECC File Offset: 0x0018CECC
	internal override Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle ᜈ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0050;
			case 1:
				goto IL_006A;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0050;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					break;
				}
				break;
			}
			if (this.ᜀ)
			{
				num = 0;
				continue;
			}
			break;
			IL_0050:
			this.ᜌ();
			num = 1;
		}
		IL_006A:
		return this.ᜁ;
	}

	// Token: 0x06001FA3 RID: 8099 RVA: 0x0018DF4C File Offset: 0x0018CF4C
	internal double \u1714()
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
		return this.ᜇ.ᜆ();
	}

	// Token: 0x06001FA4 RID: 8100 RVA: 0x0018DF94 File Offset: 0x0018CF94
	sprᠡ spr\u25AA.ᜠ()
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
		return this.ᜇ.ᜇ();
	}

	// Token: 0x06001FA5 RID: 8101 RVA: 0x0018DFDC File Offset: 0x0018CFDC
	public virtual object \u171D()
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
		return this.ᜇ.ᜇ();
	}

	// Token: 0x06001FA6 RID: 8102 RVA: 0x0018E024 File Offset: 0x0018D024
	internal int \u171A()
	{
		int num;
		for (;;)
		{
			num = 0;
			int num2 = 0;
			int num3 = 3;
			for (;;)
			{
				if (true)
				{
				}
				switch (num3)
				{
				case 0:
					goto IL_0038;
				case 1:
					if (num2 >= this.ᜇ.ᜋ())
					{
						num3 = 2;
						continue;
					}
					for (;;)
					{
						num += this.ᜇ.ᜀ(num2).Count;
						num2++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0086;
						}
					}
					IL_0086:
					if (false)
					{
					}
					num3 = 0;
					continue;
				case 2:
					return num;
				case 3:
					goto IL_0038;
				}
				break;
				IL_0038:
				num3 = 1;
			}
		}
		return num;
	}

	// Token: 0x06001FA7 RID: 8103 RVA: 0x0018E0CC File Offset: 0x0018D0CC
	internal override bool ᜎ()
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

	// Token: 0x06001FA8 RID: 8104 RVA: 0x0018E108 File Offset: 0x0018D108
	internal override float ᜉ()
	{
		float num;
		for (;;)
		{
			for (;;)
			{
				if (true)
				{
				}
				num = float.NegativeInfinity;
				int num2 = 0;
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_00E2;
					case 1:
						num = this.ᜀ(num2).ᜉ();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num3 = 4;
							continue;
						}
						break;
					case 2:
						goto IL_00E2;
					case 3:
						if (num != float.NegativeInfinity)
						{
							num3 = 6;
							continue;
						}
						goto IL_0106;
					case 4:
						goto IL_0066;
					case 5:
						if (num < Math.Abs(this.ᜀ(num2).ᜉ()))
						{
							num3 = 1;
							continue;
						}
						goto IL_0066;
					case 6:
						return num;
					case 7:
						num3 = 3;
						continue;
					case 8:
						if (num2 >= this.\u1712())
						{
							num3 = 7;
							continue;
						}
						num3 = 5;
						continue;
					}
					break;
					IL_0066:
					num2++;
					num3 = 0;
					continue;
					IL_00E2:
					num3 = 8;
				}
			}
		}
		return num;
		IL_0106:
		return 0f;
	}

	// Token: 0x06001FA9 RID: 8105 RVA: 0x0018E220 File Offset: 0x0018D220
	internal override string ᜏ()
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				if (true)
				{
				}
				text = "";
				int num2 = 2;
				for (;;)
				{
					IEnumerator enumerator;
					switch (num2)
					{
					case 0:
						try
						{
							num2 = 6;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									string text2;
									if (text != text2)
									{
										num2 = 3;
										continue;
									}
									break;
								}
								case 1:
									goto IL_0110;
								case 2:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 5;
										continue;
									}
									sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
									string text2 = sprᠡ.ᜇ().ᜏ();
									num2 = 0;
									continue;
								}
								case 3:
									text = PdfNamedAction.b("첀\uea82ﶄ\ue286\ued88", num);
									num2 = 4;
									continue;
								case 4:
									goto IL_0104;
								case 5:
									goto IL_0104;
								}
								IL_0096:
								num2 = 2;
								continue;
								goto IL_0096;
								IL_0104:
								num2 = 1;
							}
							IL_0110:
							return text;
						}
						finally
						{
							for (;;)
							{
								for (;;)
								{
									IDisposable disposable = enumerator as IDisposable;
									num2 = 0;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											if (disposable != null)
											{
												num2 = 1;
												continue;
											}
											goto IL_0178;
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
												disposable.Dispose();
												num2 = 2;
												continue;
											}
											break;
										case 2:
											goto IL_0176;
										}
										break;
									}
								}
							}
							IL_0176:
							IL_0178:;
						}
						goto IL_0179;
					case 1:
						goto IL_0179;
					case 2:
						if (!this.ᜟ())
						{
							num2 = 1;
							continue;
						}
						return text;
					}
					break;
					IL_0179:
					text = this.ᜀ(0).ᜀ(0).ᜏ();
					enumerator = this.GetEnumerator();
					num2 = 0;
				}
			}
			return text;
		}
		}
	}

	// Token: 0x06001FAA RID: 8106 RVA: 0x0018E3E4 File Offset: 0x0018D3E4
	internal override float ᜅ()
	{
		float num;
		for (;;)
		{
			for (;;)
			{
				num = 0f;
				int num2 = 0;
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_004F;
					case 1:
						if (num2 < this.\u1712())
						{
							num += this.ᜀ(num2).ᜅ();
							num2++;
							num3 = 2;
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
							num3 = 5;
							continue;
						}
						break;
					case 2:
						goto IL_004F;
					case 3:
						goto IL_004D;
					case 4:
						if (!this.ᜟ())
						{
							num3 = 3;
							continue;
						}
						goto IL_00C5;
					case 5:
						num3 = 4;
						continue;
					}
					break;
					IL_004F:
					if (true)
					{
					}
					num3 = 1;
				}
			}
		}
		IL_004D:
		return num / (float)this.\u1712();
		IL_00C5:
		return 0f;
	}

	// Token: 0x06001FAB RID: 8107 RVA: 0x0018E4BC File Offset: 0x0018D4BC
	internal override bool ᜊ()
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

	// Token: 0x06001FAC RID: 8108 RVA: 0x0018E4F8 File Offset: 0x0018D4F8
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1924()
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
		spr\u1924.ᜈ = -1;
		spr\u1924.ᜉ = float.PositiveInfinity;
	}

	// Token: 0x04001B5D RID: 7005
	private new bool ᜀ = true;

	// Token: 0x04001B5E RID: 7006
	private Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle ᜁ;

	// Token: 0x04001B5F RID: 7007
	private new PointF ᜂ;

	// Token: 0x04001B60 RID: 7008
	private float ᜃ;

	// Token: 0x04001B61 RID: 7009
	private PointF ᜄ;

	// Token: 0x04001B62 RID: 7010
	private float ᜅ;

	// Token: 0x04001B63 RID: 7011
	private spr\u1DBB ᜆ;

	// Token: 0x04001B64 RID: 7012
	protected readonly sprᱦ ᜇ = new sprᱦ();

	// Token: 0x04001B65 RID: 7013
	protected static readonly int ᜈ;

	// Token: 0x04001B66 RID: 7014
	private static readonly float ᜉ;
}
