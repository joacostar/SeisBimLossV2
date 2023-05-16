using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PactHelper.Classes
{
    public sealed class ExtendedStringWriter : StringWriter
    {
        private readonly Encoding stringWriterEncoding;
        public ExtendedStringWriter(StringBuilder builder, Encoding desiredEncoding)
            : base(builder)
        {
            stringWriterEncoding = desiredEncoding;
        }

        public override Encoding Encoding
        {
            get
            {
                return stringWriterEncoding;
            }
        }
    }
}
