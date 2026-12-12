using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using a.j;

namespace MailBee.Security
{
	/// <summary>
	/// Provides methods and properties for accessing or examining Cryptographic Service Providers (CSPs)
	/// registered in the system.
	/// </summary>
	/// <remarks>
	/// CSP is an independent software module which performs cryptographic algorithms for authentication, encoding
	/// and encryption procedures. Each CSP supports its own set of algorithms.
	/// <note>MailBee handles CSPs automatically. Usually there is no need to use <see cref="T:MailBee.Security.CryptoServiceProvider" /> class
	/// unless you need to use specific CSP.</note>
	/// </remarks>
	/// <example>This sample displays the details of the default CSP to be used by MailBee, then changes the default CSP and displays its details,
	/// then creates a new CSP and displays its details.
	/// <code lang="C#">
	/// // To use the code below, import these namespace at the top of your code
	/// using System;
	/// using MailBee.Security;
	///
	/// // The actual code (put it into a method of your class)
	///
	/// Smime objSmime = new Smime();
	///
	/// // Use default CSP.
	/// Console.WriteLine(objSmime.Provider.GetProviderName());
	/// Console.WriteLine(objSmime.Provider.GetProviderVersion());
	/// Console.WriteLine(objSmime.Provider.GetKeyContainer());
	/// Console.WriteLine("-----------------------------------");
	///
	/// // Set new default for CSP.
	/// objSmime.Provider = new CryptoServiceProvider(CryptoServiceProvider.Enhanced);
	///
	/// // Use the new default CSP.
	/// Console.WriteLine(objSmime.Provider.GetProviderName());
	/// Console.WriteLine(objSmime.Provider.GetProviderVersion());
	/// Console.WriteLine(objSmime.Provider.GetKeyContainer());
	/// Console.WriteLine("-----------------------------------");
	///
	/// // Set new default for CSP.
	/// CryptoServiceProvider strongProvider = new CryptoServiceProvider(CryptoServiceProvider.Strong);
	/// objSmime.Provider = strongProvider;
	///
	/// // Use another CSP.
	/// Console.WriteLine(objSmime.Provider.GetProviderName());
	/// Console.WriteLine(objSmime.Provider.GetProviderVersion());
	/// Console.WriteLine(objSmime.Provider.GetKeyContainer());
	/// Console.WriteLine("-----------------------------------");
	/// </code>
	/// <code lang="VB">
	/// ' To use the code below, import MailBee namespace at the top of your code
	/// Imports MailBee.Security
	///
	/// ' The actual code (put it into a method of your class)
	///
	/// Dim objSmime As New Smime
	///
	/// ' Use default CSP.
	/// Console.WriteLine(objSmime.Provider.GetProviderName())
	/// Console.WriteLine(objSmime.Provider.GetProviderVersion())
	/// Console.WriteLine(objSmime.Provider.GetKeyContainer())
	/// Console.WriteLine("-----------------------------------")
	///
	/// ' Set new default for CSP.
	/// objSmime.Provider = New CryptoServiceProvider(CryptoServiceProvider.Enhanced)
	///
	/// ' Use the new default CSP.
	/// Console.WriteLine(objSmime.Provider.GetProviderName())
	/// Console.WriteLine(objSmime.Provider.GetProviderVersion())
	/// Console.WriteLine(objSmime.Provider.GetKeyContainer())
	/// Console.WriteLine("-----------------------------------")
	///
	/// ' Set new default for CSP.
	/// Dim strongProvider As New CryptoServiceProvider(CryptoServiceProvider.Strong)
	/// objSmime.Provider = strongProvider
	///
	/// ' Use another CSP.
	/// Console.WriteLine(objSmime.Provider.GetProviderName())
	/// Console.WriteLine(objSmime.Provider.GetProviderVersion())
	/// Console.WriteLine(objSmime.Provider.GetKeyContainer())
	/// Console.WriteLine("-----------------------------------")
	/// </code>
	/// </example>
	// Token: 0x02000101 RID: 257
	public class CryptoServiceProvider : IDisposable
	{
		/// <summary>
		/// Creates a new instance of <see cref="T:MailBee.Security.CryptoServiceProvider" /> class.
		/// </summary>
		/// <param name="name">The name of the Cryptographic Service Provider to be represented by this instance.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="name" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		/// <exception cref="T:MailBee.Security.MailBeeCryptoProviderWin32Exception">An error occurred and <see cref="P:MailBee.Security.CryptoServiceProvider.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks><see cref="T:MailBee.Security.CryptoServiceProvider" /> class provides several string constants which contain names of most widely used CSPs:
		/// <list type="bullet">
		/// <item><see cref="F:MailBee.Security.CryptoServiceProvider.Base" /></item>
		/// <item><see cref="F:MailBee.Security.CryptoServiceProvider.Strong" /></item>
		/// <item><see cref="F:MailBee.Security.CryptoServiceProvider.Enhanced" /></item>
		/// </list>
		/// <see cref="M:MailBee.Security.CryptoServiceProvider.GetSystemProviders" /> method can be used to obtain the list of all CSPs supported by the operating system.
		/// </remarks>
		// Token: 0x060008A4 RID: 2212 RVA: 0x00028464 File Offset: 0x00027464
		[SecuritySafeCritical]
		public CryptoServiceProvider(string name)
		{
			if (name == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			IntPtr intPtr = Marshal.StringToHGlobalUni(name);
			IntPtr[] array = new IntPtr[] { this.b };
			GCHandle gchandle = default(GCHandle);
			try
			{
				gchandle = GCHandle.Alloc(array, GCHandleType.Pinned);
				IntPtr intPtr2 = gchandle.AddrOfPinnedObject();
				if (ab.b.CryptAcquireContext(intPtr2, IntPtr.Zero, intPtr, this.a(name), 0U) == 0)
				{
					int num = Marshal.GetLastWin32Error();
					if (num == -2146893802 || num == 2)
					{
						int num2;
						if (num == -2146893802)
						{
							num2 = ab.b.CryptAcquireContext(intPtr2, IntPtr.Zero, intPtr, this.a(name), 8U);
						}
						else
						{
							num2 = ab.b.CryptAcquireContext(intPtr2, IntPtr.Zero, intPtr, this.a(name), 32U);
							if (num2 == 0)
							{
								num = Marshal.GetLastWin32Error();
								if (num == -2146893802)
								{
									num2 = ab.b.CryptAcquireContext(intPtr2, IntPtr.Zero, intPtr, this.a(name), 40U);
								}
							}
						}
						if (num2 == 0)
						{
							int lastWin32Error = Marshal.GetLastWin32Error();
							this.d = 1100;
							if (this.c)
							{
								throw new MailBeeCryptoProviderWin32Exception(lastWin32Error);
							}
						}
					}
					else
					{
						int lastWin32Error2 = Marshal.GetLastWin32Error();
						this.d = 1100;
						if (this.c)
						{
							throw new MailBeeCryptoProviderWin32Exception(lastWin32Error2);
						}
					}
				}
				this.b = array[0];
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
				gchandle.Free();
			}
		}

		/// <summary>
		/// Creates a new instance of <see cref="T:MailBee.Security.CryptoServiceProvider" /> class.
		/// </summary>
		/// <remarks>This overload creates a new instance of <see cref="T:MailBee.Security.CryptoServiceProvider" /> class which represents <see cref="F:MailBee.Security.CryptoServiceProvider.Base" /> CSP.</remarks>
		// Token: 0x060008A5 RID: 2213 RVA: 0x000285CC File Offset: 0x000275CC
		public CryptoServiceProvider()
			: this(CryptoServiceProvider.a())
		{
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060008A6 RID: 2214 RVA: 0x000285D9 File Offset: 0x000275D9
		internal IntPtr Handle
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets or sets whether the object will throw exceptions on errors. 
		/// </summary>
		/// <value>A bool value indicating whether the object will throw exceptions
		/// on errors. The default value is <b>true</b>.</value>
		/// <remarks>When exceptions are disabled and an error occurs, the object methods return <b>false</b>
		/// (or a null reference (<b>Nothing</b> in Visual Basic) if the method normally returns
		/// an object). You can use <see cref="P:MailBee.Security.CryptoServiceProvider.LastResult" /> members to get more information about the error.
		/// <note>
		/// Even if this property is set to <b>false</b>, the exceptions which occur
		/// due to errors in MailBee.NET usage will still be thrown.
		/// <para>
		/// Typical example of such errors is passing invalid arguments to methods. Such exceptions
		/// indicate programming errors in the application being developed, and thus cannot be supressed.
		/// </para>
		/// </note>
		/// </remarks>
		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x000285E1 File Offset: 0x000275E1
		// (set) Token: 0x060008A8 RID: 2216 RVA: 0x000285E9 File Offset: 0x000275E9
		public bool ThrowExceptions
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		/// <summary>
		/// Gets a numeric code of the last error.
		/// <seealso cref="P:MailBee.Security.CryptoServiceProvider.ThrowExceptions" />
		/// </summary>
		/// <value>An integer value containing a numeric code of the last error. The default value is 0.</value>
		/// <remarks>The error code is the one of the constants defined in <see cref="T:MailBee.ErrorCodes" /> class.</remarks>
		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060008A9 RID: 2217 RVA: 0x000285F2 File Offset: 0x000275F2
		public int LastResult
		{
			get
			{
				return this.d;
			}
		}

		/// <summary>
		/// Gets the name of the CSP represented by this object.
		/// </summary>
		/// <returns>The name of the CSP if succeeded; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.Security.MailBeeCryptoProviderWin32Exception">An error occurred and <see cref="P:MailBee.Security.CryptoServiceProvider.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <example>The example is available in <see cref="T:MailBee.Security.CryptoServiceProvider" /> topic.</example>
		// Token: 0x060008AA RID: 2218 RVA: 0x000285FA File Offset: 0x000275FA
		public string GetProviderName()
		{
			return this.a(4U);
		}

		/// <summary>
		/// Gets the version of the CSP represented by this object.
		/// </summary>
		/// <returns>The version string of the CSP if succeeded; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.Security.MailBeeCryptoProviderWin32Exception">An error occurred and <see cref="P:MailBee.Security.CryptoServiceProvider.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <example>The example is available in <see cref="T:MailBee.Security.CryptoServiceProvider" /> topic.</example>
		// Token: 0x060008AB RID: 2219 RVA: 0x00028604 File Offset: 0x00027604
		public string GetProviderVersion()
		{
			byte[] array = this.b(5U);
			if (array == null)
			{
				return null;
			}
			if (array.Length >= 2)
			{
				return string.Format("{0}.{1}", array[1], array[0]);
			}
			if (array.Length == 1)
			{
				return string.Format("{0}", array[0]);
			}
			return "0";
		}

		/// <summary>
		/// Gets the name of the key container.
		/// </summary>
		/// <returns>The key container string of the CSP if succeeded; otherwise, a null reference (<b>Nothing</b> in Visual Basic).</returns>
		/// <exception cref="T:MailBee.Security.MailBeeCryptoProviderWin32Exception">An error occurred and <see cref="P:MailBee.Security.CryptoServiceProvider.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>The name of the current user is usually used as a key container name.</remarks>
		/// <example>The example is available in <see cref="T:MailBee.Security.CryptoServiceProvider" /> topic.</example>
		// Token: 0x060008AC RID: 2220 RVA: 0x0002865D File Offset: 0x0002765D
		public string GetKeyContainer()
		{
			return this.a(6U);
		}

		/// <summary>
		/// Gets the array of all cryptographic algorithms supported by the CSP.
		/// </summary>
		/// <returns>
		/// A reference to the array of <see cref="T:MailBee.Security.Algorithm" /> objects representing all algorithms supported by this CSP if succeeded;
		/// otherwise, a null reference (<b>Nothing</b> in Visual Basic).
		/// </returns>
		/// <exception cref="T:MailBee.Security.MailBeeCryptoProviderWin32Exception">An error occurred and <see cref="P:MailBee.Security.CryptoServiceProvider.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <example>The example is available in <see cref="P:MailBee.Security.Smime.EncryptionAlgorithm" /> topic.</example>
		// Token: 0x060008AD RID: 2221 RVA: 0x00028668 File Offset: 0x00027668
		[SecuritySafeCritical]
		public Algorithm[] GetSupportedAlgorithms()
		{
			this.d = 0;
			ArrayList arrayList = new ArrayList();
			uint num = 0U;
			IntPtr intPtr = IntPtr.Zero;
			if (ab.b.CryptGetProvParam(this.b, 1U, IntPtr.Zero, ref num, 1U) != 0)
			{
				intPtr = Marshal.AllocHGlobal((int)num);
				try
				{
					bool flag = true;
					uint num2 = 1U;
					while (flag)
					{
						if (ab.b.CryptGetProvParam(this.b, 1U, intPtr, ref num, num2) == 1)
						{
							num2 = 0U;
							global::a.j.a a = default(global::a.j.a);
							a = (global::a.j.a)Marshal.PtrToStructure(intPtr, typeof(global::a.j.a));
							byte[] array = new byte[20];
							Array.Copy(BitConverter.GetBytes(a.d), 0, array, 0, 4);
							Array.Copy(BitConverter.GetBytes(a.e), 0, array, 4, 4);
							Array.Copy(BitConverter.GetBytes(a.f), 0, array, 8, 4);
							Array.Copy(BitConverter.GetBytes(a.g), 0, array, 12, 4);
							Array.Copy(BitConverter.GetBytes(a.h), 0, array, 16, 4);
							string @string = Encoding.ASCII.GetString(array, 0, (int)(a.c - 1U));
							Algorithm algorithm = new Algorithm(a.a, (int)a.b, Algorithm.c(a.a), @string, Algorithm.b(a.a));
							arrayList.Add(algorithm);
						}
						else
						{
							flag = false;
						}
					}
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr);
				}
				Algorithm[] array2 = new Algorithm[arrayList.Count];
				for (int i = 0; i < arrayList.Count; i++)
				{
					array2[i] = (Algorithm)arrayList[i];
				}
				return array2;
			}
			int lastWin32Error = Marshal.GetLastWin32Error();
			this.d = 1100;
			if (this.c)
			{
				throw new MailBeeCryptoProviderWin32Exception(lastWin32Error);
			}
			return null;
		}

		/// <summary>
		/// Gets the list of all CPSs that are registered in the operating system.
		/// <seealso cref="M:MailBee.Security.CryptoServiceProvider.#ctor(System.String)" />
		/// </summary>
		/// <returns>A reference to the array of string names of all CSPs supported by the operating system.</returns>
		/// <example>This sample displays the names of all supported CSPs.
		/// <code lang="C#">
		/// // To use the code below, import these namespaces at the top of your code
		/// using System;
		/// using MailBee.Security;
		///
		/// // The actual code (put it into a method of your class).
		/// string[] cryptoProviderNames = CryptoServiceProvider.GetSystemProviders();
		///
		/// foreach (string name in cryptoProviderNames)
		/// {
		/// 	Console.WriteLine(name);
		/// }
		/// </code>
		/// <code lang="VB">
		/// ' To use the code below, import MailBee namespace at the top of your code
		/// Imports MailBee.Security
		///
		/// ' The actual code (put it into a method of your class).
		/// Dim cryptoProviderNames As String() = CryptoServiceProvider.GetSystemProviders()
		///
		/// For Each name As String In cryptoProviderNames
		/// 	Console.WriteLine(name)
		/// Next
		/// </code>
		/// </example>
		// Token: 0x060008AE RID: 2222 RVA: 0x0002883C File Offset: 0x0002783C
		[SecuritySafeCritical]
		public static string[] GetSystemProviders()
		{
			StringCollection stringCollection = new StringCollection();
			uint num = 0U;
			uint num2 = 0U;
			uint num3;
			while (ab.b.CryptEnumProviders(num2, IntPtr.Zero, 0U, out num3, IntPtr.Zero, ref num) == 1)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((int)num);
				if (ab.b.CryptEnumProviders(num2++, IntPtr.Zero, 0U, out num3, intPtr, ref num) == 1)
				{
					string text = Marshal.PtrToStringAuto(intPtr);
					stringCollection.Add(text);
				}
				Marshal.FreeHGlobal(intPtr);
			}
			string[] array = new string[stringCollection.Count];
			stringCollection.CopyTo(array, 0);
			return array;
		}

