using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.ServiceProcess.Design;
using System.Text;
using System.Threading;

namespace System.ServiceProcess
{
	/// <summary>Represents a Windows service and allows you to connect to a running or stopped service, manipulate it, or get information about it.</summary>
	// Token: 0x02000010 RID: 16
	[Designer("System.ServiceProcess.Design.ServiceControllerDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ServiceProcessDescription("ServiceControllerDesc")]
	public class ServiceController : Component
	{
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000059 RID: 89 RVA: 0x000035E0 File Offset: 0x000017E0
		private static object InternalSyncObject
		{
			get
			{
				if (ServiceController.s_InternalSyncObject == null)
				{
					object obj = new object();
					Interlocked.CompareExchange(ref ServiceController.s_InternalSyncObject, obj, null);
				}
				return ServiceController.s_InternalSyncObject;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ServiceProcess.ServiceController" /> class that is not associated with a specific service.</summary>
		// Token: 0x0600005A RID: 90 RVA: 0x0000360C File Offset: 0x0000180C
		public ServiceController()
		{
			this.type = 319;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ServiceProcess.ServiceController" /> class that is associated with an existing service on the local computer.</summary>
		/// <param name="name">The name that identifies the service to the system. This can also be the display name for the service.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="name" /> is invalid.</exception>
		// Token: 0x0600005B RID: 91 RVA: 0x0000364B File Offset: 0x0000184B
		public ServiceController(string name)
			: this(name, ".")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ServiceProcess.ServiceController" /> class that is associated with an existing service on the specified computer.</summary>
		/// <param name="name">The name that identifies the service to the system. This can also be the display name for the service.</param>
		/// <param name="machineName">The computer on which the service resides.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="name" /> is invalid.  
		/// -or-  
		/// <paramref name="machineName" /> is invalid.</exception>
		// Token: 0x0600005C RID: 92 RVA: 0x0000365C File Offset: 0x0000185C
		public ServiceController(string name, string machineName)
		{
			if (!SyntaxCheck.CheckMachineName(machineName))
			{
				throw new ArgumentException(Res.GetString("BadMachineName", new object[] { machineName }));
			}
			if (name == null || name.Length == 0)
			{
				throw new ArgumentException(Res.GetString("InvalidParameter", new object[] { "name", name }));
			}
			this.machineName = machineName;
			this.eitherName = name;
			this.type = 319;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003704 File Offset: 0x00001904
		internal ServiceController(string machineName, NativeMethods.ENUM_SERVICE_STATUS status)
		{
			if (!SyntaxCheck.CheckMachineName(machineName))
			{
				throw new ArgumentException(Res.GetString("BadMachineName", new object[] { machineName }));
			}
			this.machineName = machineName;
			this.name = status.serviceName;
			this.displayName = status.displayName;
			this.commandsAccepted = status.controlsAccepted;
			this.status = (ServiceControllerStatus)status.currentState;
			this.type = status.serviceType;
			this.statusGenerated = true;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000037B0 File Offset: 0x000019B0
		internal ServiceController(string machineName, NativeMethods.ENUM_SERVICE_STATUS_PROCESS status)
		{
			if (!SyntaxCheck.CheckMachineName(machineName))
			{
				throw new ArgumentException(Res.GetString("BadMachineName", new object[] { machineName }));
			}
			this.machineName = machineName;
			this.name = status.serviceName;
			this.displayName = status.displayName;
			this.commandsAccepted = status.controlsAccepted;
			this.status = (ServiceControllerStatus)status.currentState;
			this.type = status.serviceType;
			this.statusGenerated = true;
		}

		/// <summary>Gets a value indicating whether the service can be paused and resumed.</summary>
		/// <returns>
		///   <see langword="true" /> if the service can be paused; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
		/// <exception cref="T:System.InvalidOperationException">The service was not found.</exception>
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600005F RID: 95 RVA: 0x0000385B File Offset: 0x00001A5B
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ServiceProcessDescription("SPCanPauseAndContinue")]
		public bool CanPauseAndContinue
		{
			get
			{
				this.GenerateStatus();
				return (this.commandsAccepted & 2) != 0;
			}
		}

		/// <summary>Gets a value indicating whether the service should be notified when the system is shutting down.</summary>
		/// <returns>
		///   <see langword="true" /> if the service should be notified when the system is shutting down; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
		/// <exception cref="T:System.InvalidOperationException">The service was not found.</exception>
		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000060 RID: 96 RVA: 0x0000386E File Offset: 0x00001A6E
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ServiceProcessDescription("SPCanShutdown")]
		public bool CanShutdown
		{
			get
			{
				this.GenerateStatus();
				return (this.commandsAccepted & 4) != 0;
			}
		}

		/// <summary>Gets a value indicating whether the service can be stopped after it has started.</summary>
		/// <returns>
		///   <see langword="true" /> if the service can be stopped and the <see cref="M:System.ServiceProcess.ServiceBase.OnStop" /> method called; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
		/// <exception cref="T:System.InvalidOperationException">The service was not found.</exception>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00003881 File Offset: 0x00001A81
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ServiceProcessDescription("SPCanStop")]
		public bool CanStop
		{
			get
			{
				this.GenerateStatus();
				return (this.commandsAccepted & 1) != 0;
			}
		}

		/// <summary>Gets or sets a friendly name for the service.</summary>
		/// <returns>The friendly name of the service, which can be used to identify the service.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="P:System.ServiceProcess.ServiceController.DisplayName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
		/// <exception cref="T:System.InvalidOperationException">The service was not found.</exception>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00003894 File Offset: 0x00001A94
		// (set) Token: 0x06000063 RID: 99 RVA: 0x000038CB File Offset: 0x00001ACB
		[ReadOnly(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ServiceProcessDescription("SPDisplayName")]
		public string DisplayName
		{
			get
			{
				if (this.displayName.Length == 0 && (this.eitherName.Length > 0 || this.name.Length > 0))
				{
					this.GenerateNames();
				}
				return this.displayName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (string.Compare(value, this.displayName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					this.displayName = value;
					return;
				}
				this.Close();
				this.displayName = value;
				this.name = "";
			}
		}

		/// <summary>Gets the set of services that depends on the service associated with this <see cref="T:System.ServiceProcess.ServiceController" /> instance.</summary>
		/// <returns>An array of <see cref="T:System.ServiceProcess.ServiceController" /> instances, each of which is associated with a service that depends on this service.</returns>
		/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
		/// <exception cref="T:System.InvalidOperationException">The service was not found.</exception>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000064 RID: 100 RVA: 0x0000390C File Offset: 0x00001B0C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ServiceProcessDescription("SPDependentServices")]
		public ServiceController[] DependentServices
		{
			get
			{
				if (!this.browseGranted)
				{
					ServiceControllerPermission serviceControllerPermission = new ServiceControllerPermission(ServiceControllerPermissionAccess.Browse, this.machineName, this.ServiceName);
					serviceControllerPermission.Demand();
					this.browseGranted = true;
				}
				if (this.dependentServices == null)
				{
					IntPtr serviceHandle = this.GetServiceHandle(8);
					try
					{
						int num = 0;
						int num2 = 0;
						bool flag = UnsafeNativeMethods.EnumDependentServices(serviceHandle, 3, (IntPtr)0, 0, ref num, ref num2);
						if (flag)
						{
							this.dependentServices = new ServiceController[0];
							return this.dependentServices;
						}
						if (Marshal.GetLastWin32Error() != 234)
						{
							throw ServiceController.CreateSafeWin32Exception();
						}
						IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)num);
						try
						{
							if (!UnsafeNativeMethods.EnumDependentServices(serviceHandle, 3, intPtr, num, ref num, ref num2))
							{
								throw ServiceController.CreateSafeWin32Exception();
							}
							this.dependentServices = new ServiceController[num2];
							for (int i = 0; i < num2; i++)
							{
								NativeMethods.ENUM_SERVICE_STATUS enum_SERVICE_STATUS = new NativeMethods.ENUM_SERVICE_STATUS();
								IntPtr intPtr2 = (IntPtr)((long)intPtr + (long)(i * Marshal.SizeOf(typeof(NativeMethods.ENUM_SERVICE_STATUS))));
								Marshal.PtrToStructure(intPtr2, enum_SERVICE_STATUS);
								this.dependentServices[i] = new ServiceController(this.MachineName, enum_SERVICE_STATUS);
							}
						}
						finally
						{
							Marshal.FreeHGlobal(intPtr);
						}
					}
					finally
					{
						SafeNativeMethods.CloseServiceHandle(serviceHandle);
					}
				}
				return this.dependentServices;
			}
		}

		/// <summary>Gets or sets the name of the computer on which this service resides.</summary>
		/// <returns>The name of the computer that is running the service associated with this <see cref="T:System.ServiceProcess.ServiceController" /> instance. The default is the local computer (".").</returns>
		/// <exception cref="T:System.ArgumentException">The <see cref="P:System.ServiceProcess.ServiceController.MachineName" /> syntax is invalid.</exception>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00003A60 File Offset: 0x00001C60
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00003A68 File Offset: 0x00001C68
		[Browsable(false)]
		[ServiceProcessDescription("SPMachineName")]
		[DefaultValue(".")]
		[SettingsBindable(true)]
		public string MachineName
		{
			get
			{
				return this.machineName;
			}
			set
			{
				if (!SyntaxCheck.CheckMachineName(value))
				{
					throw new ArgumentException(Res.GetString("BadMachineName", new object[] { value }));
				}
				if (string.Compare(this.machineName, value, StringComparison.OrdinalIgnoreCase) == 0)
				{
					this.machineName = value;
					return;
				}
				this.Close();
				this.machineName = value;
			}
		}

		/// <summary>Gets or sets the name that identifies the service that this instance references.</summary>
		/// <returns>The name that identifies the service that this <see cref="T:System.ServiceProcess.ServiceController" /> instance references. The default is an empty string ("").</returns>
		/// <exception cref="T:System.ArgumentNullException">The <see cref="P:System.ServiceProcess.ServiceController.ServiceName" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentException">The syntax of the <see cref="P:System.ServiceProcess.ServiceController.ServiceName" /> property is invalid.</exception>
		/// <exception cref="T:System.InvalidOperationException">The service was not found.</exception>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00003ABB File Offset: 0x00001CBB
		// (set) Token: 0x06000068 RID: 104 RVA: 0x00003AF4 File Offset: 0x00001CF4
		[ReadOnly(true)]
		[ServiceProcessDescription("SPServiceName")]
		[DefaultValue("")]
		[TypeConverter(typeof(ServiceNameConverter))]
		[SettingsBindable(true)]
		public string ServiceName
		{
			get
			{
				if (this.name.Length == 0 && (this.eitherName.Length > 0 || this.displayName.Length > 0))
				{
					this.GenerateNames();
				}
				return this.name;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (string.Compare(value, this.name, StringComparison.OrdinalIgnoreCase) == 0)
				{
					this.name = value;
					return;
				}
				if (!ServiceController.ValidServiceName(value))
				{
					throw new ArgumentException(Res.GetString("ServiceName", new object[]
					{
						value,
						80.ToString(CultureInfo.CurrentCulture)
					}));
				}
				this.Close();
				this.name = value;
				this.displayName = "";
			}
		}

		/// <summary>The set of services that this service depends on.</summary>
		/// <returns>An array of <see cref="T:System.ServiceProcess.ServiceController" /> instances, each of which is associated with a service that must be running for this service to run.</returns>
		/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
		/// <exception cref="T:System.InvalidOperationException">The service was not found.</exception>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00003B74 File Offset: 0x00001D74
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ServiceProcessDescription("SPServicesDependedOn")]
		public unsafe ServiceController[] ServicesDependedOn
		{
			get
			{
				if (!this.browseGranted)
				{
					ServiceControllerPermission serviceControllerPermission = new ServiceControllerPermission(ServiceControllerPermissionAccess.Browse, this.machineName, this.ServiceName);
					serviceControllerPermission.Demand();
					this.browseGranted = true;
				}
				if (this.servicesDependedOn != null)
				{
					return this.servicesDependedOn;
				}
				IntPtr serviceHandle = this.GetServiceHandle(1);
				ServiceController[] array;
				try
				{
					int num = 0;
					bool flag = UnsafeNativeMethods.QueryServiceConfig(serviceHandle, (IntPtr)0, 0, out num);
					if (flag)
					{
						this.servicesDependedOn = new ServiceController[0];
						array = this.servicesDependedOn;
					}
					else
					{
						if (Marshal.GetLastWin32Error() != 122)
						{
							throw ServiceController.CreateSafeWin32Exception();
						}
						IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)num);
						try
						{
							if (!UnsafeNativeMethods.QueryServiceConfig(serviceHandle, intPtr, num, out num))
							{
								throw ServiceController.CreateSafeWin32Exception();
							}
							NativeMethods.QUERY_SERVICE_CONFIG query_SERVICE_CONFIG = new NativeMethods.QUERY_SERVICE_CONFIG();
							Marshal.PtrToStructure(intPtr, query_SERVICE_CONFIG);
							char* ptr = query_SERVICE_CONFIG.lpDependencies;
							Hashtable hashtable = new Hashtable();
							if (ptr != null)
							{
								StringBuilder stringBuilder = new StringBuilder();
								while (*ptr != '\0')
								{
									stringBuilder.Append(*ptr);
									ptr++;
									if (*ptr == '\0')
									{
										string text = stringBuilder.ToString();
										stringBuilder = new StringBuilder();
										ptr++;
										if (text.StartsWith("+", StringComparison.Ordinal))
										{
											NativeMethods.ENUM_SERVICE_STATUS_PROCESS[] servicesInGroup = ServiceController.GetServicesInGroup(this.machineName, text.Substring(1));
											foreach (NativeMethods.ENUM_SERVICE_STATUS_PROCESS enum_SERVICE_STATUS_PROCESS in servicesInGroup)
											{
												if (!hashtable.Contains(enum_SERVICE_STATUS_PROCESS.serviceName))
												{
													hashtable.Add(enum_SERVICE_STATUS_PROCESS.serviceName, new ServiceController(this.MachineName, enum_SERVICE_STATUS_PROCESS));
												}
											}
										}
										else if (!hashtable.Contains(text))
										{
											hashtable.Add(text, new ServiceController(text, this.MachineName));
										}
									}
								}
							}
							this.servicesDependedOn = new ServiceController[hashtable.Count];
							hashtable.Values.CopyTo(this.servicesDependedOn, 0);
							array = this.servicesDependedOn;
						}
						finally
						{
							Marshal.FreeHGlobal(intPtr);
						}
					}
				}
				finally
				{
					SafeNativeMethods.CloseServiceHandle(serviceHandle);
				}
				return array;
			}
		}

		/// <summary>Gets the handle for the service.</summary>
		/// <returns>A <see cref="T:System.Runtime.InteropServices.SafeHandle" /> that contains the handle for the service.</returns>
		/// <exception cref="T:System.InvalidOperationException">The service was not found.</exception>
		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00003D90 File Offset: 0x00001F90
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public SafeHandle ServiceHandle
		{
			get
			{
				new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Demand();
				return new SafeServiceHandle(this.GetServiceHandle(983551), true);
			}
		}

		/// <summary>Gets the status of the service that is referenced by this instance.</summary>
		/// <returns>One of the <see cref="T:System.ServiceProcess.ServiceControllerStatus" /> values that indicates whether the service is running, stopped, or paused, or whether a start, stop, pause, or continue command is pending.</returns>
		/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
		/// <exception cref="T:System.InvalidOperationException">The service was not found.</exception>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00003DAE File Offset: 0x00001FAE
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ServiceProcessDescription("SPStatus")]
		public ServiceControllerStatus Status
		{
			get
			{
				this.GenerateStatus();
				return this.status;
			}
		}

		/// <summary>Gets the type of service that this object references.</summary>
		/// <returns>One of the <see cref="T:System.ServiceProcess.ServiceType" /> values, used to indicate the network service type.</returns>
		/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
		/// <exception cref="T:System.InvalidOperationException">The service was not found.</exception>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00003DBC File Offset: 0x00001FBC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ServiceProcessDescription("SPServiceType")]
		public ServiceType ServiceType
		{
			get
			{
				this.GenerateStatus();
				return (ServiceType)this.type;
			}
		}

		/// <summary>Gets a value that indicates how the service represented by the <see cref="T:System.ServiceProcess.ServiceController" /> object starts.</summary>
		/// <returns>A value that indicates how the service starts.</returns>
		/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00003DCC File Offset: 0x00001FCC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[ServiceProcessDescription("SPStartType")]
		public ServiceStartMode StartType
		{
			get
			{
				if (!this.browseGranted)
				{
					ServiceControllerPermission serviceControllerPermission = new ServiceControllerPermission(ServiceControllerPermissionAccess.Browse, this.machineName, this.ServiceName);
					serviceControllerPermission.Demand();
					this.browseGranted = true;
				}
				if (this.startTypeInitialized)
				{
					return this.startType;
				}
				IntPtr intPtr = IntPtr.Zero;
				try
				{
					intPtr = this.GetServiceHandle(1);
					int num = 0;
					bool flag = UnsafeNativeMethods.QueryServiceConfig(intPtr, (IntPtr)0, 0, out num);
					if (Marshal.GetLastWin32Error() != 122)
					{
						throw ServiceController.CreateSafeWin32Exception();
					}
					IntPtr intPtr2 = IntPtr.Zero;
					try
					{
						intPtr2 = Marshal.AllocHGlobal((IntPtr)num);
						if (!UnsafeNativeMethods.QueryServiceConfig(intPtr, intPtr2, num, out num))
						{
							throw ServiceController.CreateSafeWin32Exception();
						}
						NativeMethods.QUERY_SERVICE_CONFIG query_SERVICE_CONFIG = new NativeMethods.QUERY_SERVICE_CONFIG();
						Marshal.PtrToStructure(intPtr2, query_SERVICE_CONFIG);
						this.startType = (ServiceStartMode)query_SERVICE_CONFIG.dwStartType;
						this.startTypeInitialized = true;
					}
					finally
					{
						if (intPtr2 != IntPtr.Zero)
						{
							Marshal.FreeHGlobal(intPtr2);
						}
					}
				}
				finally
				{
					if (intPtr != IntPtr.Zero)
					{
						SafeNativeMethods.CloseServiceHandle(intPtr);
					}
				}
				return this.startType;
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003EDC File Offset: 0x000020DC
		private static void CheckEnvironment()
		{
			if (ServiceController.environment == ServiceController.UnknownEnvironment)
			{
				object internalSyncObject = ServiceController.InternalSyncObject;
				lock (internalSyncObject)
				{
					if (ServiceController.environment == ServiceController.UnknownEnvironment)
					{
						if (Environment.OSVersion.Platform == PlatformID.Win32NT)
						{
							ServiceController.environment = ServiceController.NtEnvironment;
						}
						else
						{
							ServiceController.environment = ServiceController.NonNtEnvironment;
						}
					}
				}
			}
			if (ServiceController.environment == ServiceController.NonNtEnvironment)
			{
				throw new PlatformNotSupportedException(Res.GetString("CantControlOnWin9x"));
			}
		}

		/// <summary>Disconnects this <see cref="T:System.ServiceProcess.ServiceController" /> instance from the service and frees all the resources that the instance allocated.</summary>
		// Token: 0x0600006F RID: 111 RVA: 0x00003F6C File Offset: 0x0000216C
		public void Close()
		{
			if (this.serviceManagerHandle != (IntPtr)0)
			{
				SafeNativeMethods.CloseServiceHandle(this.serviceManagerHandle);
			}
			this.serviceManagerHandle = (IntPtr)0;
			this.statusGenerated = false;
			this.startTypeInitialized = false;
			this.type = 319;
			this.browseGranted = false;
			this.controlGranted = false;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003FCC File Offset: 0x000021CC
		private static Win32Exception CreateSafeWin32Exception()
		{
			Win32Exception ex = null;
			SecurityPermission securityPermission = new SecurityPermission(PermissionState.Unrestricted);
			securityPermission.Assert();
			try
			{
				ex = new Win32Exception();
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return ex;
		}

		/// <summary>Releases the unmanaged resources used by the <see cref="T:System.ServiceProcess.ServiceController" /> and optionally releases the managed resources.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06000071 RID: 113 RVA: 0x00004008 File Offset: 0x00002208
		protected override void Dispose(bool disposing)
		{
			this.Close();
			this.disposed = true;
			base.Dispose(disposing);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00004020 File Offset: 0x00002220
		private unsafe void GenerateStatus()
		{
			if (!this.statusGenerated)
			{
				if (!this.browseGranted)
				{
					ServiceControllerPermission serviceControllerPermission = new ServiceControllerPermission(ServiceControllerPermissionAccess.Browse, this.machineName, this.ServiceName);
					serviceControllerPermission.Demand();
					this.browseGranted = true;
				}
				IntPtr serviceHandle = this.GetServiceHandle(4);
				try
				{
					NativeMethods.SERVICE_STATUS service_STATUS = default(NativeMethods.SERVICE_STATUS);
					if (!UnsafeNativeMethods.QueryServiceStatus(serviceHandle, &service_STATUS))
					{
						throw ServiceController.CreateSafeWin32Exception();
					}
					this.commandsAccepted = service_STATUS.controlsAccepted;
					this.status = (ServiceControllerStatus)service_STATUS.currentState;
					this.type = service_STATUS.serviceType;
					this.statusGenerated = true;
				}
				finally
				{
					SafeNativeMethods.CloseServiceHandle(serviceHandle);
				}
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000040C8 File Offset: 0x000022C8
		private void GenerateNames()
		{
			if (this.machineName.Length == 0)
			{
				throw new ArgumentException(Res.GetString("NoMachineName"));
			}
			this.GetDataBaseHandleWithConnectAccess();
			if (this.name.Length == 0)
			{
				string text = this.eitherName;
				if (text.Length == 0)
				{
					text = this.displayName;
				}
				if (text.Length == 0)
				{
					throw new InvalidOperationException(Res.GetString("NoGivenName"));
				}
				int num = 256;
				StringBuilder stringBuilder = new StringBuilder(num);
				bool flag = SafeNativeMethods.GetServiceKeyName(this.serviceManagerHandle, text, stringBuilder, ref num);
				if (flag)
				{
					this.name = stringBuilder.ToString();
					this.displayName = text;
					this.eitherName = "";
				}
				else
				{
					flag = SafeNativeMethods.GetServiceDisplayName(this.serviceManagerHandle, text, stringBuilder, ref num);
					if (!flag && num >= 256)
					{
						stringBuilder = new StringBuilder(++num);
						flag = SafeNativeMethods.GetServiceDisplayName(this.serviceManagerHandle, text, stringBuilder, ref num);
					}
					if (!flag)
					{
						Exception ex = ServiceController.CreateSafeWin32Exception();
						throw new InvalidOperationException(Res.GetString("NoService", new object[] { text, this.machineName }), ex);
					}
					this.name = text;
					this.displayName = stringBuilder.ToString();
					this.eitherName = "";
				}
			}
			if (this.displayName.Length == 0)
			{
				int num2 = 256;
				StringBuilder stringBuilder2 = new StringBuilder(num2);
				bool flag2 = SafeNativeMethods.GetServiceDisplayName(this.serviceManagerHandle, this.name, stringBuilder2, ref num2);
				if (!flag2 && num2 >= 256)
				{
					stringBuilder2 = new StringBuilder(++num2);
					flag2 = SafeNativeMethods.GetServiceDisplayName(this.serviceManagerHandle, this.name, stringBuilder2, ref num2);
				}
				if (!flag2)
				{
					Exception ex2 = ServiceController.CreateSafeWin32Exception();
					throw new InvalidOperationException(Res.GetString("NoDisplayName", new object[] { this.name, this.machineName }), ex2);
				}
				this.displayName = stringBuilder2.ToString();
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x000042AC File Offset: 0x000024AC
		private static IntPtr GetDataBaseHandleWithAccess(string machineName, int serviceControlManaqerAccess)
		{
			ServiceController.CheckEnvironment();
			IntPtr intPtr = IntPtr.Zero;
			if (machineName.Equals(".") || machineName.Length == 0)
			{
				intPtr = SafeNativeMethods.OpenSCManager(null, null, serviceControlManaqerAccess);
			}
			else
			{
				intPtr = SafeNativeMethods.OpenSCManager(machineName, null, serviceControlManaqerAccess);
			}
			if (intPtr == (IntPtr)0)
			{
				Exception ex = ServiceController.CreateSafeWin32Exception();
				throw new InvalidOperationException(Res.GetString("OpenSC", new object[] { machineName }), ex);
			}
			return intPtr;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x0000431D File Offset: 0x0000251D
		private void GetDataBaseHandleWithConnectAccess()
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().Name);
			}
			if (this.serviceManagerHandle == (IntPtr)0)
			{
				this.serviceManagerHandle = ServiceController.GetDataBaseHandleWithAccess(this.MachineName, 1);
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x0000435D File Offset: 0x0000255D
		private static IntPtr GetDataBaseHandleWithEnumerateAccess(string machineName)
		{
			return ServiceController.GetDataBaseHandleWithAccess(machineName, 4);
		}

		/// <summary>Retrieves the device driver services on the local computer.</summary>
		/// <returns>An array of type <see cref="T:System.ServiceProcess.ServiceController" /> in which each element is associated with a device driver service on the local computer.</returns>
		/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
		// Token: 0x06000077 RID: 119 RVA: 0x00004366 File Offset: 0x00002566
		public static ServiceController[] GetDevices()
		{
			return ServiceController.GetDevices(".");
		}

		/// <summary>Retrieves the device driver services on the specified computer.</summary>
		/// <param name="machineName">The computer from which to retrieve the device driver services.</param>
		/// <returns>An array of type <see cref="T:System.ServiceProcess.ServiceController" /> in which each element is associated with a device driver service on the specified computer.</returns>
		/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="machineName" /> parameter has invalid syntax.</exception>
		// Token: 0x06000078 RID: 120 RVA: 0x00004372 File Offset: 0x00002572
		public static ServiceController[] GetDevices(string machineName)
		{
			return ServiceController.GetServicesOfType(machineName, 11);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000437C File Offset: 0x0000257C
		private IntPtr GetServiceHandle(int desiredAccess)
		{
			this.GetDataBaseHandleWithConnectAccess();
			IntPtr intPtr = UnsafeNativeMethods.OpenService(this.serviceManagerHandle, this.ServiceName, desiredAccess);
			if (intPtr == (IntPtr)0)
			{
				Exception ex = ServiceController.CreateSafeWin32Exception();
				throw new InvalidOperationException(Res.GetString("OpenService", new object[] { this.ServiceName, this.MachineName }), ex);
			}
			return intPtr;
		}

		/// <summary>Retrieves all the services on the local computer, except for the device driver services.</summary>
		/// <returns>An array of type <see cref="T:System.ServiceProcess.ServiceController" /> in which each element is associated with a service on the local computer.</returns>
		/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
		// Token: 0x0600007A RID: 122 RVA: 0x000043E0 File Offset: 0x000025E0
		public static ServiceController[] GetServices()
		{
			return ServiceController.GetServices(".");
		}

		/// <summary>Retrieves all the services on the specified computer, except for the device driver services.</summary>
		/// <param name="machineName">The computer from which to retrieve the services.</param>
		/// <returns>An array of type <see cref="T:System.ServiceProcess.ServiceController" /> in which each element is associated with a service on the specified computer.</returns>
		/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
		/// <exception cref="T:System.ArgumentException">The <paramref name="machineName" /> parameter has invalid syntax.</exception>
		// Token: 0x0600007B RID: 123 RVA: 0x000043EC File Offset: 0x000025EC
		public static ServiceController[] GetServices(string machineName)
		{
			return ServiceController.GetServicesOfType(machineName, 48);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000043F8 File Offset: 0x000025F8
		private static NativeMethods.ENUM_SERVICE_STATUS_PROCESS[] GetServicesInGroup(string machineName, string group)
		{
			IntPtr intPtr = (IntPtr)0;
			IntPtr intPtr2 = (IntPtr)0;
			int num = 0;
			NativeMethods.ENUM_SERVICE_STATUS_PROCESS[] array;
			try
			{
				intPtr = ServiceController.GetDataBaseHandleWithEnumerateAccess(machineName);
				int num2;
				int num3;
				UnsafeNativeMethods.EnumServicesStatusEx(intPtr, 0, 48, 3, (IntPtr)0, 0, out num2, out num3, ref num, group);
				intPtr2 = Marshal.AllocHGlobal((IntPtr)num2);
				UnsafeNativeMethods.EnumServicesStatusEx(intPtr, 0, 48, 3, intPtr2, num2, out num2, out num3, ref num, group);
				int num4 = num3;
				array = new NativeMethods.ENUM_SERVICE_STATUS_PROCESS[num4];
				for (int i = 0; i < num4; i++)
				{
					IntPtr intPtr3 = (IntPtr)((long)intPtr2 + (long)(i * Marshal.SizeOf(typeof(NativeMethods.ENUM_SERVICE_STATUS_PROCESS))));
					NativeMethods.ENUM_SERVICE_STATUS_PROCESS enum_SERVICE_STATUS_PROCESS = new NativeMethods.ENUM_SERVICE_STATUS_PROCESS();
					Marshal.PtrToStructure(intPtr3, enum_SERVICE_STATUS_PROCESS);
					array[i] = enum_SERVICE_STATUS_PROCESS;
				}
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr2);
				if (intPtr != (IntPtr)0)
				{
					SafeNativeMethods.CloseServiceHandle(intPtr);
				}
			}
			return array;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000044DC File Offset: 0x000026DC
		private static ServiceController[] GetServicesOfType(string machineName, int serviceType)
		{
			if (!SyntaxCheck.CheckMachineName(machineName))
			{
				throw new ArgumentException(Res.GetString("BadMachineName", new object[] { machineName }));
			}
			ServiceControllerPermission serviceControllerPermission = new ServiceControllerPermission(ServiceControllerPermissionAccess.Browse, machineName, "*");
			serviceControllerPermission.Demand();
			ServiceController.CheckEnvironment();
			IntPtr intPtr = (IntPtr)0;
			IntPtr intPtr2 = (IntPtr)0;
			int num = 0;
			ServiceController[] array;
			try
			{
				intPtr = ServiceController.GetDataBaseHandleWithEnumerateAccess(machineName);
				int num2;
				int num3;
				UnsafeNativeMethods.EnumServicesStatus(intPtr, serviceType, 3, (IntPtr)0, 0, out num2, out num3, ref num);
				intPtr2 = Marshal.AllocHGlobal((IntPtr)num2);
				UnsafeNativeMethods.EnumServicesStatus(intPtr, serviceType, 3, intPtr2, num2, out num2, out num3, ref num);
				int num4 = num3;
				array = new ServiceController[num4];
				for (int i = 0; i < num4; i++)
				{
					IntPtr intPtr3 = (IntPtr)((long)intPtr2 + (long)(i * Marshal.SizeOf(typeof(NativeMethods.ENUM_SERVICE_STATUS))));
					NativeMethods.ENUM_SERVICE_STATUS enum_SERVICE_STATUS = new NativeMethods.ENUM_SERVICE_STATUS();
					Marshal.PtrToStructure(intPtr3, enum_SERVICE_STATUS);
					array[i] = new ServiceController(machineName, enum_SERVICE_STATUS);
				}
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr2);
				if (intPtr != (IntPtr)0)
				{
					SafeNativeMethods.CloseServiceHandle(intPtr);
				}
			}
			return array;
		}

		/// <summary>Suspends a service's operation.</summary>
		/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
		/// <exception cref="T:System.InvalidOperationException">The service was not found.</exception>
		// Token: 0x0600007E RID: 126 RVA: 0x000045FC File Offset: 0x000027FC
		public unsafe void Pause()
		{
			if (!this.controlGranted)
			{
				ServiceControllerPermission serviceControllerPermission = new ServiceControllerPermission(ServiceControllerPermissionAccess.Control, this.machineName, this.ServiceName);
				serviceControllerPermission.Demand();
				this.controlGranted = true;
			}
			IntPtr serviceHandle = this.GetServiceHandle(64);
			try
			{
				NativeMethods.SERVICE_STATUS service_STATUS = default(NativeMethods.SERVICE_STATUS);
				if (!UnsafeNativeMethods.ControlService(serviceHandle, 2, &service_STATUS))
				{
					Exception ex = ServiceController.CreateSafeWin32Exception();
					throw new InvalidOperationException(Res.GetString("PauseService", new object[] { this.ServiceName, this.MachineName }), ex);
				}
			}
			finally
			{
				SafeNativeMethods.CloseServiceHandle(serviceHandle);
			}
		}

		/// <summary>Continues a service after it has been paused.</summary>
		/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
		/// <exception cref="T:System.InvalidOperationException">The service was not found.</exception>
		// Token: 0x0600007F RID: 127 RVA: 0x0000469C File Offset: 0x0000289C
		public unsafe void Continue()
		{
			if (!this.controlGranted)
			{
				ServiceControllerPermission serviceControllerPermission = new ServiceControllerPermission(ServiceControllerPermissionAccess.Control, this.machineName, this.ServiceName);
				serviceControllerPermission.Demand();
				this.controlGranted = true;
			}
			IntPtr serviceHandle = this.GetServiceHandle(64);
			try
			{
				NativeMethods.SERVICE_STATUS service_STATUS = default(NativeMethods.SERVICE_STATUS);
				if (!UnsafeNativeMethods.ControlService(serviceHandle, 3, &service_STATUS))
				{
					Exception ex = ServiceController.CreateSafeWin32Exception();
					throw new InvalidOperationException(Res.GetString("ResumeService", new object[] { this.ServiceName, this.MachineName }), ex);
				}
			}
			finally
			{
				SafeNativeMethods.CloseServiceHandle(serviceHandle);
			}
		}

		/// <summary>Executes a custom command on the service.</summary>
		/// <param name="command">An application-defined command flag that indicates which custom command to execute. The value must be between 128 and 256, inclusive.</param>
		/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
		/// <exception cref="T:System.InvalidOperationException">The service was not found.</exception>
		// Token: 0x06000080 RID: 128 RVA: 0x0000473C File Offset: 0x0000293C
		public unsafe void ExecuteCommand(int command)
		{
			if (!this.controlGranted)
			{
				ServiceControllerPermission serviceControllerPermission = new ServiceControllerPermission(ServiceControllerPermissionAccess.Control, this.machineName, this.ServiceName);
				serviceControllerPermission.Demand();
				this.controlGranted = true;
			}
			IntPtr serviceHandle = this.GetServiceHandle(256);
			try
			{
				NativeMethods.SERVICE_STATUS service_STATUS = default(NativeMethods.SERVICE_STATUS);
				if (!UnsafeNativeMethods.ControlService(serviceHandle, command, &service_STATUS))
				{
					Exception ex = ServiceController.CreateSafeWin32Exception();
					throw new InvalidOperationException(Res.GetString("ControlService", new object[] { this.ServiceName, this.MachineName }), ex);
				}
			}
			finally
			{
				SafeNativeMethods.CloseServiceHandle(serviceHandle);
			}
		}

		/// <summary>Refreshes property values by resetting the properties to their current values.</summary>
		// Token: 0x06000081 RID: 129 RVA: 0x000047E0 File Offset: 0x000029E0
		public void Refresh()
		{
			this.statusGenerated = false;
			this.startTypeInitialized = false;
			this.dependentServices = null;
			this.servicesDependedOn = null;
		}

		/// <summary>Starts the service, passing no arguments.</summary>
		/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
		/// <exception cref="T:System.InvalidOperationException">The service was not found.</exception>
		// Token: 0x06000082 RID: 130 RVA: 0x000047FE File Offset: 0x000029FE
		public void Start()
		{
			this.Start(new string[0]);
		}

		/// <summary>Starts a service, passing the specified arguments.</summary>
		/// <param name="args">An array of arguments to pass to the service when it starts.</param>
		/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
		/// <exception cref="T:System.InvalidOperationException">The service cannot be started.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="args" /> is <see langword="null" />.  
		/// -or-  
		/// A member of the array is <see langword="null" />.</exception>
		// Token: 0x06000083 RID: 131 RVA: 0x0000480C File Offset: 0x00002A0C
		public void Start(string[] args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			if (!this.controlGranted)
			{
				ServiceControllerPermission serviceControllerPermission = new ServiceControllerPermission(ServiceControllerPermissionAccess.Control, this.machineName, this.ServiceName);
				serviceControllerPermission.Demand();
				this.controlGranted = true;
			}
			IntPtr serviceHandle = this.GetServiceHandle(16);
			try
			{
				IntPtr[] array = new IntPtr[args.Length];
				int i = 0;
				try
				{
					for (i = 0; i < args.Length; i++)
					{
						if (args[i] == null)
						{
							throw new ArgumentNullException(Res.GetString("ArgsCantBeNull"), "args");
						}
						array[i] = Marshal.StringToHGlobalUni(args[i]);
					}
				}
				catch
				{
					for (int j = 0; j < i; j++)
					{
						Marshal.FreeHGlobal(array[i]);
					}
					throw;
				}
				GCHandle gchandle = default(GCHandle);
				try
				{
					gchandle = GCHandle.Alloc(array, GCHandleType.Pinned);
					if (!UnsafeNativeMethods.StartService(serviceHandle, args.Length, gchandle.AddrOfPinnedObject()))
					{
						Exception ex = ServiceController.CreateSafeWin32Exception();
						throw new InvalidOperationException(Res.GetString("CannotStart", new object[] { this.ServiceName, this.MachineName }), ex);
					}
				}
				finally
				{
					for (i = 0; i < args.Length; i++)
					{
						Marshal.FreeHGlobal(array[i]);
					}
					if (gchandle.IsAllocated)
					{
						gchandle.Free();
					}
				}
			}
			finally
			{
				SafeNativeMethods.CloseServiceHandle(serviceHandle);
			}
		}

		/// <summary>Stops this service and any services that are dependent on this service.</summary>
		/// <exception cref="T:System.ComponentModel.Win32Exception">An error occurred when accessing a system API.</exception>
		/// <exception cref="T:System.InvalidOperationException">The service was not found.</exception>
		// Token: 0x06000084 RID: 132 RVA: 0x00004964 File Offset: 0x00002B64
		public unsafe void Stop()
		{
			if (!this.controlGranted)
			{
				ServiceControllerPermission serviceControllerPermission = new ServiceControllerPermission(ServiceControllerPermissionAccess.Control, this.machineName, this.ServiceName);
				serviceControllerPermission.Demand();
				this.controlGranted = true;
			}
			IntPtr serviceHandle = this.GetServiceHandle(32);
			try
			{
				for (int i = 0; i < this.DependentServices.Length; i++)
				{
					ServiceController serviceController = this.DependentServices[i];
					serviceController.Refresh();
					if (serviceController.Status != ServiceControllerStatus.Stopped)
					{
						serviceController.Stop();
						serviceController.WaitForStatus(ServiceControllerStatus.Stopped, new TimeSpan(0, 0, 30));
					}
				}
				NativeMethods.SERVICE_STATUS service_STATUS = default(NativeMethods.SERVICE_STATUS);
				if (!UnsafeNativeMethods.ControlService(serviceHandle, 1, &service_STATUS))
				{
					Exception ex = ServiceController.CreateSafeWin32Exception();
					throw new InvalidOperationException(Res.GetString("StopService", new object[] { this.ServiceName, this.MachineName }), ex);
				}
			}
			finally
			{
				SafeNativeMethods.CloseServiceHandle(serviceHandle);
			}
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00004A50 File Offset: 0x00002C50
		internal static bool ValidServiceName(string serviceName)
		{
			if (serviceName == null)
			{
				return false;
			}
			if (serviceName.Length > 80 || serviceName.Length == 0)
			{
				return false;
			}
			foreach (char c in serviceName.ToCharArray())
			{
				if (c == '\\' || c == '/')
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>Infinitely waits for the service to reach the specified status.</summary>
		/// <param name="desiredStatus">The status to wait for.</param>
		/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">The <paramref name="desiredStatus" /> parameter is not any of the values defined in the <see cref="T:System.ServiceProcess.ServiceControllerStatus" /> enumeration.</exception>
		// Token: 0x06000086 RID: 134 RVA: 0x00004A9C File Offset: 0x00002C9C
		public void WaitForStatus(ServiceControllerStatus desiredStatus)
		{
			this.WaitForStatus(desiredStatus, TimeSpan.MaxValue);
		}

		/// <summary>Waits for the service to reach the specified status or for the specified time-out to expire.</summary>
		/// <param name="desiredStatus">The status to wait for.</param>
		/// <param name="timeout">A <see cref="T:System.TimeSpan" /> object specifying the amount of time to wait for the service to reach the specified status.</param>
		/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">The <paramref name="desiredStatus" /> parameter is not any of the values defined in the <see cref="T:System.ServiceProcess.ServiceControllerStatus" /> enumeration.</exception>
		/// <exception cref="T:System.ServiceProcess.TimeoutException">The value specified for the <paramref name="timeout" /> parameter expires.</exception>
		// Token: 0x06000087 RID: 135 RVA: 0x00004AAC File Offset: 0x00002CAC
		public void WaitForStatus(ServiceControllerStatus desiredStatus, TimeSpan timeout)
		{
			if (!Enum.IsDefined(typeof(ServiceControllerStatus), desiredStatus))
			{
				throw new InvalidEnumArgumentException("desiredStatus", (int)desiredStatus, typeof(ServiceControllerStatus));
			}
			DateTime utcNow = DateTime.UtcNow;
			this.Refresh();
			while (this.Status != desiredStatus)
			{
				if (DateTime.UtcNow - utcNow > timeout)
				{
					throw new TimeoutException(Res.GetString("Timeout"));
				}
				Thread.Sleep(250);
				this.Refresh();
			}
		}

		// Token: 0x0400016B RID: 363
		private string machineName = ".";

		// Token: 0x0400016C RID: 364
		private string name = "";

		// Token: 0x0400016D RID: 365
		private string displayName = "";

		// Token: 0x0400016E RID: 366
		private string eitherName = "";

		// Token: 0x0400016F RID: 367
		private int commandsAccepted;

		// Token: 0x04000170 RID: 368
		private ServiceControllerStatus status;

		// Token: 0x04000171 RID: 369
		private IntPtr serviceManagerHandle;

		// Token: 0x04000172 RID: 370
		private bool statusGenerated;

		// Token: 0x04000173 RID: 371
		private bool controlGranted;

		// Token: 0x04000174 RID: 372
		private bool browseGranted;

		// Token: 0x04000175 RID: 373
		private ServiceController[] dependentServices;

		// Token: 0x04000176 RID: 374
		private ServiceController[] servicesDependedOn;

		// Token: 0x04000177 RID: 375
		private int type;

		// Token: 0x04000178 RID: 376
		private bool disposed;

		// Token: 0x04000179 RID: 377
		private bool startTypeInitialized;

		// Token: 0x0400017A RID: 378
		private ServiceStartMode startType;

		// Token: 0x0400017B RID: 379
		private const int DISPLAYNAMEBUFFERSIZE = 256;

		// Token: 0x0400017C RID: 380
		private static readonly int UnknownEnvironment = 0;

		// Token: 0x0400017D RID: 381
		private static readonly int NtEnvironment = 1;

		// Token: 0x0400017E RID: 382
		private static readonly int NonNtEnvironment = 2;

		// Token: 0x0400017F RID: 383
		private static int environment = ServiceController.UnknownEnvironment;

		// Token: 0x04000180 RID: 384
		private static object s_InternalSyncObject;
	}
}
