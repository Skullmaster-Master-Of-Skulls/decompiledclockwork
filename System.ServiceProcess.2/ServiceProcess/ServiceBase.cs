using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;

namespace System.ServiceProcess
{
	/// <summary>Provides a base class for a service that will exist as part of a service application. <see cref="T:System.ServiceProcess.ServiceBase" /> must be derived from when creating a new service class.</summary>
	// Token: 0x0200000F RID: 15
	[InstallerType(typeof(ServiceProcessInstaller))]
	public class ServiceBase : Component
	{
		/// <summary>Creates a new instance of the <see cref="T:System.ServiceProcess.ServiceBase" /> class.</summary>
		// Token: 0x06000028 RID: 40 RVA: 0x00002420 File Offset: 0x00000620
		public ServiceBase()
		{
			this.acceptedCommands = 1;
			this.AutoLog = true;
			this.ServiceName = "";
		}

		/// <summary>Requests additional time for a pending operation.</summary>
		/// <param name="milliseconds">The requested time in milliseconds.</param>
		/// <exception cref="T:System.InvalidOperationException">The service is not in a pending state.</exception>
		// Token: 0x06000029 RID: 41 RVA: 0x00002444 File Offset: 0x00000644
		[ComVisible(false)]
		public unsafe void RequestAdditionalTime(int milliseconds)
		{
			fixed (NativeMethods.SERVICE_STATUS* ptr = &this.status)
			{
				NativeMethods.SERVICE_STATUS* ptr2 = ptr;
				if (this.status.currentState != 5 && this.status.currentState != 2 && this.status.currentState != 3 && this.status.currentState != 6)
				{
					throw new InvalidOperationException(Res.GetString("NotInPendingState"));
				}
				this.status.waitHint = milliseconds;
				this.status.checkPoint = this.status.checkPoint + 1;
				NativeMethods.SetServiceStatus(this.statusHandle, ptr2);
			}
		}

		/// <summary>Indicates whether to report Start, Stop, Pause, and Continue commands in the event log.</summary>
		/// <returns>
		///   <see langword="true" /> to report information in the event log; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600002A RID: 42 RVA: 0x000024CF File Offset: 0x000006CF
		// (set) Token: 0x0600002B RID: 43 RVA: 0x000024D7 File Offset: 0x000006D7
		[DefaultValue(true)]
		[ServiceProcessDescription("SBAutoLog")]
		public bool AutoLog
		{
			get
			{
				return this.autoLog;
			}
			set
			{
				this.autoLog = value;
			}
		}

