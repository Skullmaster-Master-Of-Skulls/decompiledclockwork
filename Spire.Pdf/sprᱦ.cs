using System;
using System.Collections;
using System.Drawing;
using System.Reflection;
using Spire.Pdf.Actions;

// Token: 0x02000C40 RID: 3136
[DefaultMember("Item")]
internal class sprᱦ
{
	// Token: 0x06006131 RID: 24881 RVA: 0x004D5DC0 File Offset: 0x004D4DC0
	internal sprᱦ()
	{
		this.ᜅ();
	}

	// Token: 0x06006132 RID: 24882 RVA: 0x004D5DF0 File Offset: 0x004D4DF0
	internal bool ᜍ()
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				int num = 0;
				int num2 = 1;
				for (;;)
				{
					ArrayList arrayList;
					int num3;
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						goto IL_00FF;
					case 1:
						goto IL_0165;
					case 2:
						goto IL_00A5;
					case 3:
						goto IL_00A5;
					case 4:
						goto IL_0171;
					case 5:
						return flag;
					case 6:
						if (arrayList.Count == 0)
						{
							num2 = 7;
							continue;
						}
						goto IL_00FF;
					case 7:
						this.ᜁ.RemoveAt(num);
						num--;
						flag = true;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0171;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 8:
						goto IL_0165;
					case 9:
						goto IL_0188;
					case 10:
					{
						if (num3 >= arrayList.Count)
						{
							num2 = 12;
							continue;
						}
						sprἂ sprἂ = (sprἂ)arrayList[num3];
						num2 = 11;
						continue;
					}
					case 11:
					{
						sprἂ sprἂ;
						if (sprἂ is sprṛ)
						{
							num2 = 13;
							continue;
						}
						goto IL_0188;
					}
					case 12:
						num2 = 6;
						continue;
					case 13:
						arrayList.RemoveAt(num3);
						num3--;
						num2 = 9;
						continue;
					}
					break;
					IL_00A5:
					num2 = 10;
					continue;
					IL_00FF:
					num++;
					num2 = 8;
					continue;
					IL_0171:
					if (num >= this.ᜋ())
					{
						num2 = 5;
						continue;
					}
					arrayList = (ArrayList)this.ᜁ[num];
					num3 = 0;
					num2 = 2;
					continue;
					IL_0165:
					num2 = 4;
					continue;
					IL_0188:
					num3++;
					num2 = 3;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06006133 RID: 24883 RVA: 0x004D5FB4 File Offset: 0x004D4FB4
	internal void ᜊ()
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
		this.ᜅ.Push(this.ᜂ);
		this.ᜅ.Push(this.ᜃ);
	}

	// Token: 0x06006134 RID: 24884 RVA: 0x004D601C File Offset: 0x004D501C
	internal void ᜂ()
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
		this.ᜃ = (int)this.ᜅ.Pop();
		this.ᜂ = (int)this.ᜅ.Pop();
	}

	// Token: 0x06006135 RID: 24885 RVA: 0x004D6084 File Offset: 0x004D5084
	internal void ᜀ(ArrayList A_0)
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
		this.ᜁ.Add(A_0);
	}

	// Token: 0x06006136 RID: 24886 RVA: 0x004D60CC File Offset: 0x004D50CC
	internal void ᜇ(sprἂ A_0)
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

	// Token: 0x06006137 RID: 24887 RVA: 0x004D6110 File Offset: 0x004D5110
	internal void ᜀ(sprἂ A_0, bool A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜊ();
				bool flag = false;
				this.ᜅ();
				int num = 22;
				for (;;)
				{
					bool flag2;
					switch (num)
					{
					case 0:
					{
						RectangleF rectangleF = A_0.ᜆ();
						num = 3;
						continue;
					}
					case 1:
						if (flag)
						{
							num = 8;
							continue;
						}
						goto IL_029B;
					case 2:
						num = 20;
						continue;
					case 3:
					{
						RectangleF rectangleF;
						if (spr\u2499.ᜀ(rectangleF.Y, this.ᜇ().ᜇ().ᜆ()
							.Y, 1.5))
						{
							num = 17;
							continue;
						}
						RectangleF rectangleF2 = A_0.ᜆ();
						num = 11;
						continue;
					}
					case 4:
						num = 1;
						continue;
					case 5:
						goto IL_00EB;
					case 6:
						this.ᜄ(A_0);
						num = 12;
						continue;
					case 7:
					{
						ArrayList arrayList = new ArrayList();
						arrayList.Add(A_0);
						this.ᜁ.Insert(this.ᜂ, arrayList);
						flag = true;
						num = 23;
						continue;
					}
					case 8:
						goto IL_00EB;
					case 9:
						if (true)
						{
						}
						if (!(A_0 is spr\u1758))
						{
							num = 2;
							continue;
						}
						num = 19;
						continue;
					case 10:
						flag = this.ᜃ(A_0);
						num = 16;
						continue;
					case 11:
					{
						RectangleF rectangleF2;
						if (rectangleF2.Y < this.ᜇ().ᜇ().ᜆ()
							.Y)
						{
							num = 7;
							continue;
						}
						goto IL_010E;
					}
					case 12:
						goto IL_0342;
					case 13:
						num = 5;
						continue;
					case 14:
						if (this.ᜁ())
						{
							num = 4;
							continue;
						}
						goto IL_00EB;
					case 15:
						if (!flag)
						{
							num = 6;
							continue;
						}
						goto IL_0344;
					case 16:
						if (flag)
						{
							num = 13;
							continue;
						}
						goto IL_010E;
					case 17:
						goto IL_0133;
					case 18:
					{
						PointF pointF;
						if (!spr\u2499.ᜀ(pointF.Y, this.ᜇ().ᜇ().ᜂ()
							.Y, (double)sprᱦ.ᜉ))
						{
							num = 0;
							continue;
						}
						goto IL_0133;
					}
					case 19:
						flag2 = true;
						goto IL_0312;
					case 20:
						flag2 = this.ᜇ().ᜇ() is spr\u1758;
						goto IL_0312;
					case 21:
						goto IL_00EB;
					case 22:
						goto IL_010E;
					case 23:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_029B;
						default:
							if (false)
							{
							}
							goto IL_00EB;
						}
						break;
					case 24:
					{
						if (!this.ᜄ())
						{
							num = 10;
							continue;
						}
						PointF pointF = A_0.ᜂ();
						num = 18;
						continue;
					}
					}
					break;
					IL_00EB:
					num = 15;
					continue;
					IL_010E:
					num = 14;
					continue;
					IL_0133:
					num = 9;
					continue;
					IL_029B:
					num = 24;
					continue;
					IL_0312:
					bool flag3 = flag2;
					this.ᜀ(A_0, A_1, flag3);
					flag = true;
					num = 21;
				}
			}
			IL_0342:
			IL_0344:
			this.ᜆ(A_0);
			this.ᜂ();
			return;
		}
	}

	// Token: 0x06006138 RID: 24888 RVA: 0x004D6470 File Offset: 0x004D5470
	internal void ᜁ(ArrayList A_0)
	{
		for (;;)
		{
			for (;;)
			{
				IEnumerator enumerator = A_0.GetEnumerator();
				int num = 2;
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
						sprἂ sprἂ = enumerator.Current as sprἂ;
						this.ᜇ(sprἂ);
						num = 1;
						continue;
					}
					case 1:
						goto IL_003B;
					case 2:
						if (true)
						{
						}
						goto IL_003B;
					case 3:
						goto IL_0053;
					}
					break;
					IL_003B:
					num = 0;
				}
			}
			IL_0053:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0088;
			}
		}
		IL_0088:
		if (false)
		{
		}
	}

	// Token: 0x06006139 RID: 24889 RVA: 0x004D650C File Offset: 0x004D550C
	internal bool ᜁ()
	{
		int num = 2;
		bool flag;
		for (;;)
		{
			switch (num)
			{
			case 0:
				flag = true;
				this.ᜂ++;
				this.ᜃ = -1;
				num = 3;
				continue;
			case 1:
				return flag;
			case 3:
				return flag;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return flag;
			default:
				if (false)
				{
				}
				if (this.ᜂ < this.ᜁ.Count - 1)
				{
					num = 0;
				}
				else
				{
					if (true)
					{
					}
					flag = false;
					num = 1;
				}
				break;
			}
		}
		return flag;
	}

	// Token: 0x0600613A RID: 24890 RVA: 0x004D65B8 File Offset: 0x004D55B8
	internal bool ᜄ()
	{
		bool flag;
		for (;;)
		{
			flag = false;
			int num = 10;
			for (;;)
			{
				bool flag2;
				switch (num)
				{
				case 0:
					return flag;
				case 1:
					this.ᜇ().ᜁ();
					num = 11;
					continue;
				case 2:
					flag = true;
					if (true)
					{
					}
					num = 0;
					continue;
				case 3:
					if (flag2)
					{
						num = 1;
						continue;
					}
					goto IL_006F;
				case 4:
					return flag;
				case 5:
					if (!flag2)
					{
						num = 4;
						continue;
					}
					goto IL_00A6;
				case 6:
					if (!(this.ᜇ().ᜇ() is sprṛ))
					{
						num = 2;
						continue;
					}
					goto IL_00F5;
				case 7:
					goto IL_00A6;
				case 8:
					num = 6;
					continue;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						if (flag2)
						{
							num = 8;
							continue;
						}
						goto IL_00F5;
					}
					break;
				case 10:
					if (this.ᜂ != -1)
					{
						num = 7;
						continue;
					}
					return flag;
				case 11:
					goto IL_006F;
				}
				break;
				IL_006F:
				num = 9;
				continue;
				IL_00A6:
				flag2 = this.ᜃ < ((ArrayList)this.ᜁ[this.ᜂ]).Count - 1;
				this.ᜃ++;
				num = 3;
				continue;
				IL_00F5:
				num = 5;
			}
		}
		return flag;
	}

	// Token: 0x0600613B RID: 24891 RVA: 0x004D6728 File Offset: 0x004D5728
	internal void ᜅ(sprἂ A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				ArrayList arrayList = null;
				int num = 0;
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00FD;
					case 1:
						if (arrayList != null)
						{
							num2 = 0;
							continue;
						}
						return;
					case 2:
					{
						if (num >= this.ᜁ.Count)
						{
							num2 = 7;
							continue;
						}
						arrayList = (ArrayList)this.ᜁ[num];
						PointF pointF = A_0.ᜂ();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00FD;
						default:
							if (false)
							{
							}
							num2 = 4;
							continue;
						}
						break;
					}
					case 3:
						num++;
						num2 = 6;
						continue;
					case 4:
					{
						PointF pointF;
						if (pointF.Y != ((sprἂ)arrayList[0]).ᜂ().Y)
						{
							num2 = 3;
							continue;
						}
						goto IL_004A;
					}
					case 5:
						return;
					case 6:
						goto IL_0067;
					case 7:
						goto IL_004A;
					case 8:
						goto IL_0067;
					}
					break;
					IL_004A:
					num2 = 1;
					continue;
					IL_0067:
					num2 = 2;
					continue;
					IL_00FD:
					arrayList.Remove(A_0);
					if (true)
					{
					}
					num2 = 5;
				}
			}
			return;
		}
	}

	// Token: 0x0600613C RID: 24892 RVA: 0x004D6870 File Offset: 0x004D5870
	internal void ᜅ()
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
		this.ᜂ = -1;
		this.ᜃ = -1;
	}

	// Token: 0x0600613D RID: 24893 RVA: 0x004D68BC File Offset: 0x004D58BC
	internal void ᜈ()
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
		this.ᜁ.Clear();
	}

	// Token: 0x0600613E RID: 24894 RVA: 0x004D6904 File Offset: 0x004D5904
	internal void ᜆ(sprἂ A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 11;
			for (;;)
			{
				RectangleF rectangleF;
				RectangleF rectangleF2;
				RectangleF rectangleF3;
				RectangleF rectangleF4;
				switch (num)
				{
				case 0:
					this.ᜄ.Width = this.ᜄ.Width + (A_0.ᜆ().Right - this.ᜄ.Right);
					num = 9;
					continue;
				case 1:
					goto IL_0172;
				case 2:
					this.ᜄ.Height = this.ᜄ.Height + (A_0.ᜆ().Bottom - this.ᜄ.Bottom);
					num = 13;
					continue;
				case 3:
					this.ᜄ.Height = this.ᜄ.Height + (this.ᜄ.Top - A_0.ᜆ().Top);
					this.ᜄ.Y = A_0.ᜆ().Y;
					if (true)
					{
					}
					num = 1;
					continue;
				case 4:
					goto IL_008D;
				case 5:
					if (rectangleF.Right > this.ᜄ.Right)
					{
						num = 0;
						continue;
					}
					goto IL_01B8;
				case 6:
					if (rectangleF2.Bottom > this.ᜄ.Bottom)
					{
						num = 2;
						continue;
					}
					return;
				case 7:
					if (rectangleF3.Top < this.ᜄ.Top)
					{
						num = 3;
						continue;
					}
					goto IL_0172;
				case 8:
					this.ᜄ.Width = this.ᜄ.Width + (this.ᜄ.Left - A_0.ᜆ().Left);
					this.ᜄ.X = A_0.ᜆ().X;
					goto IL_02AF;
				case 9:
					goto IL_01B8;
				case 10:
					if (rectangleF4.Left < this.ᜄ.Left)
					{
						num = 8;
						continue;
					}
					goto IL_022F;
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02AF;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 12:
					goto IL_022F;
				case 13:
					return;
				}
				if (this.ᜄ.IsEmpty)
				{
					num = 4;
					continue;
				}
				rectangleF4 = A_0.ᜆ();
				num = 10;
				continue;
				IL_0172:
				rectangleF2 = A_0.ᜆ();
				num = 6;
				continue;
				IL_01B8:
				rectangleF3 = A_0.ᜆ();
				num = 7;
				continue;
				IL_022F:
				rectangleF = A_0.ᜆ();
				num = 5;
				continue;
				IL_02AF:
				num = 12;
			}
			IL_008D:
			this.ᜄ = A_0.ᜆ();
			return;
		}
		}
	}

	// Token: 0x0600613F RID: 24895 RVA: 0x004D6BD4 File Offset: 0x004D5BD4
	internal void ᜉ()
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			RectangleF rectangleF = default(RectangleF);
			IEnumerator enumerator = this.ᜁ.GetEnumerator();
			try
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						try
						{
							num = 4;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									sprἂ sprἂ;
									rectangleF = RectangleF.Union(sprἂ.ᜆ(), rectangleF);
									num = 11;
									continue;
								}
								case 1:
									num = 6;
									continue;
								case 2:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num = 1;
										continue;
									}
									sprἂ sprἂ = (sprἂ)enumerator2.Current;
									num = 5;
									continue;
								}
								case 3:
								{
									sprἂ sprἂ;
									rectangleF = sprἂ.ᜆ();
									num = 10;
									continue;
								}
								case 5:
								{
									sprἂ sprἂ;
									if (!(sprἂ is sprṛ))
									{
										num = 7;
										continue;
									}
									break;
								}
								case 6:
									goto IL_01B5;
								case 7:
									num = 9;
									continue;
								case 8:
								{
									RectangleF rectangleF2;
									if (!rectangleF2.IsEmpty)
									{
										num = 0;
										continue;
									}
									break;
								}
								case 9:
								{
									if (rectangleF.IsEmpty)
									{
										num = 3;
										continue;
									}
									sprἂ sprἂ;
									RectangleF rectangleF2 = sprἂ.ᜆ();
									num = 8;
									continue;
								}
								}
								IL_00D9:
								num = 2;
								continue;
								goto IL_00D9;
							}
							IL_01B5:
							break;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator2;
								IDisposable disposable = enumerator2 as IDisposable;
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
										goto IL_0200;
									case 2:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_0202;
									}
									break;
								}
							}
							IL_0200:
							IL_0202:;
						}
						goto IL_0203;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						ArrayList arrayList = (ArrayList)enumerator.Current;
						IEnumerator enumerator2 = arrayList.GetEnumerator();
						num = 0;
						continue;
					}
					case 3:
						goto IL_020F;
					case 4:
						goto IL_0203;
					}
					IL_0073:
					num = 2;
					continue;
					goto IL_0073;
					IL_0203:
					num = 3;
				}
				IL_020F:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable2 = enumerator as IDisposable;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0272;
						case 1:
							if (disposable2 == null)
							{
								goto IL_0274;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0272;
							default:
								if (false)
								{
								}
								num = 2;
								continue;
							}
							break;
						case 2:
							disposable2.Dispose();
							num = 0;
							continue;
						}
						break;
					}
				}
				IL_0272:
				IL_0274:;
			}
			this.ᜄ = rectangleF;
			return;
		}
		}
	}

	// Token: 0x06006140 RID: 24896 RVA: 0x004D6E9C File Offset: 0x004D5E9C
	internal bool ᜃ()
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				int num = this.ᜋ() - 1;
				int num2 = 8;
				for (;;)
				{
					ArrayList arrayList;
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_008B;
					case 1:
						this.ᜁ.RemoveAt(num);
						num2 = 16;
						continue;
					case 2:
						if (num < 0)
						{
							num2 = 15;
							continue;
						}
						arrayList = this.ᜀ(num);
						num3 = arrayList.Count - 1;
						num2 = 9;
						continue;
					case 3:
						if (arrayList.Count == 0)
						{
							num2 = 1;
							continue;
						}
						this.ᜀ(num, arrayList);
						num2 = 12;
						continue;
					case 4:
						if (!(((sprἂ)arrayList[num3]).ᜋ() == sprᱦ.ᜇ))
						{
							num2 = 7;
							continue;
						}
						goto IL_01F9;
					case 5:
						goto IL_01F9;
					case 6:
						if (num3 < 0)
						{
							num2 = 14;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0185;
						default:
							if (false)
							{
							}
							num2 = 4;
							continue;
						}
						break;
					case 7:
						num2 = 13;
						continue;
					case 8:
						goto IL_0157;
					case 9:
						goto IL_008B;
					case 10:
						goto IL_0157;
					case 11:
						goto IL_0185;
					case 12:
						goto IL_0105;
					case 13:
						if (((sprἂ)arrayList[num3]).ᜋ() == sprᱦ.ᜈ)
						{
							num2 = 5;
							continue;
						}
						goto IL_0185;
					case 14:
						num2 = 3;
						continue;
					case 15:
						return flag;
					case 16:
						goto IL_0105;
					}
					break;
					IL_008B:
					num2 = 6;
					continue;
					IL_0105:
					num--;
					if (true)
					{
					}
					num2 = 10;
					continue;
					IL_0157:
					num2 = 2;
					continue;
					IL_0185:
					num3--;
					num2 = 0;
					continue;
					IL_01F9:
					arrayList.RemoveAt(num3);
					num2 = 11;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06006141 RID: 24897 RVA: 0x004D70BC File Offset: 0x004D60BC
	private void ᜄ(sprἂ A_0)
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
		ArrayList arrayList = new ArrayList();
		arrayList.Add(A_0);
		this.ᜁ.Add(arrayList);
	}

	// Token: 0x06006142 RID: 24898 RVA: 0x004D7114 File Offset: 0x004D6114
	private bool ᜃ(sprἂ A_0)
	{
		bool flag;
		for (;;)
		{
			flag = this.ᜁ.Count == 1;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0060;
					default:
						if (false)
						{
						}
						if (flag)
						{
							num = 2;
							continue;
						}
						this.ᜁ.RemoveAt(this.ᜂ);
						this.ᜂ--;
						num = 3;
						continue;
					}
					break;
				case 1:
					return flag;
				case 2:
					goto IL_0060;
				case 3:
					return flag;
				}
				break;
				IL_0060:
				if (true)
				{
				}
				ArrayList arrayList = (ArrayList)this.ᜁ[this.ᜂ];
				arrayList.Add(A_0);
				num = 1;
			}
		}
		return flag;
	}

	// Token: 0x06006143 RID: 24899 RVA: 0x004D71E4 File Offset: 0x004D61E4
	private void ᜀ(sprἂ A_0, bool A_1, bool A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = false;
				int num = 2;
				for (;;)
				{
					spr\u24C1 spr_u24C;
					ArrayList arrayList;
					sprᾖ sprᾖ;
					sprᾖ sprᾖ2;
					switch (num)
					{
					case 0:
					{
						PointF pointF = A_0.ᜂ();
						pointF.X += sprᱦ.ᜉ / 2f;
						A_0.ᜀ(pointF);
						num = 3;
						continue;
					}
					case 1:
					{
						if (spr_u24C != null)
						{
							num = 28;
							continue;
						}
						PointF pointF2 = A_0.ᜂ();
						num = 12;
						continue;
					}
					case 2:
						goto IL_0385;
					case 3:
						goto IL_04EC;
					case 4:
					{
						arrayList = (ArrayList)this.ᜁ[this.ᜂ];
						bool flag2 = false;
						num = 21;
						continue;
					}
					case 5:
						if (sprᾖ != null)
						{
							num = 14;
							continue;
						}
						goto IL_00EE;
					case 6:
						goto IL_0299;
					case 7:
						return;
					case 8:
					{
						ArrayList arrayList2 = (ArrayList)this.ᜁ[this.ᜂ];
						arrayList2.Insert(this.ᜃ, A_0);
						flag = true;
						num = 9;
						continue;
					}
					case 9:
						goto IL_04EC;
					case 10:
						goto IL_0256;
					case 11:
						goto IL_00EE;
					case 12:
					{
						PointF pointF2;
						if (pointF2.X < this.ᜇ().ᜇ().ᜂ()
							.X)
						{
							num = 8;
							continue;
						}
						PointF pointF3 = A_0.ᜂ();
						num = 13;
						continue;
					}
					case 13:
					{
						PointF pointF3;
						if (spr\u2499.ᜀ(pointF3.X, this.ᜇ().ᜇ().ᜂ()
							.X))
						{
							num = 24;
							continue;
						}
						goto IL_00C6;
					}
					case 14:
						num = 29;
						continue;
					case 15:
						arrayList.Add(A_0);
						num = 7;
						continue;
					case 16:
					{
						bool flag2;
						if (flag2)
						{
							num = 22;
							continue;
						}
						goto IL_0299;
					}
					case 17:
					{
						bool flag2;
						if (!flag2)
						{
							if (true)
							{
							}
							num = 15;
							continue;
						}
						return;
					}
					case 18:
						if (!this.ᜄ())
						{
							num = 25;
							continue;
						}
						goto IL_0385;
					case 19:
						if (A_2)
						{
							num = 0;
							continue;
						}
						this.ᜂ(A_0);
						flag = true;
						num = 27;
						continue;
					case 20:
					{
						bool flag2 = this.ᜀ(sprᾖ, sprᾖ2);
						num = 11;
						continue;
					}
					case 21:
						if (A_1)
						{
							num = 10;
							continue;
						}
						goto IL_0299;
					case 22:
						sprᾖ2.\u1712();
						num = 6;
						continue;
					case 23:
						if (!flag)
						{
							num = 4;
							continue;
						}
						return;
					case 24:
						num = 19;
						continue;
					case 25:
						goto IL_04EC;
					case 26:
						try
						{
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 1:
									goto IL_016F;
								case 2:
									num = 5;
									continue;
								case 3:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
									PointF pointF4 = A_0.ᜂ();
									num = 4;
									continue;
								}
								case 4:
								{
									sprᠡ sprᠡ;
									PointF pointF4;
									if (pointF4.X < sprᠡ.ᜇ().ᜂ().X)
									{
										num = 6;
										continue;
									}
									break;
								}
								case 5:
									goto IL_01EC;
								case 6:
								{
									ArrayList arrayList3 = (ArrayList)this.ᜁ[this.ᜂ];
									arrayList3.Insert(this.ᜃ, A_0);
									num = 1;
									continue;
								}
								}
								IL_01BD:
								num = 3;
								continue;
								goto IL_01BD;
							}
							IL_016F:
							return;
							IL_01EC:
							goto IL_00C6;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
								IDisposable disposable = enumerator as IDisposable;
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable.Dispose();
										num = 2;
										continue;
									case 1:
										if (disposable == null)
										{
											goto IL_0255;
										}
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_0253;
										default:
											if (false)
											{
											}
											num = 0;
											continue;
										}
										break;
									case 2:
										goto IL_0253;
									}
									break;
								}
							}
							IL_0253:
							IL_0255:;
						}
						goto IL_0256;
					case 27:
						goto IL_04EC;
					case 28:
					{
						IEnumerator enumerator = spr_u24C.GetEnumerator();
						num = 26;
						continue;
					}
					case 29:
						if (sprᾖ2 != null)
						{
							num = 20;
							continue;
						}
						goto IL_00EE;
					}
					break;
					IL_00C6:
					num = 18;
					continue;
					IL_00EE:
					num = 16;
					continue;
					IL_0256:
					sprᾖ = arrayList[arrayList.Count - 1] as sprᾖ;
					sprᾖ2 = A_0 as sprᾖ;
					num = 5;
					continue;
					IL_0299:
					num = 17;
					continue;
					IL_0385:
					spr_u24C = this.ᜇ().ᜇ() as spr\u24C1;
					num = 1;
					continue;
					IL_04EC:
					num = 23;
				}
			}
			return;
		}
	}

	// Token: 0x06006144 RID: 24900 RVA: 0x004D7710 File Offset: 0x004D6710
	internal static bool ᜀ(sprᝊ A_0, sprᝊ A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00AB;
			case 1:
				num = 3;
				continue;
			case 3:
				if (A_1 == null)
				{
					num = 0;
					continue;
				}
				num = 6;
				continue;
			case 4:
				num = 5;
				continue;
			case 5:
				if (A_0.ᜂ() == A_1.ᜂ())
				{
					num = 7;
					continue;
				}
				goto IL_00C1;
			case 6:
				if (A_0.ᜀ() == A_1.ᜀ())
				{
					goto IL_0085;
				}
				goto IL_00C1;
			case 7:
				goto IL_005E;
			}
			if (A_0 != null)
			{
				num = 1;
				continue;
			}
			goto IL_00BC;
			IL_0085:
			num = 4;
			continue;
			IL_00C1:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0085;
			default:
				goto IL_00D7;
			}
		}
		IL_005E:
		return A_0.ᜐ() == A_1.ᜐ();
		IL_00AB:
		IL_00BC:
		return A_0 == A_1;
		IL_00D7:
		if (false)
		{
		}
		if (true)
		{
		}
		return false;
	}

	// Token: 0x06006145 RID: 24901 RVA: 0x004D7804 File Offset: 0x004D6804
	internal static bool ᜀ(RectangleF A_0, RectangleF A_1, sprᝊ A_2)
	{
		RectangleF rectangleF;
		float num;
		for (;;)
		{
			if (true)
			{
			}
			rectangleF = A_0;
			num = 0.5f;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0074;
				case 1:
					if (A_2 != null)
					{
						num2 = 2;
						continue;
					}
					goto IL_0076;
				case 2:
					num = A_2.ᜐ() * 0.05f;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0074;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_0074:
		IL_0076:
		rectangleF.Inflate(num, num);
		return rectangleF.Contains(A_1);
	}

	// Token: 0x06006146 RID: 24902 RVA: 0x004D7898 File Offset: 0x004D6898
	private bool ᜀ(sprᾖ A_0, sprᾖ A_1)
	{
		bool flag;
		for (;;)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0087:
				if (!sprᱦ.ᜀ(A_1.ᜆ(), A_0.ᜆ(), A_0.ᜁ()))
				{
					return flag;
				}
				num = 7;
				break;
			default:
				if (false)
				{
				}
				flag = false;
				num = 5;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					RectangleF rectangleF;
					if (rectangleF.Left - A_0.ᜆ().Right < spr\u2499.ᜀ(A_0.ᜁ()))
					{
						num = 4;
						continue;
					}
					return flag;
				}
				case 1:
					num = 2;
					continue;
				case 2:
					goto IL_0087;
				case 3:
				{
					RectangleF rectangleF = A_1.ᜆ();
					num = 0;
					continue;
				}
				case 4:
					num = 8;
					continue;
				case 5:
					if (sprᱦ.ᜀ(A_0.ᜁ(), A_1.ᜁ()))
					{
						num = 3;
						continue;
					}
					return flag;
				case 6:
					return flag;
				case 7:
					goto IL_012B;
				case 8:
					if (sprᱦ.ᜀ(A_0.ᜆ(), A_1.ᜆ(), A_0.ᜁ()))
					{
						if (true)
						{
						}
						num = 1;
						continue;
					}
					goto IL_012B;
				}
				break;
				IL_012B:
				A_0.ᜀ(A_1);
				flag = true;
				num = 6;
			}
		}
		return flag;
	}

	// Token: 0x06006147 RID: 24903 RVA: 0x004D79E8 File Offset: 0x004D69E8
	private void ᜂ(sprἂ A_0)
	{
		int num = 9;
		while (sprᱦ.ᜆ)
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
				throw new InvalidOperationException(PdfNamedAction.b("Ꞇ쾈\ue48a\uf88c\ue18e\uf590뎒\uf194\ue296\ue998\uf79a\uf49cﲞ삠힢삤螦\udda8캪햬\udbae醰횲\ud9b4튶풸\udeba펼쮾\uefc0", num));
			}
		}
		this.ᜁ(A_0);
	}

	// Token: 0x06006148 RID: 24904 RVA: 0x004D7A50 File Offset: 0x004D6A50
	private void ᜁ(sprἂ A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				PointF pointF2;
				switch (num)
				{
				case 0:
					IL_00D8:
					if (!this.ᜄ())
					{
						num = 4;
						continue;
					}
					goto IL_00F1;
				case 2:
					goto IL_013E;
				case 3:
				{
					PointF pointF = new PointF(A_0.ᜂ().X + 0.025f, A_0.ᜂ().Y);
					A_0.ᜀ(pointF);
					num = 0;
					continue;
				}
				case 4:
					goto IL_005E;
				case 5:
					goto IL_00F1;
				case 6:
					if (spr\u2499.ᜀ(pointF2.X, this.ᜇ().ᜇ().ᜂ()
						.X))
					{
						num = 3;
						continue;
					}
					goto IL_005E;
				}
				if (this.ᜀ(A_0))
				{
					num = 5;
					continue;
				}
				goto IL_013E;
				IL_005E:
				ArrayList arrayList = (ArrayList)this.ᜁ[this.ᜂ];
				arrayList.Insert(this.ᜃ, A_0);
				num = 2;
				continue;
				IL_013E:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D8;
				default:
					goto IL_0154;
				}
				IL_00F1:
				pointF2 = A_0.ᜂ();
				num = 6;
			}
			IL_0154:
			if (false)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06006149 RID: 24905 RVA: 0x004D7BB8 File Offset: 0x004D6BB8
	private bool ᜀ(sprἂ A_0)
	{
		for (;;)
		{
			IL_0000:
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 3;
					continue;
				case 2:
					goto IL_0097;
				case 3:
					if (true)
					{
					}
					if (!(A_0 is spr\u1924))
					{
						num = 2;
						continue;
					}
					return false;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0000;
				default:
					if (false)
					{
					}
					if (A_0 is spr\u1B4F)
					{
						return false;
					}
					num = 0;
					break;
				}
			}
		}
		IL_0097:
		return this.ᜇ().ᜇ().ᜋ() != A_0.ᜋ();
	}

	// Token: 0x0600614A RID: 24906 RVA: 0x004D7C60 File Offset: 0x004D6C60
	internal ArrayList ᜀ(int A_0)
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
		return (ArrayList)this.ᜁ[A_0];
	}

	// Token: 0x0600614B RID: 24907 RVA: 0x004D7CAC File Offset: 0x004D6CAC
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
		this.ᜁ[A_0] = A_1;
	}

	// Token: 0x0600614C RID: 24908 RVA: 0x004D7CF4 File Offset: 0x004D6CF4
	internal sprᠡ ᜇ()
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
		return new sprᠡ(this.ᜂ, this.ᜃ, this);
	}

	// Token: 0x0600614D RID: 24909 RVA: 0x004D7D44 File Offset: 0x004D6D44
	internal int ᜋ()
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
		return this.ᜁ.Count;
	}

	// Token: 0x0600614E RID: 24910 RVA: 0x004D7D8C File Offset: 0x004D6D8C
	internal RectangleF ᜌ()
	{
		int num = 1;
		for (;;)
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
				switch (num)
				{
				case 0:
					if (!this.ᜄ())
					{
						num = 5;
						continue;
					}
					this.ᜆ(this.ᜇ().ᜇ());
					num = 4;
					continue;
				case 2:
					this.ᜊ();
					this.ᜅ();
					num = 6;
					continue;
				case 3:
					goto IL_00DB;
				case 4:
					goto IL_0091;
				case 5:
					goto IL_0074;
				case 6:
					goto IL_0074;
				case 7:
					this.ᜂ();
					num = 3;
					continue;
				case 8:
					if (!this.ᜁ())
					{
						goto IL_0084;
					}
					goto IL_0091;
				}
				if (this.ᜄ.IsEmpty)
				{
					num = 2;
					continue;
				}
				goto IL_0103;
				IL_0074:
				num = 8;
				continue;
				IL_0091:
				num = 0;
				continue;
			}
			IL_0084:
			num = 7;
		}
		IL_00DB:
		if (true)
		{
		}
		IL_0103:
		return this.ᜄ;
	}

	// Token: 0x0600614F RID: 24911 RVA: 0x004D7EA4 File Offset: 0x004D6EA4
	internal static void ᜀ(bool A_0)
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
		sprᱦ.ᜆ = !A_0;
	}

	// Token: 0x06006150 RID: 24912 RVA: 0x004D7EE8 File Offset: 0x004D6EE8
	internal static bool ᜀ()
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
		return !sprᱦ.ᜆ;
	}

	// Token: 0x06006151 RID: 24913 RVA: 0x004D7F2C File Offset: 0x004D6F2C
	internal double ᜆ()
	{
		switch (0)
		{
		default:
		{
			double num2;
			double num3;
			for (;;)
			{
				IL_0057:
				ArrayList arrayList = new ArrayList();
				int num = 0;
				int num4;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_017C:
					sprℯ.ᜁ(arrayList, out num2, out num3);
					num4 = 15;
					break;
				default:
					if (false)
					{
					}
					num4 = 2;
					break;
				}
				for (;;)
				{
					int num6;
					switch (num4)
					{
					case 0:
						goto IL_00A9;
					case 1:
					{
						double num5;
						arrayList.Add(num5);
						num4 = 14;
						continue;
					}
					case 2:
						goto IL_0086;
					case 3:
						goto IL_015F;
					case 4:
						goto IL_011B;
					case 5:
					{
						ArrayList arrayList2;
						if (num6 >= arrayList2.Count)
						{
							num4 = 3;
							continue;
						}
						sprἂ sprἂ = (sprἂ)arrayList2[num6 - 1];
						sprἂ sprἂ2 = (sprἂ)arrayList2[num6];
						double num5 = spr\u2499.\u1714(sprἂ, sprἂ2);
						num4 = 8;
						continue;
					}
					case 6:
						num6 = 1;
						num4 = 0;
						continue;
					case 7:
					{
						ArrayList arrayList2;
						if (arrayList2.Count > 1)
						{
							num4 = 6;
							continue;
						}
						goto IL_015F;
					}
					case 8:
					{
						double num5;
						if (num5 < 1.0)
						{
							num4 = 1;
							continue;
						}
						goto IL_0203;
					}
					case 9:
						goto IL_0086;
					case 10:
					{
						if (num >= this.ᜋ())
						{
							num4 = 12;
							continue;
						}
						ArrayList arrayList2 = (ArrayList)this.ᜁ[num];
						num4 = 7;
						continue;
					}
					case 11:
						if (arrayList.Count != 0)
						{
							num4 = 4;
							continue;
						}
						goto IL_0218;
					case 12:
						num3 = 0.0;
						num2 = 0.0;
						num4 = 11;
						continue;
					case 13:
						goto IL_00A9;
					case 14:
						goto IL_0203;
					case 15:
						goto IL_0192;
					}
					goto IL_0057;
					IL_0086:
					num4 = 10;
					continue;
					IL_00A9:
					num4 = 5;
					continue;
					IL_015F:
					if (true)
					{
					}
					num++;
					num4 = 9;
					continue;
					IL_0203:
					num6++;
					num4 = 13;
				}
				IL_011B:
				goto IL_017C;
			}
			IL_0192:
			IL_0218:
			return num2 + 1.7999999523162842 * num3;
		}
		}
	}

	// Token: 0x06006152 RID: 24914 RVA: 0x004D8160 File Offset: 0x004D7160
	// Note: this type is marked as 'beforefieldinit'.
	static sprᱦ()
	{
		int num = 10;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		sprᱦ.ᜀ = false;
		sprᱦ.ᜆ = true;
		sprᱦ.ᜇ = PdfNamedAction.b("ꢇ", num);
		sprᱦ.ᜈ = PdfNamedAction.b("芇", num);
		sprᱦ.ᜉ = 0.15f;
	}

	// Token: 0x040043D5 RID: 17365
	private static bool ᜀ;

	// Token: 0x040043D6 RID: 17366
	private readonly ArrayList ᜁ = new ArrayList();

	// Token: 0x040043D7 RID: 17367
	private int ᜂ;

	// Token: 0x040043D8 RID: 17368
	private int ᜃ;

	// Token: 0x040043D9 RID: 17369
	private RectangleF ᜄ;

	// Token: 0x040043DA RID: 17370
	private readonly Stack ᜅ = new Stack();

	// Token: 0x040043DB RID: 17371
	private static bool ᜆ;

	// Token: 0x040043DC RID: 17372
	private static readonly string ᜇ;

	// Token: 0x040043DD RID: 17373
	private static readonly string ᜈ;

	// Token: 0x040043DE RID: 17374
	private static readonly float ᜉ;
}
