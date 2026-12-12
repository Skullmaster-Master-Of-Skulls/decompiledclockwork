using System;
using System.Collections;
using System.IO;

// Token: 0x020006C6 RID: 1734
internal class sprḖ : sprᲾ
{
	// Token: 0x06003338 RID: 13112 RVA: 0x002A4ABC File Offset: 0x002A3ABC
	public ArrayList ᜀ()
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

	// Token: 0x06003339 RID: 13113 RVA: 0x002A4B00 File Offset: 0x002A3B00
	public void ᜀ(ArrayList A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x0600333A RID: 13114 RVA: 0x002A4B44 File Offset: 0x002A3B44
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			IL_0034:
			int num = sprῖ.ᜁ(A_0);
			long num2 = A_0.BaseStream.Position + (long)num;
			int num3 = 3;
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
					switch (num3)
					{
					case 0:
					{
						if (A_0.BaseStream.Position >= num2)
						{
							goto IL_0074;
						}
						if (true)
						{
						}
						spr\u2279 spr_u = new spr\u2279();
						spr_u.ᜉ(A_0);
						this.ᜀ().Add(spr_u);
						num3 = 1;
						continue;
					}
					case 1:
						goto IL_0054;
					case 2:
						return;
					case 3:
						goto IL_0054;
					}
					goto IL_0034;
					IL_0054:
					num3 = 0;
					continue;
				}
				IL_0074:
				num3 = 2;
			}
		}
	}

	// Token: 0x0600333B RID: 13115 RVA: 0x002A4C00 File Offset: 0x002A3C00
	protected override void ᜀ(BinaryWriter A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 0;
			IEnumerator enumerator = this.ᜀ().GetEnumerator();
			try
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_015D;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 2:
						goto IL_0188;
					case 3:
						goto IL_015D;
					case 4:
					{
						if (!enumerator.MoveNext())
						{
							num2 = 3;
							continue;
						}
						spr\u2279 spr_u = (spr\u2279)enumerator.Current;
						num += (int)spr_u.ᜁ();
						num2 = 0;
						continue;
					}
					}
					IL_0143:
					num2 = 4;
					continue;
					goto IL_0143;
					IL_015D:
					num2 = 2;
				}
				IL_0188:
				goto IL_00DC;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (disposable != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_01DC;
						case 1:
							goto IL_01DA;
						case 2:
							if (true)
							{
							}
							disposable.Dispose();
							num2 = 1;
							continue;
						}
						break;
					}
				}
				IL_01DA:
				IL_01DC:;
			}
			return;
			for (;;)
			{
				IL_00DC:
				sprῖ.ᜀ(A_0, num);
				IEnumerator enumerator2 = this.ᜀ().GetEnumerator();
				try
				{
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 2:
						{
							if (!enumerator2.MoveNext())
							{
								num2 = 4;
								continue;
							}
							spr\u2279 spr_u2 = (spr\u2279)enumerator2.Current;
							spr_u2.ᜉ(A_0);
							num2 = 0;
							continue;
						}
						case 3:
							goto IL_008E;
						case 4:
							num2 = 3;
							continue;
						}
						IL_0049:
						num2 = 2;
						continue;
						goto IL_0049;
					}
					IL_008E:
					break;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable2 = enumerator2 as IDisposable;
						int num2 = 0;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								if (disposable2 != null)
								{
									num2 = 2;
									continue;
								}
								goto IL_00DB;
							case 1:
								goto IL_00D9;
							case 2:
								disposable2.Dispose();
								num2 = 1;
								continue;
							}
							break;
						}
					}
					IL_00D9:
					IL_00DB:;
				}
			}
			return;
		}
		}
	}

	// Token: 0x0600333C RID: 13116 RVA: 0x002A4E08 File Offset: 0x002A3E08
	public override bool ᜀ(object A_0)
	{
		for (;;)
		{
			IL_0056:
			sprḖ sprḖ = A_0 as sprḖ;
			int num = 4;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0056;
				}
				if (false)
				{
				}
				switch (num)
				{
				case 0:
					return false;
				case 1:
					goto IL_0070;
				case 2:
					goto IL_00E6;
				case 3:
				{
					int num2;
					if (!this.ᜀ()[num2].Equals(sprḖ.ᜀ()[num2]))
					{
						num = 6;
						continue;
					}
					num2++;
					num = 2;
					continue;
				}
				case 4:
					if (sprḖ == null)
					{
						num = 1;
						continue;
					}
					num = 5;
					continue;
				case 5:
				{
					if (this.ᜀ().Count != sprḖ.ᜀ().Count)
					{
						num = 0;
						continue;
					}
					int num2 = 0;
					num = 9;
					continue;
				}
				case 6:
					return false;
				case 7:
				{
					int num2;
					if (num2 >= this.ᜀ().Count)
					{
						num = 8;
						continue;
					}
					num = 3;
					continue;
				}
				case 8:
					return true;
				case 9:
					goto IL_00E6;
				}
				break;
				IL_00E6:
				num = 7;
			}
		}
		IL_0070:
		if (true)
		{
		}
		return false;
	}

	// Token: 0x04002840 RID: 10304
	private new ArrayList ᜀ = new ArrayList();
}