		/// <summary>Gets or sets the exit code for the service.</summary>
		/// <returns>The exit code for the service.</returns>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600002C RID: 44 RVA: 0x000024E0 File Offset: 0x000006E0
		// (set) Token: 0x0600002D RID: 45 RVA: 0x000024ED File Offset: 0x000006ED
		[ComVisible(false)]
		public int ExitCode
		{
			get
			{
				return this.status.win32ExitCode;
			}
			set
			{
				this.status.win32ExitCode = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the service can handle notifications of computer power status changes.</summary>
		/// <returns>
		///   <see langword="true" /> if the service handles the computer power status changes indicated in the <see cref="T:System.ServiceProcess.PowerBroadcastStatus" /> class, otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">This property is modified after the service was started.</exception>
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000024FB File Offset: 0x000006FB
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00002509 File Offset: 0x00000709
		[DefaultValue(false)]
		public bool CanHandlePowerEvent
		{
			get
			{
				return (this.acceptedCommands & 64) != 0;
			}
			set
			{
				if (this.commandPropsFrozen)
				{
					throw new InvalidOperationException(Res.GetString("CannotChangeProperties"));
				}
				if (value)
				{
					this.acceptedCommands |= 64;
					return;
				}
				this.acceptedCommands &= -65;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the service can handle session change events received from a Terminal Server session.</summary>
		/// <returns>
		///   <see langword="true" /> if the service can handle Terminal Server session change events; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">This property is modified after the service was started.</exception>
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002545 File Offset: 0x00000745
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00002558 File Offset: 0x00000758
		[DefaultValue(false)]
		[ComVisible(false)]
		public bool CanHandleSessionChangeEvent
		{
			get
			{
				return (this.acceptedCommands & 128) != 0;
			}
			set
			{
				if (this.commandPropsFrozen)
				{
					throw new InvalidOperationException(Res.GetString("CannotChangeProperties"));
				}
				if (value)
				{
					this.acceptedCommands |= 128;
					return;
				}
				this.acceptedCommands &= -129;
			}
		}

		/// <summary>Gets or sets a value indicating whether the service can be paused and resumed.</summary>
		/// <returns>
		///   <see langword="true" /> if the service can be paused; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The service has already been started. The <see cref="P:System.ServiceProcess.ServiceBase.CanPauseAndContinue" /> property cannot be changed once the service has started.</exception>
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000032 RID: 50 RVA: 0x000025A5 File Offset: 0x000007A5
		// (set) Token: 0x06000033 RID: 51 RVA: 0x000025B2 File Offset: 0x000007B2
		[DefaultValue(false)]
		public bool CanPauseAndContinue
		{
			get
			{
				return (this.acceptedCommands & 2) != 0;
			}
			set
			{
				if (this.commandPropsFrozen)
				{
					throw new InvalidOperationException(Res.GetString("CannotChangeProperties"));
				}
				if (value)
				{
					this.acceptedCommands |= 2;
					return;
				}
				this.acceptedCommands &= -3;
			}
		}

		/// <summary>Gets or sets a value indicating whether the service should be notified when the system is shutting down.</summary>
		/// <returns>
		///   <see langword="true" /> if the service should be notified when the system is shutting down; otherwise, <see langword="false" />.  The default is <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The service has already been started. The <see cref="P:System.ServiceProcess.ServiceBase.CanShutdown" /> property cannot be changed once the service has started.</exception>
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000034 RID: 52 RVA: 0x000025ED File Offset: 0x000007ED
		// (set) Token: 0x06000035 RID: 53 RVA: 0x000025FA File Offset: 0x000007FA
		[DefaultValue(false)]
		public bool CanShutdown
		{
			get
			{
				return (this.acceptedCommands & 4) != 0;
			}
			set
			{
				if (this.commandPropsFrozen)
				{
					throw new InvalidOperationException(Res.GetString("CannotChangeProperties"));
				}
				if (value)
				{
					this.acceptedCommands |= 4;
					return;
				}
				this.acceptedCommands &= -5;
			}
		}

		/// <summary>Gets or sets a value indicating whether the service can be stopped once it has started.</summary>
		/// <returns>
		///   <see langword="true" /> if the service can be stopped and the <see cref="M:System.ServiceProcess.ServiceBase.OnStop" /> method called; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">The service has already been started. The <see cref="P:System.ServiceProcess.ServiceBase.CanStop" /> property cannot be changed once the service has started.</exception>
		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000036 RID: 54 RVA: 0x00002635 File Offset: 0x00000835
		// (set) Token: 0x06000037 RID: 55 RVA: 0x00002642 File Offset: 0x00000842
		[DefaultValue(true)]
		public bool CanStop
		{
			get
			{
				return (this.acceptedCommands & 1) != 0;
			}
			set
			{
				if (this.commandPropsFrozen)
				{
					throw new InvalidOperationException(Res.GetString("CannotChangeProperties"));
				}
				if (value)
				{
					this.acceptedCommands |= 1;
					return;
				}
				this.acceptedCommands &= -2;
			}
		}

		/// <summary>Gets an event log you can use to write notification of service command calls, such as Start and Stop, to the Application event log.</summary>
		/// <returns>An <see cref="T:System.Diagnostics.EventLog" /> instance whose source is registered to the Application log.</returns>
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000038 RID: 56 RVA: 0x0000267D File Offset: 0x0000087D
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual EventLog EventLog
		{
			get
			{
				if (this.eventLog == null)
				{
					this.eventLog = new EventLog();
					this.eventLog.Source = this.ServiceName;
					this.eventLog.Log = "Application";
				}
				return this.eventLog;
			}
		}

		/// <summary>Gets the service control handle for the service.</summary>
		/// <returns>An <see cref="T:System.IntPtr" /> structure that contains the service control handle for the service.</returns>
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000039 RID: 57 RVA: 0x000026B9 File Offset: 0x000008B9
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected IntPtr ServiceHandle
		{
			get
			{
				new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Demand();
				return this.statusHandle;
			}
		}

		/// <summary>Gets or sets the short name used to identify the service to the system.</summary>
		/// <returns>The name of the service.</returns>
		/// <exception cref="T:System.InvalidOperationException">The service has already been started. The <see cref="P:System.ServiceProcess.ServiceBase.ServiceName" /> property cannot be changed once the service has started.</exception>
		/// <exception cref="T:System.ArgumentException">The specified name is a zero-length string or is longer than <see cref="F:System.ServiceProcess.ServiceBase.MaxNameLength" />, or the specified name contains forward slash or backslash characters.</exception>
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600003A RID: 58 RVA: 0x000026CC File Offset: 0x000008CC
		// (set) Token: 0x0600003B RID: 59 RVA: 0x000026D4 File Offset: 0x000008D4
		[ServiceProcessDescription("SBServiceName")]
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		public string ServiceName
		{
			get
			{
				return this.serviceName;
			}
			set
			{
				if (this.nameFrozen)
				{
					throw new InvalidOperationException(Res.GetString("CannotChangeName"));
				}
				if (value != "" && !ServiceController.ValidServiceName(value))
				{
					throw new ArgumentException(Res.GetString("ServiceName", new object[]
					{
						value,
						80.ToString(CultureInfo.CurrentCulture)
					}));
				}
				this.serviceName = value;
			}
		}

		/// <summary>Disposes of the resources (other than memory) used by the <see cref="T:System.ServiceProcess.ServiceBase" />.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x0600003C RID: 60 RVA: 0x00002744 File Offset: 0x00000944
		protected override void Dispose(bool disposing)
		{
			if (this.handleName != (IntPtr)0)
			{
				Marshal.FreeHGlobal(this.handleName);
				this.handleName = (IntPtr)0;
			}
			this.nameFrozen = false;
			this.commandPropsFrozen = false;
			this.disposed = true;
			base.Dispose(disposing);
		}

		/// <summary>When implemented in a derived class, <see cref="M:System.ServiceProcess.ServiceBase.OnContinue" /> runs when a Continue command is sent to the service by the Service Control Manager (SCM). Specifies actions to take when a service resumes normal functioning after being paused.</summary>
		// Token: 0x0600003D RID: 61 RVA: 0x00002797 File Offset: 0x00000997
		protected virtual void OnContinue()
		{
		}

		/// <summary>When implemented in a derived class, executes when a Pause command is sent to the service by the Service Control Manager (SCM). Specifies actions to take when a service pauses.</summary>
		// Token: 0x0600003E RID: 62 RVA: 0x00002797 File Offset: 0x00000997
		protected virtual void OnPause()
		{
		}

		/// <summary>When implemented in a derived class, executes when the computer's power status has changed. This applies to laptop computers when they go into suspended mode, which is not the same as a system shutdown.</summary>
		/// <param name="powerStatus">A <see cref="T:System.ServiceProcess.PowerBroadcastStatus" /> that indicates a notification from the system about its power status.</param>
		/// <returns>When implemented in a derived class, the needs of your application determine what value to return. For example, if a <see langword="QuerySuspend" /> broadcast status is passed, you could cause your application to reject the query by returning <see langword="false" />.</returns>
		// Token: 0x0600003F RID: 63 RVA: 0x00002799 File Offset: 0x00000999
		protected virtual bool OnPowerEvent(PowerBroadcastStatus powerStatus)
		{
			return true;
		}

		/// <summary>Executes when a change event is received from a Terminal Server session.</summary>
		/// <param name="changeDescription">A structure that identifies the change type.</param>
		// Token: 0x06000040 RID: 64 RVA: 0x00002797 File Offset: 0x00000997
		protected virtual void OnSessionChange(SessionChangeDescription changeDescription)
		{
		}

		/// <summary>When implemented in a derived class, executes when the system is shutting down. Specifies what should occur immediately prior to the system shutting down.</summary>
		// Token: 0x06000041 RID: 65 RVA: 0x00002797 File Offset: 0x00000997
		protected virtual void OnShutdown()
		{
		}

		/// <summary>When implemented in a derived class, executes when a Start command is sent to the service by the Service Control Manager (SCM) or when the operating system starts (for a service that starts automatically). Specifies actions to take when the service starts.</summary>
		/// <param name="args">Data passed by the start command.</param>
		// Token: 0x06000042 RID: 66 RVA: 0x00002797 File Offset: 0x00000997
		protected virtual void OnStart(string[] args)
		{
		}

		/// <summary>When implemented in a derived class, executes when a Stop command is sent to the service by the Service Control Manager (SCM). Specifies actions to take when a service stops running.</summary>
		// Token: 0x06000043 RID: 67 RVA: 0x00002797 File Offset: 0x00000997
		protected virtual void OnStop()
		{
		}

		// Token: 0x06000044 RID: 68 RVA: 0x0000279C File Offset: 0x0000099C
		private unsafe void DeferredContinue()
		{
			fixed (NativeMethods.SERVICE_STATUS* ptr = &this.status)
			{
				NativeMethods.SERVICE_STATUS* ptr2 = ptr;
				try
				{
					this.OnContinue();
					this.WriteEventLogEntry(Res.GetString("ContinueSuccessful"));
					this.status.currentState = 4;
				}
				catch (Exception ex)
				{
					this.status.currentState = 7;
					this.WriteEventLogEntry(Res.GetString("ContinueFailed", new object[] { ex.ToString() }), EventLogEntryType.Error);
					throw;
				}
				finally
				{
					NativeMethods.SetServiceStatus(this.statusHandle, ptr2);
				}
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002834 File Offset: 0x00000A34
		private void DeferredCustomCommand(int command)
		{
			try
			{
				this.OnCustomCommand(command);
				this.WriteEventLogEntry(Res.GetString("CommandSuccessful"));
			}
			catch (Exception ex)
			{
				this.WriteEventLogEntry(Res.GetString("CommandFailed", new object[] { ex.ToString() }), EventLogEntryType.Error);
				throw;
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002890 File Offset: 0x00000A90
		private unsafe void DeferredPause()
		{
			fixed (NativeMethods.SERVICE_STATUS* ptr = &this.status)
			{
				NativeMethods.SERVICE_STATUS* ptr2 = ptr;
				try
				{
					this.OnPause();
					this.WriteEventLogEntry(Res.GetString("PauseSuccessful"));
					this.status.currentState = 7;
				}
				catch (Exception ex)
				{
					this.status.currentState = 4;
					this.WriteEventLogEntry(Res.GetString("PauseFailed", new object[] { ex.ToString() }), EventLogEntryType.Error);
					throw;
				}
				finally
				{
					NativeMethods.SetServiceStatus(this.statusHandle, ptr2);
				}
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002928 File Offset: 0x00000B28
		private void DeferredPowerEvent(int eventType, IntPtr eventData)
		{
			try
			{
				bool flag = this.OnPowerEvent((PowerBroadcastStatus)eventType);
				this.WriteEventLogEntry(Res.GetString("PowerEventOK"));
			}
			catch (Exception ex)
			{
				this.WriteEventLogEntry(Res.GetString("PowerEventFailed", new object[] { ex.ToString() }), EventLogEntryType.Error);
				throw;
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002984 File Offset: 0x00000B84
		private void DeferredSessionChange(int eventType, int sessionId)
		{
			try
			{
				this.OnSessionChange(new SessionChangeDescription((SessionChangeReason)eventType, sessionId));
			}
			catch (Exception ex)
			{
				this.WriteEventLogEntry(Res.GetString("SessionChangeFailed", new object[] { ex.ToString() }), EventLogEntryType.Error);
				throw;
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000029D4 File Offset: 0x00000BD4
		private unsafe void DeferredStop()
		{
			fixed (NativeMethods.SERVICE_STATUS* ptr = &this.status)
			{
				NativeMethods.SERVICE_STATUS* ptr2 = ptr;
				int currentState = this.status.currentState;
				this.status.checkPoint = 0;
				this.status.waitHint = 0;
				this.status.currentState = 3;
				NativeMethods.SetServiceStatus(this.statusHandle, ptr2);
				try
				{
					this.OnStop();
					this.WriteEventLogEntry(Res.GetString("StopSuccessful"));
					this.status.currentState = 1;
					NativeMethods.SetServiceStatus(this.statusHandle, ptr2);
					if (this.isServiceHosted)
					{
						try
						{
							AppDomain.Unload(AppDomain.CurrentDomain);
						}
						catch (CannotUnloadAppDomainException ex)
						{
							this.WriteEventLogEntry(Res.GetString("FailedToUnloadAppDomain", new object[]
							{
								AppDomain.CurrentDomain.FriendlyName,
								ex.Message
							}), EventLogEntryType.Error);
						}
					}
				}
				catch (Exception ex2)
				{
					this.status.currentState = currentState;
					NativeMethods.SetServiceStatus(this.statusHandle, ptr2);
					this.WriteEventLogEntry(Res.GetString("StopFailed", new object[] { ex2.ToString() }), EventLogEntryType.Error);
					throw;
				}
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00002AFC File Offset: 0x00000CFC
		private unsafe void DeferredShutdown()
		{
			try
			{
				this.OnShutdown();
				this.WriteEventLogEntry(Res.GetString("ShutdownOK"));
				if (this.status.currentState == 7 || this.status.currentState == 4)
				{
					try
					{
						fixed (NativeMethods.SERVICE_STATUS* ptr = &this.status)
						{
							NativeMethods.SERVICE_STATUS* ptr2 = ptr;
							this.status.checkPoint = 0;
							this.status.waitHint = 0;
							this.status.currentState = 1;
							NativeMethods.SetServiceStatus(this.statusHandle, ptr2);
							if (this.isServiceHosted)
							{
								try
								{
									AppDomain.Unload(AppDomain.CurrentDomain);
								}
								catch (CannotUnloadAppDomainException ex)
								{
									this.WriteEventLogEntry(Res.GetString("FailedToUnloadAppDomain", new object[]
									{
										AppDomain.CurrentDomain.FriendlyName,
										ex.Message
									}), EventLogEntryType.Error);
								}
							}
						}
					}
					finally
					{
						NativeMethods.SERVICE_STATUS* ptr = null;
					}
				}
			}
			catch (Exception ex2)
			{
				this.WriteEventLogEntry(Res.GetString("ShutdownFailed", new object[] { ex2.ToString() }), EventLogEntryType.Error);
				throw;
			}
		}

		/// <summary>When implemented in a derived class, <see cref="M:System.ServiceProcess.ServiceBase.OnCustomCommand(System.Int32)" /> executes when the Service Control Manager (SCM) passes a custom command to the service. Specifies actions to take when a command with the specified parameter value occurs.</summary>
		/// <param name="command">The command message sent to the service.</param>
		// Token: 0x0600004B RID: 75 RVA: 0x00002797 File Offset: 0x00000997
		protected virtual void OnCustomCommand(int command)
		{
		}

		/// <summary>Registers the executable for multiple services with the Service Control Manager (SCM).</summary>
		/// <param name="services">An array of ServiceBase instances, which indicate services to start.</param>
		/// <exception cref="T:System.ArgumentException">You did not supply a service to start. The array might be <see langword="null" /> or empty.</exception>
		// Token: 0x0600004C RID: 76 RVA: 0x00002C14 File Offset: 0x00000E14
		public static void Run(ServiceBase[] services)
		{
			if (services == null || services.Length == 0)
			{
				throw new ArgumentException(Res.GetString("NoServices"));
			}
			if (Environment.OSVersion.Platform != PlatformID.Win32NT)
			{
				string @string = Res.GetString("CantRunOnWin9x");
				string string2 = Res.GetString("CantRunOnWin9xTitle");
				ServiceBase.LateBoundMessageBoxShow(@string, string2);
				return;
			}
			IntPtr intPtr = Marshal.AllocHGlobal((IntPtr)((services.Length + 1) * Marshal.SizeOf(typeof(NativeMethods.SERVICE_TABLE_ENTRY))));
			NativeMethods.SERVICE_TABLE_ENTRY[] array = new NativeMethods.SERVICE_TABLE_ENTRY[services.Length];
			bool flag = services.Length > 1;
			IntPtr intPtr2 = (IntPtr)0;
			for (int i = 0; i < services.Length; i++)
			{
				services[i].Initialize(flag);
				array[i] = services[i].GetEntry();
				intPtr2 = (IntPtr)((long)intPtr + (long)(Marshal.SizeOf(typeof(NativeMethods.SERVICE_TABLE_ENTRY)) * i));
				Marshal.StructureToPtr(array[i], intPtr2, true);
			}
			NativeMethods.SERVICE_TABLE_ENTRY service_TABLE_ENTRY = new NativeMethods.SERVICE_TABLE_ENTRY();
			service_TABLE_ENTRY.callback = null;
			service_TABLE_ENTRY.name = (IntPtr)0;
			intPtr2 = (IntPtr)((long)intPtr + (long)(Marshal.SizeOf(typeof(NativeMethods.SERVICE_TABLE_ENTRY)) * services.Length));
			Marshal.StructureToPtr(service_TABLE_ENTRY, intPtr2, true);
			bool flag2 = NativeMethods.StartServiceCtrlDispatcher(intPtr);
			foreach (ServiceBase serviceBase in services)
			{
				if (serviceBase.startFailedException != null)
				{
					serviceBase.startFailedException.Throw();
				}
			}
			string text = "";
			if (!flag2)
			{
				text = new Win32Exception().Message;
				string string3 = Res.GetString("CantStartFromCommandLine");
				if (Environment.UserInteractive)
				{
					string string4 = Res.GetString("CantStartFromCommandLineTitle");
					ServiceBase.LateBoundMessageBoxShow(string3, string4);
				}
				else
				{
					Console.WriteLine(string3);
				}
			}
			foreach (ServiceBase serviceBase2 in services)
			{
				serviceBase2.Dispose();
				if (!flag2 && serviceBase2.EventLog.Source.Length != 0)
				{
					serviceBase2.WriteEventLogEntry(Res.GetString("StartFailed", new object[] { text }), EventLogEntryType.Error);
				}
			}
		}

		/// <summary>Registers the executable for a service with the Service Control Manager (SCM).</summary>
		/// <param name="service">A <see cref="T:System.ServiceProcess.ServiceBase" /> which indicates a service to start.</param>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="service" /> is <see langword="null" />.</exception>
		// Token: 0x0600004D RID: 77 RVA: 0x00002E12 File Offset: 0x00001012
		public static void Run(ServiceBase service)
		{
			if (service == null)
			{
				throw new ArgumentException(Res.GetString("NoServices"));
			}
			ServiceBase.Run(new ServiceBase[] { service });
		}

		/// <summary>Stops the executing service.</summary>
		// Token: 0x0600004E RID: 78 RVA: 0x00002E36 File Offset: 0x00001036
		public void Stop()
		{
			this.DeferredStop();
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00002E40 File Offset: 0x00001040
		private void Initialize(bool multipleServices)
		{
			if (!this.initialized)
			{
				if (this.disposed)
				{
					throw new ObjectDisposedException(base.GetType().Name);
				}
				if (!multipleServices)
				{
					this.status.serviceType = 16;
				}
				else
				{
					this.status.serviceType = 32;
				}
				this.status.currentState = 2;
				this.status.controlsAccepted = 0;
				this.status.win32ExitCode = 0;
				this.status.serviceSpecificExitCode = 0;
				this.status.checkPoint = 0;
				this.status.waitHint = 0;
				this.mainCallback = new NativeMethods.ServiceMainCallback(this.ServiceMainCallback);
				this.commandCallback = new NativeMethods.ServiceControlCallback(this.ServiceCommandCallback);
				this.commandCallbackEx = new NativeMethods.ServiceControlCallbackEx(this.ServiceCommandCallbackEx);
				this.handleName = Marshal.StringToHGlobalUni(this.ServiceName);
				this.initialized = true;
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002F28 File Offset: 0x00001128
		private NativeMethods.SERVICE_TABLE_ENTRY GetEntry()
		{
			NativeMethods.SERVICE_TABLE_ENTRY service_TABLE_ENTRY = new NativeMethods.SERVICE_TABLE_ENTRY();
			this.nameFrozen = true;
			service_TABLE_ENTRY.callback = this.mainCallback;
			service_TABLE_ENTRY.name = this.handleName;
			return service_TABLE_ENTRY;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002F5C File Offset: 0x0000115C
		private static void LateBoundMessageBoxShow(string message, string title)
		{
			int num = 0;
			if (ServiceBase.IsRTLResources)
			{
				num |= 1572864;
			}
			Type type = Type.GetType("System.Windows.Forms.MessageBox, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089");
			Type type2 = Type.GetType("System.Windows.Forms.MessageBoxButtons, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089");
			Type type3 = Type.GetType("System.Windows.Forms.MessageBoxIcon, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089");
			Type type4 = Type.GetType("System.Windows.Forms.MessageBoxDefaultButton, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089");
			Type type5 = Type.GetType("System.Windows.Forms.MessageBoxOptions, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089");
			type.InvokeMember("Show", BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[]
			{
				message,
				title,
				Enum.ToObject(type2, 0),
				Enum.ToObject(type3, 0),
				Enum.ToObject(type4, 0),
				Enum.ToObject(type5, num)
			}, CultureInfo.InvariantCulture);
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00003003 File Offset: 0x00001203
		private static bool IsRTLResources
		{
			get
			{
				return Res.GetString("RTL") != "RTL_False";
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000301C File Offset: 0x0000121C
		private int ServiceCommandCallbackEx(int command, int eventType, IntPtr eventData, IntPtr eventContext)
		{
			int num = 0;
			if (command != 13)
			{
				if (command != 14)
				{
					this.ServiceCommandCallback(command);
				}
				else
				{
					ServiceBase.DeferredHandlerDelegateAdvancedSession deferredHandlerDelegateAdvancedSession = new ServiceBase.DeferredHandlerDelegateAdvancedSession(this.DeferredSessionChange);
					NativeMethods.WTSSESSION_NOTIFICATION wtssession_NOTIFICATION = new NativeMethods.WTSSESSION_NOTIFICATION();
					Marshal.PtrToStructure(eventData, wtssession_NOTIFICATION);
					deferredHandlerDelegateAdvancedSession.BeginInvoke(eventType, wtssession_NOTIFICATION.sessionId, null, null);
				}
			}
			else
			{
				ServiceBase.DeferredHandlerDelegateAdvanced deferredHandlerDelegateAdvanced = new ServiceBase.DeferredHandlerDelegateAdvanced(this.DeferredPowerEvent);
				deferredHandlerDelegateAdvanced.BeginInvoke(eventType, eventData, null, null);
			}
			return num;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003088 File Offset: 0x00001288
		private unsafe void ServiceCommandCallback(int command)
		{
			fixed (NativeMethods.SERVICE_STATUS* ptr = &this.status)
			{
				NativeMethods.SERVICE_STATUS* ptr2 = ptr;
				if (command == 4)
				{
					NativeMethods.SetServiceStatus(this.statusHandle, ptr2);
				}
				else if (this.status.currentState != 5 && this.status.currentState != 2 && this.status.currentState != 3 && this.status.currentState != 6)
				{
					switch (command)
					{
					case 1:
					{
						int currentState = this.status.currentState;
						if (this.status.currentState == 7 || this.status.currentState == 4)
						{
							this.status.currentState = 3;
							NativeMethods.SetServiceStatus(this.statusHandle, ptr2);
							this.status.currentState = currentState;
							ServiceBase.DeferredHandlerDelegate deferredHandlerDelegate = new ServiceBase.DeferredHandlerDelegate(this.DeferredStop);
							deferredHandlerDelegate.BeginInvoke(null, null);
							goto IL_01AB;
						}
						goto IL_01AB;
					}
					case 2:
						if (this.status.currentState == 4)
						{
							this.status.currentState = 6;
							NativeMethods.SetServiceStatus(this.statusHandle, ptr2);
							ServiceBase.DeferredHandlerDelegate deferredHandlerDelegate2 = new ServiceBase.DeferredHandlerDelegate(this.DeferredPause);
							deferredHandlerDelegate2.BeginInvoke(null, null);
							goto IL_01AB;
						}
						goto IL_01AB;
					case 3:
						if (this.status.currentState == 7)
						{
							this.status.currentState = 5;
							NativeMethods.SetServiceStatus(this.statusHandle, ptr2);
							ServiceBase.DeferredHandlerDelegate deferredHandlerDelegate3 = new ServiceBase.DeferredHandlerDelegate(this.DeferredContinue);
							deferredHandlerDelegate3.BeginInvoke(null, null);
							goto IL_01AB;
						}
						goto IL_01AB;
					case 5:
					{
						ServiceBase.DeferredHandlerDelegate deferredHandlerDelegate4 = new ServiceBase.DeferredHandlerDelegate(this.DeferredShutdown);
						deferredHandlerDelegate4.BeginInvoke(null, null);
						goto IL_01AB;
					}
					}
					ServiceBase.DeferredHandlerDelegateCommand deferredHandlerDelegateCommand = new ServiceBase.DeferredHandlerDelegateCommand(this.DeferredCustomCommand);
					deferredHandlerDelegateCommand.BeginInvoke(command, null, null);
				}
				IL_01AB:;
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003244 File Offset: 0x00001444
		private void ServiceQueuedMainCallback(object state)
		{
			string[] array = (string[])state;
			try
			{
				this.OnStart(array);
				this.WriteEventLogEntry(Res.GetString("StartSuccessful"));
				this.status.checkPoint = 0;
				this.status.waitHint = 0;
				this.status.currentState = 4;
			}
			catch (Exception ex)
			{
				this.WriteEventLogEntry(Res.GetString("StartFailed", new object[] { ex.ToString() }), EventLogEntryType.Error);
				this.status.currentState = 1;
				if (!LocalAppContextSwitches.DontThrowExceptionsOnStart)
				{
					this.startFailedException = ExceptionDispatchInfo.Capture(ex);
				}
			}
			this.startCompletedSignal.Set();
		}

		/// <summary>Registers the command handler and starts the service.</summary>
		/// <param name="argCount">The number of arguments in the argument array.</param>
		/// <param name="argPointer">An <see cref="T:System.IntPtr" /> structure that points to an array of arguments.</param>
		// Token: 0x06000056 RID: 86 RVA: 0x000032F4 File Offset: 0x000014F4
		[ComVisible(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public unsafe void ServiceMainCallback(int argCount, IntPtr argPointer)
		{
			fixed (NativeMethods.SERVICE_STATUS* ptr = &this.status)
			{
				NativeMethods.SERVICE_STATUS* ptr2 = ptr;
				string[] array = null;
				if (argCount > 0)
				{
					char** ptr3 = (char**)argPointer.ToPointer();
					array = new string[argCount - 1];
					for (int i = 0; i < array.Length; i++)
					{
						ptr3 += sizeof(char*) / sizeof(char*);
						array[i] = Marshal.PtrToStringUni((IntPtr)(*(IntPtr*)ptr3));
					}
				}
				if (!this.initialized)
				{
					this.isServiceHosted = true;
					this.Initialize(true);
				}
				if (Environment.OSVersion.Version.Major >= 5)
				{
					this.statusHandle = NativeMethods.RegisterServiceCtrlHandlerEx(this.ServiceName, this.commandCallbackEx, (IntPtr)0);
				}
				else
				{
					this.statusHandle = NativeMethods.RegisterServiceCtrlHandler(this.ServiceName, this.commandCallback);
				}
				this.nameFrozen = true;
				if (this.statusHandle == (IntPtr)0)
				{
					string message = new Win32Exception().Message;
					this.WriteEventLogEntry(Res.GetString("StartFailed", new object[] { message }), EventLogEntryType.Error);
				}
				this.status.controlsAccepted = this.acceptedCommands;
				this.commandPropsFrozen = true;
				if ((this.status.controlsAccepted & 1) != 0)
				{
					this.status.controlsAccepted = this.status.controlsAccepted | 4;
				}
				if (Environment.OSVersion.Version.Major < 5)
				{
					this.status.controlsAccepted = this.status.controlsAccepted & -65;
				}
				this.status.currentState = 2;
				if (!NativeMethods.SetServiceStatus(this.statusHandle, ptr2))
				{
					return;
				}
				this.startCompletedSignal = new ManualResetEvent(false);
				this.startFailedException = null;
				ThreadPool.QueueUserWorkItem(new WaitCallback(this.ServiceQueuedMainCallback), array);
				this.startCompletedSignal.WaitOne();
				if (this.startFailedException != null && this.status.win32ExitCode == 0)
				{
					this.status.win32ExitCode = 1064;
				}
				if (!NativeMethods.SetServiceStatus(this.statusHandle, ptr2))
				{
					this.WriteEventLogEntry(Res.GetString("StartFailed", new object[] { new Win32Exception().Message }), EventLogEntryType.Error);
					this.status.currentState = 1;
					NativeMethods.SetServiceStatus(this.statusHandle, ptr2);
				}
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00003518 File Offset: 0x00001718
		private void WriteEventLogEntry(string message)
		{
			try
			{
				if (this.AutoLog)
				{
					this.EventLog.WriteEntry(message);
				}
			}
			catch (StackOverflowException)
			{
				throw;
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (ThreadAbortException)
			{
				throw;
			}
			catch
			{
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x0000357C File Offset: 0x0000177C
		private void WriteEventLogEntry(string message, EventLogEntryType errorType)
		{
			try
			{
				if (this.AutoLog)
				{
					this.EventLog.WriteEntry(message, errorType);
				}
			}
			catch (StackOverflowException)
			{
				throw;
			}
			catch (OutOfMemoryException)
			{
				throw;
			}
			catch (ThreadAbortException)
			{
				throw;
			}
			catch
			{
			}
		}

		// Token: 0x04000159 RID: 345
		private NativeMethods.SERVICE_STATUS status;

		// Token: 0x0400015A RID: 346
		private IntPtr statusHandle;

		// Token: 0x0400015B RID: 347
		private NativeMethods.ServiceControlCallback commandCallback;

		// Token: 0x0400015C RID: 348
		private NativeMethods.ServiceControlCallbackEx commandCallbackEx;

		// Token: 0x0400015D RID: 349
		private NativeMethods.ServiceMainCallback mainCallback;

		// Token: 0x0400015E RID: 350
		private IntPtr handleName;

		// Token: 0x0400015F RID: 351
		private ManualResetEvent startCompletedSignal;

		// Token: 0x04000160 RID: 352
		private ExceptionDispatchInfo startFailedException;

		// Token: 0x04000161 RID: 353
		private int acceptedCommands;

		// Token: 0x04000162 RID: 354
		private bool autoLog;

		// Token: 0x04000163 RID: 355
		private string serviceName;

		// Token: 0x04000164 RID: 356
		private EventLog eventLog;

		// Token: 0x04000165 RID: 357
		private bool nameFrozen;

		// Token: 0x04000166 RID: 358
		private bool commandPropsFrozen;

		// Token: 0x04000167 RID: 359
		private bool disposed;

		// Token: 0x04000168 RID: 360
		private bool initialized;

		// Token: 0x04000169 RID: 361
		private bool isServiceHosted;

		/// <summary>Indicates the maximum size for a service name.</summary>
		// Token: 0x0400016A RID: 362
		public const int MaxNameLength = 80;

		// Token: 0x02000038 RID: 56
		// (Invoke) Token: 0x06000123 RID: 291
		private delegate void DeferredHandlerDelegate();

		// Token: 0x02000039 RID: 57
		// (Invoke) Token: 0x06000127 RID: 295
		private delegate void DeferredHandlerDelegateCommand(int command);

		// Token: 0x0200003A RID: 58
		// (Invoke) Token: 0x0600012B RID: 299
		private delegate void DeferredHandlerDelegateAdvanced(int eventType, IntPtr eventData);

		// Token: 0x0200003B RID: 59
		// (Invoke) Token: 0x0600012F RID: 303
		private delegate void DeferredHandlerDelegateAdvancedSession(int eventType, int sessionId);
	}
}
