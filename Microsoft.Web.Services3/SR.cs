using System;
using System.Globalization;
using System.Resources;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000006 RID: 6
	internal sealed class SR
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002122 File Offset: 0x00001122
		internal SR()
		{
			this.resources = new ResourceManager("Microsoft.Web.Services", base.GetType().Module.Assembly);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000214C File Offset: 0x0000114C
		private static SR GetLoader()
		{
			if (SR._instance == null)
			{
				lock (SR._lock)
				{
					if (SR._instance == null)
					{
						SR._instance = new SR();
					}
				}
			}
			return SR._instance;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x0000219C File Offset: 0x0000119C
		public static string GetString(string name)
		{
			return SR.GetString(null, name);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000021A5 File Offset: 0x000011A5
		public static string GetString(string name, params object[] args)
		{
			return SR.GetString(null, name, args);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000021B0 File Offset: 0x000011B0
		public static string GetString(CultureInfo culture, string name)
		{
			SR loader = SR.GetLoader();
			if (loader == null)
			{
				return null;
			}
			return loader.resources.GetString(name, culture);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000021D8 File Offset: 0x000011D8
		public static string GetString(CultureInfo culture, string name, params object[] args)
		{
			SR loader = SR.GetLoader();
			if (loader == null)
			{
				return null;
			}
			string @string = loader.resources.GetString(name, culture);
			if (args != null && args.Length > 0)
			{
				return string.Format(@string, args);
			}
			return @string;
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002210 File Offset: 0x00001210
		public static bool GetBoolean(string name)
		{
			return SR.GetBoolean(null, name);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x0000221C File Offset: 0x0000121C
		public static bool GetBoolean(CultureInfo culture, string name)
		{
			bool flag = false;
			SR loader = SR.GetLoader();
			if (loader != null)
			{
				object @object = loader.resources.GetObject(name, culture);
				if (@object is bool)
				{
					flag = (bool)@object;
				}
			}
			return flag;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002252 File Offset: 0x00001252
		public static char GetChar(string name)
		{
			return SR.GetChar(null, name);
		}

		// Token: 0x06000010 RID: 16 RVA: 0x0000225C File Offset: 0x0000125C
		public static char GetChar(CultureInfo culture, string name)
		{
			char c = '\0';
			SR loader = SR.GetLoader();
			if (loader != null)
			{
				object @object = loader.resources.GetObject(name, culture);
				if (@object is char)
				{
					c = (char)@object;
				}
			}
			return c;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002292 File Offset: 0x00001292
		public static byte GetByte(string name)
		{
			return SR.GetByte(null, name);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000229C File Offset: 0x0000129C
		public static byte GetByte(CultureInfo culture, string name)
		{
			byte b = 0;
			SR loader = SR.GetLoader();
			if (loader != null)
			{
				object @object = loader.resources.GetObject(name, culture);
				if (@object is byte)
				{
					b = (byte)@object;
				}
			}
			return b;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000022D2 File Offset: 0x000012D2
		public static short GetShort(string name)
		{
			return SR.GetShort(null, name);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000022DC File Offset: 0x000012DC
		public static short GetShort(CultureInfo culture, string name)
		{
			short num = 0;
			SR loader = SR.GetLoader();
			if (loader != null)
			{
				object @object = loader.resources.GetObject(name, culture);
				if (@object is short)
				{
					num = (short)@object;
				}
			}
			return num;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002312 File Offset: 0x00001312
		public static int GetInt(string name)
		{
			return SR.GetInt(null, name);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000231C File Offset: 0x0000131C
		public static int GetInt(CultureInfo culture, string name)
		{
			int num = 0;
			SR loader = SR.GetLoader();
			if (loader != null)
			{
				object @object = loader.resources.GetObject(name, culture);
				if (@object is int)
				{
					num = (int)@object;
				}
			}
			return num;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002352 File Offset: 0x00001352
		public static long GetLong(string name)
		{
			return SR.GetLong(null, name);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000235C File Offset: 0x0000135C
		public static long GetLong(CultureInfo culture, string name)
		{
			long num = 0L;
			SR loader = SR.GetLoader();
			if (loader != null)
			{
				object @object = loader.resources.GetObject(name, culture);
				if (@object is long)
				{
					num = (long)@object;
				}
			}
			return num;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002393 File Offset: 0x00001393
		public static float GetFloat(string name)
		{
			return SR.GetFloat(null, name);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000239C File Offset: 0x0000139C
		public static float GetFloat(CultureInfo culture, string name)
		{
			float num = 0f;
			SR loader = SR.GetLoader();
			if (loader == null)
			{
				object @object = loader.resources.GetObject(name, culture);
				if (@object is float)
				{
					num = (float)@object;
				}
			}
			return num;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000023D6 File Offset: 0x000013D6
		public static double GetDouble(string name)
		{
			return SR.GetDouble(null, name);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000023E0 File Offset: 0x000013E0
		public static double GetDouble(CultureInfo culture, string name)
		{
			double num = 0.0;
			SR loader = SR.GetLoader();
			if (loader == null)
			{
				object @object = loader.resources.GetObject(name, culture);
				if (@object is double)
				{
					num = (double)@object;
				}
			}
			return num;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000241E File Offset: 0x0000141E
		public static object GetObject(string name)
		{
			return SR.GetObject(null, name);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002428 File Offset: 0x00001428
		public static object GetObject(CultureInfo culture, string name)
		{
			SR loader = SR.GetLoader();
			if (loader == null)
			{
				return null;
			}
			return loader.resources.GetObject(name, culture);
		}

		// Token: 0x04000023 RID: 35
		internal const string WSE001 = "WSE001";

		// Token: 0x04000024 RID: 36
		internal const string WSE002 = "WSE002";

		// Token: 0x04000025 RID: 37
		internal const string WSE003 = "WSE003";

		// Token: 0x04000026 RID: 38
		internal const string WSE004 = "WSE004";

		// Token: 0x04000027 RID: 39
		internal const string WSE005 = "WSE005";

		// Token: 0x04000028 RID: 40
		internal const string WSE006 = "WSE006";

		// Token: 0x04000029 RID: 41
		internal const string WSE007 = "WSE007";

		// Token: 0x0400002A RID: 42
		internal const string WSE008 = "WSE008";

		// Token: 0x0400002B RID: 43
		internal const string WSE009 = "WSE009";

		// Token: 0x0400002C RID: 44
		internal const string WSE010 = "WSE010";

		// Token: 0x0400002D RID: 45
		internal const string WSE011 = "WSE011";

		// Token: 0x0400002E RID: 46
		internal const string WSE012 = "WSE012";

		// Token: 0x0400002F RID: 47
		internal const string WSE013 = "WSE013";

		// Token: 0x04000030 RID: 48
		internal const string WSE017 = "WSE017";

		// Token: 0x04000031 RID: 49
		internal const string WSE018 = "WSE018";

		// Token: 0x04000032 RID: 50
		internal const string WSE019 = "WSE019";

		// Token: 0x04000033 RID: 51
		internal const string WSE020 = "WSE020";

		// Token: 0x04000034 RID: 52
		internal const string WSE021 = "WSE021";

		// Token: 0x04000035 RID: 53
		internal const string WSE022 = "WSE022";

		// Token: 0x04000036 RID: 54
		internal const string WSE023 = "WSE023";

		// Token: 0x04000037 RID: 55
		internal const string WSE024 = "WSE024";

		// Token: 0x04000038 RID: 56
		internal const string WSE025 = "WSE025";

		// Token: 0x04000039 RID: 57
		internal const string WSE027 = "WSE027";

		// Token: 0x0400003A RID: 58
		internal const string WSE028 = "WSE028";

		// Token: 0x0400003B RID: 59
		internal const string WSE029 = "WSE029";

		// Token: 0x0400003C RID: 60
		internal const string WSE030 = "WSE030";

		// Token: 0x0400003D RID: 61
		internal const string WSE031 = "WSE031";

		// Token: 0x0400003E RID: 62
		internal const string WSE032 = "WSE032";

		// Token: 0x0400003F RID: 63
		internal const string WSE033 = "WSE033";

		// Token: 0x04000040 RID: 64
		internal const string WSE034 = "WSE034";

		// Token: 0x04000041 RID: 65
		internal const string WSE035 = "WSE035";

		// Token: 0x04000042 RID: 66
		internal const string WSE036 = "WSE036";

		// Token: 0x04000043 RID: 67
		internal const string WSE037 = "WSE037";

		// Token: 0x04000044 RID: 68
		internal const string WSE038 = "WSE038";

		// Token: 0x04000045 RID: 69
		internal const string WSE039 = "WSE039";

		// Token: 0x04000046 RID: 70
		internal const string WSE040 = "WSE040";

		// Token: 0x04000047 RID: 71
		internal const string WSE041 = "WSE041";

		// Token: 0x04000048 RID: 72
		internal const string WSE042 = "WSE042";

		// Token: 0x04000049 RID: 73
		internal const string WSE043 = "WSE043";

		// Token: 0x0400004A RID: 74
		internal const string WSE044 = "WSE044";

		// Token: 0x0400004B RID: 75
		internal const string WSE045 = "WSE045";

		// Token: 0x0400004C RID: 76
		internal const string WSE046 = "WSE046";

		// Token: 0x0400004D RID: 77
		internal const string WSE047 = "WSE047";

		// Token: 0x0400004E RID: 78
		internal const string WSE048 = "WSE048";

		// Token: 0x0400004F RID: 79
		internal const string WSE049 = "WSE049";

		// Token: 0x04000050 RID: 80
		internal const string WSE050 = "WSE050";

		// Token: 0x04000051 RID: 81
		internal const string WSE051 = "WSE051";

		// Token: 0x04000052 RID: 82
		internal const string WSE052 = "WSE052";

		// Token: 0x04000053 RID: 83
		internal const string WSE053 = "WSE053";

		// Token: 0x04000054 RID: 84
		internal const string WSE054 = "WSE054";

		// Token: 0x04000055 RID: 85
		internal const string WSE060 = "WSE060";

		// Token: 0x04000056 RID: 86
		internal const string WSE061 = "WSE061";

		// Token: 0x04000057 RID: 87
		internal const string WSE062 = "WSE062";

		// Token: 0x04000058 RID: 88
		internal const string WSE063 = "WSE063";

		// Token: 0x04000059 RID: 89
		internal const string WSE064 = "WSE064";

		// Token: 0x0400005A RID: 90
		internal const string WSE065 = "WSE065";

		// Token: 0x0400005B RID: 91
		internal const string WSE066 = "WSE066";

		// Token: 0x0400005C RID: 92
		internal const string unsafe_UnableToAcquireKerberosCredentialHandle = "unsafe_UnableToAcquireKerberosCredentialHandle";

		// Token: 0x0400005D RID: 93
		internal const string unsafe_UnableToAcquireKerbAuthPackage = "unsafe_UnableToAcquireKerbAuthPackage";

		// Token: 0x0400005E RID: 94
		internal const string unsafe_UnableToRetrieveKerbTicket = "unsafe_UnableToRetrieveKerbTicket";

		// Token: 0x0400005F RID: 95
		internal const string unsafe_UnableToValidateIncomingKerbST = "unsafe_UnableToValidateIncomingKerbST";

		// Token: 0x04000060 RID: 96
		internal const string unsafe_UnableToGetLogonSessionData = "unsafe_UnableToGetLogonSessionData";

		// Token: 0x04000061 RID: 97
		internal const string unsafe_UnableToAcquireKerberosPrincipalName = "unsafe_UnableToAcquireKerberosPrincipalName";

		// Token: 0x04000062 RID: 98
		internal const string unsafe_UnableToFreeKerbCredHandle = "unsafe_UnableToFreeKerbCredHandle";

		// Token: 0x04000063 RID: 99
		internal const string unsafe_UnableToRetrieveProcessHandle = "unsafe_UnableToRetrieveProcessHandle";

		// Token: 0x04000064 RID: 100
		internal const string unsafe_UnableToLookupTCBPrivilege = "unsafe_UnableToLookupTCBPrivilege";

		// Token: 0x04000065 RID: 101
		internal const string unsafe_UnableToAdjustTokenPrivilege = "unsafe_UnableToAdjustTokenPrivilege";

		// Token: 0x04000066 RID: 102
		internal const string unsafe_UnableToAdjustTokenPrivilegeNoErrorCode = "unsafe_UnableToAdjustTokenPrivilegeNoErrorCode";

		// Token: 0x04000067 RID: 103
		internal const string unsafe_UnableToDeregisterLogonProcess = "unsafe_UnableToDeregisterLogonProcess";

		// Token: 0x04000068 RID: 104
		internal const string unsafe_UnableToLsaConnectUntrusted = "unsafe_UnableToLsaConnectUntrusted";

		// Token: 0x04000069 RID: 105
		internal const string WSE101 = "WSE101";

		// Token: 0x0400006A RID: 106
		internal const string WSE102 = "WSE102";

		// Token: 0x0400006B RID: 107
		internal const string WSE103 = "WSE103";

		// Token: 0x0400006C RID: 108
		internal const string WSE104 = "WSE104";

		// Token: 0x0400006D RID: 109
		internal const string WSE105 = "WSE105";

		// Token: 0x0400006E RID: 110
		internal const string WSE201 = "WSE201";

		// Token: 0x0400006F RID: 111
		internal const string WSE202 = "WSE202";

		// Token: 0x04000070 RID: 112
		internal const string WSE203 = "WSE203";

		// Token: 0x04000071 RID: 113
		internal const string WSE204 = "WSE204";

		// Token: 0x04000072 RID: 114
		internal const string WSE205 = "WSE205";

		// Token: 0x04000073 RID: 115
		internal const string WSE206 = "WSE206";

		// Token: 0x04000074 RID: 116
		internal const string WSE207 = "WSE207";

		// Token: 0x04000075 RID: 117
		internal const string WSE301 = "WSE301";

		// Token: 0x04000076 RID: 118
		internal const string WSE302 = "WSE302";

		// Token: 0x04000077 RID: 119
		internal const string WSE303 = "WSE303";

		// Token: 0x04000078 RID: 120
		internal const string WSE304 = "WSE304";

		// Token: 0x04000079 RID: 121
		internal const string WSE305 = "WSE305";

		// Token: 0x0400007A RID: 122
		internal const string WSE306 = "WSE306";

		// Token: 0x0400007B RID: 123
		internal const string WSE307 = "WSE307";

		// Token: 0x0400007C RID: 124
		internal const string WSE308 = "WSE308";

		// Token: 0x0400007D RID: 125
		internal const string WSE309 = "WSE309";

		// Token: 0x0400007E RID: 126
		internal const string WSE310 = "WSE310";

		// Token: 0x0400007F RID: 127
		internal const string WSE311 = "WSE311";

		// Token: 0x04000080 RID: 128
		internal const string WSE312 = "WSE312";

		// Token: 0x04000081 RID: 129
		internal const string WSE313 = "WSE313";

		// Token: 0x04000082 RID: 130
		internal const string WSE314 = "WSE314";

		// Token: 0x04000083 RID: 131
		internal const string WSE315 = "WSE315";

		// Token: 0x04000084 RID: 132
		internal const string WSE316 = "WSE316";

		// Token: 0x04000085 RID: 133
		internal const string WSE317 = "WSE317";

		// Token: 0x04000086 RID: 134
		internal const string WSE318 = "WSE318";

		// Token: 0x04000087 RID: 135
		internal const string WSE319 = "WSE319";

		// Token: 0x04000088 RID: 136
		internal const string WSE320 = "WSE320";

		// Token: 0x04000089 RID: 137
		internal const string WSE321 = "WSE321";

		// Token: 0x0400008A RID: 138
		internal const string WSE322 = "WSE322";

		// Token: 0x0400008B RID: 139
		internal const string WSE323 = "WSE323";

		// Token: 0x0400008C RID: 140
		internal const string WSE324 = "WSE324";

		// Token: 0x0400008D RID: 141
		internal const string WSE325 = "WSE325";

		// Token: 0x0400008E RID: 142
		internal const string WSE326 = "WSE326";

		// Token: 0x0400008F RID: 143
		internal const string WSE327 = "WSE327";

		// Token: 0x04000090 RID: 144
		internal const string WSE328 = "WSE328";

		// Token: 0x04000091 RID: 145
		internal const string WSE329 = "WSE329";

		// Token: 0x04000092 RID: 146
		internal const string WSE330 = "WSE330";

		// Token: 0x04000093 RID: 147
		internal const string WSE331 = "WSE331";

		// Token: 0x04000094 RID: 148
		internal const string WSE332 = "WSE332";

		// Token: 0x04000095 RID: 149
		internal const string WSE333 = "WSE333";

		// Token: 0x04000096 RID: 150
		internal const string WSE334 = "WSE334";

		// Token: 0x04000097 RID: 151
		internal const string WSE335 = "WSE335";

		// Token: 0x04000098 RID: 152
		internal const string WSE336 = "WSE336";

		// Token: 0x04000099 RID: 153
		internal const string WSE337 = "WSE337";

		// Token: 0x0400009A RID: 154
		internal const string WSE338 = "WSE338";

		// Token: 0x0400009B RID: 155
		internal const string WSE339 = "WSE339";

		// Token: 0x0400009C RID: 156
		internal const string WSE340 = "WSE340";

		// Token: 0x0400009D RID: 157
		internal const string WSE341 = "WSE341";

		// Token: 0x0400009E RID: 158
		internal const string WSE342 = "WSE342";

		// Token: 0x0400009F RID: 159
		internal const string WSE343 = "WSE343";

		// Token: 0x040000A0 RID: 160
		internal const string WSE344 = "WSE344";

		// Token: 0x040000A1 RID: 161
		internal const string WSE345 = "WSE345";

		// Token: 0x040000A2 RID: 162
		internal const string WSE346 = "WSE346";

		// Token: 0x040000A3 RID: 163
		internal const string WSE347 = "WSE347";

		// Token: 0x040000A4 RID: 164
		internal const string WSE348 = "WSE348";

		// Token: 0x040000A5 RID: 165
		internal const string WSE349 = "WSE349";

		// Token: 0x040000A6 RID: 166
		internal const string WSE350 = "WSE350";

		// Token: 0x040000A7 RID: 167
		internal const string WSE351 = "WSE351";

		// Token: 0x040000A8 RID: 168
		internal const string WSE352 = "WSE352";

		// Token: 0x040000A9 RID: 169
		internal const string WSE401 = "WSE401";

		// Token: 0x040000AA RID: 170
		internal const string WSE402 = "WSE402";

		// Token: 0x040000AB RID: 171
		internal const string WSE403 = "WSE403";

		// Token: 0x040000AC RID: 172
		internal const string WSE404 = "WSE404";

		// Token: 0x040000AD RID: 173
		internal const string WSE405 = "WSE405";

		// Token: 0x040000AE RID: 174
		internal const string WSE406 = "WSE406";

		// Token: 0x040000AF RID: 175
		internal const string WSE407 = "WSE407";

		// Token: 0x040000B0 RID: 176
		internal const string WSE408 = "WSE408";

		// Token: 0x040000B1 RID: 177
		internal const string WSE409 = "WSE409";

		// Token: 0x040000B2 RID: 178
		internal const string WSE410 = "WSE410";

		// Token: 0x040000B3 RID: 179
		internal const string WSE411 = "WSE411";

		// Token: 0x040000B4 RID: 180
		internal const string WSE412 = "WSE412";

		// Token: 0x040000B5 RID: 181
		internal const string WSE413 = "WSE413";

		// Token: 0x040000B6 RID: 182
		internal const string WSE414 = "WSE414";

		// Token: 0x040000B7 RID: 183
		internal const string WSE415 = "WSE415";

		// Token: 0x040000B8 RID: 184
		internal const string WSE416 = "WSE416";

		// Token: 0x040000B9 RID: 185
		internal const string WSE417 = "WSE417";

		// Token: 0x040000BA RID: 186
		internal const string WSE418 = "WSE418";

		// Token: 0x040000BB RID: 187
		internal const string WSE419 = "WSE419";

		// Token: 0x040000BC RID: 188
		internal const string WSE420 = "WSE420";

		// Token: 0x040000BD RID: 189
		internal const string WSE421 = "WSE421";

		// Token: 0x040000BE RID: 190
		internal const string WSE422 = "WSE422";

		// Token: 0x040000BF RID: 191
		internal const string WSE423 = "WSE423";

		// Token: 0x040000C0 RID: 192
		internal const string WSE424 = "WSE424";

		// Token: 0x040000C1 RID: 193
		internal const string WSE425 = "WSE425";

		// Token: 0x040000C2 RID: 194
		internal const string WSE426 = "WSE426";

		// Token: 0x040000C3 RID: 195
		internal const string WSE427 = "WSE427";

		// Token: 0x040000C4 RID: 196
		internal const string WSE428 = "WSE428";

		// Token: 0x040000C5 RID: 197
		internal const string WSE429 = "WSE429";

		// Token: 0x040000C6 RID: 198
		internal const string WSE430 = "WSE430";

		// Token: 0x040000C7 RID: 199
		internal const string WSE431 = "WSE431";

		// Token: 0x040000C8 RID: 200
		internal const string WSE432 = "WSE432";

		// Token: 0x040000C9 RID: 201
		internal const string WSE433 = "WSE433";

		// Token: 0x040000CA RID: 202
		internal const string WSE434 = "WSE434";

		// Token: 0x040000CB RID: 203
		internal const string WSE435 = "WSE435";

		// Token: 0x040000CC RID: 204
		internal const string WSE436 = "WSE436";

		// Token: 0x040000CD RID: 205
		internal const string WSE437 = "WSE437";

		// Token: 0x040000CE RID: 206
		internal const string WSE438 = "WSE438";

		// Token: 0x040000CF RID: 207
		internal const string WSE439 = "WSE439";

		// Token: 0x040000D0 RID: 208
		internal const string WSE440 = "WSE440";

		// Token: 0x040000D1 RID: 209
		internal const string WSE441 = "WSE441";

		// Token: 0x040000D2 RID: 210
		internal const string WSE442 = "WSE442";

		// Token: 0x040000D3 RID: 211
		internal const string WSE443 = "WSE443";

		// Token: 0x040000D4 RID: 212
		internal const string WSE444 = "WSE444";

		// Token: 0x040000D5 RID: 213
		internal const string WSE445 = "WSE445";

		// Token: 0x040000D6 RID: 214
		internal const string WSE446 = "WSE446";

		// Token: 0x040000D7 RID: 215
		internal const string WSE447 = "WSE447";

		// Token: 0x040000D8 RID: 216
		internal const string WSE448 = "WSE448";

		// Token: 0x040000D9 RID: 217
		internal const string WSE449 = "WSE449";

		// Token: 0x040000DA RID: 218
		internal const string WSE450 = "WSE450";

		// Token: 0x040000DB RID: 219
		internal const string WSE451 = "WSE451";

		// Token: 0x040000DC RID: 220
		internal const string WSE452 = "WSE452";

		// Token: 0x040000DD RID: 221
		internal const string WSE453 = "WSE453";

		// Token: 0x040000DE RID: 222
		internal const string WSE454 = "WSE454";

		// Token: 0x040000DF RID: 223
		internal const string WSE455 = "WSE455";

		// Token: 0x040000E0 RID: 224
		internal const string WSE456 = "WSE456";

		// Token: 0x040000E1 RID: 225
		internal const string WSE457 = "WSE457";

		// Token: 0x040000E2 RID: 226
		internal const string WSE458 = "WSE458";

		// Token: 0x040000E3 RID: 227
		internal const string WSE459 = "WSE459";

		// Token: 0x040000E4 RID: 228
		internal const string WSE460 = "WSE460";

		// Token: 0x040000E5 RID: 229
		internal const string WSE461 = "WSE461";

		// Token: 0x040000E6 RID: 230
		internal const string WSE462 = "WSE462";

		// Token: 0x040000E7 RID: 231
		internal const string WSE463 = "WSE463";

		// Token: 0x040000E8 RID: 232
		internal const string WSE464 = "WSE464";

		// Token: 0x040000E9 RID: 233
		internal const string WSE465 = "WSE465";

		// Token: 0x040000EA RID: 234
		internal const string WSE466 = "WSE466";

		// Token: 0x040000EB RID: 235
		internal const string WSE467 = "WSE467";

		// Token: 0x040000EC RID: 236
		internal const string WSE468 = "WSE468";

		// Token: 0x040000ED RID: 237
		internal const string WSE469 = "WSE469";

		// Token: 0x040000EE RID: 238
		internal const string WSE470 = "WSE470";

		// Token: 0x040000EF RID: 239
		internal const string WSE480 = "WSE480";

		// Token: 0x040000F0 RID: 240
		internal const string WSE481 = "WSE481";

		// Token: 0x040000F1 RID: 241
		internal const string WSE482 = "WSE482";

		// Token: 0x040000F2 RID: 242
		internal const string WSE501 = "WSE501";

		// Token: 0x040000F3 RID: 243
		internal const string WSE502 = "WSE502";

		// Token: 0x040000F4 RID: 244
		internal const string WSE503 = "WSE503";

		// Token: 0x040000F5 RID: 245
		internal const string WSE504 = "WSE504";

		// Token: 0x040000F6 RID: 246
		internal const string WSE505 = "WSE505";

		// Token: 0x040000F7 RID: 247
		internal const string WSE506 = "WSE506";

		// Token: 0x040000F8 RID: 248
		internal const string WSE507 = "WSE507";

		// Token: 0x040000F9 RID: 249
		internal const string WSE508 = "WSE508";

		// Token: 0x040000FA RID: 250
		internal const string WSE509 = "WSE509";

		// Token: 0x040000FB RID: 251
		internal const string WSE510 = "WSE510";

		// Token: 0x040000FC RID: 252
		internal const string WSE511 = "WSE511";

		// Token: 0x040000FD RID: 253
		internal const string WSE512 = "WSE512";

		// Token: 0x040000FE RID: 254
		internal const string WSE513 = "WSE513";

		// Token: 0x040000FF RID: 255
		internal const string WSE514 = "WSE514";

		// Token: 0x04000100 RID: 256
		internal const string WSE520 = "WSE520";

		// Token: 0x04000101 RID: 257
		internal const string WSE521 = "WSE521";

		// Token: 0x04000102 RID: 258
		internal const string WSE522 = "WSE522";

		// Token: 0x04000103 RID: 259
		internal const string WSE523 = "WSE523";

		// Token: 0x04000104 RID: 260
		internal const string WSE524 = "WSE524";

		// Token: 0x04000105 RID: 261
		internal const string WSE525 = "WSE525";

		// Token: 0x04000106 RID: 262
		internal const string WSE526 = "WSE526";

		// Token: 0x04000107 RID: 263
		internal const string WSE527 = "WSE527";

		// Token: 0x04000108 RID: 264
		internal const string WSE528 = "WSE528";

		// Token: 0x04000109 RID: 265
		internal const string WSE529 = "WSE529";

		// Token: 0x0400010A RID: 266
		internal const string WSE530 = "WSE530";

		// Token: 0x0400010B RID: 267
		internal const string WSE531 = "WSE531";

		// Token: 0x0400010C RID: 268
		internal const string WSE532 = "WSE532";

		// Token: 0x0400010D RID: 269
		internal const string WSE533 = "WSE533";

		// Token: 0x0400010E RID: 270
		internal const string WSE534 = "WSE534";

		// Token: 0x0400010F RID: 271
		internal const string WSE535 = "WSE535";

		// Token: 0x04000110 RID: 272
		internal const string WSE536 = "WSE536";

		// Token: 0x04000111 RID: 273
		internal const string WSE537 = "WSE537";

		// Token: 0x04000112 RID: 274
		internal const string WSE538 = "WSE538";

		// Token: 0x04000113 RID: 275
		internal const string WSE539 = "WSE539";

		// Token: 0x04000114 RID: 276
		internal const string WSE540 = "WSE540";

		// Token: 0x04000115 RID: 277
		internal const string WSE541 = "WSE541";

		// Token: 0x04000116 RID: 278
		internal const string WSE542 = "WSE542";

		// Token: 0x04000117 RID: 279
		internal const string WSE543 = "WSE543";

		// Token: 0x04000118 RID: 280
		internal const string WSE544 = "WSE544";

		// Token: 0x04000119 RID: 281
		internal const string WSE545 = "WSE545";

		// Token: 0x0400011A RID: 282
		internal const string WSE546 = "WSE546";

		// Token: 0x0400011B RID: 283
		internal const string WSE547 = "WSE547";

		// Token: 0x0400011C RID: 284
		internal const string WSE548 = "WSE548";

		// Token: 0x0400011D RID: 285
		internal const string WSE549 = "WSE549";

		// Token: 0x0400011E RID: 286
		internal const string WSE550 = "WSE550";

		// Token: 0x0400011F RID: 287
		internal const string WSE551 = "WSE551";

		// Token: 0x04000120 RID: 288
		internal const string WSE552 = "WSE552";

		// Token: 0x04000121 RID: 289
		internal const string WSE553 = "WSE553";

		// Token: 0x04000122 RID: 290
		internal const string WSE554 = "WSE554";

		// Token: 0x04000123 RID: 291
		internal const string WSE555 = "WSE555";

		// Token: 0x04000124 RID: 292
		internal const string WSE556 = "WSE556";

		// Token: 0x04000125 RID: 293
		internal const string WSE557 = "WSE557";

		// Token: 0x04000126 RID: 294
		internal const string WSE558 = "WSE558";

		// Token: 0x04000127 RID: 295
		internal const string WSE559 = "WSE559";

		// Token: 0x04000128 RID: 296
		internal const string WSE560 = "WSE560";

		// Token: 0x04000129 RID: 297
		internal const string WSE561 = "WSE561";

		// Token: 0x0400012A RID: 298
		internal const string WSE562 = "WSE562";

		// Token: 0x0400012B RID: 299
		internal const string WSE563 = "WSE563";

		// Token: 0x0400012C RID: 300
		internal const string WSE564 = "WSE564";

		// Token: 0x0400012D RID: 301
		internal const string WSE565 = "WSE565";

		// Token: 0x0400012E RID: 302
		internal const string WSE566 = "WSE566";

		// Token: 0x0400012F RID: 303
		internal const string WSE567 = "WSE567";

		// Token: 0x04000130 RID: 304
		internal const string WSE568 = "WSE568";

		// Token: 0x04000131 RID: 305
		internal const string WSE569 = "WSE569";

		// Token: 0x04000132 RID: 306
		internal const string WSE570 = "WSE570";

		// Token: 0x04000133 RID: 307
		internal const string WSE571 = "WSE571";

		// Token: 0x04000134 RID: 308
		internal const string WSE572 = "WSE572";

		// Token: 0x04000135 RID: 309
		internal const string WSE573 = "WSE573";

		// Token: 0x04000136 RID: 310
		internal const string WSE574 = "WSE574";

		// Token: 0x04000137 RID: 311
		internal const string WSE575 = "WSE575";

		// Token: 0x04000138 RID: 312
		internal const string WSE576 = "WSE576";

		// Token: 0x04000139 RID: 313
		internal const string WSE577 = "WSE577";

		// Token: 0x0400013A RID: 314
		internal const string WSE578 = "WSE578";

		// Token: 0x0400013B RID: 315
		internal const string WSE579 = "WSE579";

		// Token: 0x0400013C RID: 316
		internal const string WSE580 = "WSE580";

		// Token: 0x0400013D RID: 317
		internal const string WSE581 = "WSE581";

		// Token: 0x0400013E RID: 318
		internal const string WSE582 = "WSE582";

		// Token: 0x0400013F RID: 319
		internal const string WSE583 = "WSE583";

		// Token: 0x04000140 RID: 320
		internal const string WSE584 = "WSE584";

		// Token: 0x04000141 RID: 321
		internal const string WSE585 = "WSE585";

		// Token: 0x04000142 RID: 322
		internal const string WSE586 = "WSE586";

		// Token: 0x04000143 RID: 323
		internal const string WSE587 = "WSE587";

		// Token: 0x04000144 RID: 324
		internal const string WSE588 = "WSE588";

		// Token: 0x04000145 RID: 325
		internal const string WSE589 = "WSE589";

		// Token: 0x04000146 RID: 326
		internal const string WSE590 = "WSE590";

		// Token: 0x04000147 RID: 327
		internal const string WSE591 = "WSE591";

		// Token: 0x04000148 RID: 328
		internal const string WSE592 = "WSE592";

		// Token: 0x04000149 RID: 329
		internal const string WSE593 = "WSE593";

		// Token: 0x0400014A RID: 330
		internal const string WSE594 = "WSE594";

		// Token: 0x0400014B RID: 331
		internal const string WSE595 = "WSE595";

		// Token: 0x0400014C RID: 332
		internal const string WSE596 = "WSE596";

		// Token: 0x0400014D RID: 333
		internal const string WSE597 = "WSE597";

		// Token: 0x0400014E RID: 334
		internal const string WSE598 = "WSE598";

		// Token: 0x0400014F RID: 335
		internal const string WSE599 = "WSE599";

		// Token: 0x04000150 RID: 336
		internal const string WSE600 = "WSE600";

		// Token: 0x04000151 RID: 337
		internal const string WSE601 = "WSE601";

		// Token: 0x04000152 RID: 338
		internal const string WSE602 = "WSE602";

		// Token: 0x04000153 RID: 339
		internal const string WSE603 = "WSE603";

		// Token: 0x04000154 RID: 340
		internal const string WSE604 = "WSE604";

		// Token: 0x04000155 RID: 341
		internal const string WSE605 = "WSE605";

		// Token: 0x04000156 RID: 342
		internal const string WSE606 = "WSE606";

		// Token: 0x04000157 RID: 343
		internal const string WSE607 = "WSE607";

		// Token: 0x04000158 RID: 344
		internal const string WSE608 = "WSE608";

		// Token: 0x04000159 RID: 345
		internal const string WSE609 = "WSE609";

		// Token: 0x0400015A RID: 346
		internal const string WSE610 = "WSE610";

		// Token: 0x0400015B RID: 347
		internal const string WSE611 = "WSE611";

		// Token: 0x0400015C RID: 348
		internal const string WSE612 = "WSE612";

		// Token: 0x0400015D RID: 349
		internal const string WSE613 = "WSE613";

		// Token: 0x0400015E RID: 350
		internal const string WSE614 = "WSE614";

		// Token: 0x0400015F RID: 351
		internal const string WSE615 = "WSE615";

		// Token: 0x04000160 RID: 352
		internal const string WSE616 = "WSE616";

		// Token: 0x04000161 RID: 353
		internal const string WSE617 = "WSE617";

		// Token: 0x04000162 RID: 354
		internal const string WSE618 = "WSE618";

		// Token: 0x04000163 RID: 355
		internal const string WSE619 = "WSE619";

		// Token: 0x04000164 RID: 356
		internal const string WSE620 = "WSE620";

		// Token: 0x04000165 RID: 357
		internal const string WSE621 = "WSE621";

		// Token: 0x04000166 RID: 358
		internal const string WSE622 = "WSE622";

		// Token: 0x04000167 RID: 359
		internal const string WSE623 = "WSE623";

		// Token: 0x04000168 RID: 360
		internal const string WSE624 = "WSE624";

		// Token: 0x04000169 RID: 361
		internal const string WSE625 = "WSE625";

		// Token: 0x0400016A RID: 362
		internal const string WSE626 = "WSE626";

		// Token: 0x0400016B RID: 363
		internal const string WSE627 = "WSE627";

		// Token: 0x0400016C RID: 364
		internal const string WSE628 = "WSE628";

		// Token: 0x0400016D RID: 365
		internal const string WSE629 = "WSE629";

		// Token: 0x0400016E RID: 366
		internal const string WSE630 = "WSE630";

		// Token: 0x0400016F RID: 367
		internal const string WSE631 = "WSE631";

		// Token: 0x04000170 RID: 368
		internal const string WSE632 = "WSE632";

		// Token: 0x04000171 RID: 369
		internal const string WSE633 = "WSE633";

		// Token: 0x04000172 RID: 370
		internal const string WSE634 = "WSE634";

		// Token: 0x04000173 RID: 371
		internal const string WSE635 = "WSE635";

		// Token: 0x04000174 RID: 372
		internal const string WSE701 = "WSE701";

		// Token: 0x04000175 RID: 373
		internal const string WSE702 = "WSE702";

		// Token: 0x04000176 RID: 374
		internal const string WSE703 = "WSE703";

		// Token: 0x04000177 RID: 375
		internal const string WSE704 = "WSE704";

		// Token: 0x04000178 RID: 376
		internal const string WSE705 = "WSE705";

		// Token: 0x04000179 RID: 377
		internal const string WSE706 = "WSE706";

		// Token: 0x0400017A RID: 378
		internal const string WSE707 = "WSE707";

		// Token: 0x0400017B RID: 379
		internal const string WSE708 = "WSE708";

		// Token: 0x0400017C RID: 380
		internal const string WSE709 = "WSE709";

		// Token: 0x0400017D RID: 381
		internal const string WSE710 = "WSE710";

		// Token: 0x0400017E RID: 382
		internal const string WSE711 = "WSE711";

		// Token: 0x0400017F RID: 383
		internal const string WSE712 = "WSE712";

		// Token: 0x04000180 RID: 384
		internal const string WSE713 = "WSE713";

		// Token: 0x04000181 RID: 385
		internal const string WSE715 = "WSE715";

		// Token: 0x04000182 RID: 386
		internal const string WSE716 = "WSE716";

		// Token: 0x04000183 RID: 387
		internal const string WSE717 = "WSE717";

		// Token: 0x04000184 RID: 388
		internal const string WSE718 = "WSE718";

		// Token: 0x04000185 RID: 389
		internal const string WSE719 = "WSE719";

		// Token: 0x04000186 RID: 390
		internal const string WSE720 = "WSE720";

		// Token: 0x04000187 RID: 391
		internal const string WSE721 = "WSE721";

		// Token: 0x04000188 RID: 392
		internal const string WSE801 = "WSE801";

		// Token: 0x04000189 RID: 393
		internal const string WSE802 = "WSE802";

		// Token: 0x0400018A RID: 394
		internal const string WSE803 = "WSE803";

		// Token: 0x0400018B RID: 395
		internal const string WSE804 = "WSE804";

		// Token: 0x0400018C RID: 396
		internal const string WSE805 = "WSE805";

		// Token: 0x0400018D RID: 397
		internal const string WSE806 = "WSE806";

		// Token: 0x0400018E RID: 398
		internal const string WSE807 = "WSE807";

		// Token: 0x0400018F RID: 399
		internal const string WSE808 = "WSE808";

		// Token: 0x04000190 RID: 400
		internal const string WSE809 = "WSE809";

		// Token: 0x04000191 RID: 401
		internal const string WSE810 = "WSE810";

		// Token: 0x04000192 RID: 402
		internal const string WSE811 = "WSE811";

		// Token: 0x04000193 RID: 403
		internal const string WSE812 = "WSE812";

		// Token: 0x04000194 RID: 404
		internal const string WSE813 = "WSE813";

		// Token: 0x04000195 RID: 405
		internal const string WSE814 = "WSE814";

		// Token: 0x04000196 RID: 406
		internal const string WSE815 = "WSE815";

		// Token: 0x04000197 RID: 407
		internal const string WSE816 = "WSE816";

		// Token: 0x04000198 RID: 408
		internal const string WSE817 = "WSE817";

		// Token: 0x04000199 RID: 409
		internal const string WSE818 = "WSE818";

		// Token: 0x0400019A RID: 410
		internal const string WSE819 = "WSE819";

		// Token: 0x0400019B RID: 411
		internal const string WSE820 = "WSE820";

		// Token: 0x0400019C RID: 412
		internal const string WSE821 = "WSE821";

		// Token: 0x0400019D RID: 413
		internal const string WSE822 = "WSE822";

		// Token: 0x0400019E RID: 414
		internal const string WSE823 = "WSE823";

		// Token: 0x0400019F RID: 415
		internal const string WSE824 = "WSE824";

		// Token: 0x040001A0 RID: 416
		internal const string WSE825 = "WSE825";

		// Token: 0x040001A1 RID: 417
		internal const string WSE826 = "WSE826";

		// Token: 0x040001A2 RID: 418
		internal const string WSE827 = "WSE827";

		// Token: 0x040001A3 RID: 419
		internal const string WSE828 = "WSE828";

		// Token: 0x040001A4 RID: 420
		internal const string WSE829 = "WSE829";

		// Token: 0x040001A5 RID: 421
		internal const string WSE830 = "WSE830";

		// Token: 0x040001A6 RID: 422
		internal const string WSE831 = "WSE831";

		// Token: 0x040001A7 RID: 423
		internal const string WSE832 = "WSE832";

		// Token: 0x040001A8 RID: 424
		internal const string WSE833 = "WSE833";

		// Token: 0x040001A9 RID: 425
		internal const string WSE834 = "WSE834";

		// Token: 0x040001AA RID: 426
		internal const string WSE835 = "WSE835";

		// Token: 0x040001AB RID: 427
		internal const string WSE836 = "WSE836";

		// Token: 0x040001AC RID: 428
		internal const string WSE837 = "WSE837";

		// Token: 0x040001AD RID: 429
		internal const string WSE838 = "WSE838";

		// Token: 0x040001AE RID: 430
		internal const string WSE839 = "WSE839";

		// Token: 0x040001AF RID: 431
		internal const string WSE840 = "WSE840";

		// Token: 0x040001B0 RID: 432
		internal const string WSE841 = "WSE841";

		// Token: 0x040001B1 RID: 433
		internal const string WSE842 = "WSE842";

		// Token: 0x040001B2 RID: 434
		internal const string WSE843 = "WSE843";

		// Token: 0x040001B3 RID: 435
		internal const string WSE844 = "WSE844";

		// Token: 0x040001B4 RID: 436
		internal const string WSE845 = "WSE845";

		// Token: 0x040001B5 RID: 437
		internal const string WSE846 = "WSE846";

		// Token: 0x040001B6 RID: 438
		internal const string WSE847 = "WSE847";

		// Token: 0x040001B7 RID: 439
		internal const string WSE848 = "WSE848";

		// Token: 0x040001B8 RID: 440
		internal const string WSE901 = "WSE901";

		// Token: 0x040001B9 RID: 441
		internal const string WSE902 = "WSE902";

		// Token: 0x040001BA RID: 442
		internal const string WSE903 = "WSE903";

		// Token: 0x040001BB RID: 443
		internal const string WSE904 = "WSE904";

		// Token: 0x040001BC RID: 444
		internal const string WSE905 = "WSE905";

		// Token: 0x040001BD RID: 445
		internal const string WSE906 = "WSE906";

		// Token: 0x040001BE RID: 446
		internal const string WSE907 = "WSE907";

		// Token: 0x040001BF RID: 447
		internal const string WSE908 = "WSE908";

		// Token: 0x040001C0 RID: 448
		internal const string WSE909 = "WSE909";

		// Token: 0x040001C1 RID: 449
		internal const string WSE910 = "WSE910";

		// Token: 0x040001C2 RID: 450
		internal const string WSE911 = "WSE911";

		// Token: 0x040001C3 RID: 451
		internal const string WSE912 = "WSE912";

		// Token: 0x040001C4 RID: 452
		internal const string WSE913 = "WSE913";

		// Token: 0x040001C5 RID: 453
		internal const string WSE914 = "WSE914";

		// Token: 0x040001C6 RID: 454
		internal const string Cryptography_Xml_SoapHeader = "Cryptography_Xml_SoapHeader";

		// Token: 0x040001C7 RID: 455
		internal const string Cryptography_Xml_EnvelopedSignatureRequiresContext = "Cryptography_Xml_EnvelopedSignatureRequiresContext";

		// Token: 0x040001C8 RID: 456
		internal const string WSE1300 = "WSE1300";

		// Token: 0x040001C9 RID: 457
		internal const string WSE1301 = "WSE1301";

		// Token: 0x040001CA RID: 458
		internal const string WSE1302 = "WSE1302";

		// Token: 0x040001CB RID: 459
		internal const string WSE1303 = "WSE1303";

		// Token: 0x040001CC RID: 460
		internal const string WSE1400 = "WSE1400";

		// Token: 0x040001CD RID: 461
		internal const string WSE1500 = "WSE1500";

		// Token: 0x040001CE RID: 462
		internal const string WSE1501 = "WSE1501";

		// Token: 0x040001CF RID: 463
		internal const string WSE1600 = "WSE1600";

		// Token: 0x040001D0 RID: 464
		internal const string WSE1601 = "WSE1601";

		// Token: 0x040001D1 RID: 465
		internal const string WSE1602 = "WSE1602";

		// Token: 0x040001D2 RID: 466
		internal const string WSE1603 = "WSE1603";

		// Token: 0x040001D3 RID: 467
		internal const string WSE1604 = "WSE1604";

		// Token: 0x040001D4 RID: 468
		internal const string WSE1605 = "WSE1605";

		// Token: 0x040001D5 RID: 469
		internal const string WSE1606 = "WSE1606";

		// Token: 0x040001D6 RID: 470
		internal const string WSE1607 = "WSE1607";

		// Token: 0x040001D7 RID: 471
		internal const string WSE1608 = "WSE1608";

		// Token: 0x040001D8 RID: 472
		internal const string WSE1609 = "WSE1609";

		// Token: 0x040001D9 RID: 473
		internal const string WSE1610 = "WSE1610";

		// Token: 0x040001DA RID: 474
		internal const string WSE1611 = "WSE1611";

		// Token: 0x040001DB RID: 475
		internal const string WSE1612 = "WSE1612";

		// Token: 0x040001DC RID: 476
		internal const string WSE1613 = "WSE1613";

		// Token: 0x040001DD RID: 477
		internal const string WSE1614 = "WSE1614";

		// Token: 0x040001DE RID: 478
		internal const string WSE1615 = "WSE1615";

		// Token: 0x040001DF RID: 479
		internal const string WSE1616 = "WSE1616";

		// Token: 0x040001E0 RID: 480
		internal const string WSE1617 = "WSE1617";

		// Token: 0x040001E1 RID: 481
		internal const string WSE1618 = "WSE1618";

		// Token: 0x040001E2 RID: 482
		internal const string WSE1619 = "WSE1619";

		// Token: 0x040001E3 RID: 483
		internal const string WSE1620 = "WSE1620";

		// Token: 0x040001E4 RID: 484
		internal const string WSE1621 = "WSE1621";

		// Token: 0x040001E5 RID: 485
		internal const string WSE1622 = "WSE1622";

		// Token: 0x040001E6 RID: 486
		internal const string WSE1623 = "WSE1623";

		// Token: 0x040001E7 RID: 487
		internal const string WSE2000 = "WSE2000";

		// Token: 0x040001E8 RID: 488
		internal const string WSE2001 = "WSE2001";

		// Token: 0x040001E9 RID: 489
		internal const string WSE2002 = "WSE2002";

		// Token: 0x040001EA RID: 490
		internal const string WSE2003 = "WSE2003";

		// Token: 0x040001EB RID: 491
		internal const string WSE2004 = "WSE2004";

		// Token: 0x040001EC RID: 492
		internal const string WSE2005 = "WSE2005";

		// Token: 0x040001ED RID: 493
		internal const string WSE2006 = "WSE2006";

		// Token: 0x040001EE RID: 494
		internal const string WSE2007 = "WSE2007";

		// Token: 0x040001EF RID: 495
		internal const string WSE2008 = "WSE2008";

		// Token: 0x040001F0 RID: 496
		internal const string WSE2009 = "WSE2009";

		// Token: 0x040001F1 RID: 497
		internal const string WSE2010 = "WSE2010";

		// Token: 0x040001F2 RID: 498
		internal const string WSE2011 = "WSE2011";

		// Token: 0x040001F3 RID: 499
		internal const string WSE2012 = "WSE2012";

		// Token: 0x040001F4 RID: 500
		internal const string WSE2013 = "WSE2013";

		// Token: 0x040001F5 RID: 501
		internal const string WSE2014 = "WSE2014";

		// Token: 0x040001F6 RID: 502
		internal const string WSE2015 = "WSE2015";

		// Token: 0x040001F7 RID: 503
		internal const string WSE2016 = "WSE2016";

		// Token: 0x040001F8 RID: 504
		internal const string WSE2017 = "WSE2017";

		// Token: 0x040001F9 RID: 505
		internal const string WSE2018 = "WSE2018";

		// Token: 0x040001FA RID: 506
		internal const string WSE2100 = "WSE2100";

		// Token: 0x040001FB RID: 507
		internal const string WSE2101 = "WSE2101";

		// Token: 0x040001FC RID: 508
		internal const string WSE2102 = "WSE2102";

		// Token: 0x040001FD RID: 509
		internal const string WSE2103 = "WSE2103";

		// Token: 0x040001FE RID: 510
		internal const string WSE2104 = "WSE2104";

		// Token: 0x040001FF RID: 511
		internal const string WSE2105 = "WSE2105";

		// Token: 0x04000200 RID: 512
		internal const string WSE2109 = "WSE2109";

		// Token: 0x04000201 RID: 513
		internal const string WSE2113 = "WSE2113";

		// Token: 0x04000202 RID: 514
		internal const string WSE2114 = "WSE2114";

		// Token: 0x04000203 RID: 515
		internal const string WSE2115 = "WSE2115";

		// Token: 0x04000204 RID: 516
		internal const string WSE2116 = "WSE2116";

		// Token: 0x04000205 RID: 517
		internal const string WSE2117 = "WSE2117";

		// Token: 0x04000206 RID: 518
		internal const string WSE2118 = "WSE2118";

		// Token: 0x04000207 RID: 519
		internal const string WSE2119 = "WSE2119";

		// Token: 0x04000208 RID: 520
		internal const string WSE2120 = "WSE2120";

		// Token: 0x04000209 RID: 521
		internal const string WSE2121 = "WSE2121";

		// Token: 0x0400020A RID: 522
		internal const string WSE2122 = "WSE2122";

		// Token: 0x0400020B RID: 523
		internal const string WSE2123 = "WSE2123";

		// Token: 0x0400020C RID: 524
		internal const string WSE2124 = "WSE2124";

		// Token: 0x0400020D RID: 525
		internal const string WSE2125 = "WSE2125";

		// Token: 0x0400020E RID: 526
		internal const string WSE2126 = "WSE2126";

		// Token: 0x0400020F RID: 527
		internal const string WSE2127 = "WSE2127";

		// Token: 0x04000210 RID: 528
		internal const string WSE2128 = "WSE2128";

		// Token: 0x04000211 RID: 529
		internal const string WSE2129 = "WSE2129";

		// Token: 0x04000212 RID: 530
		internal const string WSE2130 = "WSE2130";

		// Token: 0x04000213 RID: 531
		internal const string WSE2131 = "WSE2131";

		// Token: 0x04000214 RID: 532
		internal const string WSE2132 = "WSE2132";

		// Token: 0x04000215 RID: 533
		internal const string WSE2133 = "WSE2133";

		// Token: 0x04000216 RID: 534
		internal const string WSE2134 = "WSE2134";

		// Token: 0x04000217 RID: 535
		internal const string WSE2135 = "WSE2135";

		// Token: 0x04000218 RID: 536
		internal const string WSE2136 = "WSE2136";

		// Token: 0x04000219 RID: 537
		internal const string WSE2137 = "WSE2137";

		// Token: 0x0400021A RID: 538
		internal const string WSE2138 = "WSE2138";

		// Token: 0x0400021B RID: 539
		internal const string WSE2139 = "WSE2139";

		// Token: 0x0400021C RID: 540
		internal const string WSE2140 = "WSE2140";

		// Token: 0x0400021D RID: 541
		internal const string WSE2141 = "WSE2141";

		// Token: 0x0400021E RID: 542
		internal const string WSE2142 = "WSE2142";

		// Token: 0x0400021F RID: 543
		internal const string WSE2143 = "WSE2143";

		// Token: 0x04000220 RID: 544
		internal const string WSE2144 = "WSE2144";

		// Token: 0x04000221 RID: 545
		internal const string WSE2145 = "WSE2145";

		// Token: 0x04000222 RID: 546
		internal const string WSE2146 = "WSE2146";

		// Token: 0x04000223 RID: 547
		internal const string WSE2147 = "WSE2147";

		// Token: 0x04000224 RID: 548
		internal const string WSE2148 = "WSE2148";

		// Token: 0x04000225 RID: 549
		internal const string WSE2149 = "WSE2149";

		// Token: 0x04000226 RID: 550
		internal const string WSE2150 = "WSE2150";

		// Token: 0x04000227 RID: 551
		internal const string WSE2151 = "WSE2151";

		// Token: 0x04000228 RID: 552
		internal const string WSE2152 = "WSE2152";

		// Token: 0x04000229 RID: 553
		internal const string WSE2154 = "WSE2154";

		// Token: 0x0400022A RID: 554
		internal const string WSE2155 = "WSE2155";

		// Token: 0x0400022B RID: 555
		internal const string WSE2156 = "WSE2156";

		// Token: 0x0400022C RID: 556
		internal const string WSE2157 = "WSE2157";

		// Token: 0x0400022D RID: 557
		internal const string WSE2158 = "WSE2158";

		// Token: 0x0400022E RID: 558
		internal const string WSE2159 = "WSE2159";

		// Token: 0x0400022F RID: 559
		internal const string WSE2160 = "WSE2160";

		// Token: 0x04000230 RID: 560
		internal const string WSE2161 = "WSE2161";

		// Token: 0x04000231 RID: 561
		internal const string WSE2162 = "WSE2162";

		// Token: 0x04000232 RID: 562
		internal const string WSE2163 = "WSE2163";

		// Token: 0x04000233 RID: 563
		internal const string WSE2166 = "WSE2166";

		// Token: 0x04000234 RID: 564
		internal const string WSE2167 = "WSE2167";

		// Token: 0x04000235 RID: 565
		internal const string WSE2168 = "WSE2168";

		// Token: 0x04000236 RID: 566
		internal const string WSE2169 = "WSE2169";

		// Token: 0x04000237 RID: 567
		internal const string WSE2170 = "WSE2170";

		// Token: 0x04000238 RID: 568
		internal const string WSE2173 = "WSE2173";

		// Token: 0x04000239 RID: 569
		internal const string WSE2187 = "WSE2187";

		// Token: 0x0400023A RID: 570
		internal const string WSE2188 = "WSE2188";

		// Token: 0x0400023B RID: 571
		internal const string WSE2193 = "WSE2193";

		// Token: 0x0400023C RID: 572
		internal const string WSE2194 = "WSE2194";

		// Token: 0x0400023D RID: 573
		internal const string WSE2195 = "WSE2195";

		// Token: 0x0400023E RID: 574
		internal const string WSE2198 = "WSE2198";

		// Token: 0x0400023F RID: 575
		internal const string WSE2199 = "WSE2199";

		// Token: 0x04000240 RID: 576
		internal const string WSE2200 = "WSE2200";

		// Token: 0x04000241 RID: 577
		internal const string WSE2201 = "WSE2201";

		// Token: 0x04000242 RID: 578
		internal const string WSE2202 = "WSE2202";

		// Token: 0x04000243 RID: 579
		internal const string WSE2203 = "WSE2203";

		// Token: 0x04000244 RID: 580
		internal const string WSE2204 = "WSE2204";

		// Token: 0x04000245 RID: 581
		internal const string WSE2208 = "WSE2208";

		// Token: 0x04000246 RID: 582
		internal const string WSE2209 = "WSE2209";

		// Token: 0x04000247 RID: 583
		internal const string WSE2210 = "WSE2210";

		// Token: 0x04000248 RID: 584
		internal const string WSE2211 = "WSE2211";

		// Token: 0x04000249 RID: 585
		internal const string WSE2212 = "WSE2212";

		// Token: 0x0400024A RID: 586
		internal const string WSE2213 = "WSE2213";

		// Token: 0x0400024B RID: 587
		internal const string WSE2214 = "WSE2214";

		// Token: 0x0400024C RID: 588
		internal const string WSE2215 = "WSE2215";

		// Token: 0x0400024D RID: 589
		internal const string WSE2216 = "WSE2216";

		// Token: 0x0400024E RID: 590
		internal const string WSE2217 = "WSE2217";

		// Token: 0x0400024F RID: 591
		internal const string WSE2218 = "WSE2218";

		// Token: 0x04000250 RID: 592
		internal const string WSE2219 = "WSE2219";

		// Token: 0x04000251 RID: 593
		internal const string WSE2223 = "WSE2223";

		// Token: 0x04000252 RID: 594
		internal const string WSE2226 = "WSE2226";

		// Token: 0x04000253 RID: 595
		internal const string WSE2238 = "WSE2238";

		// Token: 0x04000254 RID: 596
		internal const string WSE2242 = "WSE2242";

		// Token: 0x04000255 RID: 597
		internal const string WSE2243 = "WSE2243";

		// Token: 0x04000256 RID: 598
		internal const string WSE2244 = "WSE2244";

		// Token: 0x04000257 RID: 599
		internal const string WSE2246 = "WSE2246";

		// Token: 0x04000258 RID: 600
		internal const string WSE2247 = "WSE2247";

		// Token: 0x04000259 RID: 601
		internal const string WSE2248 = "WSE2248";

		// Token: 0x0400025A RID: 602
		internal const string WSE2249 = "WSE2249";

		// Token: 0x0400025B RID: 603
		internal const string WSE2251 = "WSE2251";

		// Token: 0x0400025C RID: 604
		internal const string WSE2254 = "WSE2254";

		// Token: 0x0400025D RID: 605
		internal const string WSE2255 = "WSE2255";

		// Token: 0x0400025E RID: 606
		internal const string WSE2256 = "WSE2256";

		// Token: 0x0400025F RID: 607
		internal const string WSE2257 = "WSE2257";

		// Token: 0x04000260 RID: 608
		internal const string WSE2268 = "WSE2268";

		// Token: 0x04000261 RID: 609
		internal const string WSE2273 = "WSE2273";

		// Token: 0x04000262 RID: 610
		internal const string WSE2275 = "WSE2275";

		// Token: 0x04000263 RID: 611
		internal const string WSE2283 = "WSE2283";

		// Token: 0x04000264 RID: 612
		internal const string WSE2284 = "WSE2284";

		// Token: 0x04000265 RID: 613
		internal const string WSE2288 = "WSE2288";

		// Token: 0x04000266 RID: 614
		internal const string WSE2289 = "WSE2289";

		// Token: 0x04000267 RID: 615
		internal const string WSE2290 = "WSE2290";

		// Token: 0x04000268 RID: 616
		internal const string WSE2292 = "WSE2292";

		// Token: 0x04000269 RID: 617
		internal const string WSE2293 = "WSE2293";

		// Token: 0x0400026A RID: 618
		internal const string WSE2294 = "WSE2294";

		// Token: 0x0400026B RID: 619
		internal const string WSE2297 = "WSE2297";

		// Token: 0x0400026C RID: 620
		internal const string WSE2298 = "WSE2298";

		// Token: 0x0400026D RID: 621
		internal const string WSE2299 = "WSE2299";

		// Token: 0x0400026E RID: 622
		internal const string WSE2300 = "WSE2300";

		// Token: 0x0400026F RID: 623
		internal const string WSE2301 = "WSE2301";

		// Token: 0x04000270 RID: 624
		internal const string WSE2302 = "WSE2302";

		// Token: 0x04000271 RID: 625
		internal const string WSE2304 = "WSE2304";

		// Token: 0x04000272 RID: 626
		internal const string WSE2307 = "WSE2307";

		// Token: 0x04000273 RID: 627
		internal const string WSE2310 = "WSE2310";

		// Token: 0x04000274 RID: 628
		internal const string WSE2312 = "WSE2312";

		// Token: 0x04000275 RID: 629
		internal const string WSE2314 = "WSE2314";

		// Token: 0x04000276 RID: 630
		internal const string WSE2316 = "WSE2316";

		// Token: 0x04000277 RID: 631
		internal const string WSE2319 = "WSE2319";

		// Token: 0x04000278 RID: 632
		internal const string WSE2321 = "WSE2321";

		// Token: 0x04000279 RID: 633
		internal const string WSE2324 = "WSE2324";

		// Token: 0x0400027A RID: 634
		internal const string WSE2326 = "WSE2326";

		// Token: 0x0400027B RID: 635
		internal const string WSE2330 = "WSE2330";

		// Token: 0x0400027C RID: 636
		internal const string WSE2339 = "WSE2339";

		// Token: 0x0400027D RID: 637
		internal const string WSE2340 = "WSE2340";

		// Token: 0x0400027E RID: 638
		internal const string WSE2345 = "WSE2345";

		// Token: 0x0400027F RID: 639
		internal const string WSE2346 = "WSE2346";

		// Token: 0x04000280 RID: 640
		internal const string WSE2347 = "WSE2347";

		// Token: 0x04000281 RID: 641
		internal const string WSE2348 = "WSE2348";

		// Token: 0x04000282 RID: 642
		internal const string WSE2349 = "WSE2349";

		// Token: 0x04000283 RID: 643
		internal const string WSE2350 = "WSE2350";

		// Token: 0x04000284 RID: 644
		internal const string WSE2351 = "WSE2351";

		// Token: 0x04000285 RID: 645
		internal const string WSE2352 = "WSE2352";

		// Token: 0x04000286 RID: 646
		internal const string WSE2353 = "WSE2353";

		// Token: 0x04000287 RID: 647
		internal const string WSE2354 = "WSE2354";

		// Token: 0x04000288 RID: 648
		internal const string WSE2355 = "WSE2355";

		// Token: 0x04000289 RID: 649
		internal const string WSE2356 = "WSE2356";

		// Token: 0x0400028A RID: 650
		internal const string WSE2357 = "WSE2357";

		// Token: 0x0400028B RID: 651
		internal const string WSE2358 = "WSE2358";

		// Token: 0x0400028C RID: 652
		internal const string WSE2359 = "WSE2359";

		// Token: 0x0400028D RID: 653
		internal const string WSE2360 = "WSE2360";

		// Token: 0x0400028E RID: 654
		internal const string WSE2361 = "WSE2361";

		// Token: 0x0400028F RID: 655
		internal const string WSE2362 = "WSE2362";

		// Token: 0x04000290 RID: 656
		internal const string WSE2363 = "WSE2363";

		// Token: 0x04000291 RID: 657
		internal const string WSE2364 = "WSE2364";

		// Token: 0x04000292 RID: 658
		internal const string WSE2365 = "WSE2365";

		// Token: 0x04000293 RID: 659
		internal const string WSE2366 = "WSE2366";

		// Token: 0x04000294 RID: 660
		internal const string WSE2367 = "WSE2367";

		// Token: 0x04000295 RID: 661
		internal const string WSE2368 = "WSE2368";

		// Token: 0x04000296 RID: 662
		internal const string WSE2369 = "WSE2369";

		// Token: 0x04000297 RID: 663
		internal const string WSE2370 = "WSE2370";

		// Token: 0x04000298 RID: 664
		internal const string WSE2371 = "WSE2371";

		// Token: 0x04000299 RID: 665
		internal const string WSE2373 = "WSE2373";

		// Token: 0x0400029A RID: 666
		internal const string WSE2375 = "WSE2375";

		// Token: 0x0400029B RID: 667
		internal const string WSE2376 = "WSE2376";

		// Token: 0x0400029C RID: 668
		internal const string WSE2377 = "WSE2377";

		// Token: 0x0400029D RID: 669
		internal const string WSE2378 = "WSE2378";

		// Token: 0x0400029E RID: 670
		internal const string WSE2379 = "WSE2379";

		// Token: 0x0400029F RID: 671
		internal const string WSE2380 = "WSE2380";

		// Token: 0x040002A0 RID: 672
		internal const string WSE2381 = "WSE2381";

		// Token: 0x040002A1 RID: 673
		internal const string WSE2382 = "WSE2382";

		// Token: 0x040002A2 RID: 674
		internal const string WSE2383 = "WSE2383";

		// Token: 0x040002A3 RID: 675
		internal const string WSE2384 = "WSE2384";

		// Token: 0x040002A4 RID: 676
		internal const string WSE2385 = "WSE2385";

		// Token: 0x040002A5 RID: 677
		internal const string WSE2386 = "WSE2386";

		// Token: 0x040002A6 RID: 678
		internal const string WSE2387 = "WSE2387";

		// Token: 0x040002A7 RID: 679
		internal const string WSE2388 = "WSE2388";

		// Token: 0x040002A8 RID: 680
		internal const string WSE2389 = "WSE2389";

		// Token: 0x040002A9 RID: 681
		internal const string WSE2390 = "WSE2390";

		// Token: 0x040002AA RID: 682
		internal const string WSE2391 = "WSE2391";

		// Token: 0x040002AB RID: 683
		internal const string WSE2392 = "WSE2392";

		// Token: 0x040002AC RID: 684
		internal const string WSE2393 = "WSE2393";

		// Token: 0x040002AD RID: 685
		internal const string WSE2394 = "WSE2394";

		// Token: 0x040002AE RID: 686
		internal const string WSE2395 = "WSE2395";

		// Token: 0x040002AF RID: 687
		internal const string WSE2396 = "WSE2396";

		// Token: 0x040002B0 RID: 688
		internal const string WSE2397 = "WSE2397";

		// Token: 0x040002B1 RID: 689
		internal const string WSE2398 = "WSE2398";

		// Token: 0x040002B2 RID: 690
		internal const string WSE2399 = "WSE2399";

		// Token: 0x040002B3 RID: 691
		internal const string WSE2400 = "WSE2400";

		// Token: 0x040002B4 RID: 692
		internal const string WSE2401 = "WSE2401";

		// Token: 0x040002B5 RID: 693
		internal const string WSE2402 = "WSE2402";

		// Token: 0x040002B6 RID: 694
		internal const string WSE2403 = "WSE2403";

		// Token: 0x040002B7 RID: 695
		internal const string WSE2404 = "WSE2404";

		// Token: 0x040002B8 RID: 696
		internal const string WSE2407 = "WSE2407";

		// Token: 0x040002B9 RID: 697
		internal const string WSE2408 = "WSE2408";

		// Token: 0x040002BA RID: 698
		internal const string WSE2409 = "WSE2409";

		// Token: 0x040002BB RID: 699
		internal const string WSE2410 = "WSE2410";

		// Token: 0x040002BC RID: 700
		internal const string WSE2411 = "WSE2411";

		// Token: 0x040002BD RID: 701
		internal const string WSE2412 = "WSE2412";

		// Token: 0x040002BE RID: 702
		internal const string WSE2415 = "WSE2415";

		// Token: 0x040002BF RID: 703
		internal const string WSE2416 = "WSE2416";

		// Token: 0x040002C0 RID: 704
		internal const string WSE2417 = "WSE2417";

		// Token: 0x040002C1 RID: 705
		internal const string WSE2418 = "WSE2418";

		// Token: 0x040002C2 RID: 706
		internal const string WSE2419 = "WSE2419";

		// Token: 0x040002C3 RID: 707
		internal const string WSE2420 = "WSE2420";

		// Token: 0x040002C4 RID: 708
		internal const string WSE2421 = "WSE2421";

		// Token: 0x040002C5 RID: 709
		internal const string WSE2422 = "WSE2422";

		// Token: 0x040002C6 RID: 710
		internal const string WSE2423 = "WSE2423";

		// Token: 0x040002C7 RID: 711
		internal const string WSE2424 = "WSE2424";

		// Token: 0x040002C8 RID: 712
		internal const string WSE2427 = "WSE2427";

		// Token: 0x040002C9 RID: 713
		internal const string WSE2428 = "WSE2428";

		// Token: 0x040002CA RID: 714
		internal const string WSE2429 = "WSE2429";

		// Token: 0x040002CB RID: 715
		internal const string WSE2430 = "WSE2430";

		// Token: 0x040002CC RID: 716
		internal const string WSE2439 = "WSE2439";

		// Token: 0x040002CD RID: 717
		internal const string WSE2442 = "WSE2442";

		// Token: 0x040002CE RID: 718
		internal const string WSE2443 = "WSE2443";

		// Token: 0x040002CF RID: 719
		internal const string WSE2447 = "WSE2447";

		// Token: 0x040002D0 RID: 720
		internal const string WSE2454 = "WSE2454";

		// Token: 0x040002D1 RID: 721
		internal const string WSE2455 = "WSE2455";

		// Token: 0x040002D2 RID: 722
		internal const string WSE2456 = "WSE2456";

		// Token: 0x040002D3 RID: 723
		internal const string WSE2457 = "WSE2457";

		// Token: 0x040002D4 RID: 724
		internal const string WSE2458 = "WSE2458";

		// Token: 0x040002D5 RID: 725
		internal const string WSE2459 = "WSE2459";

		// Token: 0x040002D6 RID: 726
		internal const string WSE2460 = "WSE2460";

		// Token: 0x040002D7 RID: 727
		internal const string WSE2461 = "WSE2461";

		// Token: 0x040002D8 RID: 728
		internal const string WSE2462 = "WSE2462";

		// Token: 0x040002D9 RID: 729
		internal const string WSE2463 = "WSE2463";

		// Token: 0x040002DA RID: 730
		internal const string WSE2464 = "WSE2464";

		// Token: 0x040002DB RID: 731
		internal const string WSE2465 = "WSE2465";

		// Token: 0x040002DC RID: 732
		internal const string WSE2466 = "WSE2466";

		// Token: 0x040002DD RID: 733
		internal const string WSE2467 = "WSE2467";

		// Token: 0x040002DE RID: 734
		internal const string WSE2468 = "WSE2468";

		// Token: 0x040002DF RID: 735
		internal const string WSE2469 = "WSE2469";

		// Token: 0x040002E0 RID: 736
		internal const string MessageProcessingTerminatedByFilter = "MessageProcessingTerminatedByFilter";

		// Token: 0x040002E1 RID: 737
		internal const string UnprocessedMessage = "UnprocessedMessage";

		// Token: 0x040002E2 RID: 738
		internal const string ProcessedMessage = "ProcessedMessage";

		// Token: 0x040002E3 RID: 739
		internal const string EnteringFilter = "EnteringFilter";

		// Token: 0x040002E4 RID: 740
		internal const string ExitedFilter = "ExitedFilter";

		// Token: 0x040002E5 RID: 741
		internal const string ExceptionThrownWhenProcessingMessage = "ExceptionThrownWhenProcessingMessage";

		// Token: 0x040002E6 RID: 742
		internal const string SignatureConfirmationCheckFailed = "SignatureConfirmationCheckFailed";

		// Token: 0x040002E7 RID: 743
		internal const string ProtectionOrderCheckFailed = "ProtectionOrderCheckFailed";

		// Token: 0x040002E8 RID: 744
		internal const string TimestampCheckFailed = "TimestampCheckFailed";

		// Token: 0x040002E9 RID: 745
		internal const string SignatureTokenCheckFailed = "SignatureTokenCheckFailed";

		// Token: 0x040002EA RID: 746
		internal const string EncryptionTokenCheckFailed = "EncryptionTokenCheckFailed";

		// Token: 0x040002EB RID: 747
		internal const string DerivedKeyTokenCheckFailed = "DerivedKeyTokenCheckFailed";

		// Token: 0x040002EC RID: 748
		internal const string BodyEncryptionCheckFailed = "BodyEncryptionCheckFailed";

		// Token: 0x040002ED RID: 749
		internal const string UsernameTokenEncryptionCheckFailed = "UsernameTokenEncryptionCheckFailed";

		// Token: 0x040002EE RID: 750
		internal const string SignatureTokenRequirementCheckFailed = "SignatureTokenRequirementCheckFailed";

		// Token: 0x040002EF RID: 751
		internal const string UsernameTokenSignatureCheckFailed = "UsernameTokenSignatureCheckFailed";

		// Token: 0x040002F0 RID: 752
		internal const string SignatureEncryptionCheckFailed = "SignatureEncryptionCheckFailed";

		// Token: 0x040002F1 RID: 753
		internal const string SignatureOptionsCheckFailed = "SignatureOptionsCheckFailed";

		// Token: 0x040002F2 RID: 754
		internal const string CustomHeaderSignatureCheckFailed = "CustomHeaderSignatureCheckFailed";

		// Token: 0x040002F3 RID: 755
		internal const string WSE3001 = "WSE3001";

		// Token: 0x040002F4 RID: 756
		internal const string WSE3002 = "WSE3002";

		// Token: 0x040002F5 RID: 757
		internal const string WSE3003 = "WSE3003";

		// Token: 0x040002F6 RID: 758
		internal const string WSE3004 = "WSE3004";

		// Token: 0x040002F7 RID: 759
		internal const string WSE3005 = "WSE3005";

		// Token: 0x040002F8 RID: 760
		internal const string WSE3006 = "WSE3006";

		// Token: 0x040002F9 RID: 761
		private static SR _instance = null;

		// Token: 0x040002FA RID: 762
		private static object _lock = new object();

		// Token: 0x040002FB RID: 763
		private ResourceManager resources;
	}
}
