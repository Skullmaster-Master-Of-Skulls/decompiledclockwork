using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;

// Token: 0x0200000D RID: 13
internal class ADALNativeWrapper
{
	// Token: 0x0600009A RID: 154 RVA: 0x00004420 File Offset: 0x00003820
	private static _GUID ToGUID(ValueType guid)
	{
		ref byte ptr = ref ((Guid)guid).ToByteArray()[0];
		_GUID guid2;
		cpblk(ref guid2, ref ptr, 16);
		return guid2;
	}

	// Token: 0x0600009B RID: 155 RVA: 0x0000444C File Offset: 0x0000384C
	internal static int ADALInitialize()
	{
		return <Module>.SNISecADALInitialize();
	}

	// Token: 0x0600009C RID: 156 RVA: 0x00004460 File Offset: 0x00003860
	private unsafe static byte[] ADALGetAccessToken(string username, IntPtr password, string stsURL, string servicePrincipalName, ValueType correlationId, string clientId, bool* fWindowsIntegrated, ref long fileTime)
	{
		byte b;
		if (!(username != null) && *fWindowsIntegrated == 0)
		{
			b = 0;
		}
		else
		{
			b = 1;
		}
		Debug.Assert(b != 0, "User name is null and its not windows integrated authentication.");
		byte b2;
		if (!(password != IntPtr.Zero) && *fWindowsIntegrated == 0)
		{
			b2 = 0;
		}
		else
		{
			b2 = 1;
		}
		Debug.Assert(b2 != 0, "Password is null and its not windows integrated authentication.");
		Debug.Assert(stsURL != null, "stsURL is null.");
		Debug.Assert(servicePrincipalName != null, "ServicePrincipalName is null.");
		Debug.Assert(clientId != null, "Ado ClientId is null.");
		byte b3 = ((correlationId != Guid.Empty) ? 1 : 0);
		Debug.Assert(b3 != 0, "CorrelationId is Guid::Empty.");
		ref ushort ptr = null;
		ushort* ptr2 = null;
		if (*fWindowsIntegrated == 0)
		{
			ref byte ptr3 = username;
			if ((ref ptr3) != null)
			{
				ptr3 = (long)RuntimeHelpers.OffsetToStringData + (ref ptr3);
			}
			ptr = ref ptr3;
			ptr2 = (ushort*)password.ToPointer();
		}
		ref byte ptr4 = stsURL;
		if ((ref ptr4) != null)
		{
			ptr4 = (long)RuntimeHelpers.OffsetToStringData + (ref ptr4);
		}
		ref ushort ptr5 = ref ptr4;
		ref byte ptr6 = servicePrincipalName;
		if ((ref ptr6) != null)
		{
			ptr6 = (long)RuntimeHelpers.OffsetToStringData + (ref ptr6);
		}
		ref ushort ptr7 = ref ptr6;
		ref byte ptr8 = clientId;
		if ((ref ptr8) != null)
		{
			ptr8 = (long)RuntimeHelpers.OffsetToStringData + (ref ptr8);
		}
		ref ushort ptr9 = ref ptr8;
		ushort* ptr10 = null;
		ushort* ptr11 = null;
		uint num = 0;
		uint num2 = 0;
		uint num3 = 0;
		uint num4 = 0;
		_FILETIME filetime;
		initblk(ref filetime, 0, 8L);
		_GUID guid = ADALNativeWrapper.ToGUID(correlationId);
		byte[] array2;
		try
		{
			uint num5 = <Module>.SNISecADALGetAccessToken(ref ptr, ptr2, ref ptr5, ref ptr7, ref guid, ref ptr9, fWindowsIntegrated, &ptr10, ref num, &ptr11, ref num2, ref num3, ref num4, ref filetime);
			if (num5 != null)
			{
				byte b4 = ((ptr10 == null) ? 1 : 0);
				Debug.Assert(b4 != 0, "pToken is not null in error case.");
				byte b5 = ((num == 0) ? 1 : 0);
				Debug.Assert(b5 != 0, "Token length is not 0 in error case.");
				string text = string.Empty;
				if (ptr11 != null)
				{
					text = Marshal.PtrToStringUni((IntPtr)((void*)ptr11), num2);
				}
				throw new AdalException(text, num5, num3, num4);
			}
			byte b6 = ((ptr10 != null) ? 1 : 0);
			Debug.Assert(b6 != 0, "pToken is null.");
			byte b7 = ((num > 0) ? 1 : 0);
			Debug.Assert(b7 != 0, "token length is less than or equal to 0.");
			byte b8 = ((ptr11 == null) ? 1 : 0);
			Debug.Assert(b8 != 0, "pErrorDescription is not null");
			byte b9 = ((num2 == 0) ? 1 : 0);
			Debug.Assert(b9 != 0, "ErrorDescription length is not 0.");
			IntPtr intPtr = (IntPtr)((void*)ptr10);
			byte[] array = new byte[num];
			Marshal.Copy(intPtr, array, 0, num);
			fileTime = (long)((ulong)(*((ref filetime) + 4)) * 4294967296UL + filetime);
			array2 = array;
		}
		finally
		{
			if (ptr10 != null)
			{
				<Module>.delete[]((void*)ptr10);
			}
			if (ptr11 != null)
			{
				<Module>.delete[]((void*)ptr11);
			}
		}
		return array2;
	}

	// Token: 0x0600009D RID: 157 RVA: 0x00004758 File Offset: 0x00003B58
	internal static byte[] ADALGetAccessToken(string username, string password, string stsURL, string servicePrincipalName, ValueType correlationId, string clientId, ref long fileTime)
	{
		Debug.Assert(password != null, "Password is null.");
		IntPtr intPtr = IntPtr.Zero;
		byte[] array;
		try
		{
			IntPtr intPtr2 = Marshal.StringToHGlobalUni(password);
			intPtr = intPtr2;
			bool flag = 0;
			array = ADALNativeWrapper.ADALGetAccessToken(username, intPtr2, stsURL, servicePrincipalName, correlationId, clientId, ref flag, ref fileTime);
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}
		return array;
	}

	// Token: 0x0600009E RID: 158 RVA: 0x000046C8 File Offset: 0x00003AC8
	internal static byte[] ADALGetAccessToken(string username, SecureString password, string stsURL, string servicePrincipalName, ValueType correlationId, string clientId, ref long fileTime)
	{
		byte b = ((password != null) ? 1 : 0);
		Debug.Assert(b != 0, "Password from SecureString is null.");
		IntPtr intPtr = IntPtr.Zero;
		byte[] array;
		try
		{
			IntPtr intPtr2 = Marshal.SecureStringToGlobalAllocUnicode(password);
			intPtr = intPtr2;
			Debug.Assert(intPtr2 != IntPtr.Zero, "clearPassword is Intptr::Zero.");
			bool flag = 0;
			array = ADALNativeWrapper.ADALGetAccessToken(username, intPtr2, stsURL, servicePrincipalName, correlationId, clientId, ref flag, ref fileTime);
		}
		finally
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.ZeroFreeGlobalAllocUnicode(intPtr);
			}
		}
		return array;
	}

	// Token: 0x0600009F RID: 159 RVA: 0x000047D0 File Offset: 0x00003BD0
	internal static byte[] ADALGetAccessTokenForWindowsIntegrated(string stsURL, string servicePrincipalName, ValueType correlationId, string clientId, ref long fileTime)
	{
		bool flag = 1;
		return ADALNativeWrapper.ADALGetAccessToken(null, IntPtr.Zero, stsURL, servicePrincipalName, correlationId, clientId, ref flag, ref fileTime);
	}
}
