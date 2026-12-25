using System;
using System.Collections.Generic;
using System.Text;

namespace Tests
{
    internal sealed class TemporaryDirectory : IDisposable
    {
        public string FullPath { get; }

        public TemporaryDirectory()
        {
            FullPath = Directory.CreateTempSubdirectory().FullName;
        }

        public void Dispose()
        {
            Directory.Delete(FullPath, recursive: true);
        }
    }
}
