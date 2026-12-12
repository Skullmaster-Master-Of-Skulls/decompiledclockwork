using System;
using System.Data.Common;

namespace System.Data.ProviderBase
{
	// Token: 0x020002CF RID: 719
	internal class TimeoutTimer
	{
		// Token: 0x06002B55 RID: 11093 RVA: 0x0011D784 File Offset: 0x0011CB84
		internal static TimeoutTimer StartSecondsTimeout(int seconds)
		{
			TimeoutTimer timeoutTimer = new TimeoutTimer();
			timeoutTimer.SetTimeoutSeconds(seconds);
			return timeoutTimer;
		}

		// Token: 0x06002B56 RID: 11094 RVA: 0x0011D7A0 File Offset: 0x0011CBA0
		internal static TimeoutTimer StartMillisecondsTimeout(long milliseconds)
		{
			TimeoutTimer timeoutTimer = new TimeoutTimer();
			timeoutTimer._originalTimerTicks = milliseconds * 10000L;
			timeoutTimer._timerExpire = checked(ADP.TimerCurrent() + timeoutTimer._originalTimerTicks);
			timeoutTimer._isInfiniteTimeout = false;
			return timeoutTimer;
		}

		// Token: 0x06002B57 RID: 11095 RVA: 0x0011D7DC File Offset: 0x0011CBDC
		internal void SetTimeoutSeconds(int seconds)
		{
			if (TimeoutTimer.InfiniteTimeout == (long)seconds)
			{
				this._isInfiniteTimeout = true;
				return;
			}
			this._originalTimerTicks = ADP.TimerFromSeconds(seconds);
			this._timerExpire = checked(ADP.TimerCurrent() + this._originalTimerTicks);
			this._isInfiniteTimeout = false;
		}

		// Token: 0x06002B58 RID: 11096 RVA: 0x0011D820 File Offset: 0x0011CC20
		internal void Reset()
		{
			if (TimeoutTimer.InfiniteTimeout == this._originalTimerTicks)
			{
				this._isInfiniteTimeout = true;
				return;
			}
			this._timerExpire = checked(ADP.TimerCurrent() + this._originalTimerTicks);
			this._isInfiniteTimeout = false;
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06002B59 RID: 11097 RVA: 0x0011D85C File Offset: 0x0011CC5C
		internal bool IsExpired
		{
			get
			{
				return !this.IsInfinite && ADP.TimerHasExpired(this._timerExpire);
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06002B5A RID: 11098 RVA: 0x0011D880 File Offset: 0x0011CC80
		internal bool IsInfinite
		{
			get
			{
				return this._isInfiniteTimeout;
			}
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06002B5B RID: 11099 RVA: 0x0011D894 File Offset: 0x0011CC94
		internal long LegacyTimerExpire
		{
			get
			{
				if (!this._isInfiniteTimeout)
				{
					return this._timerExpire;
				}
				return long.MaxValue;
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06002B5C RID: 11100 RVA: 0x0011D8BC File Offset: 0x0011CCBC
		internal long MillisecondsRemaining
		{
			get
			{
				long num;
				if (this._isInfiniteTimeout)
				{
					num = long.MaxValue;
				}
				else
				{
					num = ADP.TimerRemainingMilliseconds(this._timerExpire);
					if (0L > num)
					{
						num = 0L;
					}
				}
				return num;
			}
		}

		// Token: 0x04001BC5 RID: 7109
		private long _timerExpire;

		// Token: 0x04001BC6 RID: 7110
		private bool _isInfiniteTimeout;

		// Token: 0x04001BC7 RID: 7111
		private long _originalTimerTicks;

		// Token: 0x04001BC8 RID: 7112
		internal static readonly long InfiniteTimeout;
	}
}
