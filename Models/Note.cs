using LiteDB;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NoRel.Models
{
    public class Note
    {
        [BsonId]
        public ObjectId Id { get; set; }

        public string Title { get; set; } = "";
        public string Content { get; set; } = "";

        public List<string> Tags { get; set; } = new();

        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public bool IsFavorite { get; set; }

        public ObservableCollection<AttachmentRef> Attachments { get; set; } = new();

        [BsonIgnore]
        public string Preview => Content.Length > 80 ? Content[..80] + "..." : Content;
    }
}
