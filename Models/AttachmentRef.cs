using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NoRel.Models
{
    public class AttachmentRef
    {
        public string Id { get; set; }
        public string FileName { get; set; }
        public string MimeType { get; set; }
        public DateTime AddedAt { get; set; }
        public string LocalPath { get; set; }
        public bool IsTemporary => !string.IsNullOrEmpty(LocalPath);
    }
}
