using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.Doc.Structures.ODRAW;

// Token: 0x02000A35 RID: 2613
internal class spr\u2270
{
	// Token: 0x060050C0 RID: 20672 RVA: 0x00411414 File Offset: 0x00410414
	private static void ᜀ(spr\u25A4 A_0, BinaryWriter A_1)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			spr\u2048 spr_u;
			spr\u24FB spr_u24FB;
			sprᨲ sprᨲ;
			for (;;)
			{
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_007E:
					Msobliptype msobliptype;
					switch (msobliptype)
					{
					case Msobliptype.MsoblipJpeg:
						spr_u = new spr᪇();
						spr_u.ᜁ(A_0.ᜅ());
						spr_u.ᜀ(new byte[16]);
						spr_u.ᜂ(null);
						spr_u.ᜈ().ᜀ(1130);
						((spr᪇)spr_u).ᜀ(255);
						num2 = 6;
						break;
					case Msobliptype.MsoblipPng:
						spr_u = new sprṳ();
						spr_u.ᜁ(A_0.ᜅ());
						spr_u.ᜀ(new byte[16]);
						spr_u.ᜂ(null);
						spr_u.ᜈ().ᜀ(1760);
						((sprṳ)spr_u).ᜀ(255);
						num2 = 3;
						break;
					default:
						num2 = 5;
						break;
					}
					break;
				}
				default:
				{
					if (false)
					{
					}
					if (true)
					{
					}
					spr_u24FB = new spr\u24FB();
					sprᨲ = new sprᨲ();
					spr_u = null;
					Msobliptype msobliptype = A_0.ᜂ();
					num2 = 4;
					break;
				}
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (spr_u != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_019B;
					case 1:
						goto IL_0099;
					case 2:
						goto IL_00B7;
					case 3:
						goto IL_0099;
					case 4:
						goto IL_007E;
					case 5:
						num2 = 1;
						continue;
					case 6:
						goto IL_0099;
					}
					break;
					IL_0099:
					num2 = 0;
				}
			}
			IL_00B7:
			sprᨲ.ᜀ(spr_u);
			spr_u24FB.ᜀ().Add(sprᨲ);
			spr_u24FB.ᜉ(A_1);
			return;
			IL_019B:
			throw new Exception(string.Format(PdfNamedAction.b("욎ﲐ\uf292\uf294\uf296릘ﶚ\uf29c\ued9e철슢톤螦튨鮪킬辮\ud8b0삲閴\ud9b6횸쾺鶼첾듀돂뗄\ua8c6믈뿊\ua8ccꯎ", num), A_0.ᜂ()));
		}
		}
	}

	// Token: 0x060050C1 RID: 20673 RVA: 0x004115E0 File Offset: 0x004105E0
	public void ᜀ(spr\u220D A_0)
	{
		for (;;)
		{
			IEnumerator enumerator = this.ᜂ.GetEnumerator();
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_018C;
				case 1:
					goto IL_003A;
				case 2:
					try
					{
						num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
							{
								spr\u25A4 spr_u25A;
								if (spr_u25A.ᜅ() != null)
								{
									num = 6;
									continue;
								}
								break;
							}
							case 1:
								num = 2;
								continue;
							case 2:
								goto IL_0146;
							case 4:
							{
								if (!enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								spr\u25A4 spr_u25A = (spr\u25A4)enumerator.Current;
								num = 0;
								continue;
							}
							case 6:
							{
								spr\u25A4 spr_u25A;
								spr_u25A.ᜀ(A_0.ᜅ().BaseStream.Position);
								spr\u2270.ᜀ(spr_u25A, A_0.ᜅ());
								num = 5;
								continue;
							}
							}
							IL_00CC:
							num = 4;
							continue;
							goto IL_00CC;
						}
						IL_0146:
						goto IL_0062;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable = enumerator as IDisposable;
							num = 0;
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
									goto IL_018B;
								case 1:
									disposable.Dispose();
									num = 2;
									continue;
								case 2:
									goto IL_0189;
								}
								break;
							}
						}
						IL_0189:
						IL_018B:;
					}
					goto IL_018C;
					IL_0062:
					num = 4;
					continue;
				case 3:
					goto IL_01A5;
				case 4:
					if (this.ᜀ == null)
					{
						goto IL_003A;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01A5;
					default:
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				case 5:
					return;
				case 6:
					if (this.ᜁ != null)
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					return;
				}
				break;
				IL_003A:
				num = 6;
				continue;
				IL_018C:
				A_0.ᜀ(this.ᜁ);
				num = 5;
				continue;
				IL_01A5:
				A_0.ᜀ(this.ᜀ);
				num = 1;
			}
		}
	}

	// Token: 0x060050C2 RID: 20674 RVA: 0x004117C8 File Offset: 0x004107C8
	public void ᜁ(spr\u220D A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00A6;
			case 1:
				return;
			case 3:
				if (true)
				{
				}
				A_0.ᜀ().BaseStream.Seek(A_0.ᜈ().ᝫ, SeekOrigin.Begin);
				this.ᜀ = new sprὖ(A_0.ᜈ().ᝬ);
				this.ᜀ.ᜉ(A_0.ᜀ());
				num = 0;
				continue;
			case 4:
				goto IL_00CB;
			case 5:
				if (A_0.ᜈ().ក > 0L)
				{
					num = 4;
					continue;
				}
				return;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00CB:
				A_0.ᜀ().BaseStream.Seek(A_0.ᜈ().\u177F, SeekOrigin.Begin);
				this.ᜁ = new spr\u223B();
				this.ᜁ.ᜉ(A_0.ᜀ());
				num = 1;
				continue;
			default:
				if (false)
				{
				}
				if (A_0.ᜈ().ᝬ > 0L)
				{
					num = 3;
					continue;
				}
				break;
			}
			IL_00A6:
			num = 5;
		}
	}

	// Token: 0x04003A9B RID: 15003
	internal sprὖ ᜀ;

	// Token: 0x04003A9C RID: 15004
	internal spr\u223B ᜁ;

	// Token: 0x04003A9D RID: 15005
	internal ArrayList ᜂ = new ArrayList();
}
