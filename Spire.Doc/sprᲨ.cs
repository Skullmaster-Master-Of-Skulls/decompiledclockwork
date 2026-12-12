using System;
using System.Collections;
using System.Drawing;
using System.Reflection;
using Spire.CompoundFile.Doc;
using Spire.Doc.Fields.Shape.Ps.Wrapping;

// Token: 0x02000374 RID: 884
[DefaultMember("Item")]
internal class sprᲨ
{
	// Token: 0x0600318D RID: 12685 RVA: 0x002DE4D4 File Offset: 0x002DD4D4
	internal sprᲨ()
		: this(new PointF[0])
	{
	}

	// Token: 0x0600318E RID: 12686 RVA: 0x002DE4F0 File Offset: 0x002DD4F0
	internal sprᲨ(RectangleF A_0)
		: this(new PointF[]
		{
			new PointF(A_0.Left, A_0.Top),
			new PointF(A_0.Right, A_0.Top),
			new PointF(A_0.Right, A_0.Bottom),
			new PointF(A_0.Left, A_0.Bottom)
		})
	{
	}

	// Token: 0x0600318F RID: 12687 RVA: 0x002DE588 File Offset: 0x002DD588
	internal sprᲨ(PointF[] A_0)
	{
		int num = 6;
		base..ctor();
		if (A_0 == null)
		{
			throw new NullReferenceException(ClipboardData.b("ᱫŭ\u196fᱱsյ", num));
		}
		this.ᜀ = new ArrayList(A_0.Length);
		for (int i = 0; i < A_0.Length; i++)
		{
			spr\u2251 spr_u = new spr\u2251(A_0[i]);
			this.ᜁ(spr_u);
		}
	}

	// Token: 0x06003190 RID: 12688 RVA: 0x002DE5F8 File Offset: 0x002DD5F8
	internal sprᲨ(PointF[] A_0, bool A_1)
		: this(A_0)
	{
		this.ᜀ(A_1);
	}

