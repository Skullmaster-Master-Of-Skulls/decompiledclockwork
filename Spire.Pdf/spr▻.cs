using System;
using System.Collections;
using System.Drawing;
using spr;

// Token: 0x020008B4 RID: 2228
internal class spr\u25BB
{
	// Token: 0x0600452C RID: 17708 RVA: 0x003773B0 File Offset: 0x003763B0
	internal spr\u25BB(spr\u262A A_0)
	{
		this.ᜃ = A_0;
		if (this.ᜃ.ᜀ().ᜁ() > 1 && this.ᜃ.ᜂ().ᜁ() > 1)
		{
			this.ᜃ.ᜀ().ᜂ();
			this.ᜃ.ᜂ().ᜀ();
			this.ᜀ = new bool[this.ᜃ.ᜂ().ᜁ()];
			this.ᜁ = new bool[this.ᜃ.ᜀ().ᜁ()];
			this.ᜁ();
		}
	}

	// Token: 0x0600452D RID: 17709 RVA: 0x00377454 File Offset: 0x00376454
	private void ᜁ()
	{
		for (;;)
		{
			IL_0048:
			this.ᜀ(false, 0, this.ᜃ.ᜀ().ᜁ() - 1, 0, this.ᜃ.ᜂ().ᜁ() - 1, ref this.ᜂ);
			$UNNAMED_TYPE$ $UNNAMED_TYPE$ = this.ᜂ;
			bool[] array = (bool[])this.ᜁ.Clone();
			bool[] array2 = (bool[])this.ᜀ.Clone();
			int num = 7;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_01AF;
				case 1:
					goto IL_0120;
				case 2:
					if (this.ᜂ.ᜉ() > $UNNAMED_TYPE$.ᜉ())
					{
						num = 0;
						continue;
					}
					goto IL_0146;
				case 3:
					if (this.ᜂ != null)
					{
						num = 9;
						continue;
					}
					goto IL_01AF;
				case 4:
					if (this.ᜂ.ᜉ() != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01FD;
				case 5:
					goto IL_01FD;
				case 6:
					goto IL_0146;
				case 7:
					if (this.ᜂ != null)
					{
						num = 10;
						continue;
					}
					goto IL_0120;
				case 8:
					if (true)
					{
					}
					num = 3;
					continue;
				case 9:
					num = 2;
					continue;
				case 10:
					num = 4;
					continue;
				case 11:
					if (this.ᜂ == null)
					{
						num = 5;
						continue;
					}
					goto IL_01DF;
				case 12:
					goto IL_0166;
				case 13:
					if (this.ᜂ == null)
					{
						num = 6;
						continue;
					}
					return;
				case 14:
					goto IL_01DF;
				case 15:
					if ($UNNAMED_TYPE$ != null)
					{
						num = 8;
						continue;
					}
					goto IL_01AF;
				}
				goto IL_0048;
				IL_0120:
				num = 11;
				continue;
				IL_0146:
				this.ᜂ = $UNNAMED_TYPE$;
				this.ᜁ = array;
				this.ᜀ = array2;
				num = 12;
				continue;
				IL_01AF:
				num = 13;
				continue;
				IL_01DF:
				num = 15;
				continue;
				IL_01FD:
				this.ᜀ();
				this.ᜂ = null;
				this.ᜀ(true, 0, this.ᜃ.ᜀ().ᜁ() - 1, 0, this.ᜃ.ᜂ().ᜁ() - 1, ref this.ᜂ);
				num = 14;
			}
			IL_0166:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_017C;
			}
		}
		IL_017C:
		if (false)
		{
		}
	}

	// Token: 0x0600452E RID: 17710 RVA: 0x003776AC File Offset: 0x003766AC
	private void ᜀ()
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
		sprᯒ.ᜀ(this.ᜁ, false);
		sprᯒ.ᜀ(this.ᜀ, false);
	}

	// Token: 0x0600452F RID: 17711 RVA: 0x00377700 File Offset: 0x00376700
	private void ᜀ(bool A_0, int A_1, int A_2, int A_3, int A_4, ref $UNNAMED_TYPE$ A_5)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num2;
			int num3;
			int num4;
			for (;;)
			{
				spr\u25BB.ᜀ(A_0, A_1, A_2, A_4, A_3, out num, out num2, out num3, out num4);
				ArrayList arrayList = this.ᜀ(!A_0, num3, num4, this.ᜀ(A_0, num), this.ᜀ(A_0, num2));
				int num5 = 20;
				for (;;)
				{
					int num6;
					switch (num5)
					{
					case 0:
						if (arrayList.Count > 2)
						{
							num5 = 26;
							continue;
						}
						return;
					case 1:
						goto IL_01D6;
					case 2:
						goto IL_018E;
					case 3:
						num5 = 7;
						continue;
					case 4:
						num5 = 21;
						continue;
					case 5:
					{
						$UNNAMED_TYPE$ $UNNAMED_TYPE$ = this.ᜀ(A_0, arrayList, num, num2, 0, arrayList.Count - 1);
						num5 = 22;
						continue;
					}
					case 6:
						goto IL_01BF;
					case 7:
						if (A_0)
						{
							num5 = 12;
							continue;
						}
						this.ᜀ(A_0, num3, num4, num, num2 - 1, ref A_5);
						num5 = 24;
						continue;
					case 8:
					{
						$UNNAMED_TYPE$ $UNNAMED_TYPE$;
						A_5 = $UNNAMED_TYPE$;
						num5 = 19;
						continue;
					}
					case 9:
						num5 = 17;
						continue;
					case 10:
						goto IL_01BF;
					case 11:
						if (num < num2 - 1)
						{
							num5 = 3;
							continue;
						}
						return;
					case 12:
						goto IL_021B;
					case 13:
					{
						if (A_0)
						{
							num5 = 25;
							continue;
						}
						if (true)
						{
						}
						$UNNAMED_TYPE$ $UNNAMED_TYPE$;
						this.ᜀ(!A_0, (int)arrayList[num6], (int)arrayList[num6 + 1], num, num2, ref $UNNAMED_TYPE$);
						num5 = 6;
						continue;
					}
					case 14:
						if (num + 1 < num2)
						{
							num5 = 9;
							continue;
						}
						num5 = 11;
						continue;
					case 15:
						goto IL_0117;
					case 16:
						if (num6 >= arrayList.Count - 1)
						{
							num5 = 15;
							continue;
						}
						num5 = 13;
						continue;
					case 17:
						if (A_0)
						{
							num5 = 2;
							continue;
						}
						goto IL_0333;
					case 18:
						goto IL_00EF;
					case 19:
						goto IL_01D6;
					case 20:
						if (arrayList.Count > 1)
						{
							num5 = 5;
							continue;
						}
						num5 = 14;
						continue;
					case 21:
					{
						if (A_5 == null)
						{
							num5 = 8;
							continue;
						}
						$UNNAMED_TYPE$ $UNNAMED_TYPE$;
						A_5.ᜀ($UNNAMED_TYPE$);
						num5 = 1;
						continue;
					}
					case 22:
					{
						$UNNAMED_TYPE$ $UNNAMED_TYPE$;
						if ($UNNAMED_TYPE$ != null)
						{
							num5 = 4;
							continue;
						}
						return;
					}
					case 23:
						goto IL_00EF;
					case 24:
						goto IL_023B;
					case 25:
					{
						$UNNAMED_TYPE$ $UNNAMED_TYPE$;
						this.ᜀ(!A_0, num, num2, (int)arrayList[num6], (int)arrayList[num6 + 1], ref $UNNAMED_TYPE$);
						num5 = 10;
						continue;
					}
					case 26:
						num6 = 0;
						num5 = 23;
						continue;
					}
					break;
					IL_00EF:
					num5 = 16;
					continue;
					IL_01BF:
					num6++;
					num5 = 18;
					continue;
					IL_01D6:
					num5 = 0;
				}
			}
			IL_0117:
			return;
			IL_018E:
			this.ᜀ(A_0, num + 1, num2, num3, num4, ref A_5);
			return;
			IL_021B:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				if (false)
				{
				}
				this.ᜀ(A_0, num, num2 - 1, num3, num4, ref A_5);
				return;
			}
			IL_023B:
			return;
			IL_0333:
			this.ᜀ(A_0, num3, num4, num + 1, num2, ref A_5);
			return;
		}
		}
	}

	// Token: 0x06004530 RID: 17712 RVA: 0x00377AA4 File Offset: 0x00376AA4
	private static void ᜀ(bool A_0, int A_1, int A_2, int A_3, int A_4, out int A_5, out int A_6, out int A_7, out int A_8)
	{
		if (A_0)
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
				break;
			}
			if (true)
			{
			}
			A_5 = A_1;
			A_6 = A_2;
			A_7 = A_4;
			A_8 = A_3;
			return;
		}
		A_5 = A_4;
		A_6 = A_3;
		A_7 = A_1;
		A_8 = A_2;
	}

	// Token: 0x06004531 RID: 17713 RVA: 0x00377B08 File Offset: 0x00376B08
	private spr\u259F ᜀ(bool A_0, int A_1)
	{
		if (!A_0)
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
				break;
			}
			return this.ᜃ.ᜂ().ᜀ(A_1);
		}
		return this.ᜃ.ᜀ().ᜀ(A_1);
	}

	// Token: 0x06004532 RID: 17714 RVA: 0x00377B6C File Offset: 0x00376B6C
	private ArrayList ᜀ(bool A_0, int A_1, int A_2, spr\u259F A_3, spr\u259F A_4)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				arrayList = new ArrayList();
				int num = 0;
				for (;;)
				{
					int num2;
					spr\u237E spr_u237E;
					spr\u237E spr_u237E2;
					switch (num)
					{
					case 0:
						if (!A_0)
						{
							num = 3;
							continue;
						}
						num = 5;
						continue;
					case 1:
						goto IL_00ED;
					case 2:
					{
						if (num2 > A_2)
						{
							num = 12;
							continue;
						}
						spr\u259F spr_u259F = spr_u237E.ᜀ(num2);
						num = 7;
						continue;
					}
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_015E;
						default:
							if (false)
							{
							}
							num = 4;
							continue;
						}
						break;
					case 4:
						spr_u237E2 = this.ᜃ.ᜂ();
						goto IL_016F;
					case 5:
						spr_u237E2 = this.ᜃ.ᜀ();
						goto IL_016F;
					case 6:
					{
						spr\u259F spr_u259F;
						if (spr_u259F.ᜀ(A_4))
						{
							num = 11;
							continue;
						}
						goto IL_012E;
					}
					case 7:
					{
						spr\u259F spr_u259F;
						if (spr_u259F.ᜀ(A_3))
						{
							goto IL_015E;
						}
						goto IL_012E;
					}
					case 8:
						num = 6;
						continue;
					case 9:
						goto IL_00ED;
					case 10:
						goto IL_012E;
					case 11:
						if (true)
						{
						}
						arrayList.Add(num2);
						num = 10;
						continue;
					case 12:
						return arrayList;
					}
					break;
					IL_00ED:
					num = 2;
					continue;
					IL_012E:
					num2++;
					num = 9;
					continue;
					IL_015E:
					num = 8;
					continue;
					IL_016F:
					spr_u237E = spr_u237E2;
					num2 = A_1;
					num = 1;
				}
			}
			return arrayList;
		}
		}
	}

	// Token: 0x06004533 RID: 17715 RVA: 0x00377D00 File Offset: 0x00376D00
	private $UNNAMED_TYPE$ ᜀ(bool A_0, ArrayList A_1, int A_2, int A_3, int A_4, int A_5)
	{
		int num = 7;
		$UNNAMED_TYPE$ $UNNAMED_TYPE$;
		for (;;)
		{
			RectangleF rectangleF;
			switch (num)
			{
			case 0:
				goto IL_0086;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_019B;
				default:
					if (false)
					{
					}
					if (rectangleF.Width > 0f)
					{
						num = 8;
						continue;
					}
					goto IL_0189;
				}
				break;
			case 2:
				goto IL_0086;
			case 3:
				$UNNAMED_TYPE$ = new $UNNAMED_TYPE$(this.ᜃ.ᜂ().ᜀ((int)A_1[A_4]), this.ᜃ.ᜀ().ᜀ(A_2), this.ᜃ.ᜂ().ᜀ((int)A_1[A_5]), this.ᜃ.ᜀ().ᜀ(A_3), !A_0);
				this.ᜁ[A_2] = true;
				this.ᜁ[A_3] = true;
				this.ᜀ[(int)A_1[A_4]] = true;
				this.ᜀ[(int)A_1[A_5]] = true;
				num = 2;
				continue;
			case 4:
			{
				RectangleF rectangleF2;
				if (rectangleF2.Height <= 0f)
				{
					num = 5;
					continue;
				}
				return $UNNAMED_TYPE$;
			}
			case 5:
				goto IL_0189;
			case 6:
				return $UNNAMED_TYPE$;
			case 8:
			{
				RectangleF rectangleF2 = $UNNAMED_TYPE$.ᜅ();
				if (true)
				{
				}
				num = 4;
				continue;
			}
			}
			if (A_0)
			{
				num = 3;
				continue;
			}
			goto IL_019B;
			IL_0086:
			rectangleF = $UNNAMED_TYPE$.ᜅ();
			num = 1;
			continue;
			IL_0189:
			$UNNAMED_TYPE$ = null;
			num = 6;
			continue;
			IL_019B:
			$UNNAMED_TYPE$ = new $UNNAMED_TYPE$(this.ᜃ.ᜂ().ᜀ(A_2), this.ᜃ.ᜀ().ᜀ((int)A_1[A_4]), this.ᜃ.ᜂ().ᜀ(A_3), this.ᜃ.ᜀ().ᜀ((int)A_1[A_5]), !A_0);
			this.ᜁ[(int)A_1[A_4]] = true;
			this.ᜁ[(int)A_1[A_5]] = true;
			this.ᜀ[A_2] = true;
			this.ᜀ[A_3] = true;
			num = 0;
		}
		return $UNNAMED_TYPE$;
	}

	// Token: 0x06004534 RID: 17716 RVA: 0x00377F60 File Offset: 0x00376F60
	internal $UNNAMED_TYPE$ ᜂ()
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
		return this.ᜂ;
	}

	// Token: 0x06004535 RID: 17717 RVA: 0x00377FA4 File Offset: 0x00376FA4
	internal spr\u237E ᜀ(out ArrayList A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0069:
			goto IL_00CA;
		case 1:
			goto IL_0020;
		default:
			goto IL_0020;
		}
		int num;
		int num2;
		spr\u237E spr_u237E;
		for (;;)
		{
			IL_0028:
			switch (num)
			{
			case 0:
				if (num2 >= this.ᜀ.Length)
				{
					num = 5;
					continue;
				}
				num = 6;
				continue;
			case 1:
				goto IL_006B;
			case 2:
				goto IL_0069;
			case 3:
				goto IL_0077;
			case 4:
				spr_u237E.ᜂ(this.ᜃ.ᜂ().ᜀ(num2));
				A_0.Add(num2);
				num = 1;
				continue;
			case 5:
				return spr_u237E;
			case 6:
				if (!this.ᜀ[num2])
				{
					num = 4;
					continue;
				}
				goto IL_006B;
			}
			goto IL_004A;
			IL_006B:
			num2++;
			num = 3;
		}
		IL_0077:
		goto IL_00CA;
		IL_0020:
		if (false)
		{
		}
		IL_004A:
		if (true)
		{
		}
		A_0 = new ArrayList();
		spr_u237E = new spr\u237E();
		num2 = 0;
		num = 2;
		goto IL_0028;
		IL_00CA:
		num = 0;
		goto IL_0028;
	}

	// Token: 0x06004536 RID: 17718 RVA: 0x003780A0 File Offset: 0x003770A0
	internal spr\u237E ᜁ(out ArrayList A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0061:
			goto IL_00BF;
		case 1:
			goto IL_0020;
		default:
			goto IL_0020;
		}
		int num;
		int num2;
		spr\u237E spr_u237E;
		for (;;)
		{
			IL_0028:
			switch (num)
			{
			case 0:
				if (num2 >= this.ᜁ.Length)
				{
					num = 1;
					continue;
				}
				num = 2;
				continue;
			case 1:
				return spr_u237E;
			case 2:
				if (!this.ᜁ[num2])
				{
					num = 3;
					continue;
				}
				goto IL_0063;
			case 3:
				spr_u237E.ᜂ(this.ᜃ.ᜀ().ᜀ(num2));
				A_0.Add(num2);
				num = 4;
				continue;
			case 4:
				goto IL_0063;
			case 5:
				goto IL_0061;
			case 6:
				goto IL_006F;
			}
			goto IL_004A;
			IL_0063:
			num2++;
			num = 6;
		}
		IL_006F:
		goto IL_00BF;
		IL_0020:
		if (false)
		{
		}
		IL_004A:
		A_0 = new ArrayList();
		spr_u237E = new spr\u237E();
		num2 = 0;
		num = 5;
		goto IL_0028;
		IL_00BF:
		if (true)
		{
		}
		num = 0;
		goto IL_0028;
	}

	// Token: 0x06004537 RID: 17719 RVA: 0x00378198 File Offset: 0x00377198
	internal bool[] ᜃ()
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
		return this.ᜀ;
	}

	// Token: 0x06004538 RID: 17720 RVA: 0x003781DC File Offset: 0x003771DC
	internal bool[] ᜄ()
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
		return this.ᜁ;
	}

	// Token: 0x06004539 RID: 17721 RVA: 0x00378220 File Offset: 0x00377220
	internal spr\u262A ᜅ()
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
		return this.ᜃ;
	}

	// Token: 0x040031A6 RID: 12710
	private bool[] ᜀ;

	// Token: 0x040031A7 RID: 12711
	private bool[] ᜁ;

	// Token: 0x040031A8 RID: 12712
	private $UNNAMED_TYPE$ ᜂ;

	// Token: 0x040031A9 RID: 12713
	private readonly spr\u262A ᜃ;
}
