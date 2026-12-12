using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration.Install;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace System.ServiceProcess
{
	/// <summary>Installs a class that extends <see cref="T:System.ServiceProcess.ServiceBase" /> to implement a service. This class is called by the install utility when installing a service application.</summary>
	// Token: 0x02000017 RID: 23
	public class ServiceInstaller : ComponentInstaller
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ServiceProcess.ServiceInstaller" /> class.</summary>
		// Token: 0x060000B0 RID: 176 RVA: 0x00004FD4 File Offset: 0x000031D4
		public ServiceInstaller()
		{
			this.eventLogInstaller = new EventLogInstaller();
			this.eventLogInstaller.Log = "Application";
			this.eventLogInstaller.Source = "";
			this.eventLogInstaller.UninstallAction = UninstallAction.Remove;
			base.Installers.Add(this.eventLogInstaller);
		}

		/// <summary>Indicates the friendly name that identifies the service to the user.</summary>
		/// <returns>The name associated with the service, used frequently for interactive tools.</returns>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00005064 File Offset: 0x00003264
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x0000506C File Offset: 0x0000326C
		[DefaultValue("")]
		[ServiceProcessDescription("ServiceInstallerDisplayName")]
		public string DisplayName
		{
			get
			{
				return this.displayName;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				this.displayName = value;
			}
		}

		/// <summary>Gets or sets the description for the service.</summary>
		/// <returns>The description of the service. The default is an empty string ("").</returns>
		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x0000507F File Offset: 0x0000327F
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x00005087 File Offset: 0x00003287
		[DefaultValue("")]
		[ComVisible(false)]
		[ServiceProcessDescription("ServiceInstallerDescription")]
		public string Description
		{
			get
			{
				return this.description;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				this.description = value;
			}
		}

		/// <summary>Indicates the services that must be running for this service to run.</summary>
		/// <returns>An array of services that must be running before the service associated with this installer can run.</returns>
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x0000509A File Offset: 0x0000329A
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x000050A2 File Offset: 0x000032A2
		[ServiceProcessDescription("ServiceInstallerServicesDependedOn")]
		public string[] ServicesDependedOn
		{
			get
			{
				return this.servicesDependedOn;
			}
			set
			{
				if (value == null)
				{
					value = new string[0];
				}
				this.servicesDependedOn = value;
			}
		}

		/// <summary>Indicates the name used by the system to identify this service. This property must be identical to the <see cref="P:System.ServiceProcess.ServiceBase.ServiceName" /> of the service you want to install.</summary>
		/// <returns>The name of the service to be installed. This value must be set before the install utility attempts to install the service.</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.ServiceProcess.ServiceInstaller.ServiceName" /> property is invalid.</exception>
		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x000050B6 File Offset: 0x000032B6
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x000050C0 File Offset: 0x000032C0
		[DefaultValue("")]
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[ServiceProcessDescription("ServiceInstallerServiceName")]
		public string ServiceName
		{
			get
			{
				return this.serviceName;
			}
			set
			{
				if (value == null)
				{
					value = "";
				}
				if (!ServiceController.ValidServiceName(value))
				{
					throw new ArgumentException(Res.GetString("ServiceName", new object[]
					{
						value,
						80.ToString(CultureInfo.CurrentCulture)
					}));
				}
				this.serviceName = value;
				this.eventLogInstaller.Source = value;
			}
		}

		/// <summary>Indicates how and when this service is started.</summary>
		/// <returns>A <see cref="T:System.ServiceProcess.ServiceStartMode" /> that represents the way the service is started. The default is <see langword="Manual" />, which specifies that the service will not automatically start after reboot.</returns>
		/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">The start mode is not a value of the <see cref="T:System.ServiceProcess.ServiceStartMode" /> enumeration.</exception>
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x0000511E File Offset: 0x0000331E
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00005128 File Offset: 0x00003328
		[DefaultValue(ServiceStartMode.Manual)]
		[ServiceProcessDescription("ServiceInstallerStartType")]
		public ServiceStartMode StartType
		{
			get
			{
				return this.startType;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ServiceStartMode), value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(ServiceStartMode));
				}
				if (value <= ServiceStartMode.System)
				{
					throw new ArgumentException(Res.GetString("ServiceStartType", new object[] { value }));
				}
				this.startType = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the service should be delayed from starting until other automatically started services are running.</summary>
		/// <returns>
		///   <see langword="true" /> to delay automatic start of the service; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000BB RID: 187 RVA: 0x0000518C File Offset: 0x0000338C
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00005194 File Offset: 0x00003394
		[DefaultValue(false)]
		[ServiceProcessDescription("ServiceInstallerDelayedAutoStart")]
		public bool DelayedAutoStart
		{
			get
			{
				return this.delayedStartMode;
			}
			set
			{
				this.delayedStartMode = value;
			}
		}

		// Token: 0x060000BD RID: 189 RVA: 0x000051A0 File Offset: 0x000033A0
		internal static void CheckEnvironment()
		{
			if (ServiceInstaller.environmentChecked)
			{
				if (ServiceInstaller.isWin9x)
				{
					throw new PlatformNotSupportedException(Res.GetString("CantControlOnWin9x"));
				}
				return;
			}
			else
			{
				ServiceInstaller.isWin9x = Environment.OSVersion.Platform != PlatformID.Win32NT;
				ServiceInstaller.environmentChecked = true;
				if (ServiceInstaller.isWin9x)
				{
					throw new PlatformNotSupportedException(Res.GetString("CantInstallOnWin9x"));
				}
				return;
			}
		}

		/// <summary>Copies properties from an instance of <see cref="T:System.ServiceProcess.ServiceBase" /> to this installer.</summary>
		/// <param name="component">The <see cref="T:System.ComponentModel.IComponent" /> from which to copy.</param>
		/// <exception cref="T:System.ArgumentException">The component you are associating with this installer does not inherit from <see cref="T:System.ServiceProcess.ServiceBase" />.</exception>
		// Token: 0x060000BE RID: 190 RVA: 0x00005200 File Offset: 0x00003400
		public override void CopyFromComponent(IComponent component)
		{
			if (!(component is ServiceBase))
			{
				throw new ArgumentException(Res.GetString("NotAService"));
			}
			ServiceBase serviceBase = (ServiceBase)component;
			this.ServiceName = serviceBase.ServiceName;
		}

		/// <summary>Installs the service by writing service application information to the registry. This method is meant to be used by installation tools, which process the appropriate methods automatically.</summary>
		/// <param name="stateSaver">An <see cref="T:System.Collections.IDictionary" /> that contains the context information associated with the installation.</param>
		/// <exception cref="T:System.InvalidOperationException">The installation does not contain a <see cref="T:System.ServiceProcess.ServiceProcessInstaller" /> for the executable.  
		///  -or-  
		///  The file name for the assembly is <see langword="null" /> or an empty string.  
		///  -or-  
		///  The service name is invalid.  
		///  -or-  
		///  The Service Control Manager could not be opened.</exception>
		/// <exception cref="T:System.ArgumentException">The display name for the service is more than 255 characters in length.</exception>
		/// <exception cref="T:System.ComponentModel.Win32Exception">The system could not generate a handle to the service.  
		///  -or-  
		///  A service with that name is already installed.</exception>
		// Token: 0x060000BF RID: 191 RVA: 0x00005238 File Offset: 0x00003438
		public override void Install(IDictionary stateSaver)
		{
			base.Context.LogMessage(Res.GetString("InstallingService", new object[] { this.ServiceName }));
			try
			{
				ServiceInstaller.CheckEnvironment();
				string text = null;
				string text2 = null;
				ServiceProcessInstaller serviceProcessInstaller = null;
				if (base.Parent is ServiceProcessInstaller)
				{
					serviceProcessInstaller = (ServiceProcessInstaller)base.Parent;
				}
				else
				{
					for (int i = 0; i < base.Parent.Installers.Count; i++)
					{
						if (base.Parent.Installers[i] is ServiceProcessInstaller)
						{
							serviceProcessInstaller = (ServiceProcessInstaller)base.Parent.Installers[i];
							break;
						}
					}
				}
				if (serviceProcessInstaller == null)
				{
					throw new InvalidOperationException(Res.GetString("NoInstaller"));
				}
				switch (serviceProcessInstaller.Account)
				{
				case ServiceAccount.LocalService:
					text = "NT AUTHORITY\\LocalService";
					break;
				case ServiceAccount.NetworkService:
					text = "NT AUTHORITY\\NetworkService";
					break;
				case ServiceAccount.User:
					text = serviceProcessInstaller.Username;
					text2 = serviceProcessInstaller.Password;
					break;
				}
				string text3 = base.Context.Parameters["assemblypath"];
				if (string.IsNullOrEmpty(text3))
				{
					throw new InvalidOperationException(Res.GetString("FileName"));
				}
				if (text3.IndexOf('"') == -1)
				{
					text3 = "\"" + text3 + "\"";
				}
				if (!ServiceInstaller.ValidateServiceName(this.ServiceName))
				{
					throw new InvalidOperationException(Res.GetString("ServiceName", new object[]
					{
						this.ServiceName,
						80.ToString(CultureInfo.CurrentCulture)
					}));
				}
				if (this.DisplayName.Length > 255)
				{
					throw new ArgumentException(Res.GetString("DisplayNameTooLong", new object[] { this.DisplayName }));
				}
				string text4 = null;
				if (this.ServicesDependedOn.Length != 0)
				{
					StringBuilder stringBuilder = new StringBuilder();
					for (int j = 0; j < this.ServicesDependedOn.Length; j++)
					{
						string text5 = this.ServicesDependedOn[j];
						try
						{
							ServiceController serviceController = new ServiceController(text5, ".");
							text5 = serviceController.ServiceName;
						}
						catch
						{
						}
						stringBuilder.Append(text5);
						stringBuilder.Append('\0');
					}
					stringBuilder.Append('\0');
					text4 = stringBuilder.ToString();
				}
				IntPtr intPtr = SafeNativeMethods.OpenSCManager(null, null, 983103);
				IntPtr intPtr2 = IntPtr.Zero;
				if (intPtr == IntPtr.Zero)
				{
					throw new InvalidOperationException(Res.GetString("OpenSC", new object[] { "." }), new Win32Exception());
				}
				int num = 16;
				int num2 = 0;
				for (int k = 0; k < base.Parent.Installers.Count; k++)
				{
					if (base.Parent.Installers[k] is ServiceInstaller)
					{
						num2++;
						if (num2 > 1)
						{
							break;
						}
					}
				}
				if (num2 > 1)
				{
					num = 32;
				}
				try
				{
					intPtr2 = NativeMethods.CreateService(intPtr, this.ServiceName, this.DisplayName, 983551, num, (int)this.StartType, 1, text3, null, IntPtr.Zero, text4, text, text2);
					if (intPtr2 == IntPtr.Zero)
					{
						throw new Win32Exception();
					}
					if (this.Description.Length != 0)
					{
						NativeMethods.SERVICE_DESCRIPTION service_DESCRIPTION = default(NativeMethods.SERVICE_DESCRIPTION);
						service_DESCRIPTION.description = Marshal.StringToHGlobalUni(this.Description);
						bool flag = NativeMethods.ChangeServiceConfig2(intPtr2, 1U, ref service_DESCRIPTION);
						Marshal.FreeHGlobal(service_DESCRIPTION.description);
						if (!flag)
						{
							throw new Win32Exception();
						}
					}
					if (Environment.OSVersion.Version.Major > 5 && this.StartType == ServiceStartMode.Automatic)
					{
						NativeMethods.SERVICE_DELAYED_AUTOSTART_INFO service_DELAYED_AUTOSTART_INFO = default(NativeMethods.SERVICE_DELAYED_AUTOSTART_INFO);
						service_DELAYED_AUTOSTART_INFO.fDelayedAutostart = this.DelayedAutoStart;
						if (!NativeMethods.ChangeServiceConfig2(intPtr2, 3U, ref service_DELAYED_AUTOSTART_INFO))
						{
							throw new Win32Exception();
						}
					}
					stateSaver["installed"] = true;
				}
				finally
				{
					if (intPtr2 != IntPtr.Zero)
					{
						SafeNativeMethods.CloseServiceHandle(intPtr2);
					}
					SafeNativeMethods.CloseServiceHandle(intPtr);
				}
				base.Context.LogMessage(Res.GetString("InstallOK", new object[] { this.ServiceName }));
			}
			finally
			{
				base.Install(stateSaver);
			}
		}

		/// <summary>Indicates whether two installers would install the same service.</summary>
		/// <param name="otherInstaller">A <see cref="T:System.Configuration.Install.ComponentInstaller" /> to which you are comparing the current installer.</param>
		/// <returns>
		///   <see langword="true" /> if calling <see cref="M:System.ServiceProcess.ServiceInstaller.Install(System.Collections.IDictionary)" /> on both of these installers would result in installing the same service; otherwise, <see langword="false" />.</returns>
		// Token: 0x060000C0 RID: 192 RVA: 0x0000567C File Offset: 0x0000387C
		public override bool IsEquivalentInstaller(ComponentInstaller otherInstaller)
		{
			ServiceInstaller serviceInstaller = otherInstaller as ServiceInstaller;
			return serviceInstaller != null && serviceInstaller.ServiceName == this.ServiceName;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000056A8 File Offset: 0x000038A8
		private void RemoveService()
		{
			base.Context.LogMessage(Res.GetString("ServiceRemoving", new object[] { this.ServiceName }));
			IntPtr intPtr = SafeNativeMethods.OpenSCManager(null, null, 983103);
			if (intPtr == IntPtr.Zero)
			{
				throw new Win32Exception();
			}
			IntPtr intPtr2 = IntPtr.Zero;
			try
			{
				intPtr2 = NativeMethods.OpenService(intPtr, this.ServiceName, 65536);
				if (intPtr2 == IntPtr.Zero)
				{
					throw new Win32Exception();
				}
				NativeMethods.DeleteService(intPtr2);
			}
			finally
			{
				if (intPtr2 != IntPtr.Zero)
				{
					SafeNativeMethods.CloseServiceHandle(intPtr2);
				}
				SafeNativeMethods.CloseServiceHandle(intPtr);
			}
			base.Context.LogMessage(Res.GetString("ServiceRemoved", new object[] { this.ServiceName }));
			try
			{
				using (ServiceController serviceController = new ServiceController(this.ServiceName))
				{
					if (serviceController.Status != ServiceControllerStatus.Stopped)
					{
						base.Context.LogMessage(Res.GetString("TryToStop", new object[] { this.ServiceName }));
						serviceController.Stop();
						int num = 10;
						serviceController.Refresh();
						while (serviceController.Status != ServiceControllerStatus.Stopped && num > 0)
						{
							Thread.Sleep(1000);
							serviceController.Refresh();
							num--;
						}
					}
				}
			}
			catch
			{
			}
			Thread.Sleep(5000);
		}

		/// <summary>Rolls back service application information written to the registry by the installation procedure. This method is meant to be used by installation tools, which process the appropriate methods automatically.</summary>
		/// <param name="savedState">An <see cref="T:System.Collections.IDictionary" /> that contains the context information associated with the installation.</param>
		// Token: 0x060000C2 RID: 194 RVA: 0x0000581C File Offset: 0x00003A1C
		public override void Rollback(IDictionary savedState)
		{
			base.Rollback(savedState);
			object obj = savedState["installed"];
			if (obj == null || !(bool)obj)
			{
				return;
			}
			this.RemoveService();
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000584E File Offset: 0x00003A4E
		private bool ShouldSerializeServicesDependedOn()
		{
			return this.servicesDependedOn != null && this.servicesDependedOn.Length != 0;
		}

		/// <summary>Uninstalls the service by removing information about it from the registry.</summary>
		/// <param name="savedState">An <see cref="T:System.Collections.IDictionary" /> that contains the context information associated with the installation.</param>
		/// <exception cref="T:System.ComponentModel.Win32Exception">The Service Control Manager could not be opened.  
		///  -or-  
		///  The system could not get a handle to the service.</exception>
		// Token: 0x060000C4 RID: 196 RVA: 0x00005864 File Offset: 0x00003A64
		public override void Uninstall(IDictionary savedState)
		{
			base.Uninstall(savedState);
			this.RemoveService();
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00005874 File Offset: 0x00003A74
		private static bool ValidateServiceName(string name)
		{
			if (name == null || name.Length == 0 || name.Length > 80)
			{
				return false;
			}
			char[] array = name.ToCharArray();
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] < ' ' || array[i] == '/' || array[i] == '\\')
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04000195 RID: 405
		private const string NetworkServiceName = "NT AUTHORITY\\NetworkService";

		// Token: 0x04000196 RID: 406
		private const string LocalServiceName = "NT AUTHORITY\\LocalService";

		// Token: 0x04000197 RID: 407
		private EventLogInstaller eventLogInstaller;

		// Token: 0x04000198 RID: 408
		private string serviceName = "";

		// Token: 0x04000199 RID: 409
		private string displayName = "";

		// Token: 0x0400019A RID: 410
		private string description = "";

		// Token: 0x0400019B RID: 411
		private string[] servicesDependedOn = new string[0];

		// Token: 0x0400019C RID: 412
		private ServiceStartMode startType = ServiceStartMode.Manual;

		// Token: 0x0400019D RID: 413
		private bool delayedStartMode;

		// Token: 0x0400019E RID: 414
		private static bool environmentChecked;

		// Token: 0x0400019F RID: 415
		private static bool isWin9x;
	}
}
