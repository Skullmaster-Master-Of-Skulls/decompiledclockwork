using System;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Hangfire.Common;

namespace Hangfire
{
	// Token: 0x02000029 RID: 41
	public static class RecurringJob
	{
		// Token: 0x0600012F RID: 303 RVA: 0x000054D4 File Offset: 0x000036D4
		public static void AddOrUpdate(Expression<Action> methodCall, Func<string> cronExpression, TimeZoneInfo timeZone = null, string queue = "default")
		{
			RecurringJob.AddOrUpdate(methodCall, cronExpression(), timeZone, queue);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x000054E4 File Offset: 0x000036E4
		public static void AddOrUpdate<T>(Expression<Action<T>> methodCall, Func<string> cronExpression, TimeZoneInfo timeZone = null, string queue = "default")
		{
			RecurringJob.AddOrUpdate<T>(methodCall, cronExpression(), timeZone, queue);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x000054F4 File Offset: 0x000036F4
		public static void AddOrUpdate(Expression<Action> methodCall, string cronExpression, TimeZoneInfo timeZone = null, string queue = "default")
		{
			Job job = Job.FromExpression(methodCall);
			string recurringJobId = RecurringJob.GetRecurringJobId(job);
			RecurringJob.Instance.Value.AddOrUpdate(recurringJobId, job, cronExpression, timeZone ?? TimeZoneInfo.Utc, queue);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00005534 File Offset: 0x00003734
		public static void AddOrUpdate<T>(Expression<Action<T>> methodCall, string cronExpression, TimeZoneInfo timeZone = null, string queue = "default")
		{
			Job job = Job.FromExpression<T>(methodCall);
			string recurringJobId = RecurringJob.GetRecurringJobId(job);
			RecurringJob.Instance.Value.AddOrUpdate(recurringJobId, job, cronExpression, timeZone ?? TimeZoneInfo.Utc, queue);
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00005574 File Offset: 0x00003774
		public static void AddOrUpdate(string recurringJobId, Expression<Action> methodCall, Func<string> cronExpression, TimeZoneInfo timeZone = null, string queue = "default")
		{
			RecurringJob.AddOrUpdate(recurringJobId, methodCall, cronExpression(), timeZone, queue);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00005588 File Offset: 0x00003788
		public static void AddOrUpdate<T>(string recurringJobId, Expression<Action<T>> methodCall, Func<string> cronExpression, TimeZoneInfo timeZone = null, string queue = "default")
		{
			RecurringJob.AddOrUpdate<T>(recurringJobId, methodCall, cronExpression(), timeZone, queue);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000559C File Offset: 0x0000379C
		public static void AddOrUpdate(string recurringJobId, Expression<Action> methodCall, string cronExpression, TimeZoneInfo timeZone = null, string queue = "default")
		{
			Job job = Job.FromExpression(methodCall);
			RecurringJob.Instance.Value.AddOrUpdate(recurringJobId, job, cronExpression, timeZone ?? TimeZoneInfo.Utc, queue);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000055D8 File Offset: 0x000037D8
		public static void AddOrUpdate<T>(string recurringJobId, Expression<Action<T>> methodCall, string cronExpression, TimeZoneInfo timeZone = null, string queue = "default")
		{
			Job job = Job.FromExpression<T>(methodCall);
			RecurringJob.Instance.Value.AddOrUpdate(recurringJobId, job, cronExpression, timeZone ?? TimeZoneInfo.Utc, queue);
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00005614 File Offset: 0x00003814
		public static void AddOrUpdate(Expression<Func<Task>> methodCall, Func<string> cronExpression, TimeZoneInfo timeZone = null, string queue = "default")
		{
			RecurringJob.AddOrUpdate(methodCall, cronExpression(), timeZone, queue);
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00005624 File Offset: 0x00003824
		public static void AddOrUpdate<T>(Expression<Func<T, Task>> methodCall, Func<string> cronExpression, TimeZoneInfo timeZone = null, string queue = "default")
		{
			RecurringJob.AddOrUpdate<T>(methodCall, cronExpression(), timeZone, queue);
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00005634 File Offset: 0x00003834
		public static void AddOrUpdate(Expression<Func<Task>> methodCall, string cronExpression, TimeZoneInfo timeZone = null, string queue = "default")
		{
			Job job = Job.FromExpression(methodCall);
			string recurringJobId = RecurringJob.GetRecurringJobId(job);
			RecurringJob.Instance.Value.AddOrUpdate(recurringJobId, job, cronExpression, timeZone ?? TimeZoneInfo.Utc, queue);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00005674 File Offset: 0x00003874
		public static void AddOrUpdate<T>(Expression<Func<T, Task>> methodCall, string cronExpression, TimeZoneInfo timeZone = null, string queue = "default")
		{
			Job job = Job.FromExpression<T>(methodCall);
			string recurringJobId = RecurringJob.GetRecurringJobId(job);
			RecurringJob.Instance.Value.AddOrUpdate(recurringJobId, job, cronExpression, timeZone ?? TimeZoneInfo.Utc, queue);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x000056B4 File Offset: 0x000038B4
		public static void AddOrUpdate(string recurringJobId, Expression<Func<Task>> methodCall, Func<string> cronExpression, TimeZoneInfo timeZone = null, string queue = "default")
		{
			RecurringJob.AddOrUpdate(recurringJobId, methodCall, cronExpression(), timeZone, queue);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000056C8 File Offset: 0x000038C8
		public static void AddOrUpdate<T>(string recurringJobId, Expression<Func<T, Task>> methodCall, Func<string> cronExpression, TimeZoneInfo timeZone = null, string queue = "default")
		{
			RecurringJob.AddOrUpdate<T>(recurringJobId, methodCall, cronExpression(), timeZone, queue);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000056DC File Offset: 0x000038DC
		public static void AddOrUpdate(string recurringJobId, Expression<Func<Task>> methodCall, string cronExpression, TimeZoneInfo timeZone = null, string queue = "default")
		{
			Job job = Job.FromExpression(methodCall);
			RecurringJob.Instance.Value.AddOrUpdate(recurringJobId, job, cronExpression, timeZone ?? TimeZoneInfo.Utc, queue);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00005718 File Offset: 0x00003918
		public static void AddOrUpdate<T>(string recurringJobId, Expression<Func<T, Task>> methodCall, string cronExpression, TimeZoneInfo timeZone = null, string queue = "default")
		{
			Job job = Job.FromExpression<T>(methodCall);
			RecurringJob.Instance.Value.AddOrUpdate(recurringJobId, job, cronExpression, timeZone ?? TimeZoneInfo.Utc, queue);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00005754 File Offset: 0x00003954
		public static void RemoveIfExists(string recurringJobId)
		{
			RecurringJob.Instance.Value.RemoveIfExists(recurringJobId);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00005768 File Offset: 0x00003968
		public static void Trigger(string recurringJobId)
		{
			RecurringJob.Instance.Value.Trigger(recurringJobId);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0000577C File Offset: 0x0000397C
		private static string GetRecurringJobId(Job job)
		{
			return string.Format("{0}.{1}", job.Type.ToGenericTypeString(), job.Method.Name);
		}

		// Token: 0x04000060 RID: 96
		private static readonly Lazy<RecurringJobManager> Instance = new Lazy<RecurringJobManager>(() => new RecurringJobManager());
	}
}
