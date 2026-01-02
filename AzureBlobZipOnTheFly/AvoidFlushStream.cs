using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace AzureBlobZipOnTheFly
{
    public class AvoidFlushStream : Stream
    {
        private readonly Stream source;
        private bool disposed;

        public AvoidFlushStream(Stream source)
        {
            this.source = source;
        }

        public override bool CanRead => source.CanRead;
        public override bool CanSeek => source.CanSeek;
        public override bool CanWrite => source.CanWrite;
        public override long Length => source.Length;
        public override long Position 
        { 
            get => source.Position; 
            set => source.Position = value; 
        }

        public override void Flush()
        {
            //Console.WriteLine("Not gonna flush");
        }

        public override Task FlushAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public override int Read(byte[] buffer, int offset, int count)
        {
            return source.Read(buffer,offset,count);
        }

        public override long Seek(long offset, SeekOrigin origin)
        {
            return source.Seek(offset, origin);
        }

        public override void SetLength(long value)
        {
            source.SetLength(value);
        }

        public override void Write(byte[] buffer, int offset, int count)
        {
            source.Write(buffer, offset, count);
        }

        public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        {
            return source.WriteAsync(buffer, offset, count, cancellationToken);
        }

        public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
        {
            return source.WriteAsync(buffer, cancellationToken);
        }

        public override ValueTask DisposeAsync()
        {
            return source.DisposeAsync();
        }

        public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
        {
            return source.ReadAsync(buffer, offset, count, cancellationToken);
        }

        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            return source.ReadAsync(buffer, cancellationToken);
        }

        protected override void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    source.Dispose();
                }
                else
                {
                    base.Dispose(false);
                }
                disposed = true;
            }
        }
    }
}
