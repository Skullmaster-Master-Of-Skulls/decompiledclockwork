using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Hangfire.Dashboard.Resources
{
	/// <summary>
	///   A strongly-typed resource class, for looking up localized strings, etc.
	/// </summary>
	// Token: 0x020000E7 RID: 231
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	public class Strings
	{
		// Token: 0x060005AC RID: 1452 RVA: 0x0001472C File Offset: 0x0001292C
		internal Strings()
		{
		}

		/// <summary>
		///   Returns the cached ResourceManager instance used by this class.
		/// </summary>
		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x00014734 File Offset: 0x00012934
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static ResourceManager ResourceManager
		{
			get
			{
				if (Strings.resourceMan == null)
				{
					Strings.resourceMan = new ResourceManager("Hangfire.Dashboard.Content.resx.Strings", typeof(Strings).GetTypeInfo().Assembly);
				}
				return Strings.resourceMan;
			}
		}

		/// <summary>
		///   Overrides the current thread's CurrentUICulture property for all
		///   resource lookups using this strongly typed resource class.
		/// </summary>
		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060005AE RID: 1454 RVA: 0x00014768 File Offset: 0x00012968
		// (set) Token: 0x060005AF RID: 1455 RVA: 0x00014770 File Offset: 0x00012970
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static CultureInfo Culture
		{
			get
			{
				return Strings.resourceCulture;
			}
			set
			{
				Strings.resourceCulture = value;
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Don't worry, continuations are working as expected. But your current job storage does not support some queries required to show this page. Please try to update your storage or wait until the full command set is implemented..
		/// </summary>
		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x00014778 File Offset: 0x00012978
		public static string AwaitingJobsPage_ContinuationsWarning_Text
		{
			get
			{
				return Strings.ResourceManager.GetString("AwaitingJobsPage_ContinuationsWarning_Text", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Continuations are working, but this page can't be displayed.
		/// </summary>
		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060005B1 RID: 1457 RVA: 0x00014790 File Offset: 0x00012990
		public static string AwaitingJobsPage_ContinuationsWarning_Title
		{
			get
			{
				return Strings.ResourceManager.GetString("AwaitingJobsPage_ContinuationsWarning_Title", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to No jobs found in awaiting state..
		/// </summary>
		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x000147A8 File Offset: 0x000129A8
		public static string AwaitingJobsPage_NoJobs
		{
			get
			{
				return Strings.ResourceManager.GetString("AwaitingJobsPage_NoJobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Options.
		/// </summary>
		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060005B3 RID: 1459 RVA: 0x000147C0 File Offset: 0x000129C0
		public static string AwaitingJobsPage_Table_Options
		{
			get
			{
				return Strings.ResourceManager.GetString("AwaitingJobsPage_Table_Options", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Parent.
		/// </summary>
		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x000147D8 File Offset: 0x000129D8
		public static string AwaitingJobsPage_Table_Parent
		{
			get
			{
				return Strings.ResourceManager.GetString("AwaitingJobsPage_Table_Parent", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Awaiting Jobs.
		/// </summary>
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x000147F0 File Offset: 0x000129F0
		public static string AwaitingJobsPage_Title
		{
			get
			{
				return Strings.ResourceManager.GetString("AwaitingJobsPage_Title", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Can not find the target method..
		/// </summary>
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x00014808 File Offset: 0x00012A08
		public static string Common_CannotFindTargetMethod
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_CannotFindTargetMethod", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Condition.
		/// </summary>
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x00014820 File Offset: 0x00012A20
		public static string Common_Condition
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_Condition", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Continuations.
		/// </summary>
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x00014838 File Offset: 0x00012A38
		public static string Common_Continuations
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_Continuations", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Created.
		/// </summary>
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00014850 File Offset: 0x00012A50
		public static string Common_Created
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_Created", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Delete.
		/// </summary>
		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x00014868 File Offset: 0x00012A68
		public static string Common_Delete
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_Delete", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Do you really want to DELETE ALL selected jobs?.
		/// </summary>
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x00014880 File Offset: 0x00012A80
		public static string Common_DeleteConfirm
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_DeleteConfirm", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Delete selected.
		/// </summary>
		// Token: 0x17000185 RID: 389
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x00014898 File Offset: 0x00012A98
		public static string Common_DeleteSelected
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_DeleteSelected", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Deleting....
		/// </summary>
		// Token: 0x17000186 RID: 390
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x000148B0 File Offset: 0x00012AB0
		public static string Common_Deleting
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_Deleting", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Enqueue jobs.
		/// </summary>
		// Token: 0x17000187 RID: 391
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x000148C8 File Offset: 0x00012AC8
		public static string Common_EnqueueButton_Text
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_EnqueueButton_Text", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Enqueued.
		/// </summary>
		// Token: 0x17000188 RID: 392
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x000148E0 File Offset: 0x00012AE0
		public static string Common_Enqueued
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_Enqueued", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Enqueueing....
		/// </summary>
		// Token: 0x17000189 RID: 393
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x000148F8 File Offset: 0x00012AF8
		public static string Common_Enqueueing
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_Enqueueing", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Fetched.
		/// </summary>
		// Token: 0x1700018A RID: 394
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x00014910 File Offset: 0x00012B10
		public static string Common_Fetched
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_Fetched", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Id.
		/// </summary>
		// Token: 0x1700018B RID: 395
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x00014928 File Offset: 0x00012B28
		public static string Common_Id
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_Id", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Job.
		/// </summary>
		// Token: 0x1700018C RID: 396
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x00014940 File Offset: 0x00012B40
		public static string Common_Job
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_Job", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Job expired..
		/// </summary>
		// Token: 0x1700018D RID: 397
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x00014958 File Offset: 0x00012B58
		public static string Common_JobExpired
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_JobExpired", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Job's state has been changed while fetching data..
		/// </summary>
		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x00014970 File Offset: 0x00012B70
		public static string Common_JobStateChanged_Text
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_JobStateChanged_Text", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Less details....
		/// </summary>
		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x00014988 File Offset: 0x00012B88
		public static string Common_LessDetails
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_LessDetails", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to More details....
		/// </summary>
		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x000149A0 File Offset: 0x00012BA0
		public static string Common_MoreDetails
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_MoreDetails", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to No state.
		/// </summary>
		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x000149B8 File Offset: 0x00012BB8
		public static string Common_NoState
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_NoState", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to N/A.
		/// </summary>
		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x000149D0 File Offset: 0x00012BD0
		public static string Common_NotAvailable
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_NotAvailable", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Day.
		/// </summary>
		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x000149E8 File Offset: 0x00012BE8
		public static string Common_PeriodDay
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_PeriodDay", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Week.
		/// </summary>
		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x00014A00 File Offset: 0x00012C00
		public static string Common_PeriodWeek
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_PeriodWeek", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Reason.
		/// </summary>
		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x00014A18 File Offset: 0x00012C18
		public static string Common_Reason
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_Reason", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Requeue jobs.
		/// </summary>
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x00014A30 File Offset: 0x00012C30
		public static string Common_RequeueJobs
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_RequeueJobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Retry.
		/// </summary>
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x00014A48 File Offset: 0x00012C48
		public static string Common_Retry
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_Retry", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Server.
		/// </summary>
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x00014A60 File Offset: 0x00012C60
		public static string Common_Server
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_Server", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to State.
		/// </summary>
		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x00014A78 File Offset: 0x00012C78
		public static string Common_State
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_State", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Unknown.
		/// </summary>
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x00014A90 File Offset: 0x00012C90
		public static string Common_Unknown
		{
			get
			{
				return Strings.ResourceManager.GetString("Common_Unknown", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to No deleted jobs found..
		/// </summary>
		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x00014AA8 File Offset: 0x00012CA8
		public static string DeletedJobsPage_NoJobs
		{
			get
			{
				return Strings.ResourceManager.GetString("DeletedJobsPage_NoJobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Deleted.
		/// </summary>
		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x00014AC0 File Offset: 0x00012CC0
		public static string DeletedJobsPage_Table_Deleted
		{
			get
			{
				return Strings.ResourceManager.GetString("DeletedJobsPage_Table_Deleted", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Deleted Jobs.
		/// </summary>
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x00014AD8 File Offset: 0x00012CD8
		public static string DeletedJobsPage_Title
		{
			get
			{
				return Strings.ResourceManager.GetString("DeletedJobsPage_Title", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The queue is empty..
		/// </summary>
		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x00014AF0 File Offset: 0x00012CF0
		public static string EnqueuedJobsPage_NoJobs
		{
			get
			{
				return Strings.ResourceManager.GetString("EnqueuedJobsPage_NoJobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Enqueued jobs.
		/// </summary>
		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x00014B08 File Offset: 0x00012D08
		public static string EnqueuedJobsPage_Title
		{
			get
			{
				return Strings.ResourceManager.GetString("EnqueuedJobsPage_Title", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to &lt;strong&gt;Failed jobs do not become expired&lt;/strong&gt; to allow you to re-queue them without any
		///                time pressure. You should re-queue or delete them manually, or apply &lt;code&gt;AutomaticRetry(OnAttemptsExceeded = AttemptsExceededAction.Delete)&lt;/code&gt;
		///                attribute to delete them automatically..
		/// </summary>
		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x00014B20 File Offset: 0x00012D20
		public static string FailedJobsPage_FailedJobsNotExpire_Warning_Html
		{
			get
			{
				return Strings.ResourceManager.GetString("FailedJobsPage_FailedJobsNotExpire_Warning_Html", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to You have no failed jobs at the moment..
		/// </summary>
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x00014B38 File Offset: 0x00012D38
		public static string FailedJobsPage_NoJobs
		{
			get
			{
				return Strings.ResourceManager.GetString("FailedJobsPage_NoJobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Failed.
		/// </summary>
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x00014B50 File Offset: 0x00012D50
		public static string FailedJobsPage_Table_Failed
		{
			get
			{
				return Strings.ResourceManager.GetString("FailedJobsPage_Table_Failed", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Failed Jobs.
		/// </summary>
		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x00014B68 File Offset: 0x00012D68
		public static string FailedJobsPage_Title
		{
			get
			{
				return Strings.ResourceManager.GetString("FailedJobsPage_Title", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The queue is empty..
		/// </summary>
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060005DB RID: 1499 RVA: 0x00014B80 File Offset: 0x00012D80
		public static string FetchedJobsPage_NoJobs
		{
			get
			{
				return Strings.ResourceManager.GetString("FetchedJobsPage_NoJobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Fetched jobs.
		/// </summary>
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x00014B98 File Offset: 0x00012D98
		public static string FetchedJobsPage_Title
		{
			get
			{
				return Strings.ResourceManager.GetString("FetchedJobsPage_Title", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Failed.
		/// </summary>
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x00014BB0 File Offset: 0x00012DB0
		public static string HomePage_GraphHover_Failed
		{
			get
			{
				return Strings.ResourceManager.GetString("HomePage_GraphHover_Failed", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Succeeded.
		/// </summary>
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x00014BC8 File Offset: 0x00012DC8
		public static string HomePage_GraphHover_Succeeded
		{
			get
			{
				return Strings.ResourceManager.GetString("HomePage_GraphHover_Succeeded", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to History graph.
		/// </summary>
		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x00014BE0 File Offset: 0x00012DE0
		public static string HomePage_HistoryGraph
		{
			get
			{
				return Strings.ResourceManager.GetString("HomePage_HistoryGraph", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Realtime graph.
		/// </summary>
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x00014BF8 File Offset: 0x00012DF8
		public static string HomePage_RealtimeGraph
		{
			get
			{
				return Strings.ResourceManager.GetString("HomePage_RealtimeGraph", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Dashboard.
		/// </summary>
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x00014C10 File Offset: 0x00012E10
		public static string HomePage_Title
		{
			get
			{
				return Strings.ResourceManager.GetString("HomePage_Title", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Created.
		/// </summary>
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x00014C28 File Offset: 0x00012E28
		public static string JobDetailsPage_Created
		{
			get
			{
				return Strings.ResourceManager.GetString("JobDetailsPage_Created", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Do you really want to delete this job?.
		/// </summary>
		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x00014C40 File Offset: 0x00012E40
		public static string JobDetailsPage_DeleteConfirm
		{
			get
			{
				return Strings.ResourceManager.GetString("JobDetailsPage_DeleteConfirm", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to &lt;strong&gt;The job was aborted&lt;/strong&gt; – it is processed by server
		///                        &lt;code&gt;{0}&lt;/code&gt; which is not in the 
		///                        &lt;a href="{1}"&gt;active servers&lt;/a&gt; list for now.
		///                        It will be retried automatically after invisibility timeout, but you can
		///                        also re-queue or delete it manually..
		/// </summary>
		// Token: 0x170001AD RID: 429
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x00014C58 File Offset: 0x00012E58
		public static string JobDetailsPage_JobAbortedNotActive_Warning_Html
		{
			get
			{
				return Strings.ResourceManager.GetString("JobDetailsPage_JobAbortedNotActive_Warning_Html", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to &lt;strong&gt;Looks like the job was aborted&lt;/strong&gt; – it is processed by server
		///                        &lt;code&gt;{0}&lt;/code&gt;, which reported its heartbeat more than 1 minute ago.
		///                        It will be retried automatically after invisibility timeout, but you can
		///                        also re-queue or delete it manually..
		/// </summary>
		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x00014C70 File Offset: 0x00012E70
		public static string JobDetailsPage_JobAbortedWithHeartbeat_Warning_Html
		{
			get
			{
				return Strings.ResourceManager.GetString("JobDetailsPage_JobAbortedWithHeartbeat_Warning_Html", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Background job '{0}' has expired or could not be found on the server..
		/// </summary>
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x00014C88 File Offset: 0x00012E88
		public static string JobDetailsPage_JobExpired
		{
			get
			{
				return Strings.ResourceManager.GetString("JobDetailsPage_JobExpired", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to &lt;strong&gt;The job is finished&lt;/strong&gt;.
		///                    It will be removed automatically &lt;em&gt;&lt;abbr data-moment="{0}"&gt;{1}&lt;/abbr&gt;&lt;/em&gt;..
		/// </summary>
		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x00014CA0 File Offset: 0x00012EA0
		public static string JobDetailsPage_JobFinished_Warning_Html
		{
			get
			{
				return Strings.ResourceManager.GetString("JobDetailsPage_JobFinished_Warning_Html", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Job ID.
		/// </summary>
		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x00014CB8 File Offset: 0x00012EB8
		public static string JobDetailsPage_JobId
		{
			get
			{
				return Strings.ResourceManager.GetString("JobDetailsPage_JobId", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Requeue.
		/// </summary>
		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x00014CD0 File Offset: 0x00012ED0
		public static string JobDetailsPage_Requeue
		{
			get
			{
				return Strings.ResourceManager.GetString("JobDetailsPage_Requeue", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to State.
		/// </summary>
		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x00014CE8 File Offset: 0x00012EE8
		public static string JobDetailsPage_State
		{
			get
			{
				return Strings.ResourceManager.GetString("JobDetailsPage_State", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Awaiting.
		/// </summary>
		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x00014D00 File Offset: 0x00012F00
		public static string JobsSidebarMenu_Awaiting
		{
			get
			{
				return Strings.ResourceManager.GetString("JobsSidebarMenu_Awaiting", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Deleted.
		/// </summary>
		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x00014D18 File Offset: 0x00012F18
		public static string JobsSidebarMenu_Deleted
		{
			get
			{
				return Strings.ResourceManager.GetString("JobsSidebarMenu_Deleted", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Enqueued.
		/// </summary>
		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x00014D30 File Offset: 0x00012F30
		public static string JobsSidebarMenu_Enqueued
		{
			get
			{
				return Strings.ResourceManager.GetString("JobsSidebarMenu_Enqueued", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Failed.
		/// </summary>
		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x00014D48 File Offset: 0x00012F48
		public static string JobsSidebarMenu_Failed
		{
			get
			{
				return Strings.ResourceManager.GetString("JobsSidebarMenu_Failed", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Processing.
		/// </summary>
		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x00014D60 File Offset: 0x00012F60
		public static string JobsSidebarMenu_Processing
		{
			get
			{
				return Strings.ResourceManager.GetString("JobsSidebarMenu_Processing", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Scheduled.
		/// </summary>
		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x00014D78 File Offset: 0x00012F78
		public static string JobsSidebarMenu_Scheduled
		{
			get
			{
				return Strings.ResourceManager.GetString("JobsSidebarMenu_Scheduled", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Succeeded.
		/// </summary>
		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x00014D90 File Offset: 0x00012F90
		public static string JobsSidebarMenu_Succeeded
		{
			get
			{
				return Strings.ResourceManager.GetString("JobsSidebarMenu_Succeeded", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Back to site.
		/// </summary>
		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x00014DA8 File Offset: 0x00012FA8
		public static string LayoutPage_Back
		{
			get
			{
				return Strings.ResourceManager.GetString("LayoutPage_Back", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Generated: {0}ms.
		/// </summary>
		// Token: 0x170001BC RID: 444
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x00014DC0 File Offset: 0x00012FC0
		public static string LayoutPage_Footer_Generatedms
		{
			get
			{
				return Strings.ResourceManager.GetString("LayoutPage_Footer_Generatedms", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Time:.
		/// </summary>
		// Token: 0x170001BD RID: 445
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x00014DD8 File Offset: 0x00012FD8
		public static string LayoutPage_Footer_Time
		{
			get
			{
				return Strings.ResourceManager.GetString("LayoutPage_Footer_Time", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Active Connections.
		/// </summary>
		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x00014DF0 File Offset: 0x00012FF0
		public static string Metrics_ActiveConnections
		{
			get
			{
				return Strings.ResourceManager.GetString("Metrics_ActiveConnections", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Awaiting.
		/// </summary>
		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x00014E08 File Offset: 0x00013008
		public static string Metrics_AwaitingCount
		{
			get
			{
				return Strings.ResourceManager.GetString("Metrics_AwaitingCount", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Deleted Jobs.
		/// </summary>
		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060005F7 RID: 1527 RVA: 0x00014E20 File Offset: 0x00013020
		public static string Metrics_DeletedJobs
		{
			get
			{
				return Strings.ResourceManager.GetString("Metrics_DeletedJobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Enqueued.
		/// </summary>
		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x00014E38 File Offset: 0x00013038
		public static string Metrics_EnqueuedCountOrNull
		{
			get
			{
				return Strings.ResourceManager.GetString("Metrics_EnqueuedCountOrNull", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Enqueued / Queues.
		/// </summary>
		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x00014E50 File Offset: 0x00013050
		public static string Metrics_EnqueuedQueuesCount
		{
			get
			{
				return Strings.ResourceManager.GetString("Metrics_EnqueuedQueuesCount", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to {0} failed job(s) found. Retry or delete them manually..
		/// </summary>
		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x00014E68 File Offset: 0x00013068
		public static string Metrics_FailedCountOrNull
		{
			get
			{
				return Strings.ResourceManager.GetString("Metrics_FailedCountOrNull", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Failed Jobs.
		/// </summary>
		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x00014E80 File Offset: 0x00013080
		public static string Metrics_FailedJobs
		{
			get
			{
				return Strings.ResourceManager.GetString("Metrics_FailedJobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Processing Jobs.
		/// </summary>
		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x00014E98 File Offset: 0x00013098
		public static string Metrics_ProcessingJobs
		{
			get
			{
				return Strings.ResourceManager.GetString("Metrics_ProcessingJobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Recurring Jobs.
		/// </summary>
		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x00014EB0 File Offset: 0x000130B0
		public static string Metrics_RecurringJobs
		{
			get
			{
				return Strings.ResourceManager.GetString("Metrics_RecurringJobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Retries.
		/// </summary>
		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x00014EC8 File Offset: 0x000130C8
		public static string Metrics_Retries
		{
			get
			{
				return Strings.ResourceManager.GetString("Metrics_Retries", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Scheduled Jobs.
		/// </summary>
		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x00014EE0 File Offset: 0x000130E0
		public static string Metrics_ScheduledJobs
		{
			get
			{
				return Strings.ResourceManager.GetString("Metrics_ScheduledJobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Servers.
		/// </summary>
		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x00014EF8 File Offset: 0x000130F8
		public static string Metrics_Servers
		{
			get
			{
				return Strings.ResourceManager.GetString("Metrics_Servers", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Succeeded Jobs.
		/// </summary>
		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x00014F10 File Offset: 0x00013110
		public static string Metrics_SucceededJobs
		{
			get
			{
				return Strings.ResourceManager.GetString("Metrics_SucceededJobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Total Connections.
		/// </summary>
		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x00014F28 File Offset: 0x00013128
		public static string Metrics_TotalConnections
		{
			get
			{
				return Strings.ResourceManager.GetString("Metrics_TotalConnections", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Jobs.
		/// </summary>
		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x00014F40 File Offset: 0x00013140
		public static string NavigationMenu_Jobs
		{
			get
			{
				return Strings.ResourceManager.GetString("NavigationMenu_Jobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Recurring Jobs.
		/// </summary>
		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x00014F58 File Offset: 0x00013158
		public static string NavigationMenu_RecurringJobs
		{
			get
			{
				return Strings.ResourceManager.GetString("NavigationMenu_RecurringJobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Retries.
		/// </summary>
		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x00014F70 File Offset: 0x00013170
		public static string NavigationMenu_Retries
		{
			get
			{
				return Strings.ResourceManager.GetString("NavigationMenu_Retries", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Servers.
		/// </summary>
		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x00014F88 File Offset: 0x00013188
		public static string NavigationMenu_Servers
		{
			get
			{
				return Strings.ResourceManager.GetString("NavigationMenu_Servers", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Next.
		/// </summary>
		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x00014FA0 File Offset: 0x000131A0
		public static string Paginator_Next
		{
			get
			{
				return Strings.ResourceManager.GetString("Paginator_Next", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Prev.
		/// </summary>
		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x00014FB8 File Offset: 0x000131B8
		public static string Paginator_Prev
		{
			get
			{
				return Strings.ResourceManager.GetString("Paginator_Prev", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Total items.
		/// </summary>
		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x00014FD0 File Offset: 0x000131D0
		public static string Paginator_TotalItems
		{
			get
			{
				return Strings.ResourceManager.GetString("Paginator_TotalItems", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Items per page.
		/// </summary>
		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x00014FE8 File Offset: 0x000131E8
		public static string PerPageSelector_ItemsPerPage
		{
			get
			{
				return Strings.ResourceManager.GetString("PerPageSelector_ItemsPerPage", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Looks like the job was aborted.
		/// </summary>
		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x00015000 File Offset: 0x00013200
		public static string ProcessingJobsPage_Aborted
		{
			get
			{
				return Strings.ResourceManager.GetString("ProcessingJobsPage_Aborted", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to No jobs are being processed right now..
		/// </summary>
		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x00015018 File Offset: 0x00013218
		public static string ProcessingJobsPage_NoJobs
		{
			get
			{
				return Strings.ResourceManager.GetString("ProcessingJobsPage_NoJobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Started.
		/// </summary>
		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x00015030 File Offset: 0x00013230
		public static string ProcessingJobsPage_Table_Started
		{
			get
			{
				return Strings.ResourceManager.GetString("ProcessingJobsPage_Table_Started", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Processing Jobs.
		/// </summary>
		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x00015048 File Offset: 0x00013248
		public static string ProcessingJobsPage_Title
		{
			get
			{
				return Strings.ResourceManager.GetString("ProcessingJobsPage_Title", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to No jobs queued..
		/// </summary>
		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x00015060 File Offset: 0x00013260
		public static string QueuesPage_NoJobs
		{
			get
			{
				return Strings.ResourceManager.GetString("QueuesPage_NoJobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to No queued jobs found. Try to enqueue a job..
		/// </summary>
		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x00015078 File Offset: 0x00013278
		public static string QueuesPage_NoQueues
		{
			get
			{
				return Strings.ResourceManager.GetString("QueuesPage_NoQueues", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Length.
		/// </summary>
		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x00015090 File Offset: 0x00013290
		public static string QueuesPage_Table_Length
		{
			get
			{
				return Strings.ResourceManager.GetString("QueuesPage_Table_Length", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Nexts jobs.
		/// </summary>
		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x000150A8 File Offset: 0x000132A8
		public static string QueuesPage_Table_NextsJobs
		{
			get
			{
				return Strings.ResourceManager.GetString("QueuesPage_Table_NextsJobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Queue.
		/// </summary>
		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x000150C0 File Offset: 0x000132C0
		public static string QueuesPage_Table_Queue
		{
			get
			{
				return Strings.ResourceManager.GetString("QueuesPage_Table_Queue", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Queues.
		/// </summary>
		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x000150D8 File Offset: 0x000132D8
		public static string QueuesPage_Title
		{
			get
			{
				return Strings.ResourceManager.GetString("QueuesPage_Title", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Canceled.
		/// </summary>
		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x000150F0 File Offset: 0x000132F0
		public static string RecurringJobsPage_Canceled
		{
			get
			{
				return Strings.ResourceManager.GetString("RecurringJobsPage_Canceled", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to No recurring jobs found..
		/// </summary>
		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x00015108 File Offset: 0x00013308
		public static string RecurringJobsPage_NoJobs
		{
			get
			{
				return Strings.ResourceManager.GetString("RecurringJobsPage_NoJobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Cron.
		/// </summary>
		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x00015120 File Offset: 0x00013320
		public static string RecurringJobsPage_Table_Cron
		{
			get
			{
				return Strings.ResourceManager.GetString("RecurringJobsPage_Table_Cron", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Last execution.
		/// </summary>
		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x00015138 File Offset: 0x00013338
		public static string RecurringJobsPage_Table_LastExecution
		{
			get
			{
				return Strings.ResourceManager.GetString("RecurringJobsPage_Table_LastExecution", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Next execution.
		/// </summary>
		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x00015150 File Offset: 0x00013350
		public static string RecurringJobsPage_Table_NextExecution
		{
			get
			{
				return Strings.ResourceManager.GetString("RecurringJobsPage_Table_NextExecution", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Time zone.
		/// </summary>
		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x00015168 File Offset: 0x00013368
		public static string RecurringJobsPage_Table_TimeZone
		{
			get
			{
				return Strings.ResourceManager.GetString("RecurringJobsPage_Table_TimeZone", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Recurring jobs.
		/// </summary>
		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x00015180 File Offset: 0x00013380
		public static string RecurringJobsPage_Title
		{
			get
			{
				return Strings.ResourceManager.GetString("RecurringJobsPage_Title", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Triggering....
		/// </summary>
		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x00015198 File Offset: 0x00013398
		public static string RecurringJobsPage_Triggering
		{
			get
			{
				return Strings.ResourceManager.GetString("RecurringJobsPage_Triggering", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Trigger now.
		/// </summary>
		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x000151B0 File Offset: 0x000133B0
		public static string RecurringJobsPage_TriggerNow
		{
			get
			{
				return Strings.ResourceManager.GetString("RecurringJobsPage_TriggerNow", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to All is OK – you have no retries..
		/// </summary>
		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x000151C8 File Offset: 0x000133C8
		public static string RetriesPage_NoJobs
		{
			get
			{
				return Strings.ResourceManager.GetString("RetriesPage_NoJobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Retries.
		/// </summary>
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x000151E0 File Offset: 0x000133E0
		public static string RetriesPage_Title
		{
			get
			{
				return Strings.ResourceManager.GetString("RetriesPage_Title", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to &lt;h4&gt;Retries are working, but this page can't be displayed&lt;/h4&gt;
		///        &lt;p&gt;
		///            Don't worry, retries are working as expected. Your current job storage does not support
		///            some queries required to show this page. Please try to update your storage or wait until
		///            the full command set is implemented.
		///        &lt;/p&gt;
		///        &lt;p&gt;
		///            Please go to the &lt;a href="{0}"&gt;Scheduled jobs&lt;/a&gt; page to see all the
		///            scheduled jobs including retries.
		///        &lt;/p&gt;.
		/// </summary>
		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x000151F8 File Offset: 0x000133F8
		public static string RetriesPage_Warning_Html
		{
			get
			{
				return Strings.ResourceManager.GetString("RetriesPage_Warning_Html", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Enqueue now.
		/// </summary>
		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x00015210 File Offset: 0x00013410
		public static string ScheduledJobsPage_EnqueueNow
		{
			get
			{
				return Strings.ResourceManager.GetString("ScheduledJobsPage_EnqueueNow", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to There are no scheduled jobs..
		/// </summary>
		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x00015228 File Offset: 0x00013428
		public static string ScheduledJobsPage_NoJobs
		{
			get
			{
				return Strings.ResourceManager.GetString("ScheduledJobsPage_NoJobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Enqueue.
		/// </summary>
		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x00015240 File Offset: 0x00013440
		public static string ScheduledJobsPage_Table_Enqueue
		{
			get
			{
				return Strings.ResourceManager.GetString("ScheduledJobsPage_Table_Enqueue", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Scheduled.
		/// </summary>
		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x00015258 File Offset: 0x00013458
		public static string ScheduledJobsPage_Table_Scheduled
		{
			get
			{
				return Strings.ResourceManager.GetString("ScheduledJobsPage_Table_Scheduled", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Scheduled Jobs.
		/// </summary>
		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x00015270 File Offset: 0x00013470
		public static string ScheduledJobsPage_Title
		{
			get
			{
				return Strings.ResourceManager.GetString("ScheduledJobsPage_Title", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to There are no active servers. Background tasks will not be processed..
		/// </summary>
		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x00015288 File Offset: 0x00013488
		public static string ServersPage_NoServers
		{
			get
			{
				return Strings.ResourceManager.GetString("ServersPage_NoServers", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Heartbeat.
		/// </summary>
		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x000152A0 File Offset: 0x000134A0
		public static string ServersPage_Table_Heartbeat
		{
			get
			{
				return Strings.ResourceManager.GetString("ServersPage_Table_Heartbeat", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Name.
		/// </summary>
		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x000152B8 File Offset: 0x000134B8
		public static string ServersPage_Table_Name
		{
			get
			{
				return Strings.ResourceManager.GetString("ServersPage_Table_Name", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Queues.
		/// </summary>
		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x000152D0 File Offset: 0x000134D0
		public static string ServersPage_Table_Queues
		{
			get
			{
				return Strings.ResourceManager.GetString("ServersPage_Table_Queues", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Started.
		/// </summary>
		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x000152E8 File Offset: 0x000134E8
		public static string ServersPage_Table_Started
		{
			get
			{
				return Strings.ResourceManager.GetString("ServersPage_Table_Started", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Workers.
		/// </summary>
		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x00015300 File Offset: 0x00013500
		public static string ServersPage_Table_Workers
		{
			get
			{
				return Strings.ResourceManager.GetString("ServersPage_Table_Workers", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Servers.
		/// </summary>
		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x00015318 File Offset: 0x00013518
		public static string ServersPage_Title
		{
			get
			{
				return Strings.ResourceManager.GetString("ServersPage_Title", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to No succeeded jobs found..
		/// </summary>
		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x00015330 File Offset: 0x00013530
		public static string SucceededJobsPage_NoJobs
		{
			get
			{
				return Strings.ResourceManager.GetString("SucceededJobsPage_NoJobs", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Succeeded.
		/// </summary>
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x00015348 File Offset: 0x00013548
		public static string SucceededJobsPage_Table_Succeeded
		{
			get
			{
				return Strings.ResourceManager.GetString("SucceededJobsPage_Table_Succeeded", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Total Duration.
		/// </summary>
		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x00015360 File Offset: 0x00013560
		public static string SucceededJobsPage_Table_TotalDuration
		{
			get
			{
				return Strings.ResourceManager.GetString("SucceededJobsPage_Table_TotalDuration", Strings.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Succeeded Jobs.
		/// </summary>
		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x00015378 File Offset: 0x00013578
		public static string SucceededJobsPage_Title
		{
			get
			{
				return Strings.ResourceManager.GetString("SucceededJobsPage_Title", Strings.resourceCulture);
			}
		}

		// Token: 0x040001F7 RID: 503
		private static ResourceManager resourceMan;

		// Token: 0x040001F8 RID: 504
		private static CultureInfo resourceCulture;
	}
}
