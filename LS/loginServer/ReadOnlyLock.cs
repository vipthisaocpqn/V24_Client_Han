using System.Threading;

namespace loginServer
{
	public class ReadOnlyLock : BaseLock
	{
		public ReadOnlyLock(ReaderWriterLockSlim locks)
			: base(locks)
		{
			Locks.GetReadOnlyLock(_Locks);
		}

		public override void Dispose()
		{
			Locks.ReleaseReadOnlyLock(_Locks);
		}
	}
}
