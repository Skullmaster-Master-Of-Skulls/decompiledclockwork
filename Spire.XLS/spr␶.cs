using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using Spire.Xls;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Parser.Biff_Records.MsoDrawing;
using Spire.Xls.Core.Spreadsheet.Charts;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;

// Token: 0x0200052A RID: 1322
internal class spr\u2436 : XlsShapeFill
{
	// Token: 0x060050D3 RID: 20691 RVA: 0x0032B008 File Offset: 0x0032A008
	internal spr\u2436(spr\u1DF5 A_0, object A_1)
		: base(A_0, A_1)
	{
		this.ᜀ = (spr\u216D)spr\u175E.ᜀ(TBIFFRecord.ChartGelFrame);
		this.m_bIsShapeFill = false;
	}

	// Token: 0x060050D4 RID: 20692 RVA: 0x0032B03C File Offset: 0x0032A03C
	internal spr\u2436(spr\u1DF5 A_0, object A_1, spr\u216D A_2)
	{
		int num = 0;
		base..ctor(A_0, A_1);
		if (A_2 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("儵崷嘹", num));
		}
		this.ᜀ = A_2;
		this.m_bIsShapeFill = false;
		this.ᜀ();
	}

	// Token: 0x060050D5 RID: 20693 RVA: 0x0032B088 File Offset: 0x0032A088
	private void ᜀ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IList list = this.ᜀ.ᜅ();
				int num = 0;
				int count = list.Count;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						spr\u23E7.ᜀ ᜀ;
						if (ᜀ != null)
						{
							num2 = 6;
							continue;
						}
						return;
					}
					case 1:
						if (num >= count)
						{
							num2 = 5;
							continue;
						}
						base.ᜀ(list[num] as spr\u23E7.ᜀ);
						num++;
						num2 = 2;
						continue;
					case 2:
						goto IL_007C;
					case 3:
						return;
					case 4:
						goto IL_007C;
					case 5:
					{
						if (true)
						{
						}
						spr\u23E7.ᜀ ᜀ = base.ParsePictureData;
						num2 = 0;
						continue;
					}
					case 6:
						base.ParsePictureOrUserDefinedTexture(this.m_fillType == ShapeFillType.Picture);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007C;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					break;
					IL_007C:
					num2 = 1;
				}
			}
			return;
		}
	}

	// Token: 0x060050D6 RID: 20694 RVA: 0x0032B194 File Offset: 0x0032A194
	[CLSCompliant(false)]
	public void ᜀ(IList<IRecordStorage> A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 4;
			for (;;)
			{
				int num2;
				IList<BiffRecordRaw> list;
				switch (num)
				{
				case 0:
					goto IL_010A;
				case 1:
				{
					int count;
					if (num2 >= count)
					{
						num = 3;
						continue;
					}
					goto IL_0063;
				}
				case 2:
					goto IL_010A;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0063;
					default:
						goto IL_0140;
					}
					break;
				case 5:
					goto IL_0108;
				case 6:
					num = 7;
					continue;
				case 7:
				{
					if (!this.Visible)
					{
						num = 5;
						continue;
					}
					this.ᜀ.ᜈ();
					spr\u2028 spr_u = new spr\u2028(this.ᜀ.ᜅ());
					base.ᜍ(spr_u);
					spr\u216D spr_u216D = (spr\u216D)this.ᜀ.Clone();
					list = spr_u216D.ᜃ();
					num2 = 0;
					int count = list.Count;
					num = 2;
					continue;
				}
				}
				if (!(base.Parent as spr\u218E).ᜇ())
				{
					num = 6;
					continue;
				}
				break;
				IL_0063:
				if (true)
				{
				}
				A_0.Add(list[num2]);
				num2++;
				num = 0;
				continue;
				IL_010A:
				num = 1;
			}
			IL_0108:
			return;
			IL_0140:
			if (false)
			{
			}
			return;
		}
		}
	}

	// Token: 0x060050D7 RID: 20695 RVA: 0x0032B2EC File Offset: 0x0032A2EC
	public virtual double ᜁ()
	{
		int num = 14;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		throw new NotSupportedException(RecordTableEnumerator.b("၃⹅ⅇ㥉汋㹍≏㵑\u2453㍕⩗⹙╛繝џൡţᕥ٧ṩ䱫ᵭկɱѳ\u1975\u0a77\u0e79屻\u177d\uee7fꊁ\ue783\uee85\ue987\uf889\uf88b꺍횏ﮑ\uf893歹뢗ﲙ\uf39b\uec9d춟쎡킣袥", num));
	}

	// Token: 0x060050D8 RID: 20696 RVA: 0x0032B344 File Offset: 0x0032A344
	public virtual void ᜁ(double A_0)
	{
		int num = 17;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		throw new NotSupportedException(RecordTableEnumerator.b("ፆⅈ≊㹌潎⅐⅒㩔❖㱘⥚⥜♞䅠ݢ\u0a64ɦ\u1a68ժᥬ佮ɰٲմݶᙸॺॼ彾\ue880\ued82ꖄ\ue486\ue188\uea8aﾌﮎ놐햒ﲔﮖ\uf598뮚ﮜ\uf09e펠캢쒤펦螨", num));
	}

	// Token: 0x060050D9 RID: 20697 RVA: 0x0032B39C File Offset: 0x0032A39C
	public virtual double ᜃ()
	{
		int num = 11;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		throw new NotSupportedException(RecordTableEnumerator.b("ᕀ⭂ⱄ㑆楈㭊㽌⁎⅐㙒❔⍖⁘筚㥜ぞѠ\u1062\u0b64፦䥨ᡪᡬὮŰᱲݴͶ奸ቺ፼彾\ue280\ueb82\ue484\uf586ﶈꮊ쮌\ue68e\ufd90ﾒ떔\uf196\uf698\ue99a\uf09cﺞ햠趢", num));
	}

	// Token: 0x060050DA RID: 20698 RVA: 0x0032B3F4 File Offset: 0x0032A3F4
	public virtual void ᜀ(double A_0)
	{
		int num = 8;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		throw new NotSupportedException(RecordTableEnumerator.b("樽⠿⭁㝃晅㡇㡉⍋㹍㕏⁑⁓⽕硗㹙㍛㭝\u135fౡ\u1063䙥᭧ὩᱫṭὯqs噵ᅷᑹ屻ᵽ\ue87f\ue381\uf683\uf285ꢇ첉\ue58b\ue28dﲏ늑\uf293秊\uea97\uf799ﶛ\uea9d躟", num));
	}

	// Token: 0x060050DB RID: 20699 RVA: 0x0032B44C File Offset: 0x0032A44C
	public virtual OColor ᜄ()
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
		return (base.Parent as spr\u218E).ᜀ();
	}

	// Token: 0x060050DC RID: 20700 RVA: 0x0032B498 File Offset: 0x0032A498
	public virtual OColor ᜅ()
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
		return (base.Parent as spr\u218E).ᜅ();
	}

	// Token: 0x060050DD RID: 20701 RVA: 0x0032B4E4 File Offset: 0x0032A4E4
	public virtual bool ᜆ()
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
		return (base.Parent as spr\u218E).ᜆ() != ExcelPatternType.None;
	}

	// Token: 0x060050DE RID: 20702 RVA: 0x0032B538 File Offset: 0x0032A538
	public virtual void ᜀ(bool A_0)
	{
		spr\u218E spr_u218E;
		for (;;)
		{
			spr_u218E = base.Parent as spr\u218E;
			spr_u218E.ᜀ(false);
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0)
					{
						num = 1;
						continue;
					}
					spr_u218E.ᜀ(ExcelPatternType.None);
					num = 4;
					continue;
				case 1:
					num = 3;
					continue;
				case 2:
					goto IL_007F;
				case 3:
					if (spr_u218E.ᜆ() == ExcelPatternType.None)
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					goto IL_005D;
				}
				break;
			}
		}
		IL_005D:
		return;
		IL_007F:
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
			break;
		}
		spr_u218E.ᜀ(ExcelPatternType.Solid);
	}

	// Token: 0x060050DF RID: 20703 RVA: 0x0032B5EC File Offset: 0x0032A5EC
	[CLSCompliant(false)]
	internal virtual sprᡍ ᜀ(sprᡍ A_0)
	{
		int num = 3;
		MemoryStream memoryStream;
		byte[] array;
		byte[] buffer;
		byte[] array2;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00E8:
			try
			{
				new MD5CryptoServiceProvider().ComputeHash(memoryStream).CopyTo(array, 8);
				goto IL_00FE;
			}
			catch (InvalidOperationException)
			{
				new MACTripleDES().ComputeHash(memoryStream).CopyTo(array, 8);
				goto IL_00FE;
			}
			goto IL_009A;
			IL_00FE:
			array[24] = byte.MaxValue;
			buffer.CopyTo(array, 25);
			BitConverter.GetBytes(buffer.Length + 17).CopyTo(array, 4);
			array2.CopyTo(array, 0);
			XlsShape.ᜀ(A_0, MsoOptions.PatternTexture, 0, array, true);
			return A_0;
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
				num2 = 1;
				break;
			}
			break;
		}
		for (;;)
		{
			IL_0050:
			switch (num2)
			{
			case 0:
				goto IL_00E8;
			case 2:
				goto IL_006F;
			}
			if (A_0 != null)
			{
				goto IL_009A;
			}
			num2 = 2;
		}
		IL_006F:
		throw new ArgumentNullException(RecordTableEnumerator.b("嘸䬺䤼", num));
		IL_009A:
		memoryStream = new MemoryStream();
		this.m_picture.Save(memoryStream, this.m_picture.RawFormat);
		buffer = memoryStream.GetBuffer();
		array = new byte[buffer.Length + 25];
		array2 = new byte[] { 160, 70, 29, 240 };
		num2 = 0;
		goto IL_0050;
	}

	// Token: 0x060050E0 RID: 20704 RVA: 0x0032B744 File Offset: 0x0032A744
	protected virtual int ᜀ(Image A_0, string A_1)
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
		return 0;
	}

	// Token: 0x060050E1 RID: 20705 RVA: 0x0032B780 File Offset: 0x0032A780
	[CLSCompliant(false)]
	internal virtual sprᡍ ᜁ(sprᡍ A_0)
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
		return A_0;
	}

	// Token: 0x060050E2 RID: 20706 RVA: 0x0032B7BC File Offset: 0x0032A7BC
	protected virtual void ᜂ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0094:
			num = 3;
			break;
		case 1:
			goto IL_0020;
		default:
			goto IL_0020;
		}
		for (;;)
		{
			IL_0030:
			if (true)
			{
			}
			switch (num)
			{
			case 0:
				goto IL_007D;
			case 1:
				goto IL_0087;
			case 3:
				goto IL_006E;
			case 4:
				num = 1;
				continue;
			}
			if (!(base.Parent as spr\u218E).ᜇ())
			{
				num = 4;
				continue;
			}
			IL_006E:
			this.Visible = true;
			num = 0;
		}
		IL_007D:
		return;
		IL_0087:
		if (base.Parent is XlsChartFrameFormat)
		{
			goto IL_0094;
		}
		return;
		IL_0020:
		if (false)
		{
		}
		num = 2;
		goto IL_0030;
	}

	// Token: 0x04002429 RID: 9257
	private new spr\u216D ᜀ;
}
