using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;

namespace RxjhServer
{
    [Serializable]
    public class ThreadSafeDictionary<TKey, TValue> :
      IThreadSafeDictionary<TKey, TValue>,
      IDictionary<TKey, TValue>,
      ICollection<KeyValuePair<TKey, TValue>>,
      IEnumerable<KeyValuePair<TKey, TValue>>,
      IEnumerable,
      IDisposable
    {
        private IDictionary<TKey, TValue> dict = (IDictionary<TKey, TValue>)new Dictionary<TKey, TValue>();
        [NonSerialized]
        private ReaderWriterLockSlim dictionaryLock = Locks.GetLockInstance(LockRecursionPolicy.NoRecursion);

        public void Dispose()
        {
            if (this.dictionaryLock != null)
            {
                this.dictionaryLock.Dispose();
                this.dictionaryLock = (ReaderWriterLockSlim)null;
            }
            if (this.dict == null)
                return;
            this.dict.Clear();
            this.dict = (IDictionary<TKey, TValue>)null;
        }

        public void RemoveSafe(TKey key)
        {
            using (new ReadLock(this.dictionaryLock))
            {
                if (!this.dict.ContainsKey(key))
                    return;
                using (new WriteLock(this.dictionaryLock))
                    this.dict.Remove(key);
            }
        }

        public void MergeSafe(TKey key, TValue newValue)
        {
            using (new WriteLock(this.dictionaryLock))
            {
                if (this.dict.ContainsKey(key))
                    this.dict.Remove(key);
                this.dict.Add(key, newValue);
            }
        }

        public virtual bool Remove(TKey key)
        {
            using (new WriteLock(this.dictionaryLock))
                return this.dict.Remove(key);
        }

        public virtual bool ContainsKey(TKey key)
        {
            using (new ReadOnlyLock(this.dictionaryLock))
                return this.dict.ContainsKey(key);
        }

        public virtual bool TryGetValue(TKey key, out TValue value)
        {
            using (new ReadOnlyLock(this.dictionaryLock))
                return this.dict.TryGetValue(key, out value);
        }

        public virtual TValue this[TKey key]
        {
            get
            {
                using (new ReadOnlyLock(this.dictionaryLock))
                    return this.dict[key];
            }
            set
            {
                using (new WriteLock(this.dictionaryLock))
                    this.dict[key] = value;
            }
        }

        public virtual ICollection<TKey> Keys
        {
            get
            {
                using (new ReadOnlyLock(this.dictionaryLock))
                    return (ICollection<TKey>)new List<TKey>((IEnumerable<TKey>)this.dict.Keys);
            }
        }

        public virtual ICollection<TValue> Values
        {
            get
            {
                using (new ReadOnlyLock(this.dictionaryLock))
                    return (ICollection<TValue>)new List<TValue>((IEnumerable<TValue>)this.dict.Values);
            }
        }

        public virtual void Clear()
        {
            using (new WriteLock(this.dictionaryLock))
                this.dict.Clear();
        }

        public virtual int Count
        {
            get
            {
                using (new ReadOnlyLock(this.dictionaryLock))
                    return this.dict.Count;
            }
        }

        public virtual bool Contains(KeyValuePair<TKey, TValue> item)
        {
            using (new ReadOnlyLock(this.dictionaryLock))
                return this.dict.Contains(item);
        }

        public virtual void Add(KeyValuePair<TKey, TValue> item)
        {
            using (new WriteLock(this.dictionaryLock))
                this.dict.Add(item);
        }

        public virtual void Add(TKey key, TValue value)
        {
            using (new WriteLock(this.dictionaryLock))
                this.dict.Add(key, value);
        }

        public virtual bool Remove(KeyValuePair<TKey, TValue> item)
        {
            using (new WriteLock(this.dictionaryLock))
                return ((ICollection<KeyValuePair<TKey, TValue>>)this.dict).Remove(item);
        }

        public virtual void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
        {
            using (new ReadOnlyLock(this.dictionaryLock))
                this.dict.CopyTo(array, arrayIndex);
        }

        public virtual bool IsReadOnly
        {
            get
            {
                using (new ReadOnlyLock(this.dictionaryLock))
                    return this.dict.IsReadOnly;
            }
        }

        public virtual IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            throw new NotSupportedException("Cannot enumerate a threadsafe dictionary.  Instead, enumerate the keys or values collection");
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            throw new NotSupportedException("Cannot enumerate a threadsafe dictionary.  Instead, enumerate the keys or values collection");
        }
    }
}
