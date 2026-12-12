using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;

namespace System.Web.Security
{
	// Token: 0x020005CB RID: 1483
	[ComVisible(false)]
	[SuppressUnmanagedCodeSecurity]
	internal static class NativeComInterfaces
	{
		// Token: 0x04002884 RID: 10372
		internal const int ADS_SETTYPE_FULL = 1;

		// Token: 0x04002885 RID: 10373
		internal const int ADS_SETTYPE_DN = 4;

		// Token: 0x04002886 RID: 10374
		internal const int ADS_FORMAT_PROVIDER = 10;

		// Token: 0x04002887 RID: 10375
		internal const int ADS_FORMAT_SERVER = 9;

		// Token: 0x04002888 RID: 10376
		internal const int ADS_FORMAT_X500_DN = 7;

		// Token: 0x04002889 RID: 10377
		internal const int ADS_ESCAPEDMODE_ON = 2;

		// Token: 0x0400288A RID: 10378
		internal const int ADS_ESCAPEDMODE_OFF = 3;

		// Token: 0x020009FD RID: 2557
		[Guid("080d0d78-f421-11d0-a36e-00c04fb950dc")]
		[ComImport]
		internal class Pathname
		{
			// Token: 0x06006D47 RID: 27975
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			public extern Pathname();
		}

		// Token: 0x020009FE RID: 2558
		[Guid("D592AED4-F420-11D0-A36E-00C04FB950DC")]
		[InterfaceType(ComInterfaceType.InterfaceIsDual)]
		[ComImport]
		internal interface IAdsPathname
		{
			// Token: 0x06006D48 RID: 27976
			[SuppressUnmanagedCodeSecurity]
			int Set([MarshalAs(UnmanagedType.BStr)] [In] string bstrADsPath, [MarshalAs(UnmanagedType.U4)] [In] int lnSetType);

			// Token: 0x06006D49 RID: 27977
			int SetDisplayType([MarshalAs(UnmanagedType.U4)] [In] int lnDisplayType);

			// Token: 0x06006D4A RID: 27978
			[SuppressUnmanagedCodeSecurity]
			[return: MarshalAs(UnmanagedType.BStr)]
			string Retrieve([MarshalAs(UnmanagedType.U4)] [In] int lnFormatType);

			// Token: 0x06006D4B RID: 27979
			[return: MarshalAs(UnmanagedType.U4)]
			int GetNumElements();

			// Token: 0x06006D4C RID: 27980
			[return: MarshalAs(UnmanagedType.BStr)]
			string GetElement([MarshalAs(UnmanagedType.U4)] [In] int lnElementIndex);

			// Token: 0x06006D4D RID: 27981
			void AddLeafElement([MarshalAs(UnmanagedType.BStr)] [In] string bstrLeafElement);

			// Token: 0x06006D4E RID: 27982
			void RemoveLeafElement();

			// Token: 0x06006D4F RID: 27983
			[return: MarshalAs(UnmanagedType.Interface)]
			object CopyPath();

			// Token: 0x06006D50 RID: 27984
			[SuppressUnmanagedCodeSecurity]
			[return: MarshalAs(UnmanagedType.BStr)]
			string GetEscapedElement([MarshalAs(UnmanagedType.U4)] [In] int lnReserved, [MarshalAs(UnmanagedType.BStr)] [In] string bstrInStr);

			// Token: 0x17001E1E RID: 7710
			// (get) Token: 0x06006D51 RID: 27985
			// (set) Token: 0x06006D52 RID: 27986
			int EscapedMode
			{
				get; [SuppressUnmanagedCodeSecurity]
				set;
			}
		}

		// Token: 0x020009FF RID: 2559
		[Guid("927971f5-0939-11d1-8be1-00c04fd8d503")]
		[ComImport]
		internal class LargeInteger
		{
			// Token: 0x06006D53 RID: 27987
			[MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
			public extern LargeInteger();
		}

		// Token: 0x02000A00 RID: 2560
		[Guid("9068270b-0939-11d1-8be1-00c04fd8d503")]
		[InterfaceType(ComInterfaceType.InterfaceIsDual)]
		[ComImport]
		internal interface IAdsLargeInteger
		{
			// Token: 0x17001E1F RID: 7711
			// (get) Token: 0x06006D54 RID: 27988
			// (set) Token: 0x06006D55 RID: 27989
			long HighPart
			{
				[SuppressUnmanagedCodeSecurity]
				get;
				[SuppressUnmanagedCodeSecurity]
				set;
			}

			// Token: 0x17001E20 RID: 7712
			// (get) Token: 0x06006D56 RID: 27990
			// (set) Token: 0x06006D57 RID: 27991
			long LowPart
			{
				[SuppressUnmanagedCodeSecurity]
				get;
				[SuppressUnmanagedCodeSecurity]
				set;
			}
		}
	}
}
