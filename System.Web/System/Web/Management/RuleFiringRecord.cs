using System;
using System.Threading;
using System.Web.Configuration;

namespace System.Web.Management
{
	/// <summary>Represents the firing record for an event that derives from the <see cref="T:System.Web.Management.WebManagementEvent" /> class and implements the <see cref="T:System.Web.Management.IWebEventCustomEvaluator" /> interface.</summary>
	// Token: 0x0200019E RID: 414
	public sealed class RuleFiringRecord
	{
		/// <summary>Gets the last time that the event was last fired.</summary>
		/// <returns>A <see cref="T:System.DateTime" /> object representing when the event was last fired.</returns>
		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x060015E0 RID: 5600 RVA: 0x000435CE File Offset: 0x000417CE
		public DateTime LastFired
		{
			get
			{
				return this._lastFired;
			}
		}

		/// <summary>Gets the total number of times that the event has been raised.</summary>
		/// <returns>The total number of times the event has been raised.</returns>
		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x060015E1 RID: 5601 RVA: 0x000435D6 File Offset: 0x000417D6
		public int TimesRaised
		{
			get
			{
				return this._timesRaised;
			}
		}

		// Token: 0x060015E2 RID: 5602 RVA: 0x000435DE File Offset: 0x000417DE
		internal RuleFiringRecord(HealthMonitoringSectionHelper.RuleInfo ruleInfo)
		{
			this._ruleInfo = ruleInfo;
			this._lastFired = DateTime.MinValue;
			this._timesRaised = 0;
			this._updatingLastFired = 0;
		}

		// Token: 0x060015E3 RID: 5603 RVA: 0x00043608 File Offset: 0x00041808
		private void UpdateLastFired(DateTime now, bool alreadyLocked)
		{
			TimeSpan timeSpan = now - this._lastFired;
			if (timeSpan < RuleFiringRecord.TS_ONE_SECOND)
			{
				return;
			}
			if (!alreadyLocked)
			{
				if (Interlocked.CompareExchange(ref this._updatingLastFired, 1, 0) != 0)
				{
					return;
				}
				try
				{
					this._lastFired = now;
					return;
				}
				finally
				{
					Interlocked.Exchange(ref this._updatingLastFired, 0);
				}
			}
			this._lastFired = now;
		}

		// Token: 0x060015E4 RID: 5604 RVA: 0x00043670 File Offset: 0x00041870
		internal bool CheckAndUpdate(WebBaseEvent eventRaised)
		{
			DateTime now = DateTime.Now;
			HealthMonitoringManager healthMonitoringManager = HealthMonitoringManager.Manager();
			int num = Interlocked.Increment(ref this._timesRaised);
			if (healthMonitoringManager == null)
			{
				return false;
			}
			if (this._ruleInfo._customEvaluatorType != null)
			{
				IWebEventCustomEvaluator webEventCustomEvaluator = (IWebEventCustomEvaluator)healthMonitoringManager._sectionHelper._customEvaluatorInstances[this._ruleInfo._customEvaluatorType];
				try
				{
					eventRaised.PreProcessEventInit();
					if (!webEventCustomEvaluator.CanFire(eventRaised, this))
					{
						return false;
					}
				}
				catch
				{
					return false;
				}
			}
			if (num < this._ruleInfo._minInstances)
			{
				return false;
			}
			if (num > this._ruleInfo._maxLimit)
			{
				return false;
			}
			if (this._ruleInfo._minInterval == TimeSpan.Zero)
			{
				this.UpdateLastFired(now, false);
				return true;
			}
			if (now - this._lastFired <= this._ruleInfo._minInterval)
			{
				return false;
			}
			bool flag2;
			lock (this)
			{
				if (now - this._lastFired <= this._ruleInfo._minInterval)
				{
					flag2 = false;
				}
				else
				{
					this.UpdateLastFired(now, true);
					flag2 = true;
				}
			}
			return flag2;
		}

		// Token: 0x04001668 RID: 5736
		internal DateTime _lastFired;

		// Token: 0x04001669 RID: 5737
		internal int _timesRaised;

		// Token: 0x0400166A RID: 5738
		internal int _updatingLastFired;

		// Token: 0x0400166B RID: 5739
		private static TimeSpan TS_ONE_SECOND = new TimeSpan(0, 0, 1);

		// Token: 0x0400166C RID: 5740
		internal HealthMonitoringSectionHelper.RuleInfo _ruleInfo;
	}
}
