using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.SimpleTypes;

// Token: 0x020009EE RID: 2542
internal class sprᦏ : spr\u2289
{
	// Token: 0x06004E30 RID: 20016 RVA: 0x003F2854 File Offset: 0x003F1854
	public sprᦏ(spr\u1D9D A_0)
		: base(A_0)
	{
		this.ᜀ = (spr\u22DF)A_0;
	}

	// Token: 0x06004E31 RID: 20017 RVA: 0x003F2874 File Offset: 0x003F1874
	private bool ᜁ()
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
		return this.ᜀ.ᜁ() == RadarStyle.Marker;
	}

	// Token: 0x06004E32 RID: 20018 RVA: 0x003F28C0 File Offset: 0x003F18C0
	private bool ᜀ()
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
		return this.ᜀ.ᜁ() == RadarStyle.Filled;
	}

	// Token: 0x06004E33 RID: 20019 RVA: 0x003F290C File Offset: 0x003F190C
	internal override void ᜀ(sprṆ A_0, sprᝨ A_1)
	{
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = this.ᜀ.ᜎ().GetEnumerator();
			try
			{
				int num = 3;
				for (;;)
				{
					PointF[] array;
					spr\u1F8A spr_u1F8A;
					switch (num)
					{
					case 0:
						if (this.ᜁ())
						{
							num = 5;
							continue;
						}
						goto IL_0116;
					case 2:
						num = 4;
						continue;
					case 4:
						goto IL_0146;
					case 5:
						sprί.ᜀ(array, A_1, spr_u1F8A);
						num = 6;
						continue;
					case 6:
						goto IL_0116;
					case 7:
					{
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						spr_u1F8A = (spr\u1F8A)enumerator.Current;
						PointF[] array2 = A_0.ᜀ(spr_u1F8A);
						array = new PointF[array2.Length + 1];
						array2.CopyTo(array, 0);
						array[array.Length - 1] = array[0];
						sprί.ᜁ(array, A_1, spr_u1F8A, this.ᜀ(), spr_u1F8A.\u1713());
						num = 0;
						continue;
					}
					}
					IL_00DA:
					num = 7;
					continue;
					goto IL_00DA;
					IL_0116:
					spr\u2413[] array3 = spr\u2413.ᜀ(spr_u1F8A, this.ᜀ, A_1, array);
					base.ᜀ(array3);
					num = 1;
				}
				IL_0146:;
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
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_019A;
							default:
								if (false)
								{
								}
								if (disposable != null)
								{
									num = 1;
									continue;
								}
								goto IL_01AC;
							}
							break;
						case 1:
							goto IL_019A;
						case 2:
							goto IL_01AA;
						}
						break;
						IL_019A:
						disposable.Dispose();
						num = 2;
					}
				}
				IL_01AA:
				IL_01AC:;
			}
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06004E34 RID: 20020 RVA: 0x003F2AEC File Offset: 0x003F1AEC
	protected override void ᜀ(spr\u1D51 A_0, sprᝨ A_1)
	{
		if (!this.ᜀ())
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
				sprί.ᜁ(this.ᜀ, this.ᜁ(), A_0, A_1);
				return;
			}
		}
		base.ᜀ(A_0, A_1);
	}

	// Token: 0x06004E35 RID: 20021 RVA: 0x003F2B50 File Offset: 0x003F1B50
	protected override void ᜁ(spr\u1D51 A_0, sprᝨ A_1)
	{
		if (!this.ᜀ())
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
				sprί.ᜀ(this.ᜀ, this.ᜁ(), A_0, A_1);
				return;
			}
		}
		base.ᜁ(A_0, A_1);
	}

	// Token: 0x0400386C RID: 14444
	private new readonly spr\u22DF ᜀ;
}
