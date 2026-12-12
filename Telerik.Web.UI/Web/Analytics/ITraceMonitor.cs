using System;

namespace Telerik.Web.Analytics
{
	/// <summary>
	/// This interface represents a monitor which receives trace events from RadControls. You can implement it if you need to
	/// receive trace events from the controls used in your application.
	/// </summary>
	// Token: 0x0200047F RID: 1151
	public interface ITraceMonitor
	{
		/// <summary>
		/// This method is called when a feature is initiated.
		/// </summary>
		/// <param name="feature">The feature that was initiated.</param>
		// Token: 0x06002924 RID: 10532
		void TrackFeatureStart(IFeatureSignature feature);

		/// <summary>
		/// Traces an error in a specified feature.
		/// </summary>
		/// <param name="feature">The error that occurred.</param>
		/// <param name="exception"> The feature in which the error occurred. It will be then passed as a context strign to the EQATEC monitor</param>
		// Token: 0x06002925 RID: 10533
		void TrackError(Exception exception, IFeatureSignature feature);

		/// <summary>
		/// Traces an error in a specified feature.
		/// </summary>
		/// <param name="exception">The feature in which the error occurred.</param>
		// Token: 0x06002926 RID: 10534
		void TrackError(Exception exception);

		/// <summary>
		/// This method is called when a value connected with a specific feature is tracked.
		/// </summary>
		/// <param name="feature">The feature that produced the value.</param>
		/// <param name="value">The value that was tracked by the feature.</param>
		// Token: 0x06002927 RID: 10535
		void TrackValue(IFeatureSignature feature, long value);

		/// <summary>
		/// This method is called when a feature finishes execution.
		/// </summary>
		/// <param name="feature">The feature that finished.</param>
		// Token: 0x06002928 RID: 10536
		void TrackFeatureEnd(IFeatureSignature feature);

		/// <summary>
		/// This method is called when a feature is canceled.
		/// </summary>
		/// <param name="feature">The feature that was canceled.</param>
		// Token: 0x06002929 RID: 10537
		void TrackFeatureCancel(IFeatureSignature feature);

		/// <summary>
		/// This method is called when an atomic feature is executed.
		/// </summary>
		/// <param name="feature">The feature to be tracked.</param>
		// Token: 0x0600292A RID: 10538
		void TrackAtomicFeature(string feature);
	}
}
