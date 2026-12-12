using System;
using System.Drawing;
using System.Threading;
using Spire.Xls;
using Spire.Xls.Core;
using Spire.Xls.Core.Interfaces;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;

// Token: 0x02000589 RID: 1417
internal class sprឰ : CommonWrapper, IInterior, IOptimizedUpdate
{
	// Token: 0x06005596 RID: 21910 RVA: 0x0036B1B8 File Offset: 0x0036A1B8
	public sprឰ()
	{
	}

	// Token: 0x06005597 RID: 21911 RVA: 0x0036B1CC File Offset: 0x0036A1CC
	public sprឰ(spr\u192F A_0)
	{
		int num = 15;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("⍄⡆㭈♊ⱌ㭎", num));
		}
		this.ᜀ = A_0;
		if (A_0.ᜤ() == ExcelPatternType.Gradient)
		{
			this.ᜀ();
		}
	}

	// Token: 0x06005598 RID: 21912 RVA: 0x0036B220 File Offset: 0x0036A220
	public ExcelColors ᜇ()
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
		return this.ᜀ.ᝆ();
	}

	// Token: 0x06005599 RID: 21913 RVA: 0x0036B268 File Offset: 0x0036A268
	public void ᜁ(ExcelColors A_0)
	{
		for (;;)
		{
			this.BeginUpdate();
			if (true)
			{
			}
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜁ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0073;
				case 1:
					for (;;)
					{
						this.ᜀ(ExcelPatternType.Solid);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0063;
						}
					}
					IL_0063:
					if (false)
					{
					}
					num = 2;
					continue;
				case 2:
					goto IL_0071;
				}
				break;
			}
		}
		IL_0071:
		IL_0073:
		this.ᜀ.ᜁ(A_0);
		this.EndUpdate();
	}

	// Token: 0x0600559A RID: 21914 RVA: 0x0036B2FC File Offset: 0x0036A2FC
	public Color ᜂ()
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
		return this.ᜀ.\u1732();
	}

	// Token: 0x0600559B RID: 21915 RVA: 0x0036B344 File Offset: 0x0036A344
	public void ᜁ(Color A_0)
	{
		for (;;)
		{
			this.BeginUpdate();
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0071;
				case 1:
					for (;;)
					{
						this.ᜀ(ExcelPatternType.Solid);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_005B;
						}
					}
					IL_005B:
					if (false)
					{
					}
					if (true)
					{
					}
					num = 0;
					continue;
				case 2:
					if (this.ᜁ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0073;
				}
				break;
			}
		}
		IL_0071:
		IL_0073:
		this.ᜀ.ᜂ(A_0);
		this.EndUpdate();
	}

	// Token: 0x0600559C RID: 21916 RVA: 0x0036B3D8 File Offset: 0x0036A3D8
	public ExcelColors ᜄ()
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
		return this.ᜀ.ᜩ();
	}

	// Token: 0x0600559D RID: 21917 RVA: 0x0036B420 File Offset: 0x0036A420
	public void ᜀ(ExcelColors A_0)
	{
		for (;;)
		{
			this.BeginUpdate();
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0071;
				case 1:
					if (this.ᜁ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0073;
				case 2:
					for (;;)
					{
						this.ᜀ(ExcelPatternType.Solid);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0063;
						}
					}
					IL_0063:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
		}
		IL_0071:
		IL_0073:
		this.ᜀ.ᜂ(A_0);
		this.EndUpdate();
	}

	// Token: 0x0600559E RID: 21918 RVA: 0x0036B4B4 File Offset: 0x0036A4B4
	public Color ᜈ()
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
		return this.ᜀ.ᜰ();
	}

	// Token: 0x0600559F RID: 21919 RVA: 0x0036B4FC File Offset: 0x0036A4FC
	public void ᜀ(Color A_0)
	{
		for (;;)
		{
			this.BeginUpdate();
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜁ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0073;
				case 1:
					for (;;)
					{
						this.ᜀ(ExcelPatternType.Solid);
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0063;
						}
					}
					IL_0063:
					if (false)
					{
					}
					num = 2;
					continue;
				case 2:
					goto IL_0071;
				}
				break;
			}
		}
		IL_0071:
		IL_0073:
		this.ᜀ.ᜃ(A_0);
		this.EndUpdate();
	}

	// Token: 0x060055A0 RID: 21920 RVA: 0x0036B590 File Offset: 0x0036A590
	public ExcelGradient ᜁ()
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
		return new ExcelGradient(this.ᜁ);
	}

	// Token: 0x060055A1 RID: 21921 RVA: 0x0036B5D8 File Offset: 0x0036A5D8
	public ExcelPatternType ᜅ()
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
		return this.ᜀ.ᜤ();
	}

	// Token: 0x060055A2 RID: 21922 RVA: 0x0036B620 File Offset: 0x0036A620
	public void ᜀ(ExcelPatternType A_0)
	{
		int num = 18;
		for (;;)
		{
			IL_0039:
			XlsWorkbook xlsWorkbook = this.ᜀ.ᜎ();
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0069:
				if (xlsWorkbook.Version != ExcelVersion.Version97to2003)
				{
					goto IL_008E;
				}
				num2 = 2;
				break;
			default:
				if (false)
				{
				}
				num2 = 3;
				break;
			}
			for (;;)
			{
				IL_000B:
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					if (A_0 == ExcelPatternType.Gradient)
					{
						num2 = 1;
						continue;
					}
					this.ᜁ = null;
					this.ᜀ.ᜀ(null);
					num2 = 4;
					continue;
				case 1:
					this.ᜀ();
					num2 = 6;
					continue;
				case 2:
					num2 = 5;
					continue;
				case 3:
					goto IL_0069;
				case 4:
					goto IL_0108;
				case 5:
					if (A_0 == ExcelPatternType.Gradient)
					{
						num2 = 7;
						continue;
					}
					goto IL_008E;
				case 6:
					goto IL_0089;
				case 7:
					goto IL_00E8;
				}
				goto IL_0039;
			}
			IL_008E:
			this.BeginUpdate();
			this.ᜀ.ᜀ(A_0);
			num2 = 0;
			goto IL_000B;
		}
		IL_0089:
		goto IL_011E;
		IL_00E8:
		throw new ArgumentException(RecordTableEnumerator.b("ṇ⽉㹋㵍㥏㵑㩓潕潗⹙㍛汝偟剡坣䙥ṧཀྵṫᵭ\u196fᵱ\u1a73噵ᱷᕹ\u197bൽꁿ\uec81\ueb83\uf285ꢇ黎曆ﺍ\ue08f\ufd91\ue693\ue295뢗ﶙ\uee9bﾝ쒟쮡솣좥\udca7誩쪫잭\udcaf\udeb1钳습솷쪹\ud9bb邽", num));
		IL_0108:
		IL_011E:
		this.EndUpdate();
	}

	// Token: 0x060055A3 RID: 21923 RVA: 0x0036B754 File Offset: 0x0036A754
	public void ᜀ(EventHandler A_0)
	{
		for (;;)
		{
			EventHandler eventHandler = this.ᜂ;
			int num = 0;
			for (;;)
			{
				EventHandler eventHandler2;
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					goto IL_0037;
				case 1:
					return;
				case 2:
					if (eventHandler != eventHandler2)
					{
						goto IL_0037;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0054;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				}
				break;
				IL_0054:
				num = 2;
				continue;
				IL_0037:
				eventHandler2 = eventHandler;
				EventHandler eventHandler3 = (EventHandler)Delegate.Combine(eventHandler2, A_0);
				eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.ᜂ, eventHandler3, eventHandler2);
				goto IL_0054;
			}
		}
	}

	// Token: 0x060055A4 RID: 21924 RVA: 0x0036B7EC File Offset: 0x0036A7EC
	public void ᜁ(EventHandler A_0)
	{
		for (;;)
		{
			EventHandler eventHandler = this.ᜂ;
			if (true)
			{
			}
			int num = 2;
			for (;;)
			{
				EventHandler eventHandler2;
				switch (num)
				{
				case 0:
					if (eventHandler != eventHandler2)
					{
						goto IL_0037;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0054;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				case 1:
					return;
				case 2:
					goto IL_0037;
				}
				break;
				IL_0054:
				num = 0;
				continue;
				IL_0037:
				eventHandler2 = eventHandler;
				EventHandler eventHandler3 = (EventHandler)Delegate.Remove(eventHandler2, A_0);
				eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.ᜂ, eventHandler3, eventHandler2);
				goto IL_0054;
			}
		}
	}

	// Token: 0x060055A5 RID: 21925 RVA: 0x0036B884 File Offset: 0x0036A884
	private void ᜀ(object A_0, EventArgs A_1)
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
		this.BeginUpdate();
		this.ᜀ.ᜀ(this.ᜁ.ᜂ());
		this.EndUpdate();
	}

	// Token: 0x060055A6 RID: 21926 RVA: 0x0036B8E4 File Offset: 0x0036A8E4
	private void ᜀ()
	{
		XlsShapeFill xlsShapeFill;
		for (;;)
		{
			XlsWorkbook xlsWorkbook = this.ᜀ.ᜎ();
			xlsShapeFill = (XlsShapeFill)this.ᜀ.ᝐ();
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					for (;;)
					{
						if (true)
						{
						}
						xlsShapeFill = new XlsShapeFill(xlsWorkbook.AppImplementation, this.ᜀ);
						xlsShapeFill.FillType = ShapeFillType.Gradient;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0087;
						}
					}
					IL_0087:
					if (false)
					{
					}
					num = 1;
					continue;
				case 1:
					goto IL_0098;
				case 2:
					if (xlsShapeFill == null)
					{
						num = 0;
						continue;
					}
					goto IL_009A;
				}
				break;
			}
		}
		IL_0098:
		IL_009A:
		this.ᜁ = new sprᩐ(xlsShapeFill);
		this.ᜁ.ᜀ(new EventHandler(this.ᜀ));
		this.BeginUpdate();
		this.ᜀ.ᜀ(this.ᜁ.ᜂ());
		this.EndUpdate();
	}

	// Token: 0x060055A7 RID: 21927 RVA: 0x0036B9D0 File Offset: 0x0036A9D0
	public spr\u192F ᜉ()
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

	// Token: 0x060055A8 RID: 21928 RVA: 0x0036BA14 File Offset: 0x0036AA14
	public virtual void ᜆ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_007A;
			case 2:
				for (;;)
				{
					this.ᜀ = (spr\u192F)this.ᜉ().\u1758();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_005A;
					}
				}
				IL_005A:
				if (false)
				{
				}
				if (true)
				{
				}
				num = 0;
				continue;
			}
			if (base.BeginCallsCount != 0)
			{
				break;
			}
			num = 2;
		}
		IL_007A:
		base.BeginUpdate();
	}

	// Token: 0x060055A9 RID: 21929 RVA: 0x0036BAA4 File Offset: 0x0036AAA4
	public virtual void ᜃ()
	{
		for (;;)
		{
			base.EndUpdate();
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜂ != null)
					{
						goto IL_00A3;
					}
					return;
				case 1:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A3;
					default:
					{
						if (false)
						{
						}
						XlsWorkbook xlsWorkbook = this.ᜀ.ᜎ();
						xlsWorkbook.SetChanged();
						num = 0;
						continue;
					}
					}
					break;
				case 2:
					return;
				case 3:
					if (base.BeginCallsCount == 0)
					{
						num = 1;
						continue;
					}
					return;
				case 4:
					this.ᜂ(this, EventArgs.Empty);
					num = 2;
					continue;
				}
				break;
				IL_00A3:
				num = 4;
			}
		}
	}

	// Token: 0x04002914 RID: 10516
	private spr\u192F ᜀ;

	// Token: 0x04002915 RID: 10517
	private sprᩐ ᜁ;

	// Token: 0x04002916 RID: 10518
	private EventHandler ᜂ;
}
