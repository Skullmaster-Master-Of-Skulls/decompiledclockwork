using System;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// This is a custom lifetime manager that acts like <see cref="T:Microsoft.Practices.Unity.TransientLifetimeManager" />,
	/// but also provides a signal to the default build plan, marking the type so that
	/// instances are reused across the build up object graph.
	/// </summary>
	// Token: 0x02000023 RID: 35
	public class PerResolveLifetimeManager : LifetimeManager
	{
		/// <summary>
		/// Construct a new <see cref="T:Microsoft.Practices.Unity.PerResolveLifetimeManager" /> object that does not
		/// itself manage an instance.
		/// </summary>
		// Token: 0x0600007D RID: 125 RVA: 0x0000313D File Offset: 0x0000133D
		public PerResolveLifetimeManager()
		{
		}

		/// <summary>
		/// Construct a new <see cref="T:Microsoft.Practices.Unity.PerResolveLifetimeManager" /> object that stores the
		/// give value. This value will be returned by <see cref="M:Microsoft.Practices.Unity.LifetimeManager.GetValue" />
		/// but is not stored in the lifetime manager, nor is the value disposed.
		/// This Lifetime manager is intended only for internal use, which is why the
		/// normal <see cref="M:Microsoft.Practices.Unity.LifetimeManager.SetValue(System.Object)" /> method is not used here.
		/// </summary>
		/// <param name="value">Value to store.</param>
		// Token: 0x0600007E RID: 126 RVA: 0x00003145 File Offset: 0x00001345
		internal PerResolveLifetimeManager(object value)
		{
			this.value = value;
		}

		/// <summary>
		/// Retrieve a value from the backing store associated with this Lifetime policy.
		/// </summary>
		/// <returns>the object desired, or null if no such object is currently stored.</returns>
		// Token: 0x0600007F RID: 127 RVA: 0x00003154 File Offset: 0x00001354
		public override object GetValue()
		{
			return this.value;
		}

		/// <summary>
		/// Stores the given value into backing store for retrieval later. In this class,
		/// this is a noop, since it has special hooks down in the guts.
		/// </summary>
		/// <param name="newValue">The object being stored.</param>
		// Token: 0x06000080 RID: 128 RVA: 0x0000315C File Offset: 0x0000135C
		public override void SetValue(object newValue)
		{
		}

		/// <summary>
		/// Remove the given object from backing store. Noop in this class.
		/// </summary>
		// Token: 0x06000081 RID: 129 RVA: 0x0000315E File Offset: 0x0000135E
		public override void RemoveValue()
		{
		}

		// Token: 0x0400001B RID: 27
		private readonly object value;
	}
}
