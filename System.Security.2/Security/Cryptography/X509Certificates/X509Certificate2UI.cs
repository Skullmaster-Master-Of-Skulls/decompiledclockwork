using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Cryptography.X509Certificates
{
	/// <summary>Displays user interface dialogs that allow you to select and view X.509 certificates. This class cannot be inherited.</summary>
	// Token: 0x02000068 RID: 104
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public static class X509Certificate2UI
	{
		/// <summary>Displays a dialog box that contains the properties of an X.509 certificate and its associated certificate chain.</summary>
		/// <param name="certificate">The X.509 certificate to display.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="certificate" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The <paramref name="certificate" /> parameter is invalid.</exception>
		// Token: 0x060003F2 RID: 1010 RVA: 0x00013AC9 File Offset: 0x00011CC9
		[SecuritySafeCritical]
		public static void DisplayCertificate(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			X509Certificate2UI.DisplayX509Certificate(X509Utils.GetCertContext(certificate), IntPtr.Zero);
		}

		/// <summary>Displays a dialog box that contains the properties of an X.509 certificate and its associated certificate chain using a handle to a parent window.</summary>
		/// <param name="certificate">The X.509 certificate to display.</param>
		/// <param name="hwndParent">A handle to the parent window to use for the display dialog.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="certificate" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The <paramref name="certificate" /> parameter is invalid.</exception>
		// Token: 0x060003F3 RID: 1011 RVA: 0x00013AE9 File Offset: 0x00011CE9
		[SecurityCritical]
		public static void DisplayCertificate(X509Certificate2 certificate, IntPtr hwndParent)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			X509Certificate2UI.DisplayX509Certificate(X509Utils.GetCertContext(certificate), hwndParent);
		}

		/// <summary>Displays a dialog box for selecting an X.509 certificate from a certificate collection.</summary>
		/// <param name="certificates">A collection of X.509 certificates to select from.</param>
		/// <param name="title">The title of the dialog box.</param>
		/// <param name="message">A descriptive message to guide the user.  The message is displayed in the dialog box.</param>
		/// <param name="selectionFlag">One of the <see cref="T:System.Security.Cryptography.X509Certificates.X509SelectionFlag" /> values that specifies whether single or multiple selections are allowed.</param>
		/// <returns>An <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2Collection" /> object that contains the selected certificate or certificates.</returns>
		/// <exception cref="T:System.ArgumentException">The <paramref name="selectionFlag" /> parameter is not a valid flag.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="certificates" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The <paramref name="certificates" /> parameter is invalid.</exception>
		// Token: 0x060003F4 RID: 1012 RVA: 0x00013B05 File Offset: 0x00011D05
		public static X509Certificate2Collection SelectFromCollection(X509Certificate2Collection certificates, string title, string message, X509SelectionFlag selectionFlag)
		{
			return X509Certificate2UI.SelectFromCollectionHelper(certificates, title, message, selectionFlag, IntPtr.Zero);
		}

		/// <summary>Displays a dialog box for selecting an X.509 certificate from a certificate collection using a handle to a parent window.</summary>
		/// <param name="certificates">A collection of X.509 certificates to select from.</param>
		/// <param name="title">The title of the dialog box.</param>
		/// <param name="message">A descriptive message to guide the user.  The message is displayed in the dialog box.</param>
		/// <param name="selectionFlag">One of the <see cref="T:System.Security.Cryptography.X509Certificates.X509SelectionFlag" /> values that specifies whether single or multiple selections are allowed.</param>
		/// <param name="hwndParent">A handle to the parent window to use for the display dialog box.</param>
		/// <returns>An <see cref="T:System.Security.Cryptography.X509Certificates.X509Certificate2Collection" /> object that contains the selected certificate or certificates.</returns>
		/// <exception cref="T:System.ArgumentException">The <paramref name="selectionFlag" /> parameter is not a valid flag.</exception>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="certificates" /> parameter is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.Cryptography.CryptographicException">The <paramref name="certificates" /> parameter is invalid.</exception>
		// Token: 0x060003F5 RID: 1013 RVA: 0x00013B15 File Offset: 0x00011D15
		[SecurityCritical]
		public static X509Certificate2Collection SelectFromCollection(X509Certificate2Collection certificates, string title, string message, X509SelectionFlag selectionFlag, IntPtr hwndParent)
		{
			return X509Certificate2UI.SelectFromCollectionHelper(certificates, title, message, selectionFlag, hwndParent);
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00013B24 File Offset: 0x00011D24
		[SecurityCritical]
		private static void DisplayX509Certificate(SafeCertContextHandle safeCertContext, IntPtr hwndParent)
		{
			if (safeCertContext.IsInvalid)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_InvalidHandle"), "safeCertContext");
			}
			int num = 0;
			CAPI.CRYPTUI_VIEWCERTIFICATE_STRUCTW cryptui_VIEWCERTIFICATE_STRUCTW = new CAPI.CRYPTUI_VIEWCERTIFICATE_STRUCTW();
			cryptui_VIEWCERTIFICATE_STRUCTW.dwSize = (uint)Marshal.SizeOf(cryptui_VIEWCERTIFICATE_STRUCTW);
			cryptui_VIEWCERTIFICATE_STRUCTW.hwndParent = hwndParent;
			cryptui_VIEWCERTIFICATE_STRUCTW.dwFlags = 0U;
			cryptui_VIEWCERTIFICATE_STRUCTW.szTitle = null;
			cryptui_VIEWCERTIFICATE_STRUCTW.pCertContext = safeCertContext.DangerousGetHandle();
			cryptui_VIEWCERTIFICATE_STRUCTW.rgszPurposes = IntPtr.Zero;
			cryptui_VIEWCERTIFICATE_STRUCTW.cPurposes = 0U;
			cryptui_VIEWCERTIFICATE_STRUCTW.pCryptProviderData = IntPtr.Zero;
			cryptui_VIEWCERTIFICATE_STRUCTW.fpCryptProviderDataTrustedUsage = false;
			cryptui_VIEWCERTIFICATE_STRUCTW.idxSigner = 0U;
			cryptui_VIEWCERTIFICATE_STRUCTW.idxCert = 0U;
			cryptui_VIEWCERTIFICATE_STRUCTW.fCounterSigner = false;
			cryptui_VIEWCERTIFICATE_STRUCTW.idxCounterSigner = 0U;
			cryptui_VIEWCERTIFICATE_STRUCTW.cStores = 0U;
			cryptui_VIEWCERTIFICATE_STRUCTW.rghStores = IntPtr.Zero;
			cryptui_VIEWCERTIFICATE_STRUCTW.cPropSheetPages = 0U;
			cryptui_VIEWCERTIFICATE_STRUCTW.rgPropSheetPages = IntPtr.Zero;
			cryptui_VIEWCERTIFICATE_STRUCTW.nStartPage = 0U;
			if (!CAPI.CryptUIDlgViewCertificateW(cryptui_VIEWCERTIFICATE_STRUCTW, IntPtr.Zero))
			{
				num = Marshal.GetLastWin32Error();
			}
			if (num != 0 && num != 1223)
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00013C18 File Offset: 0x00011E18
		[SecuritySafeCritical]
		private static X509Certificate2Collection SelectFromCollectionHelper(X509Certificate2Collection certificates, string title, string message, X509SelectionFlag selectionFlag, IntPtr hwndParent)
		{
			if (certificates == null)
			{
				throw new ArgumentNullException("certificates");
			}
			if (selectionFlag < X509SelectionFlag.SingleSelection || selectionFlag > X509SelectionFlag.MultiSelection)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SecurityResources.GetResourceString("Arg_EnumIllegalVal"), new object[] { "selectionFlag" }));
			}
			StorePermission storePermission = new StorePermission(StorePermissionFlags.AllFlags);
			storePermission.Assert();
			X509Certificate2Collection certificates2;
			using (SafeCertStoreHandle safeCertStoreHandle = X509Utils.ExportToMemoryStore(certificates, null))
			{
				using (SafeCertStoreHandle safeCertStoreHandle2 = X509Certificate2UI.SelectFromStore(safeCertStoreHandle, title, message, selectionFlag, hwndParent))
				{
					certificates2 = X509Utils.GetCertificates(safeCertStoreHandle2);
				}
			}
			return certificates2;
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00013CC4 File Offset: 0x00011EC4
		[SecurityCritical]
		private unsafe static SafeCertStoreHandle SelectFromStore(SafeCertStoreHandle safeSourceStoreHandle, string title, string message, X509SelectionFlag selectionFlags, IntPtr hwndParent)
		{
			int num = 0;
			SafeCertStoreHandle safeCertStoreHandle = CAPI.CertOpenStore((IntPtr)((long)((ulong)2)), 65537U, IntPtr.Zero, 0U, null);
			if (safeCertStoreHandle == null || safeCertStoreHandle.IsInvalid)
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			CAPI.CRYPTUI_SELECTCERTIFICATE_STRUCTW cryptui_SELECTCERTIFICATE_STRUCTW = new CAPI.CRYPTUI_SELECTCERTIFICATE_STRUCTW();
			cryptui_SELECTCERTIFICATE_STRUCTW.dwSize = (uint)(int)Marshal.OffsetOf(typeof(CAPI.CRYPTUI_SELECTCERTIFICATE_STRUCTW), "hSelectedCertStore");
			cryptui_SELECTCERTIFICATE_STRUCTW.hwndParent = hwndParent;
			cryptui_SELECTCERTIFICATE_STRUCTW.dwFlags = (uint)selectionFlags;
			cryptui_SELECTCERTIFICATE_STRUCTW.szTitle = title;
			cryptui_SELECTCERTIFICATE_STRUCTW.dwDontUseColumn = 0U;
			cryptui_SELECTCERTIFICATE_STRUCTW.szDisplayString = message;
			cryptui_SELECTCERTIFICATE_STRUCTW.pFilterCallback = IntPtr.Zero;
			cryptui_SELECTCERTIFICATE_STRUCTW.pDisplayCallback = IntPtr.Zero;
			cryptui_SELECTCERTIFICATE_STRUCTW.pvCallbackData = IntPtr.Zero;
			cryptui_SELECTCERTIFICATE_STRUCTW.cDisplayStores = 1U;
			IntPtr intPtr = safeSourceStoreHandle.DangerousGetHandle();
			cryptui_SELECTCERTIFICATE_STRUCTW.rghDisplayStores = new IntPtr((void*)(&intPtr));
			cryptui_SELECTCERTIFICATE_STRUCTW.cStores = 0U;
			cryptui_SELECTCERTIFICATE_STRUCTW.rghStores = IntPtr.Zero;
			cryptui_SELECTCERTIFICATE_STRUCTW.cPropSheetPages = 0U;
			cryptui_SELECTCERTIFICATE_STRUCTW.rgPropSheetPages = IntPtr.Zero;
			cryptui_SELECTCERTIFICATE_STRUCTW.hSelectedCertStore = safeCertStoreHandle.DangerousGetHandle();
			SafeCertContextHandle safeCertContextHandle = CAPI.CryptUIDlgSelectCertificateW(cryptui_SELECTCERTIFICATE_STRUCTW);
			if (safeCertContextHandle != null && !safeCertContextHandle.IsInvalid)
			{
				SafeCertContextHandle invalidHandle = SafeCertContextHandle.InvalidHandle;
				if (!CAPI.CertAddCertificateLinkToStore(safeCertStoreHandle, safeCertContextHandle, 4U, invalidHandle))
				{
					num = Marshal.GetLastWin32Error();
				}
			}
			if (num != 0)
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			return safeCertStoreHandle;
		}
	}
}
