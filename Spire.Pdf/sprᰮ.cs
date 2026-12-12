using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.Renderers;

// Token: 0x02000A57 RID: 2647
internal class spr\u1C2E : sprṆ
{
	// Token: 0x06005209 RID: 21001 RVA: 0x0041E74C File Offset: 0x0041D74C
	internal spr\u1C2E(SizeF A_0, bool A_1)
	{
		this.ᜄ = A_0;
		this.ᜀ = (float)spr\u1AD4.ᜈ(10.0);
		this.ᜀ(A_1);
	}

	// Token: 0x0600520A RID: 21002 RVA: 0x0041E784 File Offset: 0x0041D784
	internal float ᜃ()
	{
		while (this.ᜁ() > this.ᜀ())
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
				return this.ᜀ() / 2f;
			}
		}
		if (true)
		{
		}
		return this.ᜁ() / 2f;
	}

	// Token: 0x0600520B RID: 21003 RVA: 0x0041E7E8 File Offset: 0x0041D7E8
	private float ᜁ()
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
		return this.ᜄ.Width - (this.ᜂ + this.ᜃ);
	}

	// Token: 0x0600520C RID: 21004 RVA: 0x0041E83C File Offset: 0x0041D83C
	private float ᜀ()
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
		return this.ᜄ.Height - (this.ᜅ + this.ᜁ);
	}

	// Token: 0x0600520D RID: 21005 RVA: 0x0041E890 File Offset: 0x0041D890
	public PointF ᜀ(float A_0, float A_1)
	{
		int num = 10;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		throw new NotSupportedException(PdfNamedAction.b("\ud887\ue589\ue58b\ue08d\ue48f늑ﶓ\ue595뢗\uf499\uf39b\uea9d肟톡톣횥\ud8a7얩\udeab\udaad햯횱钳킵ힷ좹鲻쪽\ua8bfꯁ럃\ue6c5볇돉볋ꯍﻏ", num));
	}

	// Token: 0x0600520E RID: 21006 RVA: 0x0041E8E8 File Offset: 0x0041D8E8
	public PointF[] ᜀ(spr\u1F8A A_0)
	{
		int num = 1;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		throw new NotSupportedException(PdfNamedAction.b("⽾\uee80\uea82\ueb84\uf386ꦈ\ue28aﺌ꾎ﾐﲒ\ue194랖\uea98\uee9a\ued9c\uef9e캠톢톤슦춨讪쮬삮쎰鎲솴\udfb6킸좺鶼쮾룀돂ꃄ\ue9c6", num));
	}

	// Token: 0x0600520F RID: 21007 RVA: 0x0041E940 File Offset: 0x0041D940
	public PointF ᜋ()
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
		return new PointF(this.ᜁ() / 2f + this.ᜂ, this.ᜀ() / 2f + this.ᜅ);
	}

	// Token: 0x06005210 RID: 21008 RVA: 0x0041E9A8 File Offset: 0x0041D9A8
	public void ᜀ(float A_0, float A_1, float A_2, float A_3)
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
		this.ᜂ = Math.Max(this.ᜂ, A_0);
		this.ᜃ = Math.Max(this.ᜃ, A_1);
		this.ᜅ = Math.Max(this.ᜅ, A_2);
		this.ᜁ = Math.Max(this.ᜁ, A_3);
	}

	// Token: 0x06005211 RID: 21009 RVA: 0x0041EA2C File Offset: 0x0041DA2C
	public virtual RectangleF ᜍ()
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
		return new RectangleF(0f, 0f, this.ᜄ.Width, this.ᜄ.Height);
	}

	// Token: 0x06005212 RID: 21010 RVA: 0x0041EA8C File Offset: 0x0041DA8C
	public void ᜇ()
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
	}

	// Token: 0x06005213 RID: 21011 RVA: 0x0041EAC8 File Offset: 0x0041DAC8
	public void ᜌ()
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

	// Token: 0x06005214 RID: 21012 RVA: 0x0041EB04 File Offset: 0x0041DB04
	public DmlChartPlaneType ᜈ()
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
		return DmlChartPlaneType.Pie;
	}

	// Token: 0x06005215 RID: 21013 RVA: 0x0041EB40 File Offset: 0x0041DB40
	public float ᜄ()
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

	// Token: 0x06005216 RID: 21014 RVA: 0x0041EB84 File Offset: 0x0041DB84
	public float ᜅ()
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

	// Token: 0x06005217 RID: 21015 RVA: 0x0041EBC8 File Offset: 0x0041DBC8
	public float ᜆ()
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

	// Token: 0x06005218 RID: 21016 RVA: 0x0041EC0C File Offset: 0x0041DC0C
	public float ᜂ()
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

	// Token: 0x06005219 RID: 21017 RVA: 0x0041EC50 File Offset: 0x0041DC50
	private void ᜀ(bool A_0)
	{
		int num = 7;
		float num2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜀ(this.ᜀ, this.ᜀ, this.ᜀ, this.ᜀ);
				num = 1;
				continue;
			case 1:
				goto IL_00ED;
			case 2:
				goto IL_0142;
			case 3:
				goto IL_00EB;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0050;
				}
				if (false)
				{
				}
				if (num2 < this.ᜁ())
				{
					num = 2;
					continue;
				}
				num = 6;
				continue;
			case 5:
				this.ᜅ += (this.ᜀ() - num2) / 2f;
				this.ᜁ = this.ᜅ;
				num = 3;
				continue;
			case 6:
				goto IL_0050;
			case 7:
				if (true)
				{
				}
				break;
			}
			if (!A_0)
			{
				num = 0;
				continue;
			}
			goto IL_00ED;
			IL_0050:
			if (num2 < this.ᜀ())
			{
				num = 5;
				continue;
			}
			break;
			IL_00ED:
			num2 = this.ᜃ() * 2f;
			num = 4;
		}
		IL_00EB:
		return;
		IL_0142:
		this.ᜂ += (this.ᜁ() - num2) / 2f;
		this.ᜃ = this.ᜂ;
	}

	// Token: 0x04003AF9 RID: 15097
	private readonly float ᜀ;

	// Token: 0x04003AFA RID: 15098
	private float ᜁ;

	// Token: 0x04003AFB RID: 15099
	private float ᜂ;

	// Token: 0x04003AFC RID: 15100
	private float ᜃ;

	// Token: 0x04003AFD RID: 15101
	private SizeF ᜄ;

	// Token: 0x04003AFE RID: 15102
	private float ᜅ;
}
