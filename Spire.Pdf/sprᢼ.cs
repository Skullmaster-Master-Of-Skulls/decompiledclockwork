using System;
using System.IO;
using System.Text;

// Token: 0x020006BE RID: 1726
internal class sprᢼ : BinaryReader
{
	// Token: 0x06003302 RID: 13058 RVA: 0x002A1D3C File Offset: 0x002A0D3C
	public sprᢼ(Stream A_0)
		: base(A_0)
	{
	}

	// Token: 0x06003303 RID: 13059 RVA: 0x002A1D50 File Offset: 0x002A0D50
	public sprᢼ(Stream A_0, Encoding A_1)
		: base(A_0, A_1)
	{
	}

	// Token: 0x06003304 RID: 13060 RVA: 0x002A1D68 File Offset: 0x002A0D68
	public sprᢼ(Stream A_0, Encoding A_1, bool A_2)
		: base(A_0, A_1)
	{
		this.ᜀ = A_2;
	}

	// Token: 0x06003305 RID: 13061 RVA: 0x002A1D84 File Offset: 0x002A0D84
	public sprᢼ(Stream A_0, bool A_1)
		: base(A_0, A_1 ? Encoding.BigEndianUnicode : Encoding.ASCII)
	{
		this.ᜀ = A_1;
	}

	// Token: 0x06003306 RID: 13062 RVA: 0x002A1DB4 File Offset: 0x002A0DB4
	public virtual decimal ᜂ()
	{
		for (;;)
		{
			decimal num = base.ReadDecimal();
			if (!this.ᜀ)
			{
				return num;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_002F;
			}
		}
		IL_002F:
		if (true)
		{
		}
		if (false)
		{
		}
		byte[] array = this.ReadBytes(16);
		Array.Reverse(array);
		return new decimal(new int[]
		{
			BitConverter.ToInt32(array, 0),
			BitConverter.ToInt32(array, 4),
			BitConverter.ToInt32(array, 8),
			BitConverter.ToInt32(array, 12)
		});
	}

	// Token: 0x06003307 RID: 13063 RVA: 0x002A1E48 File Offset: 0x002A0E48
	public virtual double ᜄ()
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
				byte[] array = this.ReadBytes(8);
				Array.Reverse(array);
				return BitConverter.ToDouble(array, 0);
			}
			}
		}
		return base.ReadDouble();
	}

	// Token: 0x06003308 RID: 13064 RVA: 0x002A1EAC File Offset: 0x002A0EAC
	public virtual short ᜆ()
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
				byte[] array = this.ReadBytes(2);
				Array.Reverse(array);
				return BitConverter.ToInt16(array, 0);
			}
			}
		}
		return base.ReadInt16();
	}

	// Token: 0x06003309 RID: 13065 RVA: 0x002A1F10 File Offset: 0x002A0F10
	public virtual int ᜅ()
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
				byte[] array = this.ReadBytes(4);
				Array.Reverse(array);
				return BitConverter.ToInt32(array, 0);
			}
			}
		}
		return base.ReadInt32();
	}

	// Token: 0x0600330A RID: 13066 RVA: 0x002A1F74 File Offset: 0x002A0F74
	public virtual long ᜁ()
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
				byte[] array = this.ReadBytes(8);
				Array.Reverse(array);
				return BitConverter.ToInt64(array, 0);
			}
			}
		}
		return base.ReadInt64();
	}

	// Token: 0x0600330B RID: 13067 RVA: 0x002A1FD8 File Offset: 0x002A0FD8
	public virtual float ᜀ()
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
				byte[] array = this.ReadBytes(4);
				Array.Reverse(array);
				return BitConverter.ToSingle(array, 0);
			}
			}
		}
		return base.ReadSingle();
	}

	// Token: 0x0600330C RID: 13068 RVA: 0x002A203C File Offset: 0x002A103C
	public virtual ushort ᜇ()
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
				byte[] array = this.ReadBytes(2);
				Array.Reverse(array);
				return BitConverter.ToUInt16(array, 0);
			}
			}
		}
		return base.ReadUInt16();
	}

	// Token: 0x0600330D RID: 13069 RVA: 0x002A20A0 File Offset: 0x002A10A0
	public virtual uint ᜈ()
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
				byte[] array = this.ReadBytes(4);
				Array.Reverse(array);
				return BitConverter.ToUInt32(array, 0);
			}
			}
		}
		return base.ReadUInt32();
	}

	// Token: 0x0600330E RID: 13070 RVA: 0x002A2104 File Offset: 0x002A1104
	public virtual ulong ᜃ()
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
				byte[] array = this.ReadBytes(8);
				Array.Reverse(array);
				return BitConverter.ToUInt64(array, 0);
			}
			}
		}
		return base.ReadUInt64();
	}

	// Token: 0x04002816 RID: 10262
	private bool ᜀ;
}
