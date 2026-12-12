using System;
using System.Collections;
using System.IO;

// Token: 0x02000A9B RID: 2715
internal class spr\u23AE : sprᲾ
{
	// Token: 0x06005505 RID: 21765 RVA: 0x00448A38 File Offset: 0x00447A38
	internal ArrayList ᜂ()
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

	// Token: 0x06005506 RID: 21766 RVA: 0x00448A7C File Offset: 0x00447A7C
	internal int ᜀ()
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

	// Token: 0x06005507 RID: 21767 RVA: 0x00448AC0 File Offset: 0x00447AC0
	internal void ᜁ(int A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x06005508 RID: 21768 RVA: 0x00448B04 File Offset: 0x00447B04
	internal int ᜃ()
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
		return this.ᜃ;
	}

	// Token: 0x06005509 RID: 21769 RVA: 0x00448B48 File Offset: 0x00447B48
	internal void ᜀ(int A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x0600550A RID: 21770 RVA: 0x00448B8C File Offset: 0x00447B8C
	protected override void ᜀ(BinaryReader A_0)
	{
		for (;;)
		{
			IL_003E:
			if (true)
			{
			}
			long num = A_0.BaseStream.Position + (long)this.ᜃ();
			this.ᜁ(sprῖ.ᜁ(A_0));
			int num2 = 3;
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
					switch (num2)
					{
					case 0:
						goto IL_0070;
					case 1:
						return;
					case 2:
					{
						if (A_0.BaseStream.Position >= num)
						{
							num2 = 1;
							continue;
						}
						spr\u2279 spr_u = new spr\u2279();
						spr_u.ᜉ(A_0);
						this.ᜂ().Add(spr_u);
						num2 = 0;
						continue;
					}
					case 3:
						goto IL_0070;
					}
					goto IL_003E;
				}
				IL_0070:
				num2 = 2;
			}
		}
	}

	// Token: 0x0600550B RID: 21771 RVA: 0x00448C54 File Offset: 0x00447C54
	protected override void ᜀ(BinaryWriter A_0)
	{
		int num = 1;
		for (;;)
		{
			if (true)
			{
			}
			IEnumerator enumerator;
			switch (num)
			{
			case 0:
				try
				{
					num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 1;
							continue;
						case 1:
							goto IL_00CB;
						case 4:
						{
							if (!enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							spr\u2279 spr_u = (spr\u2279)enumerator.Current;
							spr_u.ᜉ(A_0);
							num = 2;
							continue;
						}
						}
						IL_00A9:
						num = 4;
						continue;
						goto IL_00A9;
					}
					IL_00CB:
					return;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_010B;
							case 1:
								if (disposable != null)
								{
									num = 2;
									continue;
								}
								goto IL_010D;
							case 2:
								disposable.Dispose();
								num = 0;
								continue;
							}
							break;
						}
					}
					IL_010B:
					IL_010D:;
				}
				goto IL_010E;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0061;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				goto IL_010E;
			case 3:
				goto IL_0061;
			}
			if (!this.ᜁ)
			{
				num = 3;
				continue;
			}
			goto IL_010E;
			IL_0061:
			sprῖ.ᜀ(A_0, this.ᜀ());
			num = 2;
			continue;
			IL_010E:
			enumerator = this.ᜂ().GetEnumerator();
			num = 0;
		}
	}

	// Token: 0x0600550C RID: 21772 RVA: 0x00448DB4 File Offset: 0x00447DB4
	public override bool ᜀ(object A_0)
	{
		for (;;)
		{
			spr\u23AE spr_u23AE = A_0 as spr\u23AE;
			int num = 0;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					if (spr_u23AE == null)
					{
						num = 3;
						continue;
					}
					num = 1;
					continue;
				case 1:
					if (this.ᜀ() != spr_u23AE.ᜀ())
					{
						num = 12;
						continue;
					}
					num = 4;
					continue;
				case 2:
					return false;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_014E;
					default:
						goto IL_007A;
					}
					break;
				case 4:
					if (this.ᜃ() != spr_u23AE.ᜃ())
					{
						num = 13;
						continue;
					}
					num = 6;
					continue;
				case 5:
					return false;
				case 6:
					goto IL_014E;
				case 7:
					return true;
				case 8:
					if (num2 >= this.ᜂ().Count)
					{
						num = 7;
						continue;
					}
					num = 11;
					continue;
				case 9:
					if (true)
					{
					}
					goto IL_0114;
				case 10:
					goto IL_0114;
				case 11:
					if (!this.ᜂ()[num2].Equals(spr_u23AE.ᜂ()[num2]))
					{
						num = 5;
						continue;
					}
					num2++;
					num = 10;
					continue;
				case 12:
					return false;
				case 13:
					return false;
				}
				break;
				IL_014E:
				if (this.ᜂ().Count != spr_u23AE.ᜂ().Count)
				{
					num = 2;
					continue;
				}
				num2 = 0;
				num = 9;
				continue;
				IL_0114:
				num = 8;
			}
		}
		IL_007A:
		if (false)
		{
		}
		return false;
	}

	// Token: 0x0600550D RID: 21773 RVA: 0x00448F60 File Offset: 0x00447F60
	internal void ᜁ()
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜀ(2);
			IEnumerator enumerator = this.ᜂ().GetEnumerator();
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 1;
						continue;
					case 1:
						goto IL_00B4;
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						spr\u2279 spr_u = (spr\u2279)enumerator.Current;
						this.ᜀ(this.ᜃ() + (int)spr_u.ᜁ());
						num = 2;
						continue;
					}
					}
					IL_0092:
					num = 3;
					continue;
					goto IL_0092;
				}
				IL_00B4:;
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
							goto IL_00F6;
						case 1:
							goto IL_00F4;
						case 2:
							disposable.Dispose();
							num = 1;
							continue;
						}
						break;
					}
				}
				IL_00F4:
				IL_00F6:;
			}
			break;
		}
		}
	}

	// Token: 0x04003CE9 RID: 15593
	private new ArrayList ᜀ = new ArrayList();

	// Token: 0x04003CEA RID: 15594
	internal bool ᜁ;

	// Token: 0x04003CEB RID: 15595
	private int ᜂ;

	// Token: 0x04003CEC RID: 15596
	private int ᜃ;
}
