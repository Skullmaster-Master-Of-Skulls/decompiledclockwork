using System;

namespace MailBee
{
	/// <summary>
	/// When implemented by an exception class, indicates the exception is fatal and the component
	/// is no longer usable in the current state, so that any active tasks must be finished as soon as possible.
	/// </summary>
	/// <value>Typical examples of fatal errors are: the operation is aborted by the user,
	/// no valid license is assigned to the component, etc.</value>
	// Token: 0x0200001E RID: 30
	public interface IMailBeeFatalException
	{
	}
}
