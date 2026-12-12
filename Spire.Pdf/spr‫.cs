using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;
using Spire.Pdf.IO;
using Spire.Pdf.Security;

// Token: 0x020009AA RID: 2474
internal class spr\u202B : IDisposable
{
	// Token: 0x06004C3B RID: 19515 RVA: 0x003D477C File Offset: 0x003D377C
	internal bool ᜐ()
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
		return this.ᜑ;
	}

	// Token: 0x06004C3C RID: 19516 RVA: 0x003D47C0 File Offset: 0x003D37C0
	internal void ᜀ(bool A_0)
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
		this.ᜑ = A_0;
	}

	// Token: 0x06004C3D RID: 19517 RVA: 0x003D4804 File Offset: 0x003D3804
	public spr\u1C3E ᜊ()
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜀ == null)
				{
					goto IL_00A6;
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
					num = 2;
					continue;
				}
				break;
			case 1:
				num = 0;
				continue;
			case 2:
				this.ᜁ = spr\u202B.ᜂ(this.ᜀ.ᜅ()) as spr\u1C3E;
				num = 3;
				continue;
			case 3:
				goto IL_0063;
			}
			IL_002E:
			if (this.ᜁ == null)
			{
				num = 1;
				continue;
			}
			break;
			goto IL_002E;
		}
		IL_0063:
		IL_00A6:
		return this.ᜁ;
	}

	// Token: 0x06004C3E RID: 19518 RVA: 0x003D48C0 File Offset: 0x003D38C0
	internal Stream ᜎ()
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
		return this.ᜀ.ᜇ();
	}

	// Token: 0x06004C3F RID: 19519 RVA: 0x003D4908 File Offset: 0x003D3908
	internal int ᜆ()
	{
		for (;;)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜀ(this.ᜉ() + 1);
					num = 1;
					continue;
				case 1:
					goto IL_0044;
				}
				if (this.ᜉ() != 0)
				{
					break;
				}
				num = 0;
			}
			IL_004E:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			break;
			IL_0044:
			if (true)
			{
			}
			goto IL_004E;
		}
		if (false)
		{
		}
		int num2;
		this.ᜀ((num2 = this.ᜉ()) + 1);
		return num2;
	}

	// Token: 0x06004C40 RID: 19520 RVA: 0x003D499C File Offset: 0x003D399C
	internal spr\u25FF ᜌ()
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

	// Token: 0x06004C41 RID: 19521 RVA: 0x003D49E0 File Offset: 0x003D39E0
	internal int ᜉ()
	{
		int num = 9;
		int num2 = 6;
		for (;;)
		{
			spr\u22BC spr_u22BC;
			switch (num2)
			{
			case 0:
				if (this.ᜀ != null)
				{
					num2 = 7;
					continue;
				}
				goto IL_006F;
			case 1:
			{
				spr\u23E2 spr_u23E;
				spr_u22BC = spr\u202B.ᜂ(spr_u23E) as spr\u22BC;
				goto IL_00F4;
			}
			case 2:
				goto IL_006F;
			case 3:
			{
				spr\u23E2 spr_u23E;
				if (spr_u23E != null)
				{
					num2 = 1;
					continue;
				}
				spr_u22BC = new spr\u22BC(0);
				num2 = 9;
				continue;
			}
			case 4:
				goto IL_00A3;
			case 5:
				goto IL_0101;
			case 7:
			{
				spr\u23E2 spr_u23E = this.ᜀ.ᜄ().ᜈ(PdfNamedAction.b("풆\ue088\uf18a\ue88c", num));
				num2 = 2;
				continue;
			}
			case 8:
			{
				spr\u23E2 spr_u23E = null;
				num2 = 0;
				continue;
			}
			case 9:
				if (true)
				{
				}
				goto IL_00A3;
			}
			if (this.ᜄ == 0)
			{
				num2 = 8;
				continue;
			}
			goto IL_0101;
			IL_006F:
			num2 = 3;
			continue;
			IL_00A3:
			this.ᜄ = spr_u22BC.ᜀ();
			num2 = 5;
			continue;
			IL_00F4:
			num2 = 4;
			continue;
			IL_0101:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00F4;
			default:
				goto IL_0117;
			}
		}
		IL_0117:
		if (false)
		{
		}
		return this.ᜄ;
	}

	// Token: 0x06004C42 RID: 19522 RVA: 0x003D4B1C File Offset: 0x003D3B1C
	internal void ᜀ(int A_0)
	{
		int num = 16;
		while (A_0 == 0)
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
				throw new ArgumentException(PdfNamedAction.b("\uda8d\uf88f\uf791뒓\ue095聯\uf699\ue99bﮝ肟송얣좥袧쒩쎫\udaad邯킱톳隵袷钹", num), PdfNamedAction.b("춍ﾏ\ue791望\ue295", num));
			}
		}
		this.ᜄ = A_0;
	}

	// Token: 0x06004C43 RID: 19523 RVA: 0x003D4B90 File Offset: 0x003D3B90
	internal PdfDocumentBase ᜍ()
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
		return this.ᜇ;
	}

	// Token: 0x06004C44 RID: 19524 RVA: 0x003D4BD4 File Offset: 0x003D3BD4
	internal void ᜂ(PdfDocumentBase A_0)
	{
		int num = 13;
		while (A_0 == null)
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
				throw new ArgumentNullException(PdfNamedAction.b("쾊\ue28c\uec8e\ue490ﺒ\uf094練\ued98", num));
			}
		}
		this.ᜇ = A_0;
		this.ᜐ = this.ᜇ.PdfObjects;
	}

	// Token: 0x06004C45 RID: 19525 RVA: 0x003D4C4C File Offset: 0x003D3C4C
	internal sprᦄ \u1712()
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
		return this.ᜐ;
	}

	// Token: 0x06004C46 RID: 19526 RVA: 0x003D4C90 File Offset: 0x003D3C90
	internal spr\u1C3E ᜋ()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜆ = ((this.ᜀ == null) ? new sprᩏ() : this.ᜀ.ᜄ());
				num = 1;
				continue;
			case 1:
				goto IL_0097;
			case 2:
				num = 0;
				continue;
			}
			if (this.ᜆ != null)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0099;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				num = 2;
				break;
			}
		}
		IL_0097:
		IL_0099:
		return this.ᜆ as spr\u1C3E;
	}

	// Token: 0x06004C47 RID: 19527 RVA: 0x003D4D44 File Offset: 0x003D3D44
	internal spr\u23B8 ᜅ()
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

	// Token: 0x06004C48 RID: 19528 RVA: 0x003D4D8C File Offset: 0x003D3D8C
	internal void ᜀ(spr\u23B8 A_0)
	{
		int num = 1;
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
				throw new ArgumentNullException(PdfNamedAction.b("㩾\uef80\ue082\uf784ﺆ麗ﾊ\ue28cﶎ", num));
			}
		}
		this.ᜀ.ᜀ(A_0.ᜡ());
	}

	// Token: 0x06004C49 RID: 19529 RVA: 0x003D4DFC File Offset: 0x003D3DFC
	private sprᦄ ᜃ()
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
		return this.ᜇ.PdfObjects;
	}

	// Token: 0x06004C4A RID: 19530 RVA: 0x003D4E44 File Offset: 0x003D3E44
	internal spr\u1C3E ᜇ()
	{
		int num = 16;
		if (true)
		{
		}
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0083;
			case 1:
				this.ᜑ = true;
				this.ᜏ = spr\u202B.ᜂ(this.ᜋ().ᜈ(PdfNamedAction.b("쮍ﺏ\uf191\ue693\uef95\ue897\uee99", num))) as spr\u1C3E;
				num2 = 0;
				continue;
			case 2:
				IL_0019:
				break;
			}
			if (this.ᜏ == null)
			{
				num2 = 1;
				continue;
			}
			IL_0083:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0019;
			default:
				goto IL_0099;
			}
		}
		IL_0099:
		if (false)
		{
		}
		this.ᜑ = false;
		return this.ᜏ;
	}

	// Token: 0x06004C4B RID: 19531 RVA: 0x003D4F00 File Offset: 0x003D3F00
	internal Dictionary<spr\u23E2, object> ᜈ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_004D;
			case 1:
				IL_0008:
				break;
			case 2:
				this.\u1712 = new Dictionary<spr\u23E2, object>();
				num = 0;
				continue;
			}
			if (this.\u1712 == null)
			{
				num = 2;
				continue;
			}
			IL_004D:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0008;
			default:
				goto IL_0063;
			}
		}
		IL_0063:
		if (true)
		{
		}
		if (false)
		{
		}
		return this.\u1712;
	}

	// Token: 0x06004C4C RID: 19532 RVA: 0x003D4F84 File Offset: 0x003D3F84
	internal void ᜀ(Dictionary<spr\u23E2, object> A_0)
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
		this.\u1712 = A_0;
	}

	// Token: 0x06004C4D RID: 19533 RVA: 0x003D4FC8 File Offset: 0x003D3FC8
	public spr\u202B(Stream A_0)
	{
		int num = 1;
		this.ᜃ = new Dictionary<long, spr\u202B.ᜁ>();
		this.ᜉ = new Stack<spr\u1A7C>();
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("౾\uf580\uf182\ue084\ue686\ue488", num));
		}
		this.ᜂ = A_0;
		this.ᜀ = new spr\u25FF(A_0, this);
	}

	// Token: 0x06004C4E RID: 19534 RVA: 0x003D5028 File Offset: 0x003D4028
	public spr\u202B()
	{
		this.ᜃ = new Dictionary<long, spr\u202B.ᜁ>();
		this.ᜉ = new Stack<spr\u1A7C>();
		base..ctor();
	}

	// Token: 0x06004C4F RID: 19535 RVA: 0x003D5054 File Offset: 0x003D4054
	internal spr\u202B(int A_0, spr\u1C3E A_1)
		: this()
	{
		this.ᜍ = A_0;
		this.ᜈ = true;
		this.ᜏ = A_1;
	}

	// Token: 0x06004C50 RID: 19536 RVA: 0x003D507C File Offset: 0x003D407C
	protected virtual void ᜑ()
	{
		try
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜁ(false);
		}
		finally
		{
			base.Finalize();
		}
		if (true)
		{
		}
	}

	// Token: 0x06004C51 RID: 19537 RVA: 0x003D50D8 File Offset: 0x003D40D8
	public static spr\u23E2 ᜂ(spr\u23E2 A_0)
	{
		for (;;)
		{
			IL_0038:
			spr\u1736 spr_u = A_0 as spr\u1736;
			int num = 2;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return A_0;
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
						A_0 = spr_u.ᜅ();
						num = 1;
						continue;
					case 1:
						return A_0;
					case 2:
						if (spr\u1736.ᜀ(spr_u, null))
						{
							num = 0;
							continue;
						}
						return A_0;
					}
					goto IL_0038;
				}
			}
		}
		return A_0;
	}

	// Token: 0x06004C52 RID: 19538 RVA: 0x003D515C File Offset: 0x003D415C
	public spr\u23E2 ᜄ(spr\u23E2 A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u23E2 spr_u23E;
			for (;;)
			{
				spr_u23E = A_0;
				int num = 21;
				for (;;)
				{
					spr\u23E2 spr_u23E2;
					switch (num)
					{
					case 0:
						goto IL_0247;
					case 1:
						goto IL_00A0;
					case 2:
						if (A_0 is spr\u1A7C)
						{
							num = 4;
							continue;
						}
						return spr_u23E;
					case 3:
						goto IL_00A0;
					case 4:
						this.ᜉ.Pop();
						num = 7;
						continue;
					case 5:
						if (A_0 is spr\u1A7C)
						{
							num = 9;
							continue;
						}
						goto IL_00A0;
					case 6:
					{
						sprᦄ sprᦄ;
						spr\u1A7C spr_u1A7C;
						int num2 = sprᦄ.ᜂ(spr_u1A7C);
						spr_u23E2 = sprᦄ.ᜂ(num2);
						if (true)
						{
						}
						num = 0;
						continue;
					}
					case 7:
						return spr_u23E;
					case 8:
						num = 11;
						continue;
					case 9:
					{
						spr\u1A7C spr_u1A7C = A_0 as spr\u1A7C;
						this.ᜉ.Push(A_0 as spr\u1A7C);
						spr_u23E2 = this.ᜀ.ᜀ(A_0);
						spr_u23E2 = this.ᜀ(spr_u23E2);
						sprᦄ sprᦄ = this.\u1712();
						num = 16;
						continue;
					}
					case 10:
						goto IL_0159;
					case 11:
					{
						sprᦄ sprᦄ;
						if (!sprᦄ.ᜁ(spr_u23E2))
						{
							num = 14;
							continue;
						}
						goto IL_0247;
					}
					case 12:
					{
						sprᵭ sprᵭ = spr_u23E as sprᵭ;
						this.ᜀ(sprᵭ);
						num = 10;
						continue;
					}
					case 13:
						if (!this.ᜍ().WasEncrypted)
						{
							goto IL_0159;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A0;
						default:
							if (false)
							{
							}
							num = 12;
							continue;
						}
						break;
					case 14:
						num = 17;
						continue;
					case 15:
						this.ᜁ(spr_u23E);
						num = 1;
						continue;
					case 16:
						if (spr_u23E2 != null)
						{
							num = 8;
							continue;
						}
						goto IL_0247;
					case 17:
					{
						sprᦄ sprᦄ;
						spr\u1A7C spr_u1A7C;
						if (sprᦄ.ᜁ(spr_u1A7C))
						{
							num = 6;
							continue;
						}
						sprᦄ.ᜀ(spr_u23E2, spr_u1A7C);
						num = 18;
						continue;
					}
					case 18:
						goto IL_0247;
					case 19:
						if (this.ᜍ().WasEncrypted)
						{
							num = 15;
							continue;
						}
						goto IL_00A0;
					case 20:
						spr_u23E = (A_0 as spr\u1736).ᜅ();
						num = 3;
						continue;
					case 21:
						if (A_0 is spr\u1736)
						{
							num = 20;
							continue;
						}
						num = 5;
						continue;
					}
					break;
					IL_00A0:
					num = 13;
					continue;
					IL_0159:
					num = 2;
					continue;
					IL_0247:
					spr_u23E = spr_u23E2;
					num = 19;
				}
			}
			return spr_u23E;
		}
		}
	}

	// Token: 0x06004C53 RID: 19539 RVA: 0x003D5428 File Offset: 0x003D4428
	private void ᜀ(sprᵭ A_0)
	{
		int num = 9;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 2;
				continue;
			case 1:
				return;
			case 2:
				if (A_0 != null)
				{
					num = 3;
					continue;
				}
				return;
			case 3:
				goto IL_00E4;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E4;
				default:
					if (false)
					{
					}
					num = 7;
					continue;
				}
				break;
			case 5:
				if (this.ᜅ() != null)
				{
					num = 10;
					continue;
				}
				return;
			case 6:
				num = 5;
				continue;
			case 7:
				if (this.ᜉ.Count > 0)
				{
					num = 6;
					continue;
				}
				return;
			case 8:
				if (!A_0.ᜁ())
				{
					if (true)
					{
					}
					num = 4;
					continue;
				}
				return;
			case 10:
			{
				spr\u23B8 spr_u23B = this.ᜅ();
				long num2 = this.ᜉ.Peek().ᜀ;
				A_0.ᜀ(spr_u23B, num2);
				num = 1;
				continue;
			}
			}
			if (this.ᜍ().WasEncrypted)
			{
				num = 0;
				continue;
			}
			break;
			IL_00E4:
			num = 8;
		}
	}

	// Token: 0x06004C54 RID: 19540 RVA: 0x003D556C File Offset: 0x003D456C
	private void ᜁ(spr\u23E2 A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u1C3E spr_u1C3E;
			IEnumerator enumerator2;
			for (;;)
			{
				spr_u1C3E = A_0 as spr\u1C3E;
				spr\u2077 spr_u = A_0 as spr\u2077;
				int num = 8;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						try
						{
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									num = 3;
									continue;
								case 3:
									goto IL_00DB;
								case 4:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									spr\u23E2 spr_u23E = (spr\u23E2)enumerator.Current;
									this.ᜁ(spr_u23E);
									num = 1;
									continue;
								}
								}
								IL_0096:
								num = 4;
								continue;
								goto IL_0096;
							}
							IL_00DB:
							return;
						}
						finally
						{
							for (;;)
							{
								IL_0111:
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num = 1;
								for (;;)
								{
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0144;
									default:
										if (false)
										{
										}
										switch (num)
										{
										case 0:
											goto IL_0142;
										case 1:
											if (disposable != null)
											{
												num = 2;
												continue;
											}
											goto IL_0144;
										case 2:
											disposable.Dispose();
											num = 0;
											continue;
										}
										goto IL_0111;
									}
								}
							}
							IL_0142:
							IL_0144:;
						}
						goto IL_0145;
					case 1:
					{
						IEnumerator enumerator = spr_u.ᜀ();
						num = 0;
						continue;
					}
					case 2:
						return;
					case 3:
						if (spr_u != null)
						{
							num = 1;
							continue;
						}
						this.ᜀ(A_0 as sprᵭ);
						num = 2;
						continue;
					case 4:
						enumerator2 = spr_u1C3E.\u1716().GetEnumerator();
						num = 5;
						continue;
					case 5:
						goto IL_017B;
					case 6:
						if (!spr_u1C3E.ᜑ())
						{
							num = 4;
							continue;
						}
						goto IL_0145;
					case 7:
						num = 6;
						continue;
					case 8:
						if (spr_u1C3E != null)
						{
							num = 7;
							continue;
						}
						goto IL_0145;
					}
					break;
					IL_0145:
					num = 3;
				}
			}
			IL_017B:
			try
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 3;
						continue;
					case 1:
					{
						if (!enumerator2.MoveNext())
						{
							num = 0;
							continue;
						}
						spr\u23E2 spr_u23E2 = (spr\u23E2)enumerator2.Current;
						this.ᜁ(spr_u23E2);
						num = 4;
						continue;
					}
					case 3:
						goto IL_0242;
					}
					IL_021C:
					num = 1;
					continue;
					goto IL_021C;
				}
				IL_0242:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable2 = enumerator2 as IDisposable;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							disposable2.Dispose();
							num = 2;
							continue;
						case 1:
							if (disposable2 != null)
							{
								num = 0;
								continue;
							}
							goto IL_028C;
						case 2:
							goto IL_028A;
						}
						break;
					}
				}
				IL_028A:
				IL_028C:;
			}
			this.ᜀ(spr_u1C3E as sprᵭ);
			return;
		}
		}
	}

	// Token: 0x06004C55 RID: 19541 RVA: 0x003D583C File Offset: 0x003D483C
	public byte[] ᜅ(spr\u23E2 A_0)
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
				if (false)
				{
				}
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("ﺌﮎ\ue390\uf692\uf494殺쮘ﺚﮜ", num));
			}
		}
		return this.ᜀ.ᜁ(A_0);
	}

	// Token: 0x06004C56 RID: 19542 RVA: 0x003D58A8 File Offset: 0x003D48A8
	public void ᜀ(long A_0, spr\u1A7C A_1)
	{
		int num = 4;
		if (spr\u1A7C.ᜁ(A_1, null))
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
				throw new ArgumentNullException(PdfNamedAction.b("\uf081\ue183\ue085\ued87\uf889\ue98b\ue08d\uf38f\uf791", num));
			}
		}
		if (true)
		{
		}
		this.ᜃ[A_1.ᜀ] = new spr\u202B.ᜁ(A_0, A_1);
		this.ᜊ = Math.Max(this.ᜊ, (long)A_1.ᜁ);
	}

	// Token: 0x06004C57 RID: 19543 RVA: 0x003D593C File Offset: 0x003D493C
	public void ᜀ(sprᦓ A_0, spr\u1A7C A_1)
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
		this.ᜃ[A_1.ᜀ] = new spr\u202B.ᜁ(this, A_0, A_1);
		this.ᜊ = Math.Max(this.ᜊ, (long)A_0.\u1712());
	}

	// Token: 0x06004C58 RID: 19544 RVA: 0x003D59A8 File Offset: 0x003D49A8
	public void ᜀ(long A_0, spr\u1A7C A_1, bool A_2)
	{
		int num = 4;
		if (spr\u1A7C.ᜁ(A_1, null))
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
				throw new ArgumentNullException(PdfNamedAction.b("\uf081\ue183\ue085\ued87\uf889\ue98b\ue08d\uf38f\uf791", num));
			}
		}
		this.ᜃ[A_1.ᜀ] = new spr\u202B.ᜁ(A_0, A_1, A_2);
		this.ᜊ = Math.Max(this.ᜊ, (long)A_1.ᜁ);
	}

	// Token: 0x06004C59 RID: 19545 RVA: 0x003D5A3C File Offset: 0x003D4A3C
	public void ᜅ(spr\u256B A_0)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 29;
			for (;;)
			{
				PdfSecurity security;
				long num3;
				bool flag;
				long num4;
				long num5;
				long num6;
				int num7;
				switch (num2)
				{
				case 0:
					if (security.Encryptor.\u171C())
					{
						num2 = 27;
						continue;
					}
					goto IL_0484;
				case 1:
					goto IL_02EA;
				case 2:
					if (security.Encryptor.\u1712().Length == 0)
					{
						num2 = 47;
						continue;
					}
					goto IL_02EA;
				case 3:
					goto IL_04EE;
				case 4:
					num2 = 28;
					continue;
				case 5:
					num2 = 39;
					continue;
				case 6:
					if (!this.ᜈ)
					{
						num2 = 43;
						continue;
					}
					num2 = 35;
					continue;
				case 7:
					num2 = 49;
					continue;
				case 8:
					num2 = 41;
					continue;
				case 9:
					if (security.Encryptor.\u1712().Length == 0)
					{
						num2 = 17;
						continue;
					}
					goto IL_0484;
				case 10:
					if (this.ᜇ.FileStructure.CrossReferenceType == PdfCrossReferenceType.CrossReferenceTable)
					{
						num2 = 7;
						continue;
					}
					goto IL_0484;
				case 11:
					if (this.ᜀ(A_0.ᜆ()))
					{
						num2 = 36;
						continue;
					}
					A_0.ᜀ(PdfNamedAction.b("\uf58cﶎ\uf490\uf592", num));
					A_0.ᜀ(PdfNamedAction.b("肌薎", num));
					this.ᜁ(A_0);
					this.ᜀ(A_0, (long)this.ᜉ(), num3);
					num2 = 21;
					continue;
				case 12:
					if (this.ᜇ.FileStructure.CrossReferenceType == PdfCrossReferenceType.CrossReferenceTable)
					{
						num2 = 8;
						continue;
					}
					goto IL_02EA;
				case 13:
					return;
				case 14:
					if (security.Encryptor.\u171B().Length == 0)
					{
						num2 = 16;
						continue;
					}
					goto IL_0484;
				case 15:
					num2 = 0;
					continue;
				case 16:
					num2 = 9;
					continue;
				case 17:
					security.Enabled = flag;
					num2 = 46;
					continue;
				case 18:
					if (this.ᜎ != null)
					{
						num2 = 33;
						continue;
					}
					goto IL_04EE;
				case 19:
					goto IL_01CC;
				case 20:
					if (security.Encryptor.\u171B().Length == 0)
					{
						num2 = 25;
						continue;
					}
					goto IL_02EA;
				case 21:
					goto IL_020C;
				case 22:
					goto IL_0122;
				case 23:
					goto IL_0357;
				case 24:
					num2 = 14;
					continue;
				case 25:
					num2 = 2;
					continue;
				case 26:
					num2 = 54;
					continue;
				case 27:
					num2 = 37;
					continue;
				case 28:
					num4 = this.ᜀ.ᜁ();
					goto IL_040E;
				case 30:
					this.ᜃ.Clear();
					num2 = 23;
					continue;
				case 31:
					goto IL_059B;
				case 32:
					num2 = 38;
					continue;
				case 33:
					this.ᜎ.Clear();
					num2 = 3;
					continue;
				case 34:
					num5 = num3;
					goto IL_0670;
				case 35:
					num5 = 0L;
					goto IL_0670;
				case 36:
				{
					spr\u1A7C spr_u1A7C;
					sprᩏ sprᩏ = this.ᜀ(num3, num6, out spr_u1A7C);
					sprᩏ.ᜄ();
					this.ᜀ(sprᩏ, spr_u1A7C, A_0);
					num2 = 51;
					continue;
				}
				case 37:
					if (this.ᜇ is PdfNewDocument)
					{
						num2 = 24;
						continue;
					}
					goto IL_0484;
				case 38:
					if (security.Enabled)
					{
						num2 = 26;
						continue;
					}
					goto IL_02EA;
				case 39:
					if (security.Enabled)
					{
						num2 = 15;
						continue;
					}
					goto IL_0484;
				case 40:
					goto IL_02BB;
				case 41:
					if (security != null)
					{
						num2 = 32;
						continue;
					}
					goto IL_02EA;
				case 42:
					A_0.ᜁ(A_0.ᜅ());
					num2 = 19;
					continue;
				case 43:
					num2 = 34;
					continue;
				case 44:
					if (this.ᜀ != null)
					{
						num2 = 4;
						continue;
					}
					num2 = 56;
					continue;
				case 45:
					if (this.ᜇ is PdfNewDocument)
					{
						num2 = 31;
						continue;
					}
					goto IL_02EA;
				case 46:
					goto IL_0484;
				case 47:
					flag = security.Enabled;
					security.Enabled = false;
					num2 = 1;
					continue;
				case 48:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_059B;
					default:
						if (false)
						{
						}
						if (this.ᜃ != null)
						{
							num2 = 30;
							continue;
						}
						goto IL_0357;
					}
					break;
				case 49:
					if (security != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0484;
				case 50:
					if (A_0.ᜂ().CanSeek)
					{
						num2 = 42;
						continue;
					}
					goto IL_01CC;
				case 51:
					goto IL_020C;
				case 52:
					goto IL_02BB;
				case 53:
					if (true)
					{
					}
					num2 = 45;
					continue;
				case 54:
					if (security.Encryptor.\u171C())
					{
						num2 = 53;
						continue;
					}
					goto IL_02EA;
				case 55:
				{
					if (num7 >= this.ᜃ().ᜀ())
					{
						num2 = 13;
						continue;
					}
					sprᦄ.ᜀ ᜀ = this.ᜃ().ᜀ(num7);
					ᜀ.ᜂ().ᜀ(false);
					num7++;
					num2 = 40;
					continue;
				}
				case 56:
					num4 = 0L;
					goto IL_040E;
				}
				if (A_0 == null)
				{
					num2 = 22;
					continue;
				}
				this.ᜀ(A_0);
				flag = false;
				security = this.ᜇ.Security;
				this.ᜌ = null;
				num2 = 18;
				continue;
				IL_01CC:
				num6 = A_0.ᜄ();
				this.ᜀ(0L, new spr\u1A7C(0L, -1), true);
				num2 = 44;
				continue;
				IL_020C:
				this.ᜀ(A_0, num6);
				int num8;
				this.ᜀ(num8);
				num7 = 0;
				num2 = 52;
				continue;
				IL_02BB:
				num2 = 55;
				continue;
				IL_02EA:
				this.ᜄ(A_0);
				num2 = 10;
				continue;
				IL_0357:
				this.ᜂ();
				num2 = 12;
				continue;
				IL_040E:
				num3 = num4;
				num2 = 6;
				continue;
				IL_0484:
				num8 = this.ᜉ();
				this.ᜃ(A_0);
				num2 = 50;
				continue;
				IL_04EE:
				this.ᜋ = null;
				num2 = 48;
				continue;
				IL_059B:
				num2 = 20;
				continue;
				IL_0670:
				num3 = num5;
				num2 = 11;
			}
			IL_0122:
			throw new ArgumentNullException(PdfNamedAction.b("戴ﶎ\uf890\ue792\uf094\ue596", num));
		}
		}
	}

	// Token: 0x06004C5A RID: 19546 RVA: 0x003D614C File Offset: 0x003D514C
	internal spr\u1A7C ᜃ(spr\u23E2 A_0)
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
		bool flag;
		return this.ᜀ(A_0, out flag);
	}

	// Token: 0x06004C5B RID: 19547 RVA: 0x003D6190 File Offset: 0x003D5190
	internal spr\u1A7C ᜀ(spr\u23E2 A_0, out bool A_1)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			spr\u1A7C spr_u1A7C;
			for (;;)
			{
				flag = false;
				int num = 25;
				for (;;)
				{
					long num2;
					long num4;
					switch (num)
					{
					case 0:
						if (this.ᜐ.ᜀ() > A_0.ᜂ() - 1)
						{
							num = 20;
							continue;
						}
						goto IL_0550;
					case 1:
						num = 17;
						continue;
					case 2:
						num = 44;
						continue;
					case 3:
						num = 11;
						continue;
					case 4:
						goto IL_0467;
					case 5:
						goto IL_0550;
					case 6:
						if (A_0 is sprℓ)
						{
							num = 49;
							continue;
						}
						goto IL_0258;
					case 7:
						if (true)
						{
						}
						A_0 = (A_0 as spr\u1736).ᜅ();
						num = 23;
						continue;
					case 8:
					{
						int num3;
						num2 = (long)num3;
						goto IL_0473;
					}
					case 9:
						goto IL_0421;
					case 10:
					{
						this.ᜍ().PdfObjects.ᜃ(A_0);
						bool flag2;
						this.ᜍ().PdfObjects.ᜀ(A_0, spr_u1A7C, out flag2);
						num = 21;
						continue;
					}
					case 11:
					{
						if (this.ᜍ <= 0)
						{
							num = 36;
							continue;
						}
						int num3 = this.ᜍ++;
						num = 8;
						continue;
					}
					case 12:
						goto IL_045B;
					case 13:
						goto IL_02CF;
					case 14:
						goto IL_0136;
					case 15:
						goto IL_0136;
					case 16:
					{
						if (this.ᜐ.ᜀ(A_0.ᜂ() - 1).Equals(A_0))
						{
							num = 51;
							continue;
						}
						bool flag3;
						spr_u1A7C = this.ᜍ().PdfObjects.ᜀ(A_0, out flag3);
						num = 5;
						continue;
					}
					case 17:
						if (this.ᜐ.ᜀ() <= 0)
						{
							goto IL_0550;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_045B;
						default:
							if (false)
							{
							}
							num = 48;
							continue;
						}
						break;
					case 18:
						goto IL_03A5;
					case 19:
						goto IL_010F;
					case 20:
						num = 16;
						continue;
					case 21:
						goto IL_062D;
					case 22:
						if (num4 <= 0L)
						{
							num = 31;
							continue;
						}
						goto IL_02CF;
					case 23:
						goto IL_0605;
					case 24:
					{
						bool flag3;
						if (flag3)
						{
							num = 10;
							continue;
						}
						bool flag2;
						this.ᜍ().PdfObjects.ᜀ(A_0, spr_u1A7C, out flag2);
						num = 29;
						continue;
					}
					case 25:
						if (A_0 is sprᦓ)
						{
							num = 19;
							continue;
						}
						num = 37;
						continue;
					case 26:
						if (this.ᜈ)
						{
							num = 40;
							continue;
						}
						goto IL_03A5;
					case 27:
					{
						if (A_0.ᜁ())
						{
							num = 1;
							continue;
						}
						bool flag3;
						spr_u1A7C = this.ᜍ().PdfObjects.ᜀ(A_0, out flag3);
						num = 30;
						continue;
					}
					case 28:
						num2 = (long)this.ᜍ().PdfObjects.ᜀ();
						goto IL_0473;
					case 29:
						goto IL_062D;
					case 30:
						goto IL_0550;
					case 31:
						num4 = 1L;
						this.ᜍ = 2;
						num = 13;
						continue;
					case 32:
						goto IL_0421;
					case 33:
						goto IL_0550;
					case 34:
						if (spr\u1A7C.ᜁ(spr_u1A7C, null))
						{
							num = 50;
							continue;
						}
						goto IL_045B;
					case 35:
					{
						if (spr\u1A7C.ᜁ(spr_u1A7C, null))
						{
							num = 2;
							continue;
						}
						bool flag3 = false;
						num = 45;
						continue;
					}
					case 36:
						num = 28;
						continue;
					case 37:
						if (A_0 is spr\u1736)
						{
							num = 7;
							continue;
						}
						goto IL_0605;
					case 38:
						if (spr\u1A7C.ᜁ(spr_u1A7C, null))
						{
							num = 3;
							continue;
						}
						goto IL_0421;
					case 39:
					{
						bool flag3 = false;
						num = 14;
						continue;
					}
					case 40:
						num = 38;
						continue;
					case 41:
						this.ᜍ().PdfObjects.ᜀ(A_0, spr_u1A7C);
						num = 32;
						continue;
					case 42:
						goto IL_0258;
					case 43:
					{
						bool flag3;
						if (flag3)
						{
							num = 41;
							continue;
						}
						bool flag4;
						this.ᜍ().PdfObjects.ᜀ(A_0, spr_u1A7C, out flag4);
						num = 9;
						continue;
					}
					case 44:
					{
						if (A_0.ᜀ() == PrimitiveStatus.Referenced)
						{
							num = 39;
							continue;
						}
						bool flag3 = true;
						num = 15;
						continue;
					}
					case 45:
						goto IL_0136;
					case 46:
						num = 0;
						continue;
					case 47:
						if (A_0.ᜂ() > 0)
						{
							num = 46;
							continue;
						}
						goto IL_0550;
					case 48:
						num = 47;
						continue;
					case 49:
						A_0 = (A_0 as sprℓ).ᜀ();
						num = 42;
						continue;
					case 50:
						spr_u1A7C = new spr\u1A7C((long)this.ᜆ(), 0);
						num = 24;
						continue;
					case 51:
						spr_u1A7C = this.ᜍ().PdfObjects.ᜁ(A_0.ᜂ() - 1);
						num = 33;
						continue;
					}
					break;
					IL_0136:
					num = 26;
					continue;
					IL_0258:
					spr_u1A7C = null;
					num = 27;
					continue;
					IL_02CF:
					spr_u1A7C = new spr\u1A7C(num4, 0);
					num = 43;
					continue;
					IL_03A5:
					num = 34;
					continue;
					IL_0421:
					spr_u1A7C = this.ᜀ(spr_u1A7C);
					num = 18;
					continue;
					IL_045B:
					num = 4;
					continue;
					IL_0473:
					num4 = num2;
					num = 22;
					continue;
					IL_0550:
					num = 35;
					continue;
					IL_0605:
					num = 6;
					continue;
					IL_062D:
					A_0.ᜀ((int)spr_u1A7C.ᜀ);
					A_0.ᜀ(PrimitiveStatus.None);
					flag = true;
					num = 12;
				}
			}
			IL_010F:
			spr\u1A7C spr_u1A7C2 = this.ᜀ(A_0 as sprᦓ);
			A_1 = flag;
			return spr_u1A7C2;
			IL_0467:
			A_1 = flag || this.ᜈ;
			return spr_u1A7C;
		}
		}
	}

	// Token: 0x06004C5C RID: 19548 RVA: 0x003D67F4 File Offset: 0x003D57F4
	internal void ᜏ()
	{
		int num = 18;
		if (true)
		{
		}
		for (;;)
		{
			this.ᜀ.ᜄ().ᜇ(PdfNamedAction.b("쎏ﮑ\uee93\uf395", num));
			this.ᜀ.ᜄ().ᜇ(PdfNamedAction.b("삏\ue091\uf193\ue095", num));
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.ᜄ <= 0)
					{
						goto IL_00BE;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BE;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 1:
					goto IL_00BC;
				case 2:
					this.ᜍ = this.ᜄ;
					num2 = 1;
					continue;
				}
				break;
			}
		}
		IL_00BC:
		IL_00BE:
		this.ᜄ = 0;
		this.ᜈ = true;
	}

	// Token: 0x06004C5D RID: 19549 RVA: 0x003D68D0 File Offset: 0x003D58D0
	private void ᜂ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0034;
		}
		if (false)
		{
		}
		switch (0)
		{
		default:
		{
			IL_0034:
			IEnumerator enumerator = this.ᜋ().\u1716().GetEnumerator();
			try
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						spr\u1736 spr_u;
						if (spr\u1736.ᜀ(spr_u, null))
						{
							num = 7;
							continue;
						}
						break;
					}
					case 1:
						num = 2;
						continue;
					case 2:
						goto IL_0135;
					case 5:
					{
						spr\u1736 spr_u;
						if (!this.ᜍ().PdfObjects.ᜁ(spr_u.ᜅ()))
						{
							num = 6;
							continue;
						}
						break;
					}
					case 6:
					{
						spr\u1736 spr_u;
						this.ᜍ().PdfObjects.ᜃ(spr_u.ᜅ());
						num = 4;
						continue;
					}
					case 7:
						num = 5;
						continue;
					case 8:
					{
						if (!enumerator.MoveNext())
						{
							num = 1;
							continue;
						}
						spr\u23E2 spr_u23E = (spr\u23E2)enumerator.Current;
						spr\u1736 spr_u = spr_u23E as spr\u1736;
						if (true)
						{
						}
						num = 0;
						continue;
					}
					}
					IL_00B7:
					num = 8;
					continue;
					goto IL_00B7;
				}
				IL_0135:;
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
							goto IL_0179;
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
							goto IL_017B;
						}
						break;
					}
				}
				IL_0179:
				IL_017B:;
			}
			return;
		}
		}
	}

	// Token: 0x06004C5E RID: 19550 RVA: 0x003D6A6C File Offset: 0x003D5A6C
	private spr\u23E2 ᜀ(spr\u23E2 A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (0)
			{
			default:
			{
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 >= 0)
						{
							num2 = 1;
							continue;
						}
						return A_0;
					}
					case 1:
					{
						int num3;
						sprᦄ sprᦄ;
						sprᦄ.ᜀ(num3, A_0);
						num2 = 3;
						continue;
					}
					case 2:
					{
						spr\u1C3E spr_u1C3E;
						spr\u23E2 spr_u23E = spr_u1C3E.ᜈ(PdfNamedAction.b("⩽勵\uf281\ue183", num));
						spr\u2017 spr_u = this.ᜄ(spr_u23E) as spr\u2017;
						num2 = 11;
						continue;
					}
					case 3:
						goto IL_0160;
					case 4:
					{
						spr\u1C3E spr_u1C3E;
						PdfPageBase pdfPageBase = (this.ᜍ() as spr\u2586).Pages.ᜄ(spr_u1C3E);
						A_0 = ((sprℓ)pdfPageBase).ᜀ();
						sprᦄ sprᦄ = this.ᜍ().PdfObjects;
						int num3 = sprᦄ.ᜂ(spr_u1C3E);
						num2 = 0;
						continue;
					}
					case 5:
					{
						spr\u1C3E spr_u1C3E;
						if (!spr_u1C3E.ᜆ(PdfNamedAction.b("㕽\ue97f\ue681\uf783", num)))
						{
							num2 = 4;
							continue;
						}
						return A_0;
					}
					case 6:
						num2 = 5;
						continue;
					case 7:
						goto IL_0079;
					case 8:
						if (true)
						{
						}
						num2 = 10;
						continue;
					case 10:
						if (!(A_0 is PdfNewPage))
						{
							num2 = 14;
							continue;
						}
						return A_0;
					case 11:
					{
						spr\u2017 spr_u;
						if (spr_u.ᜅ() == PdfNamedAction.b("\u2e7d\ue17f\ue581\ue183", num))
						{
							num2 = 6;
							continue;
						}
						return A_0;
					}
					case 12:
					{
						spr\u1C3E spr_u1C3E;
						if (spr_u1C3E != null)
						{
							num2 = 8;
							continue;
						}
						return A_0;
					}
					case 13:
					{
						spr\u1C3E spr_u1C3E;
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("⩽勵\uf281\ue183", num)))
						{
							num2 = 2;
							continue;
						}
						return A_0;
					}
					case 14:
						num2 = 13;
						continue;
					}
					if (A_0 is PdfPageWidget)
					{
						num2 = 7;
					}
					else
					{
						spr\u1C3E spr_u1C3E = A_0 as spr\u1C3E;
						num2 = 12;
					}
				}
				IL_0079:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_017B;
				}
				break;
			}
			}
		}
		IL_0160:
		return A_0;
		IL_017B:
		if (false)
		{
		}
		return A_0;
	}

	// Token: 0x06004C5F RID: 19551 RVA: 0x003D6CB0 File Offset: 0x003D5CB0
	private sprᩏ ᜀ(long A_0, long A_1, out spr\u1A7C A_2)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			sprᩏ sprᩏ;
			for (;;)
			{
				sprᩏ = this.ᜋ() as sprᩏ;
				int num2 = 0;
				for (;;)
				{
					MemoryStream memoryStream;
					long num4;
					spr\u2077 spr_u;
					int[] array;
					switch (num2)
					{
					case 0:
						if (sprᩏ == null)
						{
							num2 = 10;
							continue;
						}
						sprᩏ.ᜇ(PdfNamedAction.b("쮌\ue68e\ufd90\ue792\uf094\ue596", num));
						sprᩏ.ᜇ(PdfNamedAction.b("즌\uea8e\uf290ﲒ\uf194\uf296즘漢\uef9c\uf29e튠", num));
						num2 = 4;
						continue;
					case 1:
						try
						{
							BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
							try
							{
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 1:
										binaryWriter.Flush();
										sprᩏ.ᜁ(memoryStream.ToArray());
										num2 = 2;
										continue;
									case 2:
										goto IL_04B7;
									case 3:
									{
										long num3;
										if ((num3 = this.ᜀ(ref num4)) <= 0L)
										{
											num2 = 1;
											continue;
										}
										spr_u.ᜃ(new spr\u22BC(num4));
										spr_u.ᜃ(new spr\u22BC(num3));
										this.ᜀ(binaryWriter, num4, num3, array);
										num4 += num3;
										num2 = 4;
										continue;
									}
									}
									IL_0475:
									num2 = 3;
									continue;
									goto IL_0475;
								}
								IL_04B7:;
							}
							finally
							{
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 1:
										((IDisposable)binaryWriter).Dispose();
										num2 = 2;
										continue;
									case 2:
										goto IL_04F6;
									}
									if (binaryWriter == null)
									{
										break;
									}
									num2 = 1;
								}
								IL_04F6:;
							}
							goto IL_00DF;
						}
						finally
						{
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									goto IL_053B;
								case 2:
									((IDisposable)memoryStream).Dispose();
									num2 = 1;
									continue;
								}
								if (memoryStream == null)
								{
									break;
								}
								num2 = 2;
							}
							IL_053B:;
						}
						goto IL_053E;
						IL_00DF:
						sprᩏ.ᜀ(PdfNamedAction.b("쒌\ue18e\uf590\uf692\ued94", num), spr_u);
						sprᩏ.ᜀ(PdfNamedAction.b("\ude8c\ue68e\ueb90\uf692", num), new spr\u22BC(this.ᜉ()));
						num2 = 9;
						continue;
					case 2:
						try
						{
							num2 = 5;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									spr\u2017 spr_u2;
									if (spr_u2.ᜅ() != PdfNamedAction.b("즌\uea8e\uf290ﲒ\uf194\uf296즘漢\uef9c\uf29e튠", num))
									{
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_02CD;
										default:
											if (false)
											{
											}
											num2 = 10;
											continue;
										}
									}
									break;
								}
								case 1:
								{
									spr\u2017 spr_u2;
									spr\u1C3E spr_u1C3E;
									sprᩏ.ᜀ(spr_u2, spr_u1C3E.ᜀ(spr_u2));
									num2 = 4;
									continue;
								}
								case 2:
									num2 = 0;
									continue;
								case 3:
								{
									bool flag;
									if (!flag)
									{
										num2 = 2;
										continue;
									}
									break;
								}
								case 6:
								{
									spr\u2017 spr_u2;
									if (spr_u2.ᜅ() != PdfNamedAction.b("쮌\ue68e\ufd90\ue792\uf094\ue596", num))
									{
										num2 = 1;
										continue;
									}
									break;
								}
								case 7:
									goto IL_02DB;
								case 8:
									goto IL_02CD;
								case 9:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 8;
										continue;
									}
									spr\u2017 spr_u2 = (spr\u2017)enumerator.Current;
									bool flag = sprᩏ.ᜁ(spr_u2);
									num2 = 3;
									continue;
								}
								case 10:
									num2 = 6;
									continue;
								}
								IL_02A9:
								num2 = 9;
								continue;
								goto IL_02A9;
								IL_02CD:
								num2 = 7;
							}
							IL_02DB:
							goto IL_053E;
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
										goto IL_0326;
									case 1:
										if (disposable != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_0328;
									case 2:
										disposable.Dispose();
										num2 = 0;
										continue;
									}
									break;
								}
							}
							IL_0326:
							IL_0328:;
						}
						goto IL_0329;
					case 3:
						goto IL_0369;
					case 4:
						if (true)
						{
						}
						goto IL_0369;
					case 5:
						sprᩏ.ᜀ(PdfNamedAction.b("\udd8cﶎ\uf490\ue592", num), new spr\u22BC(A_0));
						num2 = 7;
						continue;
					case 6:
					{
						spr\u1C3E spr_u1C3E = this.ᜀ.ᜄ();
						IEnumerator enumerator = spr_u1C3E.\u1715().GetEnumerator();
						num2 = 2;
						continue;
					}
					case 7:
						goto IL_0075;
					case 8:
						if (this.ᜀ != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_053E;
					case 9:
						if (A_0 != 0L)
						{
							num2 = 5;
							continue;
						}
						goto IL_0075;
					case 10:
						goto IL_0329;
					}
					break;
					IL_0075:
					sprᩏ.ᜀ(PdfNamedAction.b("\ud98c\uf68e\ue190\uf692", num), new spr\u2017(PdfNamedAction.b("햌\udd8e\uf490\uf592", num)));
					sprᩏ.ᜀ(PdfNamedAction.b("\uda8c", num), new spr\u2077(array));
					num2 = 8;
					continue;
					IL_0329:
					sprᩏ = new sprᩏ();
					num2 = 3;
					continue;
					IL_0369:
					spr_u = new spr\u2077();
					A_2 = new spr\u1A7C((long)this.ᜆ(), 0);
					this.ᜀ(A_1, A_2);
					num4 = 0L;
					array = new int[] { 1, 8, 1 };
					array[1] = Math.Max(this.ᜀ((ulong)A_1), this.ᜀ((ulong)((long)this.ᜉ())));
					array[2] = this.ᜀ((ulong)this.ᜊ);
					memoryStream = new MemoryStream(100);
					num2 = 1;
				}
			}
			IL_053E:
			this.ᜀ(sprᩏ);
			sprᩏ.ᜃ(false);
			return sprᩏ;
		}
		}
	}

	// Token: 0x06004C60 RID: 19552 RVA: 0x003D7258 File Offset: 0x003D6258
	private int ᜀ(ulong A_0)
	{
		int num;
		for (;;)
		{
			for (;;)
			{
				num = 0;
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 2;
						continue;
					case 1:
						return num;
					case 2:
						if (A_0 >= 255UL)
						{
							num = 2;
							num2 = 8;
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
							num2 = 7;
							continue;
						}
						break;
					case 3:
						num = 3;
						num2 = 4;
						continue;
					case 4:
						return num;
					case 5:
						if (true)
						{
						}
						num2 = 11;
						continue;
					case 6:
						if (A_0 < 16777215UL)
						{
							num2 = 3;
							continue;
						}
						num = 4;
						num2 = 1;
						continue;
					case 7:
						num = 1;
						num2 = 10;
						continue;
					case 8:
						return num;
					case 9:
						if (A_0 < (ulong)(-1))
						{
							num2 = 5;
							continue;
						}
						num = 8;
						num2 = 12;
						continue;
					case 10:
						return num;
					case 11:
						if (A_0 < 65535UL)
						{
							num2 = 0;
							continue;
						}
						num2 = 6;
						continue;
					case 12:
						return num;
					}
					break;
				}
			}
		}
		return num;
	}

	// Token: 0x06004C61 RID: 19553 RVA: 0x003D73A0 File Offset: 0x003D63A0
	private void ᜀ(BinaryWriter A_0, long A_1, long A_2, int[] A_3)
	{
		int num = 3;
		for (;;)
		{
			long num2 = A_1;
			int num3 = 0;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_0098;
				case 1:
				{
					if (true)
					{
					}
					if (num2 >= A_1 + A_2)
					{
						num3 = 8;
						continue;
					}
					spr\u202B.ᜁ ᜁ = this.ᜃ[num2];
					A_0.Write((byte)ᜁ.ᜄ);
					spr\u25FF.ObjectType objectType = ᜁ.ᜄ;
					num3 = 5;
					continue;
				}
				case 2:
					goto IL_0096;
				case 3:
					goto IL_0138;
				case 4:
					num3 = 2;
					continue;
				case 5:
				{
					spr\u25FF.ObjectType objectType;
					switch (objectType)
					{
					case spr\u25FF.ObjectType.Free:
					{
						spr\u202B.ᜁ ᜁ;
						this.ᜀ(A_0, ᜁ.ᜀ(), A_3[1]);
						this.ᜀ(A_0, (long)ᜁ.ᜁ, A_3[2]);
						num3 = 3;
						continue;
					}
					case spr\u25FF.ObjectType.Normal:
					{
						spr\u202B.ᜁ ᜁ;
						this.ᜀ(A_0, ᜁ.ᜁ(), A_3[1]);
						this.ᜀ(A_0, (long)ᜁ.ᜁ, A_3[2]);
						num3 = 9;
						continue;
					}
					case spr\u25FF.ObjectType.Packed:
					{
						spr\u202B.ᜁ ᜁ;
						this.ᜀ(A_0, ᜁ.ᜀ(), A_3[1]);
						this.ᜀ(A_0, ᜁ.ᜁ(), A_3[2]);
						num3 = 6;
						continue;
					}
					default:
						num3 = 4;
						continue;
					}
					break;
				}
				case 6:
					goto IL_0138;
				case 7:
					goto IL_0098;
				case 8:
					return;
				case 9:
					goto IL_0138;
				}
				break;
				IL_0098:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0138:
					num2 += 1L;
					num3 = 7;
					break;
				default:
					if (false)
					{
					}
					num3 = 1;
					break;
				}
			}
		}
		IL_0096:
		throw new PdfDocumentException(PdfNamedAction.b("좀\ued82\uf184\ue286ﮈ\ue58a\uec8c\ue38e놐\uf692\ue794\ue596\uf698\ue99aꞜ뾞\uf4a0춢솤슦쾨슪쎬쪮햰鎲\udab4햶편\udeba\udebc쮾\ue1c0럂별럆곈\ue5ca", num));
	}

	// Token: 0x06004C62 RID: 19554 RVA: 0x003D755C File Offset: 0x003D655C
	private void ᜀ(BinaryWriter A_0, long A_1, int A_2)
	{
		if (true)
		{
		}
		for (;;)
		{
			int num = A_2 - 1;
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
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0054;
					case 1:
						return;
					case 2:
					{
						if (num < 0)
						{
							num2 = 1;
							continue;
						}
						byte b = (byte)((A_1 >> (num << 3)) & 255L);
						A_0.Write(b);
						num--;
						num2 = 3;
						continue;
					}
					case 3:
						goto IL_0054;
					}
					break;
					IL_0054:
					num2 = 2;
				}
				break;
			}
			}
		}
	}

	// Token: 0x06004C63 RID: 19555 RVA: 0x003D75FC File Offset: 0x003D65FC
	private void ᜁ()
	{
		int num = 7;
		for (;;)
		{
			PdfSecurity security = this.ᜇ.Security;
			this.ᜋ().ᜃ(false);
			int num2 = 0;
			for (;;)
			{
				spr\u1C3E spr_u1C3E;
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
						if (true)
						{
						}
						if (!security.Encryptor.\u171C())
						{
							return;
						}
						break;
					}
					num2 = 1;
					continue;
				case 1:
					spr_u1C3E = this.ᜇ();
					num2 = 4;
					continue;
				case 2:
					goto IL_0097;
				case 3:
					return;
				case 4:
					if (spr_u1C3E == null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0097;
				case 5:
				{
					spr_u1C3E = new spr\u1C3E();
					spr_u1C3E.ᜃ(false);
					this.ᜇ.PdfObjects.ᜃ(spr_u1C3E);
					spr\u1736 spr_u = new spr\u1736(spr_u1C3E);
					this.ᜋ().ᜀ(PdfNamedAction.b("삄\ue986\uea88力\uf48cﾎ\ue590", num), spr_u);
					num2 = 2;
					continue;
				}
				}
				break;
				IL_0097:
				security.Encryptor.ᜀ(spr_u1C3E);
				this.ᜋ().ᜀ(PdfNamedAction.b("첄쎆", num), security.Encryptor.\u1714());
				this.ᜋ().ᜀ(PdfNamedAction.b("삄\ue986\uea88力\uf48cﾎ\ue590", num), new spr\u1736(spr_u1C3E));
				num2 = 3;
			}
		}
	}

	// Token: 0x06004C64 RID: 19556 RVA: 0x003D7770 File Offset: 0x003D6770
	private void ᜄ(spr\u256B A_0)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 12;
			for (;;)
			{
				sprᦄ.ᜀ ᜀ;
				spr\u23E2 spr_u23E;
				int num3;
				sprᦄ sprᦄ;
				switch (num2)
				{
				case 0:
					if (!ᜀ.ᜀ())
					{
						num2 = 11;
						continue;
					}
					goto IL_011D;
				case 1:
					this.ᜀ(spr_u23E, A_0);
					num2 = 6;
					continue;
				case 2:
					goto IL_015B;
				case 3:
					goto IL_011D;
				case 4:
					this.ᜀ(1);
					this.ᜌ = null;
					num2 = 10;
					continue;
				case 5:
					if (num3 >= sprᦄ.ᜀ())
					{
						goto IL_0170;
					}
					ᜀ = sprᦄ.ᜀ(num3);
					if (true)
					{
					}
					num2 = 0;
					continue;
				case 6:
					goto IL_00F7;
				case 7:
					return;
				case 8:
					goto IL_0075;
				case 9:
					if (!this.ᜈ)
					{
						goto IL_017E;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0170;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				case 10:
					goto IL_017E;
				case 11:
					num2 = 15;
					continue;
				case 13:
					if (spr_u23E != this.ᜋ())
					{
						num2 = 1;
						continue;
					}
					goto IL_00F7;
				case 14:
					goto IL_015B;
				case 15:
					if (this.ᜈ)
					{
						num2 = 3;
						continue;
					}
					goto IL_00F7;
				}
				if (A_0 == null)
				{
					num2 = 8;
					continue;
				}
				sprᦄ = this.ᜃ();
				num2 = 9;
				continue;
				IL_00F7:
				num3++;
				num2 = 2;
				continue;
				IL_011D:
				spr_u23E = ᜀ.ᜂ();
				this.ᜍ();
				num2 = 13;
				continue;
				IL_015B:
				num2 = 5;
				continue;
				IL_0170:
				num2 = 7;
				continue;
				IL_017E:
				this.ᜁ();
				num3 = 0;
				num2 = 14;
			}
			IL_0075:
			throw new ArgumentNullException(PdfNamedAction.b("\uf284\uf586\ue088ﾊ\ue88cﶎ", num));
		}
		}
	}

	// Token: 0x06004C65 RID: 19557 RVA: 0x003D7968 File Offset: 0x003D6968
	private void ᜃ(spr\u256B A_0)
	{
		int num = 2;
		for (;;)
		{
			List<spr\u202B.ᜀ>.Enumerator enumerator;
			switch (num)
			{
			case 0:
				try
				{
					num = 6;
					for (;;)
					{
						spr\u1A7C spr_u1A7C;
						spr\u202B.ᜀ ᜀ;
						switch (num)
						{
						case 0:
							goto IL_00DC;
						case 1:
							num = 2;
							continue;
						case 2:
							goto IL_013D;
						case 3:
							if (spr\u1A7C.ᜁ(spr_u1A7C, null))
							{
								num = 4;
								continue;
							}
							goto IL_00DC;
						case 4:
							spr_u1A7C = new spr\u1A7C((long)this.ᜆ(), 0);
							ᜀ.ᜀ = spr_u1A7C;
							num = 0;
							continue;
						case 5:
							if (!enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							ᜀ = enumerator.Current;
							spr_u1A7C = ᜀ.ᜀ;
							num = 3;
							continue;
						}
						IL_0094:
						num = 5;
						continue;
						goto IL_0094;
						IL_00DC:
						this.ᜇ.CurrentSavingObj = spr_u1A7C;
						this.ᜀ(A_0.ᜄ(), spr_u1A7C);
						this.ᜀ(ᜀ.ᜁ, spr_u1A7C, A_0);
						num = 7;
					}
					IL_013D:
					return;
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
				}
				goto IL_014D;
			case 1:
				goto IL_014D;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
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
			if (this.ᜎ != null)
			{
				num = 1;
				continue;
			}
			break;
			IL_014D:
			enumerator = this.ᜎ.GetEnumerator();
			num = 0;
		}
	}

	// Token: 0x06004C66 RID: 19558 RVA: 0x003D7AF0 File Offset: 0x003D6AF0
	private spr\u1A7C ᜀ(spr\u1A7C A_0)
	{
		int num = 5;
		spr\u1A7C spr_u1A7C;
		for (;;)
		{
			spr\u1A7C spr_u1A7C2;
			switch (num)
			{
			case 0:
				spr_u1A7C = new spr\u1A7C((long)this.ᜆ(), 0);
				this.ᜌ[A_0] = spr_u1A7C;
				goto IL_00AF;
			case 1:
				if (!this.ᜌ.ContainsKey(A_0))
				{
					num = 8;
					continue;
				}
				num = 10;
				continue;
			case 2:
				if (this.ᜌ == null)
				{
					num = 9;
					continue;
				}
				goto IL_00F2;
			case 3:
				goto IL_0138;
			case 4:
				spr_u1A7C2 = null;
				goto IL_00C8;
			case 6:
				goto IL_00F2;
			case 7:
				if (spr\u1A7C.ᜁ(spr_u1A7C, null))
				{
					num = 0;
					continue;
				}
				goto IL_0138;
			case 8:
				num = 4;
				continue;
			case 9:
				this.ᜌ = new Dictionary<spr\u1A7C, spr\u1A7C>(100);
				num = 6;
				continue;
			case 10:
				spr_u1A7C2 = this.ᜌ[A_0];
				goto IL_00C8;
			case 11:
				goto IL_0051;
			}
			if (spr\u1A7C.ᜁ(A_0, null))
			{
				num = 11;
				continue;
			}
			num = 2;
			continue;
			IL_00AF:
			num = 3;
			continue;
			IL_0138:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00AF;
			default:
				goto IL_014E;
			}
			IL_00C8:
			spr_u1A7C = spr_u1A7C2;
			if (true)
			{
			}
			num = 7;
			continue;
			IL_00F2:
			num = 1;
		}
		IL_0051:
		return null;
		IL_014E:
		if (false)
		{
		}
		return spr_u1A7C;
	}

	// Token: 0x06004C67 RID: 19559 RVA: 0x003D7C54 File Offset: 0x003D6C54
	private spr\u1A7C ᜀ(sprᦓ A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u202B.ᜀ ᜀ;
			spr\u1A7C spr_u1A7C;
			for (;;)
			{
				int num = 0;
				ᜀ = null;
				int count = this.ᜎ.Count;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num >= count)
						{
							num2 = 7;
							continue;
						}
						ᜀ = this.ᜎ[num];
						num2 = 6;
						continue;
					case 1:
						num++;
						num2 = 2;
						continue;
					case 2:
						goto IL_0099;
					case 3:
						if (spr\u1A7C.ᜁ(spr_u1A7C, null))
						{
							num2 = 4;
							continue;
						}
						goto IL_0123;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							spr_u1A7C = new spr\u1A7C((long)this.ᜆ(), 0);
							break;
						}
						num2 = 8;
						continue;
					case 5:
						goto IL_0099;
					case 6:
						if (ᜀ.ᜁ != A_0)
						{
							num2 = 1;
							continue;
						}
						goto IL_0056;
					case 7:
						if (true)
						{
						}
						goto IL_0056;
					case 8:
						goto IL_010C;
					}
					break;
					IL_0056:
					spr_u1A7C = ᜀ.ᜀ;
					num2 = 3;
					continue;
					IL_0099:
					num2 = 0;
				}
			}
			IL_010C:
			IL_0123:
			ᜀ.ᜀ = spr_u1A7C;
			return spr_u1A7C;
		}
		}
	}

	// Token: 0x06004C68 RID: 19560 RVA: 0x003D7D98 File Offset: 0x003D6D98
	internal void ᜀ(spr\u23E2 A_0, spr\u256B A_1)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 16;
			spr\u1A7C spr_u1A7C;
			for (;;)
			{
				bool flag;
				bool flag2;
				bool flag3;
				bool flag4;
				switch (num2)
				{
				case 0:
					return;
				case 1:
					flag = !(A_0 is sprᧆ);
					goto IL_0427;
				case 2:
					if (this.ᜀ(A_1.ᜆ()))
					{
						num2 = 3;
						continue;
					}
					goto IL_020D;
				case 3:
					num2 = 10;
					continue;
				case 4:
					goto IL_0401;
				case 5:
					if (true)
					{
					}
					if (A_0 == null)
					{
						num2 = 29;
						continue;
					}
					num2 = 7;
					continue;
				case 6:
					flag2 = true;
					goto IL_015F;
				case 7:
					if (A_0 is spr\u23B8)
					{
						num2 = 8;
						continue;
					}
					goto IL_02F0;
				case 8:
					num2 = 23;
					continue;
				case 9:
					if (flag3)
					{
						num2 = 22;
						continue;
					}
					goto IL_020D;
				case 10:
					if (spr_u1A7C.ᜁ == 0)
					{
						num2 = 11;
						continue;
					}
					goto IL_020D;
				case 11:
					goto IL_01E1;
				case 12:
					if (flag4)
					{
						num2 = 20;
						continue;
					}
					goto IL_02DE;
				case 13:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0401;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 14:
					goto IL_037E;
				case 15:
					flag2 = (A_0 as spr\u1C3E).ᜐ();
					goto IL_015F;
				case 17:
					goto IL_032A;
				case 18:
					this.ᜋ().ᜀ(PdfNamedAction.b("\ud889\ue38b\ue18d\ue48f", num), spr_u1A7C);
					num2 = 35;
					continue;
				case 19:
					num2 = 34;
					continue;
				case 20:
					num2 = 33;
					continue;
				case 21:
					num2 = 6;
					continue;
				case 22:
					num2 = 2;
					continue;
				case 23:
					if (!(A_0 as spr\u23B8).\u171C())
					{
						num2 = 0;
						continue;
					}
					goto IL_02F0;
				case 24:
					if (A_0 is spr\u21D8)
					{
						num2 = 18;
						continue;
					}
					goto IL_03E9;
				case 25:
					if (A_0 == this.ᜋ)
					{
						num2 = 31;
						continue;
					}
					return;
				case 26:
					if (!(A_0 is sprᩏ))
					{
						num2 = 27;
						continue;
					}
					goto IL_02DE;
				case 27:
					num2 = 12;
					continue;
				case 28:
					flag = false;
					goto IL_0427;
				case 29:
					goto IL_02D9;
				case 30:
					goto IL_00CE;
				case 31:
					this.ᜋ = null;
					num2 = 14;
					continue;
				case 32:
					goto IL_03E9;
				case 33:
					if (!(A_0 is spr\u21D8))
					{
						num2 = 13;
						continue;
					}
					goto IL_02DE;
				case 34:
					if (PdfNewDocument.ᜉ == PdfConformanceLevel.Pdf_X1A2001)
					{
						num2 = 17;
						continue;
					}
					goto IL_03E9;
				case 35:
					if (PdfNewDocument.ᜉ != PdfConformanceLevel.Pdf_A1B)
					{
						num2 = 19;
						continue;
					}
					goto IL_032A;
				}
				if (A_1 == null)
				{
					num2 = 30;
					continue;
				}
				num2 = 5;
				continue;
				IL_0401:
				if (!(A_0 is spr\u1C3E))
				{
					num2 = 21;
					continue;
				}
				num2 = 15;
				continue;
				IL_015F:
				flag4 = flag2;
				num2 = 26;
				continue;
				IL_020D:
				this.ᜀ(A_1.ᜄ(), spr_u1A7C);
				this.ᜀ(A_0, spr_u1A7C, A_1);
				num2 = 25;
				continue;
				IL_02DE:
				num2 = 28;
				continue;
				IL_02F0:
				spr_u1A7C = this.ᜃ(A_0);
				num2 = 24;
				continue;
				IL_032A:
				PdfSecurity security = this.ᜇ.Security;
				this.ᜋ().ᜀ(PdfNamedAction.b("쎉좋", num), security.Encryptor.\u1714());
				num2 = 32;
				continue;
				IL_03E9:
				this.ᜇ.CurrentSavingObj = spr_u1A7C;
				num2 = 4;
				continue;
				IL_0427:
				flag3 = flag;
				num2 = 9;
			}
			IL_00CE:
			throw new ArgumentNullException(PdfNamedAction.b("ﶉﺋ\ue78d\ue48f\uf791\ue693", num));
			IL_01E1:
			this.ᜁ(A_0, spr_u1A7C, A_1);
			return;
			IL_02D9:
			throw new ArgumentNullException(PdfNamedAction.b("\ue589\uee8b\ue48d", num));
			IL_037E:
			return;
		}
		}
	}

	// Token: 0x06004C69 RID: 19561 RVA: 0x003D81F0 File Offset: 0x003D71F0
	private void ᜁ(spr\u23E2 A_0, spr\u1A7C A_1, spr\u256B A_2)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				this.ᜋ = null;
				num = 4;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					if (this.ᜋ.ᜂ() >= 100)
					{
						num = 1;
						continue;
					}
					return;
				}
				break;
			case 3:
				goto IL_0051;
			case 4:
				return;
			case 5:
				this.ᜋ = new sprᦓ(this.ᜇ);
				this.ᜂ(A_2);
				num = 3;
				continue;
			}
			if (this.ᜋ == null)
			{
				num = 5;
				continue;
			}
			IL_0051:
			if (true)
			{
			}
			this.ᜋ.ᜂ();
			this.ᜀ(this.ᜋ, A_1);
			this.ᜋ.ᜀ(A_0, A_1);
			num = 2;
		}
	}

	// Token: 0x06004C6A RID: 19562 RVA: 0x003D82F4 File Offset: 0x003D72F4
	private void ᜂ(spr\u256B A_0)
	{
		spr\u202B.ᜀ ᜀ;
		for (;;)
		{
			ᜀ = new spr\u202B.ᜀ(null, this.ᜋ);
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜎ = new List<spr\u202B.ᜀ>(10);
					goto IL_0076;
				case 1:
					goto IL_007E;
				case 2:
					if (this.ᜎ != null)
					{
						goto IL_0080;
					}
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0076;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				}
				break;
				IL_0076:
				num = 1;
			}
		}
		IL_007E:
		IL_0080:
		this.ᜎ.Add(ᜀ);
	}

	// Token: 0x06004C6B RID: 19563 RVA: 0x003D8390 File Offset: 0x003D7390
	private void ᜀ(spr\u23E2 A_0, spr\u1A7C A_1, spr\u256B A_2)
	{
		int num = 11;
		for (;;)
		{
			long num2 = A_2.ᜅ();
			int num3 = 5;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (!(A_0 is spr\u2017))
					{
						num3 = 11;
						continue;
					}
					goto IL_016C;
				case 1:
					num3 = 4;
					continue;
				case 2:
					if (A_2.ᜄ() != num2)
					{
						num3 = 7;
						continue;
					}
					goto IL_0097;
				case 3:
					goto IL_01C7;
				case 4:
					if (A_0 is spr\u23C6)
					{
						num3 = 6;
						continue;
					}
					goto IL_01C7;
				case 5:
					if (A_2.ᜂ().CanSeek)
					{
						num3 = 8;
						continue;
					}
					goto IL_0097;
				case 6:
					goto IL_016C;
				case 7:
					A_2.ᜁ(num2);
					num3 = 10;
					continue;
				case 8:
					IL_0065:
					num3 = 2;
					continue;
				case 9:
					if (!(A_0 is spr\u22BC))
					{
						num3 = 1;
						continue;
					}
					goto IL_016C;
				case 10:
					goto IL_0097;
				case 11:
					num3 = 9;
					continue;
				}
				break;
				IL_01C7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0065;
				default:
					goto IL_01DD;
				}
				IL_0097:
				A_2.ᜀ(A_1.ᜀ.ToString(CultureInfo.InvariantCulture));
				A_2.ᜀ(PdfNamedAction.b("ꦈ", num));
				A_2.ᜀ(A_1.ᜁ.ToString(CultureInfo.InvariantCulture));
				A_2.ᜀ(PdfNamedAction.b("ꦈ", num));
				A_2.ᜀ(PdfNamedAction.b("\ue688\ue98a\ue78c", num));
				A_2.ᜀ(PdfNamedAction.b("蒈膊", num));
				A_0.ᜀ(A_2);
				if (true)
				{
				}
				num3 = 0;
				continue;
				IL_016C:
				A_2.ᜀ(PdfNamedAction.b("蒈膊", num));
				num3 = 3;
			}
		}
		IL_01DD:
		if (false)
		{
		}
		A_2.ᜀ(PdfNamedAction.b("\uec88\ue58a\ue98c\ue08e\uf390漣", num));
		A_2.ᜀ(PdfNamedAction.b("蒈膊", num));
	}

	// Token: 0x06004C6C RID: 19564 RVA: 0x003D85A8 File Offset: 0x003D75A8
	private spr\u1C3E ᜀ()
	{
		int num = 4;
		for (;;)
		{
			if (true)
			{
			}
			spr\u1C3E spr_u1C3E = null;
			spr\u23E2 spr_u23E = this.ᜊ().ᜈ(PdfNamedAction.b("튁\ue583\ue185\ued87黎", num));
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00B4;
				case 1:
					goto IL_0062;
				case 2:
					if (spr_u23E == null)
					{
						num2 = 1;
						continue;
					}
					spr_u1C3E = spr_u23E as spr\u1C3E;
					num2 = 3;
					continue;
				case 3:
					if (spr_u1C3E == null)
					{
						num2 = 0;
						continue;
					}
					return spr_u1C3E;
				}
				break;
			}
		}
		IL_0062:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0080:
			throw new PdfDocumentException(PdfNamedAction.b("쮁\uea83\uf085\ue987\ue689\ue58b\uea8d뾏작望ﶕ\uf697\uf599\ueb9b\uf09d辟\uf7a1쪣향\udda7\udaa9\udcab솭슯욱톳튵颷\udcb9펻첽궿ꏁ냃", num));
		default:
			if (false)
			{
			}
			throw new PdfDocumentException(PdfNamedAction.b("쮁\uea83\uf085\ue987\ue689\ue58b\uea8d뾏작望ﶕ\uf697\uf599\ueb9b\uf09d辟\uf7a1쪣향\udda7\udaa9\udcab솭슯욱톳튵颷\udcb9펻첽궿ꏁ냃", num));
		}
		IL_00B4:
		goto IL_0080;
	}

	// Token: 0x06004C6D RID: 19565 RVA: 0x003D8680 File Offset: 0x003D7680
	private void ᜁ(spr\u256B A_0)
	{
		int num = 13;
		int num2 = 0;
		for (;;)
		{
			long num3;
			switch (num2)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0058;
				}
				if (false)
				{
				}
				if (num3 == 0L)
				{
					num2 = 2;
					continue;
				}
				goto IL_003A;
			case 2:
				return;
			case 3:
				goto IL_003A;
			case 4:
				goto IL_0038;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			long num4 = 0L;
			num3 = 0L;
			num2 = 3;
			continue;
			IL_0058:
			num2 = 1;
			continue;
			IL_003A:
			if (true)
			{
			}
			num3 = this.ᜀ(ref num4);
			this.ᜁ(A_0, num4, num3);
			num4 += num3;
			goto IL_0058;
		}
		IL_0038:
		throw new ArgumentNullException(PdfNamedAction.b("ﲊﾌ\ue68e\ue590\uf692\ue794", num));
	}

	// Token: 0x06004C6E RID: 19566 RVA: 0x003D874C File Offset: 0x003D774C
	private long ᜀ(ref long A_0)
	{
		long num;
		for (;;)
		{
			num = 0L;
			int num2 = this.ᜉ();
			int num3 = 10;
			for (;;)
			{
				long num4;
				switch (num3)
				{
				case 0:
					goto IL_0131;
				case 1:
					num += 1L;
					num4 += 1L;
					goto IL_00DB;
				case 2:
					goto IL_006C;
				case 3:
					if (num4 >= (long)num2)
					{
						num3 = 2;
						continue;
					}
					num3 = 5;
					continue;
				case 4:
					if (A_0 >= (long)num2)
					{
						num3 = 12;
						continue;
					}
					num4 = A_0;
					num3 = 15;
					continue;
				case 5:
					if (!this.ᜃ.ContainsKey(num4))
					{
						if (true)
						{
						}
						num3 = 14;
						continue;
					}
					goto IL_006C;
				case 6:
					if (num4 >= (long)num2)
					{
						num3 = 11;
						continue;
					}
					num3 = 8;
					continue;
				case 7:
					goto IL_0131;
				case 8:
					if (this.ᜃ.ContainsKey(num4))
					{
						num3 = 1;
						continue;
					}
					return num;
				case 9:
					goto IL_00AD;
				case 10:
					if (num2 <= 0)
					{
						num3 = 13;
						continue;
					}
					goto IL_00AD;
				case 11:
					return num;
				case 12:
					return num;
				case 13:
					num2 = this.ᜍ().PdfObjects.ᜀ() + 1;
					num3 = 9;
					continue;
				case 14:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DB;
					default:
						if (false)
						{
						}
						num4 += 1L;
						num3 = 16;
						continue;
					}
					break;
				case 15:
					goto IL_018E;
				case 16:
					goto IL_018E;
				}
				break;
				IL_006C:
				A_0 = num4;
				num3 = 0;
				continue;
				IL_00AD:
				num3 = 4;
				continue;
				IL_00DB:
				num3 = 7;
				continue;
				IL_0131:
				num3 = 6;
				continue;
				IL_018E:
				num3 = 3;
			}
		}
		return num;
	}

	// Token: 0x06004C6F RID: 19567 RVA: 0x003D8918 File Offset: 0x003D7918
	private void ᜁ(spr\u256B A_0, long A_1, long A_2)
	{
		int num = 7;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				long num3;
				if (num3 >= A_1 + A_2)
				{
					num2 = 3;
					continue;
				}
				spr\u202B.ᜁ ᜁ = this.ᜃ[num3];
				string text = spr\u202B.ᜀ(ᜁ.ᜁ(), (long)ᜁ.ᜁ, ᜁ.ᜄ == spr\u25FF.ObjectType.Free);
				A_0.ᜀ(text);
				num3 += 1L;
				num2 = 6;
				continue;
			}
			case 1:
				goto IL_00CA;
			case 2:
			{
				if (true)
				{
				}
				if (A_1 >= (long)this.ᜉ())
				{
					num2 = 8;
					continue;
				}
				A_0.ᜀ(string.Format(PdfNamedAction.b("ﺄ랆\uf488ꮊ\uf68c뺎\uec90\ue892ꞔ\uea96", num), A_1, A_2, PdfNamedAction.b("袄趆", num)));
				long num3 = A_1;
				num2 = 1;
				continue;
			}
			case 3:
				return;
			case 4:
				if (A_2 > 0L)
				{
					num2 = 5;
					continue;
				}
				return;
			case 5:
				num2 = 2;
				continue;
			case 6:
				goto IL_013F;
			case 7:
				goto IL_004C;
			case 8:
				goto IL_016C;
			}
			if (A_0 == null)
			{
				num2 = 7;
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
				num2 = 4;
				continue;
			}
			IL_00CA:
			num2 = 0;
			continue;
			IL_013F:
			goto IL_00CA;
		}
		IL_004C:
		throw new ArgumentNullException(PdfNamedAction.b("\uf284\uf586\ue088ﾊ\ue88cﶎ", num));
		IL_016C:;
	}

	// Token: 0x06004C70 RID: 19568 RVA: 0x003D8AA0 File Offset: 0x003D7AA0
	internal static string ᜀ(long A_0, long A_1, bool A_2)
	{
		int num = 16;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(A_0.ToString(PdfNamedAction.b("뺍ꂏꊑ꒓ꚕꢗꪙ겛꺝邟芡", num)));
		stringBuilder.Append(((ushort)A_1).ToString(PdfNamedAction.b("뺍ꂏꊑ꒓ꚕ뢗", num)));
		stringBuilder.Append(A_2 ? PdfNamedAction.b("\ue88d", num) : PdfNamedAction.b("\ue08d", num));
		stringBuilder.Append(PdfNamedAction.b("莍骏", num));
		return stringBuilder.ToString();
	}

	// Token: 0x06004C71 RID: 19569 RVA: 0x003D8B6C File Offset: 0x003D7B6C
	private void ᜀ(spr\u256B A_0, long A_1, long A_2)
	{
		int num = 0;
		int num2 = 4;
		spr\u1C3E spr_u1C3E;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_004A;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BF;
				default:
					if (false)
					{
					}
					if (A_2 != 0L)
					{
						num2 = 3;
						continue;
					}
					goto IL_00D5;
				}
				break;
			case 2:
				goto IL_006E;
			case 3:
				goto IL_00BF;
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			A_0.ᜀ(PdfNamedAction.b("\u0a7d\uf27f\ue381\ued83\uea85\ued87\uf889膋蒍", num));
			spr_u1C3E = this.ᜋ();
			num2 = 1;
			continue;
			IL_00BF:
			spr_u1C3E.ᜀ(PdfNamedAction.b("\u2e7d\uf27f\ue781\uf283", num), new spr\u22BC(A_2));
			num2 = 2;
		}
		IL_004A:
		throw new ArgumentNullException(PdfNamedAction.b("ॽ\uf27f\ueb81\uf083\ue385慎", num));
		IL_006E:
		IL_00D5:
		this.ᜀ(spr_u1C3E);
		spr_u1C3E.ᜀ(PdfNamedAction.b("\u2d7d\ue97f\uf881\ue183", num), new spr\u22BC(this.ᜄ));
		spr_u1C3E = new spr\u1C3E(spr_u1C3E);
		spr_u1C3E.ᜃ(false);
		spr_u1C3E.ᜀ(A_0);
	}

	// Token: 0x06004C72 RID: 19570 RVA: 0x003D8C8C File Offset: 0x003D7C8C
	private void ᜀ(spr\u1C3E A_0)
	{
		int num = 17;
		switch (0)
		{
		default:
			for (;;)
			{
				for (;;)
				{
					spr\u2077 spr_u = spr\u202B.ᜂ(A_0.ᜈ(PdfNamedAction.b("욎햐", num))) as spr\u2077;
					int num2 = 0;
					for (;;)
					{
						IEnumerator enumerator;
						switch (num2)
						{
						case 0:
							if (spr_u != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_0138;
						case 1:
							goto IL_0120;
						case 2:
							try
							{
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 1:
										goto IL_00D9;
									case 2:
									{
										if (!enumerator.MoveNext())
										{
											num2 = 3;
											continue;
										}
										sprᡧ sprᡧ = (sprᡧ)enumerator.Current;
										sprᡧ.ᜀ(sprᡧ.ForceEncoding.ASCII);
										sprᡧ.ᜊ();
										num2 = 4;
										continue;
									}
									case 3:
										num2 = 1;
										continue;
									}
									IL_0090:
									num2 = 2;
									continue;
									goto IL_0090;
								}
								IL_00D9:
								goto IL_0138;
							}
							finally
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
												num2 = 2;
												continue;
											}
											goto IL_011F;
										case 1:
											goto IL_011D;
										case 2:
											disposable.Dispose();
											num2 = 1;
											continue;
										}
										break;
									}
								}
								IL_011D:
								IL_011F:;
							}
							goto IL_0120;
						}
						break;
						IL_0120:
						enumerator = spr_u.ᜀ();
						num2 = 2;
					}
				}
				IL_0138:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0158;
				}
			}
			IL_0158:
			if (false)
			{
			}
			if (true)
			{
			}
			return;
		}
	}

	// Token: 0x06004C73 RID: 19571 RVA: 0x003D8E10 File Offset: 0x003D7E10
	private void ᜀ(spr\u256B A_0, long A_1)
	{
		int num = 13;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("ﲊﾌ\ue68e\ue590\uf692\ue794", num));
			}
			break;
		}
		A_0.ᜀ(PdfNamedAction.b("蚊螌ﲎ\ue590\uf292\ue794\ue396\ue198\ue99a\uf89c咽겠ꦢ", num));
		A_0.ᜀ(A_1.ToString() + PdfNamedAction.b("蚊螌", num));
		A_0.ᜀ(PdfNamedAction.b("꺊ꢌ쪎\ude90햒颔鶖", num));
	}

	// Token: 0x06004C74 RID: 19572 RVA: 0x003D8EB8 File Offset: 0x003D7EB8
	private void ᜀ(spr\u256B A_0)
	{
		int num = 3;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		byte[] array = new byte[] { 37, 131, 146, 250, 254 };
		A_0.ᜀ(PdfNamedAction.b("ꒀ펂솄솆ꒈ", num));
		string text = this.ᜁ(A_0.ᜆ());
		A_0.ᜀ(text);
		A_0.ᜀ(PdfNamedAction.b("貀覂", num));
		A_0.ᜀ(array);
		A_0.ᜀ(PdfNamedAction.b("貀覂", num));
	}

	// Token: 0x06004C75 RID: 19573 RVA: 0x003D8F68 File Offset: 0x003D7F68
	private string ᜁ(PdfDocumentBase A_0)
	{
		int num = 19;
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
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uf590ﲒ\uf694\ue296\uf498ﺚ\uf39c\ueb9e", num));
			}
			break;
		}
		int version = (int)A_0.FileStructure.Version;
		return PdfNamedAction.b("ꂐ붒", num) + version.ToString();
	}

	// Token: 0x06004C76 RID: 19574 RVA: 0x003D8FF0 File Offset: 0x003D7FF0
	private bool ᜀ(PdfDocumentBase A_0)
	{
		int num = 12;
		if (true)
		{
		}
		int num2 = 4;
		for (;;)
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
				switch (num2)
				{
				case 0:
					return flag;
				case 1:
					return flag;
				case 2:
					if (this.ᜀ != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_00B0;
				case 3:
					goto IL_0060;
				case 5:
					flag = this.ᜀ.ᜄ() is sprᩏ;
					num2 = 0;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				flag = false;
				num2 = 2;
				continue;
			}
			IL_00B0:
			flag = A_0.FileStructure.CrossReferenceType == PdfCrossReferenceType.CrossReferenceStream;
			num2 = 1;
		}
		IL_0060:
		throw new ArgumentNullException(PdfNamedAction.b("\uee89\ue38b\ued8d\ue58fﾑ\uf193\uf895\uec97", num));
	}

	// Token: 0x06004C77 RID: 19575 RVA: 0x003D90D4 File Offset: 0x003D80D4
	public void ᜄ()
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
		this.ᜁ(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06004C78 RID: 19576 RVA: 0x003D911C File Offset: 0x003D811C
	public void ᜁ(bool A_0)
	{
		int num = 7;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 5;
				continue;
			case 1:
				this.ᜃ.Clear();
				this.ᜃ = null;
				num = 8;
				continue;
			case 2:
				this.ᜂ.Close();
				this.ᜂ = null;
				if (true)
				{
				}
				num = 6;
				continue;
			case 3:
				return;
			case 4:
				if (this.ᜃ != null)
				{
					num = 1;
					continue;
				}
				goto IL_009C;
			case 5:
				if (this.ᜂ != null)
				{
					num = 2;
					continue;
				}
				goto IL_0065;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					goto IL_0065;
				}
				break;
			case 8:
				goto IL_009C;
			}
			IL_0034:
			if (!this.ᜅ)
			{
				num = 0;
				continue;
			}
			break;
			goto IL_0034;
			IL_0065:
			num = 4;
			continue;
			IL_009C:
			this.ᜀ = null;
			this.ᜁ = null;
			this.ᜆ = null;
			this.ᜇ = null;
			this.ᜅ = true;
			this.ᜐ = null;
			num = 3;
		}
	}

	// Token: 0x04003633 RID: 13875
	private spr\u25FF ᜀ;

	// Token: 0x04003634 RID: 13876
	private spr\u1C3E ᜁ;

	// Token: 0x04003635 RID: 13877
	private Stream ᜂ;

	// Token: 0x04003636 RID: 13878
	private Dictionary<long, spr\u202B.ᜁ> ᜃ;

	// Token: 0x04003637 RID: 13879
	private int ᜄ;

	// Token: 0x04003638 RID: 13880
	private bool ᜅ;

	// Token: 0x04003639 RID: 13881
	private spr\u23E2 ᜆ;

	// Token: 0x0400363A RID: 13882
	private PdfDocumentBase ᜇ;

	// Token: 0x0400363B RID: 13883
	private bool ᜈ;

	// Token: 0x0400363C RID: 13884
	private Stack<spr\u1A7C> ᜉ;

	// Token: 0x0400363D RID: 13885
	private long ᜊ;

	// Token: 0x0400363E RID: 13886
	private sprᦓ ᜋ;

	// Token: 0x0400363F RID: 13887
	private Dictionary<spr\u1A7C, spr\u1A7C> ᜌ;

	// Token: 0x04003640 RID: 13888
	private int ᜍ;

	// Token: 0x04003641 RID: 13889
	private List<spr\u202B.ᜀ> ᜎ;

	// Token: 0x04003642 RID: 13890
	private spr\u1C3E ᜏ;

	// Token: 0x04003643 RID: 13891
	private sprᦄ ᜐ;

	// Token: 0x04003644 RID: 13892
	private bool ᜑ;

	// Token: 0x04003645 RID: 13893
	private Dictionary<spr\u23E2, object> \u1712;

	// Token: 0x020009AB RID: 2475
	public class ᜁ
	{
		// Token: 0x06004C79 RID: 19577 RVA: 0x003D924C File Offset: 0x003D824C
		internal long ᜀ()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					num = 3;
					continue;
				case 2:
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0063;
						}
					}
					IL_0063:
					if (false)
					{
					}
					this.ᜀ = this.ᜅ.ᜃ(this.ᜃ).ᜀ;
					num = 4;
					continue;
				case 3:
					if (this.ᜃ != null)
					{
						num = 2;
						continue;
					}
					goto IL_00B2;
				case 4:
					goto IL_0090;
				}
				if (this.ᜀ != 0L)
				{
					break;
				}
				if (true)
				{
				}
				num = 1;
			}
			IL_0090:
			IL_00B2:
			return this.ᜀ;
		}

		// Token: 0x06004C7A RID: 19578 RVA: 0x003D9314 File Offset: 0x003D8314
		internal long ᜁ()
		{
			int num = 1;
			long num2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return num2;
					default:
						if (false)
						{
						}
						num2 = (long)this.ᜃ.ᜀ(this.ᜂ);
						num = 2;
						continue;
					}
					break;
				case 2:
					return num2;
				case 3:
					return num2;
				}
				if (this.ᜃ != null)
				{
					if (true)
					{
					}
					num = 0;
				}
				else
				{
					num2 = this.ᜂ;
					num = 3;
				}
			}
			return num2;
		}

		// Token: 0x06004C7B RID: 19579 RVA: 0x003D93B0 File Offset: 0x003D83B0
		public ᜁ(long A_0, spr\u1A7C A_1)
		{
			int num = 17;
			base..ctor();
			if (spr\u1A7C.ᜁ(A_1, null))
			{
				throw new ArgumentNullException(PdfNamedAction.b("ﶎ\uf490\uf592\uf094\ue596ﲘ\uf59aﺜ爵", num));
			}
			this.ᜂ = A_0;
			this.ᜁ = A_1.ᜁ;
			this.ᜀ = A_1.ᜀ;
			this.ᜄ = spr\u25FF.ObjectType.Normal;
		}

		// Token: 0x06004C7C RID: 19580 RVA: 0x003D9414 File Offset: 0x003D8414
		public ᜁ(long A_0, spr\u1A7C A_1, bool A_2)
		{
			int num = 15;
			this..ctor(A_0, A_1);
			if (spr\u1A7C.ᜁ(A_1, null))
			{
				throw new ArgumentNullException(PdfNamedAction.b("ﾌ\uea8e\uf790\uf692\ue794\uf296\uf798\uf89a\uf89c", num));
			}
			this.ᜄ = (A_2 ? spr\u25FF.ObjectType.Free : spr\u25FF.ObjectType.Normal);
		}

		// Token: 0x06004C7D RID: 19581 RVA: 0x003D9464 File Offset: 0x003D8464
		public ᜁ(spr\u202B A_0, sprᦓ A_1, spr\u1A7C A_2)
		{
			this.ᜅ = A_0;
			this.ᜃ = A_1;
			this.ᜂ = A_2.ᜀ;
			this.ᜄ = spr\u25FF.ObjectType.Packed;
		}

		// Token: 0x04003646 RID: 13894
		private long ᜀ;

		// Token: 0x04003647 RID: 13895
		private byte[] \u25D8\u00A2\u0081\u00AD;

		// Token: 0x04003648 RID: 13896
		private int \u25D8\u008A\u008E\u0099;

		// Token: 0x04003649 RID: 13897
		public int ᜁ;

		// Token: 0x0400364A RID: 13898
		private float[] \u2460\u0080\u0095\u0099;

		// Token: 0x0400364B RID: 13899
		private float \u2460\u008C\u00A0\u0083;

		// Token: 0x0400364C RID: 13900
		private long ᜂ;

		// Token: 0x0400364D RID: 13901
		private sprᦓ ᜃ;

		// Token: 0x0400364E RID: 13902
		public spr\u25FF.ObjectType ᜄ;

		// Token: 0x0400364F RID: 13903
		private byte[] \u2609\u0096\u0086\u009E;

		// Token: 0x04003650 RID: 13904
		private spr\u202B ᜅ;
	}

	// Token: 0x020009AC RID: 2476
	internal class ᜀ
	{
		// Token: 0x06004C7E RID: 19582 RVA: 0x003D9498 File Offset: 0x003D8498
		public ᜀ(spr\u1A7C A_0, sprᦓ A_1)
		{
			this.ᜀ = A_0;
			this.ᜁ = A_1;
		}

		// Token: 0x04003651 RID: 13905
		public spr\u1A7C ᜀ;

		// Token: 0x04003652 RID: 13906
		public sprᦓ ᜁ;
	}
}
