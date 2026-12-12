using System;
using Microsoft.Win32;

namespace System.Diagnostics
{
	/// <summary>Provides a set of methods and properties that you can use to accurately measure elapsed time.</summary>
	// Token: 0x02000505 RID: 1285
	[global::__DynamicallyInvokable]
	public class Stopwatch
	{
		// Token: 0x060030DE RID: 12510 RVA: 0x000DDFF4 File Offset: 0x000DC1F4
		static Stopwatch()
		{
			if (!SafeNativeMethods.QueryPerformanceFrequency(out Stopwatch.Frequency))
			{
				Stopwatch.IsHighResolution = false;
				Stopwatch.Frequency = 10000000L;
				Stopwatch.tickFrequency = 1.0;
				return;
			}
			Stopwatch.IsHighResolution = true;
			Stopwatch.tickFrequency = 10000000.0;
			Stopwatch.tickFrequency /= (double)Stopwatch.Frequency;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.Stopwatch" /> class.</summary>
		// Token: 0x060030DF RID: 12511 RVA: 0x000DE054 File Offset: 0x000DC254
		[global::__DynamicallyInvokable]
		public Stopwatch()
		{
			this.Reset();
		}

		/// <summary>Starts, or resumes, measuring elapsed time for an interval.</summary>
		// Token: 0x060030E0 RID: 12512 RVA: 0x000DE062 File Offset: 0x000DC262
		[global::__DynamicallyInvokable]
		public void Start()
		{
			if (!this.isRunning)
			{
				this.startTimeStamp = Stopwatch.GetTimestamp();
				this.isRunning = true;
			}
		}

		/// <summary>Initializes a new <see cref="T:System.Diagnostics.Stopwatch" /> instance, sets the elapsed time property to zero, and starts measuring elapsed time.</summary>
		/// <returns>A <see cref="T:System.Diagnostics.Stopwatch" /> that has just begun measuring elapsed time.</returns>
		// Token: 0x060030E1 RID: 12513 RVA: 0x000DE080 File Offset: 0x000DC280
		[global::__DynamicallyInvokable]
		public static Stopwatch StartNew()
		{
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			return stopwatch;
		}

		/// <summary>Stops measuring elapsed time for an interval.</summary>
		// Token: 0x060030E2 RID: 12514 RVA: 0x000DE09C File Offset: 0x000DC29C
		[global::__DynamicallyInvokable]
		public void Stop()
		{
			if (this.isRunning)
			{
				long timestamp = Stopwatch.GetTimestamp();
				long num = timestamp - this.startTimeStamp;
				this.elapsed += num;
				this.isRunning = false;
				if (this.elapsed < 0L)
				{
					this.elapsed = 0L;
				}
			}
		}

		/// <summary>Stops time interval measurement and resets the elapsed time to zero.</summary>
		// Token: 0x060030E3 RID: 12515 RVA: 0x000DE0E7 File Offset: 0x000DC2E7
		[global::__DynamicallyInvokable]
		public void Reset()
		{
			this.elapsed = 0L;
			this.isRunning = false;
			this.startTimeStamp = 0L;
		}

		/// <summary>Stops time interval measurement, resets the elapsed time to zero, and starts measuring elapsed time.</summary>
		// Token: 0x060030E4 RID: 12516 RVA: 0x000DE100 File Offset: 0x000DC300
		[global::__DynamicallyInvokable]
		public void Restart()
		{
			this.elapsed = 0L;
			this.startTimeStamp = Stopwatch.GetTimestamp();
			this.isRunning = true;
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Diagnostics.Stopwatch" /> timer is running.</summary>
		/// <returns>
		///   <see langword="true" /> if the <see cref="T:System.Diagnostics.Stopwatch" /> instance is currently running and measuring elapsed time for an interval; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x060030E5 RID: 12517 RVA: 0x000DE11C File Offset: 0x000DC31C
		[global::__DynamicallyInvokable]
		public bool IsRunning
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.isRunning;
			}
		}

