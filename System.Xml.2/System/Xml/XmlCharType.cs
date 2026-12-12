using System;
using System.IO;
using System.Reflection;
using System.Threading;

namespace System.Xml
{
	// Token: 0x02000079 RID: 121
	internal struct XmlCharType
	{
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000404 RID: 1028 RVA: 0x0000FBFC File Offset: 0x0000DDFC
		private static object StaticLock
		{
			get
			{
				if (XmlCharType.s_Lock == null)
				{
					object obj = new object();
					Interlocked.CompareExchange<object>(ref XmlCharType.s_Lock, obj, null);
				}
				return XmlCharType.s_Lock;
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0000FC28 File Offset: 0x0000DE28
		private unsafe static void InitInstance()
		{
			object staticLock = XmlCharType.StaticLock;
			lock (staticLock)
			{
				if (XmlCharType.s_CharProperties == null)
				{
					UnmanagedMemoryStream unmanagedMemoryStream = (UnmanagedMemoryStream)Assembly.GetExecutingAssembly().GetManifestResourceStream("XmlCharType.bin");
					byte* positionPointer = unmanagedMemoryStream.PositionPointer;
					Thread.MemoryBarrier();
					XmlCharType.s_CharProperties = positionPointer;
				}
			}
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0000FC98 File Offset: 0x0000DE98
		private unsafe XmlCharType(byte* charProperties)
		{
			this.charProperties = charProperties;
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x0000FCA1 File Offset: 0x0000DEA1
		public static XmlCharType Instance
		{
			get
			{
				if (XmlCharType.s_CharProperties == null)
				{
					XmlCharType.InitInstance();
				}
				return new XmlCharType(XmlCharType.s_CharProperties);
			}
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0000FCBF File Offset: 0x0000DEBF
		public unsafe bool IsWhiteSpace(char ch)
		{
			return (this.charProperties[ch] & 1) > 0;
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0000FCCF File Offset: 0x0000DECF
		public bool IsExtender(char ch)
		{
			return ch == '·';
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0000FCD9 File Offset: 0x0000DED9
		public unsafe bool IsNCNameSingleChar(char ch)
		{
			return (this.charProperties[ch] & 8) > 0;
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x0000FCE9 File Offset: 0x0000DEE9
		public unsafe bool IsStartNCNameSingleChar(char ch)
		{
			return (this.charProperties[ch] & 4) > 0;
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0000FCF9 File Offset: 0x0000DEF9
		public bool IsNameSingleChar(char ch)
		{
			return this.IsNCNameSingleChar(ch) || ch == ':';
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0000FD0B File Offset: 0x0000DF0B
		public bool IsStartNameSingleChar(char ch)
		{
			return this.IsStartNCNameSingleChar(ch) || ch == ':';
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0000FD1D File Offset: 0x0000DF1D
		public unsafe bool IsCharData(char ch)
		{
			return (this.charProperties[ch] & 16) > 0;
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0000FD2E File Offset: 0x0000DF2E
		public bool IsPubidChar(char ch)
		{
			return ch < '\u0080' && ((int)"␀\0ﾻ꿿\uffff蟿\ufffe߿"[(int)(ch >> 4)] & (1 << (int)(ch & '\u000f'))) != 0;
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0000FD54 File Offset: 0x0000DF54
		internal unsafe bool IsTextChar(char ch)
		{
			return (this.charProperties[ch] & 64) > 0;
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0000FD65 File Offset: 0x0000DF65
		internal unsafe bool IsAttributeValueChar(char ch)
		{
			return (this.charProperties[ch] & 128) > 0;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0000FD79 File Offset: 0x0000DF79
		public unsafe bool IsLetter(char ch)
		{
			return (this.charProperties[ch] & 2) > 0;
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0000FD89 File Offset: 0x0000DF89
		public unsafe bool IsNCNameCharXml4e(char ch)
		{
			return (this.charProperties[ch] & 32) > 0;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0000FD9A File Offset: 0x0000DF9A
		public bool IsStartNCNameCharXml4e(char ch)
		{
			return this.IsLetter(ch) || ch == '_';
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0000FDAC File Offset: 0x0000DFAC
		public bool IsNameCharXml4e(char ch)
		{
			return this.IsNCNameCharXml4e(ch) || ch == ':';
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0000FDBE File Offset: 0x0000DFBE
		public bool IsStartNameCharXml4e(char ch)
		{
			return this.IsStartNCNameCharXml4e(ch) || ch == ':';
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0000FDD0 File Offset: 0x0000DFD0
		public static bool IsDigit(char ch)
		{
			return XmlCharType.InRange((int)ch, 48, 57);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0000FDDC File Offset: 0x0000DFDC
		public static bool IsHexDigit(char ch)
		{
			return XmlCharType.InRange((int)ch, 48, 57) || XmlCharType.InRange((int)ch, 97, 102) || XmlCharType.InRange((int)ch, 65, 70);
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0000FE02 File Offset: 0x0000E002
		internal static bool IsHighSurrogate(int ch)
		{
			return XmlCharType.InRange(ch, 55296, 56319);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0000FE14 File Offset: 0x0000E014
		internal static bool IsLowSurrogate(int ch)
		{
			return XmlCharType.InRange(ch, 56320, 57343);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0000FE26 File Offset: 0x0000E026
		internal static bool IsSurrogate(int ch)
		{
			return XmlCharType.InRange(ch, 55296, 57343);
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0000FE38 File Offset: 0x0000E038
		internal static int CombineSurrogateChar(int lowChar, int highChar)
		{
			return (lowChar - 56320) | ((highChar - 55296 << 10) + 65536);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0000FE54 File Offset: 0x0000E054
		internal static void SplitSurrogateChar(int combinedChar, out char lowChar, out char highChar)
		{
			int num = combinedChar - 65536;
			lowChar = (char)(56320 + num % 1024);
			highChar = (char)(55296 + num / 1024);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0000FE89 File Offset: 0x0000E089
		internal bool IsOnlyWhitespace(string str)
		{
			return this.IsOnlyWhitespaceWithPos(str) == -1;
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0000FE98 File Offset: 0x0000E098
		internal unsafe int IsOnlyWhitespaceWithPos(string str)
		{
			if (str != null)
			{
				for (int i = 0; i < str.Length; i++)
				{
					if ((this.charProperties[str[i]] & 1) == 0)
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0000FED0 File Offset: 0x0000E0D0
		internal unsafe int IsOnlyCharData(string str)
		{
			if (str != null)
			{
				for (int i = 0; i < str.Length; i++)
				{
					if ((this.charProperties[str[i]] & 16) == 0)
					{
						if (i + 1 >= str.Length || !XmlCharType.IsHighSurrogate((int)str[i]) || !XmlCharType.IsLowSurrogate((int)str[i + 1]))
						{
							return i;
						}
						i++;
					}
				}
			}
			return -1;
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0000FF38 File Offset: 0x0000E138
		internal static bool IsOnlyDigits(string str, int startPos, int len)
		{
			for (int i = startPos; i < startPos + len; i++)
			{
				if (!XmlCharType.IsDigit(str[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0000FF64 File Offset: 0x0000E164
		internal static bool IsOnlyDigits(char[] chars, int startPos, int len)
		{
			for (int i = startPos; i < startPos + len; i++)
			{
				if (!XmlCharType.IsDigit(chars[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0000FF8C File Offset: 0x0000E18C
		internal int IsPublicId(string str)
		{
			if (str != null)
			{
				for (int i = 0; i < str.Length; i++)
				{
					if (!this.IsPubidChar(str[i]))
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0000FFBF File Offset: 0x0000E1BF
		private static bool InRange(int value, int start, int end)
		{
			return value - start <= end - start;
		}

		// Token: 0x040001CC RID: 460
		internal const int SurHighStart = 55296;

		// Token: 0x040001CD RID: 461
		internal const int SurHighEnd = 56319;

		// Token: 0x040001CE RID: 462
		internal const int SurLowStart = 56320;

		// Token: 0x040001CF RID: 463
		internal const int SurLowEnd = 57343;

		// Token: 0x040001D0 RID: 464
		internal const int SurMask = 64512;

		// Token: 0x040001D1 RID: 465
		internal const int fWhitespace = 1;

		// Token: 0x040001D2 RID: 466
		internal const int fLetter = 2;

		// Token: 0x040001D3 RID: 467
		internal const int fNCStartNameSC = 4;

		// Token: 0x040001D4 RID: 468
		internal const int fNCNameSC = 8;

		// Token: 0x040001D5 RID: 469
		internal const int fCharData = 16;

		// Token: 0x040001D6 RID: 470
		internal const int fNCNameXml4e = 32;

		// Token: 0x040001D7 RID: 471
		internal const int fText = 64;

		// Token: 0x040001D8 RID: 472
		internal const int fAttrValue = 128;

		// Token: 0x040001D9 RID: 473
		private const string s_PublicIdBitmap = "␀\0ﾻ꿿\uffff蟿\ufffe߿";

		// Token: 0x040001DA RID: 474
		private const uint CharPropertiesSize = 65536U;

		// Token: 0x040001DB RID: 475
		private static object s_Lock;

		// Token: 0x040001DC RID: 476
		private unsafe static volatile byte* s_CharProperties;

		// Token: 0x040001DD RID: 477
		internal unsafe byte* charProperties;
	}
}
