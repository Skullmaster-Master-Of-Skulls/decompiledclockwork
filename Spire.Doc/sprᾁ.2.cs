using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using Spire.CompoundFile.Doc;
using Spire.CompoundFile.Doc.Native;

// Token: 0x02000424 RID: 1060
internal class sprᾁ : IDisposable, spr\u2097
{
	// Token: 0x06003ADD RID: 15069 RVA: 0x0036D500 File Offset: 0x0036C500
	public sprᾁ()
	{
		this.ᜎ.ᜀ = (IntPtr)1L;
		int i = 0;
		int num = 0;
		while (i < sprᾁ.ᜉ / 4)
		{
			Marshal.WriteInt32(this.ᜍ, num, 0);
			i++;
			num += 4;
		}
	}

	// Token: 0x06003ADE RID: 15070 RVA: 0x0036D594 File Offset: 0x0036C594
	public sprᾁ(IntPtr A_0)
		: this()
	{
		this.ᜄ(A_0);
	}

	// Token: 0x06003ADF RID: 15071 RVA: 0x0036D5B0 File Offset: 0x0036C5B0
	internal sprᾁ(spr\u196F A_0, sprᡮ A_1, bool A_2)
		: this()
	{
		this.ᜀ(A_0, A_1, A_2);
	}

