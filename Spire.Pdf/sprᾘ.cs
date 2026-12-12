using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.SimpleTypes;

// Token: 0x020004F0 RID: 1264
internal class spr\u1F98 : spr\u2289
{
	// Token: 0x060021C1 RID: 8641 RVA: 0x001A0438 File Offset: 0x0019F438
	public spr\u1F98(spr\u1D9D A_0)
		: base(A_0)
	{
		this.ᜀ = (spr\u2395)A_0;
	}

	// Token: 0x060021C2 RID: 8642 RVA: 0x001A0458 File Offset: 0x0019F458
	private bool ᜄ()
	{
		for (;;)
		{
			ScatterStyle scatterStyle = this.ᜀ.ᜂ();
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					switch (scatterStyle)
					{
					case ScatterStyle.Line:
					case ScatterStyle.LineMarker:
					case ScatterStyle.Smooth:
					case ScatterStyle.SmoothMarker:
						return true;
					case ScatterStyle.Marker:
					case ScatterStyle.None:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_0078;
						}
						break;
					default:
						num = 0;
						continue;
					}
					break;
				case 2:
					return true;
				}
				break;
			}
		}
		IL_0078:
		if (false)
		{
		}
		return false;
	}

	// Token: 0x060021C3 RID: 8643 RVA: 0x001A04F4 File Offset: 0x0019F4F4
	private bool ᜁ()
	{
		for (;;)
		{
			ScatterStyle scatterStyle = this.ᜀ.ᜂ();
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return false;
				case 1:
					switch (scatterStyle)
					{
					case ScatterStyle.Line:
					case ScatterStyle.None:
					case ScatterStyle.Smooth:
						return false;
					case ScatterStyle.LineMarker:
					case ScatterStyle.Marker:
					case ScatterStyle.SmoothMarker:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_0078;
						}
						break;
					default:
						num = 2;
						continue;
					}
					break;
				case 2:
					num = 0;
					continue;
				}
				break;
			}
		}
		IL_0078:
		if (false)
		{
		}
		return true;
	}

	// Token: 0x060021C4 RID: 8644 RVA: 0x001A0590 File Offset: 0x0019F590
	private bool ᜀ()
	{
		for (;;)
		{
			ScatterStyle scatterStyle = this.ᜀ.ᜂ();
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					num = 1;
					continue;
				case 1:
					return false;
				case 2:
					switch (scatterStyle)
					{
					case ScatterStyle.Line:
					case ScatterStyle.LineMarker:
					case ScatterStyle.Marker:
					case ScatterStyle.None:
						return false;
					case ScatterStyle.Smooth:
					case ScatterStyle.SmoothMarker:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_0070;
						}
						break;
					default:
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_0070:
		if (false)
		{
		}
		return true;
	}

	// Token: 0x060021C5 RID: 8645 RVA: 0x001A062C File Offset: 0x0019F62C
	internal override void ᜀ(sprṆ A_0, sprᝨ A_1)
	{
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = this.ᜀ.ᜎ().GetEnumerator();
			try
			{
				int num = 1;
				for (;;)
				{
					spr\u1F8A spr_u1F8A;
					PointF[] array;
					switch (num)
					{
					case 2:
						goto IL_00EA;
					case 3:
						num = 8;
						continue;
					case 4:
						if (this.ᜄ())
						{
							num = 9;
							continue;
						}
						goto IL_0127;
					case 5:
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
						}
						spr_u1F8A = (spr\u1F8A)enumerator.Current;
						base.ᜅ().ᜀ(A_0, A_1);
						array = A_0.ᜀ(spr_u1F8A);
						num = 4;
						continue;
					case 6:
						sprί.ᜀ(array, A_1, spr_u1F8A);
						num = 2;
						continue;
					case 7:
						if (this.ᜁ())
						{
							num = 6;
							continue;
						}
						goto IL_00EA;
					case 8:
						goto IL_0155;
					case 9:
						sprί.ᜁ(array, A_1, spr_u1F8A, false, this.ᜀ());
						num = 10;
						continue;
					case 10:
						goto IL_0127;
					}
					IL_0088:
					num = 5;
					continue;
					goto IL_0088;
					IL_00EA:
					spr\u2413[] array2 = spr\u2413.ᜀ(spr_u1F8A, this.ᜀ, A_1, array);
					base.ᜀ(array2);
					num = 0;
					continue;
					IL_0127:
					num = 7;
				}
				IL_0155:;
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
								num = 2;
								continue;
							}
							goto IL_01BA;
						case 1:
							goto IL_01B8;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								disposable.Dispose();
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				IL_01B8:
				IL_01BA:;
			}
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x060021C6 RID: 8646 RVA: 0x001A0818 File Offset: 0x0019F818
	protected override void ᜀ(spr\u1D51 A_0, sprᝨ A_1)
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
		sprί.ᜁ(this.ᜀ, this.ᜁ(), A_0, A_1);
	}

	// Token: 0x060021C7 RID: 8647 RVA: 0x001A0868 File Offset: 0x0019F868
	protected override void ᜁ(spr\u1D51 A_0, sprᝨ A_1)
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
		sprί.ᜀ(this.ᜀ, this.ᜁ(), A_0, A_1);
	}

	// Token: 0x04001CF5 RID: 7413
	private new readonly spr\u2395 ᜀ;
}
