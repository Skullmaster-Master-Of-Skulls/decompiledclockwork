using System;
using System.Runtime.InteropServices;
using Spire.CompoundFile.XLS.Native;

// Token: 0x02000416 RID: 1046
[Guid("0000010e-0000-0000-C000-000000000046")]
[ComVisible(true)]
[ClassInterface(ClassInterfaceType.None)]
[CLSCompliant(false)]
internal class spr\u22E4 : sprᴃ
{
	// Token: 0x06003E9F RID: 16031 RVA: 0x0022B658 File Offset: 0x0022A658
	public uint ᜁ(ref spr\u1FCC A_0, ref spr\u22F7 A_1)
	{
		if (this.ᜀ.Count > 0)
		{
			for (;;)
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
					goto IL_0038;
				}
			}
			IL_0038:
			if (false)
			{
			}
			spr\u17F2 spr_u17F = (spr\u17F2)this.ᜀ[0];
			A_0 = spr_u17F.ᜂ();
			A_1 = spr_u17F.ᜀ();
			return 0U;
		}
		return 2147745892U;
	}

	// Token: 0x06003EA0 RID: 16032 RVA: 0x0022B6D4 File Offset: 0x0022A6D4
	public uint ᜀ(ref spr\u1FCC A_0, ref spr\u22F7 A_1)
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
		return 2147483649U;
	}

	// Token: 0x06003EA1 RID: 16033 RVA: 0x0022B714 File Offset: 0x0022A714
	public uint ᜀ(ref spr\u1FCC A_0)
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
		return 2147483649U;
	}

	// Token: 0x06003EA2 RID: 16034 RVA: 0x0022B754 File Offset: 0x0022A754
	public uint ᜀ(ref spr\u1FCC A_0, ref spr\u1FCC A_1)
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
		return 2147483649U;
	}

	// Token: 0x06003EA3 RID: 16035 RVA: 0x0022B794 File Offset: 0x0022A794
	public uint ᜀ(ref spr\u1FCC A_0, ref spr\u22F7 A_1, int A_2)
	{
		spr\u22F7 spr_u22F;
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_008E:
			Marshal.AddRef(spr_u22F.ᜁ);
			num = 0;
			break;
		default:
			if (false)
			{
			}
			goto IL_005A;
		}
		for (;;)
		{
			IL_0028:
			switch (num)
			{
			case 0:
				goto IL_011F;
			case 1:
				Marshal.Release(A_1.ᜂ);
				if (true)
				{
				}
				num = 7;
				continue;
			case 2:
				num = 5;
				continue;
			case 3:
				goto IL_008E;
			case 4:
				if (A_2 > 0)
				{
					num = 2;
					continue;
				}
				goto IL_0166;
			case 5:
				if (IntPtr.Zero != A_1.ᜁ)
				{
					num = 10;
					continue;
				}
				goto IL_0090;
			case 6:
				if (IntPtr.Zero != spr_u22F.ᜁ)
				{
					num = 3;
					continue;
				}
				goto IL_011F;
			case 7:
				goto IL_011D;
			case 8:
				goto IL_0090;
			case 9:
				if (IntPtr.Zero != A_1.ᜂ)
				{
					num = 1;
					continue;
				}
				goto IL_0166;
			case 10:
				Marshal.Release(A_1.ᜁ);
				num = 8;
				continue;
			}
			goto IL_005A;
			IL_0090:
			num = 9;
			continue;
			IL_011F:
			spr_u22F.ᜂ = IntPtr.Zero;
			num = 4;
		}
		IL_011D:
		IL_0166:
		spr\u1FCC spr_u1FCC;
		this.ᜀ.Add(new spr\u17F2(DATADIR.DATADIR_SET, spr_u22F, spr_u1FCC));
		return 0U;
		IL_005A:
		spr_u1FCC = A_0;
		spr_u22F = A_1;
		num = 6;
		goto IL_0028;
	}

	// Token: 0x06003EA4 RID: 16036 RVA: 0x0022B91C File Offset: 0x0022A91C
	public uint ᜀ(uint A_0, ref spr\u2229 A_1)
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
		A_1 = this.ᜀ;
		return 0U;
	}

	// Token: 0x06003EA5 RID: 16037 RVA: 0x0022B960 File Offset: 0x0022A960
	public uint ᜀ(ref spr\u1FCC A_0, uint A_1, IntPtr A_2, ref uint A_3)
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
		return 2147745795U;
	}

	// Token: 0x06003EA6 RID: 16038 RVA: 0x0022B9A0 File Offset: 0x0022A9A0
	public uint ᜀ(uint A_0)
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
		return 2147745795U;
	}

	// Token: 0x06003EA7 RID: 16039 RVA: 0x0022B9E0 File Offset: 0x0022A9E0
	public uint ᜀ(ref IntPtr A_0)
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
		return 2147745795U;
	}

	// Token: 0x04001AD1 RID: 6865
	private sprᰚ ᜀ = new sprᰚ();
}
