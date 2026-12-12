using System;
using System.Collections;
using System.IO;

// Token: 0x0200075B RID: 1883
internal class spr\u1C35 : BinaryReader
{
	// Token: 0x060038FC RID: 14588 RVA: 0x002E60A8 File Offset: 0x002E50A8
	public spr\u1C35(Stream A_0)
		: base(A_0)
	{
		this.ᜀ = new Hashtable();
	}

	// Token: 0x060038FD RID: 14589 RVA: 0x002E60C8 File Offset: 0x002E50C8
	public sprᲾ ᜀ(Type A_0)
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
		return (sprᲾ)this.ᜀ[A_0];
	}

	// Token: 0x060038FE RID: 14590 RVA: 0x002E6114 File Offset: 0x002E5114
	public void ᜀ(sprᲾ A_0)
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
		this.ᜀ[A_0.GetType()] = A_0;
	}

	// Token: 0x060038FF RID: 14591 RVA: 0x002E6164 File Offset: 0x002E5164
	public void ᜀ(sprᣩ A_0, Stream A_1)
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
			switch (0)
			{
			default:
			{
				BinaryWriter binaryWriter = new BinaryWriter(A_1);
				this.BaseStream.Position = 0L;
				binaryWriter.Write(this.ReadBytes((int)this.BaseStream.Length));
				IEnumerator enumerator = this.ᜀ.Values.GetEnumerator();
				try
				{
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 1;
							continue;
						case 1:
							goto IL_0103;
						case 3:
						{
							if (!enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							sprᲾ sprᲾ = (sprᲾ)enumerator.Current;
							long position = binaryWriter.BaseStream.Position;
							sprᲾ.ᜉ(binaryWriter);
							this.ᜀ(A_0, sprᲾ, position, binaryWriter.BaseStream.Position - position);
							num = 4;
							continue;
						}
						}
						IL_00DB:
						num = 3;
						continue;
						goto IL_00DB;
					}
					IL_0103:;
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
								goto IL_0154;
							case 1:
								disposable.Dispose();
								num = 2;
								continue;
							case 2:
								goto IL_014A;
							}
							break;
						}
					}
					IL_014A:
					if (true)
					{
					}
					IL_0154:;
				}
				break;
			}
			}
			break;
		}
	}

	// Token: 0x06003900 RID: 14592 RVA: 0x002E62D8 File Offset: 0x002E52D8
	private void ᜀ(sprᣩ A_0, sprᲾ A_1, long A_2, long A_3)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_004C;
			case 1:
				goto IL_008E;
			case 3:
				A_0.\u1739 = A_2;
				A_0.\u173A = A_3;
				num = 9;
				continue;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009E;
				default:
					if (false)
					{
					}
					if (A_1 is spr\u1DC7)
					{
						if (true)
						{
						}
						num = 10;
						continue;
					}
					num = 5;
					continue;
				}
				break;
			case 5:
				goto IL_009E;
			case 6:
				if (A_1 is spr\u2199)
				{
					num = 7;
					continue;
				}
				num = 4;
				continue;
			case 7:
				goto IL_0147;
			case 8:
				if (A_1 is sprᜮ)
				{
					num = 1;
					continue;
				}
				num = 6;
				continue;
			case 9:
				goto IL_0127;
			case 10:
				goto IL_0108;
			}
			if (A_1 is spr\u1FC5)
			{
				num = 0;
				continue;
			}
			num = 8;
			continue;
			IL_009E:
			if (!(A_1 is spr\u262D))
			{
				return;
			}
			num = 3;
		}
		IL_004C:
		A_0.\u1735 = A_2;
		A_0.\u1736 = A_3;
		return;
		IL_008E:
		A_0.\u1733 = A_2;
		A_0.\u1734 = A_3;
		return;
		IL_0108:
		A_0.ᜧ = A_2;
		A_0.ᜨ = A_3;
		return;
		IL_0127:
		return;
		IL_0147:
		A_0.\u175D = A_2;
	}

	// Token: 0x04002A89 RID: 10889
	private Hashtable ᜀ;
}
