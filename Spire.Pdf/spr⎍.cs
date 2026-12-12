using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Threading;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Util;

// Token: 0x02000486 RID: 1158
internal class spr\u238D
{
	// Token: 0x06001ECB RID: 7883 RVA: 0x00185384 File Offset: 0x00184384
	public static byte[] ᜁ(sbyte[] A_0)
	{
		byte[] array;
		for (;;)
		{
			array = null;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_005B;
				case 1:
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
						if (A_0 == null)
						{
							return array;
						}
						break;
					}
					num = 2;
					continue;
				case 2:
				{
					array = new byte[A_0.Length];
					int num2 = 0;
					num = 0;
					continue;
				}
				case 3:
				{
					int num2;
					if (num2 >= A_0.Length)
					{
						num = 5;
						continue;
					}
					array[num2] = (byte)A_0[num2];
					num2++;
					num = 4;
					continue;
				}
				case 4:
					goto IL_005B;
				case 5:
					return array;
				}
				break;
				IL_005B:
				num = 3;
			}
		}
		return array;
	}

	// Token: 0x06001ECC RID: 7884 RVA: 0x00185440 File Offset: 0x00184440
	public static byte[] ᜀ(string A_0)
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
		return Encoding.UTF8.GetBytes(A_0);
	}

	// Token: 0x06001ECD RID: 7885 RVA: 0x00185488 File Offset: 0x00184488
	public static byte[] ᜀ(object[] A_0)
	{
		byte[] array;
		for (;;)
		{
			array = null;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					if (true)
					{
					}
					array = new byte[A_0.Length];
					int num2 = 0;
					num = 2;
					continue;
				}
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (A_0 == null)
						{
							return array;
						}
						break;
					}
					num = 0;
					continue;
				case 2:
					goto IL_0053;
				case 3:
					return array;
				case 4:
				{
					int num2;
					if (num2 >= A_0.Length)
					{
						num = 3;
						continue;
					}
					array[num2] = (byte)A_0[num2];
					num2++;
					num = 5;
					continue;
				}
				case 5:
					goto IL_0053;
				}
				break;
				IL_0053:
				num = 4;
			}
		}
		return array;
	}

	// Token: 0x06001ECE RID: 7886 RVA: 0x00185544 File Offset: 0x00184544
	public static void ᜀ(Exception A_0, TextWriter A_1)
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
		A_1.Write(A_0.StackTrace);
		A_1.Flush();
	}

	// Token: 0x06001ECF RID: 7887 RVA: 0x00185594 File Offset: 0x00184594
	public static sbyte[] ᜁ(byte[] A_0)
	{
		sbyte[] array;
		for (;;)
		{
			array = null;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (A_0 == null)
						{
							return array;
						}
						break;
					}
					num = 4;
					continue;
				case 1:
					goto IL_0053;
				case 2:
				{
					int num2;
					if (num2 >= A_0.Length)
					{
						num = 5;
						continue;
					}
					if (true)
					{
					}
					array[num2] = (sbyte)A_0[num2];
					num2++;
					num = 3;
					continue;
				}
				case 3:
					goto IL_0053;
				case 4:
				{
					array = new sbyte[A_0.Length];
					int num2 = 0;
					num = 1;
					continue;
				}
				case 5:
					return array;
				}
				break;
				IL_0053:
				num = 2;
			}
		}
		return array;
	}

	// Token: 0x06001ED0 RID: 7888 RVA: 0x00185650 File Offset: 0x00184650
	public static char[] ᜀ(sbyte[] A_0)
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
		return Encoding.UTF8.GetChars(spr\u238D.ᜁ(A_0));
	}

	// Token: 0x06001ED1 RID: 7889 RVA: 0x0018569C File Offset: 0x0018469C
	public static char[] ᜀ(byte[] A_0)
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
		return Encoding.UTF8.GetChars(A_0);
	}

	// Token: 0x06001ED2 RID: 7890 RVA: 0x001856E4 File Offset: 0x001846E4
	public static long ᜀ(long A_0)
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
		return A_0;
	}

	// Token: 0x06001ED3 RID: 7891 RVA: 0x00185720 File Offset: 0x00184720
	public static ulong ᜀ(ulong A_0)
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
		return A_0;
	}

	// Token: 0x06001ED4 RID: 7892 RVA: 0x0018575C File Offset: 0x0018475C
	public static float ᜀ(float A_0)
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
		return A_0;
	}

	// Token: 0x06001ED5 RID: 7893 RVA: 0x00185798 File Offset: 0x00184798
	public static double ᜀ(double A_0)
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
		return A_0;
	}

	// Token: 0x06001ED6 RID: 7894 RVA: 0x001857D4 File Offset: 0x001847D4
	public static int ᜀ(int A_0, int A_1)
	{
		while (A_0 < 0)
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
				return (A_0 >> A_1) + (2 << ~A_1);
			}
		}
		if (true)
		{
		}
		return A_0 >> A_1;
	}

	// Token: 0x06001ED7 RID: 7895 RVA: 0x0018582C File Offset: 0x0018482C
	public static int ᜀ(int A_0, long A_1)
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
		return spr\u238D.ᜀ(A_0, (int)A_1);
	}

	// Token: 0x06001ED8 RID: 7896 RVA: 0x00185870 File Offset: 0x00184870
	public static long ᜀ(long A_0, int A_1)
	{
		while (A_0 < 0L)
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
				return (A_0 >> A_1) + (2L << ~A_1);
			}
		}
		if (true)
		{
		}
		return A_0 >> A_1;
	}

	// Token: 0x06001ED9 RID: 7897 RVA: 0x001858C8 File Offset: 0x001848C8
	public static long ᜀ(long A_0, long A_1)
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
		return spr\u238D.ᜀ(A_0, (int)A_1);
	}

	// Token: 0x06001EDA RID: 7898 RVA: 0x0018590C File Offset: 0x0018490C
	public static int ᜀ(Stream A_0, sbyte[] A_1, int A_2, int A_3)
	{
		int num = 0;
		int num3;
		for (;;)
		{
			byte[] array;
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				break;
			case 1:
				return -1;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0082;
				default:
					goto IL_00D5;
				}
				break;
			case 3:
				return 0;
			case 4:
			{
				int num2;
				if (num2 >= A_2 + num3)
				{
					num = 2;
					continue;
				}
				A_1[num2] = (sbyte)array[num2];
				num2++;
				num = 6;
				continue;
			}
			case 5:
			{
				if (num3 == 0)
				{
					num = 1;
					continue;
				}
				int num2 = A_2;
				num = 7;
				continue;
			}
			case 6:
				goto IL_006A;
			case 7:
				goto IL_006A;
			}
			if (A_1.Length == 0)
			{
				num = 3;
				continue;
			}
			goto IL_0082;
			IL_006A:
			num = 4;
			continue;
			IL_0082:
			array = new byte[A_1.Length];
			num3 = A_0.Read(array, A_2, A_3);
			num = 5;
		}
		return 0;
		IL_00D5:
		if (false)
		{
		}
		return num3;
	}

	// Token: 0x06001EDB RID: 7899 RVA: 0x001859F8 File Offset: 0x001849F8
	public static int ᜀ(TextReader A_0, sbyte[] A_1, int A_2, int A_3)
	{
		int num = 5;
		int num2;
		for (;;)
		{
			char[] array;
			switch (num)
			{
			case 0:
				return -1;
			case 1:
				goto IL_0062;
			case 2:
			{
				if (num2 == 0)
				{
					num = 0;
					continue;
				}
				int num3 = A_2;
				if (true)
				{
				}
				num = 6;
				continue;
			}
			case 3:
			{
				int num3;
				if (num3 >= A_2 + num2)
				{
					num = 4;
					continue;
				}
				A_1[num3] = (sbyte)array[num3];
				num3++;
				num = 1;
				continue;
			}
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007A;
				default:
					goto IL_00D5;
				}
				break;
			case 6:
				goto IL_0062;
			case 7:
				return 0;
			}
			if (A_1.Length == 0)
			{
				num = 7;
				continue;
			}
			goto IL_007A;
			IL_0062:
			num = 3;
			continue;
			IL_007A:
			array = new char[A_1.Length];
			num2 = A_0.Read(array, A_2, A_3);
			num = 2;
		}
		return 0;
		IL_00D5:
		if (false)
		{
		}
		return num2;
	}

	// Token: 0x02000487 RID: 1159
	public class ᜅ
	{
		// Token: 0x06001EDD RID: 7901 RVA: 0x00185AF8 File Offset: 0x00184AF8
		public static FileStream ᜀ(string A_0, string A_1)
		{
			int num = 19;
			FileStream fileStream;
			for (;;)
			{
				fileStream = null;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00D3;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D5;
						default:
							if (false)
							{
							}
							if (A_1.CompareTo(PdfNamedAction.b("\ue390", num)) == 0)
							{
								num2 = 2;
								continue;
							}
							goto IL_00D5;
						}
						break;
					case 2:
						fileStream = new FileStream(A_0, FileMode.Open, FileAccess.Read);
						num2 = 3;
						continue;
					case 3:
						goto IL_006C;
					case 4:
						fileStream = new FileStream(A_0, FileMode.OpenOrCreate, FileAccess.ReadWrite);
						num2 = 0;
						continue;
					case 5:
						if (A_1.CompareTo(PdfNamedAction.b("\ue390\ue492", num)) == 0)
						{
							if (true)
							{
							}
							num2 = 4;
							continue;
						}
						num2 = 1;
						continue;
					}
					break;
				}
			}
			IL_006C:
			IL_00D3:
			return fileStream;
			IL_00D5:
			throw new ArgumentException();
		}

		// Token: 0x06001EDE RID: 7902 RVA: 0x00185BE4 File Offset: 0x00184BE4
		public static FileStream ᜀ(FileInfo A_0, string A_1)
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
			return spr\u238D.ᜅ.ᜀ(A_0.FullName, A_1);
		}

		// Token: 0x06001EDF RID: 7903 RVA: 0x00185C2C File Offset: 0x00184C2C
		public static void ᜁ(string A_0, FileStream A_1)
		{
			for (;;)
			{
				int num = 0;
				int length = A_0.Length;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_002B;
					case 1:
						goto IL_002B;
					case 2:
						return;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							if (num >= length)
							{
								num2 = 2;
								continue;
							}
							if (true)
							{
							}
							A_1.WriteByte((byte)A_0[num++]);
							break;
						}
						num2 = 0;
						continue;
					}
					break;
					IL_002B:
					num2 = 3;
				}
			}
		}

		// Token: 0x06001EE0 RID: 7904 RVA: 0x00185CC8 File Offset: 0x00184CC8
		public static void ᜀ(string A_0, FileStream A_1)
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
			spr\u238D.ᜅ.ᜁ(A_0, A_1);
		}

		// Token: 0x06001EE1 RID: 7905 RVA: 0x00185D0C File Offset: 0x00184D0C
		public static void ᜀ(sbyte[] A_0, FileStream A_1)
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
			byte[] array = spr\u238D.ᜁ(A_0);
			A_1.Write(array, 0, array.Length);
		}
	}

	// Token: 0x02000488 RID: 1160
	public class ᜁ : IEnumerator
	{
		// Token: 0x06001EE3 RID: 7907 RVA: 0x00185D70 File Offset: 0x00184D70
		public ᜁ(string A_0)
		{
			int num = 5;
			this.ᜃ = PdfNamedAction.b("ꎂ貄趆蒈螊", num);
			base..ctor();
			this.ᜂ = A_0.ToCharArray();
		}

		// Token: 0x06001EE4 RID: 7908 RVA: 0x00185DAC File Offset: 0x00184DAC
		public ᜁ(string A_0, string A_1)
			: this(A_0)
		{
			this.ᜃ = A_1;
		}

		// Token: 0x06001EE5 RID: 7909 RVA: 0x00185DC8 File Offset: 0x00184DC8
		public ᜁ(string A_0, string A_1, bool A_2)
			: this(A_0, A_1)
		{
			this.ᜁ = A_2;
		}

		// Token: 0x06001EE6 RID: 7910 RVA: 0x00185DE4 File Offset: 0x00184DE4
		public string ᜄ()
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
			return this.ᜀ(this.ᜃ);
		}

		// Token: 0x06001EE7 RID: 7911 RVA: 0x00185E2C File Offset: 0x00184E2C
		public string ᜀ(string A_0)
		{
			for (;;)
			{
				this.ᜃ = A_0;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜀ == (long)this.ᜂ.Length)
						{
							num = 3;
							continue;
						}
						goto IL_008B;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008B;
						default:
							if (false)
							{
							}
							num = 5;
							continue;
						}
						break;
					case 2:
						goto IL_0089;
					case 3:
						goto IL_0048;
					case 4:
						if (Array.IndexOf<char>(A_0.ToCharArray(), this.ᜂ[(int)(checked((IntPtr)this.ᜀ))]) != -1)
						{
							num = 1;
							continue;
						}
						goto IL_00F4;
					case 5:
						if (this.ᜁ)
						{
							num = 2;
							continue;
						}
						goto IL_00F4;
					}
					break;
					IL_008B:
					num = 4;
				}
			}
			IL_0048:
			if (true)
			{
			}
			throw new ArgumentOutOfRangeException();
			IL_0089:
			char[] array = this.ᜂ;
			long num2;
			this.ᜀ = (num2 = this.ᜀ) + 1L;
			return string.Concat(array[(int)(checked((IntPtr)num2))]);
			IL_00F4:
			return this.ᜀ(A_0.ToCharArray());
		}

		// Token: 0x06001EE8 RID: 7912 RVA: 0x00185F3C File Offset: 0x00184F3C
		private string ᜀ(char[] A_0)
		{
			switch (0)
			{
			default:
			{
				long num;
				for (;;)
				{
					string text = "";
					num = this.ᜀ;
					int num2 = 5;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_013C;
						case 1:
						{
							IL_0148:
							checked
							{
								if (Array.IndexOf<char>(A_0, this.ᜂ[(int)((IntPtr)this.ᜀ)]) != -1)
								{
									if (true)
									{
									}
									num2 = 6;
									continue;
								}
								text += this.ᜂ[(int)((IntPtr)this.ᜀ)];
							}
							long num3 = (this.ᜀ += 1L);
							num2 = 9;
							continue;
						}
						case 2:
							goto IL_013A;
						case 3:
						{
							long num4;
							if (num4 == (long)this.ᜂ.Length)
							{
								num2 = 2;
								continue;
							}
							goto IL_00AB;
						}
						case 4:
							goto IL_013C;
						case 5:
							goto IL_00AB;
						case 6:
							return text;
						case 7:
						{
							if (Array.IndexOf<char>(A_0, this.ᜂ[(int)(checked((IntPtr)this.ᜀ))]) == -1)
							{
								num2 = 8;
								continue;
							}
							long num4 = (this.ᜀ += 1L);
							num2 = 3;
							continue;
						}
						case 8:
							num2 = 4;
							continue;
						case 9:
						{
							long num3;
							if (num3 != (long)this.ᜂ.Length)
							{
								num2 = 0;
								continue;
							}
							return text;
						}
						}
						break;
						IL_013C:
						num2 = 1;
						continue;
						IL_00AB:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0148;
						default:
							if (false)
							{
							}
							num2 = 7;
							break;
						}
					}
				}
				IL_013A:
				this.ᜀ = num;
				throw new ArgumentOutOfRangeException();
			}
			}
		}

		// Token: 0x06001EE9 RID: 7913 RVA: 0x001860E0 File Offset: 0x001850E0
		public bool ᜃ()
		{
			bool flag;
			for (;;)
			{
				long num = this.ᜀ;
				try
				{
					try
					{
						this.ᜄ();
					}
					catch (ArgumentOutOfRangeException)
					{
						flag = false;
						goto IL_002D;
					}
					break;
				}
				finally
				{
					this.ᜀ = num;
				}
				IL_002D:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0043;
				}
			}
			return true;
			IL_0043:
			if (true)
			{
			}
			if (false)
			{
			}
			return flag;
		}

		// Token: 0x06001EEA RID: 7914 RVA: 0x0018615C File Offset: 0x0018515C
		public int ᜁ()
		{
			int num3;
			for (;;)
			{
				long num = this.ᜀ;
				int num2 = 0;
				goto IL_000B;
				try
				{
					for (;;)
					{
						IL_000B:
						this.ᜄ();
						num2++;
					}
				}
				catch (ArgumentOutOfRangeException)
				{
					this.ᜀ = num;
					num3 = num2;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_003A;
				}
			}
			IL_003A:
			if (true)
			{
			}
			if (false)
			{
			}
			return num3;
		}

		// Token: 0x06001EEB RID: 7915 RVA: 0x001861CC File Offset: 0x001851CC
		public object ᜀ()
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
			return this.ᜄ();
		}

		// Token: 0x06001EEC RID: 7916 RVA: 0x00186210 File Offset: 0x00185210
		public bool ᜅ()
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
			return this.ᜃ();
		}

		// Token: 0x06001EED RID: 7917 RVA: 0x00186254 File Offset: 0x00185254
		public void ᜂ()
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
		}

		// Token: 0x04001AF0 RID: 6896
		private string \u2593\u00A9\u0098\u00AC;

		// Token: 0x04001AF1 RID: 6897
		private long ᜀ;

		// Token: 0x04001AF2 RID: 6898
		private bool ᜁ;

		// Token: 0x04001AF3 RID: 6899
		private char[] ᜂ;

		// Token: 0x04001AF4 RID: 6900
		private int[] \u2460\u00AD\u0096\u0090;

		// Token: 0x04001AF5 RID: 6901
		private int[] \u25D9\u009F\u00AD\u00A2;

		// Token: 0x04001AF6 RID: 6902
		private string ᜃ;
	}

	// Token: 0x02000489 RID: 1161
	private class ᜄ : StringReader
	{
		// Token: 0x06001EEE RID: 7918 RVA: 0x00186290 File Offset: 0x00185290
		public ᜄ(string A_0)
			: base(A_0)
		{
			this.ᜀ = new char[this.ᜁ];
		}

		// Token: 0x06001EEF RID: 7919 RVA: 0x001862BC File Offset: 0x001852BC
		public virtual int ᜀ()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_009D;
				case 2:
					if (this.ᜁ < this.ᜀ.Length)
					{
						num = 0;
						continue;
					}
					goto IL_009F;
				case 3:
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_006A;
						}
					}
					IL_006A:
					if (false)
					{
					}
					num = 2;
					continue;
				}
				if (true)
				{
				}
				if (this.ᜁ < 0)
				{
					goto IL_009F;
				}
				num = 3;
			}
			IL_009D:
			return (int)this.ᜀ[this.ᜁ++];
			IL_009F:
			return base.Read();
		}

		// Token: 0x06001EF0 RID: 7920 RVA: 0x00186370 File Offset: 0x00185370
		public virtual int ᜁ(char[] A_0, int A_1, int A_2)
		{
			int num;
			for (;;)
			{
				num = this.ᜀ.Length - this.ᜁ;
				int num2 = 11;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (A_2 > 0)
						{
							num2 = 9;
							continue;
						}
						return num;
					case 1:
						if (num > 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_00AF;
					case 2:
						num = A_2;
						num2 = 10;
						continue;
					case 3:
						num2 = 13;
						continue;
					case 4:
						num2 = 5;
						continue;
					case 5:
						if (A_2 < num)
						{
							num2 = 2;
							continue;
						}
						goto IL_00F4;
					case 6:
						goto IL_00AF;
					case 7:
						if (A_2 == -1)
						{
							num2 = 3;
							continue;
						}
						goto IL_00F0;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00F4;
						default:
							goto IL_0084;
						}
						break;
					case 9:
						A_2 = base.Read(A_0, A_1, A_2);
						num2 = 7;
						continue;
					case 10:
						goto IL_00F4;
					case 11:
						if (A_2 <= 0)
						{
							num2 = 8;
							continue;
						}
						num2 = 1;
						continue;
					case 12:
						return -1;
					case 13:
						if (num == 0)
						{
							if (true)
							{
							}
							num2 = 12;
							continue;
						}
						return num;
					}
					break;
					IL_00AF:
					num2 = 0;
					continue;
					IL_00F4:
					Array.Copy(this.ᜀ, this.ᜁ, A_0, A_1, num);
					A_2 -= num;
					A_1 += num;
					this.ᜁ += num;
					num2 = 6;
				}
			}
			IL_0084:
			if (false)
			{
			}
			return 0;
			IL_00F0:
			return num + A_2;
		}

		// Token: 0x06001EF1 RID: 7921 RVA: 0x00186504 File Offset: 0x00185504
		public void ᜀ(int A_0)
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
			this.ᜁ--;
			this.ᜀ[this.ᜁ] = (char)A_0;
		}

		// Token: 0x06001EF2 RID: 7922 RVA: 0x0018655C File Offset: 0x0018555C
		public void ᜂ(char[] A_0, int A_1, int A_2)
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
			this.ᜀ(A_0, A_1, A_2);
		}

		// Token: 0x06001EF3 RID: 7923 RVA: 0x001865A0 File Offset: 0x001855A0
		public void ᜀ(char[] A_0)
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
			this.ᜀ(A_0, 0, A_0.Length - 1);
		}

		// Token: 0x06001EF4 RID: 7924 RVA: 0x001865E8 File Offset: 0x001855E8
		private void ᜀ(char[] A_0, int A_1, int A_2)
		{
			for (;;)
			{
				int num = A_1 + A_2;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						goto IL_002E;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							if (num >= A_1)
							{
								this.ᜀ((int)A_0[num]);
								num--;
								num2 = 3;
								continue;
							}
							break;
						}
						num2 = 2;
						continue;
					case 2:
						return;
					case 3:
						goto IL_002E;
					}
					break;
					IL_002E:
					num2 = 1;
				}
			}
		}

		// Token: 0x04001AF7 RID: 6903
		private char[] ᜀ;

		// Token: 0x04001AF8 RID: 6904
		private int ᜁ = 1;
	}

	// Token: 0x0200048A RID: 1162
	public class ᜃ
	{
		// Token: 0x06001EF5 RID: 7925 RVA: 0x00186678 File Offset: 0x00185678
		private int ᜁ()
		{
			int num = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006A;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 1:
					goto IL_006A;
				case 2:
					goto IL_007A;
				case 3:
					goto IL_0054;
				}
				if (this.ᜫ != null)
				{
					num = 3;
					continue;
				}
				num = 1;
				continue;
				IL_006A:
				if (this.ᜭ == null)
				{
					goto IL_0088;
				}
				num = 2;
			}
			IL_0054:
			return this.ᜫ.Read();
			IL_007A:
			return this.ᜭ.Read();
			IL_0088:
			return this.ᜬ.Read();
		}

		// Token: 0x06001EF6 RID: 7926 RVA: 0x00186724 File Offset: 0x00185724
		private void ᜁ(int A_0)
		{
			int num = 3;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_0054;
				case 1:
					goto IL_006B;
				case 2:
					goto IL_007B;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006B;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				}
				if (this.ᜫ != null)
				{
					num = 0;
					continue;
				}
				num = 1;
				continue;
				IL_006B:
				if (this.ᜭ == null)
				{
					goto IL_008A;
				}
				num = 2;
			}
			IL_0054:
			this.ᜫ.ᜀ(A_0);
			return;
			IL_007B:
			this.ᜭ.ᜀ(A_0);
			return;
			IL_008A:
			this.ᜬ.ᜀ(A_0);
		}

		// Token: 0x06001EF7 RID: 7927 RVA: 0x001867D4 File Offset: 0x001857D4
		private void ᜀ()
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
			this.ᜮ = new StringBuilder();
			this.ᜱ = -4;
			this.ᜀ(65, 90);
			this.ᜀ(97, 122);
			this.ᜀ(160, 255);
			this.ᜁ(0, 32);
			this.ᜂ(47);
			this.ᜃ(39);
			this.ᜃ(34);
			this.ᜆ();
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x00186870 File Offset: 0x00185870
		private void ᜀ(int A_0, int A_1, sbyte A_2)
		{
			for (;;)
			{
				IL_0034:
				int num = Math.Max(0, A_0);
				int num2 = Math.Min(255, A_1);
				int num3 = num;
				int num4 = 2;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						switch (num4)
						{
						case 0:
							if (num3 > num2)
							{
								num4 = 3;
								continue;
							}
							this.ᜤ[num3] = A_2;
							num3++;
							if (true)
							{
							}
							num4 = 1;
							continue;
						case 1:
							goto IL_0054;
						case 2:
							goto IL_0054;
						case 3:
							return;
						}
						goto IL_0034;
						IL_0054:
						num4 = 0;
						break;
					}
				}
			}
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x00186914 File Offset: 0x00185914
		private bool ᜀ(int A_0)
		{
			char c;
			for (;;)
			{
				c = (char)A_0;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (A_0 != -1)
						{
							num = 2;
							continue;
						}
						return false;
					case 1:
						goto IL_0064;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0064;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num = 4;
							continue;
						}
						break;
					case 3:
						if (this.ᜤ[(int)c] != 1)
						{
							num = 1;
							continue;
						}
						return true;
					case 4:
						if (c <= 'ÿ')
						{
							num = 5;
							continue;
						}
						return true;
					case 5:
						num = 3;
						continue;
					}
					break;
				}
			}
			IL_0064:
			return this.ᜤ[(int)c] == 16;
		}

		// Token: 0x06001EFA RID: 7930 RVA: 0x001869D8 File Offset: 0x001859D8
		public ᜃ(StringReader A_0)
		{
			string text = "";
			for (int num = A_0.Read(); num != -1; num = A_0.Read())
			{
				text += (char)num;
			}
			A_0.Close();
			this.ᜬ = new spr\u238D.ᜄ(text);
			this.ᜀ();
		}

		// Token: 0x06001EFB RID: 7931 RVA: 0x00186A48 File Offset: 0x00185A48
		public ᜃ(StreamReader A_0)
		{
			this.ᜫ = new spr\u238D.ᜆ(new StreamReader(A_0.BaseStream, A_0.CurrentEncoding).BaseStream, 2, A_0.CurrentEncoding);
			this.ᜀ();
		}

		// Token: 0x06001EFC RID: 7932 RVA: 0x00186AA0 File Offset: 0x00185AA0
		public ᜃ(Stream A_0)
		{
			this.ᜭ = new spr\u238D.ᜀ(new BufferedStream(A_0), 2);
			this.ᜀ();
		}

		// Token: 0x06001EFD RID: 7933 RVA: 0x00186AE4 File Offset: 0x00185AE4
		public virtual void ᜂ(int A_0)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_004D;
				case 1:
					if (A_0 > 255)
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004D;
					default:
						if (false)
						{
						}
						num = 4;
						continue;
					}
					break;
				case 3:
					return;
				case 4:
					this.ᜤ[A_0] = 4;
					num = 3;
					continue;
				}
				if (A_0 >= 0)
				{
					if (true)
					{
					}
					num = 0;
					continue;
				}
				break;
				IL_004D:
				num = 1;
			}
		}

		// Token: 0x06001EFE RID: 7934 RVA: 0x00186B84 File Offset: 0x00185B84
		public virtual void ᜀ(bool A_0)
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
			this.ᜥ = A_0;
		}

		// Token: 0x06001EFF RID: 7935 RVA: 0x00186BC8 File Offset: 0x00185BC8
		public virtual int ᜄ()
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
			return this.ᜪ;
		}

		// Token: 0x06001F00 RID: 7936 RVA: 0x00186C0C File Offset: 0x00185C0C
		public virtual void ᜂ(bool A_0)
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
			this.ᜨ = A_0;
		}

		// Token: 0x06001F01 RID: 7937 RVA: 0x00186C50 File Offset: 0x00185C50
		public virtual int ᜇ()
		{
			int num = 5;
			switch (0)
			{
			default:
				for (;;)
				{
					char c = '\0';
					char c2 = '\0';
					char c3 = '\0';
					int num2 = 0;
					int num3 = 63;
					for (;;)
					{
						int num4;
						int num5;
						int num6;
						string text;
						switch (num3)
						{
						case 0:
							this.ᜰ = this.ᜰ.ToLower();
							num3 = 127;
							continue;
						case 1:
							if (c2 == '.')
							{
								num3 = 133;
								continue;
							}
							goto IL_15B9;
						case 2:
							this.ᜁ((int)c2);
							num3 = 97;
							continue;
						case 3:
							goto IL_1096;
						case 4:
							goto IL_15B9;
						case 5:
							num3 = 105;
							continue;
						case 6:
							if (num4 != -1)
							{
								num3 = 119;
								continue;
							}
							goto IL_052F;
						case 7:
							this.ᜱ = -1;
							num5 = 100;
							num3 = 13;
							continue;
						case 8:
							goto IL_15B9;
						case 9:
							if (num4 == -1)
							{
								num3 = 129;
								continue;
							}
							goto IL_15B9;
						case 10:
							if (this.ᜤ[(int)c2] == 8)
							{
								num3 = 185;
								continue;
							}
							num3 = 100;
							continue;
						case 11:
							goto IL_15B9;
						case 12:
							goto IL_1294;
						case 13:
							goto IL_15B9;
						case 14:
							this.ᜮ.Append(c2);
							num5 = 3;
							num3 = 181;
							continue;
						case 15:
							num3 = 163;
							continue;
						case 16:
							if (num4 != -1)
							{
								num3 = 2;
								continue;
							}
							goto IL_0C2C;
						case 17:
							goto IL_15B9;
						case 18:
							num3 = 175;
							continue;
						case 19:
							this.ᜮ.Append(c2);
							num3 = 205;
							continue;
						case 20:
							goto IL_15B9;
						case 21:
							if (num4 != -1)
							{
								num3 = 266;
								continue;
							}
							goto IL_0B83;
						case 22:
							num3 = 36;
							continue;
						case 23:
							if (c2 == '/')
							{
								num3 = 242;
								continue;
							}
							num3 = 6;
							continue;
						case 24:
							this.ᜁ((int)c2);
							num3 = 78;
							continue;
						case 25:
							this.ᜱ = -2;
							this.ᜮ.Append(c2);
							num3 = 252;
							continue;
						case 26:
							if (num4 != -1)
							{
								num3 = 142;
								continue;
							}
							goto IL_1096;
						case 27:
							num3 = 264;
							continue;
						case 28:
							num3 = 221;
							continue;
						case 29:
							this.ᜮ.Append('\r');
							num3 = 79;
							continue;
						case 30:
							if (1 == this.ᜤ[(int)c])
							{
								num3 = 34;
								continue;
							}
							goto IL_1589;
						case 31:
							if (c2 == '*')
							{
								num3 = 164;
								continue;
							}
							goto IL_1294;
						case 32:
							if (num4 != -1)
							{
								num3 = 24;
								continue;
							}
							goto IL_0F87;
						case 33:
							if (c2 >= '0')
							{
								num3 = 88;
								continue;
							}
							goto IL_04E7;
						case 34:
							this.ᜱ = 46;
							num3 = 231;
							continue;
						case 35:
							this.ᜱ = (int)c2;
							num5 = 100;
							num3 = 198;
							continue;
						case 36:
							if (this.ᜱ == -3)
							{
								num3 = 5;
								continue;
							}
							goto IL_1C10;
						case 37:
							goto IL_15B9;
						case 38:
							num3 = 131;
							continue;
						case 39:
							num5 = 10;
							num3 = 44;
							continue;
						case 40:
							if (c2 == 'a')
							{
								num3 = 85;
								continue;
							}
							num3 = 246;
							continue;
						case 41:
							num3 = 30;
							continue;
						case 42:
							num3 = 57;
							continue;
						case 43:
							num3 = 89;
							continue;
						case 44:
							goto IL_15B9;
						case 45:
							goto IL_0CBD;
						case 46:
							if (c2 == '/')
							{
								num3 = 228;
								continue;
							}
							num3 = 111;
							continue;
						case 47:
							if (c2 <= '7')
							{
								num3 = 152;
								continue;
							}
							goto IL_04E7;
						case 48:
							this.ᜮ.Append(c2);
							this.ᜱ = -3;
							num5 = 1;
							num3 = 96;
							continue;
						case 49:
							this.ᜮ.Append(c2);
							this.ᜱ = -3;
							num5 = 1;
							num3 = 114;
							continue;
						case 50:
							goto IL_15B9;
						case 51:
							goto IL_15B9;
						case 52:
							if (num4 == -1)
							{
								num3 = 7;
								continue;
							}
							num3 = 237;
							continue;
						case 53:
							goto IL_0753;
						case 54:
							num3 = 219;
							continue;
						case 55:
							if (this.ᜀ(num4))
							{
								num3 = 83;
								continue;
							}
							num3 = 166;
							continue;
						case 56:
							if (c2 == 'v')
							{
								num3 = 171;
								continue;
							}
							num3 = 33;
							continue;
						case 57:
							if (char.IsNumber(c2))
							{
								num3 = 76;
								continue;
							}
							goto IL_1A1A;
						case 58:
							if (num4 != -1)
							{
								num3 = 54;
								continue;
							}
							goto IL_0CBD;
						case 59:
							goto IL_0F00;
						case 60:
							goto IL_15B9;
						case 61:
							num3 = 189;
							continue;
						case 62:
							goto IL_15B9;
						case 63:
							if (this.ᜩ)
							{
								num3 = 167;
								continue;
							}
							this.ᜱ = -4;
							num5 = 0;
							this.ᜯ = 0.0;
							this.ᜰ = null;
							this.ᜮ.Length = 0;
							num3 = 59;
							continue;
						case 64:
							goto IL_15B9;
						case 65:
							num3 = 247;
							continue;
						case 66:
							goto IL_15B9;
						case 67:
							if (num4 != -1)
							{
								num3 = 38;
								continue;
							}
							goto IL_1140;
						case 68:
							goto IL_15B9;
						case 69:
							goto IL_15B9;
						case 70:
							if (c2 == '-')
							{
								num3 = 98;
								continue;
							}
							this.ᜮ.Append(c2);
							num3 = 207;
							continue;
						case 71:
							if (num5 == 100)
							{
								num3 = 22;
								continue;
							}
							goto IL_0F00;
						case 72:
							this.ᜮ.Append('\n');
							num3 = 192;
							continue;
						case 73:
							goto IL_15B9;
						case 74:
							goto IL_103B;
						case 75:
							goto IL_15B9;
						case 76:
							this.ᜮ.Append(c2);
							num3 = 220;
							continue;
						case 77:
							if (c2 != '*')
							{
								num3 = 23;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0587;
							default:
								if (false)
								{
								}
								num3 = 215;
								continue;
							}
							break;
						case 78:
							goto IL_0F87;
						case 79:
							goto IL_15B9;
						case 80:
							if (this.ᜤ[(int)c2] == 16)
							{
								num3 = 25;
								continue;
							}
							num3 = 10;
							continue;
						case 81:
							this.ᜮ.Append('\t');
							num3 = 173;
							continue;
						case 82:
							goto IL_1257;
						case 83:
							this.ᜮ.Append(c2);
							num3 = 204;
							continue;
						case 84:
							if (c2 == '-')
							{
								num3 = 53;
								continue;
							}
							this.ᜮ.Append(c2);
							num3 = 1;
							continue;
						case 85:
							this.ᜮ.Append(7);
							num3 = 120;
							continue;
						case 86:
							this.ᜮ.Append(12);
							num3 = 186;
							continue;
						case 87:
							num5 = 8;
							num3 = 11;
							continue;
						case 88:
							num3 = 47;
							continue;
						case 89:
							if (c2 != '\r')
							{
								num3 = 199;
								continue;
							}
							goto IL_14AD;
						case 90:
							if (this.ᜦ)
							{
								num3 = 200;
								continue;
							}
							goto IL_0DD4;
						case 91:
							goto IL_15B9;
						case 92:
							this.ᜁ((int)c2);
							num3 = 196;
							continue;
						case 93:
							goto IL_15B9;
						case 94:
							if (char.IsNumber(c2))
							{
								num3 = 19;
								continue;
							}
							goto IL_119E;
						case 95:
							goto IL_052F;
						case 96:
							goto IL_15B9;
						case 97:
							goto IL_0C2C;
						case 98:
							goto IL_0587;
						case 99:
							if (c2 == '.')
							{
								num3 = 116;
								continue;
							}
							goto IL_0B5E;
						case 100:
							if (!this.ᜧ)
							{
								num3 = 238;
								continue;
							}
							goto IL_0BA4;
						case 101:
							num3 = 155;
							continue;
						case 102:
							goto IL_051A;
						case 103:
							if (this.ᜤ[(int)c2] == 2)
							{
								num3 = 201;
								continue;
							}
							goto IL_0B5E;
						case 104:
							this.ᜱ = -1;
							num5 = 100;
							num3 = 184;
							continue;
						case 105:
							if (this.ᜨ)
							{
								num3 = 0;
								continue;
							}
							goto IL_1C10;
						case 106:
							goto IL_15B9;
						case 107:
							goto IL_15B9;
						case 108:
							if (this.ᜤ[(int)c2] == 4)
							{
								num3 = 169;
								continue;
							}
							num3 = 197;
							continue;
						case 109:
							goto IL_0AC3;
						case 110:
							if (c2 == '\n')
							{
								num3 = 233;
								continue;
							}
							num3 = 144;
							continue;
						case 111:
							if (c2 != '*')
							{
								num3 = 235;
								continue;
							}
							goto IL_15B9;
						case 112:
							if (c2 == '\r')
							{
								num3 = 74;
								continue;
							}
							goto IL_15B9;
						case 113:
							num3 = 94;
							continue;
						case 114:
							goto IL_15B9;
						case 115:
							if (c2 == '\n')
							{
								num3 = 128;
								continue;
							}
							num3 = 9;
							continue;
						case 116:
							num3 = 103;
							continue;
						case 117:
							num3 = 139;
							continue;
						case 118:
							goto IL_054C;
						case 119:
							goto IL_15A1;
						case 120:
							goto IL_15B9;
						case 121:
							if (num4 != -1)
							{
								num3 = 27;
								continue;
							}
							goto IL_0AC3;
						case 122:
							num5 = 4;
							num3 = 93;
							continue;
						case 123:
							goto IL_15B9;
						case 124:
							goto IL_14AD;
						case 125:
							if (num4 == -1)
							{
								num3 = 262;
								continue;
							}
							num5 = 6;
							num3 = 40;
							continue;
						case 126:
							num3 = 259;
							continue;
						case 127:
							goto IL_1405;
						case 128:
							this.ᜪ++;
							num3 = 62;
							continue;
						case 129:
							this.ᜱ = -1;
							num5 = 100;
							num3 = 106;
							continue;
						case 130:
							goto IL_15B9;
						case 131:
							if (this.ᜤ[(int)c2] == 16)
							{
								num3 = 216;
								continue;
							}
							goto IL_1140;
						case 132:
							this.ᜱ = 10;
							num3 = 110;
							continue;
						case 133:
							num5 = 4;
							num3 = 190;
							continue;
						case 134:
							goto IL_15B9;
						case 135:
							if (c2 == '\r')
							{
								num3 = 256;
								continue;
							}
							goto IL_15B9;
						case 136:
							if (num4 == -1)
							{
								num3 = 104;
								continue;
							}
							num3 = 210;
							continue;
						case 137:
							this.ᜱ = -1;
							num5 = 100;
							num3 = 177;
							continue;
						case 138:
							if (c2 == '\n')
							{
								num3 = 124;
								continue;
							}
							num3 = 260;
							continue;
						case 139:
							if (c2 != c3)
							{
								num3 = 43;
								continue;
							}
							goto IL_14AD;
						case 140:
							num3 = 112;
							continue;
						case 141:
							goto IL_15B9;
						case 142:
							this.ᜁ((int)c2);
							num3 = 3;
							continue;
						case 143:
							goto IL_15B9;
						case 144:
							if (c2 == '\r')
							{
								num3 = 87;
								continue;
							}
							goto IL_15B9;
						case 145:
							if (c2 == 'f')
							{
								num3 = 86;
								continue;
							}
							num3 = 208;
							continue;
						case 146:
							if (num4 != -1)
							{
								num3 = 117;
								continue;
							}
							goto IL_14AD;
						case 147:
							goto IL_15B9;
						case 148:
							if (num4 == -1)
							{
								num3 = 137;
								continue;
							}
							num3 = 46;
							continue;
						case 149:
							num3 = 263;
							continue;
						case 150:
							num3 = 206;
							continue;
						case 151:
							if (num4 == -1)
							{
								num3 = 245;
								continue;
							}
							this.ᜁ((int)c2);
							num5 = 6;
							num3 = 147;
							continue;
						case 152:
							num2 = (int)(c2 - '0');
							num5 = 14;
							num3 = 134;
							continue;
						case 153:
							if (c2 == 'r')
							{
								num3 = 29;
								continue;
							}
							num3 = 176;
							continue;
						case 154:
							goto IL_15B9;
						case 155:
							if (this.ᜤ[(int)c2] == 1)
							{
								num3 = 230;
								continue;
							}
							goto IL_0886;
						case 156:
							goto IL_15B9;
						case 157:
							goto IL_15B9;
						case 158:
							num3 = 70;
							continue;
						case 159:
							goto IL_0D50;
						case 160:
							goto IL_15B9;
						case 161:
							switch (num6)
							{
							case 0:
								num3 = 52;
								continue;
							case 1:
								num3 = 55;
								continue;
							case 2:
								num3 = 236;
								continue;
							case 3:
								num3 = 227;
								continue;
							case 4:
								num3 = 58;
								continue;
							case 5:
								num3 = 67;
								continue;
							case 6:
								num3 = 146;
								continue;
							case 7:
								num3 = 136;
								continue;
							case 8:
								num3 = 182;
								continue;
							case 9:
								num3 = 254;
								continue;
							case 10:
								num3 = 77;
								continue;
							case 11:
								num3 = 148;
								continue;
							case 12:
								num3 = 31;
								continue;
							case 13:
								num3 = 125;
								continue;
							case 14:
								num3 = 121;
								continue;
							default:
								num3 = 211;
								continue;
							}
							break;
						case 162:
							num3 = 194;
							continue;
						case 163:
							if (c2 == '\r')
							{
								num3 = 118;
								continue;
							}
							goto IL_15B9;
						case 164:
							num5 = 11;
							num3 = 12;
							continue;
						case 165:
							if (text.Equals(PdfNamedAction.b("꺂ꮄ", num)))
							{
								num3 = 212;
								continue;
							}
							num3 = 168;
							continue;
						case 166:
							if (num4 != -1)
							{
								num3 = 226;
								continue;
							}
							goto IL_0D50;
						case 167:
							goto IL_047A;
						case 168:
							if (text.Equals(PdfNamedAction.b("궂", num)))
							{
								num3 = 41;
								continue;
							}
							goto IL_1589;
						case 169:
							num5 = 7;
							num3 = 50;
							continue;
						case 170:
							if (num4 != -1)
							{
								num3 = 162;
								continue;
							}
							goto IL_119E;
						case 171:
							this.ᜮ.Append(11);
							num3 = 8;
							continue;
						case 172:
							goto IL_15B9;
						case 173:
							goto IL_15B9;
						case 174:
						{
							int num7;
							num2 = num7;
							num3 = 157;
							continue;
						}
						case 175:
							if (c2 == '\n')
							{
								num3 = 82;
								continue;
							}
							goto IL_051A;
						case 176:
							if (c2 == 't')
							{
								num3 = 81;
								continue;
							}
							num3 = 56;
							continue;
						case 177:
							goto IL_15B9;
						case 178:
						{
							int num7;
							if (num7 < 256)
							{
								num3 = 174;
								continue;
							}
							this.ᜮ.Append((char)num2);
							this.ᜮ.Append(c2);
							num5 = 6;
							num3 = 75;
							continue;
						}
						case 179:
							if (c2 == '.')
							{
								num3 = 45;
								continue;
							}
							this.ᜮ.Append(c2);
							num5 = 5;
							num3 = 20;
							continue;
						case 180:
							num3 = 84;
							continue;
						case 181:
							goto IL_15B9;
						case 182:
							if (c2 != '\n')
							{
								num3 = 150;
								continue;
							}
							goto IL_18E9;
						case 183:
							if (this.ᜤ[(int)c2] == 4)
							{
								num3 = 126;
								continue;
							}
							goto IL_0961;
						case 184:
							goto IL_15B9;
						case 185:
							if (true)
							{
							}
							c3 = c2;
							this.ᜱ = (int)c2;
							num5 = 6;
							num3 = 4;
							continue;
						case 186:
							goto IL_15B9;
						case 187:
							if (num4 != -1)
							{
								num3 = 92;
								continue;
							}
							goto IL_12E4;
						case 188:
							if (this.ᜤ[(int)c2] == 0)
							{
								num3 = 35;
								continue;
							}
							num3 = 248;
							continue;
						case 189:
							if (this.ᜤ[(int)c2] == 16)
							{
								num3 = 180;
								continue;
							}
							goto IL_0753;
						case 190:
							goto IL_15B9;
						case 191:
							goto IL_15B9;
						case 192:
							goto IL_15B9;
						case 193:
							if (this.ᜤ[(int)c2] == 4)
							{
								num3 = 42;
								continue;
							}
							goto IL_1A1A;
						case 194:
							if (this.ᜤ[(int)c2] == 4)
							{
								num3 = 113;
								continue;
							}
							goto IL_119E;
						case 195:
							goto IL_15B9;
						case 196:
							goto IL_12E4;
						case 197:
							if (this.ᜤ[(int)c2] == 1)
							{
								num3 = 49;
								continue;
							}
							num3 = 80;
							continue;
						case 198:
							goto IL_15B9;
						case 199:
							num3 = 138;
							continue;
						case 200:
							goto IL_0BA4;
						case 201:
							this.ᜮ.Append(c2);
							num3 = 68;
							continue;
						case 202:
							if (c2 == '/')
							{
								num3 = 39;
								continue;
							}
							goto IL_0DD4;
						case 203:
							goto IL_15B9;
						case 204:
							goto IL_15B9;
						case 205:
							goto IL_15B9;
						case 206:
							if (num4 != -1)
							{
								num3 = 257;
								continue;
							}
							goto IL_18E9;
						case 207:
							if (c2 == '.')
							{
								num3 = 217;
								continue;
							}
							num5 = 3;
							num3 = 143;
							continue;
						case 208:
							if (c2 == 'n')
							{
								num3 = 72;
								continue;
							}
							num3 = 153;
							continue;
						case 209:
							goto IL_15B9;
						case 210:
							if (c2 != '\n')
							{
								num3 = 15;
								continue;
							}
							goto IL_054C;
						case 211:
							num3 = 154;
							continue;
						case 212:
							this.ᜁ(46);
							this.ᜱ = 45;
							num3 = 224;
							continue;
						case 213:
							this.ᜮ.Append('\b');
							num3 = 141;
							continue;
						case 214:
							if (this.ᜥ)
							{
								num3 = 132;
								continue;
							}
							num3 = 135;
							continue;
						case 215:
							num5 = 12;
							num3 = 60;
							continue;
						case 216:
							num3 = 218;
							continue;
						case 217:
							num5 = 4;
							num3 = 209;
							continue;
						case 218:
							if (c2 != '-')
							{
								num3 = 149;
								continue;
							}
							goto IL_1140;
						case 219:
							if (this.ᜤ[(int)c2] == 16)
							{
								num3 = 241;
								continue;
							}
							goto IL_0CBD;
						case 220:
							goto IL_15B9;
						case 221:
							if (this.ᜤ[(int)c2] == 16)
							{
								num3 = 158;
								continue;
							}
							goto IL_155E;
						case 222:
							goto IL_15B9;
						case 223:
							goto IL_15B9;
						case 224:
							goto IL_18FE;
						case 225:
							goto IL_0C4D;
						case 226:
							this.ᜁ((int)c2);
							num3 = 159;
							continue;
						case 227:
							if (num4 != -1)
							{
								num3 = 61;
								continue;
							}
							goto IL_0753;
						case 228:
							num5 = 0;
							num3 = 130;
							continue;
						case 229:
							num5 = 2;
							num3 = 223;
							continue;
						case 230:
							this.ᜮ.Append(c2);
							num3 = 172;
							continue;
						case 231:
							goto IL_18FE;
						case 232:
							goto IL_15B9;
						case 233:
							num5 = 100;
							num3 = 258;
							continue;
						case 234:
							if (c2 == '.')
							{
								num3 = 122;
								continue;
							}
							num5 = 3;
							num3 = 64;
							continue;
						case 235:
							num5 = 12;
							num3 = 160;
							continue;
						case 236:
							if (num4 != -1)
							{
								num3 = 28;
								continue;
							}
							goto IL_155E;
						case 237:
							if (c2 > 'ÿ')
							{
								num3 = 48;
								continue;
							}
							num3 = 108;
							continue;
						case 238:
							num3 = 90;
							continue;
						case 239:
							num5 = 13;
							num3 = 222;
							continue;
						case 240:
							goto IL_15B9;
						case 241:
							num3 = 244;
							continue;
						case 242:
							num5 = 7;
							num3 = 107;
							continue;
						case 243:
							if (c2 != '\r')
							{
								num3 = 18;
								continue;
							}
							goto IL_1257;
						case 244:
							if (c2 != '-')
							{
								num3 = 225;
								continue;
							}
							goto IL_0CBD;
						case 245:
							this.ᜰ = this.ᜮ.ToString();
							num5 = 100;
							num3 = 73;
							continue;
						case 246:
							if (c2 == 'b')
							{
								num3 = 213;
								continue;
							}
							num3 = 145;
							continue;
						case 247:
						{
							if (c2 > '7')
							{
								num3 = 109;
								continue;
							}
							int num7 = num2 * 8 + (int)(c2 - '0');
							num3 = 178;
							continue;
						}
						case 248:
							if (c2 != '\n')
							{
								num3 = 140;
								continue;
							}
							goto IL_103B;
						case 249:
							goto IL_18E9;
						case 250:
							if (char.IsNumber(c2))
							{
								num3 = 101;
								continue;
							}
							goto IL_0886;
						case 251:
							goto IL_15B9;
						case 252:
							if (c2 == '-')
							{
								num3 = 229;
								continue;
							}
							num3 = 234;
							continue;
						case 253:
							goto IL_0B83;
						case 254:
							if (c2 != '\n')
							{
								num3 = 255;
								continue;
							}
							goto IL_1096;
						case 255:
							num3 = 26;
							continue;
						case 256:
							num5 = 9;
							num3 = 37;
							continue;
						case 257:
							this.ᜁ((int)c2);
							num3 = 249;
							continue;
						case 258:
							goto IL_15B9;
						case 259:
							if (char.IsNumber(c2))
							{
								num3 = 14;
								continue;
							}
							goto IL_0961;
						case 260:
							if (c2 == '\\')
							{
								num3 = 239;
								continue;
							}
							this.ᜮ.Append(c2);
							num3 = 123;
							continue;
						case 261:
							goto IL_15B9;
						case 262:
							this.ᜰ = this.ᜮ.ToString();
							num5 = 100;
							num3 = 232;
							continue;
						case 263:
							if (c2 == '.')
							{
								num3 = 265;
								continue;
							}
							this.ᜮ.Append(c2);
							num3 = 191;
							continue;
						case 264:
							if (c2 >= '0')
							{
								num3 = 65;
								continue;
							}
							goto IL_0AC3;
						case 265:
							goto IL_1140;
						case 266:
							this.ᜁ((int)c2);
							num3 = 253;
							continue;
						}
						break;
						IL_04E7:
						this.ᜮ.Append(c2);
						num3 = 69;
						continue;
						IL_051A:
						num5 = 100;
						num3 = 66;
						continue;
						IL_052F:
						this.ᜱ = 47;
						num5 = 100;
						num3 = 195;
						continue;
						IL_054C:
						this.ᜁ((int)c2);
						num5 = 0;
						num3 = 261;
						continue;
						try
						{
							IL_0C2C:
							this.ᜯ = double.Parse(this.ᜮ.ToString());
							goto IL_06E7;
						}
						catch (FormatException)
						{
							goto IL_06E7;
						}
						goto IL_0C4D;
						IL_06E7:
						num5 = 100;
						num3 = 51;
						continue;
						IL_0753:
						num3 = 250;
						continue;
						IL_0886:
						num3 = 99;
						continue;
						IL_0961:
						num3 = 187;
						continue;
						IL_0AC3:
						this.ᜮ.Append((char)num2);
						num3 = 151;
						continue;
						IL_0B5E:
						num3 = 170;
						continue;
						IL_0BA4:
						num3 = 202;
						continue;
						try
						{
							IL_0B83:
							this.ᜯ = double.Parse(this.ᜮ.ToString());
							goto IL_0F72;
						}
						catch (FormatException)
						{
							goto IL_0F72;
						}
						goto IL_0BA4;
						IL_0F72:
						num5 = 100;
						num3 = 91;
						continue;
						IL_0C4D:
						num3 = 179;
						continue;
						IL_0CBD:
						num3 = 193;
						continue;
						IL_0D50:
						this.ᜰ = this.ᜮ.ToString();
						num5 = 100;
						num3 = 251;
						continue;
						IL_0DD4:
						num3 = 188;
						continue;
						IL_0F00:
						num4 = this.ᜁ();
						c = c2;
						c2 = (char)num4;
						num6 = num5;
						num3 = 161;
						continue;
						IL_0F87:
						text = this.ᜮ.ToString();
						num3 = 165;
						continue;
						IL_103B:
						this.ᜪ++;
						num3 = 214;
						continue;
						IL_1096:
						num5 = 0;
						num3 = 17;
						continue;
						IL_1140:
						num3 = 21;
						continue;
						IL_119E:
						num3 = 16;
						continue;
						IL_1257:
						this.ᜁ((int)c2);
						num3 = 102;
						continue;
						IL_1294:
						num3 = 115;
						continue;
						IL_12E4:
						this.ᜱ = 45;
						num5 = 100;
						num3 = 156;
						continue;
						IL_14AD:
						this.ᜰ = this.ᜮ.ToString();
						num3 = 243;
						continue;
						IL_155E:
						num3 = 183;
						continue;
						IL_0587:
						goto IL_155E;
						IL_15A1:
						this.ᜁ((int)c2);
						num3 = 95;
						continue;
						try
						{
							IL_1589:
							this.ᜯ = double.Parse(text);
							goto IL_18FE;
						}
						catch (FormatException)
						{
							goto IL_18FE;
						}
						goto IL_15A1;
						IL_15B9:
						num3 = 71;
						continue;
						IL_18E9:
						num5 = 100;
						num3 = 203;
						continue;
						IL_18FE:
						num5 = 100;
						num3 = 240;
						continue;
						IL_1A1A:
						num3 = 32;
					}
				}
				IL_047A:
				this.ᜩ = false;
				return this.ᜱ;
				IL_1405:
				IL_1C10:
				return this.ᜱ;
			}
		}

		// Token: 0x06001F02 RID: 7938 RVA: 0x0018889C File Offset: 0x0018789C
		public virtual void ᜄ(int A_0)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0083;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 1:
					return;
				case 2:
					if (A_0 <= 255)
					{
						goto IL_0083;
					}
					return;
				case 3:
					this.ᜤ[A_0] = 0;
					num = 1;
					continue;
				case 4:
					num = 2;
					continue;
				}
				if (A_0 >= 0)
				{
					num = 4;
					continue;
				}
				break;
				IL_0083:
				num = 3;
			}
		}

		// Token: 0x06001F03 RID: 7939 RVA: 0x00188938 File Offset: 0x00187938
		public virtual void ᜂ(int A_0, int A_1)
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
			this.ᜀ(A_0, A_1, 0);
		}

		// Token: 0x06001F04 RID: 7940 RVA: 0x0018897C File Offset: 0x0018797C
		public virtual void ᜆ()
		{
			for (;;)
			{
				IL_0046:
				int num = 48;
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
						if (true)
						{
						}
						switch (num2)
						{
						case 0:
							goto IL_0068;
						case 1:
							if (num > 57)
							{
								num2 = 0;
								continue;
							}
							goto IL_006A;
						case 2:
							goto IL_0053;
						case 3:
							goto IL_0053;
						}
						goto IL_0046;
						IL_0053:
						num2 = 1;
						continue;
					}
					IL_006A:
					this.ᜤ[num] = 16;
					num++;
					num2 = 2;
				}
			}
			IL_0068:
			this.ᜤ[46] = 16;
			this.ᜤ[45] = 16;
		}

		// Token: 0x06001F05 RID: 7941 RVA: 0x00188A24 File Offset: 0x00187A24
		public virtual void ᜃ()
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0054:
				num = 1;
				break;
			case 1:
				goto IL_0020;
			default:
				goto IL_0020;
			}
			for (;;)
			{
				IL_0038:
				switch (num)
				{
				case 0:
					return;
				case 1:
					this.ᜩ = true;
					num = 0;
					continue;
				case 2:
					goto IL_002E;
				}
				goto IL_004A;
			}
			IL_002E:
			if (true)
			{
			}
			IL_004A:
			if (this.ᜱ != -4)
			{
				goto IL_0054;
			}
			return;
			IL_0020:
			if (false)
			{
			}
			num = 2;
			goto IL_0038;
		}

		// Token: 0x06001F06 RID: 7942 RVA: 0x00188AA0 File Offset: 0x00187AA0
		public virtual void ᜃ(int A_0)
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜤ[A_0] = 8;
					num = 3;
					continue;
				case 1:
					if (A_0 <= 255)
					{
						goto IL_0083;
					}
					return;
				case 2:
					num = 1;
					continue;
				case 3:
					return;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0083;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				}
				if (A_0 >= 0)
				{
					if (true)
					{
					}
					num = 2;
					continue;
				}
				break;
				IL_0083:
				num = 0;
			}
		}

		// Token: 0x06001F07 RID: 7943 RVA: 0x00188B3C File Offset: 0x00187B3C
		public virtual void ᜂ()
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
			this.ᜂ(0, 255);
		}

		// Token: 0x06001F08 RID: 7944 RVA: 0x00188B84 File Offset: 0x00187B84
		public virtual void ᜃ(bool A_0)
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
			this.ᜧ = A_0;
		}

		// Token: 0x06001F09 RID: 7945 RVA: 0x00188BC8 File Offset: 0x00187BC8
		public virtual void ᜁ(bool A_0)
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
			this.ᜦ = A_0;
		}

		// Token: 0x06001F0A RID: 7946 RVA: 0x00188C0C File Offset: 0x00187C0C
		public virtual string ᜅ()
		{
			int num = 5;
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder(PdfNamedAction.b("힂\uea84\uec86\uec88\ue58a회", num));
				int num2 = this.ᜱ;
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_012A;
					case 1:
						switch (num2)
						{
						case -4:
							stringBuilder.Append(PdfNamedAction.b("춂쪄펆솈슊쎌좎", num));
							num3 = 11;
							continue;
						case -3:
							stringBuilder.Append(this.ᜰ);
							num3 = 4;
							continue;
						case -2:
							stringBuilder.Append(PdfNamedAction.b("\ued82\uf084\uea86\ueb88\uee8aﾌ늎", num));
							stringBuilder.Append(this.ᜯ);
							num3 = 2;
							continue;
						case -1:
							stringBuilder.Append(PdfNamedAction.b("욂쪄솆", num));
							num3 = 6;
							continue;
						default:
							num3 = 14;
							continue;
						}
						break;
					case 2:
						goto IL_009D;
					case 3:
						if (num2 != 10)
						{
							num3 = 15;
							continue;
						}
						stringBuilder.Append(PdfNamedAction.b("욂쪄쮆", num));
						num3 = 13;
						continue;
					case 4:
						goto IL_009D;
					case 5:
						goto IL_01BE;
					case 6:
						goto IL_009D;
					case 7:
						stringBuilder.Append(PdfNamedAction.b("\uf282\uf084\ue886ﶈ\uee8a\ue98c꾎\ue290\ue792\ue794ﺖ\uf798ﲚꂜ", num));
						stringBuilder.Append(this.ᜰ);
						num3 = 0;
						continue;
					case 8:
						num3 = 10;
						continue;
					case 9:
						goto IL_009D;
					case 10:
						if (this.ᜤ[this.ᜱ] == 8)
						{
							num3 = 7;
							continue;
						}
						stringBuilder.Append('\'');
						stringBuilder.Append((char)this.ᜱ);
						stringBuilder.Append('\'');
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_025C;
						default:
							if (false)
							{
							}
							num3 = 5;
							continue;
						}
						break;
					case 11:
						goto IL_009D;
					case 12:
						if (this.ᜱ > 0)
						{
							num3 = 8;
							continue;
						}
						goto IL_025C;
					case 13:
						goto IL_009D;
					case 14:
						num3 = 3;
						continue;
					case 15:
						num3 = 9;
						continue;
					}
					break;
					IL_009D:
					num3 = 12;
				}
			}
			IL_012A:
			IL_01BE:
			IL_025C:
			if (true)
			{
			}
			stringBuilder.Append(PdfNamedAction.b("\ude82ꦄꞆ얈\ue28a\ue38c\uea8e놐", num));
			stringBuilder.Append(this.ᜪ);
			return stringBuilder.ToString();
		}

		// Token: 0x06001F0B RID: 7947 RVA: 0x00188EA8 File Offset: 0x00187EA8
		public virtual void ᜁ(int A_0, int A_1)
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
			this.ᜀ(A_0, A_1, 2);
		}

		// Token: 0x06001F0C RID: 7948 RVA: 0x00188EEC File Offset: 0x00187EEC
		public virtual void ᜀ(int A_0, int A_1)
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
			this.ᜀ(A_0, A_1, 1);
		}

		// Token: 0x04001AF9 RID: 6905
		private const string ᜀ = "Token[";

		// Token: 0x04001AFA RID: 6906
		private const string ᜁ = "NOTHING";

		// Token: 0x04001AFB RID: 6907
		private int \u2593\u0084\u0093\u0097;

		// Token: 0x04001AFC RID: 6908
		private const string ᜂ = "number=";

		// Token: 0x04001AFD RID: 6909
		private const string ᜃ = "EOF";

		// Token: 0x04001AFE RID: 6910
		private long \u25D9\u0094\u00A1\u008B;

		// Token: 0x04001AFF RID: 6911
		private const string ᜄ = "EOL";

		// Token: 0x04001B00 RID: 6912
		private const string ᜅ = "quoted string=";

		// Token: 0x04001B01 RID: 6913
		private const string ᜆ = "], Line ";

		// Token: 0x04001B02 RID: 6914
		private const string ᜇ = "-.";

		// Token: 0x04001B03 RID: 6915
		private const string ᜈ = ".";

		// Token: 0x04001B04 RID: 6916
		private const int ᜉ = -4;

		// Token: 0x04001B05 RID: 6917
		private const sbyte ᜊ = 0;

		// Token: 0x04001B06 RID: 6918
		private const sbyte ᜋ = 1;

		// Token: 0x04001B07 RID: 6919
		private const sbyte ᜌ = 2;

		// Token: 0x04001B08 RID: 6920
		private const sbyte ᜍ = 4;

		// Token: 0x04001B09 RID: 6921
		private const sbyte ᜎ = 8;

		// Token: 0x04001B0A RID: 6922
		private byte[] \u2593\u0093ª\u00A2;

		// Token: 0x04001B0B RID: 6923
		private const sbyte ᜏ = 16;

		// Token: 0x04001B0C RID: 6924
		private const int ᜐ = 0;

		// Token: 0x04001B0D RID: 6925
		private const int ᜑ = 1;

		// Token: 0x04001B0E RID: 6926
		private const int \u1712 = 2;

		// Token: 0x04001B0F RID: 6927
		private const int \u1713 = 3;

		// Token: 0x04001B10 RID: 6928
		private const int \u1714 = 4;

		// Token: 0x04001B11 RID: 6929
		private const int \u1715 = 5;

		// Token: 0x04001B12 RID: 6930
		private const int \u1716 = 6;

		// Token: 0x04001B13 RID: 6931
		private const int \u1717 = 7;

		// Token: 0x04001B14 RID: 6932
		private const int \u1718 = 8;

		// Token: 0x04001B15 RID: 6933
		private const int \u1719 = 9;

		// Token: 0x04001B16 RID: 6934
		private const int \u171A = 10;

		// Token: 0x04001B17 RID: 6935
		private const int \u171B = 11;

		// Token: 0x04001B18 RID: 6936
		private const int \u171C = 12;

		// Token: 0x04001B19 RID: 6937
		private const int \u171D = 13;

		// Token: 0x04001B1A RID: 6938
		private bool[] \u2460\u0097\u0097\u0095;

		// Token: 0x04001B1B RID: 6939
		private const int \u171E = 14;

		// Token: 0x04001B1C RID: 6940
		private const int ᜟ = 100;

		// Token: 0x04001B1D RID: 6941
		public const int ᜠ = -1;

		// Token: 0x04001B1E RID: 6942
		public const int ᜡ = 10;

		// Token: 0x04001B1F RID: 6943
		public const int ᜢ = -2;

		// Token: 0x04001B20 RID: 6944
		public const int ᜣ = -3;

		// Token: 0x04001B21 RID: 6945
		private int[] \u25D8\u00A4\u007F\u0080;

		// Token: 0x04001B22 RID: 6946
		private sbyte[] ᜤ = new sbyte[256];

		// Token: 0x04001B23 RID: 6947
		private bool ᜥ;

		// Token: 0x04001B24 RID: 6948
		private bool ᜦ;

		// Token: 0x04001B25 RID: 6949
		private bool ᜧ;

		// Token: 0x04001B26 RID: 6950
		private bool ᜨ;

		// Token: 0x04001B27 RID: 6951
		private bool ᜩ;

		// Token: 0x04001B28 RID: 6952
		private int ᜪ = 1;

		// Token: 0x04001B29 RID: 6953
		private spr\u238D.ᜆ ᜫ;

		// Token: 0x04001B2A RID: 6954
		private spr\u238D.ᜄ ᜬ;

		// Token: 0x04001B2B RID: 6955
		private spr\u238D.ᜀ ᜭ;

		// Token: 0x04001B2C RID: 6956
		private StringBuilder ᜮ;

		// Token: 0x04001B2D RID: 6957
		public double ᜯ;

		// Token: 0x04001B2E RID: 6958
		private long \u2460\u0087\u0083\u008D;

		// Token: 0x04001B2F RID: 6959
		public string ᜰ;

		// Token: 0x04001B30 RID: 6960
		public int ᜱ;
	}

	// Token: 0x0200048B RID: 1163
	public class ᜆ : StreamReader
	{
		// Token: 0x06001F0D RID: 7949 RVA: 0x00188F30 File Offset: 0x00187F30
		public ᜆ(Stream A_0, int A_1, Encoding A_2)
			: base(A_0, A_2)
		{
			this.ᜀ = new char[A_1];
			this.ᜁ = A_1;
		}

		// Token: 0x06001F0E RID: 7950 RVA: 0x00188F60 File Offset: 0x00187F60
		public ᜆ(Stream A_0, Encoding A_1)
			: base(A_0, A_1)
		{
			this.ᜀ = new char[this.ᜁ];
		}

		// Token: 0x06001F0F RID: 7951 RVA: 0x00188F90 File Offset: 0x00187F90
		public bool ᜀ()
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
			return false;
		}

		// Token: 0x06001F10 RID: 7952 RVA: 0x00188FCC File Offset: 0x00187FCC
		public void ᜁ(int A_0)
		{
			int num = 14;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			throw new IOException(PdfNamedAction.b("솋\uef8d\ue28f撚뒓秊\ue897ﾙ\uee9bﾝ풟쮡쮣좥\udba7誩춫\udcad햯銱\udab3\ud9b5첷骹\uddbb튽겿귁돃ꏅ곇", num));
		}

		// Token: 0x06001F11 RID: 7953 RVA: 0x00189024 File Offset: 0x00188024
		public void ᜃ()
		{
			int num = 19;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			throw new IOException(PdfNamedAction.b("\udc90\uf292\ue794ﲖ릘\uf49a\ued9c爵펠슢톤캦욨얪\udeac辮킰솲킴鞶ힸ풺즼龾ꃀ꿂꧄\ua8c6뻈껊꧌", num));
		}

		// Token: 0x06001F12 RID: 7954 RVA: 0x0018907C File Offset: 0x0018807C
		public virtual int ᜂ()
		{
			for (;;)
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 3;
						continue;
					case 2:
						goto IL_009D;
					case 3:
						if (this.ᜁ < this.ᜀ.Length)
						{
							if (true)
							{
							}
							num = 2;
							continue;
						}
						goto IL_009F;
					}
					if (this.ᜁ < 0)
					{
						goto IL_009F;
					}
					num = 0;
				}
				IL_009D:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0049;
				}
			}
			IL_0049:
			if (false)
			{
			}
			return (int)this.ᜀ[this.ᜁ++];
			IL_009F:
			return base.Read();
		}

		// Token: 0x06001F13 RID: 7955 RVA: 0x00189130 File Offset: 0x00188130
		public virtual int ᜁ(char[] A_0, int A_1, int A_2)
		{
			int num;
			for (;;)
			{
				num = this.ᜀ.Length - this.ᜁ;
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00DF;
					case 1:
						if (num > 0)
						{
							num2 = 10;
							continue;
						}
						goto IL_007B;
					case 2:
						if (num == 0)
						{
							num2 = 3;
							continue;
						}
						return num;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_00D3;
						}
						break;
					case 4:
						return 0;
					case 5:
						if (true)
						{
						}
						goto IL_007B;
					case 6:
						num2 = 2;
						continue;
					case 7:
						if (A_2 <= 0)
						{
							num2 = 4;
							continue;
						}
						num2 = 1;
						continue;
					case 8:
						if (A_2 < num)
						{
							num2 = 12;
							continue;
						}
						goto IL_00DF;
					case 9:
						if (A_2 == -1)
						{
							num2 = 6;
							continue;
						}
						goto IL_00DB;
					case 10:
						num2 = 8;
						continue;
					case 11:
						if (A_2 > 0)
						{
							num2 = 13;
							continue;
						}
						return num;
					case 12:
						num = A_2;
						num2 = 0;
						continue;
					case 13:
						A_2 = base.Read(A_0, A_1, A_2);
						num2 = 9;
						continue;
					}
					break;
					IL_007B:
					num2 = 11;
					continue;
					IL_00DF:
					Array.Copy(this.ᜀ, this.ᜁ, A_0, A_1, num);
					A_2 -= num;
					A_1 += num;
					this.ᜁ += num;
					num2 = 5;
				}
			}
			return 0;
			IL_00D3:
			if (false)
			{
			}
			return -1;
			IL_00DB:
			return num + A_2;
		}

		// Token: 0x06001F14 RID: 7956 RVA: 0x001892C4 File Offset: 0x001882C4
		public bool ᜁ()
		{
			if (this.ᜁ < this.ᜀ.Length)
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
					return this.BaseStream.Position >= this.BaseStream.Length;
				}
			}
			return true;
		}

		// Token: 0x06001F15 RID: 7957 RVA: 0x00189330 File Offset: 0x00188330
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
			this.ᜁ--;
			this.ᜀ[this.ᜁ] = (char)A_0;
		}

		// Token: 0x06001F16 RID: 7958 RVA: 0x00189388 File Offset: 0x00188388
		public void ᜂ(char[] A_0, int A_1, int A_2)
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
			this.ᜀ(A_0, A_1, A_2);
		}

		// Token: 0x06001F17 RID: 7959 RVA: 0x001893CC File Offset: 0x001883CC
		public void ᜀ(char[] A_0)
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
			this.ᜀ(A_0, 0, A_0.Length - 1);
		}

		// Token: 0x06001F18 RID: 7960 RVA: 0x00189414 File Offset: 0x00188414
		private void ᜀ(char[] A_0, int A_1, int A_2)
		{
			for (;;)
			{
				IL_0034:
				int num = A_1 + A_2;
				int num2 = 2;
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
							return;
						case 1:
							if (num < A_1)
							{
								num2 = 0;
								continue;
							}
							if (true)
							{
							}
							this.ᜀ((int)A_0[num]);
							num--;
							num2 = 3;
							continue;
						case 2:
							goto IL_0042;
						case 3:
							goto IL_0042;
						}
						goto IL_0034;
					}
					IL_0042:
					num2 = 1;
				}
			}
		}

		// Token: 0x04001B31 RID: 6961
		private bool \u2609\u0097\u0090\u009E;

		// Token: 0x04001B32 RID: 6962
		private char[] ᜀ;

		// Token: 0x04001B33 RID: 6963
		private int[] \u2460\u0081\u009D\u0092;

		// Token: 0x04001B34 RID: 6964
		private string \u2460\u008D\u009B\u0095;

		// Token: 0x04001B35 RID: 6965
		private bool \u25D8\u009E\u008E\u008D;

		// Token: 0x04001B36 RID: 6966
		private int ᜁ = 1;
	}

	// Token: 0x0200048C RID: 1164
	public class ᜀ : BinaryReader
	{
		// Token: 0x06001F19 RID: 7961 RVA: 0x001894A4 File Offset: 0x001884A4
		public ᜀ(Stream A_0, int A_1)
			: base(A_0)
		{
			this.ᜀ = new byte[A_1];
			this.ᜁ = A_1;
		}

		// Token: 0x06001F1A RID: 7962 RVA: 0x001894D4 File Offset: 0x001884D4
		public ᜀ(Stream A_0)
			: base(A_0)
		{
			this.ᜀ = new byte[this.ᜁ];
		}

		// Token: 0x06001F1B RID: 7963 RVA: 0x00189500 File Offset: 0x00188500
		public bool ᜁ()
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
			return false;
		}

		// Token: 0x06001F1C RID: 7964 RVA: 0x0018953C File Offset: 0x0018853C
		public virtual int ᜀ()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜁ < this.ᜀ.Length)
					{
						num = 2;
						continue;
					}
					goto IL_009F;
				case 2:
					goto IL_009D;
				case 3:
					goto IL_007A;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_007A:
					num = 0;
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (this.ᜁ < 0)
					{
						goto IL_009F;
					}
					num = 3;
					break;
				}
			}
			IL_009D:
			return (int)this.ᜀ[this.ᜁ++];
			IL_009F:
			return base.Read();
		}

		// Token: 0x06001F1D RID: 7965 RVA: 0x001895F0 File Offset: 0x001885F0
		public virtual int ᜀ(sbyte[] A_0, int A_1, int A_2)
		{
			switch (0)
			{
			default:
			{
				int num2;
				for (;;)
				{
					int num = A_2 + A_1;
					byte[] array = spr\u238D.ᜁ(A_0);
					num2 = 0;
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							return num2;
						case 1:
							goto IL_00AA;
						case 2:
							goto IL_00DA;
						case 3:
							num3 = 8;
							continue;
						case 4:
							goto IL_00AA;
						case 5:
							if (A_1 < num)
							{
								if (true)
								{
								}
								num3 = 11;
								continue;
							}
							goto IL_0065;
						case 6:
							IL_014B:
							goto IL_00DA;
						case 7:
							goto IL_0065;
						case 8:
							if (A_1 >= num)
							{
								num3 = 12;
								continue;
							}
							array[A_1++] = this.ᜀ[this.ᜁ++];
							num2++;
							num3 = 4;
							continue;
						case 9:
						{
							int num4;
							if (num4 >= array.Length)
							{
								num3 = 0;
								continue;
							}
							A_0[num4] = (sbyte)array[num4];
							num4++;
							num3 = 6;
							continue;
						}
						case 10:
							if (this.ᜁ < this.ᜀ.Length)
							{
								num3 = 3;
								continue;
							}
							goto IL_014D;
						case 11:
							num2 += base.Read(array, A_1, num - A_1);
							num3 = 7;
							continue;
						case 12:
							goto IL_014D;
						}
						break;
						IL_0065:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_014B;
						default:
						{
							if (false)
							{
							}
							int num4 = 0;
							num3 = 2;
							continue;
						}
						}
						IL_00AA:
						num3 = 10;
						continue;
						IL_00DA:
						num3 = 9;
						continue;
						IL_014D:
						num3 = 5;
					}
				}
				return num2;
			}
			}
		}

		// Token: 0x06001F1E RID: 7966 RVA: 0x001897A4 File Offset: 0x001887A4
		public void ᜀ(int A_0)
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
					this.ᜁ--;
					break;
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜁ >= 0)
						{
							num = 1;
							continue;
						}
						return;
					case 1:
						this.ᜀ[this.ᜁ] = (byte)A_0;
						if (true)
						{
						}
						num = 2;
						continue;
					case 2:
						return;
					}
					break;
				}
			}
		}

		// Token: 0x06001F1F RID: 7967 RVA: 0x00189838 File Offset: 0x00188838
		public void ᜁ(byte[] A_0, int A_1, int A_2)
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
			this.ᜀ(A_0, A_1, A_2);
		}

		// Token: 0x06001F20 RID: 7968 RVA: 0x0018987C File Offset: 0x0018887C
		public void ᜀ(byte[] A_0)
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
			this.ᜀ(A_0, 0, A_0.Length - 1);
		}

		// Token: 0x06001F21 RID: 7969 RVA: 0x001898C4 File Offset: 0x001888C4
		public long ᜀ(long A_0)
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
			return this.BaseStream.Seek(A_0, SeekOrigin.Current) - this.BaseStream.Position;
		}

		// Token: 0x06001F22 RID: 7970 RVA: 0x00189918 File Offset: 0x00188918
		private void ᜀ(byte[] A_0, int A_1, int A_2)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0056:
				num = 1;
				break;
			default:
				if (false)
				{
				}
				goto IL_0034;
			}
			int num2;
			for (;;)
			{
				IL_001E:
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					if (num2 < A_1)
					{
						goto IL_0056;
					}
					this.ᜀ((int)A_0[num2]);
					num2--;
					num = 3;
					continue;
				case 1:
					return;
				case 2:
					goto IL_0042;
				case 3:
					goto IL_0042;
				}
				goto IL_0034;
				IL_0042:
				num = 0;
			}
			return;
			IL_0034:
			num2 = A_1 + A_2;
			num = 2;
			goto IL_001E;
		}

		// Token: 0x04001B37 RID: 6967
		private byte[] ᜀ;

		// Token: 0x04001B38 RID: 6968
		private float[] \u2593\u0082\u00AE\u0091;

		// Token: 0x04001B39 RID: 6969
		private int ᜁ = 1;
	}

	// Token: 0x0200048D RID: 1165
	public class ᜇ : IThreadRunnable
	{
		// Token: 0x06001F23 RID: 7971 RVA: 0x001899A8 File Offset: 0x001889A8
		public ᜇ()
		{
			this.ᜀ = new Thread(new ThreadStart(this.ᜁ));
		}

		// Token: 0x06001F24 RID: 7972 RVA: 0x001899D4 File Offset: 0x001889D4
		public ᜇ(string A_0)
		{
			this.ᜀ = new Thread(new ThreadStart(this.ᜁ));
			this.ᜀ(A_0);
		}

		// Token: 0x06001F25 RID: 7973 RVA: 0x00189A08 File Offset: 0x00188A08
		public ᜇ(ThreadStart A_0)
		{
			this.ᜀ = new Thread(A_0);
		}

		// Token: 0x06001F26 RID: 7974 RVA: 0x00189A28 File Offset: 0x00188A28
		public ᜇ(ThreadStart A_0, string A_1)
		{
			this.ᜀ = new Thread(A_0);
			this.ᜀ(A_1);
		}

		// Token: 0x06001F27 RID: 7975 RVA: 0x00189A50 File Offset: 0x00188A50
		public virtual void ᜁ()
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
		}

		// Token: 0x06001F28 RID: 7976 RVA: 0x00189A8C File Offset: 0x00188A8C
		public virtual void ᜉ()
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
			this.ᜀ.Start();
		}

		// Token: 0x06001F29 RID: 7977 RVA: 0x00189AD4 File Offset: 0x00188AD4
		public virtual void ᜆ()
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
			this.ᜀ.Interrupt();
		}

		// Token: 0x06001F2A RID: 7978 RVA: 0x00189B1C File Offset: 0x00188B1C
		public Thread ᜃ()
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
			return this.ᜀ;
		}

		// Token: 0x06001F2B RID: 7979 RVA: 0x00189B60 File Offset: 0x00188B60
		public void ᜀ(Thread A_0)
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

		// Token: 0x06001F2C RID: 7980 RVA: 0x00189BA4 File Offset: 0x00188BA4
		public string ᜄ()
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
			return this.ᜀ.Name;
		}

		// Token: 0x06001F2D RID: 7981 RVA: 0x00189BEC File Offset: 0x00188BEC
		public void ᜀ(string A_0)
		{
			int num = 0;
			for (;;)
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
					switch (num)
					{
					case 1:
						this.ᜀ.Name = A_0;
						num = 2;
						continue;
					case 2:
						return;
					}
					break;
				}
				IL_004A:
				if (this.ᜀ.Name == null)
				{
					num = 1;
					continue;
				}
				break;
				goto IL_004A;
			}
		}

		// Token: 0x06001F2E RID: 7982 RVA: 0x00189C70 File Offset: 0x00188C70
		public ThreadPriority ᜂ()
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
			return this.ᜀ.Priority;
		}

		// Token: 0x06001F2F RID: 7983 RVA: 0x00189CB8 File Offset: 0x00188CB8
		public void ᜀ(ThreadPriority A_0)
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
			this.ᜀ.Priority = A_0;
		}

		// Token: 0x06001F30 RID: 7984 RVA: 0x00189D00 File Offset: 0x00188D00
		public bool ᜅ()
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
			return this.ᜀ.IsAlive;
		}

		// Token: 0x06001F31 RID: 7985 RVA: 0x00189D48 File Offset: 0x00188D48
		public bool ᜈ()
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
			return this.ᜀ.IsBackground;
		}

		// Token: 0x06001F32 RID: 7986 RVA: 0x00189D90 File Offset: 0x00188D90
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
			this.ᜀ.IsBackground = A_0;
		}

		// Token: 0x06001F33 RID: 7987 RVA: 0x00189DD8 File Offset: 0x00188DD8
		public void ᜊ()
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
			this.ᜀ.Join();
		}

		// Token: 0x06001F34 RID: 7988 RVA: 0x00189E20 File Offset: 0x00188E20
		public void ᜀ(long A_0)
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
				lock (this)
				{
					this.ᜀ.Join(new TimeSpan(A_0 * 10000L));
				}
				break;
			}
		}

		// Token: 0x06001F35 RID: 7989 RVA: 0x00189E98 File Offset: 0x00188E98
		public void ᜀ(long A_0, int A_1)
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
				lock (this)
				{
					this.ᜀ.Join(new TimeSpan(A_0 * 10000L + (long)(A_1 * 100)));
				}
				break;
			}
		}

		// Token: 0x06001F36 RID: 7990 RVA: 0x00189F18 File Offset: 0x00188F18
		public virtual string ᜇ()
		{
			int num = 4;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return string.Concat(new string[]
			{
				PdfNamedAction.b("횁\uec83\uf485\ued87\ueb89\ue88b햍", num),
				this.ᜄ(),
				PdfNamedAction.b("꺁", num),
				this.ᜂ().ToString(),
				PdfNamedAction.b("꺁\ud983", num)
			});
		}

		// Token: 0x06001F37 RID: 7991 RVA: 0x00189FB8 File Offset: 0x00188FB8
		public static spr\u238D.ᜇ ᜀ()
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
			spr\u238D.ᜇ ᜇ = new spr\u238D.ᜇ();
			ᜇ.ᜀ(Thread.CurrentThread);
			return ᜇ;
		}

		// Token: 0x04001B3A RID: 6970
		private string \u2593\u008F\u009D\u0086;

		// Token: 0x04001B3B RID: 6971
		private string \u2609\u007F\u00B0\u0084;

		// Token: 0x04001B3C RID: 6972
		private byte[] \u25D9\u008F\u00AD\u008F;

		// Token: 0x04001B3D RID: 6973
		private string \u25D8\u00A0\u00A9\u008D;

		// Token: 0x04001B3E RID: 6974
		private Thread ᜀ;
	}

	// Token: 0x0200048E RID: 1166
	public class ᜂ
	{
		// Token: 0x06001F38 RID: 7992 RVA: 0x0018A008 File Offset: 0x00189008
		public static object ᜀ(ArrayList A_0)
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
			object obj = A_0[A_0.Count - 1];
			A_0.RemoveAt(A_0.Count - 1);
			return obj;
		}
	}
}
