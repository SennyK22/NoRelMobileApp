using LiteDB;
using NoRel.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NoRel.Services
{
    public class NotesRepository : IDisposable
    {
        private readonly LiteDatabase _db;
        private readonly ILiteCollection<Note> _notes;

        public NotesRepository()
        {
            var path = Path.Combine(FileSystem.AppDataDirectory, "notes.db");
            _db = new LiteDatabase(path);
            _notes = _db.GetCollection<Note>("notes");

            _notes.EnsureIndex(n => n.Title);
            _notes.EnsureIndex(n => n.Tags);
            _notes.EnsureIndex(n => n.IsFavorite);
        }

        public List<Note> GetAll() =>
            _notes.FindAll().OrderByDescending(n => n.UpdatedAt).ToList();

        public List<Note> GetFavorites() =>
            _notes.Find(n => n.IsFavorite)
                  .OrderByDescending(n => n.UpdatedAt)
                  .ToList();

        public List<Note> Search(string text)
        {
            text = text.ToLower();

            var all = _notes.FindAll().ToList();

            return all.Where(n =>
                (!string.IsNullOrWhiteSpace(n.Title) && n.Title.ToLower().Contains(text)) ||
                (n.Tags != null && n.Tags.Any(t => t.ToLower().Contains(text)))
            )
            .OrderByDescending(n => n.UpdatedAt)
            .ToList();
        }

        public void Add(Note note)
        {
            note.Id = ObjectId.NewObjectId();
            note.CreatedAt = DateTime.Now;
            note.UpdatedAt = note.CreatedAt;
            _notes.Insert(note);
            Debug.WriteLine("INSERTED: " + note.Id);
        }

        public void Update(Note note)
        {
            note.UpdatedAt = DateTime.Now;
            _notes.Update(note);
        }

        public void Delete(ObjectId id) => _notes.Delete(id);

        public void AddAttachment(Note note, string filePath, string mime)
        {
            var fs = _db.FileStorage;
            var id = $"note/{note.Id}/{Guid.NewGuid()}";

            using var stream = File.OpenRead(filePath);
            fs.Upload(id, Path.GetFileName(filePath), stream);

            note.Attachments.Add(new AttachmentRef
            {
                Id = id,
                FileName = Path.GetFileName(filePath),
                MimeType = mime,
                AddedAt = DateTime.Now
            });

            Update(note);
        }
        public void DeleteAttachment(AttachmentRef attachment)
        {
            // usuń plik z FileStorage
            _db.FileStorage.Delete(attachment.Id);

            // usuń z notatki
            var note = _notes.FindOne(n => n.Attachments.Any(a => a.Id == attachment.Id));

            if (note != null)
            {
                var att = note.Attachments.FirstOrDefault(a => a.Id == attachment.Id);
                if (att != null)
                {
                    note.Attachments.Remove(att);
                    Update(note);
                }
            }
        }

        public Stream OpenAttachment(string id)
        {
            var fs = _db.FileStorage;
            var info = fs.FindById(id);
            var ms = new MemoryStream();
            info.CopyTo(ms);
            ms.Position = 0;
            return ms;
        }
        public async Task<string> ExportAttachmentToTempAsync(string id, string fileName)
        {
            var fs = _db.FileStorage;
            var info = fs.FindById(id);
            if (info == null) return null;

            var tempPath = Path.Combine(FileSystem.CacheDirectory, fileName);

            using var file = File.Create(tempPath);
            using var stream = info.OpenRead();
            await stream.CopyToAsync(file);

            return tempPath;
        }

        public void Dispose() => _db?.Dispose();
    }
}
