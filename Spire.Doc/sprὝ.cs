using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;

// Token: 0x020003A2 RID: 930
internal class sprὝ : sprᢿ
{
	// Token: 0x0600348E RID: 13454 RVA: 0x00304430 File Offset: 0x00303430
	internal static spr\u1B70[] ᜃ(spr\u1B70 A_0)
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
		sprὝ sprὝ = new sprὝ();
		return sprὝ.ᜁ(A_0);
	}

	// Token: 0x0600348F RID: 13455 RVA: 0x00304478 File Offset: 0x00303478
	internal static spr\u1B70 ᜀ(spr\u1B70 A_0, float A_1)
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
		sprὝ sprὝ = new sprὝ();
		return sprὝ.ᜀ(A_0, new sprᢉ(1f, A_1));
	}

	// Token: 0x06003490 RID: 13456 RVA: 0x003044CC File Offset: 0x003034CC
	private spr\u1B70[] ᜁ(spr\u1B70 A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 16;
			for (;;)
			{
				ArrayList arrayList;
				switch (num)
				{
				case 0:
					goto IL_022C;
				case 1:
					if (A_0.ᜆ().ᜊ().Length == 2)
					{
						num = 25;
						continue;
					}
					goto IL_00B4;
				case 2:
					if (A_0.ᜆ().ᜊ() != sprὝ.ᜂ)
					{
						num = 12;
						continue;
					}
					goto IL_031D;
				case 3:
					num = 2;
					continue;
				case 4:
					goto IL_02B2;
				case 5:
					num = 17;
					continue;
				case 6:
					if (A_0.ᜆ().ᜊ().Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_031D;
				case 7:
					num = 6;
					continue;
				case 8:
					if (A_0.ᜆ().ᜆ() == PenAlignment.Inset)
					{
						num = 4;
						continue;
					}
					num = 18;
					continue;
				case 9:
					goto IL_022C;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0358;
					default:
					{
						if (false)
						{
						}
						if (!sprὝ.ᜀ(A_0.ᜆ(), arrayList))
						{
							num = 20;
							continue;
						}
						this.ᜁ = new spr\u1B70[arrayList.Count];
						int num2 = 0;
						num = 9;
						continue;
					}
					}
					break;
				case 11:
					goto IL_0250;
				case 12:
					num = 1;
					continue;
				case 13:
					goto IL_0353;
				case 14:
					num = 8;
					continue;
				case 15:
				{
					int num2;
					if (num2 >= arrayList.Count)
					{
						num = 11;
						continue;
					}
					this.ᜁ[num2] = this.ᜀ(A_0, (sprᢉ)arrayList[num2]);
					num2++;
					num = 0;
					continue;
				}
				case 17:
					if (A_0.ᜆ().ᜊ()[1] == 1f)
					{
						num = 24;
						continue;
					}
					goto IL_00B4;
				case 18:
					if (A_0.ᜆ().ᜊ() != null)
					{
						if (true)
						{
						}
						num = 7;
						continue;
					}
					goto IL_031D;
				case 19:
					if (A_0.ᜆ().ᜇ() == DashCap.Round)
					{
						num = 13;
						continue;
					}
					goto IL_013F;
				case 20:
					goto IL_0187;
				case 21:
					if (A_0.ᜆ().ᜊ()[0] == 0f)
					{
						num = 5;
						continue;
					}
					goto IL_00B4;
				case 22:
					num = 19;
					continue;
				case 23:
					if (A_0.ᜆ().ᜍ() == DashStyle.Dot)
					{
						num = 22;
						continue;
					}
					goto IL_013F;
				case 24:
					goto IL_01E8;
				case 25:
					num = 21;
					continue;
				}
				if (A_0.ᜆ() != null)
				{
					num = 14;
					continue;
				}
				break;
				IL_00B4:
				num = 23;
				continue;
				IL_013F:
				arrayList = new ArrayList();
				num = 10;
				continue;
				IL_022C:
				num = 15;
			}
			IL_0132:
			return new spr\u1B70[] { A_0 };
			IL_0187:
			return new spr\u1B70[] { A_0 };
			IL_01E8:
			goto IL_031D;
			IL_0250:
			goto IL_0358;
			IL_02B2:
			goto IL_0132;
			IL_031D:
			return new spr\u1B70[] { A_0 };
			IL_0353:
			return new spr\u1B70[] { A_0 };
			IL_0358:
			return this.ᜁ;
		}
		}
	}

	// Token: 0x06003491 RID: 13457 RVA: 0x00304838 File Offset: 0x00303838
	private spr\u1B70 ᜀ(spr\u1B70 A_0, sprᢉ A_1)
	{
		spr\u1B70 spr_u1B;
		try
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜀ = new spr\u211F(A_0, A_1);
			A_0.ᜀ(this);
			spr_u1B = this.ᜀ.ᜂ();
		}
		catch (Exception)
		{
			spr_u1B = new spr\u1B70();
		}
		if (true)
		{
		}
		return spr_u1B;
	}

	// Token: 0x06003492 RID: 13458 RVA: 0x003048B0 File Offset: 0x003038B0
	public override void ᜀ(spr\u1926 A_0)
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
		this.ᜀ.ᜁ(A_0);
	}

	// Token: 0x06003493 RID: 13459 RVA: 0x003048F8 File Offset: 0x003038F8
	public override void ᜁ(spr\u1926 A_0)
	{
		int num = 1;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				goto IL_007A;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				if (!A_0.ᜁ())
				{
					num = 0;
					continue;
				}
				goto IL_007C;
			case 3:
				num = 2;
				continue;
			}
			if (A_0.ᜉ() <= 1)
			{
				break;
			}
			num = 3;
		}
		return;
		IL_007A:
		return;
		IL_007C:
		this.ᜆ();
	}

	// Token: 0x06003494 RID: 13460 RVA: 0x00304988 File Offset: 0x00303988
	public override void ᜀ(sprᴎ A_0)
	{
		for (;;)
		{
			IL_0042:
			spr\u211F spr_u211F = this.ᜀ;
			spr_u211F.ᜀ(spr_u211F.ᜋ() + 1);
			sprᴎ sprᴎ = this.ᜁ(A_0, this.ᜀ.ᜌ().ᜀ());
			int num = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0042;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						if (sprᴎ != null)
						{
							num = 1;
							continue;
						}
						return;
					case 1:
						this.ᜀ.ᜁ().ᜁ(sprᴎ);
						num = 2;
						continue;
					case 2:
						return;
					}
					goto IL_0042;
				}
			}
		}
	}

	// Token: 0x06003495 RID: 13461 RVA: 0x00304A38 File Offset: 0x00303A38
	public override void ᜀ(spr\u17F0 A_0)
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
		spr\u211F spr_u211F = this.ᜀ;
		spr_u211F.ᜀ(spr_u211F.ᜋ() + 1);
		spr\u17F0[] array = this.ᜀ(A_0, this.ᜀ.ᜌ().ᜀ());
		this.ᜀ.ᜁ().ᜀ(array);
	}

	// Token: 0x06003496 RID: 13462 RVA: 0x00304AB0 File Offset: 0x00303AB0
	private void ᜆ()
	{
		while (this.ᜀ.ᜆ())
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
				this.ᜅ();
				return;
			}
		}
		this.ᜄ();
	}

	// Token: 0x06003497 RID: 13463 RVA: 0x00304B08 File Offset: 0x00303B08
	private void ᜅ()
	{
		while (this.ᜀ.ᜉ())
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
				this.ᜀ();
				return;
			}
		}
		this.ᜁ();
	}

	// Token: 0x06003498 RID: 13464 RVA: 0x00304B60 File Offset: 0x00303B60
	private void ᜄ()
	{
		for (;;)
		{
			if (true)
			{
			}
			if (!this.ᜀ.ᜉ())
			{
				goto IL_003A;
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
		this.ᜂ();
		return;
		IL_003A:
		this.ᜃ();
	}

	// Token: 0x06003499 RID: 13465 RVA: 0x00304BB8 File Offset: 0x00303BB8
	private void ᜃ()
	{
		spr\u2415 spr_u;
		for (;;)
		{
			spr_u = spr\u24F7.ᜀ(this.ᜀ.ᜊ(), this.ᜀ.ᜀ(), true);
			if (!spr_u.ᜅ())
			{
				goto IL_0076;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_003B;
			}
		}
		IL_003B:
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜀ.ᜁ().ᜂ(new PointF[] { spr_u.ᜁ() });
		return;
		IL_0076:
		spr\u187D[] array = spr_u.ᜄ();
		spr\u187D[] array2 = spr_u.ᜃ();
		this.ᜀ.ᜁ(array);
		this.ᜀ.ᜀ(array2);
	}

	// Token: 0x0600349A RID: 13466 RVA: 0x00304C6C File Offset: 0x00303C6C
	private void ᜂ()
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
		spr\u187D[] array = spr\u24F7.ᜀ((sprᴎ)this.ᜀ.ᜅ(), this.ᜀ.ᜊ(), false);
		this.ᜀ.ᜁ(array);
	}

	// Token: 0x0600349B RID: 13467 RVA: 0x00304CD8 File Offset: 0x00303CD8
	private void ᜁ()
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
		spr\u187D[] array = spr\u24F7.ᜀ(this.ᜀ.ᜃ(), this.ᜀ.ᜀ(), true);
		this.ᜀ.ᜀ(array);
	}

	// Token: 0x0600349C RID: 13468 RVA: 0x00304D3C File Offset: 0x00303D3C
	private void ᜀ()
	{
		switch (0)
		{
		default:
		{
			int num = 6;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					if (((sprᴎ)this.ᜀ.ᜅ()).ᜀ().Count < 2)
					{
						num = 2;
						continue;
					}
					sprᴎ sprᴎ = (sprᴎ)this.ᜀ.ᜅ();
					spr\u1B7C spr_u1B7C = new spr\u1B7C((PointF)this.ᜀ.ᜃ().ᜀ()[0], (PointF)this.ᜀ.ᜃ().ᜀ()[1]);
					spr\u1B7C spr_u1B7C2 = new spr\u1B7C((PointF)sprᴎ.ᜀ()[sprᴎ.ᜀ().Count - 2], (PointF)sprᴎ.ᜀ()[sprᴎ.ᜀ().Count - 1]);
					PointF[] array = new PointF[] { PointF.Empty };
					bool flag = spr\u1B7C.ᜀ(spr_u1B7C, spr_u1B7C2, array, true);
					goto IL_011A;
				}
				case 1:
					num = 0;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_011A;
					default:
						goto IL_019C;
					}
					break;
				case 3:
					return;
				case 4:
				{
					PointF[] array;
					this.ᜀ.ᜃ().ᜀ()[0] = array[0];
					sprᴎ sprᴎ;
					((sprᴎ)this.ᜀ.ᜅ()).ᜀ()[sprᴎ.ᜀ().Count - 1] = array[0];
					num = 3;
					continue;
				}
				case 5:
				{
					bool flag;
					if (flag)
					{
						if (true)
						{
						}
						num = 4;
						continue;
					}
					return;
				}
				}
				if (this.ᜀ.ᜃ().ᜀ().Count >= 2)
				{
					num = 1;
					continue;
				}
				break;
				IL_011A:
				num = 5;
			}
			return;
			IL_019C:
			if (false)
			{
			}
			return;
		}
		}
	}

	// Token: 0x0600349D RID: 13469 RVA: 0x00304F5C File Offset: 0x00303F5C
	private sprᴎ ᜁ(sprᴎ A_0, float A_1)
	{
		sprᴎ sprᴎ;
		for (;;)
		{
			int count = A_0.ᜀ().Count;
			int num = 7;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_00EE;
				case 1:
					num = 4;
					continue;
				case 2:
					goto IL_0089;
				case 3:
					return A_0;
				case 4:
					goto IL_0074;
				case 5:
				{
					int num2;
					switch (num2)
					{
					case 1:
						sprᴎ = this.ᜁ(A_0);
						num = 0;
						continue;
					case 2:
						sprᴎ = this.ᜀ(A_0, A_1);
						num = 6;
						continue;
					default:
						num = 1;
						continue;
					}
					break;
				}
				case 6:
					goto IL_0063;
				case 7:
					if (count < 1)
					{
						num = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0074;
					default:
					{
						if (false)
						{
						}
						int num2 = count;
						num = 5;
						continue;
					}
					}
					break;
				}
				break;
				IL_0074:
				sprᴎ = this.ᜀ(A_0, count, A_1);
				num = 2;
			}
		}
		return A_0;
		IL_0063:
		IL_0089:
		IL_00EE:
		this.ᜀ(A_0, sprᴎ);
		return sprᴎ;
	}

	// Token: 0x0600349E RID: 13470 RVA: 0x00305064 File Offset: 0x00304064
	private sprᴎ ᜁ(sprᴎ A_0)
	{
		switch (0)
		{
		default:
		{
			PointF pointF;
			PointF pointF2;
			for (;;)
			{
				pointF = PointF.Empty;
				pointF2 = PointF.Empty;
				int num = 9;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						sprᴎ sprᴎ = (sprᴎ)this.ᜀ.ᜅ();
						pointF2 = (PointF)sprᴎ.ᜀ()[sprᴎ.ᜀ().Count - 1];
						if (true)
						{
						}
						num = 8;
						continue;
					}
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0102;
						default:
							if (false)
							{
							}
							pointF = ((spr\u17F0)this.ᜀ.ᜇ()).ᜀ().ᜀ();
							num = 3;
							continue;
						}
						break;
					case 2:
						if (this.ᜀ.ᜅ() is sprᴎ)
						{
							num = 0;
							continue;
						}
						goto IL_01F0;
					case 3:
						if (this.ᜀ.ᜅ() is spr\u17F0)
						{
							num = 5;
							continue;
						}
						goto IL_01F0;
					case 4:
						goto IL_01EB;
					case 5:
						pointF2 = ((spr\u17F0)this.ᜀ.ᜅ()).ᜀ().ᜀ();
						num = 4;
						continue;
					case 6:
						goto IL_0102;
					case 7:
						if (this.ᜀ.ᜇ() is sprᴎ)
						{
							num = 6;
							continue;
						}
						goto IL_01F0;
					case 8:
						goto IL_01BE;
					case 9:
						if (this.ᜀ.ᜇ() is spr\u17F0)
						{
							num = 1;
							continue;
						}
						num = 7;
						continue;
					}
					break;
					IL_0102:
					sprᴎ sprᴎ2 = (sprᴎ)this.ᜀ.ᜇ();
					pointF = (PointF)sprᴎ2.ᜀ()[sprᴎ2.ᜀ().Count - 1];
					num = 2;
				}
			}
			IL_01BE:
			IL_01EB:
			IL_01F0:
			float num2 = pointF2.X - pointF.X;
			float num3 = pointF2.Y - pointF.Y;
			PointF pointF3 = (PointF)A_0.ᜀ()[0];
			PointF pointF4 = new PointF(pointF3.X + num2, pointF3.Y + num3);
			return new sprᴎ(new PointF[] { pointF4 });
		}
		}
	}

	// Token: 0x0600349F RID: 13471 RVA: 0x003052D0 File Offset: 0x003042D0
	private sprᴎ ᜀ(sprᴎ A_0, float A_1)
	{
		int num = 0;
		switch (num)
		{
		default:
		{
			spr\u1B7C spr_u1B7C2;
			PointF[] array2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				for (;;)
				{
					IL_0036:
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						A_1 *= -1f;
						num = 2;
						continue;
					case 1:
						if (this.ᜀ((PointF)A_0.ᜀ()[0], (PointF)A_0.ᜀ()[1]))
						{
							num = 0;
							continue;
						}
						goto IL_00EE;
					case 2:
						goto IL_00EC;
					}
					goto IL_0051;
				}
				IL_00EC:
				IL_00EE:
				spr\u1B7C spr_u1B7C = spr_u1B7C2.ᜁ(A_1);
				spr\u1B7C spr_u1B7C3 = spr_u1B7C2.ᜃ((PointF)A_0.ᜀ()[0]);
				spr\u1B7C spr_u1B7C4 = spr_u1B7C2.ᜃ((PointF)A_0.ᜀ()[1]);
				PointF[] array = new PointF[]
				{
					PointF.Empty,
					PointF.Empty
				};
				spr\u1B7C.ᜁ(spr_u1B7C, spr_u1B7C3, array2);
				array[0] = array2[0];
				spr\u1B7C.ᜁ(spr_u1B7C, spr_u1B7C4, array2);
				array[1] = array2[0];
				return new sprᴎ(array);
			}
			default:
				if (false)
				{
				}
				break;
			}
			IL_0051:
			array2 = new PointF[] { PointF.Empty };
			spr_u1B7C2 = new spr\u1B7C((PointF)A_0.ᜀ()[0], (PointF)A_0.ᜀ()[1]);
			num = 1;
			goto IL_0036;
		}
		}
	}

	// Token: 0x060034A0 RID: 13472 RVA: 0x00305480 File Offset: 0x00304480
	private sprᴎ ᜀ(sprᴎ A_0, int A_1, float A_2)
	{
		bool flag;
		for (;;)
		{
			IL_003A:
			flag = this.ᜀ.ᜄ();
			int num = 2;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003A;
				default:
					if (false)
					{
					}
					switch (num)
					{
					case 0:
						A_1--;
						flag = true;
						num = 1;
						continue;
					case 1:
						goto IL_0095;
					case 2:
						if (sprὍ.ᜀ((PointF)A_0.ᜀ()[0], (PointF)A_0.ᜀ()[A_1 - 1]))
						{
							num = 0;
							continue;
						}
						goto IL_0097;
					}
					goto IL_003A;
				}
			}
		}
		IL_0095:
		IL_0097:
		if (true)
		{
		}
		ArrayList arrayList = new ArrayList(A_1);
		this.ᜀ(A_0, arrayList, A_1, A_2);
		sprᴎ sprᴎ = new sprᴎ(this.ᜀ(A_0, (spr\u1B7C[])arrayList.ToArray(typeof(spr\u1B7C)), A_2, A_1));
		this.ᜀ.ᜀ(flag);
		return sprᴎ;
	}

	// Token: 0x060034A1 RID: 13473 RVA: 0x00305570 File Offset: 0x00304570
	private void ᜀ(sprᴎ A_0, ArrayList A_1, int A_2, float A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_003B:
				int num = 0;
				for (;;)
				{
					IL_003D:
					if (true)
					{
					}
					int num2 = 5;
					for (;;)
					{
						float num3;
						spr\u1B7C spr_u1B7C;
						switch (num2)
						{
						case 0:
						{
							bool flag2;
							bool flag = this.ᜀ((PointF)A_0.ᜀ()[num], (PointF)A_0.ᜀ()[flag2 ? 0 : (num + 1)]);
							num3 = A_3;
							num2 = 4;
							continue;
						}
						case 1:
						{
							if (num >= A_2)
							{
								num2 = 3;
								continue;
							}
							bool flag2 = num == A_2 - 1;
							num2 = 8;
							continue;
						}
						case 2:
							goto IL_0137;
						case 3:
							return;
						case 4:
						{
							bool flag;
							if (flag)
							{
								num2 = 6;
								continue;
							}
							goto IL_0137;
						}
						case 5:
							goto IL_0158;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_003D;
							default:
								if (false)
								{
								}
								num3 *= -1f;
								num2 = 2;
								continue;
							}
							break;
						case 7:
							goto IL_0158;
						case 8:
						{
							bool flag2;
							spr_u1B7C = new spr\u1B7C((PointF)A_0.ᜀ()[num], (PointF)A_0.ᜀ()[flag2 ? 0 : (num + 1)]);
							num2 = 0;
							continue;
						}
						}
						goto IL_003B;
						IL_0137:
						A_1.Add(spr_u1B7C.ᜁ(num3));
						num++;
						num2 = 7;
						continue;
						IL_0158:
						num2 = 1;
					}
				}
			}
			return;
		}
	}

	// Token: 0x060034A2 RID: 13474 RVA: 0x003056F8 File Offset: 0x003046F8
	private PointF[] ᜀ(sprᴎ A_0, spr\u1B7C[] A_1, float A_2, int A_3)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00F7:
			num = 2;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_0087;
			}
			break;
		}
		int num2;
		PointF[] array;
		PointF[] array2;
		for (;;)
		{
			IL_002C:
			bool flag;
			bool flag5;
			switch (num)
			{
			case 0:
				if (flag)
				{
					num = 13;
					continue;
				}
				num = 3;
				continue;
			case 1:
				goto IL_0271;
			case 2:
			{
				bool flag2;
				if (!flag2)
				{
					num = 14;
					continue;
				}
				num = 20;
				continue;
			}
			case 3:
			{
				bool flag2;
				bool flag3 = spr\u1B7C.ᜀ(A_1[num2], A_1[flag2 ? 0 : (num2 + 1)], array, true);
				num = 18;
				continue;
			}
			case 4:
			{
				bool flag2;
				array2[flag2 ? 0 : (num2 + 1)] = array[0];
				num2++;
				num = 15;
				continue;
			}
			case 5:
			{
				bool flag2;
				spr\u1B7C spr_u1B7C = new spr\u1B7C((PointF)A_0.ᜀ()[flag2 ? 0 : (A_3 - 2)], (PointF)A_0.ᜀ()[flag2 ? 1 : (A_3 - 1)]).ᜃ((PointF)A_0.ᜀ()[flag2 ? 0 : (A_3 - 1)]);
				num = 16;
				continue;
			}
			case 6:
				if (!this.ᜀ.ᜄ())
				{
					num = 8;
					continue;
				}
				num = 12;
				continue;
			case 7:
				goto IL_02B3;
			case 8:
				goto IL_00F7;
			case 9:
				this.ᜀ(A_0, A_2, A_1, num2, array);
				num = 1;
				continue;
			case 10:
			{
				if (num2 >= A_1.Length)
				{
					num = 19;
					continue;
				}
				bool flag2 = num2 == A_1.Length - 1;
				bool flag4 = num2 == A_1.Length - 2;
				num = 6;
				continue;
			}
			case 11:
			{
				bool flag4;
				flag5 = flag4;
				goto IL_0144;
			}
			case 12:
				flag5 = false;
				goto IL_0144;
			case 13:
				num = 5;
				continue;
			case 14:
				num = 11;
				continue;
			case 15:
				goto IL_02B3;
			case 16:
			{
				bool flag2;
				spr\u1B7C spr_u1B7C;
				spr\u1B7C.ᜁ(A_1[flag2 ? 0 : (A_3 - 2)], spr_u1B7C, array);
				if (true)
				{
				}
				num = 17;
				continue;
			}
			case 17:
				goto IL_0271;
			case 18:
			{
				bool flag3;
				if (!flag3)
				{
					num = 9;
					continue;
				}
				goto IL_0271;
			}
			case 19:
				return array2;
			case 20:
				flag5 = true;
				goto IL_0144;
			}
			goto IL_0087;
			IL_0144:
			flag = flag5;
			num = 0;
			continue;
			IL_0271:
			num = 4;
			continue;
			IL_02B3:
			num = 10;
		}
		return array2;
		IL_0087:
		array = new PointF[] { PointF.Empty };
		array2 = new PointF[A_3];
		num2 = 0;
		num = 7;
		goto IL_002C;
	}

	// Token: 0x060034A3 RID: 13475 RVA: 0x003059E8 File Offset: 0x003049E8
	private void ᜀ(sprᴎ A_0, float A_1, spr\u1B7C[] A_2, int A_3, PointF[] A_4)
	{
		float num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				for (;;)
				{
					bool flag = A_3 == A_0.ᜀ().Count - 1;
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							bool flag2;
							if (!flag2)
							{
								if (true)
								{
								}
								num = 1;
								continue;
							}
							goto IL_00D9;
						}
						case 1:
							num2 *= -1f;
							num = 2;
							continue;
						case 2:
							goto IL_0093;
						case 3:
						{
							bool flag2 = this.ᜀ((PointF)A_0.ᜀ()[A_3], (PointF)A_0.ᜀ()[flag ? 0 : (A_3 + 1)]);
							num2 = A_1;
							num = 0;
							continue;
						}
						}
						break;
					}
				}
				IL_0093:
				break;
			}
			break;
		}
		IL_00D9:
		spr\u1B7C spr_u1B7C = A_2[A_3].ᜁ(num2);
		spr\u1B7C spr_u1B7C2 = spr_u1B7C.ᜃ((PointF)A_0.ᜀ()[A_3]);
		spr\u1B7C.ᜁ(A_2[A_3], spr_u1B7C2.ᜁ(num2), A_4);
	}

	// Token: 0x060034A4 RID: 13476 RVA: 0x00305B08 File Offset: 0x00304B08
	private spr\u17F0[] ᜀ(spr\u17F0 A_0, float A_1)
	{
		spr\u187D[] array2;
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
			switch (0)
			{
			default:
				for (;;)
				{
					spr\u187D[] array = A_0.ᜀ().ᜁ();
					array2 = new spr\u187D[array.Length];
					int num = 0;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0070;
						case 1:
							if (num >= array.Length)
							{
								num2 = 3;
								continue;
							}
							array2[num] = this.ᜀ(array[num], A_1);
							num++;
							num2 = 2;
							continue;
						case 2:
							goto IL_0070;
						case 3:
							goto IL_0092;
						}
						break;
						IL_0070:
						num2 = 1;
					}
				}
				IL_0092:
				break;
			}
			break;
		}
		spr\u24F7.ᜀ(array2);
		array2 = this.ᜂ(array2);
		return this.ᜀ(A_0, array2);
	}

	// Token: 0x060034A5 RID: 13477 RVA: 0x00305BF0 File Offset: 0x00304BF0
	private spr\u187D ᜀ(spr\u187D A_0, float A_1)
	{
		switch (0)
		{
		default:
		{
			float num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0164:
				num *= -1f;
				num2 = 1;
				break;
			case 1:
				goto IL_002E;
			default:
				goto IL_002E;
			}
			spr\u1B7C spr_u1B7C;
			PointF[] array;
			PointF pointF;
			for (;;)
			{
				IL_0036:
				switch (num2)
				{
				case 0:
					goto IL_010B;
				case 1:
					goto IL_0109;
				case 2:
					num *= -1f;
					num2 = 0;
					continue;
				case 3:
					if (this.ᜀ(A_0.ᜂ(), A_0.ᜀ()))
					{
						if (true)
						{
						}
						num2 = 5;
						continue;
					}
					goto IL_017E;
				case 4:
					if (this.ᜀ(A_0.ᜁ(), A_0.ᜂ()))
					{
						num2 = 2;
						continue;
					}
					goto IL_010B;
				case 5:
					goto IL_0164;
				}
				goto IL_0055;
				IL_010B:
				spr_u1B7C.ᜀ(A_0.ᜁ(), num, array);
				pointF = array[0];
				num = A_1;
				num2 = 3;
			}
			IL_0109:
			IL_017E:
			spr\u1B7C spr_u1B7C2;
			spr_u1B7C2.ᜀ(A_0.ᜀ(), num, array);
			PointF pointF2 = array[0];
			spr\u1B7C spr_u1B7C3;
			spr\u1B7C spr_u1B7C4;
			PointF pointF3 = sprὝ.ᜀ(A_0, spr_u1B7C3, spr_u1B7C4, pointF, pointF2);
			spr\u187D spr_u187D;
			spr_u187D.ᜀ(pointF);
			spr_u187D.ᜂ(pointF2);
			spr_u187D.ᜁ(pointF3);
			return spr_u187D;
			IL_002E:
			if (false)
			{
			}
			IL_0055:
			spr_u187D = default(spr\u187D);
			spr_u1B7C3 = new spr\u1B7C(A_0.ᜁ(), A_0.ᜂ());
			spr_u1B7C4 = new spr\u1B7C(A_0.ᜀ(), A_0.ᜂ());
			spr_u1B7C = spr_u1B7C3.ᜃ(A_0.ᜁ());
			spr_u1B7C2 = spr_u1B7C4.ᜃ(A_0.ᜀ());
			array = new PointF[] { PointF.Empty };
			num = A_1;
			num2 = 4;
			goto IL_0036;
		}
		}
	}

	// Token: 0x060034A6 RID: 13478 RVA: 0x00305DC8 File Offset: 0x00304DC8
	private static PointF ᜀ(spr\u187D A_0, spr\u1B7C A_1, spr\u1B7C A_2, PointF A_3, PointF A_4)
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
			switch (0)
			{
			}
			break;
		}
		PointF[] array;
		for (;;)
		{
			array = new PointF[] { PointF.Empty };
			bool flag = spr\u1B7C.ᜀ(A_1, A_2);
			spr\u1B7C spr_u1B7C = A_1.ᜄ(A_3);
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					spr\u1B7C spr_u1B7C2 = A_1.ᜃ(A_0.ᜂ());
					spr\u1B7C.ᜁ(spr_u1B7C, spr_u1B7C2, array);
					num = 1;
					continue;
				}
				case 1:
					goto IL_00D4;
				case 2:
					goto IL_00B0;
				case 3:
				{
					if (flag)
					{
						num = 0;
						continue;
					}
					spr\u1B7C spr_u1B7C3 = A_2.ᜄ(A_4);
					spr\u1B7C.ᜁ(spr_u1B7C, spr_u1B7C3, array);
					num = 2;
					continue;
				}
				}
				break;
			}
		}
		IL_00B0:
		IL_00D4:
		if (true)
		{
		}
		return array[0];
	}

	// Token: 0x060034A7 RID: 13479 RVA: 0x00305EC0 File Offset: 0x00304EC0
	private spr\u187D[] ᜂ(spr\u187D[] A_0)
	{
		int num = 6;
		for (;;)
		{
			spr\u187D[] array;
			switch (num)
			{
			case 0:
				if (!this.ᜀ.ᜉ())
				{
					goto IL_0096;
				}
				num = 3;
				continue;
			case 1:
				array = this.ᜁ(A_0);
				goto IL_00A0;
			case 2:
				num = 1;
				continue;
			case 3:
				array = this.ᜀ(A_0);
				goto IL_00A0;
			case 4:
				num = 0;
				continue;
			case 5:
				return A_0;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0096;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			if (this.ᜀ.ᜅ() != null)
			{
				num = 4;
				continue;
			}
			break;
			IL_0096:
			num = 2;
			continue;
			IL_00A0:
			A_0 = array;
			if (true)
			{
			}
			num = 5;
		}
		return A_0;
	}

	// Token: 0x060034A8 RID: 13480 RVA: 0x00305F90 File Offset: 0x00304F90
	private spr\u187D[] ᜁ(spr\u187D[] A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u2415 spr_u = spr\u24F7.ᜀ(this.ᜀ.ᜀ(), A_0, false);
				int num = 7;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
					{
						spr\u187D[] array;
						if (num2 >= array.Length)
						{
							num = 5;
							continue;
						}
						if (true)
						{
						}
						A_0[num2] = array[array.Length - 1 - num2];
						num2++;
						num = 6;
						continue;
					}
					case 1:
					{
						spr\u187D[] array;
						if (array.Length != A_0.Length)
						{
							num = 2;
							continue;
						}
						goto IL_0185;
					}
					case 2:
					{
						spr\u187D[] array;
						A_0 = new spr\u187D[array.Length];
						num = 3;
						continue;
					}
					case 3:
						goto IL_0185;
					case 4:
						goto IL_00E7;
					case 5:
						return A_0;
					case 6:
						goto IL_00E7;
					case 7:
						if (spr_u.ᜅ())
						{
							num = 9;
							continue;
						}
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
							spr\u187D[] array2 = spr_u.ᜄ();
							spr\u187D[] array = spr_u.ᜃ();
							array2[array2.Length - 1].ᜂ(array[array.Length - 1].ᜁ());
							this.ᜀ.ᜀ(array2);
							num = 1;
							continue;
						}
						}
						break;
					case 8:
						return A_0;
					case 9:
						this.ᜀ(spr_u, A_0);
						num = 8;
						continue;
					}
					break;
					IL_00E7:
					num = 0;
					continue;
					IL_0185:
					num2 = 0;
					num = 4;
				}
			}
			return A_0;
		}
	}

	// Token: 0x060034A9 RID: 13481 RVA: 0x00306138 File Offset: 0x00305138
	private void ᜀ(spr\u2415 A_0, spr\u187D[] A_1)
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
		PointF pointF = spr\u24F7.ᜀ(A_1, false, new PointF[]
		{
			A_1[A_1.Length - 1].ᜂ(),
			A_1[A_1.Length - 1].ᜁ()
		}, A_0.ᜁ());
		this.ᜀ.ᜁ().ᜂ(new PointF[] { pointF });
	}

	// Token: 0x060034AA RID: 13482 RVA: 0x003061E8 File Offset: 0x003051E8
	private spr\u187D[] ᜀ(spr\u187D[] A_0)
	{
		for (;;)
		{
			spr\u187D[] array = spr\u24F7.ᜀ((sprᴎ)this.ᜀ.ᜅ(), A_0, false);
			int num = 1;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					if (num2 >= array.Length)
					{
						num = 2;
						continue;
					}
					A_0[num2] = array[array.Length - 1 - num2];
					num2++;
					num = 3;
					continue;
				case 1:
					if (array.Length != A_0.Length)
					{
						num = 5;
						continue;
					}
					goto IL_008F;
				case 2:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0091;
					default:
						goto IL_00F1;
					}
					break;
				case 3:
					goto IL_00B5;
				case 4:
					goto IL_00B5;
				case 5:
					A_0 = new spr\u187D[array.Length];
					num = 6;
					continue;
				case 6:
					goto IL_008F;
				}
				break;
				IL_0091:
				num = 4;
				continue;
				IL_008F:
				num2 = 0;
				goto IL_0091;
				IL_00B5:
				num = 0;
			}
		}
		IL_00F1:
		if (false)
		{
		}
		return A_0;
	}

	// Token: 0x060034AB RID: 13483 RVA: 0x003062F0 File Offset: 0x003052F0
	private void ᜀ(sprᴎ A_0, sprᴎ A_1)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00AD;
			case 1:
				spr\u24F7.ᜀ(A_1, (sprᴎ)this.ᜀ.ᜅ());
				num = 3;
				continue;
			case 2:
			{
				if (this.ᜀ.ᜉ())
				{
					num = 1;
					continue;
				}
				spr\u187D[] array = spr\u24F7.ᜀ(A_1, this.ᜀ.ᜀ(), true);
				this.ᜀ.ᜀ(array);
				this.ᜀ.ᜀ(array[array.Length - 1]);
				num = 0;
				continue;
			}
			case 3:
				goto IL_00D0;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D2;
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
			case 5:
				goto IL_00D2;
			}
			if (this.ᜀ.ᜅ() != null)
			{
				num = 5;
				continue;
			}
			break;
			IL_00D2:
			num = 2;
		}
		IL_00AD:
		IL_00D0:
		this.ᜀ.ᜀ(A_1, A_0);
	}

	// Token: 0x060034AC RID: 13484 RVA: 0x00306410 File Offset: 0x00305410
	private spr\u17F0[] ᜀ(spr\u17F0 A_0, spr\u187D[] A_1)
	{
		if (true)
		{
		}
		spr\u17F0[] array;
		int num;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0073:
			array[num] = new spr\u17F0(A_1[num].ᜁ(), A_1[num].ᜂ(), A_1[num].ᜀ());
			num++;
			num2 = 2;
			break;
		default:
			if (false)
			{
			}
			goto IL_0046;
		}
		for (;;)
		{
			IL_0030:
			switch (num2)
			{
			case 0:
				if (num >= A_1.Length)
				{
					num2 = 3;
					continue;
				}
				goto IL_0073;
			case 1:
				goto IL_005B;
			case 2:
				goto IL_005B;
			case 3:
				goto IL_0071;
			}
			goto IL_0046;
			IL_005B:
			num2 = 0;
		}
		IL_0071:
		this.ᜀ.ᜀ(A_1, array, A_0);
		return array;
		IL_0046:
		array = new spr\u17F0[A_1.Length];
		num = 0;
		num2 = 1;
		goto IL_0030;
	}

	// Token: 0x060034AD RID: 13485 RVA: 0x003064DC File Offset: 0x003054DC
	private bool ᜀ(PointF A_0, PointF A_1)
	{
		float num;
		float num2;
		for (;;)
		{
			num = A_1.X - A_0.X;
			num2 = A_1.Y - A_0.Y;
			int num3 = 4;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_0080;
				case 1:
					num *= -1f;
					num2 *= -1f;
					num3 = 0;
					continue;
				case 2:
					if (num != 0f)
					{
						num3 = 3;
						continue;
					}
					goto IL_00CF;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0080;
					default:
						goto IL_0071;
					}
					break;
				case 4:
					if (!this.ᜀ.ᜈ())
					{
						num3 = 1;
						continue;
					}
					goto IL_0080;
				}
				break;
				IL_0080:
				if (true)
				{
				}
				num3 = 2;
			}
		}
		IL_0071:
		if (false)
		{
		}
		return num > 0f;
		IL_00CF:
		return num2 < 0f;
	}

	// Token: 0x060034AE RID: 13486 RVA: 0x003065C0 File Offset: 0x003055C0
	private static bool ᜀ(spr\u23F1 A_0, ArrayList A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num;
				float num2;
				float num3;
				bool flag;
				int num4;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00B7:
					num = 0;
					break;
				default:
					if (false)
					{
					}
					num2 = 0f;
					num3 = A_0.ᜀ() / 2f;
					flag = false;
					num4 = 0;
					num = 6;
					break;
				}
				for (;;)
				{
					float num6;
					switch (num)
					{
					case 0:
					{
						float num5 = (num6 - num2) * A_0.ᜀ();
						float num7 = A_0.ᜀ() * (num6 + num2) / 2f;
						float num8 = num7 - num3;
						A_1.Add(new sprᢉ(num5, num8));
						flag = false;
						num = 4;
						continue;
					}
					case 1:
						num = 10;
						continue;
					case 2:
						goto IL_017C;
					case 3:
						if (num6 >= 0f)
						{
							num = 1;
							continue;
						}
						return false;
					case 4:
						goto IL_00EE;
					case 5:
						if (flag)
						{
							goto IL_00B7;
						}
						flag = true;
						if (true)
						{
						}
						num = 9;
						continue;
					case 6:
						goto IL_017C;
					case 7:
						if (num4 >= A_0.ᜊ().Length)
						{
							num = 11;
							continue;
						}
						num6 = A_0.ᜊ()[num4];
						num = 3;
						continue;
					case 8:
						if (num6 < num2)
						{
							num = 13;
							continue;
						}
						num = 5;
						continue;
					case 9:
						goto IL_00EE;
					case 10:
						if (num6 <= 1f)
						{
							num = 12;
							continue;
						}
						return false;
					case 11:
						return true;
					case 12:
						num = 8;
						continue;
					case 13:
						goto IL_01D0;
					}
					break;
					IL_00EE:
					num2 = num6;
					num4++;
					num = 2;
					continue;
					IL_017C:
					num = 7;
				}
			}
			return true;
			IL_01D0:
			return false;
		}
	}

	// Token: 0x060034B0 RID: 13488 RVA: 0x003067B4 File Offset: 0x003057B4
	// Note: this type is marked as 'beforefieldinit'.
	static sprὝ()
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
		sprὝ.ᜂ = new float[0];
	}

	// Token: 0x0400285B RID: 10331
	private new spr\u211F ᜀ;

	// Token: 0x0400285C RID: 10332
	private new spr\u1B70[] ᜁ;

	// Token: 0x0400285D RID: 10333
	internal new static readonly float[] ᜂ;
}
