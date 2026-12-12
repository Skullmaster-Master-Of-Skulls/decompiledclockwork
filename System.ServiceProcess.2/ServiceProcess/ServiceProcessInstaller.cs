using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration.Install;
using System.Runtime.InteropServices;
using System.ServiceProcess.Design;
using System.Text;

namespace System.ServiceProcess
{
	/// <summary>Installs an executable containing classes that extend <see cref="T:System.ServiceProcess.ServiceBase" />. This class is called by installation utilities, such as InstallUtil.exe, when installing a service application.</summary>
	// Token: 0x02000019 RID: 25
	public class ServiceProcessInstaller : ComponentInstaller
	{
		/// <summary>Gets help text displayed for service installation options.</summary>
		/// <returns>Help text that provides a description of the steps for setting the user name and password in order to run the service under a particular account.</returns>
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x000058F6 File Offset: 0x00003AF6
		public override string HelpText
		{
			get
			{
				if (ServiceProcessInstaller.helpPrinted)
				{
					return base.HelpText;
				}
				ServiceProcessInstaller.helpPrinted = true;
				return Res.GetString("HelpText") + "\r\n" + base.HelpText;
			}
		}

		/// <summary>Gets or sets the password associated with the user account under which the service application runs.</summary>
		/// <returns>The password associated with the account under which the service should run. The default is an empty string (""). The property is not public, and is never serialized.</returns>
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00005926 File Offset: 0x00003B26
		// (set) Token: 0x060000CA RID: 202 RVA: 0x0000593C File Offset: 0x00003B3C
		[Browsable(false)]
		public string Password
		{
			get
			{
				if (!this.haveLoginInfo)
				{
					this.GetLoginInfo();
				}
				return this.password;
			}
			set
			{
				this.haveLoginInfo = false;
				this.password = value;
			}
		}

		/// <summary>Gets or sets the type of account under which to run this service application.</summary>
		/// <returns>A <see cref="T:System.ServiceProcess.ServiceAccount" /> that defines the type of account under which the system runs this service. The default is <see langword="User" />.</returns>
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000CB RID: 203 RVA: 0x0000594C File Offset: 0x00003B4C
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00005962 File Offset: 0x00003B62
		[DefaultValue(ServiceAccount.User)]
		[ServiceProcessDescription("ServiceProcessInstallerAccount")]
		public ServiceAccount Account
		{
			get
			{
				if (!this.haveLoginInfo)
				{
					this.GetLoginInfo();
				}
				return this.serviceAccount;
			}
			set
			{
				this.haveLoginInfo = false;
				this.serviceAccount = value;
			}
		}