	// Token: 0x06003AE0 RID: 15072 RVA: 0x0036D5CC File Offset: 0x0036C5CC
	public int ᜆ()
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
		return this.ᜄ().ToInt32();
	}

	// Token: 0x06003AE1 RID: 15073 RVA: 0x0036D618 File Offset: 0x0036C618
	public void ᜀ(int A_0)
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
		this.ᜂ();
		this.ᜀ(VarEnum.VT_INT);
		this.ᜁ((IntPtr)A_0);
		this.ᜀ(IntPtr.Zero);
	}

	// Token: 0x06003AE2 RID: 15074 RVA: 0x0036D678 File Offset: 0x0036C678
	public int ᜎ()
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
		return this.ᜄ().ToInt32();
	}

	// Token: 0x06003AE3 RID: 15075 RVA: 0x0036D6C4 File Offset: 0x0036C6C4
	public void ᜂ(int A_0)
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
		this.ᜂ();
		this.ᜀ(VarEnum.VT_I4);
		this.ᜁ((IntPtr)A_0);
		this.ᜀ(IntPtr.Zero);
	}

	// Token: 0x06003AE4 RID: 15076 RVA: 0x0036D724 File Offset: 0x0036C724
	public IntPtr ᜈ()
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
		return this.ᜍ;
	}

	// Token: 0x06003AE5 RID: 15077 RVA: 0x0036D768 File Offset: 0x0036C768
	public void ᜄ(IntPtr A_0)
	{
		for (;;)
		{
			for (;;)
			{
				this.ᜂ();
				if (true)
				{
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜍ != A_0)
						{
							num = 1;
							continue;
						}
						goto IL_0064;
					case 1:
						this.ᜍ = A_0;
						this.ᜐ = false;
						num = 2;
						continue;
					case 2:
						goto IL_0062;
					}
					break;
				}
			}
			IL_0064:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			default:
				goto IL_007A;
			}
			IL_0062:
			goto IL_0064;
		}
		IL_007A:
		if (false)
		{
		}
	}

	// Token: 0x06003AE6 RID: 15078 RVA: 0x0036D7F8 File Offset: 0x0036C7F8
	public PIDSI \u1714()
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
		return (PIDSI)(int)this.ᜎ.ᜁ;
	}

	// Token: 0x06003AE7 RID: 15079 RVA: 0x0036D844 File Offset: 0x0036C844
	public void ᜀ(PIDSI A_0)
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
		this.ᜎ.ᜀ = (IntPtr)1L;
		this.ᜎ.ᜁ = (IntPtr)((long)A_0);
	}

	// Token: 0x06003AE8 RID: 15080 RVA: 0x0036D8A4 File Offset: 0x0036C8A4
	public PIDDSI \u1717()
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
		return (PIDDSI)(int)this.ᜎ.ᜁ;
	}

	// Token: 0x06003AE9 RID: 15081 RVA: 0x0036D8F0 File Offset: 0x0036C8F0
	public void ᜀ(PIDDSI A_0)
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
		this.ᜎ.ᜁ = (IntPtr)((long)A_0);
	}

	// Token: 0x06003AEA RID: 15082 RVA: 0x0036D940 File Offset: 0x0036C940
	public global::System.Runtime.InteropServices.ComTypes.FILETIME ᜐ()
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		global::System.Runtime.InteropServices.ComTypes.FILETIME filetime = default(global::System.Runtime.InteropServices.ComTypes.FILETIME);
		long num = Marshal.ReadInt64(this.ᜍ, 8);
		filetime.dwLowDateTime = (int)(num & (long)((ulong)(-1)));
		filetime.dwHighDateTime = (int)((num >> 32) & (long)((ulong)(-1)));
		return filetime;
	}

	// Token: 0x06003AEB RID: 15083 RVA: 0x0036D9AC File Offset: 0x0036C9AC
	public void ᜀ(global::System.Runtime.InteropServices.ComTypes.FILETIME A_0)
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
		this.ᜀ(VarEnum.VT_FILETIME);
		long num = ((long)A_0.dwHighDateTime << 32) + (long)((ulong)A_0.dwLowDateTime);
		Marshal.WriteInt64(this.ᜍ, 8, num);
	}

	// Token: 0x06003AEC RID: 15084 RVA: 0x0036DA14 File Offset: 0x0036CA14
	public bool \u1713()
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
		return this.ᜄ() != IntPtr.Zero;
	}

	// Token: 0x06003AED RID: 15085 RVA: 0x0036DA60 File Offset: 0x0036CA60
	public void ᜀ(bool A_0)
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
		this.ᜀ(VarEnum.VT_BOOL);
		this.ᜁ((IntPtr)(A_0 ? 1 : 0));
		this.ᜀ(IntPtr.Zero);
	}

	// Token: 0x06003AEE RID: 15086 RVA: 0x0036DAC4 File Offset: 0x0036CAC4
	public string ᜏ()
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
		return Marshal.PtrToStringUni(this.ᜄ());
	}

	// Token: 0x06003AEF RID: 15087 RVA: 0x0036DB0C File Offset: 0x0036CB0C
	public void ᜁ(string A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		IntPtr intPtr = Marshal.StringToHGlobalUni(A_0);
		this.ᜀ(VarEnum.VT_LPWSTR);
		this.ᜁ(intPtr);
		this.ᜀ(IntPtr.Zero);
		this.ᜋ.Add(intPtr);
	}

	// Token: 0x06003AF0 RID: 15088 RVA: 0x0036DB74 File Offset: 0x0036CB74
	public DateTime ᜋ()
	{
		DateTime dateTime;
		for (;;)
		{
			for (;;)
			{
				global::System.Runtime.InteropServices.ComTypes.FILETIME filetime = this.ᜐ();
				long num = ((long)filetime.dwHighDateTime << 32) + (long)((ulong)filetime.dwLowDateTime);
				num += 504911232000000000L;
				dateTime = new DateTime(num);
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.\u1714() != PIDSI.EditTime)
						{
							num2 = 2;
							continue;
						}
						goto IL_007C;
					case 1:
						goto IL_007A;
					case 2:
						dateTime = dateTime.ToLocalTime();
						num2 = 1;
						continue;
					}
					break;
				}
			}
			IL_007C:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			default:
				goto IL_0092;
			}
			IL_007A:
			goto IL_007C;
		}
		IL_0092:
		if (true)
		{
		}
		if (false)
		{
		}
		return dateTime;
	}

	// Token: 0x06003AF1 RID: 15089 RVA: 0x0036DC24 File Offset: 0x0036CC24
	public void ᜀ(DateTime A_0)
	{
		for (;;)
		{
			IL_0000:
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					A_0 = A_0.ToUniversalTime();
					num = 2;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						break;
					}
					break;
				case 2:
					goto IL_006F;
				}
				if (this.\u1714() == PIDSI.EditTime)
				{
					goto IL_0071;
				}
				num = 0;
			}
		}
		IL_006F:
		IL_0071:
		ulong num2 = (ulong)(A_0.Ticks - 504911232000000000L);
		this.ᜀ(new global::System.Runtime.InteropServices.ComTypes.FILETIME
		{
			dwHighDateTime = (int)((num2 & 18446744069414584320UL) >> 32),
			dwLowDateTime = (int)(num2 & (ulong)(-1))
		});
	}

	// Token: 0x06003AF2 RID: 15090 RVA: 0x0036DCE8 File Offset: 0x0036CCE8
	public double \u1715()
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
		long num = Marshal.ReadInt64(this.ᜍ, 8);
		return BitConverter.Int64BitsToDouble(num);
	}

	// Token: 0x06003AF3 RID: 15091 RVA: 0x0036DD38 File Offset: 0x0036CD38
	public void ᜀ(double A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜀ(VarEnum.VT_R8);
		long num = BitConverter.DoubleToInt64Bits(A_0);
		Marshal.WriteInt64(this.ᜍ, 8, num);
	}

	// Token: 0x06003AF4 RID: 15092 RVA: 0x0036DD90 File Offset: 0x0036CD90
	public string \u1716()
	{
		if (!(this.ᜎ.ᜀ == (IntPtr)0L))
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				return null;
			}
		}
		IntPtr intPtr = this.ᜎ.ᜁ;
		return Marshal.PtrToStringUni(intPtr);
	}

	// Token: 0x06003AF5 RID: 15093 RVA: 0x0036DDFC File Offset: 0x0036CDFC
	public void ᜂ(string A_0)
	{
		int num = 7;
		if (A_0 != null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ(A_0);
				return;
			}
		}
		throw new ArgumentNullException(ClipboardData.b("\u1b6c\u0e6eᵰٲ\u1074", num));
	}

	// Token: 0x06003AF6 RID: 15094 RVA: 0x0036DE60 File Offset: 0x0036CE60
	public object \u1712()
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return this.ᜀ();
	}

	// Token: 0x06003AF7 RID: 15095 RVA: 0x0036DEA4 File Offset: 0x0036CEA4
	public bool ᜑ()
	{
		if (!(this.ᜎ.ᜀ == (IntPtr)1L))
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				return false;
			}
		}
		return (this.ᜎ.ᜁ.ToInt32() & 16777216) != 0;
	}

	// Token: 0x06003AF8 RID: 15096 RVA: 0x0036DF18 File Offset: 0x0036CF18
	public int \u1718()
	{
		if (this.ᜑ())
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
				return this.ᜎ.ᜁ.ToInt32() - 16777216;
			}
		}
		return this.ᜎ.ᜁ.ToInt32();
	}

	// Token: 0x06003AF9 RID: 15097 RVA: 0x0036DF84 File Offset: 0x0036CF84
	public int ᜇ()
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
		return this.ᜎ.ᜁ.ToInt32();
	}

	// Token: 0x06003AFA RID: 15098 RVA: 0x0036DFD0 File Offset: 0x0036CFD0
	public void ᜁ(int A_0)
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
		this.ᜎ.ᜀ = (IntPtr)1L;
		this.ᜎ.ᜁ = (IntPtr)A_0;
	}

	// Token: 0x06003AFB RID: 15099 RVA: 0x0036E030 File Offset: 0x0036D030
	public string[] ᜌ()
	{
		switch (0)
		{
		default:
		{
			string[] array;
			for (;;)
			{
				int num = this.ᜄ().ToInt32();
				array = new string[num];
				IntPtr intPtr = this.ᜃ();
				int num2 = 0;
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0052;
					case 1:
						goto IL_0052;
					case 2:
						goto IL_0068;
					case 3:
					{
						if (num2 >= num)
						{
							num3 = 2;
							continue;
						}
						IntPtr intPtr2 = Marshal.ReadIntPtr(intPtr, num2 * IntPtr.Size);
						array[num2] = this.ᜃ(intPtr2);
						num2++;
						num3 = 0;
						continue;
					}
					}
					break;
					IL_0052:
					num3 = 3;
				}
			}
			IL_0068:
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
				break;
			}
			return array;
		}
		}
	}

	// Token: 0x06003AFC RID: 15100 RVA: 0x0036E104 File Offset: 0x0036D104
	private string ᜃ(IntPtr A_0)
	{
		int num = 6;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B2;
				default:
				{
					if (false)
					{
					}
					int num3;
					int num4;
					if (num3 != num4)
					{
						if (true)
						{
						}
						num2 = 1;
						continue;
					}
					goto IL_00B2;
				}
				}
				break;
			case 1:
				goto IL_009C;
			case 3:
				goto IL_003E;
			}
			if (A_0 == IntPtr.Zero)
			{
				num2 = 3;
			}
			else
			{
				int num3 = (int)(this.ᜉ() & (VarEnum)255);
				int num4 = 30;
				num2 = 0;
			}
		}
		IL_003E:
		throw new ArgumentNullException(ClipboardData.b("ᱫ\u1a6dɯⅱsѵᅷᑹ᭻", num));
		IL_009C:
		return Marshal.PtrToStringUni(A_0);
		IL_00B2:
		return this.ᜂ(A_0);
	}

	// Token: 0x06003AFD RID: 15101 RVA: 0x0036E1CC File Offset: 0x0036D1CC
	private string ᜂ(IntPtr A_0)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			int num3;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_00AD;
				case 1:
					if (Marshal.ReadByte(A_0, num3) == 0)
					{
						num2 = 2;
						continue;
					}
					num3++;
					num2 = 0;
					continue;
				case 2:
					goto IL_00CE;
				case 3:
					goto IL_005F;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						goto IL_00AD;
					}
					break;
				}
				if (A_0 == IntPtr.Zero)
				{
					num2 = 3;
					continue;
				}
				num3 = 0;
				num2 = 5;
				continue;
				IL_00AD:
				num2 = 1;
			}
			IL_005F:
			throw new ArgumentNullException(ClipboardData.b("ॸ\u0f7a\u0f7cⱾ\uf580\uf182\uec84\ue986\uee88", num));
			IL_00CE:
			byte[] array = new byte[num3];
			Marshal.Copy(A_0, array, 0, num3);
			Encoding @default = Encoding.Default;
			return @default.GetString(array, 0, num3);
		}
		}
	}

	// Token: 0x06003AFE RID: 15102 RVA: 0x0036E2D4 File Offset: 0x0036D2D4
	public object[] ᜊ()
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			object[] array;
			for (;;)
			{
				int num = this.ᜄ().ToInt32();
				array = new object[num];
				this.ᜃ();
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_005C;
					case 1:
						goto IL_0072;
					case 2:
						goto IL_005C;
					case 3:
					{
						if (num2 >= num)
						{
							num4 = 1;
							continue;
						}
						sprᾁ sprᾁ = new sprᾁ((IntPtr)(this.ᜃ().ToInt64() + (long)num3));
						array[num2] = sprᾁ.ᜀ();
						num2++;
						num3 += sprᾁ.ᜉ;
						num4 = 2;
						continue;
					}
					}
					break;
					IL_005C:
					num4 = 3;
				}
			}
			IL_0072:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				break;
			}
			return array;
		}
		}
	}

	// Token: 0x06003AFF RID: 15103 RVA: 0x0036E3C0 File Offset: 0x0036D3C0
	public void ᜀ(string[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			IntPtr intPtr;
			for (;;)
			{
				this.ᜂ();
				num = A_0.Length;
				IntPtr[] array = new IntPtr[num];
				intPtr = Marshal.AllocHGlobal(num * IntPtr.Size);
				this.ᜌ.Add(intPtr);
				int num2 = 0;
				int num3 = 4;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						int num4 = 0;
						int num5 = 0;
						num3 = 2;
						continue;
					}
					case 1:
					{
						int num5;
						if (num5 >= num)
						{
							num3 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00BE;
						default:
						{
							if (false)
							{
							}
							int num4;
							Marshal.WriteIntPtr(intPtr, num4, array[num5]);
							num4 += IntPtr.Size;
							num5++;
							num3 = 7;
							continue;
						}
						}
						break;
					}
					case 2:
						goto IL_0119;
					case 3:
						goto IL_0139;
					case 4:
						goto IL_013B;
					case 5:
						if (true)
						{
						}
						goto IL_013B;
					case 6:
						if (num2 >= num)
						{
							num3 = 0;
							continue;
						}
						array[num2] = Marshal.StringToHGlobalUni(A_0[num2]);
						this.ᜋ.Add(array[num2]);
						num2++;
						num3 = 5;
						continue;
					case 7:
						goto IL_00BE;
					}
					break;
					IL_0119:
					num3 = 1;
					continue;
					IL_00BE:
					goto IL_0119;
					IL_013B:
					num3 = 6;
				}
			}
			IL_0139:
			this.ᜀ((VarEnum)4127);
			this.ᜁ((IntPtr)num);
			this.ᜀ(intPtr);
			return;
		}
		}
	}

	// Token: 0x06003B00 RID: 15104 RVA: 0x0036E554 File Offset: 0x0036D554
	public void ᜀ(object[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			IntPtr intPtr;
			for (;;)
			{
				this.ᜂ();
				this.ᜀ((VarEnum)4108);
				num = A_0.Length;
				intPtr = Marshal.AllocHGlobal(sprᾁ.ᜉ * num);
				this.ᜌ.Add(intPtr);
				int num2 = 0;
				int num3 = 0;
				int num4 = 6;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_00F9;
					case 1:
						goto IL_0160;
					case 2:
					{
						sprᾁ sprᾁ = new sprᾁ((IntPtr)(intPtr.ToInt64() + (long)num3));
						sprᾁ.ᜁ((string)A_0[num2]);
						this.ᜏ.Add(sprᾁ);
						num4 = 8;
						continue;
					}
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0160;
						default:
							goto IL_01BC;
						}
						break;
					case 4:
						if (num2 >= num)
						{
							num4 = 3;
							continue;
						}
						num4 = 9;
						continue;
					case 5:
					{
						sprᾁ sprᾁ = new sprᾁ((IntPtr)(intPtr.ToInt64() + (long)num3));
						sprᾁ.ᜀ((int)A_0[num2]);
						sprᾁ.ᜀ(VarEnum.VT_I4);
						this.ᜏ.Add(sprᾁ);
						num4 = 1;
						continue;
					}
					case 6:
						goto IL_00F9;
					case 7:
						if (A_0[num2] is string)
						{
							num4 = 2;
							continue;
						}
						goto IL_0080;
					case 8:
						goto IL_0080;
					case 9:
						if (A_0[num2] is int)
						{
							num4 = 5;
							continue;
						}
						num4 = 7;
						continue;
					}
					break;
					IL_0080:
					num2++;
					num3 += sprᾁ.ᜉ;
					if (true)
					{
					}
					num4 = 0;
					continue;
					IL_00F9:
					num4 = 4;
					continue;
					IL_0160:
					goto IL_0080;
				}
			}
			IL_01BC:
			if (false)
			{
			}
			this.ᜁ((IntPtr)num);
			this.ᜀ(intPtr);
			return;
		}
		}
	}

	// Token: 0x06003B01 RID: 15105 RVA: 0x0036E738 File Offset: 0x0036D738
	public void ᜀ(byte[] A_0)
	{
		int num = 18;
		if (A_0 != null)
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
				this.ᜂ();
				this.ᜀ(VarEnum.VT_BLOB);
				int num2 = A_0.Length;
				this.ᜁ((IntPtr)num2);
				IntPtr intPtr = Marshal.AllocHGlobal(num2);
				Marshal.Copy(A_0, 0, intPtr, num2);
				this.ᜀ(intPtr);
				this.ᜌ.Add(intPtr);
				return;
			}
			}
		}
		throw new ArgumentNullException(ClipboardData.b("\u0e77᭹ၻ\u0b7d\ue57f", num));
	}

	// Token: 0x06003B02 RID: 15106 RVA: 0x0036E7D8 File Offset: 0x0036D7D8
	public void ᜀ(string A_0)
	{
		int num = 9;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0054;
				}
				break;
			case 2:
				if (A_0.Length == 0)
				{
					num2 = 3;
					continue;
				}
				goto IL_00A6;
			case 3:
				goto IL_0090;
			}
			IL_0033:
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 2;
			continue;
			goto IL_0033;
		}
		IL_0054:
		if (false)
		{
		}
		if (true)
		{
		}
		throw new ArgumentNullException(ClipboardData.b("ᱮհŲ㭴ᙶᑸṺ", num));
		IL_0090:
		throw new ArgumentException(ClipboardData.b("ᱮհŲ㭴ᙶᑸṺ嵼剾ꆀ\uf082\uf184\uf586\ue088\ue58a\uea8c꾎\uf290\uf292ﮔ練\uf698\uef9a붜ﶞ쒠莢삤쪦\ud9a8\udfaa풬膮", num));
		IL_00A6:
		this.ᜁ();
		this.ᜎ.ᜀ = (IntPtr)0L;
		IntPtr intPtr = Marshal.StringToHGlobalUni(A_0);
		this.ᜎ.ᜁ = intPtr;
	}

	// Token: 0x06003B03 RID: 15107 RVA: 0x0036E8B8 File Offset: 0x0036D8B8
	public bool ᜀ(object A_0, PropertyType A_1)
	{
		for (;;)
		{
			int num = 15;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_01DF;
				case 1:
					goto IL_01EF;
				case 2:
					goto IL_00E2;
				case 3:
					if (A_1 <= PropertyType.Blob)
					{
						num = 10;
						continue;
					}
					num = 20;
					continue;
				case 4:
					return true;
				case 5:
					if (A_1 != PropertyType.String)
					{
						num = 14;
						continue;
					}
					this.ᜁ(A_0.ToString());
					num = 25;
					continue;
				case 6:
					return true;
				case 7:
					goto IL_00C6;
				case 8:
					num = 21;
					continue;
				case 9:
					switch (A_1)
					{
					case PropertyType.DateTime:
						this.ᜀ((DateTime)A_0);
						num = 12;
						continue;
					case PropertyType.Blob:
						this.ᜀ((byte[])A_0);
						num = 27;
						continue;
					default:
						num = 23;
						continue;
					}
					break;
				case 10:
					num = 5;
					continue;
				case 11:
					if (A_1 != PropertyType.Bool)
					{
						num = 16;
						continue;
					}
					this.ᜀ((bool)A_0);
					num = 2;
					continue;
				case 12:
					goto IL_0168;
				case 13:
					if (A_1 != PropertyType.Int)
					{
						num = 8;
						continue;
					}
					this.ᜀ((int)A_0);
					num = 6;
					continue;
				case 14:
					num = 9;
					continue;
				case 15:
					if (A_1 <= PropertyType.Int)
					{
						num = 26;
						continue;
					}
					if (true)
					{
					}
					num = 3;
					continue;
				case 16:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01EF;
					default:
						if (false)
						{
						}
						num = 13;
						continue;
					}
					break;
				case 17:
					num = 24;
					continue;
				case 18:
					if (A_1 != PropertyType.StringArray)
					{
						num = 17;
						continue;
					}
					this.ᜀ((string[])A_0);
					num = 29;
					continue;
				case 19:
					num = 11;
					continue;
				case 20:
					if (A_1 != PropertyType.ObjectArray)
					{
						num = 28;
						continue;
					}
					this.ᜀ((object[])A_0);
					num = 22;
					continue;
				case 21:
					goto IL_021E;
				case 22:
					goto IL_0184;
				case 23:
					num = 0;
					continue;
				case 24:
					goto IL_0194;
				case 25:
					return true;
				case 26:
					num = 1;
					continue;
				case 27:
					goto IL_0129;
				case 28:
					num = 18;
					continue;
				case 29:
					goto IL_01CD;
				}
				break;
				IL_01EF:
				switch (A_1)
				{
				case PropertyType.Int32:
					this.ᜂ((int)A_0);
					num = 4;
					break;
				case (PropertyType)4:
					return false;
				case PropertyType.Double:
					this.ᜀ((double)A_0);
					num = 7;
					break;
				default:
					num = 19;
					break;
				}
			}
		}
		IL_00C6:
		IL_00E2:
		IL_0129:
		IL_0168:
		IL_0184:
		return true;
		IL_0194:
		return false;
		IL_01CD:
		return true;
		IL_01DF:
		IL_021E:
		return false;
	}

	// Token: 0x06003B04 RID: 15108 RVA: 0x0036EBEC File Offset: 0x0036DBEC
	private IntPtr ᜄ()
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
		return Marshal.ReadIntPtr(this.ᜍ, 8);
	}

	// Token: 0x06003B05 RID: 15109 RVA: 0x0036EC34 File Offset: 0x0036DC34
	private void ᜁ(IntPtr A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		Marshal.WriteIntPtr(this.ᜍ, 8, A_0);
	}

	// Token: 0x06003B06 RID: 15110 RVA: 0x0036EC7C File Offset: 0x0036DC7C
	private IntPtr ᜃ()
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
		return Marshal.ReadIntPtr(this.ᜍ, sprᾁ.ᜊ);
	}

	// Token: 0x06003B07 RID: 15111 RVA: 0x0036ECC8 File Offset: 0x0036DCC8
	private void ᜀ(IntPtr A_0)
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
		Marshal.WriteIntPtr(this.ᜍ, sprᾁ.ᜊ, A_0);
	}

	// Token: 0x06003B08 RID: 15112 RVA: 0x0036ED14 File Offset: 0x0036DD14
	public VarEnum ᜉ()
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return (VarEnum)Marshal.ReadInt16(this.ᜍ, 0);
	}

	// Token: 0x06003B09 RID: 15113 RVA: 0x0036ED5C File Offset: 0x0036DD5C
	public void ᜀ(VarEnum A_0)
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
		Marshal.WriteInt16(this.ᜍ, 0, (short)A_0);
	}

	// Token: 0x06003B0A RID: 15114 RVA: 0x0036EDA8 File Offset: 0x0036DDA8
	private void ᜂ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int count = this.ᜋ.Count;
				int num2 = 2;
				for (;;)
				{
					IntPtr intPtr;
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C0;
						default:
						{
							if (false)
							{
							}
							this.ᜌ.Clear();
							int num3 = 0;
							num2 = 6;
							continue;
						}
						}
						break;
					case 1:
					{
						this.ᜋ.Clear();
						int num4 = 0;
						int count2 = this.ᜌ.Count;
						num2 = 10;
						continue;
					}
					case 2:
						goto IL_00B4;
					case 3:
						goto IL_00D5;
					case 4:
						goto IL_0079;
					case 5:
						goto IL_0104;
					case 6:
						goto IL_00D5;
					case 7:
					{
						if (true)
						{
						}
						int num3;
						if (num3 >= this.ᜏ.Count)
						{
							num2 = 5;
							continue;
						}
						this.ᜏ[num3].ᜅ();
						num3++;
						num2 = 3;
						continue;
					}
					case 8:
					{
						int num4;
						int count2;
						if (num4 >= count2)
						{
							num2 = 0;
							continue;
						}
						intPtr = this.ᜌ[num4];
						Marshal.FreeHGlobal(intPtr);
						num4++;
						num2 = 4;
						continue;
					}
					case 9:
						goto IL_00B4;
					case 10:
						goto IL_0079;
					case 11:
						goto IL_00C0;
					}
					break;
					IL_0079:
					num2 = 8;
					continue;
					IL_00B4:
					num2 = 11;
					continue;
					IL_00C0:
					if (num >= count)
					{
						num2 = 1;
						continue;
					}
					intPtr = this.ᜋ[num];
					Marshal.FreeCoTaskMem(intPtr);
					num++;
					num2 = 9;
					continue;
					IL_00D5:
					num2 = 7;
				}
			}
			IL_0104:
			this.ᜏ.Clear();
			return;
		}
	}

	// Token: 0x06003B0B RID: 15115 RVA: 0x0036EF74 File Offset: 0x0036DF74
	private void ᜁ()
	{
		for (;;)
		{
			int num = (int)this.ᜎ.ᜁ;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					}
					if (false)
					{
					}
					IntPtr intPtr = (IntPtr)num;
					Marshal.FreeHGlobal(intPtr);
					this.ᜎ.ᜁ = IntPtr.Zero;
					num2 = 3;
					continue;
				}
				case 1:
					if (this.ᜎ.ᜀ == (IntPtr)0L)
					{
						num2 = 4;
						continue;
					}
					return;
				case 2:
					if (num != 0)
					{
						num2 = 0;
						continue;
					}
					return;
				case 3:
					return;
				case 4:
					if (true)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			}
		}
	}

	// Token: 0x06003B0C RID: 15116 RVA: 0x0036F04C File Offset: 0x0036E04C
	private object ᜀ()
	{
		switch (0)
		{
		default:
		{
			IntPtr intPtr;
			string text;
			for (;;)
			{
				VarEnum varEnum = this.ᜉ();
				intPtr = (IntPtr)(this.ᜍ.ToInt64() + 8L);
				VarEnum varEnum2 = varEnum;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜁ(text);
						num = 21;
						continue;
					case 1:
						goto IL_01AF;
					case 2:
						if (varEnum2 > VarEnum.VT_INT)
						{
							num = 17;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_031B;
						default:
							if (false)
							{
							}
							num = 5;
							continue;
						}
						break;
					case 3:
						switch (varEnum2)
						{
						case (VarEnum)4126:
						case (VarEnum)4127:
							goto IL_018D;
						default:
							num = 12;
							continue;
						}
						break;
					case 4:
						goto IL_022F;
					case 5:
						num = 22;
						continue;
					case 6:
						if (true)
						{
						}
						num = 18;
						continue;
					case 7:
						num = 8;
						continue;
					case 8:
						goto IL_0272;
					case 9:
						num = 3;
						continue;
					case 10:
						num = 13;
						continue;
					case 11:
						if (varEnum2 != VarEnum.VT_INT)
						{
							num = 7;
							continue;
						}
						goto IL_0332;
					case 12:
						num = 1;
						continue;
					case 13:
						switch (varEnum2)
						{
						case VarEnum.VT_FILETIME:
							goto IL_0143;
						case VarEnum.VT_BLOB:
							goto IL_01EB;
						default:
							num = 14;
							continue;
						}
						break;
					case 14:
						num = 4;
						continue;
					case 15:
						if (varEnum == VarEnum.VT_LPSTR)
						{
							num = 0;
							continue;
						}
						return text;
					case 16:
						num = 11;
						continue;
					case 17:
						if (varEnum2 <= VarEnum.VT_BLOB)
						{
							num = 6;
							continue;
						}
						num = 19;
						continue;
					case 18:
						switch (varEnum2)
						{
						case VarEnum.VT_LPSTR:
						case VarEnum.VT_LPWSTR:
							text = this.ᜃ(this.ᜄ());
							num = 15;
							continue;
						default:
							num = 10;
							continue;
						}
						break;
					case 19:
						if (varEnum2 != (VarEnum)4108)
						{
							num = 9;
							continue;
						}
						goto IL_021C;
					case 20:
						goto IL_031B;
					case 21:
						goto IL_0188;
					case 22:
						switch (varEnum2)
						{
						case VarEnum.VT_I4:
							goto IL_0332;
						case VarEnum.VT_R4:
							goto IL_033E;
						case VarEnum.VT_R8:
							goto IL_0103;
						default:
							num = 23;
							continue;
						}
						break;
					case 23:
						num = 20;
						continue;
					}
					break;
					IL_031B:
					if (varEnum2 == VarEnum.VT_BOOL)
					{
						goto IL_02CB;
					}
					num = 16;
				}
			}
			IL_0103:
			long num2 = Marshal.ReadInt64(intPtr);
			return BitConverter.Int64BitsToDouble(num2);
			IL_0143:
			return this.ᜋ();
			IL_0188:
			return text;
			IL_018D:
			object obj = this.ᜌ();
			this.ᜀ((VarEnum)4127);
			return obj;
			IL_01AF:
			goto IL_033E;
			IL_01EB:
			int num3 = this.ᜄ().ToInt32();
			byte[] array = new byte[num3];
			IntPtr intPtr2 = this.ᜃ();
			Marshal.Copy(intPtr2, array, 0, num3);
			return array;
			IL_021C:
			return this.ᜊ();
			IL_022F:
			IL_0272:
			goto IL_033E;
			IL_02CB:
			return Marshal.ReadInt32(intPtr) != 0;
			IL_0332:
			return Marshal.ReadInt32(intPtr);
			IL_033E:
			return null;
		}
		}
	}

	// Token: 0x06003B0D RID: 15117 RVA: 0x0036F398 File Offset: 0x0036E398
	[CLSCompliant(false)]
	public void ᜀ(sprᡮ A_0)
	{
		PID pid;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_008A;
			default:
			{
				if (false)
				{
				}
				if (true)
				{
				}
				pid = PID.PID_FIRST_USABLE;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_007E;
					case 1:
						if (this.ᜎ.ᜀ == (IntPtr)1L)
						{
							num = 2;
							continue;
						}
						goto IL_008A;
					case 2:
						pid = (PID)(int)this.ᜎ.ᜁ;
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
			}
		}
		IL_007E:
		IL_008A:
		A_0.ᜀ(1U, ref this.ᜎ, this.ᜈ(), pid);
	}

	// Token: 0x06003B0E RID: 15118 RVA: 0x0036F444 File Offset: 0x0036E444
	internal void ᜀ(spr\u196F A_0, sprᡮ A_1, bool A_2)
	{
		for (;;)
		{
			this.ᜎ.ᜁ = (IntPtr)((long)((ulong)A_0.ᜁ));
			this.ᜎ.ᜀ = (IntPtr)1L;
			A_1.ᜀ(1U, ref this.ᜎ, this.ᜍ);
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					num = 2;
					continue;
				case 1:
					if (!A_2)
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					if ((this.ᜎ.ᜁ.ToInt32() & 16777216) == 0)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					}
					if (false)
					{
					}
					this.ᜂ(A_0.ᜀ);
					num = 4;
					continue;
				case 4:
					return;
				}
				break;
			}
		}
	}

	// Token: 0x06003B0F RID: 15119 RVA: 0x0036F53C File Offset: 0x0036E53C
	[CLSCompliant(false)]
	public void ᜀ(sprᡮ A_0, bool A_1)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		A_0.ᜀ(1U, ref this.ᜎ, this.ᜍ);
	}

	// Token: 0x06003B10 RID: 15120 RVA: 0x0036F58C File Offset: 0x0036E58C
	public void ᜅ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜐ)
				{
					num = 4;
					continue;
				}
				goto IL_00BA;
			case 1:
				goto IL_0069;
			case 3:
				goto IL_006B;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006B;
				}
				if (false)
				{
				}
				if (true)
				{
				}
				Marshal.FreeHGlobal(this.ᜍ);
				this.ᜍ = IntPtr.Zero;
				num = 1;
				continue;
			}
			if (this.ᜍ != IntPtr.Zero)
			{
				num = 3;
				continue;
			}
			break;
			IL_006B:
			this.ᜂ();
			this.ᜁ();
			num = 0;
		}
		IL_0069:
		IL_00BA:
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003B11 RID: 15121 RVA: 0x0036F65C File Offset: 0x0036E65C
	protected virtual void ᜍ()
	{
		try
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜅ();
		}
		finally
		{
			base.Finalize();
		}
		if (true)
		{
		}
	}

	// Token: 0x06003B12 RID: 15122 RVA: 0x0036F6B8 File Offset: 0x0036E6B8
	// Note: this type is marked as 'beforefieldinit'.
	static sprᾁ()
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
		sprᾁ.ᜉ = 8 + IntPtr.Size * 2;
		sprᾁ.ᜊ = 8 + IntPtr.Size;
	}

	// Token: 0x04002B6D RID: 11117
	public const int ᜀ = 0;

	// Token: 0x04002B6E RID: 11118
	public const int ᜁ = 8;

	// Token: 0x04002B6F RID: 11119
	private const int ᜂ = 4;

	// Token: 0x04002B70 RID: 11120
	private const int ᜃ = 255;

	// Token: 0x04002B71 RID: 11121
	private const long ᜄ = 4294967295L;

	// Token: 0x04002B72 RID: 11122
	private const ulong ᜅ = 18446744069414584320UL;

	// Token: 0x04002B73 RID: 11123
	private const int ᜆ = 32;

	// Token: 0x04002B74 RID: 11124
	internal const long ᜇ = 504911232000000000L;

	// Token: 0x04002B75 RID: 11125
	internal const int ᜈ = 16777216;

	// Token: 0x04002B76 RID: 11126
	public static readonly int ᜉ;

	// Token: 0x04002B77 RID: 11127
	public static readonly int ᜊ;

	// Token: 0x04002B78 RID: 11128
	private List<IntPtr> ᜋ = new List<IntPtr>();

	// Token: 0x04002B79 RID: 11129
	private List<IntPtr> ᜌ = new List<IntPtr>();

	// Token: 0x04002B7A RID: 11130
	private IntPtr ᜍ = Marshal.AllocHGlobal(sprᾁ.ᜉ);

	// Token: 0x04002B7B RID: 11131
	private spr\u1DD1 ᜎ = default(spr\u1DD1);

	// Token: 0x04002B7C RID: 11132
	private List<sprᾁ> ᜏ = new List<sprᾁ>();

	// Token: 0x04002B7D RID: 11133
	private bool ᜐ = true;
}
