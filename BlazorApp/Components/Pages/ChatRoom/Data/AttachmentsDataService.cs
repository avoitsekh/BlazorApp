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

	//public async Task<Attachment> Add(IBrowserFile browserFile)
	//{
	//	using var sourceStream = browserFile.OpenReadStream(browserFile.Size);
	//	using var fileStream = File.Create($"./tmp/{Guid.NewGuid()}");

	//	return new(rowId, browserFile.Name, browserFile.Size);
	//}

	const int UploadBufferSize = 32 * 1024;

	//public async Task<Attachment> AddAsync(IBrowserFile browserFile, Action<int> reportProgress = null)
	//public async Task<long> AddAsync(IBrowserFile browserFile, Action<int> reportProgress = null, CancellationToken token = default)
	public async Task<long> AddAsync(Attachment attachment)
	{
		int progress = 0;

		var connection = (SqliteConnection)DbContext.Database.GetDbConnection();
		connection.Open();

		var rowId = PreAllocateBlobSpace(attachment.Size);

		//using (var sourceStream = browserFile.OpenReadStream(browserFile.Size, token))
		using (var sourceStream = attachment.OpenReadStream())
		using (var blobStream = new SqliteBlob(connection, nameof(AttachmentsDbContext.Attachments), nameof(AttachmentEntity.Data), rowId))
		{
			//await sourceStream.CopyToAsync(blobStream);

			int read = 0;
			int totalRead = 0;
			byte[] buffer = new byte[UploadBufferSize];

			while ((read = await sourceStream.ReadAsync(buffer, 0, buffer.Length)) > 0)
			{
				if (attachment.CancellationToken.IsCancellationRequested)
				{
					return 0;
				}
				await blobStream.WriteAsync(buffer, 0, read);
				totalRead += read;
				progress = (int)((double)totalRead / (double)attachment.Size * 100D);
				//reportProgress?.Invoke((int)progress);
				attachment.UploadedPercentage = (int)progress;
			}
		}

		var a = new AttachmentEntity()
		{
			Id = rowId,
			Filename = attachment.Filename,
			Size = attachment.Size,
			CreateDateTime = DateTime.Now,
		};

		DbContext.Attach(a);
		DbContext.Entry(a).Property(p => p.Filename).IsModified = true;
		DbContext.Entry(a).Property(p => p.Size).IsModified = true;
		DbContext.Entry(a).Property(p => p.CreateDateTime).IsModified = true;

		DbContext.SaveChanges();

		//return new(rowId, browserFile.Name, browserFile.Size);
		//return new Attachment()
		//{
		//	Id = rowId,
		//	Filename = browserFile.Name,
		//	Size = browserFile.Size,
		//};
		return rowId;
	}

	long PreAllocateBlobSpace(long size)
	{
		using var connection = new SqliteConnection(DbContext!.Database.GetConnectionString());
		connection.Open();

		using var cmd = new SqliteCommand("INSERT INTO Attachments(Data) VALUES (zeroblob($length)); SELECT last_insert_rowid();", connection);
		cmd.Parameters.AddWithValue("$length", size);
		return (long)cmd.ExecuteScalar();
	}

	public AttachmentEntity? Get(long Id)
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
		db.Database.CloseConnection();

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