		/// <summary>Gets or sets the user account under which the service application will run.</summary>
		/// <returns>The account under which the service should run. The default is an empty string ("").</returns>
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00005972 File Offset: 0x00003B72
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00005988 File Offset: 0x00003B88
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[Browsable(false)]
		public string Username
		{
			get
			{
				if (!this.haveLoginInfo)
				{
					this.GetLoginInfo();
				}
				return this.username;
			}
			set
			{
				this.haveLoginInfo = false;
				this.username = value;
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00005998 File Offset: 0x00003B98
		private static bool AccountHasRight(IntPtr policyHandle, byte[] accountSid, string rightName)
		{
			IntPtr intPtr = (IntPtr)0;
			int num = 0;
			int num2 = NativeMethods.LsaEnumerateAccountRights(policyHandle, accountSid, out intPtr, out num);
			if (num2 == -1073741772)
			{
				return false;
			}
			if (num2 != 0)
			{
				throw new Win32Exception(SafeNativeMethods.LsaNtStatusToWinError(num2));
			}
			bool flag = false;
			try
			{
				IntPtr intPtr2 = intPtr;
				for (int i = 0; i < num; i++)
				{
					NativeMethods.LSA_UNICODE_STRING_withPointer lsa_UNICODE_STRING_withPointer = new NativeMethods.LSA_UNICODE_STRING_withPointer();
					Marshal.PtrToStructure(intPtr2, lsa_UNICODE_STRING_withPointer);
					char[] array = new char[(int)(lsa_UNICODE_STRING_withPointer.length / 2)];
					Marshal.Copy(lsa_UNICODE_STRING_withPointer.pwstr, array, 0, array.Length);
					string text = new string(array, 0, array.Length);
					if (string.Compare(text, rightName, StringComparison.Ordinal) == 0)
					{
						flag = true;
						break;
					}
					intPtr2 = (IntPtr)((long)intPtr2 + (long)Marshal.SizeOf(typeof(NativeMethods.LSA_UNICODE_STRING)));
				}
			}
			finally
			{
				SafeNativeMethods.LsaFreeMemory(intPtr);
			}
			return flag;
		}

		/// <summary>Implements the base class <see cref="M:System.Configuration.Install.ComponentInstaller.CopyFromComponent(System.ComponentModel.IComponent)" /> method with no <see cref="T:System.ServiceProcess.ServiceProcessInstaller" /> class-specific behavior.</summary>
		/// <param name="comp">The <see cref="T:System.ComponentModel.IComponent" /> that represents the service process.</param>
		// Token: 0x060000D0 RID: 208 RVA: 0x00002797 File Offset: 0x00000997
		public override void CopyFromComponent(IComponent comp)
		{
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00005A74 File Offset: 0x00003C74
		private byte[] GetAccountSid(string accountName)
		{
			byte[] array = new byte[256];
			int[] array2 = new int[] { array.Length };
			char[] array3 = new char[1024];
			int[] array4 = new int[] { array3.Length };
			int[] array5 = new int[1];
			if (accountName.Substring(0, 2) == ".\\")
			{
				StringBuilder stringBuilder = new StringBuilder(32);
				int num = 32;
				if (!NativeMethods.GetComputerName(stringBuilder, ref num))
				{
					throw new Win32Exception();
				}
				StringBuilder stringBuilder2 = stringBuilder;
				accountName = ((stringBuilder2 != null) ? stringBuilder2.ToString() : null) + accountName.Substring(1);
			}
			if (!NativeMethods.LookupAccountName(null, accountName, array, array2, array3, array4, array5))
			{
				throw new Win32Exception();
			}
			byte[] array6 = new byte[array2[0]];
			Array.Copy(array, 0, array6, 0, array2[0]);
			return array6;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00005B40 File Offset: 0x00003D40
		private void GetLoginInfo()
		{
			if (base.Context != null && !base.DesignMode)
			{
				if (this.haveLoginInfo)
				{
					return;
				}
				this.haveLoginInfo = true;
				if (this.serviceAccount == ServiceAccount.User)
				{
					if (base.Context.Parameters.ContainsKey("username"))
					{
						this.username = base.Context.Parameters["username"];
					}
					if (base.Context.Parameters.ContainsKey("password"))
					{
						this.password = base.Context.Parameters["password"];
					}
					if (this.username == null || this.username.Length == 0 || this.password == null)
					{
						if (!base.Context.Parameters.ContainsKey("unattended"))
						{
							using (ServiceInstallerDialog serviceInstallerDialog = new ServiceInstallerDialog())
							{
								if (this.username != null)
								{
									serviceInstallerDialog.Username = this.username;
								}
								serviceInstallerDialog.ShowDialog();
								switch (serviceInstallerDialog.Result)
								{
								case ServiceInstallerDialogResult.OK:
									this.username = serviceInstallerDialog.Username;
									this.password = serviceInstallerDialog.Password;
									return;
								case ServiceInstallerDialogResult.UseSystem:
									this.username = null;
									this.password = null;
									this.serviceAccount = ServiceAccount.LocalSystem;
									return;
								case ServiceInstallerDialogResult.Canceled:
									throw new InvalidOperationException(Res.GetString("UserCanceledInstall", new object[] { base.Context.Parameters["assemblypath"] }));
								default:
									return;
								}
							}
						}
						throw new InvalidOperationException(Res.GetString("UnattendedCannotPrompt", new object[] { base.Context.Parameters["assemblypath"] }));
					}
				}
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00005D04 File Offset: 0x00003F04
		private static void GrantAccountRight(IntPtr policyHandle, byte[] accountSid, string rightName)
		{
			NativeMethods.LSA_UNICODE_STRING lsa_UNICODE_STRING = new NativeMethods.LSA_UNICODE_STRING();
			lsa_UNICODE_STRING.buffer = rightName;
			lsa_UNICODE_STRING.length = (short)(lsa_UNICODE_STRING.buffer.Length * 2);
			lsa_UNICODE_STRING.maximumLength = lsa_UNICODE_STRING.length;
			int num = NativeMethods.LsaAddAccountRights(policyHandle, accountSid, lsa_UNICODE_STRING, 1);
			if (num != 0)
			{
				throw new Win32Exception(SafeNativeMethods.LsaNtStatusToWinError(num));
			}
		}

		/// <summary>Writes service application information to the registry. This method is meant to be used by installation tools, which call the appropriate methods automatically.</summary>
		/// <param name="stateSaver">An <see cref="T:System.Collections.IDictionary" /> that contains the context information associated with the installation.</param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="stateSaver" /> is <see langword="null" />.</exception>
		// Token: 0x060000D4 RID: 212 RVA: 0x00005D58 File Offset: 0x00003F58
		public override void Install(IDictionary stateSaver)
		{
			try
			{
				ServiceInstaller.CheckEnvironment();
				try
				{
					if (!this.haveLoginInfo)
					{
						try
						{
							this.GetLoginInfo();
						}
						catch
						{
							stateSaver["hadServiceLogonRight"] = true;
							throw;
						}
					}
				}
				finally
				{
					stateSaver["Account"] = this.Account;
					if (this.Account == ServiceAccount.User)
					{
						stateSaver["Username"] = this.Username;
					}
				}
				if (this.Account == ServiceAccount.User)
				{
					IntPtr intPtr = this.OpenSecurityPolicy();
					bool flag = true;
					try
					{
						byte[] accountSid = this.GetAccountSid(this.Username);
						flag = ServiceProcessInstaller.AccountHasRight(intPtr, accountSid, "SeServiceLogonRight");
						if (!flag)
						{
							ServiceProcessInstaller.GrantAccountRight(intPtr, accountSid, "SeServiceLogonRight");
						}
					}
					finally
					{
						stateSaver["hadServiceLogonRight"] = flag;
						SafeNativeMethods.LsaClose(intPtr);
					}
				}
			}
			finally
			{
				base.Install(stateSaver);
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00005E58 File Offset: 0x00004058
		private IntPtr OpenSecurityPolicy()
		{
			NativeMethods.LSA_OBJECT_ATTRIBUTES lsa_OBJECT_ATTRIBUTES = new NativeMethods.LSA_OBJECT_ATTRIBUTES();
			GCHandle gchandle = GCHandle.Alloc(lsa_OBJECT_ATTRIBUTES, GCHandleType.Pinned);
			IntPtr intPtr3;
			try
			{
				IntPtr intPtr = gchandle.AddrOfPinnedObject();
				IntPtr intPtr2;
				int num = NativeMethods.LsaOpenPolicy(null, intPtr, 2064, out intPtr2);
				if (num != 0)
				{
					throw new Win32Exception(SafeNativeMethods.LsaNtStatusToWinError(num));
				}
				intPtr3 = intPtr2;
			}
			finally
			{
				gchandle.Free();
			}
			return intPtr3;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00005EBC File Offset: 0x000040BC
		private static void RemoveAccountRight(IntPtr policyHandle, byte[] accountSid, string rightName)
		{
			NativeMethods.LSA_UNICODE_STRING lsa_UNICODE_STRING = new NativeMethods.LSA_UNICODE_STRING();
			lsa_UNICODE_STRING.buffer = rightName;
			lsa_UNICODE_STRING.length = (short)(lsa_UNICODE_STRING.buffer.Length * 2);
			lsa_UNICODE_STRING.maximumLength = lsa_UNICODE_STRING.length;
			int num = NativeMethods.LsaRemoveAccountRights(policyHandle, accountSid, false, lsa_UNICODE_STRING, 1);
			if (num != 0)
			{
				throw new Win32Exception(SafeNativeMethods.LsaNtStatusToWinError(num));
			}
		}

		/// <summary>Rolls back service application information written to the registry by the installation procedure. This method is meant to be used by installation tools, which process the appropriate methods automatically.</summary>
		/// <param name="savedState">An <see cref="T:System.Collections.IDictionary" /> that contains the context information associated with the installation.</param>
		/// <exception cref="T:System.ArgumentException">The <paramref name="savedState" /> is <see langword="null" />.  
		///  -or-  
		///  The <paramref name="savedState" /> is corrupted or non-existent.</exception>
		// Token: 0x060000D7 RID: 215 RVA: 0x00005F10 File Offset: 0x00004110
		public override void Rollback(IDictionary savedState)
		{
			try
			{
				if ((ServiceAccount)savedState["Account"] == ServiceAccount.User && !(bool)savedState["hadServiceLogonRight"])
				{
					string text = (string)savedState["Username"];
					IntPtr intPtr = this.OpenSecurityPolicy();
					try
					{
						byte[] accountSid = this.GetAccountSid(text);
						ServiceProcessInstaller.RemoveAccountRight(intPtr, accountSid, "SeServiceLogonRight");
					}
					finally
					{
						SafeNativeMethods.LsaClose(intPtr);
					}
				}
			}
			finally
			{
				base.Rollback(savedState);
			}
		}

		// Token: 0x040001A1 RID: 417
		private ServiceAccount serviceAccount = ServiceAccount.User;

		// Token: 0x040001A2 RID: 418
		private bool haveLoginInfo;

		// Token: 0x040001A3 RID: 419
		private string password;

		// Token: 0x040001A4 RID: 420
		private string username;

		// Token: 0x040001A5 RID: 421
		private static bool helpPrinted;
	}
}
