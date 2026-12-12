using System;
using System.IO;
using System.Text;

// Token: 0x020006BD RID: 1725
internal class spr\u224F : BinaryWriter
{
	// Token: 0x060032F5 RID: 13045 RVA: 0x002A1950 File Offset: 0x002A0950
	public spr\u224F(Stream A_0)
		: base(A_0)
	{
	}

	// Token: 0x060032F6 RID: 13046 RVA: 0x002A1964 File Offset: 0x002A0964
	public spr\u224F(Stream A_0, Encoding A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x060032F7 RID: 13047 RVA: 0x002A197C File Offset: 0x002A097C
	public spr\u224F(Stream A_0, Encoding A_1, bool A_2)
		: base(A_0, A_1)
	{
		this.ᜀ = A_2;
	}

	// Token: 0x060032F8 RID: 13048 RVA: 0x002A1998 File Offset: 0x002A0998
	public spr\u224F(Stream A_0, bool A_1)
		: base(A_0, A_1 ? Encoding.BigEndianUnicode : Encoding.ASCII)
	{
		this.ᜀ = A_1;
	}

	// Token: 0x060032F9 RID: 13049 RVA: 0x002A19C8 File Offset: 0x002A09C8
	public virtual void ᜀ(decimal A_0)
	{
		while (this.ᜀ)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				throw new NotImplementedException();
			}
		}
		base.Write(A_0);
	}

	// Token: 0x060032FA RID: 13050 RVA: 0x002A1A1C File Offset: 0x002A0A1C
	public virtual void ᜀ(double A_0)
	{
		while (this.ᜀ)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (false)
				{
				}
				byte[] bytes = BitConverter.GetBytes(A_0);
				Array.Reverse(bytes);
				base.Write(bytes);
				return;
			}
			}
		}
		base.Write(A_0);
	}

	// Token: 0x060032FB RID: 13051 RVA: 0x002A1A80 File Offset: 0x002A0A80
	public virtual void ᜀ(float A_0)
	{
		while (this.ᜀ)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (false)
				{
				}
				if (true)
				{
				}
				byte[] bytes = BitConverter.GetBytes(A_0);
				Array.Reverse(bytes);
				base.Write(bytes);
				return;
			}
			}
		}
		base.Write(A_0);
	}

	// Token: 0x060032FC RID: 13052 RVA: 0x002A1AE4 File Offset: 0x002A0AE4
	public virtual void ᜀ(int A_0)
	{
		while (this.ᜀ)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (false)
				{
				}
				if (true)
				{
				}
				byte[] bytes = BitConverter.GetBytes(A_0);
				Array.Reverse(bytes);
				base.Write(bytes);
				return;
			}
			}
		}
		base.Write(A_0);
	}

	// Token: 0x060032FD RID: 13053 RVA: 0x002A1B48 File Offset: 0x002A0B48
	public virtual void ᜀ(long A_0)
	{
		while (this.ᜀ)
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
				byte[] bytes = BitConverter.GetBytes(A_0);
				Array.Reverse(bytes);
				base.Write(bytes);
				return;
			}
			}
		}
		base.Write(A_0);
	}

	// Token: 0x060032FE RID: 13054 RVA: 0x002A1BAC File Offset: 0x002A0BAC
	public virtual void ᜀ(short A_0)
	{
		while (this.ᜀ)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (false)
				{
				}
				byte[] bytes = BitConverter.GetBytes(A_0);
				Array.Reverse(bytes);
				base.Write(bytes);
				return;
			}
			}
		}
		base.Write(A_0);
	}

	// Token: 0x060032FF RID: 13055 RVA: 0x002A1C10 File Offset: 0x002A0C10
	public virtual void ᜀ(uint A_0)
	{
		while (this.ᜀ)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (false)
				{
				}
				byte[] bytes = BitConverter.GetBytes(A_0);
				Array.Reverse(bytes);
				base.Write(bytes);
				return;
			}
			}
		}
		base.Write(A_0);
	}

	// Token: 0x06003300 RID: 13056 RVA: 0x002A1C74 File Offset: 0x002A0C74
	public virtual void ᜀ(ulong A_0)
	{
		while (this.ᜀ)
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
				byte[] bytes = BitConverter.GetBytes(A_0);
				Array.Reverse(bytes);
				base.Write(bytes);
				return;
			}
			}
		}
		base.Write(A_0);
	}

	// Token: 0x06003301 RID: 13057 RVA: 0x002A1CD8 File Offset: 0x002A0CD8
	public virtual void ᜀ(ushort A_0)
	{
		while (this.ᜀ)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (false)
				{
				}
				byte[] bytes = BitConverter.GetBytes(A_0);
				Array.Reverse(bytes);
				base.Write(bytes);
				return;
			}
			}
		}
		base.Write(A_0);
	}

	// Token: 0x04002815 RID: 10261
	private bool ᜀ;
}
