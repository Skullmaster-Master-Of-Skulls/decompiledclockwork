using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using Spire.Pdf.Actions;
using Spire.Pdf.IO;
using Spire.Pdf.Widget;

// Token: 0x02000B59 RID: 2905
[DefaultMember("Item")]
internal class spr\u2077 : spr\u23E2, IEnumerable, sprᠶ
{
	// Token: 0x06005B35 RID: 23349 RVA: 0x0048F990 File Offset: 0x0048E990
	internal spr\u23E2 ᜂ(int A_0)
	{
		int num = 2;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 >= this.ᜈ())
				{
					num2 = 1;
					continue;
				}
				goto IL_00A2;
			case 1:
				goto IL_00A0;
			case 2:
				goto IL_0059;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0059;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					break;
				}
				break;
			}
			if (A_0 >= 0)
			{
				num2 = 2;
				continue;
			}
			break;
			IL_0059:
			num2 = 0;
		}
		IL_0065:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue97f\uec81\ue083\ue385\uf087", num), PdfNamedAction.b("푿\uea81\ue183ꚅ\ue187\ue489\ue88b\ueb8d\ue88f늑\uf793\uf795\uf697몙\uf29b\uf19d풟芡욣쎥袧용즫\uddad쎯銱삳\udeb5\uddb7풹鲻쒽ꖿ냁ꯃ\ue6c5Ꟈ룉\ueccb꧍ꋏ럑뗓ꋕ뷗꣙ﳛꫝ裟蟡諣웥\uabe7藩駫胭蓯\udcf1", num));
		IL_00A0:
		goto IL_0065;
		IL_00A2:
		return this.ᜂ[A_0];
	}

	// Token: 0x06005B36 RID: 23350 RVA: 0x0048FA4C File Offset: 0x0048EA4C
	internal int ᜈ()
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
		return this.ᜂ.Count;
	}

	// Token: 0x06005B37 RID: 23351 RVA: 0x0048FA94 File Offset: 0x0048EA94
	public PrimitiveStatus ᜁ()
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
		return this.ᜄ;
	}

	// Token: 0x06005B38 RID: 23352 RVA: 0x0048FAD8 File Offset: 0x0048EAD8
	public void ᜀ(PrimitiveStatus A_0)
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

	// Token: 0x06005B39 RID: 23353 RVA: 0x0048FB1C File Offset: 0x0048EB1C
	public bool ᜅ()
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
		return this.ᜅ;
	}

	// Token: 0x06005B3A RID: 23354 RVA: 0x0048FB60 File Offset: 0x0048EB60
	public void ᜀ(bool A_0)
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
		this.ᜅ = A_0;
	}

	// Token: 0x06005B3B RID: 23355 RVA: 0x0048FBA4 File Offset: 0x0048EBA4
	public int ᜄ()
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
		return this.ᜆ;
	}

	// Token: 0x06005B3C RID: 23356 RVA: 0x0048FBE8 File Offset: 0x0048EBE8
	public void ᜃ(int A_0)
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
		this.ᜆ = A_0;
	}

	// Token: 0x06005B3D RID: 23357 RVA: 0x0048FC2C File Offset: 0x0048EC2C
	internal spr\u2077()
	{
		this.ᜂ = new List<spr\u23E2>();
	}

	// Token: 0x06005B3E RID: 23358 RVA: 0x0048FC4C File Offset: 0x0048EC4C
	internal spr\u2077(spr\u2077 A_0)
	{
		this.ᜂ = new List<spr\u23E2>(A_0.ᜂ);
	}

	// Token: 0x06005B3F RID: 23359 RVA: 0x0048FC70 File Offset: 0x0048EC70
	internal spr\u2077(int[] A_0)
		: this()
	{
		foreach (int num in A_0)
		{
			this.ᜃ(new spr\u22BC(num));
		}
	}

	// Token: 0x06005B40 RID: 23360 RVA: 0x0048FCA8 File Offset: 0x0048ECA8
	internal spr\u2077(float[] A_0)
		: this()
	{
		foreach (float num in A_0)
		{
			this.ᜃ(new spr\u22BC(num));
		}
	}

	// Token: 0x06005B41 RID: 23361 RVA: 0x0048FCE0 File Offset: 0x0048ECE0
	internal spr\u2077(double[] A_0)
		: this()
	{
		foreach (double num in A_0)
		{
			this.ᜃ(new spr\u22BC(num));
		}
	}

	// Token: 0x06005B42 RID: 23362 RVA: 0x0048FD18 File Offset: 0x0048ED18
	public static spr\u2077 ᜀ(RectangleF A_0)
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
		float[] array = new float[] { A_0.Left, A_0.Top, A_0.Right, A_0.Bottom };
		return new spr\u2077(array);
	}

	// Token: 0x06005B43 RID: 23363 RVA: 0x0048FD8C File Offset: 0x0048ED8C
	public static spr\u2077 ᜀ(Rectangle A_0)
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
		int[] array = new int[] { A_0.Left, A_0.Top, A_0.Right, A_0.Bottom };
		return new spr\u2077(array);
	}

	// Token: 0x06005B44 RID: 23364 RVA: 0x0048FE00 File Offset: 0x0048EE00
	internal void ᜃ(spr\u23E2 A_0)
	{
		int num = 3;
		if (true)
		{
		}
		if (A_0 == null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002C;
				}
			}
			IL_002C:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uee80\ue182\uef84", num));
		}
		this.ᜂ.Add(A_0);
		this.ᜇ();
	}

	// Token: 0x06005B45 RID: 23365 RVA: 0x0048FE70 File Offset: 0x0048EE70
	internal void ᜀ(params spr\u23E2[] A_0)
	{
		int num = 8;
		int num3;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			IL_0055:
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return;
				case 1:
				{
					spr\u23E2 spr_u23E;
					if (spr_u23E == null)
					{
						num2 = 6;
						continue;
					}
					this.ᜂ.Add(spr_u23E);
					num3++;
					num2 = 4;
					continue;
				}
				case 2:
					this.ᜇ();
					num2 = 0;
					continue;
				case 3:
				{
					if (num3 >= A_0.Length)
					{
						num2 = 8;
						continue;
					}
					spr\u23E2 spr_u23E = A_0[num3];
					num2 = 1;
					continue;
				}
				case 4:
					goto IL_00E5;
				case 5:
					goto IL_00E5;
				case 6:
					goto IL_00BC;
				case 7:
					if (true)
					{
					}
					if (A_0.Length > 0)
					{
						num2 = 2;
						continue;
					}
					return;
				case 8:
					num2 = 7;
					continue;
				}
				goto IL_0051;
				IL_00E5:
				num2 = 3;
			}
			IL_00BC:
			throw new ArgumentNullException(PdfNamedAction.b("\uea85\ue187黎\uf88b", num));
		}
		default:
			if (false)
			{
			}
			break;
		}
		IL_0051:
		num3 = 0;
		goto IL_0055;
	}

	// Token: 0x06005B46 RID: 23366 RVA: 0x0048FF90 File Offset: 0x0048EF90
	internal bool ᜀ(spr\u23E2 A_0)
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
		return this.ᜂ.Contains(A_0);
	}

	// Token: 0x06005B47 RID: 23367 RVA: 0x0048FFD8 File Offset: 0x0048EFD8
	internal void ᜀ(int A_0, spr\u23E2 A_1)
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
		this.ᜂ.Insert(A_0, A_1);
		this.ᜇ();
	}

	// Token: 0x06005B48 RID: 23368 RVA: 0x00490028 File Offset: 0x0048F028
	internal int ᜁ(spr\u23E2 A_0)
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
		return this.ᜂ.IndexOf(A_0);
	}

	// Token: 0x06005B49 RID: 23369 RVA: 0x00490070 File Offset: 0x0048F070
	internal void ᜂ(spr\u23E2 A_0)
	{
		int num = 15;
		if (true)
		{
		}
		if (A_0 == null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002C;
				}
			}
			IL_002C:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue88c\ue38e\uf490ﺒ\uf094練\ued98", num));
		}
		this.ᜂ.Remove(A_0);
		this.ᜇ();
	}

	// Token: 0x06005B4A RID: 23370 RVA: 0x004900E0 File Offset: 0x0048F0E0
	internal void ᜀ(int[] A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = A_0.Length;
				spr\u1736[] array = new spr\u1736[this.ᜈ()];
				int[] array2 = new int[this.ᜈ()];
				int num2 = 0;
				int num3 = 15;
				for (;;)
				{
					int ᜇ;
					int num7;
					switch (num3)
					{
					case 0:
					{
						int num4;
						if (num4 >= this.ᜈ())
						{
							num3 = 12;
							continue;
						}
						this.ᜂ[num4] = array[A_0[num4]];
						array2[A_0[num4]] = 1;
						num4++;
						num3 = 36;
						continue;
					}
					case 1:
					{
						int num4 = 0;
						num3 = 38;
						continue;
					}
					case 2:
						if (num2 >= this.ᜈ())
						{
							num3 = 7;
							continue;
						}
						array[num2] = this.ᜂ[num2] as spr\u1736;
						num2++;
						num3 = 18;
						continue;
					case 3:
						goto IL_020F;
					case 4:
						num3 = 26;
						continue;
					case 5:
						goto IL_0340;
					case 6:
						if (this.ᜈ() != num)
						{
							num3 = 20;
							continue;
						}
						goto IL_0477;
					case 7:
						num3 = 16;
						continue;
					case 8:
					{
						if (PdfPageCollection.ᜅ != 0)
						{
							num3 = 24;
							continue;
						}
						int num5 = 0;
						num3 = 9;
						continue;
					}
					case 9:
						goto IL_037A;
					case 10:
						if (num > this.ᜈ())
						{
							num3 = 1;
							continue;
						}
						goto IL_039C;
					case 11:
						if (PdfPageCollection.ᜅ != 0)
						{
							num3 = 21;
							continue;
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
							this.ᜁ(num);
							num3 = 37;
							continue;
						}
						break;
					case 12:
						goto IL_039C;
					case 13:
						goto IL_037A;
					case 14:
					{
						int num5;
						if (num5 >= num)
						{
							num3 = 29;
							continue;
						}
						this.ᜂ[num5] = array[A_0[num5]];
						array2[A_0[num5]] = 1;
						num5++;
						num3 = 13;
						continue;
					}
					case 15:
						goto IL_03DE;
					case 16:
						if (num <= this.ᜈ())
						{
							num3 = 34;
							continue;
						}
						goto IL_0354;
					case 17:
						goto IL_0254;
					case 18:
						goto IL_03DE;
					case 19:
						goto IL_01CA;
					case 20:
						num3 = 23;
						continue;
					case 21:
						this.ᜁ(PdfPageCollection.ᜅ);
						num3 = 19;
						continue;
					case 22:
						ᜇ = PdfPageCollection.ᜇ;
						num3 = 5;
						continue;
					case 23:
						goto IL_045B;
					case 24:
					{
						int num6 = 0;
						num3 = 35;
						continue;
					}
					case 25:
					{
						int num6;
						if (num6 >= PdfPageCollection.ᜅ)
						{
							num3 = 4;
							continue;
						}
						this.ᜂ[num6] = array[A_0[num6]];
						array2[A_0[num6]] = 1;
						num6++;
						num3 = 3;
						continue;
					}
					case 26:
						if (true)
						{
						}
						goto IL_0354;
					case 27:
						goto IL_0275;
					case 28:
						if (num7 >= ᜇ)
						{
							num3 = 27;
							continue;
						}
						num3 = 30;
						continue;
					case 29:
						goto IL_0354;
					case 30:
						if (array2[num7] == 0)
						{
							num3 = 31;
							continue;
						}
						goto IL_01CA;
					case 31:
						num3 = 11;
						continue;
					case 32:
						goto IL_0340;
					case 33:
						goto IL_0254;
					case 34:
						num3 = 8;
						continue;
					case 35:
						goto IL_020F;
					case 36:
						goto IL_00FD;
					case 37:
						goto IL_01CA;
					case 38:
						goto IL_00FD;
					}
					break;
					IL_045B:
					if (PdfPageCollection.ᜈ == 1)
					{
						num3 = 22;
						continue;
					}
					ᜇ = PdfPageCollection.ᜆ;
					num3 = 32;
					continue;
					IL_00FD:
					num3 = 0;
					continue;
					IL_01CA:
					num7++;
					num3 = 17;
					continue;
					IL_020F:
					num3 = 25;
					continue;
					IL_0254:
					num3 = 28;
					continue;
					IL_0340:
					num7 = 0;
					num3 = 33;
					continue;
					IL_0354:
					num3 = 10;
					continue;
					IL_037A:
					num3 = 14;
					continue;
					IL_039C:
					num3 = 6;
					continue;
					IL_03DE:
					num3 = 2;
				}
			}
			IL_0275:
			IL_0477:
			this.ᜇ();
			return;
		}
	}

	// Token: 0x06005B4B RID: 23371 RVA: 0x0049056C File Offset: 0x0048F56C
	internal void ᜁ(int A_0)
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
		this.ᜂ.RemoveAt(A_0);
		this.ᜇ();
	}

	// Token: 0x06005B4C RID: 23372 RVA: 0x004905BC File Offset: 0x0048F5BC
	internal void ᜆ()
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
		this.ᜂ.Clear();
		this.ᜇ();
	}

	// Token: 0x06005B4D RID: 23373 RVA: 0x00490608 File Offset: 0x0048F608
	public RectangleF ᜃ()
	{
		int num = 15;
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
			if (this.ᜈ() >= 4)
			{
				spr\u22BC spr_u22BC = this.ᜀ(0);
				float num2 = spr_u22BC.ᜂ();
				spr_u22BC = this.ᜀ(1);
				float num3 = spr_u22BC.ᜂ();
				spr_u22BC = this.ᜀ(2);
				float num4 = spr_u22BC.ᜂ();
				spr_u22BC = this.ᜀ(3);
				float num5 = spr_u22BC.ᜂ();
				float num6 = Math.Min(num2, num4);
				float num7 = Math.Min(num3, num5);
				float num8 = Math.Abs(num2 - num4);
				float num9 = Math.Abs(num3 - num5);
				RectangleF rectangleF = new RectangleF(num6, num7, num8, num9);
				return rectangleF;
			}
			break;
		}
		throw new InvalidOperationException(PdfNamedAction.b("\uee8c\uee8eﾐ뎒ﮔ\uf896\ued98뮚ﺜ\uf09e쾠햢삤햦\udda8讪\ud9ac삮醰솲킴풶춸\udaba펼\ud8be귀ꛂ\uebc4", num));
	}

	// Token: 0x06005B4E RID: 23374 RVA: 0x004906E8 File Offset: 0x0048F6E8
	public virtual void ᜀ(spr\u24E7 A_0)
	{
		int num = 5;
		for (;;)
		{
			IL_0009:
			int num2 = 5;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					goto IL_00C0;
				case 1:
					goto IL_00E2;
				case 2:
					goto IL_0071;
				case 3:
					goto IL_0073;
				case 4:
					A_0.ᜀ(PdfNamedAction.b("ꎂ", num));
					num2 = 3;
					continue;
				case 6:
				{
					int num4;
					if (num3 >= num4)
					{
						num2 = 1;
						continue;
					}
					this.ᜂ(num3).ᜀ(A_0);
					num2 = 8;
					continue;
				}
				case 7:
					goto IL_00C0;
				case 8:
				{
					int num4;
					if (num3 + 1 != num4)
					{
						num2 = 4;
						continue;
					}
					goto IL_0073;
				}
				}
				if (A_0 != null)
				{
					A_0.ᜀ(PdfNamedAction.b("\ud882", num));
					num3 = 0;
					int num4 = this.ᜈ();
					num2 = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0009;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				IL_0073:
				num3++;
				num2 = 7;
				continue;
				IL_00C0:
				if (true)
				{
				}
				num2 = 6;
			}
		}
		IL_0071:
		throw new ArgumentNullException(PdfNamedAction.b("\uf482\uf784\uee86ﶈ\uee8aﾌ", num));
		IL_00E2:
		A_0.ᜀ(PdfNamedAction.b("\ude82", num));
	}

	// Token: 0x06005B4F RID: 23375 RVA: 0x0049083C File Offset: 0x0048F83C
	public IEnumerator ᜀ()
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
		return this.ᜂ.GetEnumerator();
	}

	// Token: 0x06005B50 RID: 23376 RVA: 0x00490888 File Offset: 0x0048F888
	public void ᜇ()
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
		this.ᜃ = true;
	}

	// Token: 0x06005B51 RID: 23377 RVA: 0x004908CC File Offset: 0x0048F8CC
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
		return this.ᜃ;
	}

	// Token: 0x06005B52 RID: 23378 RVA: 0x00490910 File Offset: 0x0048F910
	public void ᜀ(object A_0)
	{
		int num = 1;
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
					goto IL_0040;
				}
				break;
			case 2:
				if (A_0 == this)
				{
					num = 0;
					continue;
				}
				goto IL_0083;
			case 3:
				num = 2;
				continue;
			case 4:
				goto IL_004F;
			}
			IL_002E:
			if (!(A_0 is sprᨥ))
			{
				num = 3;
				continue;
			}
			goto IL_0040;
			goto IL_002E;
			IL_0040:
			this.ᜃ = false;
			num = 4;
		}
		IL_004F:
		IL_0083:
		if (true)
		{
		}
	}

	// Token: 0x06005B53 RID: 23379 RVA: 0x004909A8 File Offset: 0x0048F9A8
	private spr\u22BC ᜀ(int A_0)
	{
		int num = 13;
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
			spr\u22BC spr_u22BC = this.ᜂ(A_0) as spr\u22BC;
			if (spr_u22BC != null)
			{
				if (true)
				{
				}
				return spr_u22BC;
			}
			break;
		}
		}
		throw new InvalidOperationException(PdfNamedAction.b("\ue88a\uec8c\ue18e놐ﶒ杖\ue396릘\uf89a\uf29c\uf19e힠욢\ud7a4펦覨\udfaa슬辮쎰횲횴쎶\ud8b8햺\udabc펾꓀\uedc2", num));
	}

	// Token: 0x04003F93 RID: 16275
	public const string ᜀ = "[";

	// Token: 0x04003F94 RID: 16276
	public const string ᜁ = "]";

	// Token: 0x04003F95 RID: 16277
	private List<spr\u23E2> ᜂ;

	// Token: 0x04003F96 RID: 16278
	private bool ᜃ;

	// Token: 0x04003F97 RID: 16279
	private PrimitiveStatus ᜄ;

	// Token: 0x04003F98 RID: 16280
	private bool ᜅ;

	// Token: 0x04003F99 RID: 16281
	private int ᜆ;
}
