using System;
using System.Runtime.InteropServices;
using System.Text;

namespace System.ServiceProcess
{
	// Token: 0x0200000B RID: 11
	internal static class NativeMethods
	{
		// Token: 0x06000011 RID: 17
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern IntPtr OpenService(IntPtr databaseHandle, string serviceName, int access);

		// Token: 0x06000012 RID: 18
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern IntPtr RegisterServiceCtrlHandler(string serviceName, Delegate callback);

		// Token: 0x06000013 RID: 19
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern IntPtr RegisterServiceCtrlHandlerEx(string serviceName, Delegate callback, IntPtr userData);

		// Token: 0x06000014 RID: 20
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public unsafe static extern bool SetServiceStatus(IntPtr serviceStatusHandle, NativeMethods.SERVICE_STATUS* status);

		// Token: 0x06000015 RID: 21
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool StartServiceCtrlDispatcher(IntPtr entry);

		// Token: 0x06000016 RID: 22
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern IntPtr CreateService(IntPtr databaseHandle, string serviceName, string displayName, int access, int serviceType, int startType, int errorControl, string binaryPath, string loadOrderGroup, IntPtr pTagId, string dependencies, string servicesStartName, string password);

		// Token: 0x06000017 RID: 23
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool DeleteService(IntPtr serviceHandle);

		// Token: 0x06000018 RID: 24
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		public static extern int LsaOpenPolicy(NativeMethods.LSA_UNICODE_STRING systemName, IntPtr pointerObjectAttributes, int desiredAccess, out IntPtr pointerPolicyHandle);

		// Token: 0x06000019 RID: 25
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		public static extern int LsaAddAccountRights(IntPtr policyHandle, byte[] accountSid, NativeMethods.LSA_UNICODE_STRING userRights, int countOfRights);

		// Token: 0x0600001A RID: 26
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		public static extern int LsaRemoveAccountRights(IntPtr policyHandle, byte[] accountSid, bool allRights, NativeMethods.LSA_UNICODE_STRING userRights, int countOfRights);

		// Token: 0x0600001B RID: 27
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
		public static extern int LsaEnumerateAccountRights(IntPtr policyHandle, byte[] accountSid, out IntPtr pLsaUnicodeStringUserRights, out int RightsCount);

		// Token: 0x0600001C RID: 28
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool LookupAccountName(string systemName, string accountName, byte[] sid, int[] sidLen, char[] refDomainName, int[] domNameLen, [In] [Out] int[] sidNameUse);

		// Token: 0x0600001D RID: 29
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool GetComputerName(StringBuilder lpBuffer, ref int nSize);

		// Token: 0x0600001E RID: 30
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool ChangeServiceConfig2(IntPtr serviceHandle, uint infoLevel, ref NativeMethods.SERVICE_DESCRIPTION serviceDesc);

