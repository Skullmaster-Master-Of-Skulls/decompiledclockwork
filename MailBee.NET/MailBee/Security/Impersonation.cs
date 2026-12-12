using System;
using System.Runtime.InteropServices;
using System.Security;
using a.j;

namespace MailBee.Security
{
	/// <summary>
	/// Provides access to the impersonation functions.
	/// </summary>
	/// <remarks>
	/// <para>This class can be used to let the current thread programmatically impersonate another user.
	/// This can be useful if the application needs to access resources which
	/// belong to another user.</para>
	/// <para>If you need to impersonate web application based on which user accessed it, refer to ASP.NET impersonation
	/// section of MSDN library.</para>
	/// <para>To get the name of the user account being used by the current thread, call <c>System.Security.Principal.WindowsIdentity.GetCurrent().Name</c>.</para>
	/// <note>To use this class, make sure MailBee.NET Security is licensed (MailBee.NET Objects full bundle does include the license).</note>
	/// </remarks>
	/// <example>This sample displays the current user name, then impersontates the current thread and displays
	/// the current user name again (it's now different), then reverts back to the original user account and displays its name.
	/// <code lang="C#">
	/// using System;
	/// using System.Security.Principal;
	///
	/// using MailBee;
	/// using MailBee.Security;
	///
	/// class Sample
	/// {
	/// 	static void Main(string[] args)
	/// 	{
	/// 		// Display the current domain\user name (such as "OurCompany\JohnDoe").
	/// 		Console.WriteLine(WindowsIdentity.GetCurrent().Name);
	///
	/// 		// Impersonate as Administrator user of the current computer.
	/// 		Impersonation imperson = new Impersonation();
	/// 		imperson.LogonAs("Administrator", null, "secret");
	///
	/// 		// Display the current domain\user name (such as "JohnComputer\Administrator").
	/// 		Console.WriteLine(WindowsIdentity.GetCurrent().Name);
	///
	/// 		// Revert back to the original user account.
	/// 		imperson.Logoff();
	///
	/// 		// Display the current domain\user name (such as "OurCompany\JohnDoe").
	/// 		Console.WriteLine(WindowsIdentity.GetCurrent().Name);
	/// 	}
	/// }
	/// </code>
	/// <code lang="VB">
	/// Imports System
	/// Imports System.Security.Principal
	///
	/// Imports MailBee
	/// Imports MailBee.Security
	///
	/// Class Sample
	/// 	Shared Sub Main(ByVal args() As String)
	/// 		' Display the current domain\user name (such as "OurCompany\JohnDoe").
	/// 		Console.WriteLine(WindowsIdentity.GetCurrent().Name)
	///
	/// 		' Impersonate as Administrator user of the current computer.
	/// 		Dim imperson As Impersonation = New Impersonation
	/// 		imperson.LogonAs("Administrator", Nothing, "secret")
	///
	/// 		' Display the current domain\user name (such as "JohnComputer\Administrator").
	/// 		Console.WriteLine(WindowsIdentity.GetCurrent().Name)
	///
	/// 		' Revert back to the original user account.
	/// 		imperson.Logoff()
	///
	/// 		' Display the current domain\user name (such as "OurCompany\JohnDoe").
	/// 		Console.WriteLine(WindowsIdentity.GetCurrent().Name)
	/// 	End Sub
	/// End Class
	/// </code>
	/// </example>
	// Token: 0x02000107 RID: 263
	public class Impersonation : IDisposable
	{
		/// <summary>
		/// Creates an instance of <see cref="T:MailBee.Security.Impersonation" /> class.
		/// </summary>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET Security Powerup not licensed.</exception>
		/// <remarks>
		/// <para>This overload requires the license key be already set (such as with <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property,
		/// app.config, web.config, or in Windows registry).</para>
		/// <para>If your application is multi-threaded and you need to have multiple impersonated threads, each such thread
		/// must maintain its own instance of <see cref="T:MailBee.Security.Impersonation" /> class. Single-threaded applications need only a single instance
		/// of this class.</para>
		/// <para>To get the name of the user account being used by the current thread, call <c>System.Security.Principal.WindowsIdentity.GetCurrent().Name</c>.</para>
		/// </remarks>
		/// <overloads>Creates an instance of <see cref="T:MailBee.Security.Impersonation" /> class.</overloads>
		// Token: 0x060008DD RID: 2269 RVA: 0x00029BB2 File Offset: 0x00028BB2
		public Impersonation()
			: this(null)
		{
		}

