using System;
using System.Collections;
using System.Drawing;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement;

// Token: 0x0200084C RID: 2124
internal class spr\u1B4F : sprἂ, IEnumerator, spr\u25AA, IEnumerable
{
	// Token: 0x0600413B RID: 16699 RVA: 0x0034840C File Offset: 0x0034740C
	internal spr\u1B4F()
	{
		this.ᜂ = new spr\u1DBB();
	}

	// Token: 0x0600413C RID: 16700 RVA: 0x0034842C File Offset: 0x0034742C
	internal spr\u1B4F(sprᠡ A_0)
		: this()
	{
		this.ᜀ(A_0);
	}

	// Token: 0x0600413D RID: 16701 RVA: 0x00348448 File Offset: 0x00347448
	internal virtual void ᜀ(spr\u1B4F A_0)
	{
		IEnumerator enumerator = A_0.GetEnumerator();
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
						num = 2;
						continue;
					}
					sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
					this.ᜀ(sprᠡ);
					num = 1;
					continue;
				}
				case 1:
					goto IL_0054;
				case 2:
					num = 4;
					continue;
				case 4:
					goto IL_0076;
				}
				goto IL_002D;
				IL_0054:
				num = 0;
				continue;
				IL_002D:
				if (true)
				{
				}
				goto IL_0054;
			}
			IL_0076:;
		}
		finally
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00BA:
				num = 2;
				break;
			default:
				if (false)
				{
				}
				goto IL_00A8;
			}
			IDisposable disposable;
			for (;;)
			{
				IL_0096:
				switch (num)
				{
				case 0:
					goto IL_00B7;
				case 1:
					goto IL_00D2;
				case 2:
					disposable.Dispose();
					num = 1;
					continue;
				}
				goto IL_00A8;
			}
			IL_00B7:
			if (disposable != null)
			{
				goto IL_00BA;
			}
			IL_00D2:
			goto EndFinally_4;
			IL_00A8:
			disposable = enumerator as IDisposable;
			num = 0;
			goto IL_0096;
			EndFinally_4:;
		}
	}

	// Token: 0x0600413E RID: 16702 RVA: 0x00348544 File Offset: 0x00347544
	internal void ᜀ(sprᠡ A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0038:
			if (this.ᜂ.ᜀ(A_0))
			{
				return;
			}
			num = 0;
			break;
		default:
			if (false)
			{
			}
			num = 1;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜂ.ᜄ(A_0);
				this.\u1715();
				if (true)
				{
				}
				num = 2;
				continue;
			case 2:
				return;
			}
			break;
		}
		goto IL_0038;
	}

	// Token: 0x0600413F RID: 16703 RVA: 0x003485D0 File Offset: 0x003475D0
	internal override void ᜀ(spr\u250B A_0)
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

	// Token: 0x06004140 RID: 16704 RVA: 0x0034860C File Offset: 0x0034760C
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
		this.ᜁ = true;
		base.\u1715();
	}

	// Token: 0x06004141 RID: 16705 RVA: 0x00348654 File Offset: 0x00347654
	public virtual void ᜌ()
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
		this.ᜉ = this.ᜂ.ᜎ();
	}

	// Token: 0x06004142 RID: 16706 RVA: 0x003486A0 File Offset: 0x003476A0
	public virtual bool ᜇ()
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
		return this.ᜉ.MoveNext();
	}

	// Token: 0x06004143 RID: 16707 RVA: 0x003486E8 File Offset: 0x003476E8
	public virtual IEnumerator \u1718()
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

	// Token: 0x06004144 RID: 16708 RVA: 0x0034872C File Offset: 0x0034772C
	void spr\u25AA.\u1713()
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
		this.ᜊ = this.ᜂ.ᜏ();
		this.ᜊ.ᜀ();
	}

	// Token: 0x06004145 RID: 16709 RVA: 0x00348784 File Offset: 0x00347784
	bool spr\u25AA.ᜄ()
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
		return this.ᜊ.ᜁ();
	}

	// Token: 0x06004146 RID: 16710 RVA: 0x003487CC File Offset: 0x003477CC
	bool spr\u25AA.\u1717()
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
		return this.ᜊ.ᜂ();
	}

	// Token: 0x06004147 RID: 16711 RVA: 0x00348814 File Offset: 0x00347814
	private void ᜃ()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			this.ᜁ = false;
			this.ᜂ.ᜀ(PageElementSortDimensionEnum.Default, false);
			this.ᜃ = this.ᜁ();
			this.ᜈ = spr\u1924.ᜀ(this, this.ᜆ().Width, this.ᜆ().Height);
			this.ᜅ = spr\u1924.ᜀ(this);
			this.ᜇ = spr\u1924.ᜁ(this);
			this.ᜆ = spr\u1924.ᜂ(this);
			this.ᜄ = default(PointF);
			IEnumerator enumerator = this.GetEnumerator();
			try
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0103;
					case 2:
						goto IL_0103;
					case 3:
						goto IL_010C;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						this.ᜄ = sprᠡ.ᜇ().ᜂ();
						num = 0;
						continue;
					}
					}
					num = 4;
					continue;
					IL_0103:
					num = 3;
				}
				IL_010C:;
			}
			finally
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0154:
					num = 2;
					break;
				default:
					if (false)
					{
					}
					goto IL_013F;
				}
				IDisposable disposable;
				for (;;)
				{
					IL_012C:
					switch (num)
					{
					case 0:
						goto IL_0150;
					case 1:
						goto IL_016F;
					case 2:
						disposable.Dispose();
						num = 1;
						continue;
					}
					goto IL_013F;
				}
				IL_0150:
				if (disposable != null)
				{
					goto IL_0154;
				}
				IL_016F:
				goto EndFinally_4;
				IL_013F:
				disposable = enumerator as IDisposable;
				num = 0;
				goto IL_012C;
				EndFinally_4:;
			}
			return;
		}
		}
	}

	// Token: 0x06004148 RID: 16712 RVA: 0x003489B0 File Offset: 0x003479B0
	private RectangleF ᜁ()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			RectangleF rectangleF = default(RectangleF);
			IEnumerator enumerator = this.ᜂ.ᜎ();
			try
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						num = 5;
						continue;
					}
					case 2:
						num = 7;
						continue;
					case 3:
					{
						sprᠡ sprᠡ;
						rectangleF = sprᠡ.ᜇ().ᜆ();
						num = 4;
						continue;
					}
					case 5:
					{
						if (rectangleF.IsEmpty)
						{
							num = 3;
							continue;
						}
						sprᠡ sprᠡ;
						rectangleF = RectangleF.Union(rectangleF, sprᠡ.ᜇ().ᜆ());
						num = 6;
						continue;
					}
					case 7:
						goto IL_00EB;
					}
					IL_0089:
					num = 1;
					continue;
					goto IL_0089;
				}
				IL_00EB:;
			}
			finally
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0131:
					num = 0;
					break;
				default:
					if (false)
					{
					}
					goto IL_011E;
				}
				IDisposable disposable;
				for (;;)
				{
					IL_010B:
					switch (num)
					{
					case 0:
						disposable.Dispose();
						num = 1;
						continue;
					case 1:
						goto IL_014B;
					case 2:
						goto IL_012E;
					}
					goto IL_011E;
				}
				IL_012E:
				if (disposable != null)
				{
					goto IL_0131;
				}
				IL_014B:
				goto EndFinally_5;
				IL_011E:
				disposable = enumerator as IDisposable;
				num = 2;
				goto IL_010B;
				EndFinally_5:;
			}
			return rectangleF;
		}
		}
	}

	// Token: 0x06004149 RID: 16713 RVA: 0x00348B28 File Offset: 0x00347B28
	private string ᜀ()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			StringBuilder stringBuilder = new StringBuilder();
			this.ᜂ.ᜀ(PageElementSortDimensionEnum.Default, false);
			IEnumerator enumerator = this.ᜂ.ᜎ();
			try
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
					{
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						stringBuilder.Append(sprᠡ.ᜇ().ᜋ());
						num = 4;
						continue;
					}
					case 2:
						goto IL_00AD;
					}
					IL_0088:
					num = 1;
					continue;
					goto IL_0088;
				}
				IL_00AD:;
			}
			finally
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00F3:
					num = 0;
					break;
				default:
					if (false)
					{
					}
					goto IL_00E0;
				}
				IDisposable disposable;
				for (;;)
				{
					IL_00CD:
					switch (num)
					{
					case 0:
						disposable.Dispose();
						num = 2;
						continue;
					case 1:
						goto IL_00F0;
					case 2:
						goto IL_010D;
					}
					goto IL_00E0;
				}
				IL_00F0:
				if (disposable != null)
				{
					goto IL_00F3;
				}
				IL_010D:
				goto EndFinally_4;
				IL_00E0:
				disposable = enumerator as IDisposable;
				num = 1;
				goto IL_00CD;
				EndFinally_4:;
			}
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x0600414A RID: 16714 RVA: 0x00348C68 File Offset: 0x00347C68
	internal override PointF ᜂ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0038:
			if (true)
			{
			}
			if (!this.ᜁ)
			{
				goto IL_006C;
			}
			num = 2;
			break;
		default:
			if (false)
			{
			}
			num = 1;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0060;
			case 2:
				this.ᜃ();
				num = 0;
				continue;
			}
			break;
		}
		goto IL_0038;
		IL_0060:
		IL_006C:
		return this.ᜄ;
	}

	// Token: 0x0600414B RID: 16715 RVA: 0x00348CE8 File Offset: 0x00347CE8
	internal override void ᜀ(PointF A_0)
	{
		int num = 9;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		throw new InvalidOperationException(PdfNamedAction.b("Ꞇ쪈\uea8a\ue38c꾎ﾐﲒ\ue194랖\uea98ﺚ\ue99c뾞캠톢첤삦삨얪趬\udfae\udeb0\udab2\udbb4쎶馸\uddba튼춾\ue1c0臂꓄듆ꃈ\ua8ca駌\uaace꧐\ua7d2鋔ꗖ뛘껚규뛞迠蓢쯤", num));
	}

	// Token: 0x0600414C RID: 16716 RVA: 0x00348D40 File Offset: 0x00347D40
	internal override RectangleF ᜆ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0038:
			if (!this.ᜁ)
			{
				goto IL_006C;
			}
			num = 1;
			break;
		default:
			if (false)
			{
			}
			num = 0;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 1:
				this.ᜃ();
				if (true)
				{
				}
				num = 2;
				continue;
			case 2:
				goto IL_0060;
			}
			break;
		}
		goto IL_0038;
		IL_0060:
		IL_006C:
		return this.ᜃ;
	}

	// Token: 0x0600414D RID: 16717 RVA: 0x00348DC0 File Offset: 0x00347DC0
	internal override string ᜋ()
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
		return this.ᜀ();
	}

	// Token: 0x0600414E RID: 16718 RVA: 0x00348E04 File Offset: 0x00347E04
	internal override PointF ᜑ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0038:
			if (!this.ᜁ)
			{
				goto IL_005A;
			}
			num = 2;
			break;
		default:
			if (false)
			{
			}
			num = 0;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_0058;
			case 2:
				this.ᜃ();
				num = 1;
				continue;
			}
			break;
		}
		goto IL_0038;
		IL_0058:
		IL_005A:
		if (true)
		{
		}
		return this.ᜇ;
	}

	// Token: 0x0600414F RID: 16719 RVA: 0x00348E84 File Offset: 0x00347E84
	internal override float ᜍ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0040:
			if (!this.ᜁ)
			{
				goto IL_006C;
			}
			num = 1;
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			num = 0;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 1:
				this.ᜃ();
				num = 2;
				continue;
			case 2:
				goto IL_0060;
			}
			break;
		}
		goto IL_0040;
		IL_0060:
		IL_006C:
		return this.ᜅ;
	}

	// Token: 0x06004150 RID: 16720 RVA: 0x00348F04 File Offset: 0x00347F04
	internal override Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle ᜈ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0038:
			if (!this.ᜁ)
			{
				goto IL_006C;
			}
			if (true)
			{
			}
			num = 0;
			break;
		default:
			if (false)
			{
			}
			num = 1;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜃ();
				num = 2;
				continue;
			case 2:
				goto IL_0060;
			}
			break;
		}
		goto IL_0038;
		IL_0060:
		IL_006C:
		return this.ᜆ;
	}

	// Token: 0x06004151 RID: 16721 RVA: 0x00348F84 File Offset: 0x00347F84
	internal override float ᜐ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0038:
			if (!this.ᜁ)
			{
				goto IL_006C;
			}
			num = 1;
			break;
		default:
			if (false)
			{
			}
			num = 2;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0060;
			case 1:
				this.ᜃ();
				if (true)
				{
				}
				num = 0;
				continue;
			}
			break;
		}
		goto IL_0038;
		IL_0060:
		IL_006C:
		return this.ᜈ;
	}

	// Token: 0x06004152 RID: 16722 RVA: 0x00349004 File Offset: 0x00348004
	internal override float ᜉ()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			float num;
			for (;;)
			{
				num = 0f;
				IEnumerator enumerator = this.GetEnumerator();
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.\u1714() != 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_0151;
					case 1:
						goto IL_0060;
					case 2:
						try
						{
							num2 = 1;
							for (;;)
							{
								switch (num2)
								{
								case 2:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 4;
										continue;
									}
									sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
									num += sprᠡ.ᜇ().ᜉ();
									num2 = 0;
									continue;
								}
								case 3:
									goto IL_00D7;
								case 4:
									num2 = 3;
									continue;
								}
								IL_00B2:
								num2 = 2;
								continue;
								goto IL_00B2;
							}
							IL_00D7:
							goto IL_0043;
						}
						finally
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								IL_0120:
								num2 = 0;
								break;
							default:
								if (false)
								{
								}
								goto IL_010D;
							}
							IDisposable disposable;
							for (;;)
							{
								IL_00FA:
								switch (num2)
								{
								case 0:
									disposable.Dispose();
									num2 = 1;
									continue;
								case 1:
									goto IL_013A;
								case 2:
									goto IL_011D;
								}
								goto IL_010D;
							}
							IL_011D:
							if (disposable != null)
							{
								goto IL_0120;
							}
							IL_013A:
							goto EndFinally_5;
							IL_010D:
							disposable = enumerator as IDisposable;
							num2 = 2;
							goto IL_00FA;
							EndFinally_5:;
						}
						goto IL_013D;
						IL_0043:
						num2 = 0;
						continue;
					}
					break;
				}
			}
			IL_0060:
			IL_013D:
			return num / (float)this.\u1714();
			IL_0151:
			return 0f;
		}
		}
	}

	// Token: 0x06004153 RID: 16723 RVA: 0x00349178 File Offset: 0x00348178
	public virtual object \u1712()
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
		return this.ᜉ.Current;
	}

	// Token: 0x06004154 RID: 16724 RVA: 0x003491C0 File Offset: 0x003481C0
	sprᠡ spr\u25AA.\u1716()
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
		return this.ᜊ.ᜃ();
	}

	// Token: 0x06004155 RID: 16725 RVA: 0x00349208 File Offset: 0x00348208
	internal int \u1714()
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
		return this.ᜂ.ᜐ();
	}

	// Token: 0x06004156 RID: 16726 RVA: 0x00349250 File Offset: 0x00348250
	internal override bool ᜎ()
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

	// Token: 0x06004157 RID: 16727 RVA: 0x0034928C File Offset: 0x0034828C
	internal override string ᜏ()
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
		throw new NotImplementedException();
	}

	// Token: 0x06004158 RID: 16728 RVA: 0x003492CC File Offset: 0x003482CC
	internal override float ᜅ()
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
		throw new NotImplementedException();
	}

	// Token: 0x06004159 RID: 16729 RVA: 0x0034930C File Offset: 0x0034830C
	internal override bool ᜊ()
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
		throw new InvalidOperationException("");
	}

	// Token: 0x04002E64 RID: 11876
	private new bool ᜀ;

	// Token: 0x04002E65 RID: 11877
	private bool ᜁ;

	// Token: 0x04002E66 RID: 11878
	private new spr\u1DBB ᜂ;

	// Token: 0x04002E67 RID: 11879
	private RectangleF ᜃ;

	// Token: 0x04002E68 RID: 11880
	private PointF ᜄ;

	// Token: 0x04002E69 RID: 11881
	private float ᜅ;

	// Token: 0x04002E6A RID: 11882
	private Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement.FontStyle ᜆ;

	// Token: 0x04002E6B RID: 11883
	private PointF ᜇ;

	// Token: 0x04002E6C RID: 11884
	private float ᜈ;

	// Token: 0x04002E6D RID: 11885
	private IEnumerator ᜉ;

	// Token: 0x04002E6E RID: 11886
	private spr\u25AA ᜊ;
}
