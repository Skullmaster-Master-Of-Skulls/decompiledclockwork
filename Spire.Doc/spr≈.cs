using System;
using System.Collections;
using System.Drawing;
using Spire.CompoundFile.Doc;
using Spire.Doc.Fields.Shape.Ps.Wrapping;
using Spire.Pdf.General.Paper.Base;

// Token: 0x02000159 RID: 345
internal class spr\u2248
{
	// Token: 0x06000985 RID: 2437 RVA: 0x0007FC2C File Offset: 0x0007EC2C
	internal spr\u2248(sprά A_0)
	{
		this.ᜇ = A_0;
	}

	// Token: 0x06000986 RID: 2438 RVA: 0x0007FC54 File Offset: 0x0007EC54
	internal void ᜂ(spr\u1B70 A_0)
	{
		int num = 15;
		int num2 = 1;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			case 1:
				goto IL_0033;
			default:
				goto IL_0033;
			}
			IL_009B:
			num2 = 0;
			continue;
			IL_0033:
			if (false)
			{
			}
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				this.ᜁ.Clear();
				this.ᜂ = null;
				this.ᜀ = WrapWhat.Fill;
				num2 = 4;
				continue;
			case 2:
				goto IL_0066;
			case 3:
				if (this.ᜀ != WrapWhat.Fill)
				{
					goto IL_009B;
				}
				goto IL_00BC;
			case 4:
				goto IL_0089;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 3;
			}
		}
		IL_0066:
		throw new ArgumentNullException(ClipboardData.b("մᙶ൸፺", num));
		IL_0089:
		IL_00BC:
		this.ᜀ(A_0);
	}

	// Token: 0x06000987 RID: 2439 RVA: 0x0007FD24 File Offset: 0x0007ED24
	internal void ᜀ(byte[] A_0, RectangleF A_1)
	{
		int num = 13;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!A_1.IsEmpty)
				{
					goto IL_00A7;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					num2 = 3;
					continue;
				}
				break;
			case 1:
				goto IL_0046;
			case 3:
				goto IL_0091;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 1;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_0046:
		throw new ArgumentNullException(ClipboardData.b("\u1a72ᡴᙶṸṺ㽼پ\uf580\ue682\uf684", num));
		IL_0091:
		throw new ArgumentNullException(ClipboardData.b("\u1a72ᡴᙶṸṺ㽼ၾ\uf480\ued82\ue184\uf486", num));
		IL_00A7:
		this.ᜀ = WrapWhat.Image;
		this.ᜂ = A_0;
		this.ᜃ = A_1;
	}

	// Token: 0x06000988 RID: 2440 RVA: 0x0007FDF0 File Offset: 0x0007EDF0
	internal void ᜁ(spr\u1B70 A_0)
	{
		int num = 1;
		int num2 = 3;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			case 1:
				goto IL_0033;
			default:
				goto IL_0033;
			}
			IL_0094:
			if (true)
			{
			}
			num2 = 0;
			continue;
			IL_0033:
			if (false)
			{
			}
			switch (num2)
			{
			case 0:
				this.ᜁ.Clear();
				this.ᜂ = null;
				this.ᜀ = WrapWhat.Stroke;
				num2 = 2;
				continue;
			case 1:
				if (this.ᜀ != WrapWhat.Stroke)
				{
					goto IL_0094;
				}
				goto IL_00BD;
			case 2:
				goto IL_0081;
			case 4:
				goto IL_005E;
			}
			if (A_0 == null)
			{
				num2 = 4;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_005E:
		throw new ArgumentNullException(ClipboardData.b("ᝦࡨὪլ", num));
		IL_0081:
		IL_00BD:
		this.ᜀ(A_0);
	}

	// Token: 0x06000989 RID: 2441 RVA: 0x0007FEC4 File Offset: 0x0007EEC4
	internal void ᜀ(spr\u24A6 A_0, RectangleF A_1)
	{
		int num = 9;
		if (A_0 == null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0050;
			}
			if (false)
			{
			}
			if (true)
			{
			}
			throw new ArgumentNullException(ClipboardData.b("౮ၰᵲʹᙶ\u0a78", num));
		}
		IL_0050:
		this.ᜁ.Clear();
		this.ᜂ = null;
		this.ᜀ = WrapWhat.Canvas;
		this.ᜄ = A_0;
		this.ᜃ = A_1;
	}

	// Token: 0x0600098A RID: 2442 RVA: 0x0007FF48 File Offset: 0x0007EF48
	internal static spr\u24A6 ᜀ(sprᲨ A_0)
	{
		spr\u24A6 spr_u24A = new spr\u24A6();
		if (A_0 == null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003B;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return spr_u24A;
		}
		IL_003B:
		spr\u1B70 spr_u1B = spr\u1B70.ᜀ(A_0.ᜀ(), true);
		spr_u1B.ᜀ(new spr\u23F1(spr\u2262.\u1736, 0.1f));
		spr_u24A.ᜁ(spr_u1B);
		return spr_u24A;
	}

	// Token: 0x0600098B RID: 2443 RVA: 0x0007FFBC File Offset: 0x0007EFBC
	internal sprᲨ ᜊ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜉ();
				goto IL_0062;
			case 1:
				goto IL_006A;
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0062:
				num = 1;
				break;
			default:
				if (false)
				{
				}
				if (this.ᜆ != null)
				{
					goto IL_006C;
				}
				num = 0;
				break;
			}
		}
		IL_006A:
		IL_006C:
		return this.ᜆ;
	}

	// Token: 0x0600098C RID: 2444 RVA: 0x0008003C File Offset: 0x0007F03C
	private void ᜀ(spr\u1B70 A_0)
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
		this.ᜁ.Add(A_0);
	}

	// Token: 0x0600098D RID: 2445 RVA: 0x00080084 File Offset: 0x0007F084
	private void ᜉ()
	{
		int num = 11;
		try
		{
			for (;;)
			{
				WrapWhat wrapWhat = this.ᜀ;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00F5;
					case 1:
						goto IL_0188;
					case 2:
						goto IL_0193;
					case 3:
						switch (wrapWhat)
						{
						case WrapWhat.Fill:
							this.ᜈ();
							num2 = 9;
							continue;
						case WrapWhat.Image:
							this.ᜇ();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0108;
							default:
								if (false)
								{
								}
								num2 = 11;
								continue;
							}
							break;
						case WrapWhat.Stroke:
							this.ᜈ();
							num2 = 7;
							continue;
						case WrapWhat.Canvas:
							this.ᜅ();
							num2 = 0;
							continue;
						default:
							num2 = 4;
							continue;
						}
						break;
					case 4:
						num2 = 5;
						continue;
					case 5:
						goto IL_00F3;
					case 6:
						if (this.ᜂ == null)
						{
							num2 = 13;
							continue;
						}
						goto IL_0188;
					case 7:
						goto IL_00F5;
					case 8:
						goto IL_00B4;
					case 9:
						goto IL_00F5;
					case 10:
						this.ᜅ = new spr\u1D3C();
						num2 = 8;
						continue;
					case 11:
						goto IL_00F5;
					case 12:
						if (this.ᜅ == null)
						{
							goto IL_0108;
						}
						goto IL_00B4;
					case 13:
						spr\u2101.ᜀ(this.ᜆ);
						num2 = 1;
						continue;
					}
					break;
					IL_00B4:
					this.ᜆ = spr\u1B69.ᜁ(this.ᜅ);
					num2 = 6;
					continue;
					IL_00F5:
					num2 = 12;
					continue;
					IL_0108:
					num2 = 10;
					continue;
					IL_0188:
					num2 = 2;
				}
			}
			IL_00F3:
			throw new ArgumentOutOfRangeException(ClipboardData.b("♰\u1b72ᑴͶ\u2d78ᑺ⩼ൾ\ue080\uf382", num));
			IL_0193:;
		}
		catch
		{
			this.ᜆ = new sprᲨ(this.ᜄ());
			this.ᜇ.ᜀ(WarningTypeCore.MinorFormattingLoss, WarningSourceCore.Shapes, ClipboardData.b("╰\u1a72ቴὶ൸孺\u0a7cൾ\ue080\uf382\uf584\uee86\ue788\uec8a권\uea8e\ue390\ue192杖\ue596래뮚좜\uec9e좠춢스螦\udaa8\udaaa\ud8ac캮쎰횲閴\udeb6ힸ좺즼\udabeꃀꟂ\uebc4", num));
		}
		if (true)
		{
		}
	}

	// Token: 0x0600098E RID: 2446 RVA: 0x00080284 File Offset: 0x0007F284
	private void ᜈ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0037:
				spr\u1B70[] array = this.ᜀ();
				int num = 0;
				for (;;)
				{
					IL_0040:
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (num < array.Length)
							{
								spr\u1B70 spr_u1B = array[num];
								spr\u1D3C spr_u1D3C = sprṽ.ᜅ(spr_u1B);
								num2 = 2;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0040;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								num2 = 6;
								continue;
							}
							break;
						case 1:
							goto IL_00A5;
						case 2:
						{
							if (this.ᜅ == null)
							{
								num2 = 3;
								continue;
							}
							spr\u1D3C spr_u1D3C;
							this.ᜅ.ᜀ(spr_u1D3C);
							num2 = 5;
							continue;
						}
						case 3:
						{
							spr\u1D3C spr_u1D3C;
							this.ᜅ = new spr\u1D3C(spr_u1D3C);
							num2 = 7;
							continue;
						}
						case 4:
							goto IL_00A5;
						case 5:
							goto IL_004B;
						case 6:
							return;
						case 7:
							goto IL_004B;
						}
						goto IL_0037;
						IL_004B:
						num++;
						num2 = 4;
						continue;
						IL_00A5:
						num2 = 0;
					}
				}
			}
			return;
		}
	}

	// Token: 0x0600098F RID: 2447 RVA: 0x00080398 File Offset: 0x0007F398
	private void ᜇ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				break;
			case 1:
				return;
			case 2:
				if (this.ᜅ != null)
				{
					num = 3;
					continue;
				}
				goto IL_0053;
			case 3:
				num = 6;
				continue;
			case 4:
				this.ᜆ();
				num = 8;
				continue;
			case 5:
				if (this.ᜅ.ᜀ() == 0)
				{
					num = 4;
					continue;
				}
				return;
			case 6:
				if (this.ᜅ.ᜀ() != 0)
				{
					num = 1;
					continue;
				}
				goto IL_0053;
			case 7:
				this.ᜈ();
				num = 2;
				continue;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0049;
				default:
					goto IL_00E7;
				}
				break;
			}
			goto IL_003C;
			IL_0049:
			num = 7;
			continue;
			IL_003C:
			if (this.ᜁ.Count != 0)
			{
				goto IL_0049;
			}
			IL_0053:
			this.ᜅ = spr\u20EF.ᜀ(this.ᜂ, this.ᜃ);
			num = 5;
		}
		IL_00E7:
		if (false)
		{
		}
	}

	// Token: 0x06000990 RID: 2448 RVA: 0x000804BC File Offset: 0x0007F4BC
	private void ᜆ()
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
		this.ᜅ = new spr\u1D3C(new sprᲨ(new PointF[]
		{
			new PointF(this.ᜃ.Left, this.ᜃ.Top),
			new PointF(this.ᜃ.Right, this.ᜃ.Top),
			new PointF(this.ᜃ.Right, this.ᜃ.Bottom),
			new PointF(this.ᜃ.Left, this.ᜃ.Bottom)
		}));
	}

	// Token: 0x06000991 RID: 2449 RVA: 0x000805AC File Offset: 0x0007F5AC
	private void ᜅ()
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
		this.ᜅ = spr\u1ADB.ᜁ(this.ᜄ, this.ᜃ);
	}

	// Token: 0x06000992 RID: 2450 RVA: 0x00080600 File Offset: 0x0007F600
	private RectangleF ᜄ()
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
		spr\u24A6 spr_u24A = this.ᜃ();
		spr\u197E spr_u197E = new spr\u197E();
		return spr_u197E.ᜀ(spr_u24A);
	}

	// Token: 0x06000993 RID: 2451 RVA: 0x00080650 File Offset: 0x0007F650
	private spr\u24A6 ᜃ()
	{
		int num = 17;
		for (;;)
		{
			WrapWhat wrapWhat = this.ᜀ;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0093;
				case 1:
					goto IL_0054;
				case 2:
					switch (wrapWhat)
					{
					case WrapWhat.Fill:
					case WrapWhat.Stroke:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0054;
						default:
							goto IL_007B;
						}
						break;
					case WrapWhat.Image:
						goto IL_005E;
					case WrapWhat.Canvas:
						goto IL_0095;
					default:
						num2 = 1;
						continue;
					}
					break;
				}
				break;
				IL_0054:
				if (true)
				{
				}
				num2 = 0;
			}
		}
		IL_005E:
		return this.ᜁ();
		IL_007B:
		if (false)
		{
		}
		return this.ᜂ();
		IL_0093:
		throw new ArgumentOutOfRangeException(ClipboardData.b("⁶ᅸ\u1a7aॼ⭾\uee80풂\uf784\ue686麗", num));
		IL_0095:
		return this.ᜄ;
	}

	// Token: 0x06000994 RID: 2452 RVA: 0x0008070C File Offset: 0x0007F70C
	private spr\u24A6 ᜂ()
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
		spr\u24A6 spr_u24A = new spr\u24A6();
		spr_u24A.ᜀ(this.ᜀ());
		return spr_u24A;
	}

	// Token: 0x06000995 RID: 2453 RVA: 0x0008075C File Offset: 0x0007F75C
	private spr\u24A6 ᜁ()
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
		spr\u24A6 spr_u24A = new spr\u24A6();
		spr_u24A.ᜁ(new spr\u1DB3(new PointF(this.ᜃ.Left, this.ᜃ.Top), new SizeF(this.ᜃ.Width, this.ᜃ.Height), this.ᜂ));
		return spr_u24A;
	}

	// Token: 0x06000996 RID: 2454 RVA: 0x000807E8 File Offset: 0x0007F7E8
	private spr\u1B70[] ᜀ()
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
		return (spr\u1B70[])this.ᜁ.ToArray(typeof(spr\u1B70));
	}

	// Token: 0x04001384 RID: 4996
	private WrapWhat ᜀ;

	// Token: 0x04001385 RID: 4997
	private readonly ArrayList ᜁ = new ArrayList();

	// Token: 0x04001386 RID: 4998
	private byte[] ᜂ;

	// Token: 0x04001387 RID: 4999
	private RectangleF ᜃ;

	// Token: 0x04001388 RID: 5000
	private spr\u24A6 ᜄ;

	// Token: 0x04001389 RID: 5001
	private spr\u1D3C ᜅ;

	// Token: 0x0400138A RID: 5002
	private sprᲨ ᜆ;

	// Token: 0x0400138B RID: 5003
	private readonly sprά ᜇ;
}
