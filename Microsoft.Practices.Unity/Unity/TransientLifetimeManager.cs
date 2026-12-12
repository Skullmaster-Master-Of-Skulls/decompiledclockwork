using System;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// An <see cref="T:Microsoft.Practices.Unity.LifetimeManager" /> implementation that does nothing,
	/// thus ensuring that instances are created new every time.
	/// </summary>
	// Token: 0x0200008E RID: 142
	public class TransientLifetimeManager : LifetimeManager
	{
		/// <summary>
		/// Retrieve a value from the backing store associated with this Lifetime policy.
		/// </summary>
		/// <returns>the object desired, or null if no such object is currently stored.</returns>
		// Token: 0x0600029A RID: 666 RVA: 0x0000862B File Offset: 0x0000682B
		public override object GetValue()
		{
			return null;
		}

		/// <summary>
		/// Stores the given value into backing store for retrieval later.
		/// </summary>
		/// <param name="newValue">The object being stored.</param>
		// Token: 0x0600029B RID: 667 RVA: 0x0000862E File Offset: 0x0000682E
		public override void SetValue(object newValue)
		{
		}

		/// <summary>
		/// Remove the given object from backing store.
		/// </summary>
		// Token: 0x0600029C RID: 668 RVA: 0x00008630 File Offset: 0x00006830
		public override void RemoveValue()
		{
		}
	}
}
