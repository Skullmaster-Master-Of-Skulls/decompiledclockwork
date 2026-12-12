using System;
using System.Collections;
using System.Drawing;

// Token: 0x02000517 RID: 1303
internal class spr\u261E : sprᢿ
{
	// Token: 0x0600235C RID: 9052 RVA: 0x001B4B80 File Offset: 0x001B3B80
	public RectangleF ᜀ()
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
		return new RectangleF(this.ᜀ, this.ᜂ, this.ᜁ - this.ᜀ, this.ᜃ - this.ᜂ);
	}

	// Token: 0x0600235D RID: 9053 RVA: 0x001B4BE8 File Offset: 0x001B3BE8
	public override void ᜀ(spr\u23EB A_0)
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
		this.ᜀ(A_0.ᜑ().X, A_0.ᜑ().Y, A_0.ᜑ().X + A_0.ᜅ().Width, A_0.ᜑ().Y + A_0.ᜅ().Height);
		base.ᜀ(A_0);
	}

	// Token: 0x0600235E RID: 9054 RVA: 0x001B4C88 File Offset: 0x001B3C88
	public override void ᜀ(sprᴎ A_0)
	{
		IEnumerator enumerator = A_0.ᜀ().GetEnumerator();
		try
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_00AD;
				case 2:
				{
					if (!enumerator.MoveNext())
					{
						num = 4;
						continue;
					}
					PointF pointF = (PointF)enumerator.Current;
					this.ᜀ(pointF.X, pointF.Y, pointF.X, pointF.Y);
					num = 3;
					continue;
				}
				case 4:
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
					num = 1;
					continue;
				}
				IL_006C:
				num = 2;
				continue;
				goto IL_006C;
			}
			IL_00AD:;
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
							num = 1;
							continue;
						}
						goto IL_00EF;
					case 1:
						disposable.Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_00ED;
					}
					break;
				}
			}
			IL_00ED:
			IL_00EF:;
		}
		if (true)
		{
		}
		base.ᜀ(A_0);
	}

	// Token: 0x0600235F RID: 9055 RVA: 0x001B4DB0 File Offset: 0x001B3DB0
	public override void ᜀ(spr\u17F0 A_0)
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
		PointF pointF = A_0.ᜀ().ᜂ();
		this.ᜀ(pointF.X, pointF.Y, pointF.X, pointF.Y);
		pointF = A_0.ᜀ().ᜀ();
		this.ᜀ(pointF.X, pointF.Y, pointF.X, pointF.Y);
		pointF = A_0.ᜀ().ᜄ();
		this.ᜀ(pointF.X, pointF.Y, pointF.X, pointF.Y);
		pointF = A_0.ᜀ().ᜃ();
		this.ᜀ(pointF.X, pointF.Y, pointF.X, pointF.Y);
		base.ᜀ(A_0);
	}

	// Token: 0x06002360 RID: 9056 RVA: 0x001B4EB8 File Offset: 0x001B3EB8
	private void ᜀ(float A_0, float A_1, float A_2, float A_3)
	{
		if (!this.ᜄ)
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
				this.ᜀ = A_0;
				this.ᜁ = A_2;
				this.ᜂ = A_1;
				this.ᜃ = A_3;
				this.ᜄ = true;
				return;
			}
		}
		this.ᜀ = Math.Min(this.ᜀ, A_0);
		this.ᜁ = Math.Max(this.ᜁ, A_2);
		this.ᜂ = Math.Min(this.ᜂ, A_1);
		this.ᜃ = Math.Max(this.ᜃ, A_3);
	}

	// Token: 0x04001DE0 RID: 7648
	private new float ᜀ;

	// Token: 0x04001DE1 RID: 7649
	private new float ᜁ;

	// Token: 0x04001DE2 RID: 7650
	private new float ᜂ;

	// Token: 0x04001DE3 RID: 7651
	private float ᜃ;

	// Token: 0x04001DE4 RID: 7652
	private bool ᜄ;
}