	// Token: 0x06003191 RID: 12689 RVA: 0x002DE614 File Offset: 0x002DD614
	internal void ᜀ(bool A_0)
	{
		if (this.ᜂ() == A_0)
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
				return;
			}
		}
		this.ᜀ.Reverse();
	}

	// Token: 0x06003192 RID: 12690 RVA: 0x002DE668 File Offset: 0x002DD668
	internal void ᜀ(ArrayList A_0, bool A_1)
	{
		if (A_1)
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
				this.ᜀ((PointF[])A_0.ToArray(typeof(PointF)));
				return;
			}
		}
		this.ᜀ.AddRange(A_0);
	}

	// Token: 0x06003193 RID: 12691 RVA: 0x002DE6D0 File Offset: 0x002DD6D0
	internal void ᜀ(PointF[] A_0)
	{
		spr\u2251[] array;
		for (;;)
		{
			array = new spr\u2251[A_0.Length];
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num < A_0.Length)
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
							array[num] = new spr\u2251(A_0[num]);
							num++;
							num2 = 3;
							continue;
						}
					}
					num2 = 2;
					continue;
				case 1:
					goto IL_002D;
				case 2:
					goto IL_0043;
				case 3:
					goto IL_002D;
				}
				break;
				IL_002D:
				num2 = 0;
			}
		}
		IL_0043:
		this.ᜀ.AddRange(array);
	}

	// Token: 0x06003194 RID: 12692 RVA: 0x002DE784 File Offset: 0x002DD784
	internal void ᜀ(int A_0, ArrayList A_1)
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
		this.ᜀ.InsertRange(A_0, A_1);
	}

	// Token: 0x06003195 RID: 12693 RVA: 0x002DE7CC File Offset: 0x002DD7CC
	internal void ᜁ(PointF A_0)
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
		this.ᜁ(new spr\u2251(A_0));
	}

	// Token: 0x06003196 RID: 12694 RVA: 0x002DE814 File Offset: 0x002DD814
	internal void ᜁ(spr\u2251 A_0)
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
		this.ᜀ.Add(A_0);
	}

	// Token: 0x06003197 RID: 12695 RVA: 0x002DE85C File Offset: 0x002DD85C
	internal void ᜁ(int A_0, spr\u2251 A_1)
	{
		int num = 16;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 2;
				continue;
			case 2:
				if (A_0 >= this.ᜅ())
				{
					goto IL_008A;
				}
				goto IL_0094;
			case 3:
				goto IL_0049;
			}
			if (true)
			{
			}
			if (0 <= A_0)
			{
				num2 = 0;
				continue;
			}
			goto IL_0049;
			IL_008A:
			num2 = 3;
			continue;
			IL_0049:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_008A;
			default:
				goto IL_005F;
			}
		}
		IL_005F:
		if (false)
		{
		}
		throw new ArgumentOutOfRangeException(ClipboardData.b("ήᙷṹ\u197bٽ", num));
		IL_0094:
		this.ᜀ.Insert(A_0, A_1);
	}

	// Token: 0x06003198 RID: 12696 RVA: 0x002DE90C File Offset: 0x002DD90C
	internal void ᜀ(int A_0)
	{
		int num = 4;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (A_0 >= this.ᜅ())
				{
					goto IL_008A;
				}
				goto IL_0094;
			case 2:
				num2 = 1;
				continue;
			case 3:
				goto IL_0037;
			}
			if (0 <= A_0)
			{
				num2 = 2;
				continue;
			}
			goto IL_0037;
			IL_008A:
			num2 = 3;
			continue;
			IL_0037:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_008A;
			default:
				goto IL_0057;
			}
		}
		IL_0057:
		if (true)
		{
		}
		if (false)
		{
		}
		throw new ArgumentOutOfRangeException(ClipboardData.b("\u0369ɫ੭ᕯ\u0a71", num));
		IL_0094:
		this.ᜀ.RemoveAt(A_0);
	}

	// Token: 0x06003199 RID: 12697 RVA: 0x002DE9BC File Offset: 0x002DD9BC
	internal int ᜀ(spr\u2251 A_0)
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
		return this.ᜀ.IndexOf(A_0);
	}

	// Token: 0x0600319A RID: 12698 RVA: 0x002DEA04 File Offset: 0x002DDA04
	internal ArrayList ᜂ(int A_0)
	{
		ArrayList arrayList;
		for (;;)
		{
			arrayList = new ArrayList(this.ᜅ());
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return arrayList;
				case 1:
					goto IL_0030;
				case 2:
					if (num >= this.ᜅ())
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
							num2 = 0;
							continue;
						}
					}
					else
					{
						if (true)
						{
						}
						arrayList.Add(this.ᜃ(this.ᜁ(A_0 + num)));
						num++;
					}
					num2 = 3;
					continue;
				case 3:
					goto IL_0030;
				}
				break;
				IL_0030:
				num2 = 2;
			}
		}
		return arrayList;
	}

	// Token: 0x0600319B RID: 12699 RVA: 0x002DEAB4 File Offset: 0x002DDAB4
	internal int ᜁ(int A_0)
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
		return A_0 % this.ᜅ();
	}

	// Token: 0x0600319C RID: 12700 RVA: 0x002DEAF8 File Offset: 0x002DDAF8
	internal PointF[] ᜀ()
	{
		PointF[] array;
		for (;;)
		{
			array = new PointF[this.ᜀ.Count];
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_003D;
				case 1:
					if (num >= this.ᜀ.Count)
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
							num2 = 2;
							continue;
						}
					}
					else
					{
						PointF pointF = ((spr\u2251)this.ᜀ[num]).ᜁ();
						array[num] = new PointF(pointF.X, pointF.Y);
						num++;
					}
					num2 = 0;
					continue;
				case 2:
					return array;
				case 3:
					if (true)
					{
					}
					goto IL_003D;
				}
				break;
				IL_003D:
				num2 = 1;
			}
		}
		return array;
	}

	// Token: 0x0600319D RID: 12701 RVA: 0x002DEBD4 File Offset: 0x002DDBD4
	internal Point[] ᜃ()
	{
		Point[] array2;
		for (;;)
		{
			PointF[] array = this.ᜀ();
			array2 = new Point[array.Length];
			int num = 0;
			if (true)
			{
			}
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return array2;
				case 1:
					goto IL_003C;
				case 2:
					goto IL_003C;
				case 3:
					if (num >= array.Length)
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
							num2 = 0;
							continue;
						}
					}
					else
					{
						array2[num] = spr\u23C4.ᜀ(array[num]);
						num++;
					}
					num2 = 2;
					continue;
				}
				break;
				IL_003C:
				num2 = 3;
			}
		}
		return array2;
	}

	// Token: 0x0600319E RID: 12702 RVA: 0x002DEC8C File Offset: 0x002DDC8C
	internal void ᜀ(spr\u25FD A_0)
	{
		int num = 2;
		for (;;)
		{
			IEnumerator enumerator;
			switch (num)
			{
			case 0:
				if (A_0.ᜈ())
				{
					num = 3;
					continue;
				}
				goto IL_0124;
			case 1:
				try
				{
					num = 2;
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
								if (false)
								{
								}
								num = 1;
								continue;
							}
							break;
						case 1:
							goto IL_00DE;
						case 4:
						{
							if (!enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							spr\u2251 spr_u = (spr\u2251)enumerator.Current;
							spr_u.ᜀ(A_0.ᜀ(spr_u.ᜁ()));
							num = 3;
							continue;
						}
						}
						IL_0075:
						num = 4;
						continue;
						goto IL_0075;
					}
					IL_00DE:
					return;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						num = 0;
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
								goto IL_0123;
							case 1:
								goto IL_0121;
							case 2:
								disposable.Dispose();
								num = 1;
								continue;
							}
							break;
						}
					}
					IL_0121:
					IL_0123:;
				}
				goto IL_0124;
			case 3:
				return;
			case 4:
				num = 0;
				continue;
			}
			if (!spr\u25FD.ᜁ(A_0, null))
			{
				if (true)
				{
				}
				num = 4;
				continue;
			}
			break;
			IL_0124:
			enumerator = this.ᜀ.GetEnumerator();
			num = 1;
		}
	}

	// Token: 0x0600319F RID: 12703 RVA: 0x002DEE0C File Offset: 0x002DDE0C
	internal void ᜀ(float A_0, float A_1)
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
		this.ᜀ(new spr\u25FD(A_0, 0f, 0f, A_1, 0f, 0f));
	}

	// Token: 0x060031A0 RID: 12704 RVA: 0x002DEE68 File Offset: 0x002DDE68
	internal bool ᜀ(PointF A_0)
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
		return sprᲨ.ᜀ(this.ᜀ(), A_0);
	}

	// Token: 0x060031A1 RID: 12705 RVA: 0x002DEEB0 File Offset: 0x002DDEB0
	internal void ᜇ()
	{
		IEnumerator enumerator = this.ᜀ.GetEnumerator();
		try
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 1:
					IL_0085:
					num = 2;
					continue;
				case 2:
					goto IL_008F;
				case 3:
				{
					if (!enumerator.MoveNext())
					{
						num = 1;
						continue;
					}
					spr\u2251 spr_u = (spr\u2251)enumerator.Current;
					spr_u.ᜀ(VertexType.Simple);
					num = 0;
					continue;
				}
				}
				IL_0051:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0085;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				goto IL_0051;
			}
			IL_008F:;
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
							num = 2;
							continue;
						}
						goto IL_00D1;
					case 1:
						goto IL_00CF;
					case 2:
						disposable.Dispose();
						num = 1;
						continue;
					}
					break;
				}
			}
			IL_00CF:
			IL_00D1:;
		}
		if (true)
		{
		}
	}

	// Token: 0x060031A2 RID: 12706 RVA: 0x002DEFB4 File Offset: 0x002DDFB4
	internal bool ᜀ(VertexType A_0)
	{
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = this.ᜀ.GetEnumerator();
			bool flag;
			try
			{
				int num = 6;
				for (;;)
				{
					switch (num)
					{
					case 0:
						flag = false;
						num = 2;
						continue;
					case 1:
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E0;
						default:
						{
							if (false)
							{
							}
							spr\u2251 spr_u = (spr\u2251)enumerator.Current;
							num = 5;
							continue;
						}
						}
						break;
					case 2:
						goto IL_00D2;
					case 3:
						num = 4;
						continue;
					case 4:
						goto IL_00E0;
					case 5:
					{
						spr\u2251 spr_u;
						if (spr_u.ᜃ() != A_0)
						{
							num = 0;
							continue;
						}
						break;
					}
					}
					IL_0060:
					num = 1;
					continue;
					goto IL_0060;
				}
				IL_00D2:
				return flag;
				IL_00E0:
				goto IL_001C;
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
								num = 2;
								continue;
							}
							goto IL_0129;
						case 1:
							goto IL_0127;
						case 2:
							disposable.Dispose();
							num = 1;
							continue;
						}
						break;
					}
				}
				IL_0127:
				IL_0129:;
			}
			return flag;
			IL_001C:
			if (true)
			{
			}
			return true;
		}
		}
	}

	// Token: 0x060031A3 RID: 12707 RVA: 0x002DF0FC File Offset: 0x002DE0FC
	internal static bool ᜀ(PointF[] A_0, PointF A_1)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				int num = 6;
				for (;;)
				{
					PointF pointF;
					PointF pointF2;
					int num2;
					switch (num)
					{
					case 0:
						flag = !flag;
						num = 14;
						continue;
					case 1:
					{
						if (pointF.X > pointF2.X)
						{
							num = 5;
							continue;
						}
						PointF pointF3 = pointF;
						PointF pointF4 = pointF2;
						num = 7;
						continue;
					}
					case 2:
						if (num2 >= A_0.Length)
						{
							num = 11;
							continue;
						}
						pointF = new PointF(A_0[num2].X, A_0[num2].Y);
						num = 1;
						continue;
					case 3:
						num = 8;
						continue;
					case 4:
						goto IL_0179;
					case 5:
					{
						PointF pointF3 = pointF2;
						PointF pointF4 = pointF;
						num = 12;
						continue;
					}
					case 6:
						if (A_0.Length < 3)
						{
							num = 9;
							continue;
						}
						pointF2 = new PointF(A_0[A_0.Length - 1].X, A_0[A_0.Length - 1].Y);
						num2 = 0;
						goto IL_00E8;
					case 7:
						goto IL_0082;
					case 8:
					{
						PointF pointF3;
						PointF pointF4;
						if ((A_1.Y - pointF3.Y) * (pointF4.X - pointF3.X) < (pointF4.Y - pointF3.Y) * (A_1.X - pointF3.X))
						{
							num = 0;
							continue;
						}
						goto IL_00F9;
					}
					case 9:
						return false;
					case 10:
						if (pointF.X < A_1.X == A_1.X <= pointF2.X)
						{
							num = 3;
							continue;
						}
						goto IL_00F9;
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E8;
						default:
							goto IL_022A;
						}
						break;
					case 12:
						goto IL_0082;
					case 13:
						goto IL_0179;
					case 14:
						goto IL_00F9;
					}
					break;
					IL_0082:
					num = 10;
					continue;
					IL_00E8:
					num = 13;
					continue;
					IL_00F9:
					pointF2 = pointF;
					num2++;
					num = 4;
					continue;
					IL_0179:
					num = 2;
				}
			}
			return false;
			IL_022A:
			if (false)
			{
			}
			if (true)
			{
			}
			return flag;
		}
		}
	}

	// Token: 0x060031A4 RID: 12708 RVA: 0x002DF344 File Offset: 0x002DE344
	internal sprᲨ ᜁ()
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
		return new sprᲨ(this.ᜀ());
	}

	// Token: 0x060031A5 RID: 12709 RVA: 0x002DF38C File Offset: 0x002DE38C
	internal int ᜅ()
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

	// Token: 0x060031A6 RID: 12710 RVA: 0x002DF3D4 File Offset: 0x002DE3D4
	internal spr\u2251 ᜃ(int A_0)
	{
		int num = 17;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 2;
				continue;
			case 2:
				if (A_0 >= this.ᜅ())
				{
					goto IL_0082;
				}
				goto IL_0094;
			case 3:
				goto IL_0037;
			}
			if (0 <= A_0)
			{
				num2 = 0;
				continue;
			}
			goto IL_0037;
			IL_0082:
			if (true)
			{
			}
			num2 = 3;
			continue;
			IL_0037:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0082;
			default:
				goto IL_0057;
			}
		}
		IL_0057:
		if (false)
		{
		}
		throw new ArgumentOutOfRangeException(ClipboardData.b("Ṷ\u1778ὺ\u187cݾ", num));
		IL_0094:
		return (spr\u2251)this.ᜀ[A_0];
	}

	// Token: 0x060031A7 RID: 12711 RVA: 0x002DF488 File Offset: 0x002DE488
	internal void ᜀ(int A_0, spr\u2251 A_1)
	{
		int num = 12;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				break;
			case 1:
				if (A_0 >= this.ᜅ())
				{
					goto IL_008A;
				}
				goto IL_0094;
			case 2:
				num2 = 1;
				continue;
			case 3:
				goto IL_0049;
			}
			if (0 <= A_0)
			{
				num2 = 2;
				continue;
			}
			goto IL_0049;
			IL_008A:
			num2 = 3;
			continue;
			IL_0049:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_008A;
			default:
				goto IL_005F;
			}
		}
		IL_005F:
		if (false)
		{
		}
		throw new ArgumentOutOfRangeException(ClipboardData.b("\u1b71\u1a73ትᵷɹ", num));
		IL_0094:
		this.ᜀ[A_0] = A_1;
	}

	// Token: 0x060031A8 RID: 12712 RVA: 0x002DF538 File Offset: 0x002DE538
	internal bool ᜂ()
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
		return sprὍ.ᜀ(this.ᜀ());
	}

	// Token: 0x060031A9 RID: 12713 RVA: 0x002DF580 File Offset: 0x002DE580
	internal int ᜈ()
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				num = 0;
				float num2 = float.MaxValue;
				float num3 = float.MaxValue;
				int num4 = 0;
				int num5 = 4;
				for (;;)
				{
					PointF pointF;
					switch (num5)
					{
					case 0:
						if (pointF.X == num2)
						{
							num5 = 1;
							continue;
						}
						goto IL_005E;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D8;
						default:
							if (false)
							{
							}
							num5 = 8;
							continue;
						}
						break;
					case 2:
						if (pointF.X >= num2)
						{
							num5 = 5;
							continue;
						}
						goto IL_0136;
					case 3:
						if (true)
						{
						}
						goto IL_005E;
					case 4:
						goto IL_00C3;
					case 5:
						num5 = 0;
						continue;
					case 6:
						if (num4 >= this.ᜅ())
						{
							goto IL_00D8;
						}
						pointF = this.ᜃ(num4).ᜁ();
						num5 = 2;
						continue;
					case 7:
						return num;
					case 8:
						if (pointF.Y < num3)
						{
							num5 = 10;
							continue;
						}
						goto IL_005E;
					case 9:
						goto IL_00C3;
					case 10:
						goto IL_0136;
					}
					break;
					IL_005E:
					num4++;
					num5 = 9;
					continue;
					IL_00C3:
					num5 = 6;
					continue;
					IL_00D8:
					num5 = 7;
					continue;
					IL_0136:
					num2 = pointF.X;
					num3 = pointF.Y;
					num = num4;
					num5 = 3;
				}
			}
			return num;
		}
		}
	}

	// Token: 0x060031AA RID: 12714 RVA: 0x002DF6F0 File Offset: 0x002DE6F0
	internal int ᜆ()
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				num = 0;
				float num2 = float.MinValue;
				int num3 = 0;
				int num4 = 0;
				for (;;)
				{
					PointF pointF;
					switch (num4)
					{
					case 0:
						goto IL_00A4;
					case 1:
						goto IL_0048;
					case 2:
						if (pointF.X > num2)
						{
							num4 = 6;
							continue;
						}
						goto IL_0048;
					case 3:
						if (num3 >= this.ᜅ())
						{
							num4 = 4;
							continue;
						}
						goto IL_0076;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0076;
						default:
							goto IL_00DB;
						}
						break;
					case 5:
						goto IL_00A4;
					case 6:
						num2 = pointF.X;
						num = num3;
						num4 = 1;
						continue;
					}
					break;
					IL_0048:
					num3++;
					num4 = 5;
					continue;
					IL_0076:
					pointF = this.ᜃ(num3).ᜁ();
					num4 = 2;
					continue;
					IL_00A4:
					num4 = 3;
				}
			}
			IL_00DB:
			if (true)
			{
			}
			if (false)
			{
			}
			return num;
		}
		}
	}

	// Token: 0x060031AB RID: 12715 RVA: 0x002DF7EC File Offset: 0x002DE7EC
	internal int ᜄ()
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				num = 0;
				float num2 = float.MaxValue;
				int num3 = 0;
				int num4 = 3;
				for (;;)
				{
					PointF pointF;
					switch (num4)
					{
					case 0:
						goto IL_0048;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007E;
						default:
							goto IL_00E6;
						}
						break;
					case 2:
						if (pointF.Y < num2)
						{
							num4 = 6;
							continue;
						}
						goto IL_0048;
					case 3:
						goto IL_00AF;
					case 4:
						goto IL_00AF;
					case 5:
						if (num3 >= this.ᜅ())
						{
							num4 = 1;
							continue;
						}
						goto IL_007E;
					case 6:
						num2 = pointF.Y;
						num = num3;
						num4 = 0;
						continue;
					}
					break;
					IL_0048:
					if (true)
					{
					}
					num3++;
					num4 = 4;
					continue;
					IL_007E:
					pointF = this.ᜃ(num3).ᜁ();
					num4 = 2;
					continue;
					IL_00AF:
					num4 = 5;
				}
			}
			IL_00E6:
			if (false)
			{
			}
			return num;
		}
		}
	}

	// Token: 0x060031AC RID: 12716 RVA: 0x002DF8E8 File Offset: 0x002DE8E8
	internal int ᜉ()
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				num = 0;
				float num2 = float.MinValue;
				int num3 = 0;
				int num4 = 4;
				for (;;)
				{
					PointF pointF;
					switch (num4)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0076;
						default:
							goto IL_00E3;
						}
						break;
					case 1:
						goto IL_00A4;
					case 2:
						if (true)
						{
						}
						if (num3 >= this.ᜅ())
						{
							num4 = 0;
							continue;
						}
						goto IL_0076;
					case 3:
						if (pointF.Y > num2)
						{
							num4 = 5;
							continue;
						}
						goto IL_0048;
					case 4:
						goto IL_00A4;
					case 5:
						num2 = pointF.Y;
						num = num3;
						num4 = 6;
						continue;
					case 6:
						goto IL_0048;
					}
					break;
					IL_0048:
					num3++;
					num4 = 1;
					continue;
					IL_0076:
					pointF = this.ᜃ(num3).ᜁ();
					num4 = 3;
					continue;
					IL_00A4:
					num4 = 2;
				}
			}
			IL_00E3:
			if (false)
			{
			}
			return num;
		}
		}
	}

	// Token: 0x04002719 RID: 10009
	private readonly ArrayList ᜀ;
}
