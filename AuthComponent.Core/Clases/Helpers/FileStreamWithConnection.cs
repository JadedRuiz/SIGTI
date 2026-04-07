//using WNet.Connection;

//namespace AuthComponent.Core.Clases.Helpers
//{
//    public class FileStreamWithConnection : Stream
//    {
//        private readonly FileStream _fileStream;
//        private readonly NetworkConnection _connection;

//        public FileStreamWithConnection(FileStream fileStream, NetworkConnection connection)
//        {
//            _fileStream = fileStream;
//            _connection = connection;
//        }

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing)
//            {
//                _fileStream.Dispose();
//                _connection.Dispose();
//            }
//            base.Dispose(disposing);
//        }

//        public override bool CanRead => _fileStream.CanRead;
//        public override bool CanSeek => _fileStream.CanSeek;
//        public override bool CanWrite => _fileStream.CanWrite;
//        public override long Length => _fileStream.Length;
//        public override long Position { get => _fileStream.Position; set => _fileStream.Position = value; }

//        public override void Flush() => _fileStream.Flush();
//        public override int Read(byte[] buffer, int offset, int count) => _fileStream.Read(buffer, offset, count);
//        public override long Seek(long offset, SeekOrigin origin) => _fileStream.Seek(offset, origin);
//        public override void SetLength(long value) => _fileStream.SetLength(value);
//        public override void Write(byte[] buffer, int offset, int count) => _fileStream.Write(buffer, offset, count);
//    }
//}
