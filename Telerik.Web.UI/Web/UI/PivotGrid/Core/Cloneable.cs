using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.Serialization;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Defines an object that has a modifiable state and a read-only state. Classes that derive from <see cref="T:Telerik.Web.UI.PivotGrid.Core.Cloneable" /> can clone themselves. 
	/// </summary>
	// Token: 0x02000678 RID: 1656
	[DataContract]
	public abstract class Cloneable
	{
		/// <summary>
		/// Creates a new instance of the <see cref="T:Telerik.Web.UI.PivotGrid.Core.Cloneable" />, making deep copies of the object's values.
		/// </summary>
		/// <returns>A clone of the current object.</returns>
		// Token: 0x06003C75 RID: 15477 RVA: 0x000C3CB0 File Offset: 0x000C1EB0
		public Cloneable Clone()
		{
			Cloneable cloneable = this.CreateInstance();
			cloneable.CloneCore(this);
			return cloneable;
		}

		/// <summary>
		/// When implemented in a derived class, creates a new instance of the <see cref="T:Telerik.Web.UI.PivotGrid.Core.Cloneable" /> derived class. 
		/// </summary>
		/// <returns>New instance for cloning.</returns>
		/// <remarks>Do not call this method directly (except when calling base in an implementation). This method is called internally by the <see cref="M:Telerik.Web.UI.PivotGrid.Core.Cloneable.Clone" /> method whenever a new instance of the <see cref="T:Telerik.Web.UI.PivotGrid.Core.Cloneable" /> is created.
		/// Notes to Inheritors.
		/// Every <see cref="T:Telerik.Web.UI.PivotGrid.Core.Cloneable" /> derived class must implement this method. A typical implementation is to simply call the default constructor and return the result. 
		/// </remarks>
		// Token: 0x06003C76 RID: 15478
		protected abstract Cloneable CreateInstanceCore();

		/// <summary>
		/// Makes the instance a clone (deep copy) of the specified <see cref="T:Telerik.Web.UI.PivotGrid.Core.Cloneable" />.
		/// </summary>
		/// <param name="source">The object to clone.</param>
		/// <remarks>Notes to Inheritors
		/// If you derive from <see cref="T:Telerik.Web.UI.PivotGrid.Core.Cloneable" />, you may need to override this method to copy all properties.
		/// It is essential that all implementations call the base implementation of this method (if you don't call base you should manually copy all needed properties including base properties).
		/// </remarks>
		// Token: 0x06003C77 RID: 15479
		protected abstract void CloneCore(Cloneable source);

		// Token: 0x06003C78 RID: 15480 RVA: 0x000C3CCC File Offset: 0x000C1ECC
		private Cloneable CreateInstance()
		{
			Cloneable cloneable = this.CreateInstanceCore();
			Cloneable.VerifyInstance(this, cloneable);
			return cloneable;
		}

		// Token: 0x06003C79 RID: 15481 RVA: 0x000C3CE8 File Offset: 0x000C1EE8
		[SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "CreateInstance", Justification = "Design choice.")]
		private static void VerifyInstance(Cloneable original, Cloneable newInstance)
		{
			if (newInstance == null)
			{
				throw new ArgumentNullException("newInstance");
			}
			if (original == newInstance)
			{
				throw new InvalidOperationException("CreateInstance should not return the same instance as the original.");
			}
		}

		/// <summary>
		/// If source is null - returns default(<typeparamref name="T" />).
		/// If source is not null makes a copy of type <typeparamref name="T" />.
		/// If the copy is from a different type throws appropriate exception.
		/// </summary>
		/// <typeparam name="T">The expected copy type.</typeparam>
		/// <param name="source">The source that is about to be copied.</param>
		/// <returns>Clone of <paramref name="source" /> of type <typeparamref name="T" />. If source is null - default(<typeparamref name="T" />).</returns>
		// Token: 0x06003C7A RID: 15482 RVA: 0x000C3D08 File Offset: 0x000C1F08
		internal static T CloneOrDefault<T>(T source) where T : Cloneable
		{
			if (source == null)
			{
				return default(T);
			}
			Cloneable cloneable = source.Clone();
			if (cloneable == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Clone of {0} returned null. Type of {1} or derived type expected.", new object[]
				{
					source.GetType(),
					typeof(T)
				}));
			}
			T t = cloneable as T;
			if (t == null)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Cloneable of type {0} resulted into a clone of type {1}. Type of {2} or derived type expected.", new object[]
				{
					source.GetType(),
					cloneable.GetType(),
					typeof(T)
				}));
			}
			return t;
		}
	}
}