		// Token: 0x0600001F RID: 31
		[DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
		public static extern bool ChangeServiceConfig2(IntPtr serviceHandle, uint infoLevel, ref NativeMethods.SERVICE_DELAYED_AUTOSTART_INFO serviceDesc);

		// Token: 0x040000A8 RID: 168
		public const int MAX_COMPUTERNAME_LENGTH = 31;

		// Token: 0x040000A9 RID: 169
		public const int WM_POWERBROADCAST = 536;

		// Token: 0x040000AA RID: 170
		public const int NO_ERROR = 0;

		// Token: 0x040000AB RID: 171
		public const int BROADCAST_QUERY_DENY = 1112363332;

		// Token: 0x040000AC RID: 172
		public const int PBT_APMBATTERYLOW = 9;

		// Token: 0x040000AD RID: 173
		public const int PBT_APMOEMEVENT = 11;

		// Token: 0x040000AE RID: 174
		public const int PBT_APMPOWERSTATUSCHANGE = 10;

		// Token: 0x040000AF RID: 175
		public const int PBT_APMQUERYSUSPEND = 0;

		// Token: 0x040000B0 RID: 176
		public const int PBT_APMQUERYSUSPENDFAILED = 2;

		// Token: 0x040000B1 RID: 177
		public const int PBT_APMRESUMEAUTOMATIC = 18;

		// Token: 0x040000B2 RID: 178
		public const int PBT_APMRESUMECRITICAL = 6;

		// Token: 0x040000B3 RID: 179
		public const int PBT_APMRESUMESUSPEND = 7;

		// Token: 0x040000B4 RID: 180
		public const int PBT_APMSUSPEND = 4;

		// Token: 0x040000B5 RID: 181
		public const int ERROR_MORE_DATA = 234;

		// Token: 0x040000B6 RID: 182
		public const int ERROR_INSUFFICIENT_BUFFER = 122;

		// Token: 0x040000B7 RID: 183
		public const int ERROR_EXCEPTION_IN_SERVICE = 1064;

		// Token: 0x040000B8 RID: 184
		public const int MB_OK = 0;

		// Token: 0x040000B9 RID: 185
		public const int MB_OKCANCEL = 1;

		// Token: 0x040000BA RID: 186
		public const int MB_ABORTRETRYIGNORE = 2;

		// Token: 0x040000BB RID: 187
		public const int MB_YESNOCANCEL = 3;

		// Token: 0x040000BC RID: 188
		public const int MB_YESNO = 4;

		// Token: 0x040000BD RID: 189
		public const int MB_RETRYCANCEL = 5;

		// Token: 0x040000BE RID: 190
		public const int MB_ICONHAND = 16;

		// Token: 0x040000BF RID: 191
		public const int MB_ICONQUESTION = 32;

		// Token: 0x040000C0 RID: 192
		public const int MB_ICONEXCLAMATION = 48;

		// Token: 0x040000C1 RID: 193
		public const int MB_ICONASTERISK = 64;

		// Token: 0x040000C2 RID: 194
		public const int MB_USERICON = 128;

		// Token: 0x040000C3 RID: 195
		public const int MB_ICONWARNING = 48;

		// Token: 0x040000C4 RID: 196
		public const int MB_ICONERROR = 16;

		// Token: 0x040000C5 RID: 197
		public const int MB_ICONINFORMATION = 64;

		// Token: 0x040000C6 RID: 198
		public const int MB_DEFBUTTON1 = 0;

		// Token: 0x040000C7 RID: 199
		public const int MB_DEFBUTTON2 = 256;

		// Token: 0x040000C8 RID: 200
		public const int MB_DEFBUTTON3 = 512;

		// Token: 0x040000C9 RID: 201
		public const int MB_DEFBUTTON4 = 768;

		// Token: 0x040000CA RID: 202
		public const int MB_APPLMODAL = 0;

		// Token: 0x040000CB RID: 203
		public const int MB_SYSTEMMODAL = 4096;

		// Token: 0x040000CC RID: 204
		public const int MB_TASKMODAL = 8192;

		// Token: 0x040000CD RID: 205
		public const int MB_HELP = 16384;

		// Token: 0x040000CE RID: 206
		public const int MB_NOFOCUS = 32768;

		// Token: 0x040000CF RID: 207
		public const int MB_SETFOREGROUND = 65536;

		// Token: 0x040000D0 RID: 208
		public const int MB_DEFAULT_DESKTOP_ONLY = 131072;

		// Token: 0x040000D1 RID: 209
		public const int MB_TOPMOST = 262144;

		// Token: 0x040000D2 RID: 210
		public const int MB_RIGHT = 524288;

		// Token: 0x040000D3 RID: 211
		public const int MB_RTLREADING = 1048576;

		// Token: 0x040000D4 RID: 212
		public const int MB_SERVICE_NOTIFICATION = 2097152;

		// Token: 0x040000D5 RID: 213
		public const int MB_SERVICE_NOTIFICATION_NT3X = 262144;

		// Token: 0x040000D6 RID: 214
		public const int MB_TYPEMASK = 15;

		// Token: 0x040000D7 RID: 215
		public const int MB_ICONMASK = 240;

		// Token: 0x040000D8 RID: 216
		public const int MB_DEFMASK = 3840;

		// Token: 0x040000D9 RID: 217
		public const int MB_MODEMASK = 12288;

		// Token: 0x040000DA RID: 218
		public const int MB_MISCMASK = 49152;

		// Token: 0x040000DB RID: 219
		public const int STANDARD_RIGHTS_DELETE = 65536;

		// Token: 0x040000DC RID: 220
		public const int STANDARD_RIGHTS_REQUIRED = 983040;

		// Token: 0x040000DD RID: 221
		public const int SERVICE_NO_CHANGE = -1;

		// Token: 0x040000DE RID: 222
		public const int ACCESS_TYPE_CHANGE_CONFIG = 2;

		// Token: 0x040000DF RID: 223
		public const int ACCESS_TYPE_ENUMERATE_DEPENDENTS = 8;

		// Token: 0x040000E0 RID: 224
		public const int ACCESS_TYPE_INTERROGATE = 128;

		// Token: 0x040000E1 RID: 225
		public const int ACCESS_TYPE_PAUSE_CONTINUE = 64;

		// Token: 0x040000E2 RID: 226
		public const int ACCESS_TYPE_QUERY_CONFIG = 1;

		// Token: 0x040000E3 RID: 227
		public const int ACCESS_TYPE_QUERY_STATUS = 4;

		// Token: 0x040000E4 RID: 228
		public const int ACCESS_TYPE_START = 16;

		// Token: 0x040000E5 RID: 229
		public const int ACCESS_TYPE_STOP = 32;

		// Token: 0x040000E6 RID: 230
		public const int ACCESS_TYPE_USER_DEFINED_CONTROL = 256;

		// Token: 0x040000E7 RID: 231
		public const int ACCESS_TYPE_ALL = 983551;

		// Token: 0x040000E8 RID: 232
		public const int ACCEPT_NETBINDCHANGE = 16;

		// Token: 0x040000E9 RID: 233
		public const int ACCEPT_PAUSE_CONTINUE = 2;

		// Token: 0x040000EA RID: 234
		public const int ACCEPT_PARAMCHANGE = 8;

		// Token: 0x040000EB RID: 235
		public const int ACCEPT_POWEREVENT = 64;

		// Token: 0x040000EC RID: 236
		public const int ACCEPT_SHUTDOWN = 4;

		// Token: 0x040000ED RID: 237
		public const int ACCEPT_STOP = 1;

		// Token: 0x040000EE RID: 238
		public const int ACCEPT_SESSIONCHANGE = 128;

		// Token: 0x040000EF RID: 239
		public const int CONTROL_CONTINUE = 3;

		// Token: 0x040000F0 RID: 240
		public const int CONTROL_INTERROGATE = 4;

		// Token: 0x040000F1 RID: 241
		public const int CONTROL_NETBINDADD = 7;

		// Token: 0x040000F2 RID: 242
		public const int CONTROL_NETBINDDISABLE = 10;

		// Token: 0x040000F3 RID: 243
		public const int CONTROL_NETBINDENABLE = 9;

		// Token: 0x040000F4 RID: 244
		public const int CONTROL_NETBINDREMOVE = 8;

		// Token: 0x040000F5 RID: 245
		public const int CONTROL_PARAMCHANGE = 6;

		// Token: 0x040000F6 RID: 246
		public const int CONTROL_PAUSE = 2;

		// Token: 0x040000F7 RID: 247
		public const int CONTROL_POWEREVENT = 13;

		// Token: 0x040000F8 RID: 248
		public const int CONTROL_SHUTDOWN = 5;

		// Token: 0x040000F9 RID: 249
		public const int CONTROL_STOP = 1;

		// Token: 0x040000FA RID: 250
		public const int CONTROL_DEVICEEVENT = 11;

		// Token: 0x040000FB RID: 251
		public const int CONTROL_SESSIONCHANGE = 14;

		// Token: 0x040000FC RID: 252
		public const int SERVICE_CONFIG_DESCRIPTION = 1;

		// Token: 0x040000FD RID: 253
		public const int SERVICE_CONFIG_FAILURE_ACTIONS = 2;

		// Token: 0x040000FE RID: 254
		public const int SERVICE_CONFIG_DELAYED_AUTO_START_INFO = 3;

		// Token: 0x040000FF RID: 255
		public static readonly string DATABASE_ACTIVE = "ServicesActive";

		// Token: 0x04000100 RID: 256
		public static readonly string DATABASE_FAILED = "ServicesFailed";

		// Token: 0x04000101 RID: 257
		public const int ERROR_CONTROL_CRITICAL = 3;

		// Token: 0x04000102 RID: 258
		public const int ERROR_CONTROL_IGNORE = 0;

		// Token: 0x04000103 RID: 259
		public const int ERROR_CONTROL_NORMAL = 1;

		// Token: 0x04000104 RID: 260
		public const int ERROR_CONTROL_SEVERE = 2;

		// Token: 0x04000105 RID: 261
		public const int SC_MANAGER_CONNECT = 1;

		// Token: 0x04000106 RID: 262
		public const int SC_MANAGER_CREATE_SERVICE = 2;

		// Token: 0x04000107 RID: 263
		public const int SC_MANAGER_ENUMERATE_SERVICE = 4;

		// Token: 0x04000108 RID: 264
		public const int SC_MANAGER_LOCK = 8;

		// Token: 0x04000109 RID: 265
		public const int SC_MANAGER_MODIFY_BOOT_CONFIG = 32;

		// Token: 0x0400010A RID: 266
		public const int SC_MANAGER_QUERY_LOCK_STATUS = 16;

		// Token: 0x0400010B RID: 267
		public const int SC_MANAGER_ALL = 983103;

		// Token: 0x0400010C RID: 268
		public const int SC_ENUM_PROCESS_INFO = 0;

		// Token: 0x0400010D RID: 269
		public const int SERVICE_QUERY_CONFIG = 1;

		// Token: 0x0400010E RID: 270
		public const int SERVICE_CHANGE_CONFIG = 2;

		// Token: 0x0400010F RID: 271
		public const int SERVICE_QUERY_STATUS = 4;

		// Token: 0x04000110 RID: 272
		public const int SERVICE_ENUMERATE_DEPENDENTS = 8;

		// Token: 0x04000111 RID: 273
		public const int SERVICE_START = 16;

		// Token: 0x04000112 RID: 274
		public const int SERVICE_STOP = 32;

		// Token: 0x04000113 RID: 275
		public const int SERVICE_PAUSE_CONTINUE = 64;

		// Token: 0x04000114 RID: 276
		public const int SERVICE_INTERROGATE = 128;

		// Token: 0x04000115 RID: 277
		public const int SERVICE_USER_DEFINED_CONTROL = 256;

		// Token: 0x04000116 RID: 278
		public const int SERVICE_ALL_ACCESS = 983551;

		// Token: 0x04000117 RID: 279
		public const int SERVICE_TYPE_ADAPTER = 4;

		// Token: 0x04000118 RID: 280
		public const int SERVICE_TYPE_FILE_SYSTEM_DRIVER = 2;

		// Token: 0x04000119 RID: 281
		public const int SERVICE_TYPE_INTERACTIVE_PROCESS = 256;

		// Token: 0x0400011A RID: 282
		public const int SERVICE_TYPE_KERNEL_DRIVER = 1;

		// Token: 0x0400011B RID: 283
		public const int SERVICE_TYPE_RECOGNIZER_DRIVER = 8;

		// Token: 0x0400011C RID: 284
		public const int SERVICE_TYPE_WIN32_OWN_PROCESS = 16;

		// Token: 0x0400011D RID: 285
		public const int SERVICE_TYPE_WIN32_SHARE_PROCESS = 32;

		// Token: 0x0400011E RID: 286
		public const int SERVICE_TYPE_WIN32 = 48;

		// Token: 0x0400011F RID: 287
		public const int SERVICE_TYPE_DRIVER = 11;

		// Token: 0x04000120 RID: 288
		public const int SERVICE_TYPE_ALL = 319;

		// Token: 0x04000121 RID: 289
		public const int START_TYPE_AUTO = 2;

		// Token: 0x04000122 RID: 290
		public const int START_TYPE_BOOT = 0;

		// Token: 0x04000123 RID: 291
		public const int START_TYPE_DEMAND = 3;

		// Token: 0x04000124 RID: 292
		public const int START_TYPE_DISABLED = 4;

		// Token: 0x04000125 RID: 293
		public const int START_TYPE_SYSTEM = 1;

		// Token: 0x04000126 RID: 294
		public const int SERVICE_ACTIVE = 1;

		// Token: 0x04000127 RID: 295
		public const int SERVICE_INACTIVE = 2;

		// Token: 0x04000128 RID: 296
		public const int SERVICE_STATE_ALL = 3;

		// Token: 0x04000129 RID: 297
		public const int STATE_CONTINUE_PENDING = 5;

		// Token: 0x0400012A RID: 298
		public const int STATE_PAUSED = 7;

		// Token: 0x0400012B RID: 299
		public const int STATE_PAUSE_PENDING = 6;

		// Token: 0x0400012C RID: 300
		public const int STATE_RUNNING = 4;

		// Token: 0x0400012D RID: 301
		public const int STATE_START_PENDING = 2;

		// Token: 0x0400012E RID: 302
		public const int STATE_STOPPED = 1;

		// Token: 0x0400012F RID: 303
		public const int STATE_STOP_PENDING = 3;

		// Token: 0x04000130 RID: 304
		public const int STATUS_ACTIVE = 1;

		// Token: 0x04000131 RID: 305
		public const int STATUS_INACTIVE = 2;

		// Token: 0x04000132 RID: 306
		public const int STATUS_ALL = 3;

		// Token: 0x04000133 RID: 307
		public const int POLICY_VIEW_LOCAL_INFORMATION = 1;

		// Token: 0x04000134 RID: 308
		public const int POLICY_VIEW_AUDIT_INFORMATION = 2;

		// Token: 0x04000135 RID: 309
		public const int POLICY_GET_PRIVATE_INFORMATION = 4;

		// Token: 0x04000136 RID: 310
		public const int POLICY_TRUST_ADMIN = 8;

		// Token: 0x04000137 RID: 311
		public const int POLICY_CREATE_ACCOUNT = 16;

		// Token: 0x04000138 RID: 312
		public const int POLICY_CREATE_SECRET = 32;

		// Token: 0x04000139 RID: 313
		public const int POLICY_CREATE_PRIVILEGE = 64;

		// Token: 0x0400013A RID: 314
		public const int POLICY_SET_DEFAULT_QUOTA_LIMITS = 128;

		// Token: 0x0400013B RID: 315
		public const int POLICY_SET_AUDIT_REQUIREMENTS = 256;

		// Token: 0x0400013C RID: 316
		public const int POLICY_AUDIT_LOG_ADMIN = 512;

		// Token: 0x0400013D RID: 317
		public const int POLICY_SERVER_ADMIN = 1024;

		// Token: 0x0400013E RID: 318
		public const int POLICY_LOOKUP_NAMES = 2048;

		// Token: 0x0400013F RID: 319
		public const int POLICY_ALL_ACCESS = 985087;

		// Token: 0x04000140 RID: 320
		public const int STATUS_OBJECT_NAME_NOT_FOUND = -1073741772;

		// Token: 0x04000141 RID: 321
		public const int WTS_CONSOLE_CONNECT = 1;

		// Token: 0x04000142 RID: 322
		public const int WTS_CONSOLE_DISCONNECT = 2;

		// Token: 0x04000143 RID: 323
		public const int WTS_REMOTE_CONNECT = 3;

		// Token: 0x04000144 RID: 324
		public const int WTS_REMOTE_DISCONNECT = 4;

		// Token: 0x04000145 RID: 325
		public const int WTS_SESSION_LOGON = 5;

		// Token: 0x04000146 RID: 326
		public const int WTS_SESSION_LOGOFF = 6;

		// Token: 0x04000147 RID: 327
		public const int WTS_SESSION_LOCK = 7;

		// Token: 0x04000148 RID: 328
		public const int WTS_SESSION_UNLOCK = 8;

		// Token: 0x04000149 RID: 329
		public const int WTS_SESSION_REMOTE_CONTROL = 9;

		// Token: 0x02000027 RID: 39
		[ComVisible(false)]
		public enum StructFormat
		{
			// Token: 0x04000236 RID: 566
			Ansi = 1,
			// Token: 0x04000237 RID: 567
			Unicode,
			// Token: 0x04000238 RID: 568
			Auto
		}

		// Token: 0x02000028 RID: 40
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public class ENUM_SERVICE_STATUS
		{
			// Token: 0x04000239 RID: 569
			public string serviceName;

			// Token: 0x0400023A RID: 570
			public string displayName;

			// Token: 0x0400023B RID: 571
			public int serviceType;

			// Token: 0x0400023C RID: 572
			public int currentState;

			// Token: 0x0400023D RID: 573
			public int controlsAccepted;

			// Token: 0x0400023E RID: 574
			public int win32ExitCode;

			// Token: 0x0400023F RID: 575
			public int serviceSpecificExitCode;

			// Token: 0x04000240 RID: 576
			public int checkPoint;

			// Token: 0x04000241 RID: 577
			public int waitHint;
		}

		// Token: 0x02000029 RID: 41
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public class ENUM_SERVICE_STATUS_PROCESS
		{
			// Token: 0x04000242 RID: 578
			public string serviceName;

			// Token: 0x04000243 RID: 579
			public string displayName;

			// Token: 0x04000244 RID: 580
			public int serviceType;

			// Token: 0x04000245 RID: 581
			public int currentState;

			// Token: 0x04000246 RID: 582
			public int controlsAccepted;

			// Token: 0x04000247 RID: 583
			public int win32ExitCode;

			// Token: 0x04000248 RID: 584
			public int serviceSpecificExitCode;

			// Token: 0x04000249 RID: 585
			public int checkPoint;

			// Token: 0x0400024A RID: 586
			public int waitHint;

			// Token: 0x0400024B RID: 587
			public int processID;

			// Token: 0x0400024C RID: 588
			public int serviceFlags;
		}

		// Token: 0x0200002A RID: 42
		public struct SERVICE_STATUS
		{
			// Token: 0x0400024D RID: 589
			public int serviceType;

			// Token: 0x0400024E RID: 590
			public int currentState;

			// Token: 0x0400024F RID: 591
			public int controlsAccepted;

			// Token: 0x04000250 RID: 592
			public int win32ExitCode;

			// Token: 0x04000251 RID: 593
			public int serviceSpecificExitCode;

			// Token: 0x04000252 RID: 594
			public int checkPoint;

			// Token: 0x04000253 RID: 595
			public int waitHint;
		}

		// Token: 0x0200002B RID: 43
		[StructLayout(LayoutKind.Sequential)]
		public class QUERY_SERVICE_CONFIG
		{
			// Token: 0x04000254 RID: 596
			public int dwServiceType;

			// Token: 0x04000255 RID: 597
			public int dwStartType;

			// Token: 0x04000256 RID: 598
			public int dwErrorControl;

			// Token: 0x04000257 RID: 599
			public unsafe char* lpBinaryPathName;

			// Token: 0x04000258 RID: 600
			public unsafe char* lpLoadOrderGroup;

			// Token: 0x04000259 RID: 601
			public int dwTagId;

			// Token: 0x0400025A RID: 602
			public unsafe char* lpDependencies;

			// Token: 0x0400025B RID: 603
			public unsafe char* lpServiceStartName;

			// Token: 0x0400025C RID: 604
			public unsafe char* lpDisplayName;
		}

		// Token: 0x0200002C RID: 44
		[StructLayout(LayoutKind.Sequential)]
		public class SERVICE_TABLE_ENTRY
		{
			// Token: 0x0400025D RID: 605
			public IntPtr name;

			// Token: 0x0400025E RID: 606
			public Delegate callback;
		}

		// Token: 0x0200002D RID: 45
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public class LSA_UNICODE_STRING
		{
			// Token: 0x0400025F RID: 607
			public short length;

			// Token: 0x04000260 RID: 608
			public short maximumLength;

			// Token: 0x04000261 RID: 609
			public string buffer;
		}

		// Token: 0x0200002E RID: 46
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public class LSA_UNICODE_STRING_withPointer
		{
			// Token: 0x04000262 RID: 610
			public short length;

			// Token: 0x04000263 RID: 611
			public short maximumLength;

			// Token: 0x04000264 RID: 612
			public IntPtr pwstr = (IntPtr)0;
		}

		// Token: 0x0200002F RID: 47
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public class LSA_OBJECT_ATTRIBUTES
		{
			// Token: 0x04000265 RID: 613
			public int length;

			// Token: 0x04000266 RID: 614
			public IntPtr rootDirectory = (IntPtr)0;

			// Token: 0x04000267 RID: 615
			public IntPtr pointerLsaString = (IntPtr)0;

			// Token: 0x04000268 RID: 616
			public int attributes;

			// Token: 0x04000269 RID: 617
			public IntPtr pointerSecurityDescriptor = (IntPtr)0;

			// Token: 0x0400026A RID: 618
			public IntPtr pointerSecurityQualityOfService = (IntPtr)0;
		}

		// Token: 0x02000030 RID: 48
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public struct SERVICE_DESCRIPTION
		{
			// Token: 0x0400026B RID: 619
			public IntPtr description;
		}

		// Token: 0x02000031 RID: 49
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public struct SERVICE_DELAYED_AUTOSTART_INFO
		{
			// Token: 0x0400026C RID: 620
			public bool fDelayedAutostart;
		}

		// Token: 0x02000032 RID: 50
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public struct SERVICE_FAILURE_ACTIONS
		{
			// Token: 0x0400026D RID: 621
			public uint dwResetPeriod;

			// Token: 0x0400026E RID: 622
			public IntPtr rebootMsg;

			// Token: 0x0400026F RID: 623
			public IntPtr command;

			// Token: 0x04000270 RID: 624
			public uint numActions;

			// Token: 0x04000271 RID: 625
			public unsafe NativeMethods.SC_ACTION* actions;
		}

		// Token: 0x02000033 RID: 51
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public struct SC_ACTION
		{
			// Token: 0x04000272 RID: 626
			public int type;

			// Token: 0x04000273 RID: 627
			public uint delay;
		}

		// Token: 0x02000034 RID: 52
		[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
		public class WTSSESSION_NOTIFICATION
		{
			// Token: 0x04000274 RID: 628
			public int size;

			// Token: 0x04000275 RID: 629
			public int sessionId;
		}

		// Token: 0x02000035 RID: 53
		// (Invoke) Token: 0x06000117 RID: 279
		public delegate void ServiceMainCallback(int argCount, IntPtr argPointer);

		// Token: 0x02000036 RID: 54
		// (Invoke) Token: 0x0600011B RID: 283
		public delegate void ServiceControlCallback(int control);

		// Token: 0x02000037 RID: 55
		// (Invoke) Token: 0x0600011F RID: 287
		public delegate int ServiceControlCallbackEx(int control, int eventType, IntPtr eventData, IntPtr eventContext);
	}
}