		/// <summary>
		/// Releases the resources associated with the current <see cref="T:MailBee.Security.CryptoServiceProvider" /> object.
		/// </summary>
		// Token: 0x060008AF RID: 2223 RVA: 0x000288C3 File Offset: 0x000278C3
		public void Dispose()
		{
			this.a(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x000288D4 File Offset: 0x000278D4
		[SecuritySafeCritical]
		private void a(bool A_0)
		{
			this.d = 0;
			if (!this.a && this.b != IntPtr.Zero && ab.b.CryptReleaseContext(this.b, 0U) == 0)
			{
				this.d = Marshal.GetLastWin32Error();
				if (this.c)
				{
					throw new MailBeeCryptoProviderWin32Exception(this.d);
				}
			}
			this.a = true;
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x00028938 File Offset: 0x00027938
		[SecuritySafeCritical]
		private uint a(string A_0)
		{
			uint num = 0U;
			string text = null;
			uint num2 = 0U;
			uint num3;
			while (ab.b.CryptEnumProviders(num2, IntPtr.Zero, 0U, out num3, IntPtr.Zero, ref num) == 1)
			{
				IntPtr intPtr = Marshal.AllocHGlobal((int)num);
				if (ab.b.CryptEnumProviders(num2++, IntPtr.Zero, 0U, out num3, intPtr, ref num) == 1)
				{
					text = Marshal.PtrToStringAuto(intPtr);
				}
				Marshal.FreeHGlobal(intPtr);
				if (string.Compare(text, A_0, true) == 0)
				{
					return num3;
				}
			}
			return 1U;
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x000289A4 File Offset: 0x000279A4
		[SecuritySafeCritical]
		private byte[] b(uint A_0)
		{
			this.d = 0;
			uint num = 0U;
			IntPtr intPtr = IntPtr.Zero;
			byte[] array = null;
			if (ab.b.CryptGetProvParam(this.b, A_0, intPtr, ref num, 0U) != 0)
			{
				intPtr = Marshal.AllocHGlobal((int)num);
				try
				{
					if (ab.b.CryptGetProvParam(this.b, A_0, intPtr, ref num, 0U) == 0)
					{
						int lastWin32Error = Marshal.GetLastWin32Error();
						this.d = 1100;
						if (this.c)
						{
							throw new MailBeeCryptoProviderWin32Exception(lastWin32Error);
						}
						return null;
					}
					else
					{
						array = new byte[num];
						Marshal.Copy(intPtr, array, 0, array.Length);
					}
				}
				catch (ArgumentOutOfRangeException ex)
				{
					this.d = 6;
					if (this.c)
					{
						throw new MailBeeInternalException(this.d, ex);
					}
					return null;
				}
				finally
				{
					Marshal.FreeHGlobal(intPtr);
				}
				return array;
			}
			int lastWin32Error2 = Marshal.GetLastWin32Error();
			this.d = 1100;
			if (this.c)
			{
				throw new MailBeeCryptoProviderWin32Exception(lastWin32Error2);
			}
			return null;
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x00028A98 File Offset: 0x00027A98
		private string a(uint A_0)
		{
			byte[] array = this.b(A_0);
			if (array != null)
			{
				return Global.DefaultEncoding.GetString(array, 0, array.Length);
			}
			return null;
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00028AC4 File Offset: 0x00027AC4
		[SecuritySafeCritical]
		private static string a()
		{
			string text = "Microsoft Enhanced Cryptographic Provider v1.0";
			uint num = 0U;
			IntPtr intPtr = IntPtr.Zero;
			if (ab.b.CryptGetDefaultProvider(1U, IntPtr.Zero, 2U, intPtr, ref num) == 0)
			{
				return text;
			}
			intPtr = Marshal.AllocHGlobal((int)num);
			if (ab.b.CryptGetDefaultProvider(1U, IntPtr.Zero, 2U, intPtr, ref num) == 0)
			{
				Marshal.FreeHGlobal(intPtr);
				return text;
			}
			text = Marshal.PtrToStringUni(intPtr);
			Marshal.FreeHGlobal(intPtr);
			return text;
		}

		// Token: 0x040006D7 RID: 1751
		private bool a;

		// Token: 0x040006D8 RID: 1752
		private IntPtr b = IntPtr.Zero;

		// Token: 0x040006D9 RID: 1753
		private bool c = true;

		// Token: 0x040006DA RID: 1754
		private int d;

		/// <summary>
		/// Gets Microsoft Base Cryptographic Provider name.
		/// <seealso cref="M:MailBee.Security.CryptoServiceProvider.#ctor(System.String)" />
		/// </summary>
		/// <remarks>This is the default CSP used by MailBee.</remarks>
		// Token: 0x040006DB RID: 1755
		public const string Base = "Microsoft Base Cryptographic Provider v1.0";

		/// <summary>
		/// Gets Microsoft Enhanced Cryptographic Provider name.
		/// <seealso cref="M:MailBee.Security.CryptoServiceProvider.#ctor(System.String)" />
		/// </summary>
		// Token: 0x040006DC RID: 1756
		public const string Enhanced = "Microsoft Enhanced Cryptographic Provider v1.0";

		/// <summary>
		/// Gets Microsoft Strong Cryptographic Provider name.
		/// <seealso cref="M:MailBee.Security.CryptoServiceProvider.#ctor(System.String)" />
		/// </summary>
		// Token: 0x040006DD RID: 1757
		public const string Strong = "Microsoft Strong Cryptographic Provider";
	}
}