		/// <summary>
		/// Creates and unlocks an instance of <see cref="T:MailBee.Security.Impersonation" /> class.
		/// </summary>
		/// <param name="licenseKey">The license key. Can be a null reference (<b>Nothing</b> in Visual Basic) in case
		/// if the product is already unlocked (the license key was specified in app.config, web.config, Windows registry, or
		/// in <see cref="P:MailBee.Global.LicenseKey">MailBee.Global.LicenseKey</see> property).</param>
		/// <exception cref="T:MailBee.MailBeeLicenseException">MailBee.NET Security Powerup not licensed and the supplied license key is invalid.</exception>
		/// <remarks>
		/// <para>If your application is multi-threaded and you need to have multiple impersonated threads, each such thread
		/// must maintain its own instance of <see cref="T:MailBee.Security.Impersonation" /> class. Single-threaded applications need only a single instance
		/// of this class.</para>
		/// <para>To get the name of the user account being used by the current thread, call <c>System.Security.Principal.WindowsIdentity.GetCurrent().Name</c>.</para>
		/// </remarks>
		// Token: 0x060008DE RID: 2270 RVA: 0x00029BBC File Offset: 0x00028BBC
		public Impersonation(string licenseKey)
		{
			if (Powerup.License == null)
			{
				Powerup.a(licenseKey);
			}
			if (!Powerup.License.d())
			{
				throw new MailBeeLicenseException(Powerup.License, typeof(Powerup));
			}
		}

		/// <summary>
		/// Gets a numeric code of the last error.
		/// <seealso cref="P:MailBee.Security.Impersonation.ThrowExceptions" />
		/// </summary>
		/// <value>An integer value containing a numeric code of the last error. The default value is 0.</value>
		/// <remarks>The error code is one of constants defined in <see cref="T:MailBee.ErrorCodes" /> class.</remarks>
		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x00029C0F File Offset: 0x00028C0F
		public int LastResult
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets or sets whether the object will throw exceptions on errors. 
		/// </summary>
		/// <value>A bool value indicating whether the object will throw exceptions
		/// on errors. The default value is <b>true</b>.</value>
		/// <remarks>When exceptions are disabled and an error occurs, the object methods return <b>false</b>
		/// (or a null reference (<b>Nothing</b> in Visual Basic) if the method normally returns
		/// an object). You can use <see cref="P:MailBee.Security.Impersonation.LastResult" /> members to get more information about the error.
		/// <note>
		/// Even if this property is set to <b>false</b>, the exceptions which occur
		/// due to errors in MailBee.NET usage will still be thrown.
		/// <para>
		/// Typical example of such errors is passing invalid arguments to methods. Such exceptions
		/// indicate programming errors in the application being developed, and thus cannot be supressed.
		/// </para>
		/// </note>
		/// </remarks>
		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060008E0 RID: 2272 RVA: 0x00029C17 File Offset: 0x00028C17
		// (set) Token: 0x060008E1 RID: 2273 RVA: 0x00029C1F File Offset: 0x00028C1F
		public bool ThrowExceptions
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		/// <summary>
		/// Gets whether the impersonation mode is on and the current thread is being impersonating another user.
		/// </summary>
		/// <value><b>true</b> if <see cref="M:MailBee.Security.Impersonation.LogonAs(System.String,System.String,System.String)" /> method has already been called on the current thread; otherwise, <b>false</b>.</value>
		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060008E2 RID: 2274 RVA: 0x00029C28 File Offset: 0x00028C28
		public bool IsImpersonated
		{
			get
			{
				return this.d != IntPtr.Zero;
			}
		}

		// Token: 0x060008E3 RID: 2275 RVA: 0x00029C3C File Offset: 0x00028C3C
		private void a(bool A_0)
		{
			if (!this.c)
			{
				try
				{
					this.Logoff();
				}
				catch (MailBeeImpersonationException)
				{
				}
			}
			this.c = true;
		}