		/// <summary>Gets the total elapsed time measured by the current instance.</summary>
		/// <returns>A read-only <see cref="T:System.TimeSpan" /> representing the total elapsed time measured by the current instance.</returns>
		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x060030E6 RID: 12518 RVA: 0x000DE124 File Offset: 0x000DC324
		[global::__DynamicallyInvokable]
		public TimeSpan Elapsed
		{
			[global::__DynamicallyInvokable]
			get
			{
				return new TimeSpan(this.GetElapsedDateTimeTicks());
			}
		}

		/// <summary>Gets the total elapsed time measured by the current instance, in milliseconds.</summary>
		/// <returns>A read-only long integer representing the total number of milliseconds measured by the current instance.</returns>
		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x060030E7 RID: 12519 RVA: 0x000DE131 File Offset: 0x000DC331
		[global::__DynamicallyInvokable]
		public long ElapsedMilliseconds
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.GetElapsedDateTimeTicks() / 10000L;
			}
		}

		/// <summary>Gets the total elapsed time measured by the current instance, in timer ticks.</summary>
		/// <returns>A read-only long integer representing the total number of timer ticks measured by the current instance.</returns>
		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x060030E8 RID: 12520 RVA: 0x000DE140 File Offset: 0x000DC340
		[global::__DynamicallyInvokable]
		public long ElapsedTicks
		{
			[global::__DynamicallyInvokable]
			get
			{
				return this.GetRawElapsedTicks();
			}
		}

		/// <summary>Gets the current number of ticks in the timer mechanism.</summary>
		/// <returns>A long integer representing the tick counter value of the underlying timer mechanism.</returns>
		// Token: 0x060030E9 RID: 12521 RVA: 0x000DE148 File Offset: 0x000DC348
		[global::__DynamicallyInvokable]
		public static long GetTimestamp()
		{
			if (Stopwatch.IsHighResolution)
			{
				long num = 0L;
				SafeNativeMethods.QueryPerformanceCounter(out num);
				return num;
			}
			return DateTime.UtcNow.Ticks;
		}

		// Token: 0x060030EA RID: 12522 RVA: 0x000DE178 File Offset: 0x000DC378
		private long GetRawElapsedTicks()
		{
			long num = this.elapsed;
			if (this.isRunning)
			{
				long timestamp = Stopwatch.GetTimestamp();
				long num2 = timestamp - this.startTimeStamp;
				num += num2;
			}
			return num;
		}

		// Token: 0x060030EB RID: 12523 RVA: 0x000DE1A8 File Offset: 0x000DC3A8
		private long GetElapsedDateTimeTicks()
		{
			long rawElapsedTicks = this.GetRawElapsedTicks();
			if (Stopwatch.IsHighResolution)
			{
				double num = (double)rawElapsedTicks;
				num *= Stopwatch.tickFrequency;
				return (long)num;
			}
			return rawElapsedTicks;
		}

		// Token: 0x040028C0 RID: 10432
		private const long TicksPerMillisecond = 10000L;

		// Token: 0x040028C1 RID: 10433
		private const long TicksPerSecond = 10000000L;

		// Token: 0x040028C2 RID: 10434
		private long elapsed;

		// Token: 0x040028C3 RID: 10435
		private long startTimeStamp;

		// Token: 0x040028C4 RID: 10436
		private bool isRunning;

		/// <summary>Gets the frequency of the timer as the number of ticks per second. This field is read-only.</summary>
		// Token: 0x040028C5 RID: 10437
		[global::__DynamicallyInvokable]
		public static readonly long Frequency;

		/// <summary>Indicates whether the timer is based on a high-resolution performance counter. This field is read-only.</summary>
		// Token: 0x040028C6 RID: 10438
		[global::__DynamicallyInvokable]
		public static readonly bool IsHighResolution;

		// Token: 0x040028C7 RID: 10439
		private static readonly double tickFrequency;
	}
}
