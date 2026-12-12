using System;

namespace Hangfire.Annotations
{
	/// <summary>
	/// Indicates that the method is contained in a type that implements
	/// <see cref="T:System.ComponentModel.INotifyPropertyChanged" /> interface
	/// and this method is used to notify that some property value changed
	/// </summary>
	/// <remarks>
	/// The method should be non-static and conform to one of the supported signatures:
	/// <list>
	/// <item><c>NotifyChanged(string)</c></item>
	/// <item><c>NotifyChanged(params string[])</c></item>
	/// <item><c>NotifyChanged{T}(Expression{Func{T}})</c></item>
	/// <item><c>NotifyChanged{T,U}(Expression{Func{T,U}})</c></item>
	/// <item><c>SetProperty{T}(ref T, T, string)</c></item>
	/// </list>
	/// </remarks>
	/// <example><code>
	/// public class Foo : INotifyPropertyChanged 
	/// {
	///     public event PropertyChangedEventHandler PropertyChanged;
	///     [NotifyPropertyChangedInvocator]
	///     protected virtual void NotifyChanged(string propertyName) { ... }
	///
	///     private string _name;
	///     public string Name {
	///         get { return _name; }
	///         set { _name = value; NotifyChanged("LastName"); /* Warning */ }
	///     }
	/// }
	/// </code>
	/// Examples of generated notifications:
	/// <list>
	/// <item><c>NotifyChanged("Property")</c></item>
	/// <item><c>NotifyChanged(() =&gt; Property)</c></item>
	/// <item><c>NotifyChanged((VM x) =&gt; x.Property)</c></item>
	/// <item><c>SetProperty(ref myField, value, "Property")</c></item>
	/// </list>
	/// </example>
	// Token: 0x02000095 RID: 149
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class NotifyPropertyChangedInvocatorAttribute : Attribute
	{
		// Token: 0x0600044A RID: 1098 RVA: 0x0000B1FC File Offset: 0x000093FC
		public NotifyPropertyChangedInvocatorAttribute()
		{
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0000B204 File Offset: 0x00009404
		public NotifyPropertyChangedInvocatorAttribute(string parameterName)
		{
			this.ParameterName = parameterName;
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x0000B214 File Offset: 0x00009414
		// (set) Token: 0x0600044D RID: 1101 RVA: 0x0000B21C File Offset: 0x0000941C
		public string ParameterName { get; private set; }
	}
}
