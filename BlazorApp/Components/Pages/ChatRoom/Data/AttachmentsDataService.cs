using BlazorApp.Components.Pages.ChatRoom.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp.Components.Pages.ChatRoom;

public class AttachmentsDataService : IDisposable
{
	AttachmentsDbContext? DbContext
	{
		get => field ??= CreateDb();
		set;
	}

	public int? Add(AttachmentEntity attachment)
	{
		DbContext!.Attachments.Add(attachment);
		DbContext.SaveChanges();
		return attachment.Id;
	}

	public AttachmentEntity? Get(int Id)
	{
		return DbContext!.Attachments.FirstOrDefault(x => x.Id == Id);
	}

	public AttachmentEntity? Peek(int Id)
	{
		var obj = DbContext!.Attachments.Where(x => x.Id == Id).Select(x => new { x.Id, x.Filename, x.Size }).FirstOrDefault();
		return obj != null ? new AttachmentEntity()
		{
			Id = obj.Id,
			Filename = obj.Filename,
			Size = obj.Size,
		} : null;
	}

	AttachmentsDbContext CreateDb()
	{
		var connectionStringBuilder = new SqliteConnectionStringBuilder
		{
			DataSource = @"./ChatRoom.db"
		};
		var connection = new SqliteConnection(connectionStringBuilder.ToString());

		var options = new DbContextOptionsBuilder<AttachmentsDbContext>()
			.UseSqlite(connection)
			.Options;

		var db = new AttachmentsDbContext(options);
		db.Database.EnsureDeleted();
		db.Database.OpenConnection();
		db.Database.EnsureCreated();
		return db;
	}

	public void Dispose()
	{
		if (DbContext != null)
		{
			DbContext.Database.CloseConnection();
			DbContext.Database.EnsureDeleted();
			DbContext.Dispose();
			DbContext = null;
		}
	}
}
