using System;
using System.ComponentModel;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Configures the ASP.NET process model settings on an Internet Information Services (IIS) Web server. This class cannot be inherited.</summary>
	// Token: 0x0200072E RID: 1838
	public sealed class ProcessModelSection : ConfigurationSection
	{
		// Token: 0x06005868 RID: 22632 RVA: 0x00135758 File Offset: 0x00133958
		static ProcessModelSection()
		{
			ProcessModelSection._properties.Add(ProcessModelSection._propEnable);
			ProcessModelSection._properties.Add(ProcessModelSection._propTimeout);
			ProcessModelSection._properties.Add(ProcessModelSection._propIdleTimeout);
			ProcessModelSection._properties.Add(ProcessModelSection._propShutdownTimeout);
			ProcessModelSection._properties.Add(ProcessModelSection._propRequestLimit);
			ProcessModelSection._properties.Add(ProcessModelSection._propRequestQueueLimit);
			ProcessModelSection._properties.Add(ProcessModelSection._propRestartQueueLimit);
			ProcessModelSection._properties.Add(ProcessModelSection._propMemoryLimit);
			ProcessModelSection._properties.Add(ProcessModelSection._propWebGarden);
			ProcessModelSection._properties.Add(ProcessModelSection._propCpuMask);
			ProcessModelSection._properties.Add(ProcessModelSection._propUserName);
			ProcessModelSection._properties.Add(ProcessModelSection._propPassword);
			ProcessModelSection._properties.Add(ProcessModelSection._propLogLevel);
			ProcessModelSection._properties.Add(ProcessModelSection._propClientConnectedCheck);
			ProcessModelSection._properties.Add(ProcessModelSection._propComAuthenticationLevel);
			ProcessModelSection._properties.Add(ProcessModelSection._propComImpersonationLevel);
			ProcessModelSection._properties.Add(ProcessModelSection._propResponseDeadlockInterval);
			ProcessModelSection._properties.Add(ProcessModelSection._propResponseRestartDeadlockInterval);
			ProcessModelSection._properties.Add(ProcessModelSection._propAutoConfig);
			ProcessModelSection._properties.Add(ProcessModelSection._propMaxWorkerThreads);
			ProcessModelSection._properties.Add(ProcessModelSection._propMaxIOThreads);
			ProcessModelSection._properties.Add(ProcessModelSection._propMinWorkerThreads);
			ProcessModelSection._properties.Add(ProcessModelSection._propMinIOThreads);
			ProcessModelSection._properties.Add(ProcessModelSection._propServerErrorMessageFile);
			ProcessModelSection._properties.Add(ProcessModelSection._propPingFrequency);
			ProcessModelSection._properties.Add(ProcessModelSection._propPingTimeout);
			ProcessModelSection._properties.Add(ProcessModelSection._propMaxAppDomains);
			ProcessModelSection.cpuCount = SystemInfo.GetNumProcessCPUs();
		}

		// Token: 0x1700198B RID: 6539
		// (get) Token: 0x0600586A RID: 22634 RVA: 0x00135D79 File Offset: 0x00133F79
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProcessModelSection._properties;
			}
		}

		/// <summary>Gets or sets a value indicating whether the process model is enabled.</summary>
		/// <returns>
		///     <see langword="true" /> if the process model is enabled; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x1700198C RID: 6540
		// (get) Token: 0x0600586B RID: 22635 RVA: 0x00135D80 File Offset: 0x00133F80
		// (set) Token: 0x0600586C RID: 22636 RVA: 0x00135D92 File Offset: 0x00133F92
		[ConfigurationProperty("enable", DefaultValue = true)]
		public bool Enable
		{
			get
			{
				return (bool)base[ProcessModelSection._propEnable];
			}
			set
			{
				base[ProcessModelSection._propEnable] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the number of minutes until ASP.NET launches a new worker process.</summary>
		/// <returns>The <see cref="T:System.TimeSpan" /> defining the interval. The default is Infinite.</returns>
		// Token: 0x1700198D RID: 6541
		// (get) Token: 0x0600586D RID: 22637 RVA: 0x00135DA5 File Offset: 0x00133FA5
		// (set) Token: 0x0600586E RID: 22638 RVA: 0x00135DB7 File Offset: 0x00133FB7
		[ConfigurationProperty("timeout", DefaultValue = "10675199.02:48:05.4775807")]
		[TypeConverter(typeof(InfiniteTimeSpanConverter))]
		public TimeSpan Timeout
		{
			get
			{
				return (TimeSpan)base[ProcessModelSection._propTimeout];
			}
			set
			{
				base[ProcessModelSection._propTimeout] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the period of inactivity after which ASP.NET automatically ends the worker process.</summary>
		/// <returns>A <see cref="T:System.TimeSpan" /> value indicating the idle time. The default value is Infinite, which corresponds to <see cref="F:System.TimeSpan.MaxValue" />. </returns>
		// Token: 0x1700198E RID: 6542
		// (get) Token: 0x0600586F RID: 22639 RVA: 0x00135DCA File Offset: 0x00133FCA
		// (set) Token: 0x06005870 RID: 22640 RVA: 0x00135DDC File Offset: 0x00133FDC
		[ConfigurationProperty("idleTimeout", DefaultValue = "10675199.02:48:05.4775807")]
		[TypeConverter(typeof(InfiniteTimeSpanConverter))]
		public TimeSpan IdleTimeout
		{
			get
			{
				return (TimeSpan)base[ProcessModelSection._propIdleTimeout];
			}
			set
			{
				base[ProcessModelSection._propIdleTimeout] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the time allowed for the worker process to shut down. </summary>
		/// <returns>The <see cref="T:System.TimeSpan" /> defining the interval. The default is 5 seconds.</returns>
		// Token: 0x1700198F RID: 6543
		// (get) Token: 0x06005871 RID: 22641 RVA: 0x00135DEF File Offset: 0x00133FEF
		// (set) Token: 0x06005872 RID: 22642 RVA: 0x00135E01 File Offset: 0x00134001
		[ConfigurationProperty("shutdownTimeout", DefaultValue = "00:00:05")]
		[TypeConverter(typeof(InfiniteTimeSpanConverter))]
		[TimeSpanValidator(MinValueString = "00:00:00", MaxValueString = "10675199.02:48:05.4775807")]
		public TimeSpan ShutdownTimeout
		{
			get
			{
				return (TimeSpan)base[ProcessModelSection._propShutdownTimeout];
			}
			set
			{
				base[ProcessModelSection._propShutdownTimeout] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the number of requests allowed before a worker process is recycled.</summary>
		/// <returns>The number of allowed requests. The default is Infinite.</returns>
		// Token: 0x17001990 RID: 6544
		// (get) Token: 0x06005873 RID: 22643 RVA: 0x00135E14 File Offset: 0x00134014
		// (set) Token: 0x06005874 RID: 22644 RVA: 0x00135E26 File Offset: 0x00134026
		[ConfigurationProperty("requestLimit", DefaultValue = 2147483647)]
		[TypeConverter(typeof(InfiniteIntConverter))]
		[IntegerValidator(MinValue = 0)]
		public int RequestLimit
		{
			get
			{
				return (int)base[ProcessModelSection._propRequestLimit];
			}
			set
			{
				base[ProcessModelSection._propRequestLimit] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the number of requests allowed in the queue.</summary>
		/// <returns>The number of requests allowed to be queued. The default is 5000.</returns>
		// Token: 0x17001991 RID: 6545
		// (get) Token: 0x06005875 RID: 22645 RVA: 0x00135E39 File Offset: 0x00134039
		// (set) Token: 0x06005876 RID: 22646 RVA: 0x00135E4B File Offset: 0x0013404B
		[ConfigurationProperty("requestQueueLimit", DefaultValue = 5000)]
		[TypeConverter(typeof(InfiniteIntConverter))]
		[IntegerValidator(MinValue = 0)]
		public int RequestQueueLimit
		{
			get
			{
				return (int)base[ProcessModelSection._propRequestQueueLimit];
			}
			set
			{
				base[ProcessModelSection._propRequestQueueLimit] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the maximum number of requests queued by the ISAPI while waiting for a new worker process to start handling the requests.</summary>
		/// <returns>The number of requests queued. The default is 10. </returns>
		// Token: 0x17001992 RID: 6546
		// (get) Token: 0x06005877 RID: 22647 RVA: 0x00135E5E File Offset: 0x0013405E
		// (set) Token: 0x06005878 RID: 22648 RVA: 0x00135E70 File Offset: 0x00134070
		[ConfigurationProperty("restartQueueLimit", DefaultValue = 10)]
		[TypeConverter(typeof(InfiniteIntConverter))]
		[IntegerValidator(MinValue = 0)]
		public int RestartQueueLimit
		{
			get
			{
				return (int)base[ProcessModelSection._propRestartQueueLimit];
			}
			set
			{
				base[ProcessModelSection._propRestartQueueLimit] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the maximum allowed memory size.</summary>
		/// <returns>The percentage of the total system memory. The default is 60 percent. </returns>
		// Token: 0x17001993 RID: 6547
		// (get) Token: 0x06005879 RID: 22649 RVA: 0x00135E83 File Offset: 0x00134083
		// (set) Token: 0x0600587A RID: 22650 RVA: 0x00135E95 File Offset: 0x00134095
		[ConfigurationProperty("memoryLimit", DefaultValue = 60)]
		public int MemoryLimit
		{
			get
			{
				return (int)base[ProcessModelSection._propMemoryLimit];
			}
			set
			{
				base[ProcessModelSection._propMemoryLimit] = value;
			}
		}

		/// <summary>Gets or sets a value enabling the available CPUs to run the worker processes.</summary>
		/// <returns>
		///     <see langword="true" />, if <see cref="P:System.Web.Configuration.ProcessModelSection.CpuMask" /> is used to map the worker processes to the number of eligible CPUs; <see langword="false" /> if <see cref="P:System.Web.Configuration.ProcessModelSection.CpuMask" /> is ignored.</returns>
		// Token: 0x17001994 RID: 6548
		// (get) Token: 0x0600587B RID: 22651 RVA: 0x00135EA8 File Offset: 0x001340A8
		// (set) Token: 0x0600587C RID: 22652 RVA: 0x00135EBA File Offset: 0x001340BA
		[ConfigurationProperty("webGarden", DefaultValue = false)]
		public bool WebGarden
		{
			get
			{
				return (bool)base[ProcessModelSection._propWebGarden];
			}
			set
			{
				base[ProcessModelSection._propWebGarden] = value;
			}
		}

		/// <summary>Gets or sets a value indicating which processors on a multiprocessor server are eligible to run ASP.NET processes. </summary>
		/// <returns>The number representing the bit pattern to apply. The default value is 0xFFFFFFFF.</returns>
		// Token: 0x17001995 RID: 6549
		// (get) Token: 0x0600587D RID: 22653 RVA: 0x00135ECD File Offset: 0x001340CD
		// (set) Token: 0x0600587E RID: 22654 RVA: 0x00135EE6 File Offset: 0x001340E6
		[ConfigurationProperty("cpuMask", DefaultValue = "0xffffffff")]
		public int CpuMask
		{
			get
			{
				return Convert.ToInt32((string)base[ProcessModelSection._propCpuMask], 16);
			}
			set
			{
				base[ProcessModelSection._propCpuMask] = "0x" + Convert.ToString(value, 16);
			}
		}

		/// <summary>Gets or sets a value indicating the user name for a Windows identity.</summary>
		/// <returns>The user name. The default value is Machine. </returns>
		// Token: 0x17001996 RID: 6550
		// (get) Token: 0x0600587F RID: 22655 RVA: 0x00135F05 File Offset: 0x00134105
		// (set) Token: 0x06005880 RID: 22656 RVA: 0x00135F17 File Offset: 0x00134117
		[ConfigurationProperty("userName", DefaultValue = "machine")]
		public string UserName
		{
			get
			{
				return (string)base[ProcessModelSection._propUserName];
			}
			set
			{
				base[ProcessModelSection._propUserName] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the password to use for the Windows identity.</summary>
		/// <returns>The password to use. The default value is AutoGenerate.</returns>
		// Token: 0x17001997 RID: 6551
		// (get) Token: 0x06005881 RID: 22657 RVA: 0x00135F25 File Offset: 0x00134125
		// (set) Token: 0x06005882 RID: 22658 RVA: 0x00135F37 File Offset: 0x00134137
		[ConfigurationProperty("password", DefaultValue = "AutoGenerate")]
		public string Password
		{
			get
			{
				return (string)base[ProcessModelSection._propPassword];
			}
			set
			{
				base[ProcessModelSection._propPassword] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the event types to be logged to the event log.</summary>
		/// <returns>One of the <see cref="T:System.Web.Configuration.ProcessModelLogLevel" /> values. The default value is <see cref="F:System.Web.Configuration.ProcessModelLogLevel.Errors" />. </returns>
		// Token: 0x17001998 RID: 6552
		// (get) Token: 0x06005883 RID: 22659 RVA: 0x00135F45 File Offset: 0x00134145
		// (set) Token: 0x06005884 RID: 22660 RVA: 0x00135F57 File Offset: 0x00134157
		[ConfigurationProperty("logLevel", DefaultValue = ProcessModelLogLevel.Errors)]
		public ProcessModelLogLevel LogLevel
		{
			get
			{
				return (ProcessModelLogLevel)base[ProcessModelSection._propLogLevel];
			}
			set
			{
				base[ProcessModelSection._propLogLevel] = value;
			}
		}

		/// <summary>Gets or sets a value indicating how long a request is left in the queue. </summary>
		/// <returns>A <see cref="T:System.TimeSpan" /> value indicating the queuing time. The default value is 5 seconds.</returns>
		// Token: 0x17001999 RID: 6553
		// (get) Token: 0x06005885 RID: 22661 RVA: 0x00135F6A File Offset: 0x0013416A
		// (set) Token: 0x06005886 RID: 22662 RVA: 0x00135F7C File Offset: 0x0013417C
		[ConfigurationProperty("clientConnectedCheck", DefaultValue = "00:00:05")]
		[TypeConverter(typeof(InfiniteTimeSpanConverter))]
		public TimeSpan ClientConnectedCheck
		{
			get
			{
				return (TimeSpan)base[ProcessModelSection._propClientConnectedCheck];
			}
			set
			{
				base[ProcessModelSection._propClientConnectedCheck] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the level of authentication for DCOM security.</summary>
		/// <returns>One of the <see cref="T:System.Web.Configuration.ProcessModelComAuthenticationLevel" /> values. The default value is <see cref="F:System.Web.Configuration.ProcessModelComAuthenticationLevel.Connect" />.</returns>
		// Token: 0x1700199A RID: 6554
		// (get) Token: 0x06005887 RID: 22663 RVA: 0x00135F8F File Offset: 0x0013418F
		// (set) Token: 0x06005888 RID: 22664 RVA: 0x00135FA1 File Offset: 0x001341A1
		[ConfigurationProperty("comAuthenticationLevel", DefaultValue = ProcessModelComAuthenticationLevel.Connect)]
		public ProcessModelComAuthenticationLevel ComAuthenticationLevel
		{
			get
			{
				return (ProcessModelComAuthenticationLevel)base[ProcessModelSection._propComAuthenticationLevel];
			}
			set
			{
				base[ProcessModelSection._propComAuthenticationLevel] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the level of authentication for COM security.</summary>
		/// <returns>One of the <see cref="T:System.Web.Configuration.ProcessModelComImpersonationLevel" /> values. The default value is <see cref="F:System.Web.Configuration.ProcessModelComImpersonationLevel.Impersonate" />. </returns>
		// Token: 0x1700199B RID: 6555
		// (get) Token: 0x06005889 RID: 22665 RVA: 0x00135FB4 File Offset: 0x001341B4
		// (set) Token: 0x0600588A RID: 22666 RVA: 0x00135FC6 File Offset: 0x001341C6
		[ConfigurationProperty("comImpersonationLevel", DefaultValue = ProcessModelComImpersonationLevel.Impersonate)]
		public ProcessModelComImpersonationLevel ComImpersonationLevel
		{
			get
			{
				return (ProcessModelComImpersonationLevel)base[ProcessModelSection._propComImpersonationLevel];
			}
			set
			{
				base[ProcessModelSection._propComImpersonationLevel] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the time interval for the worker process to respond.</summary>
		/// <returns>The <see cref="T:System.TimeSpan" /> defining the interval. The default is 3 minutes.</returns>
		// Token: 0x1700199C RID: 6556
		// (get) Token: 0x0600588B RID: 22667 RVA: 0x00135FD9 File Offset: 0x001341D9
		// (set) Token: 0x0600588C RID: 22668 RVA: 0x00135FEB File Offset: 0x001341EB
		[ConfigurationProperty("responseDeadlockInterval", DefaultValue = "00:03:00")]
		[TypeConverter(typeof(InfiniteTimeSpanConverter))]
		[TimeSpanValidator(MinValueString = "00:00:00", MaxValueString = "10675199.02:48:05.4775807")]
		public TimeSpan ResponseDeadlockInterval
		{
			get
			{
				return (TimeSpan)base[ProcessModelSection._propResponseDeadlockInterval];
			}
			set
			{
				base[ProcessModelSection._propResponseDeadlockInterval] = value;
			}
		}

		/// <summary>No longer used.</summary>
		/// <returns>Not applicable.</returns>
		// Token: 0x1700199D RID: 6557
		// (get) Token: 0x0600588D RID: 22669 RVA: 0x00135FFE File Offset: 0x001341FE
		// (set) Token: 0x0600588E RID: 22670 RVA: 0x00136010 File Offset: 0x00134210
		[ConfigurationProperty("responseRestartDeadlockInterval", DefaultValue = "00:03:00")]
		[TypeConverter(typeof(InfiniteTimeSpanConverter))]
		public TimeSpan ResponseRestartDeadlockInterval
		{
			get
			{
				return (TimeSpan)base[ProcessModelSection._propResponseRestartDeadlockInterval];
			}
			set
			{
				base[ProcessModelSection._propResponseRestartDeadlockInterval] = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether ASP.NET performance settings are automatically configured for ASP.NET applications. </summary>
		/// <returns>
		///     <see langword="true" /> if performance settings are automatically configured for ASP.NET applications; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		// Token: 0x1700199E RID: 6558
		// (get) Token: 0x0600588F RID: 22671 RVA: 0x00136023 File Offset: 0x00134223
		// (set) Token: 0x06005890 RID: 22672 RVA: 0x00136035 File Offset: 0x00134235
		[ConfigurationProperty("autoConfig", DefaultValue = false)]
		public bool AutoConfig
		{
			get
			{
				return (bool)base[ProcessModelSection._propAutoConfig];
			}
			set
			{
				base[ProcessModelSection._propAutoConfig] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the maximum amount of worker threads per CPU in the CLR thread pool. </summary>
		/// <returns>The maximum number of threads. The default is 20.</returns>
		// Token: 0x1700199F RID: 6559
		// (get) Token: 0x06005891 RID: 22673 RVA: 0x00136048 File Offset: 0x00134248
		// (set) Token: 0x06005892 RID: 22674 RVA: 0x0013605A File Offset: 0x0013425A
		[ConfigurationProperty("maxWorkerThreads", DefaultValue = 20)]
		[IntegerValidator(MinValue = 1, MaxValue = 2147483646)]
		public int MaxWorkerThreads
		{
			get
			{
				return (int)base[ProcessModelSection._propMaxWorkerThreads];
			}
			set
			{
				base[ProcessModelSection._propMaxWorkerThreads] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the maximum number of I/O threads per CPU in the CLR thread pool. </summary>
		/// <returns>The maximum number of threads. The default is 20.</returns>
		// Token: 0x170019A0 RID: 6560
		// (get) Token: 0x06005893 RID: 22675 RVA: 0x0013606D File Offset: 0x0013426D
		// (set) Token: 0x06005894 RID: 22676 RVA: 0x0013607F File Offset: 0x0013427F
		[ConfigurationProperty("maxIoThreads", DefaultValue = 20)]
		[IntegerValidator(MinValue = 1, MaxValue = 2147483646)]
		public int MaxIOThreads
		{
			get
			{
				return (int)base[ProcessModelSection._propMaxIOThreads];
			}
			set
			{
				base[ProcessModelSection._propMaxIOThreads] = value;
			}
		}

		/// <summary>Gets or sets the minimum number of worker threads per CPU in the CLR thread pool.</summary>
		/// <returns>The minimum number of worker threads per CPU in the CLR thread pool</returns>
		// Token: 0x170019A1 RID: 6561
		// (get) Token: 0x06005895 RID: 22677 RVA: 0x00136092 File Offset: 0x00134292
		// (set) Token: 0x06005896 RID: 22678 RVA: 0x001360A4 File Offset: 0x001342A4
		[ConfigurationProperty("minWorkerThreads", DefaultValue = 1)]
		[IntegerValidator(MinValue = 1, MaxValue = 2147483646)]
		public int MinWorkerThreads
		{
			get
			{
				return (int)base[ProcessModelSection._propMinWorkerThreads];
			}
			set
			{
				base[ProcessModelSection._propMinWorkerThreads] = value;
			}
		}

		/// <summary>Gets or sets the minimum number of I/O threads per CPU in the CLR thread pool.</summary>
		/// <returns>The minimum number of I/O threads per CPU in the CLR thread pool.</returns>
		// Token: 0x170019A2 RID: 6562
		// (get) Token: 0x06005897 RID: 22679 RVA: 0x001360B7 File Offset: 0x001342B7
		// (set) Token: 0x06005898 RID: 22680 RVA: 0x001360C9 File Offset: 0x001342C9
		[ConfigurationProperty("minIoThreads", DefaultValue = 1)]
		[IntegerValidator(MinValue = 1, MaxValue = 2147483646)]
		public int MinIOThreads
		{
			get
			{
				return (int)base[ProcessModelSection._propMinIOThreads];
			}
			set
			{
				base[ProcessModelSection._propMinIOThreads] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the file whose content must be used when a fatal error occurs.</summary>
		/// <returns>The path of the file used when a fatal error occurs.</returns>
		// Token: 0x170019A3 RID: 6563
		// (get) Token: 0x06005899 RID: 22681 RVA: 0x001360DC File Offset: 0x001342DC
		// (set) Token: 0x0600589A RID: 22682 RVA: 0x001360EE File Offset: 0x001342EE
		[ConfigurationProperty("serverErrorMessageFile", DefaultValue = "")]
		public string ServerErrorMessageFile
		{
			get
			{
				return (string)base[ProcessModelSection._propServerErrorMessageFile];
			}
			set
			{
				base[ProcessModelSection._propServerErrorMessageFile] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the time interval at which the ISAPI extension pings the worker process to determine whether it is running.</summary>
		/// <returns>The <see cref="T:System.TimeSpan" /> defining the time interval. The default is 30 seconds.</returns>
		// Token: 0x170019A4 RID: 6564
		// (get) Token: 0x0600589B RID: 22683 RVA: 0x001360FC File Offset: 0x001342FC
		// (set) Token: 0x0600589C RID: 22684 RVA: 0x0013610E File Offset: 0x0013430E
		[ConfigurationProperty("pingFrequency", DefaultValue = "10675199.02:48:05.4775807")]
		[TypeConverter(typeof(InfiniteTimeSpanConverter))]
		public TimeSpan PingFrequency
		{
			get
			{
				return (TimeSpan)base[ProcessModelSection._propPingFrequency];
			}
			set
			{
				base[ProcessModelSection._propPingFrequency] = value;
			}
		}

		/// <summary>Gets or sets a value indicating the time interval after which a non-responsive worker process is restarted.</summary>
		/// <returns>The <see cref="T:System.TimeSpan" /> defining the time interval. The default is 5 seconds.</returns>
		// Token: 0x170019A5 RID: 6565
		// (get) Token: 0x0600589D RID: 22685 RVA: 0x00136121 File Offset: 0x00134321
		// (set) Token: 0x0600589E RID: 22686 RVA: 0x00136133 File Offset: 0x00134333
		[ConfigurationProperty("pingTimeout", DefaultValue = "10675199.02:48:05.4775807")]
		[TypeConverter(typeof(InfiniteTimeSpanConverter))]
		public TimeSpan PingTimeout
		{
			get
			{
				return (TimeSpan)base[ProcessModelSection._propPingTimeout];
			}
			set
			{
				base[ProcessModelSection._propPingTimeout] = value;
			}
		}

		/// <summary>Gets or sets the maximum allowed number of application domains in one process.</summary>
		/// <returns>The maximum allowed number of application domains in one process.</returns>
		// Token: 0x170019A6 RID: 6566
		// (get) Token: 0x0600589F RID: 22687 RVA: 0x00136146 File Offset: 0x00134346
		// (set) Token: 0x060058A0 RID: 22688 RVA: 0x00136158 File Offset: 0x00134358
		[ConfigurationProperty("maxAppDomains", DefaultValue = 2000)]
		[IntegerValidator(MinValue = 1, MaxValue = 2147483646)]
		public int MaxAppDomains
		{
			get
			{
				return (int)base[ProcessModelSection._propMaxAppDomains];
			}
			set
			{
				base[ProcessModelSection._propMaxAppDomains] = value;
			}
		}

		// Token: 0x170019A7 RID: 6567
		// (get) Token: 0x060058A1 RID: 22689 RVA: 0x0013616B File Offset: 0x0013436B
		internal int CpuCount
		{
			get
			{
				return ProcessModelSection.cpuCount;
			}
		}

		// Token: 0x170019A8 RID: 6568
		// (get) Token: 0x060058A2 RID: 22690 RVA: 0x00136172 File Offset: 0x00134372
		internal int DefaultMaxWorkerThreadsForAutoConfig
		{
			get
			{
				return 100 * ProcessModelSection.cpuCount;
			}
		}

		// Token: 0x170019A9 RID: 6569
		// (get) Token: 0x060058A3 RID: 22691 RVA: 0x00136172 File Offset: 0x00134372
		internal int DefaultMaxIoThreadsForAutoConfig
		{
			get
			{
				return 100 * ProcessModelSection.cpuCount;
			}
		}

		// Token: 0x170019AA RID: 6570
		// (get) Token: 0x060058A4 RID: 22692 RVA: 0x0013617C File Offset: 0x0013437C
		internal int MaxWorkerThreadsTimesCpuCount
		{
			get
			{
				return this.MaxWorkerThreads * ProcessModelSection.cpuCount;
			}
		}

		// Token: 0x170019AB RID: 6571
		// (get) Token: 0x060058A5 RID: 22693 RVA: 0x0013618A File Offset: 0x0013438A
		internal int MaxIoThreadsTimesCpuCount
		{
			get
			{
				return this.MaxIOThreads * ProcessModelSection.cpuCount;
			}
		}

		// Token: 0x170019AC RID: 6572
		// (get) Token: 0x060058A6 RID: 22694 RVA: 0x00136198 File Offset: 0x00134398
		internal int MinWorkerThreadsTimesCpuCount
		{
			get
			{
				return this.MinWorkerThreads * ProcessModelSection.cpuCount;
			}
		}

		// Token: 0x170019AD RID: 6573
		// (get) Token: 0x060058A7 RID: 22695 RVA: 0x001361A6 File Offset: 0x001343A6
		internal int MinIoThreadsTimesCpuCount
		{
			get
			{
				return this.MinIOThreads * ProcessModelSection.cpuCount;
			}
		}

		// Token: 0x170019AE RID: 6574
		// (get) Token: 0x060058A8 RID: 22696 RVA: 0x001361B4 File Offset: 0x001343B4
		protected override ConfigurationElementProperty ElementProperty
		{
			get
			{
				return ProcessModelSection.s_elemProperty;
			}
		}

		// Token: 0x060058A9 RID: 22697 RVA: 0x001361BC File Offset: 0x001343BC
		private static void Validate(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			ProcessModelSection processModelSection = (ProcessModelSection)value;
			int num = -1;
			try
			{
				num = processModelSection.CpuMask;
			}
			catch
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_non_zero_hexadecimal_attribute", new object[] { "cpuMask" }), processModelSection.ElementInformation.Properties["cpuMask"].Source, processModelSection.ElementInformation.Properties["cpuMask"].LineNumber);
			}
			if (num == 0)
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_non_zero_hexadecimal_attribute", new object[] { "cpuMask" }), processModelSection.ElementInformation.Properties["cpuMask"].Source, processModelSection.ElementInformation.Properties["cpuMask"].LineNumber);
			}
		}

		// Token: 0x04002F06 RID: 12038
		private const int DefaultMaxThreadsPerCPU = 100;

		// Token: 0x04002F07 RID: 12039
		private static readonly ConfigurationElementProperty s_elemProperty = new ConfigurationElementProperty(new CallbackValidator(typeof(ProcessModelSection), new ValidatorCallback(ProcessModelSection.Validate)));

		// Token: 0x04002F08 RID: 12040
		internal static TimeSpan DefaultClientConnectedCheck = new TimeSpan(0, 0, 5);

		// Token: 0x04002F09 RID: 12041
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002F0A RID: 12042
		private static readonly ConfigurationProperty _propEnable = new ConfigurationProperty("enable", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002F0B RID: 12043
		private static readonly ConfigurationProperty _propTimeout = new ConfigurationProperty("timeout", typeof(TimeSpan), TimeSpan.MaxValue, StdValidatorsAndConverters.InfiniteTimeSpanConverter, null, ConfigurationPropertyOptions.None);

		// Token: 0x04002F0C RID: 12044
		private static readonly ConfigurationProperty _propIdleTimeout = new ConfigurationProperty("idleTimeout", typeof(TimeSpan), TimeSpan.MaxValue, StdValidatorsAndConverters.InfiniteTimeSpanConverter, null, ConfigurationPropertyOptions.None);

		// Token: 0x04002F0D RID: 12045
		private static readonly ConfigurationProperty _propShutdownTimeout = new ConfigurationProperty("shutdownTimeout", typeof(TimeSpan), TimeSpan.FromSeconds(5.0), StdValidatorsAndConverters.InfiniteTimeSpanConverter, StdValidatorsAndConverters.PositiveTimeSpanValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002F0E RID: 12046
		private static readonly ConfigurationProperty _propRequestLimit = new ConfigurationProperty("requestLimit", typeof(int), int.MaxValue, new InfiniteIntConverter(), StdValidatorsAndConverters.PositiveIntegerValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002F0F RID: 12047
		private static readonly ConfigurationProperty _propRequestQueueLimit = new ConfigurationProperty("requestQueueLimit", typeof(int), 5000, new InfiniteIntConverter(), StdValidatorsAndConverters.PositiveIntegerValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002F10 RID: 12048
		private static readonly ConfigurationProperty _propRestartQueueLimit = new ConfigurationProperty("restartQueueLimit", typeof(int), 10, new InfiniteIntConverter(), StdValidatorsAndConverters.PositiveIntegerValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002F11 RID: 12049
		private static readonly ConfigurationProperty _propMemoryLimit = new ConfigurationProperty("memoryLimit", typeof(int), 60, ConfigurationPropertyOptions.None);

		// Token: 0x04002F12 RID: 12050
		private static readonly ConfigurationProperty _propWebGarden = new ConfigurationProperty("webGarden", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002F13 RID: 12051
		private static readonly ConfigurationProperty _propCpuMask = new ConfigurationProperty("cpuMask", typeof(string), "0xffffffff", ConfigurationPropertyOptions.None);

		// Token: 0x04002F14 RID: 12052
		private static readonly ConfigurationProperty _propUserName = new ConfigurationProperty("userName", typeof(string), "machine", ConfigurationPropertyOptions.None);

		// Token: 0x04002F15 RID: 12053
		private static readonly ConfigurationProperty _propPassword = new ConfigurationProperty("password", typeof(string), "AutoGenerate", ConfigurationPropertyOptions.None);

		// Token: 0x04002F16 RID: 12054
		private static readonly ConfigurationProperty _propLogLevel = new ConfigurationProperty("logLevel", typeof(ProcessModelLogLevel), ProcessModelLogLevel.Errors, ConfigurationPropertyOptions.None);

		// Token: 0x04002F17 RID: 12055
		private static readonly ConfigurationProperty _propClientConnectedCheck = new ConfigurationProperty("clientConnectedCheck", typeof(TimeSpan), ProcessModelSection.DefaultClientConnectedCheck, StdValidatorsAndConverters.InfiniteTimeSpanConverter, null, ConfigurationPropertyOptions.None);

		// Token: 0x04002F18 RID: 12056
		private static readonly ConfigurationProperty _propComAuthenticationLevel = new ConfigurationProperty("comAuthenticationLevel", typeof(ProcessModelComAuthenticationLevel), ProcessModelComAuthenticationLevel.Connect, ConfigurationPropertyOptions.None);

		// Token: 0x04002F19 RID: 12057
		private static readonly ConfigurationProperty _propComImpersonationLevel = new ConfigurationProperty("comImpersonationLevel", typeof(ProcessModelComImpersonationLevel), ProcessModelComImpersonationLevel.Impersonate, ConfigurationPropertyOptions.None);

		// Token: 0x04002F1A RID: 12058
		private static readonly ConfigurationProperty _propResponseDeadlockInterval = new ConfigurationProperty("responseDeadlockInterval", typeof(TimeSpan), TimeSpan.FromMinutes(3.0), StdValidatorsAndConverters.InfiniteTimeSpanConverter, StdValidatorsAndConverters.PositiveTimeSpanValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002F1B RID: 12059
		private static readonly ConfigurationProperty _propResponseRestartDeadlockInterval = new ConfigurationProperty("responseRestartDeadlockInterval", typeof(TimeSpan), TimeSpan.FromMinutes(3.0), StdValidatorsAndConverters.InfiniteTimeSpanConverter, null, ConfigurationPropertyOptions.None);

		// Token: 0x04002F1C RID: 12060
		private static readonly ConfigurationProperty _propAutoConfig = new ConfigurationProperty("autoConfig", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002F1D RID: 12061
		private static readonly ConfigurationProperty _propMaxWorkerThreads = new ConfigurationProperty("maxWorkerThreads", typeof(int), 100, null, new IntegerValidator(1, 2147483646), ConfigurationPropertyOptions.None);

		// Token: 0x04002F1E RID: 12062
		private static readonly ConfigurationProperty _propMaxIOThreads = new ConfigurationProperty("maxIoThreads", typeof(int), 100, null, new IntegerValidator(1, 2147483646), ConfigurationPropertyOptions.None);

		// Token: 0x04002F1F RID: 12063
		private static readonly ConfigurationProperty _propMinWorkerThreads = new ConfigurationProperty("minWorkerThreads", typeof(int), 1, null, new IntegerValidator(1, 2147483646), ConfigurationPropertyOptions.None);

		// Token: 0x04002F20 RID: 12064
		private static readonly ConfigurationProperty _propMinIOThreads = new ConfigurationProperty("minIoThreads", typeof(int), 1, null, new IntegerValidator(1, 2147483646), ConfigurationPropertyOptions.None);

		// Token: 0x04002F21 RID: 12065
		private static readonly ConfigurationProperty _propServerErrorMessageFile = new ConfigurationProperty("serverErrorMessageFile", typeof(string), string.Empty, ConfigurationPropertyOptions.None);

		// Token: 0x04002F22 RID: 12066
		private static readonly ConfigurationProperty _propPingFrequency = new ConfigurationProperty("pingFrequency", typeof(TimeSpan), TimeSpan.MaxValue, StdValidatorsAndConverters.InfiniteTimeSpanConverter, null, ConfigurationPropertyOptions.None);

		// Token: 0x04002F23 RID: 12067
		private static readonly ConfigurationProperty _propPingTimeout = new ConfigurationProperty("pingTimeout", typeof(TimeSpan), TimeSpan.MaxValue, StdValidatorsAndConverters.InfiniteTimeSpanConverter, null, ConfigurationPropertyOptions.None);

		// Token: 0x04002F24 RID: 12068
		private static readonly ConfigurationProperty _propMaxAppDomains = new ConfigurationProperty("maxAppDomains", typeof(int), 2000, null, new IntegerValidator(1, 2147483646), ConfigurationPropertyOptions.None);

		// Token: 0x04002F25 RID: 12069
		private static int cpuCount;

		// Token: 0x04002F26 RID: 12070
		internal const string sectionName = "system.web/processModel";
	}
}
