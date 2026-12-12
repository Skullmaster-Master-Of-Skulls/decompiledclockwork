using System;
using System.Globalization;
using System.Resources;
using System.Threading;

namespace System.ServiceProcess
{
	// Token: 0x02000022 RID: 34
	internal sealed class Res
	{
		// Token: 0x060000F1 RID: 241 RVA: 0x000060AF File Offset: 0x000042AF
		internal Res()
		{
			this.resources = new ResourceManager("System.ServiceProcess", base.GetType().Assembly);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000060D4 File Offset: 0x000042D4
		private static Res GetLoader()
		{
			if (Res.loader == null)
			{
				Res res = new Res();
				Interlocked.CompareExchange<Res>(ref Res.loader, res, null);
			}
			return Res.loader;
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00006100 File Offset: 0x00004300
		private static CultureInfo Culture
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00006103 File Offset: 0x00004303
		public static ResourceManager Resources
		{
			get
			{
				return Res.GetLoader().resources;
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00006110 File Offset: 0x00004310
		public static string GetString(string name, params object[] args)
		{
			Res res = Res.GetLoader();
			if (res == null)
			{
				return null;
			}
			string @string = res.resources.GetString(name, Res.Culture);
			if (args != null && args.Length != 0)
			{
				for (int i = 0; i < args.Length; i++)
				{
					string text = args[i] as string;
					if (text != null && text.Length > 1024)
					{
						args[i] = text.Substring(0, 1021) + "...";
					}
				}
				return string.Format(CultureInfo.CurrentCulture, @string, args);
			}
			return @string;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00006190 File Offset: 0x00004390
		public static string GetString(string name)
		{
			Res res = Res.GetLoader();
			if (res == null)
			{
				return null;
			}
			return res.resources.GetString(name, Res.Culture);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x000061B9 File Offset: 0x000043B9
		public static string GetString(string name, out bool usedFallback)
		{
			usedFallback = false;
			return Res.GetString(name);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x000061C4 File Offset: 0x000043C4
		public static object GetObject(string name)
		{
			Res res = Res.GetLoader();
			if (res == null)
			{
				return null;
			}
			return res.resources.GetObject(name, Res.Culture);
		}

		// Token: 0x040001C1 RID: 449
		internal const string RTL = "RTL";

		// Token: 0x040001C2 RID: 450
		internal const string FileName = "FileName";

		// Token: 0x040001C3 RID: 451
		internal const string ServiceStartedIncorrectly = "ServiceStartedIncorrectly";

		// Token: 0x040001C4 RID: 452
		internal const string CallbackHandler = "CallbackHandler";

		// Token: 0x040001C5 RID: 453
		internal const string OpenService = "OpenService";

		// Token: 0x040001C6 RID: 454
		internal const string StartService = "StartService";

		// Token: 0x040001C7 RID: 455
		internal const string StopService = "StopService";

		// Token: 0x040001C8 RID: 456
		internal const string PauseService = "PauseService";

		// Token: 0x040001C9 RID: 457
		internal const string ResumeService = "ResumeService";

		// Token: 0x040001CA RID: 458
		internal const string ControlService = "ControlService";

		// Token: 0x040001CB RID: 459
		internal const string ServiceName = "ServiceName";

		// Token: 0x040001CC RID: 460
		internal const string ServiceStartType = "ServiceStartType";

		// Token: 0x040001CD RID: 461
		internal const string ServiceDependency = "ServiceDependency";

		// Token: 0x040001CE RID: 462
		internal const string InstallService = "InstallService";

		// Token: 0x040001CF RID: 463
		internal const string InstallError = "InstallError";

		// Token: 0x040001D0 RID: 464
		internal const string UserName = "UserName";

		// Token: 0x040001D1 RID: 465
		internal const string UserPassword = "UserPassword";

		// Token: 0x040001D2 RID: 466
		internal const string ButtonOK = "ButtonOK";

		// Token: 0x040001D3 RID: 467
		internal const string ServiceUsage = "ServiceUsage";

		// Token: 0x040001D4 RID: 468
		internal const string ServiceNameTooLongForNt4 = "ServiceNameTooLongForNt4";

		// Token: 0x040001D5 RID: 469
		internal const string DisplayNameTooLong = "DisplayNameTooLong";

		// Token: 0x040001D6 RID: 470
		internal const string NoService = "NoService";

		// Token: 0x040001D7 RID: 471
		internal const string NoDisplayName = "NoDisplayName";

		// Token: 0x040001D8 RID: 472
		internal const string OpenSC = "OpenSC";

		// Token: 0x040001D9 RID: 473
		internal const string Timeout = "Timeout";

		// Token: 0x040001DA RID: 474
		internal const string CannotChangeProperties = "CannotChangeProperties";

		// Token: 0x040001DB RID: 475
		internal const string CannotChangeName = "CannotChangeName";

		// Token: 0x040001DC RID: 476
		internal const string NoServices = "NoServices";

		// Token: 0x040001DD RID: 477
		internal const string NoMachineName = "NoMachineName";

		// Token: 0x040001DE RID: 478
		internal const string BadMachineName = "BadMachineName";

		// Token: 0x040001DF RID: 479
		internal const string NoGivenName = "NoGivenName";

		// Token: 0x040001E0 RID: 480
		internal const string CannotStart = "CannotStart";

		// Token: 0x040001E1 RID: 481
		internal const string NotAService = "NotAService";

		// Token: 0x040001E2 RID: 482
		internal const string NoInstaller = "NoInstaller";

		// Token: 0x040001E3 RID: 483
		internal const string UserCanceledInstall = "UserCanceledInstall";

		// Token: 0x040001E4 RID: 484
		internal const string UnattendedCannotPrompt = "UnattendedCannotPrompt";

		// Token: 0x040001E5 RID: 485
		internal const string InvalidParameter = "InvalidParameter";

		// Token: 0x040001E6 RID: 486
		internal const string FailedToUnloadAppDomain = "FailedToUnloadAppDomain";

		// Token: 0x040001E7 RID: 487
		internal const string NotInPendingState = "NotInPendingState";

		// Token: 0x040001E8 RID: 488
		internal const string ArgsCantBeNull = "ArgsCantBeNull";

		// Token: 0x040001E9 RID: 489
		internal const string StartSuccessful = "StartSuccessful";

		// Token: 0x040001EA RID: 490
		internal const string StopSuccessful = "StopSuccessful";

		// Token: 0x040001EB RID: 491
		internal const string PauseSuccessful = "PauseSuccessful";

		// Token: 0x040001EC RID: 492
		internal const string ContinueSuccessful = "ContinueSuccessful";

		// Token: 0x040001ED RID: 493
		internal const string InstallSuccessful = "InstallSuccessful";

		// Token: 0x040001EE RID: 494
		internal const string UninstallSuccessful = "UninstallSuccessful";

		// Token: 0x040001EF RID: 495
		internal const string CommandSuccessful = "CommandSuccessful";

		// Token: 0x040001F0 RID: 496
		internal const string StartFailed = "StartFailed";

		// Token: 0x040001F1 RID: 497
		internal const string StopFailed = "StopFailed";

		// Token: 0x040001F2 RID: 498
		internal const string PauseFailed = "PauseFailed";

		// Token: 0x040001F3 RID: 499
		internal const string ContinueFailed = "ContinueFailed";

		// Token: 0x040001F4 RID: 500
		internal const string SessionChangeFailed = "SessionChangeFailed";

		// Token: 0x040001F5 RID: 501
		internal const string InstallFailed = "InstallFailed";

		// Token: 0x040001F6 RID: 502
		internal const string UninstallFailed = "UninstallFailed";

		// Token: 0x040001F7 RID: 503
		internal const string CommandFailed = "CommandFailed";

		// Token: 0x040001F8 RID: 504
		internal const string ErrorNumber = "ErrorNumber";

		// Token: 0x040001F9 RID: 505
		internal const string ShutdownOK = "ShutdownOK";

		// Token: 0x040001FA RID: 506
		internal const string ShutdownFailed = "ShutdownFailed";

		// Token: 0x040001FB RID: 507
		internal const string PowerEventOK = "PowerEventOK";

		// Token: 0x040001FC RID: 508
		internal const string PowerEventFailed = "PowerEventFailed";

		// Token: 0x040001FD RID: 509
		internal const string InstallOK = "InstallOK";

		// Token: 0x040001FE RID: 510
		internal const string TryToStop = "TryToStop";

		// Token: 0x040001FF RID: 511
		internal const string ServiceRemoving = "ServiceRemoving";

		// Token: 0x04000200 RID: 512
		internal const string ServiceRemoved = "ServiceRemoved";

		// Token: 0x04000201 RID: 513
		internal const string HelpText = "HelpText";

		// Token: 0x04000202 RID: 514
		internal const string CantStartFromCommandLine = "CantStartFromCommandLine";

		// Token: 0x04000203 RID: 515
		internal const string CantStartFromCommandLineTitle = "CantStartFromCommandLineTitle";

		// Token: 0x04000204 RID: 516
		internal const string CantRunOnWin9x = "CantRunOnWin9x";

		// Token: 0x04000205 RID: 517
		internal const string CantRunOnWin9xTitle = "CantRunOnWin9xTitle";

		// Token: 0x04000206 RID: 518
		internal const string CantControlOnWin9x = "CantControlOnWin9x";

		// Token: 0x04000207 RID: 519
		internal const string CantInstallOnWin9x = "CantInstallOnWin9x";

		// Token: 0x04000208 RID: 520
		internal const string InstallingService = "InstallingService";

		// Token: 0x04000209 RID: 521
		internal const string StartingService = "StartingService";

		// Token: 0x0400020A RID: 522
		internal const string SBAutoLog = "SBAutoLog";

		// Token: 0x0400020B RID: 523
		internal const string SBServiceName = "SBServiceName";

		// Token: 0x0400020C RID: 524
		internal const string SBServiceDescription = "SBServiceDescription";

		// Token: 0x0400020D RID: 525
		internal const string ServiceControllerDesc = "ServiceControllerDesc";

		// Token: 0x0400020E RID: 526
		internal const string SPCanPauseAndContinue = "SPCanPauseAndContinue";

		// Token: 0x0400020F RID: 527
		internal const string SPCanShutdown = "SPCanShutdown";

		// Token: 0x04000210 RID: 528
		internal const string SPCanStop = "SPCanStop";

		// Token: 0x04000211 RID: 529
		internal const string SPDisplayName = "SPDisplayName";

		// Token: 0x04000212 RID: 530
		internal const string SPDependentServices = "SPDependentServices";

		// Token: 0x04000213 RID: 531
		internal const string SPMachineName = "SPMachineName";

		// Token: 0x04000214 RID: 532
		internal const string SPServiceName = "SPServiceName";

		// Token: 0x04000215 RID: 533
		internal const string SPServicesDependedOn = "SPServicesDependedOn";

		// Token: 0x04000216 RID: 534
		internal const string SPStatus = "SPStatus";

		// Token: 0x04000217 RID: 535
		internal const string SPServiceType = "SPServiceType";

		// Token: 0x04000218 RID: 536
		internal const string SPStartType = "SPStartType";

		// Token: 0x04000219 RID: 537
		internal const string ServiceProcessInstallerAccount = "ServiceProcessInstallerAccount";

		// Token: 0x0400021A RID: 538
		internal const string ServiceInstallerDescription = "ServiceInstallerDescription";

		// Token: 0x0400021B RID: 539
		internal const string ServiceInstallerServicesDependedOn = "ServiceInstallerServicesDependedOn";

		// Token: 0x0400021C RID: 540
		internal const string ServiceInstallerServiceName = "ServiceInstallerServiceName";

		// Token: 0x0400021D RID: 541
		internal const string ServiceInstallerStartType = "ServiceInstallerStartType";

		// Token: 0x0400021E RID: 542
		internal const string ServiceInstallerDelayedAutoStart = "ServiceInstallerDelayedAutoStart";

		// Token: 0x0400021F RID: 543
		internal const string ServiceInstallerDisplayName = "ServiceInstallerDisplayName";

		// Token: 0x04000220 RID: 544
		internal const string Label_SetServiceLogin = "Label_SetServiceLogin";

		// Token: 0x04000221 RID: 545
		internal const string Label_MissmatchedPasswords = "Label_MissmatchedPasswords";

		// Token: 0x04000222 RID: 546
		private static Res loader;

		// Token: 0x04000223 RID: 547
		private ResourceManager resources;
	}
}
