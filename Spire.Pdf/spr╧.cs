using System;
using System.Collections;
using System.Reflection;
using Spire.Pdf.Actions;

// Token: 0x02000726 RID: 1830
[DefaultMember("Item")]
internal class spr\u2567
{
	// Token: 0x0600358E RID: 13710 RVA: 0x002B6AA4 File Offset: 0x002B5AA4
	public spr\u2567(bool A_0)
	{
		this.ᜁ = new ArrayList();
		this.ᜁ.Add(new sprᯢ());
		if (A_0)
		{
			this.ᜁ.Add(new sprↄ());
		}
		if (spr\u1DA1.ᜉ())
		{
			this.ᜁ.Add(new spr\u1BF3());
		}
	}

	// Token: 0x0600358F RID: 13711 RVA: 0x002B6B14 File Offset: 0x002B5B14
	public spr\u2211 ᜂ(int A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u2211 spr_u;
			for (;;)
			{
				spr_u = (spr\u2211)this.ᜀ[A_0];
				if (true)
				{
				}
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0191;
					case 1:
					{
						if (spr_u != null)
						{
							num = 2;
							continue;
						}
						IEnumerator enumerator = this.ᜀ(A_0).GetEnumerator();
						num = 0;
						continue;
					}
					case 2:
						return spr_u;
					}
					break;
				}
			}
			return spr_u;
			IL_0191:
			try
			{
				int num = 3;
				spr\u2211 spr_u2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00B6;
					case 1:
						if (spr_u != null)
						{
							num = 4;
							continue;
						}
						break;
					case 2:
						goto IL_0104;
					case 4:
						spr_u2 = spr_u;
						num = 0;
						continue;
					case 5:
					{
						IEnumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num = 6;
							continue;
						}
						int num2 = (int)enumerator.Current;
						spr_u = (spr\u2211)this.ᜀ[num2];
						num = 1;
						continue;
					}
					case 6:
						num = 2;
						continue;
					}
					IL_008F:
					num = 5;
					continue;
					goto IL_008F;
				}
				IL_00B6:
				return spr_u2;
				IL_0104:
				goto IL_016C;
			}
			finally
			{
				int num;
				IDisposable disposable;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0157:
					disposable.Dispose();
					num = 0;
					break;
				default:
					if (false)
					{
					}
					goto IL_0137;
				}
				for (;;)
				{
					IL_0124:
					switch (num)
					{
					case 0:
						goto IL_0167;
					case 1:
						goto IL_0155;
					case 2:
						if (disposable != null)
						{
							num = 1;
							continue;
						}
						goto IL_0169;
					}
					goto IL_0137;
				}
				IL_0155:
				goto IL_0157;
				IL_0167:
				IL_0169:
				goto EndFinally_7;
				IL_0137:
				IEnumerator enumerator;
				disposable = enumerator as IDisposable;
				num = 2;
				goto IL_0124;
				EndFinally_7:;
			}
			return spr_u;
			IL_016C:
			return null;
		}
		}
	}

	// Token: 0x06003590 RID: 13712 RVA: 0x002B6CC8 File Offset: 0x002B5CC8
	public void ᜀ(int A_0, spr\u2211 A_1)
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
		this.ᜀ[A_0] = A_1;
	}

	// Token: 0x06003591 RID: 13713 RVA: 0x002B6D18 File Offset: 0x002B5D18
	public int ᜃ()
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
		return this.ᜀ.Count;
	}

	// Token: 0x06003592 RID: 13714 RVA: 0x002B6D60 File Offset: 0x002B5D60
	public spr\u2211 ᜁ()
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
		return this.ᜂ;
	}

	// Token: 0x06003593 RID: 13715 RVA: 0x002B6DA4 File Offset: 0x002B5DA4
	public void ᜁ(spr\u2211 A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x06003594 RID: 13716 RVA: 0x002B6DE8 File Offset: 0x002B5DE8
	public ICollection ᜂ()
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
		return this.ᜀ.Values;
	}

	// Token: 0x06003595 RID: 13717 RVA: 0x002B6E30 File Offset: 0x002B5E30
	private ArrayList ᜀ(int A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			ArrayList arrayList = new ArrayList();
			arrayList.Add(A_0);
			IEnumerator enumerator = this.ᜁ.GetEnumerator();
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
							num = 3;
							continue;
						}
						spr\u24CC spr_u24CC = (spr\u24CC)enumerator.Current;
						spr_u24CC.ᜀ(arrayList);
						num = 1;
						continue;
					}
					case 2:
						goto IL_00AC;
					case 3:
						num = 2;
						continue;
					}
					IL_0087:
					num = 0;
					continue;
					goto IL_0087;
				}
				IL_00AC:;
			}
			finally
			{
				int num;
				IDisposable disposable;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00FD:
					disposable.Dispose();
					num = 0;
					break;
				default:
					if (false)
					{
					}
					goto IL_00DF;
				}
				for (;;)
				{
					IL_00CC:
					switch (num)
					{
					case 0:
						goto IL_010C;
					case 1:
						if (disposable != null)
						{
							num = 2;
							continue;
						}
						goto IL_010E;
					case 2:
						goto IL_00FB;
					}
					goto IL_00DF;
				}
				IL_00FB:
				goto IL_00FD;
				IL_010C:
				IL_010E:
				goto EndFinally_5;
				IL_00DF:
				disposable = enumerator as IDisposable;
				num = 1;
				goto IL_00CC;
				EndFinally_5:;
			}
			return arrayList;
		}
		}
	}

	// Token: 0x06003596 RID: 13718 RVA: 0x002B6F60 File Offset: 0x002B5F60
	public void ᜀ(spr\u2211 A_0)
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
		this.ᜀ[A_0.ᜁ()] = A_0;
	}

	// Token: 0x06003597 RID: 13719 RVA: 0x002B6FB4 File Offset: 0x002B5FB4
	public spr\u2211 ᜃ(int A_0)
	{
		spr\u2211 spr_u;
		for (;;)
		{
			spr_u = this.ᜂ(A_0);
			if (spr_u == null)
			{
				goto IL_003D;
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
		return spr_u;
		IL_003D:
		return this.ᜀ();
	}

	// Token: 0x06003598 RID: 13720 RVA: 0x002B7004 File Offset: 0x002B6004
	public spr\u2211 ᜁ(int A_0)
	{
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = this.ᜀ.Values.GetEnumerator();
			spr\u2211 spr_u;
			try
			{
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						spr\u2211 spr_u2;
						spr_u = spr_u2;
						num = 3;
						continue;
					}
					case 1:
						num = 6;
						continue;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 1;
							continue;
						}
						spr\u2211 spr_u2 = (spr\u2211)enumerator.Current;
						num = 4;
						continue;
					}
					case 3:
						goto IL_00B2;
					case 4:
					{
						spr\u2211 spr_u2;
						if (spr_u2.ᜃ() == A_0)
						{
							num = 0;
							continue;
						}
						break;
					}
					case 6:
						goto IL_00BD;
					}
					IL_0062:
					num = 2;
					continue;
					goto IL_0062;
				}
				IL_00B2:
				return spr_u;
				IL_00BD:
				goto IL_0021;
			}
			finally
			{
				int num;
				IDisposable disposable;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0119:
					disposable.Dispose();
					num = 0;
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					goto IL_00FB;
				}
				for (;;)
				{
					IL_00E8:
					switch (num)
					{
					case 0:
						goto IL_0128;
					case 1:
						goto IL_0117;
					case 2:
						if (disposable != null)
						{
							num = 1;
							continue;
						}
						goto IL_012A;
					}
					goto IL_00FB;
				}
				IL_0117:
				goto IL_0119;
				IL_0128:
				IL_012A:
				goto EndFinally_6;
				IL_00FB:
				disposable = enumerator as IDisposable;
				num = 2;
				goto IL_00E8;
				EndFinally_6:;
			}
			return spr_u;
			IL_0021:
			return this.ᜀ();
		}
		}
	}

	// Token: 0x06003599 RID: 13721 RVA: 0x002B7150 File Offset: 0x002B6150
	private spr\u2211 ᜀ()
	{
		int num = 18;
		spr\u2211 spr_u;
		for (;;)
		{
			spr_u = this.ᜂ;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return spr_u;
				case 1:
					if (spr_u != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_008D;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_0079;
					}
					break;
				case 3:
					if (spr_u != null)
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					spr_u = this.ᜂ(32);
					num2 = 1;
					continue;
				}
				break;
			}
		}
		return spr_u;
		IL_0079:
		if (false)
		{
		}
		return spr_u;
		IL_008D:
		throw new InvalidOperationException(PdfNamedAction.b("펏\uf391望\uf895\uf797\uee99벛\uf89d즟첡삣蚥즧誩쮫슭즯슱\udcb3隵\udeb7햹캻麽뒿\uaac1귃뗅\ue8c7꧉\ua4cb꿍ꋏ돑럓ꋕ뷗꣙ﳛ뷝迟蛡臣죥", num));
	}

	// Token: 0x04002907 RID: 10503
	private readonly Hashtable ᜀ = new Hashtable();

	// Token: 0x04002908 RID: 10504
	private readonly ArrayList ᜁ;

	// Token: 0x04002909 RID: 10505
	private spr\u2211 ᜂ;
}
