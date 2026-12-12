using System;
using System.Collections;
using System.Drawing;
using System.Reflection;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields.Shape;

// Token: 0x0200027A RID: 634
[DefaultMember("Item")]
internal class spr\u2451 : IEnumerable
{
	// Token: 0x060021D7 RID: 8663 RVA: 0x00232CD4 File Offset: 0x00231CD4
	internal spr\u2451(sprᢟ A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x060021D8 RID: 8664 RVA: 0x00232CF0 File Offset: 0x00231CF0
	public spr\u2587 ᜁ(BorderType A_0)
	{
		int num = 3;
		for (;;)
		{
			object obj = this.ᜀ.ᜀ()[A_0];
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					spr\u2587 spr_u;
					if (spr_u == null)
					{
						num2 = 1;
						continue;
					}
					return spr_u;
				}
				case 1:
				{
					int num3;
					spr\u2587 spr_u = new spr\u2587(this.ᜀ, num3);
					this.ᜀ.ᜀ(num3, spr_u);
					num2 = 3;
					continue;
				}
				case 2:
					goto IL_0073;
				case 3:
				{
					spr\u2587 spr_u;
					return spr_u;
				}
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
					{
						if (true)
						{
						}
						if (false)
						{
						}
						if (obj == null)
						{
							num2 = 2;
							continue;
						}
						int num3 = (int)obj;
						spr\u2587 spr_u = (spr\u2587)this.ᜀ.ᜀ(num3);
						num2 = 0;
						continue;
					}
					}
					break;
				}
				break;
			}
		}
		IL_0073:
		throw new InvalidOperationException(ClipboardData.b("㵨\u036a\u086c佮ͰᙲѴɶᱸࡺॼ\u1a7e\ue580ꎂ\ue784\ue886ﮈ\uef8a\ue88cﶎ놐朗\ue694랖\uf798\uf49a\ue99c뾞삠햢쒤캦얨쪪쾬쎮풰鎲펴\ud8b6쮸鮺즼ힾ\ua8c0냂\ue5c4\ua8c6ꯈꇊ\ua8cc곎ꗐ\ufdd2", num));
	}

	// Token: 0x060021D9 RID: 8665 RVA: 0x00232DEC File Offset: 0x00231DEC
	public spr\u2587 ᜀ(int A_0)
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
		BorderType borderType = (BorderType)this.ᜀ.ᜀ().GetKey(A_0);
		return this.ᜁ(borderType);
	}

	// Token: 0x060021DA RID: 8666 RVA: 0x00232E48 File Offset: 0x00231E48
	public spr\u2587 ᜊ()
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
		return this.ᜁ(BorderType.Left);
	}

	// Token: 0x060021DB RID: 8667 RVA: 0x00232E8C File Offset: 0x00231E8C
	public spr\u2587 ᜏ()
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
		return this.ᜁ(BorderType.Right);
	}

	// Token: 0x060021DC RID: 8668 RVA: 0x00232ED0 File Offset: 0x00231ED0
	public spr\u2587 ᜄ()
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
		return this.ᜁ(BorderType.Top);
	}

	// Token: 0x060021DD RID: 8669 RVA: 0x00232F14 File Offset: 0x00231F14
	public spr\u2587 ᜀ()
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
		return this.ᜁ(BorderType.Bottom);
	}

	// Token: 0x060021DE RID: 8670 RVA: 0x00232F58 File Offset: 0x00231F58
	public spr\u2587 ᜌ()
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
		return this.ᜁ(BorderType.Horizontal);
	}

	// Token: 0x060021DF RID: 8671 RVA: 0x00232F9C File Offset: 0x00231F9C
	public spr\u2587 ᜇ()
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
		return this.ᜁ(BorderType.Vertical);
	}

	// Token: 0x060021E0 RID: 8672 RVA: 0x00232FE0 File Offset: 0x00231FE0
	public int ᜅ()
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
		return this.ᜀ.ᜀ().Count;
	}

	// Token: 0x060021E1 RID: 8673 RVA: 0x0023302C File Offset: 0x0023202C
	public double ᜋ()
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
		return this.ᜀ(0).\u1715();
	}

	// Token: 0x060021E2 RID: 8674 RVA: 0x00233074 File Offset: 0x00232074
	public void ᜀ(double A_0)
	{
		if (true)
		{
		}
		IEnumerator enumerator = this.ᜀ.ᜀ().GetKeyList().GetEnumerator();
		try
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					BorderType borderType;
					if (spr\u2451.ᜀ(borderType))
					{
						goto IL_0090;
					}
					break;
				}
				case 1:
				{
					BorderType borderType;
					this.ᜁ(borderType).ᜀ(A_0);
					num = 6;
					continue;
				}
				case 2:
					goto IL_00D9;
				case 3:
					num = 2;
					continue;
				case 4:
				{
					if (!enumerator.MoveNext())
					{
						num = 3;
						continue;
					}
					BorderType borderType = (BorderType)enumerator.Current;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0090;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				}
				}
				goto IL_0056;
				IL_0090:
				num = 1;
				continue;
				IL_009A:
				num = 4;
				continue;
				IL_0056:
				goto IL_009A;
			}
			IL_00D9:;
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
						goto IL_0119;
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
						goto IL_011B;
					}
					break;
				}
			}
			IL_0119:
			IL_011B:;
		}
	}

	// Token: 0x060021E3 RID: 8675 RVA: 0x002331B0 File Offset: 0x002321B0
	public BorderStyle ᜁ()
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
		return this.ᜀ(0).ᜈ();
	}

	// Token: 0x060021E4 RID: 8676 RVA: 0x002331F8 File Offset: 0x002321F8
	public void ᜀ(BorderStyle A_0)
	{
		IEnumerator enumerator = this.ᜀ.ᜀ().GetKeyList().GetEnumerator();
		try
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					BorderType borderType;
					if (spr\u2451.ᜀ(borderType))
					{
						goto IL_0090;
					}
					break;
				}
				case 1:
					goto IL_00DC;
				case 2:
				{
					BorderType borderType;
					this.ᜁ(borderType).ᜁ(A_0);
					num = 4;
					continue;
				}
				case 3:
					num = 1;
					continue;
				case 6:
				{
					if (!enumerator.MoveNext())
					{
						num = 3;
						continue;
					}
					BorderType borderType = (BorderType)enumerator.Current;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0090;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				}
				}
				goto IL_004E;
				IL_0090:
				num = 2;
				continue;
				IL_009A:
				num = 6;
				continue;
				IL_004E:
				goto IL_009A;
			}
			IL_00DC:;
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
						goto IL_011C;
					case 2:
						if (disposable != null)
						{
							num = 0;
							continue;
						}
						goto IL_011E;
					}
					break;
				}
			}
			IL_011C:
			IL_011E:;
		}
	}

	// Token: 0x060021E5 RID: 8677 RVA: 0x00233334 File Offset: 0x00232334
	public Color ᜐ()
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

	// Token: 0x060021E6 RID: 8678 RVA: 0x00233378 File Offset: 0x00232378
	public void ᜁ(Color A_0)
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
		this.ᜀ(A_0);
	}

	// Token: 0x060021E7 RID: 8679 RVA: 0x002333BC File Offset: 0x002323BC
	internal Color ᜈ()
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
		return this.ᜀ(0).\u1712();
	}

	// Token: 0x060021E8 RID: 8680 RVA: 0x00233404 File Offset: 0x00232404
	internal void ᜀ(Color A_0)
	{
		IEnumerator enumerator = this.ᜀ.ᜀ().GetKeyList().GetEnumerator();
		try
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00B2;
				case 2:
				{
					BorderType borderType;
					if (spr\u2451.ᜀ(borderType))
					{
						num = 5;
						continue;
					}
					break;
				}
				case 3:
				{
					if (!enumerator.MoveNext())
					{
						num = 6;
						continue;
					}
					BorderType borderType = (BorderType)enumerator.Current;
					num = 2;
					continue;
				}
				case 5:
				{
					BorderType borderType;
					this.ᜁ(borderType).ᜀ(A_0);
					num = 1;
					continue;
				}
				case 6:
					num = 0;
					continue;
				}
				IL_0076:
				num = 3;
				continue;
				goto IL_0076;
			}
			IL_00B2:
			if (true)
			{
			}
		}
		finally
		{
			for (;;)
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
							goto IL_0118;
						case 2:
							goto IL_00FA;
						}
						break;
					}
				}
				IL_00FA:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0110;
				}
			}
			IL_0110:
			if (false)
			{
			}
			IL_0118:;
		}
	}

	// Token: 0x060021E9 RID: 8681 RVA: 0x0023353C File Offset: 0x0023253C
	internal bool ᜎ()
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
		return this.ᜀ(0).ᜉ();
	}

	// Token: 0x060021EA RID: 8682 RVA: 0x00233584 File Offset: 0x00232584
	internal void ᜀ(bool A_0)
	{
		IEnumerator enumerator = this.ᜀ.ᜀ().GetKeyList().GetEnumerator();
		try
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00B2;
				case 2:
				{
					BorderType borderType;
					if (spr\u2451.ᜀ(borderType))
					{
						num = 6;
						continue;
					}
					break;
				}
				case 4:
					num = 0;
					continue;
				case 5:
				{
					if (!enumerator.MoveNext())
					{
						num = 4;
						continue;
					}
					BorderType borderType = (BorderType)enumerator.Current;
					num = 2;
					continue;
				}
				case 6:
				{
					BorderType borderType;
					this.ᜁ(borderType).ᜁ(A_0);
					num = 3;
					continue;
				}
				}
				IL_0076:
				num = 5;
				continue;
				goto IL_0076;
			}
			IL_00B2:;
		}
		finally
		{
			for (;;)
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
							goto IL_00F2;
						case 1:
							if (disposable != null)
							{
								num = 2;
								continue;
							}
							goto IL_0118;
						case 2:
							disposable.Dispose();
							num = 0;
							continue;
						}
						break;
					}
				}
				IL_00F2:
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
			if (true)
			{
			}
			if (false)
			{
			}
			IL_0118:;
		}
	}

	// Token: 0x060021EB RID: 8683 RVA: 0x002336BC File Offset: 0x002326BC
	internal bool ᜂ(BorderType A_0)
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
		return this.ᜀ.ᜀ().Contains(A_0);
	}

	// Token: 0x060021EC RID: 8684 RVA: 0x00233710 File Offset: 0x00232710
	public double ᜆ()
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
		return this.ᜀ(0).ᜏ();
	}

	// Token: 0x060021ED RID: 8685 RVA: 0x00233758 File Offset: 0x00232758
	public void ᜁ(double A_0)
	{
		IEnumerator enumerator = this.ᜀ.ᜀ().GetKeyList().GetEnumerator();
		try
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					BorderType borderType;
					if (spr\u2451.ᜀ(borderType))
					{
						num = 4;
						continue;
					}
					break;
				}
				case 2:
				{
					if (!enumerator.MoveNext())
					{
						num = 6;
						continue;
					}
					BorderType borderType = (BorderType)enumerator.Current;
					num = 0;
					continue;
				}
				case 4:
				{
					BorderType borderType;
					this.ᜁ(borderType).ᜂ(A_0);
					num = 1;
					continue;
				}
				case 5:
					goto IL_00A8;
				case 6:
					num = 5;
					continue;
				}
				IL_006C:
				num = 2;
				continue;
				goto IL_006C;
			}
			IL_00A8:;
		}
		finally
		{
			for (;;)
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
							goto IL_00E8;
						case 2:
							if (disposable != null)
							{
								num = 0;
								continue;
							}
							goto IL_0106;
						}
						break;
					}
				}
				IL_00E8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00FE;
				}
			}
			IL_00FE:
			if (false)
			{
			}
			IL_0106:;
		}
		if (true)
		{
		}
	}

	// Token: 0x060021EE RID: 8686 RVA: 0x00233890 File Offset: 0x00232890
	public bool ᜂ()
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
		return this.ᜀ(0).\u1719();
	}

	// Token: 0x060021EF RID: 8687 RVA: 0x002338D8 File Offset: 0x002328D8
	public void ᜁ(bool A_0)
	{
		IEnumerator enumerator = this.ᜀ.ᜀ().GetKeyList().GetEnumerator();
		try
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					if (!enumerator.MoveNext())
					{
						num = 5;
						continue;
					}
					BorderType borderType = (BorderType)enumerator.Current;
					num = 4;
					continue;
				}
				case 2:
					goto IL_00BD;
				case 4:
				{
					BorderType borderType;
					if (spr\u2451.ᜀ(borderType))
					{
						num = 6;
						continue;
					}
					break;
				}
				case 5:
					num = 2;
					continue;
				case 6:
				{
					if (true)
					{
					}
					BorderType borderType;
					this.ᜁ(borderType).ᜀ(A_0);
					num = 1;
					continue;
				}
				}
				IL_0076:
				num = 0;
				continue;
				goto IL_0076;
			}
			IL_00BD:;
		}
		finally
		{
			for (;;)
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
							goto IL_011B;
						case 1:
							disposable.Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_00FD;
						}
						break;
					}
				}
				IL_00FD:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0113;
				}
			}
			IL_0113:
			if (false)
			{
			}
			IL_011B:;
		}
	}

	// Token: 0x060021F0 RID: 8688 RVA: 0x00233A14 File Offset: 0x00232A14
	public void ᜉ()
	{
		IEnumerator enumerator = this.ᜍ();
		try
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 1:
				{
					if (!enumerator.MoveNext())
					{
						num = 4;
						continue;
					}
					spr\u2587 spr_u = (spr\u2587)enumerator.Current;
					spr_u.\u171A();
					num = 0;
					continue;
				}
				case 3:
					goto IL_006D;
				case 4:
					num = 3;
					continue;
				}
				IL_004B:
				num = 1;
				continue;
				goto IL_004B;
			}
			IL_006D:;
		}
		finally
		{
			for (;;)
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
								num = 2;
								continue;
							}
							goto IL_00CB;
						case 1:
							goto IL_00AD;
						case 2:
							disposable.Dispose();
							num = 1;
							continue;
						}
						break;
					}
				}
				IL_00AD:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00C3;
				}
			}
			IL_00C3:
			if (false)
			{
			}
			IL_00CB:;
		}
		if (true)
		{
		}
	}

	// Token: 0x060021F1 RID: 8689 RVA: 0x00233B10 File Offset: 0x00232B10
	public IEnumerator ᜍ()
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
		return new spr\u2451.ᜀ(this);
	}

	// Token: 0x060021F2 RID: 8690 RVA: 0x00233B54 File Offset: 0x00232B54
	internal bool ᜃ()
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = this.ᜍ();
			bool flag;
			try
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 5;
						continue;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						spr\u2587 spr_u = (spr\u2587)enumerator.Current;
						num = 4;
						continue;
					}
					case 3:
						goto IL_00AA;
					case 4:
					{
						spr\u2587 spr_u;
						if (spr_u.ᜆ())
						{
							num = 6;
							continue;
						}
						break;
					}
					case 5:
						goto IL_00B5;
					case 6:
						flag = true;
						num = 3;
						continue;
					}
					IL_005B:
					num = 2;
					continue;
					goto IL_005B;
				}
				IL_00AA:
				return flag;
				IL_00B5:
				return false;
			}
			finally
			{
				for (;;)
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
								goto IL_011A;
							case 1:
								disposable.Dispose();
								num = 2;
								continue;
							case 2:
								goto IL_00FC;
							}
							break;
						}
					}
					IL_00FC:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0112;
					}
				}
				IL_0112:
				if (false)
				{
				}
				IL_011A:;
			}
			return flag;
		}
		}
	}

	// Token: 0x060021F3 RID: 8691 RVA: 0x00233C90 File Offset: 0x00232C90
	private static bool ᜀ(BorderType A_0)
	{
		if (A_0 != BorderType.DiagonalDown)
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
				return A_0 != BorderType.DiagonalUp;
			}
		}
		return false;
	}

	// Token: 0x040020BE RID: 8382
	private readonly sprᢟ ᜀ;

	// Token: 0x0200027B RID: 635
	private class ᜀ : IEnumerator
	{
		// Token: 0x060021F4 RID: 8692 RVA: 0x00233CDC File Offset: 0x00232CDC
		internal ᜀ(spr\u2451 A_0)
		{
			this.ᜀ = A_0;
			this.ᜁ = -1;
		}

		// Token: 0x060021F5 RID: 8693 RVA: 0x00233D00 File Offset: 0x00232D00
		public bool ᜀ()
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
				if (this.ᜁ < this.ᜀ.ᜅ() - 1)
				{
					this.ᜁ++;
					return true;
				}
				break;
			}
			return false;
		}

		// Token: 0x060021F6 RID: 8694 RVA: 0x00233D64 File Offset: 0x00232D64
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
			this.ᜁ = -1;
		}

		// Token: 0x060021F7 RID: 8695 RVA: 0x00233DA8 File Offset: 0x00232DA8
		public object ᜁ()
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
			return this.ᜀ.ᜀ(this.ᜁ);
		}

		// Token: 0x040020BF RID: 8383
		private readonly spr\u2451 ᜀ;

		// Token: 0x040020C0 RID: 8384
		private int ᜁ;
	}
}
