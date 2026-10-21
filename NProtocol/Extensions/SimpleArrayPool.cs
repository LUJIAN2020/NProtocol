using System;
using System.Collections.Generic;

namespace NProtocol.Extensions
{
    public sealed class SimpleArrayPool<T>
    {
        private const int MinBucketSize = 16;
        private const int MaxBucketSize = 1 << 20;
        private const int MinBucketPower = 4;
        private const int MaxBucketPower = 20;
        private const int BucketCount = MaxBucketPower - MinBucketPower + 1;
        private readonly Bucket[] _buckets;
        private sealed class Bucket
        {
            public readonly object SyncRoot = new object();
            public readonly Stack<T[]> Arrays = new Stack<T[]>();
            public readonly int Capacity;
            public Bucket(int capacity)
            {
                Capacity = capacity;
            }
        }
        public static SimpleArrayPool<T> Shared { get; } = new SimpleArrayPool<T>();
        public SimpleArrayPool(int maxArraysPerBucket = 8)
        {
            if (maxArraysPerBucket < 0)
                throw new ArgumentOutOfRangeException(nameof(maxArraysPerBucket));

            _buckets = new Bucket[BucketCount];
            for (int i = 0; i < BucketCount; i++)
            {
                _buckets[i] = new Bucket(maxArraysPerBucket);
            }
        }
        public T[] Rent(int minLength)
        {
            if (minLength < 0)
                throw new ArgumentOutOfRangeException(nameof(minLength));

            if (minLength == 0)
                minLength = 1;

            int bucketSize = GetBucketSize(minLength);
            if (bucketSize == 0)
                return new T[minLength];

            Bucket bucket = GetBucket(bucketSize);
            lock (bucket.SyncRoot)
            {
                if (bucket.Arrays.Count > 0)
                    return bucket.Arrays.Pop();
            }

            return new T[bucketSize];
        }
        public void Return(T[] array, bool clearArray = false)
        {
            if (array == null)
                throw new ArgumentNullException(nameof(array));

            int bucketSize = GetBucketSize(array.Length);
            if (bucketSize == 0 || bucketSize != array.Length)
                return;

            Bucket bucket = GetBucket(bucketSize);
            lock (bucket.SyncRoot)
            {
                if (bucket.Arrays.Count >= bucket.Capacity)
                    return;
                if (clearArray)
                    Array.Clear(array, 0, array.Length);
                bucket.Arrays.Push(array);
            }
        }
        private static int GetBucketSize(int minLength)
        {
            if (minLength <= MinBucketSize)
                return MinBucketSize;
            if (minLength > MaxBucketSize)
                return 0;
            int size = MinBucketSize;
            while (size < minLength)
                size <<= 1;
            return size;
        }
        private Bucket GetBucket(int size)
        {
            int index = 0;
            int current = MinBucketSize;
            while (current < size)
            {
                current <<= 1;
                index++;
            }
            return _buckets[index];
        }
    }
}
