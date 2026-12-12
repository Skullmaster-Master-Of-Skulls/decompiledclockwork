using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000034 RID: 52
	internal static class AsyncUtils
	{
		// Token: 0x060003EB RID: 1003 RVA: 0x0000FC88 File Offset: 0x0000DE88
		internal static Task<bool> ToAsync(this bool value)
		{
			if (!value)
			{
				return AsyncUtils.False;
			}
			return AsyncUtils.True;
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0000FC98 File Offset: 0x0000DE98
		public static Task CancelIfRequestedAsync(this CancellationToken cancellationToken)
		{
			if (!cancellationToken.IsCancellationRequested)
			{
				return null;
			}
			return cancellationToken.FromCanceled();
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0000FCAB File Offset: 0x0000DEAB
		public static Task<T> CancelIfRequestedAsync<T>(this CancellationToken cancellationToken)
		{
			if (!cancellationToken.IsCancellationRequested)
			{
				return null;
			}
			return cancellationToken.FromCanceled<T>();
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0000FCBE File Offset: 0x0000DEBE
		public static Task FromCanceled(this CancellationToken cancellationToken)
		{
			return new Task(delegate
			{
			}, cancellationToken);
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0000FCE5 File Offset: 0x0000DEE5
		public static Task<T> FromCanceled<T>(this CancellationToken cancellationToken)
		{
			return new Task<T>(() => default(T), cancellationToken);
		}

		// Token: 0x060003F0 RID: 1008 RVA: 0x0000FD0C File Offset: 0x0000DF0C
		public static Task WriteAsync(this TextWriter writer, char value, CancellationToken cancellationToken)
		{
			if (!cancellationToken.IsCancellationRequested)
			{
				return writer.WriteAsync(value);
			}
			return cancellationToken.FromCanceled();
		}

		// Token: 0x060003F1 RID: 1009 RVA: 0x0000FD25 File Offset: 0x0000DF25
		public static Task WriteAsync(this TextWriter writer, string value, CancellationToken cancellationToken)
		{
			if (!cancellationToken.IsCancellationRequested)
			{
				return writer.WriteAsync(value);
			}
			return cancellationToken.FromCanceled();
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0000FD3E File Offset: 0x0000DF3E
		public static Task WriteAsync(this TextWriter writer, char[] value, int start, int count, CancellationToken cancellationToken)
		{
			if (!cancellationToken.IsCancellationRequested)
			{
				return writer.WriteAsync(value, start, count);
			}
			return cancellationToken.FromCanceled();
		}

		// Token: 0x060003F3 RID: 1011 RVA: 0x0000FD5A File Offset: 0x0000DF5A
		public static Task<int> ReadAsync(this TextReader reader, char[] buffer, int index, int count, CancellationToken cancellationToken)
		{
			if (!cancellationToken.IsCancellationRequested)
			{
				return reader.ReadAsync(buffer, index, count);
			}
			return cancellationToken.FromCanceled<int>();
		}

		// Token: 0x0400013B RID: 315
		public static readonly Task<bool> False = Task.FromResult<bool>(false);

		// Token: 0x0400013C RID: 316
		public static readonly Task<bool> True = Task.FromResult<bool>(true);

		// Token: 0x0400013D RID: 317
		internal static readonly Task CompletedTask = Task.Delay(0);
	}
}
