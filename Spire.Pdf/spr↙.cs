using System;
using System.Collections;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x020008CE RID: 2254
internal class spr\u2199 : sprᲾ
{
	// Token: 0x060045AE RID: 17838 RVA: 0x0037C0B8 File Offset: 0x0037B0B8
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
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
				for (;;)
				{
					sprᝆ sprᝆ = new sprᝆ();
					int num = 0;
					for (;;)
					{
						if (true)
						{
						}
						switch (num)
						{
						case 0:
							if (sprᝆ.ᜁ(A_0))
							{
								num = 2;
								continue;
							}
							goto IL_0084;
						case 1:
							goto IL_007F;
						case 2:
							sprᝆ.ᜉ(A_0);
							this.ᜀ.Add(sprᝆ);
							num = 1;
							continue;
						}
						break;
					}
				}
				break;
			}
			IL_007F:;
		}
		IL_0084:
		this.ᜁ.ᜉ(A_0);
	}

	// Token: 0x060045AF RID: 17839 RVA: 0x0037C158 File Offset: 0x0037B158
	protected override void ᜀ(BinaryWriter A_0)
	{
		int num = 15;
		int num2 = 1;
		for (;;)
		{
			IEnumerator enumerator;
			switch (num2)
			{
			case 0:
				try
				{
					num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00AA;
						case 2:
							num2 = 0;
							continue;
						case 3:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 2;
								continue;
							}
							sprᝆ sprᝆ = (sprᝆ)enumerator.Current;
							sprᝆ.ᜉ(A_0);
							num2 = 1;
							continue;
						}
						}
						IL_0088:
						num2 = 3;
						continue;
						goto IL_0088;
					}
					IL_00AA:
					goto IL_0146;
				}
				finally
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
						for (;;)
						{
							IDisposable disposable = enumerator as IDisposable;
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									disposable.Dispose();
									num2 = 1;
									continue;
								case 1:
									goto IL_0109;
								case 2:
									if (disposable != null)
									{
										num2 = 0;
										continue;
									}
									goto IL_010B;
								}
								break;
							}
						}
						break;
					}
					IL_0109:
					IL_010B:;
				}
				goto IL_010C;
			case 2:
				goto IL_0040;
			}
			if (true)
			{
			}
			if (this.ᜁ == null)
			{
				num2 = 2;
				continue;
			}
			IL_010C:
			enumerator = this.ᜀ.GetEnumerator();
			num2 = 0;
		}
		IL_0040:
		throw new Exception(PdfNamedAction.b("ꪌﾎ\uf290\uf792\ue194낖릘\ue89a\ue99c\ued9e풠삢톤튦\udba8캪趬욮슰鎲\udbb4\ud8b6춸鮺쮼\udebe귀ꫂꇄ", num));
		IL_0146:
		this.ᜁ.ᜉ(A_0);
	}

	// Token: 0x060045B0 RID: 17840 RVA: 0x0037C2C8 File Offset: 0x0037B2C8
	public override bool ᜀ(object A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u2199 spr_u = A_0 as spr\u2199;
				int num = 17;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						int num2;
						if (num2 >= this.ᜁ.ᜁ().ᜂ().Count)
						{
							num = 16;
							continue;
						}
						sprṕ sprṕ = (sprṕ)this.ᜁ.ᜁ().ᜂ()[num2];
						sprṕ sprṕ2 = (sprṕ)spr_u.ᜁ.ᜁ().ᜂ()[num2];
						num = 12;
						continue;
					}
					case 1:
						goto IL_0234;
					case 2:
						return false;
					case 3:
						return false;
					case 4:
						return false;
					case 5:
						return false;
					case 6:
					{
						if (this.ᜁ.ᜁ().ᜂ().Count != spr_u.ᜁ.ᜁ().ᜂ().Count)
						{
							num = 4;
							continue;
						}
						int num2 = 0;
						num = 7;
						continue;
					}
					case 7:
						goto IL_0234;
					case 8:
						return false;
					case 9:
						return false;
					case 10:
						if (this.ᜀ.Count != spr_u.ᜀ.Count)
						{
							num = 19;
							continue;
						}
						num = 11;
						continue;
					case 11:
						if (this.ᜁ.ᜀ() != spr_u.ᜁ.ᜀ())
						{
							num = 2;
							continue;
						}
						if (true)
						{
						}
						num = 14;
						continue;
					case 12:
					{
						sprṕ sprṕ;
						sprṕ sprṕ2;
						if (sprṕ.ᜁ().ᜁ() != sprṕ2.ᜁ().ᜁ())
						{
							num = 13;
							continue;
						}
						num = 15;
						continue;
					}
					case 13:
						return false;
					case 14:
						if (this.ᜁ.ᜁ().ᜁ().Count != spr_u.ᜁ.ᜁ().ᜁ().Count)
						{
							num = 3;
							continue;
						}
						num = 18;
						continue;
					case 15:
					{
						sprṕ sprṕ;
						sprṕ sprṕ2;
						if (sprṕ.ᜀ().GetType() != sprṕ2.ᜀ().GetType())
						{
							num = 8;
							continue;
						}
						int num2;
						num2++;
						num = 1;
						continue;
					}
					case 16:
						return true;
					case 17:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return false;
						default:
							if (false)
							{
							}
							if (spr_u == null)
							{
								num = 9;
								continue;
							}
							num = 10;
							continue;
						}
						break;
					case 18:
						if (this.ᜁ.ᜁ().ᜃ() != spr_u.ᜁ.ᜁ().ᜃ())
						{
							num = 5;
							continue;
						}
						num = 6;
						continue;
					case 19:
						return false;
					}
					break;
					IL_0234:
					num = 0;
				}
			}
			return false;
		}
	}

	// Token: 0x04003267 RID: 12903
	internal new readonly ArrayList ᜀ = new ArrayList();

	// Token: 0x04003268 RID: 12904
	internal spr\u25A5 ᜁ = new spr\u25A5();
}