		/// <summary>
		/// Releases the resources associated with the <see cref="T:MailBee.Security.Impersonation" /> object.
		/// </summary>
		// Token: 0x060008E4 RID: 2276 RVA: 0x00029C78 File Offset: 0x00028C78
		public void Dispose()
		{
			this.a(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>
		/// Makes the current thread impersonate the specified user account.
		/// </summary>
		/// <param name="accountName">The name of the account being impersonated.</param>
		/// <param name="domainName">The name of the domain the specified account belongs to.</param>
		/// <param name="password">The password of the specified account.</param>
		/// <returns><b>true</b> if succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="accountName" /> is a null reference (<b>Nothing</b> in Visual Basic) or an empty string.</exception>
		/// <exception cref="T:MailBee.Security.MailBeeImpersonationWin32Exception">Win32 returned an error on attempt to complete impersonation and <see cref="P:MailBee.Security.Impersonation.ThrowExceptions" /> is <b>true</b>.</exception>
		/// <remarks>The impersonation lasts until the current thread exits or <see cref="M:MailBee.Security.Impersonation.Logoff" /> method gets called.</remarks>
		// Token: 0x060008E5 RID: 2277 RVA: 0x00029C88 File Offset: 0x00028C88
		[SecuritySafeCritical]
		public bool LogonAs(string accountName, string domainName, string password)
		{
			this.a = 0;
			if (accountName != null && accountName.Length != 0)
			{
				if (this.IsImpersonated)
				{
					this.Logoff();
				}
				try
				{
					if (l.LogonUser(accountName, domainName, password, 2, 0, ref this.d) == 0)
					{
						this.a = 1121;
						throw new MailBeeImpersonationWin32Exception(Marshal.GetLastWin32Error());
					}
					if (l.ImpersonateLoggedOnUser(this.d) == 0)
					{
						this.a = 1121;
						throw new MailBeeImpersonationWin32Exception(Marshal.GetLastWin32Error());
					}
				}
				catch (MailBeeImpersonationWin32Exception)
				{
					if (this.d != IntPtr.Zero)
					{
						l.CloseHandle(this.d);
					}
					this.d = IntPtr.Zero;
					if (this.b)
					{
						throw;
					}
					return false;
				}
				return true;
			}
			this.a = 22;
			if (this.b)
			{
				throw new MailBeeInvalidArgumentException(this.a);
			}
			return false;
		}

		/// <summary>
		/// Terminates the impersonation mode initiated with <see cref="M:MailBee.Security.Impersonation.LogonAs(System.String,System.String,System.String)" /> call and reverts back to the user account the current thread was created on.
		/// </summary>
		/// <returns><b>true</b> if succeeded; otherwise, <b>false</b>.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidStateException">Not impersonated yet because <see cref="M:MailBee.Security.Impersonation.LogonAs(System.String,System.String,System.String)" /> method has not yet been called.</exception>
		/// <exception cref="T:MailBee.Security.MailBeeImpersonationWin32Exception">Win32 returned an error on attempt to complete impersonation and <see cref="P:MailBee.Security.Impersonation.ThrowExceptions" /> is <b>true</b>.</exception>
		// Token: 0x060008E6 RID: 2278 RVA: 0x00029D70 File Offset: 0x00028D70
		[SecuritySafeCritical]
		public bool Logoff()
		{
			if (!(this.d != IntPtr.Zero))
			{
				this.a = 1120;
				throw new MailBeeInvalidStateException(this.a);
			}
			bool flag = l.RevertToSelf() != 0;
			l.CloseHandle(this.d);
			this.d = IntPtr.Zero;
			if (flag)
			{
				return true;
			}
			this.a = 1121;
			if (this.b)
			{
				throw new MailBeeImpersonationWin32Exception(Marshal.GetLastWin32Error());
			}
			return false;
		}

		// Token: 0x04000704 RID: 1796
		private int a;

		// Token: 0x04000705 RID: 1797
		private bool b = true;

		// Token: 0x04000706 RID: 1798
		private bool c;

		// Token: 0x04000707 RID: 1799
		private IntPtr d = IntPtr.Zero;
	}
}
