using System;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg.Classic;
using Spire.Pdf.General.Render.Decode.Tiff.Enums;
using Spire.Pdf.General.Render.Decode.Tiff.Internal;

// Token: 0x02000929 RID: 2345
internal class spr\u22B6 : spr\u22FB
{
	// Token: 0x060047C8 RID: 18376 RVA: 0x003933E8 File Offset: 0x003923E8
	public spr\u22B6(sprὋ A_0, Compression A_1, string A_2)
		: base(A_0, A_1, A_2)
	{
		this.\u1719 = new spr\u1B6B();
	}

	// Token: 0x060047C9 RID: 18377 RVA: 0x003934BC File Offset: 0x003924BC
	private void \u171C()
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
		this.ᜊ = 0U;
		this.ᜋ = 0U;
		this.ᜌ = 0;
		this.ᜍ = false;
		this.ᜎ = false;
		this.ᜏ = 0;
		this.ᜐ = 0;
		this.ᜑ = 0;
		this.\u1712 = 0;
		this.\u1713 = 0;
		this.\u1714 = new uint[3];
		this.\u1715 = new uint[3];
		this.\u1716 = new uint[3];
		this.\u1717 = 0;
		this.\u1718 = null;
		this.\u171B = 0U;
		this.\u171C = 0U;
		this.\u171D = 0U;
		this.\u171E = 0U;
		this.ᜟ = 0U;
		this.ᜠ = 0U;
		this.ᜡ = 0;
		this.ᜢ = 0;
		this.ᜣ = 0;
		this.ᜤ = false;
		this.ᜥ = false;
		this.ᜦ = new byte[4][];
		this.ᜧ = new byte[4][];
		this.ᜨ = new byte[4][];
		this.ᜩ = 0;
		this.ᜪ = false;
		this.ᜫ = 0;
		this.ᜬ = 0U;
		this.ᜭ = 0U;
		this.ᜮ = new byte[3];
		this.ᜯ = new byte[3];
		this.ᜰ = new byte[3];
		this.ᜱ = new byte[3];
		this.\u1732 = new byte[3];
		this.\u1733 = new spr\u22B6.ᜀ[3];
		this.\u1734 = false;
		this.\u1735 = false;
		this.\u1736 = 0;
		this.\u1737 = 0U;
		this.\u1738 = false;
		this.\u1739 = 0;
		this.\u173A = null;
		this.\u173B = null;
		this.\u173C = false;
		this.\u173D = 0U;
		this.\u173E = 0U;
		this.\u173F = 0U;
		this.ᝀ = 0U;
		this.ᝁ = null;
		this.ᝂ = null;
		this.ᝃ = null;
		this.ᝄ = null;
		this.ᝅ = 0U;
		this.ᝆ = 0U;
		this.ᝇ = 0U;
		this.ᝈ = 0U;
		this.ᝉ = spr\u22B6.OJPEGStateInBufferSource.osibsNotSetYet;
		this.ᝊ = 0U;
		this.ᝋ = 0U;
		this.ᝌ = 0U;
		this.ᝍ = false;
		this.ᝎ = 0U;
		this.ᝏ = 0;
		this.ᝐ = 0;
		this.ᝑ = new byte[2048];
		this.\u1752 = spr\u22B6.OJPEGStateOutState.ososSoi;
		this.\u1753 = new byte[2048];
		this.\u1754 = null;
		this.\u1755 = false;
	}

	// Token: 0x060047CA RID: 18378 RVA: 0x0039374C File Offset: 0x0039274C
	public override bool ᜀ()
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
		this.ᜀ.ᜁ(spr\u22B6.ᜉ, spr\u22B6.ᜉ.Length);
		this.\u171C();
		this.ᜌ = 1;
		this.ᜏ = 2;
		this.ᜐ = 2;
		this.ᜀ.ᜀ(TiffTag.YCBCRSUBSAMPLING, new object[] { 2, 2 });
		this.\u171A = this.ᜀ.ᜰ;
		this.ᜀ.ᜰ = this.\u1719;
		this.ᜀ.ᜡ |= TiffFlags.NOREADRAW;
		return true;
	}

	// Token: 0x060047CB RID: 18379 RVA: 0x00393820 File Offset: 0x00392820
	public override bool ᜂ()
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
		return false;
	}

	// Token: 0x060047CC RID: 18380 RVA: 0x0039385C File Offset: 0x0039285C
	public override bool ᜁ()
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
		return true;
	}

	// Token: 0x060047CD RID: 18381 RVA: 0x00393898 File Offset: 0x00392898
	public sprὋ \u171D()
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

	// Token: 0x060047CE RID: 18382 RVA: 0x003938DC File Offset: 0x003928DC
	public override bool ᜌ()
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
		return this.\u171B();
	}

	// Token: 0x060047CF RID: 18383 RVA: 0x00393920 File Offset: 0x00392920
	public override bool ᜁ(short A_0)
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
		return this.ᜃ(A_0);
	}

	// Token: 0x060047D0 RID: 18384 RVA: 0x00393964 File Offset: 0x00392964
	public override bool ᜄ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return this.ᜀ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x060047D1 RID: 18385 RVA: 0x003939AC File Offset: 0x003929AC
	public override bool ᜂ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return this.ᜀ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x060047D2 RID: 18386 RVA: 0x003939F4 File Offset: 0x003929F4
	public override bool ᜃ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return this.ᜀ(A_0, A_1, A_2, A_3);
	}

	// Token: 0x060047D3 RID: 18387 RVA: 0x00393A3C File Offset: 0x00392A3C
	public override bool ᜋ()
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
		return this.\u1719();
	}

	// Token: 0x060047D4 RID: 18388 RVA: 0x00393A80 File Offset: 0x00392A80
	public override bool ᜀ(short A_0)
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
		return this.\u1719();
	}

	// Token: 0x060047D5 RID: 18389 RVA: 0x00393AC4 File Offset: 0x00392AC4
	public override bool ᜈ()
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
		return this.\u1719();
	}

	// Token: 0x060047D6 RID: 18390 RVA: 0x00393B08 File Offset: 0x00392B08
	public override bool ᜁ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return this.\u1719();
	}

	// Token: 0x060047D7 RID: 18391 RVA: 0x00393B4C File Offset: 0x00392B4C
	public override bool ᜆ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return this.\u1719();
	}

	// Token: 0x060047D8 RID: 18392 RVA: 0x00393B90 File Offset: 0x00392B90
	public override bool ᜅ(byte[] A_0, int A_1, int A_2, short A_3)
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
		return this.\u1719();
	}

	// Token: 0x060047D9 RID: 18393 RVA: 0x00393BD4 File Offset: 0x00392BD4
	public override void ᜉ()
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
		this.\u1718();
	}

	// Token: 0x060047DA RID: 18394 RVA: 0x00393C18 File Offset: 0x00392C18
	internal new void ᜁ(bool A_0)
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
		this.\u1755 = A_0;
		this.ᜍ = false;
	}

	// Token: 0x060047DB RID: 18395 RVA: 0x00393C64 File Offset: 0x00392C64
	private bool \u171B()
	{
		int num = 13;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		sprὋ.ᜀ(this.ᜀ.ᜮ, PdfNamedAction.b("쒊잌\udf8e풐풒요\uf296\ued98\uee9a\ued9c\udb9e쒠삢쪤쎦첨", num), PdfNamedAction.b("쾊\ue88cﾎ\ue390\uf692\uf694ﺖ\uf898\uef9a\uf89cﮞ膠슢쮤쎦覨\udfaa\udfac삮쒰톲\ud9b4튶쪸풺킼\udabe\ue1c0곂꧄ꏆ\ue4c8룊만뛎뷐뛒\uf5d4鷖觘黚髜\uffde苠賢裤韦鯨軪黬鳮飰鳲鯴ퟶ铸铺駼髾ⴀ⌂甄欆氈樊縌樎ㄐ瀒稔礖漘縚漜欞Ġ圢䨤ܦ䜨个娬Ȯ䈰䜲䰴嬶尸\u1b3a眼漾рт敄⑆♈♊㵌㵎㑐⁒♔㹖㙘㕚絜㹞འݢ䕤०٨ὪѬ८ࡰ卲ʹቶ\u1778ὺቼൾꆀ\uec82\ue384Ꞇﺈ力\ue48cﮎ\uf890ﶒ\uf294랖\uea98\uf49aﮜ\ueb9e횠슢\ud7a4슦", num), new object[0]);
		return true;
	}

	// Token: 0x060047DC RID: 18396 RVA: 0x00393CDC File Offset: 0x00392CDC
	private bool ᜃ(short A_0)
	{
		int num = 12;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				uint num2;
				if (this.\u1737 > num2)
				{
					num = 23;
					continue;
				}
				goto IL_0100;
			}
			case 1:
				return false;
			case 2:
				if (!this.\u1733[(int)A_0].ᜀ)
				{
					num = 41;
					continue;
				}
				goto IL_01F3;
			case 3:
				if (this.\u1738)
				{
					num = 10;
					continue;
				}
				goto IL_01DC;
			case 4:
			{
				if (this.ᜀ.ᜧ())
				{
					num = 14;
					continue;
				}
				uint num2 = (uint)this.ᜀ.ᜥ;
				num = 32;
				continue;
			}
			case 5:
				if (!this.\u1714())
				{
					num = 24;
					continue;
				}
				goto IL_0241;
			case 6:
				if (!this.\u1735)
				{
					num = 37;
					continue;
				}
				goto IL_0241;
			case 7:
				goto IL_00DA;
			case 8:
				return false;
			case 9:
				this.\u171E();
				num = 33;
				continue;
			case 10:
				this.\u1713();
				num = 25;
				continue;
			case 11:
				num = 26;
				continue;
			case 13:
				return true;
			case 14:
			{
				uint num2 = (uint)this.ᜀ.ᜦ;
				num = 38;
				continue;
			}
			case 15:
				if (!this.\u1717())
				{
					num = 27;
					continue;
				}
				goto IL_0484;
			case 16:
				num = 35;
				continue;
			case 17:
			{
				uint num2;
				if (this.\u1737 >= num2)
				{
					num = 13;
					continue;
				}
				num = 21;
				continue;
			}
			case 18:
				if (!this.ᜂ(A_0))
				{
					num = 8;
					continue;
				}
				goto IL_01F3;
			case 19:
				goto IL_0100;
			case 20:
				if (!this.\u1734)
				{
					num = 11;
					continue;
				}
				goto IL_02A7;
			case 21:
				if (this.\u1739 == 0)
				{
					num = 34;
					continue;
				}
				num = 39;
				continue;
			case 22:
				return false;
			case 23:
				goto IL_0425;
			case 24:
				return false;
			case 25:
				goto IL_01DC;
			case 26:
				if (!this.\u1715())
				{
					num = 1;
					continue;
				}
				goto IL_02A7;
			case 27:
				return false;
			case 28:
				if (this.ᝌ - (uint)this.ᝏ != this.\u1733[(int)A_0].ᜃ)
				{
					num = 31;
					continue;
				}
				goto IL_00DA;
			case 29:
				goto IL_0241;
			case 30:
				num = 28;
				continue;
			case 31:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0100;
				default:
					if (false)
					{
					}
					goto IL_0159;
				}
				break;
			case 32:
				goto IL_0340;
			case 33:
				goto IL_045E;
			case 34:
				num = 15;
				continue;
			case 35:
				if (this.\u1736 == A_0)
				{
					num = 40;
					continue;
				}
				goto IL_0425;
			case 36:
				if (this.\u1735)
				{
					num = 16;
					continue;
				}
				goto IL_0100;
			case 37:
				this.ᜢ = (byte)A_0;
				this.\u1736 = A_0;
				this.\u1737 = (uint)((int)A_0 * this.ᜀ.ᜣ.ᜠ);
				num = 42;
				continue;
			case 38:
				goto IL_0340;
			case 39:
				if (!this.\u1716())
				{
					num = 22;
					continue;
				}
				goto IL_0484;
			case 40:
				num = 0;
				continue;
			case 41:
				if (true)
				{
				}
				num = 18;
				continue;
			case 42:
				if (this.ᝍ)
				{
					num = 30;
					continue;
				}
				goto IL_0159;
			}
			if (!this.ᜍ)
			{
				num = 9;
				continue;
			}
			goto IL_045E;
			IL_00DA:
			num = 5;
			continue;
			IL_0100:
			num = 6;
			continue;
			IL_0159:
			this.ᝉ = this.\u1733[(int)A_0].ᜁ;
			this.ᝊ = this.\u1733[(int)A_0].ᜂ;
			this.ᝌ = this.\u1733[(int)A_0].ᜃ;
			this.ᝍ = false;
			this.ᝎ = this.\u1733[(int)A_0].ᜄ;
			this.ᝏ = 0;
			this.ᝐ = 0;
			num = 7;
			continue;
			IL_01DC:
			this.\u1735 = false;
			num = 19;
			continue;
			IL_01F3:
			num = 4;
			continue;
			IL_0241:
			num = 17;
			continue;
			IL_02A7:
			num = 2;
			continue;
			IL_0340:
			num = 36;
			continue;
			IL_0425:
			num = 3;
			continue;
			IL_045E:
			num = 20;
			continue;
			IL_0484:
			this.\u1737 += 1U;
			num = 29;
		}
		return false;
	}

	// Token: 0x060047DD RID: 18397 RVA: 0x003941E8 File Offset: 0x003931E8
	private new bool ᜀ(byte[] A_0, int A_1, int A_2, short A_3)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				if (!this.ᜀ(A_0, A_1, A_2))
				{
					goto IL_004D;
				}
				return true;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004D;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num = 3;
					continue;
				}
				break;
			case 3:
				if (!this.ᜁ(A_0, A_1, A_2))
				{
					num = 4;
					continue;
				}
				return true;
			case 4:
				return false;
			case 5:
				return false;
			}
			if (this.\u1739 == 0)
			{
				num = 2;
				continue;
			}
			num = 1;
			continue;
			IL_004D:
			num = 5;
		}
		return false;
	}

	// Token: 0x060047DE RID: 18398 RVA: 0x003942A4 File Offset: 0x003932A4
	private bool \u1719()
	{
		int num = 11;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		sprὋ.ᜁ(this.ᜀ.ᜮ, PdfNamedAction.b("욈솊\udd8c쪎횐삒\uf094\ue396\uec98\ueb9a\ud89c\uf19e슠첢솤슦", num), PdfNamedAction.b("욈솊\udd8c쪎횐뎒\uf094練滛\uf49a列\uf69e쾠쒢薤즦욨\udfaa趬\udcae쒰쎲어\ud8b6쮸쾺\ud8bc\udbbe變\ue3c2냄듆곈\uebcaꏌ\uaaceꛐﻒꛔꏖꃘ럚룜\uffdeꯠ돢ꃤꃦ짨裪苬苮臰臲郴蓶諸鋺鋼釾℀樂欄理紈渊氌欎", num), new object[0]);
		return false;
	}

	// Token: 0x060047DF RID: 18399 RVA: 0x0039431C File Offset: 0x0039331C
	private void \u1718()
	{
		for (;;)
		{
			IL_001C:
			this.ᜀ.ᜰ = this.\u171A;
			for (;;)
			{
				IL_0037:
				int num = 2;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						this.\u1713();
						num = 1;
						continue;
					case 1:
						return;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0037;
						default:
							if (false)
							{
							}
							if (this.\u1738)
							{
								num = 0;
								continue;
							}
							return;
						}
						break;
					}
					goto IL_001C;
				}
			}
		}
	}

	// Token: 0x060047E0 RID: 18400 RVA: 0x003943A8 File Offset: 0x003933A8
	private bool \u1717()
	{
		for (;;)
		{
			uint num = this.ᝈ;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 8;
					continue;
				case 1:
					return false;
				case 2:
					goto IL_0128;
				case 3:
					return false;
				case 4:
					if (this.ᜀ((int)(this.ᜐ * 8)) == 0)
					{
						num2 = 1;
						continue;
					}
					this.ᝆ = num;
					num2 = 16;
					continue;
				case 5:
					this.ᝆ += num;
					num2 = 11;
					continue;
				case 6:
					if (num < this.ᝀ)
					{
						num2 = 0;
						continue;
					}
					num2 = 2;
					continue;
				case 7:
					if (this.ᝆ != 0U)
					{
						num2 = 10;
						continue;
					}
					goto IL_00E2;
				case 8:
					if (num > 0U)
					{
						num2 = 9;
						continue;
					}
					return true;
				case 9:
					num2 = 4;
					continue;
				case 10:
					num2 = 17;
					continue;
				case 11:
					if (this.ᝆ == this.ᝀ)
					{
						num2 = 14;
						continue;
					}
					return true;
				case 12:
					goto IL_00A7;
				case 13:
					if (true)
					{
					}
					goto IL_00E2;
				case 14:
					this.ᝆ = 0U;
					num2 = 12;
					continue;
				case 15:
					goto IL_00E2;
				case 16:
					goto IL_0118;
				case 17:
					if (this.ᝀ - this.ᝆ >= num)
					{
						num2 = 5;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0128;
					default:
						if (false)
						{
						}
						num -= this.ᝀ - this.ᝆ;
						this.ᝆ = 0U;
						num2 = 15;
						continue;
					}
					break;
				}
				break;
				IL_00E2:
				num2 = 6;
				continue;
				IL_0128:
				if (this.ᜀ((int)(this.ᜐ * 8)) == 0)
				{
					num2 = 3;
				}
				else
				{
					num -= this.ᝀ;
					num2 = 13;
				}
			}
		}
		IL_00A7:
		return true;
		IL_0118:
		return true;
	}

	// Token: 0x060047E1 RID: 18401 RVA: 0x003945C4 File Offset: 0x003935C4
	private bool \u1716()
	{
		int num = 4;
		for (;;)
		{
			uint num2;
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
					this.\u1754 = new byte[this.ᝇ];
					num = 8;
					continue;
				case 1:
					goto IL_00C0;
				case 2:
					return false;
				case 3:
					if (num2 >= this.ᝈ)
					{
						num = 5;
						continue;
					}
					num = 7;
					continue;
				case 5:
					goto IL_00DF;
				case 6:
					goto IL_00C0;
				case 7:
					if (this.ᜀ(this.\u1754, 1) == 0)
					{
						num = 2;
						continue;
					}
					num2 += 1U;
					num = 6;
					continue;
				case 8:
					goto IL_00E1;
				}
				break;
				IL_00C0:
				num = 3;
				continue;
			}
			IL_0050:
			if (this.\u1754 == null)
			{
				num = 0;
				continue;
			}
			goto IL_00E1;
			goto IL_0050;
			IL_00E1:
			num2 = 0U;
			num = 1;
		}
		return false;
		IL_00DF:
		if (true)
		{
		}
		return true;
	}

	// Token: 0x060047E2 RID: 18402 RVA: 0x003946CC File Offset: 0x003936CC
	private new bool ᜁ(byte[] A_0, int A_1, int A_2)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 21;
			for (;;)
			{
				uint num3;
				uint num5;
				int num8;
				uint num9;
				uint num10;
				int num11;
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03C2;
					default:
						if (false)
						{
						}
						goto IL_00B5;
					}
					break;
				case 1:
					if (this.ᝆ == this.ᝀ)
					{
						num2 = 23;
						continue;
					}
					goto IL_025A;
				case 2:
				{
					if (num3 >= this.ᝅ)
					{
						num2 = 6;
						continue;
					}
					uint num4 = num5;
					byte b = 0;
					num2 = 20;
					continue;
				}
				case 3:
					return false;
				case 4:
					goto IL_025A;
				case 5:
					num2 = 18;
					continue;
				case 6:
					this.ᝆ += 1U;
					num2 = 1;
					continue;
				case 7:
					if (this.ᝆ == 0U)
					{
						num2 = 5;
						continue;
					}
					goto IL_0290;
				case 8:
				{
					byte b;
					if (b >= this.ᜐ)
					{
						num2 = 11;
						continue;
					}
					byte b2 = 0;
					num2 = 22;
					continue;
				}
				case 9:
				{
					uint num4;
					num4 += this.\u173D - (uint)this.ᜏ;
					byte b;
					b += 1;
					goto IL_03C2;
				}
				case 10:
				{
					byte b2;
					if (b2 >= this.ᜏ)
					{
						num2 = 9;
						continue;
					}
					uint num4;
					int num6 = (int)(num4 / this.\u173D);
					int num7 = (int)(num4 % this.\u173D);
					num4 += 1U;
					A_0[num8++] = this.ᝁ[num6][num7];
					b2 += 1;
					if (true)
					{
					}
					num2 = 12;
					continue;
				}
				case 11:
				{
					num5 += (uint)this.ᜏ;
					int num6 = (int)(num9 / this.\u173F);
					int num7 = (int)(num9 % this.\u173F);
					num9 += 1U;
					A_0[num8++] = this.ᝂ[num6][num7];
					num6 = (int)(num10 / this.\u173F);
					num7 = (int)(num10 % this.\u173F);
					num10 += 1U;
					A_0[num8++] = this.ᝃ[num6][num7];
					num3 += 1U;
					num2 = 16;
					continue;
				}
				case 12:
					goto IL_00DF;
				case 13:
					if (num11 <= 0)
					{
						num2 = 19;
						continue;
					}
					goto IL_0319;
				case 14:
					goto IL_0319;
				case 15:
					goto IL_00B0;
				case 16:
					goto IL_0230;
				case 17:
					goto IL_0230;
				case 18:
					if (this.ᜀ((int)(this.ᜐ * 8)) == 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_0290;
				case 19:
					return true;
				case 20:
					goto IL_00B5;
				case 22:
					goto IL_00DF;
				case 23:
					this.ᝆ = 0U;
					num2 = 4;
					continue;
				}
				if ((long)A_2 % (long)((ulong)this.ᝇ) != 0L)
				{
					num2 = 15;
					continue;
				}
				int num12 = A_1;
				num11 = A_2;
				num2 = 14;
				continue;
				IL_00B5:
				num2 = 8;
				continue;
				IL_00DF:
				num2 = 10;
				continue;
				IL_0230:
				num2 = 2;
				continue;
				IL_025A:
				num12 += (int)this.ᝇ;
				num11 -= (int)this.ᝇ;
				num2 = 13;
				continue;
				IL_0290:
				num5 = this.ᝆ * (uint)this.ᜐ * this.\u173D;
				num9 = this.ᝆ * this.\u173F;
				num10 = this.ᝆ * this.\u173F;
				num8 = num12;
				num3 = 0U;
				num2 = 17;
				continue;
				IL_0319:
				num2 = 7;
				continue;
				IL_03C2:
				num2 = 0;
			}
			IL_00B0:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("잇삉\udc8b쮍힏횑\uf193\uf595\uf797ﺙ鍊첝솟햡", num), PdfNamedAction.b("캇\uf889\ued8b\ued8d\ue48fﮑﮓ\uf895聯\uf699벛\ued9d쎟쎡쪣쪥솧쒩즫躭\udeaf\uddb1삳隵쪷\udfb9\uddbb\udabd", num), new object[0]);
			return false;
		}
		}
	}

	// Token: 0x060047E3 RID: 18403 RVA: 0x00394ACC File Offset: 0x00393ACC
	private new bool ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 9;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00F4:
			num2 = 2;
			break;
		default:
			if (false)
			{
			}
			num2 = 5;
			break;
		}
		byte[] array;
		int num3;
		int num4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.ᜀ(array, 1) == 0)
				{
					num2 = 4;
					continue;
				}
				goto IL_00D6;
			case 1:
				return true;
			case 2:
				if (num3 <= 0)
				{
					num2 = 1;
					continue;
				}
				goto IL_0080;
			case 3:
				goto IL_0080;
			case 4:
				return false;
			case 6:
				goto IL_007C;
			}
			if (true)
			{
			}
			if ((long)A_2 % (long)((ulong)this.ᝇ) != 0L)
			{
				num2 = 6;
				continue;
			}
			num4 = A_1;
			array = new byte[this.ᝇ];
			num3 = A_2;
			num2 = 3;
			continue;
			IL_0080:
			num2 = 0;
		}
		IL_007C:
		sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("좆쎈\udb8a좌좎햐\uf692\uf694\uf896ﶘﺚ캜ﲞ삠춢즤캦잨캪\udeac", num), PdfNamedAction.b("솆ﮈ\uea8a\uee8cﮎ\uf890ﲒﮔ\uf696\uf598뮚\uee9cﲞ삠춢즤캦잨캪趬솮\udeb0잲閴얶\udcb8\udaba\ud9bc", num), new object[0]);
		return false;
		IL_00D6:
		Buffer.BlockCopy(array, 0, A_0, num4, array.Length);
		num4 += (int)this.ᝇ;
		num3 -= (int)this.ᝇ;
		goto IL_00F4;
	}

	// Token: 0x060047E4 RID: 18404 RVA: 0x00394C10 File Offset: 0x00393C10
	public void \u171E()
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			int num2 = 11;
			for (;;)
			{
				byte b;
				byte b2;
				switch (num2)
				{
				case 0:
					if (!this.ᜎ)
					{
						num2 = 14;
						continue;
					}
					sprὋ.ᜀ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("얉욋\ude8d햏햑잓\ue395流\ue999ﶛ\uf39d킟캡춣좥쾧\ue9a9쎫\udcad슯ힱힳ습", num), PdfNamedAction.b("\ud989曆\uec8d\ue38f\uf391煉\ue695\uf497\uf399\uf29b劣肟쮡쪣향솧캩즫躭絛\ue2b1\uf1b3\uf1b5颷\udeb9\uddbb쪽ꆿ\ue2c1鿃뷅\uf8c7량\ue0cb뗍\ue1cf꿑觓\uf6d5볗뗙맛귝샟賡诣鋥죧蟩跫髭鏯髱퓳藵跷飹迻鿽淿爁栃漅昇洉Ⰻ稍焏甑㐓怕礗瘙椛笝匟ȡ缣崥ᨧ圩+唭\u032f伱椳വᠷ嬹伻䴽㔿⽁ⵃ⡅⽇橉㽋㭍㉏⅑㕓㭕⡗㙙㕛そݟ䉡\u0d63ࡥ᭧\u0369\u086b୭偯㡱⑳㍵㽷婹\u187bώ\uf47f\ue381ꒃ\uef85ﮇꪉ\uef8b\ue18d\ue28f\ue091\uf193\uf595\uec97", num), new object[] { this.ᜏ, this.ᜐ, b, b2 });
					num2 = 20;
					continue;
				case 1:
					if (this.ᜏ == b)
					{
						num2 = 7;
						continue;
					}
					goto IL_025A;
				case 2:
					sprὋ.ᜀ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("얉욋\ude8d햏햑잓\ue395流\ue999ﶛ\uf39d킟캡춣좥쾧\ue9a9쎫\udcad슯ힱힳ습", num), PdfNamedAction.b("\ud989曆\uec8d\ue38f\uf391煉\ue695\uf497\uf399\uf29b劣肟횡얣솥袧쒩쎫\udaad邯펱쒳욵쪷햹첻첽\ua9bfꏁ냃ꏅ\ue8c7곉ꏋ볍\uf0cfꛑ볓뿕ꯗ龎賛뛝迟雡诣该跧黩黫蟭鏯틱闳飵鳷헹鏻賽\u20ff儁攃欅砇昉椋納䀏眑易䘕焗戙礛爝", num), new object[0]);
					num2 = 24;
					continue;
				case 3:
					sprὋ.ᜀ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("얉욋\ude8d햏햑잓\ue395流\ue999ﶛ\uf39d킟캡춣좥쾧\ue9a9쎫\udcad슯ힱힳ습", num), PdfNamedAction.b("\ud989曆\uec8d\ue38f\uf391煉\ue695\uf497\uf399\uf29b劣肟풡얣쪥\udda7쾩\udfab躭\uebaf즱蒳쮵钷솹趻쎽鶿\ue2c1ꗃ듅귇\ueac9ꋋꇍ\ua4cf\uf2d1뗓뫕듗뗙ꯛ믝蓟싡跣裥죧뻩ꗫ\ua8ed뛯", num), new object[] { this.ᜏ, this.ᜐ });
					num2 = 15;
					continue;
				case 4:
					if (this.ᜐ != b2)
					{
						num2 = 13;
						continue;
					}
					goto IL_0207;
				case 5:
					num2 = 33;
					continue;
				case 6:
					num2 = 26;
					continue;
				case 7:
					num2 = 4;
					continue;
				case 8:
					num2 = 22;
					continue;
				case 9:
					num2 = 28;
					continue;
				case 10:
					sprὋ.ᜀ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("얉욋\ude8d햏햑잓\ue395流\ue999ﶛ\uf39d킟캡춣좥쾧\ue9a9쎫\udcad슯ힱힳ습", num), PdfNamedAction.b("\ud989曆\uec8d\ue38f\uf391煉\ue695\uf497\uf399\uf29b劣肟횡얣솥袧쎩\udfab躭\udeaf\uddb1삳隵쮷\udfb9좻銽\ue0bf믁ꇃ닅\ue8c7막맋곍ꏏ돑맓ꛕ듗동닛망샟诡諣闥臧軩觫컭뫯ꋱ뇳뇵\ud8f7黹鷻諽懿∁怃椅洇礉Ⰻ怍缏昑㐓笕礗渙缛瘝\u001f䘡䄣䀥䤧弩䀫娭\u102f䐱唳娵䴷弹伻ḽ\u1b3f灁桃瑅ᕇ橉摋⁍㽏⁑瑓㝕㙗⍙籛ㅝᑟ\u0a61ţᑥ䡧ᱩ൫ɭկ\u1771ݳ噵\u1977ᙹၻᅽ\uf77f\ue781\ue083ꚅ\ue187\ue489겋\uda8d\ud98f풑튓뾕ꎗ몙ﶛ\ued9d펟힡즣쾥욧충貫\uddad얯킱잳ힵ햷쪹킻ힽ꺿ꗁ\ue4c3꿅ꛇ막ꗋ\uaacd뗏\uf2d1黓蛕鷗鷙ﳛ뫝臟雡藣웥臧駩쳫跭鿯胱蛳鏵鯷軹\udcfb鿽滿昁␃戅洇礉礋氍挏猑礓昕琗猙爛礝\u001f䬡䨣唥䄧丩䤫อ稯戱焳焵ᠷ帹夻崽⼿⽁㑃㑅ⵇ㥉㽋❍㽏㱑", num), new object[0]);
					num2 = 18;
					continue;
				case 12:
					goto IL_02A3;
				case 13:
					goto IL_025A;
				case 14:
					sprὋ.ᜀ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("얉욋\ude8d햏햑잓\ue395流\ue999ﶛ\uf39d킟캡춣좥쾧\ue9a9쎫\udcad슯ힱힳ습", num), PdfNamedAction.b("\ud989曆\uec8d\ue38f\uf391煉\ue695\uf497\uf399\uf29b劣肟횡얣솥袧쎩\udfab躭\udeaf\uddb1삳隵쮷\udfb9좻銽\ue0bf믁ꇃ닅\ue8c7막맋곍ꏏ돑맓ꛕ듗동닛망샟诡諣闥臧軩觫컭뫯ꋱ뇳뇵\ud8f7黹鷻諽懿∁弃紅㠇眉\u200b甍ℏ漑䤓㘕簗甙礛洝\u001f䰡䬣別\u0827䜩䴫娭匯娱ᐳ刵崷尹崻䬽ⰿ㙁摃ぅ⥇♉㥋⭍⍏牑ན摕瑗桙ś敝䁟\u0361ᝣᕥᵧݩիmᝯ剱ݳ\u0375\u1a77ॹᵻ\u137d\uf07f\uee81\ued83\ue885\uef87ꪉ\ue58b\ue08d\ue38fﮑ\uf093\uf395뢗킙첛\udb9d\ue79f芡삣장\udca7쮩貫잭쎯銱ힳ\ud9b5쪷좹\ud9bb\uddbd뒿", num), new object[] { this.ᜏ, this.ᜐ });
					goto IL_059B;
				case 15:
					goto IL_0336;
				case 16:
					if (this.ᜥ)
					{
						num2 = 23;
						continue;
					}
					goto IL_033B;
				case 17:
					if (!this.ᜥ)
					{
						num2 = 25;
						continue;
					}
					goto IL_0207;
				case 18:
					goto IL_02A8;
				case 19:
					goto IL_02A8;
				case 20:
					goto IL_0207;
				case 21:
					goto IL_033B;
				case 22:
					if (!this.ᜎ)
					{
						num2 = 10;
						continue;
					}
					sprὋ.ᜀ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("얉욋\ude8d햏햑잓\ue395流\ue999ﶛ\uf39d킟캡춣좥쾧\ue9a9쎫\udcad슯ힱힳ습", num), PdfNamedAction.b("\ud989曆\uec8d\ue38f\uf391煉\ue695\uf497\uf399\uf29b劣肟쮡쪣향솧캩즫躭絛\ue2b1\uf1b3\uf1b5颷\udeb9\uddbb쪽ꆿ\ue2c1ꃃ꧅귇막\ueccbꃍ뿏ꛑ\uf4d3믕맗껙뿛뛝샟釡釣蓥鯧诩臫黭鳯鯱髳釵\ud8f7軹鷻駽\u20ff琁攃樅紇漉缋⸍䬏椑␓欕㐗愙ⴛ挝紟ȡణ䠥䜧堩ఫ伭帯䬱ᐳ夵䰷刹夻䰽怿㑁╃⩅㵇⽉㽋湍ㅏ㹑㡓㥕⽗㽙㡛繝य़ౡ䑣㉥ⅧⱩ⩫䝭䭯剱ᕳյ୷\u0f79ᅻ\u177d\uee7f\ue581ꒃ\uf585ﶇ\ue889ﾋ\uef8dﶏ\ue291\uf893ﾕ\uf697ﶙ벛\uf79d캟톡춣슥춧誩\ue6abﺭ\uf5af\uf5b1钳튵\ud9b7캹\uddbb麽\ua9bf뇁\ue4c3ꗅꟇ룉뻋ꯍ돏ꛑ\uf4d3럕뛗뻙ﳛ뫝藟釡釣蓥鯧诩臫黭鳯鯱髳釵\ud8f7鏹鋻跽槿昁愃★䈇娉䤋䤍』瘑焓甕眗眙氛氝䔟儡圣伥䜧䐩", num), new object[] { b, b2 });
					num2 = 19;
					continue;
				case 23:
					this.ᜏ = 1;
					this.ᜐ = 1;
					num2 = 21;
					continue;
				case 24:
					goto IL_0282;
				case 25:
					num2 = 0;
					continue;
				case 26:
					if (this.ᜀ.ᜣ.ᜋ != Photometric.YCBCR)
					{
						num2 = 9;
						continue;
					}
					goto IL_0398;
				case 27:
					if (this.ᜎ)
					{
						num2 = 2;
						continue;
					}
					goto IL_0282;
				case 28:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_059B;
					default:
						if (false)
						{
						}
						if (this.ᜀ.ᜣ.ᜋ != Photometric.ITULAB)
						{
							num2 = 32;
							continue;
						}
						goto IL_0398;
					}
					break;
				case 29:
					goto IL_0207;
				case 30:
					if (this.ᜥ)
					{
						num2 = 8;
						continue;
					}
					goto IL_02A8;
				case 31:
					if (!this.ᜥ)
					{
						num2 = 5;
						continue;
					}
					goto IL_05AC;
				case 32:
					goto IL_01D5;
				case 33:
					if (this.ᜏ < this.ᜐ)
					{
						num2 = 3;
						continue;
					}
					goto IL_05AC;
				}
				if (this.ᜀ.ᜣ.ᜏ == 3)
				{
					num2 = 6;
					continue;
				}
				IL_01D5:
				num2 = 27;
				continue;
				IL_0207:
				num2 = 30;
				continue;
				IL_025A:
				num2 = 17;
				continue;
				IL_0282:
				this.ᜏ = 1;
				this.ᜐ = 1;
				this.ᜥ = false;
				num2 = 12;
				continue;
				IL_02A8:
				num2 = 31;
				continue;
				IL_033B:
				this.ᜤ = false;
				num2 = 1;
				continue;
				IL_0398:
				this.ᜍ = true;
				b = this.ᜏ;
				b2 = this.ᜐ;
				this.ᜤ = true;
				this.\u1712();
				num2 = 16;
				continue;
				IL_059B:
				num2 = 29;
			}
			IL_02A3:
			IL_0336:
			IL_05AC:
			this.ᜍ = true;
			return;
		}
		}
	}

	// Token: 0x060047E5 RID: 18405 RVA: 0x003951D0 File Offset: 0x003941D0
	private bool \u1715()
	{
		int num = 15;
		for (;;)
		{
			this.\u171C = (uint)this.ᜀ.ᜣ.ᜁ;
			this.\u171D = (uint)this.ᜀ.ᜣ.ᜂ;
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.ᜢ = 0;
					this.ᜣ = this.ᜡ;
					this.ᜏ = 1;
					this.ᜐ = 1;
					num2 = 1;
					continue;
				case 1:
					goto IL_01C2;
				case 2:
					goto IL_0275;
				case 3:
					goto IL_00FF;
				case 4:
					if (this.ᜟ < this.\u171D)
					{
						num2 = 5;
						continue;
					}
					goto IL_0275;
				case 5:
					num2 = 12;
					continue;
				case 6:
					goto IL_01C2;
				case 7:
					goto IL_00E3;
				case 8:
					if (this.ᜀ.ᜧ())
					{
						num2 = 13;
						continue;
					}
					this.\u171E = this.\u171C;
					this.ᜟ = (uint)this.ᜀ.ᜣ.ᜐ;
					this.ᜠ = this.\u171D;
					num2 = 9;
					continue;
				case 9:
					goto IL_00FF;
				case 10:
					if (true)
					{
					}
					if (this.ᜡ != 3)
					{
						num2 = 14;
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
						this.ᜢ = 0;
						num2 = 18;
						continue;
					}
					break;
				case 11:
					return false;
				case 12:
					if ((ulong)this.ᜟ % (ulong)((long)(this.ᜐ * 8)) != 0UL)
					{
						num2 = 7;
						continue;
					}
					this.\u1717 = (ushort)(((ulong)this.\u171E + (ulong)((long)(this.ᜏ * 8)) - 1UL) / (ulong)((long)(this.ᜏ * 8)) * ((ulong)this.ᜟ / (ulong)((long)(this.ᜐ * 8))));
					num2 = 2;
					continue;
				case 13:
					this.\u171E = (uint)this.ᜀ.ᜣ.ᜄ;
					this.ᜟ = (uint)this.ᜀ.ᜣ.ᜅ;
					this.ᜠ = (this.\u171D + this.ᜟ - 1U) / this.ᜟ * this.ᜟ;
					num2 = 3;
					continue;
				case 14:
					goto IL_02FF;
				case 15:
					if (this.ᜡ == 1)
					{
						num2 = 0;
						continue;
					}
					num2 = 10;
					continue;
				case 16:
					this.ᜣ = 3;
					num2 = 17;
					continue;
				case 17:
					goto IL_01C2;
				case 18:
					if (this.ᜀ.ᜣ.\u1718 == PlanarConfig.CONTIG)
					{
						num2 = 16;
						continue;
					}
					this.ᜣ = 1;
					num2 = 6;
					continue;
				case 19:
					if (!this.\u1712())
					{
						num2 = 11;
						continue;
					}
					goto IL_03CB;
				}
				break;
				IL_00FF:
				this.ᜡ = (byte)this.ᜀ.ᜣ.ᜏ;
				num2 = 15;
				continue;
				IL_01C2:
				num2 = 4;
				continue;
				IL_0275:
				num2 = 19;
			}
		}
		IL_00E3:
		sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("슌얎손횒튔얖ﲘ漢列힞쒠슢솤슦\udba8\ue2aa쎬즮\udeb0", num), PdfNamedAction.b("쒌\ue18e\uf290ﲒ\uf894\ue796\uf898\uef9a\uf49cﶞ춠욢薤톦첨\ud9aa\ud9ac욮튰튲\ud9b4鞶쪸캺\udfbc첾ꃀ껂뗄ꯆꃈꗊ\uaacc\uefce냐뷒뇔\uf7d6냘뛚볜룞蓠쏢雤鏦鯨苪鷬샮藰髲駴鋶\ud9f8韺飼釾昀眂洄", num), new object[0]);
		return false;
		IL_02FF:
		sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("슌얎손횒튔얖ﲘ漢列힞쒠슢솤슦\udba8\ue2aa쎬즮\udeb0", num), PdfNamedAction.b("\ude8c\uee8eﲐ\ue392璉\uf296\uea98쮚\uf89c\ued9e\uf1a0쪢\udda4슦얨讪횬龮첰鎲\udbb4\ud8b6춸鮺캼쪾뇀돂\uaac4뗆뷈껊꧌\uefce럐볒\ua7d4\uf7d6귘돚드곞쇠胢諤諦駨駪裬鳮苰髲髴駶\ud9f8裺黼韾搀渂怄", num), new object[] { this.ᜡ });
		return false;
		IL_03CB:
		this.\u1733[0].ᜀ = true;
		this.\u1733[0].ᜁ = this.ᝉ;
		this.\u1733[0].ᜂ = this.ᝊ;
		this.\u1733[0].ᜃ = this.ᝌ - (uint)this.ᝏ;
		this.\u1733[0].ᜄ = this.ᝎ + (uint)this.ᝏ;
		this.\u1734 = true;
		return true;
	}

	// Token: 0x060047E6 RID: 18406 RVA: 0x0039562C File Offset: 0x0039462C
	private new bool ᜂ(short A_0)
	{
		for (;;)
		{
			this.ᜢ = (byte)(A_0 - 1);
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return false;
				case 1:
				{
					byte b;
					if (b == 255)
					{
						num = 17;
						continue;
					}
					goto IL_0206;
				}
				case 2:
					return false;
				case 3:
					return true;
				case 4:
					goto IL_0133;
				case 5:
					num = 19;
					continue;
				case 6:
					goto IL_0133;
				case 7:
				{
					byte b;
					if (b != 255)
					{
						num = 5;
						continue;
					}
					goto IL_01DE;
				}
				case 8:
					if ((short)this.ᜢ >= A_0)
					{
						num = 3;
						continue;
					}
					goto IL_0206;
				case 9:
					IL_008D:
					if (true)
					{
					}
					this.ᜢ += 1;
					num = 14;
					continue;
				case 10:
					if (this.\u1733[(int)this.ᜢ].ᜀ)
					{
						num = 15;
						continue;
					}
					this.ᜢ -= 1;
					num = 6;
					continue;
				case 11:
					goto IL_019B;
				case 12:
					goto IL_019B;
				case 13:
				{
					byte b;
					if (!this.ᜀ(out b))
					{
						num = 0;
						continue;
					}
					num = 7;
					continue;
				}
				case 14:
					if (!this.ᜎ())
					{
						num = 2;
						continue;
					}
					this.\u1733[(int)this.ᜢ].ᜀ = true;
					this.\u1733[(int)this.ᜢ].ᜁ = this.ᝉ;
					this.\u1733[(int)this.ᜢ].ᜂ = this.ᝊ;
					this.\u1733[(int)this.ᜢ].ᜃ = this.ᝌ - (uint)this.ᝏ;
					this.\u1733[(int)this.ᜢ].ᜄ = this.ᝎ + (uint)this.ᝏ;
					num = 11;
					continue;
				case 15:
					this.ᝉ = this.\u1733[(int)this.ᜢ].ᜁ;
					this.ᝊ = this.\u1733[(int)this.ᜢ].ᜂ;
					this.ᝌ = this.\u1733[(int)this.ᜢ].ᜃ;
					this.ᝍ = false;
					this.ᝎ = this.\u1733[(int)this.ᜢ].ᜄ;
					this.ᝏ = 0;
					this.ᝐ = 0;
					num = 12;
					continue;
				case 16:
					return false;
				case 17:
					goto IL_01DE;
				case 18:
				{
					byte b;
					if (!this.ᜀ(out b))
					{
						num = 16;
						continue;
					}
					num = 1;
					continue;
				}
				case 19:
				{
					byte b;
					if (b == 218)
					{
						num = 9;
						continue;
					}
					goto IL_0206;
				}
				}
				break;
				IL_019B:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008D;
				default:
					if (false)
					{
					}
					num = 8;
					continue;
				}
				IL_0133:
				num = 10;
				continue;
				IL_01DE:
				num = 13;
				continue;
				IL_0206:
				num = 18;
			}
		}
		return false;
	}

	// Token: 0x060047E7 RID: 18407 RVA: 0x00395984 File Offset: 0x00394984
	private bool \u1714()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.\u1752 = spr\u22B6.OJPEGStateOutState.ososSoi;
				this.ᜩ = 0;
				this.\u173A = new sprᨖ(this);
				if (true)
				{
				}
				int num = 32;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0276;
					case 1:
					{
						this.ᝄ[2] = new byte[this.ᝀ][];
						uint num2 = 0U;
						num = 22;
						continue;
					}
					case 2:
						if (!this.\u173C)
						{
							num = 29;
							continue;
						}
						goto IL_050C;
					case 3:
						goto IL_050C;
					case 4:
					{
						this.ᝄ = new byte[3][][];
						this.ᝄ[0] = new byte[this.\u173E][];
						uint num3 = 0U;
						num = 0;
						continue;
					}
					case 5:
						if (!this.ᜃ())
						{
							num = 36;
							continue;
						}
						goto IL_0649;
					case 6:
						if (this.ᜣ > 1)
						{
							num = 30;
							continue;
						}
						goto IL_03FD;
					case 7:
					{
						uint num4;
						if (num4 >= this.ᝀ)
						{
							goto IL_04C2;
						}
						this.ᝄ[1][(int)((UIntPtr)num4)] = this.ᝂ[(int)((UIntPtr)num4)];
						num4 += 1U;
						num = 14;
						continue;
					}
					case 8:
						goto IL_044F;
					case 9:
					{
						uint num2;
						if (num2 >= this.ᝀ)
						{
							num = 16;
							continue;
						}
						this.ᝄ[2][(int)((UIntPtr)num2)] = this.ᝃ[(int)((UIntPtr)num2)];
						num2 += 1U;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_04C2;
						default:
							if (false)
							{
							}
							num = 10;
							continue;
						}
						break;
					}
					case 10:
						goto IL_0425;
					case 11:
						if (!this.ᜥ)
						{
							num = 18;
							continue;
						}
						goto IL_03FD;
					case 12:
						this.\u1718.ᜆ(false);
						this.\u1718.ᜁ(J_COLOR_SPACE.JCS_YCbCr);
						this.\u1718.ᜀ(J_COLOR_SPACE.JCS_RGB);
						num = 25;
						continue;
					case 13:
						if (this.ᜀ(true) == ReadResult.JPEG_SUSPENDED)
						{
							num = 24;
							continue;
						}
						num = 11;
						continue;
					case 14:
						goto IL_04AA;
					case 15:
					{
						int num5;
						if ((long)num5 >= (long)((ulong)this.\u173E))
						{
							num = 17;
							continue;
						}
						this.ᝁ[num5] = new byte[this.\u173D];
						num5++;
						num = 21;
						continue;
					}
					case 16:
						this.ᝅ = (this.\u171E + (uint)this.ᜏ - 1U) / (uint)this.ᜏ;
						this.ᝆ = 0U;
						this.ᝇ = (uint)((ulong)this.ᝅ * (ulong)((long)(this.ᜐ * this.ᜏ + 2)));
						this.ᝈ = (this.ᜟ + (uint)this.ᜐ - 1U) / (uint)this.ᜐ;
						this.\u173C = true;
						num = 3;
						continue;
					case 17:
					{
						this.ᝂ = new byte[this.ᝀ][];
						this.ᝃ = new byte[this.ᝀ][];
						int num6 = 0;
						num = 35;
						continue;
					}
					case 18:
						num = 6;
						continue;
					case 19:
					{
						int num6;
						if ((long)num6 >= (long)((ulong)this.ᝀ))
						{
							num = 4;
							continue;
						}
						this.ᝂ[num6] = new byte[this.\u173F];
						this.ᝃ[num6] = new byte[this.\u173F];
						num6++;
						num = 8;
						continue;
					}
					case 20:
						goto IL_04AA;
					case 21:
						goto IL_03D5;
					case 22:
						goto IL_0425;
					case 23:
						goto IL_03D5;
					case 24:
						return false;
					case 25:
						goto IL_023F;
					case 26:
						goto IL_023F;
					case 27:
						goto IL_0276;
					case 28:
						return false;
					case 29:
					{
						this.\u173D = (uint)(((ulong)this.\u171E + (ulong)((long)(this.ᜏ * 8)) - 1UL) / (ulong)((long)(this.ᜏ * 8)) * (ulong)this.ᜏ * 8UL);
						this.\u173E = (uint)(this.ᜐ * 8);
						this.\u173F = this.\u173D / (uint)this.ᜏ;
						this.ᝀ = 8U;
						this.ᝁ = new byte[this.\u173E][];
						int num5 = 0;
						num = 23;
						continue;
					}
					case 30:
						this.\u1718.ᜈ(true);
						this.\u1718.ᜆ(false);
						this.\u1739 = 0;
						num = 2;
						continue;
					case 31:
					{
						this.ᝄ[1] = new byte[this.ᝀ][];
						uint num4 = 0U;
						num = 20;
						continue;
					}
					case 32:
						if (!this.ᜄ())
						{
							num = 28;
							continue;
						}
						this.\u1738 = true;
						this.\u173B = new spr\u1B5E(this);
						this.\u1718.ᜀ(this.\u173B);
						num = 13;
						continue;
					case 33:
						if (this.\u1755)
						{
							num = 12;
							continue;
						}
						this.\u1718.ᜁ(J_COLOR_SPACE.JCS_UNKNOWN);
						this.\u1718.ᜀ(J_COLOR_SPACE.JCS_UNKNOWN);
						num = 26;
						continue;
					case 34:
						goto IL_050C;
					case 35:
						goto IL_044F;
					case 36:
						return false;
					case 37:
					{
						uint num3;
						if (num3 >= this.\u173E)
						{
							num = 31;
							continue;
						}
						this.ᝄ[0][(int)((UIntPtr)num3)] = this.ᝁ[(int)((UIntPtr)num3)];
						num3 += 1U;
						num = 27;
						continue;
					}
					}
					break;
					IL_023F:
					this.\u1739 = 1;
					this.ᝇ = (uint)this.ᜣ * this.\u171E;
					this.ᝈ = this.ᜟ;
					num = 34;
					continue;
					IL_0276:
					num = 37;
					continue;
					IL_03D5:
					num = 15;
					continue;
					IL_03FD:
					num = 33;
					continue;
					IL_0425:
					num = 9;
					continue;
					IL_044F:
					num = 19;
					continue;
					IL_04AA:
					num = 7;
					continue;
					IL_04C2:
					num = 1;
					continue;
					IL_050C:
					num = 5;
				}
			}
			return false;
			IL_0649:
			this.\u1735 = true;
			return true;
		}
	}

	// Token: 0x060047E8 RID: 18408 RVA: 0x00395FE4 File Offset: 0x00394FE4
	private void \u1713()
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
		this.\u1718.\u173D();
		this.\u1738 = false;
	}

	// Token: 0x060047E9 RID: 18409 RVA: 0x00396034 File Offset: 0x00395034
	private bool \u1712()
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 12;
			byte b2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					ushort num3;
					if (num3 < 2)
					{
						num2 = 34;
						continue;
					}
					num2 = 46;
					continue;
				}
				case 1:
					goto IL_01F5;
				case 2:
					return false;
				case 3:
					sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("속\uda8f슑톓톕쪗ﾙﶛ瞧\ue89f잡얣슥춧\ud8a9\ue5ab삭횯\uddb1\ue7b3펵\udbb7", num), PdfNamedAction.b("춍ﾏ\ue091\ue693\ue395\ue897\uee99벛풝\uf09f\ue7a1\ue3a3蚥첧쮩\ud8ab쾭", num), new object[0]);
					num2 = 65;
					continue;
				case 4:
				{
					JPEG_MARKER jpeg_MARKER;
					switch (jpeg_MARKER)
					{
					case JPEG_MARKER.SOF0:
					case JPEG_MARKER.SOF1:
					case JPEG_MARKER.SOF3:
						num2 = 51;
						continue;
					case JPEG_MARKER.SOF2:
						goto IL_0254;
					case JPEG_MARKER.DHT:
						num2 = 71;
						continue;
					default:
						num2 = 43;
						continue;
					}
					break;
				}
				case 5:
					goto IL_0593;
				case 6:
					return true;
				case 7:
					return false;
				case 8:
				{
					if (!this.ᜇ())
					{
						num2 = 42;
						continue;
					}
					byte b = 1;
					num2 = 31;
					continue;
				}
				case 9:
					num2 = 56;
					continue;
				case 10:
					if (!this.ᜐ())
					{
						num2 = 35;
						continue;
					}
					goto IL_091B;
				case 11:
					this.\u171B = (uint)this.ᜀ.ᜣ().ᜁ(this.ᜀ.ᜮ);
					num2 = 28;
					continue;
				case 13:
					goto IL_0749;
				case 14:
					return false;
				case 15:
					return true;
				case 16:
					if (!this.ᜊ())
					{
						num2 = 49;
						continue;
					}
					num2 = 8;
					continue;
				case 17:
					if (b2 != 255)
					{
						num2 = 29;
						continue;
					}
					goto IL_01A2;
				case 18:
				{
					byte b;
					if (b >= this.ᜡ)
					{
						num2 = 26;
						continue;
					}
					this.ᜮ[(int)b] = b;
					b += 1;
					num2 = 19;
					continue;
				}
				case 19:
					goto IL_01CC;
				case 20:
					return false;
				case 21:
				{
					byte b;
					if (b >= this.ᜡ)
					{
						num2 = 75;
						continue;
					}
					this.ᜱ[(int)b] = b;
					b += 1;
					num2 = 23;
					continue;
				}
				case 22:
					goto IL_06A5;
				case 23:
					goto IL_0943;
				case 24:
					if (!this.ᜎ())
					{
						num2 = 14;
						continue;
					}
					goto IL_091B;
				case 25:
					num2 = 41;
					continue;
				case 26:
				{
					this.ᜯ[0] = (byte)(((int)this.ᜏ << 4) | (int)this.ᜐ);
					byte b = 1;
					num2 = 32;
					continue;
				}
				case 27:
					if (!this.ᜁ(out b2))
					{
						num2 = 13;
						continue;
					}
					num2 = 45;
					continue;
				case 28:
					goto IL_059A;
				case 29:
				{
					JPEG_MARKER jpeg_MARKER = (JPEG_MARKER)b2;
					num2 = 4;
					continue;
				}
				case 30:
					return false;
				case 31:
					goto IL_0943;
				case 32:
					goto IL_02EE;
				case 33:
					if (this.ᜊ != 0U)
					{
						num2 = 9;
						continue;
					}
					goto IL_01F5;
				case 34:
					goto IL_0794;
				case 35:
					return false;
				case 36:
					goto IL_02EE;
				case 37:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0794;
					default:
						if (false)
						{
						}
						goto IL_0724;
					}
					break;
				case 38:
					if (!this.ᜪ)
					{
						num2 = 25;
						continue;
					}
					return true;
				case 39:
					this.ᜅ();
					num2 = 66;
					continue;
				case 40:
					if (this.ᜤ)
					{
						num2 = 6;
						continue;
					}
					num2 = 38;
					continue;
				case 41:
				{
					if (!this.ᜍ())
					{
						num2 = 53;
						continue;
					}
					this.ᜫ = 192;
					byte b = 0;
					num2 = 72;
					continue;
				}
				case 42:
					return false;
				case 43:
					num2 = 60;
					continue;
				case 44:
				{
					byte b;
					if (b >= this.ᜡ)
					{
						num2 = 68;
						continue;
					}
					this.ᜯ[(int)b] = 17;
					b += 1;
					num2 = 36;
					continue;
				}
				case 45:
					if (b2 == 255)
					{
						num2 = 39;
						continue;
					}
					goto IL_0178;
				case 46:
				{
					ushort num3;
					if (num3 > 2)
					{
						num2 = 50;
						continue;
					}
					goto IL_091B;
				}
				case 47:
					this.ᜊ = 0U;
					this.ᜋ = 0U;
					num2 = 70;
					continue;
				case 48:
					if (!this.ᜤ)
					{
						num2 = 3;
						continue;
					}
					return false;
				case 49:
					return false;
				case 50:
				{
					ushort num3;
					this.ᜀ(num3 - 2);
					num2 = 63;
					continue;
				}
				case 51:
					if (!this.ᜀ(b2))
					{
						num2 = 30;
						continue;
					}
					num2 = 55;
					continue;
				case 52:
					goto IL_0178;
				case 53:
					return false;
				case 54:
					num2 = 58;
					continue;
				case 55:
					if (this.ᜤ)
					{
						num2 = 15;
						continue;
					}
					goto IL_091B;
				case 56:
					if (this.ᜊ >= this.\u171B)
					{
						num2 = 47;
						continue;
					}
					num2 = 61;
					continue;
				case 57:
					if (!this.ᜑ())
					{
						num2 = 7;
						continue;
					}
					goto IL_091B;
				case 58:
					if (this.ᜊ + this.ᜋ > this.\u171B)
					{
						num2 = 22;
						continue;
					}
					goto IL_01F5;
				case 59:
					return false;
				case 60:
				{
					JPEG_MARKER jpeg_MARKER;
					switch (jpeg_MARKER)
					{
					case JPEG_MARKER.SOI:
						goto IL_091B;
					case JPEG_MARKER.EOI:
					case JPEG_MARKER.DNL:
					case JPEG_MARKER.DHP:
					case JPEG_MARKER.EXP:
					case JPEG_MARKER.JPG0:
					case (JPEG_MARKER)241:
					case (JPEG_MARKER)242:
					case (JPEG_MARKER)243:
					case (JPEG_MARKER)244:
					case (JPEG_MARKER)245:
					case (JPEG_MARKER)246:
					case (JPEG_MARKER)247:
					case (JPEG_MARKER)248:
					case (JPEG_MARKER)249:
					case (JPEG_MARKER)250:
					case (JPEG_MARKER)251:
					case (JPEG_MARKER)252:
					case JPEG_MARKER.JPG13:
						goto IL_0254;
					case JPEG_MARKER.SOS:
						num2 = 64;
						continue;
					case JPEG_MARKER.DQT:
						num2 = 10;
						continue;
					case JPEG_MARKER.DRI:
						num2 = 57;
						continue;
					case JPEG_MARKER.APP0:
					case JPEG_MARKER.APP1:
					case JPEG_MARKER.APP2:
					case JPEG_MARKER.APP3:
					case JPEG_MARKER.APP4:
					case JPEG_MARKER.APP5:
					case JPEG_MARKER.APP6:
					case JPEG_MARKER.APP7:
					case JPEG_MARKER.APP8:
					case JPEG_MARKER.APP9:
					case JPEG_MARKER.APP10:
					case JPEG_MARKER.APP11:
					case JPEG_MARKER.APP12:
					case JPEG_MARKER.APP13:
					case JPEG_MARKER.APP14:
					case JPEG_MARKER.APP15:
					case JPEG_MARKER.COM:
						num2 = 67;
						continue;
					default:
						num2 = 74;
						continue;
					}
					break;
				}
				case 61:
					if (this.ᜋ != 0U)
					{
						num2 = 54;
						continue;
					}
					goto IL_06A5;
				case 62:
					if (!this.ᜀ(out b2))
					{
						num2 = 2;
						continue;
					}
					num2 = 17;
					continue;
				case 63:
					goto IL_091B;
				case 64:
					if (this.ᜤ)
					{
						num2 = 73;
						continue;
					}
					num2 = 24;
					continue;
				case 65:
					goto IL_062B;
				case 66:
					goto IL_01A2;
				case 67:
				{
					ushort num3;
					if (!this.ᜀ(out num3))
					{
						num2 = 59;
						continue;
					}
					num2 = 0;
					continue;
				}
				case 68:
					this.ᜬ = this.\u171E;
					this.ᜭ = this.ᜠ;
					this.ᜪ = true;
					num2 = 16;
					continue;
				case 69:
					if (b2 == 218)
					{
						num2 = 52;
						continue;
					}
					goto IL_0724;
				case 70:
					goto IL_01F5;
				case 71:
					if (!this.ᜏ())
					{
						num2 = 20;
						continue;
					}
					goto IL_091B;
				case 72:
					goto IL_01CC;
				case 73:
					return true;
				case 74:
					num2 = 5;
					continue;
				case 75:
					return true;
				}
				if (this.\u171B == 0U)
				{
					num2 = 11;
					continue;
				}
				goto IL_059A;
				IL_0178:
				num2 = 40;
				continue;
				IL_01A2:
				num2 = 62;
				continue;
				IL_01CC:
				num2 = 18;
				continue;
				IL_01F5:
				this.ᝉ = spr\u22B6.OJPEGStateInBufferSource.osibsNotSetYet;
				this.ᝊ = 0U;
				this.ᝋ = (uint)this.ᜀ.ᜣ.ᜡ;
				this.ᝎ = 0U;
				this.ᝏ = 0;
				num2 = 37;
				continue;
				IL_02EE:
				num2 = 44;
				continue;
				IL_059A:
				num2 = 33;
				continue;
				IL_06A5:
				this.ᜋ = this.\u171B - this.ᜊ;
				num2 = 1;
				continue;
				IL_0724:
				num2 = 27;
				continue;
				IL_0794:
				num2 = 48;
				continue;
				IL_091B:
				num2 = 69;
				continue;
				IL_0943:
				num2 = 21;
			}
			return true;
			IL_0254:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("속\uda8f슑톓톕쪗ﾙﶛ瞧\ue89f잡얣슥춧\ud8a9\ue5ab삭횯\uddb1\ue7b3펵\udbb7", num), PdfNamedAction.b("\udb8dﺏ撚望秊\uef97\uf499벛\uf39d솟킡쾣쎥\udaa7誩\ud8ab\ud7ad삯ힱ钳춵袷잹鲻ힽ꺿\ue2c1軃雅跇跉\ueccb\uaacd뇏ꛑ뗓", num), new object[] { b2 });
			return false;
			IL_0593:
			goto IL_0254;
			IL_062B:
			return false;
			IL_0749:
			if (true)
			{
			}
			return false;
		}
		}
	}

	// Token: 0x060047EA RID: 18410 RVA: 0x003969CC File Offset: 0x003959CC
	private bool ᜑ()
	{
		int num = 14;
		int num2 = 0;
		ushort num3;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (true)
				{
				}
				if (!this.ᜀ(out num3))
				{
					num2 = 4;
					continue;
				}
				goto IL_00E9;
			case 2:
				goto IL_005F;
			case 3:
				goto IL_00E7;
			case 4:
				return false;
			case 5:
				if (num3 != 4)
				{
					num2 = 3;
					continue;
				}
				num2 = 1;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return false;
			default:
				if (false)
				{
				}
				if (!this.ᜀ(out num3))
				{
					num2 = 2;
				}
				else
				{
					num2 = 5;
				}
				break;
			}
		}
		IL_005F:
		return false;
		IL_00E7:
		sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("쎋쒍삏힑펓쒕ﶗﮙ\uf89b횝얟쎡삣쎥\udaa7\ue3a9슫좭\udfaf\ue1b1톳햵\uebb7캹캻\udbbdꆿ꿁胃듅ꇇ", num), PdfNamedAction.b("쾋\ue18d\ue28f\ue091\ue193\ue695\uec97몙\ud89b첝\ue99f芡즣장\udaa7솩즫\udcad邯\udbb1\udab3隵\uf2b7\ueab9僚尿\ue0bfꛁꗃ닅꧇", num), new object[0]);
		return false;
		IL_00E9:
		this.\u1717 = num3;
		return true;
	}

	// Token: 0x060047EB RID: 18411 RVA: 0x00396ACC File Offset: 0x00395ACC
	private bool ᜐ()
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 9;
			for (;;)
			{
				ushort num3;
				switch (num2)
				{
				case 0:
				{
					byte b;
					if (3 < b)
					{
						num2 = 5;
						continue;
					}
					if (true)
					{
					}
					byte[] array;
					this.ᜦ[(int)b] = array;
					num3 -= 65;
					num2 = 10;
					continue;
				}
				case 1:
					this.ᜀ(num3 - 2);
					num2 = 11;
					continue;
				case 2:
					goto IL_01DE;
				case 3:
				{
					byte[] array;
					if (!this.ᜀ(65, array, 4))
					{
						num2 = 16;
						continue;
					}
					byte b = array[4] & 15;
					num2 = 0;
					continue;
				}
				case 4:
				{
					if (num3 < 65)
					{
						num2 = 13;
						continue;
					}
					uint num4 = 69U;
					byte[] array = new byte[num4];
					array[0] = byte.MaxValue;
					array[1] = 219;
					array[2] = 0;
					array[3] = 67;
					num2 = 3;
					continue;
				}
				case 5:
					goto IL_0148;
				case 6:
					if (this.ᜤ)
					{
						num2 = 1;
						continue;
					}
					num3 -= 2;
					num2 = 8;
					continue;
				case 7:
					IL_016C:
					num2 = 15;
					continue;
				case 8:
					goto IL_00DD;
				case 10:
					if (num3 <= 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_00DD;
				case 11:
					goto IL_01F9;
				case 12:
					goto IL_028A;
				case 13:
					goto IL_00FA;
				case 14:
					return false;
				case 15:
					if (!this.ᜤ)
					{
						num2 = 18;
						continue;
					}
					goto IL_028A;
				case 16:
					return false;
				case 17:
					if (num3 <= 2)
					{
						num2 = 7;
						continue;
					}
					num2 = 6;
					continue;
				case 18:
					sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("즅슇\uda89즋즍슏\uf791\uf593\uf295킗ﾙﶛ瞧얟킡\ueda3좥캧얩ﾫ쮭펯\ue1b1삳쒵\uddb7\udbb9톻諾놿뛁", num), PdfNamedAction.b("얅\ue787\uf889ﺋﮍ\ue08f\ue691뒓튕즗캙벛\uf39d솟킡쾣쎥\udaa7誩얫삭邯\uf8b1\ue4b3\uf3b5ﾷ骹\ud8bb\udfbd뒿ꏁ", num), new object[0]);
					num2 = 12;
					continue;
				}
				if (!this.ᜀ(out num3))
				{
					num2 = 14;
					continue;
				}
				num2 = 17;
				continue;
				IL_00DD:
				num2 = 4;
				continue;
				IL_028A:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_016C;
				default:
					goto IL_02A0;
				}
			}
			return false;
			IL_00FA:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("즅슇\uda89즋즍슏\uf791\uf593\uf295킗ﾙﶛ瞧얟킡\ueda3좥캧얩ﾫ쮭펯\ue1b1삳쒵\uddb7\udbb9톻諾놿뛁", num), PdfNamedAction.b("얅\ue787\uf889ﺋﮍ\ue08f\ue691뒓튕즗캙벛\uf39d솟킡쾣쎥\udaa7誩얫삭邯\uf8b1\ue4b3\uf3b5ﾷ骹\ud8bb\udfbd뒿ꏁ", num), new object[0]);
			return false;
			IL_0148:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("즅슇\uda89즋즍슏\uf791\uf593\uf295킗ﾙﶛ瞧얟킡\ueda3좥캧얩ﾫ쮭펯\ue1b1삳쒵\uddb7\udbb9톻諾놿뛁", num), PdfNamedAction.b("얅\ue787\uf889ﺋﮍ\ue08f\ue691뒓튕즗캙벛\uf39d솟킡쾣쎥\udaa7誩얫삭邯\uf8b1\ue4b3\uf3b5ﾷ骹\ud8bb\udfbd뒿ꏁ", num), new object[0]);
			return false;
			IL_01DE:
			IL_01F9:
			return true;
			IL_02A0:
			if (false)
			{
			}
			return false;
		}
		}
	}

	// Token: 0x060047EC RID: 18412 RVA: 0x00396DC0 File Offset: 0x00395DC0
	private bool ᜏ()
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 14;
			for (;;)
			{
				ushort num3;
				switch (num2)
				{
				case 0:
					goto IL_0381;
				case 1:
					goto IL_017A;
				case 2:
					return false;
				case 3:
					num2 = 6;
					continue;
				case 4:
				{
					byte[] array;
					if (!this.ᜀ(num3 - 2, array, 4))
					{
						num2 = 19;
						continue;
					}
					byte b = array[4];
					if (true)
					{
					}
					num2 = 9;
					continue;
				}
				case 5:
					this.ᜀ(num3 - 2);
					num2 = 16;
					continue;
				case 6:
				{
					byte b;
					if (3 < b)
					{
						num2 = 0;
						continue;
					}
					byte[] array;
					this.ᜧ[(int)b] = array;
					num2 = 11;
					continue;
				}
				case 7:
					if (!this.ᜤ)
					{
						num2 = 21;
						continue;
					}
					return false;
				case 8:
					goto IL_0246;
				case 9:
				{
					byte b;
					if ((b & 240) == 0)
					{
						num2 = 3;
						continue;
					}
					num2 = 18;
					continue;
				}
				case 10:
				{
					byte b;
					if (3 < b)
					{
						num2 = 13;
						continue;
					}
					byte[] array;
					this.ᜨ[(int)b] = array;
					num2 = 8;
					continue;
				}
				case 11:
					goto IL_00B1;
				case 12:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_017A;
					default:
					{
						if (false)
						{
						}
						if (this.ᜤ)
						{
							num2 = 5;
							continue;
						}
						uint num4 = (uint)(2 + num3);
						byte[] array = new byte[num4];
						array[0] = byte.MaxValue;
						array[1] = 196;
						array[2] = (byte)(num3 >> 8);
						array[3] = (byte)(num3 & 255);
						num2 = 4;
						continue;
					}
					}
					break;
				case 13:
					goto IL_0159;
				case 15:
					if (num3 <= 2)
					{
						num2 = 1;
						continue;
					}
					num2 = 12;
					continue;
				case 16:
					goto IL_026B;
				case 17:
					goto IL_012F;
				case 18:
				{
					byte b;
					if ((b & 240) != 16)
					{
						num2 = 20;
						continue;
					}
					b &= 15;
					num2 = 10;
					continue;
				}
				case 19:
					return false;
				case 20:
					goto IL_035D;
				case 21:
					sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("쮃첅\ud887쾉쮋\udc8d\uf58f\uf391\uf093\ude95ﶗﮙ\uf89bﮝ튟\ueba1쪣삥잧囹즫춭\ue3af욱욳펵\ud9b7ힹ\uf8bb횽뒿", num), PdfNamedAction.b("잃\ue985慎\uf889曆ﺍ\ue48f늑킓\ude95첗몙\uf19bﾝ튟즡솣풥袧쎩슫躭絛\ue2b1\uf1b3\uf1b5颷\udeb9\uddbb쪽ꆿ", num), new object[0]);
					num2 = 17;
					continue;
				}
				if (!this.ᜀ(out num3))
				{
					num2 = 2;
					continue;
				}
				num2 = 15;
				continue;
				IL_017A:
				num2 = 7;
			}
			return false;
			IL_00B1:
			return true;
			IL_012F:
			return false;
			IL_0159:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("쮃첅\ud887쾉쮋\udc8d\uf58f\uf391\uf093\ude95ﶗﮙ\uf89bﮝ튟\ueba1쪣삥잧囹즫춭\ue3af욱욳펵\ud9b7ힹ\uf8bb횽뒿", num), PdfNamedAction.b("잃\ue985慎\uf889曆ﺍ\ue48f늑킓\ude95첗몙\uf19bﾝ튟즡솣풥袧쎩슫躭絛\ue2b1\uf1b3\uf1b5颷\udeb9\uddbb쪽ꆿ", num), new object[0]);
			return false;
			IL_0246:
			IL_026B:
			return true;
			IL_035D:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("쮃첅\ud887쾉쮋\udc8d\uf58f\uf391\uf093\ude95ﶗﮙ\uf89bﮝ튟\ueba1쪣삥잧囹즫춭\ue3af욱욳펵\ud9b7ힹ\uf8bb횽뒿", num), PdfNamedAction.b("잃\ue985慎\uf889曆ﺍ\ue48f늑킓\ude95첗몙\uf19bﾝ튟즡솣풥袧쎩슫躭絛\ue2b1\uf1b3\uf1b5颷\udeb9\uddbb쪽ꆿ", num), new object[0]);
			return false;
			IL_0381:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("쮃첅\ud887쾉쮋\udc8d\uf58f\uf391\uf093\ude95ﶗﮙ\uf89bﮝ튟\ueba1쪣삥잧囹즫춭\ue3af욱욳펵\ud9b7ힹ\uf8bb횽뒿", num), PdfNamedAction.b("잃\ue985慎\uf889曆ﺍ\ue48f늑킓\ude95첗몙\uf19bﾝ튟즡솣풥袧쎩슫躭絛\ue2b1\uf1b3\uf1b5颷\udeb9\uddbb쪽ꆿ", num), new object[0]);
			return false;
		}
		}
	}

	// Token: 0x060047ED RID: 18413 RVA: 0x00397154 File Offset: 0x00396154
	private new bool ᜀ(byte A_0)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 45;
			for (;;)
			{
				ushort num3;
				ushort num4;
				ushort num5;
				ushort num6;
				switch (num2)
				{
				case 0:
				{
					if (this.ᜤ)
					{
						num2 = 11;
						continue;
					}
					byte b;
					this.ᜯ[(int)num3] = b;
					num2 = 57;
					continue;
				}
				case 1:
					if ((uint)num4 < this.\u171E)
					{
						num2 = 77;
						continue;
					}
					goto IL_09D8;
				case 2:
					num2 = 47;
					continue;
				case 3:
					num2 = 6;
					continue;
				case 4:
					goto IL_0A11;
				case 5:
					goto IL_080C;
				case 6:
					if (!this.ᜤ)
					{
						num2 = 87;
						continue;
					}
					return false;
				case 7:
					goto IL_07B0;
				case 8:
					if (!this.ᜤ)
					{
						num2 = 78;
						continue;
					}
					goto IL_0B41;
				case 9:
					goto IL_0A3B;
				case 10:
					if (this.\u1755)
					{
						num2 = 18;
						continue;
					}
					goto IL_043D;
				case 11:
					num2 = 15;
					continue;
				case 12:
				{
					byte b;
					if (b != 8)
					{
						num2 = 2;
						continue;
					}
					num2 = 30;
					continue;
				}
				case 13:
				{
					byte b;
					this.ᜏ = (byte)(b >> 4);
					this.ᜐ = b & 15;
					num2 = 93;
					continue;
				}
				case 14:
					num2 = 83;
					continue;
				case 15:
					if (num3 == 0)
					{
						num2 = 13;
						continue;
					}
					num2 = 43;
					continue;
				case 16:
				{
					byte b;
					if (!this.ᜀ(out b))
					{
						num2 = 53;
						continue;
					}
					num2 = 63;
					continue;
				}
				case 17:
					goto IL_0A3B;
				case 18:
					goto IL_0467;
				case 19:
					return false;
				case 20:
					if (!this.ᜤ)
					{
						num2 = 22;
						continue;
					}
					goto IL_0520;
				case 21:
				{
					byte b;
					if (!this.ᜀ(out b))
					{
						num2 = 62;
						continue;
					}
					num2 = 12;
					continue;
				}
				case 22:
					num2 = 88;
					continue;
				case 23:
					goto IL_09B1;
				case 24:
				{
					byte b;
					if (!this.ᜀ(out b))
					{
						num2 = 28;
						continue;
					}
					num2 = 54;
					continue;
				}
				case 25:
					num2 = 41;
					continue;
				case 26:
					goto IL_0410;
				case 27:
					if (this.ᜏ == 4)
					{
						num2 = 60;
						continue;
					}
					goto IL_0467;
				case 28:
					return false;
				case 29:
					goto IL_05CB;
				case 30:
					if (this.ᜤ)
					{
						num2 = 92;
						continue;
					}
					num2 = 72;
					continue;
				case 31:
				{
					byte b;
					if (b != 17)
					{
						num2 = 81;
						continue;
					}
					goto IL_043D;
				}
				case 32:
					if (this.ᜐ != 1)
					{
						num2 = 98;
						continue;
					}
					goto IL_0BBD;
				case 33:
					return false;
				case 34:
					if (this.ᜐ == 4)
					{
						num2 = 75;
						continue;
					}
					goto IL_0467;
				case 35:
					goto IL_0BE5;
				case 36:
					if ((uint)num4 < this.\u171C)
					{
						num2 = 70;
						continue;
					}
					goto IL_09D8;
				case 37:
					if (num5 < 11)
					{
						num2 = 44;
						continue;
					}
					num5 -= 8;
					num2 = 80;
					continue;
				case 38:
					this.ᜪ = true;
					num2 = 56;
					continue;
				case 39:
					num2 = 27;
					continue;
				case 40:
					this.ᜥ = true;
					num2 = 48;
					continue;
				case 41:
				{
					byte b;
					if ((int)b != (((int)this.ᜏ << 4) | (int)this.ᜐ))
					{
						num2 = 5;
						continue;
					}
					goto IL_043D;
				}
				case 42:
					return false;
				case 43:
				{
					byte b;
					if (b != 17)
					{
						num2 = 40;
						continue;
					}
					goto IL_043D;
				}
				case 44:
					num2 = 82;
					continue;
				case 46:
					if (this.ᜐ != 2)
					{
						num2 = 68;
						continue;
					}
					goto IL_0BBD;
				case 47:
					if (!this.ᜤ)
					{
						num2 = 55;
						continue;
					}
					return false;
				case 48:
					goto IL_043D;
				case 49:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0292;
					default:
						goto IL_04C6;
					}
					break;
				case 50:
					goto IL_01D3;
				case 51:
					num2 = 65;
					continue;
				case 52:
					sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("쮃첅\ud887쾉쮋\udc8d\uf58f\uf391\uf093\ude95ﶗﮙ\uf89bﮝ튟\ueba1쪣삥잧囹즫춭\ue3af욱욳펵\ud9b7ힹ\uefbb톽ꚿ", num), PdfNamedAction.b("잃\ue985慎\uf889曆ﺍ\ue48f늑잓\ud995\ude97몙\uf19bﾝ튟즡솣풥袧쎩슫躭絛\ue2b1\uf1b3\uf1b5颷\udeb9\uddbb쪽ꆿ", num), new object[0]);
					num2 = 66;
					continue;
				case 53:
					return false;
				case 54:
				{
					byte b;
					if ((ushort)b != num6)
					{
						num2 = 3;
						continue;
					}
					num3 = 0;
					num2 = 9;
					continue;
				}
				case 55:
					sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("쮃첅\ud887쾉쮋\udc8d\uf58f\uf391\uf093\ude95ﶗﮙ\uf89bﮝ튟\ueba1쪣삥잧囹즫춭\ue3af욱욳펵\ud9b7ힹ\uefbb톽ꚿ", num), PdfNamedAction.b("캃횅춇춉겋\ued8dﾏﾑ\ue493\ue495ﶗ\ue999\uef9bﮝ쒟芡삣장\udca7쮩貫잭\udeaf횱\uddb3햵\ud9b7캹\ud9bb춽\ue0bf럁\uaac3ꏅ냇뫉꧋귍\ua4cf럑냓\uf6d5뛗꿙뇛볝藟郡쓣觥軧쫩軫蟭蓯臱퓳蛵鷷裹\udcfb跽懿漁球樅洇", num), new object[0]);
					num2 = 29;
					continue;
				case 56:
					return true;
				case 57:
					if (!this.ᜥ)
					{
						num2 = 84;
						continue;
					}
					goto IL_043D;
				case 58:
					if (num3 == 0)
					{
						num2 = 25;
						continue;
					}
					num2 = 31;
					continue;
				case 59:
					if (!this.ᜤ)
					{
						num2 = 38;
						continue;
					}
					return true;
				case 60:
					goto IL_0963;
				case 61:
					return false;
				case 62:
					return false;
				case 63:
					if (!this.ᜤ)
					{
						num2 = 96;
						continue;
					}
					goto IL_0BE5;
				case 64:
					if ((uint)num4 < this.\u171D)
					{
						num2 = 14;
						continue;
					}
					goto IL_047F;
				case 65:
					if (this.ᜏ != 2)
					{
						num2 = 39;
						continue;
					}
					goto IL_0963;
				case 66:
					goto IL_095E;
				case 67:
					if (!this.ᜤ)
					{
						num2 = 73;
						continue;
					}
					goto IL_0A11;
				case 68:
					num2 = 34;
					continue;
				case 69:
					if (!this.ᜤ)
					{
						num2 = 85;
						continue;
					}
					return false;
				case 70:
					num2 = 1;
					continue;
				case 71:
					goto IL_09B1;
				case 72:
					if (!this.ᜀ(out num4))
					{
						num2 = 42;
						continue;
					}
					num2 = 64;
					continue;
				case 73:
				{
					byte b;
					this.ᜮ[(int)num3] = b;
					num2 = 4;
					continue;
				}
				case 74:
					if (!this.ᜀ(out num5))
					{
						num2 = 61;
						continue;
					}
					num2 = 37;
					continue;
				case 75:
					goto IL_0BBD;
				case 76:
				{
					byte b;
					if (!this.ᜀ(out b))
					{
						num2 = 19;
						continue;
					}
					num2 = 67;
					continue;
				}
				case 77:
					goto IL_0ACA;
				case 78:
					this.ᜫ = A_0;
					num2 = 99;
					continue;
				case 79:
				{
					byte b;
					if (!this.ᜀ(out b))
					{
						num2 = 89;
						continue;
					}
					num2 = 0;
					continue;
				}
				case 80:
					goto IL_0292;
				case 81:
					goto IL_030F;
				case 82:
					if (!this.ᜤ)
					{
						num2 = 52;
						continue;
					}
					return false;
				case 83:
					if ((uint)num4 < this.ᜠ)
					{
						num2 = 49;
						continue;
					}
					goto IL_047F;
				case 84:
					num2 = 58;
					continue;
				case 85:
					sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("쮃첅\ud887쾉쮋\udc8d\uf58f\uf391\uf093\ude95ﶗﮙ\uf89bﮝ튟\ueba1쪣삥잧囹즫춭\ue3af욱욳펵\ud9b7ힹ\uefbb톽ꚿ", num), PdfNamedAction.b("잃\ue985慎\uf889曆ﺍ\ue48f늑잓\ud995\ude97몙\uf19bﾝ튟즡솣풥袧쎩슫躭絛\ue2b1\uf1b3\uf1b5颷\udeb9\uddbb쪽ꆿ", num), new object[0]);
					num2 = 26;
					continue;
				case 86:
					num2 = 59;
					continue;
				case 87:
					sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("쮃첅\ud887쾉쮋\udc8d\uf58f\uf391\uf093\ude95ﶗﮙ\uf89bﮝ튟\ueba1쪣삥잧囹즫춭\ue3af욱욳펵\ud9b7ힹ\uefbb톽ꚿ", num), PdfNamedAction.b("잃\ue985慎\uf889曆ﺍ\ue48f늑잓\ud995\ude97몙\uf19bﾝ튟즡솣풥袧쎩슫躭絛\ue2b1\uf1b3\uf1b5颷\udeb9\uddbb쪽ꆿ", num), new object[0]);
					num2 = 90;
					continue;
				case 88:
					if (num6 != (ushort)this.ᜡ)
					{
						num2 = 7;
						continue;
					}
					goto IL_0520;
				case 89:
					return false;
				case 90:
					goto IL_0AA4;
				case 91:
					num2 = 69;
					continue;
				case 92:
					this.ᜀ(4);
					num2 = 71;
					continue;
				case 93:
					if (this.ᜏ != 1)
					{
						num2 = 51;
						continue;
					}
					goto IL_0963;
				case 94:
					if (!this.ᜀ(out num4))
					{
						num2 = 33;
						continue;
					}
					num2 = 36;
					continue;
				case 95:
					if (num3 >= num6)
					{
						num2 = 86;
						continue;
					}
					num2 = 76;
					continue;
				case 96:
				{
					byte b;
					this.ᜰ[(int)num3] = b;
					if (true)
					{
					}
					num2 = 35;
					continue;
				}
				case 97:
					goto IL_043D;
				case 98:
					num2 = 46;
					continue;
				case 99:
					goto IL_0B41;
				}
				if (this.ᜪ)
				{
					num2 = 50;
					continue;
				}
				num2 = 8;
				continue;
				IL_0292:
				if (num5 % 3 != 0)
				{
					num2 = 91;
					continue;
				}
				num6 = num5 / 3;
				num2 = 20;
				continue;
				IL_043D:
				num2 = 16;
				continue;
				IL_0467:
				this.ᜥ = true;
				num2 = 97;
				continue;
				IL_047F:
				this.ᜭ = (uint)num4;
				num2 = 94;
				continue;
				IL_0520:
				num2 = 21;
				continue;
				IL_0963:
				num2 = 32;
				continue;
				IL_09B1:
				num2 = 24;
				continue;
				IL_09D8:
				this.ᜬ = (uint)num4;
				num2 = 23;
				continue;
				IL_0A11:
				num2 = 79;
				continue;
				IL_0A3B:
				num2 = 95;
				continue;
				IL_0B41:
				num2 = 74;
				continue;
				IL_0BBD:
				num2 = 10;
				continue;
				IL_0BE5:
				num3 += 1;
				num2 = 17;
			}
			IL_01D3:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("쮃첅\ud887쾉쮋\udc8d\uf58f\uf391\uf093\ude95ﶗﮙ\uf89bﮝ튟\ueba1쪣삥잧囹즫춭\ue3af욱욳펵\ud9b7ힹ\uefbb톽ꚿ", num), PdfNamedAction.b("잃\ue985慎\uf889曆ﺍ\ue48f늑\ude93욕\udd97\udd99벛瞧솟횡얣", num), new object[0]);
			return false;
			IL_030F:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("쮃첅\ud887쾉쮋\udc8d\uf58f\uf391\uf093\ude95ﶗﮙ\uf89bﮝ튟\ueba1쪣삥잧囹즫춭\ue3af욱욳펵\ud9b7ힹ\uefbb톽ꚿ", num), PdfNamedAction.b("캃횅춇춉겋\ued8dﾏﾑ\ue493\ue495ﶗ\ue999\uef9bﮝ쒟芡삣장\udca7쮩貫잭\udeaf횱\uddb3햵\ud9b7캹\ud9bb춽\ue0bf럁\uaac3ꏅ냇뫉꧋귍\ua4cf럑냓\uf6d5ꯗ꿙뻛귝臟迡铣諥臧蓩诫컭蛯鏱飳菵鷷觹", num), new object[0]);
			return false;
			IL_0410:
			return false;
			IL_04C6:
			if (false)
			{
			}
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("쮃첅\ud887쾉쮋\udc8d\uf58f\uf391\uf093\ude95ﶗﮙ\uf89bﮝ튟\ueba1쪣삥잧囹즫춭\ue3af욱욳펵\ud9b7ힹ\uefbb톽ꚿ", num), PdfNamedAction.b("캃횅춇춉겋\ued8dﾏﾑ\ue493\ue495ﶗ\ue999\uef9bﮝ쒟芡삣장\udca7쮩貫잭\udeaf횱\uddb3햵\ud9b7캹\ud9bb춽\ue0bf럁\uaac3ꏅ냇뫉꧋귍\ua4cf럑냓\uf6d5냗뿙뗛망裟雡", num), new object[0]);
			return false;
			IL_05CB:
			return false;
			IL_07B0:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("쮃첅\ud887쾉쮋\udc8d\uf58f\uf391\uf093\ude95ﶗﮙ\uf89bﮝ튟\ueba1쪣삥잧囹즫춭\ue3af욱욳펵\ud9b7ힹ\uefbb톽ꚿ", num), PdfNamedAction.b("캃횅춇춉겋\ued8dﾏﾑ\ue493\ue495ﶗ\ue999\uef9bﮝ쒟芡삣장\udca7쮩貫잭\udeaf횱\uddb3햵\ud9b7캹\ud9bb춽\ue0bf럁\uaac3ꏅ냇뫉꧋귍\ua4cf럑냓\uf6d5뛗꿙뇛볝藟郡쓣觥軧쫩鿫迭鷯英飳鏵请", num), new object[0]);
			return false;
			IL_080C:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("쮃첅\ud887쾉쮋\udc8d\uf58f\uf391\uf093\ude95ﶗﮙ\uf89bﮝ튟\ueba1쪣삥잧囹즫춭\ue3af욱욳펵\ud9b7ힹ\uefbb톽ꚿ", num), PdfNamedAction.b("캃횅춇춉겋\ued8dﾏﾑ\ue493\ue495ﶗ\ue999\uef9bﮝ쒟芡삣장\udca7쮩貫잭\udeaf횱\uddb3햵\ud9b7캹\ud9bb춽\ue0bf럁\uaac3ꏅ냇뫉꧋귍\ua4cf럑냓\uf6d5ꯗ꿙뻛귝臟迡铣諥臧蓩诫컭蛯鏱飳菵鷷觹", num), new object[0]);
			return false;
			IL_095E:
			return false;
			IL_0AA4:
			return false;
			IL_0ACA:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("쮃첅\ud887쾉쮋\udc8d\uf58f\uf391\uf093\ude95ﶗﮙ\uf89bﮝ튟\ueba1쪣삥잧囹즫춭\ue3af욱욳펵\ud9b7ힹ\uefbb톽ꚿ", num), PdfNamedAction.b("캃횅춇춉겋\ued8dﾏﾑ\ue493\ue495ﶗ\ue999\uef9bﮝ쒟芡삣장\udca7쮩貫잭\udeaf횱\uddb3햵\ud9b7캹\ud9bb춽\ue0bf럁\uaac3ꏅ냇뫉꧋귍\ua4cf럑냓\uf6d5꿗동룛ꫝ裟", num), new object[0]);
			return false;
		}
		}
	}

	// Token: 0x060047EE RID: 18414 RVA: 0x00397DA0 File Offset: 0x00396DA0
	private bool ᜎ()
	{
		int num = 5;
		if (true)
		{
		}
		int num2 = 1;
		for (;;)
		{
			byte b;
			switch (num2)
			{
			case 0:
				goto IL_016F;
			case 2:
				return false;
			case 3:
			{
				ushort num3;
				if (!this.ᜀ(out num3))
				{
					num2 = 8;
					continue;
				}
				num2 = 16;
				continue;
			}
			case 4:
			{
				if (!this.ᜀ(out b))
				{
					num2 = 10;
					continue;
				}
				byte b2;
				this.ᜱ[(int)(this.ᜢ + b2)] = b;
				num2 = 15;
				continue;
			}
			case 5:
				goto IL_00FF;
			case 6:
				goto IL_0196;
			case 7:
				goto IL_0150;
			case 8:
				return false;
			case 9:
				return false;
			case 10:
				return false;
			case 11:
			{
				byte b2;
				if (b2 >= this.ᜣ)
				{
					num2 = 0;
					continue;
				}
				num2 = 4;
				continue;
			}
			case 12:
				goto IL_007C;
			case 13:
				if (!this.ᜀ(out b))
				{
					num2 = 2;
					continue;
				}
				num2 = 14;
				continue;
			case 14:
			{
				if (b != this.ᜣ)
				{
					num2 = 6;
					continue;
				}
				byte b2 = 0;
				num2 = 17;
				continue;
			}
			case 15:
				goto IL_01E4;
			case 16:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01E4;
				default:
				{
					if (false)
					{
					}
					ushort num3;
					if (num3 != (ushort)(6 + this.ᜣ * 2))
					{
						num2 = 5;
						continue;
					}
					num2 = 13;
					continue;
				}
				}
				break;
			case 17:
				goto IL_0150;
			}
			if (!this.ᜪ)
			{
				num2 = 12;
				continue;
			}
			num2 = 3;
			continue;
			IL_0150:
			num2 = 11;
			continue;
			IL_01E4:
			if (!this.ᜀ(out b))
			{
				num2 = 9;
			}
			else
			{
				byte b2;
				this.\u1732[(int)(this.ᜢ + b2)] = b;
				b2 += 1;
				num2 = 7;
			}
		}
		IL_007C:
		sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("첂쾄힆첈첊\udf8c\uea8e\uf090\uf792\udd94\uf296\uf898ﾚ\uf89c\ued9e\ue8a0춢쎤좦直캪캬ﲮ얰솲킴횶풸\ue8ba튼첾", num), PdfNamedAction.b("삂\uea84\uf586ﮈﺊﶌﮎ놐삒\uda94쒖릘\uf69aﲜ\ued9e쪠욢\ud7a4螦삨얪趬\ue5ae\ue1b0\uf6b2\uf2b4鞶\uddb8\udaba즼\udebe", num), new object[0]);
		return false;
		IL_00FF:
		sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("첂쾄힆첈첊\udf8c\uea8e\uf090\uf792\udd94\uf296\uf898ﾚ\uf89c\ued9e\ue8a0춢쎤좦直캪캬ﲮ얰솲킴횶풸\ue8ba튼첾", num), PdfNamedAction.b("삂\uea84\uf586ﮈﺊﶌﮎ놐삒\uda94쒖릘\uf69aﲜ\ued9e쪠욢\ud7a4螦삨얪趬\ue5ae\ue1b0\uf6b2\uf2b4鞶\uddb8\udaba즼\udebe", num), new object[0]);
		return false;
		IL_016F:
		this.ᜀ(3);
		return true;
		IL_0196:
		sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("첂쾄힆첈첊\udf8c\uea8e\uf090\uf792\udd94\uf296\uf898ﾚ\uf89c\ued9e\ue8a0춢쎤좦直캪캬ﲮ얰솲킴횶풸\ue8ba튼첾", num), PdfNamedAction.b("삂\uea84\uf586ﮈﺊﶌﮎ놐삒\uda94쒖릘\uf69aﲜ\ued9e쪠욢\ud7a4螦삨얪趬\ue5ae\ue1b0\uf6b2\uf2b4鞶\uddb8\udaba즼\udebe", num), new object[0]);
		return false;
	}

	// Token: 0x060047EF RID: 18415 RVA: 0x00398060 File Offset: 0x00397060
	private bool ᜍ()
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			for (;;)
			{
				byte b;
				byte b2;
				switch (num2)
				{
				case 0:
					goto IL_01D2;
				case 1:
					goto IL_0345;
				case 2:
					goto IL_01D2;
				case 3:
					num2 = 9;
					continue;
				case 5:
					if (this.\u1714[(int)b] == this.\u1714[(int)b2])
					{
						num2 = 7;
						continue;
					}
					b2 += 1;
					num2 = 1;
					continue;
				case 6:
					if (b2 >= b - 1)
					{
						num2 = 16;
						continue;
					}
					num2 = 5;
					continue;
				case 7:
					goto IL_0340;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0295;
					default:
						goto IL_00B2;
					}
					break;
				case 9:
					if (this.\u1714[(int)b] != this.\u1714[(int)(b - 1)])
					{
						num2 = 13;
						continue;
					}
					goto IL_00F3;
				case 10:
					if (this.\u1714[(int)b] != 0U)
					{
						num2 = 19;
						continue;
					}
					goto IL_00F3;
				case 11:
					if (true)
					{
					}
					goto IL_025F;
				case 12:
				{
					uint num3;
					if (num3 != 64U)
					{
						num2 = 8;
						continue;
					}
					byte[] array;
					this.ᜦ[(int)b] = array;
					this.ᜰ[(int)b] = b;
					num2 = 14;
					continue;
				}
				case 13:
					goto IL_0295;
				case 14:
					goto IL_025F;
				case 15:
					if (b != 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_0295;
				case 16:
				{
					uint num4 = 69U;
					byte[] array = new byte[num4];
					array[0] = byte.MaxValue;
					array[1] = 219;
					array[2] = 0;
					array[3] = 67;
					array[4] = b;
					sprᯍ sprᯍ = this.ᜀ.ᜣ();
					sprᯍ.ᜀ(this.ᜀ.ᜮ, (long)((ulong)this.\u1714[(int)b]), SeekOrigin.Begin);
					uint num3 = (uint)sprᯍ.ᜀ(this.ᜀ.ᜮ, array, 5, 64);
					num2 = 12;
					continue;
				}
				case 17:
					goto IL_0345;
				case 18:
					if (b >= this.ᜡ)
					{
						num2 = 20;
						continue;
					}
					num2 = 10;
					continue;
				case 19:
					num2 = 15;
					continue;
				case 20:
					return true;
				case 21:
					goto IL_0097;
				}
				if (this.\u1714[0] == 0U)
				{
					num2 = 21;
					continue;
				}
				this.ᝍ = false;
				b = 0;
				num2 = 0;
				continue;
				IL_00F3:
				this.ᜰ[(int)b] = this.ᜰ[(int)(b - 1)];
				num2 = 11;
				continue;
				IL_01D2:
				num2 = 18;
				continue;
				IL_025F:
				b += 1;
				num2 = 2;
				continue;
				IL_0295:
				b2 = 0;
				num2 = 17;
				continue;
				IL_0345:
				num2 = 6;
			}
			IL_0097:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("춁캃횅춇춉\ude8b\ueb8d\uf18f\uf691\udc93\uf395聯ﺙ鍊\uec9d\ue99f첡슣즥ﮧ쾩쾫節톯킱\ud8b3펵쮷\uebb9\ue8bb\udfbdꊿ껁ꇃ", num), PdfNamedAction.b("쾁\ued83\uf585ﮇ\ue389\ue28b\ue98d낏\ud891쒓펕\udf97몙\ue89bﾝ슟캡솣향", num), new object[0]);
			return false;
			IL_00B2:
			if (false)
			{
			}
			return false;
			IL_0340:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("춁캃횅춇춉\ude8b\ueb8d\uf18f\uf691\udc93\uf395聯ﺙ鍊\uec9d\ue99f첡슣즥ﮧ쾩쾫節톯킱\ud8b3펵쮷\uebb9\ue8bb\udfbdꊿ껁ꇃ", num), PdfNamedAction.b("솁\ueb83\uf485慎ﾉﲋ揄낏\ud891\ue493\uf395ﾗ쮙좛ﾝ슟캡솣향袧\udea9춫즭邯쒱햳\udab5춷\udfb9", num), new object[0]);
			return false;
		}
		}
	}

	// Token: 0x060047F0 RID: 18416 RVA: 0x003983D8 File Offset: 0x003973D8
	private bool ᜊ()
	{
		int num = 3;
		switch (0)
		{
		default:
			for (;;)
			{
				byte[] array = new byte[16];
				int num2 = 20;
				for (;;)
				{
					byte b;
					byte b2;
					switch (num2)
					{
					case 0:
						if (b >= b2 - 1)
						{
							num2 = 12;
							continue;
						}
						num2 = 23;
						continue;
					case 1:
						if (this.\u1715[(int)b2] != 0U)
						{
							num2 = 13;
							continue;
						}
						goto IL_01F5;
					case 2:
						return true;
					case 3:
						goto IL_0422;
					case 4:
					{
						uint num3;
						if (num3 != 16U)
						{
							num2 = 25;
							continue;
						}
						uint num4 = 0U;
						b = 0;
						num2 = 3;
						continue;
					}
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01F5;
						default:
							if (false)
							{
							}
							goto IL_01B9;
						}
						break;
					case 6:
						goto IL_01E2;
					case 7:
						num2 = 28;
						continue;
					case 8:
						goto IL_0194;
					case 9:
						goto IL_02E1;
					case 10:
						goto IL_0422;
					case 11:
						goto IL_023E;
					case 12:
					{
						sprᯍ sprᯍ = this.ᜀ.ᜣ();
						sprᯍ.ᜀ(this.ᜀ.ᜮ, (long)((ulong)this.\u1715[(int)b2]), SeekOrigin.Begin);
						uint num3 = (uint)sprᯍ.ᜀ(this.ᜀ.ᜮ, array, 0, 16);
						num2 = 4;
						continue;
					}
					case 13:
						num2 = 24;
						continue;
					case 14:
					{
						if (b >= 16)
						{
							num2 = 21;
							continue;
						}
						uint num4;
						num4 += (uint)array[(int)b];
						b += 1;
						num2 = 10;
						continue;
					}
					case 15:
						goto IL_03FC;
					case 16:
					{
						uint num3;
						uint num4;
						if (num3 != num4)
						{
							num2 = 30;
							continue;
						}
						byte[] array2;
						this.ᜧ[(int)b2] = array2;
						this.\u1732[(int)b2] = (byte)(b2 << 4);
						num2 = 18;
						continue;
					}
					case 17:
						goto IL_0194;
					case 18:
						goto IL_01B9;
					case 19:
						goto IL_023E;
					case 20:
						if (this.\u1715[0] == 0U)
						{
							num2 = 31;
							continue;
						}
						if (true)
						{
						}
						this.ᝍ = false;
						b2 = 0;
						num2 = 11;
						continue;
					case 21:
					{
						uint num4;
						uint num5 = 21U + num4;
						byte[] array2 = new byte[num5];
						array2[0] = byte.MaxValue;
						array2[1] = 196;
						array2[2] = (byte)(19U + num4 >> 8);
						array2[3] = (byte)((19U + num4) & 255U);
						array2[4] = b2;
						b = 0;
						num2 = 17;
						continue;
					}
					case 22:
					{
						uint num4;
						sprᯍ sprᯍ;
						byte[] array2;
						uint num3 = (uint)sprᯍ.ᜀ(this.ᜀ.ᜮ, array2, 21, (int)num4);
						num2 = 16;
						continue;
					}
					case 23:
						if (this.\u1715[(int)b2] == this.\u1715[(int)b])
						{
							num2 = 9;
							continue;
						}
						b += 1;
						num2 = 26;
						continue;
					case 24:
						if (b2 != 0)
						{
							num2 = 7;
							continue;
						}
						goto IL_01E2;
					case 25:
						return false;
					case 26:
						goto IL_03FC;
					case 27:
						if (b2 >= this.ᜡ)
						{
							num2 = 2;
							continue;
						}
						num2 = 1;
						continue;
					case 28:
						if (this.\u1715[(int)b2] != this.\u1715[(int)(b2 - 1)])
						{
							num2 = 6;
							continue;
						}
						goto IL_01F5;
					case 29:
					{
						if (b >= 16)
						{
							num2 = 22;
							continue;
						}
						byte[] array2;
						array2[(int)(5 + b)] = array[(int)b];
						b += 1;
						num2 = 8;
						continue;
					}
					case 30:
						return false;
					case 31:
						goto IL_00D0;
					}
					break;
					IL_0194:
					num2 = 29;
					continue;
					IL_01B9:
					b2 += 1;
					num2 = 19;
					continue;
					IL_01E2:
					b = 0;
					num2 = 15;
					continue;
					IL_01F5:
					this.\u1732[(int)b2] = this.\u1732[(int)(b2 - 1)];
					num2 = 5;
					continue;
					IL_023E:
					num2 = 27;
					continue;
					IL_03FC:
					num2 = 0;
					continue;
					IL_0422:
					num2 = 14;
				}
			}
			IL_00D0:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("캀즂햄슆캈\ud98a\ue88c\uee8e\uf590\udb92\uf094\uf696ﶘﺚ\uef9c횞쾠얢쪤\uf4a6첨좪怜캮펰\udfb2킴쒶ﶸ\ud8ba\ue9bc\udebeꏀ꿂ꃄ", num), PdfNamedAction.b("첀\uea82\uf684\uf486\ue088\ue58a\uea8c꾎\udb90쎒킔킖릘\uef9aﲜﶞ춠욢횤", num), new object[0]);
			return false;
			IL_02E1:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("캀즂햄슆캈\ud98a\ue88c\uee8e\uf590\udb92\uf094\uf696ﶘﺚ\uef9c횞쾠얢쪤\uf4a6첨좪怜캮펰\udfb2킴쒶ﶸ\ud8ba\ue9bc\udebeꏀ꿂ꃄ", num), PdfNamedAction.b("슀\uec82\uf784\uf586ﲈﮊ歷꾎\udb90\ue392\uf094\uf096\udd98\uf89a즜ﺞ쎠쾢삤풦覨\udfaa첬좮醰얲풴\udbb6첸\udeba", num), new object[0]);
			return false;
		}
	}

	// Token: 0x060047F1 RID: 18417 RVA: 0x00398890 File Offset: 0x00397890
	private bool ᜇ()
	{
		int num = 9;
		switch (0)
		{
		default:
			for (;;)
			{
				byte[] array = new byte[16];
				int num2 = 26;
				for (;;)
				{
					byte b;
					byte b2;
					switch (num2)
					{
					case 0:
					{
						uint num3;
						uint num4;
						if (num3 != num4)
						{
							num2 = 18;
							continue;
						}
						byte[] array2;
						this.ᜨ[(int)b] = array2;
						this.\u1732[(int)b] = this.\u1732[(int)b] | b;
						num2 = 16;
						continue;
					}
					case 1:
						goto IL_01F4;
					case 2:
						if (this.\u1716[(int)b] != this.\u1716[(int)(b - 1)])
						{
							num2 = 1;
							continue;
						}
						goto IL_0207;
					case 3:
						if (this.\u1716[(int)b] == this.\u1716[(int)b2])
						{
							num2 = 5;
							continue;
						}
						b2 += 1;
						num2 = 28;
						continue;
					case 4:
					{
						uint num3;
						if (num3 != 16U)
						{
							num2 = 29;
							continue;
						}
						uint num4 = 0U;
						b2 = 0;
						num2 = 22;
						continue;
					}
					case 5:
						goto IL_0300;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0207;
						default:
							if (false)
							{
							}
							goto IL_01C8;
						}
						break;
					case 7:
						num2 = 2;
						continue;
					case 8:
						goto IL_00D0;
					case 9:
					{
						uint num4;
						uint num5 = 21U + num4;
						byte[] array2 = new byte[num5];
						array2[0] = byte.MaxValue;
						array2[1] = 196;
						array2[2] = (byte)(19U + num4 >> 8);
						array2[3] = (byte)((19U + num4) & 255U);
						array2[4] = 16 | b;
						b2 = 0;
						num2 = 14;
						continue;
					}
					case 10:
						goto IL_025D;
					case 11:
					{
						if (b2 >= 16)
						{
							num2 = 21;
							continue;
						}
						byte[] array2;
						array2[(int)(5 + b2)] = array[(int)b2];
						b2 += 1;
						num2 = 17;
						continue;
					}
					case 12:
						num2 = 30;
						continue;
					case 13:
						goto IL_025D;
					case 14:
						goto IL_01A3;
					case 15:
						goto IL_0445;
					case 16:
						goto IL_01C8;
					case 17:
						goto IL_01A3;
					case 18:
						return false;
					case 19:
						if (b2 >= b - 1)
						{
							num2 = 23;
							continue;
						}
						num2 = 3;
						continue;
					case 20:
						return true;
					case 21:
					{
						uint num4;
						byte[] array2;
						sprᯍ sprᯍ;
						uint num3 = (uint)sprᯍ.ᜀ(this.ᜀ.ᜮ, array2, 21, (int)num4);
						num2 = 0;
						continue;
					}
					case 22:
						goto IL_0445;
					case 23:
					{
						sprᯍ sprᯍ = this.ᜀ.ᜣ();
						sprᯍ.ᜀ(this.ᜀ.ᜮ, (long)((ulong)this.\u1716[(int)b]), SeekOrigin.Begin);
						uint num3 = (uint)sprᯍ.ᜀ(this.ᜀ.ᜮ, array, 0, 16);
						num2 = 4;
						continue;
					}
					case 24:
						if (this.\u1716[(int)b] != 0U)
						{
							num2 = 12;
							continue;
						}
						goto IL_0207;
					case 25:
						if (b >= this.ᜡ)
						{
							num2 = 20;
							continue;
						}
						num2 = 24;
						continue;
					case 26:
						if (this.\u1716[0] == 0U)
						{
							num2 = 8;
							continue;
						}
						this.ᝍ = false;
						b = 0;
						num2 = 13;
						continue;
					case 27:
						goto IL_041F;
					case 28:
						goto IL_041F;
					case 29:
						return false;
					case 30:
						if (b != 0)
						{
							num2 = 7;
							continue;
						}
						goto IL_01F4;
					case 31:
					{
						if (b2 >= 16)
						{
							num2 = 9;
							continue;
						}
						uint num4;
						num4 += (uint)array[(int)b2];
						b2 += 1;
						if (true)
						{
						}
						num2 = 15;
						continue;
					}
					}
					break;
					IL_01A3:
					num2 = 11;
					continue;
					IL_01C8:
					b += 1;
					num2 = 10;
					continue;
					IL_01F4:
					b2 = 0;
					num2 = 27;
					continue;
					IL_0207:
					this.\u1732[(int)b] = this.\u1732[(int)b] | (this.\u1732[(int)(b - 1)] & 15);
					num2 = 6;
					continue;
					IL_025D:
					num2 = 25;
					continue;
					IL_041F:
					num2 = 19;
					continue;
					IL_0445:
					num2 = 31;
				}
			}
			IL_00D0:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("좆쎈\udb8a좌좎쎐\uf692\uf494\uf396톘ﺚﲜﮞ쒠톢\ueca4즦쾨쒪ﺬ쪮튰\ue7b2풴햶햸\udeba캼ﺾꋀ韂꓄ꗆꗈ껊", num), PdfNamedAction.b("쪆\ue088\uf88aﺌ\ue68eﾐ\uf492떔\udd96즘\ude9a\uda9c뾞햠슢잤쮦첨\ud8aa", num), new object[0]);
			return false;
			IL_0300:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, PdfNamedAction.b("좆쎈\udb8a좌좎쎐\uf692\uf494\uf396톘ﺚﲜﮞ쒠톢\ueca4즦쾨쒪ﺬ쪮튰\ue7b2풴햶햸\udeba캼ﺾꋀ韂꓄ꗆꗈ껊", num), PdfNamedAction.b("쒆\ue688力ﾌ搜\ue190\ue792떔\udd96\ue998ﺚ煮\ude9e슠\uf7a2쒤얦얨캪\udeac辮얰튲튴鞶쾸\udaba톼쪾꓀", num), new object[0]);
			return false;
		}
	}

	// Token: 0x060047F2 RID: 18418 RVA: 0x00398D64 File Offset: 0x00397D64
	private bool ᜆ()
	{
		int num = 7;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = 27;
				for (;;)
				{
					sprᯍ sprᯍ;
					ushort num3;
					int num4;
					spr\u22B6.OJPEGStateInBufferSource ojpegstateInBufferSource;
					switch (num2)
					{
					case 0:
						sprᯍ.ᜀ(this.ᜀ.ᜮ, (long)((ulong)this.ᝌ), SeekOrigin.Begin);
						this.ᝍ = true;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_015F;
						default:
							if (false)
							{
							}
							num2 = 29;
							continue;
						}
						break;
					case 1:
						sprᯍ = this.ᜀ.ᜣ();
						num2 = 19;
						continue;
					case 2:
						num2 = 32;
						continue;
					case 3:
						this.ᝌ = 0U;
						num2 = 6;
						continue;
					case 4:
						goto IL_01C1;
					case 5:
						if ((uint)num3 > this.ᝎ)
						{
							num2 = 9;
							continue;
						}
						goto IL_02C5;
					case 6:
						goto IL_01A7;
					case 7:
						if (this.ᝊ == this.ᝋ)
						{
							num2 = 10;
							continue;
						}
						num2 = 33;
						continue;
					case 8:
						num2 = 26;
						continue;
					case 9:
						goto IL_015F;
					case 10:
						this.ᝉ = spr\u22B6.OJPEGStateInBufferSource.osibsEof;
						num2 = 25;
						continue;
					case 11:
						return false;
					case 12:
						if (this.ᝌ != 0U)
						{
							num2 = 8;
							continue;
						}
						goto IL_01A7;
					case 13:
						if (this.ᝌ + this.ᝎ > this.\u171B)
						{
							num2 = 34;
							continue;
						}
						goto IL_01A7;
					case 14:
						this.ᝌ = this.ᜊ;
						this.ᝎ = this.ᜋ;
						num2 = 16;
						continue;
					case 15:
						if (this.ᝎ == 0U)
						{
							num2 = 3;
							continue;
						}
						num2 = 13;
						continue;
					case 16:
						goto IL_038F;
					case 17:
						goto IL_01C6;
					case 18:
						if (this.ᜊ != 0U)
						{
							num2 = 14;
							continue;
						}
						goto IL_038F;
					case 19:
						if (!this.ᝍ)
						{
							num2 = 0;
							continue;
						}
						goto IL_0135;
					case 20:
						goto IL_0404;
					case 21:
						return true;
					case 22:
						if (num4 == 0)
						{
							num2 = 11;
							continue;
						}
						num3 = (ushort)num4;
						this.ᝏ = num3;
						this.ᝐ = 0;
						this.ᝎ -= (uint)num3;
						this.ᝌ += (uint)num3;
						num2 = 21;
						continue;
					case 23:
						switch (ojpegstateInBufferSource)
						{
						case spr\u22B6.OJPEGStateInBufferSource.osibsNotSetYet:
							num2 = 18;
							continue;
						case spr\u22B6.OJPEGStateInBufferSource.osibsJpegInterchangeFormat:
							this.ᝉ = spr\u22B6.OJPEGStateInBufferSource.osibsStrile;
							num2 = 17;
							continue;
						case spr\u22B6.OJPEGStateInBufferSource.osibsStrile:
							goto IL_01C6;
						default:
							num2 = 2;
							continue;
						}
						break;
					case 24:
						goto IL_02C5;
					case 25:
						goto IL_0119;
					case 26:
						if (this.ᝌ >= this.\u171B)
						{
							num2 = 31;
							continue;
						}
						this.ᝎ = this.ᜀ.ᜣ.ᜣ[(int)((UIntPtr)this.ᝊ)];
						num2 = 15;
						continue;
					case 28:
						goto IL_01A7;
					case 29:
						goto IL_0135;
					case 30:
						goto IL_01A7;
					case 31:
						this.ᝌ = 0U;
						num2 = 30;
						continue;
					case 32:
						return false;
					case 33:
						if (this.ᜀ.ᜣ.ᜢ == null)
						{
							num2 = 20;
							continue;
						}
						this.ᝌ = this.ᜀ.ᜣ.ᜢ[(int)((UIntPtr)this.ᝊ)];
						num2 = 12;
						continue;
					case 34:
						this.ᝎ = this.\u171B - this.ᝌ;
						num2 = 28;
						continue;
					case 35:
						goto IL_03A2;
					}
					if (this.ᝎ != 0U)
					{
						num2 = 1;
						continue;
					}
					this.ᝍ = false;
					ojpegstateInBufferSource = this.ᝉ;
					num2 = 23;
					continue;
					IL_0135:
					num3 = 2048;
					num2 = 5;
					continue;
					IL_015F:
					num3 = (ushort)this.ᝎ;
					num2 = 24;
					continue;
					IL_01A7:
					this.ᝊ += 1U;
					num2 = 4;
					continue;
					IL_01C6:
					num2 = 7;
					continue;
					IL_02C5:
					num4 = sprᯍ.ᜀ(this.ᜀ.ᜮ, this.ᝑ, 0, (int)num3);
					if (true)
					{
					}
					num2 = 22;
					continue;
					IL_038F:
					this.ᝉ = spr\u22B6.OJPEGStateInBufferSource.osibsJpegInterchangeFormat;
					num2 = 35;
				}
				IL_0119:
				IL_01C1:
				IL_03A2:;
			}
			return true;
			IL_0404:
			sprὋ.ᜁ(this.ᜀ, this.ᜀ.ᜮ, this.ᜀ.ᜟ, PdfNamedAction.b("횄\uf386ﮈ\ue28aﶌ꾎ﺐ\uf592\uf394\ue496ﲘ\uef9a\uee9c뾞삠톢삤螦쒨슪\udeac\udcae\ud8b0\uddb2튴", num), new object[0]);
			return false;
		}
	}

	// Token: 0x060047F3 RID: 18419 RVA: 0x0039927C File Offset: 0x0039827C
	private new bool ᜀ(out byte A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_007D;
			case 2:
				if (true)
				{
				}
				if (!this.ᜆ())
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007F;
					}
					if (false)
					{
					}
					num = 0;
					continue;
				}
				goto IL_007F;
			case 3:
				num = 2;
				continue;
			}
			if (this.ᝏ != 0)
			{
				goto IL_007F;
			}
			num = 3;
		}
		IL_007D:
		A_0 = 0;
		return false;
		IL_007F:
		A_0 = this.ᝑ[this.ᝐ];
		this.ᝐ++;
		this.ᝏ -= 1;
		return true;
	}

	// Token: 0x060047F4 RID: 18420 RVA: 0x00399338 File Offset: 0x00398338
	public new bool ᜁ(out byte A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007D;
				default:
					if (false)
					{
					}
					if (!this.ᜆ())
					{
						num = 3;
						continue;
					}
					goto IL_007F;
				}
				break;
			case 1:
				num = 0;
				continue;
			case 3:
				goto IL_007D;
			}
			if (this.ᝏ != 0)
			{
				goto IL_007F;
			}
			num = 1;
		}
		IL_007D:
		A_0 = 0;
		return false;
		IL_007F:
		A_0 = this.ᝑ[this.ᝐ];
		return true;
	}

	// Token: 0x060047F5 RID: 18421 RVA: 0x003993D4 File Offset: 0x003983D4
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
		this.ᝐ++;
		this.ᝏ -= 1;
	}

	// Token: 0x060047F6 RID: 18422 RVA: 0x0039942C File Offset: 0x0039842C
	private new bool ᜀ(out ushort A_0)
	{
		byte b;
		for (;;)
		{
			A_0 = 0;
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return false;
				case 1:
					return false;
				case 2:
					if (!this.ᜀ(out b))
					{
						num = 0;
						continue;
					}
					goto IL_008E;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return false;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						if (!this.ᜀ(out b))
						{
							num = 1;
							continue;
						}
						A_0 = (ushort)(b << 8);
						num = 2;
						continue;
					}
					break;
				}
				break;
			}
		}
		return false;
		IL_008E:
		A_0 |= (ushort)b;
		return true;
	}

	// Token: 0x060047F7 RID: 18423 RVA: 0x003994D0 File Offset: 0x003984D0
	public new bool ᜀ(ushort A_0, byte[] A_1, int A_2)
	{
		for (;;)
		{
			ushort num = A_0;
			int num2 = A_2;
			int num3 = 1;
			for (;;)
			{
				ushort num4;
				switch (num3)
				{
				case 0:
					return true;
				case 1:
					goto IL_0051;
				case 2:
					return false;
				case 3:
					if (num <= 0)
					{
						num3 = 0;
						continue;
					}
					goto IL_0051;
				case 4:
					goto IL_0076;
				case 5:
					if (!this.ᜆ())
					{
						num3 = 2;
						continue;
					}
					goto IL_00EF;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F1;
					}
					if (false)
					{
					}
					num4 = this.ᝏ;
					num3 = 4;
					continue;
				case 7:
					num3 = 5;
					continue;
				case 8:
					if (this.ᝏ == 0)
					{
						if (true)
						{
						}
						num3 = 7;
						continue;
					}
					goto IL_00EF;
				case 9:
					if (num4 > this.ᝏ)
					{
						num3 = 6;
						continue;
					}
					goto IL_0076;
				}
				break;
				IL_0051:
				num3 = 8;
				continue;
				IL_0076:
				Buffer.BlockCopy(this.ᝑ, this.ᝐ, A_1, num2, (int)num4);
				this.ᝐ += (int)num4;
				this.ᝏ -= num4;
				num -= num4;
				num2 += (int)num4;
				num3 = 3;
				continue;
				IL_00F1:
				num3 = 9;
				continue;
				IL_00EF:
				num4 = num;
				goto IL_00F1;
			}
		}
		return true;
	}

	// Token: 0x060047F8 RID: 18424 RVA: 0x0039961C File Offset: 0x0039861C
	private new void ᜀ(ushort A_0)
	{
		for (;;)
		{
			ushort num = A_0;
			ushort num2 = num;
			int num3 = 5;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					num2 = (ushort)this.ᝎ;
					num3 = 8;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0038;
					default:
						if (false)
						{
						}
						if (num > 0)
						{
							num3 = 3;
							continue;
						}
						return;
					}
					break;
				case 2:
					num2 = this.ᝏ;
					num3 = 4;
					continue;
				case 3:
					num2 = num;
					num3 = 7;
					continue;
				case 4:
					goto IL_00C6;
				case 5:
					goto IL_0038;
				case 6:
					return;
				case 7:
					if ((uint)num2 > this.ᝎ)
					{
						num3 = 0;
						continue;
					}
					goto IL_0096;
				case 8:
					goto IL_0096;
				}
				break;
				IL_0038:
				if (true)
				{
				}
				if (num2 > this.ᝏ)
				{
					num3 = 2;
					continue;
				}
				goto IL_00C6;
				IL_0096:
				this.ᝌ += (uint)num2;
				this.ᝎ -= (uint)num2;
				this.ᝍ = false;
				num3 = 6;
				continue;
				IL_00C6:
				this.ᝐ += (int)num2;
				this.ᝏ -= num2;
				num -= num2;
				num3 = 1;
			}
		}
	}

	// Token: 0x060047F9 RID: 18425 RVA: 0x00399758 File Offset: 0x00398758
	internal bool ᜇ(out byte[] A_0, out uint A_1)
	{
		for (;;)
		{
			A_0 = null;
			A_1 = 0U;
			int num = 11;
			for (;;)
			{
				spr\u22B6.OJPEGStateOutState u;
				switch (num)
				{
				case 0:
					goto IL_0183;
				case 1:
					goto IL_0183;
				case 2:
					return false;
				case 3:
					goto IL_0183;
				case 4:
					goto IL_0183;
				case 5:
					goto IL_0183;
				case 6:
					goto IL_0183;
				case 7:
					goto IL_0183;
				case 8:
					goto IL_0183;
				case 9:
					goto IL_0183;
				case 10:
					if (!this.ᜂ(out A_0, out A_1))
					{
						num = 2;
						continue;
					}
					goto IL_0183;
				case 11:
					goto IL_01BB;
				case 12:
					switch (u)
					{
					case spr\u22B6.OJPEGStateOutState.ososSoi:
						this.ᜆ(out A_0, out A_1);
						num = 1;
						continue;
					case spr\u22B6.OJPEGStateOutState.ososQTable0:
						this.ᜂ(0, out A_0, out A_1);
						break;
					case spr\u22B6.OJPEGStateOutState.ososQTable1:
						this.ᜂ(1, out A_0, out A_1);
						num = 16;
						continue;
					case spr\u22B6.OJPEGStateOutState.ososQTable2:
						if (true)
						{
						}
						this.ᜂ(2, out A_0, out A_1);
						num = 4;
						continue;
					case spr\u22B6.OJPEGStateOutState.ososQTable3:
						this.ᜂ(3, out A_0, out A_1);
						num = 8;
						continue;
					case spr\u22B6.OJPEGStateOutState.ososDcTable0:
						this.ᜁ(0, out A_0, out A_1);
						num = 7;
						continue;
					case spr\u22B6.OJPEGStateOutState.ososDcTable1:
						this.ᜁ(1, out A_0, out A_1);
						num = 6;
						continue;
					case spr\u22B6.OJPEGStateOutState.ososDcTable2:
						this.ᜁ(2, out A_0, out A_1);
						num = 5;
						continue;
					case spr\u22B6.OJPEGStateOutState.ososDcTable3:
						this.ᜁ(3, out A_0, out A_1);
						num = 0;
						continue;
					case spr\u22B6.OJPEGStateOutState.ososAcTable0:
						this.ᜀ(0, out A_0, out A_1);
						num = 24;
						continue;
					case spr\u22B6.OJPEGStateOutState.ososAcTable1:
						this.ᜀ(1, out A_0, out A_1);
						num = 14;
						continue;
					case spr\u22B6.OJPEGStateOutState.ososAcTable2:
						this.ᜀ(2, out A_0, out A_1);
						num = 3;
						continue;
					case spr\u22B6.OJPEGStateOutState.ososAcTable3:
						this.ᜀ(3, out A_0, out A_1);
						num = 9;
						continue;
					case spr\u22B6.OJPEGStateOutState.ososDri:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							this.ᜅ(out A_0, out A_1);
							num = 17;
							continue;
						}
						break;
					case spr\u22B6.OJPEGStateOutState.ososSof:
						this.ᜄ(out A_0, out A_1);
						num = 20;
						continue;
					case spr\u22B6.OJPEGStateOutState.ososSos:
						this.ᜃ(out A_0, out A_1);
						num = 18;
						continue;
					case spr\u22B6.OJPEGStateOutState.ososCompressed:
						num = 10;
						continue;
					case spr\u22B6.OJPEGStateOutState.ososRst:
						this.ᜁ(out A_0, out A_1);
						num = 13;
						continue;
					case spr\u22B6.OJPEGStateOutState.ososEoi:
						this.ᜀ(out A_0, out A_1);
						num = 21;
						continue;
					default:
						num = 23;
						continue;
					}
					num = 15;
					continue;
				case 13:
					goto IL_0183;
				case 14:
					goto IL_0183;
				case 15:
					goto IL_0183;
				case 16:
					goto IL_0183;
				case 17:
					goto IL_0183;
				case 18:
					goto IL_0183;
				case 19:
					if (A_1 != 0U)
					{
						num = 22;
						continue;
					}
					goto IL_01BB;
				case 20:
					goto IL_0183;
				case 21:
					goto IL_0183;
				case 22:
					return true;
				case 23:
					num = 25;
					continue;
				case 24:
					goto IL_0183;
				case 25:
					goto IL_0183;
				}
				break;
				IL_0183:
				num = 19;
				continue;
				IL_01BB:
				u = this.\u1752;
				num = 12;
			}
		}
		return true;
	}

	// Token: 0x060047FA RID: 18426 RVA: 0x00399A94 File Offset: 0x00398A94
	private void ᜆ(out byte[] A_0, out uint A_1)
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
		this.\u1753[0] = byte.MaxValue;
		this.\u1753[1] = 216;
		A_1 = 2U;
		A_0 = this.\u1753;
		this.\u1752++;
	}

	// Token: 0x060047FB RID: 18427 RVA: 0x00399B04 File Offset: 0x00398B04
	private new void ᜂ(byte A_0, out byte[] A_1, out uint A_2)
	{
		for (;;)
		{
			A_1 = null;
			A_2 = 0U;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜦ[(int)A_0] != null)
					{
						num = 1;
						continue;
					}
					goto IL_0084;
				case 1:
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0056;
						}
					}
					IL_0056:
					if (false)
					{
					}
					A_1 = this.ᜦ[(int)A_0];
					A_2 = (uint)this.ᜦ[(int)A_0].Length;
					num = 2;
					continue;
				case 2:
					goto IL_007A;
				}
				break;
			}
		}
		IL_007A:
		if (true)
		{
		}
		IL_0084:
		this.\u1752++;
	}

	// Token: 0x060047FC RID: 18428 RVA: 0x00399BA4 File Offset: 0x00398BA4
	private new void ᜁ(byte A_0, out byte[] A_1, out uint A_2)
	{
		for (;;)
		{
			A_1 = null;
			A_2 = 0U;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0082;
				case 1:
					if (this.ᜧ[(int)A_0] != null)
					{
						num = 2;
						continue;
					}
					goto IL_0084;
				case 2:
					for (;;)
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
							goto IL_005E;
						}
					}
					IL_005E:
					if (false)
					{
					}
					A_1 = this.ᜧ[(int)A_0];
					A_2 = (uint)this.ᜧ[(int)A_0].Length;
					num = 0;
					continue;
				}
				break;
			}
		}
		IL_0082:
		IL_0084:
		this.\u1752++;
	}

	// Token: 0x060047FD RID: 18429 RVA: 0x00399C44 File Offset: 0x00398C44
	private new void ᜀ(byte A_0, out byte[] A_1, out uint A_2)
	{
		for (;;)
		{
			if (true)
			{
			}
			A_1 = null;
			A_2 = 0U;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜨ[(int)A_0] != null)
					{
						num = 1;
						continue;
					}
					goto IL_0084;
				case 1:
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_005E;
						}
					}
					IL_005E:
					if (false)
					{
					}
					A_1 = this.ᜨ[(int)A_0];
					A_2 = (uint)this.ᜨ[(int)A_0].Length;
					num = 2;
					continue;
				case 2:
					goto IL_0082;
				}
				break;
			}
		}
		IL_0082:
		IL_0084:
		this.\u1752++;
	}

	// Token: 0x060047FE RID: 18430 RVA: 0x00399CE4 File Offset: 0x00398CE4
	private void ᜅ(out byte[] A_0, out uint A_1)
	{
		for (;;)
		{
			A_0 = null;
			A_1 = 0U;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.\u1717 != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00C7;
				case 1:
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0057;
						}
					}
					IL_0057:
					if (false)
					{
					}
					this.\u1753[0] = byte.MaxValue;
					this.\u1753[1] = 221;
					this.\u1753[2] = 0;
					this.\u1753[3] = 4;
					this.\u1753[4] = (byte)(this.\u1717 >> 8);
					this.\u1753[5] = (byte)(this.\u1717 & 255);
					A_1 = 6U;
					A_0 = this.\u1753;
					num = 2;
					continue;
				case 2:
					goto IL_00C5;
				}
				break;
			}
		}
		IL_00C5:
		IL_00C7:
		if (true)
		{
		}
		this.\u1752++;
	}

	// Token: 0x060047FF RID: 18431 RVA: 0x00399DD0 File Offset: 0x00398DD0
	private void ᜄ(out byte[] A_0, out uint A_1)
	{
		for (;;)
		{
			IL_0018:
			this.\u1753[0] = byte.MaxValue;
			this.\u1753[1] = this.ᜫ;
			this.\u1753[2] = 0;
			this.\u1753[3] = 8 + this.ᜣ * 3;
			this.\u1753[4] = 8;
			this.\u1753[5] = (byte)(this.ᜭ >> 8);
			this.\u1753[6] = (byte)(this.ᜭ & 255U);
			this.\u1753[7] = (byte)(this.ᜬ >> 8);
			this.\u1753[8] = (byte)(this.ᜬ & 255U);
			this.\u1753[9] = this.ᜣ;
			byte b = 0;
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00E6:
				goto IL_00E8;
			default:
				if (false)
				{
				}
				num = 3;
				break;
			}
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					if (b >= this.ᜣ)
					{
						num = 2;
						continue;
					}
					this.\u1753[(int)(10 + b * 3)] = this.ᜮ[(int)(this.ᜢ + b)];
					this.\u1753[(int)(10 + b * 3 + 1)] = this.ᜯ[(int)(this.ᜢ + b)];
					this.\u1753[(int)(10 + b * 3 + 2)] = this.ᜰ[(int)(this.ᜢ + b)];
					b += 1;
					num = 1;
					continue;
				case 1:
					goto IL_0179;
				case 2:
					goto IL_010F;
				case 3:
					goto IL_00E6;
				}
				goto IL_0018;
			}
			IL_0179:
			IL_00E8:
			num = 0;
			goto IL_0002;
		}
		IL_010F:
		A_1 = (uint)(10 + this.ᜣ * 3);
		A_0 = this.\u1753;
		this.\u1752++;
	}

	// Token: 0x06004800 RID: 18432 RVA: 0x00399F80 File Offset: 0x00398F80
	private void ᜃ(out byte[] A_0, out uint A_1)
	{
		for (;;)
		{
			IL_0018:
			this.\u1753[0] = byte.MaxValue;
			this.\u1753[1] = 218;
			this.\u1753[2] = 0;
			this.\u1753[3] = 6 + this.ᜣ * 2;
			this.\u1753[4] = this.ᜣ;
			byte b = 0;
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0097:
				goto IL_0099;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				num = 2;
				break;
			}
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					if (b >= this.ᜣ)
					{
						num = 1;
						continue;
					}
					this.\u1753[(int)(5 + b * 2)] = this.ᜱ[(int)(this.ᜢ + b)];
					this.\u1753[(int)(5 + b * 2 + 1)] = this.\u1732[(int)(this.ᜢ + b)];
					b += 1;
					num = 3;
					continue;
				case 1:
					goto IL_00B8;
				case 2:
					goto IL_0097;
				case 3:
					goto IL_0102;
				}
				goto IL_0018;
			}
			IL_0102:
			IL_0099:
			num = 0;
			goto IL_0002;
		}
		IL_00B8:
		this.\u1753[(int)(5 + this.ᜣ * 2)] = 0;
		this.\u1753[(int)(5 + this.ᜣ * 2 + 1)] = 63;
		this.\u1753[(int)(5 + this.ᜣ * 2 + 2)] = 0;
		A_1 = (uint)(8 + this.ᜣ * 2);
		A_0 = this.\u1753;
		this.\u1752++;
	}

	// Token: 0x06004801 RID: 18433 RVA: 0x0039A0F0 File Offset: 0x003990F0
	private new bool ᜂ(out byte[] A_0, out uint A_1)
	{
		for (;;)
		{
			A_0 = null;
			A_1 = 0U;
			int num = 16;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 13;
					continue;
				case 1:
					if (this.ᝊ < this.ᝋ)
					{
						if (true)
						{
						}
						num = 2;
						continue;
					}
					this.\u1752 = spr\u22B6.OJPEGStateOutState.ososEoi;
					num = 14;
					continue;
				case 2:
					this.\u1752 = spr\u22B6.OJPEGStateOutState.ososRst;
					num = 11;
					continue;
				case 3:
					goto IL_015A;
				case 4:
					if (this.ᝐ == 0)
					{
						num = 15;
						continue;
					}
					A_0 = new byte[A_1];
					Buffer.BlockCopy(this.ᝑ, this.ᝐ, A_0, 0, (int)A_1);
					num = 12;
					continue;
				case 5:
					return false;
				case 6:
					if (!this.ᜆ())
					{
						num = 5;
						continue;
					}
					goto IL_00F2;
				case 7:
					if (this.ᝎ == 0U)
					{
						num = 9;
						continue;
					}
					return true;
				case 8:
					num = 6;
					continue;
				case 9:
				{
					spr\u22B6.OJPEGStateInBufferSource ojpegstateInBufferSource = this.ᝉ;
					num = 17;
					continue;
				}
				case 10:
					goto IL_01C4;
				case 11:
					return true;
				case 12:
					goto IL_01C4;
				case 13:
					goto IL_0142;
				case 14:
					goto IL_0130;
				case 15:
					A_0 = this.ᝑ;
					num = 10;
					continue;
				case 16:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E5;
					default:
						if (false)
						{
						}
						if (this.ᝏ == 0)
						{
							num = 8;
							continue;
						}
						goto IL_00F2;
					}
					break;
				case 17:
				{
					spr\u22B6.OJPEGStateInBufferSource ojpegstateInBufferSource;
					switch (ojpegstateInBufferSource)
					{
					case spr\u22B6.OJPEGStateInBufferSource.osibsStrile:
						num = 1;
						continue;
					case spr\u22B6.OJPEGStateInBufferSource.osibsEof:
						this.\u1752 = spr\u22B6.OJPEGStateOutState.ososEoi;
						num = 3;
						continue;
					}
					goto IL_00E5;
				}
				}
				break;
				IL_00E5:
				num = 0;
				continue;
				IL_00F2:
				A_1 = (uint)this.ᝏ;
				num = 4;
				continue;
				IL_01C4:
				this.ᝏ = 0;
				num = 7;
			}
		}
		IL_0130:
		IL_0142:
		IL_015A:
		return true;
	}

	// Token: 0x06004802 RID: 18434 RVA: 0x0039A30C File Offset: 0x0039930C
	private new void ᜁ(out byte[] A_0, out uint A_1)
	{
		if (true)
		{
		}
		for (;;)
		{
			IL_0026:
			this.\u1753[0] = byte.MaxValue;
			this.\u1753[1] = 208 + this.ᜩ;
			this.ᜩ += 1;
			for (;;)
			{
				IL_0057:
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00A0;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0057;
						default:
							if (false)
							{
							}
							this.ᜩ = 0;
							num = 0;
							continue;
						}
						break;
					case 2:
						if (this.ᜩ == 8)
						{
							num = 1;
							continue;
						}
						goto IL_00A2;
					}
					goto IL_0026;
				}
			}
		}
		IL_00A0:
		IL_00A2:
		A_1 = 2U;
		A_0 = this.\u1753;
		this.\u1752 = spr\u22B6.OJPEGStateOutState.ososCompressed;
	}

	// Token: 0x06004803 RID: 18435 RVA: 0x0039A3D0 File Offset: 0x003993D0
	private new void ᜀ(out byte[] A_0, out uint A_1)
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
		this.\u1753[0] = byte.MaxValue;
		this.\u1753[1] = 217;
		A_1 = 2U;
		A_0 = this.\u1753;
	}

	// Token: 0x06004804 RID: 18436 RVA: 0x0039A430 File Offset: 0x00399430
	private bool ᜄ()
	{
		try
		{
			this.\u1718 = new spr\u1A55(this.\u173A);
		}
		catch (Exception)
		{
			return false;
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			bool flag;
			return flag;
		}
		default:
			if (false)
			{
			}
			if (true)
			{
			}
			return true;
		}
	}

	// Token: 0x06004805 RID: 18437 RVA: 0x0039A498 File Offset: 0x00399498
	private new ReadResult ᜀ(bool A_0)
	{
		if (true)
		{
		}
		ReadResult readResult;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			try
			{
				return this.\u1718.ᜇ(A_0);
			}
			catch (Exception)
			{
				readResult = ReadResult.JPEG_SUSPENDED;
			}
			break;
		}
		return readResult;
	}

	// Token: 0x06004806 RID: 18438 RVA: 0x0039A500 File Offset: 0x00399500
	private bool ᜃ()
	{
		try
		{
			this.\u1718.ᜮ();
		}
		catch (Exception)
		{
			return false;
		}
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			bool flag;
			return flag;
		}
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			return true;
		}
	}

	// Token: 0x06004807 RID: 18439 RVA: 0x0039A564 File Offset: 0x00399564
	private new int ᜀ(byte[] A_0, int A_1)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			try
			{
				byte[][] array = new byte[][] { A_0 };
				return this.\u1718.ᜀ(array, A_1);
			}
			catch (Exception)
			{
				num = 0;
			}
			break;
		}
		if (true)
		{
		}
		return num;
	}

	// Token: 0x06004808 RID: 18440 RVA: 0x0039A5D8 File Offset: 0x003995D8
	private new int ᜀ(int A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			try
			{
				return this.\u1718.ᜀ(this.ᝄ, A_0);
			}
			catch (Exception)
			{
				num = 0;
			}
			break;
		}
		if (true)
		{
		}
		return num;
	}

	// Token: 0x06004809 RID: 18441 RVA: 0x0039A644 File Offset: 0x00399644
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u22B6()
	{
		int num = 18;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		spr\u22B6.ᜉ = new sprᜃ[]
		{
			new sprᜃ(TiffTag.JPEGIFOFFSET, 1, 1, TiffType.LONG, 66, true, false, PdfNamedAction.b("\uda8f\ue291\uf193\uf195톗\uf499\ue89bﮝ튟송첣장욧충즫\ue8ad\udfaf삱\ud9b3ힵ첷", num)),
			new sprᜃ(TiffTag.JPEGIFBYTECOUNT, 1, 1, TiffType.LONG, 67, true, false, PdfNamedAction.b("\uda8f\ue291\uf193\uf195톗\uf499\ue89bﮝ튟송첣장욧충즫\ue8ad\udfaf삱\ud9b3ힵ첷\uf6b9\ud9bb킽ꞿ뛁곃", num)),
			new sprᜃ(TiffTag.JPEGQTABLES, -1, -1, TiffType.LONG, 68, false, true, PdfNamedAction.b("\uda8f\ue291\uf193\uf195즗캙ﶛﲝ첟잡힣", num)),
			new sprᜃ(TiffTag.JPEGDCTABLES, -1, -1, TiffType.LONG, 69, false, true, PdfNamedAction.b("\uda8f\ue291\uf193\uf195\udc97蓮좛ﾝ슟캡솣향", num)),
			new sprᜃ(TiffTag.JPEGACTABLES, -1, -1, TiffType.LONG, 70, false, true, PdfNamedAction.b("\uda8f\ue291\uf193\uf195\ud997蓮좛ﾝ슟캡솣향", num)),
			new sprᜃ(TiffTag.JPEGPROC, 1, 1, TiffType.SHORT, 71, false, false, PdfNamedAction.b("\uda8f\ue291\uf193\uf195좗\ue899\uf39bﶝ", num)),
			new sprᜃ(TiffTag.JPEGRESTARTINTERVAL, 1, 1, TiffType.SHORT, 72, false, false, PdfNamedAction.b("\uda8f\ue291\uf193\uf195쪗ﾙ\uef9b\uea9d솟킡킣\uefa5욧\udea9즫\udcad욯펱\ud8b3", num))
		};
	}

	// Token: 0x040033FA RID: 13306
	internal new const int ᜀ = 66;

	// Token: 0x040033FB RID: 13307
	internal new const int ᜁ = 67;

	// Token: 0x040033FC RID: 13308
	internal new const int ᜂ = 68;

	// Token: 0x040033FD RID: 13309
	internal new const int ᜃ = 69;

	// Token: 0x040033FE RID: 13310
	internal new const int ᜄ = 70;

	// Token: 0x040033FF RID: 13311
	internal new const int ᜅ = 71;

	// Token: 0x04003400 RID: 13312
	internal new const int ᜆ = 72;

	// Token: 0x04003401 RID: 13313
	internal const int ᜇ = 7;

	// Token: 0x04003402 RID: 13314
	private new const int ᜈ = 2048;

	// Token: 0x04003403 RID: 13315
	private new static readonly sprᜃ[] ᜉ;

	// Token: 0x04003404 RID: 13316
	internal uint ᜊ;

	// Token: 0x04003405 RID: 13317
	internal new uint ᜋ;

	// Token: 0x04003406 RID: 13318
	internal new byte ᜌ;

	// Token: 0x04003407 RID: 13319
	internal bool ᜍ;

	// Token: 0x04003408 RID: 13320
	internal bool ᜎ;

	// Token: 0x04003409 RID: 13321
	internal byte ᜏ;

	// Token: 0x0400340A RID: 13322
	internal byte ᜐ;

	// Token: 0x0400340B RID: 13323
	internal byte ᜑ;

	// Token: 0x0400340C RID: 13324
	internal byte \u1712;

	// Token: 0x0400340D RID: 13325
	internal byte \u1713;

	// Token: 0x0400340E RID: 13326
	internal uint[] \u1714 = new uint[3];

	// Token: 0x0400340F RID: 13327
	internal uint[] \u1715 = new uint[3];

	// Token: 0x04003410 RID: 13328
	internal uint[] \u1716 = new uint[3];

	// Token: 0x04003411 RID: 13329
	internal ushort \u1717;

	// Token: 0x04003412 RID: 13330
	internal spr\u1A55 \u1718;

	// Token: 0x04003413 RID: 13331
	private spr\u1C31 \u1719;

	// Token: 0x04003414 RID: 13332
	private new spr\u1C31 \u171A;

	// Token: 0x04003415 RID: 13333
	private uint \u171B;

	// Token: 0x04003416 RID: 13334
	private uint \u171C;

	// Token: 0x04003417 RID: 13335
	private uint \u171D;

	// Token: 0x04003418 RID: 13336
	private uint \u171E;

	// Token: 0x04003419 RID: 13337
	private uint ᜟ;

	// Token: 0x0400341A RID: 13338
	private uint ᜠ;

	// Token: 0x0400341B RID: 13339
	private byte ᜡ;

	// Token: 0x0400341C RID: 13340
	private byte ᜢ;

	// Token: 0x0400341D RID: 13341
	private byte ᜣ;

	// Token: 0x0400341E RID: 13342
	private bool ᜤ;

	// Token: 0x0400341F RID: 13343
	private bool ᜥ;

	// Token: 0x04003420 RID: 13344
	private byte[][] ᜦ = new byte[4][];

	// Token: 0x04003421 RID: 13345
	private byte[][] ᜧ = new byte[4][];

	// Token: 0x04003422 RID: 13346
	private byte[][] ᜨ = new byte[4][];

	// Token: 0x04003423 RID: 13347
	private byte ᜩ;

	// Token: 0x04003424 RID: 13348
	private bool ᜪ;

	// Token: 0x04003425 RID: 13349
	private byte ᜫ;

	// Token: 0x04003426 RID: 13350
	private uint ᜬ;

	// Token: 0x04003427 RID: 13351
	private uint ᜭ;

	// Token: 0x04003428 RID: 13352
	private byte[] ᜮ = new byte[3];

	// Token: 0x04003429 RID: 13353
	private byte[] ᜯ = new byte[3];

	// Token: 0x0400342A RID: 13354
	private byte[] ᜰ = new byte[3];

	// Token: 0x0400342B RID: 13355
	private byte[] ᜱ = new byte[3];

	// Token: 0x0400342C RID: 13356
	private byte[] \u1732 = new byte[3];

	// Token: 0x0400342D RID: 13357
	private spr\u22B6.ᜀ[] \u1733 = new spr\u22B6.ᜀ[3];

	// Token: 0x0400342E RID: 13358
	private bool \u1734;

	// Token: 0x0400342F RID: 13359
	private bool \u1735;

	// Token: 0x04003430 RID: 13360
	private short \u1736;

	// Token: 0x04003431 RID: 13361
	private uint \u1737;

	// Token: 0x04003432 RID: 13362
	private bool \u1738;

	// Token: 0x04003433 RID: 13363
	private byte \u1739;

	// Token: 0x04003434 RID: 13364
	private spr\u20F6 \u173A;

	// Token: 0x04003435 RID: 13365
	private sprᣱ \u173B;

	// Token: 0x04003436 RID: 13366
	private bool \u173C;

	// Token: 0x04003437 RID: 13367
	private uint \u173D;

	// Token: 0x04003438 RID: 13368
	private uint \u173E;

	// Token: 0x04003439 RID: 13369
	private uint \u173F;

	// Token: 0x0400343A RID: 13370
	private uint ᝀ;

	// Token: 0x0400343B RID: 13371
	private byte[][] ᝁ;

	// Token: 0x0400343C RID: 13372
	private byte[][] ᝂ;

	// Token: 0x0400343D RID: 13373
	private byte[][] ᝃ;

	// Token: 0x0400343E RID: 13374
	private byte[][][] ᝄ;

	// Token: 0x0400343F RID: 13375
	private uint ᝅ;

	// Token: 0x04003440 RID: 13376
	private uint ᝆ;

	// Token: 0x04003441 RID: 13377
	private uint ᝇ;

	// Token: 0x04003442 RID: 13378
	private uint ᝈ;

	// Token: 0x04003443 RID: 13379
	private spr\u22B6.OJPEGStateInBufferSource ᝉ;

	// Token: 0x04003444 RID: 13380
	private uint ᝊ;

	// Token: 0x04003445 RID: 13381
	private uint ᝋ;

	// Token: 0x04003446 RID: 13382
	private uint ᝌ;

	// Token: 0x04003447 RID: 13383
	private bool ᝍ;

	// Token: 0x04003448 RID: 13384
	private uint ᝎ;

	// Token: 0x04003449 RID: 13385
	private ushort ᝏ;

	// Token: 0x0400344A RID: 13386
	private int ᝐ;

	// Token: 0x0400344B RID: 13387
	private byte[] ᝑ = new byte[2048];

	// Token: 0x0400344C RID: 13388
	private spr\u22B6.OJPEGStateOutState \u1752;

	// Token: 0x0400344D RID: 13389
	private byte[] \u1753 = new byte[2048];

	// Token: 0x0400344E RID: 13390
	private byte[] \u1754;

	// Token: 0x0400344F RID: 13391
	private bool \u1755;

	// Token: 0x0200092A RID: 2346
	private enum OJPEGStateInBufferSource
	{
		// Token: 0x04003451 RID: 13393
		osibsNotSetYet,
		// Token: 0x04003452 RID: 13394
		osibsJpegInterchangeFormat,
		// Token: 0x04003453 RID: 13395
		osibsStrile,
		// Token: 0x04003454 RID: 13396
		osibsEof
	}

	// Token: 0x0200092B RID: 2347
	private enum OJPEGStateOutState
	{
		// Token: 0x04003456 RID: 13398
		ososSoi,
		// Token: 0x04003457 RID: 13399
		ososQTable0,
		// Token: 0x04003458 RID: 13400
		ososQTable1,
		// Token: 0x04003459 RID: 13401
		ososQTable2,
		// Token: 0x0400345A RID: 13402
		ososQTable3,
		// Token: 0x0400345B RID: 13403
		ososDcTable0,
		// Token: 0x0400345C RID: 13404
		ososDcTable1,
		// Token: 0x0400345D RID: 13405
		ososDcTable2,
		// Token: 0x0400345E RID: 13406
		ososDcTable3,
		// Token: 0x0400345F RID: 13407
		ososAcTable0,
		// Token: 0x04003460 RID: 13408
		ososAcTable1,
		// Token: 0x04003461 RID: 13409
		ososAcTable2,
		// Token: 0x04003462 RID: 13410
		ososAcTable3,
		// Token: 0x04003463 RID: 13411
		ososDri,
		// Token: 0x04003464 RID: 13412
		ososSof,
		// Token: 0x04003465 RID: 13413
		ososSos,
		// Token: 0x04003466 RID: 13414
		ososCompressed,
		// Token: 0x04003467 RID: 13415
		ososRst,
		// Token: 0x04003468 RID: 13416
		ososEoi
	}

	// Token: 0x0200092C RID: 2348
	private new struct ᜀ
	{
		// Token: 0x04003469 RID: 13417
		public bool ᜀ;

		// Token: 0x0400346A RID: 13418
		public spr\u22B6.OJPEGStateInBufferSource ᜁ;

		// Token: 0x0400346B RID: 13419
		public uint ᜂ;

		// Token: 0x0400346C RID: 13420
		public uint ᜃ;

		// Token: 0x0400346D RID: 13421
		public uint ᜄ;
	}
}
